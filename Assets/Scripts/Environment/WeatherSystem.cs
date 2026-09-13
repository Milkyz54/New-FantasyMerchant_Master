using UnityEngine;

namespace FantasyMerchant.Environment
{
    public enum WeatherType
    {
        Sunny,
        Rainy,
        HeavyRain,
        Cloudy,
        Storm
    }

    public class WeatherSystem : MonoBehaviour
    {
        [SerializeField] private int randomSeed = 1337;
        public WeatherType CurrentWeather { get; private set; } = WeatherType.Sunny;

        public void Initialize(int currentDay)
        {
            RollWeather(currentDay);
        }

        public void RollWeather(int currentDay)
        {
            Random.InitState(randomSeed + currentDay);
            int roll = Random.Range(0, 100);
            CurrentWeather = roll switch
            {
                < 45 => WeatherType.Sunny,
                < 70 => WeatherType.Cloudy,
                < 90 => WeatherType.Rainy,
                < 97 => WeatherType.HeavyRain,
                _ => WeatherType.Storm
            };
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
                _ => 1f
            };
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
