using FantasyMerchant.Utilities;

namespace FantasyMerchant.Farm
{
    /// <summary>§U4-R2 — suffix for farm prompts when Water (UT003) yield scale is active.</summary>
    public static class FarmUtilityWaterGrowthPromptRules
    {
        public static string FormatGrowthPromptSuffix()
        {
            if (!FarmUtilityWaterGrowthRules.ShouldApplyWaterYieldScale())
            {
                return string.Empty;
            }

            float scale = UtilityUbServicesAccessBridge.GetFarmYieldMultiplier();
            WaterService water = UtilityUbServicesAccessBridge.GetWater();
            int tier = water != null ? water.Tier : 0;
            return $" · water ×{scale:0.##} (T{tier})";
        }
    }
}
