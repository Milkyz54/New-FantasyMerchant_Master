using System;
using FantasyMerchant.Environment;

namespace FantasyMerchant.Farm
{
    /// <summary>§4–§7 per-crop growth speed by season (SeasonSystem_FarmAndCraft.md).</summary>
    public static class SeasonalCropGrowthRules
    {
        /// <summary>Daily growth speed multiplier (1.2 = +20% faster).</summary>
        public static float GetDailyGrowthSpeedMultiplier(string cropId, SeasonType season)
        {
            if (string.IsNullOrWhiteSpace(cropId))
            {
                return 1f;
            }

            return season switch
            {
                SeasonType.Summer => GetSummerBoost(cropId),
                SeasonType.Rainy => GetRainyBoost(cropId),
                SeasonType.Winter => GetWinterBoost(cropId),
                _ => 1f
            };
        }

        private static float GetSummerBoost(string cropId)
        {
            if (IsCrop(cropId, "Tomato") || IsCrop(cropId, "Chili") || IsCrop(cropId, "BellPepper") || IsCrop(cropId, "Grape"))
            {
                return 1.2f;
            }

            return 1f;
        }

        private static float GetRainyBoost(string cropId)
        {
            if (IsCrop(cropId, "Cucumber") || IsCrop(cropId, "RedBean") || IsCrop(cropId, "Lettuce"))
            {
                return 1.25f;
            }

            return 1f;
        }

        private static float GetWinterBoost(string cropId)
        {
            if (IsCrop(cropId, "Lettuce") || IsCrop(cropId, "Apple"))
            {
                return 1.1f;
            }

            return 1f;
        }

        private static bool IsCrop(string cropId, string expected) =>
            string.Equals(cropId.Trim(), expected, StringComparison.OrdinalIgnoreCase);
    }
}
