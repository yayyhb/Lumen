using System;
using System.Collections.Generic;
using Lumen.Simulation;

namespace Lumen.Campaign
{
    [Serializable]
    public sealed class CampaignStepDto
    {
        public int tick, nextTxId;
        public LegacySettlementDto[] settlements;
        public TradeTransactionDto[] ledger;
    }

    [Serializable]
    public sealed class CampaignProgressDto
    {
        public int version;
        public string catalogVersion;
        public string[] films;
        public CampaignStepDto current;
        public CampaignStepDto[] history;
    }

    public sealed partial class CampaignSession
    {
        public bool RestartCurrentEpoch(DifficultyLevel difficulty,AiPersonality personality,ulong seed)
        {
            if(ActiveSession==null || ActiveSession.Sim.Outcome!=ZoneOutcome.Defeat) return false;
            var first=Catalog.GetZone(Catalog.GetEpoch(CurrentEpochId).requiredZoneIds[0]);
            var progress=ExportProgress(0);
            var row=progress.current;
            row.settlements=Array.FindAll(row.settlements,s=>s.epochId!=CurrentEpochId);
            foreach(var tx in row.ledger)
                if(tx.status==(int)TradeTxStatus.Pending && tx.targetZoneId==ActiveZoneId)
                {
                    var source=Array.Find(row.settlements,s=>s.zoneId==tx.sourceZoneId);
                    if(source!=null)
                        for(int i=0;i<4;i++)
                        {
                            source.stock[i]+=tx.goods[i];
                            source.totalExported[i]-=tx.goods[i];
                        }
                    tx.status=(int)TradeTxStatus.Cancelled;
                }
            progress.history=Array.Empty<CampaignStepDto>();
            if(!ActiveSession.RestartEpoch(difficulty,personality,seed,BuildRulesForZone(baseZoneRules,first),
                first.id,progress)) return false;
            foreach(var z in Catalog.Zones)
                if(z.epochId==CurrentEpochId)
                {
                    unlockedZoneIds.Remove(z.id);
                    wonZoneIds.Remove(z.id);
                }
            completedKeyTechIds.Clear();
            ActiveZoneId=first.id;
            unlockedZoneIds.Add(first.id);
            RestoreProgress(progress);
            RecordCampaignCheckpoint();
            return true;
        }

        void AttachCampaign()
        {
            ActiveSession.StepCampaign=StepLegacyAggregatesAndDeliveries;
            ActiveSession.CaptureCampaign=()=>ExportProgress(ActiveSession.Sim.Tick);
        }

        internal CampaignProgressDto ExportProgress(int tick)
        {
            var zones=new List<string>(legacies.Keys);
            zones.Sort(StringComparer.Ordinal);
            var current=new CampaignStepDto {tick=tick,nextTxId=nextTxId,
                settlements=zones.ConvertAll(k=>legacies[k].Export()).ToArray(),
                ledger=tradeLedger.ConvertAll(t=>t.Clone()).ToArray()};
            var frames=new List<CampaignStepDto>();
            foreach(var cp in campaignCheckpoints)
            {
                if(cp.Tick>tick) continue;
                var past=new List<LegacySettlementDto>();
                foreach(string id in zones)
                {
                    var copy=cp.Legacies[id].Clone();
                    // The retired map is immutable during this active zone. Store it once.
                    copy.lastSimSnapshot=null;
                    copy.lastAiSnapshot=null;
                    past.Add(copy);
                }
                frames.Add(new CampaignStepDto{tick=cp.Tick,nextTxId=cp.NextTxId,
                    settlements=past.ToArray(),ledger=cp.Ledger.ToArray()});
            }
            var films=new List<string>(watchedFilmIds);
            films.Sort(StringComparer.Ordinal);
            return new CampaignProgressDto {version=1,catalogVersion=Catalog.Data.contentVersion,
                films=films.ToArray(),current=current,history=frames.ToArray()};
        }

        void RestoreProgress(CampaignProgressDto data)
        {
            if(data.catalogVersion!=Catalog.Data.contentVersion)
                throw new InvalidOperationException("Incompatible campaign data.");
            watchedFilmIds.UnionWith(data.films);
            legacies.Clear();
            foreach(var dto in data.current.settlements)
            {
                legacies.Add(dto.zoneId,LegacySettlementState.Restore(dto));
                wonZoneIds.Add(dto.zoneId);
                unlockedZoneIds.Add(dto.zoneId);
                completedKeyTechIds.UnionWith(dto.completedTechIds);
            }
            nextTxId=data.current.nextTxId;
            tradeLedger.Clear();
            foreach(var tx in data.current.ledger) tradeLedger.Add(tx.Clone());
            campaignCheckpoints.Clear();
            foreach(var frame in data.history)
            {
                var old=new Dictionary<string,LegacySettlementDto>(StringComparer.Ordinal);
                foreach(var dto in frame.settlements)
                {
                    var copy=dto.Clone();
                    copy.lastSimSnapshot=legacies[dto.zoneId].LastSimSnapshot;
                    copy.lastAiSnapshot=legacies[dto.zoneId].LastAiSnapshot;
                    old.Add(dto.zoneId,copy);
                }
                campaignCheckpoints.Add(new CampaignCheckpoint{Tick=frame.tick,NextTxId=frame.nextTxId,
                    Legacies=old,Ledger=new List<TradeTransactionDto>(frame.ledger)});
            }
        }
    }
}
