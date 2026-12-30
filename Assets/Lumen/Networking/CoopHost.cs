using System;
using System.Collections.Generic;
using System.IO;
using Lumen.AI;
using Lumen.Campaign;
using Lumen.Persistence;
using Lumen.Progression;
using Lumen.Simulation;

namespace Lumen.Networking
{
    public enum CoopAction { Command, SendGoods, Rewind, Depart, WithdrawDeparture }

    [Serializable]
    public sealed class CoopOrder
    {
        public int sequence, revision, tick, recipient, resource, amount, targetTick, cost;
        public CoopAction action;
        public ZoneCommand command;
        public int[] cargo;
        public DifficultyLevel difficulty;
        public string destination;
    }

    [Serializable]
    public struct Shipment
    {
        public int to, item, amount, due;
    }

    [Serializable]
    public sealed class CoopFrame
    {
        // Keep team metadata outside the checksummed M4 solo format.
        public int players, enemies;
        public ZoneSimulationDto zone;
        public ZoneAiDto[] bots;
        public Shipment[] shipments;
        public CoopSettlement[] settlements;
    }

    [Serializable]
    public sealed class CoopSave
    {
        public int schema, generation, revision;
        public string content, zoneId;
        public string campaignZone, catalogVersion;
        public MetaLedgerDto ledger;
        public CoopFrame current;
        public CoopFrame[] history;
        public int[] sequences;
        public bool departed;
    }

    // Only the host advances the clock. Commands run serially between fixed ticks.
    public sealed partial class CoopHost
    {
        public ZoneSimulation Sim { get; private set; }
        public int Revision { get; private set; }
        public bool Departed { get; private set; }
        public int Balance => ledger.Balance;
        public int Proposal { get; private set; } = -1;
        public int Votes { get; private set; }
        public bool EveryoneOnline => Array.IndexOf(online,false)<0;
        public int Sequence(int seat) => sequences[seat];
        public int LastCheckpoint => history.FindLast(f => f.zone.tick < Sim.Tick)?.zone.tick ?? -1;

        readonly FluxRules flux;
        readonly ISaveSerializer json;
        readonly ISaveStorage disk;
        readonly string path;
        string content;
        readonly bool[] online;
        readonly List<CoopFrame> history = new List<CoopFrame>();
        string zoneId = Guid.NewGuid().ToString("N");
        int[] sequences;
        int generation, price, departures;
        ZoneAiController[] bots;
        List<Shipment> shipments = new List<Shipment>();
        MetaLedger ledger = new MetaLedger();

        public CoopHost(ZoneSimulation sim, FluxRules rules, ISaveSerializer serializer, ISaveStorage storage, string savePath,
            CampaignCatalog campaign=null)
        {
            if(sim.PlayerCount<2) throw new ArgumentException("Coop requires allied seats.");
            rules.Validate();
            Sim=sim;
            flux=rules;
            json=serializer;
            disk=storage;
            path=savePath;
            catalog=campaign;
            campaignZone=campaign?.Zones[0].id;
            plans=new int[sim.PlayerCount][];
            content=sim.Rules.ComputeContentHash()+"/"+flux.contentVersion;
            sequences=new int[sim.PlayerCount];
            online=new bool[sim.PlayerCount];
            online[0]=true;
            bots=new ZoneAiController[sim.EnemyCount];
            for(int i=0;i<bots.Length;i++) bots[i]=new ZoneAiController(sim.EnemyAt(i),(AiPersonality)i);
            history.Add(Frame());
        }

        public void Connect(int seat, bool connected)
        {
            if(seat<=0 || seat>=online.Length) return;
            online[seat]=connected;
            if(!connected) ClearVotes();
        }

        void ClearVotes()
        {
            Proposal=-1;
            Votes=departures=0;
            Array.Clear(plans,0,plans.Length);
        }

        public bool Submit(int seat, CoopOrder o)
        {
            if(o==null || (uint)seat>=online.Length || !online[seat] || Departed ||
                o.revision!=Revision || o.sequence!=sequences[seat]+1 ||
                o.tick>Sim.Tick || o.tick<Sim.Tick-Sim.Rules.tickHz*2) return false;
            sequences[seat]=o.sequence;
            var id=Sim.PlayerAt(seat);
            switch(o.action)
            {
                case CoopAction.Command:
                    if(departures!=0) return false;
                    var c=o.command;
                    if(catalog!=null && Sim.Outcome==ZoneOutcome.Victory && c!=null && c.Actor==id &&
                        c.Kind==ZoneCommandKind.StartResearch)
                        return Sim.RequestSettlementResearch(id,c.TechId)==ZoneResult.Ok;
                    return c!=null && c.Actor==id && (uint)c.Cell<ZoneSimulation.CellCount &&
                        (uint)c.Formation<=3 && (uint)c.UnitKind<=1 && (uint)c.BuildingKind<=6 &&
                        (c.UnitIds==null || c.UnitIds.Length<=128) && Sim.Execute(c)==ZoneResult.Ok;
                case CoopAction.SendGoods:
                    return Send(id,o);
                case CoopAction.Rewind:
                    if(departures!=0) return false;
                    return Vote(seat,o.targetTick,o.cost);
                case CoopAction.WithdrawDeparture:
                    departures &= ~(1<<seat);
                    plans[seat]=null;
                    return true;
                case CoopAction.Depart:
                    if(!EveryoneOnline || Sim.Outcome!=ZoneOutcome.Victory) return false;
                    if(NextZone!=null) return PrepareDeparture(seat,o);
                    departures |= 1<<seat;
                    if(departures==(1<<online.Length)-1)
                    {
                        Persist(Frame(),ledger,Revision,history.ToArray(),true);
                        Departed=true;
                    }
                    return true;
                default: return false;
            }
        }

        bool Send(FactionId sender, CoopOrder o)
        {
            var dest=Sim.PlayerAt(o.recipient);
            int i=o.resource, n=o.amount;
            if(Sim.Outcome!=ZoneOutcome.Ongoing || sender==dest || dest==FactionId.None ||
                (uint)i>=4 || n<=0 || Sim.Eliminated(sender) || Sim.Eliminated(dest) ||
                Sim.PrimaryStoreOf(sender)==null || Sim.PrimaryStoreOf(dest)==null) return false;
            var a=Sim.Faction(sender);
            var b=Sim.Faction(dest);
            if(n>a.Free(i) || n>Sim.CapacityOf(dest)-b.Stock[i]-b.Incoming[i]) return false;
            a.Stock[i]-=n;
            a.Spent[i]+=n;
            b.Incoming[i]+=n;
            shipments.Add(new Shipment{to=o.recipient,item=i,amount=n,due=Sim.Tick+2*Sim.Rules.tickHz});
            return true;
        }

        public void Advance()
        {
            if(Sim.Outcome==ZoneOutcome.Victory && catalog!=null && departures==0 && !Departed)
            {
                for(int seat=0;seat<online.Length;seat++)
                    if(!string.IsNullOrEmpty(Sim.Faction(Sim.PlayerAt(seat)).Research.ActiveTechId))
                    {
                        Sim.AdvancePeacefulSettlement();
                        break;
                    }
                return;
            }
            if(Sim.Outcome!=ZoneOutcome.Ongoing) return;
            foreach(var bot in bots) bot.Step(Sim);
            Sim.Advance();
            AdvanceSettlements();
            for(int j=shipments.Count-1;j>=0;j--)
            {
                var s=shipments[j];
                if(s.due>Sim.Tick && Sim.Outcome==ZoneOutcome.Ongoing) continue;
                var receiver=Sim.Faction(Sim.PlayerAt(s.to));
                receiver.Incoming[s.item]-=s.amount;
                receiver.Stock[s.item]+=s.amount;
                receiver.ExternalReceived[s.item]+=s.amount;
                shipments.RemoveAt(j);
            }
            if(Proposal>=0 && Quote(Proposal)!=price) ClearVotes();
            if(Sim.Outcome==ZoneOutcome.Victory)
                ledger.ClaimVictoryReward(zoneId+":win",flux.victoryRewardFlux,"coop-"+Revision,zoneId,Sim.Tick);
            if(Sim.Tick%flux.snapshotIntervalTicks==0)
            {
                history.Add(Frame());
                while(history.Count>flux.maxSnapshotsKept) history.RemoveAt(0);
            }
            if(Sim.Outcome!=ZoneOutcome.Ongoing) Save();
        }

        public int Quote(int tick)
        {
            int age=Sim.Tick-tick;
            return age>0 && age<=flux.MaxRewindTicks(ledger.RangeUpgradeTier) &&
                history.Exists(f=>f.zone.tick==tick) ? flux.CalculateRewindCost(age) : -1;
        }

        bool Vote(int seat,int tick,int cost)
        {
            if(!EveryoneOnline || cost<=0 || cost>Balance || Quote(tick)!=cost ||
                (Proposal>=0 && Proposal!=tick)) return false;
            Proposal=tick;
            price=cost;
            Votes |= 1<<seat;
            if(Votes!=(1<<online.Length)-1) return true;
            ClearVotes();
            var next=ledger.Clone();
            if(!next.TryDebitRewind(cost,"coop-"+Revision,"coop-"+(Revision+1),zoneId,Sim.Tick,tick)) return false;
            var past=history.FindAll(f=>f.zone.tick<=tick);
            var frame=past[past.Count-1];
            var restored=ZoneSimulation.RestoreFromSnapshot(Sim.Rules,frame.zone,frame.players,frame.enemies);
            var ai=Array.ConvertAll(frame.bots,ZoneAiController.RestoreFromState);
            Persist(frame,next,Revision+1,past.ToArray(),false);
            Sim=restored;
            bots=ai;
            shipments=new List<Shipment>(frame.shipments);
            RestoreSettlements(frame);
            ledger=next;
            Revision++;
            history.Clear();
            history.AddRange(past);
            return true;
        }

        CoopFrame Frame() => new CoopFrame {players=Sim.PlayerCount,enemies=Sim.EnemyCount,
            zone=Sim.ExportSnapshot(),bots=Array.ConvertAll(bots,b=>b.ExportState()),
            shipments=shipments.ToArray(),settlements=CaptureSettlements()};

        public void Save() => Persist(Frame(),ledger,Revision,history.ToArray(),Departed);

        void Persist(CoopFrame frame, MetaLedger meta, int rev, CoopFrame[] past, bool done)
        {
            var data=new CoopSave {schema=catalog==null?1:2,content=content,generation=generation+1,zoneId=zoneId,
                campaignZone=campaignZone,catalogVersion=catalog?.Data.contentVersion,
                ledger=meta.Export(),current=frame,history=past,sequences=sequences,revision=rev,departed=done};
            string file=path+"."+((generation+1)%2);
            disk.WriteTemp(file+".tmp",json.ToJson(data));
            disk.ReplaceAtomic(file+".tmp",file);
            generation++;
        }

        public static CoopHost Resume(ZoneRules rules, FluxRules flux, ISaveSerializer json, ISaveStorage disk,string path,
            CampaignCatalog campaign=null)
        {
            CoopSave best=null;
            for(int i=0;i<2;i++)
            {
                string file=path+"."+i;
                if(!disk.Exists(file)) continue;
                try
                {
                    var data=json.FromJson<CoopSave>(disk.ReadAllText(file));
                    if(data!=null && data.generation>0 && (best==null || data.generation>best.generation)) best=data;
                }
                catch(ArgumentException) { } // incomplete JSON, try the other generation
            }
            if(best==null) throw new InvalidDataException("No compatible cooperative save.");
            if(best.schema==2)
            {
                if(campaign==null || campaign.Data.contentVersion!=best.catalogVersion ||
                    !Array.Exists(campaign.Data.zones,z=>z.id==best.campaignZone))
                    throw new InvalidDataException("Incompatible campaign.");
                rules=CampaignSession.BuildRulesForZone(rules,campaign.GetZone(best.campaignZone));
            }
            else if(best.schema!=1) throw new InvalidDataException("Unknown cooperative save version.");
            if(best.content!=rules.ComputeContentHash()+"/"+flux.contentVersion)
                throw new InvalidDataException("Incompatible zone rules.");
            var sim=ZoneSimulation.RestoreFromSnapshot(rules,best.current.zone,best.current.players,best.current.enemies);
            var host=new CoopHost(sim,flux,json,disk,path,campaign) {
                ledger=MetaLedger.Restore(best.ledger),generation=best.generation,zoneId=best.zoneId,
                sequences=best.sequences,Revision=best.revision+1,Departed=best.departed,
                bots=Array.ConvertAll(best.current.bots,ZoneAiController.RestoreFromState),
                shipments=new List<Shipment>(best.current.shipments)};
            if(best.schema==2) host.campaignZone=best.campaignZone;
            if(best.schema==1 && host.NextZone!=null) host.Departed=false;
            host.RestoreSettlements(best.current);
            host.history.Clear();
            host.history.AddRange(best.history);
            return host;
        }
    }
}
