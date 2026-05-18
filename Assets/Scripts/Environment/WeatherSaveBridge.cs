using System;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Environment
{
    /// <summary>Persists weather across save/load; season stays derived from <see cref="DailyCycleSystem.TotalDaysElapsed"/> only.</summary>
    public static class WeatherSaveBridge
    {
        public const int LegacyWeatherNotStored = -1;

        public static int CaptureOrdinalForSave()
        {
            DailyCycleSystem cycle = DailyCycleSystem.Instance;
            WeatherSystem weather = ResolveWeatherSystem(cycle);
            return weather != null ? (int)weather.CurrentWeather : LegacyWeatherNotStored;
        }

        public static void ApplyAfterLoad(DailyCycleSystem cycle, int savedOrdinal)
        {
            if (cycle == null)
            {
                return;
            }

            WeatherSystem weather = ResolveWeatherSystem(cycle);
            if (weather == null)
            {
                return;
            }

            if (TryParseWeatherOrdinal(savedOrdinal, out WeatherType type))
            {
                weather.RestoreSavedWeather(type);
            }
            else
            {
                SeasonSystem season = ResolveSeasonSystem(cycle);
                int currentDay = cycle.TotalDaysElapsed + 1;
                SeasonType seasonType = season != null ? season.CurrentSeason : SeasonType.Summer;
                weather.RollWeather(currentDay, seasonType);
            }

            FungusWeatherDayTracker.ResetForLoad(weather.CurrentWeather);
        }

        private static bool TryParseWeatherOrdinal(int ordinal, out WeatherType type)
        {
            if (ordinal >= 0 && Enum.IsDefined(typeof(WeatherType), ordinal))
            {
                type = (WeatherType)ordinal;
                return true;
            }

            type = WeatherType.Sunny;
            return false;
        }

        private static SeasonSystem ResolveSeasonSystem(DailyCycleSystem cycle)
        {
            if (cycle == null)
            {
                return UnityEngine.Object.FindFirstObjectByType<SeasonSystem>(FindObjectsInactive.Include);
            }

            if (GetDailyCycleField<SeasonSystem>(cycle, "seasonSystem") is SeasonSystem wired)
            {
                return wired;
            }

            return UnityEngine.Object.FindFirstObjectByType<SeasonSystem>(FindObjectsInactive.Include);
        }

        private static WeatherSystem ResolveWeatherSystem(DailyCycleSystem cycle)
        {
            if (cycle == null)
            {
                return UnityEngine.Object.FindFirstObjectByType<WeatherSystem>(FindObjectsInactive.Include);
            }

            if (GetDailyCycleField<WeatherSystem>(cycle, "weatherSystem") is WeatherSystem wired)
            {
                return wired;
            }

            return UnityEngine.Object.FindFirstObjectByType<WeatherSystem>(FindObjectsInactive.Include);
        }

        private static T GetDailyCycleField<T>(DailyCycleSystem cycle, string fieldName) where T : class
        {
            FieldInfo field = typeof(DailyCycleSystem).GetField(
                fieldName,
                BindingFlags.Instance | BindingFlags.NonPublic);
            return field?.GetValue(cycle) as T;
        }
    }
}
