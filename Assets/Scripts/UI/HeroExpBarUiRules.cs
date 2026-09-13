using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Layout + labels for <see cref="HeroExpBar"/> (HS7).</summary>
    public static class HeroExpBarUiRules
    {
        public const float SideInsetPixels = 16f;
        public const float BottomInsetPixels = 20f;
        public const float RowHeightPixels = 40f;
        public const int PortraitPixels = 40;
        public const float BarHeightPixels = 18f;
        public const float LevelColumnWidthPixels = 64f;
        public const float PercentColumnWidthPixels = 52f;

        public static readonly Color BarFillColor = HeroDetailPanelUiRules.HeroBarColor;
        public static readonly Color BarMaxColor = HeroDetailPanelUiRules.HeroBarMaxColor;

        public static string FormatLevelLabel(int level, int maxLevel, bool isMax)
        {
            if (isMax)
            {
                return "MAX";
            }

            int clampedMax = Mathf.Max(1, maxLevel);
            return $"Lv.{Mathf.Clamp(level, 1, clampedMax)}";
        }

        public static string FormatPercentSuffix(bool isMax, float fill01)
        {
            return HeroDetailPanelUiRules.FormatPercentLabel(isMax, fill01);
        }

        public static SkillProgressionRules.ExpProgress GetActiveHeroProgress(string heroId, HeroProgressionSystem progression)
        {
            int totalExp = progression != null ? progression.GetTotalExp(heroId) : 0;
            return HeroDetailPanelUiRules.GetHeroProgress(totalExp);
        }
    }
}
