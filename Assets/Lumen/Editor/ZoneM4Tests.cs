using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Lumen.Campaign;
using Lumen.Persistence;
using Lumen.Progression;
using Lumen.Simulation;

namespace Lumen.Editor
{
    [InitializeOnLoad]
    public static class ZoneM4Tests
    {
        const string ScenePath = "Assets/Scenes/StoneAgeZoneM2.unity";
        const string Key = "Lumen.M4Testing";

        static ZoneM4Tests()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        static void Expect(bool ok, string detail)
        {
            if (!ok) throw new InvalidOperationException("M4 FAIL: " + detail);
        }

        static ZoneRules LoadZoneRules() => JsonUtility.FromJson<ZoneRules>(Resources.Load<TextAsset>("StoneAgeM2").text);
        static FluxRules LoadFluxRules() => JsonUtility.FromJson<FluxRules>(Resources.Load<TextAsset>("FluxRules").text);
        static CampaignCatalog LoadCatalog() => new CampaignCatalog(JsonUtility.FromJson<CampaignCatalogDto>(Resources.Load<TextAsset>("CampaignM4").text));

        [MenuItem("LUMEN/Test M4 Legacy & Campaign")]
        public static void RunDomainTests()
        {
            TestCatalogValidationAndSecondZoneUnlock();
            TestLegacySurplusReserveDeficitAndConservation();
            TestExpeditionCapacityAndAtomicTransferNoDuplication();
            TestVoluntaryRevisitNoParallelSimulationAndNoAlerts();
            TestD04cTimelineRewindWithLegacyDeliveriesNoDuplication();
            TestEpochGatingBothWinsAndKeyTechsAndFilmChronicle();
            Debug.Log("M4 PASS: all legacy, expedition, epoch-gate, film placeholder, and D04 tests succeeded");
        }

        static CampaignSession CreateCampaign(ZoneRules rulesOverride = null)
        {
            var rules = rulesOverride ?? LoadZoneRules();
            var flux = LoadFluxRules();
            var catalog = LoadCatalog();
            var mgr = new SaveManager(new UnityJsonSerializer());
            var storage = new InMemorySaveStorage();
            return new CampaignSession(catalog, rules, flux, mgr, storage, "m4_save.json");
        }

        internal static void WinActiveZoneQuickly(CampaignSession camp)
        {
            var sim = camp.ActiveSession.Sim;
            // Ensure enough stock for Barracks + 1 Melee fighter via fair gathering or test startPackage
            Expect(camp.ActiveSession.ExecutePlayerCommand(new ZoneCommand
            {
                Actor = FactionId.Player,
                Kind = ZoneCommandKind.Build,
                BuildingKind = BuildingKind.Barracks,
                Cell = ZoneSimulation.Id(5, 3)
            }) == ZoneResult.Ok, "Build Barracks to win zone");
            int bId = sim.BuildingAt(ZoneSimulation.Id(5, 3)).Id;
            for (int n = 0; n < 4; n++)
            {
                Expect(camp.ActiveSession.ExecutePlayerCommand(new ZoneCommand
                {
                    Actor = FactionId.Player,
                    Kind = ZoneCommandKind.TrainUnit,
                    UnitKind = UnitKind.Melee,
                    EntityId = bId
                }) == ZoneResult.Ok, "Train Melee fighter");
                for (int t = 0; t < 28; t++) camp.AdvanceCampaignTick();
            }
            for (int round = 0; round < 6 && sim.Outcome == ZoneOutcome.Ongoing; round++)
            {
                var ownIds = new System.Collections.Generic.List<int>();
                foreach (var f in sim.Fighters)
                    if (f.Owner == FactionId.Player && f.State == UnitState.Active) ownIds.Add(f.Id);
                Expect(ownIds.Count >= 1, "Own fighters active");

                int targetCell = ZoneSimulation.Id(20, 10);
                foreach (var s in sim.Sectors)
                    if (s.Owner == FactionId.Enemy) { targetCell = s.CenterCell; break; }
                foreach (var ef in sim.Fighters)
                    if (ef.Owner == FactionId.Enemy && ef.State == UnitState.Active) { targetCell = ef.Cell; break; }

                camp.ActiveSession.ExecutePlayerCommand(new ZoneCommand
                {
                    Actor = FactionId.Player,
                    Kind = ZoneCommandKind.SetFormation,
                    UnitIds = ownIds.ToArray(),
                    Formation = FormationType.Wedge
                });
                Expect(camp.ActiveSession.ExecutePlayerCommand(new ZoneCommand
                {
                    Actor = FactionId.Player,
                    Kind = ZoneCommandKind.MoveUnits,
                    UnitIds = ownIds.ToArray(),
                    Cell = targetCell
                }) == ZoneResult.Ok, "March toward remaining enemy force/sector");
                for (int t = 0; t < 180 && sim.Outcome == ZoneOutcome.Ongoing; t++) camp.AdvanceCampaignTick();
            }
            Expect(sim.Outcome == ZoneOutcome.Victory, $"Zone {camp.ActiveZoneId} conquered");
        }

        static void TestCatalogValidationAndSecondZoneUnlock()
        {
            var catalog = LoadCatalog();
            Expect(Array.FindAll(catalog.Data.zones,z=>z.epochId=="epoch_stone").Length == 2, "Two Stone Age zones configured");
            Expect(catalog.Epochs.Count == 2 && catalog.GetEpoch("epoch_stone").nextEpochId == "epoch_bronze", "Stone -> Bronze epoch configured");

            var rules = LoadZoneRules();
            rules.startStock = new[] { 20, 20, 12, 12 };
            var camp = CreateCampaign(rules);
            // Zone 2 must be locked before winning Zone 1.
            Expect(camp.IsZoneUnlocked("stone_zone_1") && !camp.IsZoneUnlocked("stone_zone_2"), "Zone 2 initially locked");
            Expect(camp.StartZoneWithExpedition("stone_zone_2", DifficultyLevel.Relaxed, AiPersonality.Defensive) == ExpeditionResult.ZoneLocked,
                "Cannot enter locked Zone 2");

            // Override Zone 1 startPackage on catalog copy for quick victory test
            camp.Catalog.GetZone("stone_zone_1").startPackage = new[] { 20, 20, 12, 12 };
            Expect(camp.StartZoneWithExpedition("stone_zone_1", DifficultyLevel.Relaxed, AiPersonality.Defensive) == ExpeditionResult.Ok, "Start Zone 1");
            WinActiveZoneQuickly(camp);

            // D04a: Victory unlocks Zone 2; legacy handoff happens on explicit departure (not before).
            Expect(camp.IsZoneWon("stone_zone_1") && camp.IsZoneUnlocked("stone_zone_2"), "Zone 2 unlocked after Zone 1 victory");
            Expect(!camp.HasLegacy("stone_zone_1"), "D04a: legacy handoff occurs on explicit departure, not before");
            Expect(camp.DepartActiveZoneToLegacy(), "Explicit departure hands Zone 1 to Legacy");
            Expect(camp.HasLegacy("stone_zone_1") && camp.ActiveSession == null, "Zone 1 now in Economic Legacy");
            Debug.Log("M4 PASS: catalog validation, Zone 2 unlock, D04a explicit departure to Legacy");
        }

        static void TestLegacySurplusReserveDeficitAndConservation()
        {
            var rules = LoadZoneRules();
            var camp = CreateCampaign(rules);
            camp.Catalog.GetZone("stone_zone_1").startPackage = new[] { 20, 20, 12, 12 };
            Expect(camp.StartZoneWithExpedition("stone_zone_1", DifficultyLevel.Relaxed, AiPersonality.Defensive) == ExpeditionResult.Ok, "Start Zone 1");

            // Build a Workshop in Zone 1 so real tool crafting happens in Legacy too.
            Expect(camp.ActiveSession.ExecutePlayerCommand(new ZoneCommand
            {
                Actor = FactionId.Player,
                Kind = ZoneCommandKind.Build,
                BuildingKind = BuildingKind.Workshop,
                Cell = ZoneSimulation.Id(5, 1)
            }) == ZoneResult.Ok, "Build Workshop in Zone 1");

            WinActiveZoneQuickly(camp);
            Expect(camp.DepartActiveZoneToLegacy(), "Depart Zone 1 to Legacy");

            var legacy = camp.LegacySettlements["stone_zone_1"];
            // D04b: 25% safety reserve on capacity 24 = 6 units + workshop input demand!
            Expect(legacy.ReservePercent == 25 && legacy.SafetyReserveUnits() == 6, "D04b 25% safety reserve verified");

            // Test Deficit case: when Stock <= LocalDemand, exportable surplus MUST be 0 (no penalty, no alert).
            int origWood = legacy.Stock[0];
            legacy.Stock[0] = 3; // below 6 safety reserve
            Expect(legacy.ComputeExportableSurplus(0, rules, camp.Catalog.Legacy) == 0, "Deficit stops export cleanly");
            legacy.Stock[0] = origWood;

            // Start Zone 2 and audit strict conservation across Legacy -> Pending -> Delivered in active play!
            camp.Catalog.GetZone("stone_zone_2").startPackage = new[] { 4, 4, 2, 0 }; // plenty of storage room to receive exports
            int[] initTotal = new int[4];
            for (int r = 0; r < 4; r++)
                initTotal[r] = legacy.Stock[r] + (r < 3 ? legacy.DepositRemaining[r] : 0);

            Expect(camp.StartZoneWithExpedition("stone_zone_2", DifficultyLevel.Relaxed, AiPersonality.Defensive) == ExpeditionResult.Ok, "Start Zone 2");
            for (int t = 0; t < 250; t++) camp.AdvanceCampaignTick();

            int deliveredTotal = 0;
            int[] inTransit = new int[4];
            int[] delivered = new int[4];
            foreach (var tx in camp.TradeLedger)
            {
                if (tx.kind != (int)TradeTxKind.LegacyExport) continue;
                for (int r = 0; r < 4; r++)
                {
                    if (tx.status == (int)TradeTxStatus.Pending) inTransit[r] += tx.goods[r];
                    if (tx.status == (int)TradeTxStatus.Delivered) { delivered[r] += tx.goods[r]; deliveredTotal += tx.goods[r]; }
                }
            }
            Expect(deliveredTotal > 0, $"Real surplus legacy exports delivered during active play (delivered={deliveredTotal})");
            Expect(camp.LegacyMandatoryAlertsCount == 0, "Zero forced alerts from legacy settlements");

            // Exact conservation check on Legacy settlement:
            // Stock + DepositRemaining + InTransit + Delivered + ConsumedInWorkshop == Initial + ToolsCrafted!
            for (int r = 0; r < 4; r++)
            {
                int lhs = legacy.Stock[r] + (r < 3 ? legacy.DepositRemaining[r] : 0) + inTransit[r] + delivered[r] + legacy.TotalConsumedLegacy[r];
                int rhs = initTotal[r] + (r == 3 ? legacy.TotalToolsCraftedLegacy : 0);
                Expect(lhs == rhs, $"Legacy conservation r={r}: lhs={lhs} rhs={rhs}");
                Expect(legacy.Stock[r] >= 0, $"No negative legacy stock r={r}");
            }
            Debug.Log($"M4 PASS: D04b real-surplus exports ({deliveredTotal} units), 25% reserve, deficit=0, exact conservation");
        }

        static void TestExpeditionCapacityAndAtomicTransferNoDuplication()
        {
            var rules = LoadZoneRules();
            var camp = CreateCampaign(rules);
            camp.Catalog.GetZone("stone_zone_1").startPackage = new[] { 20, 20, 12, 12 };
            camp.StartZoneWithExpedition("stone_zone_1", DifficultyLevel.Relaxed, AiPersonality.Defensive);
            WinActiveZoneQuickly(camp);
            camp.DepartActiveZoneToLegacy();

            var src = camp.LegacySettlements["stone_zone_1"];
            src.Stock[0] = 10; src.Stock[1] = 10; src.Stock[2] = 6; src.Stock[3] = 4;

            // Exceeding capacity MUST be rejected without debiting source!
            var tooBig = new ExpeditionManifest
            {
                sourceLegacyZoneId = "stone_zone_1",
                targetZoneId = "stone_zone_2",
                goods = new[] { 10, 10, 0, 0 } // 20 > cap 16
            };
            Expect(camp.ValidateExpedition(tooBig) == ExpeditionResult.ExceedsCapacity, "Over-capacity expedition rejected");
            Expect(src.Stock[0] == 10, "Rejected expedition does not debit source");

            // Valid expedition transfer: debit source atomically, credit target atomically, ZERO duplication!
            int woodBefore = src.Stock[0], stoneBefore = src.Stock[1], workersBefore = src.ActiveWorkers;
            var valid = new ExpeditionManifest
            {
                sourceLegacyZoneId = "stone_zone_1",
                targetZoneId = "stone_zone_2",
                goods = new[] { 4, 3, 2, 1 }, // sum = 10 <= 16
                extraWorkers = 1,
                meleeFighters = 1
            };
            Expect(camp.StartZoneWithExpedition("stone_zone_2", DifficultyLevel.Relaxed, AiPersonality.Defensive, valid) == ExpeditionResult.Ok,
                "Valid expedition dispatched");

            var dstSim = camp.ActiveSession.Sim;
            var z2 = camp.Catalog.GetZone("stone_zone_2");
            Expect(src.Stock[0] == woodBefore - 4 && src.Stock[1] == stoneBefore - 3 && src.ActiveWorkers == workersBefore - 1,
                "Source legacy atomically debited");
            Expect(dstSim.Faction(FactionId.Player).Stock[0] == z2.startPackage[0] + 4 &&
                   dstSim.Faction(FactionId.Player).Stock[1] == z2.startPackage[1] + 3,
                "Destination atomically credited (startPackage + expedition, zero duplication)");
            Expect(dstSim.ActiveCivilianCount(FactionId.Player) == rules.initialPeople + 1 &&
                   dstSim.ActiveFighterCount(FactionId.Player) == 1,
                "Expedition workers and fighter arrived");
            Debug.Log("M4 PASS: expedition capacity enforcement and atomic source->target transfer without duplication");
        }

        static void TestVoluntaryRevisitNoParallelSimulationAndNoAlerts()
        {
            var rules = LoadZoneRules();
            var camp = CreateCampaign(rules);
            camp.Catalog.GetZone("stone_zone_1").startPackage = new[] { 20, 20, 12, 12 };
            camp.StartZoneWithExpedition("stone_zone_1", DifficultyLevel.Relaxed, AiPersonality.Defensive);
            WinActiveZoneQuickly(camp);
            int fluxAfterWin = camp.Meta.Balance;
            camp.DepartActiveZoneToLegacy();

            var leg = camp.LegacySettlements["stone_zone_1"];
            Expect(!leg.IsMaterialized, "Legacy starts non-materialized");

            // Voluntarily revisit Zone 1!
            Expect(camp.RevisitLegacyZone("stone_zone_1"), "Voluntary revisit succeeded");
            Expect(leg.IsMaterialized && camp.ActiveZoneIsLegacyRevisit, "Legacy marked materialized (aggregate suspended)");

            // Trying to step aggregate while materialized MUST produce zero exports (never run simultaneously!).
            var parallelExport = leg.StepActivePlayInterval(rules, camp.Catalog.Legacy, 999);
            Expect(parallelExport[0] + parallelExport[1] + parallelExport[2] + parallelExport[3] == 0,
                "Aggregate MUST NOT run while zone is materialized");
            Expect(!camp.RevisitLegacyZone("stone_zone_1"), "Cannot materialize same zone twice");

            // Depart revisit -> returns cleanly to aggregate mode, ZERO duplicate victory Flux!
            Expect(camp.DepartActiveZoneToLegacy(), "Depart voluntary revisit back to Legacy");
            Expect(!leg.IsMaterialized && !camp.LegacySettlements["stone_zone_1"].IsMaterialized &&
                   camp.Meta.Balance == fluxAfterWin && camp.LegacyMandatoryAlertsCount == 0,
                "Returned cleanly to legacy with zero duplicate reward and zero forced alerts");
            Debug.Log("M4 PASS: voluntary legacy revisit, mutual exclusion of full/aggregate sim, zero forced alerts");
        }

        static void TestD04cTimelineRewindWithLegacyDeliveriesNoDuplication()
        {
            var rules = LoadZoneRules();
            var camp = CreateCampaign(rules);
            camp.Catalog.GetZone("stone_zone_1").startPackage = new[] { 20, 20, 12, 12 };
            camp.StartZoneWithExpedition("stone_zone_1", DifficultyLevel.Relaxed, AiPersonality.Defensive);
            WinActiveZoneQuickly(camp);
            camp.DepartActiveZoneToLegacy(); // Zone 1 victory granted +30 Flux!

            var leg = camp.LegacySettlements["stone_zone_1"];
            leg.Stock[0] = 20; // abundant wood surplus for legacy exports
            camp.Catalog.GetZone("stone_zone_2").startPackage = new[] { 4, 4, 2, 0 };
            camp.StartZoneWithExpedition("stone_zone_2", DifficultyLevel.Relaxed, AiPersonality.Defensive);

            // Run Zone 2 to tick 150 so tick-50 legacy shipment arrives at tick 110!
            int woodAtTick100 = 0;
            int legacyWoodAtTick100 = 0;
            for (int t = 0; t < 150; t++)
            {
                camp.AdvanceCampaignTick();
                if (camp.ActiveSession.Sim.Tick == 100)
                {
                    woodAtTick100 = camp.ActiveSession.Sim.Faction(FactionId.Player).Stock[0];
                    legacyWoodAtTick100 = camp.LegacySettlements["stone_zone_1"].Stock[0];
                }
            }

            int deliveredBeforeRewind = CountDeliveredLegacyWood(camp);
            Expect(deliveredBeforeRewind > 0, "Legacy wood delivered before rewind");

            // D04c: Rewind Zone 2 back to tick 100 (before tick-110 delivery!).
            int fluxBeforeRewind = camp.Meta.Balance;
            Expect(camp.RewindActiveZone(100) == RewindResult.Ok, "D04c RewindActiveZone to tick 100 succeeded");
            Expect(camp.ActiveSession.Sim.Tick == 100, "Active zone at tick 100");
            Expect(camp.Meta.Balance < fluxBeforeRewind, "Flux cost irreversibly debited");
            Expect(camp.ActiveSession.Sim.Faction(FactionId.Player).Stock[0] == woodAtTick100, "Active zone wood restored to tick 100");
            Expect(camp.LegacySettlements["stone_zone_1"].Stock[0] == legacyWoodAtTick100, "Legacy wood restored to tick 100");
            Expect(CountDeliveredLegacyWood(camp) == 0, "Post-tick-100 delivery cleanly rolled back");

            // Play forward again to tick 150 -> shipment arrives ONCE, NOT twice!
            for (int t = 0; t < 50; t++) camp.AdvanceCampaignTick();
            int deliveredAfterReplay = CountDeliveredLegacyWood(camp);
            Expect(deliveredAfterReplay == deliveredBeforeRewind,
                $"No duplicate legacy delivery across rewind (before={deliveredBeforeRewind}, after={deliveredAfterReplay})");
            Debug.Log($"M4 PASS: D04c timeline-bound rewind rolled back & cleanly replayed {deliveredAfterReplay} legacy wood without duplication");
        }

        static int CountDeliveredLegacyWood(CampaignSession camp)
        {
            int total = 0;
            foreach (var tx in camp.TradeLedger)
                if (tx.kind == (int)TradeTxKind.LegacyExport && tx.status == (int)TradeTxStatus.Delivered)
                    total += tx.goods[0];
            return total;
        }

        static void TestEpochGatingBothWinsAndKeyTechsAndFilmChronicle()
        {
            var rules = LoadZoneRules();
            var camp = CreateCampaign(rules);
            camp.Catalog.GetZone("stone_zone_1").startPackage = new[] { 20, 20, 12, 12 };
            camp.Catalog.GetZone("stone_zone_2").startPackage = new[] { 20, 20, 12, 12 };

            // 1. Neither zones nor key techs -> MissingBoth
            Expect(camp.CheckEpochTransitionGate() == EpochGateStatus.MissingBoth, "Initially MissingBoth");
            Expect(!camp.TryAdvanceEpoch(out _), "Cannot advance epoch initially");

            // 2. Win Zone 1 AND Zone 2 WITHOUT researching key techs -> MUST be blocked (MissingKeyTechs)!
            camp.StartZoneWithExpedition("stone_zone_1", DifficultyLevel.Relaxed, AiPersonality.Defensive);
            WinActiveZoneQuickly(camp);
            camp.DepartActiveZoneToLegacy();

            camp.StartZoneWithExpedition("stone_zone_2", DifficultyLevel.Relaxed, AiPersonality.Defensive);
            WinActiveZoneQuickly(camp);
            Expect(camp.CheckEpochTransitionGate() == EpochGateStatus.MissingKeyTechs, "Wins alone must NOT unlock Bronze Age");
            Expect(!camp.TryAdvanceEpoch(out _), "Epoch advance blocked without key techs");
            camp.DepartActiveZoneToLegacy();

            // 3. Also test opposite: key techs researched in Zone 1 WITHOUT Zone 2 win -> MissingZones!
            var campTechOnly = CreateCampaign(rules);
            campTechOnly.Catalog.GetZone("stone_zone_1").startPackage = new[] { 20, 20, 12, 12 };
            campTechOnly.StartZoneWithExpedition("stone_zone_1", DifficultyLevel.Relaxed, AiPersonality.Defensive);
            Expect(campTechOnly.ActiveSession.ExecutePlayerCommand(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.StartResearch, TechId = "fire" }) == ZoneResult.Ok, "Research fire");
            for (int t = 0; t < 60; t++) campTechOnly.AdvanceCampaignTick();
            Expect(campTechOnly.ActiveSession.ExecutePlayerCommand(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.StartResearch, TechId = "stone_tools" }) == ZoneResult.Ok, "Research stone_tools");
            for (int t = 0; t < 70; t++) campTechOnly.AdvanceCampaignTick();
            Expect(campTechOnly.CheckEpochTransitionGate() == EpochGateStatus.MissingZones, "Key techs alone must NOT unlock Bronze Age");

            // 4. Now win Zone 1 + Zone 2 AND research both key techs -> Ready -> Transition + Film Skip & Chronicle Replay!
            WinActiveZoneQuickly(campTechOnly);
            campTechOnly.DepartActiveZoneToLegacy();
            campTechOnly.Catalog.GetZone("stone_zone_2").startPackage = new[] { 20, 20, 12, 12 };
            campTechOnly.StartZoneWithExpedition("stone_zone_2", DifficultyLevel.Relaxed, AiPersonality.Defensive);
            WinActiveZoneQuickly(campTechOnly);
            campTechOnly.DepartActiveZoneToLegacy();

            Expect(campTechOnly.CheckEpochTransitionGate() == EpochGateStatus.Ready, "Both required zones and key techs met -> Ready");
            Expect(campTechOnly.TryAdvanceEpoch(out var film) && film != null, "Epoch advanced Stone -> Bronze with transition film");
            Expect(campTechOnly.CurrentEpochId == "epoch_bronze", "Now in Bronze Age");
            Expect(film.status == "ENTWURF_PLATZHALTER" && !string.IsNullOrEmpty(film.historicalFactsDe) && !string.IsNullOrEmpty(film.expandersFictionDe),
                "Transition film placeholder clearly separates historical context and Expanders fiction");

            // Skip film without losing epoch progress, then replay from Chronicle!
            campTechOnly.CompleteOrSkipPendingFilm();
            Expect(string.IsNullOrEmpty(campTechOnly.PendingFilmId) && campTechOnly.CurrentEpochId == "epoch_bronze", "Skipping film preserves epoch progress");
            Expect(campTechOnly.ReplayFilmFromChronicle(film.id, out var replayed) && replayed.id == film.id, "Chronicle replay available");
            Debug.Log("M4 PASS: epoch transition gate (requires wins AND key techs), Bronze Age transition, film skip & chronicle replay");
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
                Expect(proto.Campaign != null && proto.Campaign.IsZoneUnlocked("stone_zone_1") && !proto.Campaign.IsZoneUnlocked("stone_zone_2"),
                    "PlayMode CampaignSession initialized");
                proto.StartZone(DifficultyLevel.Normal, AiPersonality.Tactician, 42UL);
                return;
            }
            if (proto.Sim.Tick < 10) return;

            EditorApplication.update -= PlayModeCheck;
            try
            {
                Expect(proto.Campaign.ActiveSession == proto.Session && proto.Campaign.ActiveZoneId == "stone_zone_1",
                    "PlayMode CampaignSession linked to active TimelineSession");
                Expect(proto.Campaign.LegacyMandatoryAlertsCount == 0, "PlayMode zero legacy alerts");
                Debug.Log($"M4 PASS: PlayMode CampaignSession active on {proto.Campaign.ActiveZoneId} at tick {proto.Sim.Tick}");
                SessionState.SetBool(Key + "ok", true);
            }
            catch (Exception e) { Debug.LogException(e); }
            EditorApplication.ExitPlaymode();
        }
    }
}
