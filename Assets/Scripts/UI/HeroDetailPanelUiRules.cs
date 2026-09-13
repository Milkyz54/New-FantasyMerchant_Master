using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.UI
{
    public enum HeroDetailBarKind
    {
        MerchantLevel,
        HeroLevel,
        FarmingSkill,
        FishingSkill
    }

    /// <summary>Formatting + colors for <see cref="HeroDetailPanel"/> (HS6b).</summary>
    public static class HeroDetailPanelUiRules
    {
        public const int DefaultMaxLevel = 20;

        public static readonly Color HeroBarColor = new Color(0.92f, 0.68f, 0.12f, 1f);
        public static readonly Color HeroBarMaxColor = new Color(1f, 0.94f, 0.55f, 1f);
        public static readonly Color FarmingBarColor = new Color(0.22f, 0.72f, 0.34f, 1f);
        public static readonly Color FarmingBarMaxColor = new Color(0.55f, 0.95f, 0.62f, 1f);
        public static readonly Color FishingBarColor = new Color(0.24f, 0.58f, 0.95f, 1f);
        public static readonly Color FishingBarMaxColor = new Color(0.62f, 0.86f, 1f, 1f);

        public static string FormatTitleLine(string heroName, int level, string grade, int maxLevel)
        {
            string name = string.IsNullOrWhiteSpace(heroName) ? "Hero" : heroName.Trim();
            string gradeText = string.IsNullOrWhiteSpace(grade) ? "—" : grade.Trim();
            int clampedMax = Mathf.Max(1, maxLevel);
            int heroLv = Mathf.Clamp(level, 1, clampedMax);
            return $"{name} — Hero Lv.{heroLv} ({gradeText})";
        }

        public static string FormatTrackLabel(HeroDetailBarKind kind)
        {
            switch (kind)
            {
                case HeroDetailBarKind.MerchantLevel:
                    return "Shop Level (Merchant)";
                case HeroDetailBarKind.FarmingSkill:
                    return "Farming Skill";
                case HeroDetailBarKind.FishingSkill:
                    return "Fishing Skill";
                default:
                    return "Hero Level";
            }
        }

        public static string FormatLevelFraction(int level, int maxLevel)
        {
            int clampedMax = Mathf.Max(1, maxLevel);
            return $"Lv. {Mathf.Clamp(level, 1, clampedMax)} / {clampedMax}";
        }

        public static string FormatPercentLabel(bool isMax, float fill01)
        {
            if (isMax)
            {
                return "MAX";
            }

            int pct = Mathf.Clamp(Mathf.RoundToInt(fill01 * 100f), 0, 99);
            return $"{pct}%";
        }

        public static string FormatExpLine(HeroDetailBarKind kind, bool isMax, int expInLevel, int expNeededInLevel)
        {
            if (isMax)
            {
                return string.Empty;
            }

            string numbers = $"EXP: {expInLevel:N0} / {expNeededInLevel:N0}";
            if (kind == HeroDetailBarKind.MerchantLevel)
            {
                return HeroDetailPanelMerchantUiRules.FormatExpLine(isMax, expInLevel, expNeededInLevel);
            }

            if (kind == HeroDetailBarKind.HeroLevel)
            {
                return numbers + " (monster kills)";
            }

            return numbers;
        }

        public static Color GetBarColor(HeroDetailBarKind kind, bool isMax)
        {
            switch (kind)
            {
                case HeroDetailBarKind.MerchantLevel:
                    return HeroDetailPanelMerchantUiRules.GetBarColor(isMax);
                case HeroDetailBarKind.FarmingSkill:
                    return isMax ? FarmingBarMaxColor : FarmingBarColor;
                case HeroDetailBarKind.FishingSkill:
                    return isMax ? FishingBarMaxColor : FishingBarColor;
                default:
                    return isMax ? HeroBarMaxColor : HeroBarColor;
            }
        }

        public static SkillProgressionRules.ExpProgress GetHeroProgress(int totalExp)
        {
            HeroProgressionRootJson data = HeroProgressionDataCatalog.HeroProgression;
            int maxLevel = data != null ? Mathf.Max(1, data.maxLevel) : DefaultMaxLevel;
            int[] thresholds = data?.levelThresholds;
            return SkillProgressionRules.GetProgress(thresholds, maxLevel, totalExp);
        }

        public static SkillProgressionRules.ExpProgress GetSkillProgress(SkillTrack track, int totalExp)
        {
            return SkillProgressionRules.GetProgress(track, totalExp);
        }
    }
}
