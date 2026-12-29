using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// Yesterday's sky and tomorrow's. The game rolls a day's weather from the day's own number, so a second weather system, asked about another
    /// day, answers what the first one said or will say. Fish know this; people do not.
    /// </summary>
    public static class SeaForecast
    {
        private static int known = -1;
        private static SkyKind before, after;

        public static SkyKind Yesterday { get { Ask(); return before; } }
        public static SkyKind Tomorrow { get { Ask(); return after; } }

        /// <summary>The sky of any day, counted from 0 as the daily cycle counts them.</summary>
        public static SkyKind On(int elapsed)
        {
            if (elapsed < 0) return SkyKind.Sunny;
            var node = new GameObject("SeaForecast") { hideFlags = HideFlags.HideAndDontSave };
            try
            {
                var weather = node.AddComponent<WeatherSystem>();
                weather.RollWeather(elapsed + 1, SeasonOn(elapsed));
                return WeatherSkyRules.Of(weather.CurrentWeather, elapsed);
            }
            finally
            {
                if (Application.isPlaying) Object.Destroy(node);
                else Object.DestroyImmediate(node);
            }
        }

        public static SeasonType SeasonOn(int elapsed) => (SeasonType)(elapsed % 120 / 40);

        private static void Ask()
        {
            int today = SeaSaveBridge.Day - 1;
            if (known == today) return;
            known = today;
            before = On(today - 1);
            after = On(today + 1);
        }

        public static bool IsRain(SkyKind sky) => sky is SkyKind.Drizzle or SkyKind.Rain or SkyKind.HeavyRain or SkyKind.Storm;

        /// <summary>Everything a fish would want to know about this moment.</summary>
        public static SeaWater Water(Vector2 boat, SeaLog log)
        {
            int day = SeaSaveBridge.Day;
            return new SeaWater
            {
                Place = SeaPlaces.At(boat, SeaRules.NoNameThere(log.seed, day)),
                Sky = SeaNow.Sky,
                Season = SeaNow.Season,
                Hour = SeaNow.Hour,
                AfterStorm = Yesterday == SkyKind.Storm,
                RainComes = IsRain(Tomorrow),
                SeventhDay = SeaFishRules.SeventhDay(log.seed, day) && log.Fish.receiptDay != day,
                Carbon = City.CityScoreManager.Instance ? City.CityScoreManager.Instance.GetLastNetCarbon() : 0,
            };
        }
    }
}
