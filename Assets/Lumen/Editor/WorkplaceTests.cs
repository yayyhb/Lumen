using System;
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
        static void TestWorkplaces(DynastySave save)
        {
            var game=Start();
            var run=game.World;
            var z=run.Zone;
            const FactionId own=FactionId.Player;
            int a=Id(5,1),b=Id(3,1);
            var order=PlaceSite(a,BuildingKind.Workshop);
            Check(run.Command(order)==ZoneResult.Ok &&
                run.Command(PlaceSite(b,BuildingKind.Barracks))==ZoneResult.Ok,"PC11 two sites");
            var shop=z.BuildingAt(a);
            var barracks=z.BuildingAt(b);
            var total=z.Rules.workshopCost.Zip(z.Rules.barracksCost,(x,y)=>x+y).ToArray();
            Check(run.Camp.Reserved.SequenceEqual(total) && run.Camp.Stock.SequenceEqual(z.Rules.startStock) &&
                run.Camp.Spent.All(n=>n==0),"PC11 reserve both");
            var train=new ZoneCommand{Actor=own,Kind=ZoneCommandKind.TrainUnit,UnitKind=UnitKind.Melee,EntityId=barracks.Id};
            void RejectSnapshot(ZoneSimulationDto dto)
            {
                try { RestoreFromSnapshot(z.Rules,dto); }
                catch(ArgumentException) { return; }
                throw new InvalidOperationException("PC11 accepted invalid site");
            }
            int LegacyShops()
            {
                var dto=z.ExportSnapshot();
                dto.outcome=(int)ZoneOutcome.Victory;
                dto.outcomeTriggeredCount=1;
                dto.outcomeTick=z.Tick;
                var won=RestoreFromSnapshot(z.Rules,dto);
                return LegacySettlementState.CaptureFromConqueredZone("river","stone",won,null,20).WorkshopCount;
            }
            var invalid=z.ExportSnapshot();
            invalid.buildings.Single(x=>x.id==barracks.Id).trainingTicksLeft=1;
            RejectSnapshot(invalid);
            invalid=z.ExportSnapshot();
            invalid.constructionVersion=1;
            RejectSnapshot(invalid);
            Check(LegacyShops()==0,"PC11 no unfinished legacy shop");
            // A captured site can be short on construction supplies while a tool recipe is affordable.
            var waiting=z.ExportSnapshot();
            var inventory=waiting.factions[0];
            foreach(var site in waiting.buildings)
                if(site.hutState==(int)ConstructionState.Reserved) site.hutState=(int)ConstructionState.NeedsStock;
            Array.Clear(inventory.reserved,0,inventory.reserved.Length);
            inventory.stock[0]=1;
            inventory.stock[1]=1;
            var shortfall=RestoreFromSnapshot(z.Rules,waiting);
            shortfall.Advance();
            Check(shortfall.BuildingAt(a).WorkerId==-1 && shortfall.Faction(own).Incoming[3]==0 &&
                shortfall.Faction(own).Reserved.All(n=>n==0),"PC11 waiting site cannot take a recipe");
            // Version 1 predates workshop and barracks sites on both sides.
            // Finish these two orders without issuing any new AI construction commands.
            var oldZone=RestoreFromSnapshot(z.Rules,z.ExportSnapshot());
            for(int i=0;i<240 && oldZone.Buildings.Any(x=>x.UnderConstruction);i++) oldZone.Advance();
            var prior=oldZone.ExportSnapshot();
            prior.constructionVersion=1;
            Check(!oldZone.Buildings.Any(x=>x.UnderConstruction) &&
                RestoreFromSnapshot(z.Rules,prior).ComputeStateHash()==oldZone.ComputeStateHash(),"PC11 PC10 buildings");
            game.Step();
            game.Step();
            foreach(var site in new[]{shop,barracks})
            {
                var worker=z.CivilianById(site.WorkerId);
                Check(site.ConstructionState==ConstructionState.InTransit &&
                    Enumerable.Range(0,4).All(i=>worker.Cargo(i)==z.Rules.BuildingCost(site.Kind)[i]),"PC11 cargo "+site.Kind);
            }
            save.Write(game,0,9,false);
            var copy=save.Load(out _);
            bool supplied=false;
            for(int i=0;i<240 && (shop.UnderConstruction || barracks.UnderConstruction);i++)
            {
                if(barracks.UnderConstruction)
                    Check(run.Command(train)==ZoneResult.Occupied && !barracks.IsTraining,"PC11 no early training");
                if(shop.UnderConstruction)
                    Check(run.Camp.Incoming[3]==0 && run.Camp.ProducedTools==0,"PC11 no early production");
                if(!supplied && shop.BuildWork>0 && barracks.BuildWork>0)
                {
                    supplied=true;
                    Check(run.Camp.Spent.SequenceEqual(total) && run.Camp.Reserved.All(n=>n==0),"PC11 spent once");
                    save.Write(game,0,9,false);
                    copy=save.Load(out _);
                }
                game.Step(0,0,shop.Id);
                copy.Step(0,0,shop.Id);
                Check(z.ComputeStateHash()==copy.World.Zone.ComputeStateHash(),"PC11 replay");
            }
            Check(supplied && !shop.UnderConstruction && !barracks.UnderConstruction &&
                z.AdultCapacity(own)==4 && shop.NextResidentTick==0 && barracks.NextResidentTick==0 &&
                LegacyShops()==1,"PC11 complete without beds");
            var cost=z.Rules.UnitFor(UnitKind.Melee).cost;
            bool Affordable()=>Enumerable.Range(0,4).All(i=>run.Camp.Free(i)>=cost[i]);
            for(int i=0;i<600 && !Affordable();i++) game.Step();
            Check(run.Camp.ProducedTools>0 && run.Camp.Stock[3]>0,"PC11 available tool");
            Check(run.Command(train)==ZoneResult.Ok && barracks.IsTraining,"PC11 training released");
            save.Write(game,0,9,false);
            copy=save.Load(out _);
            for(int i=0;i<z.Rules.UnitFor(UnitKind.Melee).trainTicks;i++) { game.Step(); copy.Step(); }
            Check(z.ActiveFighterCount(own)==1 && z.ComputeStateHash()==copy.World.Zone.ComputeStateHash(),"PC11 trained unit");
            Debug.Log("PC11 PASS two sites, delivery, replay, production, training, old saves, legacy and housing");
        }
    }
}
