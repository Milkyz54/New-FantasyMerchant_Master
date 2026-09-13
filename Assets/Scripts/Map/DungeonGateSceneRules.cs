using System;

namespace FantasyMerchant.Map
{
    /// <summary>Dungeon entry is only valid from the forest zone (not CityIndoor / shops / Main hub).</summary>
    public static class DungeonGateSceneRules
    {
        public static bool IsDungeonEntryAllowedInScene(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                return false;
            }

            return string.Equals(sceneName.Trim(), ForestNavContext.ForestSceneName, StringComparison.OrdinalIgnoreCase);
        }
    }
}
