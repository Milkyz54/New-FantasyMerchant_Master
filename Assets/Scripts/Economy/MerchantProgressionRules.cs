using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>Merchant Level 1–10 from total EXP (MP1 · design v1.1).</summary>
    public static class MerchantProgressionRules
    {
        public const int DefaultMaxLevel = 10;

        public static int GetMaxLevel()
        {
            MerchantProgressionRootJson data = MerchantProgressionDataCatalog.Data;
            return data != null ? Mathf.Max(1, data.maxLevel) : DefaultMaxLevel;
        }

        public static int[] GetLevelThresholds()
        {
            return MerchantProgressionDataCatalog.Data?.levelThresholds;
        }

        public static int GetLevelFromTotalExp(int totalExp)
        {
            return SkillProgressionRules.GetLevelFromTotalExp(
                GetLevelThresholds(),
                GetMaxLevel(),
                totalExp);
        }

        public static SkillProgressionRules.ExpProgress GetProgress(int totalExp)
        {
            return SkillProgressionRules.GetProgress(
                GetLevelThresholds(),
                GetMaxLevel(),
                totalExp);
        }

        /// <summary>Minimum total EXP for the given merchant level (1-based).</summary>
        public static int GetMinTotalExpForLevel(int level)
        {
            int[] thresholds = GetLevelThresholds();
            if (thresholds == null || thresholds.Length == 0)
            {
                return 0;
            }

            int index = Mathf.Clamp(level - 1, 0, thresholds.Length - 1);
            return Mathf.Max(0, thresholds[index]);
        }
    }
}
