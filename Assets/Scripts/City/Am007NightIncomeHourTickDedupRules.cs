namespace FantasyMerchant.City
{
    /// <summary>§P5-C — avoid double payout when GameClock + TimeSystem both fire same hour.</summary>
    public static class Am007NightIncomeHourTickDedupRules
    {
        private static int lastPaidHour = -1;
        private static int lastPaidDay = -1;

        public static bool ShouldProcessHour(int hour, int day)
        {
            if (hour < 0 || day < 1)
            {
                return false;
            }

            if (hour == lastPaidHour && day == lastPaidDay)
            {
                return false;
            }

            lastPaidHour = hour;
            lastPaidDay = day;
            return true;
        }

        public static void ResetForTests()
        {
            lastPaidHour = -1;
            lastPaidDay = -1;
        }
    }
}
