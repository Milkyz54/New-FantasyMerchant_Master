using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Map;

namespace FantasyMerchant.UI
{
    /// <summary>Visibility and formatting rules for the commerce-zone raid durability HUD.</summary>
    public static class CityRaidDurabilityHudRules
    {
        public const string DefaultCommerceTargetId = "CITY_MARKET_HALL";

        public static bool ShouldShow(string sceneName, BossRaidManager.RaidState raidState, bool bossPresent)
        {
            if (!IsCityIndoorScene(sceneName))
            {
                return false;
            }

            if (bossPresent)
            {
                return true;
            }

            return raidState == BossRaidManager.RaidState.Warning
                || raidState == BossRaidManager.RaidState.Active;
        }

        public static bool IsCityIndoorScene(string sceneName)
        {
            return !string.IsNullOrWhiteSpace(sceneName)
                && string.Equals(sceneName, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>A building known only by its code, like CITY_MARKET_HALL, is written as people say it: Market Hall.</summary>
        private static string Plain(string name)
        {
            if (name.IndexOf('_') < 0) return name;
            string words = name.StartsWith("CITY_", System.StringComparison.OrdinalIgnoreCase) ? name.Substring(5) : name;
            return System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(words.Replace('_', ' ').Trim().ToLowerInvariant());
        }

        public static string FormatDurabilityLine(string displayName, int current, int max)
        {
            string name = string.IsNullOrWhiteSpace(displayName) ? "Building" : Plain(displayName.Trim());
            int safeMax = max > 0 ? max : 1;
            int safeCur = UnityEngine.Mathf.Clamp(current, 0, safeMax);
            return $"{name}: {safeCur}/{safeMax}";
        }
    }
}
