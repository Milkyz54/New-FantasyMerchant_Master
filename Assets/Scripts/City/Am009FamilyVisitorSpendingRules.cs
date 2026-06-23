using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>§P5-D — family visitor ×1.3 daily spending math (pure rules for tests + bridge).</summary>
    public static class Am009FamilyVisitorSpendingRules
    {
        public static int EstimateDayVisitors(int happinessPercent)
        {
            return Mathf.Clamp(40 + happinessPercent / 2, 0, 200);
        }

        public static int ComputeBaseDailySpending(int happinessPercent, float tourismMultiplier)
        {
            int visitors = Mathf.RoundToInt(EstimateDayVisitors(happinessPercent) * Mathf.Max(1f, tourismMultiplier));
            return visitors * Am009FamilyVisitorWindowRules.GoldPerVisitorPerDay;
        }

        public static int ApplyFamilyVisitorMultiplier(int baseSpending, bool hasAm009)
        {
            if (baseSpending <= 0)
            {
                return 0;
            }

            if (!hasAm009)
            {
                return baseSpending;
            }

            return Mathf.RoundToInt(baseSpending * Am009FamilyVisitorWindowRules.FamilyVisitorMultiplier);
        }

        public static int ComputeFamilyTourismBonus(int baseSpending, bool hasAm009)
        {
            if (!hasAm009 || baseSpending <= 0)
            {
                return 0;
            }

            int adjusted = ApplyFamilyVisitorMultiplier(baseSpending, true);
            return Mathf.Max(0, adjusted - baseSpending);
        }
    }
}
