using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class FarmDayNightGrowthMultiplierTests
    {
        [Test]
        public void Apply_AtNight_ScalesToSixtyPercent()
        {
            var go = CreateDayNightHost();
            var clock = go.GetComponent<GameClock>();
            var dayNight = go.GetComponent<DayNightSystem>();
            clock.SetTime(22, 0);

            float result = FarmDayNightGrowthMultiplier.Apply(1f, dayNight);

            Assert.AreEqual(0.6f, result, 0.001f);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void Apply_AtDay_KeepsFullEnvironmentGrowth()
        {
            var go = CreateDayNightHost();
            var clock = go.GetComponent<GameClock>();
            var dayNight = go.GetComponent<DayNightSystem>();
            clock.SetTime(12, 0);

            float result = FarmDayNightGrowthMultiplier.Apply(2f, dayNight);

            Assert.AreEqual(2f, result, 0.001f);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void Apply_WithoutDayNight_ReturnsEnvironmentOnly()
        {
            Assert.AreEqual(1.5f, FarmDayNightGrowthMultiplier.Apply(1.5f, null), 0.001f);
        }

        private static GameObject CreateDayNightHost()
        {
            var go = new GameObject("farm_day_night_test");
            var clock = go.AddComponent<GameClock>();
            go.AddComponent<DayNightSystem>().Initialize();
            clock.ResetToStart();
            return go;
        }
    }
}
