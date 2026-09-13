using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DayNightHudLabelRulesTests
    {
        [Test]
        public void FormatLine_AtHour20_ReturnsNight()
        {
            GameObject root = new GameObject("ClockRoot");
            GameClock clock = root.AddComponent<GameClock>();
            DayNightSystem dayNight = root.AddComponent<DayNightSystem>();
            dayNight.Initialize();
            clock.SetTime(20, 0);

            string line = DayNightHudLabelRules.FormatLine(dayNight);

            Assert.AreEqual("Night", line);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void FormatLine_AtHour12_ReturnsDayPeak()
        {
            GameObject root = new GameObject("ClockRoot");
            GameClock clock = root.AddComponent<GameClock>();
            DayNightSystem dayNight = root.AddComponent<DayNightSystem>();
            dayNight.Initialize();
            clock.SetTime(12, 0);

            string line = DayNightHudLabelRules.FormatLine(dayNight);

            Assert.AreEqual("Day · Peak", line);
            Object.DestroyImmediate(root);
        }
    }
}
