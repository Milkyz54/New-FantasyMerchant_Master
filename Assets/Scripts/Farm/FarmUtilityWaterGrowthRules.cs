using FantasyMerchant.Utilities;

namespace FantasyMerchant.Farm
{
    /// <summary>§U4 — apply water yield scale only after §U-B is engaged (unlocked or built).</summary>
    public static class FarmUtilityWaterGrowthRules
    {
        public static bool ShouldApplyWaterYieldScale()
        {
            return UtilityBlueprintRegistry.IsUnlocked("UT003")
                || UtilityBlueprintRegistry.IsBuilt("UT003");
        }

        public static float ApplyToGrowthMultiplier(float growthMultiplier)
        {
            if (!ShouldApplyWaterYieldScale())
            {
                return growthMultiplier;
            }

            return growthMultiplier * UtilityUbServicesAccessBridge.GetFarmYieldMultiplier();
        }
    }
}
