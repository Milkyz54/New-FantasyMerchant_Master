using FantasyMerchant.Ambient;
using FantasyMerchant.Environment;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class PedestrianEveningDepartRulesTests
    {
        [Test]
        public void AtHour17_TargetIsBelowDayCount()
        {
            int target = PedestrianEveningDepartRules.ResolveTargetCount(
                PedestrianPopulationRules.BasePedestrianCount,
                17,
                0);
            Assert.Less(target, PedestrianPopulationRules.BasePedestrianCount);
            Assert.Greater(target, 2);
        }

        [Test]
        public void AtHour20_TargetBetweenNightAndEmpty()
        {
            int night = Mathf.Max(1, Mathf.RoundToInt(PedestrianPopulationRules.BasePedestrianCount * 0.2f));
            int target = PedestrianEveningDepartRules.ResolveTargetCount(
                PedestrianPopulationRules.BasePedestrianCount,
                20,
                0);
            Assert.Less(target, night);
            Assert.Greater(target, 0);
        }

        [Test]
        public void AtHour21_30_TargetIsZero()
        {
            int target = PedestrianEveningDepartRules.ResolveTargetCount(
                PedestrianPopulationRules.BasePedestrianCount,
                21,
                30);
            Assert.AreEqual(0, target);
        }

        [Test]
        public void AtHour18_TargetBetweenDayAndNight()
        {
            int day = PedestrianPopulationRules.BasePedestrianCount;
            int night = Mathf.Max(1, Mathf.RoundToInt(day * 0.2f));
            int target = PedestrianEveningDepartRules.ResolveTargetCount(day, 18, 0);
            Assert.Less(target, day);
            Assert.Greater(target, night);
        }

        [Test]
        public void AtHour10_TargetUsesDayNightMultiplier()
        {
            GameObject host = CreateHost();
            host.GetComponent<GameClock>().SetTime(10, 0);
            int expected = PedestrianDayNightMultiplier.ScalePedestrianCount(PedestrianPopulationRules.BasePedestrianCount);
            int target = PedestrianEveningDepartRules.ResolveTargetCount(
                PedestrianPopulationRules.BasePedestrianCount,
                10,
                0);
            Object.DestroyImmediate(host);
            Assert.AreEqual(expected, target);
        }

        private static GameObject CreateHost()
        {
            GameObject host = new GameObject("EveningDepartTest");
            host.AddComponent<GameClock>();
            host.AddComponent<DayNightSystem>().Initialize();
            return host;
        }
    }
}
