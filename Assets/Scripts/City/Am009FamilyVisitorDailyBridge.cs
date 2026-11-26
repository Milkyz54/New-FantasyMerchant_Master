using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>§P5-D — computes + records AM009 family tourism bonus before daily summary.</summary>
    public static class Am009FamilyVisitorDailyBridge
    {
        public static int TryApplyDailyFamilyTourismBonus()
        {
            return TryApplyForConcludingDay(ResolveConcludingDayIndex());
        }

        /// <summary>Apply bonus for the day being concluded (before <see cref="DailyCycleSystem.AdvanceDay"/>).</summary>
        public static int TryApplyForConcludingDay(int concludingDayIndex)
        {
            if (concludingDayIndex < 0)
            {
                return 0;
            }

            if (!Am009FamilyVisitorDailyApplyDedupRules.CanApplyForDay(concludingDayIndex))
            {
                return 0;
            }

            // V9 §25 — building income is paid only on a real play day (active income >= 150).
            if (!ActivePlayDayTracker.IsActivePlayDay())
            {
                Am009FamilyVisitorDailySummaryStore.SetBonus(0);
                return 0;
            }

            if (!Am009FamilyVisitorActiveRules.HasActiveAm009())
            {
                Am009FamilyVisitorDailySummaryStore.SetBonus(0);
                return 0;
            }

            int happiness = ResolveHappinessPercent();
            float tourismScale = BuildingCityBuffTourismBridge.GetTourismMultiplier();
            int baseSpending = Am009FamilyVisitorSpendingRules.ComputeBaseDailySpending(happiness, tourismScale);
            int bonus = Am009FamilyVisitorSpendingRules.ComputeFamilyTourismBonus(baseSpending, true);
            // V9 Q19: incomePerDay (144) + bonus ≤ 144 × 1.25 per undamaged AM009.
            bonus = Am009FamilyVisitorSpendingRules.ClampBonusToDailyIncomeCap(
                bonus,
                Am009FamilyVisitorActiveRules.CountPlacedAm009(),
                Am009FamilyVisitorSpendingRules.ResolveAm009IncomePerDay());
            if (bonus <= 0)
            {
                Am009FamilyVisitorDailySummaryStore.SetBonus(0);
                return 0;
            }

            ILedgerSystem ledger = LedgerSystem.Instance;
            if (ledger != null)
            {
                ledger.RecordIncome("Am009FamilyTourism", bonus);
            }

            Am009FamilyVisitorDailySummaryStore.SetBonus(bonus);
            Am009FamilyVisitorDailyApplyDedupRules.MarkAppliedForDay(concludingDayIndex);
            return bonus;
        }

        public static int ResolveConcludingDayIndex()
        {
            DailyCycleSystem cycle = DailyCycleSystem.Instance;
            if (cycle != null)
            {
                return cycle.TotalDaysElapsed;
            }

            GameClock clock = Object.FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);
            if (clock != null)
            {
                return Mathf.Max(0, clock.Day - 1);
            }

            TimeSystem legacy = Object.FindFirstObjectByType<TimeSystem>(FindObjectsInactive.Include);
            return legacy != null ? legacy.CurrentDay : 0;
        }

        private static int ResolveHappinessPercent()
        {
            CityScoreManager scores = CityScoreManager.Instance;
            if (scores == null)
            {
                return 0;
            }

            return Mathf.Clamp(Mathf.RoundToInt(scores.GetLastSentimentScore()), 0, 100);
        }

    }
}
