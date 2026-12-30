using System;
using Lumen.Simulation;

namespace Lumen.Persistence
{
    public enum LoadStatus
    {
        Ok = 0,
        NotFound = 1,
        Migrated = 2,
        RecoveredFromBackup = 3,
        CorruptedNoBackup = 4,
        UnsupportedVersion = 5,
        ContentMismatch = 6
    }

    public sealed class SaveLoadResult
    {
        public LoadStatus Status;
        public SaveEnvelopeDto Envelope;
        public string Detail = "";
        public bool MigratedFromOlderSchema;
    }

    public sealed class SaveManager
    {
        readonly ISaveSerializer serializer;

        readonly Func<string,ZoneRules> resolveZone;

        public SaveManager(ISaveSerializer serializer, Func<string,ZoneRules> resolveZone=null)
        {
            this.resolveZone=resolveZone;
            this.serializer = serializer ?? throw new ArgumentNullException(nameof(serializer));
        }

        public static string BackupPath(string primaryPath) => primaryPath + ".bak";
        public static string TempPath(string primaryPath) => primaryPath + ".tmp";
        public static string CorruptQuarantinePath(string primaryPath) => primaryPath + ".corrupt";

        public string ComputePayloadChecksum(SaveEnvelopeDto envelope)
        {
            string savedChecksum = envelope.payloadChecksumHex;
            envelope.payloadChecksumHex = "";
            string canonicalJson = serializer.ToJson(envelope);
            envelope.payloadChecksumHex = savedChecksum;
            return ComputeFnv1a64Hex(canonicalJson);
        }

        public static string ComputeFnv1a64Hex(string text)
        {
            ulong hash = 14695981039346656037UL;
            if (text != null)
            {
                for (int i = 0; i < text.Length; i++)
                {
                    hash ^= text[i];
                    hash *= 1099511628211UL;
                }
            }
            return hash.ToString("X16");
        }

        public void SaveAtomic(ISaveStorage storage, string primaryPath, SaveEnvelopeDto envelope)
        {
            if (storage == null) throw new ArgumentNullException(nameof(storage));
            if (string.IsNullOrWhiteSpace(primaryPath)) throw new ArgumentException("Primary path required.");
            if (envelope == null) throw new ArgumentNullException(nameof(envelope));

            envelope.schemaVersion = SaveEnvelopeDto.CurrentSchemaVersion;
            envelope.payloadChecksumHex = "";
            string rawWithoutChecksum = serializer.ToJson(envelope);
            envelope.payloadChecksumHex = ComputeFnv1a64Hex(rawWithoutChecksum);
            string finalJson = serializer.ToJson(envelope);

            string tempPath = TempPath(primaryPath);
            string backupPath = BackupPath(primaryPath);

            try
            {
                // 1. Write full payload to temp file.
                storage.WriteTemp(tempPath, finalJson);

                // 2. Re-read & verify temp integrity BEFORE touching existing primary or backup.
                string readBack = storage.ReadAllText(tempPath);
                var verified = ParseAndVerifyIntegrity(readBack, out _);
                if (verified == null)
                    throw new InvalidOperationException("Temp save integrity verification failed.");

                // 3. Rotate existing valid primary to backup before replacing.
                if (storage.Exists(primaryPath))
                {
                    string existingRaw = storage.ReadAllText(primaryPath);
                    if (ParseAndVerifyIntegrity(existingRaw, out _) != null)
                        storage.CopyFile(primaryPath, backupPath);
                }

                // 4. Atomically replace primary with verified temp file.
                storage.ReplaceAtomic(tempPath, primaryPath);
            }
            catch
            {
                // Clean up partial temp file if possible; primary & backup stay intact!
                try { storage.DeleteIfExists(tempPath); } catch { }
                throw;
            }
        }

        public SaveLoadResult Load(ISaveStorage storage, string primaryPath, ZoneRules currentRules)
        {
            if (storage == null) throw new ArgumentNullException(nameof(storage));
            if (currentRules == null) throw new ArgumentNullException(nameof(currentRules));

            string expectedContentHash = currentRules.ComputeContentHash();
            string backupPath = BackupPath(primaryPath);

            if (!storage.Exists(primaryPath))
            {
                if (storage.Exists(backupPath))
                    return TryLoadBackup(storage, backupPath, currentRules, expectedContentHash, "Primary missing; recovered from backup.");
                return new SaveLoadResult { Status = LoadStatus.NotFound, Detail = "No save file present." };
            }

            string primaryRaw;
            try { primaryRaw = storage.ReadAllText(primaryPath); }
            catch (Exception ex)
            {
                return TryRecoverFromCorruptPrimary(storage, primaryPath, backupPath, currentRules, expectedContentHash, "Primary unreadable: " + ex.Message);
            }

            var envelope = ParseAndVerifyIntegrity(primaryRaw, out string parseError);
            if (envelope == null)
            {
                // Never silently overwrite corrupted save: preserve evidence in .corrupt and inspect backup.
                return TryRecoverFromCorruptPrimary(storage, primaryPath, backupPath, currentRules, expectedContentHash, parseError);
            }

            return ValidateMigrateAndCheckWorld(envelope, currentRules, expectedContentHash, false);
        }

        SaveLoadResult TryRecoverFromCorruptPrimary(
            ISaveStorage storage, string primaryPath, string backupPath,
            ZoneRules currentRules, string expectedContentHash, string reason)
        {
            try
            {
                string corruptPath = CorruptQuarantinePath(primaryPath);
                if (storage.Exists(primaryPath) && !storage.Exists(corruptPath))
                    storage.CopyFile(primaryPath, corruptPath);
            }
            catch { }

            if (storage.Exists(backupPath))
                return TryLoadBackup(storage, backupPath, currentRules, expectedContentHash, $"Primary corrupted ({reason}); recovered from backup.");

            return new SaveLoadResult
            {
                Status = LoadStatus.CorruptedNoBackup,
                Detail = $"Primary corrupted ({reason}) and no valid backup exists."
            };
        }

        SaveLoadResult TryLoadBackup(
            ISaveStorage storage, string backupPath, ZoneRules currentRules, string expectedContentHash, string note)
        {
            string backupRaw;
            try { backupRaw = storage.ReadAllText(backupPath); }
            catch (Exception ex)
            {
                return new SaveLoadResult { Status = LoadStatus.CorruptedNoBackup, Detail = "Backup unreadable: " + ex.Message };
            }

            var env = ParseAndVerifyIntegrity(backupRaw, out string err);
            if (env == null)
                return new SaveLoadResult { Status = LoadStatus.CorruptedNoBackup, Detail = "Backup corrupted: " + err };

            var res = ValidateMigrateAndCheckWorld(env, currentRules, expectedContentHash, true);
            if (res.Status == LoadStatus.Ok || res.Status == LoadStatus.Migrated)
            {
                res.Status = LoadStatus.RecoveredFromBackup;
                res.Detail = note;
            }
            return res;
        }

        SaveEnvelopeDto ParseAndVerifyIntegrity(string rawJson, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(rawJson)) { error = "Empty payload"; return null; }
            SaveEnvelopeDto env;
            try { env = serializer.FromJson<SaveEnvelopeDto>(rawJson); }
            catch (Exception ex) { error = "JSON parse error: " + ex.Message; return null; }

            if (env == null) { error = "Null envelope"; return null; }
            if (string.IsNullOrWhiteSpace(env.payloadChecksumHex)) { error = "Missing checksum"; return null; }

            string computed = ComputePayloadChecksum(env);
            // Schema 1/2 never serialized campaign progress. Verify those original
            // bytes with only the checksum value cleared, before migration.
            if(env.schemaVersion<=2 && !rawJson.Contains("\"campaign\":") && env.payloadChecksumHex.Length==16)
            {
                string marker="\"payloadChecksumHex\":\""+env.payloadChecksumHex+"\"";
                if(rawJson.Contains(marker))
                    computed=ComputeFnv1a64Hex(rawJson.Replace(marker,"\"payloadChecksumHex\":\"\""));
            }
            if (!string.Equals(computed, env.payloadChecksumHex, StringComparison.OrdinalIgnoreCase))
            {
                error = $"Checksum mismatch (stored {env.payloadChecksumHex}, computed {computed})";
                return null;
            }
            return env;
        }

        SaveLoadResult ValidateMigrateAndCheckWorld(
            SaveEnvelopeDto env, ZoneRules currentRules, string expectedContentHash, bool fromBackup)
        {
            if (env.schemaVersion <= 0 || env.schemaVersion > SaveEnvelopeDto.CurrentSchemaVersion)
            {
                return new SaveLoadResult
                {
                    Status = LoadStatus.UnsupportedVersion,
                    Detail = $"Unsupported schemaVersion {env.schemaVersion} (current {SaveEnvelopeDto.CurrentSchemaVersion})."
                };
            }

            bool migrated = false;
            if (env.schemaVersion == 1)
            {
                MigrateV1ToV2(env);
                migrated = true;
            }

            if(env.schemaVersion==2) env.schemaVersion=SaveEnvelopeDto.CurrentSchemaVersion;
            if(resolveZone!=null)
            {
                var matching=resolveZone(env.zoneId);
                if(matching==null) return new SaveLoadResult {Status=LoadStatus.ContentMismatch,Detail="Unknown campaign zone."};
                currentRules=matching;
                expectedContentHash=matching.ComputeContentHash();
            }
            if (!string.IsNullOrEmpty(env.contentHash) &&
                !string.Equals(env.contentHash, expectedContentHash, StringComparison.OrdinalIgnoreCase))
            {
                return new SaveLoadResult
                {
                    Status = LoadStatus.ContentMismatch,
                    Detail = $"ContentHash mismatch (save {env.contentHash}, runtime {expectedContentHash})."
                };
            }

            // Verify world snapshot actually restores cleanly and matches recorded worldStateHashHex.
            try
            {
                var testSim = ZoneSimulation.RestoreFromSnapshot(currentRules, env.world);
                string actualHash = testSim.ComputeStateHash().ToString("X16");
                if (!string.IsNullOrEmpty(env.worldStateHashHex) &&
                    !string.Equals(actualHash, env.worldStateHashHex, StringComparison.OrdinalIgnoreCase))
                {
                    return new SaveLoadResult
                    {
                        Status = LoadStatus.CorruptedNoBackup,
                        Detail = $"World StateHash mismatch (stored {env.worldStateHashHex}, restored {actualHash})."
                    };
                }
                _ = Progression.MetaLedger.Restore(env.meta);
            }
            catch (Exception ex)
            {
                return new SaveLoadResult
                {
                    Status = LoadStatus.CorruptedNoBackup,
                    Detail = "World/Meta restore failed: " + ex.Message
                };
            }

            return new SaveLoadResult
            {
                Status = fromBackup ? LoadStatus.RecoveredFromBackup : (migrated ? LoadStatus.Migrated : LoadStatus.Ok),
                Envelope = env,
                MigratedFromOlderSchema = migrated,
                Detail = migrated ? "Migrated schema v1 -> v2." : "Loaded successfully."
            };
        }

        static void MigrateV1ToV2(SaveEnvelopeDto env)
        {
            if (string.IsNullOrWhiteSpace(env.epochId)) env.epochId = "epoch_stone";
            if (string.IsNullOrWhiteSpace(env.campaignId)) env.campaignId = "campaign_default";
            if (string.IsNullOrWhiteSpace(env.zoneId)) env.zoneId = "stone_zone_1";
            if (string.IsNullOrWhiteSpace(env.timelineId)) env.timelineId = "tl-1";
            if (env.timelineCounter < 1) env.timelineCounter = 1;
            if (env.completedZoneIdsInEpoch == null) env.completedZoneIdsInEpoch = Array.Empty<string>();
            if (env.retiredTimelineIds == null) env.retiredTimelineIds = Array.Empty<string>();
            if (env.checkpoints == null) env.checkpoints = Array.Empty<TimelineCheckpointDto>();
            if (env.commandLog == null) env.commandLog = Array.Empty<TimedCommandDto>();
            env.schemaVersion = SaveEnvelopeDto.CurrentSchemaVersion;
        }

        // User settings live outside the rewindable save envelope so rewinds never revert language/audio choices.
        public void SaveUserSettings(ISaveStorage storage, string settingsPath, UserSettingsDto settings)
        {
            if (storage == null || settings == null) return;
            string json = serializer.ToJson(settings);
            string temp = TempPath(settingsPath);
            storage.WriteTemp(temp, json);
            storage.ReplaceAtomic(temp, settingsPath);
        }

        public UserSettingsDto LoadUserSettings(ISaveStorage storage, string settingsPath)
        {
            if (storage == null || !storage.Exists(settingsPath)) return new UserSettingsDto();
            try { return serializer.FromJson<UserSettingsDto>(storage.ReadAllText(settingsPath)) ?? new UserSettingsDto(); }
            catch { return new UserSettingsDto(); }
        }
    }
}
