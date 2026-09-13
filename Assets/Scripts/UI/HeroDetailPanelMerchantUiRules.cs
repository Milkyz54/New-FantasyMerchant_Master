using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Merchant Level bar on <see cref="HeroDetailPanel"/> (MP1 display).</summary>
    public static class HeroDetailPanelMerchantUiRules
    {
        public static readonly Color MerchantBarColor = new Color(0.78f, 0.42f, 0.88f, 1f);
        public static readonly Color MerchantBarMaxColor = new Color(0.92f, 0.72f, 0.98f, 1f);

        public static SkillProgressionRules.ExpProgress GetMerchantProgress(int totalExp)
        {
            return MerchantProgressionRules.GetProgress(totalExp);
        }

        public static string FormatExpLine(bool isMax, int expInLevel, int expNeededInLevel)
        {
            if (isMax)
            {
                return string.Empty;
            }

            return $"EXP: {expInLevel:N0} / {expNeededInLevel:N0} (merchant)";
        }

        public static Color GetBarColor(bool isMax)
        {
            return isMax ? MerchantBarMaxColor : MerchantBarColor;
        }
    }
}
