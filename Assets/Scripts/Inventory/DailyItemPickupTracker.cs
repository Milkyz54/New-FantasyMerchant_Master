namespace FantasyMerchant.Inventory
{
    /// <summary>
    /// Counts items that actually land in the hero bag during a day.
    ///
    /// The daily conclusion's "Items collected" came from
    /// <c>LedgerSystem.RecordTodayItemCollected</c>, which is only ever called from farm harvesting
    /// (ActiveHarvestSystem, FarmPlotWorldInteract, FarmSystem). Everything picked up in a dungeon or
    /// out in the world — twenty Wood Logs in one run — was never counted, so the line read 1 on a day
    /// full of looting. LedgerSystem is a locked file, so the count lives here instead.
    ///
    /// Day-scoped by day number rather than by a reset call, because the daily summary is built twice
    /// for the same day and a reset in between would lose the figure.
    /// </summary>
    public static class DailyItemPickupTracker
    {
        private static int s_runningCount;
        private static int s_capturedDayNumber = -1;
        private static int s_capturedCount;

        /// <summary>Items picked up since the last day was captured.</summary>
        public static int RunningCount => s_runningCount;

        public static int CapturedDayNumber => s_capturedDayNumber;
        public static int CapturedCount => s_capturedCount;

        public static void Record(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            s_runningCount += amount;
        }

        /// <summary>
        /// Closes the day and returns its total. Asking again for the same day returns the same
        /// figure, so the second build of a daily summary cannot report zero.
        /// </summary>
        public static int CaptureForDay(int dayNumber)
        {
            if (s_capturedDayNumber == dayNumber)
            {
                return s_capturedCount;
            }

            s_capturedDayNumber = dayNumber;
            s_capturedCount = s_runningCount;
            s_runningCount = 0;
            return s_capturedCount;
        }

        public static void ResetAll()
        {
            s_runningCount = 0;
            s_capturedDayNumber = -1;
            s_capturedCount = 0;
        }
    }
}
