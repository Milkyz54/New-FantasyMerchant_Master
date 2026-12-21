using FantasyMerchant.Environment;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class WeatherSystemSeasonArgTests
    {
        [Test]
        public void RollingWeather_PreservesGlobalRandomAndHistoricalWeatherForNinetyDays()
        {
            var previous = Random.state;
            var go = new GameObject("weather-isolation");
            try
            {
                var ws = go.AddComponent<WeatherSystem>();
                var seasons = go.AddComponent<SeasonSystem>();
                for (int day = 1; day <= 90; day++)
                {
                    seasons.RefreshSeason(day);
                    var season = seasons.CurrentSeason;
                    Random.InitState(1337 + day + (int)season * 997);
                    var expected = WeatherSeasonRollResolver.Resolve(season, Random.Range(0, 100));
                    Random.InitState(day * 777);
                    var before = Random.state;
                    ws.RollWeather(day, season);
                    Assert.AreEqual(before, Random.state, "RNG changed on day " + day);
                    Assert.AreEqual(expected, ws.CurrentWeather, "Weather changed on day " + day);
                }
            }
            finally
            {
                Random.state = previous;
                Object.DestroyImmediate(go);
            }
        }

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
