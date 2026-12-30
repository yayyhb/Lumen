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
    public static class ValleyFrontTests
    {
        const string PlayKey="Lumen.PC2.Check";
        static double started;
        static ValleyFrontTests()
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

        const string Scene="Assets/Scenes/ValleyFrontPC2.unity";
        static Keyboard keyboard;
        static Mouse mouse;
        static InputSettings.EditorInputBehaviorInPlayMode previousInput;
        static InputSettings.UpdateMode previousMode;
        static bool loggedError;

        static void Check(bool ok,string name)
        {
            if(!ok) throw new InvalidOperationException("PC2 FAIL "+name);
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
                    Input();
                    w=p.World;
                    Check(!p.PanelOpen && !p.Suspended,"start");
                    Input(Key.B);
                    Check(p.PanelOpen,"build tab");
                    Input(Key.Digit1);
                    Input();
                    Input();
                    Check(!p.PanelOpen,"preview");
                    Preview(Camera.main,"preview");
                    mouse.MakeCurrent();
                    InputState.Change(mouse,new MouseState().WithButton(MouseButton.Left));
                    p.SendMessage("InputFrame",.05f);
                    InputState.Change(mouse,new MouseState());
                    Input();
                    Check(w.Zone.BuildingAt(ZoneSimulation.Id(5,3))?.Kind==BuildingKind.Workshop,"confirm by mouse");
                    Preview(Camera.main,"workshop");
                    Input(Key.Tab);
                    Input(Key.L,Key.W);
                    Check(p.English && p.PanelOpen && w.Z==70,"menu blocks movement");
                    atTick=w.Zone.Tick;
                    phase++;
                    return;
                }
                if(phase==2)
                {
                    if(w.Zone.Tick<atTick+5) return;
                    Check(p.PanelOpen && w.Zone.Tick>atTick,"clock while dialog open");
                    p.SendMessage("OnApplicationFocus",false);
                    p.SendMessage("OnApplicationPause",true);
                    atTick=w.Zone.Tick;
                    var disk=new FrontSave(Application.persistentDataPath,p.StorageOverride,new UnityJsonSerializer(),w.Zone.Rules);
                    var resume=disk.Load(out var run);
                    Check(resume.Zone.Tick==atTick && run.english,"background snapshot");
                    p.SendMessage("OnApplicationFocus",true);
                    p.SendMessage("Update");
                    Check(p.Suspended && w.Zone.Tick==atTick,"background");
                    p.SendMessage("OnApplicationPause",false);
                    phase++;
                    return;
                }
                if(w.Zone.Tick==atTick) return;
                p.SendMessage("InputFrame",510f);
                Check(p.PanelOpen && w.Zone.Outcome==ZoneOutcome.Defeat && w.Health>0,"military loss with living leader");
                InputState.Change(keyboard,new KeyboardState(Key.Enter));
                p.SendMessage("InputFrame",.05f);
                InputState.Change(keyboard,new KeyboardState());
                w=p.World;
                Check(!p.PanelOpen && w.Defeats==1 && w.Zone.Tick==0,"selection after defeat");
                var store=new FrontSave(Application.persistentDataPath,p.StorageOverride,new UnityJsonSerializer(),w.Zone.Rules);
                Check(store.Load(out _).Defeats==1,"persist loss after new match");
                Check(!loggedError,"scene errors");
                Debug.Log("PC2 PASS PlayMode camera, preview, construction, locale, menu, focus, resume and defeat selection");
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
                System.IO.File.WriteAllBytes("Logs/PC2-"+title+".png",pixels.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture=null;
                RenderTexture.active=old;
                RenderTexture.ReleaseTemporary(target);
                UnityEngine.Object.Destroy(pixels);
            }
        }


        [MenuItem("LUMEN/Test PC-2 Valley")]
        public static void RunDomainTests()
        {
            var rules=ValleyFront.LoadRules();
            var w=new FrontRun(rules,0,0);
            int workshop=ZoneSimulation.Id(5,3),barracks=ZoneSimulation.Id(5,1);
            ZoneResult Build(BuildingKind kind,int site) => w.Command(new ZoneCommand{Kind=ZoneCommandKind.Build,Cell=site,BuildingKind=kind});
            void Steps(int count,int x=0,int z=0) { for(int i=0;i<count;i++) w.Step(x,z); }
            Check(w.CheckSite(BuildingKind.Workshop,ZoneSimulation.Id(21,11))==ZoneResult.NotVisible,"hidden site");
            Check(w.CheckSite(BuildingKind.Workshop,ZoneSimulation.Id(7,3))==ZoneResult.BadSite,"range");
            Check(Build(BuildingKind.Workshop,workshop)==ZoneResult.Ok,"build");
            Check(Build(BuildingKind.Workshop,workshop)==ZoneResult.Occupied,"occupied");
            for(int i=0;i<4;i++) Check(w.Camp.Stock[i]==rules.startStock[i]-rules.workshopCost[i],"debit");
            Check(w.Command(new ZoneCommand{Actor=FactionId.Enemy})==ZoneResult.WrongOwner,"ownership");
            Steps(130);
            Check(w.Camp.ProducedTools>0 && w.Camp.Stock[3]>rules.startStock[3],"real production");
            Check(w.Command(new ZoneCommand{Kind=ZoneCommandKind.StartResearch,TechId="fire"})==ZoneResult.Ok,"research");
            Steps(65);
            Check(w.Camp.Research.IsCompleted("fire"),"complete");
            var disk=new InMemorySaveStorage();
            string legacy=Path.Combine("profile","lumen_pc1.1");
            disk.SetRaw(legacy,"keep");
            var save=new FrontSave("profile",disk,new UnityJsonSerializer(),rules);
            save.Write(w,34,8,true);
            var restored=save.Load(out var snapshot);
            Check(snapshot.english && snapshot.heading==34 && snapshot.pitch==8,"restore");
            Steps(120);
            for(int i=0;i<120;i++) restored.Step();
            Check(JsonUtility.ToJson(w.Snapshot())==JsonUtility.ToJson(restored.Snapshot()),"deterministic continuation");
            disk.NextFault=WriteFaultMode.FailDuringReplace;
            try { save.Write(w,0,0,false); Check(false,"write fault"); } catch(IOException) { }
            Check(save.Load(out _).Zone.Tick==195,"last good save");
            save.Write(w,0,0,false);
            disk.SetRaw(Path.Combine("profile","lumen_pc2.0"),"{}");
            Check(save.Load(out _).Zone.Tick==195 && disk.ReadAllText(legacy)=="keep","backup and legacy isolation");
            Steps(5000);
            Check(w.Zone.Outcome==ZoneOutcome.Defeat && w.Zone.Faction(FactionId.Enemy).ProducedTools>0,"AI victory "+w.Zone.Tick);
            Check(Build(BuildingKind.Home,barracks)==ZoneResult.ZoneEnded,"terminal command");
            save.Write(w,34,8,true);
            var next=save.Load(out _).Next(DifficultyLevel.Normal,AiPersonality.Tactician);
            save.Write(next,0,0,false);
            next=save.Load(out _);
            Check(next.Defeats==1 && next.LastDefeatTick==w.Zone.Tick && next.LastDifficulty==0 &&
                next.Zone.Difficulty==DifficultyLevel.Normal && next.Zone.Tick==0,"retain defeat across selection and reload");
            Debug.Log("PC2 PASS workshop, research, active AI, military defeat, recovery, isolation");

            w=new FrontRun(rules,0,0);
            foreach(var c in w.Zone.Civilians)
                if(c.Owner==FactionId.Player) Check(w.Command(new ZoneCommand{Kind=ZoneCommandKind.AssignWorker,
                    EntityId=c.Id,ResourceIndex=1})==ZoneResult.Ok,"work priority");
            int food=ZoneSimulation.Id(1,1);
            Steps(11,-100);
            Check(w.Collect(food)==ZoneResult.Ok,"nearby resource");
            w.CancelGather();
            Check(w.Camp.Incoming[2]==0 && w.Zone.DepositAt(food).ReservedByWorkerId==-1,"release");
            Check(w.Collect(food)==ZoneResult.Ok,"reserve again");
            w=new FrontRun(rules,w.Snapshot());
            Steps(rules.gatherTicks);
            Check(w.Load==2 && w.Camp.Stock[2]==rules.startStock[2],"in transit");
            w=new FrontRun(rules,w.Snapshot());
            Steps(11,100);
            Steps(12,0,100);
            int store=ZoneSimulation.Id(3,3);
            Check(w.Deposit(store)==ZoneResult.Ok && w.Deposit(store)!=ZoneResult.Ok &&
                w.Camp.Stock[2]==rules.startStock[2]+1 && w.Camp.Incoming[2]==0,"single delivery");

            w=new FrontRun(rules,0,0);
            Check(Build(BuildingKind.Workshop,workshop)==ZoneResult.Ok,"start workshop");
            Check(Build(BuildingKind.Barracks,barracks)==ZoneResult.Ok,"start barracks");
            int garrison=w.Zone.BuildingAt(barracks).Id;
            var train=new ZoneCommand{Kind=ZoneCommandKind.TrainUnit,EntityId=garrison};
            Check(w.Command(train)==ZoneResult.Cost,"no free fighters");
            for(int i=0;i<500 && w.Zone.ActiveFighterCount(FactionId.Player)<2;i++) { w.Command(train); w.Step(); }
            int[] ids=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(
                System.Linq.Enumerable.Where(w.Zone.Fighters,u=>u.Owner==FactionId.Player),u=>u.Id));
            Check(ids.Length>=2,"train two");
            for(int i=0;i<4;i++)
                Check(w.Command(new ZoneCommand{Kind=ZoneCommandKind.SetFormation,UnitIds=ids,Formation=(FormationType)i})==ZoneResult.Ok
                    && (int)w.Zone.FighterById(ids[1]).Formation==i,"formation");
            Check(w.Command(new ZoneCommand{Kind=ZoneCommandKind.AttackUnit,UnitIds=ids,
                EntityId=w.Zone.Civilians[1].Id})==ZoneResult.CivilianProtected,"civilian protection");
            int destination=ZoneSimulation.Id(18,8);
            var march=new ZoneCommand{Kind=ZoneCommandKind.MoveUnits,Cell=destination,UnitIds=ids};
            Check(w.Command(march)==ZoneResult.NotVisible,"scout first");
            Steps(88,100);
            Steps(46,0,100);
            Check(w.Command(march)==ZoneResult.Ok,"rally on scout "+w.X+","+w.Z);
            Steps(350);
            Check(w.Zone.Outcome==ZoneOutcome.Victory && w.Camp.BuildingsCaptured>0,"player victory "+w.Zone.Tick+" "+w.Zone.Outcome);
            int tick=w.Zone.Tick;
            Check(w.Command(train)==ZoneResult.ZoneEnded,"no post-win combat");
            Steps(30,-100);
            Check(w.Zone.Tick==tick+30 && w.Zone.OutcomeTriggeredCount==1 && new FrontRun(rules,w.Snapshot()).Peaceful,"stay in valley");
            Debug.Log("PC2 PASS worker, reservation, cargo resume, training, formations, scouting, command and victory");
            TestLeader(rules);
        }

        static void TestLeader(ZoneRules rules)
        {
            var w=new FrontRun(rules,0,0);
            Check(w.Zone.ActiveCivilianCount(FactionId.Player)==3 && rules.perHome==2 && rules.populationLimit==10,"housing");
            Check(w.Command(new ZoneCommand{Kind=ZoneCommandKind.Build,BuildingKind=BuildingKind.Home,
                Cell=ZoneSimulation.Id(5,3)})==ZoneResult.Ok && w.Zone.ActiveCivilianCount(FactionId.Player)==5,"new home");
            for(int i=0;i<2000 && w.Zone.Fighters.Count==0;i++) w.Step();
            var enemy=w.Zone.Fighters[0];
            Check(w.Strike(enemy.Id)==ZoneResult.NotVisible,"hidden fighter");
            Check(w.Strike(w.Zone.Civilians[1].Id)==ZoneResult.CivilianProtected,"civilian immune");
            // Set up an encounter outside the home sector without giving the player any units.
            var setup=w.Snapshot();
            setup.x=3600;
            setup.z=1200;
            var foe=setup.zone.fighters[0];
            foe.cell=foe.from=foe.targetCell=ZoneSimulation.Id(14,4);
            foe.order=(int)UnitOrder.Defend;
            w=new FrontRun(rules,setup);
            Check(w.Strike(foe.id)==ZoneResult.BadSite,"melee distance");
            foe.cell=foe.from=foe.targetCell=ZoneSimulation.Id(13,4);
            w=new FrontRun(rules,setup);
            Check(w.Strike(foe.id)==ZoneResult.Ok && w.Zone.FighterById(foe.id).Hp<foe.hp && w.Cooldown==10,"player hit");
            w.Step();
            Check(w.Health<w.MaxHealth && w.Cooldown==9,"retaliation");
            w=new FrontRun(rules,w.Snapshot());
            for(int i=1;i<10;i++)
            {
                Check(w.Strike(foe.id)==ZoneResult.Occupied,"attack cadence");
                w.Step();
            }
            Check(w.Strike(foe.id)==ZoneResult.Ok,"one second");
            setup.health=1;
            w=new FrontRun(rules,setup);
            w.Step();
            Check(w.Health==0 && w.Ended && w.Defeats==0 && w.Zone.Outcome==ZoneOutcome.Ongoing,"death distinct");
            var restart=new FrontRun(rules,w.Snapshot()).Next(DifficultyLevel.Master,AiPersonality.Tactician);
            Check(restart.Health==restart.MaxHealth && restart.Zone.Difficulty==0 && restart.Zone.EnemyPersonality==0,"same zone after death");
            Debug.Log("PC2 PASS housing, melee, protection, timing, counterattack, death and zone restart");
        }

        public static void RunAll()
        {
            try
            {
                RunDomainTests();
                RiverCampTests.RunDomainTests();
                ZoneM2Tests.RunDomainTests();
                ZoneM3Tests.RunDomainTests();
                ZoneM4Tests.RunDomainTests();
                ZoneM5Tests.RunDomainTests();
                ZoneM6Tests.RunDomainTests();
                ZoneM7Tests.RunDomainTests();
                Debug.Log("PC2 PASS M2-M7 domain regressions");
                EditorSceneManager.OpenScene(Scene);
                SessionState.SetBool(PlayKey+"OK",false);
                SessionState.SetBool(PlayKey,true);
                EditorApplication.delayCall+=EditorApplication.EnterPlaymode;
            }
            catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        [MenuItem("LUMEN/Build PC-2 Windows x64")]
        public static void BuildWindows()
        {
            if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.StandaloneWindows64)
                throw new InvalidOperationException("Select Windows x64");
            const string path="Builds/Windows-PC2/LUMEN.exe";
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes=new[]{Scene},target=BuildTarget.StandaloneWindows64,locationPathName=path
            });
            Check(report.summary.result==UnityEditor.Build.Reporting.BuildResult.Succeeded && File.Exists(path),"build");
            Debug.Log("LUMEN Win PC2 "+path);
        }
    }
}
