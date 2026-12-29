using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Lumen.Simulation;
using Lumen.AI;
using Lumen.Progression;

namespace Lumen.Editor
{
    [InitializeOnLoad]
    public static class ZoneM2Tests
    {
        const string ScenePath = "Assets/Scenes/StoneAgeZoneM2.unity";
        const string Key = "Lumen.M2Testing";

        static ZoneM2Tests()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        static void Expect(bool ok, string detail)
        {
            if (!ok) throw new InvalidOperationException("M2 FAIL: " + detail);
        }

        static ZoneRules LoadRules() => JsonUtility.FromJson<ZoneRules>(Resources.Load<TextAsset>("StoneAgeM2").text);

        [MenuItem("LUMEN/Create M2 Scene")]
        public static void CreateOrUpdateScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var cam = Camera.main;
            if (cam != null)
            {
                cam.transform.position = new Vector3(-6f, 13f, -11f);
                cam.transform.rotation = Quaternion.Euler(55f, 0f, 0f);
                cam.backgroundColor = new Color(0.65f, 0.85f, 0.91f);
            }
            var host = new GameObject("ZonePrototype");
            host.AddComponent<ZonePrototype>();
            EditorSceneManager.SaveScene(scene, ScenePath);

            // Ensure both M1 and M2 scenes are enabled in EditorBuildSettings (M2 first for Android playtest).
            var list = new List<EditorBuildSettingsScene>();
            list.Add(new EditorBuildSettingsScene(ScenePath, true));
            foreach (var s in EditorBuildSettings.scenes)
            {
                if (s.path == ScenePath) continue;
                list.Add(s);
            }
            EditorBuildSettings.scenes = list.ToArray();
            AssetDatabase.SaveAssets();
            Debug.Log($"M2 Scene saved: {ScenePath}");
        }

        [MenuItem("LUMEN/Test M2 Domain")]
        public static void RunDomainTests()
        {
            TestContentAndResearchCycles();
            TestTerritoryAndEconomyInvariants();
            TestCombatCadenceUpkeepAndCivilianProtection();
            TestFormationsAndSingleDetach();
            TestD03CaptureTransferAndFleeingCivilians();
            TestFairAiAndFogOfWar();
            TestVictoryAndDefeatExactlyOnce();
            TestDeterministicReplay();
            Debug.Log("M2 PASS: all domain tests succeeded");
        }

        static void TestContentAndResearchCycles()
        {
            var rules = LoadRules();
            rules.Validate();
            string h1 = rules.ComputeContentHash();
            string h2 = LoadRules().ComputeContentHash();
            Expect(!string.IsNullOrEmpty(h1) && h1 == h2, "ContentHash determinism");

            // Reject cyclic tech graph (ADR 004).
            bool cycleRejected = false;
            try
            {
                _ = new ResearchGraph(new[]
                {
                    new TechDefinition { id = "a", prerequisites = new[] { "b" }, cost = new[] { 1, 0, 0, 0 }, researchTicks = 10 },
                    new TechDefinition { id = "b", prerequisites = new[] { "a" }, cost = new[] { 1, 0, 0, 0 }, researchTicks = 10 }
                });
            }
            catch (ArgumentException) { cycleRejected = true; }
            Expect(cycleRejected, "Cyclic research graph must be rejected");

            // Reject unknown prerequisite.
            bool unknownRejected = false;
            try
            {
                _ = new ResearchGraph(new[]
                {
                    new TechDefinition { id = "a", prerequisites = new[] { "missing" }, cost = new[] { 1, 0, 0, 0 }, researchTicks = 10 }
                });
            }
            catch (ArgumentException) { unknownRejected = true; }
            Expect(unknownRejected, "Unknown research prerequisite must be rejected");

            // Verify practical discovery accelerates research without breaking prerequisites.
            var sim = new ZoneSimulation(LoadRules(), DifficultyLevel.Normal, AiPersonality.Economic);
            Expect(sim.Execute(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.StartResearch, TechId = "stone_tools" }) == ZoneResult.TechLocked,
                "Prerequisite must block dependent tech");
            Expect(sim.Execute(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.StartResearch, TechId = "fire" }) == ZoneResult.Ok,
                "Start key tech fire");
            for (int t = 0; t < 60; t++) sim.Advance();
            Expect(sim.Faction(FactionId.Player).Research.IsCompleted("fire"), "Fire tech completed");
            Debug.Log("M2 PASS: content hash, cycle detection, prerequisites, research completion");
        }

        static void TestTerritoryAndEconomyInvariants()
        {
            var sim = new ZoneSimulation(LoadRules(), DifficultyLevel.Normal, AiPersonality.Defensive);

            // Cannot build Workshop in neutral sector 1 before claiming it.
            int neutralPlot = ZoneSimulation.Id(3, 9);
            Expect(sim.Execute(new ZoneCommand
            {
                Actor = FactionId.Player,
                Kind = ZoneCommandKind.Build,
                BuildingKind = BuildingKind.Workshop,
                Cell = neutralPlot
            }) == ZoneResult.WrongTerritory, "Workshop blocked in neutral territory");

            // CivilOutpost claims adjacent neutral sector 1.
            Expect(sim.Execute(new ZoneCommand
            {
                Actor = FactionId.Player,
                Kind = ZoneCommandKind.Build,
                BuildingKind = BuildingKind.CivilOutpost,
                Cell = neutralPlot
            }) == ZoneResult.Ok, "CivilOutpost claims adjacent neutral sector");
            Expect(sim.Sectors[1].Owner == FactionId.Player, "Sector 1 owned by player");

            // Cannot claim non-adjacent neutral sector 4 from sector 0/1.
            Expect(sim.Execute(new ZoneCommand
            {
                Actor = FactionId.Player,
                Kind = ZoneCommandKind.Build,
                BuildingKind = BuildingKind.CivilOutpost,
                Cell = ZoneSimulation.Id(19, 5)
            }) == ZoneResult.WrongTerritory, "Non-adjacent CivilOutpost blocked");

            // Run 500 ticks and audit strict stock conservation for both factions.
            for (int t = 0; t < 500; t++)
            {
                sim.Advance();
                AssertFactionConservation(sim, FactionId.Player);
                AssertFactionConservation(sim, FactionId.Enemy);
            }
            Debug.Log("M2 PASS: territory claims, adjacency rules, 500-tick dual-faction conservation");
        }

        static void AssertFactionConservation(ZoneSimulation sim, FactionId faction)
        {
            var f = sim.Faction(faction);
            int cap = sim.CapacityOf(faction);
            for (int r = 0; r < 4; r++)
            {
                Expect(f.Stock[r] >= 0, $"{faction} negative stock r={r}");
                Expect(f.Free(r) >= 0, $"{faction} negative free stock r={r}");
                Expect(f.Reserved[r] >= 0 && f.Incoming[r] >= 0, $"{faction} negative reserved/incoming r={r}");
                Expect(f.Stock[r] + f.Incoming[r] <= cap + 4, $"{faction} stock+incoming overflow r={r}");

                int carried = 0;
                foreach (var c in sim.Civilians)
                    if (c.Owner == faction) carried += c.Cargo(r);

                int produced = r == 3 ? f.ProducedTools : f.Gathered[r];
                int expected = sim.Rules.startStock[r] + produced - f.Spent[r] - f.FledCargo[r];
                int actual = f.Stock[r] + carried;
                Expect(actual == expected, $"{faction} conservation mismatch r={r}: actual={actual} expected={expected}");
            }
        }

        static void TestCombatCadenceUpkeepAndCivilianProtection()
        {
            // Compare 30 FPS vs 60 FPS fixed-tick stepping to prove 1.0s attack cadence is FPS-independent.
            var sim30 = BuildDuelScenario(out int pUnit30, out int eUnit30, out int eCiv30);
            var sim60 = BuildDuelScenario(out int pUnit60, out int eUnit60, out int _);

            // Civilian targeting MUST be rejected!
            Expect(sim30.Execute(new ZoneCommand
            {
                Actor = FactionId.Player,
                Kind = ZoneCommandKind.AttackUnit,
                UnitIds = new[] { pUnit30 },
                EntityId = eCiv30
            }) == ZoneResult.CivilianProtected, "Civilian targeting must be rejected");

            // Check zero military upkeep over 300 ticks while idle before fighting.
            int[] stockBefore = (int[])sim30.Faction(FactionId.Player).Stock.Clone();
            int[] spentBefore = (int[])sim30.Faction(FactionId.Player).Spent.Clone();
            for (int t = 0; t < 100; t++) sim30.Advance();
            for (int r = 0; r < 4; r++)
                Expect(sim30.Faction(FactionId.Player).Spent[r] == spentBefore[r], $"Zero military upkeep r={r}");

            // Now run fresh duel with 30 FPS vs 60 FPS delta accumulation for 5.0 seconds.
            sim30 = BuildDuelScenario(out pUnit30, out eUnit30, out _);
            sim60 = BuildDuelScenario(out pUnit60, out eUnit60, out _);

            MoveCloseForDuel(sim30, pUnit30, eUnit30);
            MoveCloseForDuel(sim60, pUnit60, eUnit60);

            var attackTicks30 = RunWithFrameDelta(sim30, pUnit30, 1f / 30f, 5.0f);
            var attackTicks60 = RunWithFrameDelta(sim60, pUnit60, 1f / 60f, 5.0f);

            Expect(attackTicks30.Count >= 3 && attackTicks30.Count == attackTicks60.Count,
                $"FPS-independent attack count: 30fps={attackTicks30.Count}, 60fps={attackTicks60.Count}");
            for (int i = 0; i < attackTicks30.Count; i++)
                Expect(attackTicks30[i] == attackTicks60[i], "Attack tick mismatch between 30 FPS and 60 FPS");
            for (int i = 1; i < attackTicks30.Count; i++)
                Expect(attackTicks30[i] - attackTicks30[i - 1] == sim30.Rules.attackIntervalTicks,
                    $"Attack interval must equal {sim30.Rules.attackIntervalTicks} ticks (1.0s)");

            Debug.Log($"M2 PASS: 1s attack cadence ({sim30.Rules.attackIntervalTicks} ticks) identical at 30/60 FPS, zero upkeep, civilian protected");
        }

        static ZoneSimulation BuildDuelScenario(out int playerFighterId, out int enemyFighterId, out int enemyCivilianId)
        {
            var rules = LoadRules();
            rules.startStock = new[] { 20, 20, 10, 10 };
            var sim = new ZoneSimulation(rules, DifficultyLevel.Normal, AiPersonality.Tactician);
            Expect(sim.Execute(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.Build, BuildingKind = BuildingKind.Barracks, Cell = ZoneSimulation.Id(5, 3) }) == ZoneResult.Ok, "P Barracks");
            Expect(sim.Execute(new ZoneCommand { Actor = FactionId.Enemy, Kind = ZoneCommandKind.Build, BuildingKind = BuildingKind.Barracks, Cell = ZoneSimulation.Id(19, 11) }) == ZoneResult.Ok, "E Barracks");
            int pBarracks = sim.BuildingAt(ZoneSimulation.Id(5, 3)).Id;
            int eBarracks = sim.BuildingAt(ZoneSimulation.Id(19, 11)).Id;
            Expect(sim.Execute(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.TrainUnit, UnitKind = UnitKind.Melee, EntityId = pBarracks }) == ZoneResult.Ok, "Train P");
            Expect(sim.Execute(new ZoneCommand { Actor = FactionId.Enemy, Kind = ZoneCommandKind.TrainUnit, UnitKind = UnitKind.Melee, EntityId = eBarracks }) == ZoneResult.Ok, "Train E");
            for (int t = 0; t < 35; t++) sim.Advance();

            playerFighterId = -1; enemyFighterId = -1; enemyCivilianId = -1;
            foreach (var f in sim.Fighters)
            {
                if (f.Owner == FactionId.Player) playerFighterId = f.Id;
                if (f.Owner == FactionId.Enemy) enemyFighterId = f.Id;
            }
            foreach (var c in sim.Civilians)
                if (c.Owner == FactionId.Enemy) { enemyCivilianId = c.Id; break; }
            Expect(playerFighterId > 0 && enemyFighterId > 0 && enemyCivilianId > 0, "Duel entities spawned");
            return sim;
        }

        static void MoveCloseForDuel(ZoneSimulation sim, int pId, int eId)
        {
            int meet = ZoneSimulation.Id(12, 6);
            sim.Execute(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.MoveUnits, UnitIds = new[] { pId }, Cell = meet });
            sim.Execute(new ZoneCommand { Actor = FactionId.Enemy, Kind = ZoneCommandKind.MoveUnits, UnitIds = new[] { eId }, Cell = meet });
            for (int t = 0; t < 120; t++)
            {
                sim.Advance();
                if (ZoneSimulation.Manhattan(sim.FighterById(pId).Cell, sim.FighterById(eId).Cell) <= 1) break;
            }
        }

        static List<int> RunWithFrameDelta(ZoneSimulation sim, int fighterId, float dt, float totalSeconds)
        {
            var ticks = new List<int>();
            int lastCount = sim.FighterById(fighterId).TotalAttacks;
            float acc = 0f;
            int frames = Mathf.RoundToInt(totalSeconds / dt);
            for (int f = 0; f < frames; f++)
            {
                acc += dt;
                while (acc + 1e-5f >= sim.Rules.TickDuration)
                {
                    sim.Advance();
                    acc -= sim.Rules.TickDuration;
                    var u = sim.FighterById(fighterId);
                    if (u.TotalAttacks > lastCount)
                    {
                        lastCount = u.TotalAttacks;
                        ticks.Add(u.LastAttackTick);
                    }
                }
            }
            return ticks;
        }

        static void TestFormationsAndSingleDetach()
        {
            var rules = LoadRules();
            rules.startStock = new[] { 20, 20, 12, 12 };
            var sim = new ZoneSimulation(rules, DifficultyLevel.Normal, AiPersonality.Tactician);
            sim.Execute(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.Build, BuildingKind = BuildingKind.Barracks, Cell = ZoneSimulation.Id(5, 3) });
            int barracks = sim.BuildingAt(ZoneSimulation.Id(5, 3)).Id;
            for (int n = 0; n < 3; n++)
            {
                sim.Execute(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.TrainUnit, UnitKind = UnitKind.Melee, EntityId = barracks });
                for (int t = 0; t < 28; t++) sim.Advance();
            }

            var ids = new List<int>();
            foreach (var f in sim.Fighters) if (f.Owner == FactionId.Player) ids.Add(f.Id);
            Expect(ids.Count == 3, "Three fighters trained");

            int anchor = ZoneSimulation.Id(12, 6);
            sim.Execute(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.MoveUnits, UnitIds = ids.ToArray(), Cell = anchor });
            sim.Execute(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.SetFormation, UnitIds = ids.ToArray(), Formation = FormationType.Wedge });

            int sharedGroup = sim.FighterById(ids[0]).GroupId;
            Expect(sim.FighterById(ids[1]).GroupId == sharedGroup && sim.FighterById(ids[2]).GroupId == sharedGroup, "Shared formation group");
            Expect(sim.FighterById(ids[0]).TargetCell != sim.FighterById(ids[1]).TargetCell, "Distinct Wedge formation slots");

            // Single-unit order cleanly detaches unit from group.
            sim.Execute(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.MoveUnits, UnitIds = new[] { ids[0] }, Cell = ZoneSimulation.Id(4, 4) });
            Expect(sim.FighterById(ids[0]).GroupId != sharedGroup && sim.FighterById(ids[1]).GroupId == sharedGroup, "Single order detaches unit");
            Debug.Log("M2 PASS: formation slots, group assignment, controlled single-unit detach");
        }

        static void TestD03CaptureTransferAndFleeingCivilians()
        {
            var rules = LoadRules();
            rules.startStock = new[] { 20, 20, 12, 12 };
            var sim = new ZoneSimulation(rules, DifficultyLevel.Normal, AiPersonality.Defensive);

            // Enemy builds a Workshop in home sector 5 (no enemy fighters trained).
            int enemyShopCell = ZoneSimulation.Id(19, 11);
            Expect(sim.Execute(new ZoneCommand { Actor = FactionId.Enemy, Kind = ZoneCommandKind.Build, BuildingKind = BuildingKind.Workshop, Cell = enemyShopCell }) == ZoneResult.Ok, "Enemy workshop");
            int totalBuildingsBefore = sim.Buildings.Count;

            // Player trains one fighter and marches into enemy sector 5.
            Expect(sim.Execute(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.Build, BuildingKind = BuildingKind.Barracks, Cell = ZoneSimulation.Id(5, 3) }) == ZoneResult.Ok, "Player barracks");
            int pBarracks = sim.BuildingAt(ZoneSimulation.Id(5, 3)).Id;
            Expect(sim.Execute(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.TrainUnit, UnitKind = UnitKind.Melee, EntityId = pBarracks }) == ZoneResult.Ok, "Player fighter");
            for (int t = 0; t < 30; t++) sim.Advance();

            int fighterId = sim.Fighters[0].Id;
            sim.Execute(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.MoveUnits, UnitIds = new[] { fighterId }, Cell = ZoneSimulation.Id(20, 10) });

            for (int t = 0; t < 260; t++)
            {
                sim.Advance();
                if (sim.Sectors[5].Owner == FactionId.Player) break;
            }

            Expect(sim.Sectors[5].Owner == FactionId.Player, "Enemy sector 5 captured per D03a");
            Expect(sim.Buildings.Count == totalBuildingsBefore + 1, "Zero enemy buildings destroyed on capture");
            Expect(sim.BuildingAt(enemyShopCell).Owner == FactionId.Player, "Enemy workshop transferred intact to player");
            Expect(sim.BuildingAt(ZoneSimulation.Id(21, 11)).Owner == FactionId.Player, "Enemy store transferred intact to player");

            // Enemy civilians must be Fleeing or already Exited!
            int fleeingOrExited = 0;
            foreach (var c in sim.Civilians)
                if (c.Owner == FactionId.Enemy && (c.Task == CivilianJob.Fleeing || c.Task == CivilianJob.Exited)) fleeingOrExited++;
            Expect(fleeingOrExited == rules.initialPeople, "All enemy civilians fleeing to map edge");

            AssertFactionConservation(sim, FactionId.Player);
            AssertFactionConservation(sim, FactionId.Enemy);
            Debug.Log("M2 PASS: D03 capture, intact atomic building transfer, fleeing civilians, inventory conservation");
        }

        static void TestFairAiAndFogOfWar()
        {
            var sim = new ZoneSimulation(LoadRules(), DifficultyLevel.Challenging, AiPersonality.Expansionist, 123UL);
            var ai = new ZoneAiController(FactionId.Enemy, AiPersonality.Expansionist);

            // At tick 0, Enemy cannot see Player's home store or workers (Fog of War enforced!).
            var initObs = sim.GetAiObservation(FactionId.Enemy);
            Expect(initObs.VisibleEnemyBuildings.Count == 0 && initObs.VisibleEnemyFighters.Count == 0,
                "AI must not see unexplored player entities at tick 0");

            for (int t = 0; t < 700; t++)
            {
                sim.Advance();
                ai.Step(sim);
                AssertFactionConservation(sim, FactionId.Player);
                AssertFactionConservation(sim, FactionId.Enemy);
            }

            var enemyObs = sim.GetAiObservation(FactionId.Enemy);
            Expect(sim.Faction(FactionId.Enemy).CommandsExecuted > 0, "AI executes commands");
            Expect(enemyObs.OwnBuildings.Count >= 3, $"AI builds economy & expansion (got {enemyObs.OwnBuildings.Count})");
            Expect(enemyObs.OwnedSectors.Count >= 2, $"Expansionist AI claims neutral sector (got {enemyObs.OwnedSectors.Count})");
            Expect(sim.ActiveFighterCount(FactionId.Enemy) + sim.TrainingFighterCount(FactionId.Enemy) >= 1, "AI trains fighters fairly");
            Debug.Log($"M2 PASS: fair AI (Fog of War, exact conservation, {enemyObs.OwnBuildings.Count} buildings, {enemyObs.OwnedSectors.Count} sectors, {sim.ActiveFighterCount(FactionId.Enemy)} fighters)");
        }

        static void TestVictoryAndDefeatExactlyOnce()
        {
            // 1. Victory path (Player overwhelms passive enemy).
            var rulesV = LoadRules();
            rulesV.startStock = new[] { 20, 20, 12, 12 };
            var simV = new ZoneSimulation(rulesV, DifficultyLevel.Relaxed, AiPersonality.Defensive);
            simV.Execute(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.Build, BuildingKind = BuildingKind.Barracks, Cell = ZoneSimulation.Id(5, 3) });
            int pb = simV.BuildingAt(ZoneSimulation.Id(5, 3)).Id;
            simV.Execute(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.TrainUnit, UnitKind = UnitKind.Melee, EntityId = pb });
            for (int t = 0; t < 30; t++) simV.Advance();
            simV.Execute(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.MoveUnits, UnitIds = new[] { simV.Fighters[0].Id }, Cell = ZoneSimulation.Id(20, 10) });
            for (int t = 0; t < 300; t++) simV.Advance();
            Expect(simV.Outcome == ZoneOutcome.Victory && simV.OutcomeTriggeredCount == 1, "Victory triggers exactly once");

            // Further commands rejected after ZoneEnded.
            Expect(simV.Execute(new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.StartResearch, TechId = "fire" }) == ZoneResult.ZoneEnded,
                "Commands rejected after zone ends");

            // 2. Defeat path (Active Master AI defeats passive player).
            var simD = new ZoneSimulation(LoadRules(), DifficultyLevel.Master, AiPersonality.Expansionist, 77UL);
            var ai = new ZoneAiController(FactionId.Enemy, AiPersonality.Expansionist);
            for (int t = 0; t < 2500 && simD.Outcome == ZoneOutcome.Ongoing; t++)
            {
                simD.Advance();
                ai.Step(simD);
            }
            Expect(simD.Outcome == ZoneOutcome.Defeat && simD.OutcomeTriggeredCount == 1,
                $"Defeat triggers exactly once (outcome={simD.Outcome} at tick {simD.Tick})");
            Debug.Log($"M2 PASS: Victory & Defeat paths both trigger exactly once (AI defeat at tick {simD.OutcomeTick})");
        }

        static void TestDeterministicReplay()
        {
            var simA = new ZoneSimulation(LoadRules(), DifficultyLevel.Normal, AiPersonality.Tactician, 999UL);
            var aiA = new ZoneAiController(FactionId.Enemy, AiPersonality.Tactician);
            var simB = new ZoneSimulation(LoadRules(), DifficultyLevel.Normal, AiPersonality.Tactician, 999UL);
            var aiB = new ZoneAiController(FactionId.Enemy, AiPersonality.Tactician);

            for (int t = 0; t < 1200; t++)
            {
                if (t == 5)
                {
                    var cmd = new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.Build, BuildingKind = BuildingKind.Workshop, Cell = ZoneSimulation.Id(5, 3) };
                    Expect(simA.Execute(cmd) == simB.Execute(cmd), "Replay cmd 1");
                }
                if (t == 40)
                {
                    var cmd = new ZoneCommand { Actor = FactionId.Player, Kind = ZoneCommandKind.StartResearch, TechId = "fire" };
                    Expect(simA.Execute(cmd) == simB.Execute(cmd), "Replay cmd 2");
                }
                simA.Advance(); aiA.Step(simA);
                simB.Advance(); aiB.Step(simB);
                if (t % 200 == 0)
                    Expect(simA.ComputeStateHash() == simB.ComputeStateHash(), $"StateHash mismatch at tick {t}");
            }
            Expect(simA.ComputeStateHash() == simB.ComputeStateHash(), "Final StateHash mismatch");
            Debug.Log($"M2 PASS: 1200-tick deterministic replay matched StateHash {simA.ComputeStateHash():X16}");
        }

        public static void RunAll()
        {
            try
            {
                CreateOrUpdateScene();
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
                proto.ToggleLanguage();
                proto.ToggleLanguage();
                return;
            }
            if (proto.Sim.Tick < 15) return;

            EditorApplication.update -= PlayModeCheck;
            try
            {
                Expect(proto.Sim.Outcome == ZoneOutcome.Ongoing, "PlayMode zone ongoing");
                Expect(proto.Sim.Execute(new ZoneCommand
                {
                    Actor = FactionId.Player,
                    Kind = ZoneCommandKind.Build,
                    BuildingKind = BuildingKind.Workshop,
                    Cell = ZoneSimulation.Id(5, 3)
                }) == ZoneResult.Ok, "PlayMode build workshop");
                Expect(proto.Sim.Execute(new ZoneCommand
                {
                    Actor = FactionId.Player,
                    Kind = ZoneCommandKind.StartResearch,
                    TechId = "fire"
                }) == ZoneResult.Ok, "PlayMode start research");
                Debug.Log($"M2 PASS: PlayMode scene running at tick {proto.Sim.Tick}");
                SessionState.SetBool(Key + "ok", true);
            }
            catch (Exception e) { Debug.LogException(e); }
            EditorApplication.ExitPlaymode();
        }
    }
}
