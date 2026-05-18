using FantasyMerchant.Environment;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class WeatherSaveRoundTripTests
    {
        [Test]
        public void CaptureOrdinalForSave_ReturnsCurrentWeather()
        {
            DailyCycleSystem cycle = CreateCycle();
            WeatherSystem weather = GetWiredWeather(cycle);
            weather.RestoreSavedWeather(WeatherType.HeavyRain);

            int ordinal = WeatherSaveBridge.CaptureOrdinalForSave();

            Assert.AreEqual((int)WeatherType.HeavyRain, ordinal);
            TearDownCycle(cycle);
        }

        [Test]
        public void ApplyAfterLoad_RestoresSavedWeather_WithoutReRoll()
        {
            DailyCycleSystem cycle = CreateCycle();
            cycle.ApplyLoadedTotalDaysElapsed(39);
            WeatherSystem weather = GetWiredWeather(cycle);
            weather.RestoreSavedWeather(WeatherType.Foggy);

            WeatherSaveBridge.ApplyAfterLoad(cycle, (int)WeatherType.Foggy);

            Assert.AreEqual(WeatherType.Foggy, weather.CurrentWeather);
            TearDownCycle(cycle);
        }

        [Test]
        public void ApplyLoadedTotalDaysElapsed_DoesNotReRollWeather()
        {
            DailyCycleSystem cycle = CreateCycle();
            WeatherSystem weather = GetWiredWeather(cycle);
            weather.RestoreSavedWeather(WeatherType.Storm);

            cycle.ApplyLoadedTotalDaysElapsed(25);

            Assert.AreEqual(WeatherType.Storm, weather.CurrentWeather);
            TearDownCycle(cycle);
        }

        [Test]
        public void ApplyLoadedTotalDaysElapsed_RefreshesSeasonFromDayTicksOnly()
        {
            DailyCycleSystem cycle = CreateCycle();
            SeasonSystem season = GetWiredSeason(cycle);

            cycle.ApplyLoadedTotalDaysElapsed(40);

            Assert.AreEqual(SeasonType.Rainy, season.CurrentSeason);
            Assert.AreEqual(1, season.DayInSeason);
            TearDownCycle(cycle);
        }

        private static DailyCycleSystem CreateCycle()
        {
            var go = new GameObject("daily-cycle-test");
            var cycle = go.AddComponent<DailyCycleSystem>();
            cycle.Initialize();
            return cycle;
        }

        private static void TearDownCycle(DailyCycleSystem cycle)
        {
            if (cycle != null)
            {
                Object.DestroyImmediate(cycle.gameObject);
            }
        }

        private static WeatherSystem GetWiredWeather(DailyCycleSystem cycle)
        {
            var field = typeof(DailyCycleSystem).GetField(
                "weatherSystem",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            return (WeatherSystem)field.GetValue(cycle);
        }

        private static SeasonSystem GetWiredSeason(DailyCycleSystem cycle)
        {
            var field = typeof(DailyCycleSystem).GetField(
                "seasonSystem",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            return (SeasonSystem)field.GetValue(cycle);
        }
    }
}
