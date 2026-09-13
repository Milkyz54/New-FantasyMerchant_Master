using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Environment;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DungeonDayNightCombatMultiplierTests
    {
        [Test]
        public void GetCombinedAttackScale_AtMidnight_IncludesDayNight()
        {
            GameObject host = new GameObject("DungeonDayNightTest");
            host.AddComponent<GameClock>().SetTime(2, 0);
            host.AddComponent<DayNightSystem>().Initialize();

            float scale = DungeonDayNightCombatMultiplier.GetCombinedAttackScale();
            Object.DestroyImmediate(host);

            Assert.GreaterOrEqual(scale, 1.4f);
        }

        [Test]
        public void GetCombinedDropRateScale_BloodMoon_IsBoosted()
        {
            GameObject host = new GameObject("DungeonDayNightTest");
            host.AddComponent<GameClock>();
            var events = host.AddComponent<NightEventSystem>();
            events.ForceEventForTests(NightEventType.BloodMoon);

            float scale = DungeonDayNightCombatMultiplier.GetCombinedDropRateScale();
            Object.DestroyImmediate(host);

            Assert.AreEqual(1.5f, scale, 0.001f);
        }
    }
}
