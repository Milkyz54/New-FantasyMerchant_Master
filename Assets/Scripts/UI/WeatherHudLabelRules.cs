using FantasyMerchant.Environment;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// V9 — the HUD label for a <see cref="WeatherType"/>. Kept out of SeasonWeatherHUD so a test
    /// can walk every enum value: the switch that used to live there was missing Rainy and Storm,
    /// so forcing a storm showed "-- Unknown" while the weather itself was working.
    /// </summary>
    public static class WeatherHudLabelRules
    {
        /// <summary>Shown when the weather is genuinely unreadable (no WeatherSystem in the scene).</summary>
        public const string UnknownLabel = "-- Unknown";

        public static string Format(WeatherType weather)
        {
            return weather switch
            {
                WeatherType.Sunny => "Sunny",
                WeatherType.Rainy => "Rainy",
                WeatherType.HeavyRain => "Heavy Rain",
                WeatherType.Cloudy => "Cloudy",
                WeatherType.Storm => "Storm",
                WeatherType.Scorching => "Scorching",
                WeatherType.Drizzle => "Drizzle",
                WeatherType.SteadyRain => "Steady Rain",
                WeatherType.Foggy => "Foggy",
                WeatherType.Brisk => "Brisk",
                WeatherType.Freezing => "Freezing",
                _ => UnknownLabel
            };
        }
    }
}
