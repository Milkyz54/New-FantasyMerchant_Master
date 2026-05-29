using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Environment
{
    /// <summary>Re-wires night market visuals after utility tier restore (§HS10 save/load).</summary>
    public static class NightMarketRuntimeResyncBridge
    {
        public static void Resync(Scene scene)
        {
            if (!scene.IsValid() || !IsSupportedCityScene(scene.name))
            {
                return;
            }

            NightMarketRuntimeBootstrap.TryApply(scene);

            NightMarketController controller = Object.FindFirstObjectByType<NightMarketController>(FindObjectsInactive.Include);
            controller?.SyncFromClock();
        }

        public static void ResyncActiveScene()
        {
            Resync(SceneManager.GetActiveScene());
        }

        private static bool IsSupportedCityScene(string sceneName)
        {
            return NightMarketSceneScopeRules.IsNightMarketGameplayScene(sceneName);
        }
    }
}
