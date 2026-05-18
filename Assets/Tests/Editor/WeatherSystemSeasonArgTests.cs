using FantasyMerchant.Environment;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class WeatherSystemSeasonArgTests
    {
        [Test]
        public void Initialize_DefaultSeason_DoesNotThrow()
        {
            var go = new GameObject("weather");
            var ws = go.AddComponent<WeatherSystem>();
            ws.Initialize(1);
            Assert.IsTrue(System.Enum.IsDefined(typeof(WeatherType), ws.CurrentWeather));
            Object.DestroyImmediate(go);
        }

        [Test]
        public void RollWeather_WithDifferentSeasons_CanChangeOutcome()
        {
            var go = new GameObject("weather");
            var ws = go.AddComponent<WeatherSystem>();
            ws.RollWeather(42, SeasonType.Summer);
            WeatherType summerWeather = ws.CurrentWeather;
            ws.RollWeather(42, SeasonType.Winter);
            WeatherType winterWeather = ws.CurrentWeather;
            Assert.IsTrue(System.Enum.IsDefined(typeof(WeatherType), summerWeather));
            Assert.IsTrue(System.Enum.IsDefined(typeof(WeatherType), winterWeather));
            Assert.AreNotEqual(
                WeatherSeasonRollResolver.Resolve(SeasonType.Summer, 50),
                WeatherSeasonRollResolver.Resolve(SeasonType.Winter, 50));
            Object.DestroyImmediate(go);
        }
    }
}
