using FantasyMerchant.City;
using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// Farming Lv.5 double crop +5%, Lv.10 growing time -10%, Lv.20 Golden Harvest x2 (Hero_System_Design_v1_7,
    /// SkillProgressionData) and the RD001 fertilizer. Only the Lv.15 EXP row was ever read.
    /// </summary>
    public static class FarmGrowthAndHarvestBonusRules
    {
        public static float GrowthSpeed(float growTimeReduction, float fertilizerSpeed)
        {
            float shorter = 1f / Mathf.Max(0.1f, 1f - Mathf.Clamp(growTimeReduction, 0f, 0.9f));
            return shorter * Mathf.Max(1f, fertilizerSpeed);
        }

        /// <param name="roll01">A roll from 0 up to (not including) 1, for the double crop.</param>
        public static int ResolveYield(int baseYield, float doubleChance, float goldenMultiplier, float roll01)
        {
            int yield = Mathf.Max(1, baseYield);
            if (goldenMultiplier > 1f)
            {
                yield = Mathf.RoundToInt(yield * goldenMultiplier);
            }

            return roll01 < doubleChance ? yield * 2 : yield;
        }

        public static float GrowthSpeedNow() =>
            GrowthSpeed(SkillMilestoneBonusRules.FarmingBonusNow(SkillMilestoneBonusRules.GrowTimeReduction),
                ResearchBuildingRules.FarmGrowthSpeedNow());

        public static int ResolveYieldNow(int baseYield) =>
            ResolveYield(baseYield,
                SkillMilestoneBonusRules.FarmingBonusNow(SkillMilestoneBonusRules.DoubleCropChance),
                SkillMilestoneBonusRules.FarmingBonusNow(SkillMilestoneBonusRules.GoldenHarvest),
                Random.value);
    }
}
