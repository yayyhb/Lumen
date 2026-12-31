using System;
using System.Linq;
using Lumen.Simulation;
using Lumen.Persistence;
using UnityEngine;
using static Lumen.Simulation.ZoneSimulation;

namespace Lumen.Editor
{
    public static partial class RiverCrossingTests
    {
        static void TestOutposts(DynastySave save)
        {
            const FactionId own=FactionId.Player,enemy=FactionId.Enemy;
            foreach(var kind in new[]{BuildingKind.CivilOutpost,BuildingKind.MilitaryOutpost})
            {
                var game=Start();
                var run=game.World;
                var z=run.Zone;
                int plot=Id(5,9),other=Id(3,9),wood=Id(3,11);
                var sector=z.Sectors[1];
                for(int i=0;i<48;i++) game.Step(0,100);
                Check(run.Command(PlaceSite(plot,kind))==ZoneResult.Ok,"PC12 frontier placement "+kind);
                var post=z.BuildingAt(plot);
                Check(sector.Owner==FactionId.None && sector.PendingOutpost==post &&
                    !z.HasMilitaryOutpostInSector(own,1) && !z.IsAdjacentToOwnedSector(own,2) &&
                    !z.GetAiObservation(own).AdjacentNeutralSectors.Contains(1),"PC12 single reservation");
                Check(run.Command(PlaceSite(other,BuildingKind.Workshop))==ZoneResult.Occupied &&
                    z.ValidateBuild(own,BuildingKind.CivilOutpost,other)==ZoneResult.Occupied &&
                    z.ValidateBuild(own,BuildingKind.CivilOutpost,Id(5,19))==ZoneResult.WrongTerritory,
                    "PC12 no early building or expansion");

                // Give the other side a genuine adjoining sector for the competing order.
                var data=z.ExportSnapshot();
                data.sectorOwners[2]=(int)enemy;
                var rival=RestoreFromSnapshot(z.Rules,data);
                var competing=PlaceSite(other,BuildingKind.CivilOutpost);
                competing.Actor=enemy;
                var stock=(int[])rival.Faction(enemy).Stock.Clone();
                Check(rival.Execute(competing)==ZoneResult.Occupied &&
                    rival.Faction(enemy).Stock.SequenceEqual(stock),"PC12 competing claim");
                data.constructionVersion=2;
                bool rejected=false;
                try { RestoreFromSnapshot(z.Rules,data); } catch(ArgumentException) { rejected=true; }
                Check(rejected,"PC12 reject new site in old schema");
                data=z.ExportSnapshot();
                data.buildings=data.buildings.Append(new BuildingDto{id=data.nextEntityId++,cell=other,sectorId=1,
                    owner=(int)own,kind=(int)kind,hutState=(int)ConstructionState.NeedsStock,workerId=-1}).ToArray();
                rejected=false;
                try { RestoreFromSnapshot(z.Rules,data); } catch(ArgumentException) { rejected=true; }
                Check(rejected,"PC12 reject duplicate reservation");

                var near=run.Snapshot();
                near.z=3300;
                var gather=new FrontRun(z.Rules,near);
                Check(gather.Collect(wood)==ZoneResult.WrongTerritory,"PC12 no early gathering");
                for(int i=0;i<200 && !z.BuilderPresent(post);i++) game.Step();
                Check(z.BuilderPresent(post) && !z.HasMilitaryOutpostInSector(own,1),"PC12 adult delivered");
                save.Write(game,0,9,false);
                var copy=save.Load(out _);
                Check(copy.World.Zone.Sectors[1].PendingOutpost?.Id==post.Id,"PC12 reserved sector restored");
                for(int i=0;i<z.BuildWorkTicks/2;i++)
                {
                    Check(sector.Owner==FactionId.None && sector.PendingOutpost==post &&
                        !z.HasMilitaryOutpostInSector(own,1),"PC12 locked until last tick");
                    game.Step(0,0,post.Id);
                    copy.Step(0,0,post.Id);
                }
                Check(!post.UnderConstruction && sector.Owner==own && sector.PendingOutpost==null &&
                    z.IsAdjacentToOwnedSector(own,2) && z.HasMilitaryOutpostInSector(own,1)==(kind==BuildingKind.MilitaryOutpost) &&
                    z.Events.Count(e=>e.Kind=="SectorClaimed" && e.Value==1)==1 &&
                    copy.World.Zone.ComputeStateHash()==z.ComputeStateHash(),"PC12 activate exactly once "+kind);
                Check(z.ValidateBuild(own,BuildingKind.Workshop,other)==ZoneResult.Ok,"PC12 new building plot");
                near=run.Snapshot();
                near.z=3300;
                gather=new FrontRun(z.Rules,near);
                var pickup=gather.Collect(wood);
                Check(pickup==ZoneResult.Ok || (pickup==ZoneResult.Occupied &&
                    gather.Zone.CivilianById(gather.Zone.DepositAt(wood).ReservedByWorkerId)?.Owner==own),
                    "PC12 resource is available or already assigned to an own worker");
                Debug.Log("PC12 PASS "+kind+" reservation, competitor, gathering, expansion, save and help");
            }
            TestGuardPost();
        }

        static void TestGuardPost()
        {
            var z=Start().World.Zone;
            int plot=Id(5,9);
            Check(z.Execute(PlaceSite(plot,BuildingKind.MilitaryOutpost))==ZoneResult.Ok,"PC12 guard site");
            var data=z.ExportSnapshot();
            int cell=Id(4,2);
            data.fighters=new[]{new FighterDto{id=data.nextEntityId++,owner=1,cell=cell,from=cell,anchorCell=cell,
                targetCell=cell,hp=10,maxHp=10,targetUnitId=-1,groupId=1}};
            var lost=RestoreFromSnapshot(z.Rules,data);
            lost.Advance();
            var restored=RestoreFromSnapshot(z.Rules,lost.ExportSnapshot());
            Check(restored.Outcome==ZoneOutcome.Defeat && restored.PrimaryStoreOf(FactionId.Player)==null &&
                restored.Sectors[1].PendingOutpost?.Owner==FactionId.Enemy &&
                restored.Faction(FactionId.Player).Reserved.All(n=>n==0),"PC12 defeat transfers unfinished guard site");
            for(int i=0;i<240 && z.BuildingAt(plot).UnderConstruction;i++) z.Advance();
            var old=z.ExportSnapshot();
            old.constructionVersion=2;
            old.fighters=data.fighters;
            old.fighters[0].id=old.nextEntityId++;
            var held=RestoreFromSnapshot(z.Rules,old);
            held.Advance();
            Check(held.Outcome==ZoneOutcome.Ongoing && held.PrimaryStoreOf(FactionId.Player)?.Cell==plot &&
                held.HasMilitaryOutpostInSector(FactionId.Player,1),"PC12 finished PC11 guard post survives HQ loss");
            Debug.Log("PC12 PASS military defeat, fallback store and completed PC11 post");
        }
    }
}
