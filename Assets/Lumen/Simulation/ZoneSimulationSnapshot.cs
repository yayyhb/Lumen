using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Lumen.Progression;

namespace Lumen.Simulation
{
    [Serializable]
    public sealed class DepositDto
    {
        public int cell;
        public int sectorId;
        public int resourceIndex;
        public int remaining,lastHarvest;
        public int reservedByWorkerId;
    }

    [Serializable]
    public sealed class BuildingDto
    {
        public int captureWork;
        public bool captured;
        public int id;
        public int kind;
        public int owner;
        public int cell;
        public int sectorId;
        public int workerId;
        public int trainingKind;
        public int trainingTicksLeft;
        public int nextResidentTick;
        // Keep PC-10 wire names and ordinal values for saved sites and jobs.
        public int hutState,hutWork,heldFood;
        public int placesLeft;
    }

    [Serializable]
    public sealed class CivilianDto
    {
        public int travelLeft;
        public int homeId;
        public int partnerId,pairedAt,parentA,parentB,bornAt,reservedHomeId;
        public bool dependent;
        public int id;
        public int owner;
        public int cell;
        public int from;
        public int target;
        public int task;
        public int item;
        public int targetBuildingId;
        public int targetDepositCell,foodCargo;
        public int preferredResource;
        public int timer;
        public int[] bag = new int[4];
    }

    [Serializable]
    public sealed class FighterDto
    {
        public int id;
        public int owner;
        public int kind;
        public int cell;
        public int from;
        public int targetCell;
        public int anchorCell;
        public int order;
        public int formation;
        public int groupId;
        public int targetUnitId;
        public int hp;
        public int maxHp;
        public int attackCooldown;
        public int phase;
        public int state;
        public int totalAttacks;
        public int lastAttackTick;
        public int moveTimer;
    }

    [Serializable]
    public sealed class FactionStateDto
    {
        public int id;
        public int fish,meat;
        public int[] stock = new int[4];
        public int[] reserved = new int[4];
        public int[] incoming = new int[4];
        public int[] spent = new int[4];
        public int[] gathered = new int[4];
        public int[] fledCargo = new int[4];
        public int[] externalReceived = new int[4];
        public int producedTools;
        public int buildingsCaptured;
        public int commandsExecuted;
        public int gatherCursor;
        public FactionResearchDto research = new FactionResearchDto();
    }

    [Serializable]
    public sealed class ZoneSimulationDto
    {
        public string trailGrid;
        public int householdVersion;
        public int constructionVersion,foodVersion;
        public int difficulty;
        public int enemyPersonality;
        public int borderVersion;
        public bool enemyBroken,highland;
        public string land;
        public PioneerOrder[] pioneers;
        public int valleyVersion,valleyKey,valleyAttempt;
        public string seedHex = "000000000000002A";
        public string rngStateHex = "000000000000002A";
        public int tick;
        public int outcome;
        public int outcomeTick;
        public int outcomeTriggeredCount;
        public bool enemySightingAlerted;
        public int nextEntityId;
        public int nextGroupId;
        public int[] sectorOwners = Array.Empty<int>();
        public string[] visibilityMaps = Array.Empty<string>();
        public DepositDto[] deposits = Array.Empty<DepositDto>();
        public FactionStateDto[] factions = Array.Empty<FactionStateDto>();
        public BuildingDto[] buildings = Array.Empty<BuildingDto>();
        public CivilianDto[] civilians = Array.Empty<CivilianDto>();
        public FighterDto[] fighters = Array.Empty<FighterDto>();
    }

    public sealed partial class ZoneSimulation
    {
        public ZoneSimulationDto ExportSnapshot()
        {
            var secOwners = new int[sectors.Length];
            for (int i = 0; i < sectors.Length; i++) secOwners[i] = (int)sectors[i].Owner;

            var visMaps = new string[factions.Length];
            for (int fi = 0; fi < factions.Length; fi++)
            {
                var sb = new StringBuilder(MapCells);
                for (int c = 0; c < MapCells; c++) sb.Append((char)('0' + (int)visibility[fi][c]));
                visMaps[fi] = sb.ToString();
            }

            var depList = new List<ResourceDeposit>(deposits.Values);
            depList.Sort((a, b) => a.Cell.CompareTo(b.Cell));
            var depDtos = new DepositDto[depList.Count];
            for (int i = 0; i < depList.Count; i++)
            {
                var d = depList[i];
                depDtos[i] = new DepositDto
                {
                    cell = d.Cell,
                    sectorId = d.SectorId,
                    resourceIndex = d.ResourceIndex,
                    remaining = d.Remaining,lastHarvest=d.LastHarvest,
                    reservedByWorkerId = d.ReservedByWorkerId
                };
            }

            var facDtos = new FactionStateDto[factions.Length];
            for (int fi = 0; fi < factions.Length; fi++)
            {
                var f = factions[fi];
                facDtos[fi] = new FactionStateDto
                {
                    id = (int)f.Id,
                    stock = (int[])f.Stock.Clone(),fish=f.Fish,meat=f.Meat,
                    reserved = (int[])f.Reserved.Clone(),
                    incoming = (int[])f.Incoming.Clone(),
                    spent = (int[])f.Spent.Clone(),
                    gathered = (int[])f.Gathered.Clone(),
                    fledCargo = (int[])f.FledCargo.Clone(),
                    externalReceived = (int[])f.ExternalReceived.Clone(),
                    producedTools = f.ProducedTools,
                    buildingsCaptured = f.BuildingsCaptured,
                    commandsExecuted = f.CommandsExecuted,
                    gatherCursor = f.GatherCursor,
                    research = f.Research.ExportState()
                };
            }

            var bDtos = new BuildingDto[buildings.Count];
            for (int i = 0; i < buildings.Count; i++)
            {
                var b = buildings[i];
                bDtos[i] = new BuildingDto
                {
                    id = b.Id,
                    kind = (int)b.Kind,
                    owner = (int)b.Owner,
                    cell = b.Cell,
                    sectorId = b.SectorId,
                    workerId = b.WorkerId,
                    trainingKind = (int)b.TrainingKind,
                    nextResidentTick = b.NextResidentTick,
                    captureWork=b.CaptureWork,captured=b.Captured,
                    hutState=(int)b.ConstructionState, hutWork=b.BuildWork,heldFood=(int)b.HeldFood,
                    placesLeft = b.PlacesLeft,
                    trainingTicksLeft = b.TrainingTicksLeft
                };
            }

            var cDtos = new CivilianDto[civilians.Count];
            for (int i = 0; i < civilians.Count; i++)
            {
                var c = civilians[i];
                cDtos[i] = new CivilianDto
                {
                    id = c.Id,
                    owner = (int)c.Owner,
                    cell = c.Cell,
                    from = c.From,
                    travelLeft = c.TravelLeft,
                    homeId = c.HomeId,
                    partnerId=c.PartnerId, pairedAt=c.PairedAt, parentA=c.ParentA, parentB=c.ParentB,
                    bornAt=c.BornAt, dependent=c.Dependent,
                    reservedHomeId=c.ReservedHomeId,
                    target = c.Target,
                    task = (int)c.Task,
                    item = c.Item,
                    targetBuildingId = c.TargetBuildingId,
                    targetDepositCell = c.TargetDepositCell,foodCargo=(int)c.FoodCargo,
                    preferredResource = c.PreferredResource,
                    timer = c.Timer,
                    bag = (int[])c.Bag.Clone()
                };
            }

            var fDtos = new FighterDto[fighters.Count];
            for (int i = 0; i < fighters.Count; i++)
            {
                var u = fighters[i];
                fDtos[i] = new FighterDto
                {
                    id = u.Id,
                    owner = (int)u.Owner,
                    kind = (int)u.Kind,
                    cell = u.Cell,
                    from = u.From,
                    targetCell = u.TargetCell,
                    anchorCell = u.AnchorCell,
                    order = (int)u.Order,
                    formation = (int)u.Formation,
                    groupId = u.GroupId,
                    targetUnitId = u.TargetUnitId,
                    hp = u.Hp,
                    maxHp = u.MaxHp,
                    attackCooldown = u.AttackCooldown,
                    phase = (int)u.Phase,
                    state = (int)u.State,
                    totalAttacks = u.TotalAttacks,
                    lastAttackTick = u.LastAttackTick,
                    moveTimer = u.MoveTimer
                };
            }

            return new ZoneSimulationDto
            {
                trailGrid=Trails?.Save(),
                householdVersion=Trails==null?0:1,
                constructionVersion=Trails==null?0:3,
                foodVersion=Trails==null?0:1,
                difficulty = (int)Difficulty,
                enemyPersonality = (int)EnemyPersonality,
                highland=Valley.Highland,enemyBroken=EnemyBroken,borderVersion=IndividualCapture?2:Borders?1:0,land=Borders?Convert.ToBase64String(land):null,
                pioneers=Borders?Array.ConvertAll(orders,o=>o.Copy()):null,
                valleyVersion=Valley.Key==0?0:ValleyLayout.Version,valleyKey=Valley.Key,valleyAttempt=Valley.Attempt,
                seedHex = Seed.ToString("X16"),
                rngStateHex = rng.State.ToString("X16"),
                tick = Tick,
                outcome = (int)Outcome,
                outcomeTick = OutcomeTick,
                outcomeTriggeredCount = OutcomeTriggeredCount,
                enemySightingAlerted = EnemySightingAlerted,
                nextEntityId = nextEntityId,
                nextGroupId = nextGroupId,
                sectorOwners = secOwners,
                visibilityMaps = visMaps,
                deposits = depDtos,
                factions = facDtos,
                buildings = bDtos,
                civilians = cDtos,
                fighters = fDtos
            };
        }

        public static ZoneSimulation RestoreFromSnapshot(ZoneRules rules, ZoneSimulationDto dto, int players=1, int enemies=1,
            int leaderCell=-1,bool legacyView=false)
        {
            if (rules == null) throw new ArgumentNullException(nameof(rules));
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if(dto.foodVersion==0 && (Array.Exists(dto.factions??Array.Empty<FactionStateDto>(),f=>f.fish!=0 || f.meat!=0) ||
                Array.Exists(dto.deposits??Array.Empty<DepositDto>(),d=>d.lastHarvest!=0) ||
                Array.Exists(dto.civilians??Array.Empty<CivilianDto>(),c=>c.foodCargo!=0) ||
                Array.Exists(dto.buildings??Array.Empty<BuildingDto>(),b=>b.heldFood!=0)))
                throw new ArgumentException("Food data without a format version");
            if(!rules.RiverCrossing && (dto.foodVersion!=0 || dto.householdVersion!=0 || dto.constructionVersion!=0 ||
               (dto.civilians!=null && Array.Exists(dto.civilians,c=>c.dependent || c.partnerId!=0 || c.homeId!=0 ||
                   c.parentA!=0 || c.parentB!=0 || c.bornAt!=0 || c.pairedAt!=0 || c.reservedHomeId!=0 ||
                   (uint)c.task>(int)CivilianJob.Exited)) ||
               (dto.buildings!=null && Array.Exists(dto.buildings,b=>b.nextResidentTick!=0 || b.placesLeft!=0 ||
                   b.hutState!=0 || b.hutWork!=0))))
                throw new ArgumentException("Unexpected river households");

            if(dto.highland!=rules.Highland || dto.highland && dto.borderVersion!=2) throw new ArgumentException("Invalid highland map");
            if((uint)dto.borderVersion>2 || !rules.RiverCrossing && dto.borderVersion!=0) throw new ArgumentException("Unknown border version");
            if(dto.valleyVersion!=(dto.valleyKey==0?0:ValleyLayout.Version)) throw new ArgumentException("Unknown valley version");
            ulong seed = ParseHex(dto.seedHex);
            ulong rngState = ParseHex(dto.rngStateHex);
            var sim = new ZoneSimulation(rules, (DifficultyLevel)dto.difficulty, (AiPersonality)dto.enemyPersonality, seed,
                players, enemies,dto.valleyKey,dto.valleyAttempt,dto.borderVersion>0,dto.borderVersion==2);

            sim.rng = new DeterministicRng(rngState);
            sim.Tick = dto.tick;
            sim.Outcome = (ZoneOutcome)dto.outcome;
            sim.EnemyBroken=dto.enemyBroken;
            sim.OutcomeTick = dto.outcomeTick;
            sim.OutcomeTriggeredCount = dto.outcomeTriggeredCount;
            sim.EnemySightingAlerted = dto.enemySightingAlerted;
            sim.nextEntityId = Math.Max(1, dto.nextEntityId);
            sim.nextGroupId = Math.Max(1, dto.nextGroupId);

            if (dto.sectorOwners == null || dto.sectorOwners.Length != sim.sectors.Length)
                throw new ArgumentException("Invalid sectorOwners length in snapshot.");
            for (int i = 0; i < sim.sectors.Length; i++)
                sim.sectors[i].Owner = (FactionId)dto.sectorOwners[i];

            if (dto.visibilityMaps == null || dto.visibilityMaps.Length != sim.factions.Length)
                throw new ArgumentException("Invalid visibilityMaps in snapshot.");
            for (int fi = 0; fi < sim.factions.Length; fi++)
            {
                string map = dto.visibilityMaps[fi];
                if (map == null || map.Length != sim.MapCells)
                    throw new ArgumentException("Invalid visibility map length in snapshot.");
                for (int c = 0; c < sim.MapCells; c++)
                    sim.visibility[fi][c] = (VisibilityState)(map[c] - '0');
            }

            sim.deposits.Clear();
            if (dto.deposits != null)
            {
                foreach (var d in dto.deposits)
                {
                    var dep = new ResourceDeposit(d.cell, d.sectorId, d.resourceIndex, d.remaining)
                    {
                        LastHarvest=d.lastHarvest,ReservedByWorkerId = d.reservedByWorkerId
                    };
                    sim.deposits[d.cell] = dep;
                }
            }

            if (dto.factions == null || dto.factions.Length != sim.factions.Length)
                throw new ArgumentException("Invalid factions in snapshot.");
            for (int fi = 0; fi < sim.factions.Length; fi++)
            {
                var src = dto.factions[fi];
                var dst = sim.factions[fi];
                CopyStock(src.stock, dst.Stock);
                dst.Fish=src.fish;
                dst.Meat=src.meat;
                CopyStock(src.reserved, dst.Reserved);
                CopyStock(src.incoming, dst.Incoming);
                CopyStock(src.spent, dst.Spent);
                CopyCounters(src.gathered, dst.Gathered);
                CopyStock(src.fledCargo, dst.FledCargo);
                if (src.externalReceived != null)
                    CopyCounters(src.externalReceived, dst.ExternalReceived);
                dst.ProducedTools = src.producedTools;
                dst.BuildingsCaptured = src.buildingsCaptured;
                dst.CommandsExecuted = src.commandsExecuted;
                dst.GatherCursor = src.gatherCursor;
                dst.Research.RestoreState(src.research);
            }

            sim.buildings.Clear();
            if (dto.buildings != null)
            {
                foreach (var b in dto.buildings)
                {
                    sim.buildings.Add(new BuildingEntity(b.id, (BuildingKind)b.kind, (FactionId)b.owner, b.cell, b.sectorId)
                    {
                        WorkerId = b.workerId,
                        TrainingKind = (UnitKind)b.trainingKind,
                        NextResidentTick = b.nextResidentTick,
                        CaptureWork=b.captureWork,Captured=b.captured,
                        ConstructionState=(ConstructionState)b.hutState, BuildWork=b.hutWork,HeldFood=(FoodKind)b.heldFood,
                        PlacesLeft = b.placesLeft,
                        TrainingTicksLeft = b.trainingTicksLeft
                    });
                }
            }

            sim.civilians.Clear();
            if (dto.civilians != null)
            {
                foreach (var c in dto.civilians)
                {
                    var civ = new CivilianEntity(c.id, (FactionId)c.owner, c.cell, sim.factions[c.owner].Stock.Length)
                    {
                        From = c.from,
                        TravelLeft = c.travelLeft,
                        HomeId = c.homeId,
                        PartnerId=c.partnerId, PairedAt=c.pairedAt, ParentA=c.parentA, ParentB=c.parentB,
                        BornAt=c.bornAt, Dependent=c.dependent,
                        ReservedHomeId=c.reservedHomeId,
                        Target = c.target,
                        Task = (CivilianJob)c.task,
                        Item = c.item,
                        TargetBuildingId = c.targetBuildingId,
                        TargetDepositCell = c.targetDepositCell,FoodCargo=(FoodKind)c.foodCargo,
                        PreferredResource = c.preferredResource,
                        Timer = c.timer
                    };
                    CopyStock(c.bag, civ.Bag);
                    sim.civilians.Add(civ);
                }
            }

            sim.fighters.Clear();
            if (dto.fighters != null)
            {
                foreach (var u in dto.fighters)
                {
                    sim.fighters.Add(new CombatUnit(u.id, (FactionId)u.owner, (UnitKind)u.kind, u.cell, u.maxHp, u.groupId)
                    {
                        From = u.from,
                        TargetCell = u.targetCell,
                        AnchorCell = u.anchorCell,
                        Order = (UnitOrder)u.order,
                        Formation = (FormationType)u.formation,
                        TargetUnitId = u.targetUnitId,
                        Hp = u.hp,
                        AttackCooldown = u.attackCooldown,
                        Phase = (CombatPhase)u.phase,
                        State = (UnitState)u.state,
                        TotalAttacks = u.totalAttacks,
                        LastAttackTick = u.lastAttackTick,
                        MoveTimer = u.moveTimer
                    });
                }
            }

            if(rules.RiverCrossing)
            {
                sim.Trails.Load(dto.trailGrid);
                if(legacyView) sim.RehouseChildren(FactionId.Player);
                sim.RestoreHouseholds(dto.householdVersion,leaderCell);
                sim.LoadBorders(dto);
                sim.ValidateConstruction(dto.constructionVersion);
                sim.ValidateCaptures();
                sim.RestoreFood(dto.foodVersion);
                foreach(var c in sim.civilians)
                    if(!sim.Valley.Path(c.Cell) || !sim.Valley.Path(c.From) || !sim.Valley.Path(c.Target) ||
                        (uint)c.TravelLeft>TravelTicks(c.From,c.Cell,sim.Rules.workerStepTicks))
                        throw new ArgumentException("Invalid river worker path");
                foreach(var u in sim.fighters)
                    if(!sim.Valley.Path(u.Cell) || !sim.Valley.Path(u.From) || !sim.Valley.Path(u.TargetCell) || !sim.Valley.Path(u.AnchorCell))
                        throw new ArgumentException("Invalid river unit path");
                foreach(var b in sim.buildings)
                    if(!sim.IsLandPlot(b.Cell) || sim.SectorAt(b.Cell)!=b.SectorId) throw new ArgumentException("Invalid river building");
                foreach(var d in sim.deposits.Values)
                    if(!sim.IsLandPlot(d.Cell) || sim.SectorAt(d.Cell)!=d.SectorId) throw new ArgumentException("Invalid river deposit");
            }
            sim.events.Clear();
            return sim;
        }

        static ulong ParseHex(string hex) =>
            ulong.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ulong v) ? v : 42UL;

        // PC-4/5 Nile saves had six inventory slots but only four accounting counters.
        static void CopyCounters(int[] src,int[] dst)
        {
            if(src?.Length==4 && dst.Length==6) Array.Copy(src,dst,4);
            else CopyStock(src,dst);
        }

        static void CopyStock(int[] src, int[] dst)
        {
            if (src == null || src.Length != dst.Length) throw new ArgumentException("Unexpected inventory length.");
            Array.Copy(src,dst,dst.Length);
        }

        // Credits an authorized expedition or legacy shipment atomically up to storage capacity; returns exact accepted goods.
        public int[] CreditExternalDelivery(FactionId faction, int[] goods, int extraWorkers, int meleeFighters, int rangedFighters)
        {
            var accepted = new int[4];
            var f = Faction(faction);
            int cap = CapacityOf(faction);
            if (goods != null && goods.Length == 4)
            {
                for (int r = 0; r < 4; r++)
                {
                    if (goods[r] <= 0) continue;
                    int room = Math.Max(0, cap - f.Stock[r] - f.Incoming[r]);
                    int qty = Math.Min(goods[r], room);
                    if (qty <= 0) continue;
                    f.Stock[r] += qty;
                    f.ExternalReceived[r] += qty;
                    accepted[r] = qty;
                }
            }

            var store = PrimaryStoreOf(faction);
            int spawnCell = store != null ? DoorOf(store.Cell) : Lane(sectors[HomeSector(faction)].CenterCell);
            for (int w = 0; w < extraWorkers; w++)
            {
                // The river is the origin of the expedition. Its beds are allocated locally.
                if(Valley.Highland) { SettleTraveller(faction,spawnCell); continue; }
                if (Trails!=null || ActiveCivilianCount(faction) >= Rules.populationLimit) break;
                SpawnCivilian(faction, spawnCell);
            }
            for (int m = 0; m < meleeFighters; m++)
            {
                if (ActiveFighterCount(faction) >= Rules.fighterLimit) break;
                var cfg = Rules.UnitFor(UnitKind.Melee);
                fighters.Add(new CombatUnit(nextEntityId++, faction, UnitKind.Melee, spawnCell, cfg.maxHp, nextGroupId++));
            }
            for (int rg = 0; rg < rangedFighters; rg++)
            {
                if (ActiveFighterCount(faction) >= Rules.fighterLimit) break;
                var cfg = Rules.UnitFor(UnitKind.Ranged);
                fighters.Add(new CombatUnit(nextEntityId++, faction, UnitKind.Ranged, spawnCell, cfg.maxHp, nextGroupId++));
            }
            RecomputeVisibility();
            return accepted;
        }

        // Synchronizes legacy-accrued stock, finite deposit depletion, and worker count when voluntarily revisiting a legacy zone.
        public void ApplyLegacyMaterialization(int[] legacyStock, int[] legacyDepositRemaining, int legacyWorkerCount)
        {
            var pf = Faction(FactionId.Player);
            for (int r = 0; r < 4; r++)
            {
                pf.Stock[r] = Math.Max(0, legacyStock[r]);
                pf.Reserved[r] = 0;
                pf.Incoming[r] = 0;
            }

            // Reconcile player-sector finite deposits to exact legacyDepositRemaining totals.
            for (int r = 0; r < 3; r++)
            {
                var ownedDeps = new List<ResourceDeposit>();
                int currentSum = 0;
                foreach (var dep in deposits.Values)
                {
                    if (dep.ResourceIndex == r && OwnerAt(dep.Cell) == FactionId.Player)
                    {
                        ownedDeps.Add(dep);
                        currentSum += dep.Remaining;
                    }
                }
                ownedDeps.Sort((a, b) => a.Cell.CompareTo(b.Cell));
                int toDeduct = Math.Max(0, currentSum - Math.Max(0, legacyDepositRemaining[r]));
                for (int i = 0; i < ownedDeps.Count && toDeduct > 0; i++)
                {
                    int cut = Math.Min(ownedDeps[i].Remaining, toDeduct);
                    ownedDeps[i].Remaining -= cut;
                    toDeduct -= cut;
                }
            }

            // Reconcile active player workers if workers departed on an expedition while in legacy mode.
            int currentWorkers = ActiveCivilianCount(FactionId.Player);
            if (currentWorkers > legacyWorkerCount)
            {
                int remove = currentWorkers - legacyWorkerCount;
                for (int i = civilians.Count - 1; i >= 0 && remove > 0; i--)
                {
                    if (civilians[i].Owner == FactionId.Player && civilians[i].CanWork)
                    {
                        civilians[i].Task = CivilianJob.Exited;
                        remove--;
                    }
                }
            }
            RecomputeVisibility();
        }
    }
}
