using UnityEngine;

namespace FantasyMerchant.Environment
{
    /// <summary>
    /// Season-weighted weather from doc §3 (SeasonSystem_FarmAndCraft.md).
    /// <paramref name="rollPercent"/> is 0–99 inclusive (same as <c>Random.Range(0, 100)</c> for int).
    /// Rainy row sums to 90% in the doc; rolls 90–99 map to <see cref="WeatherType.Drizzle"/> so the wheel stays 0–99.
    /// </summary>
    public static class WeatherSeasonRollResolver
    {
        public static WeatherType Resolve(SeasonType season, int rollPercent)
        {
            int r = Mathf.Clamp(rollPercent, 0, 99);
            return season switch
            {
                SeasonType.Summer => ResolveSummer(r),
                SeasonType.Rainy => ResolveRainy(r),
                SeasonType.Winter => ResolveWinter(r),
                _ => WeatherType.Sunny,
            };
        }

        private static WeatherType ResolveSummer(int r)
        {
            if (r < 50)
            {
                return WeatherType.Sunny;
            }

            if (r < 75)
            {
                return WeatherType.Cloudy;
            }

            if (r < 90)
            {
                return WeatherType.Scorching;
            }

            return WeatherType.Foggy;
        }

        private static WeatherType ResolveRainy(int r)
        {
            if (r < 5)
            {
                return WeatherType.Sunny;
            }

            if (r < 15)
            {
                return WeatherType.Cloudy;
            }

            if (r < 50)
            {
                return WeatherType.Drizzle;
            }

            if (r < 75)
            {
                return WeatherType.SteadyRain;
            }

            if (r < 90)
            {
                return WeatherType.HeavyRain;
            }

            return WeatherType.Drizzle;
        }

        private static WeatherType ResolveWinter(int r)
        {
            if (r < 10)
            {
                return WeatherType.Sunny;
            }

            if (r < 30)
            {
                return WeatherType.Cloudy;
            }

            if (r < 65)
            {
                return WeatherType.Foggy;
            }

            if (r < 85)
            {
                return WeatherType.Brisk;
            }

            return WeatherType.Freezing;
        }
    }
}
