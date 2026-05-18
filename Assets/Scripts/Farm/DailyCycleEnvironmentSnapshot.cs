using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>Read season/weather from a <see cref="DailyCycleSystem"/> without modifying environment systems.</summary>
    public static class DailyCycleEnvironmentSnapshot
    {
        public static void GetForDailyCycle(
            DailyCycleSystem dailyCycle,
            out SeasonType season,
            out WeatherType weather)
        {
            season = SeasonType.Summer;
            weather = WeatherType.Sunny;
            if (dailyCycle == null)
            {
                return;
            }

            SeasonSystem seasonSystem = DailyCycleEnvironmentResolver.ResolveSeasonSystem(dailyCycle);
            WeatherSystem weatherSystem = DailyCycleEnvironmentResolver.ResolveWeatherSystem(dailyCycle);
            if (seasonSystem != null)
            {
                season = seasonSystem.CurrentSeason;
            }

            if (weatherSystem != null)
            {
                weather = weatherSystem.CurrentWeather;
            }
        }
    }
}
