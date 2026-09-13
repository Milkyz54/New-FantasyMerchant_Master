using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FarmDayNightGrowthAuthorityTests
    {
        [Test]
        public void GetFarmingScale_AtNight_ReturnsSixtyPercent()
        {
            GameObject host = new GameObject("GameClockRuntimeHost");
            host.AddComponent<GameClockRuntimeHost>();
            GameClock clock = host.AddComponent<GameClock>();
            host.AddComponent<DayNightSystem>().Initialize();
            clock.SetTime(22, 0);

            float scale = FarmDayNightGrowthAuthority.GetFarmingScale();

            Assert.AreEqual(0.6f, scale, 0.001f);
            Object.DestroyImmediate(host);
        }
    }
}
