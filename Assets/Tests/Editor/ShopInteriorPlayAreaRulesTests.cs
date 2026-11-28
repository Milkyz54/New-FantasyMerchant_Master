using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// §NC — shop interiors: the play area must follow the room (ShopInteriorRoot, PatrolZone), not the
    /// player spawn, or the strip where merchants stand reads as outside and the stuck-escape branch
    /// disables blocking there. Also covers the one-unit placeholder sprite ppu.
    /// </summary>
    public class ShopInteriorPlayAreaRulesTests
    {
        // ShopInteriorRegistry: spawn (0,-2.5), patrol half-extents (5.5, 3.5); merchants sit at (1, 0.5).
        private static readonly Vector3 RoomCenter = Vector3.zero;
        private static readonly Vector3 LegacySpawnCenter = new Vector3(0f, -2.5f, 0f);
        private static readonly Vector2 PatrolHalfExtents = new Vector2(5.5f, 3.5f);
        private const float BodyRadius = 0.5f;

        [Test]
        public void BuildBounds_CentresOnRoom_CoversFullRoomHeight()
        {
            Bounds bounds = ShopInteriorPlayAreaRules.BuildBounds(RoomCenter, PatrolHalfExtents);

            Assert.AreEqual(0f, bounds.center.x, 1e-4f);
            Assert.AreEqual(0f, bounds.center.y, 1e-4f);
            Assert.AreEqual(11f, bounds.size.x, 1e-4f);
            Assert.AreEqual(7f, bounds.size.y, 1e-4f);
        }

        [Test]
        public void RoomBounds_KeepMerchantStandingSpotInside()
        {
            Bounds bounds = ShopInteriorPlayAreaRules.BuildBounds(RoomCenter, PatrolHalfExtents);

            // Where the player stands to talk to a merchant placed at (1, 0.5).
            Assert.IsFalse(
                WorldMovementPlayAreaBoundsRules.IsOutsidePlayAreaForBounds(
                    new Vector2(1f, 1f), BodyRadius, bounds),
                "The merchant's side of the room must count as inside the play area.");
        }

        [Test]
        public void SpawnCentredBounds_ReportMerchantSpotOutside_Regression()
        {
            // The old behaviour: bounds centred on PlayerSpawn sat 2.5 units low, so the upper half of
            // every room read as outside. WorldMovementBlockingRules then treated the origin cell as
            // blocked, took the stuck-escape branch and granted every move — shop NPCs became walk-through.
            Bounds legacy = ShopInteriorPlayAreaRules.BuildBounds(LegacySpawnCenter, PatrolHalfExtents);

            Assert.IsTrue(
                WorldMovementPlayAreaBoundsRules.IsOutsidePlayAreaForBounds(
                    new Vector2(1f, 1f), BodyRadius, legacy),
                "Guard for the regression: spawn-centred bounds must be what reports the merchant spot outside.");
        }

        [Test]
        public void BuildBounds_ClampsDegenerateHalfExtents()
        {
            Bounds bounds = ShopInteriorPlayAreaRules.BuildBounds(RoomCenter, Vector2.zero);

            Assert.AreEqual(1f, bounds.size.x, 1e-4f);
            Assert.AreEqual(1f, bounds.size.y, 1e-4f);
        }

        [Test]
        public void ResolveRoomCenter_FallsBackToOrigin_WhenRootMissing()
        {
            Assert.AreEqual(Vector3.zero, ShopInteriorPlayAreaRules.ResolveRoomCenter(null));
        }

        [Test]
        public void UnitPixelsPerUnit_MakesWhiteTextureOneWorldUnit()
        {
            // Texture2D.whiteTexture is 4x4; the old hardcoded 64 ppu made the sprite 0.0625 unit, so a
            // shop NPC authored at localScale 2.2 rendered 0.14 unit wide.
            Assert.AreEqual(4f, UnitWhiteSpriteRules.ResolveUnitPixelsPerUnit(4), 1e-4f);
            Assert.AreEqual(1f, 4f / UnitWhiteSpriteRules.ResolveUnitPixelsPerUnit(4), 1e-4f);
            Assert.AreEqual(1f, UnitWhiteSpriteRules.ResolveUnitPixelsPerUnit(0), 1e-4f);
        }
    }
}
