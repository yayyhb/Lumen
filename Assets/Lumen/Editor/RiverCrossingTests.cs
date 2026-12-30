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
    public static class RiverCrossingTests
    {
        const string Scene="Assets/Scenes/RiverCrossingPC6.unity",Key="Lumen.PC6.Test";
        static void Check(bool ok,string reason)
        {
            if(!ok) throw new InvalidOperationException("PC6 FAIL "+reason);
        }

        static Dynasty Start()
        {
            var rules=ValleyFront.CrossingRules();
            var run=new FrontRun(rules,0,0);
            run.CreatePeople(new PeopleState{profileName="Test",leaderName="Ari",look=new LeaderLook(),
                home=RiverScenario.Pfyn,rival=RiverScenario.Cortaillod});
            return new Dynasty(ValleyFront.ReadCatalog(),rules,run);
        }

        static void WalkRoad(Dynasty game)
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
            int original=zone.Trails.At(1200,1020);
            for(int i=0;i<600;i++) zone.Advance();
            Check(zone.Trails.At(1200,220)==Footpaths.Road && original>0 &&
                zone.Trails.At(1200,1020)<original,"persistent road and regrowth");
            Debug.Log("PC6 PASS roads, migration, cost, regrowth, diagonal and corner");
        }

        [MenuItem("LUMEN/Test PC-6 River")]
        public static void CheckAll()
        {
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

        [MenuItem("LUMEN/Build PC-7 Windows x64")]
        public static void BuildWindows()
        {
            const string path="Builds/Windows-PC7/LUMEN.exe";
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                scenes=new[]{Scene},target=BuildTarget.StandaloneWindows64,locationPathName=path});
            Check(report.summary.result==UnityEditor.Build.Reporting.BuildResult.Succeeded && File.Exists(path),"build");
            Debug.Log("PC7 PASS Windows x64");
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
                EditorSceneManager.OpenScene(Scene);
                SessionState.SetBool(Key,true);
                SessionState.SetBool(Key+"ok",false);
                EditorApplication.delayCall+=EditorApplication.EnterPlaymode;
            }
            catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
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
                p.SendMessage("LaunchPeople");
                Check(p.World.Zone.MapHeight==33 && !p.PanelOpen && Camera.allCamerasCount==1,"scene");
                var camera=Camera.main;
                void Shot(string name,float pitch,float yaw=0)
                {
                    p.SendMessage("Sync");
                    camera.transform.SetPositionAndRotation(FrontView.Feet(p.World)+Vector3.up*1.63f,Quaternion.Euler(pitch,yaw,0));
                    RiverDynastyTests.Preview(camera,"PC7-"+name);
                }
                Shot("village",3,-23);
                var tiles=p.GetComponentsInChildren<MeshRenderer>().Where(r=>r.name=="Wildflower meadow").ToArray();
                Check(tiles.Length==30 && tiles.Any(t=>t.enabled) && tiles.Any(t=>!t.enabled),"meadow culling");
                var material=tiles[0].sharedMaterial;
                Check(material.shader.isSupported && material.GetTexture("_Shade")!=null &&
                    material.GetTexture("_Wear")!=null,"ground shader");
                int active=tiles.Count(t=>t.enabled);
                WalkRoad(p.Campaign);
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
                Debug.Log("PC7 PASS PlayMode village, timber, meadow, roads, bank and water. Active tiles "+active+" / "+riverTiles);
                SessionState.SetBool(Key+"ok",true);
            }
            catch(Exception e) { Debug.LogException(e); }
            EditorApplication.ExitPlaymode();
        }
    }
}
