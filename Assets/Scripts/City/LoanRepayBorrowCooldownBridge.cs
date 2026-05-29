using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>After full manual debt repayment, new loans are allowed from the next Sleep day onward.</summary>
    public static class LoanRepayBorrowCooldownBridge
    {
        private static int fullRepayCompletedDayIndex = -1;

        public static void NotifyFullDebtRepaid()
        {
            fullRepayCompletedDayIndex = ResolveDayIndex();
            Debug.Log(
                $"[LoanShark] Full debt repaid on day index {fullRepayCompletedDayIndex} — borrow again tomorrow.");
        }

        public static bool BlocksBorrowUntilNextDay()
        {
            int today = ResolveDayIndex();
            return fullRepayCompletedDayIndex >= 0 && today == fullRepayCompletedDayIndex;
        }

        public static void ResetForTests()
        {
            fullRepayCompletedDayIndex = -1;
        }

        private static int ResolveDayIndex()
        {
            DailyCycleSystem cycle = DailyCycleSystem.Instance ??
                Object.FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            return cycle != null ? cycle.TotalDaysElapsed : -1;
        }
    }
}
