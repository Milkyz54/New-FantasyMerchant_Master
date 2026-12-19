using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>
    /// What the day that was just settled earned and spent, kept for the summary shown after it.
    ///
    /// <para>The settlement clears every daily tally, and it is also where opex and the loan payment
    /// are charged. Reading the tallies before it misses those two; reading them after it finds
    /// nothing - and when the clock reaches midnight the settlement has already run by the time the
    /// forced sleep starts, so "before" is not available at all. The totals are taken here, between the
    /// two.</para>
    ///
    /// <para>Utility upkeep is charged on the same day change but after the settlement, so it lands in
    /// the new day's tallies. It belongs to the night it was paid: the summary adds it, and the next
    /// day leaves out what has been shown already.</para>
    ///
    /// <para>Earned follows plan V9 §14.2 (no loan principal, refunds or loader sync). Spent is
    /// everything that left the purse, buildings and loan payments included: the owner's choice for
    /// "Day N Conclusion" on 2026-12-19.</para>
    /// </summary>
    public static class ClosedDayTotals
    {
        private const int NoDay = int.MinValue;

        private static int closedDayNumber = NoDay;
        private static int earned;
        private static int spent;
        private static int cropUnits;

        /// <summary>The part of the running tallies that last night's summary has already shown.</summary>
        private static int shownLastNightEarned;
        private static int shownLastNightSpent;

        /// <summary>Called by the settlement, after its last charge and before the tallies are cleared.</summary>
        public static void Capture(int dayNumber)
        {
            ReadLiveTallies(out int liveEarned, out int liveSpent, out cropUnits);
            earned = Mathf.Max(0, liveEarned - shownLastNightEarned);
            spent = Mathf.Max(0, liveSpent - shownLastNightSpent);
            shownLastNightEarned = 0;
            shownLastNightSpent = 0;
            closedDayNumber = dayNumber;
        }

        /// <summary>
        /// The totals of <paramref name="dayNumber"/>. If no settlement closed that day the tallies have
        /// not been cleared either, so they are still the day's own.
        /// </summary>
        public static void Resolve(int dayNumber, out int goldEarned, out int goldSpent, out int harvestedUnits)
        {
            ReadLiveTallies(out goldEarned, out goldSpent, out harvestedUnits);
            if (closedDayNumber != dayNumber)
            {
                return;
            }

            // Safe to ask twice: one press of Sleep builds the summary twice.
            shownLastNightEarned = goldEarned;
            shownLastNightSpent = goldSpent;
            goldEarned += earned;
            goldSpent += spent;
            harvestedUnits = cropUnits;
        }

        /// <summary>The running tallies are saved, so what has been shown of them has to be saved with them.</summary>
        public static void CaptureForSave(out int shownEarned, out int shownSpent)
        {
            shownEarned = shownLastNightEarned;
            shownSpent = shownLastNightSpent;
        }

        public static void RestoreFromSave(int shownEarned, int shownSpent)
        {
            Clear();
            shownLastNightEarned = Mathf.Max(0, shownEarned);
            shownLastNightSpent = Mathf.Max(0, shownSpent);
        }

        public static void Clear()
        {
            closedDayNumber = NoDay;
            earned = 0;
            spent = 0;
            cropUnits = 0;
            shownLastNightEarned = 0;
            shownLastNightSpent = 0;
        }

        private static void ReadLiveTallies(out int goldEarned, out int goldSpent, out int harvestedUnits)
        {
            goldEarned = LedgerOperatingIncomeTracker.OperatingIncomeToday;
            long total = (long)LedgerOperatingIncomeTracker.OperatingExpenseToday
                + LedgerOperatingIncomeTracker.CapitalExpenseToday
                + LedgerOperatingIncomeTracker.FinancingExpenseToday;
            goldSpent = total > int.MaxValue ? int.MaxValue : (int)total;

            LedgerSystem ledger = LedgerSystem.Instance ??
                Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            harvestedUnits = ledger != null ? ledger.GetTodaySummary().ItemsCollected : 0;
        }
    }
}
