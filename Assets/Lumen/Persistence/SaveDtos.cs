using System;
using Lumen.AI;
using Lumen.Progression;
using Lumen.Simulation;
using Lumen.Campaign;

namespace Lumen.Persistence
{
    [Serializable]
    public sealed class TimedCommandDto
    {
        public int tick;
        public int sequence;
        public int actor;
        public int kind;
        public int buildingKind;
        public int unitKind;
        public int formation;
        public int cell;
        public int entityId;
        public int[] unitIds = Array.Empty<int>();
        public string techId = "";
        public int resourceIndex = -1;

        public static TimedCommandDto FromCommand(int tick, int sequence, ZoneCommand cmd) => new TimedCommandDto
        {
            tick = tick,
            sequence = sequence,
            actor = (int)cmd.Actor,
            kind = (int)cmd.Kind,
            buildingKind = (int)cmd.BuildingKind,
            unitKind = (int)cmd.UnitKind,
            formation = (int)cmd.Formation,
            cell = cmd.Cell,
            entityId = cmd.EntityId,
            unitIds = cmd.UnitIds != null ? (int[])cmd.UnitIds.Clone() : Array.Empty<int>(),
            techId = cmd.TechId ?? "",
            resourceIndex = cmd.ResourceIndex
        };

        public ZoneCommand ToCommand() => new ZoneCommand
        {
            Actor = (FactionId)actor,
            Kind = (ZoneCommandKind)kind,
            BuildingKind = (BuildingKind)buildingKind,
            UnitKind = (UnitKind)unitKind,
            Formation = (FormationType)formation,
            Cell = cell,
            EntityId = entityId,
            UnitIds = unitIds != null ? (int[])unitIds.Clone() : Array.Empty<int>(),
            TechId = techId ?? "",
            ResourceIndex = resourceIndex
        };
    }

    [Serializable]
    public sealed class TimelineCheckpointDto
    {
        public int tick;
        public string stateHashHex = "";
        public ZoneSimulationDto world = new ZoneSimulationDto();
        public ZoneAiDto ai = new ZoneAiDto();
    }

    // Canonical versioned save envelope combining strategic world/timeline state and persistent meta-ledger atomically.
    [Serializable]
    public sealed class SaveEnvelopeDto
    {
        public const int CurrentSchemaVersion = 3;

        public int schemaVersion = CurrentSchemaVersion;
        public string contentVersion = "";
        public string contentHash = "";
        public string gameBuild = "0.3.0-m3";
        public string campaignId = "campaign_default";
        public string epochId = "epoch_stone";
        public string zoneId = "stone_zone_1";
        public string timelineId = "tl-1";
        public int timelineCounter = 1;
        public int gameMode = (int)GameMode.Campaign;
        public string[] completedZoneIdsInEpoch = Array.Empty<string>();
        public string[] retiredTimelineIds = Array.Empty<string>();
        public MetaLedgerDto meta = new MetaLedgerDto();
        public ZoneSimulationDto world = new ZoneSimulationDto();
        public ZoneAiDto ai = new ZoneAiDto();
        public TimelineCheckpointDto[] checkpoints = Array.Empty<TimelineCheckpointDto>();
        public TimedCommandDto[] commandLog = Array.Empty<TimedCommandDto>();
        public string worldStateHashHex = "";
        public string payloadChecksumHex = "";
        public CampaignProgressDto campaign;
    }

    // Stored independently from save envelope so Flux rewinds never alter player preferences.
    [Serializable]
    public sealed class UserSettingsDto
    {
        public int schemaVersion = 1;
        public bool english;
        public bool reducedMotion;
        public float musicVolume = 0.7f;
        public float ambientVolume = 0.8f;
    }
}
