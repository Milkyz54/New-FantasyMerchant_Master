using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DungeonFloorLayoutWalkableRulesTests
    {
        [Test]
        public void Floor5_ClearestStand_IsNotCornerWarpCell()
        {
            Vector3 warp = DungeonFloorLayoutWarpPlayerPlacementRules.GetLayoutWarpWorld(
                5,
                DungeonFloorLayoutCell.EscapeExit);
            Vector3 stand = DungeonFloorLayoutWalkableRules.FindClearestStandNearWarp(
                5,
                DungeonFloorLayoutCell.EscapeExit);

            Assert.Greater(Vector2.Distance(warp, stand), 0.5f);
            Assert.IsTrue(DungeonFloorLayoutWalkableRules.IsWalkableWorld(5, stand));
        }

        [Test]
        public void Floor5_OpenFloorTile_IsWalkable()
        {
            Assert.IsTrue(DungeonFloorAsciiLayoutRules.TryGetGrid(5, out string[] rows));
            Vector3 centerFloor = DungeonFloorAsciiLayoutRules.CellToWorld(rows, 10, 6);
            Assert.IsTrue(DungeonFloorLayoutWalkableRules.IsWalkableWorld(5, centerFloor));
        }

        [Test]
        public void Floor5_WallTile_IsNotWalkable()
        {
            Assert.IsTrue(DungeonFloorAsciiLayoutRules.TryGetGrid(5, out string[] rows));
            Vector3 wall = DungeonFloorAsciiLayoutRules.CellToWorld(rows, 0, 0);
            Assert.IsFalse(DungeonFloorLayoutWalkableRules.IsWalkableWorld(5, wall));
        }
    }
}
