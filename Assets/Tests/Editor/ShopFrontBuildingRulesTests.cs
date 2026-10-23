using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// §NC coverage — a shop on the commerce lane is its door: one blue front the hero must bump into and
    /// press [E] on. The door GameObject cannot carry the solid (the warp rules delete any
    /// MovementBlockCollider on it every tag pass), so a separate body stands exactly where the door is
    /// drawn — matching the art, so it can never read as an invisible wall, and staying well inside the
    /// door's much larger interact trigger so [E] survives.
    /// </summary>
    public class ShopFrontBuildingRulesTests
    {
        // The shipped door: localScale (2.2, 1.8) with a one-unit sprite, trigger 2 x 1.6 local.
        private static readonly Vector2 DoorVisibleWorldSize = new Vector2(2.2f, 1.8f);
        private static readonly Vector2 DoorTriggerWorldSize = new Vector2(2f * 2.2f, 1.6f * 1.8f);

        [Test]
        public void ResolveShopFrontPosition_StandsOnTheDoor()
        {
            Vector3 door = new Vector3(-30f, 3f, 0f);

            Vector3 front = ShopFrontBuildingRules.ResolveShopFrontPosition(door);

            Assert.AreEqual(door.x, front.x, 0.0001f, "The shop the player sees is the shop they bump into.");
            Assert.AreEqual(door.y, front.y, 0.0001f);
            Assert.AreEqual(0f, front.z, 0.0001f);
        }

        [Test]
        public void ResolveSolidWorldSize_HugsTheDoorArt()
        {
            Vector2 solid = ShopFrontBuildingRules.ResolveSolidWorldSize(DoorVisibleWorldSize);

            Assert.AreEqual(2.2f * 0.9f, solid.x, 0.0001f);
            Assert.AreEqual(1.8f * 0.9f, solid.y, 0.0001f);
        }

        [Test]
        public void ResolveSolidWorldSize_NeverExceedsWhatIsDrawn()
        {
            Vector2 solid = ShopFrontBuildingRules.ResolveSolidWorldSize(DoorVisibleWorldSize);

            Assert.Less(solid.x, DoorVisibleWorldSize.x, "A solid wider than the art is an invisible wall.");
            Assert.Less(solid.y, DoorVisibleWorldSize.y);
        }

        [Test]
        public void KeepsDoorReachable_WithTheShippedDoor_StaysReachable()
        {
            Vector2 solid = ShopFrontBuildingRules.ResolveSolidWorldSize(DoorVisibleWorldSize);

            Assert.IsTrue(
                ShopFrontBuildingRules.KeepsDoorReachable(DoorTriggerWorldSize, solid, heroBodyRadius: 0.5f),
                "The hero stopped by the shop front must still be inside the door trigger, or [E] dies.");
        }

        [Test]
        public void KeepsDoorReachable_SolidLargerThanTheTrigger_IsRejected()
        {
            Assert.IsFalse(
                ShopFrontBuildingRules.KeepsDoorReachable(
                    DoorTriggerWorldSize,
                    new Vector2(9f, 9f),
                    heroBodyRadius: 0.5f),
                "Regression guard: blocking outside the trigger is exactly how Fix 6 broke [E].");
        }

        [Test]
        public void ResolveShopFrontName_IsDerivedFromTheDoor()
        {
            Assert.AreEqual(
                ShopFrontBuildingRules.ShopFrontNamePrefix + "Door_Seed",
                ShopFrontBuildingRules.ResolveShopFrontName("Door_Seed"));
            Assert.AreEqual(string.Empty, ShopFrontBuildingRules.ResolveShopFrontName(string.Empty));
        }

        [Test]
        public void ShopFrontName_IsNotTreatedAsAWarpObject()
        {
            string name = ShopFrontBuildingRules.ResolveShopFrontName("Door_Seed");

            Assert.IsFalse(
                name.Contains("Gate") || name.Contains("Portal") || name.Contains("Warp")
                    || name.Contains("ExitDoor") || name.Contains("EntryDoor"),
                "A warp-walkable name would have its solid deleted by the tag pass every sweep.");
        }
    }
}
