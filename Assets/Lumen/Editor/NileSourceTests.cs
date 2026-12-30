using System;
using System.Linq;
using Lumen.Simulation;
using Lumen.Campaign;
using UnityEngine;

namespace Lumen.Editor
{
    static class NileSourceTests
    {
        static void Check(bool ok,string reason)
        {
            if(!ok) throw new InvalidOperationException("M6 PC FAIL "+reason);
        }

        internal static void Run(Dynasty arrival)
        {
            var catalog=ValleyFront.ReadCatalog();
            var stone=ValleyFront.LoadRules(true);
            Dynasty Read(DynastyState state)=>new Dynasty(catalog,stone,state);
            var old=arrival.Export();
            foreach(var view in new[]{old.active,old.entry})
            {
                view.zone.deposits=view.zone.deposits.Where(d=>d.resourceIndex<3).ToArray();
                foreach(var f in view.zone.factions)
                {
                    Array.Resize(ref f.gathered,4);
                    Array.Resize(ref f.externalReceived,4);
                }
            }
            old.active.x=300; old.active.z=900;
            var updated=Read(old);
            Check(updated.World.Zone.DepositAt(ZoneSimulation.Id(1,3))==null &&
                updated.World.Zone.Deposits.Count(d=>d.Unlimited)==4 &&
                updated.World.Camp.Stock[4]==12 && updated.World.Camp.Gathered[4]==0,"legacy occupied plot");
            Check(!RiverDynastyTests.Start().World.Zone.CanGather(4),"stone age isolation");

            var atSource=arrival.Export();
            atSource.active.x=600; atSource.active.z=900;
            var player=Read(atSource);
            int copper=ZoneSimulation.Id(1,3),store=ZoneSimulation.Id(3,3);
            Check(player.World.Collect(copper)==ZoneResult.Ok,"reserve copper");
            player.World.CancelGather();
            Check(player.World.Camp.Incoming[4]==0 && player.World.Camp.Gathered[4]==0,"cancel reservation");
            for(int j=0;j<3;j++)
            {
                Check(player.World.Collect(copper)==ZoneResult.Ok,"repeat pickup");
                player=Read(player.Export());
                for(int i=0;i<stone.gatherTicks;i++) player.Step(0,0);
                player=Read(player.Export());
                Check(player.World.Load==4 && player.World.Camp.Stock[4]==12+j &&
                    player.World.Zone.DepositAt(copper).Remaining==1,"carrying after reload");
                Check(player.World.Deposit(store)==ZoneResult.Ok && player.World.Deposit(store)==ZoneResult.Invalid &&
                    player.World.Camp.Stock[4]==13+j,"deliver once");
            }
            Debug.Log("M6 PC PASS prior Nile snapshot, manual copper, cancellation, reload and delivery");

            var workers=arrival.World.Zone.Civilians.Where(c=>c.Owner==FactionId.Player).ToArray();
            ZoneResult Assign(int worker,int item)=>arrival.World.Command(new ZoneCommand{
                Kind=ZoneCommandKind.AssignWorker,EntityId=workers[worker].Id,ResourceIndex=item});
            Check(Assign(0,3)==ZoneResult.Invalid && Assign(0,4)==ZoneResult.Ok &&
                Assign(1,5)==ZoneResult.Ok && Assign(2,5)==ZoneResult.Ok,"worker priorities");
            var rival=arrival.World.Zone.Faction(FactionId.Enemy);
            rival.Stock[4]-=2; rival.Stock[5]--;
            for(int i=0;i<220;i++) arrival.Step(0,0);
            Check(arrival.World.Camp.Gathered[4]>=2 && arrival.World.Camp.Gathered[5]>=2 &&
                rival.Gathered[4]>=2 && rival.Gathered[5]>=1,"both sides transport metals");
            var full=atSource;
            full.active.zone.factions[0].stock[4]=arrival.World.Zone.CapacityOf(FactionId.Player);
            Check(Read(full).World.Collect(copper)==ZoneResult.Limit,"capacity");
            Debug.Log("M6 PC PASS worker orders, rival replenishment and full store");

            var peace=RiverDynastyTests.Won(RiverDynastyTests.Journey(),false);
            foreach(string tech in new[]{"copper_work","tin_bronze"})
            {
                Check(peace.World.Command(new ZoneCommand{Kind=ZoneCommandKind.StartResearch,TechId=tech})==ZoneResult.Ok,
                    "research after victory "+tech);
                for(int i=0;i<70;i++) peace.Step(0,0);
            }
            Check(peace.World.Command(new ZoneCommand{Kind=ZoneCommandKind.Build,BuildingKind=BuildingKind.Workshop,
                Cell=ZoneSimulation.Id(5,3)})==ZoneResult.Ok,"workshop");
            bool cast=false;
            for(int i=0;i<1800;i++)
            {
                peace.Step(0,0);
                if(!cast && peace.World.Zone.Civilians.Any(c=>c.Owner==FactionId.Player && c.IsCasting))
                {
                    cast=true;
                    peace=Read(peace.Export());
                }
                var f=peace.World.Camp;
                for(int r=4;r<=5;r++)
                {
                    int carried=peace.World.Zone.Civilians.Where(c=>c.Owner==FactionId.Player).Sum(c=>c.Cargo(r));
                    Check(f.Free(r)>=0 && f.Stock[r]+f.Spent[r]+carried==f.Gathered[r]+(r==4?12:6),
                        "metal balance at "+i);
                }
            }
            Check(cast && peace.World.Camp.Spent[5]>6,"continued casting after initial supply");
            Debug.Log("M6 PC PASS research after victory, 1800 ticks balanced, casts="+peace.World.Camp.Spent[5]);
        }
    }
}
