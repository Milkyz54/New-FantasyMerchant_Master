namespace FantasyMerchant.Farm
{
    /// <summary>Daily wild-mushroom pickup totals for the sleep summary UI.</summary>
    public static class WildMushroomDailySummaryTracker
    {
        private static int dailyCollectedCount;

        public static int DailyCollectedCount => dailyCollectedCount;

        /// <summary>Snapshot for sleep summary (call before day-advance side effects).</summary>
        public static int CaptureForDailySummary() => dailyCollectedCount;

        public static void RecordPickup(int amount = 1)
        {
            if (amount > 0)
            {
                dailyCollectedCount += amount;
            }
        }

        public static void ResetDay()
        {
            dailyCollectedCount = 0;
        }
    }
}
