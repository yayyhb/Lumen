using System;

namespace Lumen.Simulation
{
    // Zero is also the state of completed buildings in saves from before PC-10.
    public enum ConstructionState { Finished, NeedsStock, Reserved, InTransit, Supplied }

    public sealed partial class ZoneSimulation
    {
        static bool UsesConstruction(BuildingKind kind)=>kind==BuildingKind.Home ||
            kind==BuildingKind.Workshop || kind==BuildingKind.Barracks ||
            kind==BuildingKind.CivilOutpost || kind==BuildingKind.MilitaryOutpost;

        public int BuildWorkTicks=>12*Rules.tickHz;
        public int ConstructionStage(BuildingEntity b)=>!b.UnderConstruction?4:
            b.ConstructionState!=ConstructionState.Supplied?0:1+3*b.BuildWork/BuildWorkTicks;

        public bool BuilderPresent(BuildingEntity b)
        {
            if(b==null || b.ConstructionState!=ConstructionState.Supplied || b.WorkerId<0) return false;
            var worker=CivilianById(b.WorkerId);
            return worker!=null && worker.Task==CivilianJob.BuildSite && worker.TravelLeft==0 &&
                worker.Cell==DoorOf(b.Cell);
        }

        void ReserveSite(BuildingEntity b)
        {
            var f=Faction(b.Owner);
            var cost=Rules.BuildingCost(b.Kind);
            if(cost[2]>0)
            {
                b.HeldFood=f.MostAvailable();
                f.HoldFood(b.HeldFood,cost[2]);
            }
            for(int i=0;i<cost.Length;i++) f.Reserved[i]+=cost[i];
            b.ConstructionState=ConstructionState.Reserved;
        }

        bool AssignSite(CivilianEntity c,BuildingEntity store)
        {
            foreach(var b in buildings)
            {
                if(b.Owner!=c.Owner || !b.UnderConstruction || b.WorkerId!=-1) continue;
                if(b.ConstructionState==ConstructionState.NeedsStock)
                {
                    if(!HasFreeStock(c.Owner,Rules.BuildingCost(b.Kind))) continue;
                    ReserveSite(b);
                }
                bool collect=b.ConstructionState==ConstructionState.Reserved;
                b.WorkerId=c.Id;
                c.Task=collect?CivilianJob.FetchMaterials:CivilianJob.BuildSite;
                c.TargetBuildingId=b.Id;
                c.Target=DoorOf(collect?store.Cell:b.Cell);
                return true;
            }
            return false;
        }

        void WorkOnSite(CivilianEntity c,int assistance)
        {
            var b=BuildingById(c.TargetBuildingId);
            var f=Faction(c.Owner);
            if(c.Task==CivilianJob.FetchMaterials)
            {
                var cost=Rules.BuildingCost(b.Kind);
                for(int i=0;i<cost.Length;i++)
                {
                    int n=cost[i];
                    f.Reserved[i]-=n;
                    if(i==2 && n>0)
                    {
                        c.FoodCargo=b.HeldFood;
                        f.HoldFood(b.HeldFood,-n);
                        f.ChangeFood(b.HeldFood,-n);
                        b.HeldFood=0;
                    }
                    else f.Stock[i]-=n;
                    c.Bag[i]=n;
                }
                b.ConstructionState=ConstructionState.InTransit;
                c.Task=CivilianJob.SupplySite;
                c.Target=DoorOf(b.Cell);
                return;
            }
            if(c.Task==CivilianJob.SupplySite)
            {
                for(int i=0;i<c.Bag.Length;i++)
                {
                    f.Spent[i]+=c.Bag[i];
                    c.Bag[i]=0;
                }
                c.FoodCargo=0;
                b.ConstructionState=ConstructionState.Supplied;
                c.Task=CivilianJob.BuildSite;
                return;
            }
            b.BuildWork+=assistance==b.Id && c.Owner==FactionId.Player?2:1;
            if(b.BuildWork<BuildWorkTicks) return;
            b.ConstructionState=ConstructionState.Finished;
            b.BuildWork=0;
            b.WorkerId=-1;
            c.TargetBuildingId=-1;
            c.Task=CivilianJob.Idle;
            if(b.Kind==BuildingKind.Home) SchedulePlace(b,Rules.perHome);
            if(b.IsOutpost)
            {
                var sector=sectors[b.SectorId];
                if(Borders && !b.Captured && b.Kind==BuildingKind.MilitaryOutpost && (OwnerAt(b.Cell)==b.Owner || Adjacent(b.Owner,b.Cell)))
                    Spread(b.Owner,b.Cell,8);
                if(!Borders && sector.PendingOutpost==b)
                {
                    sector.PendingOutpost=null;
                    sector.Owner=b.Owner;
                    Emit("SectorClaimed",b.Owner,sector.Id,b.Kind.ToString());
                }
                RedirectBuilders();
            }
            f.Research.RecordPracticalDiscovery("build");
            Emit("BuildingConstructed",b.Owner,b.Id,b.Kind.ToString());
        }

        // Called after the old worker has left. Delivered materials are already part of the site.
        void TransferSite(BuildingEntity b)
        {
            if(b.ConstructionState==ConstructionState.Reserved)
            {
                var old=Faction(b.Owner);
                var cost=Rules.BuildingCost(b.Kind);
                old.HoldFood(b.HeldFood,-cost[2]);
                b.HeldFood=0;
                for(int i=0;i<cost.Length;i++) old.Reserved[i]-=cost[i];
                b.ConstructionState=ConstructionState.NeedsStock;
            }
        }

        void RedirectBuilders()
        {
            foreach(var c in civilians)
            {
                if(c.Task!=CivilianJob.FetchMaterials) continue;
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

        void ValidateConstruction(int version)
        {
            if(version<0 || version>3) throw new ArgumentException("Unknown construction version");
            var reserved=new int[factions.Length,Rules.startStock.Length];
            foreach(var b in buildings)
            {
                // Rebuild the index from the saved site. No second ownership record to drift.
                var sector=sectors[SectorAt(b.Cell)];
                if(!Borders && sector.Owner==FactionId.None)
                {
                    if(!b.IsOutpost || !b.UnderConstruction || sector.PendingOutpost!=null)
                        throw new ArgumentException("Invalid frontier reservation");
                    sector.PendingOutpost=b;
                }
                if(!b.UnderConstruction)
                {
                    if(b.BuildWork!=0 || (b.Kind!=BuildingKind.Workshop && b.WorkerId!=-1))
                        throw new ArgumentException("Invalid finished building");
                    continue;
                }
                if(version==0 || (version==1 && b.Kind!=BuildingKind.Home) || (version<3 && b.IsOutpost) ||
                    !UsesConstruction(b.Kind) || b.TrainingTicksLeft!=0 || (uint)b.ConstructionState>(uint)ConstructionState.Supplied ||
                    (uint)b.BuildWork>=BuildWorkTicks || (b.BuildWork!=0 && b.ConstructionState!=ConstructionState.Supplied) ||
                    b.PlacesLeft!=0 || b.NextResidentTick!=0 || (uint)b.Owner>=factions.Length ||
                    !Borders && sector.Controller!=b.Owner || BuildingById(b.Id)!=b || BuildingAt(b.Cell)!=b ||
                    b.Id<1 || b.Id>=nextEntityId)
                    throw new ArgumentException("Invalid construction site");
                if(b.ConstructionState==ConstructionState.Reserved)
                {
                    var cost=Rules.BuildingCost(b.Kind);
                    for(int i=0;i<cost.Length;i++) reserved[(int)b.Owner,i]+=cost[i];
                }
                if(b.WorkerId==-1)
                {
                    if(b.ConstructionState==ConstructionState.InTransit) throw new ArgumentException("Missing site delivery");
                    continue;
                }
                var c=CivilianById(b.WorkerId);
                if(c==null || c.Owner!=b.Owner || c.TargetBuildingId!=b.Id || !c.IsBuilder)
                    throw new ArgumentException("Missing site worker");
            }
            foreach(var c in civilians)
            {
                if((uint)c.Task>(int)CivilianJob.Pioneer) throw new ArgumentException("Unknown resident job");
                if(c.Task==CivilianJob.Pioneer)
                {
                    if(!Borders || PioneerId(c.Owner)!=c.Id) throw new ArgumentException("Orphan pioneer");
                    if(c.Bag[1]==0) reserved[(int)c.Owner,1]++;
                }
                if(c.Task==CivilianJob.Collect)
                    for(int i=0;i<Rules.recipeTool.Length;i++) reserved[(int)c.Owner,i]+=Rules.recipeTool[i];
                if(c.Task==CivilianJob.Collect || c.Task==CivilianJob.Supply || c.Task==CivilianJob.Craft)
                {
                    var shop=BuildingById(c.TargetBuildingId);
                    if(shop==null || shop.Kind!=BuildingKind.Workshop || shop.UnderConstruction ||
                        shop.WorkerId!=c.Id || shop.Owner!=c.Owner)
                        throw new ArgumentException("Invalid production assignment");
                }
                if(!c.IsBuilder) continue;
                var b=BuildingById(c.TargetBuildingId);
                var state=c.Task==CivilianJob.FetchMaterials?ConstructionState.Reserved:
                    c.Task==CivilianJob.SupplySite?ConstructionState.InTransit:ConstructionState.Supplied;
                var destination=c.Task==CivilianJob.FetchMaterials?PrimaryStoreOf(c.Owner):b;
                if(b==null || b.ConstructionState!=state || b.WorkerId!=c.Id || !c.CanWork || c.Timer!=0 ||
                    c.Item!=-1 || c.TargetDepositCell!=-1 || destination==null || c.Target!=DoorOf(destination.Cell))
                    throw new ArgumentException("Invalid site assignment");
                var cost=Rules.BuildingCost(b.Kind);
                for(int i=0;i<c.Bag.Length;i++)
                    if(c.Bag[i]!=(state==ConstructionState.InTransit?cost[i]:0))
                        throw new ArgumentException("Invalid site cargo");
            }
            foreach(var f in factions)
                for(int i=0;i<Rules.startStock.Length;i++)
                    if(f.Reserved[i]!=reserved[(int)f.Id,i] || f.Free(i)<0)
                        throw new ArgumentException("Invalid construction reservations");
        }
    }

    public sealed partial class FrontRun
    {
        public int HelpingSite { get; private set; }=-1;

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
