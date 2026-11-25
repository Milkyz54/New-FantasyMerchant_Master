namespace FantasyMerchant.City
{
    /// <summary>V9 §21.2 — remembers the last game day the Ape sabotage ran so it never runs twice on one day (persisted in save).</summary>
    public static class LoanApeSabotageDayGuard
    {
        public static int LastExecutedDayIndex { get; private set; } = -1;

        public static bool HasRunOnDay(int dayIndex)
        {
            return dayIndex >= 0 && dayIndex == LastExecutedDayIndex;
        }

        public static void MarkRunOnDay(int dayIndex)
        {
            if (dayIndex >= 0)
            {
                LastExecutedDayIndex = dayIndex;
            }
        }

        public static void RestoreLastExecutedDayIndex(int dayIndex)
        {
            LastExecutedDayIndex = dayIndex < 0 ? -1 : dayIndex;
        }

        public static void ResetForTests()
        {
            LastExecutedDayIndex = -1;
        }
    }
}
