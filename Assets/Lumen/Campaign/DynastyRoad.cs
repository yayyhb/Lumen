using System;
using System.Collections.Generic;
using Lumen.Simulation;

namespace Lumen.Campaign
{
    [Serializable]
    public sealed class RouteState
    {
        public int clock,serial;
        public LegacySettlementDto[] settlements=Array.Empty<LegacySettlementDto>();
        public TradeTransactionDto[] cargo=Array.Empty<TradeTransactionDto>();
        public TradeTransactionDto[] expeditions=Array.Empty<TradeTransactionDto>();
    }

    // Global campaign clock never rewinds on a local retry. One outstanding load per route.
    public sealed partial class DynastyRoad
    {
        const FactionId Own=FactionId.Player;
        readonly CampaignCatalog catalog;
        readonly ZoneRules stone;
        readonly List<LegacySettlementState> villages=new List<LegacySettlementState>();
        readonly List<TradeTransactionDto> cargo=new List<TradeTransactionDto>();
        readonly List<TradeTransactionDto> expeditions=new List<TradeTransactionDto>();
        int serial;
        public int Clock { get; private set; }
        public int Count => villages.Count;
        public int Pending => cargo.Count;
        public int Stock(int index,int resource)=>villages[index].Stock[resource];
        public int Reserve(int index)=>villages[index].SafetyReserveUnits();
        public int Workers(int index)=>villages[index].ActiveWorkers;
        public bool Exports(int index)=>villages[index].ExportEnabled[0];
        public void SetExports(int index,bool enabled)
        {
            if((uint)index>=Count) throw new ArgumentOutOfRangeException();
            for(int i=0;i<4;i++) villages[index].ExportEnabled[i]=enabled;
        }
        public bool HasTech(string id)=>villages.Exists(v=>v.CompletedTechIds.Contains(id));
        public bool Won(string id)=>villages.Exists(v=>v.ZoneId==id);
        internal void ReturnToSource(int item)=>villages[Count-1].Stock[item]++;

        public DynastyRoad(CampaignCatalog catalog,ZoneRules stone,RouteState state=null)
        {
            this.catalog=catalog;
            this.stone=stone;
            if(state==null) return;
            Clock=state.clock;
            serial=state.serial;
            if(Clock<0 || serial<0 || state.settlements==null || state.settlements.Length>2 ||
               state.expeditions?.Length!=state.settlements.Length || state.cargo==null)
                throw new ArgumentException("Invalid route history");
            var ids=new HashSet<string>();
            for(int i=0;i<state.settlements.Length;i++)
            {
                var dto=state.settlements[i];
                var trip=state.expeditions[i];
                var from=catalog.Zones[i];
                var to=catalog.Zones[i+1];
                if(dto==null || trip==null || dto.isMaterialized || dto.zoneId!=from.id || dto.epochId!=from.epochId ||
                   dto.activeWorkers<1 || dto.capacity<=0 ||
                   ((i==0 && stone.RiverCrossing || dto.lastSimSnapshot?.highland==true)?dto.lastSimSnapshot?.civilians==null ||
                       Array.FindAll(dto.lastSimSnapshot.civilians,c=>c!=null && c.owner==(int)Own &&
                           !c.dependent && IsActive(c)).Length!=dto.activeWorkers:
                       dto.activeWorkers>stone.populationLimit) ||
                   dto.reservePercent!=catalog.Legacy.reservePercent || !Amounts(dto.stock,4) ||
                   dto.exportEnabled?.Length!=4 || !Amounts(dto.totalGatheredLegacy,3) ||
                   !Amounts(dto.totalConsumedLegacy,4) || !Amounts(dto.totalExported,4) ||
                   !Amounts(dto.depositRemaining,3) || dto.lastSimSnapshot?.outcome!=(int)ZoneOutcome.Victory ||
                   trip.kind!=(int)TradeTxKind.Expedition || trip.sourceZoneId!=from.id || trip.targetZoneId!=to.id ||
                   trip.status!=(int)TradeTxStatus.Delivered || !Amounts(trip.goods,4) ||
                   ArraySum(trip.goods)>to.expeditionCapGoods ||
                   (uint)trip.extraWorkers>to.expeditionCapPeople || trip.meleeFighters<0 || trip.rangedFighters<0 ||
                   (long)trip.meleeFighters+trip.rangedFighters>to.expeditionCapFighters ||
                   string.IsNullOrEmpty(trip.txId) || !ids.Add(trip.txId))
                    throw new ArgumentException("Invalid settled zone");
                villages.Add(LegacySettlementState.Restore(dto));
                expeditions.Add(trip.Clone());
            }
            var sources=new HashSet<string>();
            foreach(var tx in state.cargo)
            {
                if(tx==null || !Won(tx.sourceZoneId) || !sources.Add(tx.sourceZoneId) ||
                   string.IsNullOrEmpty(tx.txId) || !ids.Add(tx.txId) || tx.sourceZoneId==tx.targetZoneId ||
                   tx.kind!=(int)TradeTxKind.LegacyExport || tx.status!=(int)TradeTxStatus.Pending ||
                   !Amounts(tx.goods,4) || tx.dispatchTick<0 || tx.dispatchTick>Clock ||
                   Array.Exists(tx.goods,n=>n>catalog.Legacy.routeTransportCapacity) ||
                   tx.arrivalTick-tx.dispatchTick!=catalog.Legacy.routeTravelTicks ||
                   tx.targetZoneId!=catalog.Zones[Count].id && !Won(tx.targetZoneId))
                    throw new ArgumentException("Invalid shipment");
                cargo.Add(tx.Clone());
            }
        }

        static bool Amounts(int[] values,int size)=>values?.Length==size && Array.TrueForAll(values,n=>n>=0);
        static long ArraySum(int[] goods)=>(long)goods[0]+goods[1]+goods[2]+goods[3];

        public RouteState Export()=>new RouteState
        {
            clock=Clock,serial=serial,settlements=villages.ConvertAll(v=>v.Export()).ToArray(),
            cargo=cargo.ConvertAll(t=>t.Clone()).ToArray(),expeditions=expeditions.ConvertAll(t=>t.Clone()).ToArray()
        };

        public void Tick(ZoneSimulation current)
        {
            Clock++;
            for(int i=cargo.Count-1;i>=0;i--)
            {
                var tx=cargo[i];
                if(tx.arrivalTick>Clock) continue;
                if(tx.targetZoneId==catalog.Zones[Count].id)
                {
                    var accepted=current.CreditExternalDelivery(Own,tx.goods,0,0,0);
                    for(int r=0;r<4;r++) tx.goods[r]-=accepted[r];
                }
                else
                {
                    var village=villages.Find(v=>v.ZoneId==tx.targetZoneId);
                    for(int r=0;r<4;r++)
                    {
                        int n=Math.Min(tx.goods[r],Math.Max(0,village.Capacity-village.Stock[r]));
                        village.Stock[r]+=n;
                        tx.goods[r]-=n;
                    }
                }
                if(Array.TrueForAll(tx.goods,n=>n==0)) cargo.RemoveAt(i);
            }
            var cfg=catalog.Legacy;
            if(Clock%cfg.stepIntervalTicks!=0) return;
            foreach(var v in villages)
            {
                bool busy=cargo.Exists(c=>c.sourceZoneId==v.ZoneId);
                bool[] enabled=busy?(bool[])v.ExportEnabled.Clone():null;
                if(busy) Array.Clear(v.ExportEnabled,0,4);
                int[] goods=v.StepActivePlayInterval(stone,cfg,Clock);
                if(busy) Array.Copy(enabled,v.ExportEnabled,4);
                if(Array.TrueForAll(goods,n=>n==0)) continue;
                cargo.Add(new TradeTransactionDto{txId="route-"+(++serial),kind=(int)TradeTxKind.LegacyExport,
                    dispatchTick=Clock,arrivalTick=Clock+cfg.routeTravelTicks,goods=goods,
                    sourceZoneId=v.ZoneId,targetZoneId=catalog.Zones[Count].id});
            }
        }

        public ExpeditionResult Check(FrontRun run,ExpeditionManifest m)
        {
            if(!run.Peaceful || Count>=2 || m==null || !Amounts(m.goods,4) || m.extraWorkers<0 ||
               m.meleeFighters<0 || m.rangedFighters<0) return ExpeditionResult.InvalidManifest;
            var target=catalog.Zones[Count+1];
            if(m.sourceLegacyZoneId!=catalog.Zones[Count].id || m.targetZoneId!=target.id)
                return ExpeditionResult.ZoneLocked;
            long total=0;
            for(int i=0;i<4;i++)
            {
                total+=m.goods[i];
                if(m.goods[i]>run.Camp.Free(i)) return ExpeditionResult.InsufficientSource;
                if(m.goods[i]+target.startPackage[i]>stone.baseCapacity) return ExpeditionResult.ExceedsCapacity;
            }
            if(total>target.expeditionCapGoods || m.extraWorkers>target.expeditionCapPeople ||
               (long)m.meleeFighters+m.rangedFighters>target.expeditionCapFighters)
                return ExpeditionResult.ExceedsCapacity;
            int melee=0,ranged=0;
            foreach(var u in run.Zone.Fighters)
                if(u.Owner==Own && u.State==UnitState.Active)
                { if(u.Kind==UnitKind.Melee) melee++; else ranged++; }
            return run.Zone.ActiveCivilianCount(Own)<=m.extraWorkers || melee<m.meleeFighters || ranged<m.rangedFighters?
                ExpeditionResult.InsufficientSource:ExpeditionResult.Ok;
        }

        static bool IsActive(CivilianDto c)=>c.task!=(int)CivilianJob.Fleeing && c.task!=(int)CivilianJob.Exited;

        // Called on the proposed next campaign only. The source remains playable until the save commits.
        internal void Depart(FrontRun source,FrontRun destination,ExpeditionManifest m,List<int> workers)
        {
            if(Check(source,m)!=ExpeditionResult.Ok || workers.Count!=m.extraWorkers)
                throw new ArgumentException("Invalid expedition");
            var from=catalog.Zones[Count];
            var v=LegacySettlementState.CaptureFromConqueredZone(from.id,from.epochId,source.Zone,null,catalog.Legacy.reservePercent);
            var snap=v.LastSimSnapshot;
            if(source.Zone.Borders) snap.pioneers=new[]{new PioneerOrder(),new PioneerOrder()};
            // Close local jobs and release reservations once when changing simulation model.
            foreach(var c in snap.civilians)
            {
                if(c.owner!=(int)Own || !IsActive(c)) continue;
                for(int r=0;r<4;r++) { v.Stock[r]+=c.bag[r]; c.bag[r]=0; }
                c.task=workers.Contains(c.id)?(int)CivilianJob.Exited:(int)CivilianJob.Idle;
                c.foodCargo=0;
                c.from=c.target=c.cell;
                c.travelLeft=0;
                c.timer=0;
                c.item=c.targetBuildingId=c.targetDepositCell=-1;
            }
            foreach(var d in snap.deposits) d.reservedByWorkerId=-1;
            foreach(var b in snap.buildings)
            {
                b.heldFood=0;
                b.workerId=-1;
                if(b.hutState==(int)ConstructionState.InTransit || b.hutState==(int)ConstructionState.Reserved)
                    b.hutState=(int)ConstructionState.NeedsStock;
            }
            int melee=m.meleeFighters,ranged=m.rangedFighters;
            foreach(var u in snap.fighters)
                if(u.owner==(int)Own && u.state==(int)UnitState.Active)
                {
                    if(u.kind==0 && melee>0) melee--;
                    else if(u.kind==1 && ranged>0) ranged--;
                    else continue;
                    u.state=(int)UnitState.Withdrawn;
                }
            if(!v.TryDebitExpedition(m.goods,workers.Count)) throw new InvalidOperationException("Insufficient stock");
            var f=snap.factions[0];
            // Legacy settlements and expeditions account for food as a single good.
            f.fish=f.meat=0;
            Array.Copy(v.Stock,f.stock,4);
            Array.Clear(f.reserved,0,4);
            Array.Clear(f.incoming,0,4);
            var accepted=destination.Zone.CreditExternalDelivery(Own,m.goods,workers.Count,m.meleeFighters,m.rangedFighters);
            for(int i=0;i<4;i++) if(accepted[i]!=m.goods[i]) throw new InvalidOperationException("Incomplete transfer");
            villages.Add(v);
            expeditions.Add(new TradeTransactionDto{txId="departure-"+(++serial),kind=(int)TradeTxKind.Expedition,
                dispatchTick=Clock,arrivalTick=Clock,sourceZoneId=from.id,targetZoneId=m.targetZoneId,goods=accepted,
                extraWorkers=workers.Count,meleeFighters=m.meleeFighters,rangedFighters=m.rangedFighters,status=(int)TradeTxStatus.Delivered});
        }
    }
}
