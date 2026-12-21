using System;
using System.Collections.Generic;
using FantasyMerchant.Core;

namespace FantasyMerchant.Farm
{
    public static class WinterForestWorldState
    {
        private static readonly List<WinterForestSpawnEntry> Active = new List<WinterForestSpawnEntry>();

        public static IReadOnlyList<WinterForestSpawnEntry> ActiveEntries => Active;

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

        public static void AddBatch(IEnumerable<WinterForestSpawnEntry> entries)
        {
            if (entries == null)
            {
                return;
            }

            foreach (WinterForestSpawnEntry entry in entries)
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

        public static WinterForestSpawnSnapshot[] CaptureForSave()
        {
            if (Active.Count == 0)
            {
                return Array.Empty<WinterForestSpawnSnapshot>();
            }

            var snapshots = new List<WinterForestSpawnSnapshot>(Active.Count);
            for (int i = 0; i < Active.Count; i++)
            {
                WinterForestSpawnEntry entry = Active[i];
                if (entry == null)
                {
                    continue;
                }

                snapshots.Add(new WinterForestSpawnSnapshot
                {
                    entryId = entry.entryId,
                    spawnKind = (int)entry.spawnKind,
                    itemId = entry.itemId,
                    sceneName = entry.sceneName,
                    worldX = entry.worldX,
                    worldY = entry.worldY,
                    expiresOnDay = entry.expiresOnDay
                });
            }

            return snapshots.ToArray();
        }

        public static void RestoreFromSave(WinterForestSpawnSnapshot[] snapshots, int currentDay)
        {
            ClearAll();
            if (snapshots == null || snapshots.Length == 0)
            {
                return;
            }

            for (int i = 0; i < snapshots.Length; i++)
            {
                WinterForestSpawnSnapshot snap = snapshots[i];
                if (snap == null ||
                    string.IsNullOrWhiteSpace(snap.entryId) ||
                    ContainsEntryId(snap.entryId) ||
                    currentDay >= snap.expiresOnDay)
                {
                    continue;
                }

                Active.Add(new WinterForestSpawnEntry
                {
                    entryId = snap.entryId,
                    spawnKind = (WinterForestSpawnKind)snap.spawnKind,
                    itemId = snap.itemId,
                    sceneName = snap.sceneName,
                    worldX = snap.worldX,
                    worldY = snap.worldY,
                    spawnedOnDay = 0,
                    expiresOnDay = snap.expiresOnDay
                });
            }
        }

        private static bool collecting;

        public static bool TryCollect(string entryId)
        {
            if (collecting || string.IsNullOrWhiteSpace(entryId)) return false;
            var entry = Active.Find(e => e != null && e.entryId == entryId);
            if (entry == null) return false;
            string reward = entry.spawnKind == WinterForestSpawnKind.Deer
                ? WinterForestSpawnRules.DeerMeatId : WinterForestSpawnRules.ResolveItemId(entry.spawnKind);
            collecting = true;
            try
            {
                if (!FantasyMerchant.Inventory.WorldItemPickupHeroBagBridge.TryCollectToActiveHeroBag(reward, 1))
                    return false;
                TryRemove(entryId);
                return true;
            }
            finally { collecting = false; }
        }

        public static bool TryRemove(string entryId)
        {
            if (string.IsNullOrWhiteSpace(entryId))
            {
                return false;
            }

            for (int i = 0; i < Active.Count; i++)
            {
                if (string.Equals(Active[i].entryId, entryId, System.StringComparison.Ordinal))
                {
                    Active.RemoveAt(i);
                    WinterForestDailySummaryTracker.RecordPickup(1);
                    return true;
                }
            }

            return false;
        }
    }
}
