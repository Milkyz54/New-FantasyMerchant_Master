using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.City
{
    /// <summary>Which scenes allow FP001 / AF001 world placement (Main farm yard + CityIndoor commercial hall).</summary>
    public static class BuildingPlacementSceneRules
    {
        public static bool IsPlacementAllowed(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                return false;
            }

            return string.Equals(sceneName, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase)
                   || string.Equals(sceneName, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsPlacementAllowedInActiveScene()
        {
            Scene active = SceneManager.GetActiveScene();
            return active.IsValid() && IsPlacementAllowed(active.name);
        }

        /// <summary>Ensures world markers live in the active placement scene (not DontDestroyOnLoad).</summary>
        public static void AttachMarkerToActivePlacementScene(GameObject marker)
        {
            if (marker == null)
            {
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            if (!active.IsValid() || !IsPlacementAllowed(active.name))
            {
                return;
            }

            if (marker.scene != active)
            {
                SceneManager.MoveGameObjectToScene(marker, active);
            }
        }
    }
}
