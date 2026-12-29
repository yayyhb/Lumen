using System;
using System.Collections.Generic;

namespace Lumen.Progression
{
    [Serializable]
    public sealed class TechDefinition
    {
        public string id = "";
        public bool isKeyTech;
        public string[] prerequisites = Array.Empty<string>();
        public int[] cost = new int[4];
        public int researchTicks = 60;
        public string discoveryTrigger = ""; // gather | craft | build | combat
        public int discoveryBonusTicks = 10;
        public int capacityBonus;
        public int attackBonus;
        public int defenseBonus;
        public bool unlocksRanged;
        public bool unlocksMilitaryOutpost;
    }

    public sealed class ResearchGraph
    {
        readonly Dictionary<string, TechDefinition> byId = new Dictionary<string, TechDefinition>(StringComparer.Ordinal);
        readonly List<TechDefinition> ordered = new List<TechDefinition>();

        public IReadOnlyList<TechDefinition> All => ordered;

        public ResearchGraph(TechDefinition[] definitions)
        {
            if (definitions == null || definitions.Length == 0)
                throw new ArgumentException("Research graph requires at least one technology.");

            foreach (var def in definitions)
            {
                if (def == null || string.IsNullOrWhiteSpace(def.id))
                    throw new ArgumentException("Tech id must not be empty.");
                if (byId.ContainsKey(def.id))
                    throw new ArgumentException($"Duplicate tech id: {def.id}");
                if (def.cost == null || def.cost.Length != 4 || Array.Exists(def.cost, v => v < 0))
                    throw new ArgumentException($"Invalid cost for tech: {def.id}");
                if (def.researchTicks < 1 || def.discoveryBonusTicks < 0)
                    throw new ArgumentException($"Invalid ticks for tech: {def.id}");
                byId.Add(def.id, def);
                ordered.Add(def);
            }

            ordered.Sort((a, b) => string.CompareOrdinal(a.id, b.id));

            // Validate prerequisite references exist.
            foreach (var def in ordered)
            {
                if (def.prerequisites == null) continue;
                foreach (var pre in def.prerequisites)
                {
                    if (string.IsNullOrWhiteSpace(pre) || !byId.ContainsKey(pre))
                        throw new ArgumentException($"Unknown prerequisite '{pre}' on tech '{def.id}'.");
                }
            }

            // Detect cycles via 3-color DFS (0 = unvisited, 1 = visiting, 2 = visited).
            var state = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var def in ordered)
                DetectCycle(def.id, state);
        }

        void DetectCycle(string id, Dictionary<string, int> state)
        {
            if (state.TryGetValue(id, out int s))
            {
                if (s == 1) throw new ArgumentException($"Cycle detected in research graph at '{id}'.");
                return;
            }
            state[id] = 1;
            var def = byId[id];
            if (def.prerequisites != null)
            {
                foreach (var pre in def.prerequisites)
                    DetectCycle(pre, state);
            }
            state[id] = 2;
        }

        public bool TryGet(string id, out TechDefinition def) => byId.TryGetValue(id ?? "", out def);
    }

    [Serializable]
    public sealed class FactionResearchDto
    {
        public string activeTechId = "";
        public int activeProgressTicks;
        public int activeRequiredTicks;
        public string[] completedTechIds = Array.Empty<string>();
        public string[] discoveryKeys = Array.Empty<string>();
        public int[] discoveryValues = Array.Empty<int>();
    }

    public sealed class FactionResearch
    {
        readonly ResearchGraph graph;
        readonly HashSet<string> completed = new HashSet<string>(StringComparer.Ordinal);
        readonly Dictionary<string, int> discoveryCredits = new Dictionary<string, int>(StringComparer.Ordinal);

        public string ActiveTechId { get; private set; } = "";
        public int ActiveProgressTicks { get; private set; }
        public int ActiveRequiredTicks { get; private set; }

        public FactionResearch(ResearchGraph graph)
        {
            this.graph = graph ?? throw new ArgumentNullException(nameof(graph));
        }

        public bool IsCompleted(string techId) => completed.Contains(techId ?? "");
        public int CompletedCount => completed.Count;

        public int DiscoveryCredit(string techId) =>
            discoveryCredits.TryGetValue(techId ?? "", out int v) ? v : 0;

        public bool PrerequisitesMet(string techId)
        {
            if (!graph.TryGet(techId, out var def)) return false;
            if (def.prerequisites == null) return true;
            foreach (var pre in def.prerequisites)
                if (!completed.Contains(pre)) return false;
            return true;
        }

        public bool CanStart(string techId, out TechDefinition def)
        {
            def = null;
            if (!string.IsNullOrEmpty(ActiveTechId)) return false;
            if (!graph.TryGet(techId, out def)) return false;
            if (completed.Contains(def.id)) return false;
            return PrerequisitesMet(def.id);
        }

        public bool Start(string techId)
        {
            if (!CanStart(techId, out var def)) return false;
            ActiveTechId = def.id;
            int bonus = Math.Min(def.researchTicks - 1, DiscoveryCredit(def.id));
            ActiveProgressTicks = bonus;
            ActiveRequiredTicks = def.researchTicks;
            return true;
        }

        public void RecordPracticalDiscovery(string trigger)
        {
            if (string.IsNullOrEmpty(trigger)) return;
            foreach (var def in graph.All)
            {
                if (completed.Contains(def.id)) continue;
                if (!string.Equals(def.discoveryTrigger, trigger, StringComparison.Ordinal)) continue;
                int current = DiscoveryCredit(def.id);
                int maxBonus = def.researchTicks / 2;
                int next = Math.Min(maxBonus, current + def.discoveryBonusTicks);
                discoveryCredits[def.id] = next;
                if (ActiveTechId == def.id && ActiveProgressTicks < ActiveRequiredTicks - 1)
                    ActiveProgressTicks = Math.Min(ActiveRequiredTicks - 1, ActiveProgressTicks + def.discoveryBonusTicks);
            }
        }

        public string AdvanceTick()
        {
            if (string.IsNullOrEmpty(ActiveTechId)) return null;
            ActiveProgressTicks++;
            if (ActiveProgressTicks < ActiveRequiredTicks) return null;
            string done = ActiveTechId;
            completed.Add(done);
            ActiveTechId = "";
            ActiveProgressTicks = 0;
            ActiveRequiredTicks = 0;
            return done;
        }

        public bool HasAllKeyTechs()
        {
            foreach (var def in graph.All)
                if (def.isKeyTech && !completed.Contains(def.id)) return false;
            return true;
        }

        public int TotalCapacityBonus()
        {
            int sum = 0;
            foreach (var def in graph.All)
                if (completed.Contains(def.id)) sum += def.capacityBonus;
            return sum;
        }

        public int TotalAttackBonus()
        {
            int sum = 0;
            foreach (var def in graph.All)
                if (completed.Contains(def.id)) sum += def.attackBonus;
            return sum;
        }

        public int TotalDefenseBonus()
        {
            int sum = 0;
            foreach (var def in graph.All)
                if (completed.Contains(def.id)) sum += def.defenseBonus;
            return sum;
        }

        public bool IsRangedUnlocked()
        {
            foreach (var def in graph.All)
                if (def.unlocksRanged && completed.Contains(def.id)) return true;
            return false;
        }

        public bool IsMilitaryOutpostUnlocked()
        {
            foreach (var def in graph.All)
                if (def.unlocksMilitaryOutpost && completed.Contains(def.id)) return true;
            return false;
        }

        public FactionResearchDto ExportState()
        {
            var done = new List<string>(completed);
            done.Sort(StringComparer.Ordinal);
            var keys = new List<string>(discoveryCredits.Keys);
            keys.Sort(StringComparer.Ordinal);
            var vals = new int[keys.Count];
            for (int i = 0; i < keys.Count; i++) vals[i] = discoveryCredits[keys[i]];
            return new FactionResearchDto
            {
                activeTechId = ActiveTechId ?? "",
                activeProgressTicks = ActiveProgressTicks,
                activeRequiredTicks = ActiveRequiredTicks,
                completedTechIds = done.ToArray(),
                discoveryKeys = keys.ToArray(),
                discoveryValues = vals
            };
        }

        public void RestoreState(FactionResearchDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            completed.Clear();
            discoveryCredits.Clear();
            ActiveTechId = dto.activeTechId ?? "";
            ActiveProgressTicks = dto.activeProgressTicks;
            ActiveRequiredTicks = dto.activeRequiredTicks;
            if (dto.completedTechIds != null)
                foreach (var id in dto.completedTechIds)
                    if (!string.IsNullOrEmpty(id)) completed.Add(id);
            if (dto.discoveryKeys != null && dto.discoveryValues != null)
            {
                int n = Math.Min(dto.discoveryKeys.Length, dto.discoveryValues.Length);
                for (int i = 0; i < n; i++)
                    if (!string.IsNullOrEmpty(dto.discoveryKeys[i]))
                        discoveryCredits[dto.discoveryKeys[i]] = dto.discoveryValues[i];
            }
        }
    }
}
