using System;
using System.Collections.Generic;
using Lumen.Campaign;
using Lumen.Simulation;

namespace Lumen.Networking
{
    [Serializable]
    public sealed class CoopSettlement
    {
        public int seat, melee, ranged;
        public LegacySettlementDto state;
    }

    public sealed partial class CoopHost
    {
        readonly CampaignCatalog catalog;
        readonly int[][] plans;
        string campaignZone;
        DifficultyLevel destinationDifficulty;
        readonly List<(int seat, int melee, int ranged, LegacySettlementState state)> settlements =
            new List<(int,int,int,LegacySettlementState)>();

        public string CampaignZone => campaignZone;
        public int ReadyMask => departures;
        public DifficultyLevel NextDifficulty => departures==0 ? Sim.Difficulty : destinationDifficulty;
        public ZoneDefinition NextZone
        {
            get
            {
                if(catalog==null) return null;
                var epoch=catalog.GetEpoch(catalog.GetZone(campaignZone).epochId);
                foreach(var z in catalog.Zones)
                    if(z.unlockAfterZoneId==campaignZone) return z;
                foreach(var z in catalog.Zones)
                    if(z.epochId==epoch.nextEpochId && string.IsNullOrEmpty(z.unlockAfterZoneId)) return z;
                return null;
            }
        }

        public bool CanTravel
        {
            get
            {
                var target=NextZone;
                if(target==null || Sim.Outcome!=ZoneOutcome.Victory) return false;
                var current=catalog.GetZone(campaignZone);
                if(target.epochId==current.epochId) return true;
                var epoch=catalog.GetEpoch(current.epochId);
                foreach(var id in epoch.requiredZoneIds)
                    if(id!=campaignZone && !settlements.Exists(x=>x.state.ZoneId==id)) return false;
                for(int seat=0;seat<Sim.PlayerCount;seat++)
                    foreach(var tech in epoch.requiredKeyTechIds)
                        if(!Sim.Faction(Sim.PlayerAt(seat)).Research.IsCompleted(tech)) return false;
                return true;
            }
        }

        public int[] AvailableCargo(int seat)
        {
            var id=Sim.PlayerAt(seat);
            var f=Sim.Faction(id);
            var a=new int[7];
            if(Sim.Eliminated(id)) return a;
            for(int i=0;i<4;i++) a[i]=f.Free(i);
            a[4]=Math.Max(0,Sim.ActiveCivilianCount(id)-1);
            foreach(var u in Sim.Fighters)
                if(u.Owner==id && u.State==UnitState.Active) a[u.Kind==UnitKind.Melee?5:6]++;
            return a;
        }

        bool PrepareDeparture(int seat,CoopOrder o)
        {
            var target=NextZone;
            if(!CanTravel || o.destination!=target.id || o.cargo?.Length!=7 ||
               (uint)o.difficulty>3 || (departures!=0 && destinationDifficulty!=o.difficulty)) return false;
            var available=AvailableCargo(seat);
            var c=o.cargo;
            for(int i=0;i<7;i++)
                if(c[i]<0 || c[i]>available[i]) return false;
            if(c[0]+c[1]+c[2]+c[3]>target.expeditionCapGoods || c[4]>target.expeditionCapPeople ||
               c[5]+c[6]>target.expeditionCapFighters || c[4]+Sim.Rules.initialPeople>Sim.Rules.populationLimit ||
               c[5]+c[6]>Sim.Rules.fighterLimit) return false;
            for(int i=0;i<4;i++) if(c[i]+target.startPackage[i]>Sim.Rules.baseCapacity) return false;
            Votes=0;
            Proposal=-1;
            destinationDifficulty=o.difficulty;
            plans[seat]=(int[])c.Clone();
            departures |= 1<<seat;
            if(departures!=(1<<online.Length)-1) return true;
            try { return Travel(target); }
            finally { ClearVotes(); }
        }

        bool Travel(ZoneDefinition target)
        {
            // Assemble the next timeline in isolation. Keep the last victory intact on any write error.
            var source=catalog.GetZone(campaignZone);
            var rules=CampaignSession.BuildRulesForZone(Sim.Rules,target);
            var zone=new ZoneSimulation(rules,destinationDifficulty,Sim.EnemyPersonality,(ulong)target.defaultSeed,
                Sim.PlayerCount,Sim.EnemyCount);
            var next=new CoopHost(zone,flux,json,disk,path,catalog) {
                campaignZone=target.id, ledger=ledger, generation=generation, Revision=Revision+1, sequences=sequences };
            next.settlements.AddRange(settlements);
            for(int i=0;i<plans.Length;i++)
            {
                var id=Sim.PlayerAt(i);
                var old=LegacySettlementState.CaptureFromConqueredZone(source.id,source.epochId,Sim,null,catalog.Legacy.reservePercent,id);
                var a=AvailableCargo(i);
                var c=plans[i];
                var goods=new[] { c[0],c[1],c[2],c[3] };
                if(!Sim.Eliminated(id) && !old.TryDebitExpedition(goods,c[4])) return false;
                next.settlements.Add((i,a[5]-c[5],a[6]-c[6],old));
                if(target.epochId==source.epochId)
                    zone.Faction(id).Research.RestoreState(Sim.Faction(id).Research.ExportState());
                var received=zone.CreditExternalDelivery(id,goods,c[4],c[5],c[6]);
                for(int r=0;r<4;r++) if(received[r]!=goods[r]) return false;
            }
            next.history.Clear();
            next.history.Add(next.Frame());
            next.Save();
            Sim=zone;
            bots=next.bots;
            zoneId=next.zoneId;
            campaignZone=target.id;
            content=next.content;
            Revision=next.Revision;
            generation=next.generation;
            history.Clear();
            history.AddRange(next.history);
            shipments.Clear();
            settlements.Clear();
            settlements.AddRange(next.settlements);
            return true;
        }

        public CoopSettlement[] CaptureSettlements() => settlements.ConvertAll(x=>new CoopSettlement {
            seat=x.seat,melee=x.melee,ranged=x.ranged,state=x.state.Export() }).ToArray();

        void RestoreSettlements(CoopFrame frame)
        {
            settlements.Clear();
            if(frame.settlements==null) return;
            foreach(var row in frame.settlements)
                settlements.Add((row.seat,row.melee,row.ranged,LegacySettlementState.Restore(row.state)));
        }

        void AdvanceSettlements()
        {
            if(catalog==null || Sim.Outcome!=ZoneOutcome.Ongoing || Sim.Tick%catalog.Legacy.stepIntervalTicks!=0) return;
            foreach(var row in settlements)
            {
                var old=row.state;
                var id=Sim.PlayerAt(row.seat);
                var receiver=Sim.Faction(id);
                var goods=old.StepActivePlayInterval(Sim.Rules,catalog.Legacy,Sim.Tick);
                for(int i=0;i<4;i++)
                {
                    if(goods[i]==0) continue;
                    int room=Sim.Eliminated(id)?0:Math.Max(0,Sim.CapacityOf(id)-receiver.Stock[i]-receiver.Incoming[i]);
                    int n=Math.Min(room,goods[i]);
                    old.Stock[i]+=goods[i]-n;
                    old.TotalExported[i]-=goods[i]-n;
                    if(n==0) continue;
                    receiver.Incoming[i]+=n;
                    shipments.Add(new Shipment{to=row.seat,item=i,amount=n,due=Sim.Tick+catalog.Legacy.routeTravelTicks});
                }
            }
        }
    }
}
