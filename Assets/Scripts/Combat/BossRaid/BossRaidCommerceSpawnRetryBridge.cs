using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Combat.BossRaid
{
    /// <summary>Retries commerce boss spawn after CityIndoor layout/bootstrap finishes.</summary>
    public static class BossRaidCommerceSpawnRetryBridge
    {
        private const int MaxDeferredAttempts = 48;
        private static bool s_hooked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (s_hooked)
            {
                return;
            }

            s_hooked = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        public static void OnCityIndoorReady()
        {
            Scene cityIndoor = SceneManager.GetSceneByName(CityNavContext.CityIndoorSceneName);
            if (!cityIndoor.IsValid() || !cityIndoor.isLoaded)
            {
                return;
            }

            ScheduleRetries(0);
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!scene.IsValid()
                || !string.Equals(scene.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            ScheduleRetries(0);
        }

        private static void ScheduleRetries(int attempt)
        {
            SceneDeferredInvoke.NextFrame(() => RunRetryPass(attempt));
        }

        private static void RunRetryPass(int attempt)
        {
            BossRaidCommerceSpawnBridge.TryCompletePendingSpawnFromRetry();
            BossRaidManager manager = Object.FindFirstObjectByType<BossRaidManager>(FindObjectsInactive.Include);
            manager?.TryCommerceRespawnIfMissing();

            if (attempt >= MaxDeferredAttempts)
            {
                return;
            }

            if (BossRaidCommerceSpawnBridge.HasPendingSpawn()
                || (manager != null && manager.State == BossRaidManager.RaidState.Active && !manager.HasActiveBoss))
            {
                ScheduleRetries(attempt + 1);
            }
        }
    }
}
