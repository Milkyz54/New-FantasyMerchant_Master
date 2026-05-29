using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DungeonFloorWarpPlayerPlacementBridgeTests
    {
        [Test]
        public void StandInFrontOfAscend_MovesAwayFromWarpTowardCenter()
        {
            Vector3 warp = DungeonFloorWarpPlacementRules.GetAscendWorldPosition(2);
            Vector3 stand = DungeonFloorWarpPlacementRules.GetStandInFrontOfAscendWarp(2);
            Assert.Greater(Vector2.Distance(warp, stand), 1.5f);
            Assert.Less(Vector2.Distance(stand, DungeonArenaLayoutRules.ArenaCenter),
                Vector2.Distance(warp, DungeonArenaLayoutRules.ArenaCenter));
        }

        [Test]
        public void StandInFrontOfAscend_DiffersBetweenFloors()
        {
            Vector3 f1 = DungeonFloorWarpPlacementRules.GetStandInFrontOfAscendWarp(1);
            Vector3 f2 = DungeonFloorWarpPlacementRules.GetStandInFrontOfAscendWarp(2);
            Assert.AreNotEqual(f1, f2);
        }

        [Test]
        public void AfterAscendingToFloor_StandAtLayoutEscapeExit_NotCornerAscend()
        {
            int floor = 2;
            Vector3 stand = DungeonFloorAscendPlayerPlacementRules.GetStandPositionAfterAscendingTo(floor);
            Vector3 layoutStand = DungeonFloorLayoutWarpPlayerPlacementRules.GetStandAfterAscendingToFloor(floor);
            Vector3 cornerAscendStand = DungeonFloorWarpPlacementRules.GetStandInFrontOfAscendWarp(floor);
            Assert.AreEqual(layoutStand, stand);
            Assert.AreNotEqual(cornerAscendStand, stand);
        }
    }
}
