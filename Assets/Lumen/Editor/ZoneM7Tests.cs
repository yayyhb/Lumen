using System;
using System.IO;
using Lumen.Space;
using Lumen.Persistence;

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Lumen.Editor
{
    [InitializeOnLoad]
    public static class ZoneM7Tests
    {
        const string PlayKey="Lumen.M7.OrbitCheck";
        static double started;
        static ZoneM7Tests()
        {
            EditorApplication.playModeStateChanged+=state=>
            {
                if(!SessionState.GetBool(PlayKey,false)) return;
                if(state==PlayModeStateChange.EnteredPlayMode)
                {
                    phase=atTick=0;
                    started=EditorApplication.timeSinceStartup;
                    EditorApplication.update+=CheckScene;
                }
                if(state==PlayModeStateChange.EnteredEditMode)
                {
                    SessionState.EraseBool(PlayKey);
                    EditorApplication.Exit(SessionState.GetBool(PlayKey+"OK",false)?0:1);
                }
            };
        }


        static int phase,atTick;
        static void CheckScene()
        {
            try
            {
                Check(EditorApplication.timeSinceStartup-started<90,"play mode timeout");
                var p=UnityEngine.Object.FindAnyObjectByType<ZonePrototype>();
                if(p==null || p.Campaign==null) return;
                if(phase==0)
                {
                    Check(p.StartOrbit(),"open orbit");
                    // Batchmode has no foreground game window. Drive the same callbacks as Android.
                    p.SendMessage("OnApplicationPause",false);
                    p.SendMessage("OnApplicationFocus",true);
                    Debug.Log("M7 opened orbit and simulated focus");
                    phase=1;
                    return;
                }
                var sim=p.Orbit;
                if(sim.Tick-atTick<18) return;
                atTick=sim.Tick;
                if(phase==1)
                {
                    Preview(Camera.main,"orbit");
                    p.ToggleOrbitView();
                    p.ToggleLanguage();
                    phase++;
                    return;
                }
                if(phase==2)
                {
                    Check(p.OrbitFirstPerson && Camera.main.transform.position.y<2,"walking view");
                    Preview(Camera.main,"eye");
                    Check(sim.Execute(OrbitAction.Launch,0),"launch");
                    phase++;
                    return;
                }
                if(phase==3)
                {
                    Check(Camera.main.transform.position.y>5,"cockpit altitude");
                    Preview(Camera.main,"flight");
                    p.ToggleOrbitView();
                    p.ToggleLanguage();
                    phase++;
                    return;
                }
                Check(!p.OrbitFirstPerson && Camera.main.transform.position.y>30,"return to map");
                Check(p.CloseOrbit() && p.StartOrbit() && p.Orbit.Tick==atTick && p.Orbit.Snapshot().flying,"save flight");
                Check(p.CloseOrbit() && !p.ZoneStarted && p.Campaign.Meta.Balance==0,"isolated lobby");
                Debug.Log("M7 PASS: PlayMode map, eye, cockpit, continuous ticks, lobby return and reload");
                SessionState.SetBool(PlayKey+"OK",true);
            }
            catch(Exception e) { Debug.LogException(e); }
            EditorApplication.update-=CheckScene;
            EditorApplication.ExitPlaymode();
        }
        static void Preview(Camera camera,string title)
        {
            var old=RenderTexture.active;
            var target=RenderTexture.GetTemporary(960,540,24);
            var pixels=new Texture2D(960,540,TextureFormat.RGB24,false);
            try
            {
                camera.targetTexture=target;
                camera.Render();
                RenderTexture.active=target;
                pixels.ReadPixels(new Rect(0,0,960,540),0,0);
                System.IO.File.WriteAllBytes("Logs/M7-"+title+".png",pixels.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture=null;
                RenderTexture.active=old;
                RenderTexture.ReleaseTemporary(target);
                UnityEngine.Object.Destroy(pixels);
            }
        }

        static void Check(bool ok,string detail)
        {
            if(!ok) throw new InvalidOperationException("M7 FAIL "+detail);
        }

        [MenuItem("LUMEN/Test M7 Orbit")]
        public static void RunDomainTests()
        {
            var rules=JsonUtility.FromJson<OrbitRules>(Resources.Load<TextAsset>("OrbitM7").text);
            var disk=new InMemorySaveStorage();
            var save=new OrbitSave(rules,new UnityJsonSerializer(),disk,"orbit");
            var sim=save.Load();
            void Run(OrbitAction a,int site) => Check(sim.Execute(a,site),a+" "+site);
            void Advance(int count)
            {
                for(int i=0;i<count;i++) { sim.Step(); sim.ValidateState(sim.Snapshot()); }
            }
            void Approach(int site)
            {
                Run(OrbitAction.Approach,site);
                for(int i=0;i<150 && sim.Snapshot().course>=0;i++) Advance(1);
                Check(sim.Snapshot().course<0,"arrive "+site);
            }
            void Mine(int i)
            {
                Check(!sim.Execute(OrbitAction.Survey,i) && !sim.Execute(OrbitAction.BuildMine,i),"out of range");
                Approach(i);
                Run(OrbitAction.Survey,i);
                Run(OrbitAction.BuildMine,i);
                Check(!sim.Execute(OrbitAction.BuildMine,i),"duplicate mine");
                Run(OrbitAction.EnableRoute,i);
                Approach(i);
                Run(OrbitAction.Launch,i);
            }
            Check(!sim.Execute(OrbitAction.BuildFactory,2) && !sim.Execute(OrbitAction.BuildHabitat,0),"cost");
            Mine(0);
            Check(!sim.Execute(OrbitAction.Land,1),"remote landing");
            Run(OrbitAction.Approach,1);
            for(int i=0;i<13;i++) sim.Step(-100,0,100);
            Check(sim.Snapshot().course==-1 && sim.Snapshot().altitude>700 && sim.Snapshot().x<rules.sites[0].x,"steering");
            Approach(1);
            Run(OrbitAction.Land,1);
            Mine(1);
            Approach(2);
            Run(OrbitAction.Land,2);
            for(int i=0;i<500 && !sim.Can(OrbitAction.BuildFactory,2);i++) Advance(1);
            Run(OrbitAction.BuildFactory,2);
            Check(!sim.Execute(OrbitAction.BuildFactory,2),"duplicate factory");
            bool loaded=false;
            for(int step=0;step<5000;step++)
            {
                Advance(1);
                var p=sim.Snapshot().colonies[0];
                if(!loaded && p.flight<0 && p.cargo>0)
                {
                    save.Save(sim);
                    var other=save.Load();
                    Advance(17);
                    for(int i=0;i<17;i++) other.Step();
                    Check(JsonUtility.ToJson(sim.Snapshot())==JsonUtility.ToJson(other.Snapshot()),"deterministic resume");
                    disk.NextFault=WriteFaultMode.FailDuringReplace;
                    try { save.Save(sim); Check(false,"write fault"); } catch(IOException) { }
                    Check(save.Load().Tick==sim.Tick-17,"atomic restore");
                    save.Save(sim);
                    disk.SetRaw("orbit.0","{}");
                    Check(save.Load().Tick==sim.Tick-17,"backup");
                    loaded=true;
                }
                for(int i=0;i<2;i++) if(sim.Can(OrbitAction.BuildHabitat,i)) Run(OrbitAction.BuildHabitat,i);
            }
            Check(loaded && sim.Complete && sim.Snapshot().produced==rules.deposit-rules.stationCost,"finite economy");
            var invalid=sim.Snapshot();
            invalid.modules++;
            try { sim.ValidateState(invalid); Check(false,"forged cargo"); } catch(ArgumentException) { }
            Debug.Log("M7 PASS: two mines, flight controls, station, freighters, save faults, conservation, habitats");
        }
        public static void RunAll()
        {
            try
            {
                RunDomainTests();
                ZoneM6Tests.RunDomainTests();
                ZoneM5Tests.RunDomainTests();
                ZoneM2Tests.RunDomainTests();
                ZoneM3Tests.RunDomainTests();
                ZoneM4Tests.RunDomainTests();
                Debug.Log("M7 PASS: M2-M6 regressions");
                EditorSceneManager.OpenScene("Assets/Scenes/StoneAgeZoneM2.unity");
                SessionState.SetBool(PlayKey+"OK",false);
                SessionState.SetBool(PlayKey,true);
                EditorApplication.delayCall+=EditorApplication.EnterPlaymode;
            }
            catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }
    }
}
