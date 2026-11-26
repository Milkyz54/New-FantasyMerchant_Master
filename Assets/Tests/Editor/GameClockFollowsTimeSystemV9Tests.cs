using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 R8 Q29 — TimeSystem is the hour source; GameClock follows (HUD hour = raid/new-day hour).</summary>
    public class GameClockFollowsTimeSystemV9Tests
    {
        private GameObject clockGo, timeGo;
        private GameClock clock;
        private TimeSystem time;

        [SetUp]
        public void SetUp()
        {
            clockGo = new GameObject("clock");
            clock = clockGo.AddComponent<GameClock>();
            clock.SetTime(6, 0, 1, 1, 1);
            timeGo = new GameObject("time");
            time = timeGo.AddComponent<TimeSystem>();
            time.Initialize(); // 06:00 day 1
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(clockGo);
            Object.DestroyImmediate(timeGo);
        }

        [Test]
        public void Bind_SeedsSourceFromClock_ThenClockFollowsEachTick()
        {
            clock.SetTime(14, 30, 1, 1, 1); // e.g. saved GameClock time
            Assert.IsTrue(GameClockTimeSystemFollowHost.TryBind(clock, time));
            Assert.AreEqual(14, time.CurrentHour, "TimeSystem seeded from the saved clock hour");

            time.AdvanceHour(); // 15
            Assert.AreEqual(15, clock.Hour);
            Assert.AreEqual(0, clock.Minute);
        }

        [Test]
        public void Bind_Waits_UntilTimeSystemInitialized()
        {
            var rawGo = new GameObject("rawTime");
            TimeSystem raw = rawGo.AddComponent<TimeSystem>(); // CurrentDay = 0
            Assert.IsFalse(GameClockTimeSystemFollowHost.TryBind(clock, raw));
            Assert.IsFalse(clock.IsFollowingTimeSystem);
            Object.DestroyImmediate(rawGo);
        }

        [Test]
        public void Following_ClockNeverCrossesHourOnItsOwn()
        {
            GameClockTimeSystemFollowHost.TryBind(clock, time);
            clock.AdvanceRealSeconds(GameClock.SyncedSecondsPerHour * 3f); // 3 game hours of real time
            Assert.AreEqual(6, clock.Hour, "hour changes only on a TimeSystem tick");
            Assert.AreEqual(59, clock.Minute, "minutes interpolate up to :59");

            time.AdvanceHour();
            Assert.AreEqual(7, clock.Hour);
            Assert.AreEqual(0, clock.Minute);
        }

        [Test]
        public void RaidHour10_MatchesHud()
        {
            GameClockTimeSystemFollowHost.TryBind(clock, time);
            int hourEventsOnClock = 0;
            clock.OnHourChanged += _ => hourEventsOnClock++;
            for (int i = 0; i < 4; i++)
            {
                clock.AdvanceRealSeconds(GameClock.SyncedSecondsPerHour);
                time.AdvanceHour();
            }

            Assert.AreEqual(10, time.CurrentHour);
            Assert.AreEqual(10, clock.Hour);
            Assert.AreEqual(4, hourEventsOnClock, "one clock hour event per source tick");
        }

        [Test]
        public void DayRollover_BothAdvanceOnce()
        {
            clock.SetTime(23, 0, 3, 1, 1);
            GameClockTimeSystemFollowHost.TryBind(clock, time);
            int dayBefore = time.CurrentDay;
            int clockDayEvents = 0;
            clock.OnDayChanged += _ => clockDayEvents++;

            clock.AdvanceRealSeconds(GameClock.SyncedSecondsPerHour);
            time.AdvanceHour(); // 23 → 0

            Assert.AreEqual(0, time.CurrentHour);
            Assert.AreEqual(dayBefore + 1, time.CurrentDay);
            Assert.AreEqual(0, clock.Hour);
            Assert.AreEqual(4, clock.Day);
            Assert.AreEqual(1, clockDayEvents);
        }

        [Test]
        public void SleepWake_BothAt0600_AndStayInSync()
        {
            clock.SetTime(22, 15, 1, 1, 1);
            GameClockTimeSystemFollowHost.TryBind(clock, time);
            Assert.AreEqual(22, time.CurrentHour);

            GameClockSleepBridge.ApplyWakeClockReset();

            Assert.AreEqual(6, clock.Hour);
            Assert.AreEqual(6, time.CurrentHour, "source woken too (silently)");
            time.AdvanceHour();
            Assert.AreEqual(7, clock.Hour);
            Assert.AreEqual(7, time.CurrentHour);
        }

        [Test]
        public void ClockAheadOfSource_SnapsBack_WithoutFiringADay()
        {
            GameClockTimeSystemFollowHost.TryBind(clock, time); // both 06
            clock.AdvanceMinutes(90); // tooling moved the clock ahead: 07:30
            int dayEvents = 0;
            clock.OnDayChanged += _ => dayEvents++;

            clock.SyncToSourceHour(7);
            Assert.AreEqual(7, clock.Hour);
            Assert.AreEqual(0, clock.Minute);
            Assert.AreEqual(0, dayEvents);
        }

        [Test]
        public void SetHourSilently_FiresNoEvent_KeepsDay()
        {
            int events = 0;
            time.OnHourChanged += _ => events++;
            int day = time.CurrentDay;
            time.SetHourSilently(20);
            Assert.AreEqual(20, time.CurrentHour);
            Assert.AreEqual(day, time.CurrentDay);
            Assert.AreEqual(0, events);
        }
    }
}
