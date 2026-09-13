namespace FantasyMerchant.Farm
{
    public static class FarmUtilityWaterGrowthMultiplier
    {
        public static float Apply(float growthMultiplier)
        {
            return FarmUtilityWaterGrowthRules.ApplyToGrowthMultiplier(growthMultiplier);
        }
    }
}
