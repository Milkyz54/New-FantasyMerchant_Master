using FantasyMerchant.Ambient;
using FantasyMerchant.Environment;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class PedestrianDayNightRespawnRulesTests
    {
        [Test]
        public void ShouldRefresh_WhenTargetCountChanges()
        {
            Assert.IsTrue(PedestrianDayNightRespawnRules.ShouldRefreshPopulation(12, 2));
            Assert.IsFalse(PedestrianDayNightRespawnRules.ShouldRefreshPopulation(12, 12));
        }

        [Test]
        public void TargetCount_AtNight_IsLowerThanDay()
        {
            GameObject host = CreateDayNightHost();
            host.GetComponent<GameClock>().SetTime(10, 0);
            int day = PedestrianDayNightRespawnRules.GetTargetPopulationCount();
            host.GetComponent<GameClock>().SetTime(22, 0);
            int night = PedestrianDayNightRespawnRules.GetTargetPopulationCount();
            Object.DestroyImmediate(host);
            Assert.Less(night, day);
        }

        [Test]
        public void TargetCount_AtPeak_IsHigherThanDay()
        {
            GameObject host = CreateDayNightHost();
            host.GetComponent<GameClock>().SetTime(10, 0);
            int day = PedestrianDayNightRespawnRules.GetTargetPopulationCount();
            host.GetComponent<GameClock>().SetTime(13, 0);
            int peak = PedestrianDayNightRespawnRules.GetTargetPopulationCount();
            Object.DestroyImmediate(host);
            Assert.Greater(peak, day);
        }

        private static GameObject CreateDayNightHost()
        {
            GameObject host = new GameObject("PedestrianRespawnTest");
            host.AddComponent<GameClock>();
            host.AddComponent<DayNightSystem>().Initialize();
            return host;
        }
    }
}
