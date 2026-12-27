using FantasyMerchant.Environment;

namespace FantasyMerchant.City
{
    // Flooded streets reduce customer traffic for the closing day only.
    public static class StormFlood
    {
        private static int day = -1;
        private static int loss;

        public static int LostRevenue(long revenue, SkyKind sky) =>
            sky != SkyKind.Storm || revenue <= 150 ? 0 : (int)System.Math.Min(50L, (revenue - 150) / 10);

        internal static void Clear() { day = -1; loss = 0; }

        internal static long Adjust(long revenue, int closingDay)
        {
            if (closingDay < 1) return revenue;
            day = closingDay;
            loss = LostRevenue(revenue, WeatherSkyRules.Of(FungusWeatherDayTracker.PreviousDayEndWeather, day - 1));
            return revenue - loss;
        }

        public static string LineForDay(int number) => number == day && loss > 0
            ? $"\nFlooded streets: building income -{loss}G" : string.Empty;
    }
}
