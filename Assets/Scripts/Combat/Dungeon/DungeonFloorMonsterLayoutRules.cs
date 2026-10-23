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

        public static int GetClearRewardGold(int floor)
        {
            int f = ClampFloor(floor);
            // Cut tenfold so a floor clear is pocket change next to what the player carries home.
            // Income is meant to come from selling drops, which is what makes dying on the way out cost
            // something; a floor that paid 100-1050 gold by itself made the loot irrelevant.
            return 10 + (f - 1) * 5;
        }

        public static IReadOnlyList<FloorMonsterLine> GetSpawnLines(int floor)
        {
            int f = ClampFloor(floor);
            int reward = GetClearRewardGold(f);
            const bool skipScaling = true;
            const int primary = 20;
            const int secondary = 10;

            switch (f)
            {
                case 1:
                    return new[]
                    {
                        Line(f, IdSlime, PrefabSlime, 30, reward, skipScaling)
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
                    return GetFloor10Lines(reward, skipScaling);
            }
        }

        public static string GetPrimaryMonsterTypeId(int floor)
        {
            IReadOnlyList<FloorMonsterLine> lines = GetSpawnLines(floor);
            return lines.Count > 0 ? lines[0].MonsterTypeId : string.Empty;
        }

        private static IReadOnlyList<FloorMonsterLine> GetFloor10Lines(int reward, bool skipScaling)
        {
            const int f = 10;
            const int mini = 3;
            return new[]
            {
                Line(f, IdPhantom, PrefabPhantom, 12, reward, skipScaling),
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
