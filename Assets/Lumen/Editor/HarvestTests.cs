using System.Collections.Generic;
using System.Linq;
using Lumen.Campaign;
using Lumen.Persistence;
using Lumen.Simulation;
using UnityEngine;
using static Lumen.Simulation.ZoneSimulation;

namespace Lumen.Editor
{
    public static partial class RiverCrossingTests
    {
        static int Source(int item)=>Id(item==0?1:5,5);

        static Dynasty HarvestStart(int item,int remaining)
        {
            var data=Start().Export();
            data.active.x=CellX(Source(item))*FrontRun.Spacing;
            data.active.z=1210;
            data.active.zone.deposits.Single(x=>x.cell==Source(item)).remaining=remaining;
            var game=new Dynasty(ValleyFront.ReadCatalog(),ValleyFront.CrossingRules(),data);
            foreach(var c in game.World.Zone.Civilians)
                if(c.Owner==FactionId.Player) Check(game.World.Command(Priority(c,2))==ZoneResult.Ok,"PC13 assign food");
            return game;
        }

        static void TestHarvest(DynastySave save)
        {
            for(int item=0;item<=1;item++)
            {
                var game=HarvestStart(item,1);
                var run=game.World;
                int cell=Source(item),stock=run.Camp.Stock[item];
                var d=run.Zone.DepositAt(cell);
                Check(run.CheckCollect(cell)==ZoneResult.Ok && run.Camp.Incoming[item]==0 &&
                    run.Collect(cell)==ZoneResult.Ok && run.Collect(cell)==ZoneResult.Occupied &&
                    run.Camp.Incoming[item]==1 && d.ReservedByWorkerId==run.LeaderId,"PC13 exclusive reservation");
                game.Step();
                run.CancelGather();
                Check(run.GatherItem==-1 && d.Remaining==1 && run.Camp.Incoming[item]==0 &&
                    d.ReservedByWorkerId==-1,"PC13 manual cancel");
                Check(run.Collect(cell)==ZoneResult.Ok,"PC13 restart");
                for(int n=0;n<run.Zone.Rules.gatherTicks/2;n++) game.Step();
                save.Write(game,0,9,false);
                var loaded=save.Load(out _);
                var resumed=loaded.World;
                Check(resumed.GatherItem==item && resumed.GatherLeft==run.GatherLeft &&
                    resumed.Zone.DepositAt(cell).ReservedByWorkerId==resumed.LeaderId &&
                    Mathf.Approximately(FrontView.HarvestFraction(resumed,0),.5f),"PC13 mid-swing load");
                var away=save.Load(out _).World;
                for(int n=0;n<3;n++) away.Step(0,-100);
                Check(away.GatherLeft==0 && away.Zone.DepositAt(cell).Remaining==1 &&
                    away.Camp.Incoming[item]==0 && away.Load==-1,"PC13 moved out of range");
                while(run.GatherLeft>0)
                {
                    Check(d.Remaining==1 && run.Load==-1,"PC13 no premature pickup");
                    game.Step();
                    loaded.Step();
                }
                Check(run.Load==item && run.GatherItem==-1 && d.Remaining==0 && run.Camp.Stock[item]==stock &&
                    run.Camp.Incoming[item]==1 && run.Camp.Gathered[item]==1 &&
                    resumed.Load==item && resumed.Zone.ComputeStateHash()==run.Zone.ComputeStateHash(),
                    "PC13 single pickup and replay");
                int store=Id(3,3);
                Check(run.Deposit(store)==ZoneResult.BadSite,"PC13 delivery requires travel");
                for(int n=0;n<9;n++) game.Step(item==0?100:-100,0);
                Check(run.Deposit(store)==ZoneResult.Ok && run.Deposit(store)!=ZoneResult.Ok &&
                    run.Camp.Stock[item]==stock+1 && run.Camp.Incoming[item]==0,"PC13 single deposit");
                var full=HarvestStart(item,3).World.Snapshot();
                full.zone.factions[0].stock[item]=run.Zone.CapacityOf(FactionId.Player);
                Check(new FrontRun(run.Zone.Rules,full).Collect(cell)==ZoneResult.Limit,"PC13 full store");
                var busy=HarvestStart(item,3).World;
                var first=busy.Zone.Civilians.First(c=>c.Owner==FactionId.Player);
                busy.Command(Priority(first,item));
                busy.Step();
                Check(busy.Zone.DepositAt(cell).ReservedByWorkerId==first.Id &&
                    busy.Collect(cell)==ZoneResult.Occupied && busy.Camp.Incoming[item]==1,
                    "PC13 no stealing from worker");
                Debug.Log("PC13 PASS "+(item==0?"wood":"stone")+" cancel, range, reservation, load, replay, last unit, capacity, delivery");
            }
        }

        static void PreviewHarvest(ValleyFront p,Camera camera)
        {
            for(int item=0;item<=1;item++)
            {
                int cell=Source(item);
                var rules=ValleyFront.CrossingRules();
                var game=HarvestStart(item,2*rules.depositAmounts[item]/3+1);
                string name=item==0?"wood":"stone";
                var run=game.World;
                using(var view=new FrontView(p.transform,camera,run))
                {
                    var eye=FrontView.Feet(run)+Vector3.up*1.63f;
                    camera.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(view.Point(cell)+Vector3.up-eye));
                    var selected=new HashSet<int>();
                    void Draw(float fraction=0)=>view.Sync(fraction,BuildingKind.None,-1,false,selected,-1);
                    Check(run.Collect(cell)==ZoneResult.Ok,"PC13 preview start");
                    Draw(.8f);
                    var hand=camera.GetComponentsInChildren<Transform>().Single(o=>o.name=="Hands");
                    var raised=hand.localRotation;
                    RiverDynastyTests.Preview(camera,"PC13-"+name+"-lift");
                    for(int i=0;i<4;i++) game.Step();
                    Draw(.76f);
                    Check(Quaternion.Angle(raised,hand.localRotation)>20 &&
                        p.GetComponentsInChildren<Transform>().Count(o=>o.name=="Chip")==9,"PC13 swing and chips");
                    RiverDynastyTests.Preview(camera,"PC13-"+name+"-hit");
                    while(run.GatherLeft>0) game.Step();
                    Draw();
                    Check(run.Load==item && !camera.GetComponentsInChildren<Transform>().Any(o=>o.name=="Working arm") &&
                        !p.GetComponentsInChildren<Transform>().Any(o=>o.name=="Chip"),"PC13 cargo replaces tool");
                    for(int i=0;i<9;i++) game.Step();
                    Draw();
                    if(item==0) Check(p.GetComponentsInChildren<Transform>().Any(o=>o.name=="Falling tree" &&
                        Vector3.Angle(o.up,Vector3.up)>25),"PC13 falling tree");
                    RiverDynastyTests.Preview(camera,"PC13-"+name+"-load");
                    for(int i=0;i<8;i++) game.Step();
                    Draw();
                    Check(!p.GetComponentsInChildren<Transform>().Any(o=>o.name=="Falling tree"),"PC13 settled");
                    RiverDynastyTests.Preview(camera,"PC13-"+name+"-after");
                }
                Debug.Log("PC13 PASS PlayMode "+name+" swing, impact, depletion and load");
            }
        }
    }
}
