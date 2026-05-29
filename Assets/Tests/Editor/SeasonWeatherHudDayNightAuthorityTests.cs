using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class SeasonWeatherHudDayNightAuthorityTests
    {
        private GameObject host;
        private GameObject stray;

        [SetUp]
        public void SetUp()
        {
            host = new GameObject("GameClockRuntimeHost");
            host.AddComponent<GameClockRuntimeHost>();
            GameClock clock = host.AddComponent<GameClock>();
            host.AddComponent<DayNightSystem>();
            clock.SetTime(20, 15);

            stray = new GameObject("StrayClock");
            GameClock strayClock = stray.AddComponent<GameClock>();
            strayClock.SetTime(8, 0);
        }

        [TearDown]
        public void TearDown()
        {
            if (host != null)
            {
                Object.DestroyImmediate(host);
            }

            if (stray != null)
            {
                Object.DestroyImmediate(stray);
            }
        }

        [Test]
        public void ResolveGameClock_PrefersRuntimeHost()
        {
            GameClock resolved = SeasonWeatherHudDayNightAuthority.ResolveGameClock();

            Assert.IsNotNull(resolved);
            Assert.AreSame(host.GetComponent<GameClock>(), resolved);
            Assert.AreEqual(20, resolved.Hour);
        }

        [Test]
        public void ResolveDayNightSystem_UsesClockOnHost()
        {
            DayNightSystem resolved = SeasonWeatherHudDayNightAuthority.ResolveDayNightSystem();

            Assert.IsNotNull(resolved);
            Assert.AreSame(host.GetComponent<DayNightSystem>(), resolved);
            Assert.IsTrue(resolved.IsNight);
        }
    }
}
