using System;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>
    /// The milestone rows of SkillProgressionData (Hero_System_Design_v1_7, Farming and Fishing Skill Milestone Bonus).
    /// Only exp_multiplier was ever read; the other six rows were data nobody used.
    /// </summary>
    public static class SkillMilestoneBonusRules
    {
        public const string DoubleCropChance = "double_crop_chance";
        public const string GrowTimeReduction = "grow_time_reduction";
        public const string GoldenHarvest = "golden_harvest";
        public const string RareFishChance = "rare_fish_chance";
        public const string FishingTimeReduction = "fishing_time_reduction";
        public const string SpecialFishChance = "special_fish_chance";

        /// <returns>The value of the highest row of that type the level has reached, or 0 below the first one.</returns>
        public static float GetValue(SkillMilestoneBonusJson[] milestones, int level, string type)
        {
            float best = 0f;
            int bestLevel = int.MinValue;
            if (milestones == null || string.IsNullOrWhiteSpace(type))
            {
                return best;
            }

            for (int i = 0; i < milestones.Length; i++)
            {
                SkillMilestoneBonusJson row = milestones[i];
                if (row != null && row.level <= level && row.level > bestLevel
                    && string.Equals(row.type, type, StringComparison.OrdinalIgnoreCase))
                {
                    best = row.value;
                    bestLevel = row.level;
                }
            }

            return best;
        }

        public static float FarmingBonusNow(string type) =>
            GetValue(HeroProgressionDataCatalog.SkillProgression?.farming?.milestoneBonuses, LevelNow(farming: true), type);

        public static float FishingBonusNow(string type) =>
            GetValue(HeroProgressionDataCatalog.SkillProgression?.fishing?.milestoneBonuses, LevelNow(farming: false), type);

        private static int LevelNow(bool farming)
        {
            SkillProgressionSystem skills = SkillProgressionSystem.Instance;
            if (skills == null)
            {
                return 0;
            }

            string heroId = HeroUnlockStateSystem.Instance?.ActiveHeroId ?? HeroProgressionRules.MerchantHeroId;
            return Mathf.Max(0, farming ? skills.GetFarmingLevel(heroId) : skills.GetFishingLevel(heroId));
        }
    }
}
