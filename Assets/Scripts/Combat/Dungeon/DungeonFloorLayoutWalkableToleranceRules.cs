using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Lenient walk checks — open tiles stay walkable; only walls/trees block.</summary>
    public static class DungeonFloorLayoutWalkableToleranceRules
    {
        public const float DefaultOccupancyRadius = 0.38f;

        private static readonly Vector2[] SampleOffsets =
        {
            Vector2.zero,
            new Vector2(0.28f, 0f),
            new Vector2(-0.28f, 0f),
            new Vector2(0f, 0.28f),
            new Vector2(0f, -0.28f),
        };

        public static bool CanOccupyAtWorld(int floor, Vector2 world, float radius = DefaultOccupancyRadius)
        {
            if (!DungeonFloorAsciiLayoutRules.TryGetGrid(floor, out string[] rows))
            {
                return true;
            }

            for (int i = 0; i < SampleOffsets.Length; i++)
            {
                Vector2 sample = world + SampleOffsets[i];
                if (IsWalkableOrPassableCell(rows, sample))
                {
                    return true;
                }
            }

            return !IsBlockingCell(rows, world);
        }

        public static bool IsBlockingCellAtWorld(int floor, Vector2 world)
        {
            if (!DungeonFloorAsciiLayoutRules.TryGetGrid(floor, out string[] rows))
            {
                return false;
            }

            return IsBlockingCell(rows, world);
        }

        private static bool IsWalkableOrPassableCell(string[] rows, Vector2 world)
        {
            if (!TryWorldToCell(rows, world, out int col, out int row))
            {
                return false;
            }

            DungeonFloorLayoutCell cell = GetCell(rows, col, row);
            return IsPassableCell(cell);
        }

        private static bool IsBlockingCell(string[] rows, Vector2 world)
        {
            if (!TryWorldToCell(rows, world, out int col, out int row))
            {
                return false;
            }

            DungeonFloorLayoutCell cell = GetCell(rows, col, row);
            return cell == DungeonFloorLayoutCell.Wall || cell == DungeonFloorLayoutCell.Tree;
        }

        private static bool IsPassableCell(DungeonFloorLayoutCell cell)
        {
            return cell != DungeonFloorLayoutCell.Wall &&
                   cell != DungeonFloorLayoutCell.Tree &&
                   cell != DungeonFloorLayoutCell.Empty;
        }

        private static DungeonFloorLayoutCell GetCell(string[] rows, int col, int row)
        {
            string line = rows[row] ?? string.Empty;
            if (col < 0 || col >= line.Length)
            {
                return DungeonFloorLayoutCell.Wall;
            }

            return DungeonFloorAsciiLayoutRules.ParseCell(line[col]);
        }

        private static bool TryWorldToCell(string[] rows, Vector2 world, out int col, out int row)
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
            Vector3 local = (Vector3)world - DungeonArenaLayoutRules.ArenaCenter;
            col = Mathf.RoundToInt((local.x - originX) / cell);
            row = Mathf.RoundToInt((local.y - originY) / cell);
            return col >= 0 && col < cols && row >= 0 && row < rowCount;
        }
    }
}
