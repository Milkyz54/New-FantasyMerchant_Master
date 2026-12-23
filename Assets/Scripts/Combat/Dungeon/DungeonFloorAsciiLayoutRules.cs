using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>ASCII layouts from DUNGEON_FloorLayouts.md — one distinct shape per floor.</summary>
    public static class DungeonFloorAsciiLayoutRules
    {
        public const float CellSize = 2.05f;
        public const string LayoutRootName = "DungeonFloorLayoutRuntime";

        private static IReadOnlyDictionary<int, string[]> gridsByFloor;
        private static readonly Dictionary<int, string[]> FixedGridsByFloor = new Dictionary<int, string[]>();

        public static bool TryGetGrid(int floor, out string[] rows)
        {
            int f = Mathf.Clamp(floor, DungeonFloorAscendRules.MinFloor, DungeonFloorAscendRules.MaxFloor);
            EnsureGridsBuilt();
            if (!gridsByFloor.TryGetValue(f, out string[] raw) || raw == null || raw.Length == 0)
            {
                rows = null;
                return false;
            }

            if (!FixedGridsByFloor.TryGetValue(f, out rows))
            {
                rows = DungeonFloorLayoutGridConnectivityFixRules.ApplyFixedLayout(raw);
                FixedGridsByFloor[f] = rows;
            }

            return true;
        }

        public static int GetColumnCount(string[] rows)
        {
            if (rows == null || rows.Length == 0)
            {
                return 0;
            }

            int max = 0;
            for (int i = 0; i < rows.Length; i++)
            {
                if (rows[i] != null && rows[i].Length > max)
                {
                    max = rows[i].Length;
                }
            }

            return max;
        }

        public static int GetRowCount(string[] rows) => rows?.Length ?? 0;

        public static DungeonFloorLayoutCell ParseCell(char c)
        {
            switch (c)
            {
                case '#':
                case '\u2588':
                    return DungeonFloorLayoutCell.Wall;
                case '.':
                case '\u2591':
                case ' ':
                    return DungeonFloorLayoutCell.Floor;
                case '~':
                    return DungeonFloorLayoutCell.Hazard;
                case 'S':
                    return DungeonFloorLayoutCell.SpawnZone;
                case 'P':
                    return DungeonFloorLayoutCell.PlayerStart;
                case 'T':
                    return DungeonFloorLayoutCell.TreasureChest;
                case 'B':
                    return DungeonFloorLayoutCell.BossDoor;
                case 'K':
                    return DungeonFloorLayoutCell.BossSpawn;
                case '^':
                    return DungeonFloorLayoutCell.EscapeExit;
                case 'v':
                case 'V':
                    return DungeonFloorLayoutCell.StairDown;
                case 'E':
                    return DungeonFloorLayoutCell.ExitPortal;
                case '!':
                    return DungeonFloorLayoutCell.Trap;
                case 'R':
                    return DungeonFloorLayoutCell.Tree;
                default:
                    return DungeonFloorLayoutCell.Empty;
            }
        }

        public static float ResolveCellSize(string[] rows)
        {
            int cols = Mathf.Max(1, GetColumnCount(rows));
            int rowCount = Mathf.Max(1, GetRowCount(rows));
            float halfW = (cols - 1) * 0.5f;
            float halfH = (rowCount - 1) * 0.5f;
            float limitX = DungeonArenaLayoutRules.ArenaHalfExtents.x - 1.25f;
            float limitY = DungeonArenaLayoutRules.ArenaHalfExtents.y - 1.25f;
            float scaleX = halfW > 0.01f ? limitX / halfW : CellSize;
            float scaleY = halfH > 0.01f ? limitY / halfH : CellSize;
            return Mathf.Min(CellSize, scaleX, scaleY);
        }

        public static Vector3 CellToWorld(string[] rows, int col, int row)
        {
            float cell = ResolveCellSize(rows);
            int cols = GetColumnCount(rows);
            int rowCount = GetRowCount(rows);
            float originX = -(cols - 1) * 0.5f * cell;
            float originY = -(rowCount - 1) * 0.5f * cell;
            return DungeonArenaLayoutRules.ArenaCenter + new Vector3(
                originX + col * cell,
                originY + row * cell,
                0f);
        }

        public static void CollectCells(
            int floor,
            DungeonFloorLayoutCell type,
            List<Vector3> output)
        {
            output.Clear();
            if (!TryGetGrid(floor, out string[] rows))
            {
                return;
            }

            for (int row = 0; row < rows.Length; row++)
            {
                string line = rows[row] ?? string.Empty;
                for (int col = 0; col < line.Length; col++)
                {
                    if (ParseCell(line[col]) == type)
                    {
                        output.Add(CellToWorld(rows, col, row));
                    }
                }
            }
        }

        public static Vector3 GetFirstCellWorld(int floor, DungeonFloorLayoutCell type, Vector3 fallback)
        {
            if (!TryGetGrid(floor, out string[] rows))
            {
                return fallback;
            }

            for (int row = 0; row < rows.Length; row++)
            {
                string line = rows[row] ?? string.Empty;
                for (int col = 0; col < line.Length; col++)
                {
                    if (ParseCell(line[col]) == type)
                    {
                        return CellToWorld(rows, col, row);
                    }
                }
            }

            return fallback;
        }

        public static int CountCells(int floor, DungeonFloorLayoutCell type)
        {
            int count = 0;
            if (!TryGetGrid(floor, out string[] rows))
            {
                return 0;
            }

            for (int row = 0; row < rows.Length; row++)
            {
                string line = rows[row] ?? string.Empty;
                for (int col = 0; col < line.Length; col++)
                {
                    if (ParseCell(line[col]) == type)
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        private static void EnsureGridsBuilt()
        {
            if (gridsByFloor != null)
            {
                return;
            }

            gridsByFloor = new Dictionary<int, string[]>
            {
                { 1, Floor01LinearCorridor },
                { 2, Floor02ForkPath },
                { 3, Floor03OpenArena },
                { 4, Floor04CrossMaze },
                { 5, Floor05MultiRoomHub },
                { 6, Floor06HazardRing },
                { 7, Floor07LoopHidden },
                { 8, Floor08OrganicForest },
                { 9, Floor09Gauntlet },
                { 10, Floor10RadialArena },
            };
        }

        // Floor 1 — Linear Corridor
        private static readonly string[] Floor01LinearCorridor =
        {
            "################################",
            "#^P............................#",
            "#..S........S..................#",
            "#..............................#",
            "#......S...T...S...............#",
            "#..............................#",
            "#.........S....................#",
            "#..............................#",
            "###########...B...##############",
            "#..............K...............#",
            "#..............v..E............#",
            "################################",
        };

        // Floor 2 — Fork Path
        private static readonly string[] Floor02ForkPath =
        {
            "##################################",
            "#^P..............................#",
            "#....#######.......#######.......#",
            "#...#S..!..S#.....#S..T..S#......#",
            "#...#.......#.....#.......#......#",
            "#....#######.......#######.......#",
            "#................................#",
            "#....#######.......#######.......#",
            "#...#S......#.....#S......#......#",
            "#...#.......#.....#.......#......#",
            "#....#######.......#######.......#",
            "#############..B..################",
            "#..............K.................#",
            "#..............v..E..............#",
            "##################################",
        };

        // Floor 3 — Open Arena
        private static readonly string[] Floor03OpenArena =
        {
            "####################################",
            "#^P..................................#",
            "#....................................#",
            "#..##....S......S....##..............#",
            "#..##................##..............#",
            "#......S............S................#",
            "#..##......T.........##..............#",
            "#..##................##..............#",
            "#....................................#",
            "#........S.....!.....S...............#",
            "################..B..#################",
            "#.................K..................#",
            "#.................v..E...............#",
            "####################################",
        };

        // Floor 4 — Cross Maze
        private static readonly string[] Floor04CrossMaze =
        {
            "######################################",
            "#^P........####..............#########",
            "#.........####..............#########",
            "#............................#########",
            "#......!!!!...................########",
            "#..............................#######",
            "#..S....##############....S....#######",
            "#.......####..T..####...........######",
            "#.......####.....####...........######",
            "#..S................S....!........#####",
            "#...............................######",
            "#################..B..#################",
            "#.................K..................#",
            "#.................v..E...............#",
            "######################################",
        };

        // Floor 5 — Multi-Room Hub
        private static readonly string[] Floor05MultiRoomHub =
        {
            "########################################",
            "#^P....................................#",
            "#.######...................######......#",
            "#.#S..!#...................#..T..#.....#",
            "#.#....#...................#.....#.....#",
            "#.######...................######......#",
            "#......................................#",
            "#..........##############..............#",
            "#..........#S..S..S.....#..............#",
            "#..........#............#..............#",
            "#..........##############..............#",
            "#......................................#",
            "###################..B..################",
            "#...................K....................#",
            "#...................v..E.................#",
            "########################################",
        };

        // Floor 6 — Hazard Ring
        private static readonly string[] Floor06HazardRing =
        {
            "########################################",
            "#^P....................................#",
            "#..S........................S..........#",
            "#......................................#",
            "#...!..~~~~~~~~~~~~~~~~~~~~~~~~..!.....#",
            "#......~####........####~..............#",
            "#..S...~####........####~.....S........#",
            "#......~####........####~..............#",
            "#...!..~~~~~~~~~~~~~~~~~~~~~~~~..!.....#",
            "#......................................#",
            "#......S......T......S.................#",
            "#####################..B..##############",
            "#.....................K................#",
            "#.....................v..E.............#",
            "########################################",
        };

        // Floor 7 — Loop + Hidden Room
        private static readonly string[] Floor07LoopHidden =
        {
            "########################################",
            "#^P........##############..............#",
            "#..........#............#..............#",
            "#..S.......#..S.........#......S.......#",
            "#..........#............#..............#",
            "#......................................#",
            "#..........##############..............#",
            "#..........#............#..............#",
            "#....!.....#S...T.......#.....!........#",
            "#..........##############..............#",
            "#......................................#",
            "###############..B..####################",
            "#.................K......................#",
            "#.................v..E...................#",
            "########################################",
        };

        // Floor 8 — Cursed Forest
        private static readonly string[] Floor08OrganicForest =
        {
            "##########################################",
            "#^P........................................#",
            "#.R..R..S..R.......R..S..R................#",
            "#...R......R..R.......R.....!.............#",
            "#.S..R....!.....R..S.......R..............#",
            "#....R..R....S.......R..R.................#",
            "#.R.......R....T..R.......R..S............#",
            "#....R..S.....R.......R..!....R...........#",
            "#.R....R..R....S..R.......R...............#",
            "#....R.......R.......R..S.....R...........#",
            "#.R..S..!....R..R.......R.......R..!......#",
            "#..........................................#",
            "####################..B..###################",
            "#......................K...................#",
            "#......................v..E................#",
            "##########################################",
        };

        // Floor 9 — Gauntlet: two narrow passages with no way round them, a burning altar between, then the boss door
        private static readonly string[] Floor09Gauntlet =
        {
            "############################################",
            "#^P........................................#",
            "#........S.......S...............S.........#",
            "#..........................................#",
            "####################....####################",
            "####################....####################",
            "#..........................................#",
            "#..........................................#",
            "#............~~~~~~~~~~~~~~~~~~............#",
            "#.!..S...S...~~~~~~~####~~~~~~~...S...S..!.#",
            "#............~~~~~~~~~~~~~~~~~~............#",
            "#..........................................#",
            "#..........................................#",
            "############################....############",
            "############################....############",
            "#..........................................#",
            "#.....S.........T..............S...........#",
            "#..........................................#",
            "##################..B..#####################",
            "##############......K......#################",
            "##############.............#################",
            "##############......v..E...#################",
            "############################################",
        };

        // Floor 10 — Radial Boss Arena: the boss room stands in the middle and opens to all four sides; the only way on is out
        private static readonly string[] Floor10RadialArena =
        {
            "############################################",
            "#^P........................................#",
            "#......S.....S.....S....S.....S.....S......#",
            "#..........................................#",
            "#.~~~..................................~~~.#",
            "#.~~~..S...######..........######...S..~~~.#",
            "#.~~~......#....................#......~~~.#",
            "#..........#....................#..........#",
            "#.!......................................!.#",
            "#..............S.....K......S..............#",
            "#.!......................................!.#",
            "#..........#....................#..........#",
            "#.~~~......#....................#......~~~.#",
            "#.~~~..S...######..........######...S..~~~.#",
            "#.~~~..................................~~~.#",
            "#..........................................#",
            "#....S........T..............T........S....#",
            "#..........................................#",
            "###################......###################",
            "#################..........#################",
            "#################.....E....#################",
            "############################################",
        };
    }
}
