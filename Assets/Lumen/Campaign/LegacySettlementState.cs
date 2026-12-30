using System;
using System.Collections.Generic;
using Lumen.AI;
using Lumen.Simulation;

namespace Lumen.Campaign
{
    public enum TradeTxStatus { Pending = 0, Delivered = 1, Cancelled = 2 }
    public enum TradeTxKind { LegacyExport = 0, Expedition = 1 }

    [Serializable]
    public sealed class TradeTransactionDto
    {
        public string txId = "";
        public int kind;
        public string sourceZoneId = "";
        public string targetZoneId = "";
        public string timelineId = "";
        public int[] goods = new int[4];
        public int extraWorkers;
        public int meleeFighters;
        public int rangedFighters;
        public int dispatchTick;
        public int arrivalTick;
        public int status;

        public TradeTransactionDto Clone() => new TradeTransactionDto
        {
            txId = txId,
            kind = kind,
            sourceZoneId = sourceZoneId,
            targetZoneId = targetZoneId,
            timelineId = timelineId,
            goods = (int[])goods.Clone(),
            extraWorkers = extraWorkers,
            meleeFighters = meleeFighters,
            rangedFighters = rangedFighters,
            dispatchTick = dispatchTick,
            arrivalTick = arrivalTick,
            status = status
        };
    }

    [Serializable]
    public sealed class LegacySettlementDto
    {
        public string zoneId = "";
        public string epochId = "";
        public bool isMaterialized;
        public int[] stock = new int[4];
        public int capacity = 24;
        public int[] depositRemaining = new int[3];
        public int activeWorkers;
        public int workshopCount;
        public int homeCount;
        public int ownedSectorCount;
        public int reservePercent = 25;
        public bool[] exportEnabled = { true, true, true, true };
        public int[] totalGatheredLegacy = new int[3];
        public int[] totalConsumedLegacy = new int[4];
        public int totalToolsCraftedLegacy;
        public int[] totalExported = new int[4];
        public string[] completedTechIds = Array.Empty<string>();
        public int lastActiveTick;
        public ZoneSimulationDto lastSimSnapshot = new ZoneSimulationDto();
        public ZoneAiDto lastAiSnapshot = new ZoneAiDto();

        public LegacySettlementDto Clone() => new LegacySettlementDto
        {
            zoneId = zoneId,
            epochId = epochId,
            isMaterialized = isMaterialized,
            stock = (int[])stock.Clone(),
            capacity = capacity,
            depositRemaining = (int[])depositRemaining.Clone(),
            activeWorkers = activeWorkers,
            workshopCount = workshopCount,
            homeCount = homeCount,
            ownedSectorCount = ownedSectorCount,
            reservePercent = reservePercent,
            exportEnabled = (bool[])exportEnabled.Clone(),
            totalGatheredLegacy = (int[])totalGatheredLegacy.Clone(),
            totalConsumedLegacy = (int[])totalConsumedLegacy.Clone(),
            totalToolsCraftedLegacy = totalToolsCraftedLegacy,
            totalExported = (int[])totalExported.Clone(),
            completedTechIds = (string[])completedTechIds.Clone(),
            lastActiveTick = lastActiveTick,
            lastSimSnapshot = lastSimSnapshot,
            lastAiSnapshot = lastAiSnapshot
        };
    }

    // Reduced deterministic aggregate model for conquered, departed settlements (D04a, D04b).
    // Strictly obeys real infrastructure, finite deposits, local demand + safety reserve, and zero forced alerts.
    public sealed class LegacySettlementState
    {
        public string ZoneId { get; }
        public string EpochId { get; }
        public bool IsMaterialized { get; internal set; } // Invariant: never runs aggregate step while materialized!
        public int[] Stock { get; }
        public int Capacity { get; private set; }
        public int[] DepositRemaining { get; }
        public int ActiveWorkers { get; private set; }
        public int WorkshopCount { get; private set; }
        public int HomeCount { get; private set; }
        public int OwnedSectorCount { get; private set; }
        public int ReservePercent { get; set; }
        public bool[] ExportEnabled { get; }
        public int[] TotalGatheredLegacy { get; }
        public int[] TotalConsumedLegacy { get; }
        public int TotalToolsCraftedLegacy { get; private set; }
        public int[] TotalExported { get; }
        public HashSet<string> CompletedTechIds { get; } = new HashSet<string>(StringComparer.Ordinal);
        public int LastActiveTick { get; private set; }
        public ZoneSimulationDto LastSimSnapshot { get; internal set; }
        public ZoneAiDto LastAiSnapshot { get; internal set; }

        LegacySettlementState(string zoneId, string epochId)
        {
            ZoneId = zoneId;
            EpochId = epochId;
            Stock = new int[4];
            DepositRemaining = new int[3];
            ExportEnabled = new[] { true, true, true, true };
            TotalGatheredLegacy = new int[3];
            TotalConsumedLegacy = new int[4];
            TotalExported = new int[4];
        }

        public static LegacySettlementState CaptureFromConqueredZone(
            string zoneId, string epochId, ZoneSimulation sim, ZoneAiController ai, int reservePercent,
            FactionId owner = FactionId.Player)
        {
            if (sim == null) throw new ArgumentNullException(nameof(sim));
            if (sim.Outcome != ZoneOutcome.Victory)
                throw new InvalidOperationException("Only a conquered zone can transition to Economic Legacy.");

            var pf = sim.Faction(owner);
            var legacy = new LegacySettlementState(zoneId, epochId)
            {
                IsMaterialized = false,
                Capacity = sim.CapacityOf(owner),
                ActiveWorkers = sim.ActiveCivilianCount(owner),
                ReservePercent = reservePercent,
                LastActiveTick = sim.Tick,
                LastSimSnapshot = sim.PlayerCount==1 ? sim.ExportSnapshot() : null,
                LastAiSnapshot = ai != null ? ai.ExportState() : new ZoneAiDto { faction = (int)FactionId.Enemy, personality = (int)sim.EnemyPersonality }
            };

            for (int r = 0; r < 4; r++) legacy.Stock[r] = Math.Max(0, pf.Stock[r]);
            // A departing co-op map has no live jobs. Return carried goods exactly once.
            if (sim.PlayerCount>1)
                foreach (var c in sim.Civilians)
                    if (c.Owner==owner && c.IsActive)
                        for (int r=0;r<4;r++) legacy.Stock[r]+=c.Cargo(r);

            foreach (var dep in sim.Deposits)
            {
                if (sim.Sectors[dep.SectorId].Owner == owner && dep.Remaining > 0)
                    legacy.DepositRemaining[dep.ResourceIndex] += dep.Remaining;
            }

            foreach (var b in sim.Buildings)
            {
                if (b.Owner != owner) continue;
                if (b.Kind == BuildingKind.Workshop && !b.UnderConstruction) legacy.WorkshopCount++;
                else if (b.Kind == BuildingKind.Home && !b.UnderConstruction) legacy.HomeCount++;
            }

            foreach (var s in sim.Sectors)
                if (s.Owner == owner) legacy.OwnedSectorCount++;

            var researchDto = pf.Research.ExportState();
            if (researchDto.completedTechIds != null)
                foreach (var tid in researchDto.completedTechIds)
                    legacy.CompletedTechIds.Add(tid);

            return legacy;
        }

        public int SafetyReserveUnits() => (Capacity * ReservePercent + 99) / 100;

        public int LocalDemandFor(int resource, ZoneRules rules)
        {
            int workshopInput = WorkshopCount * rules.recipeTool[resource];
            return SafetyReserveUnits() + workshopInput;
        }

        public int ComputeExportableSurplus(int resource, ZoneRules rules, LegacyConfig cfg)
        {
            if (IsMaterialized || !ExportEnabled[resource]) return 0;
            int available = Stock[resource] - LocalDemandFor(resource, rules);
            if (available <= 0) return 0;
            return Math.Min(available, cfg.routeTransportCapacity);
        }

        // Steps ONE active-play interval deterministically using real workers, finite deposits, and workshops.
        // Returns the exact goods debited from this legacy settlement for export (never creates free goods!).
        public int[] StepActivePlayInterval(ZoneRules rules, LegacyConfig cfg, int currentActiveTick)
        {
            var exported = new int[4];
            if (IsMaterialized) return exported; // Invariant: never run aggregate while full sim is active!
            LastActiveTick = currentActiveTick;

            // 1. Real finite-deposit gathering bounded by active workers and storage capacity.
            int workerBudget = ActiveWorkers;
            for (int r = 0; r < 3 && workerBudget > 0; r++)
            {
                int room = Math.Max(0, Capacity - Stock[r]);
                int maxGather = Math.Min(Math.Min(workerBudget, DepositRemaining[r]), Math.Min(2, room));
                if (maxGather <= 0) continue;
                DepositRemaining[r] -= maxGather;
                Stock[r] += maxGather;
                TotalGatheredLegacy[r] += maxGather;
                workerBudget -= maxGather;
            }

            // 2. Real workshop crafting using actual recipe inputs (no free tool generation).
            int craftCycles = Math.Min(WorkshopCount, Math.Max(0, ActiveWorkers - 1));
            for (int c = 0; c < craftCycles; c++)
            {
                if (Stock[3] >= Capacity) break;
                bool canCraft = true;
                for (int r = 0; r < 4; r++)
                    if (Stock[r] < rules.recipeTool[r]) { canCraft = false; break; }
                if (!canCraft) break;

                for (int r = 0; r < 4; r++)
                {
                    Stock[r] -= rules.recipeTool[r];
                    TotalConsumedLegacy[r] += rules.recipeTool[r];
                }
                Stock[3]++;
                TotalToolsCraftedLegacy++;
            }

            // 3. Export strictly real surplus after local demand + D04b safety reserve.
            for (int r = 0; r < 4; r++)
            {
                int qty = ComputeExportableSurplus(r, rules, cfg);
                if (qty <= 0) continue;
                Stock[r] -= qty;
                TotalExported[r] += qty;
                exported[r] = qty;
            }

            return exported;
        }

        public bool TryDebitExpedition(int[] goods, int workers)
        {
            if (IsMaterialized) return false;
            if (workers < 0 || ActiveWorkers - workers < 1) return false; // Keep at least 1 worker in legacy settlement!
            for (int r = 0; r < 4; r++)
                if (goods[r] < 0 || Stock[r] < goods[r]) return false;

            ActiveWorkers -= workers;
            for (int r = 0; r < 4; r++) Stock[r] -= goods[r];
            return true;
        }

        public LegacySettlementDto Export()
        {
            var techs = new List<string>(CompletedTechIds);
            techs.Sort(StringComparer.Ordinal);
            return new LegacySettlementDto
            {
                zoneId = ZoneId,
                epochId = EpochId,
                isMaterialized = IsMaterialized,
                stock = (int[])Stock.Clone(),
                capacity = Capacity,
                depositRemaining = (int[])DepositRemaining.Clone(),
                activeWorkers = ActiveWorkers,
                workshopCount = WorkshopCount,
                homeCount = HomeCount,
                ownedSectorCount = OwnedSectorCount,
                reservePercent = ReservePercent,
                exportEnabled = (bool[])ExportEnabled.Clone(),
                totalGatheredLegacy = (int[])TotalGatheredLegacy.Clone(),
                totalConsumedLegacy = (int[])TotalConsumedLegacy.Clone(),
                totalToolsCraftedLegacy = TotalToolsCraftedLegacy,
                totalExported = (int[])TotalExported.Clone(),
                completedTechIds = techs.ToArray(),
                lastActiveTick = LastActiveTick,
                lastSimSnapshot = LastSimSnapshot,
                lastAiSnapshot = LastAiSnapshot
            };
        }

        public static LegacySettlementState Restore(LegacySettlementDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            var s = new LegacySettlementState(dto.zoneId, dto.epochId)
            {
                IsMaterialized = dto.isMaterialized,
                Capacity = dto.capacity,
                ActiveWorkers = dto.activeWorkers,
                WorkshopCount = dto.workshopCount,
                HomeCount = dto.homeCount,
                OwnedSectorCount = dto.ownedSectorCount,
                ReservePercent = dto.reservePercent,
                TotalToolsCraftedLegacy = dto.totalToolsCraftedLegacy,
                LastActiveTick = dto.lastActiveTick,
                LastSimSnapshot = dto.lastSimSnapshot,
                LastAiSnapshot = dto.lastAiSnapshot
            };
            Array.Copy(dto.stock, s.Stock, 4);
            Array.Copy(dto.depositRemaining, s.DepositRemaining, 3);
            Array.Copy(dto.exportEnabled, s.ExportEnabled, 4);
            Array.Copy(dto.totalGatheredLegacy, s.TotalGatheredLegacy, 3);
            Array.Copy(dto.totalConsumedLegacy, s.TotalConsumedLegacy, 4);
            Array.Copy(dto.totalExported, s.TotalExported, 4);
            if (dto.completedTechIds != null)
                foreach (var t in dto.completedTechIds) s.CompletedTechIds.Add(t);
            return s;
        }
    }
}
