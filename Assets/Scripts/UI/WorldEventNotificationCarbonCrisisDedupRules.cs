namespace FantasyMerchant.UI
{
    /// <summary>§P5-E — one carbon-crisis toast per display day.</summary>
    public static class WorldEventNotificationCarbonCrisisDedupRules
    {
        private static int s_lastNotifiedDisplayDay = -1;

        public static bool CanNotifyForDisplayDay(int displayDay)
        {
            return displayDay >= 1 && displayDay != s_lastNotifiedDisplayDay;
        }

        public static void MarkNotifiedForDisplayDay(int displayDay)
        {
            s_lastNotifiedDisplayDay = displayDay;
        }

        public static void ResetForTests()
        {
            s_lastNotifiedDisplayDay = -1;
        }
    }
}
