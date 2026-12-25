#if UNITY_EDITOR
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using UnityEngine;
using UnityEngine.TestRunner;

[assembly: TestRunCallback(typeof(FantasyMerchant.Tests.PlayMode.QuietMorning))]

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// The game a test opens outlives it: its clock ran on through the tests after it, an hour every 50 seconds. When that clock
    /// struck midnight the game took the hero home, so Main's house and trees stood in the way of the lake and market tests, and at
    /// ten it sent the raid boss before the raid board test could. Which test was hit hung on how fast the machine was.
    /// Every test now begins at six, hours away from both; a test that needs another hour sets it, as before.
    /// </summary>
    public sealed class QuietMorning : ITestRunCallback
    {
        public const int Hour = 6;

        public void RunStarted(ITest testsToRun) { }
        public void RunFinished(ITestResult testResults) { }
        public void TestFinished(ITestResult result) { }

        public void TestStarted(ITest test)
        {
            if (!test.IsSuite) Settle();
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

    public sealed class QuietMorningPlayModeTests
    {
        [Test]
        public void ClocksLeftRunning_GoBackToSix_WithoutStrikingOrChangingTheDay()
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

                QuietMorning.Settle();

                Assert.AreEqual(QuietMorning.Hour, hours.CurrentHour);
                Assert.AreEqual("06:00", clock.TimeString);
                Assert.AreEqual((4, 3, 2), (clock.Day, clock.Month, clock.Year));
                Assert.AreEqual(day, hours.CurrentDay);
                Assert.Zero(struck);
            }
            finally { Object.DestroyImmediate(host); }
        }
    }
}
#endif
