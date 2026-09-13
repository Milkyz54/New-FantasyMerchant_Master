using System;
using FantasyMerchant.Map;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-A — Trade Zone = CityIndoor commerce (Main play area is Farm zone).</summary>
    public static class CoachMarkTradeZoneAdvanceRules
    {
        public static bool IsInTradeZoneContext()
        {
            Scene scene = SceneManager.GetActiveScene();
            string sceneName = scene.IsValid() ? scene.name : string.Empty;
            ZoneType zone = MapZoneManager.Instance != null
                ? MapZoneManager.Instance.CurrentZone
                : ZoneType.Path;
            return IsInTradeZoneContext(sceneName, zone);
        }

        public static bool IsInTradeZoneContext(string activeSceneName, ZoneType currentZone)
        {
            if (!string.IsNullOrWhiteSpace(activeSceneName)
                && string.Equals(
                    activeSceneName.Trim(),
                    CityNavContext.CityIndoorSceneName,
                    StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return currentZone == ZoneType.City;
        }
    }
}
