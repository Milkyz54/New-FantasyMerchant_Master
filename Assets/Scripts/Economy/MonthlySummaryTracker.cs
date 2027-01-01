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

        /// <summary>
        /// Raised with (monthNumber, report) once the last day of a month has been captured, after
        /// which the totals start again. Driven by the day number the daily report uses, not by
        /// GameClock.OnNewMonth — that clock advances on real time, not on sleeping.
        /// </summary>
        public static event System.Action<int, string> MonthCompleted;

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
        /// The month as far as the save has it. Saves from before hold nothing of it and their month counts from here on, as it always did.
        /// </summary>
        public static void RestoreFromSave(MonthlyTotals soFar, int lastDay)
        {
            s_totals = soFar;
            s_lastCapturedDayNumber = lastDay > 0 ? lastDay : -1;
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

            if (MonthlySummaryRules.IsMonthEndDay(day.DayNumber))
            {
                int month = MonthlySummaryRules.ResolveMonthNumber(day.DayNumber);
                string report = MonthlySummaryRules.BuildReport(month, s_totals);

                // Clear the totals but KEEP the captured day. ResetMonth() also clears it, which let
                // the second build of that same day look like a new day: it was captured again, hit
                // the month end again, and fired a second report showing a one-day month — which is
                // the one the player saw.
                s_totals = default;
                MonthCompleted?.Invoke(month, report);
            }

            return true;
        }

        public static string BuildReport(int monthNumber)
        {
            return MonthlySummaryRules.BuildReport(monthNumber, s_totals);
        }
    }
}
