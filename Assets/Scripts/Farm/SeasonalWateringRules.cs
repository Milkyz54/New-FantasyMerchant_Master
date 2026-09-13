using FantasyMerchant.Environment;

namespace FantasyMerchant.Farm
{
    /// <summary>§8 Seasonal watering rules (SeasonSystem_FarmAndCraft.md).</summary>
    public static class SeasonalWateringRules
    {
        public static bool WeatherAutoWaters(WeatherType weather)
        {
            return weather == WeatherType.Drizzle
                || weather == WeatherType.SteadyRain
                || weather == WeatherType.HeavyRain
                || weather == WeatherType.Rainy;
        }

        /// <summary>Charge units consumed when the player waters manually (Scorching = 2×).</summary>
        public static int WateringCanChargeCost(WeatherType weather)
        {
            return weather == WeatherType.Scorching ? 2 : 1;
        }

        /// <summary>Growth scale when the tile was not watered and had no rain auto-water this tick.</summary>
        public static float GetDryDayGrowthScale(SeasonType season, int consecutiveDryDaysAfterIncrement)
        {
            if (consecutiveDryDaysAfterIncrement <= 0)
            {
                return 1f;
            }

            return season switch
            {
                SeasonType.Summer => consecutiveDryDaysAfterIncrement >= 2 ? 0f : 0.5f,
                SeasonType.Rainy => 0.7f,
                SeasonType.Winter => consecutiveDryDaysAfterIncrement >= 2 ? 0.8f : 1f,
                _ => 1f
            };
        }

        public static bool ShouldEnterWilt(SeasonType season, int consecutiveDryDaysAfterIncrement)
        {
            return season == SeasonType.Summer && consecutiveDryDaysAfterIncrement >= 2;
        }
    }
}
