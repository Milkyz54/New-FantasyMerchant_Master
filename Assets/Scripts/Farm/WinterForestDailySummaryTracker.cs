namespace FantasyMerchant.Farm
{
    /// <summary>Daily winter-forest pickup totals for the sleep summary UI.</summary>
    public static class WinterForestDailySummaryTracker
    {
        private static int dailyCollectedCount;

        public static int DailyCollectedCount => dailyCollectedCount;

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
