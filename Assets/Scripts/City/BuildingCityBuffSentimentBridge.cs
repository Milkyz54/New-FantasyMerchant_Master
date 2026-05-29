namespace FantasyMerchant.City
{
    /// <summary>Flat happiness bonus from amusement buildings (P2 cap).</summary>
    public static class BuildingCityBuffSentimentBridge
    {
        public static float GetSentimentBonusPoints()
        {
            return BuildingCityBuffP2RuntimeStore.HappinessFlat;
        }
    }
}
