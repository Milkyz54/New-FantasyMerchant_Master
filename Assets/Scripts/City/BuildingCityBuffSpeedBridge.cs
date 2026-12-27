namespace FantasyMerchant.City
{
    /// <summary>AM010 speed percent → move speed scale (P2), and the tenth that AM006 adds to everything, last of all.</summary>
    public static class BuildingCityBuffSpeedBridge
    {
        public static float GetSpeedMultiplier()
        {
            int percent = BuildingCityBuffP2RuntimeStore.SpeedPercent;
            return (percent <= 0 ? 1f : 1f + percent / 100f) * (1f + BuildingCityBuffP2RuntimeStore.AllStatsPercent / 100f);
        }
    }
}
