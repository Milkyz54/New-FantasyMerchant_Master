using System;
using System.Collections.Generic;
using FantasyMerchant.Environment;
using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Farm
{
    public sealed class WildMushroomSpawnCoordinator : MonoBehaviour
    {
        private DailyCycleSystem dailyCycle;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (FindFirstObjectByType<WildMushroomSpawnCoordinator>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(WildMushroomSpawnCoordinator));
            DontDestroyOnLoad(host);
            host.AddComponent<WildMushroomSpawnCoordinator>().RefreshDailyCycleBinding();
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

        /// <summary>Re-subscribe after <see cref="DailyCycleSystem"/> boots (safe to call multiple times).</summary>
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
            if (string.Equals(scene.name, WildMushroomSpawnRules.ForestSceneName, StringComparison.OrdinalIgnoreCase))
            {
                int currentDay = dailyCycle != null ? dailyCycle.TotalDaysElapsed + 1 : 1;
                WildMushroomWorldState.ApplySeasonAndExpiryGate(currentDay);
                TryCatchUpSpawnIfNeeded();
                Debug.Log($"[WildMushroom] SyncScene {scene.name} (sceneLoaded, active={WildMushroomWorldState.ActiveEntries.Count})");
                WildMushroomVisualSync.SyncScene(scene.name);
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
            if (WildMushroomPersistenceBridge.WasSpawnCompletedForDay(currentDay))
            {
                return;
            }

            if (WildMushroomWorldState.ActiveEntries.Count > 0)
            {
                return;
            }

            SeasonSystem seasonSystem = DailyCycleEnvironmentResolver.ResolveSeasonSystem(dailyCycle);
            SeasonType season = seasonSystem != null ? seasonSystem.CurrentSeason : SeasonType.Summer;
            int dayInSeason = seasonSystem != null ? seasonSystem.DayInSeason : 1;
            if (!WildMushroomSpawnRules.IsRainySeason(season) || !WildMushroomSpawnRules.ShouldSpawnToday(dayInSeason))
            {
                return;
            }

            SpawnBatch(currentDay, dayIndex, dailyCycle);
            Debug.Log($"[WildMushroom] Catch-up spawn (day {currentDay}, active={WildMushroomWorldState.ActiveEntries.Count}).");
        }

        private void HandleDayAdvanced(int dayIndex)
        {
            if (dailyCycle == null || dailyCycle != DailyCycleSystem.Instance)
            {
                BindDailyCycle();
            }

            int currentDay = dayIndex + 1;
            WildMushroomWorldState.RemoveExpired(currentDay);

            SeasonSystem seasonSystem = DailyCycleEnvironmentResolver.ResolveSeasonSystem(dailyCycle);
            SeasonType season = seasonSystem != null ? seasonSystem.CurrentSeason : SeasonType.Summer;
            int dayInSeason = seasonSystem != null ? seasonSystem.DayInSeason : 1;

            if (!WildMushroomSpawnRules.IsRainySeason(season))
            {
                Debug.Log($"[WildMushroom] ClearAll — season={season} (not Rainy), day={currentDay}");
                WildMushroomWorldState.ClearAll();
                WildMushroomVisualSync.DestroyAllVisuals();
                return;
            }

            if (!WildMushroomSpawnRules.ShouldSpawnToday(dayInSeason))
            {
                WildMushroomVisualSync.SyncAllLoadedScenes();
                return;
            }

            SpawnBatch(currentDay, dayIndex, dailyCycle);
            WildMushroomVisualSync.SyncAllLoadedScenes();
        }

        private static void SpawnBatch(int currentDay, int dayIndex, DailyCycleSystem cycle)
        {
            if (!WildMushroomPersistenceBridge.TryBeginSpawnBatch(currentDay))
            {
                Debug.Log($"[WildMushroom] Spawn skipped — batch already ran for day {currentDay}.");
                return;
            }

            int rollBase = (dayIndex * 1103515245) + 12345;
            int count = ForestDayNightSpawnMultiplier.ScaleSpawnCount(
                WildMushroomSpawnRules.RollSpawnCount((rollBase >> 8) % 100));
            var batch = new List<WildMushroomSpawnEntry>(count);
            var sky = DailyCycleEnvironmentResolver.ResolveWeatherSystem(cycle);
            var weather = sky != null ? sky.CurrentWeather : WeatherType.Sunny;
            int slot = 0;
            for (int i = 0; i < count; i++)
            {
                int typeRoll = ForestDayNightSpawnMultiplier.RollSlot(dayIndex, i, true, weather);
                string itemId = WildMushroomSpawnRules.RollMushroomItemId(typeRoll);
                string sceneName = WildMushroomSpawnRules.ForestSceneName;
                Vector2 pos = WildMushroomSpawnRules.RollSpawnPosition(sceneName, slot++, dayIndex);
                batch.Add(new WildMushroomSpawnEntry
                {
                    entryId = Guid.NewGuid().ToString("N"),
                    itemId = itemId,
                    sceneName = sceneName,
                    worldX = pos.x,
                    worldY = pos.y,
                    spawnedOnDay = currentDay,
                    expiresOnDay = currentDay + WildMushroomSpawnRules.TtlDays
                });
            }

            WildMushroomWorldState.AddBatch(batch);
            WildMushroomPersistenceBridge.MarkSpawnBatchComplete(currentDay);
            Debug.Log($"[WildMushroom] Spawned {batch.Count} wild mushrooms (day {currentDay}).");
        }

        /// <summary>Editor / debug: force one spawn round immediately.</summary>
        public static void DebugForceSpawnRound()
        {
            DailyCycleSystem cycle = DailyCycleSystem.Instance ??
                FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            int dayIndex = cycle != null ? cycle.TotalDaysElapsed : 0;
            int currentDay = dayIndex + 1;
            SpawnBatch(currentDay, dayIndex, cycle);
            WildMushroomVisualSync.SyncAllLoadedScenes();
        }
    }
}
