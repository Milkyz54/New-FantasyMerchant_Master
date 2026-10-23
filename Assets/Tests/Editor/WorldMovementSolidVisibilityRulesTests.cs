using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// §NC coverage — the obstacle whitelist is name-based and also catches placeholder interact points
    /// such as the Well (0.06 world sprite, 1.2 interact trigger). The size floor gave those a 0.35 solid,
    /// which stood between the hero and the [E] prompt they walked over for. A solid must never exist
    /// where the player sees nothing to bump into.
    /// </summary>
    public class WorldMovementSolidVisibilityRulesTests
    {
        [Test]
        public void ShouldSkipSolid_DotSizedPlaceholder_KeepsNoSolid()
        {
            Assert.IsTrue(
                WorldMovementSolidVisibilityRules.ShouldSkipSolid(
                    hasRenderedSprite: true,
                    visibleWorldSize: new Vector2(0.0625f, 0.0625f)),
                "Texture2D.whiteTexture @64 ppu is the Well — blocking it walls the hero off from refilling.");
        }

        [Test]
        public void ShouldSkipSolid_RealBuilding_StillBlocks()
        {
            Assert.IsFalse(WorldMovementSolidVisibilityRules.ShouldSkipSolid(
                hasRenderedSprite: true,
                visibleWorldSize: new Vector2(1.5f, 1.5f)));
        }

        [Test]
        public void ShouldSkipSolid_NoSpriteAtAll_KeepsPreviousBehaviour()
        {
            Assert.IsFalse(
                WorldMovementSolidVisibilityRules.ShouldSkipSolid(
                    hasRenderedSprite: false,
                    visibleWorldSize: Vector2.zero),
                "Colliders authored without a renderer (interior walls, perimeter) must not be skipped.");
        }

        [Test]
        public void IsBigEnoughToBlock_AtThreshold_Blocks()
        {
            Assert.IsTrue(WorldMovementSolidVisibilityRules.IsBigEnoughToBlock(
                new Vector2(
                    WorldMovementSolidVisibilityRules.MinVisibleWorldSize,
                    WorldMovementSolidVisibilityRules.MinVisibleWorldSize)));
        }

        [Test]
        public void IsBigEnoughToBlock_ThinOnOneAxis_DoesNotBlock()
        {
            Assert.IsFalse(
                WorldMovementSolidVisibilityRules.IsBigEnoughToBlock(new Vector2(2f, 0.05f)),
                "A hairline sliver stops the hero on something they cannot see.");
        }
    }
}
