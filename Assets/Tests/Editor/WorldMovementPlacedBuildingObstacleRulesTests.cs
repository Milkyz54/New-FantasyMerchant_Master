using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// §NC coverage — player-placed buildings must stop the hero in the commercial zone, where the marker
    /// is drawn at ~0.5 world units. The same "Placed_*" name is also used by the generic Main marker,
    /// which renders as a 0.02-0.16 unit dot: blocking that one would be an invisible wall, so the
    /// rendered size is what decides. Pens and farm plots stay walkable by design.
    /// </summary>
    public class WorldMovementPlacedBuildingObstacleRulesTests
    {
        [Test]
        public void ShouldBlockMarker_CommercialPadMarker_Blocks()
        {
            Assert.IsTrue(WorldMovementPlacedBuildingObstacleRules.ShouldBlockMarker(
                "Placed_CB001_1a2b3c4d",
                visibleWorldSize: new Vector2(0.5f, 0.5f),
                walkableByDesign: false));
        }

        [Test]
        public void ShouldBlockMarker_DotSizedMarker_IsLeftWalkable()
        {
            Assert.IsFalse(
                WorldMovementPlacedBuildingObstacleRules.ShouldBlockMarker(
                    "Placed_CB001_1a2b3c4d",
                    visibleWorldSize: new Vector2(0.06f, 0.06f),
                    walkableByDesign: false),
                "The generic marker renders as a dot — a solid there is an invisible wall, not a building.");
        }

        [Test]
        public void ShouldBlockMarker_WalkableByDesign_IsLeftWalkable()
        {
            Assert.IsFalse(
                WorldMovementPlacedBuildingObstacleRules.ShouldBlockMarker(
                    "Placed_AF001_1a2b3c4d",
                    visibleWorldSize: new Vector2(3.5f, 3.5f),
                    walkableByDesign: true),
                "The pen fences itself and the farm plot is worked from on top of it.");
        }

        [Test]
        public void ShouldBlockMarker_NonMarkerObjects_AreIgnored()
        {
            Assert.IsFalse(WorldMovementPlacedBuildingObstacleRules.ShouldBlockMarker(
                "House", new Vector2(1.5f, 1.5f), false));
            Assert.IsFalse(WorldMovementPlacedBuildingObstacleRules.ShouldBlockMarker(
                string.Empty, new Vector2(1.5f, 1.5f), false));
            Assert.IsFalse(WorldMovementPlacedBuildingObstacleRules.ShouldBlockMarker(
                null, new Vector2(1.5f, 1.5f), false));
        }

        [Test]
        public void ShouldBlockMarker_ThinMarker_IsLeftWalkable()
        {
            Assert.IsFalse(
                WorldMovementPlacedBuildingObstacleRules.ShouldBlockMarker(
                    "Placed_CB001_1a2b3c4d",
                    visibleWorldSize: new Vector2(0.8f, 0.05f),
                    walkableByDesign: false),
                "Both axes must be visible — a hairline would block on something the player cannot see.");
        }

        [Test]
        public void IsPlacedMarkerName_MatchesSpawnedMarkerNaming()
        {
            Assert.IsTrue(WorldMovementPlacedBuildingObstacleRules.IsPlacedMarkerName("Placed_FP001_abcd1234"));
            Assert.IsFalse(WorldMovementPlacedBuildingObstacleRules.IsPlacedMarkerName("GatherNode_Tree"));
        }

        [Test]
        public void ResolveSolidWorldSize_HugsVisibleSprite()
        {
            Vector2 size = WorldMovementPlacedBuildingObstacleRules.ResolveSolidWorldSize(new Vector2(0.5f, 0.5f));

            Assert.AreEqual(0.45f, size.x, 0.0001f);
            Assert.AreEqual(0.45f, size.y, 0.0001f);
        }
    }
}
