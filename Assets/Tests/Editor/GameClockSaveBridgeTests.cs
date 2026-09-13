using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class GameClockSaveBridgeTests
    {
        [TearDown]
        public void TearDown()
        {
            GameClockSaveBridge.ClearSaved();
        }

        [Test]
        public void CaptureAndSave_RoundTripsClockState()
        {
            var go = new GameObject("ClockSaveTest");
            var clock = go.AddComponent<GameClock>();
            clock.SetTime(14, 35, 3, 2, 1);

            GameClockSaveBridge.CaptureAndSave();
            Object.DestroyImmediate(go);

            var go2 = new GameObject("ClockSaveTest2");
            var clock2 = go2.AddComponent<GameClock>();
            Assert.IsTrue(GameClockSaveBridge.TryApplySaved(clock2));
            Assert.AreEqual(14, clock2.Hour);
            Assert.AreEqual(35, clock2.Minute);
            Assert.AreEqual(3, clock2.Day);
            Assert.AreEqual(2, clock2.Month);
            Assert.AreEqual(1, clock2.Year);

            Object.DestroyImmediate(go2);
        }

        [Test]
        public void TryApplySaved_ReturnsFalseWhenEmpty()
        {
            GameClockSaveBridge.ClearSaved();
            var go = new GameObject("ClockSaveTest3");
            var clock = go.AddComponent<GameClock>();
            Assert.IsFalse(GameClockSaveBridge.TryApplySaved(clock));
            Object.DestroyImmediate(go);
        }
    }
}
