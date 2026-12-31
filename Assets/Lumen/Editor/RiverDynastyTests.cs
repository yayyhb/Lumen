using System;
using System.IO;
using Lumen.Simulation;
using Lumen.Campaign;
using System.Linq;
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
    public static class RiverDynastyTests
    {
        const string PlayKey="Lumen.PC4.Check";
        static double started;
        static RiverDynastyTests()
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

        const string Scene="Assets/Scenes/RiverDynastyPC4.unity";
        static Keyboard keyboard;
        static Mouse mouse;
        static InputSettings.EditorInputBehaviorInPlayMode previousInput;
        static InputSettings.UpdateMode previousMode;
        static bool loggedError;

        static void Check(bool ok,string name)
        {
            if(!ok) throw new InvalidOperationException("PC4 FAIL "+name);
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
                    Input(Key.J);
                    Check(p.English && p.PanelOpen && p.Campaign!=null && p.Campaign.Region==0,"family");
                    atTick=w.Zone.Tick;
                    phase++;
                    return;
                }
                if(w.Zone.Tick<atTick+5) return;
                Check(p.PanelOpen && w.Zone.Tick>atTick,"clock during dialogue");
                if(phase==2)
                {
                    var siblings=WithHeir(Married());
                    foreach(string name in new[]{"Alva","Lea"})
                        Check(siblings.WelcomeChild(siblings.World.LeaderId,name,true),"add "+name);
                    p.SendMessage("Commit",siblings);
                    void PressKey(Key key)
                    {
                        InputSystem.Update();
                        InputState.Change(keyboard,new KeyboardState(key));
                        keyboard.MakeCurrent();
                        p.SendMessage("InputFrame",.05f);
                        InputSystem.Update();
                        InputState.Change(keyboard,new KeyboardState());
                        p.SendMessage("InputFrame",.01f);
                    }
                    PressKey(Key.J);
                    p.SendMessage("EditChildName");
                    foreach(char letter in "Julika") keyboard.OnTextInput(letter);
                    PressKey(Key.J);
                    PressKey(Key.K);
                    PressKey(Key.L);
                    p.SendMessage("ConfirmChild");
                    Check(p.English && p.Campaign.Children.Count==4 && p.Campaign.Children[3].name=="Julika",
                        "custom child name, no hotkeys");
                    PressKey(Key.K);
                    Check(p.ViewingTree && GameObject.Find("Child Lea")!=null,"K opens tree and sibling exists");
                    atTick=p.World.Zone.Tick;
                    phase++;
                    return;
                }
                Check(p.ViewingTree && p.Campaign.Children.Count==4,"tree during active simulation");
                p.SendMessage("OnApplicationFocus",false);
                var store=new DynastySave(Application.persistentDataPath,p.StorageOverride,new UnityJsonSerializer(),Catalog(),Rules());
                var restored=store.Load(out var snapshot);
                Check(snapshot.english && restored.World.Zone.Tick==w.Zone.Tick && restored.Children.Count==4 &&
                    JsonUtility.ToJson(w.People)==JsonUtility.ToJson(restored.World.People),"focus snapshot");
                p.SendMessage("OnApplicationFocus",true);
                p.SendMessage("InputFrame",.01f);
                var fatal=Encounter(WithHeir(Married()));
                p.SendMessage("Commit",fatal);
                Check(GameObject.Find("Heir Eno")!=null,"heir in village");
                p.SendMessage("InputFrame",.11f);
                Check(p.World.People.leaderName=="Eno" && p.Campaign.Generation==2 &&
                    GameObject.Find("Heir Eno")==null && !p.PanelOpen,"take control in scene");
                var death=Encounter(Married());
                p.SendMessage("Commit",death);
                p.SendMessage("InputFrame",.11f);
                Check(p.PanelOpen && p.World.Health==0,"death panel");
                p.SendMessage("Begin");
                Check(!p.PanelOpen && p.World.People.attempt==2,"restart in scene");
                var nile=Journey();
                p.SendMessage("Commit",nile);
                Check(GameObject.Find("Nile")!=null && GameObject.Find("Family Ari")!=null &&
                    p.PanelOpen && p.Campaign.ShowFilm && p.World.People.leaderName=="Eno","Nile family and film");
                p.SendMessage("EndFilm");
                Check(!p.PanelOpen && !store.Load(out _).ShowFilm,"dismissed film persists");
                p.SendMessage("ReplayChronicle");
                Check(p.PanelOpen && !p.Campaign.ShowFilm && Camera.allCamerasCount==1,"read-only chronicle");
                p.SendMessage("EndFilm");
                Check(!p.PanelOpen && p.World.People.leaderName=="Eno","no second handover");
                Preview(Camera.main,"nile");
                Check(!loggedError,"scene errors");
                Debug.Log("PC4 PASS PlayMode 3D studio, family tree, siblings, time, language, focus, succession, retry, Nile elder and film");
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
        internal static void Preview(Camera camera,string title)
        {
            var old=RenderTexture.active;
            bool river=title.StartsWith("PC7-") || title.StartsWith("PC8-") || title.StartsWith("PC9-") || title.StartsWith("PC10-") || title.StartsWith("PC11-") || title.StartsWith("PC12-") || title.StartsWith("PC13-") || title.StartsWith("PC14-") || title.StartsWith("PC15-") || title.StartsWith("PC16-") || title.StartsWith("PC17-");
            int width=river?1280:960,height=width*9/16;
            var target=RenderTexture.GetTemporary(width,height,24);
            var pixels=new Texture2D(width,height,TextureFormat.RGB24,false);
            try
            {
                camera.targetTexture=target;
                camera.Render();
                RenderTexture.active=target;
                pixels.ReadPixels(new Rect(0,0,width,height),0,0);
                System.IO.File.WriteAllBytes("Logs/"+(title.StartsWith("PC6-") || river?"":"PC4-")+title+".png",pixels.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture=null;
                RenderTexture.active=old;
                RenderTexture.ReleaseTemporary(target);
                UnityEngine.Object.Destroy(pixels);
            }
        }


        static CampaignCatalog Catalog()=>ValleyFront.ReadCatalog();
        static ZoneRules Rules()=>ValleyFront.LoadRules(true);
        static Dynasty Restore(DynastyState s)=>new Dynasty(Catalog(),Rules(),s);
        internal static Dynasty Start()
        {
            var w=new FrontRun(Rules(),0,0);
            w.CreatePeople(new PeopleState{profileName="Test",leaderName="Ari",look=new LeaderLook(),
                home=RiverScenario.Pfyn,rival=RiverScenario.Cortaillod});
            return new Dynasty(Catalog(),Rules(),w);
        }

        internal static Dynasty Married()
        {
            var d=Start();
            var w=d.World;
            foreach(var c in w.Zone.Civilians)
                if(c.Owner==FactionId.Player) w.Command(new ZoneCommand{Kind=ZoneCommandKind.AssignWorker,EntityId=c.Id,ResourceIndex=1});
            for(int i=0;i<12;i++) d.Step(0,100);
            int resident=w.Zone.Civilians[2].Id,store=w.Zone.PrimaryStoreOf(FactionId.Player).Id;
            foreach(var action in new[]{VillageAction.Meet,VillageAction.CollectTimber,VillageAction.HandOver,
                VillageAction.BuildBench,VillageAction.Propose,VillageAction.Confirm})
                Check(w.Village(action,action==VillageAction.CollectTimber || action==VillageAction.BuildBench?store:resident)==ZoneResult.Ok,"courtship "+action);
            return d;
        }

        internal static Dynasty WithHeir(Dynasty d)
        {
            int who=d.World.LeaderId;
            Check(!d.WelcomeChild(who-1,"Eno",false) && !d.WelcomeChild(who,"",false) &&
                d.WelcomeChild(who,"Eno",false) && d.Growing && !d.WelcomeChild(who,"eno",true),"unique child");
            return Restore(d.Export());
        }

        // Outcome fixture for exhaustive gate and transaction cases. PC-2 covers the live battle.
        internal static Dynasty Won(Dynasty d,bool research=true)
        {
            var s=d.Export();
            var z=s.active.zone;
            z.outcome=1;
            z.outcomeTick=z.tick;
            z.outcomeTriggeredCount=1;
            if(research) z.factions[0].research.completedTechIds=new[]{"fire","stone_tools"};
            return Restore(s);
        }

        internal static Dynasty Journey()
        {
            var d=Won(WithHeir(Married()));
            int partner=d.World.ResidentKey(d.World.Companion);
            var trip=d.Plan();
            trip.goods[0]=2;
            var high=d.PrepareTravel(trip,0,0);
            Check(high!=null && high.Region==1 && high.World.ResidentKey(high.World.Companion)==partner &&
                high.Heir.id==d.Heir.id && high.World.LeaderId==d.World.LeaderId,"household moves once");
            high=Won(high,false);
            Check(high.HasTech("stone_tools") && high.Gate()==TravelStatus.Ready,"inherited research");
            var nile=high.PrepareTravel(high.Plan(),0,0);
            Check(nile!=null && nile.Region==2 && nile.Generation==2 && nile.Heir==null &&
                nile.World.LeaderId==high.Heir.id && nile.World.People.look.iris==4 && nile.World.People.leaderName=="Eno" &&
                nile.World.Camp.Stock[4]==12 && nile.World.Camp.Stock[5]==6 && nile.ShowFilm,"bronze handover");
            Check(nile.PrepareTravel(high.Plan(),0,0)==null && nile.History.Count==1,"no duplicate advance");
            Check(nile.Elder.timeJump && nile.Elder.before==high.World.LeaderId && nile.Elder.from=="Ari" &&
                JsonUtility.ToJson(nile.Elder.appearance)==JsonUtility.ToJson(high.World.People.look) &&
                nile.World.Zone.ActiveCivilianCount(FactionId.Player)==3,"same elder without extra workers");
            return nile;
        }

        [MenuItem("LUMEN/Test PC-4 River Dynasty")]
        public static void RunDomainTests()
        {
            NileSourceTests.Run(Journey());
            TestLiveRoute();
            TestDeath();
            TestRetry();
            TestChildhood();
            TestFamilySave();
            var d=Married();
            Check(d.Gate()==TravelStatus.NeedVictory && d.PrepareTravel(d.Plan(),0,0)==null,"no skipping battle");
            var first=Won(d,false);
            var trip=first.Plan();
            trip.goods[0]=int.MaxValue;
            Check(first.PrepareTravel(trip,0,0)==null,"excess cargo");
            trip.goods[0]=1;
            int stock=first.World.Camp.Stock[0];
            var high=first.PrepareTravel(trip,0,0);
            Check(high.Road.Stock(0,0)==stock-1 && first.World.Camp.Stock[0]==stock && high.World.Camp.ExternalReceived[0]==1,"one debit");
            TestRouteCapacity(high);
            Check(Won(high,false).Gate()==TravelStatus.NeedResearch,"missing key tech");
            Check(Won(high).Gate()==TravelStatus.NeedHeir,"missing heir");
            var disk=new InMemorySaveStorage();
            string legacy=Path.Combine("profile","lumen_pc3.1");
            disk.SetRaw(legacy,"keep");
            var save=new DynastySave("profile",disk,new UnityJsonSerializer(),Catalog(),Rules());
            save.Write(first,30,7,true);
            disk.NextFault=WriteFaultMode.FailDuringReplace;
            try { save.Write(high,30,7,true); Check(false,"write fault"); } catch(IOException) { }
            var back=save.Load(out _);
            Check(back.Region==0 && back.World.Camp.Stock[0]==stock,"failed departure rolls back");
            save.Write(high,30,7,true);
            var restored=save.Load(out _);
            Check(restored.Region==1 && restored.Road.Count==1,"departed");
            for(int i=0;i<300;i++) { high.Step(); restored.Step(); }
            Check(JsonUtility.ToJson(high.Export())==JsonUtility.ToJson(restored.Export()),"deterministic legacy");
            Check(high.World.Camp.ExternalReceived[0]>1,"surplus delivery");
            var n=Journey();
            save.Write(n,27,9,false);
            var reloaded=save.Load(out _);
            Check(reloaded.ShowFilm && reloaded.World.LeaderId==n.World.LeaderId && reloaded.Road.Count==2,"reload Nile");
            disk.SetRaw(Path.Combine("profile","lumen_pc4.1"),"{}");
            Check(save.Load(out _).Region==1 && disk.ReadAllText(legacy)=="keep","backup and legacy isolation");
            var invalid=n.Export();
            invalid.family.history[0].after=invalid.family.history[0].before;
            try { Restore(invalid); Check(false,"self-cycle"); } catch(ArgumentException) { }
            Debug.Log("PC4 PASS expedition, gate, transfer, legacy, Nile, crash recovery and isolation");
        }

        static void TestLiveRoute()
        {
            var d=Start();
            var copy=d.Export();
            copy.entry.health=0;
            Check(d.Export().entry.health>0,"checkpoint isolated from caller");
            for(int region=0;region<2;region++)
            {
                var w=d.World;
                void Steps(int count,int x=0,int z=0) { for(int i=0;i<count;i++) d.Step(x,z); }
                int barracks=ZoneSimulation.Id(5,1);
                Check(w.Command(new ZoneCommand{Kind=ZoneCommandKind.Build,Cell=ZoneSimulation.Id(5,3),
                    BuildingKind=BuildingKind.Workshop})==ZoneResult.Ok,"live workshop");
                Check(w.Command(new ZoneCommand{Kind=ZoneCommandKind.Build,Cell=barracks,
                    BuildingKind=BuildingKind.Barracks})==ZoneResult.Ok,"live barracks "+region);
                var train=new ZoneCommand{Kind=ZoneCommandKind.TrainUnit,EntityId=w.Zone.BuildingAt(barracks).Id};
                for(int i=0;i<500 && w.Zone.ActiveFighterCount(FactionId.Player)<2;i++) { w.Command(train); d.Step(); }
                int[] ids=w.Zone.Fighters.Where(u=>u.Owner==FactionId.Player).Select(u=>u.Id).ToArray();
                Check(ids.Length>=2,"live training "+region);
                w.Command(new ZoneCommand{Kind=ZoneCommandKind.SetFormation,UnitIds=ids,Formation=(FormationType)3});
                Steps(88,100);
                Steps(46,0,100);
                Check(w.Command(new ZoneCommand{Kind=ZoneCommandKind.MoveUnits,Cell=ZoneSimulation.Id(18,8),
                    UnitIds=ids})==ZoneResult.Ok,"live order "+region);
                Steps(350);
                Check(w.Peaceful && w.Camp.BuildingsCaptured>0,"live conquest "+region);
                if(region==0)
                {
                    foreach(string tech in new[]{"fire","stone_tools"})
                    {
                        for(int i=0;i<500 && !d.HasTech(tech);i++)
                        {
                            w.Command(new ZoneCommand{Kind=ZoneCommandKind.StartResearch,TechId=tech});
                            d.Step();
                        }
                        Check(d.HasTech(tech),"live research "+tech);
                    }
                    var trip=d.Plan();
                    for(int i=0;i<500 && w.Camp.Free(0)<2;i++) d.Step();
                    trip.goods[0]=2;
                    Check(d.CheckTravel(trip)==TravelStatus.Ready,"manifest "+d.CheckTravel(trip)+" free wood "+w.Camp.Free(0)+" training "+w.Zone.TrainingFighterCount(FactionId.Player));
                    d=d.PrepareTravel(trip,0,0);
                    Check(d!=null && d.Region==1,"live departure");
                }
            }
            Check(d.Gate()==TravelStatus.NeedHeir,"live gate");
            Debug.Log("PC4 PASS two live victories, research after victory and missing heir gate");
        }

        static void TestFamilySave()
        {
            var disk=new InMemorySaveStorage();
            var save=new DynastySave("tree",disk,new UnityJsonSerializer(),Catalog(),Rules());
            var old=Journey().Export();
            foreach(var family in new[]{old.family,old.entryFamily})
            {
                family.history[0].children=null;
                family.history[0].partner=null;
            }
            var record=new FrontRecord{schema=1,generation=1,content="pc4-1/"+Catalog().Data.contentVersion+"/"+Rules().contentVersion,
                payload=JsonUtility.ToJson(new DynastySnapshot{campaign=old})};
            record.checksum=SaveManager.ComputeFnv1a64Hex("1|1|"+record.content+"|"+record.payload);
            string path=Path.Combine("tree","lumen_pc4.1");
            string raw=JsonUtility.ToJson(record);
            disk.SetRaw(path,raw);
            var migrated=save.Load(out _);
            Check(migrated.History[0].children.Single().id==migrated.World.LeaderId &&
                migrated.Export().entryFamily.history[0].children.Single().name=="Eno","legacy tree");
            save.Write(migrated,0,9,false);
            Check(disk.ReadAllText(path)==raw && save.Load(out _).History[0].children.Length==1,"migration preserves original slot");
            var d=WithHeir(Married());
            foreach(string name in new[]{"Alva","Lea","Sami","Robin"})
                Check(d.WelcomeChild(d.World.LeaderId,name,true),"sibling "+name);
            save.Write(d,0,9,false);
            var restored=save.Load(out _);
            Check(restored.Children.Count==5 && restored.Children.Select(c=>c.id).Distinct().Count()==5 &&
                restored.Children.Select(c=>c.cell).Distinct().Count()==5 &&
                restored.World.Zone.ActiveCivilianCount(FactionId.Player)==3,"siblings after load");
            var invalid=restored.Export();
            invalid.family.heirs[1].id=invalid.family.heirs[0].id;
            try { Restore(invalid); Check(false,"duplicate child"); } catch(ArgumentException) { }
            Check(restored.Children[0].id!=restored.Children[1].id,"tree copy");
            var first=Won(restored);
            var high=Won(first.PrepareTravel(first.Plan(),0,0));
            Check(high.Children.Count==5 && high.Children.Select(c=>c.id).SequenceEqual(first.Children.Select(c=>c.id)),
                "all children travel to highland");
            string partner=high.World.Person(high.World.Companion).Name;
            var nile=high.PrepareTravel(high.Plan(),0,0);
            save.Write(nile,0,9,false);
            var persisted=save.Load(out _);
            Check(persisted.Children.Count==0 && persisted.History.Single().children.Length==5 &&
                persisted.History[0].partner==partner && persisted.World.LeaderId==high.Heir.id &&
                persisted.History[0].children[4].name=="Robin","all siblings and both parents survive epoch transfer");
            Debug.Log("PC4 PASS five children, independent IDs, positions, snapshot validation and old save migration");
        }

        static void TestChildhood()
        {
            var start=Start();
            Check(!start.WelcomeChild(start.World.LeaderId,"Eno",false),"marriage required");
            var d=Won(WithHeir(Married()));
            for(int i=1;i<Dynasty.ChildhoodSeconds*d.World.Zone.Rules.tickHz;i++) d.Step();
            Check(d.Growing,"still young");
            d=Restore(d.Export());
            d.Step();
            Check(!d.Growing && d.Heir.name=="Eno","adulthood");
            var high=Won(d.PrepareTravel(d.Plan(),0,0));
            var nile=high.PrepareTravel(high.Plan(),0,0);
            Check(!nile.Elder.timeJump && nile.World.LeaderId==d.Heir.id,"regular transition");

            var second=WithHeir(Married());
            Check(second.WelcomeChild(second.World.LeaderId,"Mara",true),"sibling of next leader");
            int brotherOrSister=second.Children[1].id;
            second=Encounter(second);
            Check(second.Step() && second.History[0].timeJump,"early succession");
            var data=second.Export();
            data.active.x=900;
            data.active.z=600;
            second=Restore(data);
            var w=second.World;
            int resident=w.Zone.Civilians.First(c=>w.WithinReach(c.Id) && !w.IsRelative(c.Id)).Id;
            int store=w.Zone.PrimaryStoreOf(FactionId.Player).Id;
            foreach(var action in new[]{VillageAction.Meet,VillageAction.CollectTimber,VillageAction.HandOver,
                VillageAction.BuildBench,VillageAction.Propose,VillageAction.Confirm})
                Check(w.Village(action,action==VillageAction.CollectTimber || action==VillageAction.BuildBench?store:resident)==ZoneResult.Ok,"second courtship "+action);
            Check(second.WelcomeChild(w.LeaderId,"Alva",true),"next child");
            Check(second.Heir.id>brotherOrSister && second.History[0].children[1].id==brotherOrSister,
                "no ID reuse for next generation");
            second=Encounter(second);
            Check(second.Step() && second.Generation==3 && second.World.People.leaderName=="Alva" &&
                second.World.People.look.female && second.Region==0 && Restore(second.Export()).History.Count==2,
                "third generation in one zone");
            Debug.Log("PC4 PASS childhood, normal adulthood, early succession and third generation");
        }

        static void TestRetry()
        {
            var first=Won(Married());
            var trip=first.Plan();
            trip.goods[0]=1;
            var high=first.PrepareTravel(trip,0,0);
            int wood=high.World.Camp.Stock[0];
            for(int i=0;i<480 && (high.World.Camp.ExternalReceived[0]<=1 || high.Road.Pending==0);i++) high.Step();
            Check(high.World.Camp.ExternalReceived[0]>1 && high.Road.Pending==1,"received and pending imports");
            high=Encounter(high);
            Check(!high.Step() && high.World.Health==0 && high.World.Defeats==0,"death without successor");
            var road=JsonUtility.ToJson(high.Road.Export());
            Check(high.PrepareRetry(RiverScenario.Egypt,0,0)==null &&
                high.PrepareRetry(RiverScenario.Pfyn,DifficultyLevel.Normal,0)==null,"no illegal switch");
            var retry=high.PrepareRetry(RiverScenario.Cortaillod,0,0);
            Check(retry!=null && retry.World.People.home==RiverScenario.Cortaillod && retry.World.People.attempt==2 &&
                retry.World.Zone.Tick==0 && retry.World.Camp.Stock[0]==wood && retry.World.Camp.ExternalReceived[0]==1 &&
                retry.World.Bond==BondStage.Married && retry.HasTech("stone_tools") &&
                JsonUtility.ToJson(retry.Road.Export())==road && retry.PrepareRetry(RiverScenario.Pfyn,0,0)==null,
                "local retry, one expedition, no redelivery, preserved legacy and shipments");
            retry.Road.SetExports(0,false);
            for(int i=0;i<65;i++) retry.Step();
            Check(retry.Road.Pending==0,"finish pending shipment");
            var nile=Journey();
            nile.DismissFilm();
            for(int i=0;i<12;i++) nile.Step();
            nile=Encounter(nile);
            nile.Step();
            Check(nile.World.Health==0,"Nile encounter "+nile.World.Health);
            Check(nile.PrepareRetry(RiverScenario.Pfyn,0,0)==null,"no Pfyn in Nile");
            var again=nile.PrepareRetry(RiverScenario.Egypt,0,0);
            Check(again.Region==2 && !again.ShowFilm && again.World.LeaderId==nile.World.LeaderId &&
                again.Generation==2 && again.Road.Count==2,"no repeated epoch handover");
            var lost=Start();
            for(int i=0;i<6000 && !lost.World.Ended;i++) lost.Step();
            Check(lost.World.Defeats==1 && lost.World.Health>0,"military loss");
            var next=lost.PrepareRetry(RiverScenario.Pfyn,DifficultyLevel.Normal,AiPersonality.Tactician);
            Check(next.World.Defeats==1 && next.World.LastDefeatTick==lost.World.Zone.Tick &&
                next.World.Zone.Difficulty==DifficultyLevel.Normal && next.World.Zone.EnemyPersonality==AiPersonality.Tactician,
                "new selection and defeat history");
            Debug.Log("PC4 PASS death without heir, regional retry, retained settlements, pending delivery, defeat selection");
        }

        static void TestRouteCapacity(Dynasty high)
        {
            var s=high.Export();
            var source=s.road.settlements[0];
            source.stock[0]=14;
            source.depositRemaining[0]=0;
            var dst=s.active.zone.factions[0];
            dst.stock[0]=24;
            int prior=dst.externalReceived[0];
            var d=Restore(s);
            while(d.Road.Clock<120) d.Step();
            int sent=d.Road.Export().settlements[0].totalExported[0];
            Check(d.Road.Pending==1 && sent==4 && d.World.Camp.ExternalReceived[0]==prior &&
                d.Road.Stock(0,0)>=d.Road.Reserve(0),"backpressure and reserve");
            d.Road.SetExports(0,false);
            var saved=d.Export();
            saved.active.zone.factions[0].stock[0]-=sent;
            d=Restore(saved);
            d.Step();
            Check(d.World.Camp.ExternalReceived[0]==prior+sent,"pending delivery after load");
            for(int i=0;i<60;i++) d.Step();
            Check(d.World.Camp.ExternalReceived[0]==prior+sent && !d.Road.Exports(0),"shipment only once");
            Debug.Log("PC4 PASS full store, delayed shipment, save and no repeat");
        }

        internal static Dynasty Encounter(Dynasty game)
        {
            var zone=game.World.Zone;
            if(zone.Fighters.Count==0)
                zone.CreditExternalDelivery(FactionId.Enemy,new int[4],0,1,0);
            var state=game.Export();
            var s=state.active;
            s.health=1;
            s.x=3600;
            s.z=1200;
            var foe=s.zone.fighters.First(u=>u.owner==(int)FactionId.Enemy);
            foe.cell=foe.from=foe.targetCell=ZoneSimulation.Id(13,4);
            foe.order=(int)UnitOrder.Defend;
            foe.attackCooldown=0;
            return Restore(state);
        }

        static void TestDeath()
        {
            var d=WithHeir(Married());
            int spouse=d.World.Companion,heir=d.Heir.id,cell=d.Heir.cell;
            var w=d.World;
            Check(w.Command(new ZoneCommand{Kind=ZoneCommandKind.StartResearch,TechId="fire"})==ZoneResult.Ok,"begin research");
            var data=d.Export();
            data.active.load=0;
            data.active.zone.factions[0].stock[0]--;
            data.active.zone.factions[0].incoming[0]++;
            d=Encounter(Restore(data));
            int tick=d.World.Zone.Tick;
            int wood=d.World.Camp.Stock[0];
            var disk=new InMemorySaveStorage();
            var save=new DynastySave("test",disk,new UnityJsonSerializer(),Catalog(),Rules());
            save.Write(d,0,9,false);
            Check(d.Step(),"automatic handover");
            Check(d.Generation==2 && d.Region==0 && d.World.LeaderId==heir && d.World.Cell==cell &&
                d.World.Zone.Tick==tick+1 && d.World.Camp.Research.ActiveProgressTicks==1 &&
                d.World.Camp.Stock[0]==wood && d.World.Zone.Buildings.Count==data.active.zone.buildings.Length,
                "existing heir, retained position, buildings, research, materials");
            Check(d.World.IsRelative(spouse) && d.World.Village(VillageAction.Meet,spouse)!=ZoneResult.Ok,"parent excluded");
            Check(d.Parcels.Count==1 && !d.RecoverParcel(d.Parcels[0].owner),"cargo not teleported");
            disk.NextFault=WriteFaultMode.FailDuringReplace;
            try { save.Write(d,0,9,false); Check(false,"interrupted handover"); } catch(IOException) { }
            var old=save.Load(out _);
            Check(old.Generation==1 && old.Heir.id==heir && old.Step() &&
                JsonUtility.ToJson(old.Export())==JsonUtility.ToJson(d.Export()),"atomic handover after crash");
            save.Write(old,0,9,false);
            var restored=save.Load(out _);
            Check(restored.History.Count==1 && restored.Heir==null && restored.Generation==2,"no duplicate handover");
            data=restored.Export();
            data.active.x=3600;
            data.active.z=1200;
            restored=Restore(data);
            int owner=restored.Parcels[0].owner;
            Check(restored.RecoverParcel(owner) && restored.World.Load==0 && !restored.RecoverParcel(owner),"recover only once");
            Debug.Log("PC4 PASS lethal hit, automatic succession, same zone, parcel and interrupted handover");
        }

        public static void RunAll()=>Run(false);
        public static void RunNileAndBuild()=>Run(true);
        static void Run(bool nileBuild)
        {
            try
            {
                RunDomainTests();
                RiverPeopleTests.RunDomainTests();
                ValleyFrontTests.RunDomainTests();
                RiverCampTests.RunDomainTests();
                ZoneM2Tests.RunDomainTests();
                ZoneM3Tests.RunDomainTests();
                ZoneM4Tests.RunDomainTests();
                ZoneM5Tests.RunDomainTests();
                ZoneM6Tests.RunDomainTests();
                ZoneM7Tests.RunDomainTests();
                Debug.Log("PC4 PASS M2-M7 domain regressions");
                if(nileBuild)
                {
                    RiverAllianceTests.CheckAll();
                    BuildWindows("Builds/Windows-M6-Solo/LUMEN.exe");
                    RiverAllianceTests.BuildPlayerAt("Builds/Windows-M6-Koop/LUMEN.exe");
                }
                EditorSceneManager.OpenScene(Scene);
                SessionState.SetBool(PlayKey+"OK",false);
                SessionState.SetBool(PlayKey,true);
                EditorApplication.delayCall+=EditorApplication.EnterPlaymode;
            }
            catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        [MenuItem("LUMEN/Build PC-4 Windows x64")]
        public static void BuildWindows()=>BuildWindows("Builds/Windows-PC4/LUMEN.exe");
        static void BuildWindows(string path)
        {
            if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.StandaloneWindows64)
                throw new InvalidOperationException("Select Windows x64");
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes=new[]{Scene},target=BuildTarget.StandaloneWindows64,locationPathName=path
            });
            Check(report.summary.result==UnityEditor.Build.Reporting.BuildResult.Succeeded && File.Exists(path),"build");
            Debug.Log("LUMEN Win PC4 "+path);
        }
    }
}
