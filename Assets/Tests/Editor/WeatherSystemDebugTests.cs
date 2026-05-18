using FantasyMerchant.Environment;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class WeatherSystemDebugTests
    {
        [Test]
        public void DebugForceWeatherGlobally_SetsAllLoadedInstances()
        {
            GameObject a = new GameObject("WeatherDebug_A");
            GameObject b = new GameObject("WeatherDebug_B");
            WeatherSystem ws1 = a.AddComponent<WeatherSystem>();
            WeatherSystem ws2 = b.AddComponent<WeatherSystem>();

            try
            {
                WeatherSystem.DebugForceWeatherGlobally(WeatherType.Rainy);
                Assert.AreEqual(WeatherType.Rainy, ws1.CurrentWeather);
                Assert.AreEqual(WeatherType.Rainy, ws2.CurrentWeather);

                WeatherSystem.DebugForceWeatherGlobally(WeatherType.HeavyRain);
                Assert.AreEqual(WeatherType.HeavyRain, ws1.CurrentWeather);
                Assert.AreEqual(WeatherType.HeavyRain, ws2.CurrentWeather);
            }
            finally
            {
                Object.DestroyImmediate(a);
                Object.DestroyImmediate(b);
            }
        }
    }
}
