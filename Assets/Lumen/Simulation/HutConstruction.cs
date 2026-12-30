using System;

namespace Lumen.Simulation
{
    // Zero is also the state of completed huts in saves from before PC-10.
    public enum HutState { Finished, NeedsStock, Reserved, InTransit, Supplied }

    public sealed partial class ZoneSimulation
    {
        public int HutWorkTicks=>12*Rules.tickHz;
        public int HutStage(BuildingEntity b)=>!b.UnderConstruction?4:
            b.HutState!=HutState.Supplied?0:1+3*b.HutWork/HutWorkTicks;

        public bool BuilderPresent(BuildingEntity b)
        {
            if(b==null || b.HutState!=HutState.Supplied || b.WorkerId<0) return false;
            var worker=CivilianById(b.WorkerId);
            return worker!=null && worker.Task==CivilianJob.BuildHut && worker.TravelLeft==0 &&
                worker.Cell==DoorOf(b.Cell);
        }

        void ReserveHut(BuildingEntity b)
        {
            var f=Faction(b.Owner);
            for(int i=0;i<Rules.homeCost.Length;i++) f.Reserved[i]+=Rules.homeCost[i];
            b.HutState=HutState.Reserved;
        }

        bool AssignHut(CivilianEntity c,BuildingEntity store)
        {
            foreach(var b in buildings)
            {
                if(b.Owner!=c.Owner || !b.UnderConstruction || b.WorkerId!=-1) continue;
                if(b.HutState==HutState.NeedsStock)
                {
                    if(!HasFreeStock(c.Owner,Rules.homeCost)) continue;
                    ReserveHut(b);
                }
                bool collect=b.HutState==HutState.Reserved;
                b.WorkerId=c.Id;
                c.Task=collect?CivilianJob.FetchHut:CivilianJob.BuildHut;
                c.TargetBuildingId=b.Id;
                c.Target=DoorOf(collect?store.Cell:b.Cell);
                return true;
            }
            return false;
        }

        void WorkOnHut(CivilianEntity c,int assistance)
        {
            var b=BuildingById(c.TargetBuildingId);
            var f=Faction(c.Owner);
            if(c.Task==CivilianJob.FetchHut)
            {
                for(int i=0;i<Rules.homeCost.Length;i++)
                {
                    int n=Rules.homeCost[i];
                    f.Reserved[i]-=n;
                    f.Stock[i]-=n;
                    c.Bag[i]=n;
                }
                b.HutState=HutState.InTransit;
                c.Task=CivilianJob.SupplyHut;
                c.Target=DoorOf(b.Cell);
                return;
            }
            if(c.Task==CivilianJob.SupplyHut)
            {
                for(int i=0;i<c.Bag.Length;i++)
                {
                    f.Spent[i]+=c.Bag[i];
                    c.Bag[i]=0;
                }
                b.HutState=HutState.Supplied;
                c.Task=CivilianJob.BuildHut;
                return;
            }
            b.HutWork+=assistance==b.Id && c.Owner==FactionId.Player?2:1;
            if(b.HutWork<HutWorkTicks) return;
            b.HutState=HutState.Finished;
            b.HutWork=0;
            b.WorkerId=-1;
            c.TargetBuildingId=-1;
            c.Task=CivilianJob.Idle;
            SchedulePlace(b,Rules.perHome);
            f.Research.RecordPracticalDiscovery("build");
            Emit("BuildingConstructed",b.Owner,b.Id,b.Kind.ToString());
        }

        // Called after the old worker has left. Delivered materials are already part of the site.
        void TransferHut(BuildingEntity b)
        {
            if(b.HutState==HutState.Reserved)
            {
                var old=Faction(b.Owner);
                for(int i=0;i<Rules.homeCost.Length;i++) old.Reserved[i]-=Rules.homeCost[i];
                b.HutState=HutState.NeedsStock;
            }
        }

        void RedirectBuilders()
        {
            foreach(var c in civilians)
            {
                if(c.Task!=CivilianJob.FetchHut) continue;
                var store=PrimaryStoreOf(c.Owner);
                if(store!=null) c.Target=DoorOf(store.Cell);
                else
                {
                    BuildingById(c.TargetBuildingId).WorkerId=-1;
                    c.TargetBuildingId=-1;
                    c.Task=CivilianJob.Idle;
                    c.Target=c.Cell;
                }
            }
        }

        void ValidateHuts(int version)
        {
            if(version<0 || version>1) throw new ArgumentException("Unknown hut save version");
            var reserved=new int[factions.Length,Rules.homeCost.Length];
            foreach(var b in buildings)
            {
                if(!b.UnderConstruction)
                {
                    if(b.HutWork!=0 || (b.Kind==BuildingKind.Home && b.WorkerId!=-1))
                        throw new ArgumentException("Invalid finished hut");
                    continue;
                }
                if(version!=1 || b.Kind!=BuildingKind.Home || (uint)b.HutState>(uint)HutState.Supplied ||
                    (uint)b.HutWork>=HutWorkTicks || (b.HutWork!=0 && b.HutState!=HutState.Supplied) ||
                    b.PlacesLeft!=0 || b.NextResidentTick!=0 || (uint)b.Owner>=factions.Length ||
                    sectors[SectorAt(b.Cell)].Owner!=b.Owner || BuildingById(b.Id)!=b || BuildingAt(b.Cell)!=b ||
                    b.Id<1 || b.Id>=nextEntityId)
                    throw new ArgumentException("Invalid hut construction");
                if(b.HutState==HutState.Reserved)
                    for(int i=0;i<Rules.homeCost.Length;i++) reserved[(int)b.Owner,i]+=Rules.homeCost[i];
                if(b.WorkerId==-1)
                {
                    if(b.HutState==HutState.InTransit) throw new ArgumentException("Missing hut delivery");
                    continue;
                }
                var c=CivilianById(b.WorkerId);
                if(c==null || c.Owner!=b.Owner || c.TargetBuildingId!=b.Id || !c.IsBuilder)
                    throw new ArgumentException("Missing hut worker");
            }
            foreach(var c in civilians)
            {
                if((uint)c.Task>(int)CivilianJob.BuildHut) throw new ArgumentException("Unknown resident job");
                if(c.Task==CivilianJob.Collect)
                    for(int i=0;i<Rules.recipeTool.Length;i++) reserved[(int)c.Owner,i]+=Rules.recipeTool[i];
                if(!c.IsBuilder) continue;
                var b=BuildingById(c.TargetBuildingId);
                var state=c.Task==CivilianJob.FetchHut?HutState.Reserved:
                    c.Task==CivilianJob.SupplyHut?HutState.InTransit:HutState.Supplied;
                var destination=c.Task==CivilianJob.FetchHut?PrimaryStoreOf(c.Owner):b;
                if(b==null || b.HutState!=state || b.WorkerId!=c.Id || !c.CanWork || c.Timer!=0 ||
                    c.Item!=-1 || c.TargetDepositCell!=-1 || destination==null || c.Target!=DoorOf(destination.Cell))
                    throw new ArgumentException("Invalid hut assignment");
                for(int i=0;i<c.Bag.Length;i++)
                    if(c.Bag[i]!=(state==HutState.InTransit?Rules.homeCost[i]:0))
                        throw new ArgumentException("Invalid hut cargo");
            }
            foreach(var f in factions)
                for(int i=0;i<Rules.homeCost.Length;i++)
                    if(f.Reserved[i]!=reserved[(int)f.Id,i] || f.Free(i)<0)
                        throw new ArgumentException("Invalid construction reservations");
        }
    }

    public sealed partial class FrontRun
    {
        public int HelpingHut { get; private set; }=-1;

        public ZoneResult CheckHelp(int buildingId)
        {
            if(Ended) return ZoneResult.ZoneEnded;
            var b=Zone.BuildingById(buildingId);
            if(Zone.Trails==null || b==null || !b.UnderConstruction) return ZoneResult.Invalid;
            if(b.Owner!=Player) return ZoneResult.WrongOwner;
            if(!Visible(b.Cell)) return ZoneResult.NotVisible;
            if(!Near(b.Cell,380)) return ZoneResult.BadSite;
            if(Load>=0 || GatherLeft>0 || Cooldown>0 || !Zone.BuilderPresent(b)) return ZoneResult.Occupied;
            return ZoneResult.Ok;
        }
    }
}
