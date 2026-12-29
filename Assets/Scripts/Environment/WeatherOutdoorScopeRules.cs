using FantasyMerchant.Map;

namespace FantasyMerchant.Environment
{
    /// <summary>
    /// V9 C07 / §20.6 — which places the weather can reach. Weather only touches walking speed and
    /// outdoor stamina; it never changes collision, so this is the whole definition of "outdoor".
    /// Pure rule: the caller passes the scene name and whether the hero stands in the house interior.
    /// </summary>
    public static class WeatherOutdoorScopeRules
    {
        /// <summary>
        /// Main, ForestZone, LakeZone and OpenSea are under open sky. Everything else - CityIndoor, Barn, the
        /// fifteen ShopInterior_* scenes and Dungeon - is sheltered, and so is the house interior,
        /// which matters because entering the house does NOT change the scene: it builds
        /// HouseInterior_Runtime while the active scene is still Main. Checking the scene name alone
        /// would rain on the hero indoors.
        /// An unknown or empty scene name counts as sheltered, so synthetic test scenes stay at x1.
        /// </summary>
        public static bool IsOutdoor(string activeSceneName, bool insideHouseInterior)
        {
            if (insideHouseInterior || string.IsNullOrWhiteSpace(activeSceneName))
            {
                return false;
            }

            return Matches(activeSceneName, CityNavContext.MainSceneName)
                || Matches(activeSceneName, ForestNavContext.ForestSceneName)
                || Matches(activeSceneName, LakeNavContext.LakeSceneName)
                || Matches(activeSceneName, Sea.SeaNow.Scene)
                || Matches(activeSceneName, Plumhollow.PlumTown.Scene);
        }

        private static bool Matches(string sceneName, string known)
        {
            return string.Equals(sceneName, known, System.StringComparison.OrdinalIgnoreCase);
        }
    }
}
