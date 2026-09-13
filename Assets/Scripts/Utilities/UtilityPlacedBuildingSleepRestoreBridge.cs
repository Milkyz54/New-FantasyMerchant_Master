using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Utilities
{
    /// <summary>Re-spawns utility markers after Sleep save when CityIndoor is still the active scene.</summary>
    public static class UtilityPlacedBuildingSleepRestoreBridge
    {
        public static void TryReapplyCityIndoorMarkers(Scene scene)
        {
            if (UtilityPlacedBuildingRestoreBridge.SuppressRestoreForTests
                || !scene.IsValid()
                || !UtilityPlacedBuildingSaveBridge.TryLoad(out _))
            {
                return;
            }

            UtilityPlacedBuildingSaveBridge.ApplyRestoreToScene(scene);
            FantasyMerchant.Environment.NightMarketRuntimeResyncBridge.Resync(scene);
        }

        public static void TryReapplyActiveCityIndoorAfterSleep()
        {
            Scene active = SceneManager.GetActiveScene();
            TryReapplyCityIndoorMarkers(active);
        }
    }
}
