using System;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>Farming skill EXP amounts from <see cref="HeroProgressionDataCatalog.SkillProgression"/> (§HS8b).</summary>
    public static class FarmingSkillExpRules
    {
        public static int ResolvePlantExp(string cropId, int growDays, int farmingLevelBeforeGrant)
        {
            FarmingSkillConfigJson config = HeroProgressionDataCatalog.SkillProgression?.farming;
            if (config == null)
            {
                return 0;
            }

            int baseExp = ResolveCropOverridePlantExp(config, cropId);
            if (baseExp < 0)
            {
                baseExp = LookupGrowDaysExp(config.plantExpByGrowDays, growDays);
            }

            return ApplyExpMultiplier(config, farmingLevelBeforeGrant, baseExp);
        }

        public static int ResolveHarvestExp(string cropId, int growDays, int farmingLevelBeforeGrant)
        {
            FarmingSkillConfigJson config = HeroProgressionDataCatalog.SkillProgression?.farming;
            if (config == null)
            {
                return 0;
            }

            int baseExp = ResolveCropOverrideHarvestExp(config, cropId);
            if (baseExp < 0)
            {
                baseExp = LookupGrowDaysExp(config.harvestExpByGrowDays, growDays);
            }

            return ApplyExpMultiplier(config, farmingLevelBeforeGrant, baseExp);
        }

        private static int ResolveCropOverridePlantExp(FarmingSkillConfigJson config, string cropId)
        {
            if (config.cropOverrides == null || string.IsNullOrWhiteSpace(cropId))
            {
                return -1;
            }

            for (int i = 0; i < config.cropOverrides.Length; i++)
            {
                CropSkillOverrideRowJson row = config.cropOverrides[i];
                if (row != null && string.Equals(row.cropId, cropId.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return Mathf.Max(0, row.plantExp);
                }
            }

            return -1;
        }

        private static int ResolveCropOverrideHarvestExp(FarmingSkillConfigJson config, string cropId)
        {
            if (config.cropOverrides == null || string.IsNullOrWhiteSpace(cropId))
            {
                return -1;
            }

            for (int i = 0; i < config.cropOverrides.Length; i++)
            {
                CropSkillOverrideRowJson row = config.cropOverrides[i];
                if (row != null && string.Equals(row.cropId, cropId.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return Mathf.Max(0, row.harvestExp);
                }
            }

            return -1;
        }

        private static int LookupGrowDaysExp(GrowDaysExpRowJson[] rows, int growDays)
        {
            if (rows == null || rows.Length == 0)
            {
                return 0;
            }

            int days = Mathf.Max(1, growDays);
            int bestExp = 0;
            int bestDays = -1;
            for (int i = 0; i < rows.Length; i++)
            {
                GrowDaysExpRowJson row = rows[i];
                if (row == null)
                {
                    continue;
                }

                if (row.growDays == days)
                {
                    return Mathf.Max(0, row.exp);
                }

                if (row.growDays <= days && row.growDays > bestDays)
                {
                    bestDays = row.growDays;
                    bestExp = Mathf.Max(0, row.exp);
                }
            }

            return bestExp;
        }

        private static int ApplyExpMultiplier(FarmingSkillConfigJson config, int farmingLevel, int baseExp)
        {
            if (baseExp <= 0)
            {
                return 0;
            }

            float mult = GetExpMultiplier(config?.milestoneBonuses, farmingLevel);
            return Mathf.Max(0, Mathf.RoundToInt(baseExp * mult));
        }

        internal static float GetExpMultiplier(SkillMilestoneBonusJson[] milestones, int skillLevel)
        {
            if (milestones == null || skillLevel < 1)
            {
                return 1f;
            }

            float mult = 1f;
            for (int i = 0; i < milestones.Length; i++)
            {
                SkillMilestoneBonusJson row = milestones[i];
                if (row == null || row.level > skillLevel)
                {
                    continue;
                }

                if (string.Equals(row.type, "exp_multiplier", StringComparison.OrdinalIgnoreCase))
                {
                    mult = Mathf.Max(mult, row.value);
                }
            }

            return mult;
        }
    }
}
