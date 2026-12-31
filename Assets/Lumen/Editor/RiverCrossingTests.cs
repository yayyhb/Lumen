using System;
using System.IO;
using System.Linq;
using Lumen.Simulation;
using Lumen.Campaign;
using Lumen.Persistence;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using static Lumen.Simulation.ZoneSimulation;

namespace Lumen.Editor
{
    [InitializeOnLoad]
    public static partial class RiverCrossingTests
    {
        const string Scene="Assets/Scenes/RiverCrossingPC6.unity",Key="Lumen.PC6.Test";
        static void Check(bool ok,string reason)
        {
            if(!ok) throw new InvalidOperationException("PC6 FAIL "+reason);
        }

        static Dynasty Start(ulong seed=42,int key=0)
        {
            var rules=ValleyFront.CrossingRules();
            var run=new FrontRun(rules,0,0,seed,key);
            run.CreatePeople(new PeopleState{profileName="Test",leaderName="Ari",look=new LeaderLook(),
                home=RiverScenario.Pfyn,rival=RiverScenario.Cortaillod});
            return new Dynasty(ValleyFront.ReadCatalog(),rules,run);
        }

        static void WalkRoad(Dynasty game,Action onReturn=null)
        {
            var run=game.World;
            Check(run.BuildRoad(0,300)==ZoneResult.TechLocked,"road research");
            foreach(string tech in new[]{"fire","stone_tools"})
            {
                Check(run.Command(new ZoneCommand{Kind=ZoneCommandKind.StartResearch,TechId=tech})==ZoneResult.Ok,"research "+tech);
                for(int i=0;i<60;i++) game.Step(0,0);
            }
            Check(run.CheckRoad(0,300)==ZoneResult.BadSite,"no road through meadow");
            for(int n=0;n<5;n++)
            {
                for(int i=0;i<22;i++) game.Step(0,100);
                for(int i=0;i<22;i++) game.Step(0,-100);
                onReturn?.Invoke();
            }
        }

        static void TestRoad(DynastySave save)
        {
            var game=Start();
            var run=game.World;
            var zone=run.Zone;
            Check(zone.RiverStep(FactionId.Player,Id(4,1),Id(6,1))==Id(5,0),"open diagonal");
            Check(zone.RiverStep(FactionId.Player,Id(3,2),Id(4,3))!=Id(4,3),"avoid store corner");
            var old=zone.ExportSnapshot();
            var mask=new byte[Footpaths.Width*Footpaths.Height];
            mask[0]=255;
            old.trailGrid=Convert.ToBase64String(mask)+Convert.ToBase64String(mask);
            Check(RestoreFromSnapshot(zone.Rules,old).Trails.At(-149,-149)==254,"legacy trail migration");
            WalkRoad(game);
            int wood=run.Camp.Free(0),stone=run.Camp.Free(1);
            Check(run.BuildRoad(0,301)==ZoneResult.Invalid && run.CheckRoad(0,300)==ZoneResult.Ok,"road preview");
            Check(run.BuildRoad(0,300)==ZoneResult.Ok && run.BuildRoad(0,300)==ZoneResult.Occupied,"single order");
            Check(run.Camp.Free(0)==wood-1 && run.Camp.Free(1)==stone-1,"single debit");
            save.Write(game,0,9,false);
            var restored=save.Load(out _);
            Check(restored.World.Zone.ComputeStateHash()==zone.ComputeStateHash(),"road save");
            // The route north now carries village traffic. Walk a separate spur for regrowth.
            for(int i=0;i<14;i++) game.Step(100,0);
            int original=zone.Trails.At(1710,70);
            for(int i=0;i<600;i++) zone.Advance();
            Check(zone.Trails.At(1200,220)==Footpaths.Road && original>0 &&
                zone.Trails.At(1710,70)<original,"persistent road and regrowth");
            Debug.Log("PC6 PASS roads, migration, cost, regrowth, diagonal and corner");
        }

        static ZoneCommand Priority(CivilianEntity c,int item)=>new ZoneCommand{
            Kind=ZoneCommandKind.AssignWorker,EntityId=c.Id,ResourceIndex=item};

        static void TestVillage(DynastySave save)
        {
            var start=Start();
            var data=start.Export();
            // Isolate PC-8 routines from new arrivals. Add two adults on an old-style hut.
            var prior=OldVillage();
            var z=data.active.zone;
            z.buildings=z.buildings.Append(prior.buildings.Last()).ToArray();
            z.civilians=z.civilians.Concat(prior.civilians.Skip(6)).ToArray();
            z.nextEntityId=prior.nextEntityId;
            foreach(var b in z.buildings) b.nextResidentTick=b.placesLeft=0;
            foreach(var c in z.civilians.Skip(6)) c.homeId=z.buildings.Last().id;
            z.factions[0].stock[0]=start.World.Zone.CapacityOf(FactionId.Player);
            var game=new Dynasty(ValleyFront.ReadCatalog(),ValleyFront.CrossingRules(),data);
            var zone=game.World.Zone;
            var own=zone.Civilians.Where(c=>c.Owner==FactionId.Player).ToArray();
            Check(own.Length==5 && own.All(c=>zone.HomeOf(c)!=null),"PC9 existing housing");
            foreach(var c in own) Check(game.World.Command(Priority(c,0))==ZoneResult.Ok,"PC8 priority");
            int span=ZoneSimulation.PeriodSeconds*zone.Rules.tickHz;
            void Until(int tick)
            {
                while(zone.Tick<tick && !game.World.Ended) game.Step();
                Check(zone.Tick==tick,"PC8 clock");
            }
            Until(span+1);
            save.Write(game,0,9,false);
            var copy=save.Load(out _);
            for(int i=0;i<32;i++) { copy.Step(); game.Step(); }
            Check(zone.ComputeStateHash()==copy.World.Zone.ComputeStateHash() &&
                own.All(c=>zone.ActivityOf(c)==VillageActivity.Talking && zone.ConversationPartner(c)!=c),"PC8 conversation and reload");
            Until(span*2+30);
            Check(own.All(c=>zone.ActivityOf(c)==VillageActivity.Resting),"PC8 rest");
            Check(own.All(c=>c.Cargo(0)==0 && c.Cargo(1)==0 && c.Cargo(2)==0) &&
                game.World.Camp.Incoming.All(x=>x==0) && game.World.Camp.Reserved.All(x=>x==0),"PC8 no idle cargo");
            var resuming=own[0];
            Check(game.World.Command(Priority(resuming,1))==ZoneResult.Ok,"PC8 new job");
            game.Step();
            Check(resuming.Task==CivilianJob.Out && game.World.Camp.Incoming[1]==1,"PC8 immediate work");
            int stone=game.World.Camp.Stock[1];
            Check(game.World.Command(Priority(resuming,0))==ZoneResult.Ok,"PC8 change while delivering");
            Until(span*3+45);
            Check(game.World.Camp.Stock[1]==stone+1 && game.World.Camp.Incoming[1]==0,
                "PC8 complete reserved job once");
            Check(own.All(c=>zone.ActivityOf(c)==VillageActivity.AtHome),"PC9 return to huts");
            Check(zone.Faction(FactionId.Enemy).CommandsExecuted>0,"PC8 AI still active");
            Debug.Log("PC8 PASS five residents, conversation, save, rest, work priority, cargo, homes and AI");
        }

        static ZoneSimulationDto OldVillage()
        {
            var run=Start().World;
            for(int i=0;i<5;i++) run.Zone.Advance();
            var old=run.Zone.ExportSnapshot();
            old.householdVersion=0;
            old.constructionVersion=0;
            old.buildings=old.buildings.Where(b=>b.kind!=(int)BuildingKind.Home).Append(new BuildingDto{
                id=old.nextEntityId++,cell=Id(5,1),kind=(int)BuildingKind.Home,workerId=-1}).ToArray();
            foreach(var c in old.civilians) c.homeId=0;
            var hut=old.buildings.Last();
            hut.nextResidentTick=hut.placesLeft=0;
            // PC-8 created both adults immediately after the new building.
            int door=DoorOf(hut.cell);
            foreach(int id in new[]{hut.id+1,hut.id+2})
            {
                old.civilians=old.civilians.Append(new CivilianDto{id=id,cell=door,from=door,target=door,
                    item=-1,targetBuildingId=-1,targetDepositCell=-1,preferredResource=-1}).ToArray();
                old.nextEntityId=id+1;
            }
            return old;
        }

        static void TestHousing()
        {
            var rules=ValleyFront.CrossingRules();
            var old=OldVillage();
            var occupied=RestoreFromSnapshot(rules,old,leaderCell:Id(1,3));
            Check(occupied.IsPlotFree(Id(1,3)) && occupied.Civilians.All(c=>occupied.HomeOf(c)!=null),
                "PC9 migration keeps leader location clear");
            var migrated=RestoreFromSnapshot(rules,old);
            var current=migrated.ExportSnapshot();
            var hut=current.buildings.Single(b=>b.cell==Id(5,1));
            Check(current.householdVersion==1 && current.civilians.Count(c=>c.homeId==hut.id)==2 &&
                current.civilians.All(c=>c.homeId!=0 && c.partnerId==0 && !c.dependent) &&
                current.civilians.Length==old.civilians.Length && current.civilians[0].task==old.civilians[0].task &&
                current.factions[0].incoming.SequenceEqual(old.factions[0].incoming),"PC9 legacy households and reservations");
            var copy=RestoreFromSnapshot(rules,current);
            void Reject(string reason)
            {
                try { RestoreFromSnapshot(rules,current); }
                catch(ArgumentException) { return; }
                throw new InvalidOperationException("PC9 accepted "+reason);
            }
            int own=current.civilians[0].homeId;
            current.civilians[0].homeId=hut.id;
            Reject("overfilled hut");
            current.civilians[0].homeId=own;
            current.civilians[1].homeId=hut.id;
            Reject("opposing owner");
            current.civilians[1].homeId=copy.Civilians[1].HomeId;
            current.householdVersion=99;
            Reject("unknown household version");
            for(int i=0;i<90;i++) { copy.Advance(); migrated.Advance(); }
            Check(copy.ComputeStateHash()==migrated.ComputeStateHash(),"PC9 continued work after migration");
            Debug.Log("PC9 PASS PC8 housing migration, capacity, owners, version and continued work");
        }

        static Dynasty Encounter()
        {
            var data=Start().Export();
            var z=data.active.zone;
            z.outcome=(int)ZoneOutcome.Victory;
            z.outcomeTriggeredCount=1;
            z.outcomeTick=0;
            z.rngStateHex="2A";
            z.civilians[0].from=Id(2,2);
            z.civilians[0].travelLeft=1;
            foreach(var home in z.buildings) if(home.nextResidentTick>0) home.nextResidentTick=8;
            var game=new Dynasty(ValleyFront.ReadCatalog(),ValleyFront.CrossingRules(),data);
            game.Step();
            return game;
        }

        static void TestFamilies(DynastySave save)
        {
            var fresh=Start(810923);
            int[] Schedule(Dynasty d)=>d.World.Zone.Buildings.Where(b=>b.NextResidentTick>0)
                .Select(b=>b.NextResidentTick).ToArray();
            var times=Schedule(fresh);
            int period=PeriodSeconds*fresh.World.Zone.Rules.tickHz;
            Check(times.Length==2 && times.All(t=>t>=period && t<=3*period) &&
                !times.SequenceEqual(Schedule(Start())) && times.SequenceEqual(Schedule(Start(810923))),
                "PC9 timing across seeds");
            for(int i=0;i<30;i++) fresh.Step();
            save.Write(fresh,0,9,false);
            var loaded=save.Load(out _);
            Check(loaded.World.Zone.Seed==810923 && times.SequenceEqual(Schedule(loaded)),"PC9 timing across save");
            for(int i=30;i<=times.Max();i++) { fresh.Step(); loaded.Step(); }
            Check(fresh.World.Zone.ComputeStateHash()==loaded.World.Zone.ComputeStateHash(),"PC9 timed arrivals after load");
            Debug.Log("PC9 PASS random timing, repeatability and saved arrivals");
            var game=Encounter();
            var run=game.World;
            var z=run.Zone;
            const FactionId own=FactionId.Player;
            Check(z.AdultCapacity(own)==4 && z.ActiveCivilianCount(own)==3 && z.Children(own)==0 &&
                z.Civilians[0].PartnerId==z.Civilians[2].Id && z.Civilians[2].PartnerId==z.Civilians[0].Id,"PC9 encounter");
            save.Write(game,0,9,false);
            var copy=save.Load(out _);
            while(z.Tick<8) { game.Step(); copy.Step(); }
            Check(z.ComputeStateHash()==copy.World.Zone.ComputeStateHash(),"PC9 pending household");
            var child=z.Civilians.Single(c=>c.Owner==own && c.Dependent);
            Check(z.ActiveCivilianCount(own)==3 && child.ParentA==z.Civilians[0].Id &&
                child.ReservedHomeId!=child.HomeId && child.ReservedHomeId!=0 &&
                run.Command(Priority(child,0))==ZoneResult.Invalid && !child.CanWork && run.Person(child.Id).Age<18,
                "PC9 protected child and separate adult place");
            Check(z.Children(FactionId.Enemy)==0 && z.ActiveCivilianCount(FactionId.Enemy)==4,"PC9 immigration without pair");
            Check(game.Heir==null && run.Bond==BondStage.None,"PC9 no automatic heir");
            var travel=game.Plan();
            travel.extraWorkers=1;
            var highland=game.PrepareTravel(travel,0,0);
            Check(highland!=null && highland.World.People.travellers.Length==1 &&
                highland.World.People.travellers[0].partnerName==run.Person(z.Civilians[2].Id).Name &&
                highland.Road.Workers(0)==2,"PC9 travel preserves partnership and counts only working adults");
            save.Write(highland,0,9,false);
            Check(save.Load(out _).Road.Workers(0)==2,"PC9 legacy count");
            var broken=z.ExportSnapshot();
            var invalid=broken.civilians.Single(c=>c.id==child.Id);
            invalid.reservedHomeId=child.HomeId;
            bool rejected=false;
            try { RestoreFromSnapshot(z.Rules,broken); } catch(ArgumentException) { rejected=true; }
            Check(rejected,"PC9 duplicate reservation");
            invalid.reservedHomeId=child.ReservedHomeId;
            invalid.parentB=child.Id;
            rejected=false;
            try { RestoreFromSnapshot(z.Rules,broken); } catch(ArgumentException) { rejected=true; }
            Check(rejected,"PC9 cyclic ancestry");
            save.Write(game,0,9,true);
            copy=save.Load(out _);
            int reserved=child.ReservedHomeId;
            while(z.Tick<child.BornAt+z.ChildhoodTicks-1) { game.Step(); copy.Step(); }
            Check(!child.CanWork && child.Task==CivilianJob.Idle && z.Children(own)==1,"PC9 full childhood");
            game.Step(); copy.Step();
            Check(z.ComputeStateHash()==copy.World.Zone.ComputeStateHash() && z.ActiveCivilianCount(own)==4 &&
                child.CanWork && child.HomeId==reserved && child.ReservedHomeId==0 && z.Children(own)==0 &&
                run.Command(Priority(child,1))==ZoneResult.Ok,"PC9 adult after three days");
            Debug.Log("PC9 PASS couple, child, arrival, reservation, blocked work, three days and replay");
        }

        [MenuItem("LUMEN/Test PC-14 Food")]
        public static void CheckAll()
        {
            CheckValleys();
            var game=Start();
            var run=game.World;
            var sim=run.Zone;
            Check(sim.MapCells==825 && sim.Sectors.Count==12 && sim.Deposits.Count==36,"map layout");
            Check(sim.Sectors[11].Owner==FactionId.Enemy && sim.AreSectorsAdjacent(5,6) &&
                !sim.AreSectorsAdjacent(3,4) && sim.AreSectorsAdjacent(2,6),"adjacency");
            Check(sim.Deposits.All(d=>sim.IsLandPlot(d.Cell) && RiverMap.Path(DoorOf(d.Cell))),"deposit access");
            Check(!sim.IsPlotFree(Id(3,15)) && !sim.IsPlotFree(Id(7,17)),"no building in water");
            int lanes=0;
            for(int cell=0;cell<sim.MapCells;cell++)
            {
                if(!RiverMap.Path(cell)) continue;
                lanes++;
                int cursor=cell,goal=Id(4,2);
                for(int steps=0;cursor!=goal && steps<80;steps++)
                {
                    int next=sim.RiverStep(FactionId.Player,cursor,goal);
                    Check(RiverMap.Path(next) && next!=cursor && Math.Abs(CellX(cursor)-CellX(next))<=1 &&
                        Math.Abs(CellZ(cursor)-CellZ(next))<=1,"continuous walk");
                    cursor=next;
                }
                Check(cursor==goal,"unreachable cell "+cell);
            }
            foreach(int x in new[]{4,12,20})
            {
                int at=Id(x,13);
                for(int z=14;z<=19;z++)
                {
                    at=sim.RiverStep(FactionId.Player,at,Id(x,19));
                    Check(at==Id(x,z),"bridge "+x);
                }
            }
            Debug.Log("PC6 PASS connected lanes="+lanes+" sectors=12 bridges=3");

            var disk=new InMemorySaveStorage();
            var save=new DynastySave("test",disk,new UnityJsonSerializer(),ValleyFront.ReadCatalog(),ValleyFront.CrossingRules());
            for(int i=0;i<94;i++) game.Step(0,100);
            Check(RiverMap.OnRiver(CellZ(run.Cell)) && run.Visible(Id(4,19)),"crossing in sight");
            int x0=run.X;
            for(int i=0;i<6;i++) game.Step(100,0);
            Check(run.X-x0<=110,"rail");
            save.Write(game,0,9,false);
            var copy=save.Load(out _);
            Check(copy.World.Zone.ComputeStateHash()==sim.ComputeStateHash() && copy.World.Z==run.Z,"bridge save");
            for(int i=0;i<52;i++) { game.Step(0,100); copy.Step(0,100); }
            Check(run.Z>7000 && sim.ComputeStateHash()==copy.World.Zone.ComputeStateHash(),"replay north bank");
            var classic=new DynastySave("test",disk,new UnityJsonSerializer(),ValleyFront.ReadCatalog(),ValleyFront.LoadRules(true));
            Check(classic.Load(out _)==null,"separate PC4 saves");
            for(int i=0;i<23;i++) game.Step(100,0);
            for(int i=0;i<60;i++) game.Step(0,-100);
            Check(run.Z>=5250,"water blocked");
            Debug.Log("PC6 PASS north bank, rail, water, save, replay and PC4 isolation");

            var path=Start();
            var feet=path.World;
            var tracks=feet.Zone.Trails;
            for(int i=0;i<9;i++) path.Step(70,70);
            int first=tracks.At(1375,245);
            Check(first>0 && tracks.At(1200,390)==0,"free diagonal");
            for(int i=0;i<8;i++) path.Step(0,0);
            Check(tracks.At(1375,245)==first,"no idle wear");
            for(int i=0;i<9;i++) path.Step(-70,-70);
            int twice=tracks.At(1375,245);
            Check(twice>first,"more traffic");
            for(int i=0;i<16;i++) path.Step(100,0);
            Check(tracks.At(1770,70)>0,"branch");
            for(int i=0;i<180;i++) path.Step(0,0);
            Check(tracks.At(900,600)>0 && tracks.At(6300,8400)==0,"worker traffic, hidden enemy");
            save.Write(path,0,9,false);
            Check(save.Load(out _).World.Zone.Trails.At(1375,245)==twice,"saved path");
            Debug.Log("PC6 PASS trail diagonal="+first+" repeat="+twice+" idle, branch, workers and fog");
            TestRoad(save);
            TestVillage(save);
            TestHousing();
            TestFamilies(save);
            TestConstruction(save);
            TestWorkplaces(save);
            TestOutposts(save);
            TestHarvest(save);
            TestFood(save);

            var settled=Start().Export();
            settled.active.zone.outcome=1;
            settled.active.zone.outcomeTriggeredCount=1;
            settled.active.zone.outcomeTick=0;
            var valley=new Dynasty(ValleyFront.ReadCatalog(),ValleyFront.CrossingRules(),settled);
            var high=valley.PrepareTravel(valley.Plan(),0,0);
            Check(high!=null && high.Region==1 && high.World.Zone.MapHeight==15 && high.World.Zone.Trails==null,"highland transfer");
            save.Write(high,0,9,true);
            Check(save.Load(out _).Road.Count==1,"legacy");
            Debug.Log("PC6 PASS legacy, no map leakage");
        }

        [MenuItem("LUMEN/Build PC-19 Windows x64")]
        public static void BuildWindows()
        {
            const string path="Builds/Windows-PC19/LUMEN.exe";
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                scenes=new[]{Scene},target=BuildTarget.StandaloneWindows64,locationPathName=path});
            Check(report.summary.result==UnityEditor.Build.Reporting.BuildResult.Succeeded && File.Exists(path),"build");
            Debug.Log("PC19 PASS Windows x64");
        }

        public static void RunAndBuild()
        {
            try
            {
                CheckAll();
                RiverDynastyTests.RunDomainTests();
                RiverAllianceTests.CheckAll();
                ValleyFrontTests.RunDomainTests();
                ZoneM2Tests.RunDomainTests();
                ZoneM5Tests.RunDomainTests();
                ZoneM6Tests.RunDomainTests();
                BuildWindows();
                RunViews();
            }
            catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        public static void RunViews()
        {
            EditorSceneManager.OpenScene(Scene);
            SessionState.SetBool(Key,true);
            SessionState.SetBool(Key+"ok",false);
            EditorApplication.delayCall+=EditorApplication.EnterPlaymode;
        }

        static RiverCrossingTests()
        {
            EditorApplication.playModeStateChanged+=state=>
            {
                if(!SessionState.GetBool(Key,false)) return;
                if(state==PlayModeStateChange.EnteredPlayMode) EditorApplication.delayCall+=Play;
                if(state==PlayModeStateChange.EnteredEditMode)
                {
                    SessionState.EraseBool(Key);
                    EditorApplication.Exit(SessionState.GetBool(Key+"ok",false)?0:1);
                }
            };
        }

        static void Play()
        {
            try
            {
                var p=UnityEngine.Object.FindAnyObjectByType<ValleyFront>();
                if(p==null || p.World==null) { EditorApplication.delayCall+=Play; return; }
                p.SendMessage("OnApplicationPause",false);
                p.SendMessage("OnApplicationFocus",true);
                p.SendMessage("StartCreator");
                p.SendMessage("UseClassicValley");
                p.SendMessage("LaunchPeople");
                Check(p.World.Zone.MapHeight==33 && !p.PanelOpen && Camera.allCamerasCount==1,"scene");
                var camera=Camera.main;
                void Shot(string name,float pitch,float yaw=0)
                {
                    p.SendMessage("Sync");
                    camera.transform.SetPositionAndRotation(FrontView.Feet(p.World)+Vector3.up*1.63f,Quaternion.Euler(pitch,yaw,0));
                    RiverDynastyTests.Preview(camera,"PC13-"+name);
                }
                Shot("village",3,-23);
                var tiles=p.GetComponentsInChildren<MeshRenderer>().Where(r=>r.name=="Wildflower meadow").ToArray();
                Check(tiles.Length==30 && tiles.Any(t=>t.enabled) && tiles.Any(t=>!t.enabled),"meadow culling");
                var material=tiles[0].sharedMaterial;
                Check(material.shader.isSupported && material.GetTexture("_Shade")!=null &&
                    material.GetTexture("_Wear")!=null,"ground shader");
                int active=tiles.Count(t=>t.enabled);
                var residents=p.World.Zone.Civilians.Where(c=>c.Owner==FactionId.Player).ToArray();
                var bodies=p.GetComponentsInChildren<Transform>().Where(o=>o.name.StartsWith("Resident ")).ToArray();
                Check(bodies.Length==3 && bodies.All(a=>bodies.All(b=>a==b || Vector3.Distance(a.position,b.position)>.8f)),
                    "PC8 spawn clearance");
                foreach(var c in residents) Check(p.World.Command(Priority(c,0))==ZoneResult.Ok,"PC8 assign timber");
                WalkRoad(p.Campaign,()=>
                {
                    if(p.World.Zone.Period==VillagePeriod.Midday)
                        Shot("meeting-"+p.World.Zone.Tick,6,-48);
                });
                Shot("rest",9,0);
                var seated=residents.FirstOrDefault(c=>p.World.Zone.ActivityOf(c)==VillageActivity.Resting);
                if(seated!=null)
                {
                    var torso=bodies.Single(o=>o.name=="Resident "+seated.Id).Find("Tunic");
                    Check(torso.localPosition.y<.16f && torso.localPosition.y>.13f,"PC8 grounded rest pose");
                    Debug.Log("PC8 PASS grounded rest pose");
                }
                Shot("trail",27);
                for(int j=0;j<3;j++)
                {
                    Check(p.World.BuildRoad(0,300)==ZoneResult.Ok,"build section "+j);
                    for(int i=0;i<6;i++) p.Campaign.Step(0,100);
                }
                for(int i=0;i<18;i++) p.Campaign.Step(0,-100);
                Shot("road",27);
                for(int i=0;i<57;i++) p.Campaign.Step(0,100);
                Shot("hills",23);
                Shot("grove",2,-47);
                for(int n=0;n<6;n++)
                {
                    for(int i=0;i<18;i++) p.Campaign.Step(0,100);
                    for(int i=0;i<18;i++) p.Campaign.Step(0,-100);
                }
                Shot("worn",23);
                for(int i=0;i<17;i++) p.Campaign.Step(0,100);
                Shot("crossing",12);
                Check(!p.World.Ended && p.World.Zone.Trails.At(1200,3600)>90,"repeated crossings");
                int riverTiles=tiles.Count(t=>t.enabled);
                Check(riverTiles>active && riverTiles<tiles.Length,"meadow streaming along route");
                Shot("bank",4,52);
                for(int i=0;i<18;i++) p.Campaign.Step(0,100);
                Check(RiverMap.OnRiver(CellZ(p.World.Cell)),"bridge viewpoint");
                Shot("river",9,83);
                foreach(var o in p.GetComponentsInChildren<Transform>())
                    if(o.name=="PC2 Valley") o.gameObject.SetActive(false);
                // Held items belong to the camera, outside the terrain root.
                foreach(var o in camera.GetComponentsInChildren<Transform>())
                    if(o.name=="Hands") o.gameObject.SetActive(false);
                var test=Encounter();
                using(var village=new FrontView(p.transform,camera,test.World))
                {
                    void PreviewFamily(string label,float yaw)
                    {
                        village.Sync(0,BuildingKind.None,-1,false,new System.Collections.Generic.HashSet<int>(),-1);
                        camera.transform.SetPositionAndRotation(FrontView.Feet(test.World)+Vector3.up*1.63f,Quaternion.Euler(5,yaw,0));
                        RiverDynastyTests.Preview(camera,"PC13-"+label);
                    }
                    PreviewFamily("hearts",-29);
                    Check(p.GetComponentsInChildren<Transform>().Count(t=>t.name=="Heart")==2,"PC9 two hearts");
                    while(test.World.Zone.Tick<36) test.Step();
                    PreviewFamily("child",-32);
                    Check(!p.GetComponentsInChildren<Transform>().Any(t=>t.name=="Heart"),"PC9 hearts clear");
                    Check(p.GetComponentsInChildren<Transform>().Any(t=>t.name.StartsWith("Resident ") && t.localScale.x<.7f),"PC9 child model");
                    Debug.Log("PC9 PASS PlayMode hearts and child");
                }
                Debug.Log("PC8 PASS PlayMode residents, spacing, meadow, roads, bank and water. Active tiles "+active+" / "+riverTiles);
                PreviewConstruction(p,camera,BuildingKind.Home,"hut");
                PreviewConstruction(p,camera,BuildingKind.Workshop,"workshop");
                PreviewConstruction(p,camera,BuildingKind.Barracks,"barracks");
                PreviewConstruction(p,camera,BuildingKind.CivilOutpost,"civil");
                PreviewConstruction(p,camera,BuildingKind.MilitaryOutpost,"military");
                PreviewHarvest(p,camera);
                PreviewFood(p,camera);
                p.SendMessage("SwitchSlot",2);
                p.SendMessage("StartCreator");
                p.SendMessage("LaunchPeople");
                Check(p.World.Zone.IndividualCapture && p.World.Zone.Borders && p.World.Zone.MapHeight==201 && p.World.Zone.Valley.Key>0,"generated scene");
                p.SendMessage("Sync");
                Check(p.GetComponentsInChildren<Transform>().Any(t=>t.name=="Boundary"),"boundary markers");
                RiverDynastyTests.Preview(camera,"PC17-village");
                int key=p.World.Zone.Valley.Key;
                p.SendMessage("SwitchSlot",1);
                Check(p.World.Zone.MapHeight==33,"classic slot");
                p.SendMessage("SwitchSlot",2);
                Check(p.World.Zone.IndividualCapture && p.World.Zone.Borders && p.World.Zone.Valley.Key==key,"generated slot");
                Debug.Log("PC16 PASS PlayMode generated valley and slot switching");
                SessionState.SetBool(Key+"ok",true);
            }
            catch(Exception e) { Debug.LogException(e); }
            EditorApplication.ExitPlaymode();
        }
    }
}
