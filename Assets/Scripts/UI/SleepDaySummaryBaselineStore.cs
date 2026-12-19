namespace FantasyMerchant.UI
{
    /// <summary>
    /// The balance and dungeon-clear counts "Day N Conclusion" measures the day against.
    ///
    /// <para><c>SleepPanel</c> lives in the loaded scene and has no <c>DontDestroyOnLoad</c>, so
    /// walking into a shop destroys it and walking back rebuilds it - and its <c>Awake</c> took a
    /// fresh baseline each time. A day spent buying a 1,500 gold building and selling it back for
    /// 750 reported "Gold earned: +0 / Gold spent: -0", because the only baseline that survived
    /// was the one taken on the way home. The figures were not wrong by a little; they described
    /// the walk from the shop door instead of the day.</para>
    ///
    /// <para>Keeping the baseline here instead makes the first capture of a day the one that
    /// counts. It is static, so it outlives the scene; it is keyed by day index, so the wake-up
    /// capture on the next day still replaces it.</para>
    /// </summary>
    public static class SleepDaySummaryBaselineStore
    {
        private const int NoDay = int.MinValue;

        private static int capturedDayIndex = NoDay;
        private static int previousDayIndex = NoDay;
        private static int previousDungeonClears;

        public static int Balance { get; private set; }

        public static int DungeonClears { get; private set; }

        /// <summary>Value of <c>LedgerOperatingIncomeTracker.NonOperatingIncomeTotalGold</c> when the baseline was taken.</summary>
        public static int NonOperatingIncomeAtCapture { get; private set; }

        /// <summary>False until the first morning of the session has been recorded.</summary>
        public static bool HasAnyCapture => capturedDayIndex != NoDay;

        public static bool HasCaptureForDay(int dayIndex)
        {
            return capturedDayIndex != NoDay && capturedDayIndex == dayIndex;
        }

        /// <summary>
        /// The clear count on the morning of <paramref name="dayIndex"/>, for today or the day before.
        /// Midnight in a dungeon loads Main on the new day, and that load takes the new day's baseline
        /// before the old day has been summed up.
        /// </summary>
        public static bool TryGetDungeonClears(int dayIndex, out int dungeonClears)
        {
            if (HasCaptureForDay(dayIndex))
            {
                dungeonClears = DungeonClears;
                return true;
            }

            bool isPrevious = previousDayIndex != NoDay && previousDayIndex == dayIndex;
            dungeonClears = isPrevious ? previousDungeonClears : 0;
            return isPrevious;
        }

        public static void Capture(int dayIndex, int balance, int dungeonClears, int nonOperatingIncome)
        {
            if (capturedDayIndex != dayIndex)
            {
                previousDayIndex = capturedDayIndex;
                previousDungeonClears = DungeonClears;
            }

            capturedDayIndex = dayIndex;
            Balance = balance;
            DungeonClears = dungeonClears;
            NonOperatingIncomeAtCapture = nonOperatingIncome;
        }

        public static void Clear()
        {
            capturedDayIndex = NoDay;
            previousDayIndex = NoDay;
            previousDungeonClears = 0;
            Balance = 0;
            DungeonClears = 0;
            NonOperatingIncomeAtCapture = 0;
        }
    }
}
