using System;
using System.Collections.Generic;
using Lumen.Progression;

namespace Lumen.Simulation
{
    public enum CivilianJob { Idle, Out, Gather, Deliver, Collect, Supply, Craft, Return, Fleeing, Exited, FetchMaterials, SupplySite, BuildSite, Pioneer }
    public enum UnitOrder { Idle, Move, Attack, Defend, Retreat }
    public enum UnitState { Active, Retreating, Surrendered, Withdrawn }
    public enum CombatPhase { Ready, Windup, Recovery }

    public sealed class ResourceDeposit
    {
        public int Cell { get; }
        public int SectorId { get; }
        public int ResourceIndex { get; } // 0=Wood, 1=Stone, 2=Food, 4=Copper, 5=Tin
        public bool Unlimited => ResourceIndex==4 || ResourceIndex==5;
        public int LastHarvest { get; internal set; }
        public int Remaining { get; internal set; }
        public int ReservedByWorkerId { get; internal set; } = -1;

        public ResourceDeposit(int cell, int sectorId, int resourceIndex, int amount)
        {
            Cell = cell;
            SectorId = sectorId;
            ResourceIndex = resourceIndex;
            Remaining = amount;
        }
    }

    public sealed class SectorState
    {
        public int Id { get; }
        public int MinX { get; }
        public int MaxX { get; }
        public int MinZ { get; }
        public int MaxZ { get; }
        public int CenterCell { get; }
        public FactionId Owner { get; internal set; }
        // A neutral frontier has one claimant but no usable territory yet.
        public BuildingEntity PendingOutpost { get; internal set; }
        internal FactionId Controller=>PendingOutpost?.Owner ?? Owner;

        public SectorState(int id, int minX, int maxX, int minZ, int maxZ, int centerCell, FactionId owner)
        {
            Id = id;
            MinX = minX;
            MaxX = maxX;
            MinZ = minZ;
            MaxZ = maxZ;
            CenterCell = centerCell;
            Owner = owner;
        }

        public bool Contains(int x, int z) => x >= MinX && x <= MaxX && z >= MinZ && z <= MaxZ;
    }

    public sealed class BuildingEntity
    {
        public int Id { get; }
        public BuildingKind Kind { get; }
        public FactionId Owner { get; internal set; }
        public int Cell { get; }
        public int SectorId { get; }
        public int WorkerId { get; internal set; } = -1;
        public UnitKind TrainingKind { get; internal set; }
        public int CaptureWork {get;internal set;}
        internal bool Attended,Defended;
        public CaptureStatus Capture=>Attended?(Defended?CaptureStatus.Defended:CaptureStatus.Advancing):
            CaptureWork>0?CaptureStatus.Vacant:CaptureStatus.Idle;
        public bool Captured {get;internal set;}
        public int TrainingTicksLeft { get; internal set; }
        public int NextResidentTick { get; internal set; }
        public ConstructionState ConstructionState { get; internal set; }
        public FoodKind HeldFood { get; internal set; }
        public int BuildWork { get; internal set; }
        public bool UnderConstruction=>ConstructionState!=ConstructionState.Finished;
        public bool IsOutpost=>Kind==BuildingKind.CivilOutpost || Kind==BuildingKind.MilitaryOutpost;
        internal int PlacesLeft;
        public bool IsTraining => TrainingTicksLeft > 0;

        public BuildingEntity(int id, BuildingKind kind, FactionId owner, int cell, int sectorId)
        {
            Id = id;
            Kind = kind;
            Owner = owner;
            Cell = cell;
            SectorId = sectorId;
        }
    }

    public sealed class CivilianEntity
    {
        internal int TravelLeft;
        public int HomeId { get; internal set; }
        public int PartnerId { get; internal set; }
        public int PairedAt { get; internal set; }
        public int ParentA { get; internal set; }
        public int ParentB { get; internal set; }
        public int BornAt { get; internal set; }
        public bool Dependent { get; internal set; }
        public int ReservedHomeId { get; internal set; }
        public bool CanWork => IsActive && !Dependent;
        public bool IsBuilder=>Task==CivilianJob.FetchMaterials || Task==CivilianJob.SupplySite || Task==CivilianJob.BuildSite;
        public int Id { get; }
        public FactionId Owner { get; }
        public int Cell { get; internal set; }
        public int From { get; internal set; }
        public int Target { get; internal set; }
        public CivilianJob Task { get; internal set; }
        public int Item { get; internal set; } = -1;
        public int TargetBuildingId { get; internal set; } = -1;
        public FoodKind FoodCargo { get; internal set; }
        public int TargetDepositCell { get; internal set; } = -1;
        public int PreferredResource { get; internal set; } = -1;
        internal int Timer;
        internal int[] Bag;

        public CivilianEntity(int id, FactionId owner, int cell, int resourceCount=4)
        {
            Bag = new int[resourceCount];
            Id = id;
            Owner = owner;
            Cell = cell;
            From = cell;
            Target = cell;
        }

        public int Cargo(int resource) => Bag[resource];
        public bool IsCasting => Item==ZoneSimulation.CastingJob &&
            (Task==CivilianJob.Collect || Task==CivilianJob.Supply || Task==CivilianJob.Craft);
        public bool IsActive => Task != CivilianJob.Fleeing && Task != CivilianJob.Exited;
    }

    public sealed class CombatUnit
    {
        public int Id { get; }
        public FactionId Owner { get; }
        public UnitKind Kind { get; }
        public int Cell { get; internal set; }
        public int From { get; internal set; }
        public int TargetCell { get; internal set; }
        public int AnchorCell { get; internal set; }
        public UnitOrder Order { get; internal set; }
        public FormationType Formation { get; internal set; } = FormationType.Line;
        public int GroupId { get; internal set; }
        public int TargetUnitId { get; internal set; } = -1;
        public int Hp { get; internal set; }
        public int MaxHp { get; }
        public int AttackCooldown { get; internal set; }
        public CombatPhase Phase { get; internal set; } = CombatPhase.Ready;
        public UnitState State { get; internal set; } = UnitState.Active;
        public int TotalAttacks { get; internal set; }
        public int LastAttackTick { get; internal set; } = -999;
        internal int MoveTimer;

        public CombatUnit(int id, FactionId owner, UnitKind kind, int cell, int maxHp, int groupId)
        {
            Id = id;
            Owner = owner;
            Kind = kind;
            Cell = cell;
            From = cell;
            TargetCell = cell;
            AnchorCell = cell;
            MaxHp = maxHp;
            Hp = maxHp;
            GroupId = groupId;
        }
    }

    [Serializable]
    public sealed class ZoneCommand
    {
        public FactionId Actor;
        public ZoneCommandKind Kind;
        public BuildingKind BuildingKind;
        public UnitKind UnitKind;
        public FormationType Formation;
        public int Cell;
        public int EntityId;
        public int[] UnitIds;
        public string TechId;
        public int ResourceIndex = -1;
    }

    public sealed class ZoneEvent
    {
        public int Tick;
        public string Kind;
        public FactionId Faction;
        public int Value;
        public string Detail;
    }

    public sealed partial class FactionState
    {
        public FactionId Id { get; }
        public int[] Stock { get; }
        public int[] Reserved { get; }
        public int[] Incoming { get; }
        public int[] Spent { get; }
        public int[] Gathered { get; }
        public int[] FledCargo { get; }
        public int[] ExternalReceived { get; }
        public int ProducedTools { get; internal set; }
        public int BuildingsCaptured { get; internal set; }
        public int CommandsExecuted { get; internal set; }
        public FactionResearch Research { get; }
        internal int GatherCursor;

        public FactionState(FactionId id, int[] startStock, ResearchGraph graph)
        {
            Id = id;
            Stock = (int[])startStock.Clone();
            Reserved = new int[Stock.Length];
            Spent = new int[Stock.Length];
            Gathered = new int[Stock.Length];
            ExternalReceived = new int[Stock.Length];
            FledCargo = new int[Stock.Length];
            Incoming = new int[Stock.Length];
            Research = new FactionResearch(graph);
        }

        public int Free(int r) => Stock[r] - Reserved[r];
    }

    public sealed class AiObservation
    {
        public int Tick;
        public FactionId Faction;
        public int[] Stock;
        public int[] FreeStock;
        public int Capacity;
        public int ActiveCivilians;
        public int ActiveFighters;
        public int TrainingFighters;
        public List<int> OwnedSectors = new List<int>();
        public List<int> AdjacentNeutralSectors = new List<int>();
        public List<int> AdjacentEnemySectors = new List<int>();
        public List<BuildingEntity> OwnBuildings = new List<BuildingEntity>();
        public List<CombatUnit> OwnFighters = new List<CombatUnit>();
        public List<CombatUnit> VisibleEnemyFighters = new List<CombatUnit>();
        public List<BuildingEntity> VisibleEnemyBuildings = new List<BuildingEntity>();
        public List<int> UnexploredSectorCenters = new List<int>();
        public List<int> KnownEnemySectorCenters = new List<int>();
        public string ActiveTechId;
    }

    public sealed partial class ZoneSimulation
    {
        public const int Width = 25;
        public const int Height = 15;
        public const int CellCount = Width * Height;

        public static int Id(int x, int z) => z * Width + x;
        public static int CellX(int cell) => cell % Width;
        public static int CellZ(int cell) => cell / Width;
        public static bool InBounds(int x, int z) => x >= 0 && x < Width && z >= 0 && z < Height;
        public static bool Plot(int cell) => cell >= 0 && cell < CellCount && (cell % Width) % 2 == 1 && (cell / Width) % 2 == 1;
        public static int Manhattan(int a, int b) => Math.Abs(CellX(a) - CellX(b)) + Math.Abs(CellZ(a) - CellZ(b));

        public ZoneRules Rules { get; }
        public ResearchGraph ResearchGraph { get; }
        public DifficultyLevel Difficulty { get; }
        public AiPersonality EnemyPersonality { get; }
        public ulong Seed { get; }
        public int Tick { get; private set; }
        public ZoneOutcome Outcome { get; private set; } = ZoneOutcome.Ongoing;
        public int OutcomeTick { get; private set; } = -1;
        public int OutcomeTriggeredCount { get; private set; }
        public bool EnemySightingAlerted { get; private set; }

        readonly SectorState[] sectors;
        readonly Dictionary<int, ResourceDeposit> deposits = new Dictionary<int, ResourceDeposit>();
        readonly HashSet<int> rocks = new HashSet<int>();
        readonly List<BuildingEntity> buildings = new List<BuildingEntity>();
        readonly List<CivilianEntity> civilians = new List<CivilianEntity>();
        readonly List<CombatUnit> fighters = new List<CombatUnit>();
        readonly List<ZoneEvent> events = new List<ZoneEvent>();
        readonly FactionState[] factions;
        readonly VisibilityState[][] visibility;
        DeterministicRng rng;
        int nextEntityId = 1;
        int nextGroupId = 1;

        public IReadOnlyList<SectorState> Sectors => sectors;
        public IReadOnlyCollection<ResourceDeposit> Deposits => deposits.Values;
        public IReadOnlyCollection<int> Rocks => rocks;
        public IReadOnlyList<BuildingEntity> Buildings => buildings;
        public IReadOnlyList<CivilianEntity> Civilians => civilians;
        public IReadOnlyList<CombatUnit> Fighters => fighters;
        public IReadOnlyList<ZoneEvent> Events => events;

        public ZoneSimulation(ZoneRules rules, DifficultyLevel difficulty, AiPersonality enemyPersonality, ulong seed = 42UL,
            int players = 1, int enemies = 1,int valleyKey=0,int valleyAttempt=0,bool borders=false,bool capture=false)
        {
            if (players < 1 || players > 4 || enemies < 1 || enemies > 4)
                throw new ArgumentOutOfRangeException("Team size");
            PlayerCount = players;
            EnemyCount = enemies;
            Rules = rules ?? throw new ArgumentNullException(nameof(rules));
            Rules.Validate();
            ResearchGraph = new ResearchGraph(Rules.techs);
            Difficulty = difficulty;
            EnemyPersonality = enemyPersonality;
            Seed = seed;
            if(!Rules.RiverCrossing && (valleyKey!=0 || valleyAttempt!=0)) throw new ArgumentException("Unexpected valley");
            Valley=new ValleyLayout(valleyKey,valleyAttempt,rules.Highland);
            rng = new DeterministicRng(seed);

            var initial = Rules.startStock;
            if(Rules.Metalwork!=null)
            {
                initial = new int[6];
                Array.Copy(Rules.startStock,initial,4);
                Array.Copy(Rules.Metalwork.initialMetals,0,initial,4,2);
            }
            if(capture && !Rules.RiverCrossing) throw new ArgumentException("Capture requires generated valley");
            if(Rules.RiverCrossing && (players!=1 || enemies!=1 || Rules.Metalwork!=null))
                throw new ArgumentException("River map requires two Stone Age factions");
            factions = new FactionState[players + enemies];
            visibility = new VisibilityState[factions.Length][];
            for (int i=0; i<factions.Length; i++)
            {
                factions[i] = new FactionState((FactionId)i, initial, ResearchGraph);
                visibility[i] = new VisibilityState[MapCells];
            }
            if(Rules.RiverCrossing)
            {
                Trails=new Footpaths(Valley);
                sectors=new SectorState[12];
                SetupRiver();
                if(borders) InitBorders();
                IndividualCapture=capture;
                if(capture && !Borders) throw new ArgumentException("Capture requires borders");
                RecomputeVisibility();
                return;
            }
            if (factions.Length > 2)
            {
                sectors = new SectorState[8];
                SetupTeamMap();
                RecomputeVisibility();
                return;
            }

            // 6 symmetric sectors (3 columns x 2 rows)
            sectors = new[]
            {
                new SectorState(0, 0, 8, 0, 7, Id(4, 4), FactionId.Player),
                new SectorState(1, 0, 8, 8, 14, Id(4, 10), FactionId.None),
                new SectorState(2, 9, 16, 0, 7, Id(12, 4), FactionId.None),
                new SectorState(3, 9, 16, 8, 14, Id(12, 10), FactionId.None),
                new SectorState(4, 17, 24, 0, 7, Id(20, 4), FactionId.None),
                new SectorState(5, 17, 24, 8, 14, Id(20, 10), FactionId.Enemy)
            };

            SetupMap();
            if(Rules.Metalwork!=null) SetupNileFields();
            RecomputeVisibility();
        }

        void SetupNileFields()
        {
            // Cultivated plots face the southern bank. Keep matching access to lanes.
            deposits.Clear();
            foreach(int x in new[]{1,11,19})
            {
                AddDeposit(Id(x,1),2);
                AddDeposit(Id(x+2,5),0);
                AddDeposit(Id(x+4,5),1);
                AddDeposit(Id(24-x,9),2);
                AddDeposit(Id(22-x,13),0);
                AddDeposit(Id(20-x,13),1);
            }
            rocks.RemoveWhere(cell=>deposits.ContainsKey(cell));
        }

        void SetupMap()
        {
            // Symmetric deposits in every sector (Wood=0, Stone=1, Food=2)
            AddDeposit(Id(1, 5), 0); AddDeposit(Id(5, 5), 1); AddDeposit(Id(1, 1), 2);       // Sector 0 (Player)
            AddDeposit(Id(3, 11), 0); AddDeposit(Id(7, 11), 1); AddDeposit(Id(1, 13), 2);    // Sector 1
            AddDeposit(Id(11, 3), 0); AddDeposit(Id(15, 5), 1); AddDeposit(Id(13, 1), 2);    // Sector 2
            AddDeposit(Id(11, 11), 0); AddDeposit(Id(15, 11), 1); AddDeposit(Id(13, 13), 2); // Sector 3
            AddDeposit(Id(19, 3), 0); AddDeposit(Id(23, 5), 1); AddDeposit(Id(21, 1), 2);    // Sector 4
            AddDeposit(Id(23, 9), 0); AddDeposit(Id(19, 9), 1); AddDeposit(Id(23, 13), 2);   // Sector 5 (Enemy)

            // Decorative symmetric rocks on odd/odd plots (lanes remain 100% open)
            foreach (int r in new[] { Id(7, 1), Id(5, 13), Id(11, 7), Id(13, 7), Id(19, 13), Id(17, 1) })
                rocks.Add(r);

            // Symmetric starting headquarters (Store) and initial Expanders
            var pStore = CreateBuilding(BuildingKind.Store, FactionId.Player, Id(3, 3));
            var eStore = CreateBuilding(BuildingKind.Store, FactionId.Enemy, Id(21, 11));

            for (int i = 0; i < Rules.initialPeople; i++)
            {
                SpawnCivilian(FactionId.Player, DoorOf(pStore.Cell));
                SpawnCivilian(FactionId.Enemy, DoorOf(eStore.Cell));
            }
        }

        void AddDeposit(int cell, int resourceIndex)
        {
            int sec = SectorAt(cell);
            deposits[cell] = new ResourceDeposit(cell, sec, resourceIndex, Rules.depositAmounts[resourceIndex]);
        }

        BuildingEntity CreateBuilding(BuildingKind kind, FactionId owner, int cell)
        {
            var b = new BuildingEntity(nextEntityId++, kind, owner, cell, SectorAt(cell));
            buildings.Add(b);
            return b;
        }

        CivilianEntity SpawnCivilian(FactionId owner, int cell)
        {
            var c = new CivilianEntity(nextEntityId++, owner, cell, Faction(owner).Stock.Length);
            civilians.Add(c);
            return c;
        }

        public FactionState Faction(FactionId id) => factions[(int)id];
        public FactionId Other(FactionId id) => IsHuman(id) ? FactionId.Enemy : FactionId.Player;
        public int CapacityOf(FactionId id) => Rules.baseCapacity + Faction(id).Research.TotalCapacityBonus();
        public VisibilityState VisibilityAt(FactionId id, int cell) => visibility[(int)id][cell];

        public int SectorAt(int cell)
        {
            int x = CellX(cell), z = CellZ(cell);
            for (int i = 0; i < sectors.Length; i++)
                if (sectors[i].Contains(x, z)) return i;
            return 0;
        }

        public bool AreSectorsAdjacent(int a, int b)
        {
            if (a == b || a < 0 || b < 0 || a >= sectors.Length || b >= sectors.Length) return false;
            int rows=Rules.RiverCrossing?4:2;
            int colA = a / rows, rowA = a % rows;
            int colB = b / rows, rowB = b % rows;
            return Math.Abs(colA - colB) + Math.Abs(rowA - rowB) == 1;
        }

        public bool IsAdjacentToOwnedSector(FactionId faction, int sectorId)
        {
            for (int i = 0; i < sectors.Length; i++)
                if (sectors[i].Owner == faction && AreSectorsAdjacent(i, sectorId)) return true;
            return false;
        }

        public static int DoorOf(int plotCell)
        {
            int x = CellX(plotCell), z = CellZ(plotCell);
            return Id(x, z > 0 ? z - 1 : z + 1);
        }

        public static int NearestLane(int cell,int height=Height,ValleyLayout valley=null)
        {
            int x = Math.Max(0, Math.Min(Width - 1, CellX(cell)));
            int z = Math.Max(0, Math.Min(height - 1, CellZ(cell)));
            if(height>RiverMap.Rows && valley.OnRiver(z) && !valley.Bridge(x))
                z=valley.Middle+(z<=valley.Middle?-2:2);
            if(height==RiverMap.Rows && RiverMap.Water(x,z)) z=z<=RiverMap.Middle?14:18;
            if (x % 2 == 1 && z % 2 == 1) z = z > 0 ? z - 1 : z + 1;
            return Id(x, z);
        }

        public static int NearestEdgeCell(int cell,int height=Height,ValleyLayout valley=null)
        {
            int x = CellX(cell), z = CellZ(cell);
            int dLeft = x, dRight = Width - 1 - x, dBottom = z, dTop = height - 1 - z;
            if(height==RiverMap.Rows && RiverMap.OnRiver(z) || height>RiverMap.Rows && valley.OnRiver(z)) dLeft=dRight=int.MaxValue;
            int best = Math.Min(Math.Min(dLeft, dRight), Math.Min(dBottom, dTop));
            if (best == dLeft) return Id(0, z % 2 == 0 ? z : Math.Max(0, z - 1));
            if (best == dRight) return Id(Width - 1, z % 2 == 0 ? z : Math.Max(0, z - 1));
            if (best == dBottom) return Id(x % 2 == 0 ? x : Math.Max(0, x - 1), 0);
            return Id(x % 2 == 0 ? x : Math.Max(0, x - 1), height - 1);
        }

        public BuildingEntity BuildingAt(int cell)
        {
            for (int i = 0; i < buildings.Count; i++)
                if (buildings[i].Cell == cell) return buildings[i];
            return null;
        }

        public BuildingEntity BuildingById(int id)
        {
            for (int i = 0; i < buildings.Count; i++)
                if (buildings[i].Id == id) return buildings[i];
            return null;
        }

        public CombatUnit FighterById(int id)
        {
            for (int i = 0; i < fighters.Count; i++)
                if (fighters[i].Id == id) return fighters[i];
            return null;
        }

        public CivilianEntity CivilianById(int id)
        {
            for (int i = 0; i < civilians.Count; i++)
                if (civilians[i].Id == id) return civilians[i];
            return null;
        }

        public bool IsPlotFree(int cell) => IsLandPlot(cell) && !deposits.ContainsKey(cell) && !rocks.Contains(cell) && BuildingAt(cell) == null;

        public int ActiveCivilianCount(FactionId owner)
        {
            int count = 0;
            for (int i = 0; i < civilians.Count; i++)
                if (civilians[i].Owner == owner && civilians[i].CanWork) count++;
            return count;
        }

        public int ActiveFighterCount(FactionId owner)
        {
            int count = 0;
            for (int i = 0; i < fighters.Count; i++)
                if (fighters[i].Owner == owner && fighters[i].State == UnitState.Active) count++;
            return count;
        }

        public int TrainingFighterCount(FactionId owner)
        {
            int count = 0;
            for (int i = 0; i < buildings.Count; i++)
                if (buildings[i].Owner == owner && buildings[i].Kind == BuildingKind.Barracks && buildings[i].IsTraining) count++;
            return count;
        }

        public int ActiveFightersInSector(FactionId owner, int sectorId)
        {
            int count = 0;
            for (int i = 0; i < fighters.Count; i++)
            {
                var u = fighters[i];
                if (u.Owner == owner && u.State == UnitState.Active && SectorAt(u.Cell) == sectorId) count++;
            }
            return count;
        }

        public bool HasMilitaryOutpostInSector(FactionId owner, int sectorId)
        {
            for (int i = 0; i < buildings.Count; i++)
                if (buildings[i].Owner == owner && buildings[i].Kind == BuildingKind.MilitaryOutpost &&
                    !buildings[i].UnderConstruction && buildings[i].SectorId == sectorId)
                    return true;
            return false;
        }

        public BuildingEntity PrimaryStoreOf(FactionId owner)
        {
            for (int i = 0; i < buildings.Count; i++)
                if (buildings[i].Owner == owner && buildings[i].Kind == BuildingKind.Store) return buildings[i];
            for (int i = 0; i < buildings.Count; i++)
                if (buildings[i].Owner == owner && buildings[i].IsOutpost && !buildings[i].UnderConstruction)
                    return buildings[i];
            return null;
        }

        bool HasFreeStock(FactionId owner, int[] cost)
        {
            var f = Faction(owner);
            for (int i = 0; i < cost.Length; i++)
                if (f.Free(i) < cost[i]) return false;
            return true;
        }

        void DebitStock(FactionId owner, int[] cost)
        {
            var f = Faction(owner);
            for (int i = 0; i < 4; i++)
            {
                if(i==2 && Trails!=null)
                {
                    for(int n=0;n<cost[i];n++) f.ChangeFood(f.MostAvailable(),-1);
                }
                else f.Stock[i] -= cost[i];
                f.Spent[i] += cost[i];
            }
        }

        public ZoneResult ValidateBuild(FactionId actor, BuildingKind kind, int cell)
            => ValidateSite(actor,kind,cell,false);

        internal ZoneResult ValidateSite(FactionId actor, BuildingKind kind, int cell, bool peaceful)
        {
            if (Outcome != ZoneOutcome.Ongoing && !(peaceful && Outcome==ZoneOutcome.Victory && actor==FactionId.Player))
                return ZoneResult.ZoneEnded;
            if (!Exists(actor) || Eliminated(actor)) return ZoneResult.WrongOwner;
            var cost = Rules.BuildingCost(kind);
            if (cost == null) return ZoneResult.Invalid;
            if (!IsLandPlot(cell)) return ZoneResult.BadSite;
            if(Trails!=null && Trails.RoadThroughPlot(cell)) return ZoneResult.Occupied;
            if (!IsPlotFree(cell)) return ZoneResult.Occupied;

            int secId = SectorAt(cell);
            var secOwner = sectors[secId].Owner;
            if (!Borders && sectors[secId].PendingOutpost!=null) return ZoneResult.Occupied;

            if(Borders)
            {
                bool tower=kind==BuildingKind.MilitaryOutpost;
                if(OwnerAt(cell)!=actor && !(tower && Claimable(actor,cell))) return ZoneResult.WrongTerritory;
            }
            else if (kind == BuildingKind.CivilOutpost)
            {
                if (secOwner != FactionId.None || !IsAdjacentToOwnedSector(actor, secId))
                    return ZoneResult.WrongTerritory;
            }
            else if (kind == BuildingKind.MilitaryOutpost)
            {
                if (secOwner == FactionId.None)
                {
                    if (!IsAdjacentToOwnedSector(actor, secId)) return ZoneResult.WrongTerritory;
                }
                else if (secOwner != actor)
                {
                    if (!Hostile(actor, secOwner)) return ZoneResult.WrongTerritory;
                    // Can build military outpost in contested/cleared enemy sector if own fighter present and no enemy fighters.
                    if (ActiveFightersInSector(actor, secId) == 0 || ActiveFightersInSector(secOwner, secId) > 0)
                        return ZoneResult.WrongTerritory;
                }
            }
            else
            {
                if (secOwner != actor) return ZoneResult.WrongTerritory;
            }

            if (kind == BuildingKind.Home && Trails==null && ActiveCivilianCount(actor) + Rules.perHome > Rules.populationLimit)
                return ZoneResult.Limit;

            return HasFreeStock(actor, cost) ? ZoneResult.Ok : ZoneResult.Cost;
        }

        public ZoneResult Execute(ZoneCommand cmd)
        {
            if (cmd == null) return ZoneResult.Invalid;
            if (Outcome != ZoneOutcome.Ongoing) return ZoneResult.ZoneEnded;
            if (!Exists(cmd.Actor) || Eliminated(cmd.Actor)) return ZoneResult.WrongOwner;

            ZoneResult res;
            switch (cmd.Kind)
            {
                case ZoneCommandKind.Build:
                    res = ExecuteBuild(cmd.Actor, cmd.BuildingKind, cmd.Cell);
                    break;
                case ZoneCommandKind.TrainUnit:
                    res = ExecuteTrainUnit(cmd.Actor, cmd.UnitKind, cmd.EntityId);
                    break;
                case ZoneCommandKind.StartResearch:
                    res = ExecuteStartResearch(cmd.Actor, cmd.TechId);
                    break;
                case ZoneCommandKind.MoveUnits:
                    res = ExecuteUnitOrder(cmd.Actor, cmd.UnitIds, UnitOrder.Move, cmd.Cell, -1, null);
                    break;
                case ZoneCommandKind.DefendPosition:
                    res = ExecuteUnitOrder(cmd.Actor, cmd.UnitIds, UnitOrder.Defend, cmd.Cell, -1, null);
                    break;
                case ZoneCommandKind.RetreatUnits:
                    res = ExecuteUnitOrder(cmd.Actor, cmd.UnitIds, UnitOrder.Retreat, cmd.Cell, -1, null);
                    break;
                case ZoneCommandKind.SetFormation:
                    res = ExecuteUnitOrder(cmd.Actor, cmd.UnitIds, null, -1, -1, cmd.Formation);
                    break;
                case ZoneCommandKind.AttackUnit:
                    res = ExecuteAttackUnit(cmd.Actor, cmd.UnitIds, cmd.EntityId);
                    break;
                case ZoneCommandKind.AssignWorker:
                    res = ExecuteAssignWorker(cmd.Actor, cmd.EntityId, cmd.ResourceIndex);
                    break;
                default:
                    res = ZoneResult.Invalid;
                    break;
            }

            if (res == ZoneResult.Ok) Faction(cmd.Actor).CommandsExecuted++;
            return res;
        }

        internal ZoneResult SettlementOrder(ZoneCommand cmd)
        {
            if (Outcome!=ZoneOutcome.Victory || cmd.Actor!=FactionId.Player) return ZoneResult.ZoneEnded;
            if (cmd.Kind==ZoneCommandKind.AssignWorker) return ExecuteAssignWorker(cmd.Actor,cmd.EntityId,cmd.ResourceIndex);
            if (cmd.Kind==ZoneCommandKind.Build) return ExecuteBuild(cmd.Actor,cmd.BuildingKind,cmd.Cell,true);
            return ZoneResult.ZoneEnded;
        }

        ZoneResult ExecuteBuild(FactionId actor, BuildingKind kind, int cell, bool peaceful=false)
        {
            var check = ValidateSite(actor, kind, cell, peaceful);
            if (check != ZoneResult.Ok) return check;

            var b = CreateBuilding(kind, actor, cell);
            if (Trails!=null && UsesConstruction(kind))
            {
                ReserveSite(b);
                if(!Borders && b.IsOutpost)
                {
                    var frontier=sectors[b.SectorId];
                    if(frontier.Owner==FactionId.None) frontier.PendingOutpost=b;
                    // A military order on cleared hostile ground already met D03 through troops.
                    else if(frontier.Owner!=actor) CaptureSector(frontier.Id,actor);
                }
                Emit("ConstructionStarted",actor,b.Id,kind.ToString());
                return ZoneResult.Ok;
            }
            DebitStock(actor, Rules.BuildingCost(kind));
            if (kind == BuildingKind.Home)
            {
                int spawnCell = DoorOf(b.Cell);
                for (int i = 0; i < Rules.perHome; i++)
                    SpawnCivilian(actor, spawnCell);
            }
            else if (kind == BuildingKind.CivilOutpost || kind == BuildingKind.MilitaryOutpost)
            {
                var sec = sectors[b.SectorId];
                if (sec.Owner == FactionId.None)
                {
                    sec.Owner = actor;
                    Emit("SectorClaimed", actor, sec.Id, kind.ToString());
                }
                else if (sec.Owner != actor)
                {
                    CaptureSector(sec.Id, actor);
                }
            }

            Faction(actor).Research.RecordPracticalDiscovery("build");
            Emit("BuildingConstructed", actor, b.Id, kind.ToString());
            RecomputeVisibility();
            return ZoneResult.Ok;
        }

        ZoneResult ExecuteTrainUnit(FactionId actor, UnitKind kind, int barracksId)
        {
            var b = BuildingById(barracksId);
            if (b == null || b.Kind != BuildingKind.Barracks) return ZoneResult.Invalid;
            if (b.Owner != actor) return ZoneResult.WrongOwner;
            if (b.UnderConstruction || b.IsTraining) return ZoneResult.Occupied;
            if (kind == UnitKind.Ranged && !Faction(actor).Research.IsRangedUnlocked())
                return ZoneResult.TechLocked;
            if (ActiveFighterCount(actor) + TrainingFighterCount(actor) >= Rules.fighterLimit)
                return ZoneResult.Limit;

            var cfg = Rules.UnitFor(kind);
            if (!HasFreeStock(actor, cfg.cost)) return ZoneResult.Cost;

            DebitStock(actor, cfg.cost);
            b.TrainingKind = kind;
            b.TrainingTicksLeft = cfg.trainTicks;
            Emit("TrainingStarted", actor, b.Id, kind.ToString());
            return ZoneResult.Ok;
        }

        ZoneResult ExecuteStartResearch(FactionId actor, string techId)
        {
            var f = Faction(actor);
            if (!f.Research.CanStart(techId, out var def)) return ZoneResult.TechLocked;
            if (!HasFreeStock(actor, def.cost)) return ZoneResult.Cost;

            DebitStock(actor, def.cost);
            f.Research.Start(def.id);
            Emit("ResearchStarted", actor, 0, def.id);
            return ZoneResult.Ok;
        }

        ZoneResult ExecuteAttackUnit(FactionId actor, int[] unitIds, int targetEntityId)
        {
            // Explicitly forbid targeting civilians (product invariant).
            if (CivilianById(targetEntityId) != null) return ZoneResult.CivilianProtected;

            var target = FighterById(targetEntityId);
            if (target == null || target.State != UnitState.Active) return ZoneResult.Invalid;
            if (!Hostile(actor, target.Owner)) return ZoneResult.WrongOwner;
            if (VisibilityAt(actor, target.Cell) != VisibilityState.Visible) return ZoneResult.NotVisible;

            return ExecuteUnitOrder(actor, unitIds, UnitOrder.Attack, target.Cell, target.Id, null);
        }

        ZoneResult ExecuteAssignWorker(FactionId actor, int workerId, int resourceIndex)
        {
            var w = CivilianById(workerId);
            if (w == null || !w.CanWork) return ZoneResult.Invalid;
            if (w.Owner != actor) return ZoneResult.WrongOwner;
            if (resourceIndex!=-1 && !CanGather(resourceIndex)) return ZoneResult.Invalid;
            w.PreferredResource = resourceIndex;
            return ZoneResult.Ok;
        }

        ZoneResult ExecuteUnitOrder(FactionId actor, int[] unitIds, UnitOrder? order, int targetCell, int targetUnitId, FormationType? formation)
        {
            if (unitIds == null || unitIds.Length == 0) return ZoneResult.Invalid;

            var selected = new List<CombatUnit>(unitIds.Length);
            var seen = new HashSet<int>();
            foreach (int id in unitIds)
            {
                if (!seen.Add(id)) continue;
                var u = FighterById(id);
                if (u == null || u.State != UnitState.Active) return ZoneResult.Invalid;
                if (u.Owner != actor) return ZoneResult.WrongOwner;
                selected.Add(u);
            }
            if (selected.Count == 0) return ZoneResult.Invalid;
            selected.Sort((a, b) => a.Id.CompareTo(b.Id));

            int groupId = selected.Count > 1 ? nextGroupId++ : (order.HasValue ? nextGroupId++ : selected[0].GroupId);
            FormationType activeFormation = formation ?? selected[0].Formation;

            int anchor = targetCell >= 0 && targetCell < MapCells ? Lane(targetCell) : selected[0].AnchorCell;
            if (order == UnitOrder.Retreat)
            {
                var home = PrimaryStoreOf(actor);
                anchor = home != null ? DoorOf(home.Cell) : Lane(sectors[HomeSector(actor)].CenterCell);
            }

            for (int i = 0; i < selected.Count; i++)
            {
                var u = selected[i];
                u.GroupId = groupId;
                if (formation.HasValue) u.Formation = formation.Value;
                if (order.HasValue)
                {
                    u.Order = order.Value;
                    u.TargetUnitId = targetUnitId;
                    u.AnchorCell = anchor;
                }
                u.TargetCell = ComputeFormationSlot(anchor, u.Formation, i, selected.Count,MapHeight,Valley);
            }
            return ZoneResult.Ok;
        }

        public static int ComputeFormationSlot(int anchorCell, FormationType formation, int index, int count,int height=Height,ValleyLayout valley=null)
        {
            int ax = CellX(anchorCell);
            int az = CellZ(anchorCell);
            int dx = 0, dz = 0;
            if (count > 1)
            {
                int centered = index - count / 2;
                switch (formation)
                {
                    case FormationType.Line:
                        dx = 0;
                        dz = centered * 2;
                        break;
                    case FormationType.Wedge:
                        int rank = (index + 1) / 2;
                        int side = index == 0 ? 0 : (index % 2 == 1 ? -1 : 1);
                        dx = -rank * 2;
                        dz = side * rank * 2;
                        break;
                    case FormationType.Block:
                        int cols = Math.Max(2, (int)Math.Ceiling(Math.Sqrt(count)));
                        dx = -(index / cols) * 2;
                        dz = (index % cols - cols / 2) * 2;
                        break;
                    case FormationType.Defensive:
                        // Tight ring around anchor
                        int[] ox = { 0, 2, -2, 0, 0, 2, -2, 2, -2 };
                        int[] oz = { 0, 0, 0, 2, -2, 2, 2, -2, -2 };
                        dx = ox[index % ox.Length];
                        dz = oz[index % oz.Length];
                        break;
                }
            }
            int tx = Math.Max(0, Math.Min(Width - 1, ax + dx));
            int tz = Math.Max(0, Math.Min(height - 1, az + dz));
            return NearestLane(Id(tx, tz),height,valley);
        }

        public void Advance()=>Advance(-1);
        internal void Advance(int assistance,FrontRun leader=null)
        {
            if (Outcome != ZoneOutcome.Ongoing) return;
            Tick++;
            RecoverFood();
            if(Trails!=null && Tick%(30*Rules.tickHz)==0) Trails.Regrow();

            AdvanceCivilians(assistance);
            AdvanceProductionAndResearch();
            AdvanceFighters();
            RecomputeVisibility();
            if(IndividualCapture) AdvanceCaptures(leader);
            else EvaluateTerritoryCapture();
            EvaluateOutcome();
        }

        internal ZoneResult RequestSettlementResearch(FactionId owner,string techId)
        {
            if(Outcome!=ZoneOutcome.Victory || !IsHuman(owner)) return ZoneResult.Invalid;
            return ExecuteStartResearch(owner,techId);
        }

        internal void AdvancePeacefulSettlement(int assistance=-1)
        {
            if(Outcome!=ZoneOutcome.Victory) return;
            Tick++;
            RecoverFood();
            if(Trails!=null && Tick%(30*Rules.tickHz)==0) Trails.Regrow();
            AdvanceCivilians(assistance);
            AdvanceProductionAndResearch();
            RecomputeVisibility();
        }

        void WalkWorker(CivilianEntity c,bool ready)
        {
            if(!ready) return;
            c.Cell=StepAlongLanes(c.Owner,c.Cell,c.Target,c.Task==CivilianJob.Idle);
            if(Trails!=null && c.From!=c.Cell) c.TravelLeft=TravelTicks(c.From,c.Cell,Rules.workerStepTicks);
        }

        void AdvanceCivilians(int assistance)
        {
            if(Trails!=null) AdvanceFamilies();
            for (int i = 0; i < civilians.Count; i++)
            {
                var c = civilians[i];
                if (c.Task == CivilianJob.Exited) continue;
                bool ready=Tick%Rules.workerStepTicks==0;
                if(Trails!=null)
                {
                    if(c.TravelLeft>0) c.TravelLeft--;
                    ready=c.TravelLeft==0;
                }
                if(ready) c.From=c.Cell;

                if (c.Task == CivilianJob.Fleeing)
                {
                    if (c.Cell != c.Target)
                    {
                        WalkWorker(c,ready);
                    }
                    else
                    {
                        c.Task = CivilianJob.Exited;
                        Emit("CivilianFled", c.Owner, c.Id, "");
                    }
                    continue;
                }

                if(c.Task==CivilianJob.Pioneer && !Claimable(c.Owner,PioneerTarget(c.Owner)))
                {
                    EndPioneer(c,false);
                    continue;
                }
                if (c.Task == CivilianJob.Idle)
                {
                    if(c.CanWork) AssignCivilian(c);
                    if(Trails!=null && c.Task==CivilianJob.Idle) VisitVillage(c,ready);
                    continue;
                }

                if (c.Cell != c.Target)
                {
                    WalkWorker(c,ready);
                    continue;
                }

                if (c.From != c.Cell) continue;
                if (c.Timer > 0 && --c.Timer > 0) continue;

                var f = Faction(c.Owner);
                var store = PrimaryStoreOf(c.Owner);
                int door = store != null ? DoorOf(store.Cell) : c.Cell;

                switch (c.Task)
                {
                    case CivilianJob.Pioneer:
                        WorkBoundary(c,assistance);
                        break;
                    case CivilianJob.FetchMaterials:
                    case CivilianJob.SupplySite:
                    case CivilianJob.BuildSite:
                        WorkOnSite(c,assistance);
                        break;
                    case CivilianJob.Out:
                        c.Task = CivilianJob.Gather;
                        c.Timer = Rules.gatherTicks;
                        break;
                    case CivilianJob.Gather:
                        if (deposits.TryGetValue(c.TargetDepositCell, out var dep) && dep.Remaining > 0)
                        {
                            TakeResource(c,dep,Tick);
                            f.Research.RecordPracticalDiscovery("gather");
                            c.TargetDepositCell = -1;
                            c.Target = door;
                            c.Task = CivilianJob.Deliver;
                        }
                        else
                        {
                            if (dep != null && dep.ReservedByWorkerId == c.Id) dep.ReservedByWorkerId = -1;
                            f.Incoming[c.Item]--;
                            c.Item = -1;
                            c.TargetDepositCell = -1;
                            c.Task = CivilianJob.Idle;
                        }
                        break;
                    case CivilianJob.Collect:
                        var inputs=JobRecipe(c);
                        for (int r = 0; r < inputs.Length; r++)
                        {
                            f.Reserved[r] -= inputs[r];
                            f.Stock[r] -= inputs[r];
                            c.Bag[r] = inputs[r];
                        }
                        var shop = BuildingById(c.TargetBuildingId);
                        if (shop != null && shop.Owner == c.Owner)
                        {
                            c.Task = CivilianJob.Supply;
                            c.Target = DoorOf(shop.Cell);
                        }
                        else
                        {
                            // Refund to stock if workshop ownership changed before arrival
                            for (int r = 0; r < c.Bag.Length; r++) { f.Stock[r] += c.Bag[r]; c.Bag[r] = 0; }
                            f.Incoming[3]--;
                            c.Item = -1;
                            c.TargetBuildingId = -1;
                            c.Task = CivilianJob.Idle;
                        }
                        break;
                    case CivilianJob.Supply:
                        c.Task = CivilianJob.Craft;
                        c.Timer = c.Item==CastingJob ? Rules.Metalwork.castingTicks : Rules.workTicks;
                        break;
                    case CivilianJob.Craft:
                        for (int r = 0; r < c.Bag.Length; r++) f.Spent[r] += c.Bag[r];
                        Array.Clear(c.Bag, 0, c.Bag.Length);
                        c.Item = 3;
                        c.Bag[3] = 1;
                        f.ProducedTools++;
                        f.Research.RecordPracticalDiscovery("craft");
                        var doneShop = BuildingById(c.TargetBuildingId);
                        if (doneShop != null && doneShop.WorkerId == c.Id) doneShop.WorkerId = -1;
                        c.TargetBuildingId = -1;
                        c.Target = door;
                        c.Task = CivilianJob.Return;
                        break;
                    case CivilianJob.Deliver:
                    case CivilianJob.Return:
                        ResourceTransfer.Deliver(f, c);
                        break;
                }
            }
        }

        // Pin the recipe at reservation time, even if research completes mid-trip.
        // Existing saves use 4 for both a casting recipe and copper. The task disambiguates them.
        internal const int CastingJob = 4;
        int[] JobRecipe(CivilianEntity c) => c.Item==CastingJob ? Rules.Metalwork.recipe : Rules.recipeTool;

        void AssignCivilian(CivilianEntity c)
        {
            var f = Faction(c.Owner);
            var store = PrimaryStoreOf(c.Owner);
            if (store == null) return;
            if(Trails!=null && AssignSite(c,store)) return;
            if(Borders && AssignPioneer(c,store)) return;
            int cap = CapacityOf(c.Owner);

            // Try workshop crafting when tools are needed without starving raw materials for construction.
            bool toolPriority = f.Stock[3] + f.Incoming[3] < 4 || (f.Free(0) >= 5 && f.Free(1) >= 4);
            var metal = Rules.Metalwork;
            bool casting = metal!=null && f.Research.IsCompleted(metal.castingTech) && HasFreeStock(c.Owner,metal.recipe);
            var recipe = casting ? metal.recipe : Rules.recipeTool;
            if (c.PreferredResource < 0 && toolPriority && f.Stock[3] + f.Incoming[3] < cap && HasFreeStock(c.Owner, recipe))
            {
                for (int i = 0; i < buildings.Count; i++)
                {
                    var b = buildings[i];
                    if (b.Owner != c.Owner || b.Kind != BuildingKind.Workshop || b.UnderConstruction || b.WorkerId != -1) continue;
                    b.WorkerId = c.Id;
                    f.Incoming[3]++;
                    c.Item = casting ? CastingJob : -1;
                    for (int r = 0; r < recipe.Length; r++) f.Reserved[r] += recipe[r];
                    c.TargetBuildingId = b.Id;
                    c.Task = CivilianJob.Collect;
                    c.Target = DoorOf(store.Cell);
                    return;
                }
            }

            // Otherwise pick an accessible resource deposit inside owned sectors.
            int choices = NileSources ? 5 : 3;
            int startIdx = c.PreferredResource >= 0 ? 0 : (f.GatherCursor++ % choices);
            int attempts = c.PreferredResource >= 0 ? 1 : choices;
            for (int n = 0; n < attempts; n++)
            {
                int res = c.PreferredResource>=0 ? c.PreferredResource : GatherResource((startIdx+n)%choices);
                // Automatic workers replenish the initial buffer. Explicit orders may fill the store.
                if(res>=4 && c.PreferredResource<0 && f.Free(res)+f.Incoming[res]>=metal.initialMetals[res-4]) continue;
                if (f.Stock[res] + f.Incoming[res] >= cap) continue;

                ResourceDeposit best = null;
                int bestDist = int.MaxValue;
                foreach (var dep in deposits.Values)
                {
                    if (dep.ResourceIndex != res || dep.Remaining <= 0 || dep.ReservedByWorkerId != -1) continue;
                    if (OwnerAt(dep.Cell) != c.Owner) continue;
                    int d = Manhattan(c.Cell, dep.Cell);
                    if (d < bestDist || (d == bestDist && (best == null || dep.Cell < best.Cell)))
                    {
                        best = dep;
                        bestDist = d;
                    }
                }
                if (best != null)
                {
                    if (!ResourceTransfer.Reserve(f, c, best, cap)) continue;
                    c.Target = DoorOf(best.Cell);
                    c.Task = CivilianJob.Out;
                    return;
                }
            }
        }

        void AdvanceProductionAndResearch()
        {
            for (int i = 0; i < buildings.Count; i++)
            {
                var b = buildings[i];
                if (b.Kind == BuildingKind.Barracks && !b.UnderConstruction && b.TrainingTicksLeft > 0)
                {
                    b.TrainingTicksLeft--;
                    if (b.TrainingTicksLeft == 0)
                    {
                        var cfg = Rules.UnitFor(b.TrainingKind);
                        var unit = new CombatUnit(nextEntityId++, b.Owner, b.TrainingKind, DoorOf(b.Cell), cfg.maxHp, nextGroupId++);
                        fighters.Add(unit);
                        Emit("UnitTrained", b.Owner, unit.Id, b.TrainingKind.ToString());
                    }
                }
            }

            for (int fi = 0; fi < factions.Length; fi++)
            {
                string done = factions[fi].Research.AdvanceTick();
                if (!string.IsNullOrEmpty(done))
                    Emit("ResearchCompleted", factions[fi].Id, 0, done);
            }
        }

        void AdvanceFighters()
        {
            for (int i = 0; i < fighters.Count; i++)
            {
                var u = fighters[i];
                if (u.State == UnitState.Withdrawn) continue;

                var cfg = Rules.UnitFor(u.Kind);
                if (u.MoveTimer > 0) u.MoveTimer--;

                if (u.State == UnitState.Retreating || u.State == UnitState.Surrendered)
                {
                    if (u.MoveTimer == 0)
                    {
                        u.From = u.Cell;
                        if (u.Cell != u.TargetCell)
                        {
                            u.Cell = StepAlongLanes(u.Owner,u.Cell, u.TargetCell);
                            u.MoveTimer = TravelTicks(u.From,u.Cell,cfg.moveStepTicks);
                        }
                        else
                        {
                            u.State = UnitState.Withdrawn;
                            Emit("UnitWithdrawn", u.Owner, u.Id, "");
                        }
                    }
                    continue;
                }

                // Active combat unit: update attack cooldown and calm phase (Windup/Recovery/Ready).
                if (u.AttackCooldown > 0)
                {
                    u.AttackCooldown--;
                    int elapsedSinceHit = cfg.attackIntervalTicks - u.AttackCooldown;
                    u.Phase = elapsedSinceHit <= 2 ? CombatPhase.Recovery :
                              u.AttackCooldown <= 2 ? CombatPhase.Windup : CombatPhase.Ready;
                }
                else
                {
                    u.Phase = CombatPhase.Ready;
                }

                // Resolve target (never targets civilians!).
                CombatUnit enemy = null;
                if (u.Order != UnitOrder.Retreat)
                {
                    if (u.TargetUnitId > 0)
                    {
                        var explicitTarget = FighterById(u.TargetUnitId);
                        if (explicitTarget != null && explicitTarget.State == UnitState.Active &&
                            Hostile(u.Owner, explicitTarget.Owner) &&
                            VisibilityAt(u.Owner, explicitTarget.Cell) == VisibilityState.Visible)
                        {
                            enemy = explicitTarget;
                        }
                        else
                        {
                            u.TargetUnitId = -1;
                        }
                    }
                    if (enemy == null)
                    {
                        enemy = FindNearestVisibleEnemyFighter(u, u.Order == UnitOrder.Defend ? cfg.range + 2 : cfg.visionRange);
                    }
                }

                if (enemy != null)
                {
                    int dist = Manhattan(u.Cell, enemy.Cell);
                    if (dist <= cfg.range)
                    {
                        // In range: attack at exact configurable interval (e.g., 10 ticks = 1.0s).
                        if (u.AttackCooldown == 0)
                        {
                            ResolveAttack(u, enemy, cfg);
                        }
                        continue;
                    }
                    if (u.Order != UnitOrder.Defend && u.Order != UnitOrder.Retreat)
                    {
                        MoveUnitOneStep(u, Lane(enemy.Cell), cfg.moveStepTicks);
                        continue;
                    }
                }

                // Follow assigned move/defend/retreat destination.
                if (u.Cell != u.TargetCell)
                {
                    MoveUnitOneStep(u, u.TargetCell, cfg.moveStepTicks);
                }
                else
                {
                    u.From = u.Cell;
                    if (u.Order == UnitOrder.Move || u.Order == UnitOrder.Retreat)
                        u.Order = UnitOrder.Idle;
                }
            }
        }

        void MoveUnitOneStep(CombatUnit u, int destination, int stepTicks)
        {
            if (u.MoveTimer > 0) return;
            u.From = u.Cell;
            u.Cell = StepAlongLanes(u.Owner,u.Cell, destination);
            u.MoveTimer = TravelTicks(u.From,u.Cell,stepTicks);
        }

        void ResolveAttack(CombatUnit attacker, CombatUnit defender, UnitConfig attackerCfg)
        {
            var defCfg = Rules.UnitFor(defender.Kind);
            var atkForm = Rules.FormationFor(attacker.Formation);
            var defForm = Rules.FormationFor(defender.Formation);
            var atkRes = Faction(attacker.Owner).Research;
            var defRes = Faction(defender.Owner).Research;

            int counter = (attacker.Kind == UnitKind.Melee && defender.Kind == UnitKind.Ranged) ? attackerCfg.counterBonus : 0;
            int rawAttack = attackerCfg.attack + atkForm.attackBonus + atkRes.TotalAttackBonus() + counter;
            int totalDefense = defCfg.defense + defForm.defenseBonus + defRes.TotalDefenseBonus();
            int damage = Math.Max(2, rawAttack - totalDefense);

            defender.Hp = Math.Max(0, defender.Hp - damage);
            attacker.AttackCooldown = Math.Max(1, attackerCfg.attackIntervalTicks);
            attacker.LastAttackTick = Tick;
            attacker.TotalAttacks++;
            attacker.Phase = CombatPhase.Recovery;
            atkRes.RecordPracticalDiscovery("combat");

            Emit("CombatHit", attacker.Owner, defender.Id, $"{damage}");

            if (defender.Hp == 0)
            {
                // Calm, non-gory defeat: friendly withdrawal to map edge (D03c).
                defender.State = UnitState.Retreating;
                defender.TargetUnitId = -1;
                defender.TargetCell = NearestEdgeCell(defender.Cell,MapHeight,Valley);
                defender.Order = UnitOrder.Retreat;
                Emit("UnitDefeated", defender.Owner, defender.Id, "");
            }
        }

        CombatUnit FindNearestVisibleEnemyFighter(CombatUnit unit, int maxRange)
        {
            CombatUnit best = null;
            int bestDist = int.MaxValue;
            for (int i = 0; i < fighters.Count; i++)
            {
                var other = fighters[i];
                if (!Hostile(unit.Owner, other.Owner) || other.State != UnitState.Active) continue;
                if (VisibilityAt(unit.Owner, other.Cell) != VisibilityState.Visible) continue;
                int d = Manhattan(unit.Cell, other.Cell);
                if (d <= maxRange && (d < bestDist || (d == bestDist && (best == null || other.Id < best.Id))))
                {
                    best = other;
                    bestDist = d;
                }
            }
            return best;
        }

        int StepAlongLanes(FactionId owner,int cell,int target,bool local=false)
        {
            if (cell == target) return cell;
            if(Rules.RiverCrossing)
            {
                int next=RiverStep(owner,cell,target,local);
                Trails.Walk(CellX(cell)*FrontRun.Spacing,CellZ(cell)*FrontRun.Spacing,
                    CellX(next)*FrontRun.Spacing,CellZ(next)*FrontRun.Spacing);
                return next;
            }
            int x = CellX(cell), z = CellZ(cell);
            int tx = CellX(target), tz = CellZ(target);
            if (z == tz) return Id(x + Math.Sign(tx - x), z);
            if (x % 2 == 1) return Id(x + (x <= tx ? 1 : -1), z);
            return Id(x, z + Math.Sign(tz - z));
        }

        void RecomputeVisibility()
        {
            for (int fi = 0; fi < factions.Length; fi++)
            {
                var grid = visibility[fi];
                for (int c = 0; c < MapCells; c++)
                    if (grid[c] == VisibilityState.Visible) grid[c] = VisibilityState.Explored;
            }

            for (int i = 0; i < buildings.Count; i++)
            {
                var b = buildings[i];
                if (b.Owner == FactionId.None || b.UnderConstruction) continue;
                RevealAround(b.Owner, b.Cell, Rules.buildingVision);
            }
            for (int i = 0; i < civilians.Count; i++)
            {
                var c = civilians[i];
                if (!c.IsActive) continue;
                RevealAround(c.Owner, c.Cell, Rules.workerVision);
            }
            for (int i = 0; i < fighters.Count; i++)
            {
                var u = fighters[i];
                if (u.State != UnitState.Active) continue;
                RevealAround(u.Owner, u.Cell, Rules.UnitFor(u.Kind).visionRange);
            }

            if (observerCell >= 0) RevealAround(FactionId.Player, observerCell, Rules.buildingVision);
            Trails?.Observe(visibility[(int)FactionId.Player]);

            // Readable warning event when enemy combat units first enter player vision.
            if (!EnemySightingAlerted)
            {
                for (int i = 0; i < fighters.Count; i++)
                {
                    var u = fighters[i];
                    if (Hostile(FactionId.Player,u.Owner) && u.State == UnitState.Active &&
                        VisibilityAt(FactionId.Player, u.Cell) == VisibilityState.Visible)
                    {
                        EnemySightingAlerted = true;
                        Emit("EnemySpotted", FactionId.Player, u.Id, "");
                        break;
                    }
                }
            }
        }

        void RevealAround(FactionId owner, int centerCell, int radius)
        {
            var grid = visibility[(int)owner];
            int cx = CellX(centerCell), cz = CellZ(centerCell);
            int minX = Math.Max(0, cx - radius), maxX = Math.Min(Width - 1, cx + radius);
            int minZ = Math.Max(0, cz - radius), maxZ = Math.Min(MapHeight - 1, cz + radius);
            for (int z = minZ; z <= maxZ; z++)
            {
                int dz = Math.Abs(z - cz);
                for (int x = minX; x <= maxX; x++)
                    if (Math.Abs(x - cx) + dz <= radius)
                        grid[Id(x, z)] = VisibilityState.Visible;
            }
        }

        void EvaluateTerritoryCapture()
        {
            // D03a: Sector changes ownership atomically if attacker holds a fighter or MilitaryOutpost
            // in an enemy sector and zero active defending fighters remain in that sector.
            for (int s = 0; s < sectors.Length; s++)
            {
                var sec = sectors[s];
                if(Borders)
                {
                    // PC-17 keeps sector combat until PC-18. Change only the captured footprints.
                    foreach(var side in factions)
                    {
                        if(ActiveFightersInSector(side.Id,s)>0) continue;
                        var attackerId=Other(side.Id);
                        if(ActiveFightersInSector(attackerId,s)==0) continue;
                        if(buildings.Exists(b=>b.Owner==side.Id && b.SectorId==s)) CaptureSector(s,attackerId,side.Id);
                    }
                    continue;
                }
                var defender = sec.Controller;
                if (defender == FactionId.None) continue;
                if (ActiveFightersInSector(defender, s) > 0) continue;
                foreach (var attacker in factions)
                    if (Hostile(defender, attacker.Id) && (ActiveFightersInSector(attacker.Id, s) > 0 ||
                        HasMilitaryOutpostInSector(attacker.Id, s)))
                    {
                        CaptureSector(s, attacker.Id);
                        break;
                    }
            }
        }

        void CaptureSector(int sectorId, FactionId newOwner,FactionId defender=FactionId.None)
        {
            var sec = sectors[sectorId];
            var oldOwner = Borders?defender:sec.Controller;
            if (oldOwner == newOwner) return;
            // A captured reservation follows its building. Only completion opens the sector.
            if(sec.PendingOutpost==null && (!Borders || sec.Owner==oldOwner)) sec.Owner = newOwner;

            var oldFaction = oldOwner != FactionId.None ? Faction(oldOwner) : null;
            var newFaction = Faction(newOwner);

            // Atomic transfer of ALL buildings in sector (kept intact per D03c).
            for (int i = 0; i < buildings.Count; i++)
            {
                var b = buildings[i];
                if (b.SectorId != sectorId || b.Owner != oldOwner) continue;

                // Clean up in-progress work or training without corrupting inventories.
                if (b.WorkerId != -1)
                {
                    var w = CivilianById(b.WorkerId);
                    if (w != null && w.Owner == oldOwner) SendCivilianFleeing(w);
                    b.WorkerId = -1;
                }
                b.TrainingTicksLeft = 0;
                if(b.UnderConstruction) TransferSite(b);
                b.NextResidentTick=0;
                b.PlacesLeft=0;
                b.Owner = newOwner;
                if(Borders) Mark(newOwner,b.Cell);
                newFaction.BuildingsCaptured++;
            }

            // Opposing civilians in captured sector flee peacefully to map edge (D03c).
            if (oldFaction != null)
            {
                for (int i = 0; i < civilians.Count; i++)
                {
                    var c = civilians[i];
                    if (c.Owner != oldOwner || !c.IsActive) continue;
                    if(c.Dependent && (BuildingById(c.HomeId)?.Owner!=oldOwner ||
                       BuildingById(c.ReservedHomeId)?.Owner!=oldOwner)) { SendCivilianFleeing(c); continue; }
                    if(c.HomeId!=0 && BuildingById(c.HomeId)?.Owner!=oldOwner) c.HomeId=0;
                    if (SectorAt(c.Cell) == sectorId || (c.TargetBuildingId != -1 && BuildingById(c.TargetBuildingId)?.Owner == newOwner))
                        SendCivilianFleeing(c);
                }
            }

            if(Trails!=null && oldFaction!=null)
            {
                RehouseChildren(oldOwner);
                RedirectBuilders();
            }
            Emit("SectorCaptured", newOwner, sectorId, $"{oldOwner}->{newOwner}");
        }

        void ReleaseCivilianJobForFlee(CivilianEntity c)
        {
            var f = Faction(c.Owner);
            if(c.Task==CivilianJob.Pioneer) EndPioneer(c,true);
            else if(c.Task==CivilianJob.SupplySite)
            {
                var site=BuildingById(c.TargetBuildingId);
                site.ConstructionState=ConstructionState.NeedsStock;
                for(int r=0;r<c.Bag.Length;r++) { f.FledCargo[r]+=c.Bag[r]; c.Bag[r]=0; }
            }
            else if (c.Task == CivilianJob.Collect)
            {
                var recipe=JobRecipe(c);
                for (int r = 0; r < recipe.Length; r++) f.Reserved[r] -= recipe[r];
                f.Incoming[3]--;
            }
            else if (c.Task == CivilianJob.Supply || c.Task == CivilianJob.Craft || c.Task == CivilianJob.Return)
            {
                f.Incoming[3]--;
                for (int r = 0; r < c.Bag.Length; r++) { f.FledCargo[r] += c.Bag[r]; c.Bag[r] = 0; }
            }
            else if (c.Task == CivilianJob.Out || c.Task == CivilianJob.Gather || c.Task == CivilianJob.Deliver)
            {
                if (c.TargetDepositCell >= 0 && deposits.TryGetValue(c.TargetDepositCell, out var dep) && dep.ReservedByWorkerId == c.Id)
                    dep.ReservedByWorkerId = -1;
                if (c.Item >= 0) f.Incoming[c.Item]--;
                for (int r = 0; r < c.Bag.Length; r++) { f.FledCargo[r] += c.Bag[r]; c.Bag[r] = 0; }
            }

            if (c.TargetBuildingId != -1)
            {
                var b = BuildingById(c.TargetBuildingId);
                if (b != null && b.WorkerId == c.Id) b.WorkerId = -1;
            }
            c.FoodCargo=0;
            c.TargetBuildingId = -1;
            c.TargetDepositCell = -1;
            c.Item = -1;
            c.Timer = 0;
        }

        void SendCivilianFleeing(CivilianEntity c)
        {
            if (!c.IsActive) return;
            ReleaseCivilianJobForFlee(c);
            c.Task = CivilianJob.Fleeing;
            c.HomeId=c.ReservedHomeId=0;
            c.Target = NearestEdgeCell(c.Cell,MapHeight,Valley);
        }

        bool HasHqOrMilitaryBuilding(FactionId owner)
        {
            for (int i = 0; i < buildings.Count; i++)
            {
                var b = buildings[i];
                if (b.Owner != owner || b.UnderConstruction) continue;
                if (b.Kind == BuildingKind.Store || b.Kind == BuildingKind.MilitaryOutpost || b.Kind == BuildingKind.Barracks)
                    return true;
            }
            return false;
        }

        void EvaluateOutcome()
        {
            if (Outcome != ZoneOutcome.Ongoing) return;
            if (factions.Length > 2) { EvaluateTeams(); return; }

            bool enemyDefeated = ActiveFighterCount(FactionId.Enemy) == 0 && !HasHqOrMilitaryBuilding(FactionId.Enemy);
            bool playerDefeated = ActiveFighterCount(FactionId.Player) == 0 && !HasHqOrMilitaryBuilding(FactionId.Player);

            if (!enemyDefeated && !playerDefeated) return;
            if(IndividualCapture)
            {
                if(playerDefeated) enemyDefeated=false;
                else
                {
                    if(!EnemyBroken) BreakEnemy();
                    if(buildings.Exists(b=>b.Owner==FactionId.Enemy)) return;
                }
            }

            FactionId winner = enemyDefeated ? FactionId.Player : FactionId.Enemy;
            FactionId loser = Other(winner);

            // Capture all remaining sectors/buildings of defeated faction, flee civilians, surrender any stragglers.
            for (int s = 0; !IndividualCapture && s < sectors.Length; s++)
                if (Borders)
                {
                    if(buildings.Exists(b=>b.SectorId==s && b.Owner==loser)) CaptureSector(s,winner,loser);
                }
                else if (sectors[s].Controller == loser) CaptureSector(s, winner);

            for (int i = 0; i < civilians.Count; i++)
                if (civilians[i].Owner == loser && civilians[i].IsActive) SendCivilianFleeing(civilians[i]);

            for (int i = 0; i < fighters.Count; i++)
            {
                var u = fighters[i];
                if (u.Owner == loser && u.State == UnitState.Active)
                {
                    u.State = UnitState.Surrendered;
                    u.TargetCell = NearestEdgeCell(u.Cell,MapHeight,Valley);
                    u.TargetUnitId = -1;
                }
            }

            Outcome = winner == FactionId.Player ? ZoneOutcome.Victory : ZoneOutcome.Defeat;
            OutcomeTick = Tick;
            OutcomeTriggeredCount++;
            Emit("ZoneEnded", winner, (int)Outcome, Outcome.ToString());
        }

        public AiObservation GetAiObservation(FactionId faction)
        {
            var f = Faction(faction);
            var obs = new AiObservation
            {
                Tick = Tick,
                Faction = faction,
                Stock = (int[])f.Stock.Clone(),
                FreeStock = new[] { f.Free(0), f.Free(1), f.Free(2), f.Free(3) },
                Capacity = CapacityOf(faction),
                ActiveCivilians = ActiveCivilianCount(faction),
                ActiveFighters = ActiveFighterCount(faction),
                TrainingFighters = TrainingFighterCount(faction),
                ActiveTechId = f.Research.ActiveTechId
            };

            for (int s = 0; s < sectors.Length; s++)
            {
                if (Borders?OwnsLand(faction,sectors[s]):sectors[s].Owner == faction) obs.OwnedSectors.Add(s);
                else if (sectors[s].Owner == FactionId.None && IsAdjacentToOwnedSector(faction, s) &&
                    (sectors[s].PendingOutpost==null || (sectors[s].Controller!=faction &&
                    VisibilityAt(faction,sectors[s].PendingOutpost.Cell)!=VisibilityState.Visible)))
                    obs.AdjacentNeutralSectors.Add(s);
                else if (Hostile(faction,sectors[s].Owner) && IsAdjacentToOwnedSector(faction, s))
                    obs.AdjacentEnemySectors.Add(s);

                if (VisibilityAt(faction, sectors[s].CenterCell) == VisibilityState.Unexplored)
                    obs.UnexploredSectorCenters.Add(sectors[s].CenterCell);
                else if (!IndividualCapture && Hostile(faction,sectors[s].Owner))
                    obs.KnownEnemySectorCenters.Add(sectors[s].CenterCell);
            }

            for (int i = 0; i < buildings.Count; i++)
            {
                var b = buildings[i];
                if (b.Owner == faction) obs.OwnBuildings.Add(b);
                else if (Hostile(faction,b.Owner) && VisibilityAt(faction, b.Cell) == VisibilityState.Visible)
                    obs.VisibleEnemyBuildings.Add(b);
            }

            for (int i = 0; i < fighters.Count; i++)
            {
                var u = fighters[i];
                if (u.State != UnitState.Active) continue;
                if (u.Owner == faction) obs.OwnFighters.Add(u);
                else if (Hostile(faction,u.Owner) && VisibilityAt(faction, u.Cell) == VisibilityState.Visible)
                    obs.VisibleEnemyFighters.Add(u);
            }

            return obs;
        }

        void Emit(string kind, FactionId faction, int value, string detail)
        {
            events.Add(new ZoneEvent { Tick = Tick, Kind = kind, Faction = faction, Value = value, Detail = detail });
        }

        public ulong ComputeStateHash()
        {
            ulong h = 14695981039346656037UL;
            void Mix(long v) { h ^= (ulong)v; h *= 1099511628211UL; }
            Mix(Tick);
            Mix((long)Outcome);
            Mix((long)rng.State);
            if(Trails!=null)
            {
                if(Valley.Key!=0) { Mix(ValleyLayout.Version); Mix(Valley.Key); Mix(Valley.Attempt); }
                if(Valley.Highland) Mix(19);
                if(IndividualCapture) Mix(EnemyBroken?2:1);
                if(Borders)
                {
                    foreach(byte tile in land) Mix(tile);
                    foreach(var order in orders)
                    { Mix(order.cell); Mix(order.step); Mix(order.left); Mix(order.worker); Mix(order.work); }
                }
                Mix(Trails.Fingerprint());
                for(int cell=0;cell<MapCells;cell++)
                    if(deposits.TryGetValue(cell,out var d) && d.ResourceIndex==2)
                    { Mix(cell); Mix(d.Remaining); Mix(d.LastHarvest); Mix(d.ReservedByWorkerId); }
            }
            for (int i = 0; i < sectors.Length; i++) Mix((long)sectors[i].Owner);
            for (int fi = 0; fi < factions.Length; fi++)
            {
                var f = factions[fi];
                for (int r = 0; r < f.Stock.Length; r++) { Mix(f.Stock[r]); Mix(f.Reserved[r]); Mix(f.Incoming[r]); }
                if(Trails!=null) { Mix(f.Fish); Mix(f.Meat); }
                Mix(f.ProducedTools);
                Mix(f.Research.CompletedCount);
            }
            for (int i = 0; i < buildings.Count; i++)
            {
                var b = buildings[i];
                if(IndividualCapture) { Mix(b.CaptureWork); Mix(b.Captured?1:0); }
                Mix(b.Id); Mix((long)b.Owner); Mix((long)b.Kind); Mix(b.Cell); Mix(b.TrainingTicksLeft);
                if(Trails!=null)
                {
                    Mix((int)b.HeldFood); Mix(b.NextResidentTick); Mix(b.PlacesLeft);
                    Mix((int)b.ConstructionState); Mix(b.BuildWork); Mix(b.WorkerId);
                }
            }
            for (int i = 0; i < civilians.Count; i++)
            {
                var c = civilians[i];
                Mix(c.Id); Mix(c.Cell); Mix((long)c.Task); Mix(c.Target);
                if(Trails!=null)
                {
                    Mix(c.TravelLeft); Mix(c.HomeId); Mix(c.PartnerId); Mix(c.PairedAt);
                    Mix((int)c.FoodCargo); Mix(c.TargetBuildingId);
                    foreach(int amount in c.Bag) Mix(amount);
                    Mix(c.ParentA); Mix(c.ParentB); Mix(c.BornAt); Mix(c.Dependent?1:0); Mix(c.ReservedHomeId);
                }
            }
            for (int i = 0; i < fighters.Count; i++)
            {
                var u = fighters[i];
                Mix(u.Id); Mix(u.Cell); Mix(u.Hp); Mix((long)u.State); Mix((long)u.Order); Mix(u.AttackCooldown);
                if(Trails!=null) Mix(u.MoveTimer);
            }
            return h;
        }
    }
}
