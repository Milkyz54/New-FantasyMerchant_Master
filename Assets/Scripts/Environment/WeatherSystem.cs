using UnityEngine;

namespace FantasyMerchant.Environment
{
    public enum WeatherType
    {
        Sunny,
        Rainy,
        HeavyRain,
        Cloudy,
        Storm,
        Scorching,
        Drizzle,
        SteadyRain,
        Foggy,
        Brisk,
        Freezing
    }

    public class WeatherSystem : MonoBehaviour
    {
        [SerializeField] private int randomSeed = 1337;
        public WeatherType CurrentWeather { get; private set; } = WeatherType.Sunny;

        /// <param name="season">Season context for the roll; defaults to <see cref="SeasonType.Summer"/> so callers that only pass day (e.g. bootstrap) stay valid on day 1.</param>
        public void Initialize(int currentDay, SeasonType season = SeasonType.Summer)
        {
            RollWeather(currentDay, season);
        }

        public void RollWeather(int currentDay, SeasonType season)
        {
            CurrentWeather = Forecast(currentDay,season);
        }

        public WeatherType Forecast(int currentDay,SeasonType season)
        {
            // Keep the historical weather sequence without reseeding loot or other consumers.
            var previous = Random.state;
            try
            {
                Random.InitState(randomSeed + currentDay + (int)season * 997);
                return WeatherSeasonRollResolver.Resolve(season, Random.Range(0, 100));
            }
            finally
            {
                Random.state = previous;
            }
        }

        public float GetGrowthMultiplier()
        {
            return CurrentWeather switch
            {
                WeatherType.Sunny => 1.0f,
                WeatherType.Cloudy => 0.95f,
                WeatherType.Rainy => 1.2f,
                WeatherType.HeavyRain => 1.1f,
                WeatherType.Storm => 0.75f,
                WeatherType.Scorching => 0.95f,
                WeatherType.Drizzle => 1.12f,
                WeatherType.SteadyRain => 1.18f,
                WeatherType.Foggy => 1.0f,
                WeatherType.Brisk => 1.05f,
                WeatherType.Freezing => 0.88f,
                _ => 1f
            };
        }

        public float GetMarketMultiplier()
        {
            return CurrentWeather switch
            {
                WeatherType.Sunny => 1.0f,
                WeatherType.Cloudy => 1.0f,
                WeatherType.Rainy => 1.05f,
                WeatherType.HeavyRain => 1.02f,
                WeatherType.Storm => 1.15f,
                WeatherType.Scorching => 1.0f,
                WeatherType.Drizzle => 1.04f,
                WeatherType.SteadyRain => 1.05f,
                WeatherType.Foggy => 1.0f,
                WeatherType.Brisk => 1.02f,
                WeatherType.Freezing => 1.08f,
                _ => 1f
            };
        }

        /// <summary>Debug: set this weather on every <see cref="WeatherSystem"/> in loaded scenes (Play/Editor).</summary>
        public static void DebugForceWeatherGlobally(WeatherType type)
        {
            WeatherSystem[] systems = UnityEngine.Object.FindObjectsByType<WeatherSystem>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < systems.Length; i++)
            {
                if (systems[i] != null)
                {
                    systems[i].ApplyDebugWeather(type);
                }
            }

            Debug.Log($"[WeatherSystem] Debug: forced {type} on {systems.Length} WeatherSystem instance(s).");
        }

        public void RestoreSavedWeather(WeatherType type)
        {
            CurrentWeather = type;
        }

        private void ApplyDebugWeather(WeatherType type)
        {
            CurrentWeather = type;
        }

        [ContextMenu("Debug/Force Rainy (global)")]
        private void ContextMenuForceRainyGlobal()
        {
            DebugForceWeatherGlobally(WeatherType.Rainy);
        }

        [ContextMenu("Debug/Force Heavy Rain (global)")]
        private void ContextMenuForceHeavyRainGlobal()
        {
            DebugForceWeatherGlobally(WeatherType.HeavyRain);
        }

        // TEST-ONLY: weather override helper for Kappa flow validation.
        [ContextMenu("Force Heavy Rain")]
        public void ForceHeavyRain()
        {
            CurrentWeather = WeatherType.HeavyRain;
            Debug.Log("Weather forced to HeavyRain");
        }
    }
}
