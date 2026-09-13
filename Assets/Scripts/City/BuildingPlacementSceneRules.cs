using FantasyMerchant.Farm;
using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.City
{
    /// <summary>Farm plots (FP001 / AF001) on Main only; commercial buildings on CityIndoor only.</summary>
    public static class BuildingPlacementSceneRules
    {
        public static bool IsFarmPlacementBuilding(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return false;
            }

            return string.Equals(buildingId, FarmPlotWorldInteract.FarmPlotBuildingId, System.StringComparison.OrdinalIgnoreCase)
                   || string.Equals(buildingId, AnimalFarmSystem.LivestockPenBuildingId, System.StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsPlacementAllowed(string sceneName, string buildingId)
        {
            if (string.IsNullOrWhiteSpace(sceneName) || string.IsNullOrWhiteSpace(buildingId))
            {
                return false;
            }

            if (IsFarmPlacementBuilding(buildingId))
            {
                return string.Equals(sceneName, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase);
            }

            return string.Equals(sceneName, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsPlacementAllowed(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                return false;
            }

            return string.Equals(sceneName, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase)
                   || string.Equals(sceneName, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsPlacementAllowedInActiveScene(string buildingId)
        {
            Scene active = SceneManager.GetActiveScene();
            return active.IsValid() && IsPlacementAllowed(active.name, buildingId);
        }

        public static bool IsPlacementAllowedInActiveScene()
        {
            Scene active = SceneManager.GetActiveScene();
            return active.IsValid() && IsPlacementAllowed(active.name);
        }

        public static bool IsCommercialPlacementSceneActive()
        {
            Scene active = SceneManager.GetActiveScene();
            return active.IsValid()
                && string.Equals(active.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Ensures world markers live in the active placement scene (not DontDestroyOnLoad).</summary>
        public static void AttachMarkerToActivePlacementScene(GameObject marker)
        {
            if (marker == null)
            {
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            if (!active.IsValid())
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
