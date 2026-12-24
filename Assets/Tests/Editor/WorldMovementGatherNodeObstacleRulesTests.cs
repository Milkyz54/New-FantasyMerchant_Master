using FantasyMerchant.Farm;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// §NC coverage — trees and rocks (FarmGatherNode) had only a sprite plus an interact trigger, so the
    /// hero walked straight through them. Ground-level nodes must stay walkable, and the new solid must
    /// never grow past the node's interact trigger or [E] would become unreachable.
    /// </summary>
    public class WorldMovementGatherNodeObstacleRulesTests
    {
        [Test]
        public void ShouldBlockKind_TreeRockAndOre_Block()
        {
            Assert.IsTrue(WorldMovementGatherNodeObstacleRules.ShouldBlockKind(FarmGatherKind.Tree));
            Assert.IsTrue(WorldMovementGatherNodeObstacleRules.ShouldBlockKind(FarmGatherKind.Rock));
            Assert.IsTrue(WorldMovementGatherNodeObstacleRules.ShouldBlockKind(FarmGatherKind.IronDeposit));
        }

        [Test]
        public void ShouldBlockKind_GroundNodes_StayWalkable()
        {
            Assert.IsFalse(WorldMovementGatherNodeObstacleRules.ShouldBlockKind(FarmGatherKind.GrassBush),
                "Grass sits on the ground — blocking it would wall off the farm loop.");
            Assert.IsFalse(WorldMovementGatherNodeObstacleRules.ShouldBlockKind(FarmGatherKind.ClayDeposit),
                "Clay is dug while standing on it.");
        }

        [Test]
        public void ResolveSolidLocalSize_HugsSpriteWithoutFillingIt()
        {
            Vector2 size = WorldMovementGatherNodeObstacleRules.ResolveSolidLocalSize(Vector2.one);

            Assert.AreEqual(0.75f, size.x, 0.0001f);
            Assert.AreEqual(0.75f, size.y, 0.0001f);
        }

        [Test]
        public void ResolveSolidLocalSize_TinySprite_GetsFloor()
        {
            Vector2 size = WorldMovementGatherNodeObstacleRules.ResolveSolidLocalSize(new Vector2(0.05f, 0.05f));

            Assert.AreEqual(WorldMovementGatherNodeObstacleRules.MinSolidLocalSize, size.x, 0.0001f);
            Assert.AreEqual(WorldMovementGatherNodeObstacleRules.MinSolidLocalSize, size.y, 0.0001f);
        }

        [Test]
        public void KeepsInteractReachable_ResolvedSize_StaysInsideTrigger()
        {
            Vector2 size = WorldMovementGatherNodeObstacleRules.ResolveSolidLocalSize(Vector2.one);

            Assert.IsTrue(WorldMovementGatherNodeObstacleRules.KeepsInteractReachable(size),
                "Blocking must stop the hero inside the interact trigger, otherwise [E] never registers.");
        }

        [Test]
        public void KeepsInteractReachable_OversizedSolid_IsRejected()
        {
            Assert.IsFalse(WorldMovementGatherNodeObstacleRules.KeepsInteractReachable(new Vector2(1.2f, 1.2f)));
        }

        [Test]
        public void ShouldSolidBlock_DepletedNode_StopsBlocking()
        {
            Assert.IsTrue(WorldMovementGatherNodeObstacleRules.ShouldSolidBlock(true, true));
            Assert.IsFalse(WorldMovementGatherNodeObstacleRules.ShouldSolidBlock(false, true),
                "A chopped tree hides its sprite — leaving the solid on would be an invisible wall.");
            Assert.IsFalse(WorldMovementGatherNodeObstacleRules.ShouldSolidBlock(true, false));
        }
    }
}
