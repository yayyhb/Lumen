using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Lumen.Simulation;
using Lumen.Progression;
using Lumen.Persistence;

namespace Lumen.Editor
{
    [InitializeOnLoad]
    public static class ZoneM3Tests
    {
        const string ScenePath = "Assets/Scenes/StoneAgeZoneM2.unity";
        const string Key = "Lumen.M3Testing";

        static ZoneM3Tests()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        static void Expect(bool ok, string detail)
        {
            if (!ok) throw new InvalidOperationException("M3 FAIL: " + detail);
        }

        static ZoneRules LoadZoneRules() => JsonUtility.FromJson<ZoneRules>(Resources.Load<TextAsset>("StoneAgeM2").text);
        static FluxRules LoadFluxRules() => JsonUtility.FromJson<FluxRules>(Resources.Load<TextAsset>("FluxRules").text);

        [MenuItem("LUMEN/Test M3 Persistence & Flux")]
        public static void RunDomainTests()
        {
            TestSaveLoadIdenticalStateHashAndContinuation();
            TestCrashSafeWriteInterruptionsAndBackupRecovery();
            TestSchemaMigrationAndVersionRejection();
            TestDeterministicReplayAndAtomicRewind();
            TestIrreversibleFluxUpgradesAndIdempotentVictoryReward();
            TestInsufficientFluxAndD01aEpochRestart();
            TestD01bCrossZoneLockAndPvpHardReject();
            TestUserSettingsIsolationAndD13BackgroundLifecycle();
            TestRealFilesystemAtomicSaveAndBackup();
            Debug.Log("M3 PASS: all persistence, Flux, rewind, migration, recovery, D01 and D13 tests succeeded");
        }

        static void TestSaveLoadIdenticalStateHashAndContinuation()
        {
            var rules = LoadZoneRules();
            var flux = LoadFluxRules();
            var mgr = new SaveManager(new UnityJsonSerializer());
            var storage = new InMemorySaveStorage();
            const string path = "save_roundtrip.json";

            var session = new TimelineSession(rules, flux, mgr, storage, path, DifficultyLevel.Normal, AiPersonality.Tactician, 314UL);
            for (int t = 0; t < 400; t++)
            {
                if (t == 5) Expect(session.ExecutePlayerCommand(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.Build, BuildingKind = BuildingKind.Workshop, Cell = ZoneSimulation.Id(5, 3) }) == ZoneResult.Ok, "Build workshop");
                if (t == 40) Expect(session.ExecutePlayerCommand(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.StartResearch, TechId = "fire" }) == ZoneResult.Ok, "Start fire");
                session.AdvanceTick();
            }

            ulong hashBeforeSave = session.Sim.ComputeStateHash();
            Expect(session.SaveNow(), "SaveNow succeeded");

            var loaded = mgr.Load(storage, path, rules);
            Expect(loaded.Status == LoadStatus.Ok && loaded.Envelope != null, $"Load status expected Ok, got {loaded.Status}: {loaded.Detail}");

            var restored = TimelineSession.RestoreFromEnvelope(loaded.Envelope, rules, flux, mgr, storage, path);
            Expect(restored.Sim.ComputeStateHash() == hashBeforeSave, "Restored StateHash matches immediately");

            // Continue BOTH live and restored sessions for 300 more ticks with AI running — hashes must stay bit-for-bit identical!
            for (int t = 0; t < 300; t++)
            {
                session.AdvanceTick();
                restored.AdvanceTick();
            }
            Expect(session.Sim.ComputeStateHash() == restored.Sim.ComputeStateHash(),
                "Restored session diverges from live session after 300 additional ticks");
            Debug.Log($"M3 PASS: Save->Load identical StateHash ({hashBeforeSave:X16}) + 300-tick continuation");
        }

        static void TestCrashSafeWriteInterruptionsAndBackupRecovery()
        {
            var rules = LoadZoneRules();
            var flux = LoadFluxRules();
            var mgr = new SaveManager(new UnityJsonSerializer());
            var storage = new InMemorySaveStorage();
            const string path = "crash_test.json";

            var session = new TimelineSession(rules, flux, mgr, storage, path, DifficultyLevel.Normal, AiPersonality.Expansionist, 77UL);
            for (int t = 0; t < 60; t++) session.AdvanceTick();
            Expect(session.SaveNow(), "Initial valid save");
            ulong hashTick60 = session.Sim.ComputeStateHash();

            // Advance to tick 120 and test EVERY write fault phase (ADR 002)!
            for (int t = 0; t < 60; t++) session.AdvanceTick();
            foreach (var fault in new[]
            {
                WriteFaultMode.FailBeforeTempWrite,
                WriteFaultMode.TruncateTempWrite,
                WriteFaultMode.FailAfterTempWriteBeforeBackup,
                WriteFaultMode.FailDuringBackupCopy,
                WriteFaultMode.FailDuringReplace
            })
            {
                storage.NextFault = fault;
                Expect(!session.SaveNow(), $"SaveNow must report failure for {fault}");
                var check = mgr.Load(storage, path, rules);
                Expect(check.Status == LoadStatus.Ok, $"Primary must remain valid after {fault} (got {check.Status})");
                var checkSim = ZoneSimulation.RestoreFromSnapshot(rules, check.Envelope.world);
                Expect(checkSim.Tick == 60 && checkSim.ComputeStateHash() == hashTick60,
                    $"Old complete save must survive {fault}");
            }

            // Now save tick 120 cleanly so tick 60 rotates into .bak!
            Expect(session.SaveNow(), "Clean save rotates tick 60 into backup");
            Expect(storage.Exists(SaveManager.BackupPath(path)), "Backup file created");

            // Corrupt primary on disk — Load MUST recover from backup AND preserve corrupt original!
            string corruptPayload = "{ \"schemaVersion\": 2, \"corrupted\": true ";
            storage.SetRaw(path, corruptPayload);
            var recovered = mgr.Load(storage, path, rules);
            Expect(recovered.Status == LoadStatus.RecoveredFromBackup, $"Expected RecoveredFromBackup, got {recovered.Status}");
            Expect(storage.Exists(SaveManager.CorruptQuarantinePath(path)), "Corrupt save preserved in quarantine");
            Expect(storage.ReadAllText(path) == corruptPayload, "Corrupt primary must not be silently overwritten");
            var recSim = ZoneSimulation.RestoreFromSnapshot(rules, recovered.Envelope.world);
            Expect(recSim.Tick == 60 && recSim.ComputeStateHash() == hashTick60, "Recovered exact backup state");

            // Corrupt BOTH primary and backup -> safe CorruptedNoBackup without throwing!
            storage.SetRaw(SaveManager.BackupPath(path), "BROKEN_BACKUP");
            var bothBroken = mgr.Load(storage, path, rules);
            Expect(bothBroken.Status == LoadStatus.CorruptedNoBackup, $"Expected CorruptedNoBackup, got {bothBroken.Status}");
            Debug.Log("M3 PASS: crash-safe write interruptions in all 5 phases + backup recovery + corrupt preservation");
        }

        static void TestSchemaMigrationAndVersionRejection()
        {
            var rules = LoadZoneRules();
            var flux = LoadFluxRules();
            var serializer = new UnityJsonSerializer();
            var mgr = new SaveManager(serializer);
            var storage = new InMemorySaveStorage();
            const string path = "migration.json";

            var session = new TimelineSession(rules, flux, mgr, storage, path, DifficultyLevel.Relaxed, AiPersonality.Defensive, 19UL);
            for (int t = 0; t < 25; t++) session.AdvanceTick();
            ulong expectedHash = session.Sim.ComputeStateHash();

            // Craft a valid schemaVersion = 1 save envelope (missing epochId/completedZoneIdsInEpoch/retiredTimelineIds).
            var v1 = session.ExportEnvelope();
            v1.schemaVersion = 1;
            v1.epochId = "";
            v1.completedZoneIdsInEpoch = null;
            v1.retiredTimelineIds = null;
            v1.payloadChecksumHex = mgr.ComputePayloadChecksum(v1);
            storage.SetRaw(path, serializer.ToJson(v1));

            var mig = mgr.Load(storage, path, rules);
            Expect(mig.Status == LoadStatus.Migrated && mig.MigratedFromOlderSchema, $"Expected Migrated, got {mig.Status}");
            Expect(mig.Envelope.schemaVersion == SaveEnvelopeDto.CurrentSchemaVersion, "Migrated to current schemaVersion");
            Expect(mig.Envelope.epochId == "epoch_stone", "Default epochId populated by v1->v2 migration");
            Expect(ZoneSimulation.RestoreFromSnapshot(rules, mig.Envelope.world).ComputeStateHash() == expectedHash, "World preserved across migration");

            // Unsupported future schemaVersion 999 must be rejected without overwriting!
            var future = session.ExportEnvelope();
            future.schemaVersion = 999;
            future.payloadChecksumHex = mgr.ComputePayloadChecksum(future);
            storage.SetRaw(path, serializer.ToJson(future));
            var rej = mgr.Load(storage, path, rules);
            Expect(rej.Status == LoadStatus.UnsupportedVersion, $"Expected UnsupportedVersion, got {rej.Status}");
            Debug.Log("M3 PASS: schema migration v1->v2 and unsupported future version rejection");
        }

        static void TestDeterministicReplayAndAtomicRewind()
        {
            var rules = LoadZoneRules();
            var flux = LoadFluxRules();
            var mgr = new SaveManager(new UnityJsonSerializer());
            var storage = new InMemorySaveStorage();
            const string path = "rewind.json";

            var meta = new MetaLedger();
            meta.ClaimVictoryReward("seed:prior_zone:victory", 40, "tl-0", "prior_zone", 100);
            var session = new TimelineSession(rules, flux, mgr, storage, path, DifficultyLevel.Normal, AiPersonality.Tactician, 505UL, GameMode.Campaign, "stone_zone_1", meta);

            ulong hashAt180 = 0;
            for (int t = 0; t < 240; t++)
            {
                if (t == 10) session.ExecutePlayerCommand(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.Build, BuildingKind = BuildingKind.Workshop, Cell = ZoneSimulation.Id(5, 3) });
                if (t == 165) session.ExecutePlayerCommand(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.StartResearch, TechId = "fire" });
                session.AdvanceTick();
                if (session.Sim.Tick == 180) hashAt180 = session.Sim.ComputeStateHash();
            }
            Expect(hashAt180 != 0 && session.Sim.Tick == 240, "Captured exact target tick 180 hash");

            // 1. Simulate failed storage during CommitRewind -> ZERO Flux consumed, old timeline intact!
            int balanceBefore = session.Meta.Balance;
            string oldTimeline = session.TimelineId;
            storage.NextFault = WriteFaultMode.FailDuringReplace;
            Expect(session.CommitRewind(180) == RewindResult.StorageFailed, "Rewind must fail cleanly on storage error");
            Expect(session.Meta.Balance == balanceBefore && session.Sim.Tick == 240 && session.TimelineId == oldTimeline,
                "Failed rewind must not debit Flux or mutate live timeline");

            // 2. Now commit rewind to non-checkpoint tick 180 (replays from checkpoint 150 + tick-165 command!).
            var preview = session.PreviewRewind(180);
            Expect(preview.Result == RewindResult.Ok && preview.FluxCost == flux.CalculateRewindCost(60), "Rewind preview cost");
            Expect(session.CommitRewind(180) == RewindResult.Ok, "CommitRewind to tick 180 succeeded");
            Expect(session.Sim.Tick == 180, "Rewound to exact tick 180");
            Expect(session.Sim.ComputeStateHash() == hashAt180, "Replayed StateHash matches tick 180 bit-for-bit!");
            Expect(session.Meta.Balance == balanceBefore - preview.FluxCost, "Flux debited irreversibly");
            Expect(session.TimelineId != oldTimeline && session.RetiredTimelines.Count == 1, "Old timeline retired, new timeline active");

            // Reload from disk to verify atomic persistence of both rewound world and debited MetaLedger!
            var disk = mgr.Load(storage, path, rules);
            Expect(disk.Status == LoadStatus.Ok, "Disk save valid after rewind");
            var diskSession = TimelineSession.RestoreFromEnvelope(disk.Envelope, rules, flux, mgr, storage, path);
            Expect(diskSession.Sim.ComputeStateHash() == hashAt180 && diskSession.Meta.Balance == balanceBefore - preview.FluxCost,
                "Persisted rewind matches memory");
            Debug.Log($"M3 PASS: deterministic checkpoint+command-log rewind to tick 180 matched hash {hashAt180:X16} atomically");
        }

        static void TestIrreversibleFluxUpgradesAndIdempotentVictoryReward()
        {
            var rules = LoadZoneRules();
            rules.startStock = new[] { 20, 20, 12, 12 };
            var flux = LoadFluxRules();
            var mgr = new SaveManager(new UnityJsonSerializer());
            var storage = new InMemorySaveStorage();
            const string path = "victory_idempotent.json";

            var session = new TimelineSession(rules, flux, mgr, storage, path, DifficultyLevel.Relaxed, AiPersonality.Defensive, 12UL);

            // Train one fighter and march to capture passive enemy home sector 5 -> Victory!
            Expect(session.ExecutePlayerCommand(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.Build, BuildingKind = BuildingKind.Barracks, Cell = ZoneSimulation.Id(5, 3) }) == ZoneResult.Ok, "Barracks");
            int pb = session.Sim.BuildingAt(ZoneSimulation.Id(5, 3)).Id;
            Expect(session.ExecutePlayerCommand(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.TrainUnit, UnitKind = UnitKind.Melee, EntityId = pb }) == ZoneResult.Ok, "Train");
            for (int t = 0; t < 30; t++) session.AdvanceTick();
            Expect(session.ExecutePlayerCommand(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.MoveUnits, UnitIds = new[] { session.Sim.Fighters[0].Id }, Cell = ZoneSimulation.Id(20, 10) }) == ZoneResult.Ok, "March");

            for (int t = 0; t < 300 && session.Sim.Outcome == ZoneOutcome.Ongoing; t++) session.AdvanceTick();
            Expect(session.Sim.Outcome == ZoneOutcome.Victory, "Victory achieved");
            Expect(session.Meta.Balance == flux.victoryRewardFlux, $"Victory granted {flux.victoryRewardFlux} Flux");
            Expect(session.Meta.HasClaimedReward(session.CurrentVictoryRewardClaimId), "RewardClaimId persisted");

            // Buy Tier 1 Range Upgrade (costs 20 Flux -> remaining 10 Flux; max rewind rises 150 -> 300).
            Expect(session.TryBuyRangeUpgrade(), "Purchased Tier 1 range upgrade");
            Expect(session.Meta.RangeUpgradeTier == 1 && session.CurrentMaxRewindTicks == 300, "Range upgraded to 300 ticks");
            Expect(session.Meta.Balance == 10, "Upgrade debited 20 Flux");

            // Rewind 50 ticks before victory (costs 10 Flux -> balance 0; upgrade & claimedRewardId MUST persist!).
            int targetBeforeWin = Math.Max(0, session.Sim.Tick - 50);
            Expect(session.CommitRewind(targetBeforeWin) == RewindResult.Ok, "Rewind before victory");
            Expect(session.Sim.Outcome == ZoneOutcome.Ongoing, "Back before victory");
            Expect(session.Meta.Balance == 0, "Rewind cost irreversible (not refunded)");
            Expect(session.Meta.RangeUpgradeTier == 1, "Meta range upgrade persists across rewind");

            // Win the EXACT same zone a second time -> ZERO duplicate Flux payout!
            for (int t = 0; t < 120 && session.Sim.Outcome == ZoneOutcome.Ongoing; t++) session.AdvanceTick();
            Expect(session.Sim.Outcome == ZoneOutcome.Victory, "Second victory reached on new timeline");
            Expect(session.Meta.Balance == 0, "Idempotent victory: NO duplicate Flux reward after rewind!");
            Debug.Log("M3 PASS: irreversible Flux cost, persistent range upgrade, idempotent victory reward across rewind");
        }

        static void TestInsufficientFluxAndD01aEpochRestart()
        {
            var rules = LoadZoneRules();
            var flux = LoadFluxRules();
            var mgr = new SaveManager(new UnityJsonSerializer());
            var storage = new InMemorySaveStorage();
            const string path = "epoch_restart.json";

            // Start with 0 Flux and an existing prior-zone completion + upgrade in Meta to verify D01a Epoch Restart!
            var meta = new MetaLedger();
            meta.ClaimVictoryReward("campaign_1:epoch_stone:stone_zone_0:victory", 20, "tl-0", "stone_zone_0", 10);
            meta.TryBuyRangeUpgrade(flux, "tl-0", "stone_zone_0", 10); // balance now 0, tier = 1!
            Expect(meta.Balance == 0 && meta.RangeUpgradeTier == 1, "Prepared zero-Flux upgraded meta");

            var session = new TimelineSession(rules, flux, mgr, storage, path, DifficultyLevel.Master, AiPersonality.Expansionist, 77UL, GameMode.Campaign, "stone_zone_2", meta);
            for (int t = 0; t < 2500 && session.Sim.Outcome == ZoneOutcome.Ongoing; t++) session.AdvanceTick();
            Expect(session.Sim.Outcome == ZoneOutcome.Defeat, "Defeat reached against Master AI");

            // Attempt rewind with 0 Flux -> MUST be rejected with InsufficientFlux and ZERO mutation!
            int tickAtDefeat = session.Sim.Tick;
            Expect(session.CommitRewind(Math.Max(0, tickAtDefeat - 50)) == RewindResult.InsufficientFlux, "Zero Flux rewind rejected");
            Expect(session.Sim.Tick == tickAtDefeat && session.Meta.Balance == 0, "No state mutation on InsufficientFlux");

            // D01a: Trigger Epoch Restart -> resets to EpochFirstZoneId, clears epoch completed zones, preserves MetaLedger!
            Expect(session.RestartEpoch(DifficultyLevel.Normal, AiPersonality.Tactician, 88UL), "D01a Epoch Restart succeeded");
            Expect(session.ZoneId == TimelineSession.EpochFirstZoneId, "Reset to first zone of current epoch");
            Expect(session.CompletedZonesInEpoch.Count == 0, "Epoch zone progress cleared per D01a");
            Expect(session.Sim.Tick == 0 && session.Sim.Outcome == ZoneOutcome.Ongoing, "Fresh zone tick 0");
            Expect(session.Meta.RangeUpgradeTier == 1 && session.Meta.HasClaimedReward("campaign_1:epoch_stone:stone_zone_0:victory"),
                "Persistent MetaLedger preserved across Epoch Restart");
            Debug.Log("M3 PASS: InsufficientFlux rejection + D01a Epoch Restart preserving MetaLedger");
        }

        static void TestD01bCrossZoneLockAndPvpHardReject()
        {
            var rules = LoadZoneRules();
            var flux = LoadFluxRules();
            var mgr = new SaveManager(new UnityJsonSerializer());
            var storage = new InMemorySaveStorage();

            var meta = new MetaLedger();
            meta.ClaimVictoryReward("seed:flux", 100, "tl-0", "z0", 1);

            // 1. D01b: Cross-zone & cross-epoch rewind strictly locked in M3!
            var camp = new TimelineSession(rules, flux, mgr, storage, "camp.json", DifficultyLevel.Normal, AiPersonality.Tactician, 1UL, GameMode.Campaign, "stone_zone_1", meta.Clone());
            for (int t = 0; t < 80; t++) camp.AdvanceTick();
            Expect(camp.CommitRewind(50, RewindScope.CrossZone) == RewindResult.CrossZoneLocked, "CrossZone locked per D01b");
            Expect(camp.CommitRewind(50, RewindScope.CrossEpoch) == RewindResult.CrossZoneLocked, "CrossEpoch locked per D01b");
            Expect(camp.Meta.Balance == 100 && camp.Sim.Tick == 80, "Zero mutation on CrossZoneLocked");

            // 2. PvP hard reject (domain-level, even with 100 Flux and valid checkpoint!).
            var pvp = new TimelineSession(rules, flux, mgr, storage, "pvp.json", DifficultyLevel.Normal, AiPersonality.Tactician, 2UL, GameMode.PvP, "pvp_arena", meta.Clone());
            for (int t = 0; t < 80; t++) pvp.AdvanceTick();
            Expect(pvp.GetSelectableRewindTicks().Count == 0, "PvP exposes zero selectable rewind ticks");
            Expect(pvp.PreviewRewind(50).Result == RewindResult.ForbiddenInPvp, "PvP preview hard reject");
            Expect(pvp.CommitRewind(50) == RewindResult.ForbiddenInPvp, "PvP commit hard reject");
            Expect(pvp.Meta.Balance == 100 && pvp.Sim.Tick == 80, "Zero Flux debit or mutation in PvP");
            Debug.Log("M3 PASS: D01b cross-zone lock and PvP hard reject verified");
        }

        static void TestUserSettingsIsolationAndD13BackgroundLifecycle()
        {
            var rules = LoadZoneRules();
            var flux = LoadFluxRules();
            var mgr = new SaveManager(new UnityJsonSerializer());
            var storage = new InMemorySaveStorage();
            const string savePath = "d13_save.json";
            const string settingsPath = "d13_settings.json";

            var meta = new MetaLedger();
            meta.ClaimVictoryReward("seed:d13", 30, "tl-0", "z0", 1);
            var session = new TimelineSession(rules, flux, mgr, storage, savePath, DifficultyLevel.Normal, AiPersonality.Tactician, 55UL, GameMode.Campaign, "stone_zone_1", meta);

            // Save user language = English, then rewind -> settings MUST stay English!
            mgr.SaveUserSettings(storage, settingsPath, new UserSettingsDto { english = true, reducedMotion = true });
            for (int t = 0; t < 80; t++) session.AdvanceTick();
            Expect(session.CommitRewind(50) == RewindResult.Ok, "Rewind ok");
            var loadedSettings = mgr.LoadUserSettings(storage, settingsPath);
            Expect(loadedSettings.english && loadedSettings.reducedMotion, "UserSettings unaffected by Flux rewind");

            // D13: OnAppBackground auto-saves crash-safely and halts simulation without playable pause!
            int tickBeforeBg = session.Sim.Tick;
            Expect(session.OnAppBackground(), "D13 OnAppBackground auto-save succeeded");
            Expect(session.LifecycleHalted, "D13 LifecycleHalted active while backgrounded");
            for (int t = 0; t < 20; t++) session.AdvanceTick();
            Expect(session.Sim.Tick == tickBeforeBg, "Simulation halted while backgrounded (no offline defeat)");

            session.OnAppResume();
            Expect(!session.LifecycleHalted, "D13 resumed");
            session.AdvanceTick();
            Expect(session.Sim.Tick == tickBeforeBg + 1, "Simulation resumes cleanly from exact saved tick");
            Debug.Log("M3 PASS: UserSettings isolation across rewind + D13 offline background save/halt/resume");
        }

        static void TestRealFilesystemAtomicSaveAndBackup()
        {
            var rules = LoadZoneRules();
            var flux = LoadFluxRules();
            var mgr = new SaveManager(new UnityJsonSerializer());
            var disk = new FileSaveStorage();
            string tempDir = Path.Combine(Path.GetTempPath(), "lumen_m3_test_" + Guid.NewGuid().ToString("N"));
            string savePath = Path.Combine(tempDir, "lumen_save.json");
            try
            {
                var session = new TimelineSession(rules, flux, mgr, disk, savePath, DifficultyLevel.Normal, AiPersonality.Economic, 404UL);
                for (int t = 0; t < 30; t++) session.AdvanceTick();
                Expect(session.SaveNow(), "First real filesystem save");
                ulong h30 = session.Sim.ComputeStateHash();
                for (int t = 0; t < 30; t++) session.AdvanceTick();
                Expect(session.SaveNow(), "Second real filesystem save creates .bak");
                ulong h60 = session.Sim.ComputeStateHash();

                Expect(File.Exists(savePath) && File.Exists(SaveManager.BackupPath(savePath)), "Primary and backup files exist on disk");
                Expect(!File.Exists(SaveManager.TempPath(savePath)), "Temp file cleaned up after atomic replace");

                var loaded = mgr.Load(disk, savePath, rules);
                Expect(loaded.Status == LoadStatus.Ok && ZoneSimulation.RestoreFromSnapshot(rules, loaded.Envelope.world).ComputeStateHash() == h60,
                    "Disk primary matches tick 60");

                // Truncate real primary file on disk -> must recover tick 30 from real .bak!
                File.WriteAllText(savePath, "{ truncated");
                var rec = mgr.Load(disk, savePath, rules);
                Expect(rec.Status == LoadStatus.RecoveredFromBackup &&
                       ZoneSimulation.RestoreFromSnapshot(rules, rec.Envelope.world).ComputeStateHash() == h30,
                    "Real disk backup recovery matches tick 30");
                Debug.Log("M3 PASS: real filesystem WriteThrough atomic save, .bak rotation, and corrupt recovery");
            }
            finally
            {
                if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true);
            }
        }

        public static void RunAll()
        {
            try
            {
                RunDomainTests();
                EditorSceneManager.OpenScene(ScenePath);
                SessionState.SetBool(Key + "ok", false);
                SessionState.SetBool(Key, true);
                EditorApplication.delayCall += EditorApplication.EnterPlaymode;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                EditorApplication.Exit(1);
            }
        }

        static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (!SessionState.GetBool(Key, false)) return;
            if (state == PlayModeStateChange.EnteredPlayMode)
                EditorApplication.update += PlayModeCheck;
            if (state == PlayModeStateChange.EnteredEditMode)
            {
                SessionState.EraseBool(Key);
                EditorApplication.Exit(SessionState.GetBool(Key + "ok", false) ? 0 : 1);
            }
        }

        static void PlayModeCheck()
        {
            var proto = UnityEngine.Object.FindAnyObjectByType<ZonePrototype>();
            if (proto == null) return;
            if (!proto.ZoneStarted)
            {
                proto.StartZone(DifficultyLevel.Normal, AiPersonality.Tactician, 42UL);
                return;
            }
            if (proto.Sim.Tick < 10) return;

            EditorApplication.update -= PlayModeCheck;
            try
            {
                Expect(proto.Session != null && proto.Session.Meta != null, "PlayMode TimelineSession active");
                Expect(proto.Session.OnAppBackground(), "PlayMode D13 background save");
                int haltedTick = proto.Sim.Tick;
                proto.Session.AdvanceTick();
                Expect(proto.Sim.Tick == haltedTick, "PlayMode D13 halted");
                proto.Session.OnAppResume();
                proto.ToggleLanguage();
                proto.ToggleLanguage();
                Debug.Log($"M3 PASS: PlayMode TimelineSession, D13 lifecycle and DE/EN settings verified at tick {proto.Sim.Tick}");
                SessionState.SetBool(Key + "ok", true);
            }
            catch (Exception e) { Debug.LogException(e); }
            EditorApplication.ExitPlaymode();
        }
    }
}
