using FantasyMerchant.Environment;

namespace FantasyMerchant.Tools.Editor
{
    /// <summary>
    /// V9 SEASON-1 — which day number lands on the first day of each season.
    /// Season is a pure function of the day (SeasonSystem.RefreshSeason), 40 days apiece, so the
    /// only way to see a season is to hand the system a day inside it. Kept separate from the menu
    /// so a test can feed these numbers to a real SeasonSystem and fail if the length ever changes.
    /// </summary>
    public static class SeasonPreviewDayRules
    {
        public const int SummerFirstDay = 1;
        public const int RainyFirstDay = 41;
        public const int WinterFirstDay = 81;

        public static int FirstDayOf(SeasonType season)
        {
            return season switch
            {
                SeasonType.Rainy => RainyFirstDay,
                SeasonType.Winter => WinterFirstDay,
                _ => SummerFirstDay
            };
        }
    }
}
