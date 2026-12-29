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
        public int remaining;
        public int reservedByWorkerId;
    }

    [Serializable]
    public sealed class BuildingDto
    {
        public int id;
        public int kind;
        public int owner;
        public int cell;
        public int sectorId;
        public int workerId;
        public int trainingKind;
        public int trainingTicksLeft;
    }

    [Serializable]
    public sealed class CivilianDto
    {
        public int id;
        public int owner;
        public int cell;
        public int from;
        public int target;
        public int task;
        public int item;
        public int targetBuildingId;
        public int targetDepositCell;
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
        public int[] stock = new int[4];
        public int[] reserved = new int[4];
        public int[] incoming = new int[4];
        public int[] spent = new int[4];
        public int[] gathered = new int[4];
        public int[] fledCargo = new int[4];
        public int producedTools;
        public int buildingsCaptured;
        public int commandsExecuted;
        public int gatherCursor;
        public FactionResearchDto research = new FactionResearchDto();
    }

    [Serializable]
    public sealed class ZoneSimulationDto
    {
        public int difficulty;
        public int enemyPersonality;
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

            var visMaps = new string[2];
            for (int fi = 0; fi < 2; fi++)
            {
                var sb = new StringBuilder(CellCount);
                for (int c = 0; c < CellCount; c++) sb.Append((char)('0' + (int)visibility[fi][c]));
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
                    remaining = d.Remaining,
                    reservedByWorkerId = d.ReservedByWorkerId
                };
            }

            var facDtos = new FactionStateDto[2];
            for (int fi = 0; fi < 2; fi++)
            {
                var f = factions[fi];
                facDtos[fi] = new FactionStateDto
                {
                    id = (int)f.Id,
                    stock = (int[])f.Stock.Clone(),
                    reserved = (int[])f.Reserved.Clone(),
                    incoming = (int[])f.Incoming.Clone(),
                    spent = (int[])f.Spent.Clone(),
                    gathered = (int[])f.Gathered.Clone(),
                    fledCargo = (int[])f.FledCargo.Clone(),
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
                    target = c.Target,
                    task = (int)c.Task,
                    item = c.Item,
                    targetBuildingId = c.TargetBuildingId,
                    targetDepositCell = c.TargetDepositCell,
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
                difficulty = (int)Difficulty,
                enemyPersonality = (int)EnemyPersonality,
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

        public static ZoneSimulation RestoreFromSnapshot(ZoneRules rules, ZoneSimulationDto dto)
        {
            if (rules == null) throw new ArgumentNullException(nameof(rules));
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            ulong seed = ParseHex(dto.seedHex);
            ulong rngState = ParseHex(dto.rngStateHex);
            var sim = new ZoneSimulation(rules, (DifficultyLevel)dto.difficulty, (AiPersonality)dto.enemyPersonality, seed);

            sim.rng = new DeterministicRng(rngState);
            sim.Tick = dto.tick;
            sim.Outcome = (ZoneOutcome)dto.outcome;
            sim.OutcomeTick = dto.outcomeTick;
            sim.OutcomeTriggeredCount = dto.outcomeTriggeredCount;
            sim.EnemySightingAlerted = dto.enemySightingAlerted;
            sim.nextEntityId = Math.Max(1, dto.nextEntityId);
            sim.nextGroupId = Math.Max(1, dto.nextGroupId);

            if (dto.sectorOwners == null || dto.sectorOwners.Length != sim.sectors.Length)
                throw new ArgumentException("Invalid sectorOwners length in snapshot.");
            for (int i = 0; i < sim.sectors.Length; i++)
                sim.sectors[i].Owner = (FactionId)dto.sectorOwners[i];

            if (dto.visibilityMaps == null || dto.visibilityMaps.Length != 2)
                throw new ArgumentException("Invalid visibilityMaps in snapshot.");
            for (int fi = 0; fi < 2; fi++)
            {
                string map = dto.visibilityMaps[fi];
                if (map == null || map.Length != CellCount)
                    throw new ArgumentException("Invalid visibility map length in snapshot.");
                for (int c = 0; c < CellCount; c++)
                    sim.visibility[fi][c] = (VisibilityState)(map[c] - '0');
            }

            sim.deposits.Clear();
            if (dto.deposits != null)
            {
                foreach (var d in dto.deposits)
                {
                    var dep = new ResourceDeposit(d.cell, d.sectorId, d.resourceIndex, d.remaining)
                    {
                        ReservedByWorkerId = d.reservedByWorkerId
                    };
                    sim.deposits[d.cell] = dep;
                }
            }

            if (dto.factions == null || dto.factions.Length != 2)
                throw new ArgumentException("Invalid factions in snapshot.");
            for (int fi = 0; fi < 2; fi++)
            {
                var src = dto.factions[fi];
                var dst = sim.factions[fi];
                Copy4(src.stock, dst.Stock);
                Copy4(src.reserved, dst.Reserved);
                Copy4(src.incoming, dst.Incoming);
                Copy4(src.spent, dst.Spent);
                Copy4(src.gathered, dst.Gathered);
                Copy4(src.fledCargo, dst.FledCargo);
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
                        TrainingTicksLeft = b.trainingTicksLeft
                    });
                }
            }

            sim.civilians.Clear();
            if (dto.civilians != null)
            {
                foreach (var c in dto.civilians)
                {
                    var civ = new CivilianEntity(c.id, (FactionId)c.owner, c.cell)
                    {
                        From = c.from,
                        Target = c.target,
                        Task = (CivilianJob)c.task,
                        Item = c.item,
                        TargetBuildingId = c.targetBuildingId,
                        TargetDepositCell = c.targetDepositCell,
                        PreferredResource = c.preferredResource,
                        Timer = c.timer
                    };
                    Copy4(c.bag, civ.Bag);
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

            sim.events.Clear();
            return sim;
        }

        static ulong ParseHex(string hex) =>
            ulong.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ulong v) ? v : 42UL;

        static void Copy4(int[] src, int[] dst)
        {
            if (src == null || src.Length != 4) throw new ArgumentException("Expected length-4 resource array.");
            for (int i = 0; i < 4; i++) dst[i] = src[i];
        }
    }
}
