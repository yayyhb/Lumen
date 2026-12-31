using System;
using System.Text;
using Lumen.Progression;

namespace Lumen.Simulation
{
    public enum FactionId { None = -1, Player = 0, Enemy = 1, Slot2, Slot3, Slot4, Slot5, Slot6, Slot7 }
    public enum DifficultyLevel { Relaxed = 0, Normal = 1, Challenging = 2, Master = 3 }
    public enum AiPersonality { Expansionist = 0, Defensive = 1, Economic = 2, Tactician = 3 }
    public enum FormationType { Line = 0, Wedge = 1, Block = 2, Defensive = 3 }
    public enum UnitKind { Melee = 0, Ranged = 1 }
    public enum BuildingKind { None = 0, Store = 1, Workshop = 2, Home = 3, CivilOutpost = 4, MilitaryOutpost = 5, Barracks = 6 }
    public enum VisibilityState { Unexplored = 0, Explored = 1, Visible = 2 }
    public enum ZoneOutcome { Ongoing = 0, Victory = 1, Defeat = 2 }

    public enum ZoneCommandKind
    {
        Build,
        TrainUnit,
        StartResearch,
        MoveUnits,
        AttackUnit,
        DefendPosition,
        RetreatUnits,
        SetFormation,
        AssignWorker
    }

    public enum ZoneResult
    {
        Ok,
        Invalid,
        WrongOwner,
        BadSite,
        WrongTerritory,
        Occupied,
        Cost,
        Limit,
        TechLocked,
        CivilianProtected,
        NotVisible,
        ZoneEnded
    }

    [Serializable]
    public sealed class UnitConfig
    {
        public string id = "";
        public int kind;
        public int[] cost = new int[4];
        public int maxHp = 100;
        public int attack = 14;
        public int defense = 4;
        public int range = 1;
        public int moveStepTicks = 4;
        public int attackIntervalTicks = 10; // 1.0s at 10 Hz (configurable)
        public int visionRange = 5;
        public int counterBonus = 4;
        public int trainTicks = 25;
    }

    [Serializable]
    public sealed class FormationConfig
    {
        public int type;
        public string id = "";
        public int attackBonus;
        public int defenseBonus;
    }

    [Serializable]
    public sealed class AiDifficultyConfig
    {
        public int level;
        public string id = "";
        public int planIntervalTicks = 20;
        public int targetWorkers = 5;
        public int targetArmy = 3;
        public int attackThreshold = 3;
    }

    [Serializable]
    public sealed class MetalworkProfile
    {
        public int[] initialMetals, recipe;
        public int castingTicks;
        public string castingTech;
        public string hintDe, hintEn;
        public string[] namesDe, namesEn;
        public TechDefinition[] techs;

        public void Validate()
        {
            if(initialMetals==null || initialMetals.Length!=2 || Array.Exists(initialMetals,n=>n<=0) ||
               recipe==null || recipe.Length!=6 || Array.Exists(recipe,n=>n<0) || recipe[4]==0 || recipe[5]==0 ||
               castingTicks<1 || techs==null || techs.Length!=4 || namesDe?.Length!=4 || namesEn?.Length!=4 ||
               Array.Exists(namesDe,string.IsNullOrWhiteSpace) || Array.Exists(namesEn,string.IsNullOrWhiteSpace) ||
               !new ResearchGraph(techs).TryGet(castingTech,out _))
                throw new ArgumentException("Invalid metalworking profile.");
        }
    }

    [Serializable]
    public sealed class ZoneRules
    {
        public MetalworkProfile Metalwork { get; set; }
        public bool RiverCrossing { get; set; }
        public bool Highland { get; set; }
        public string EpochId { get; set; } = "epoch_stone";
        public string contentVersion = "0.2.0-m2-draft";
        public string status = "ENTWURF";
        public int tickHz = 10;
        public int attackIntervalTicks = 10;
        public int gatherTicks = 12;
        public int workTicks = 25;
        public int workerStepTicks = 4;
        public int baseCapacity = 24;
        public int initialPeople = 3;
        public int perHome = 2;
        public int populationLimit = 10;
        public int fighterLimit = 12;
        public int buildingVision = 5;
        public int workerVision = 3;
        public int[] startStock = { 8, 6, 4, 1 };
        public int[] depositAmounts = { 40, 32, 24 };
        public int[] recipeTool = { 1, 1, 0, 0 };
        public int[] workshopCost = { 3, 2, 0, 0 };
        public int[] homeCost = { 2, 1, 1, 1 };
        public int[] civilOutpostCost = { 3, 2, 0, 0 };
        public int[] militaryOutpostCost = { 3, 3, 0, 1 };
        public int[] barracksCost = { 4, 3, 0, 1 };
        public UnitConfig[] units = Array.Empty<UnitConfig>();
        public FormationConfig[] formations = Array.Empty<FormationConfig>();
        public TechDefinition[] techs = Array.Empty<TechDefinition>();
        public AiDifficultyConfig[] difficulties = Array.Empty<AiDifficultyConfig>();

        public float TickDuration => 1f / tickHz;

        public int[] BuildingCost(BuildingKind kind)
        {
            switch (kind)
            {
                case BuildingKind.Workshop: return workshopCost;
                case BuildingKind.Home: return homeCost;
                case BuildingKind.CivilOutpost: return civilOutpostCost;
                case BuildingKind.MilitaryOutpost: return militaryOutpostCost;
                case BuildingKind.Barracks: return barracksCost;
                default: return null;
            }
        }

        public UnitConfig UnitFor(UnitKind kind)
        {
            foreach (var u in units)
                if (u.kind == (int)kind) return u;
            throw new ArgumentException($"Missing unit config for {kind}");
        }

        public FormationConfig FormationFor(FormationType type)
        {
            foreach (var f in formations)
                if (f.type == (int)type) return f;
            throw new ArgumentException($"Missing formation config for {type}");
        }

        public AiDifficultyConfig DifficultyFor(DifficultyLevel level)
        {
            foreach (var d in difficulties)
                if (d.level == (int)level) return d;
            throw new ArgumentException($"Missing difficulty config for {level}");
        }

        public void Validate()
        {
            if (tickHz < 1 || tickHz > 60) throw new ArgumentException("Invalid tickHz");
            if (attackIntervalTicks < 1 || gatherTicks < 1 || workTicks < 1 || workerStepTicks < 1)
                throw new ArgumentException("Invalid timing ticks");
            if (baseCapacity < 1 || initialPeople < 1 || perHome < 1 || populationLimit < initialPeople || fighterLimit < 1)
                throw new ArgumentException("Invalid population or capacity limits");
            foreach (var arr in new[] { startStock, recipeTool, workshopCost, homeCost, civilOutpostCost, militaryOutpostCost, barracksCost })
            {
                if (arr == null || arr.Length != 4 || Array.Exists(arr, v => v < 0))
                    throw new ArgumentException("Invalid resource array");
            }
            if (depositAmounts == null || depositAmounts.Length != 3 || Array.Exists(depositAmounts, v => v <= 0))
                throw new ArgumentException("Invalid deposits");
            if (recipeTool[0] < 1 || recipeTool[1] < 1 || recipeTool[3] != 0)
                throw new ArgumentException("Invalid tool recipe");

            if (units == null || units.Length < 2) throw new ArgumentException("Expected Melee and Ranged unit configs");
            foreach (var u in units)
            {
                if (u == null || string.IsNullOrWhiteSpace(u.id) || u.cost == null || u.cost.Length != 4 ||
                    Array.Exists(u.cost, v => v < 0) || u.maxHp < 1 || u.attack < 1 || u.defense < 0 ||
                    u.range < 1 || u.moveStepTicks < 1 || u.attackIntervalTicks < 1 || u.visionRange < 1 || u.trainTicks < 1)
                    throw new ArgumentException($"Invalid unit config: {u?.id}");
            }
            _ = UnitFor(UnitKind.Melee);
            _ = UnitFor(UnitKind.Ranged);

            if (formations == null || formations.Length < 4) throw new ArgumentException("Expected 4 formation configs");
            foreach (FormationType ft in Enum.GetValues(typeof(FormationType)))
                _ = FormationFor(ft);

            if (difficulties == null || difficulties.Length < 4) throw new ArgumentException("Expected 4 AI difficulty configs");
            foreach (DifficultyLevel dl in Enum.GetValues(typeof(DifficultyLevel)))
            {
                var d = DifficultyFor(dl);
                if (d.planIntervalTicks < 1 || d.targetWorkers < 1 || d.targetArmy < 1 || d.attackThreshold < 1)
                    throw new ArgumentException($"Invalid difficulty config: {d.id}");
            }

            // Validates tech IDs, costs, prerequisite references, and acyclicity.
            _ = new ResearchGraph(techs);
        }

        public string ComputeContentHash()
        {
            Validate();
            var sb = new StringBuilder(512);
            sb.Append(contentVersion).Append('|').Append(tickHz).Append('|').Append(attackIntervalTicks).Append('|');
            AppendArr(sb, startStock);
            if(Metalwork!=null)
            {
                AppendArr(sb,Metalwork.initialMetals);
                AppendArr(sb,Metalwork.recipe);
                AppendArr(sb,depositAmounts);
                sb.Append(Metalwork.castingTicks).Append('|').Append(Metalwork.castingTech);
            }
            AppendArr(sb, workshopCost);
            AppendArr(sb, homeCost);
            AppendArr(sb, civilOutpostCost);
            AppendArr(sb, militaryOutpostCost);
            AppendArr(sb, barracksCost);
            var graph = new ResearchGraph(techs);
            foreach (var t in graph.All)
            {
                sb.Append(t.id).Append(':').Append(t.isKeyTech ? 'K' : 'O').Append(':').Append(t.researchTicks).Append(':');
                AppendArr(sb, t.cost);
            }
            foreach (var u in units)
                sb.Append(u.id).Append(':').Append(u.maxHp).Append(':').Append(u.attack).Append(':').Append(u.attackIntervalTicks).Append(';');
            // Stable FNV-1a 64-bit hash (deterministic across runtimes & platforms)
            ulong hash = 14695981039346656037UL;
            for (int i = 0; i < sb.Length; i++)
            {
                hash ^= sb[i];
                hash *= 1099511628211UL;
            }
            return hash.ToString("X16");
        }

        static void AppendArr(StringBuilder sb, int[] a)
        {
            for (int i = 0; i < a.Length; i++) sb.Append(a[i]).Append(',');
            sb.Append(';');
        }
    }

    public struct DeterministicRng
    {
        public ulong State { get; private set; }
        public DeterministicRng(ulong seed) => State = seed == 0 ? 0x9E3779B97F4A7C15UL : seed;

        public uint NextUInt()
        {
            ulong x = State;
            x ^= x << 13;
            x ^= x >> 7;
            x ^= x << 17;
            State = x;
            return (uint)(x >> 32);
        }

        public int NextInt(int maxExclusive) => maxExclusive <= 1 ? 0 : (int)(NextUInt() % (uint)maxExclusive);
    }
}
