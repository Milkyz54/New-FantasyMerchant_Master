using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using FantasyMerchant.Environment;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 R7 Q24 — GameClock and TimeSystem run at the same speed: 50 real s per game hour, 1,200 s per day.</summary>
    public class GameClockTimeSystemSyncV9Tests
    {
        private GameObject go;

        [TearDown]
        public void TearDown()
        {
            if (go != null)
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void TimeScale_Times_SecondsPerHour_Is3600()
        {
            Assert.AreEqual(72f, GameClock.DefaultTimeScale, 1e-4f);
            Assert.AreEqual(3600f, GameClock.DefaultTimeScale * GameClock.SyncedSecondsPerHour, 1e-3f);
            Assert.AreEqual(72f, GameClock.ResolveTimeScale(50f), 1e-4f);
            Assert.AreEqual(60f, GameClock.ResolveTimeScale(60f), 1e-4f);
            Assert.AreEqual(1200f, GameClock.RealSecondsPerGameDay, 1e-3f);
        }

        [Test]
        public void NewClock_UsesSyncedScale()
        {
            go = new GameObject("clock");
            GameClock clock = go.AddComponent<GameClock>();
            Assert.AreEqual(GameClock.DefaultTimeScale, clock.TimeScale, 1e-4f);
            Assert.AreEqual(3600f, clock.TimeScale * GameClock.SyncedSecondsPerHour, 1e-3f);
        }

        [Test]
        public void SyncedSecondsPerHour_MatchesBootstrapperDefault_AndMainScene()
        {
            // GameBootstrapper is locked: compare against its source default and the serialized scene value.
            string src = File.ReadAllText("Assets/Scripts/Core/GameBootstrapper.cs");
            Match m = Regex.Match(src, @"private float secondsPerHour = ([0-9.]+)f;");
            Assert.IsTrue(m.Success, "secondsPerHour default not found");
            Assert.AreEqual(GameClock.SyncedSecondsPerHour, float.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture));

            string scene = File.ReadAllText("Assets/Scenes/Main.unity");
            Match s = Regex.Match(scene, @"\n  secondsPerHour: ([0-9.]+)");
            Assert.IsTrue(s.Success, "Main.unity secondsPerHour not found");
            Assert.AreEqual(GameClock.SyncedSecondsPerHour, float.Parse(s.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture));
        }

        [Test]
        public void TwentyFourGameHours_Take1200RealSeconds()
        {
            go = new GameObject("clock");
            GameClock clock = go.AddComponent<GameClock>();
            clock.SetTime(0, 0, 1, 1, 1);
            MethodInfo advance = typeof(GameClock).GetMethod("AdvanceMinutesInternal", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(advance);

            // Same step as GameClock.Update with deltaTime = 1 s: minutes = dt × timeScale / 60.
            float perSecond = 1f * clock.TimeScale / 60f;
            for (int sec = 0; sec < 1190; sec++)
            {
                advance.Invoke(clock, new object[] { perSecond });
            }

            Assert.AreEqual(1, clock.Day, "not a full day after 1,190 s");
            for (int sec = 1190; sec < 1200; sec++)
            {
                advance.Invoke(clock, new object[] { perSecond });
            }

            int elapsed = (clock.Day - 1) * 1440 + clock.Hour * 60 + clock.Minute;
            Assert.That(elapsed, Is.InRange(1439, 1440), "24 game hours ≈ 1,200 real seconds (float rounding ≤ 1 game minute)");
        }
    }
}
