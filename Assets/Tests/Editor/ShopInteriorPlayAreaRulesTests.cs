using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// §NC — the shop interior play area used to be centred on PlayerSpawn (0, -2.5) instead of the room
    /// root, which pushed its top edge down to Y = 1.0 while the room reaches Y = 3.5. Every position at
    /// the counter end then read as "outside the play area", the stuck-escape rule concluded the hero was
    /// trapped, and blocking was switched off exactly where the merchants stand.
    /// </summary>
    public class ShopInteriorPlayAreaRulesTests
    {
        private static readonly Vector2 PatrolHalfExtents = new Vector2(5.5f, 3.5f);

        [Test]
        public void ResolveBounds_MatchesTheRoomBuiltAroundTheRoot()
        {
            Bounds bounds = ShopInteriorPlayAreaRules.ResolveBounds(Vector3.zero, PatrolHalfExtents);

            Assert.AreEqual(-5.5f, bounds.min.x, 0.0001f);
            Assert.AreEqual(5.5f, bounds.max.x, 0.0001f);
            Assert.AreEqual(-3.5f, bounds.min.y, 0.0001f);
            Assert.AreEqual(3.5f, bounds.max.y, 0.0001f);
        }

        [Test]
        public void ResolveBounds_CoversWhereTheShopNpcsStand()
        {
            Bounds bounds = ShopInteriorPlayAreaRules.ResolveBounds(Vector3.zero, PatrolHalfExtents);

            Assert.IsTrue(
                ShopInteriorPlayAreaRules.ContainsRoomPoint(bounds, new Vector2(1.5f, 0.5f)),
                "Merchant slot — the hero must be inside the play area here or blocking switches off.");
            Assert.IsTrue(
                ShopInteriorPlayAreaRules.ContainsRoomPoint(bounds, new Vector2(-1f, 0.5f)),
                "Cashier slot.");
        }

        [Test]
        public void ResolveBounds_OldPlayerSpawnCentre_WouldHaveExcludedTheCounter()
        {
            Bounds buggy = ShopInteriorPlayAreaRules.ResolveBounds(
                new Vector3(0f, -2.5f, 0f),
                PatrolHalfExtents);

            Assert.AreEqual(1f, buggy.max.y, 0.0001f);
            Assert.IsFalse(
                ShopInteriorPlayAreaRules.ContainsRoomPoint(buggy, new Vector2(0f, 3f)),
                "Regression guard: the counter end of the room fell outside the old box.");
        }

        [Test]
        public void ResolveBounds_FollowsAShiftedRoot()
        {
            Bounds bounds = ShopInteriorPlayAreaRules.ResolveBounds(new Vector3(10f, 4f, 0f), PatrolHalfExtents);

            Assert.AreEqual(10f, bounds.center.x, 0.0001f);
            Assert.AreEqual(4f, bounds.center.y, 0.0001f);
        }

        [Test]
        public void ContainsRoomPoint_OutsideTheRoom_IsRejected()
        {
            Bounds bounds = ShopInteriorPlayAreaRules.ResolveBounds(Vector3.zero, PatrolHalfExtents);

            Assert.IsFalse(ShopInteriorPlayAreaRules.ContainsRoomPoint(bounds, new Vector2(0f, 9f)));
            Assert.IsFalse(ShopInteriorPlayAreaRules.ContainsRoomPoint(bounds, new Vector2(-12f, 0f)));
        }
    }
}
