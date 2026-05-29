using FantasyMerchant.Map;

namespace FantasyMerchant.Environment
{
    /// <summary>Night Market + Zincrae gameplay live in CityIndoor only — not Main overworld (§HS10).</summary>
    public static class NightMarketSceneScopeRules
    {
        public static bool IsNightMarketGameplayScene(string sceneName)
        {
            return string.Equals(
                sceneName,
                CityNavContext.CityIndoorSceneName,
                System.StringComparison.OrdinalIgnoreCase);
        }
    }
}
