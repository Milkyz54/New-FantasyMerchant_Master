namespace FantasyMerchant.Environment
{
    /// <summary>Stores yesterday's weather before <see cref="WeatherSystem.RollWeather"/> (§9.1 morning fungus check).</summary>
    public static class FungusWeatherDayTracker
    {
        public static WeatherType PreviousDayEndWeather { get; private set; } = WeatherType.Sunny;

        public static void CaptureBeforeWeatherRoll(WeatherType currentWeather)
        {
            PreviousDayEndWeather = currentWeather;
        }

        public static void ResetForLoad(WeatherType currentWeather)
        {
            PreviousDayEndWeather = currentWeather;
        }
    }
}
