namespace FantasyMerchant.Environment
{
    /// <summary>What the sky shows on a day. Finer than <see cref="WeatherType"/>, which every rule keeps reading.</summary>
    public enum SkyKind
    {
        Sunny,
        Hot,
        Cloudy,
        Drizzle,
        Rain,
        HeavyRain,
        Storm,
        ThinFog,
        ThickFog,
        Cool,
        Cold,
        LightSnow,
        HeavySnow
    }

    /// <summary>
    /// Owner 2026-12-23: strong sun, heat, rain, heavy rain, storms, thin and thick fog, cool and cold days, light and heavy snow.
    /// The rolled weather decides the family and the day decides which of its faces shows, so nothing new has to be saved, a loaded
    /// game shows the same sky again, and speed, stamina, watering, fungus and the Kappa stay exactly as the weather's own rules say.
    /// </summary>
    public static class WeatherSkyRules
    {
        public static SkyKind Of(WeatherType weather, int day)
        {
            int dice = Dice(day);
            return weather switch
            {
                WeatherType.Scorching => SkyKind.Hot,
                WeatherType.Cloudy => SkyKind.Cloudy,
                WeatherType.Drizzle => SkyKind.Drizzle,
                WeatherType.Rainy or WeatherType.SteadyRain => SkyKind.Rain,
                WeatherType.HeavyRain => dice < 40 ? SkyKind.Storm : SkyKind.HeavyRain,
                WeatherType.Storm => SkyKind.Storm,
                WeatherType.Foggy => dice < 50 ? SkyKind.ThickFog : SkyKind.ThinFog,
                WeatherType.Brisk => SkyKind.Cool,
                WeatherType.Freezing => dice < 25 ? SkyKind.Cold : dice < 65 ? SkyKind.LightSnow : SkyKind.HeavySnow,
                _ => SkyKind.Sunny
            };
        }

        /// <summary>Today's sky, the same for the picture, the corner display and the TV.</summary>
        public static SkyKind Today(WeatherSystem weather) =>
            Of(weather ? weather.CurrentWeather : WeatherType.Sunny, DailyCycleSystem.Instance ? DailyCycleSystem.Instance.TotalDaysElapsed : 0);

        // 0 to 99 from the day alone, well mixed, without touching the game's own dice.
        private static int Dice(int day)
        {
            unchecked
            {
                uint h = (uint)day * 2654435761u + 0x9E3779B9u;
                h ^= h >> 16;
                h *= 0x85EBCA6Bu;
                h ^= h >> 13;
                h *= 0xC2B2AE35u;
                h ^= h >> 16;
                return (int)(h % 100u);
            }
        }
    }
}
