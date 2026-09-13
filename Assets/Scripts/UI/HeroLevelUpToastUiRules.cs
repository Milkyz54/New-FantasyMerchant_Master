using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Toast copy + gating for <see cref="HeroLevelUpToastBridge"/> (HS7).</summary>
    public static class HeroLevelUpToastUiRules
    {
        public const float ToastDurationSeconds = 2f;
        public const float FadeOutSeconds = 0.35f;

        public static bool ShouldShowHeroLevelUpToast(int newLevel, int maxLevel)
        {
            return newLevel > 0 && newLevel < Mathf.Max(1, maxLevel);
        }

        public static bool ShouldShowSkillLevelUpToast(int newLevel, SkillTrack track)
        {
            return newLevel > 0 && newLevel < SkillProgressionRules.GetMaxLevel(track);
        }

        public static string FormatHeroLevelUp(string heroName, int level)
        {
            string name = string.IsNullOrWhiteSpace(heroName) ? "Hero" : heroName.Trim();
            return $"{name} Level Up! Lv.{level}";
        }

        public static string FormatFarmingSkillLevelUp(int level)
        {
            return $"Farming Skill Lv.{level}";
        }

        public static string FormatFishingSkillLevelUp(int level)
        {
            return $"Fishing Skill Lv.{level}";
        }

        public static bool ShouldShowMerchantLevelUpToast(int newLevel, int maxLevel)
        {
            return newLevel >= 2 && newLevel <= Mathf.Max(1, maxLevel);
        }

        public static string FormatMerchantLevelUp(int level)
        {
            return $"Merchant Level Up! Lv.{level}";
        }
    }
}
