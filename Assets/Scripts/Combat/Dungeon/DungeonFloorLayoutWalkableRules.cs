using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Walkability from DUNGEON_FloorLayouts ASCII grids (replaces zigzag path for movement).</summary>
    public static class DungeonFloorLayoutWalkableRules
    {
        private static readonly List<Vector3> CellScratch = new List<Vector3>(128);

        public static bool IsWalkableWorld(int floor, Vector3 world)
        {
            if (!DungeonArenaLayoutRules.IsInsideArena(world))
            {
                return false;
            }

            if (!DungeonFloorAsciiLayoutRules.TryGetGrid(floor, out string[] rows))
            {
                return true;
            }

            if (!TryWorldToCell(rows, world, out int col, out int row))
            {
                return false;
            }

            return IsWalkableCell(rows, col, row);
        }

        public static Vector3 ClampToNearestWalkable(int floor, Vector3 world)
        {
            if (IsWalkableWorld(floor, world))
            {
                return world;
            }

            if (!DungeonFloorAsciiLayoutRules.TryGetGrid(floor, out string[] rows))
            {
                return world;
            }

            CollectWalkableWorldPositions(floor, rows, CellScratch);
            if (CellScratch.Count == 0)
            {
                return world;
            }

            Vector3 nearest = CellScratch[0];
            float best = float.MaxValue;
            for (int i = 0; i < CellScratch.Count; i++)
            {
                float dist = (CellScratch[i] - world).sqrMagnitude;
                if (dist < best)
                {
                    best = dist;
                    nearest = CellScratch[i];
                }
            }

            nearest.z = world.z;
            return nearest;
        }

        public static Vector3 FindClearestStandNearWarp(int floor, DungeonFloorLayoutCell warpCell)
        {
            if (!DungeonFloorAsciiLayoutRules.TryGetGrid(floor, out string[] rows))
            {
                return DungeonFloorWarpPlacementRules.GetStandPositionInFrontOfWarp(
                    DungeonFloorLayoutWarpPlayerPlacementRules.GetLayoutWarpWorld(floor, warpCell));
            }

            if (!TryFindFirstCell(rows, warpCell, out int warpCol, out int warpRow))
            {
                return DungeonFloorAsciiLayoutRules.CellToWorld(rows, 1, 1);
            }

            int bestCol = warpCol;
            int bestRow = warpRow;
            int bestScore = -1;
            bool foundOpen = false;
            for (int row = 0; row < rows.Length; row++)
            {
                string line = rows[row] ?? string.Empty;
                for (int col = 0; col < line.Length; col++)
                {
                    if (!IsWalkableCell(rows, col, row))
                    {
                        continue;
                    }

                    int score = CountWalkableNeighbors(rows, col, row);
                    int distFromWarp = Mathf.Abs(col - warpCol) + Mathf.Abs(row - warpRow);
                    if (distFromWarp == 0)
                    {
                        continue;
                    }

                    int combined = score * 10 - distFromWarp;
                    if (combined > bestScore)
                    {
                        bestScore = combined;
                        bestCol = col;
                        bestRow = row;
                        foundOpen = true;
                    }
                }
            }

            if (!foundOpen)
            {
                for (int row = 0; row < rows.Length; row++)
                {
                    string line = rows[row] ?? string.Empty;
                    for (int col = 0; col < line.Length; col++)
                    {
                        if (IsWalkableCell(rows, col, row))
                        {
                            return DungeonFloorAsciiLayoutRules.CellToWorld(rows, col, row);
                        }
                    }
                }
            }

            return DungeonFloorAsciiLayoutRules.CellToWorld(rows, bestCol, bestRow);
        }

        private static void CollectWalkableWorldPositions(int floor, string[] rows, List<Vector3> output)
        {
            output.Clear();
            for (int row = 0; row < rows.Length; row++)
            {
                string line = rows[row] ?? string.Empty;
                for (int col = 0; col < line.Length; col++)
                {
                    if (!IsWalkableCell(rows, col, row))
                    {
                        continue;
                    }

                    output.Add(DungeonFloorAsciiLayoutRules.CellToWorld(rows, col, row));
                }
            }
        }

        private static int CountWalkableNeighbors(string[] rows, int col, int row)
        {
            int count = 0;
            if (IsWalkableCell(rows, col + 1, row))
            {
                count++;
            }

            if (IsWalkableCell(rows, col - 1, row))
            {
                count++;
            }

            if (IsWalkableCell(rows, col, row + 1))
            {
                count++;
            }

            if (IsWalkableCell(rows, col, row - 1))
            {
                count++;
            }

            return count;
        }

        private static bool TryFindFirstCell(string[] rows, DungeonFloorLayoutCell type, out int col, out int row)
        {
            for (row = 0; row < rows.Length; row++)
            {
                string line = rows[row] ?? string.Empty;
                for (col = 0; col < line.Length; col++)
                {
                    if (DungeonFloorAsciiLayoutRules.ParseCell(line[col]) == type)
                    {
                        return true;
                    }
                }
            }

            col = -1;
            row = -1;
            return false;
        }

        private static bool IsWalkableCell(string[] rows, int col, int row)
        {
            if (row < 0 || row >= rows.Length)
            {
                return false;
            }

            string line = rows[row] ?? string.Empty;
            if (col < 0 || col >= line.Length)
            {
                return false;
            }

            DungeonFloorLayoutCell cell = DungeonFloorAsciiLayoutRules.ParseCell(line[col]);
            return cell == DungeonFloorLayoutCell.Floor ||
                   cell == DungeonFloorLayoutCell.Hazard ||
                   cell == DungeonFloorLayoutCell.SpawnZone ||
                   cell == DungeonFloorLayoutCell.PlayerStart ||
                   cell == DungeonFloorLayoutCell.EscapeExit ||
                   cell == DungeonFloorLayoutCell.StairDown ||
                   cell == DungeonFloorLayoutCell.ExitPortal ||
                   cell == DungeonFloorLayoutCell.Trap ||
                   cell == DungeonFloorLayoutCell.TreasureChest;
        }

        private static bool TryWorldToCell(string[] rows, Vector3 world, out int col, out int row)
        {
            col = -1;
            row = -1;
            int cols = DungeonFloorAsciiLayoutRules.GetColumnCount(rows);
            int rowCount = DungeonFloorAsciiLayoutRules.GetRowCount(rows);
            if (cols <= 0 || rowCount <= 0)
            {
                return false;
            }

            float cell = DungeonFloorAsciiLayoutRules.ResolveCellSize(rows);
            float originX = -(cols - 1) * 0.5f * cell;
            float originY = -(rowCount - 1) * 0.5f * cell;
            Vector3 local = world - DungeonArenaLayoutRules.ArenaCenter;
            col = Mathf.RoundToInt((local.x - originX) / cell);
            row = Mathf.RoundToInt((local.y - originY) / cell);
            return col >= 0 && col < cols && row >= 0 && row < rowCount;
        }
    }
}
