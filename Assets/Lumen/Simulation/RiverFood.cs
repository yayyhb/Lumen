using System;

namespace Lumen.Simulation
{
    // Stock[2] remains the common capacity and recipe total. Berries occupy the
    // remainder, so pre-PC14 supplies migrate without a second copy of the stock.
    public sealed partial class FactionState
    {
        internal int Fish,Meat,FishHeld,MeatHeld;
        public int Food(FoodKind kind)=>kind==FoodKind.Fish?Fish:kind==FoodKind.Meat?Meat:Stock[2]-Fish-Meat;
        public int AvailableFood(FoodKind kind)=>Food(kind)-(kind==FoodKind.Fish?FishHeld:
            kind==FoodKind.Meat?MeatHeld:Reserved[2]-FishHeld-MeatHeld);

        public FoodKind? NextFood=>Free(2)>0?MostAvailable():(FoodKind?)null;

        internal FoodKind MostAvailable()
        {
            int berries=AvailableFood(FoodKind.Berries),fish=AvailableFood(FoodKind.Fish),meat=AvailableFood(FoodKind.Meat);
            if(berries>=fish && berries>=meat) return FoodKind.Berries;
            return fish>=meat?FoodKind.Fish:FoodKind.Meat;
        }

        internal void HoldFood(FoodKind kind,int amount)
        {
            if(kind==FoodKind.Fish) FishHeld+=amount;
            else if(kind==FoodKind.Meat) MeatHeld+=amount;
        }

        internal void ChangeFood(FoodKind kind,int amount)
        {
            if(kind==FoodKind.Fish) Fish+=amount;
            else if(kind==FoodKind.Meat) Meat+=amount;
            Stock[2]+=amount;
        }
    }

    public sealed partial class FrontRun
    {
        // A reservation follows one carrier. Site supplies have already left stock
        // and must never be shown as deliveries to the store.
        public int IncomingFood(FoodKind kind)
        {
            if(Zone.Trails==null) return 0;
            int count=Load==2 && FoodCargo==kind || GatherItem==2 && RiverMap.FoodAt(Gathering)==kind?1:0;
            foreach(var c in Zone.Civilians)
            {
                if(c.Owner!=Player || c.Item!=2) continue;
                if(c.Task==CivilianJob.Deliver && c.FoodCargo==kind) count++;
                if((c.Task==CivilianJob.Out || c.Task==CivilianJob.Gather) &&
                    RiverMap.FoodAt(c.TargetDepositCell)==kind) count++;
            }
            return count;
        }
    }

    public sealed partial class ZoneSimulation
    {
        internal void TakeResource(CivilianEntity worker,ResourceDeposit deposit,int tick)
        {
            ResourceTransfer.PickUp(Faction(worker.Owner),worker,deposit);
            if(Trails==null || deposit.ResourceIndex!=2) return;
            worker.FoodCargo=RiverMap.FoodAt(deposit.Cell);
            deposit.LastHarvest=tick;
        }

        void RecoverFood()
        {
            if(Trails==null) return;
            foreach(var d in deposits.Values)
                if(d.ResourceIndex==2 && d.Remaining<Rules.depositAmounts[2] && Tick-d.LastHarvest>=DayTicks)
                {
                    d.Remaining=Rules.depositAmounts[2];
                    d.LastHarvest=0;
                }
        }

        void RestoreFood(int version)
        {
            if((uint)version>1) throw new ArgumentException("Unsupported river food format");
            foreach(var d in deposits.Values)
            {
                if(d.ResourceIndex!=2 && d.LastHarvest!=0 || d.LastHarvest<0 || d.LastHarvest>Tick ||
                    d.ResourceIndex==2 && (uint)d.Remaining>Rules.depositAmounts[2])
                    throw new ArgumentException("Invalid food recovery");
                if(version==0 && d.ResourceIndex==2 && d.Remaining<Rules.depositAmounts[2]) d.LastHarvest=Tick;
            }
            foreach(var c in civilians)
                if((uint)c.FoodCargo>2 || c.FoodCargo!=0 && (c.Bag[2]!=1 ||
                    c.Task!=CivilianJob.Deliver && c.Task!=CivilianJob.SupplySite))
                    throw new ArgumentException("Invalid food cargo");
            foreach(var b in buildings)
            {
                if((uint)b.HeldFood>2 || b.HeldFood!=0 &&
                   (b.ConstructionState!=ConstructionState.Reserved || Rules.BuildingCost(b.Kind)[2]!=1))
                    throw new ArgumentException("Invalid food reservation");
                if(b.ConstructionState==ConstructionState.Reserved)
                    Faction(b.Owner).HoldFood(b.HeldFood,Rules.BuildingCost(b.Kind)[2]);
            }
            foreach(var f in factions)
                if(f.Fish<0 || f.Meat<0 || (long)f.Fish+f.Meat>f.Stock[2] ||
                    f.FishHeld+f.MeatHeld>f.Reserved[2] || f.AvailableFood(FoodKind.Berries)<0 ||
                    f.AvailableFood(FoodKind.Fish)<0 || f.AvailableFood(FoodKind.Meat)<0)
                    throw new ArgumentException("Invalid food stock");
        }
    }
}
