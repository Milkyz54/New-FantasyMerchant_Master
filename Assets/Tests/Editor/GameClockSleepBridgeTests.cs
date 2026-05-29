using FantasyMerchant.Environment;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class GameClockSleepBridgeTests
    {
        [Test]
        public void WakeEvent_ResetsClockToSixAm()
        {
            var host = new GameObject("SleepBridgeHost");
            host.AddComponent<GameClockSleepBridge>();
            var clockGo = new GameObject("Clock");
            var clock = clockGo.AddComponent<GameClock>();
            clock.SetTime(23, 45, 2, 1, 1);

            GameClockSleepBridge.ApplyWakeClockReset();

            Assert.AreEqual(6, clock.Hour);
            Assert.AreEqual(0, clock.Minute);
            Assert.AreEqual(2, clock.Day);

            Object.DestroyImmediate(clockGo);
            Object.DestroyImmediate(host);
        }
    }
}
