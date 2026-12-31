using System;

namespace Lumen.Simulation
{
    public enum CaptureStatus { Idle, Advancing, Defended, Vacant }

    public sealed partial class ZoneSimulation
    {
        public bool IndividualCapture {get;}
        public bool EnemyBroken {get;private set;}
        public const int CaptureRange=350, DefenceRange=600;

        public int CaptureTicks(BuildingKind kind)
        {
            switch(kind)
            {
                case BuildingKind.Home: return 5*Rules.tickHz;
                case BuildingKind.Workshop:
                case BuildingKind.CivilOutpost: return 8*Rules.tickHz;
                case BuildingKind.Barracks: return 12*Rules.tickHz;
                case BuildingKind.MilitaryOutpost: return 15*Rules.tickHz;
                case BuildingKind.Store: return 20*Rules.tickHz;
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }

        // One actor works on one target. A shared door favours the ordered destination,
        // then the nearest plot and finally the stable building ID.
        void Attend(FactionId side,int x,int z,int destination)
        {
            BuildingEntity target=null;
            int best=int.MaxValue;
            foreach(var b in buildings)
            {
                int dx=CellX(b.Cell)*FrontRun.Spacing-x;
                int dz=CellZ(b.Cell)*FrontRun.Spacing-z;
                if(Math.Abs(dx)>DefenceRange || Math.Abs(dz)>DefenceRange) continue;
                int d=dx*dx+dz*dz;
                if(b.Owner==side)
                {
                    if(d<=DefenceRange*DefenceRange) b.Defended=true;
                    continue;
                }
                if(d>CaptureRange*CaptureRange || VisibilityAt(side,b.Cell)!=VisibilityState.Visible) continue;
                if(destination==DoorOf(b.Cell)) d=-1;
                if(d<best || d==best && b.Id<target.Id) { best=d; target=b; }
            }
            if(target!=null) target.Attended=true;
        }

        void AdvanceCaptures(FrontRun leader)
        {
            foreach(var b in buildings) { b.Attended=false; b.Defended=false; }
            if(leader!=null && leader.Health>0) Attend(FactionId.Player,leader.X,leader.Z,-1);
            foreach(var u in fighters)
                if(u.State==UnitState.Active && u.Hp>0 && u.Order!=UnitOrder.Retreat)
                    Attend(u.Owner,CellX(u.Cell)*FrontRun.Spacing,CellZ(u.Cell)*FrontRun.Spacing,u.AnchorCell);

            foreach(var b in buildings)
            {
                if(!b.Attended || b.Defended) continue;
                if(++b.CaptureWork<CaptureTicks(b.Kind)) continue;
                TakeBuilding(b);
            }
        }

        void TakeBuilding(BuildingEntity b)
        {
            var former=b.Owner;
            var winner=Other(former);
            // Detach the old workforce before transferring a reservation. Unloaded
            // supplies stay on site, while cargo in transit follows the fleeing carrier.
            foreach(var c in civilians)
                if(c.Owner==former && c.IsActive && (c.Id==b.WorkerId || c.TargetBuildingId==b.Id ||
                    c.HomeId==b.Id || c.ReservedHomeId==b.Id)) SendCivilianFleeing(c);
            if(b.UnderConstruction) TransferSite(b);
            b.WorkerId=-1;
            b.TrainingTicksLeft=0;
            b.NextResidentTick=b.PlacesLeft=0;
            b.Owner=winner;
            b.Captured=true;
            b.CaptureWork=0;
            b.Attended=b.Defended=false;
            Mark(winner,b.Cell);
            Faction(winner).BuildingsCaptured++;
            RehouseChildren(former);
            RedirectBuilders();
            if(b.Kind==BuildingKind.Store || b.IsOutpost) RedirectCargo(former,b);
            Emit("BuildingCaptured",winner,b.Id,b.Kind.ToString());
        }

        void RedirectCargo(FactionId former,BuildingEntity lost)
        {
            var fallback=PrimaryStoreOf(former);
            foreach(var c in civilians)
            {
                if(c.Owner!=former || !c.CanWork) continue;
                if(fallback==null && (c.Task==CivilianJob.Out || c.Task==CivilianJob.Gather ||
                    c.Task==CivilianJob.Supply || c.Task==CivilianJob.Craft))
                {
                    SendCivilianFleeing(c);
                    continue;
                }
                if(c.Task!=CivilianJob.Deliver && c.Task!=CivilianJob.Return && c.Task!=CivilianJob.Collect &&
                   !(c.Task==CivilianJob.Pioneer && c.Bag[1]==0)) continue;
                if(c.Target!=DoorOf(lost.Cell)) continue;
                if(fallback==null) SendCivilianFleeing(c);
                else c.Target=DoorOf(fallback.Cell);
            }
        }

        void BreakEnemy()
        {
            EnemyBroken=true;
            foreach(var b in buildings)
                if(b.Owner==FactionId.Enemy) b.NextResidentTick=b.PlacesLeft=0;
            foreach(var c in civilians)
                if(c.Owner==FactionId.Enemy && c.IsActive) SendCivilianFleeing(c);
            orders[(int)FactionId.Enemy]=new PioneerOrder();
            Emit("MilitaryVictory",FactionId.Player,0,"");
        }

        void ValidateCaptures()
        {
            if(EnemyBroken && (!IndividualCapture || !Eliminated(FactionId.Enemy)))
                throw new ArgumentException("Invalid military outcome");
            foreach(var b in buildings)
            {
                if(!IndividualCapture && (b.CaptureWork!=0 || b.Captured) ||
                    IndividualCapture && ((uint)b.CaptureWork>=CaptureTicks(b.Kind) ||
                    b.Captured && OwnerAt(b.Cell)!=b.Owner))
                    throw new ArgumentException("Invalid building capture");
            }
        }
    }
}
