#if UNITY_EDITOR
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using UnityEngine;
using UnityEngine.TestRunner;

[assembly: TestRunCallback(typeof(FantasyMerchant.Tests.PlayMode.QuietNoon))]

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// The game a test opens outlives it: its clock ran on through the tests after it, an hour every 50 seconds. When that clock
    /// struck midnight the game took the hero home, so Main's house and trees stood in the way of the lake and market tests, and at
    /// ten it sent the raid boss before the raid board test could. Which test was hit hung on how fast the machine was.
    /// Every test now begins at noon, twelve hours before the one and long after the other, with the shops open and people about;
    /// a test that needs another hour sets it, as before. Every test also begins in English, whatever language is chosen on this machine.
    /// </summary>
    public sealed class QuietNoon : ITestRunCallback
    {
        public const int Hour = 12;

        public void RunStarted(ITest testsToRun) { }
        public void RunFinished(ITestResult testResults) { }
        public void TestFinished(ITestResult result) { }

        public void TestStarted(ITest test)
        {
            if (test.IsSuite) return;
            GameLanguage.Speak(0);
            Settle();
        }

        /// <summary>Turns back whatever clocks are left over. No hour is struck and the day stays the same.</summary>
        public static void Settle()
        {
            foreach (TimeSystem hours in Object.FindObjectsByType<TimeSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                hours.SetHourSilently(Hour);
            foreach (GameClock clock in Object.FindObjectsByType<GameClock>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                clock.SetTime(Hour, 0, clock.Day, clock.Month, clock.Year);
        }
    }

    public sealed class QuietNoonPlayModeTests
    {
        [Test]
        public void ClocksLeftRunning_GoBackToNoon_WithoutStrikingOrChangingTheDay()
        {
            var host = new GameObject("__LateClocks");
            try
            {
                var hours = host.AddComponent<TimeSystem>();
                var clock = host.AddComponent<GameClock>();
                hours.SetHourSilently(23);
                clock.SetTime(23, 59, 4, 3, 2);
                int day = hours.CurrentDay, struck = 0;
                hours.OnHourChanged += _ => struck++;
                clock.OnHourChanged += _ => struck++;

                QuietNoon.Settle();

                Assert.AreEqual(QuietNoon.Hour, hours.CurrentHour);
                Assert.AreEqual("12:00", clock.TimeString);
                Assert.AreEqual((4, 3, 2), (clock.Day, clock.Month, clock.Year));
                Assert.AreEqual(day, hours.CurrentDay);
                Assert.Zero(struck);
            }
            finally { Object.DestroyImmediate(host); }
        }
    }
}
#endif
