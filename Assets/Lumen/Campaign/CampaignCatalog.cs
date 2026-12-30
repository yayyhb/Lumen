using System;
using System.Collections.Generic;
using Lumen.Simulation;

namespace Lumen.Campaign
{
    [Serializable]
    public sealed class LegacyConfig
    {
        public int reservePercent = 25;         // D04b configurable safety reserve (% of storage capacity)
        public int stepIntervalTicks = 50;      // Active-play ticks per legacy evaluation interval
        public int routeTransportCapacity = 4;  // Max units per resource exported per interval
        public int routeTravelTicks = 60;       // Active-play transit duration (no free teleportation)

        public void Validate()
        {
            if (reservePercent < 0 || reservePercent > 90)
                throw new ArgumentException("reservePercent must be in [0, 90].");
            if (stepIntervalTicks < 1 || routeTransportCapacity < 1 || routeTravelTicks < 1)
                throw new ArgumentException("Invalid legacy timing or transport capacity.");
        }
    }

    [Serializable]
    public sealed class EpochDefinition
    {
        public string id = "";
        public string nameDe = "";
        public string nameEn = "";
        public string[] requiredZoneIds = Array.Empty<string>();
        public string[] requiredKeyTechIds = Array.Empty<string>();
        public string nextEpochId = "";
        public string transitionFilmId = "";
    }

    [Serializable]
    public sealed class ZoneDefinition
    {
        public string id = "";
        public string epochId = "";
        public string nameDe = "";
        public string nameEn = "";
        public bool unlockedByDefault;
        public string unlockAfterZoneId = "";
        public MetalworkProfile metalwork;
        public long defaultSeed = 42;
        public int[] depositAmounts = { 40, 32, 24 };
        public int[] startPackage = { 8, 6, 4, 1 };
        public int expeditionCapGoods = 16;
        public int expeditionCapPeople = 2;
        public int expeditionCapFighters = 2;
    }

    [Serializable]
    public sealed class TransitionFilmPlaceholder
    {
        public string id = "";
        public string status = "ENTWURF_PLATZHALTER";
        public string titleDe = "";
        public string titleEn = "";
        public string historicalFactsDe = "";
        public string historicalFactsEn = "";
        public string expandersFictionDe = "";
        public string expandersFictionEn = "";
        public string editorialNoteDe = "";
        public string editorialNoteEn = "";
    }

    [Serializable]
    public sealed class CampaignCatalogDto
    {
        public string contentVersion = "0.4.0-m4-draft";
        public string status = "ENTWURF";
        public LegacyConfig legacy = new LegacyConfig();
        public EpochDefinition[] epochs = Array.Empty<EpochDefinition>();
        public ZoneDefinition[] zones = Array.Empty<ZoneDefinition>();
        public TransitionFilmPlaceholder[] films = Array.Empty<TransitionFilmPlaceholder>();
    }

    public sealed class CampaignCatalog
    {
        readonly Dictionary<string, EpochDefinition> epochsById = new Dictionary<string, EpochDefinition>(StringComparer.Ordinal);
        readonly Dictionary<string, ZoneDefinition> zonesById = new Dictionary<string, ZoneDefinition>(StringComparer.Ordinal);
        readonly Dictionary<string, TransitionFilmPlaceholder> filmsById = new Dictionary<string, TransitionFilmPlaceholder>(StringComparer.Ordinal);

        public CampaignCatalogDto Data { get; }
        public LegacyConfig Legacy => Data.legacy;
        public IReadOnlyList<EpochDefinition> Epochs => Data.epochs;
        public IReadOnlyList<ZoneDefinition> Zones => Data.zones;
        public IReadOnlyList<TransitionFilmPlaceholder> Films => Data.films;

        public CampaignCatalog(CampaignCatalogDto dto)
        {
            Data = dto ?? throw new ArgumentNullException(nameof(dto));
            if (Data.legacy == null) throw new ArgumentException("Missing legacy config.");
            Data.legacy.Validate();

            if (Data.epochs == null || Data.epochs.Length == 0)
                throw new ArgumentException("Campaign requires at least one epoch.");
            foreach (var e in Data.epochs)
            {
                if (e == null || string.IsNullOrWhiteSpace(e.id) || string.IsNullOrWhiteSpace(e.nameDe) || string.IsNullOrWhiteSpace(e.nameEn))
                    throw new ArgumentException("Invalid epoch definition.");
                if (epochsById.ContainsKey(e.id)) throw new ArgumentException($"Duplicate epoch id: {e.id}");
                epochsById.Add(e.id, e);
            }

            if (Data.zones == null || Data.zones.Length == 0)
                throw new ArgumentException("Campaign requires at least one zone.");
            foreach (var z in Data.zones)
            {
                if (z == null || string.IsNullOrWhiteSpace(z.id) || !epochsById.ContainsKey(z.epochId) ||
                    string.IsNullOrWhiteSpace(z.nameDe) || string.IsNullOrWhiteSpace(z.nameEn))
                    throw new ArgumentException($"Invalid zone definition: {z?.id}");
                if (zonesById.ContainsKey(z.id)) throw new ArgumentException($"Duplicate zone id: {z.id}");
                if (z.depositAmounts == null || z.depositAmounts.Length != 3 || Array.Exists(z.depositAmounts, v => v <= 0))
                    throw new ArgumentException($"Invalid deposits for zone: {z.id}");
                if (z.startPackage == null || z.startPackage.Length != 4 || Array.Exists(z.startPackage, v => v < 0))
                    throw new ArgumentException($"Invalid startPackage for zone: {z.id}");
                if (z.expeditionCapGoods < 0 || z.expeditionCapPeople < 0 || z.expeditionCapFighters < 0)
                    throw new ArgumentException($"Negative expedition cap for zone: {z.id}");
                if(z.metalwork?.initialMetals?.Length>0) z.metalwork.Validate();
                else z.metalwork=null;
                zonesById.Add(z.id, z);
            }

            if (Data.films != null)
            {
                foreach (var f in Data.films)
                {
                    if (f == null || string.IsNullOrWhiteSpace(f.id) ||
                        string.IsNullOrWhiteSpace(f.historicalFactsDe) || string.IsNullOrWhiteSpace(f.historicalFactsEn) ||
                        string.IsNullOrWhiteSpace(f.expandersFictionDe) || string.IsNullOrWhiteSpace(f.expandersFictionEn))
                        throw new ArgumentException($"Invalid transition film placeholder: {f?.id}");
                    if (filmsById.ContainsKey(f.id)) throw new ArgumentException($"Duplicate film id: {f.id}");
                    filmsById.Add(f.id, f);
                }
            }

            // Cross-reference validation
            foreach (var e in Data.epochs)
            {
                if (e.requiredZoneIds != null)
                    foreach (var zid in e.requiredZoneIds)
                        if (!zonesById.ContainsKey(zid)) throw new ArgumentException($"Epoch {e.id} references unknown zone {zid}");
                if (!string.IsNullOrEmpty(e.nextEpochId) && !epochsById.ContainsKey(e.nextEpochId))
                    throw new ArgumentException($"Epoch {e.id} references unknown next epoch {e.nextEpochId}");
                if (!string.IsNullOrEmpty(e.transitionFilmId) && !filmsById.ContainsKey(e.transitionFilmId))
                    throw new ArgumentException($"Epoch {e.id} references unknown film {e.transitionFilmId}");
            }
            foreach (var z in Data.zones)
            {
                if (!string.IsNullOrEmpty(z.unlockAfterZoneId) && !zonesById.ContainsKey(z.unlockAfterZoneId))
                    throw new ArgumentException($"Zone {z.id} references unknown prerequisite zone {z.unlockAfterZoneId}");
            }
        }

        public EpochDefinition GetEpoch(string id) => epochsById[id];
        public ZoneDefinition GetZone(string id) => zonesById[id];
        public bool TryGetFilm(string id, out TransitionFilmPlaceholder film) => filmsById.TryGetValue(id ?? "", out film);
    }
}
