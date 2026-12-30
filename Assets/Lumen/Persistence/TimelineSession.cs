using System;
using System.Collections.Generic;
using Lumen.AI;
using Lumen.Progression;
using Lumen.Simulation;
using Lumen.Campaign;

namespace Lumen.Persistence
{
    public sealed class RewindPreview
    {
        public RewindResult Result;
        public int FromTick;
        public int TargetTick;
        public int FluxCost;
        public int CurrentBalance;
        public int MaxRewindTicks;
    }

    // Coordinates authoritative ZoneSimulation, fair AI, persistent MetaLedger, snapshot ring,
    // atomic crash-safe saves, Flux rewind, D01a Epoch Restart, and D13 offline background lifecycle.
    public sealed class TimelineSession
    {
        public const string DefaultCampaignId = "campaign_1";
        public const string DefaultEpochId = "epoch_stone";
        public const string EpochFirstZoneId = "stone_zone_1";

        ZoneRules zoneRules;
        readonly FluxRules fluxRules;
        readonly SaveManager saveManager;
        readonly ISaveStorage storage;
        readonly string savePath;
        readonly List<string> completedZonesInEpoch = new List<string>();
        readonly List<string> retiredTimelines = new List<string>();
        readonly List<TimelineCheckpointDto> checkpoints = new List<TimelineCheckpointDto>();
        readonly List<TimedCommandDto> commandLog = new List<TimedCommandDto>();
        int commandSequence;

        public ZoneSimulation Sim { get; private set; }
        public ZoneAiController Ai { get; private set; }
        public MetaLedger Meta { get; private set; }
        public FluxRules FluxRules => fluxRules;
        public string CampaignId { get; private set; }
        internal CampaignProgressDto LoadedCampaign { get; private set; }
        internal Func<CampaignProgressDto> CaptureCampaign;
        internal Action<ZoneSimulation,string> StepCampaign;
        public string EpochId { get; private set; }
        public string ZoneId { get; private set; }
        public string TimelineId { get; private set; }
        public int TimelineCounter { get; private set; }
        public GameMode Mode { get; private set; }
        public bool LifecycleHalted { get; private set; } // D13: internal OS lifecycle halt (NOT a playable pause button)
        public IReadOnlyList<string> CompletedZonesInEpoch => completedZonesInEpoch;
        public IReadOnlyList<string> RetiredTimelines => retiredTimelines;
        public IReadOnlyList<TimelineCheckpointDto> Checkpoints => checkpoints;
        public IReadOnlyList<TimedCommandDto> CommandLog => commandLog;

        public string CurrentVictoryRewardClaimId => $"{CampaignId}:{EpochId}:{ZoneId}:victory";
        public int CurrentMaxRewindTicks => fluxRules.MaxRewindTicks(Meta.RangeUpgradeTier);

        public TimelineSession(
            ZoneRules zoneRules,
            FluxRules fluxRules,
            SaveManager saveManager,
            ISaveStorage storage,
            string savePath,
            DifficultyLevel difficulty,
            AiPersonality personality,
            ulong seed = 42UL,
            GameMode mode = GameMode.Campaign,
            string zoneId = EpochFirstZoneId,
            MetaLedger existingMeta = null, FactionResearchDto knowledge=null, IEnumerable<string> priorWins=null)
        {
            this.zoneRules = zoneRules ?? throw new ArgumentNullException(nameof(zoneRules));
            this.fluxRules = fluxRules ?? throw new ArgumentNullException(nameof(fluxRules));
            this.saveManager = saveManager ?? throw new ArgumentNullException(nameof(saveManager));
            this.storage = storage ?? throw new ArgumentNullException(nameof(storage));
            this.savePath = savePath ?? throw new ArgumentNullException(nameof(savePath));

            zoneRules.Validate();
            fluxRules.Validate();

            CampaignId = DefaultCampaignId;
            EpochId = zoneRules.EpochId;
            ZoneId = string.IsNullOrWhiteSpace(zoneId) ? EpochFirstZoneId : zoneId;
            TimelineCounter = 1;
            TimelineId = "tl-1";
            Mode = mode;
            Meta = existingMeta ?? new MetaLedger();

            Sim = new ZoneSimulation(zoneRules, difficulty, personality, seed);
            if(knowledge!=null) Sim.Faction(FactionId.Player).Research.RestoreState(knowledge);
            if(priorWins!=null) completedZonesInEpoch.AddRange(priorWins);
            Ai = new ZoneAiController(FactionId.Enemy, personality);
            RecordCheckpoint();
        }

        TimelineSession(ZoneRules zoneRules, FluxRules fluxRules, SaveManager saveManager, ISaveStorage storage, string savePath)
        {
            this.zoneRules = zoneRules;
            this.fluxRules = fluxRules;
            this.saveManager = saveManager;
            this.storage = storage;
            this.savePath = savePath;
        }

        public static TimelineSession RestoreFromEnvelope(
            SaveEnvelopeDto env, ZoneRules zoneRules, FluxRules fluxRules, SaveManager saveManager, ISaveStorage storage, string savePath)
        {
            if (env == null) throw new ArgumentNullException(nameof(env));
            zoneRules.Validate();
            fluxRules.Validate();

            var s = new TimelineSession(zoneRules, fluxRules, saveManager, storage, savePath)
            {
                CampaignId = env.campaignId,
                LoadedCampaign = env.campaign,
                EpochId = env.epochId,
                ZoneId = env.zoneId,
                TimelineId = env.timelineId,
                TimelineCounter = Math.Max(1, env.timelineCounter),
                Mode = (GameMode)env.gameMode,
                Meta = MetaLedger.Restore(env.meta),
                Sim = ZoneSimulation.RestoreFromSnapshot(zoneRules, env.world),
                Ai = ZoneAiController.RestoreFromState(env.ai)
            };
            if (env.completedZoneIdsInEpoch != null) s.completedZonesInEpoch.AddRange(env.completedZoneIdsInEpoch);
            if (env.retiredTimelineIds != null) s.retiredTimelines.AddRange(env.retiredTimelineIds);
            if (env.checkpoints != null) s.checkpoints.AddRange(env.checkpoints);
            if (env.commandLog != null)
            {
                s.commandLog.AddRange(env.commandLog);
                foreach (var c in env.commandLog)
                    if (c.sequence >= s.commandSequence) s.commandSequence = c.sequence + 1;
            }
            if (s.checkpoints.Count == 0) s.RecordCheckpoint();
            return s;
        }

        public ZoneResult ExecutePlayerCommand(ZoneCommand cmd)
        {
            if (cmd == null) return ZoneResult.Invalid;
            if (LifecycleHalted) return ZoneResult.Invalid;
            if (cmd.Actor != FactionId.Player) return ZoneResult.WrongOwner;

            int tickAtCommand = Sim.Tick;
            var res = Sim.Execute(cmd);
            if (res == ZoneResult.Ok)
            {
                commandLog.Add(TimedCommandDto.FromCommand(tickAtCommand, commandSequence++, cmd));
            }
            return res;
        }

        public void AdvanceTick()
        {
            if (LifecycleHalted || Sim.Outcome != ZoneOutcome.Ongoing) return;

            var prevOutcome = Sim.Outcome;
            Sim.Advance();
            Ai.Step(Sim);
            if(Sim.Outcome==ZoneOutcome.Ongoing) StepCampaign?.Invoke(Sim,TimelineId);

            if (prevOutcome == ZoneOutcome.Ongoing && Sim.Outcome == ZoneOutcome.Victory)
            {
                // Campaign & Coop earn Flux on Victory (idempotent per RewardClaimId; PvP never earns rewind Flux).
                if (Mode == GameMode.Campaign || Mode == GameMode.Coop)
                {
                    Meta.ClaimVictoryReward(CurrentVictoryRewardClaimId, fluxRules.victoryRewardFlux, TimelineId, ZoneId, Sim.Tick);
                }
                if (!completedZonesInEpoch.Contains(ZoneId))
                    completedZonesInEpoch.Add(ZoneId);
                RecordCheckpoint();
                SaveNow();
                return;
            }

            if (prevOutcome == ZoneOutcome.Ongoing && Sim.Outcome == ZoneOutcome.Defeat)
            {
                RecordCheckpoint();
                SaveNow();
                return;
            }

            if (Sim.Tick % fluxRules.snapshotIntervalTicks == 0)
                RecordCheckpoint();
        }

        void RecordCheckpoint()
        {
            if (checkpoints.Count > 0 && checkpoints[checkpoints.Count - 1].tick == Sim.Tick) return;
            checkpoints.Add(new TimelineCheckpointDto
            {
                tick = Sim.Tick,
                stateHashHex = Sim.ComputeStateHash().ToString("X16"),
                world = Sim.ExportSnapshot(),
                ai = Ai.ExportState()
            });

            while (checkpoints.Count > fluxRules.maxSnapshotsKept)
                checkpoints.RemoveAt(0);

            int oldestTick = checkpoints[0].tick;
            commandLog.RemoveAll(c => c.tick < oldestTick);
        }

        public List<int> GetSelectableRewindTicks()
        {
            var ticks = new List<int>();
            if (Mode == GameMode.PvP) return ticks;
            int minTick = Math.Max(0, Sim.Tick - CurrentMaxRewindTicks);
            for (int i = 0; i < checkpoints.Count; i++)
            {
                int t = checkpoints[i].tick;
                if (t >= minTick && t < Sim.Tick) ticks.Add(t);
            }
            return ticks;
        }

        public RewindPreview PreviewRewind(int targetTick, RewindScope scope = RewindScope.ActiveZoneOnly)
        {
            int maxRange = CurrentMaxRewindTicks;
            var preview = new RewindPreview
            {
                FromTick = Sim.Tick,
                TargetTick = targetTick,
                CurrentBalance = Meta.Balance,
                MaxRewindTicks = maxRange
            };

            // Hard reject in PvP (never rely on UI hiding alone!).
            if (Mode == GameMode.PvP)
            {
                preview.Result = RewindResult.ForbiddenInPvp;
                return preview;
            }

            // D01b: Cross-zone and cross-epoch rewinds remain locked in M3.
            if (scope != RewindScope.ActiveZoneOnly)
            {
                preview.Result = RewindResult.CrossZoneLocked;
                return preview;
            }

            if (targetTick < 0 || targetTick >= Sim.Tick)
            {
                preview.Result = RewindResult.InvalidTarget;
                return preview;
            }

            int ticksBack = Sim.Tick - targetTick;
            preview.FluxCost = fluxRules.CalculateRewindCost(ticksBack);
            if (ticksBack > maxRange)
            {
                preview.Result = RewindResult.OutOfRange;
                return preview;
            }

            if (FindBaseCheckpoint(targetTick) == null)
            {
                preview.Result = RewindResult.NoCheckpoint;
                return preview;
            }

            if (Meta.Balance < preview.FluxCost)
            {
                preview.Result = RewindResult.InsufficientFlux;
                return preview;
            }

            preview.Result = RewindResult.Ok;
            return preview;
        }

        TimelineCheckpointDto FindBaseCheckpoint(int targetTick)
        {
            TimelineCheckpointDto best = null;
            for (int i = 0; i < checkpoints.Count; i++)
            {
                if (checkpoints[i].tick <= targetTick) best = checkpoints[i];
                else break;
            }
            return best;
        }

        public RewindResult CommitRewind(int targetTick, RewindScope scope = RewindScope.ActiveZoneOnly)
            => CommitRewind(targetTick,scope,null);

        internal RewindResult CommitRewind(int targetTick, RewindScope scope, CampaignSession staged)
        {
            var preview = PreviewRewind(targetTick, scope);
            if (preview.Result != RewindResult.Ok) return preview.Result;

            var baseCp = FindBaseCheckpoint(targetTick);
            if (baseCp == null) return RewindResult.NoCheckpoint;

            // 1. Prepare candidate restored world & AI by deterministic replay from base checkpoint <= targetTick.
            var candidateSim = ZoneSimulation.RestoreFromSnapshot(zoneRules, baseCp.world);
            var candidateAi = ZoneAiController.RestoreFromState(baseCp.ai);

            var replayCommands = new List<TimedCommandDto>();
            for (int i = 0; i < commandLog.Count; i++)
            {
                var c = commandLog[i];
                if (c.tick >= baseCp.tick && c.tick < targetTick) replayCommands.Add(c);
            }
            replayCommands.Sort((a, b) => a.tick != b.tick ? a.tick.CompareTo(b.tick) : a.sequence.CompareTo(b.sequence));

            int cmdIdx = 0;
            while (candidateSim.Tick < targetTick)
            {
                if(candidateSim.Outcome!=ZoneOutcome.Ongoing) return RewindResult.InvalidTarget;
                while (cmdIdx < replayCommands.Count && replayCommands[cmdIdx].tick == candidateSim.Tick)
                {
                    candidateSim.Execute(replayCommands[cmdIdx].ToCommand());
                    cmdIdx++;
                }
                candidateSim.Advance();
                candidateAi.Step(candidateSim);
                if(candidateSim.Outcome==ZoneOutcome.Ongoing)
                    staged?.StepLegacyAggregatesAndDeliveries(candidateSim,"tl-"+(TimelineCounter+1));
            }

            // 2. Prepare irreversible MetaLedger debit and new TimelineId WITHOUT mutating live state yet.
            int nextCounter = TimelineCounter + 1;
            string newTimelineId = $"tl-{nextCounter}";
            var candidateMeta = Meta.Clone();
            if (!candidateMeta.TryDebitRewind(preview.FluxCost, TimelineId, newTimelineId, ZoneId, Sim.Tick, targetTick))
                return RewindResult.InsufficientFlux;

            var candidateRetired = new List<string>(retiredTimelines) { TimelineId };
            var candidateCheckpoints = new List<TimelineCheckpointDto>();
            for (int i = 0; i < checkpoints.Count; i++)
                if (checkpoints[i].tick <= targetTick) candidateCheckpoints.Add(checkpoints[i]);
            if (candidateCheckpoints.Count == 0 || candidateCheckpoints[candidateCheckpoints.Count - 1].tick != targetTick)
            {
                candidateCheckpoints.Add(new TimelineCheckpointDto
                {
                    tick = candidateSim.Tick,
                    stateHashHex = candidateSim.ComputeStateHash().ToString("X16"),
                    world = candidateSim.ExportSnapshot(),
                    ai = candidateAi.ExportState()
                });
            }

            var candidateCommands = new List<TimedCommandDto>();
            for (int i = 0; i < commandLog.Count; i++)
                if (commandLog[i].tick < targetTick) candidateCommands.Add(commandLog[i]);

            // 3. Atomically persist candidate world + debited MetaLedger before mutating live memory!
            var envelope = BuildEnvelope(
                candidateSim, candidateAi, candidateMeta, newTimelineId, nextCounter,
                ZoneId, completedZonesInEpoch, candidateRetired, candidateCheckpoints, candidateCommands);
            if(staged!=null)
            {
                envelope.campaign=staged.ExportProgress(targetTick);
                if(candidateSim.Outcome!=ZoneOutcome.Victory)
                    envelope.completedZoneIdsInEpoch=Array.FindAll(envelope.completedZoneIdsInEpoch,id=>id!=ZoneId);
            }
            try
            {
                saveManager.SaveAtomic(storage, savePath, envelope);
            }
            catch
            {
                // Storage failure: ZERO Flux consumed, old timeline remains intact!
                return RewindResult.StorageFailed;
            }

            // 4. Commit in memory only after atomic save succeeded.
            Sim = candidateSim;
            completedZonesInEpoch.Clear();
            completedZonesInEpoch.AddRange(envelope.completedZoneIdsInEpoch);
            Ai = candidateAi;
            Meta = candidateMeta;
            TimelineCounter = nextCounter;
            TimelineId = newTimelineId;
            retiredTimelines.Clear();
            retiredTimelines.AddRange(candidateRetired);
            checkpoints.Clear();
            checkpoints.AddRange(candidateCheckpoints);
            commandLog.Clear();
            commandLog.AddRange(candidateCommands);
            return RewindResult.Ok;
        }

        public bool TryBuyRangeUpgrade()
        {
            var candidateMeta = Meta.Clone();
            if (!candidateMeta.TryBuyRangeUpgrade(fluxRules, TimelineId, ZoneId, Sim.Tick))
                return false;

            var envelope = BuildEnvelope(
                Sim, Ai, candidateMeta, TimelineId, TimelineCounter,
                ZoneId, completedZonesInEpoch, retiredTimelines, checkpoints, commandLog);
            try
            {
                saveManager.SaveAtomic(storage, savePath, envelope);
            }
            catch
            {
                return false;
            }

            Meta = candidateMeta;
            return true;
        }

        // D01a: Without sufficient Flux on defeat, restart the current epoch while preserving the persistent MetaLedger.
        public bool RestartEpoch(DifficultyLevel difficulty, AiPersonality personality, ulong newSeed)
            => RestartEpoch(difficulty,personality,newSeed,zoneRules,EpochId==DefaultEpochId?EpochFirstZoneId:ZoneId,null);

        internal bool RestartEpoch(DifficultyLevel difficulty, AiPersonality personality, ulong newSeed,
            ZoneRules initialRules,string firstZone,CampaignProgressDto progress)
        {
            int nextCounter = TimelineCounter + 1;
            string newTimelineId = $"tl-{nextCounter}";
            var newRetired = new List<string>(retiredTimelines) { TimelineId };
            var newCompleted = new List<string>(); // D01a: all zones in the current epoch reset!
            var newSim = new ZoneSimulation(initialRules, difficulty, personality, newSeed);
            var newAi = new ZoneAiController(FactionId.Enemy, personality);
            var newCheckpoints = new List<TimelineCheckpointDto>
            {
                new TimelineCheckpointDto
                {
                    tick = 0,
                    stateHashHex = newSim.ComputeStateHash().ToString("X16"),
                    world = newSim.ExportSnapshot(),
                    ai = newAi.ExportState()
                }
            };
            var newCommands = new List<TimedCommandDto>();

            var envelope = BuildEnvelope(
                newSim, newAi, Meta, newTimelineId, nextCounter,
                firstZone, newCompleted, newRetired, newCheckpoints, newCommands);
            envelope.campaign=progress;
            try
            {
                saveManager.SaveAtomic(storage, savePath, envelope);
            }
            catch
            {
                return false;
            }

            Sim = newSim;
            Ai = newAi;
            ZoneId=firstZone;
            zoneRules=initialRules;
            LoadedCampaign=progress;
            TimelineCounter = nextCounter;
            TimelineId = newTimelineId;
            completedZonesInEpoch.Clear();
            retiredTimelines.Clear();
            retiredTimelines.AddRange(newRetired);
            checkpoints.Clear();
            checkpoints.AddRange(newCheckpoints);
            commandLog.Clear();
            commandSequence = 0;
            return true;
        }

        public bool CanAffordAnyRewind()
        {
            var ticks = GetSelectableRewindTicks();
            for (int i = 0; i < ticks.Count; i++)
                if (PreviewRewind(ticks[i]).Result == RewindResult.Ok) return true;
            return false;
        }

        // D13: Offline singleplayer background lifecycle safeguard (automatic crash-safe save + halt, no playable pause button).
        public bool OnAppBackground()
        {
            LifecycleHalted = true;
            return SaveNow();
        }

        public void OnAppResume()
        {
            LifecycleHalted = false;
        }

        public bool SaveNow()
        {
            var env = BuildEnvelope(
                Sim, Ai, Meta, TimelineId, TimelineCounter,
                ZoneId, completedZonesInEpoch, retiredTimelines, checkpoints, commandLog);
            try
            {
                saveManager.SaveAtomic(storage, savePath, env);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public SaveEnvelopeDto ExportEnvelope() => BuildEnvelope(
            Sim, Ai, Meta, TimelineId, TimelineCounter,
            ZoneId, completedZonesInEpoch, retiredTimelines, checkpoints, commandLog);

        SaveEnvelopeDto BuildEnvelope(
            ZoneSimulation sim,
            ZoneAiController ai,
            MetaLedger meta,
            string timelineId,
            int timelineCounter,
            string zoneId,
            List<string> completedZones,
            List<string> retired,
            List<TimelineCheckpointDto> cps,
            List<TimedCommandDto> cmds)
        {
            return new SaveEnvelopeDto
            {
                schemaVersion = SaveEnvelopeDto.CurrentSchemaVersion,
                contentVersion = sim.Rules.contentVersion,
                contentHash = sim.Rules.ComputeContentHash(),
                gameBuild = "0.6.0-nile-1",
                campaign = CaptureCampaign?.Invoke() ?? LoadedCampaign,
                campaignId = CampaignId,
                epochId = EpochId,
                zoneId = zoneId,
                timelineId = timelineId,
                timelineCounter = timelineCounter,
                gameMode = (int)Mode,
                completedZoneIdsInEpoch = completedZones.ToArray(),
                retiredTimelineIds = retired.ToArray(),
                meta = meta.Export(),
                world = sim.ExportSnapshot(),
                ai = ai.ExportState(),
                checkpoints = cps.ToArray(),
                commandLog = cmds.ToArray(),
                worldStateHashHex = sim.ComputeStateHash().ToString("X16"),
                payloadChecksumHex = ""
            };
        }
    }
}
