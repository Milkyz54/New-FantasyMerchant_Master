using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// §20.4 / option C — the solid circle is taken from how big the NPC looks.
    ///
    /// A flat 0.35 made every merchant 0.7 wide to walk into while the sprite was 2.2 wide, so the
    /// player passed through most of the visible body. Both numbers were as configured; nothing tied
    /// them together. One constant cannot serve both merchants either - the shop interior builds
    /// 2.2 x 2.2 and CityIndoor builds 2.5 x 2.0.
    /// </summary>
    public class ShopNpcSolidMatchesBodyTests
    {
        [Test]
        public void TheCircleMatchesTheShopInteriorMerchant()
        {
            Assert.AreEqual(
                1.1f,
                WorldMovementCoverageSolidRules.ResolveShopNpcWorldRadius(new Vector2(2.2f, 2.2f)),
                0.0001f,
                "2.2 wide body deserves a 2.2 wide obstacle.");
        }

        [Test]
        public void TheCircleStaysInsideANpcThatIsWiderThanItIsTall()
        {
            // CityIndoor's merchant: half the width would poke out above and below.
            Assert.AreEqual(
                1.0f,
                WorldMovementCoverageSolidRules.ResolveShopNpcWorldRadius(new Vector2(2.5f, 2.0f)),
                0.0001f,
                "The narrower side is what keeps the circle inside the body.");
        }

        [Test]
        public void ASmallNpcIsNotGivenAGiantCollider()
        {
            // Kappa and the wedding shop keeper are 1 x 1. A constant tuned for a 2.2 body would have
            // handed them an obstacle twice their own size.
            Assert.AreEqual(
                0.5f,
                WorldMovementCoverageSolidRules.ResolveShopNpcWorldRadius(Vector2.one),
                0.0001f);
        }

        [Test]
        public void WithNothingToMeasureTheOldConstantStillApplies()
        {
            // No renderer: keep what was there rather than lose the collider entirely.
            Assert.AreEqual(
                WorldMovementCoverageSolidRules.ShopNpcSolidWorldRadius,
                WorldMovementCoverageSolidRules.ResolveShopNpcWorldRadius(Vector2.zero),
                0.0001f);
        }

        [Test]
        public void TheRadiusNeverShrinksBelowWhatItUsedToBe()
        {
            // A body narrower than 0.7 must not end up with less collision than before.
            Assert.AreEqual(
                WorldMovementCoverageSolidRules.ShopNpcSolidWorldRadius,
                WorldMovementCoverageSolidRules.ResolveShopNpcWorldRadius(new Vector2(0.2f, 0.2f)),
                0.0001f);
        }

        [Test]
        public void ScalingConvertsTheWorldRadiusIntoTheCollidersOwnSpace()
        {
            // The collider sits on a child that inherits the NPC's scale, so the world radius has to
            // be divided back out or a 2.2-scaled NPC would get a 2.42-unit circle.
            float local = WorldMovementCoverageSolidRules.ResolveShopNpcLocalRadius(
                new Vector3(2.2f, 2.2f, 1f), new Vector2(2.2f, 2.2f));

            Assert.AreEqual(0.5f, local, 0.0001f, "1.1 world radius on a 2.2 scale is 0.5 local.");
        }
    }
}
