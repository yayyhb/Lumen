using System;
using System.Collections.Generic;
using Lumen.Simulation;

namespace Lumen.AI
{
    [Serializable]
    public sealed class ZoneAiDto
    {
        public int faction;
        public int personality;
        public int lastPlanTick;
        public int scoutTargetCell;
        public bool assaultActive;
    }

    // Fair AI planner: reads only Fog-of-War filtered AiObservation and issues regular validated ZoneCommands.
    public sealed class ZoneAiController
    {
        readonly FactionId faction;
        readonly AiPersonality personality;
        int lastPlanTick = -999;
        int scoutTargetCell = -1;
        bool assaultActive;

        public ZoneAiController(FactionId faction, AiPersonality personality)
        {
            this.faction = faction;
            this.personality = personality;
        }

        public ZoneAiDto ExportState() => new ZoneAiDto
        {
            faction = (int)faction,
            personality = (int)personality,
            lastPlanTick = lastPlanTick,
            scoutTargetCell = scoutTargetCell,
            assaultActive = assaultActive
        };

        public static ZoneAiController RestoreFromState(ZoneAiDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            return new ZoneAiController((FactionId)dto.faction, (AiPersonality)dto.personality)
            {
                lastPlanTick = dto.lastPlanTick,
                scoutTargetCell = dto.scoutTargetCell,
                assaultActive = dto.assaultActive
            };
        }

        public void Step(ZoneSimulation sim)
        {
            if (sim.Outcome != ZoneOutcome.Ongoing || sim.IndividualCapture && sim.Eliminated(faction)) return;
            var diff = sim.Rules.DifficultyFor(sim.Difficulty);
            if (sim.Tick - lastPlanTick < diff.planIntervalTicks) return;
            lastPlanTick = sim.Tick;

            var obs = sim.GetAiObservation(faction);
            if (obs.OwnBuildings.Count == 0 && obs.ActiveFighters == 0) return;

            PlanEconomyAndProduction(sim, obs, diff);
            IssueTacticalOrders(sim, obs, diff);
        }

        void PlanEconomyAndProduction(ZoneSimulation sim, AiObservation obs, AiDifficultyConfig diff)
        {
            int workshops = CountBuildings(obs, BuildingKind.Workshop);
            int homes = CountBuildings(obs, BuildingKind.Home);
            if(sim.Trails!=null) homes=Math.Max(0,homes-2);
            int barracks = CountBuildings(obs, BuildingKind.Barracks);
            int plannedSectors=obs.OwnedSectors.Count;
            foreach(var b in obs.OwnBuildings)
                if(b.IsOutpost && (sim.Borders || sim.Sectors[b.SectorId].PendingOutpost==b)) plannedSectors++;
            int desiredWorkshops = personality == AiPersonality.Economic ? 2 : 1;
            int desiredWorkers = personality == AiPersonality.Economic
                ? (sim.Trails==null?Math.Min(sim.Rules.populationLimit, diff.targetWorkers + 2):diff.targetWorkers+2)
                : diff.targetWorkers;
            int desiredArmy = personality == AiPersonality.Defensive
                ? diff.targetArmy + 1
                : diff.targetArmy;

            // 1. Core workshop first (save until affordable).
            if (workshops < 1)
            {
                TryBuildInOwnedSector(sim, obs, BuildingKind.Workshop);
                return;
            }

            // 2. Expansionist claims an adjacent neutral sector early (save until affordable).
            if (personality == AiPersonality.Expansionist && plannedSectors < 2 && obs.AdjacentNeutralSectors.Count > 0)
            {
                TryExpand(sim,obs,BuildingKind.CivilOutpost);
                return;
            }

            // 3. First home for worker throughput (save until affordable).
            if (homes < 1 && obs.ActiveCivilians < desiredWorkers)
            {
                TryBuildInOwnedSector(sim, obs, BuildingKind.Home);
                return;
            }

            // 4. Barracks for military capability (save until affordable).
            if (barracks < 1)
            {
                TryBuildInOwnedSector(sim, obs, BuildingKind.Barracks);
                return;
            }

            // 5. Train baseline military force (save tools for fighters before extra housing/tech).
            int minDefense = Math.Min(2, desiredArmy);
            if (obs.ActiveFighters + obs.TrainingFighters < minDefense)
            {
                TryTrainFighter(sim, obs);
                return;
            }

            // 6. Optional second workshop for Economic personality.
            if (workshops < desiredWorkshops && TryBuildInOwnedSector(sim, obs, BuildingKind.Workshop))
                return;

            // 7. Research progression (respecting personality priority).
            if (string.IsNullOrEmpty(obs.ActiveTechId) && TryStartResearch(sim))
                return;

            // 8. Train fighters up to full desired army (same resources & limits; zero upkeep).
            if (obs.ActiveFighters + obs.TrainingFighters < desiredArmy)
            {
                TryTrainFighter(sim, obs);
                return;
            }

            // 9. Additional housing up to difficulty worker target.
            // Count planned beds as well, so one pending job does not trigger repeated orders.
            bool needsHousing=sim.Trails!=null?CountBuildings(obs,BuildingKind.Home)*sim.Rules.perHome<desiredWorkers:
                obs.ActiveCivilians<desiredWorkers && homes<3;
            if (needsHousing && TryBuildInOwnedSector(sim, obs, BuildingKind.Home))
                return;

            // 10. Further expansion into adjacent neutral sectors.
            bool wantsExpand = personality == AiPersonality.Expansionist
                ? plannedSectors < 3
                : plannedSectors < 2;
            if (wantsExpand && obs.AdjacentNeutralSectors.Count > 0)
            {
                var outpostKind = personality == AiPersonality.Defensive
                    ? BuildingKind.MilitaryOutpost
                    : BuildingKind.CivilOutpost;
                TryExpand(sim,obs,outpostKind);
            }
        }

        void TryExpand(ZoneSimulation sim,AiObservation obs,BuildingKind kind)
        {
            if(sim.Borders)
            {
                // Pick the visible connected edge facing the river. Validate with the same rules as the leader.
                int target=-1,score=int.MaxValue,step=faction==FactionId.Player?ZoneSimulation.Width:-ZoneSimulation.Width;
                foreach(int home in obs.OwnedSectors)
                {
                    int x=ZoneSimulation.CellX(sim.Sectors[home].CenterCell);
                    for(int i=0;i<sim.MapCells;i++)
                    {
                        if(sim.VisibilityAt(faction,i)!=VisibilityState.Visible || sim.OwnerAt(i)!=FactionId.None ||
                            sim.OwnerAt(i-step)!=faction) continue;
                        int cost=Math.Abs(ZoneSimulation.CellZ(i)-sim.Valley.Middle)+Math.Abs(ZoneSimulation.CellX(i)-x);
                        if(cost>=score) continue;
                        if(sim.ValidateBuild(faction,BuildingKind.MilitaryOutpost,i)!=ZoneResult.Ok) continue;
                        score=cost;
                        target=i;
                    }
                }
                if(target>=0) sim.Execute(new ZoneCommand{Actor=faction,Kind=ZoneCommandKind.Build,
                    BuildingKind=BuildingKind.MilitaryOutpost,Cell=target});
                else if(sim.PioneerTarget(faction)<0)
                    for(int i=0;i<sim.MapCells;i++)
                        if(sim.VisibilityAt(faction,i)==VisibilityState.Visible && sim.OwnerAt(i-step)==faction &&
                            sim.SendPioneer(faction,i,step,3)==ZoneResult.Ok) break;
                return;
            }
            foreach(int sector in obs.AdjacentNeutralSectors)
                if(TryBuildInSector(sim,kind,sector)) return;
        }

        int CountBuildings(AiObservation obs, BuildingKind kind)
        {
            int n = 0;
            for (int i = 0; i < obs.OwnBuildings.Count; i++)
                if (obs.OwnBuildings[i].Kind == kind) n++;
            return n;
        }

        bool TryBuildInOwnedSector(ZoneSimulation sim, AiObservation obs, BuildingKind kind)
        {
            for (int i = 0; i < obs.OwnedSectors.Count; i++)
                if (TryBuildInSector(sim, kind, obs.OwnedSectors[i])) return true;
            return false;
        }

        bool TryBuildInSector(ZoneSimulation sim, BuildingKind kind, int sectorId)
        {
            var sec = sim.Sectors[sectorId];
            // On long valley banks search outward from the settlement, not from the map edge.
            int center=ZoneSimulation.CellZ(sec.CenterCell);
            for (int n=0;n<=(sec.MaxZ-sec.MinZ)*(sim.Valley.Key==0?1:2);n++)
            {
                int z=sim.Valley.Key==0?sec.MinZ+n:center+(n%2==0?n/2:-(n+1)/2);
                if(z<sec.MinZ || z>sec.MaxZ) continue;
                for (int x = sec.MinX; x <= sec.MaxX; x++)
                {
                    int cell = ZoneSimulation.Id(x, z);
                    if (sim.ValidateBuild(faction, kind, cell) == ZoneResult.Ok)
                    {
                        return sim.Execute(new ZoneCommand
                        {
                            Actor = faction,
                            Kind = ZoneCommandKind.Build,
                            BuildingKind = kind,
                            Cell = cell
                        }) == ZoneResult.Ok;
                    }
                }
            }
            return false;
        }

        bool TryStartResearch(ZoneSimulation sim)
        {
            string[] order;
            switch (personality)
            {
                case AiPersonality.Economic:
                    order = new[] { "fire", "storage_craft", "stone_tools", "spear_tactics" };
                    break;
                case AiPersonality.Tactician:
                case AiPersonality.Defensive:
                    order = new[] { "fire", "stone_tools", "spear_tactics", "storage_craft" };
                    break;
                default:
                    order = new[] { "fire", "stone_tools", "storage_craft", "spear_tactics" };
                    break;
            }
            if(sim.Rules.Metalwork!=null)
                order=Array.ConvertAll(sim.Rules.techs,t=>t.id);
            for (int i = 0; i < order.Length; i++)
            {
                if (sim.Execute(new ZoneCommand
                {
                    Actor = faction,
                    Kind = ZoneCommandKind.StartResearch,
                    TechId = order[i]
                }) == ZoneResult.Ok)
                    return true;
            }
            return false;
        }

        bool TryTrainFighter(ZoneSimulation sim, AiObservation obs)
        {
            for (int i = 0; i < obs.OwnBuildings.Count; i++)
            {
                var b = obs.OwnBuildings[i];
                if (b.Kind != BuildingKind.Barracks || b.UnderConstruction || b.IsTraining) continue;

                bool preferRanged = (personality == AiPersonality.Tactician || personality == AiPersonality.Defensive)
                    && (obs.ActiveFighters % 2 == 1);
                var kind = preferRanged ? UnitKind.Ranged : UnitKind.Melee;

                if (sim.Execute(new ZoneCommand
                {
                    Actor = faction,
                    Kind = ZoneCommandKind.TrainUnit,
                    UnitKind = kind,
                    EntityId = b.Id
                }) == ZoneResult.Ok)
                    return true;

                // Fallback to Melee if Ranged is still tech-locked or too costly.
                if (kind == UnitKind.Ranged && sim.Execute(new ZoneCommand
                {
                    Actor = faction,
                    Kind = ZoneCommandKind.TrainUnit,
                    UnitKind = UnitKind.Melee,
                    EntityId = b.Id
                }) == ZoneResult.Ok)
                    return true;
            }
            return false;
        }

        FormationType PreferredFormation()
        {
            switch (personality)
            {
                case AiPersonality.Expansionist: return FormationType.Wedge;
                case AiPersonality.Defensive: return FormationType.Defensive;
                case AiPersonality.Tactician: return FormationType.Block;
                default: return FormationType.Line;
            }
        }

        void IssueTacticalOrders(ZoneSimulation sim, AiObservation obs, AiDifficultyConfig diff)
        {
            if (obs.OwnFighters.Count == 0)
            {
                assaultActive = false;
                return;
            }

            var unitIds = new int[obs.OwnFighters.Count];
            for (int i = 0; i < obs.OwnFighters.Count; i++) unitIds[i] = obs.OwnFighters[i].Id;

            // Defend immediately if an enemy fighter is visible inside any owned sector.
            for (int i = 0; i < obs.VisibleEnemyFighters.Count; i++)
            {
                var intruder = obs.VisibleEnemyFighters[i];
                if (sim.IndividualCapture?sim.OwnerAt(intruder.Cell)==faction:obs.OwnedSectors.Contains(sim.SectorAt(intruder.Cell)))
                {
                    sim.Execute(new ZoneCommand
                    {
                        Actor = faction,
                        Kind = ZoneCommandKind.SetFormation,
                        UnitIds = unitIds,
                        Formation = PreferredFormation()
                    });
                    sim.Execute(new ZoneCommand
                    {
                        Actor = faction,
                        Kind = ZoneCommandKind.AttackUnit,
                        UnitIds = unitIds,
                        EntityId = intruder.Id
                    });
                    return;
                }
            }

            // Hysteresis for organized attack phases (no constant trickle waves).
            int threshold = personality == AiPersonality.Defensive ? diff.attackThreshold + 1 : diff.attackThreshold;
            if (!assaultActive && obs.OwnFighters.Count >= threshold) assaultActive = true;
            if (assaultActive && obs.OwnFighters.Count <= Math.Max(1, threshold / 2)) assaultActive = false;

            // Surviving units without territory must use visible targets or scout instead of rallying.
            if (!assaultActive && obs.OwnedSectors.Count>0 && !(sim.IndividualCapture && sim.PrimaryStoreOf(faction)==null))
            {
                // Hold defensive formation near home border until ready.
                var home = sim.PrimaryStoreOf(faction);
                int rally = home != null ? ZoneSimulation.DoorOf(home.Cell) : sim.Sectors[obs.OwnedSectors[0]].CenterCell;
                sim.Execute(new ZoneCommand
                {
                    Actor = faction,
                    Kind = ZoneCommandKind.SetFormation,
                    UnitIds = unitIds,
                    Formation = FormationType.Defensive
                });
                sim.Execute(new ZoneCommand
                {
                    Actor = faction,
                    Kind = ZoneCommandKind.DefendPosition,
                    UnitIds = unitIds,
                    Cell = rally
                });
                return;
            }

            // Assault phase: engage visible enemy fighters, then visible enemy buildings, otherwise scout unexplored sectors!
            sim.Execute(new ZoneCommand
            {
                Actor = faction,
                Kind = ZoneCommandKind.SetFormation,
                UnitIds = unitIds,
                Formation = PreferredFormation()
            });

            if (obs.VisibleEnemyFighters.Count > 0)
            {
                sim.Execute(new ZoneCommand
                {
                    Actor = faction,
                    Kind = ZoneCommandKind.AttackUnit,
                    UnitIds = unitIds,
                    EntityId = obs.VisibleEnemyFighters[0].Id
                });
                return;
            }

            if (obs.VisibleEnemyBuildings.Count > 0)
            {
                sim.Execute(new ZoneCommand
                {
                    Actor = faction,
                    Kind = ZoneCommandKind.MoveUnits,
                    UnitIds = unitIds,
                    Cell = ZoneSimulation.DoorOf(obs.VisibleEnemyBuildings[0].Cell)
                });
                return;
            }

            if (obs.KnownEnemySectorCenters.Count > 0)
            {
                sim.Execute(new ZoneCommand
                {
                    Actor = faction,
                    Kind = ZoneCommandKind.MoveUnits,
                    UnitIds = unitIds,
                    Cell = obs.KnownEnemySectorCenters[0]
                });
                return;
            }

            if (obs.UnexploredSectorCenters.Count > 0)
            {
                if (scoutTargetCell < 0 || sim.VisibilityAt(faction, scoutTargetCell) != VisibilityState.Unexplored)
                    scoutTargetCell = obs.UnexploredSectorCenters[0];
                sim.Execute(new ZoneCommand
                {
                    Actor = faction,
                    Kind = ZoneCommandKind.MoveUnits,
                    UnitIds = unitIds,
                    Cell = scoutTargetCell
                });
                return;
            }
        }
    }
}
