using System;
using System.Collections.Generic;
using Lumen.AI;
using Lumen.Persistence;
using Lumen.Progression;
using Lumen.Simulation;

namespace Lumen.Campaign
{
    public enum EpochGateStatus
    {
        Ready = 0,
        MissingZones = 1,
        MissingKeyTechs = 2,
        MissingBoth = 3,
        AlreadyFinalEpoch = 4
    }

    public enum ExpeditionResult
    {
        Ok = 0,
        ZoneLocked = 1,
        InvalidManifest = 2,
        ExceedsCapacity = 3,
        InsufficientSource = 4,
        SourceMaterialized = 5
    }

    [Serializable]
    public sealed class ExpeditionManifest
    {
        public string sourceLegacyZoneId = "";
        public string targetZoneId = "";
        public int[] goods = new int[4];
        public int extraWorkers;
        public int meleeFighters;
        public int rangedFighters;
    }

    sealed class CampaignCheckpoint
    {
        public int Tick;
        public int NextTxId;
        public Dictionary<string, LegacySettlementDto> Legacies;
        public List<TradeTransactionDto> Ledger;
    }

    // Coordinates multi-zone campaign, epoch transition gating, voluntary legacy revisits,
    // real-surplus legacy exports, atomic expedition transfers, and D04c timeline-bound rewinds.
    public sealed class CampaignSession
    {
        readonly ZoneRules baseZoneRules;
        readonly FluxRules fluxRules;
        readonly SaveManager saveManager;
        readonly ISaveStorage storage;
        readonly string savePath;
        readonly Dictionary<string, LegacySettlementState> legacies = new Dictionary<string, LegacySettlementState>(StringComparer.Ordinal);
        readonly HashSet<string> unlockedZoneIds = new HashSet<string>(StringComparer.Ordinal);
        readonly HashSet<string> wonZoneIds = new HashSet<string>(StringComparer.Ordinal);
        readonly HashSet<string> completedKeyTechIds = new HashSet<string>(StringComparer.Ordinal);
        readonly HashSet<string> completedEpochIds = new HashSet<string>(StringComparer.Ordinal);
        readonly HashSet<string> watchedFilmIds = new HashSet<string>(StringComparer.Ordinal);
        readonly List<TradeTransactionDto> tradeLedger = new List<TradeTransactionDto>();
        readonly List<CampaignCheckpoint> campaignCheckpoints = new List<CampaignCheckpoint>();
        int nextTxId = 1;
        MetaLedger storedMeta;

        public CampaignCatalog Catalog { get; }
        public MetaLedger Meta => ActiveSession != null ? ActiveSession.Meta : storedMeta;
        public string CurrentEpochId { get; private set; }
        public string ActiveZoneId { get; private set; } = "";
        public bool ActiveZoneIsLegacyRevisit { get; private set; }
        public TimelineSession ActiveSession { get; private set; }
        public string PendingFilmId { get; private set; } = "";
        public int LegacyMandatoryAlertsCount { get; private set; } // Product invariant: MUST stay 0!

        public IReadOnlyDictionary<string, LegacySettlementState> LegacySettlements => legacies;
        public IReadOnlyList<TradeTransactionDto> TradeLedger => tradeLedger;
        public IReadOnlyCollection<string> WonZoneIds => wonZoneIds;
        public IReadOnlyCollection<string> CompletedKeyTechIds => completedKeyTechIds;
        public IReadOnlyCollection<string> WatchedFilmIds => watchedFilmIds;

        public CampaignSession(
            CampaignCatalog catalog,
            ZoneRules baseZoneRules,
            FluxRules fluxRules,
            SaveManager saveManager,
            ISaveStorage storage,
            string savePath,
            MetaLedger existingMeta = null)
        {
            Catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            this.baseZoneRules = baseZoneRules ?? throw new ArgumentNullException(nameof(baseZoneRules));
            this.fluxRules = fluxRules ?? throw new ArgumentNullException(nameof(fluxRules));
            this.saveManager = saveManager ?? throw new ArgumentNullException(nameof(saveManager));
            this.storage = storage ?? throw new ArgumentNullException(nameof(storage));
            this.savePath = savePath ?? throw new ArgumentNullException(nameof(savePath));

            baseZoneRules.Validate();
            fluxRules.Validate();
            storedMeta = existingMeta ?? new MetaLedger();
            CurrentEpochId = catalog.Epochs[0].id;

            foreach (var z in catalog.Zones)
                if (z.unlockedByDefault) unlockedZoneIds.Add(z.id);
        }

        public bool IsZoneUnlocked(string zoneId) => unlockedZoneIds.Contains(zoneId ?? "");
        public bool IsZoneWon(string zoneId) => wonZoneIds.Contains(zoneId ?? "");
        public bool HasLegacy(string zoneId) => legacies.ContainsKey(zoneId ?? "");

        ZoneRules BuildRulesForZone(ZoneDefinition zdef)
        {
            // Clone base rules and apply zone-specific deposit & starting package data.
            var clone = new ZoneRules
            {
                contentVersion = baseZoneRules.contentVersion,
                status = baseZoneRules.status,
                tickHz = baseZoneRules.tickHz,
                attackIntervalTicks = baseZoneRules.attackIntervalTicks,
                gatherTicks = baseZoneRules.gatherTicks,
                workTicks = baseZoneRules.workTicks,
                workerStepTicks = baseZoneRules.workerStepTicks,
                baseCapacity = baseZoneRules.baseCapacity,
                initialPeople = baseZoneRules.initialPeople,
                perHome = baseZoneRules.perHome,
                populationLimit = baseZoneRules.populationLimit,
                fighterLimit = baseZoneRules.fighterLimit,
                buildingVision = baseZoneRules.buildingVision,
                workerVision = baseZoneRules.workerVision,
                startStock = (int[])zdef.startPackage.Clone(),
                depositAmounts = (int[])zdef.depositAmounts.Clone(),
                recipeTool = (int[])baseZoneRules.recipeTool.Clone(),
                workshopCost = (int[])baseZoneRules.workshopCost.Clone(),
                homeCost = (int[])baseZoneRules.homeCost.Clone(),
                civilOutpostCost = (int[])baseZoneRules.civilOutpostCost.Clone(),
                militaryOutpostCost = (int[])baseZoneRules.militaryOutpostCost.Clone(),
                barracksCost = (int[])baseZoneRules.barracksCost.Clone(),
                units = baseZoneRules.units,
                formations = baseZoneRules.formations,
                techs = baseZoneRules.techs,
                difficulties = baseZoneRules.difficulties
            };
            clone.Validate();
            return clone;
        }

        public ExpeditionResult ValidateExpedition(ExpeditionManifest manifest)
        {
            if (manifest == null || string.IsNullOrWhiteSpace(manifest.targetZoneId))
                return ExpeditionResult.InvalidManifest;
            if (!IsZoneUnlocked(manifest.targetZoneId))
                return ExpeditionResult.ZoneLocked;
            if (manifest.goods == null || manifest.goods.Length != 4 ||
                Array.Exists(manifest.goods, v => v < 0) ||
                manifest.extraWorkers < 0 || manifest.meleeFighters < 0 || manifest.rangedFighters < 0)
                return ExpeditionResult.InvalidManifest;

            var target = Catalog.GetZone(manifest.targetZoneId);
            int totalGoods = manifest.goods[0] + manifest.goods[1] + manifest.goods[2] + manifest.goods[3];
            int totalFighters = manifest.meleeFighters + manifest.rangedFighters;
            if (totalGoods > target.expeditionCapGoods ||
                manifest.extraWorkers > target.expeditionCapPeople ||
                totalFighters > target.expeditionCapFighters)
                return ExpeditionResult.ExceedsCapacity;

            bool requestsTransfer = totalGoods > 0 || manifest.extraWorkers > 0 || totalFighters > 0;
            if (!requestsTransfer) return ExpeditionResult.Ok;

            if (string.IsNullOrWhiteSpace(manifest.sourceLegacyZoneId) ||
                !legacies.TryGetValue(manifest.sourceLegacyZoneId, out var src))
                return ExpeditionResult.InsufficientSource;
            if (src.IsMaterialized) return ExpeditionResult.SourceMaterialized;

            if (src.ActiveWorkers - manifest.extraWorkers < 1) return ExpeditionResult.InsufficientSource;
            for (int r = 0; r < 4; r++)
                if (src.Stock[r] < manifest.goods[r]) return ExpeditionResult.InsufficientSource;

            return ExpeditionResult.Ok;
        }

        public ExpeditionResult StartZoneWithExpedition(
            string targetZoneId,
            DifficultyLevel difficulty,
            AiPersonality personality,
            ExpeditionManifest manifest = null,
            ulong? seedOverride = null)
        {
            if (!IsZoneUnlocked(targetZoneId)) return ExpeditionResult.ZoneLocked;
            if (ActiveSession != null)
                throw new InvalidOperationException("Depart the current active zone before starting another.");

            var zdef = Catalog.GetZone(targetZoneId);
            ExpeditionManifest effective = manifest ?? new ExpeditionManifest { targetZoneId = targetZoneId };
            effective.targetZoneId = targetZoneId;
            var check = ValidateExpedition(effective);
            if (check != ExpeditionResult.Ok) return check;

            var zoneRules = BuildRulesForZone(zdef);
            ulong seed = seedOverride ?? (ulong)zdef.defaultSeed;
            var session = new TimelineSession(
                zoneRules, fluxRules, saveManager, storage, savePath,
                difficulty, personality, seed, GameMode.Campaign, targetZoneId, Meta);

            // Atomic Expedition transfer: debit source legacy, log unique TransactionId, credit destination!
            int totalGoods = effective.goods[0] + effective.goods[1] + effective.goods[2] + effective.goods[3];
            int totalTransfer = totalGoods + effective.extraWorkers + effective.meleeFighters + effective.rangedFighters;
            if (totalTransfer > 0)
            {
                var src = legacies[effective.sourceLegacyZoneId];
                if (!src.TryDebitExpedition(effective.goods, effective.extraWorkers))
                    return ExpeditionResult.InsufficientSource;

                var accepted = session.Sim.CreditExternalDelivery(
                    FactionId.Player, effective.goods, effective.extraWorkers, effective.meleeFighters, effective.rangedFighters);

                // Refund any unaccepted storage overflow back to source legacy so ZERO goods vanish!
                for (int r = 0; r < 4; r++)
                {
                    int overflow = effective.goods[r] - accepted[r];
                    if (overflow > 0) src.Stock[r] += overflow;
                }

                tradeLedger.Add(new TradeTransactionDto
                {
                    txId = $"exp-{nextTxId++}",
                    kind = (int)TradeTxKind.Expedition,
                    sourceZoneId = src.ZoneId,
                    targetZoneId = targetZoneId,
                    timelineId = session.TimelineId,
                    goods = accepted,
                    extraWorkers = effective.extraWorkers,
                    meleeFighters = effective.meleeFighters,
                    rangedFighters = effective.rangedFighters,
                    dispatchTick = 0,
                    arrivalTick = 0,
                    status = (int)TradeTxStatus.Delivered
                });
            }

            ActiveSession = session;
            ActiveZoneId = targetZoneId;
            ActiveZoneIsLegacyRevisit = false;
            campaignCheckpoints.Clear();
            RecordCampaignCheckpoint();
            return ExpeditionResult.Ok;
        }

        // D04a: Explicit departure after victory (or after voluntary optimization) hands settlement off atomically to Legacy.
        public bool DepartActiveZoneToLegacy()
        {
            if (ActiveSession == null) return false;
            if (ActiveSession.Sim.Outcome != ZoneOutcome.Victory) return false;

            SyncCampaignProgressFromActive();
            var zdef = Catalog.GetZone(ActiveZoneId);
            var captured = LegacySettlementState.CaptureFromConqueredZone(
                ActiveZoneId, zdef.epochId, ActiveSession.Sim, ActiveSession.Ai, Catalog.Legacy.reservePercent);

            // Preserve any custom player export toggles if this was a voluntary revisit.
            if (legacies.TryGetValue(ActiveZoneId, out var previous))
            {
                previous.IsMaterialized = false;
                captured.ReservePercent = previous.ReservePercent;
                for (int r = 0; r < 4; r++) captured.ExportEnabled[r] = previous.ExportEnabled[r];
            }

            captured.IsMaterialized = false;
            legacies[ActiveZoneId] = captured;

            // Cancel any pending legacy shipments bound for the zone we are departing, refunding goods to their source legacy!
            for (int i = 0; i < tradeLedger.Count; i++)
            {
                var tx = tradeLedger[i];
                if (tx.status == (int)TradeTxStatus.Pending && tx.targetZoneId == ActiveZoneId)
                {
                    if (legacies.TryGetValue(tx.sourceZoneId, out var src))
                        for (int r = 0; r < 4; r++) src.Stock[r] += tx.goods[r];
                    tx.status = (int)TradeTxStatus.Cancelled;
                }
            }

            storedMeta = ActiveSession.Meta;
            ActiveSession = null;
            ActiveZoneId = "";
            ActiveZoneIsLegacyRevisit = false;
            campaignCheckpoints.Clear();
            return true;
        }

        // Voluntary revisit: materializes full ZoneSimulation from LegacySettlementState while suspending its aggregate loop!
        public bool RevisitLegacyZone(string zoneId)
        {
            if (ActiveSession != null) return false;
            if (!legacies.TryGetValue(zoneId ?? "", out var legacy)) return false;
            if (legacy.IsMaterialized) return false; // Invariant: cannot materialize twice!

            var zdef = Catalog.GetZone(zoneId);
            var zoneRules = BuildRulesForZone(zdef);
            var sim = ZoneSimulation.RestoreFromSnapshot(zoneRules, legacy.LastSimSnapshot);
            sim.ApplyLegacyMaterialization(legacy.Stock, legacy.DepositRemaining, legacy.ActiveWorkers);
            var ai = ZoneAiController.RestoreFromState(legacy.LastAiSnapshot);

            var env = new SaveEnvelopeDto
            {
                schemaVersion = SaveEnvelopeDto.CurrentSchemaVersion,
                contentVersion = zoneRules.contentVersion,
                contentHash = zoneRules.ComputeContentHash(),
                campaignId = TimelineSession.DefaultCampaignId,
                epochId = zdef.epochId,
                zoneId = zoneId,
                timelineId = "tl-revisit",
                timelineCounter = 1,
                gameMode = (int)GameMode.Campaign,
                meta = Meta.Export(),
                world = sim.ExportSnapshot(),
                ai = ai.ExportState(),
                worldStateHashHex = sim.ComputeStateHash().ToString("X16")
            };

            legacy.IsMaterialized = true; // Suspended from aggregate stepping!
            ActiveSession = TimelineSession.RestoreFromEnvelope(env, zoneRules, fluxRules, saveManager, storage, savePath);
            ActiveZoneId = zoneId;
            ActiveZoneIsLegacyRevisit = true;
            campaignCheckpoints.Clear();
            RecordCampaignCheckpoint();
            return true;
        }

        // Advances ONE active-play tick: steps active zone, steps non-materialized legacies (D04b active time only),
        // delivers arrived legacy exports without duplication, and syncs victory/tech unlocks.
        public void AdvanceCampaignTick()
        {
            if (ActiveSession == null || ActiveSession.LifecycleHalted) return;

            // Active zone advances even after victory if optimizing, wait: ZoneSimulation stops ticking on Outcome != Ongoing,
            // so legacy exports run strictly while actively playing an ongoing zone!
            ActiveSession.AdvanceTick();
            SyncCampaignProgressFromActive();

            int tick = ActiveSession.Sim.Tick;
            if (ActiveSession.Sim.Outcome == ZoneOutcome.Ongoing)
            {
                StepLegacyAggregatesAndDeliveries(tick);
            }

            if (tick % fluxRules.snapshotIntervalTicks == 0)
                RecordCampaignCheckpoint();
        }

        void StepLegacyAggregatesAndDeliveries(int activeTick)
        {
            // 1. Step every non-materialized legacy settlement at configured active-play interval (D04b).
            if (activeTick > 0 && activeTick % Catalog.Legacy.stepIntervalTicks == 0)
            {
                var orderedKeys = new List<string>(legacies.Keys);
                orderedKeys.Sort(StringComparer.Ordinal);
                for (int i = 0; i < orderedKeys.Count; i++)
                {
                    var leg = legacies[orderedKeys[i]];
                    if (leg.IsMaterialized || leg.ZoneId == ActiveZoneId) continue; // Never run parallel to full sim!

                    var exported = leg.StepActivePlayInterval(baseZoneRules, Catalog.Legacy, activeTick);
                    int sum = exported[0] + exported[1] + exported[2] + exported[3];
                    if (sum > 0)
                    {
                        tradeLedger.Add(new TradeTransactionDto
                        {
                            txId = $"leg-{nextTxId++}",
                            kind = (int)TradeTxKind.LegacyExport,
                            sourceZoneId = leg.ZoneId,
                            targetZoneId = ActiveZoneId,
                            timelineId = ActiveSession.TimelineId,
                            goods = exported,
                            dispatchTick = activeTick,
                            arrivalTick = activeTick + Catalog.Legacy.routeTravelTicks,
                            status = (int)TradeTxStatus.Pending
                        });
                    }
                }
            }

            // 2. Deliver any pending shipments whose transit time has elapsed (strict conservation; overflow refunded!).
            for (int i = 0; i < tradeLedger.Count; i++)
            {
                var tx = tradeLedger[i];
                if (tx.status != (int)TradeTxStatus.Pending) continue;
                if (tx.targetZoneId != ActiveZoneId || tx.timelineId != ActiveSession.TimelineId) continue;
                if (activeTick < tx.arrivalTick) continue;

                var accepted = ActiveSession.Sim.CreditExternalDelivery(FactionId.Player, tx.goods, 0, 0, 0);
                if (legacies.TryGetValue(tx.sourceZoneId, out var src))
                {
                    for (int r = 0; r < 4; r++)
                    {
                        int overflow = tx.goods[r] - accepted[r];
                        if (overflow > 0)
                        {
                            src.Stock[r] += overflow;
                            src.TotalExported[r] -= overflow;
                        }
                    }
                }
                tx.goods = accepted;
                tx.status = (int)TradeTxStatus.Delivered;
            }
        }

        // D04c: Timeline-bound rewind rolls back active zone AND paired legacy exports/ledger atomically (zero duplicate deliveries!).
        public RewindResult RewindActiveZone(int targetTick)
        {
            if (ActiveSession == null) return RewindResult.InvalidTarget;

            var baseCp = FindCampaignCheckpoint(targetTick);
            if (baseCp == null) return RewindResult.NoCheckpoint;

            var res = ActiveSession.CommitRewind(targetTick);
            if (res != RewindResult.Ok) return res;

            // Restore legacy settlements & trade ledger to exact state at baseCp.Tick, then replay intervals up to targetTick!
            legacies.Clear();
            foreach (var kv in baseCp.Legacies)
                legacies[kv.Key] = LegacySettlementState.Restore(kv.Value.Clone());

            tradeLedger.Clear();
            foreach (var tx in baseCp.Ledger)
            {
                var copy = tx.Clone();
                if (copy.status == (int)TradeTxStatus.Pending && copy.targetZoneId == ActiveZoneId)
                    copy.timelineId = ActiveSession.TimelineId;
                tradeLedger.Add(copy);
            }
            nextTxId = baseCp.NextTxId;

            // Replay active-play legacy dispatch ticks from baseCp.Tick+1 .. targetTick bound to new TimelineId.
            for (int t = baseCp.Tick + 1; t <= targetTick; t++)
            {
                if (t % Catalog.Legacy.stepIntervalTicks == 0)
                {
                    var orderedKeys = new List<string>(legacies.Keys);
                    orderedKeys.Sort(StringComparer.Ordinal);
                    for (int i = 0; i < orderedKeys.Count; i++)
                    {
                        var leg = legacies[orderedKeys[i]];
                        if (leg.IsMaterialized || leg.ZoneId == ActiveZoneId) continue;
                        var exported = leg.StepActivePlayInterval(baseZoneRules, Catalog.Legacy, t);
                        int sum = exported[0] + exported[1] + exported[2] + exported[3];
                        if (sum > 0)
                        {
                            tradeLedger.Add(new TradeTransactionDto
                            {
                                txId = $"leg-{nextTxId++}",
                                kind = (int)TradeTxKind.LegacyExport,
                                sourceZoneId = leg.ZoneId,
                                targetZoneId = ActiveZoneId,
                                timelineId = ActiveSession.TimelineId,
                                goods = exported,
                                dispatchTick = t,
                                arrivalTick = t + Catalog.Legacy.routeTravelTicks,
                                status = (int)TradeTxStatus.Pending
                            });
                        }
                    }
                }
                // Rebind any pre-existing pending shipments from the old timeline onto the new timeline if still in flight.
                for (int i = 0; i < tradeLedger.Count; i++)
                {
                    var tx = tradeLedger[i];
                    if (tx.status == (int)TradeTxStatus.Pending && tx.targetZoneId == ActiveZoneId)
                    {
                        tx.timelineId = ActiveSession.TimelineId;
                        if (t >= tx.arrivalTick)
                        {
                            var accepted = ActiveSession.Sim.CreditExternalDelivery(FactionId.Player, tx.goods, 0, 0, 0);
                            if (legacies.TryGetValue(tx.sourceZoneId, out var src))
                            {
                                for (int r = 0; r < 4; r++)
                                {
                                    int overflow = tx.goods[r] - accepted[r];
                                    if (overflow > 0) { src.Stock[r] += overflow; src.TotalExported[r] -= overflow; }
                                }
                            }
                            tx.goods = accepted;
                            tx.status = (int)TradeTxStatus.Delivered;
                        }
                    }
                }
            }

            campaignCheckpoints.RemoveAll(c => c.Tick > targetTick);
            RecordCampaignCheckpoint();
            return RewindResult.Ok;
        }

        void RecordCampaignCheckpoint()
        {
            if (ActiveSession == null) return;
            int tick = ActiveSession.Sim.Tick;
            if (campaignCheckpoints.Count > 0 && campaignCheckpoints[campaignCheckpoints.Count - 1].Tick == tick) return;

            var legCopy = new Dictionary<string, LegacySettlementDto>(StringComparer.Ordinal);
            foreach (var kv in legacies) legCopy[kv.Key] = kv.Value.Export().Clone();

            var txCopy = new List<TradeTransactionDto>(tradeLedger.Count);
            foreach (var tx in tradeLedger) txCopy.Add(tx.Clone());

            campaignCheckpoints.Add(new CampaignCheckpoint
            {
                Tick = tick,
                NextTxId = nextTxId,
                Legacies = legCopy,
                Ledger = txCopy
            });

            while (campaignCheckpoints.Count > fluxRules.maxSnapshotsKept)
                campaignCheckpoints.RemoveAt(0);
        }

        CampaignCheckpoint FindCampaignCheckpoint(int targetTick)
        {
            CampaignCheckpoint best = null;
            for (int i = 0; i < campaignCheckpoints.Count; i++)
            {
                if (campaignCheckpoints[i].Tick <= targetTick) best = campaignCheckpoints[i];
                else break;
            }
            return best;
        }

        void SyncCampaignProgressFromActive()
        {
            if (ActiveSession == null) return;
            var sim = ActiveSession.Sim;

            // Record any researched key technologies into campaign-wide knowledge.
            var resDto = sim.Faction(FactionId.Player).Research.ExportState();
            if (resDto.completedTechIds != null)
                foreach (var tid in resDto.completedTechIds)
                    completedKeyTechIds.Add(tid);

            if (sim.Outcome == ZoneOutcome.Victory)
            {
                wonZoneIds.Add(ActiveZoneId);
                foreach (var z in Catalog.Zones)
                    if (z.unlockAfterZoneId == ActiveZoneId) unlockedZoneIds.Add(z.id);
            }
        }

        // GDD Section 6: Epoch transition requires BOTH all required zone wins AND all key technologies!
        public EpochGateStatus CheckEpochTransitionGate()
        {
            var epoch = Catalog.GetEpoch(CurrentEpochId);
            if (string.IsNullOrEmpty(epoch.nextEpochId)) return EpochGateStatus.AlreadyFinalEpoch;

            bool missingZones = false;
            if (epoch.requiredZoneIds != null)
                foreach (var zid in epoch.requiredZoneIds)
                    if (!wonZoneIds.Contains(zid)) { missingZones = true; break; }

            bool missingTechs = false;
            if (epoch.requiredKeyTechIds != null)
                foreach (var tid in epoch.requiredKeyTechIds)
                    if (!completedKeyTechIds.Contains(tid)) { missingTechs = true; break; }

            if (missingZones && missingTechs) return EpochGateStatus.MissingBoth;
            if (missingZones) return EpochGateStatus.MissingZones;
            if (missingTechs) return EpochGateStatus.MissingKeyTechs;
            return EpochGateStatus.Ready;
        }

        public bool TryAdvanceEpoch(out TransitionFilmPlaceholder film)
        {
            film = null;
            if (CheckEpochTransitionGate() != EpochGateStatus.Ready) return false;
            var epoch = Catalog.GetEpoch(CurrentEpochId);
            completedEpochIds.Add(CurrentEpochId);
            CurrentEpochId = epoch.nextEpochId;
            if (!string.IsNullOrEmpty(epoch.transitionFilmId) && Catalog.TryGetFilm(epoch.transitionFilmId, out film))
                PendingFilmId = film.id;
            return true;
        }

        public void CompleteOrSkipPendingFilm()
        {
            if (string.IsNullOrEmpty(PendingFilmId)) return;
            watchedFilmIds.Add(PendingFilmId);
            PendingFilmId = "";
        }

        public bool ReplayFilmFromChronicle(string filmId, out TransitionFilmPlaceholder film)
        {
            film = null;
            if (!watchedFilmIds.Contains(filmId ?? "")) return false;
            return Catalog.TryGetFilm(filmId, out film);
        }
    }
}
