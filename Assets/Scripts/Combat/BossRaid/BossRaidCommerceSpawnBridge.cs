using FantasyMerchant.Map;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Combat.BossRaid
{
    /// <summary>
    /// Spawns raid bosses at CityIndoor commerce zone (visible near player) and alerts the player to travel there.
    /// </summary>
    public static class BossRaidCommerceSpawnBridge
    {
        private static RaidBossEnemy s_pendingPrefab;
        private static BossRaidManager s_pendingManager;
        private static bool s_sceneHooked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InstallSceneHook()
        {
            if (s_sceneHooked)
            {
                return;
            }

            s_sceneHooked = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (s_pendingPrefab == null)
            {
                return;
            }

            if (!string.Equals(scene.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            ScheduleSpawnRetries();
        }

        public static RaidBossEnemy SpawnBossOrDefer(RaidBossEnemy bossPrefab, Transform fallbackSpawn)
        {
            if (bossPrefab == null)
            {
                return null;
            }

            if (TryResolveCommerceSpawnPosition(out Vector3 spawnPosition, out Scene targetScene))
            {
                return SpawnAt(spawnPosition, targetScene, bossPrefab);
            }

            s_pendingPrefab = bossPrefab;
            NotifyTravelToCommerceZone();
            return null;
        }

        public static void BindDeferredSpawn(BossRaidManager manager, RaidBossEnemy bossPrefab)
        {
            s_pendingManager = manager;
            s_pendingPrefab = bossPrefab;
            NotifyTravelToCommerceZone();
            ScheduleSpawnRetries();
        }

        public static void NotifyTravelToCommerceZone()
        {
            BossRaidCommerceAlertPanel.ShowRaidCommerceDefenseAlert();
        }

        private static void ScheduleSpawnRetries()
        {
            SceneDeferredInvoke.NextFrame(() => TryCompletePendingSpawn(0));
        }

        private static void TryCompletePendingSpawn(int attempt)
        {
            if (s_pendingPrefab == null)
            {
                return;
            }

            if (TryResolveCommerceSpawnPosition(out Vector3 spawnPosition, out Scene targetScene))
            {
                RaidBossEnemy boss = SpawnAt(spawnPosition, targetScene, s_pendingPrefab);
                s_pendingPrefab = null;
                if (s_pendingManager != null)
                {
                    s_pendingManager.CompleteDeferredSpawn(boss);
                    s_pendingManager = null;
                }
                else if (boss != null)
                {
                    BossRaidCommerceTargetBridge.AssignCommerceTargets(boss);
                }

                return;
            }

            if (attempt < 48)
            {
                SceneDeferredInvoke.NextFrame(() => TryCompletePendingSpawn(attempt + 1));
            }
        }

        /// <summary>The raid is over before the hero reached the market: its boss no longer waits for them there.</summary>
        public static void ForgetPendingSpawn()
        {
            s_pendingPrefab = null;
            s_pendingManager = null;
        }

        public static bool HasPendingSpawn()
        {
            return s_pendingPrefab != null;
        }

        public static void TryCompletePendingSpawnFromRetry()
        {
            if (s_pendingPrefab == null)
            {
                return;
            }

            TryCompletePendingSpawn(0);
        }

        private static bool TryResolveCommerceSpawnPosition(out Vector3 spawnPosition, out Scene targetScene)
        {
            spawnPosition = Vector3.zero;
            targetScene = default;

            Scene cityIndoor = SceneManager.GetSceneByName(CityNavContext.CityIndoorSceneName);
            if (!cityIndoor.IsValid() || !cityIndoor.isLoaded)
            {
                return false;
            }

            targetScene = cityIndoor;
            Transform raidSpawn = FindNamedInScene(cityIndoor, "RaidSpawnPoint");
            if (raidSpawn != null)
            {
                spawnPosition = raidSpawn.position;
                return true;
            }

            Transform commercial = FindNamedInScene(cityIndoor, "CommercialZone");
            if (commercial != null)
            {
                spawnPosition = commercial.position + new Vector3(4f, 0f, 0f);
                return true;
            }

            return false;
        }

        private static Transform FindNamedInScene(Scene scene, string objectName)
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                Transform[] all = roots[r].GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < all.Length; i++)
                {
                    if (string.Equals(all[i].name, objectName, System.StringComparison.Ordinal))
                    {
                        return all[i];
                    }
                }
            }

            return null;
        }

        private static RaidBossEnemy SpawnAt(Vector3 spawnPosition, Scene targetScene, RaidBossEnemy prefab)
        {
            RaidBossEnemy boss = Object.Instantiate(prefab, spawnPosition, Quaternion.identity);
            if (targetScene.IsValid())
            {
                SceneManager.MoveGameObjectToScene(boss.gameObject, targetScene);
            }

            BossRaidCommerceTargetBridge.AssignCommerceTargets(boss);
            return boss;
        }
    }
}
