using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Warp arrival — the hero must come out where they went in. Nav contexts are cleared on the way out,
    /// so an entry that never went through a door left the return position at zero and dropped the hero at
    /// the middle of the map; the door itself is the fallback.
    /// </summary>
    public class ZoneWarpReturnAnchorRulesTests
    {
        [Test]
        public void IsUsableReturn_RememberedSpot_IsUsed()
        {
            Assert.IsTrue(ZoneWarpReturnAnchorRules.IsUsableReturn(true, new Vector3(12f, -4f, 0f)));
        }

        [Test]
        public void IsUsableReturn_NeverSet_IsRejected()
        {
            Assert.IsFalse(
                ZoneWarpReturnAnchorRules.IsUsableReturn(true, Vector3.zero),
                "Exactly zero is the 'never set' value, not a spot the hero stood on.");
            Assert.IsFalse(ZoneWarpReturnAnchorRules.IsUsableReturn(false, new Vector3(12f, -4f, 0f)));
        }

        [Test]
        public void ResolveStandingSpot_PutsHeroInFrontOfTheDoor()
        {
            Vector3 door = new Vector3(6f, 2f, 0f);

            Vector3 spot = ZoneWarpReturnAnchorRules.ResolveStandingSpot(door);

            Assert.AreEqual(door.x, spot.x, 0.0001f);
            Assert.AreEqual(door.y - ZoneWarpReturnAnchorRules.StandingOffset, spot.y, 0.0001f);
            Assert.AreEqual(0f, spot.z, 0.0001f);
        }

        [Test]
        public void ResolveStandingSpot_ClearsTheDoorTrigger()
        {
            Vector3 door = new Vector3(0f, 0f, 0f);

            Vector3 spot = ZoneWarpReturnAnchorRules.ResolveStandingSpot(door);

            Assert.Greater(
                Vector3.Distance(door, spot),
                1f,
                "Landing inside the trigger would re-open the shop the hero just left.");
        }
    }
}
