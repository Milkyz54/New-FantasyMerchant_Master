using System;
using System.Collections.Generic;
using FantasyMerchant.Core;

namespace FantasyMerchant.Farm
{
    public static class WildMushroomWorldState
    {
        private static readonly List<WildMushroomSpawnEntry> Active = new List<WildMushroomSpawnEntry>();

        public static IReadOnlyList<WildMushroomSpawnEntry> ActiveEntries => Active;

        public static void RemoveExpired(int currentDay)
        {
            for (int i = Active.Count - 1; i >= 0; i--)
            {
                if (Active[i] != null && Active[i].IsExpired(currentDay))
                {
                    Active.RemoveAt(i);
                }
            }
        }

        public static void ClearAll()
        {
            Active.Clear();
        }

        public static void RetainForestEntriesOnly()
        {
            for (int i = Active.Count - 1; i >= 0; i--)
            {
                WildMushroomSpawnEntry entry = Active[i];
                if (entry == null ||
                    !string.Equals(entry.sceneName, WildMushroomSpawnRules.ForestSceneName, StringComparison.OrdinalIgnoreCase))
                {
                    Active.RemoveAt(i);
                }
            }
        }

        public static void AddBatch(IEnumerable<WildMushroomSpawnEntry> entries)
        {
            if (entries == null)
            {
                return;
            }

            foreach (WildMushroomSpawnEntry entry in entries)
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.entryId))
                {
                    continue;
                }

                if (ContainsEntryId(entry.entryId))
                {
                    continue;
                }

                Active.Add(entry);
            }
        }

        public static bool ContainsEntryId(string entryId)
        {
            if (string.IsNullOrWhiteSpace(entryId))
            {
                return false;
            }

            for (int i = 0; i < Active.Count; i++)
            {
                if (Active[i] != null &&
                    string.Equals(Active[i].entryId, entryId, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        public static WildMushroomSpawnSnapshot[] CaptureForSave()
        {
            if (Active.Count == 0)
            {
                return Array.Empty<WildMushroomSpawnSnapshot>();
            }

            var snapshots = new List<WildMushroomSpawnSnapshot>(Active.Count);
            for (int i = 0; i < Active.Count; i++)
            {
                WildMushroomSpawnEntry entry = Active[i];
                if (entry == null)
                {
                    continue;
                }

                snapshots.Add(new WildMushroomSpawnSnapshot
                {
                    entryId = entry.entryId,
                    itemId = entry.itemId,
                    sceneName = entry.sceneName,
                    worldX = entry.worldX,
                    worldY = entry.worldY,
                    expiresOnDay = entry.expiresOnDay
                });
            }

            return snapshots.ToArray();
        }

        public static void RestoreFromSave(WildMushroomSpawnSnapshot[] snapshots, int currentDay)
        {
            ClearAll();
            if (snapshots == null || snapshots.Length == 0)
            {
                return;
            }

            for (int i = 0; i < snapshots.Length; i++)
            {
                WildMushroomSpawnSnapshot snap = snapshots[i];
                if (snap == null ||
                    string.IsNullOrWhiteSpace(snap.entryId) ||
                    ContainsEntryId(snap.entryId) ||
                    currentDay >= snap.expiresOnDay)
                {
                    continue;
                }

                Active.Add(new WildMushroomSpawnEntry
                {
                    entryId = snap.entryId,
                    itemId = snap.itemId,
                    sceneName = snap.sceneName,
                    worldX = snap.worldX,
                    worldY = snap.worldY,
                    spawnedOnDay = 0,
                    expiresOnDay = snap.expiresOnDay
                });
            }
        }

        public static bool TryRemove(string entryId)
        {
            if (string.IsNullOrWhiteSpace(entryId))
            {
                return false;
            }

            for (int i = 0; i < Active.Count; i++)
            {
                if (string.Equals(Active[i].entryId, entryId, StringComparison.Ordinal))
                {
                    Active.RemoveAt(i);
                    WildMushroomDailySummaryTracker.RecordPickup(1);
                    return true;
                }
            }

            return false;
        }
    }
}
