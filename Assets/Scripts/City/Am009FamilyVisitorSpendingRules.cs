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

        /// <summary>V9 Q19 — incomePerDay + family bonus ≤ incomePerDay × 1.25 per AM009 (TARGET, pending simulation).</summary>
        public const float MaxDailyIncomeRatio = 1.25f;

        /// <summary>AM009 incomePerDay from BuildingDB (144 per §9.3); 0 if missing.</summary>
        public static int ResolveAm009IncomePerDay()
        {
            BuildingDataCatalog.EnsureLoaded();
            return BuildingDataCatalog.TryGetBuilding(Am009FamilyVisitorWindowRules.BuildingId, out BuildingEntryJson def) && def != null
                ? Mathf.Max(0, def.incomePerDay)
                : 0;
        }

        /// <summary>Clamp the family bonus so each undamaged AM009 earns at most incomePerDay × 1.25 in total per day.</summary>
        public static int ClampBonusToDailyIncomeCap(int rawBonus, int undamagedCopies, int incomePerDay)
        {
            if (rawBonus <= 0 || undamagedCopies <= 0)
            {
                return 0;
            }

            int perCopyCap = Mathf.FloorToInt(incomePerDay * MaxDailyIncomeRatio) - incomePerDay;
            long cap = (long)Mathf.Max(0, perCopyCap) * undamagedCopies;
            return (int)System.Math.Min(rawBonus, cap);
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
