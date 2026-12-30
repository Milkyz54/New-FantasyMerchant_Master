using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// Yesterday's sky and tomorrow's. The game rolls a day's weather from the day's own number, so the weather can be asked about any other day.
    /// Fish know this; people have to pay Rook for it.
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
            // The same source as the forecasts of the night market, so that the fish and the astrologer say the same.
            var source = DailyCycleSystem.Instance ? DailyCycleSystem.Instance.ForecastSource : null;
            if (source) return WeatherSkyRules.Of(source.Forecast(elapsed + 1, SeasonOn(elapsed)), elapsed);
            var node = new GameObject("SeaForecast") { hideFlags = HideFlags.HideAndDontSave };
            try
            {
                return WeatherSkyRules.Of(node.AddComponent<WeatherSystem>().Forecast(elapsed + 1, SeasonOn(elapsed)), elapsed);
            }
            finally
            {
                if (Application.isPlaying) Object.Destroy(node);
                else Object.DestroyImmediate(node);
            }
        }

        public static SeasonType SeasonOn(int elapsed) => SeasonSystem.SeasonOn(elapsed + 1);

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
