using System;
using System.Collections.Generic;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    public static class WildMushroomWorldState
    {
        private static readonly List<WildMushroomSpawnEntry> Active = new List<WildMushroomSpawnEntry>();

        public static IReadOnlyList<WildMushroomSpawnEntry> ActiveEntries => Active;

        /// <summary>Drop stale rainy-season snapshots when the calendar is not in Rainy (e.g. after load).</summary>
        public static void ApplySeasonAndExpiryGate(int currentDay)
        {
            RemoveExpired(currentDay);
            if (!ShouldPersistForCalendarDay(currentDay))
            {
                ClearAll();
            }
        }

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
            int currentDay = ResolveSeasonGateDay(ResolveCurrentDayForCapture());
            ApplySeasonAndExpiryGate(currentDay);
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
            if (!ShouldPersistForCalendarDay(currentDay) ||
                snapshots == null ||
                snapshots.Length == 0)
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

            RemoveExpired(currentDay);
        }

        private static bool collecting;

        public static string PickupLabelId(string entryId, string itemId)
        {
            var entry = Active.Find(e => e != null && e.entryId == entryId);
            var cycle = UnityEngine.Object.FindFirstObjectByType<DayNightSystem>();
            return WildMushroomSpawnRules.ResolvePickup(itemId, entryId, entry?.sceneName, cycle != null && cycle.IsNight);
        }

        public static bool TryCollect(string entryId) => TryCollect(entryId, out _);

        public static bool TryCollect(string entryId, out string reward)
        {
            reward = null;
            if (collecting || string.IsNullOrWhiteSpace(entryId)) return false;
            var entry = Active.Find(e => e != null && e.entryId == entryId);
            if (entry == null) return false;
            if (WildMushroomSpawnRules.IsPoisonous(entry.itemId)) return false;
            reward = PickupLabelId(entryId, entry.itemId);   // owner 2026-12-21: the mushrooms ItemDB already has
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
                if (string.Equals(Active[i].entryId, entryId, StringComparison.Ordinal))
                {
                    Active.RemoveAt(i);
                    WildMushroomDailySummaryTracker.RecordPickup(1);
                    return true;
                }
            }

            return false;
        }

        private static bool ShouldPersistForCalendarDay(int currentDay)
        {
            SeasonSystem seasonSystem = DailyCycleEnvironmentResolver.ResolveSeasonSystem(ResolveDailyCycle());
            if (seasonSystem == null)
            {
                return true;
            }

            seasonSystem.RefreshSeason(Mathf.Max(1, currentDay));
            return WildMushroomSpawnRules.IsRainySeason(seasonSystem.CurrentSeason);
        }

        private static int ResolveCurrentDayForCapture()
        {
            DailyCycleSystem cycle = ResolveDailyCycle();
            if (cycle != null)
            {
                return cycle.TotalDaysElapsed + 1;
            }

            int inferredDay = InferCalendarDayFromActiveEntries();
            return inferredDay > 0 ? inferredDay : 1;
        }

        /// <summary>
        /// Season gate day: prefer spawn metadata when a leaked non-rainy calendar host disagrees (EditMode isolation).
        /// </summary>
        private static int ResolveSeasonGateDay(int calendarDay)
        {
            int inferredDay = InferCalendarDayFromActiveEntries();
            if (inferredDay <= 0)
            {
                return calendarDay;
            }

            if (calendarDay <= 1 && inferredDay > calendarDay)
            {
                return inferredDay;
            }

            return calendarDay;
        }

        private static int InferCalendarDayFromActiveEntries()
        {
            int inferred = 0;
            for (int i = 0; i < Active.Count; i++)
            {
                WildMushroomSpawnEntry entry = Active[i];
                if (entry == null)
                {
                    continue;
                }

                if (entry.spawnedOnDay > 0)
                {
                    inferred = Math.Max(inferred, entry.spawnedOnDay);
                }

                if (entry.expiresOnDay > WildMushroomSpawnRules.TtlDays)
                {
                    inferred = Math.Max(inferred, entry.expiresOnDay - WildMushroomSpawnRules.TtlDays);
                }
            }

            return inferred;
        }

        private static DailyCycleSystem ResolveDailyCycle() =>
            DailyCycleSystem.Instance ??
            UnityEngine.Object.FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
    }
}
