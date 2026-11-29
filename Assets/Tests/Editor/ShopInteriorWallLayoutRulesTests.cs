using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// §NC — shop interior walls. The colliders used to auto-size themselves from a 0.0625-unit sprite,
    /// leaving the north wall roughly 0.75 x 0.03 instead of 12 x 0.5, so the room had no real perimeter.
    /// These lock the geometry to the same half-extents the play area and the PatrolZone use.
    /// </summary>
    public class ShopInteriorWallLayoutRulesTests
    {
        // ShopInteriorRegistry: patrol half-extents (5.5, 3.5); LakeNolandShopInteriorRules: (5, 3).
        private static readonly Vector2 RegistryHalfExtents = new Vector2(5.5f, 3.5f);
        private static readonly Vector2 NolandHalfExtents = new Vector2(5f, 3f);
        private const float Thickness = ShopInteriorWallLayoutRules.DefaultWallThickness;
        private const float BodyRadius = 0.5f;

        [Test]
        public void Walls_SealTheWholePerimeter_CornersIncluded()
        {
            Assert.IsTrue(
                ShopInteriorWallLayoutRules.PerimeterIsSealed(RegistryHalfExtents, Thickness),
                "Every side and corner of the room must be covered by a wall.");
            Assert.IsTrue(
                ShopInteriorWallLayoutRules.PerimeterIsSealed(NolandHalfExtents, Thickness),
                "The Noland interior half-extents must seal too.");
        }

        [Test]
        public void Walls_HaveFourSides_WithTheAuthoredSizes()
        {
            ShopInteriorWallRect[] walls = ShopInteriorWallLayoutRules.BuildWalls(RegistryHalfExtents, Thickness);

            Assert.AreEqual(4, walls.Length);

            // North/south run a thickness past each side so the corners are sealed: 11 + 2 * 0.5 = 12.
            Assert.AreEqual(12f, walls[0].LocalSize.x, 1e-4f);
            Assert.AreEqual(Thickness, walls[0].LocalSize.y, 1e-4f);
            Assert.AreEqual(Thickness, walls[2].LocalSize.x, 1e-4f);
            Assert.AreEqual(7f, walls[2].LocalSize.y, 1e-4f);
        }

        [Test]
        public void WallInnerFaces_MatchThePlayAreaBounds()
        {
            Bounds playArea = ShopInteriorPlayAreaRules.BuildBounds(Vector3.zero, RegistryHalfExtents);
            ShopInteriorWallRect[] walls = ShopInteriorWallLayoutRules.BuildWalls(RegistryHalfExtents, Thickness);

            Assert.AreEqual(playArea.max.y, walls[0].ToBounds().min.y, 1e-4f, "North wall inner face");
            Assert.AreEqual(playArea.min.y, walls[1].ToBounds().max.y, 1e-4f, "South wall inner face");
            Assert.AreEqual(playArea.max.x, walls[2].ToBounds().min.x, 1e-4f, "East wall inner face");
            Assert.AreEqual(playArea.min.x, walls[3].ToBounds().max.x, 1e-4f, "West wall inner face");
        }

        [Test]
        public void Walls_DoNotEatIntoTheRoom()
        {
            Assert.IsTrue(ShopInteriorWallLayoutRules.WallsStayOutsideRoom(RegistryHalfExtents, Thickness));
            Assert.IsTrue(ShopInteriorWallLayoutRules.WallsStayOutsideRoom(NolandHalfExtents, Thickness));
        }

        [Test]
        public void PointBeyondTheWall_IsOutsideThePlayArea()
        {
            Bounds playArea = ShopInteriorPlayAreaRules.BuildBounds(Vector3.zero, RegistryHalfExtents);

            Assert.IsTrue(
                WorldMovementPlayAreaBoundsRules.IsOutsidePlayAreaForBounds(
                    new Vector2(0f, 3.6f), BodyRadius, playArea),
                "Past the north wall must read as outside.");
            Assert.IsTrue(
                WorldMovementPlayAreaBoundsRules.IsOutsidePlayAreaForBounds(
                    new Vector2(5.6f, 0f), BodyRadius, playArea),
                "Past the east wall must read as outside.");
        }

        [Test]
        public void ExitDoor_StaysReachableBehindTheWalls()
        {
            // ShopInteriorNpcSpawner.EnsureExitPortal: local (0, -3.5), scale (2.5, 1.2), collider (2, 1).
            Bounds exitTrigger = new Bounds(
                new Vector3(0f, -3.5f, 0f),
                new Vector3(2f * 2.5f, 1f * 1.2f, 0.1f));

            Assert.IsTrue(
                ShopInteriorWallLayoutRules.ExitStaysReachable(RegistryHalfExtents, BodyRadius, exitTrigger),
                "The player must still be able to stand in the exit trigger and get the prompt.");
        }

        [Test]
        public void ExitFarOutside_IsReportedUnreachable()
        {
            Bounds unreachable = new Bounds(new Vector3(0f, -20f, 0f), new Vector3(5f, 1.2f, 0.1f));

            Assert.IsFalse(
                ShopInteriorWallLayoutRules.ExitStaysReachable(RegistryHalfExtents, BodyRadius, unreachable),
                "Guard for the check itself: an exit outside the room must fail.");
        }
    }
}
