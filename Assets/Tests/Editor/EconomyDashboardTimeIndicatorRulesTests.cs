using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class EconomyDashboardTimeIndicatorRulesTests
    {
        [Test]
        public void FormatHeaderTime_NullSystem_ReturnsPlaceholder()
        {
            Assert.AreEqual("-- Day/Night", EconomyDashboardTimeIndicatorRules.FormatHeaderTime(null));
        }

        [Test]
        public void FormatHeaderTime_Night_IncludesNightPrefix()
        {
            GameObject go = new GameObject("Clock");
            GameClock clock = go.AddComponent<GameClock>();
            clock.SetTime(22, 0);
            DayNightSystem dayNight = go.AddComponent<DayNightSystem>();

            string line = EconomyDashboardTimeIndicatorRules.FormatHeaderTime(dayNight);
            Assert.IsTrue(line.StartsWith("Night"));

            Object.DestroyImmediate(go);
        }
    }
}
