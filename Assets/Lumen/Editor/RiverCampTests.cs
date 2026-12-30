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
    public static class RiverCampTests
    {
        const string PlayKey="Lumen.PC1.Check";
        static double started;
        static RiverCampTests()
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

        const string Scene="Assets/Scenes/RiverCampPC1.unity";
        static Keyboard keyboard;
        static Mouse mouse;
        static InputSettings.EditorInputBehaviorInPlayMode previousInput;
        static InputSettings.UpdateMode previousMode;
        static bool loggedError;

        static void Check(bool ok,string name)
        {
            if(!ok) throw new InvalidOperationException("PC1 FAIL "+name);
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
                var p=UnityEngine.Object.FindAnyObjectByType<RiverCamp>();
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
                    if(w.Tick<10) return;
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
                    Input();
                    Input();
                    Check(!p.Suspended && !p.PanelOpen,"input focus");
                    mouse.MakeCurrent();
                    InputState.Change(mouse.delta,new Vector2(35,0));
                    Check(Mouse.current==mouse && mouse.delta.ReadValue().x==35,"mouse device");
                    p.SendMessage("InputFrame",.05f);
                    InputState.Change(mouse.delta,Vector2.zero);
                    Check(Mathf.Abs(Camera.main.transform.forward.x)<.01f,"mouse turn "+Camera.main.transform.eulerAngles);
                    for(int i=0;i<15;i++) Input(Key.A);
                    Input(Key.E);
                    Check(w.Incoming==0,"reject distant pickup");
                    for(int i=0;i<30;i++) Input(Key.W);
                    Input(Key.E);
                    Check(w.Incoming==1,"look at timber, E at "+w.X+","+w.Z+" "+Camera.main.transform.eulerAngles+" "+w.Can(ValleyOrder.Gather));
                    for(int i=0;i<w.Rules.gatherTicks;i++) Input();
                    Check(w.Load==1,"manual pickup");
                    Preview(Camera.main,"wood");
                    for(int i=0;i<37;i++) Input(Key.D);
                    Input(Key.E);
                    Check(w.Personal==1 && w.Stock==1,"manual deposit");
                    for(int i=0;i<28;i++) Input(Key.S);
                    for(int i=0;i<17;i++) Input(Key.A);
                    Input(Key.Tab,Key.F);
                    Check(p.PanelOpen && w.WorkerJob==CivilianJob.Idle,"menu open="+p.PanelOpen+" job="+w.WorkerJob);
                    Input(Key.L,Key.F);
                    Check(p.English && w.WorkerJob==CivilianJob.Idle,"language, UI consumes actions");
                    Input(Key.Tab);
                    Input();
                    Input();
                    Input(Key.F);
                    Check(!p.PanelOpen && w.Incoming==1,"delegate");
                    Input(Key.Tab);
                    atTick=w.Tick;
                    phase++;
                    return;
                }
                if(phase==2)
                {
                    if(w.WorkerLoad==0 && w.Delegated==0) return;
                    Check(p.PanelOpen && w.Tick>atTick && w.WorkerLoad==1,"clock while dialog open");
                    Preview(Camera.main,"carrier");
                    p.SendMessage("OnApplicationFocus",false);
                    p.SendMessage("OnApplicationPause",true);
                    atTick=w.Tick;
                    var graph=new ResearchGraph(JsonUtility.FromJson<ZoneRules>(Resources.Load<TextAsset>("StoneAgeM2").text).techs);
                    var disk=new ValleySave(Application.persistentDataPath,p.StorageOverride,new UnityJsonSerializer(),w.Rules,graph);
                    var resume=disk.Load(out var run);
                    Check(resume.Tick==atTick && resume.WorkerLoad==1 && run.english,"background snapshot");
                    p.SendMessage("OnApplicationFocus",true);
                    p.SendMessage("Update");
                    Check(p.Suspended && w.Tick==atTick,"background");
                    p.SendMessage("OnApplicationPause",false);
                    phase++;
                    return;
                }
                if(w.Delegated==0) return;
                Check(w.Delegated==1 && w.Tick>atTick && w.Incoming==0,"resumed");
                Debug.Log("PC1 PASS PlayMode camera, menu, keyboard, locale, delivery, focus, resume");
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
                System.IO.File.WriteAllBytes("Logs/PC1-"+title+".png",pixels.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture=null;
                RenderTexture.active=old;
                RenderTexture.ReleaseTemporary(target);
                UnityEngine.Object.Destroy(pixels);
            }
        }


        [MenuItem("LUMEN/Test PC-1 River Camp")]
        public static void RunDomainTests()
        {
            var rules=JsonUtility.FromJson<ValleyRules>(Resources.Load<TextAsset>("RiverPC1").text);
            var graph=new ResearchGraph(JsonUtility.FromJson<ZoneRules>(Resources.Load<TextAsset>("StoneAgeM2").text).techs);
            var w=new ValleyDelivery(rules,graph);
            void Order(ValleyOrder a,ValleyResult expected=ValleyResult.Ok) =>
                Check(w.Execute(a)==expected,a+" expected "+expected);
            void Step(int n,int x=0,int z=0)
            {
                for(int i=0;i<n;i++)
                {
                    w.Step(x,z);
                    Check(w.Stock+w.Load+w.WorkerLoad+w.Remaining==rules.wood && w.Stock+w.Incoming<=rules.capacity,
                        "conservation");
                }
            }
            void WalkToWood() { Step(15,-100,0); Step(30,0,100); }
            Order(ValleyOrder.Gather,ValleyResult.Far);
            WalkToWood();
            Order(ValleyOrder.Gather);
            Order(ValleyOrder.Delegate,ValleyResult.Taken);
            Order(ValleyOrder.CancelPersonal);
            Check(w.Incoming==0 && w.Remaining==rules.wood,"release");
            Order(ValleyOrder.Gather);
            Step(11,0,-100);
            Check(w.Job==CivilianJob.Idle && w.Incoming==0,"walk away");
            Step(11,0,100);
            Order(ValleyOrder.Gather);
            Step(rules.gatherTicks);
            Order(ValleyOrder.CancelPersonal,ValleyResult.Carrying);
            Order(ValleyOrder.Deposit,ValleyResult.Far);
            Step(37,100,0);
            Order(ValleyOrder.Deposit);
            Order(ValleyOrder.Deposit,ValleyResult.Nothing);
            Check(w.Personal==1 && w.Stock==1 && w.Incoming==0,"personal");
            var first=w.Snapshot();
            w=new ValleyDelivery(rules,graph);
            Order(ValleyOrder.Delegate);
            Step(5);
            Order(ValleyOrder.CancelWorker);
            Check(w.Incoming==0 && w.Remaining==rules.wood,"cancel before pickup");
            Order(ValleyOrder.Delegate);
            Step(60);
            Order(ValleyOrder.CancelWorker);
            int x=w.WorkerX;
            Step(15);
            Check(w.WorkerHalted && w.WorkerX==x && w.WorkerLoad==1 && w.Incoming==1,"cancel loaded");
            var disk=new InMemorySaveStorage();
            string legacy=Path.Combine("profile","lumen_save.json");
            disk.SetRaw(legacy,"keep");
            var save=new ValleySave("profile",disk,new UnityJsonSerializer(),rules,graph);
            save.Write(w,34,8,true);
            var restored=save.Load(out var run);
            Check(run.english && run.heading==34 && run.pitch==8 && restored.WorkerHalted,"reload");
            Order(ValleyOrder.Delegate);
            restored.Execute(ValleyOrder.Delegate);
            Step(130);
            for(int i=0;i<130;i++) restored.Step();
            Check(JsonUtility.ToJson(w.Snapshot())==JsonUtility.ToJson(restored.Snapshot()),"deterministic resume");
            Check(w.Delegated==1 && w.Stock==first.personal && w.Remaining==first.remaining && w.Incoming==0,"parity");
            disk.NextFault=WriteFaultMode.FailDuringReplace;
            try { save.Write(w,0,0,false); Check(false,"write fault"); } catch(IOException) { }
            Check(save.Load(out _).WorkerHalted,"failed save preserved");
            save.Write(w,0,0,false);
            disk.SetRaw(Path.Combine("profile","lumen_pc1.0"),"{}");
            Check(save.Load(out _).WorkerHalted && disk.ReadAllText(legacy)=="keep","backup and legacy isolation");
            var forged=w.Snapshot();
            forged.personal++;
            try { new ValleyDelivery(rules,graph,forged); Check(false,"invalid inventory"); } catch(ArgumentException) { }
            rules.wood=1;
            w=new ValleyDelivery(rules,graph);
            WalkToWood();
            Order(ValleyOrder.Delegate);
            Order(ValleyOrder.Gather,ValleyResult.Taken);
            Step(160);
            Order(ValleyOrder.Gather,ValleyResult.Empty);
            rules.wood=2;
            rules.capacity=1;
            w=new ValleyDelivery(rules,graph);
            WalkToWood();
            Order(ValleyOrder.Gather);
            Order(ValleyOrder.Delegate,ValleyResult.Full);
            Step(rules.gatherTicks);
            Step(37,100);
            Order(ValleyOrder.Deposit);
            Order(ValleyOrder.Delegate,ValleyResult.Full);
            Check(w.Stock==1 && w.Remaining==1 && w.Finished,"full");
            Debug.Log("PC1 PASS manual and delegated parity, range, last wood, capacity, cancellations, recovery, isolation");
        }

        public static void RunAll()
        {
            try
            {
                RunDomainTests();
                ZoneM2Tests.RunDomainTests();
                ZoneM3Tests.RunDomainTests();
                ZoneM4Tests.RunDomainTests();
                ZoneM5Tests.RunDomainTests();
                ZoneM6Tests.RunDomainTests();
                ZoneM7Tests.RunDomainTests();
                Debug.Log("PC1 PASS M2-M7 domain regressions");
                EditorSceneManager.OpenScene(Scene);
                SessionState.SetBool(PlayKey+"OK",false);
                SessionState.SetBool(PlayKey,true);
                EditorApplication.delayCall+=EditorApplication.EnterPlaymode;
            }
            catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        [MenuItem("LUMEN/Build PC-1 Windows x64")]
        public static void BuildWindows()
        {
            if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.StandaloneWindows64)
                throw new InvalidOperationException("Select Windows x64");
            const string path="Builds/Windows-PC1/LUMEN.exe";
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes=new[]{Scene},target=BuildTarget.StandaloneWindows64,locationPathName=path
            });
            Check(report.summary.result==UnityEditor.Build.Reporting.BuildResult.Succeeded && File.Exists(path),"build");
            Debug.Log("LUMEN Win PC1 "+path);
        }
    }
}
