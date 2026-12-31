using System.Linq;
using Lumen.Simulation;
using Lumen.Campaign;
using Lumen.Persistence;
using UnityEngine;
using static Lumen.Simulation.ZoneSimulation;

namespace Lumen.Editor
{
    public static partial class RiverCrossingTests
    {
        static void CheckValleys()
        {
            var rules=ValleyFront.CrossingRules();
            var starts=new System.Collections.Generic.HashSet<int>();
            for(int key=1;key<=100;key++)
            {
                var sim=new ZoneSimulation(rules,0,0,valleyKey:key);
                var other=new ZoneSimulation(rules,0,0,valleyKey:key);
                var map=sim.Valley;
                starts.Add(sim.StartCell);
                Check(sim.MapHeight==201 && sim.Buildings.Count==6 && sim.Civilians.Count==6 &&
                    sim.Buildings.Select(b=>b.Cell).SequenceEqual(other.Buildings.Select(b=>b.Cell)) &&
                    sim.Deposits.Select(d=>(d.Cell,d.ResourceIndex)).SequenceEqual(other.Deposits.Select(d=>(d.Cell,d.ResourceIndex))) &&
                    sim.Rocks.SequenceEqual(other.Rocks),"PC16 reproduction "+key);
                Check(sim.Buildings.All(b=>map.Path(DoorOf(b.Cell))) &&
                    sim.Deposits.All(d=>map.Path(DoorOf(d.Cell)) && sim.BuildingAt(d.Cell)==null),"PC16 doors "+key);
                for(int i=0;i<3;i++)
                    Check(map.Path(Id(map.Crossing(i),map.Middle)) && map.Crossing(i)==other.Valley.Crossing(i),"PC16 bridge");
                foreach(var owner in new[]{FactionId.Player,FactionId.Enemy})
                {
                    var store=sim.Buildings.Single(b=>b.Owner==owner && b.Kind==BuildingKind.Store);
                    int home=DoorOf(store.Cell);
                    void Route(int from,int to,bool local)
                    {
                        for(int i=0;i<100 && from!=to;i++)
                        {
                            int next=sim.RiverStep(owner,from,to,local);
                            Check(next!=from && map.Path(next),"PC16 path "+key);
                            from=next;
                        }
                        Check(from==to,"PC16 arrival "+key);
                    }
                    var sources=sim.Deposits.Where(d=>d.SectorId==store.SectorId).ToArray();
                    for(int i=0;i<3;i++)
                    {
                        var d=sources.First(t=>t.ResourceIndex==i);
                        if(i==2) Check(sim.FoodAt(d.Cell)==FoodKind.Berries,"PC16 fruit");
                        Route(home,DoorOf(d.Cell),true);
                        Route(DoorOf(d.Cell),home,true);
                    }
                    var fish=sim.Deposits.First(d=>d.ResourceIndex==2 && sim.FoodAt(d.Cell)==FoodKind.Fish &&
                        sim.AreSectorsAdjacent(store.SectorId,d.SectorId));
                    Check(Enumerable.Range(0,sim.MapCells).Any(c=>sim.IsPlotFree(c) && sim.SectorAt(c)==fish.SectorId),"PC16 expansion");
                    Route(home,DoorOf(fish.Cell),false);
                    Route(DoorOf(fish.Cell),home,false);
                }
            }
            Check(starts.Count>20,"PC16 start variety");
            var game=Start(42,123456);
            for(int i=0;i<75;i++) game.Step();
            var walk=game.World.Snapshot();
            walk.x=game.World.Zone.Valley.Crossing(1)*300;
            walk.z=0;
            // Measure the uninterrupted walk after victory so a lost settlement cannot end it early.
            walk.zone.outcome=(int)ZoneOutcome.Victory;
            walk.zone.outcomeTick=walk.zone.tick;
            walk.zone.outcomeTriggeredCount=1;
            var traveller=new FrontRun(rules,walk);
            int steps=0;
            while(traveller.Z<60000 && steps<rules.tickHz*125) { traveller.Step(0,100); steps++; }
            Debug.Log("PC16 walk ticks="+steps+" Hz="+rules.tickHz+" distance cm="+traveller.Z);
            Check(traveller.Z>=60000,"PC16 walk 600 m "+traveller.Z);
            var save=new DynastySave("test",new InMemorySaveStorage(),new UnityJsonSerializer(),ValleyFront.ReadCatalog(),rules);
            save.Write(game,0,9,false);
            var copy=save.Load(out _);
            Check(copy.World.Zone.ComputeStateHash()==game.World.Zone.ComputeStateHash(),"PC16 restore");
            foreach(bool military in new[]{true,false})
            {
                var data=copy.Export();
                if(military) { data.active.defeats=1; data.active.lastDefeatTick=data.active.zone.tick; data.active.zone.outcome=(int)ZoneOutcome.Defeat; data.active.zone.outcomeTick=data.active.zone.tick; }
                else data.active.health=0;
                var lost=new Dynasty(ValleyFront.ReadCatalog(),rules,data);
                var again=lost.PrepareRetry(lost.World.People.home,0,0);
                var a=copy.World.Zone;
                var b=again.World.Zone;
                Check(b.Valley.Key==a.Valley.Key && b.Valley.Middle==a.Valley.Middle && b.Valley.Attempt==1 &&
                    !a.Buildings.Select(t=>t.Cell).SequenceEqual(b.Buildings.Select(t=>t.Cell)) &&
                    !a.Deposits.Select(t=>t.Cell).SequenceEqual(b.Deposits.Select(t=>t.Cell)),"PC16 restart");
                save.Write(again,0,9,false);
                Check(save.Load(out _).World.Zone.ComputeStateHash()==b.ComputeStateHash(),"PC16 retry save");
            }
            Debug.Log("PC16 PASS 100 maps, distinct starts="+starts.Count+", both banks, retry and restore");
        }
    }
}
