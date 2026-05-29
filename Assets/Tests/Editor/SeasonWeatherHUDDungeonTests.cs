using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class SeasonWeatherHUDDungeonTests
    {
        [Test]
        public void DungeonHud_CanResolveDayNightAndClock()
        {
            var go = new GameObject("hud_dungeon_test");
            var clock = go.AddComponent<GameClock>();
            clock.ResetToStart();
            var dayNight = go.AddComponent<DayNightSystem>();
            dayNight.Initialize();

            clock.SetTime(21, 30);
            Assert.IsTrue(dayNight.IsNight);
            Assert.AreEqual("21:30", clock.TimeString);

            Object.DestroyImmediate(go);
        }
    }
}
