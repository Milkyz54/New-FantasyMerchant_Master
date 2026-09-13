namespace FantasyMerchant.City
{
    /// <summary>§P5-D — one family tourism bonus per sleep/day (SleepPanel + SleepSequence paths).</summary>
    public static class Am009FamilyVisitorDailyApplyDedupRules
    {
        private static int lastAppliedDayIndex = -1;

        public static bool CanApplyForDay(int dayIndex)
        {
            return dayIndex >= 0 && dayIndex != lastAppliedDayIndex;
        }

        public static void MarkAppliedForDay(int dayIndex)
        {
            if (dayIndex >= 0)
            {
                lastAppliedDayIndex = dayIndex;
            }
        }

        public static void ResetForTests()
        {
            lastAppliedDayIndex = -1;
        }
    }
}
