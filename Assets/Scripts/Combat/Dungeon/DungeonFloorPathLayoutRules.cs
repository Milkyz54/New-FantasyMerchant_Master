using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>§Dg2 — per-floor zigzag walkable corridors; monsters spawn on path, stairs at path end.</summary>
    public static class DungeonFloorPathLayoutRules
    {
        public const float CellSize = 2.15f;
        public const int GridColumns = 13;
        public const int GridRows = 9;

        public static readonly Color PathFloorColor = new Color32(0x35, 0x2E, 0x26, 0xFF);
        public static readonly Color BlockedTileColor = new Color32(0x12, 0x12, 0x12, 0xFF);

        public static int GetPathVariant(int floor)
        {
            int f = Mathf.Clamp(floor, DungeonFloorAscendRules.MinFloor, DungeonFloorAscendRules.MaxFloor);
            return f - 1;
        }

        public static HashSet<Vector2Int> BuildWalkableCells(int floor)
        {
            int variant = GetPathVariant(floor);
            var cells = new HashSet<Vector2Int>();
            AddSnakeCorridor(cells, variant);

            if (variant % 4 == 1)
            {
                MirrorCellsY(cells);
            }

            if (variant % 4 >= 2)
            {
                MirrorCellsX(cells);
            }

            if (variant % 3 == 0)
            {
                WidenAlternateRows(cells, variant);
            }

            return cells;
        }

        public static Vector3 GetPlayerSpawnWorld(int floor)
        {
            Vector2Int cell = FindStartCell(floor);
            return CellToWorld(cell);
        }

        public static Vector3 GetAscendWarpWorldPosition(int floor)
        {
            return CellToWorld(FindEndCell(floor));
        }

        public static Vector3 GetDescendWarpWorldPosition(int floor)
        {
            return CellToWorld(FindStartCell(floor));
        }

        public static Vector3 GetStairsWorldPosition(int floor)
        {
            return GetAscendWarpWorldPosition(floor);
        }

        public static Vector3 ClampToNearestWalkable(int floor, Vector3 world)
        {
            HashSet<Vector2Int> walkable = BuildWalkableCells(floor);
            if (walkable.Count == 0)
            {
                return world;
            }

            Vector2Int nearest = FindStartCell(floor);
            float best = float.MaxValue;
            foreach (Vector2Int cell in walkable)
            {
                Vector3 candidate = CellToWorld(cell);
                float dist = (candidate - world).sqrMagnitude;
                if (dist < best)
                {
                    best = dist;
                    nearest = cell;
                }
            }

            Vector3 snapped = CellToWorld(nearest);
            snapped.z = world.z;
            return snapped;
        }

        public static IReadOnlyList<Vector3> BuildMonsterSpawnPositions(int floor, int maxCount)
        {
            HashSet<Vector2Int> walkable = BuildWalkableCells(floor);
            List<Vector2Int> ordered = OrderAlongPath(walkable, floor);
            var spawns = new List<Vector3>();
            int skipEnds = 1;
            int start = Mathf.Min(skipEnds, Mathf.Max(0, ordered.Count - 1));
            int end = Mathf.Max(start + 1, ordered.Count - skipEnds);
            for (int i = start; i < end && spawns.Count < maxCount; i++)
            {
                spawns.Add(CellToWorld(ordered[i]));
            }

            if (spawns.Count == 0)
            {
                spawns.Add(GetPlayerSpawnWorld(floor));
            }

            return spawns;
        }

        public static IReadOnlyList<(Vector3 center, Vector2 size)> GetInteriorWallTiles(int floor)
        {
            HashSet<Vector2Int> walkable = BuildWalkableCells(floor);
            var walls = new List<(Vector3, Vector2)>();
            for (int row = 0; row < GridRows; row++)
            {
                for (int col = 0; col < GridColumns; col++)
                {
                    var cell = new Vector2Int(col, row);
                    if (walkable.Contains(cell))
                    {
                        continue;
                    }

                    walls.Add((CellToWorld(cell), new Vector2(CellSize * 1.12f, CellSize * 1.12f)));
                }
            }

            return walls;
        }

        public static bool IsWalkableWorld(int floor, Vector3 world)
        {
            if (!DungeonArenaLayoutRules.IsInsideArena(world))
            {
                return false;
            }

            Vector2Int cell = WorldToCell(world);
            return BuildWalkableCells(floor).Contains(cell);
        }

        private static void AddSnakeCorridor(HashSet<Vector2Int> cells, int variant)
        {
            int rowOffset = variant % GridRows;
            int colShift = variant % 4;
            int usableCols = Mathf.Max(4, GridColumns - colShift);
            for (int r = 0; r < GridRows; r++)
            {
                int row = (r + rowOffset) % GridRows;
                bool leftToRight = ((row + variant) % 2) == 0;
                if (leftToRight)
                {
                    for (int c = 0; c < usableCols; c++)
                    {
                        cells.Add(new Vector2Int(c + colShift, row));
                    }
                }
                else
                {
                    for (int c = usableCols - 1; c >= 0; c--)
                    {
                        cells.Add(new Vector2Int(c + colShift, row));
                    }
                }
            }
        }

        private static void WidenAlternateRows(HashSet<Vector2Int> cells, int variant)
        {
            var extra = new List<Vector2Int>();
            foreach (Vector2Int cell in cells)
            {
                if ((cell.y + variant) % 2 == 0 && cell.y + 1 < GridRows)
                {
                    extra.Add(new Vector2Int(cell.x, cell.y + 1));
                }
            }

            for (int i = 0; i < extra.Count; i++)
            {
                cells.Add(extra[i]);
            }
        }

        private static void MirrorCellsX(HashSet<Vector2Int> cells)
        {
            var mirrored = new List<Vector2Int>();
            foreach (Vector2Int cell in cells)
            {
                mirrored.Add(new Vector2Int(GridColumns - 1 - cell.x, cell.y));
            }

            cells.Clear();
            for (int i = 0; i < mirrored.Count; i++)
            {
                cells.Add(mirrored[i]);
            }
        }

        private static void MirrorCellsY(HashSet<Vector2Int> cells)
        {
            var mirrored = new List<Vector2Int>();
            foreach (Vector2Int cell in cells)
            {
                mirrored.Add(new Vector2Int(cell.x, GridRows - 1 - cell.y));
            }

            cells.Clear();
            for (int i = 0; i < mirrored.Count; i++)
            {
                cells.Add(mirrored[i]);
            }
        }

        private static Vector2Int FindStartCell(int floor)
        {
            List<Vector2Int> ordered = OrderAlongPath(BuildWalkableCells(floor), floor);
            return ordered.Count > 0 ? ordered[0] : Vector2Int.zero;
        }

        private static Vector2Int FindEndCell(int floor)
        {
            List<Vector2Int> ordered = OrderAlongPath(BuildWalkableCells(floor), floor);
            return ordered.Count > 0 ? ordered[ordered.Count - 1] : new Vector2Int(GridColumns - 1, GridRows - 1);
        }

        private static List<Vector2Int> OrderAlongPath(HashSet<Vector2Int> walkable, int floor)
        {
            var ordered = new List<Vector2Int>();
            int variant = GetPathVariant(floor);
            int rowOffset = variant % GridRows;
            int colShift = variant % 4;
            int usableCols = Mathf.Max(4, GridColumns - colShift);
            for (int r = 0; r < GridRows; r++)
            {
                int row = (r + rowOffset) % GridRows;
                bool leftToRight = ((row + variant) % 2) == 0;
                if (leftToRight)
                {
                    for (int c = 0; c < usableCols; c++)
                    {
                        var cell = new Vector2Int(c + colShift, row);
                        if (walkable.Contains(cell))
                        {
                            ordered.Add(cell);
                        }
                    }
                }
                else
                {
                    for (int c = usableCols - 1; c >= 0; c--)
                    {
                        var cell = new Vector2Int(c + colShift, row);
                        if (walkable.Contains(cell))
                        {
                            ordered.Add(cell);
                        }
                    }
                }
            }

            return ordered;
        }

        public static Vector3 CellToWorld(Vector2Int cell)
        {
            float originX = -DungeonArenaLayoutRules.ArenaHalfExtents.x + DungeonArenaLayoutRules.StairsEdgeInset;
            float originY = -DungeonArenaLayoutRules.ArenaHalfExtents.y + DungeonArenaLayoutRules.StairsEdgeInset;
            return DungeonArenaLayoutRules.ArenaCenter + new Vector3(
                originX + cell.x * CellSize,
                originY + cell.y * CellSize,
                0f);
        }

        private static Vector2Int WorldToCell(Vector3 world)
        {
            float originX = -DungeonArenaLayoutRules.ArenaHalfExtents.x + DungeonArenaLayoutRules.StairsEdgeInset;
            float originY = -DungeonArenaLayoutRules.ArenaHalfExtents.y + DungeonArenaLayoutRules.StairsEdgeInset;
            Vector3 local = world - DungeonArenaLayoutRules.ArenaCenter;
            int col = Mathf.RoundToInt((local.x - originX) / CellSize);
            int row = Mathf.RoundToInt((local.y - originY) / CellSize);
            return new Vector2Int(
                Mathf.Clamp(col, 0, GridColumns - 1),
                Mathf.Clamp(row, 0, GridRows - 1));
        }
    }
}
