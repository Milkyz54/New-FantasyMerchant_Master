using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class ForestDayNightSpawnMultiplierTests
    {
        [Test]
        public void ScaleSpawnCount_AtNight_IncreasesCount()
        {
            GameObject host = new GameObject("ForestDayNightTest");
            var clock = host.AddComponent<GameClock>();
            var dayNight = host.AddComponent<DayNightSystem>();
            dayNight.Initialize();
            clock.SetTime(22, 0);

            int scaled = ForestDayNightSpawnMultiplier.ScaleSpawnCount(4);
            Object.DestroyImmediate(host);

            Assert.GreaterOrEqual(scaled, 5);
        }

        [Test]
        public void ScaleSpawnCount_AtDay_KeepsBaseCount()
        {
            GameObject host = new GameObject("ForestDayNightTest");
            var clock = host.AddComponent<GameClock>();
            var dayNight = host.AddComponent<DayNightSystem>();
            dayNight.Initialize();
            clock.SetTime(12, 0);

            int scaled = ForestDayNightSpawnMultiplier.ScaleSpawnCount(4);
            Object.DestroyImmediate(host);

            Assert.AreEqual(4, scaled);
        }
    }
}
