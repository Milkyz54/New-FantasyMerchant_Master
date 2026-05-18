namespace FantasyMerchant.Farm
{
    /// <summary>
    /// Guards farm plot day-tick ordering so growth advances at most once per completed day index.
    /// </summary>
    public static class FarmPlotPersistenceBridge
    {
        public static bool ShouldApplyGrowthTick(int lastGrowthDayIndex, int dayIndex) =>
            dayIndex > lastGrowthDayIndex;

        public static void ResetForTests()
        {
        }
    }
}
