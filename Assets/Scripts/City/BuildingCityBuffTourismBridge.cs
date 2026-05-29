namespace FantasyMerchant.City
{
    /// <summary>AM007 tourism percent → visitor scale (P2).</summary>
    public static class BuildingCityBuffTourismBridge
    {
        public static float GetTourismMultiplier()
        {
            int percent = BuildingCityBuffP2RuntimeStore.TourismPercent;
            return percent <= 0 ? 1f : 1f + percent / 100f;
        }
    }
}
