using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DungeonFloorLayoutWalkableToleranceRulesTests
    {
        [Test]
        public void Floor4_TrapTile_CanOccupy()
        {
            Assert.IsTrue(DungeonFloorAsciiLayoutRules.TryGetGrid(4, out string[] rows));
            DungeonFloorAsciiLayoutRules.CollectCells(4, DungeonFloorLayoutCell.Trap, CellScratch);
            Assert.Greater(CellScratch.Count, 0);
            Vector2 trap = CellScratch[0];
            Assert.IsTrue(DungeonFloorLayoutWalkableRules.IsWalkableWorld(4, trap));
            Assert.IsTrue(DungeonFloorLayoutWalkableToleranceRules.CanOccupyAtWorld(4, trap));
        }

        [Test]
        public void Floor4_OpenCorridor_CanOccupy()
        {
            Assert.IsTrue(DungeonFloorAsciiLayoutRules.TryGetGrid(4, out string[] rows));
            Vector3 open = DungeonFloorAsciiLayoutRules.CellToWorld(rows, 12, 9);
            Assert.IsTrue(DungeonFloorLayoutWalkableToleranceRules.CanOccupyAtWorld(4, open));
        }

        [Test]
        public void Floor4_WallTile_CannotOccupy()
        {
            Assert.IsTrue(DungeonFloorAsciiLayoutRules.TryGetGrid(4, out string[] rows));
            Vector3 wall = DungeonFloorAsciiLayoutRules.CellToWorld(rows, 0, 0);
            Assert.IsFalse(DungeonFloorLayoutWalkableToleranceRules.CanOccupyAtWorld(4, wall));
            Assert.IsTrue(DungeonFloorLayoutWalkableToleranceRules.IsBlockingCellAtWorld(4, wall));
            Assert.IsFalse(DungeonFloorLayoutMovementClampPolicyRules.ShouldSnapToWalkable(4, wall));
            Assert.IsFalse(DungeonFloorLayoutMovementClampPolicyRules.EnableRuntimeGridSnap);
        }

        [Test]
        public void RuntimePolicy_NeverSnapsOnProblemFloors()
        {
            int[] floors = { 4, 6, 7, 8, 9, 10 };
            for (int i = 0; i < floors.Length; i++)
            {
                int floor = floors[i];
                Assert.IsTrue(DungeonFloorAsciiLayoutRules.TryGetGrid(floor, out string[] rows));
                Vector3 open = DungeonFloorAsciiLayoutRules.CellToWorld(rows, rows[0].Length / 2, rows.Length / 2);
                Assert.IsFalse(
                    DungeonFloorLayoutMovementClampPolicyRules.ShouldSnapToWalkable(floor, open),
                    $"Floor {floor} must not grid-snap during movement");
            }
        }

        [Test]
        public void AllFloors_OpenFloorNearWall_DoesNotRequireSnap()
        {
            for (int floor = 1; floor <= 10; floor++)
            {
                if (!DungeonFloorAsciiLayoutRules.TryGetGrid(floor, out string[] rows))
                {
                    continue;
                }

                bool found = false;
                for (int row = 0; row < rows.Length && !found; row++)
                {
                    string line = rows[row] ?? string.Empty;
                    for (int col = 0; col < line.Length; col++)
                    {
                        if (DungeonFloorAsciiLayoutRules.ParseCell(line[col]) != DungeonFloorLayoutCell.Floor)
                        {
                            continue;
                        }

                        bool touchesWall = false;
                        if (col > 0 && DungeonFloorAsciiLayoutRules.ParseCell(line[col - 1]) == DungeonFloorLayoutCell.Wall)
                        {
                            touchesWall = true;
                        }

                        if (!touchesWall)
                        {
                            continue;
                        }

                        Vector3 open = DungeonFloorAsciiLayoutRules.CellToWorld(rows, col, row);
                        Assert.IsTrue(
                            DungeonFloorLayoutWalkableToleranceRules.CanOccupyAtWorld(floor, open),
                            $"Floor {floor} open tile beside wall should be walkable");
                        Assert.IsFalse(
                            DungeonFloorLayoutMovementClampPolicyRules.ShouldSnapToWalkable(floor, open),
                            $"Floor {floor} open tile beside wall must not snap");
                        found = true;
                        break;
                    }
                }

                Assert.IsTrue(found, $"Floor {floor} should have a floor cell beside a wall");
            }
        }

        [Test]
        public void AllFloors_TrapCells_AreWalkableInRules()
        {
            for (int floor = 1; floor <= 10; floor++)
            {
                if (!DungeonFloorAsciiLayoutRules.TryGetGrid(floor, out _))
                {
                    continue;
                }

                DungeonFloorAsciiLayoutRules.CollectCells(floor, DungeonFloorLayoutCell.Trap, CellScratch);
                for (int i = 0; i < CellScratch.Count; i++)
                {
                    Assert.IsTrue(
                        DungeonFloorLayoutWalkableRules.IsWalkableWorld(floor, CellScratch[i]),
                        $"Floor {floor} trap at {CellScratch[i]} should be walkable");
                }
            }
        }

        private static readonly System.Collections.Generic.List<Vector3> CellScratch =
            new System.Collections.Generic.List<Vector3>(32);
    }
}
