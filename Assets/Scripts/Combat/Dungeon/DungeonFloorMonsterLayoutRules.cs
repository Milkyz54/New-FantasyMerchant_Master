using System.Collections.Generic;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>
    /// Plan B dungeon floor monster lines — mirrors SYSTEM_Dungeon.md §2.1 (prefab names match BasicEnemyPrefabFactory).
    /// Consumed by tests and kept in sync with <c>DungeonFloors.csv</c>; runtime spawn still reads CSV via DungeonSystem.
    /// </summary>
    public static class DungeonFloorMonsterLayoutRules
    {
        public const int MinFloor = 1;
        public const int MaxFloorPlanB = 8;
        public const int MaxFloorPlanA = 10;

        public const string PrefabSlime = "BasicEnemy_Floor1";
        public const string PrefabGoblin = "BasicEnemy_Goblin_MS002";
        public const string PrefabWolf = "BasicEnemy_Wolf_MS003";
        public const string PrefabSkeleton = "BasicEnemy_Floor2";
        public const string PrefabOrc = "BasicEnemy_Orc_MS005";
        public const string PrefabElemental = "BasicEnemy_Floor3";
        public const string PrefabPhantom = "BasicEnemy_Phantom_MS007";

        public const string IdSlime = "MS001";
        public const string IdGoblin = "MS002";
        public const string IdWolf = "MS003";
        public const string IdSkeleton = "MS004";
        public const string IdOrc = "MS005";
        public const string IdElemental = "MS006";
        public const string IdPhantom = "MS007";

        public readonly struct FloorMonsterLine
        {
            public readonly int Floor;
            public readonly string MonsterTypeId;
            public readonly string PrefabName;
            public readonly int Count;
            public readonly int ClearRewardGold;
            public readonly bool SkipFloorScaling;

            public FloorMonsterLine(
                int floor,
                string monsterTypeId,
                string prefabName,
                int count,
                int clearRewardGold,
                bool skipFloorScaling)
            {
                Floor = floor;
                MonsterTypeId = monsterTypeId;
                PrefabName = prefabName;
                Count = count;
                ClearRewardGold = clearRewardGold;
                SkipFloorScaling = skipFloorScaling;
            }
        }

        /// <summary>
        /// §P2 curve B, chosen by the owner on 2026-11-29: twelve monsters on floor 1, two more each
        /// floor, thirty at floor 10.
        ///
        /// This column did nothing until P2-A. The spawner took one monster per 'S' cell in the ASCII
        /// layout and clamped the rest away, so the level art set the count and monster_count was
        /// decoration. Now the layout says where and this says how many.
        /// </summary>
        public const int FloorOneMonsterCount = 12;

        public const int MonsterCountStepPerFloor = 2;

        public static int GetFloorMonsterCount(int floor)
        {
            int f = ClampFloor(floor);
            return FloorOneMonsterCount + (f - 1) * MonsterCountStepPerFloor;
        }

        /// <summary>
        /// A line's share of the floor, rounded half up without floats so the table and the CSV can
        /// never disagree by a rounding mode.
        /// </summary>
        private static int RoundedShare(int total, int numerator, int denominator)
        {
            return (total * numerator * 2 + denominator) / (denominator * 2);
        }

        /// <summary>
        /// Cut tenfold from 100 +50 a floor (ported from the core-loop rebalance): a floor clear used to
        /// pay far more than anything the player carried out, so the haul was decoration. The money is in
        /// what you drag home now, which is also what a failed run takes away.
        /// </summary>
        public static int GetClearRewardGold(int floor)
        {
            int f = ClampFloor(floor);
            return 10 + (f - 1) * 5;
        }

        public static IReadOnlyList<FloorMonsterLine> GetSpawnLines(int floor)
        {
            int f = ClampFloor(floor);
            int reward = GetClearRewardGold(f);
            const bool skipScaling = true;

            // The mix keeps its authored shape - the floor's lead type to its support type was 8:4 -
            // while the total follows the curve. The support line is rounded and the lead line takes
            // the remainder, so every floor totals exactly GetFloorMonsterCount.
            int total = GetFloorMonsterCount(f);
            int secondary = RoundedShare(total, 4, 12);
            int primary = total - secondary;

            switch (f)
            {
                case 1:
                    return new[]
                    {
                        Line(f, IdSlime, PrefabSlime, total, reward, skipScaling)
                    };
                case 2:
                    return new[]
                    {
                        Line(f, IdGoblin, PrefabGoblin, primary, reward, skipScaling),
                        Line(f, IdSlime, PrefabSlime, secondary, reward, skipScaling)
                    };
                case 3:
                    return new[]
                    {
                        Line(f, IdWolf, PrefabWolf, primary, reward, skipScaling),
                        Line(f, IdGoblin, PrefabGoblin, secondary, reward, skipScaling)
                    };
                case 4:
                    return new[]
                    {
                        Line(f, IdSkeleton, PrefabSkeleton, primary, reward, skipScaling),
                        Line(f, IdWolf, PrefabWolf, secondary, reward, skipScaling)
                    };
                case 5:
                    return new[]
                    {
                        Line(f, IdOrc, PrefabOrc, primary, reward, skipScaling),
                        Line(f, IdSkeleton, PrefabSkeleton, secondary, reward, skipScaling)
                    };
                case 6:
                    return new[]
                    {
                        Line(f, IdElemental, PrefabElemental, primary, reward, skipScaling),
                        Line(f, IdOrc, PrefabOrc, secondary, reward, skipScaling)
                    };
                case 7:
                    return new[]
                    {
                        Line(f, IdSkeleton, PrefabSkeleton, primary, reward, skipScaling),
                        Line(f, IdElemental, PrefabElemental, secondary, reward, skipScaling)
                    };
                case 8:
                    return new[]
                    {
                        Line(f, IdWolf, PrefabWolf, primary, reward, skipScaling),
                        Line(f, IdOrc, PrefabOrc, secondary, reward, skipScaling)
                    };
                case 9:
                    return new[]
                    {
                        Line(f, IdPhantom, PrefabPhantom, primary, reward, skipScaling),
                        Line(f, IdElemental, PrefabElemental, secondary, reward, skipScaling)
                    };
                default:
                    return GetFloor10Lines(total, reward, skipScaling);
            }
        }

        public static string GetPrimaryMonsterTypeId(int floor)
        {
            IReadOnlyList<FloorMonsterLine> lines = GetSpawnLines(floor);
            return lines.Count > 0 ? lines[0].MonsterTypeId : string.Empty;
        }

        private static IReadOnlyList<FloorMonsterLine> GetFloor10Lines(int total, int reward, bool skipScaling)
        {
            const int f = 10;

            // Floor 10 is the parade: one phantom line plus every earlier type. The six mini lines
            // stay equal to each other, authored 2 of 18, and the phantom line takes the remainder.
            int mini = RoundedShare(total, 2, 18);
            int phantom = total - (mini * 6);
            return new[]
            {
                Line(f, IdPhantom, PrefabPhantom, phantom, reward, skipScaling),
                Line(f, IdSlime, PrefabSlime, mini, reward, skipScaling),
                Line(f, IdGoblin, PrefabGoblin, mini, reward, skipScaling),
                Line(f, IdWolf, PrefabWolf, mini, reward, skipScaling),
                Line(f, IdSkeleton, PrefabSkeleton, mini, reward, skipScaling),
                Line(f, IdOrc, PrefabOrc, mini, reward, skipScaling),
                Line(f, IdElemental, PrefabElemental, mini, reward, skipScaling)
            };
        }

        private static FloorMonsterLine Line(
            int floor,
            string monsterTypeId,
            string prefabName,
            int count,
            int clearRewardGold,
            bool skipFloorScaling)
        {
            return new FloorMonsterLine(floor, monsterTypeId, prefabName, count, clearRewardGold, skipFloorScaling);
        }

        private static int ClampFloor(int floor)
        {
            if (floor < MinFloor)
            {
                return MinFloor;
            }

            if (floor > MaxFloorPlanA)
            {
                return MaxFloorPlanA;
            }

            return floor;
        }
    }
}
