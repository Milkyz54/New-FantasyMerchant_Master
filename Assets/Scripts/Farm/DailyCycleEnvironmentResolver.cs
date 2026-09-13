using System.Reflection;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// Resolves <see cref="SeasonSystem"/> / <see cref="WeatherSystem"/> wired on
    /// <see cref="DailyCycleSystem"/> (sibling GOs from EnsureComponent — not children).
    /// </summary>
    public static class DailyCycleEnvironmentResolver
    {
        public static SeasonSystem ResolveSeasonSystem(DailyCycleSystem dailyCycle)
        {
            if (dailyCycle == null)
            {
                return Object.FindFirstObjectByType<SeasonSystem>(FindObjectsInactive.Include);
            }

            if (GetDailyCycleField<SeasonSystem>(dailyCycle, "seasonSystem") is SeasonSystem wired)
            {
                return wired;
            }

            SeasonSystem fromHierarchy = dailyCycle.GetComponentInChildren<SeasonSystem>(true);
            if (fromHierarchy != null)
            {
                return fromHierarchy;
            }

            return Object.FindFirstObjectByType<SeasonSystem>(FindObjectsInactive.Include);
        }

        public static WeatherSystem ResolveWeatherSystem(DailyCycleSystem dailyCycle)
        {
            if (dailyCycle == null)
            {
                return Object.FindFirstObjectByType<WeatherSystem>(FindObjectsInactive.Include);
            }

            if (GetDailyCycleField<WeatherSystem>(dailyCycle, "weatherSystem") is WeatherSystem wired)
            {
                return wired;
            }

            WeatherSystem fromHierarchy = dailyCycle.GetComponentInChildren<WeatherSystem>(true);
            if (fromHierarchy != null)
            {
                return fromHierarchy;
            }

            return Object.FindFirstObjectByType<WeatherSystem>(FindObjectsInactive.Include);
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
