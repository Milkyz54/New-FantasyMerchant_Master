using System;
using System.Collections.Generic;
using FantasyMerchant.Environment;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Farm
{
    public sealed class WinterForestSpawnCoordinator : MonoBehaviour
    {
        private DailyCycleSystem dailyCycle;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (FindFirstObjectByType<WinterForestSpawnCoordinator>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(WinterForestSpawnCoordinator));
            DontDestroyOnLoad(host);
            host.AddComponent<WinterForestSpawnCoordinator>().RefreshDailyCycleBinding();
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            BindDailyCycle();
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            UnbindDailyCycle();
        }

        private void Update()
        {
            if (dailyCycle == null || dailyCycle != DailyCycleSystem.Instance)
            {
                BindDailyCycle();
            }
        }

        public void RefreshDailyCycleBinding()
        {
            BindDailyCycle();
        }

        private void BindDailyCycle()
        {
            UnbindDailyCycle();
            dailyCycle = DailyCycleSystem.Instance ?? FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            if (dailyCycle != null)
            {
                dailyCycle.OnDayAdvanced += HandleDayAdvanced;
            }
        }

        private void UnbindDailyCycle()
        {
            if (dailyCycle != null)
            {
                dailyCycle.OnDayAdvanced -= HandleDayAdvanced;
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (string.Equals(scene.name, WinterForestSpawnRules.ForestSceneName, StringComparison.OrdinalIgnoreCase))
            {
                TryCatchUpSpawnIfNeeded();
                WinterForestVisualSync.SyncScene(scene.name);
            }
        }

        private void TryCatchUpSpawnIfNeeded()
        {
            if (dailyCycle == null || dailyCycle != DailyCycleSystem.Instance)
            {
                RefreshDailyCycleBinding();
            }

            if (dailyCycle == null)
            {
                return;
            }

            int dayIndex = dailyCycle.TotalDaysElapsed;
            int currentDay = dayIndex + 1;
            if (WinterForestPersistenceBridge.WasSpawnCompletedForDay(currentDay))
            {
                return;
            }

            if (WinterForestWorldState.ActiveEntries.Count > 0)
            {
                return;
            }

            SeasonSystem seasonSystem = DailyCycleEnvironmentResolver.ResolveSeasonSystem(dailyCycle);
            SeasonType season = seasonSystem != null ? seasonSystem.CurrentSeason : SeasonType.Summer;
            int dayInSeason = seasonSystem != null ? seasonSystem.DayInSeason : 1;
            if (!WinterForestSpawnRules.IsWinterSeason(season) || !WinterForestSpawnRules.ShouldSpawnToday(dayInSeason))
            {
                return;
            }

            SpawnBatch(currentDay, dayIndex, dailyCycle);
            Debug.Log($"[WinterForest] Catch-up spawn {WinterForestWorldState.ActiveEntries.Count} entries (day {currentDay}).");
        }

        private void HandleDayAdvanced(int dayIndex)
        {
            if (dailyCycle == null || dailyCycle != DailyCycleSystem.Instance)
            {
                BindDailyCycle();
            }

            int currentDay = dayIndex + 1;
            WinterForestWorldState.RemoveExpired(currentDay);

            SeasonSystem seasonSystem = DailyCycleEnvironmentResolver.ResolveSeasonSystem(dailyCycle);
            SeasonType season = seasonSystem != null ? seasonSystem.CurrentSeason : SeasonType.Summer;
            int dayInSeason = seasonSystem != null ? seasonSystem.DayInSeason : 1;

            if (!WinterForestSpawnRules.IsWinterSeason(season))
            {
                Debug.Log($"[WinterForest] ClearAll — season={season} (not Winter), day={currentDay}");
                WinterForestWorldState.ClearAll();
                WinterForestVisualSync.DestroyAllVisuals();
                return;
            }

            if (!WinterForestSpawnRules.ShouldSpawnToday(dayInSeason))
            {
                WinterForestVisualSync.SyncAllLoadedScenes();
                return;
            }

            SpawnBatch(currentDay, dayIndex, dailyCycle);
            WinterForestVisualSync.SyncAllLoadedScenes();
        }

        private static void SpawnBatch(int currentDay, int dayIndex, DailyCycleSystem cycle)
        {
            if (!WinterForestPersistenceBridge.TryBeginSpawnBatch(currentDay))
            {
                Debug.Log($"[WinterForest] Spawn skipped — batch already ran for day {currentDay}.");
                return;
            }

            int rollBase = unchecked(dayIndex * 224682251 + 67890);
            int count = ForestDayNightSpawnMultiplier.ScaleSpawnCount(
                WinterForestSpawnRules.RollSpawnCount((rollBase >> 8) % 100));
            var batch = new List<WinterForestSpawnEntry>(count);
            var sky = DailyCycleEnvironmentResolver.ResolveWeatherSystem(cycle);
            var weather = sky != null ? sky.CurrentWeather : WeatherType.Sunny;
            int slot = 0;
            for (int i = 0; i < count; i++)
            {
                int typeRoll = ForestDayNightSpawnMultiplier.RollSlot(dayIndex, i, false, weather);
                WinterForestSpawnKind kind = WinterForestSpawnRules.RollSpawnKind(typeRoll);
                Vector2 pos = WinterForestSpawnRules.RollSpawnPosition(kind, slot++, dayIndex);
                batch.Add(new WinterForestSpawnEntry
                {
                    entryId = Guid.NewGuid().ToString("N"),
                    spawnKind = kind,
                    itemId = WinterForestSpawnRules.ResolveItemId(kind),
                    sceneName = WinterForestSpawnRules.ForestSceneName,
                    worldX = pos.x,
                    worldY = pos.y,
                    spawnedOnDay = currentDay,
                    expiresOnDay = currentDay + WinterForestSpawnRules.TtlDays
                });
            }

            WinterForestSpawnBatchGuarantees.EnsureAtLeastOneDeer(batch, dayIndex, currentDay);
            WinterForestWorldState.AddBatch(batch);
            WinterForestPersistenceBridge.MarkSpawnBatchComplete(currentDay);
            Debug.Log($"[WinterForest] Spawned {batch.Count} winter resources (day {currentDay}).");
        }

        public static void DebugForceSpawnRound()
        {
            DailyCycleSystem cycle = DailyCycleSystem.Instance ??
                FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            int dayIndex = cycle != null ? cycle.TotalDaysElapsed : 0;
            int currentDay = dayIndex + 1;
            SpawnBatch(currentDay, dayIndex, cycle);
            WinterForestVisualSync.SyncAllLoadedScenes();
        }
    }
}
