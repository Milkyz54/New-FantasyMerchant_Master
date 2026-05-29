using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.City
{
    /// <summary>Which scene owns a placed-building world marker (Main farm yard vs CityIndoor hall).</summary>
    public static class BuildingPlacementVisualScope
    {
        public static string CaptureActiveSceneName()
        {
            Scene active = SceneManager.GetActiveScene();
            if (!active.IsValid() || string.IsNullOrWhiteSpace(active.name))
            {
                return CityNavContext.MainSceneName;
            }

            return active.name;
        }

        public static bool BelongsToActiveScene(string placementSceneName)
        {
            string owner = string.IsNullOrWhiteSpace(placementSceneName)
                ? CityNavContext.MainSceneName
                : placementSceneName.Trim();

            Scene active = SceneManager.GetActiveScene();
            if (!active.IsValid() || string.IsNullOrWhiteSpace(active.name))
            {
                return string.Equals(owner, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase);
            }

            return string.Equals(active.name, owner, System.StringComparison.OrdinalIgnoreCase);
        }
    }
}
