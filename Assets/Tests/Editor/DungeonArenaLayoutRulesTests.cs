using System.Collections.Generic;
using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DungeonArenaLayoutRulesTests
    {
        [Test]
        public void GroundScale_IsWiderThanLegacyDungeon()
        {
            Assert.Greater(DungeonArenaLayoutRules.GroundScale.x, 12f);
            Assert.Greater(DungeonArenaLayoutRules.GroundScale.y, 8f);
        }

        [Test]
        public void AscendWarp_IsOppositeCornerFromDescend_OnFloor3()
        {
            Vector3 up = DungeonFloorWarpPlacementRules.GetAscendWorldPosition(3);
            Vector3 down = DungeonFloorWarpPlacementRules.GetDescendWorldPosition(3);
            Assert.Greater(Vector2.Distance(up, down), 15f);
        }

        [Test]
        public void BoundaryWalls_FormFourSegments()
        {
            Assert.AreEqual(4, DungeonArenaLayoutRules.GetBoundaryWallSegments().Count);
        }
    }
}
