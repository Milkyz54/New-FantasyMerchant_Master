using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>
    /// Keeps the running 30-day totals the month-end report is built from.
    ///
    /// The daily conclusion already computes every figure, so a day is captured as it is shown rather
    /// than recomputed. <c>LedgerSystem</c> holds only the current day and is a locked file, so the
    /// history lives here.
    /// </summary>
    public static class MonthlySummaryTracker
    {
        private static MonthlyTotals s_totals;
        private static int s_lastCapturedDayNumber = -1;

        public static MonthlyTotals Totals => s_totals;
        public static int LastCapturedDayNumber => s_lastCapturedDayNumber;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetForPlayMode()
        {
            ResetMonth();
        }

        public static void ResetMonth()
        {
            s_totals = default;
            s_lastCapturedDayNumber = -1;
        }

        /// <summary>
        /// Adds a day. The daily panel can be shown twice for the same day — it says so itself — so a
        /// repeat of the day already captured is ignored rather than counted twice.
        /// </summary>
        public static bool CaptureDay(MonthlyDayRecord day)
        {
            if (day.DayNumber == s_lastCapturedDayNumber)
            {
                return false;
            }

            s_totals = MonthlySummaryRules.Accumulate(s_totals, day);
            s_lastCapturedDayNumber = day.DayNumber;
            return true;
        }

        public static string BuildReport(int monthNumber)
        {
            return MonthlySummaryRules.BuildReport(monthNumber, s_totals);
        }
    }
}
