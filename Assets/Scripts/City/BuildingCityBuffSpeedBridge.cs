namespace FantasyMerchant.City
{
    /// <summary>AM010 speed percent → move speed scale (P2).</summary>
    public static class BuildingCityBuffSpeedBridge
    {
        public static float GetSpeedMultiplier()
        {
            int percent = BuildingCityBuffP2RuntimeStore.SpeedPercent;
            return percent <= 0 ? 1f : 1f + percent / 100f;
        }
    }
}
