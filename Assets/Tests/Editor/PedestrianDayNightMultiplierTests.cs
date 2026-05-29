using FantasyMerchant.Ambient;
using FantasyMerchant.Environment;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class PedestrianDayNightMultiplierTests
    {
        [Test]
        public void ScalePedestrianCount_AtDay_KeepsBase()
        {
            GameObject host = CreateDayNightHost();
            host.GetComponent<GameClock>().SetTime(10, 0);
            int scaled = PedestrianDayNightMultiplier.ScalePedestrianCount(PedestrianPopulationRules.BasePedestrianCount);
            Object.DestroyImmediate(host);
            Assert.AreEqual(PedestrianPopulationRules.BasePedestrianCount, scaled);
        }

        [Test]
        public void ScalePedestrianCount_AtNight_ReducesCount()
        {
            GameObject host = CreateDayNightHost();
            host.GetComponent<GameClock>().SetTime(22, 0);
            int scaled = PedestrianDayNightMultiplier.ScalePedestrianCount(PedestrianPopulationRules.BasePedestrianCount);
            Object.DestroyImmediate(host);
            Assert.Less(scaled, PedestrianPopulationRules.BasePedestrianCount);
            Assert.GreaterOrEqual(scaled, 1);
        }

        [Test]
        public void ScalePedestrianCount_AtPeak_IncreasesCount()
        {
            GameObject host = CreateDayNightHost();
            host.GetComponent<GameClock>().SetTime(13, 0);
            int scaled = PedestrianDayNightMultiplier.ScalePedestrianCount(PedestrianPopulationRules.BasePedestrianCount);
            Object.DestroyImmediate(host);
            Assert.Greater(scaled, PedestrianPopulationRules.BasePedestrianCount);
        }

        private static GameObject CreateDayNightHost()
        {
            GameObject host = new GameObject("PedestrianDayNightTest");
            host.AddComponent<GameClock>();
            host.AddComponent<DayNightSystem>().Initialize();
            return host;
        }
    }
}
