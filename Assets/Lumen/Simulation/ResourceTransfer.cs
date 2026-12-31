using System;

namespace Lumen.Simulation
{
    // One incoming slot follows the same unit of cargo from reservation through delivery.
    internal static class ResourceTransfer
    {
        internal static bool Reserve(FactionState f,CivilianEntity c,ResourceDeposit d,int capacity)
        {
            int r=d.ResourceIndex;
            if(c.Owner!=f.Id || c.Task!=CivilianJob.Idle || c.Item!=-1 || d.Remaining<1 ||
               d.ReservedByWorkerId!=-1 || f.Stock[r]+f.Incoming[r]>=capacity) return false;
            d.ReservedByWorkerId=c.Id;
            f.Incoming[r]++;
            c.Item=r;
            c.TargetDepositCell=d.Cell;
            return true;
        }

        internal static void PickUp(FactionState f,CivilianEntity c,ResourceDeposit d)
        {
            int r=d.ResourceIndex;
            if(c.Owner!=f.Id || c.Item!=r || c.TargetDepositCell!=d.Cell || d.ReservedByWorkerId!=c.Id ||
               d.Remaining<=0 || f.Incoming[r]<=0 || c.Bag[r]!=0)
                throw new InvalidOperationException("Invalid pickup");
            if(!d.Unlimited) d.Remaining--;
            d.ReservedByWorkerId=-1;
            c.Bag[r]++;
            f.Gathered[r]++;
            c.TargetDepositCell=-1;
        }

        internal static void Deliver(FactionState f,CivilianEntity c)
        {
            int r=c.Item;
            if(c.Owner!=f.Id || r<0 || c.Bag[r]!=1 || f.Incoming[r]<=0)
                throw new InvalidOperationException("Invalid delivery");
            if(r==2) f.ChangeFood(c.FoodCargo,1);
            else f.Stock[r]++;
            c.FoodCargo=0;
            f.Incoming[r]--;
            c.Bag[r]=0;
            c.Item=-1;
            c.Task=CivilianJob.Idle;
        }
    }
}
