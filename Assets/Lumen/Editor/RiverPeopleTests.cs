using System;
using System.IO;
using Lumen.Simulation;
using Lumen.Progression;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Lumen.Persistence;

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Lumen.Editor
{
    [InitializeOnLoad]
    public static class RiverPeopleTests
    {
        const string PlayKey="Lumen.PC3.Check";
        static double started;
        static RiverPeopleTests()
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

        const string Scene="Assets/Scenes/RiverPeoplePC3.unity";
        static Keyboard keyboard;
        static Mouse mouse;
        static InputSettings.EditorInputBehaviorInPlayMode previousInput;
        static InputSettings.UpdateMode previousMode;
        static bool loggedError;

        static void Check(bool ok,string name)
        {
            if(!ok) throw new InvalidOperationException("PC3 FAIL "+name);
        }

        static void LogCheck(string message,string trace,LogType kind)
        {
            if(kind==LogType.Exception || kind==LogType.Error || kind==LogType.Assert) loggedError=true;
        }

        static void CheckScene()
        {
            try
            {
                Check(EditorApplication.timeSinceStartup-started<110,"timeout phase "+phase);
                var p=UnityEngine.Object.FindAnyObjectByType<ValleyFront>();
                if(p==null || p.World==null) return;
                var w=p.World;
                if(phase==0)
                {
                    p.SendMessage("OnApplicationPause",false);
                    p.SendMessage("OnApplicationFocus",true);
                    loggedError=false;
                    Application.logMessageReceived+=LogCheck;
                    phase++;
                    return;
                }
                Check(!loggedError,"Unity reported an error");
                if(phase==1)
                {
                    if(!p.PanelOpen) return;
                    Check(Camera.allCamerasCount==1 && Mathf.Abs(Camera.main.transform.position.y-1.63f)<.01f,"eye level");
                    Preview(Camera.main,"valley");
                    previousInput=InputSystem.settings.editorInputBehaviorInPlayMode;
                    previousMode=InputSystem.settings.updateMode;
                    InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;
                    InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                    keyboard=InputSystem.AddDevice<Keyboard>();
                    mouse=InputSystem.AddDevice<Mouse>();
                    void Input(params Key[] keys)
                    {
                        InputSystem.Update();
                        InputState.Change(keyboard,new KeyboardState(keys));
                        keyboard.MakeCurrent();
                        if(keys.Length>0) Check(keyboard[keys[0]].isPressed && Keyboard.current==keyboard,"virtual key "+keys[0]);
                        p.SendMessage("InputFrame",.05f);
                        InputSystem.Update();
                        InputState.Change(keyboard,new KeyboardState());
                    }
                    Input();
                    Input(Key.Enter);
                    Input();
                    Check(p.Creating && Camera.allCamerasCount==1,"studio");
                    Preview(Camera.main,"studio");
                    p.SendMessage("EditName",2);
                    foreach(char letter in "Elin") keyboard.OnTextInput(letter);
                    Input(Key.Tab);
                    Preview(Camera.main,"portrait");
                    Input();
                    Input(Key.Enter);
                    Input();
                    Input();
                    w=p.World;
                    Check(!p.PanelOpen && w.HasPeople && !p.Creating,"start edited leader");
                    Check(w.People.leaderName=="Elin","typed name "+w.People.leaderName);
                    Preview(Camera.main,"leader");
                    Check(Camera.allCamerasCount==1 && Mathf.Abs(Camera.main.transform.position.y-1.63f)<.01f,"ego only");
                    Input(Key.L);
                    Input(Key.F);
                    Check(p.English && p.Talking,"village");
                    atTick=w.Zone.Tick;
                    phase++;
                    return;
                }
                if(w.Zone.Tick<atTick+5) return;
                Check(p.Talking && w.Zone.Tick>atTick,"clock during dialogue");
                p.SendMessage("OnApplicationFocus",false);
                var store=new FrontSave(Application.persistentDataPath,p.StorageOverride,new UnityJsonSerializer(),w.Zone.Rules,true);
                var restored=store.Load(out var snapshot);
                Check(snapshot.english && restored.Zone.Tick==w.Zone.Tick &&
                    JsonUtility.ToJson(w.People)==JsonUtility.ToJson(restored.People),"focus snapshot");
                Check(!loggedError,"scene errors");
                Debug.Log("PC3 PASS PlayMode 3D studio, ego, village, time, language and focus snapshot");
                SessionState.SetBool(PlayKey+"OK",true);
            }
            catch(Exception e) { Debug.LogException(e); }
            Application.logMessageReceived-=LogCheck;
            if(keyboard!=null)
            {
                InputSystem.RemoveDevice(keyboard);
                InputSystem.settings.editorInputBehaviorInPlayMode=previousInput;
                InputSystem.settings.updateMode=previousMode;
            }
            if(mouse!=null) InputSystem.RemoveDevice(mouse);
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
                System.IO.File.WriteAllBytes("Logs/PC3-"+title+".png",pixels.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture=null;
                RenderTexture.active=old;
                RenderTexture.ReleaseTemporary(target);
                UnityEngine.Object.Destroy(pixels);
            }
        }


        [MenuItem("LUMEN/Test PC-3 River People")]
        public static void RunDomainTests()
        {
            var rules=ValleyFront.LoadRules(true);
            var disk=new InMemorySaveStorage();
            string legacy=Path.Combine("profile","lumen_pc2.1");
            disk.SetRaw(legacy,"keep");
            var save=new FrontSave("profile",disk,new UnityJsonSerializer(),rules,true);
            var person=new PeopleState{profileName="Test",leaderName="Éri",home="pfyn",rival="pfyn",
                look=new LeaderLook{female=true,style=4,iris=3,nose=2,lips=7,height=8}};
            foreach(string home in new[]{"pfyn","cortaillod"})
                foreach(string rival in new[]{"pfyn","cortaillod"})
                    Check(RiverScenario.Allows(RiverScenario.Id,home,rival),"shared selection");
            Check(!RiverScenario.Allows("nile","pfyn","pfyn") && !RiverScenario.Allows(RiverScenario.Id,"pfyn","horgen") &&
                !RiverScenario.Allows(RiverScenario.Id,"unknown","pfyn"),"regional and time eligibility");
            var w=new FrontRun(rules,0,0);
            w.CreatePeople(person);
            person.look.nose=10;
            Check(w.People.look.nose==2,"no external mutation");
            int local=w.Zone.Civilians[0].Id,other=w.Zone.Civilians[4].Id,enemy=w.Zone.Civilians[1].Id;
            int store=w.Zone.PrimaryStoreOf(FactionId.Player).Id;
            Check(w.Person(local).Culture=="pfyn" && w.Person(other).Culture=="cortaillod","local and newcomer");
            Check(w.Village(VillageAction.Meet,local)==ZoneResult.BadSite,"distance");
            for(int i=0;i<12;i++)
            {
                foreach(var c in w.Zone.Civilians)
                    if(c.Owner==FactionId.Player) w.Command(new ZoneCommand{Kind=ZoneCommandKind.AssignWorker,EntityId=c.Id,ResourceIndex=1});
                w.Step(0,100);
            }
            Check(w.WithinReach(other),"meet newcomer");
            Check(w.Village(VillageAction.Meet,enemy)!=ZoneResult.Ok,"no enemy offer");
            Check(w.Village(VillageAction.Meet,other)==ZoneResult.Ok,"chosen newcomer");
            var newcomer=w.Snapshot();
            Check(w.Village(VillageAction.Confirm,other)!=ZoneResult.Ok,"no early marriage");
            Check(w.Village(VillageAction.Decline,other)==ZoneResult.Ok,"decline");
            local=w.Zone.Civilians[2].Id;
            Check(w.Person(local).Culture==w.People.home && w.Village(VillageAction.Meet,local)==ZoneResult.Ok,"own culture");
            void Act(VillageAction action,int id)
            {
                var r=w.Village(action,id);
                Check(r==ZoneResult.Ok,action+" failed "+r);
            }
            int wood=w.Camp.Stock[0],stone=w.Camp.Stock[1],rivalStock=w.Zone.Faction(FactionId.Enemy).Stock[0];
            Act(VillageAction.CollectTimber,store);
            Check(w.Camp.Stock[0]==wood-1 && w.Load==0 && w.Zone.Faction(FactionId.Enemy).Stock[0]==rivalStock,"separate economies");
            save.Write(w,34,8,true);
            var original=JsonUtility.ToJson(w.People);
            w=save.Load(out var snapshot);
            Check(snapshot.english && w.Load==0 && original==JsonUtility.ToJson(w.People),"appearance and cargo round trip");
            Check(w.Village(VillageAction.HandOver,other)!=ZoneResult.Ok,"no switching payee");
            Act(VillageAction.HandOver,local);
            Check(w.Village(VillageAction.HandOver,local)!=ZoneResult.Ok && w.Camp.Stock[0]==wood-1 && w.Load==-1,"single delivery");
            Act(VillageAction.BuildBench,store);
            Check(w.Village(VillageAction.BuildBench,store)!=ZoneResult.Ok && w.Camp.Stock[1]==stone-1,"single payment");
            Check(w.Village(VillageAction.Confirm,local)!=ZoneResult.Ok,"needs both");
            Act(VillageAction.Propose,local);
            Check(w.Bond==BondStage.Accepted,"independent response");
            save.Write(w,34,8,true);
            w=save.Load(out _);
            Act(VillageAction.Confirm,local);
            Check(w.Village(VillageAction.Confirm,local)!=ZoneResult.Ok && w.Bond==BondStage.Married,"confirm once");
            disk.NextFault=WriteFaultMode.FailDuringReplace;
            try { save.Write(w,0,0,false); Check(false,"write fault"); } catch(IOException) { }
            Check(save.Load(out _).Bond==BondStage.Accepted,"recover");
            save.Write(w,0,0,true);
            Check(save.Load(out _).Bond==BondStage.Married,"restore spouse");
            disk.SetRaw(Path.Combine("profile","lumen_pc3.1"),"{}");
            Check(save.Load(out _).Bond==BondStage.Accepted && disk.ReadAllText(legacy)=="keep","backup and legacy isolation");
            void Invalid(Action<PeopleState> change)
            {
                var data=w.Snapshot();
                change(data.people);
                try { new FrontRun(rules,data); Check(false,"invalid reference"); } catch(ArgumentException) { }
            }
            Invalid(p=>p.look.style=9);
            Invalid(p=>p.rival="horgen");
            Invalid(p=>p.companion=enemy);
            Invalid(p=>p.companion=p.leaderId);
            Invalid(p=>p.store=12345);
            var death=w.Snapshot();
            death.health=0;
            var fresh=new FrontRun(rules,death).Next(0,0);
            Check(fresh.Bond==BondStage.None && fresh.People.attempt==2 && fresh.People.look.iris==3,"restart");
            // Repeat the independent relationship path in the peaceful settlement mode.
            newcomer.zone.outcome=(int)ZoneOutcome.Victory;
            newcomer.zone.outcomeTick=newcomer.zone.tick;
            newcomer.zone.outcomeTriggeredCount=1;
            w=new FrontRun(rules,newcomer);
            w.Step();
            Act(VillageAction.CollectTimber,store);
            Act(VillageAction.HandOver,other);
            Act(VillageAction.BuildBench,store);
            Act(VillageAction.Propose,other);
            Act(VillageAction.Confirm,other);
            Check(w.Peaceful && w.Bond==BondStage.Married && w.Person(w.Companion).Culture!=w.People.home,
                "newcomer after victory");
            var another=w.Next(0,0);
            Check(!another.HasPeople && another.Bond==BondStage.None,"separate match");
            Debug.Log("PC3 PASS people, cultures, identity, materials, marriage, consent, load, fault and isolation");
        }

        public static void RunAll()
        {
            try
            {
                RunDomainTests();
                ValleyFrontTests.RunDomainTests();
                RiverCampTests.RunDomainTests();
                ZoneM2Tests.RunDomainTests();
                ZoneM3Tests.RunDomainTests();
                ZoneM4Tests.RunDomainTests();
                ZoneM5Tests.RunDomainTests();
                ZoneM6Tests.RunDomainTests();
                ZoneM7Tests.RunDomainTests();
                Debug.Log("PC3 PASS M2-M7 domain regressions");
                EditorSceneManager.OpenScene(Scene);
                SessionState.SetBool(PlayKey+"OK",false);
                SessionState.SetBool(PlayKey,true);
                EditorApplication.delayCall+=EditorApplication.EnterPlaymode;
            }
            catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        [MenuItem("LUMEN/Build PC-3 Windows x64")]
        public static void BuildWindows()
        {
            if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.StandaloneWindows64)
                throw new InvalidOperationException("Select Windows x64");
            const string path="Builds/Windows-PC3/LUMEN.exe";
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes=new[]{Scene},target=BuildTarget.StandaloneWindows64,locationPathName=path
            });
            Check(report.summary.result==UnityEditor.Build.Reporting.BuildResult.Succeeded && File.Exists(path),"build");
            Debug.Log("LUMEN Win PC3 "+path);
        }
    }
}
