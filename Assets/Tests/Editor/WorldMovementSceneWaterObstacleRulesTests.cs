using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// §NC coverage — Main's root-level WaterZone had neither a collider nor rect-rule coverage, so the
    /// hero walked on water. Water that §NC-D already owns (under ForestRoot) must stay collider-free so
    /// the Kappa parked on it is not pinned by a solid.
    /// </summary>
    public class WorldMovementSceneWaterObstacleRulesTests
    {
        [Test]
        public void ShouldAddWaterSolid_WaterOutsideRectRules_Blocks()
        {
            Assert.IsTrue(WorldMovementSceneWaterObstacleRules.ShouldAddWaterSolid(
                WorldMovementSceneWaterObstacleRules.WaterObjectName,
                coveredByRectRules: false));
        }

        [Test]
        public void ShouldAddWaterSolid_WaterOwnedByRectRules_IsLeftAlone()
        {
            Assert.IsFalse(
                WorldMovementSceneWaterObstacleRules.ShouldAddWaterSolid(
                    WorldMovementSceneWaterObstacleRules.WaterObjectName,
                    coveredByRectRules: true),
                "Forest water is stopped by LakeBridgeWalkableRules — a solid there would trap the Kappa.");
        }

        [Test]
        public void ShouldAddWaterSolid_OtherObjects_AreIgnored()
        {
            Assert.IsFalse(WorldMovementSceneWaterObstacleRules.ShouldAddWaterSolid("SeaZone", false),
                "SeaZone is resolved by the §NC-D sea rect, not by this host.");
            Assert.IsFalse(WorldMovementSceneWaterObstacleRules.ShouldAddWaterSolid("House", false));
            Assert.IsFalse(WorldMovementSceneWaterObstacleRules.ShouldAddWaterSolid(string.Empty, false));
            Assert.IsFalse(WorldMovementSceneWaterObstacleRules.ShouldAddWaterSolid(null, false));
        }

        [Test]
        public void ResolveSolidLocalSize_HugsSprite()
        {
            Vector2 size = WorldMovementSceneWaterObstacleRules.ResolveSolidLocalSize(Vector2.one);

            Assert.AreEqual(0.9f, size.x, 0.0001f);
            Assert.AreEqual(0.9f, size.y, 0.0001f);
        }

        [Test]
        public void ResolveSolidLocalSize_TinySprite_GetsFloor()
        {
            Vector2 size = WorldMovementSceneWaterObstacleRules.ResolveSolidLocalSize(new Vector2(0.06f, 0.06f));

            Assert.AreEqual(WorldMovementSceneWaterObstacleRules.MinSolidLocalSize, size.x, 0.0001f);
            Assert.AreEqual(WorldMovementSceneWaterObstacleRules.MinSolidLocalSize, size.y, 0.0001f);
        }

        [Test]
        public void ResolveSolidLocalSize_LargeSprite_IsNotCapped()
        {
            Vector2 size = WorldMovementSceneWaterObstacleRules.ResolveSolidLocalSize(new Vector2(6f, 3f));

            Assert.AreEqual(5.4f, size.x, 0.0001f, "Water must block the whole pool, not a small core.");
            Assert.AreEqual(2.7f, size.y, 0.0001f);
        }
    }
}
