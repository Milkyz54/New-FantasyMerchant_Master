using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// §NC — shop markers on CityIndoor must stop the player and still open with [E]. The owner's
    /// requirement: bump into the blue shop point, press E to enter, never walk over it.
    /// </summary>
    public class CityIndoorShopDoorSolidRulesTests
    {
        // CityIndoorShopDoorBootstrap: one-unit sprite, localScale (2.2, 1.8), trigger (2, 1.6).
        private static readonly Vector2 SpriteLocalSize = Vector2.one;
        private static readonly Vector2 TriggerLocalSize = new Vector2(2f, 1.6f);

        // Player body radius is 0.5 world; the door's local frame is scaled (2.2, 1.8).
        private const float BodyLocalRadius = 0.5f / 1.8f;

        [Test]
        public void Solid_MatchesTheDrawnDoor()
        {
            Vector2 solid = CityIndoorShopDoorSolidRules.ResolveSolidLocalSize(SpriteLocalSize, TriggerLocalSize);

            Assert.AreEqual(1f, solid.x, 1e-4f, "The player should stop against what they can see.");
            Assert.AreEqual(1f, solid.y, 1e-4f);
        }

        [Test]
        public void Prompt_StaysReachableWhileStandingAgainstTheDoor()
        {
            Assert.IsTrue(
                CityIndoorShopDoorSolidRules.PromptStaysReachable(
                    SpriteLocalSize, TriggerLocalSize, BodyLocalRadius),
                "Bumping into the shop must leave the player inside the interact trigger.");
        }

        [Test]
        public void OversizedSprite_IsClampedInsideTheTrigger()
        {
            Vector2 solid = CityIndoorShopDoorSolidRules.ResolveSolidLocalSize(
                new Vector2(9f, 9f), TriggerLocalSize);

            Assert.AreEqual(TriggerLocalSize.x - CityIndoorShopDoorSolidRules.TriggerClearance * 2f, solid.x, 1e-4f);
            Assert.AreEqual(TriggerLocalSize.y - CityIndoorShopDoorSolidRules.TriggerClearance * 2f, solid.y, 1e-4f);
            Assert.Less(solid.x, TriggerLocalSize.x);
            Assert.Less(solid.y, TriggerLocalSize.y);
        }

        [Test]
        public void TinyTrigger_StillGivesAUsableSolid()
        {
            Vector2 solid = CityIndoorShopDoorSolidRules.ResolveSolidLocalSize(
                new Vector2(0.1f, 0.1f), new Vector2(0.2f, 0.2f));

            Assert.AreEqual(CityIndoorShopDoorSolidRules.MinSolidLocalSize, solid.x, 1e-4f);
            Assert.AreEqual(CityIndoorShopDoorSolidRules.MinSolidLocalSize, solid.y, 1e-4f);
        }

        [Test]
        public void AFatPlayer_IsReportedAsLosingThePrompt()
        {
            // Guard for the check itself: a body too big to fit between solid and trigger must fail.
            Assert.IsFalse(
                CityIndoorShopDoorSolidRules.PromptStaysReachable(SpriteLocalSize, TriggerLocalSize, 1.5f));
        }
    }
}
