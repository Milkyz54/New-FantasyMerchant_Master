using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Widens 1-tile bottlenecks and connects sealed spawn rooms on ASCII dungeon grids.</summary>
    public static class DungeonFloorLayoutGridConnectivityFixRules
    {
        public const int MinCorridorWidth = 2;

        public static string[] ApplyFixedLayout(string[] sourceRows)
        {
            if (sourceRows == null || sourceRows.Length == 0)
            {
                return sourceRows;
            }

            char[][] grid = ToGrid(sourceRows);
            for (int pass = 0; pass < 5; pass++)
            {
                WidenOneTileCorridors(grid);
                ConnectIsolatedSpawnRegions(grid);
            }

            return FromGrid(grid);
        }

        public static bool HasOneTileBottleneck(string[] rows)
        {
            char[][] grid = ToGrid(rows);
            return ScanOneTileBottlenecks(grid).Count > 0;
        }

        public static int CountWalkableComponents(string[] rows)
        {
            char[][] grid = ToGrid(rows);
            return FloodFillComponents(grid, out _, out _);
        }

        public static bool SpawnCellsReachMainArea(string[] rows)
        {
            char[][] grid = ToGrid(rows);
            int count = FloodFillComponents(grid, out int[] sizes, out List<List<(int r, int c)>> cellsPerComp);
            if (count <= 1)
            {
                return true;
            }

            int main = 0;
            for (int i = 1; i < sizes.Length; i++)
            {
                if (sizes[i] > sizes[main])
                {
                    main = i;
                }
            }

            for (int i = 0; i < cellsPerComp.Count; i++)
            {
                if (i == main)
                {
                    continue;
                }

                bool hasSpawn = false;
                for (int j = 0; j < cellsPerComp[i].Count; j++)
                {
                    (int r, int c) = cellsPerComp[i][j];
                    if (IsSpawnMarker(grid[r][c]))
                    {
                        hasSpawn = true;
                        break;
                    }
                }

                if (hasSpawn)
                {
                    return false;
                }
            }

            return true;
        }

        private static void WidenOneTileCorridors(char[][] grid)
        {
            List<(int r, int c)> carve = ScanOneTileBottlenecks(grid);
            for (int i = 0; i < carve.Count; i++)
            {
                (int r, int c) = carve[i];
                if (IsInterior(grid, r, c) && grid[r][c] == '#')
                {
                    grid[r][c] = '.';
                }
            }
        }

        private static List<(int r, int c)> ScanOneTileBottlenecks(char[][] grid)
        {
            var carve = new List<(int, int)>();
            int h = grid.Length;
            int w = grid[0].Length;
            for (int r = 1; r < h - 1; r++)
            {
                for (int c = 1; c < w - 1; c++)
                {
                    if (!IsPathCell(grid[r][c]))
                    {
                        continue;
                    }

                    bool pathUp = IsPathCell(grid[r - 1][c]);
                    bool pathDown = IsPathCell(grid[r + 1][c]);
                    bool pathLeft = IsPathCell(grid[r][c - 1]);
                    bool pathRight = IsPathCell(grid[r][c + 1]);

                    if (!pathUp && !pathDown && (pathLeft || pathRight))
                    {
                        AddPreferredCarve(grid, r - 1, c, carve);
                        AddPreferredCarve(grid, r + 1, c, carve);
                    }

                    if (!pathLeft && !pathRight && (pathUp || pathDown))
                    {
                        AddPreferredCarve(grid, r, c - 1, carve);
                        AddPreferredCarve(grid, r, c + 1, carve);
                    }
                }
            }

            return carve;
        }

        private static void AddPreferredCarve(char[][] grid, int r, int c, List<(int, int)> carve)
        {
            if (!IsInterior(grid, r, c) || grid[r][c] != '#')
            {
                return;
            }

            int score = CountPathNeighbors(grid, r, c);
            if (score == 0)
            {
                carve.Add((r, c));
                return;
            }

            carve.Add((r, c));
        }

        private static int CountPathNeighbors(char[][] grid, int r, int c)
        {
            int n = 0;
            if (IsPathCell(grid[r - 1][c]))
            {
                n++;
            }

            if (IsPathCell(grid[r + 1][c]))
            {
                n++;
            }

            if (IsPathCell(grid[r][c - 1]))
            {
                n++;
            }

            if (IsPathCell(grid[r][c + 1]))
            {
                n++;
            }

            return n;
        }

        private static void ConnectIsolatedSpawnRegions(char[][] grid)
        {
            int compCount = FloodFillComponents(grid, out int[] sizes, out List<List<(int r, int c)>> perComp);
            if (compCount <= 1)
            {
                return;
            }

            int main = 0;
            for (int i = 1; i < compCount; i++)
            {
                if (sizes[i] > sizes[main])
                {
                    main = i;
                }
            }

            var mainSet = new HashSet<(int, int)>(perComp[main]);
            for (int i = 0; i < compCount; i++)
            {
                if (i == main)
                {
                    continue;
                }

                CarveDoorBetween(grid, perComp[i], mainSet);
            }
        }

        private static void CarveDoorBetween(char[][] grid, List<(int r, int c)> region, HashSet<(int, int)> mainSet)
        {
            int bestDist = int.MaxValue;
            int bestR = -1;
            int bestC = -1;
            int bestMainR = -1;
            int bestMainC = -1;

            for (int i = 0; i < region.Count; i++)
            {
                (int r, int c) = region[i];
                foreach ((int nr, int nc) in Neighbors4(r, c))
                {
                    if (!IsInterior(grid, nr, nc) || grid[nr][nc] != '#')
                    {
                        continue;
                    }

                    foreach ((int mr, int mc) in Neighbors4(nr, nc))
                    {
                        if (mainSet.Contains((mr, mc)))
                        {
                            int dist = Mathf.Abs(r - mr) + Mathf.Abs(c - mc);
                            if (dist < bestDist)
                            {
                                bestDist = dist;
                                bestR = nr;
                                bestC = nc;
                                bestMainR = mr;
                                bestMainC = mc;
                            }
                        }
                    }
                }
            }

            if (bestR < 0)
            {
                return;
            }

            grid[bestR][bestC] = '.';
            if (bestMainR != bestR)
            {
                grid[bestMainR][bestMainC] = '.';
            }

            int widenR = bestR + (bestMainR >= bestR ? 1 : -1);
            int widenC = bestC + (bestMainC >= bestC ? 1 : -1);
            if (IsInterior(grid, widenR, widenC) && grid[widenR][widenC] == '#')
            {
                grid[widenR][widenC] = '.';
            }
        }

        private static int FloodFillComponents(
            char[][] grid,
            out int[] sizes,
            out List<List<(int r, int c)>> perComp)
        {
            int h = grid.Length;
            int w = grid[0].Length;
            var visited = new bool[h, w];
            var compSizes = new List<int>();
            perComp = new List<List<(int r, int c)>>();

            for (int r = 1; r < h - 1; r++)
            {
                for (int c = 1; c < w - 1; c++)
                {
                    if (visited[r, c] || !IsPathCell(grid[r][c]))
                    {
                        continue;
                    }

                    var cells = new List<(int, int)>();
                    var queue = new Queue<(int, int)>();
                    queue.Enqueue((r, c));
                    visited[r, c] = true;
                    while (queue.Count > 0)
                    {
                        (int cr, int cc) = queue.Dequeue();
                        cells.Add((cr, cc));
                        foreach ((int nr, int nc) in Neighbors4(cr, cc))
                        {
                            if (visited[nr, nc] || !IsPathCell(grid[nr][nc]))
                            {
                                continue;
                            }

                            visited[nr, nc] = true;
                            queue.Enqueue((nr, nc));
                        }
                    }

                    compSizes.Add(cells.Count);
                    perComp.Add(cells);
                }
            }

            sizes = compSizes.ToArray();
            return compSizes.Count;
        }

        private static IEnumerable<(int r, int c)> Neighbors4(int r, int c)
        {
            yield return (r - 1, c);
            yield return (r + 1, c);
            yield return (r, c - 1);
            yield return (r, c + 1);
        }

        private static bool IsPathCell(char ch)
        {
            DungeonFloorLayoutCell cell = DungeonFloorAsciiLayoutRules.ParseCell(ch);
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

        private static bool IsSpawnMarker(char ch) =>
            DungeonFloorAsciiLayoutRules.ParseCell(ch) == DungeonFloorLayoutCell.SpawnZone;

        // What may be opened. The wall with the boss door stays as it is drawn: every hole in it would lead past the door.
        private static bool IsInterior(char[][] grid, int r, int c) =>
            r > 0 && r < grid.Length - 1 && c > 0 && c < grid[0].Length - 1 && System.Array.IndexOf(grid[r], 'B') < 0;

        private static char[][] ToGrid(string[] rows)
        {
            int h = rows.Length;
            int w = 0;
            for (int i = 0; i < rows.Length; i++)
            {
                if (rows[i] != null && rows[i].Length > w)
                {
                    w = rows[i].Length;
                }
            }

            var grid = new char[h][];
            for (int r = 0; r < h; r++)
            {
                grid[r] = new char[w];
                string line = rows[r] ?? string.Empty;
                for (int c = 0; c < w; c++)
                {
                    grid[r][c] = c < line.Length ? line[c] : '#';
                }
            }

            return grid;
        }

        private static string[] FromGrid(char[][] grid)
        {
            var rows = new string[grid.Length];
            for (int r = 0; r < grid.Length; r++)
            {
                var sb = new StringBuilder(grid[r].Length);
                for (int c = 0; c < grid[r].Length; c++)
                {
                    sb.Append(grid[r][c]);
                }

                rows[r] = sb.ToString();
            }

            return rows;
        }
    }
}
