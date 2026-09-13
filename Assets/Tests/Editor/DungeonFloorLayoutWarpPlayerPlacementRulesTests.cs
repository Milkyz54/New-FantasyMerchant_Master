using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DungeonFloorLayoutWarpPlayerPlacementRulesTests
    {
        [Test]
        public void AfterAscending_StandNearLayoutEscapeExit_NotCornerSlot()
        {
            for (int floor = 1; floor <= 5; floor++)
            {
                Vector3 warp = DungeonFloorLayoutWarpPlayerPlacementRules.GetLayoutWarpWorld(
                    floor,
                    DungeonFloorLayoutCell.EscapeExit);
                Vector3 stand = DungeonFloorLayoutWarpPlayerPlacementRules.GetStandAfterAscendingToFloor(floor);
                Vector3 cornerStand = DungeonFloorWarpPlacementRules.GetStandInFrontOfDescendWarp(floor);

                Assert.Less(Vector2.Distance(warp, stand), 6.5f, $"Floor {floor} stand far from ^ warp");
                Assert.Greater(Vector2.Distance(warp, stand), 0.8f);
                Assert.AreEqual(
                    stand,
                    DungeonFloorAscendPlayerPlacementRules.GetStandPositionAfterAscendingTo(floor));
            }
        }

        [Test]
        public void AfterDescending_StandNearLayoutStairDown()
        {
            for (int floor = 2; floor <= 5; floor++)
            {
                Vector3 warp = DungeonFloorLayoutWarpPlayerPlacementRules.GetLayoutWarpWorld(
                    floor,
                    DungeonFloorLayoutCell.StairDown);
                Vector3 stand = DungeonFloorLayoutWarpPlayerPlacementRules.GetStandAfterDescendingToFloor(floor);

                Assert.Less(Vector2.Distance(warp, stand), 4.5f, $"Floor {floor} stand far from v warp");
                Assert.Greater(Vector2.Distance(warp, stand), 0.8f);
            }
        }

        [Test]
        public void AscendStand_DiffersPerFloor()
        {
            Vector3 f1 = DungeonFloorLayoutWarpPlayerPlacementRules.GetStandAfterAscendingToFloor(1);
            Vector3 f3 = DungeonFloorLayoutWarpPlayerPlacementRules.GetStandAfterAscendingToFloor(3);
            Assert.AreNotEqual(f1, f3);
        }
    }
}
