using System;
using System.Collections.Generic;

namespace Lumen.Progression
{
    public enum GameMode { Campaign = 0, Coop = 1, PvP = 2, FreePlay = 3 }
    public enum RewindScope { ActiveZoneOnly = 0, CrossZone = 1, CrossEpoch = 2 }
    public enum RestartScope { CurrentZone = 0, CurrentEpoch = 1, Campaign = 2 }

    public enum RewindResult
    {
        Ok = 0,
        ForbiddenInPvp = 1,
        CrossZoneLocked = 2,
        InvalidTarget = 3,
        OutOfRange = 4,
        NoCheckpoint = 5,
        InsufficientFlux = 6,
        StorageFailed = 7
    }

    [Serializable]
    public sealed class FluxRangeTier
    {
        public int tier;
        public string id = "";
        public int maxRewindTicks = 150;
        public int upgradeCost;
    }

    [Serializable]
    public sealed class FluxRules
    {
        public string contentVersion = "0.3.0-m3-draft";
        public string status = "ENTWURF";
        public int victoryRewardFlux = 30;
        public int baseRewindCost = 10;
        public int costPer100Ticks = 4;
        public int snapshotIntervalTicks = 50;
        public int maxSnapshotsKept = 30;
        public FluxRangeTier[] rangeTiers = Array.Empty<FluxRangeTier>();

        public void Validate()
        {
            if (victoryRewardFlux < 1 || baseRewindCost < 1 || costPer100Ticks < 0)
                throw new ArgumentException("Invalid Flux reward or rewind cost.");
            if (snapshotIntervalTicks < 1 || maxSnapshotsKept < 2)
                throw new ArgumentException("Invalid Flux snapshot configuration.");
            if (rangeTiers == null || rangeTiers.Length < 1)
                throw new ArgumentException("At least one Flux range tier is required.");
            for (int i = 0; i < rangeTiers.Length; i++)
            {
                var t = rangeTiers[i];
                if (t == null || string.IsNullOrWhiteSpace(t.id) || t.tier != i || t.maxRewindTicks < 1 || t.upgradeCost < 0)
                    throw new ArgumentException($"Invalid Flux range tier at index {i}.");
                if (i > 0 && t.maxRewindTicks <= rangeTiers[i - 1].maxRewindTicks)
                    throw new ArgumentException("Flux range tiers must strictly increase in maxRewindTicks.");
            }
        }

        public int MaxRewindTicks(int tier)
        {
            int idx = Math.Max(0, Math.Min(rangeTiers.Length - 1, tier));
            return rangeTiers[idx].maxRewindTicks;
        }

        public bool HasNextUpgrade(int currentTier) => currentTier >= 0 && currentTier + 1 < rangeTiers.Length;

        public FluxRangeTier NextUpgradeTier(int currentTier) =>
            HasNextUpgrade(currentTier) ? rangeTiers[currentTier + 1] : null;

        public int CalculateRewindCost(int ticksBack)
        {
            if (ticksBack <= 0) return baseRewindCost;
            return baseRewindCost + (ticksBack / 100) * costPer100Ticks;
        }
    }

    [Serializable]
    public sealed class FluxTransactionDto
    {
        public int txId;
        public string kind = ""; // VictoryReward | RewindDebit | RangeUpgradeDebit
        public int amount;       // positive credit, negative debit
        public int balanceAfter;
        public string timelineId = "";
        public string zoneId = "";
        public int tick;
        public string detail = "";
    }

    [Serializable]
    public sealed class MetaLedgerDto
    {
        public int fluxBalance;
        public int rangeUpgradeTier;
        public int nextTxId = 1;
        public string[] claimedRewardIds = Array.Empty<string>();
        public FluxTransactionDto[] transactions = Array.Empty<FluxTransactionDto>();
    }

    // Persistent, non-revertible Meta-Ledger: Flux balance, range upgrades, and idempotent victory reward claims.
    // No API exists to purchase Flux or earn Flux from ads (product invariant).
    public sealed class MetaLedger
    {
        readonly HashSet<string> claimedRewards = new HashSet<string>(StringComparer.Ordinal);
        readonly List<FluxTransactionDto> transactions = new List<FluxTransactionDto>();
        int nextTxId = 1;

        public int Balance { get; private set; }
        public int RangeUpgradeTier { get; private set; }
        public IReadOnlyCollection<string> ClaimedRewardIds => claimedRewards;
        public IReadOnlyList<FluxTransactionDto> Transactions => transactions;

        public bool HasClaimedReward(string rewardClaimId) =>
            !string.IsNullOrEmpty(rewardClaimId) && claimedRewards.Contains(rewardClaimId);

        public bool ClaimVictoryReward(string rewardClaimId, int amount, string timelineId, string zoneId, int tick)
        {
            if (string.IsNullOrWhiteSpace(rewardClaimId))
                throw new ArgumentException("RewardClaimId must not be empty.");
            if (amount <= 0)
                throw new ArgumentException("Victory Flux reward must be positive.");
            if (claimedRewards.Contains(rewardClaimId))
                return false; // Idempotent: never grant duplicate victory rewards across rewinds!

            claimedRewards.Add(rewardClaimId);
            Balance += amount;
            transactions.Add(new FluxTransactionDto
            {
                txId = nextTxId++,
                kind = "VictoryReward",
                amount = amount,
                balanceAfter = Balance,
                timelineId = timelineId ?? "",
                zoneId = zoneId ?? "",
                tick = tick,
                detail = rewardClaimId
            });
            return true;
        }

        public bool TryDebitRewind(int cost, string oldTimelineId, string newTimelineId, string zoneId, int fromTick, int targetTick)
        {
            if (cost <= 0 || Balance < cost) return false;
            Balance -= cost;
            transactions.Add(new FluxTransactionDto
            {
                txId = nextTxId++,
                kind = "RewindDebit",
                amount = -cost,
                balanceAfter = Balance,
                timelineId = newTimelineId ?? "",
                zoneId = zoneId ?? "",
                tick = targetTick,
                detail = $"{oldTimelineId}@{fromTick}->{newTimelineId}@{targetTick}"
            });
            return true;
        }

        public bool TryBuyRangeUpgrade(FluxRules rules, string timelineId, string zoneId, int tick)
        {
            if (rules == null) throw new ArgumentNullException(nameof(rules));
            var next = rules.NextUpgradeTier(RangeUpgradeTier);
            if (next == null || Balance < next.upgradeCost) return false;

            Balance -= next.upgradeCost;
            RangeUpgradeTier = next.tier;
            transactions.Add(new FluxTransactionDto
            {
                txId = nextTxId++,
                kind = "RangeUpgradeDebit",
                amount = -next.upgradeCost,
                balanceAfter = Balance,
                timelineId = timelineId ?? "",
                zoneId = zoneId ?? "",
                tick = tick,
                detail = next.id
            });
            return true;
        }

        public MetaLedger Clone() => Restore(Export());

        public MetaLedgerDto Export()
        {
            var claimed = new List<string>(claimedRewards);
            claimed.Sort(StringComparer.Ordinal);
            var txs = new FluxTransactionDto[transactions.Count];
            for (int i = 0; i < transactions.Count; i++)
            {
                var t = transactions[i];
                txs[i] = new FluxTransactionDto
                {
                    txId = t.txId,
                    kind = t.kind,
                    amount = t.amount,
                    balanceAfter = t.balanceAfter,
                    timelineId = t.timelineId,
                    zoneId = t.zoneId,
                    tick = t.tick,
                    detail = t.detail
                };
            }
            return new MetaLedgerDto
            {
                fluxBalance = Balance,
                rangeUpgradeTier = RangeUpgradeTier,
                nextTxId = nextTxId,
                claimedRewardIds = claimed.ToArray(),
                transactions = txs
            };
        }

        public static MetaLedger Restore(MetaLedgerDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.fluxBalance < 0 || dto.rangeUpgradeTier < 0)
                throw new ArgumentException("Corrupted negative Flux balance or upgrade tier.");
            var ledger = new MetaLedger
            {
                Balance = dto.fluxBalance,
                RangeUpgradeTier = dto.rangeUpgradeTier,
                nextTxId = Math.Max(1, dto.nextTxId)
            };
            if (dto.claimedRewardIds != null)
                foreach (var id in dto.claimedRewardIds)
                    if (!string.IsNullOrEmpty(id)) ledger.claimedRewards.Add(id);
            if (dto.transactions != null)
                foreach (var t in dto.transactions)
                    if (t != null) ledger.transactions.Add(t);
            return ledger;
        }
    }
}
