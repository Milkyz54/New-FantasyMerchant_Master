using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>§Dg2 — open arena: corner warps, spread monster spawns (no zigzag path).</summary>
    public static class DungeonArenaOpenLayoutRules
    {
        public static readonly float WarpCornerInset = 2.5f;
        public static readonly float SpawnAreaMarginX = 5f;
        public static readonly float SpawnAreaMarginY = 3.5f;
        public static readonly int SpreadSpawnColumns = 5;
        public static readonly int SpreadSpawnRows = 4;

        public static Vector3 GetPlayerSpawnWorld(int floor)
        {
            return DungeonFloorWarpPlacementRules.GetEntryPlayerSpawnWorld(floor);
        }

        public static IReadOnlyList<Vector3> BuildSpreadMonsterSpawnPositions(int floor, int maxCount)
        {
            var positions = new List<Vector3>();
            float minX = -DungeonArenaLayoutRules.ArenaHalfExtents.x + SpawnAreaMarginX;
            float maxX = DungeonArenaLayoutRules.ArenaHalfExtents.x - SpawnAreaMarginX;
            float minY = -DungeonArenaLayoutRules.ArenaHalfExtents.y + SpawnAreaMarginY;
            float maxY = DungeonArenaLayoutRules.ArenaHalfExtents.y - SpawnAreaMarginY;
            float stepX = SpreadSpawnColumns > 1 ? (maxX - minX) / (SpreadSpawnColumns - 1) : 0f;
            float stepY = SpreadSpawnRows > 1 ? (maxY - minY) / (SpreadSpawnRows - 1) : 0f;
            float phase = Mathf.Clamp(floor, 1, 10) * 0.35f;

            for (int row = 0; row < SpreadSpawnRows; row++)
            {
                for (int col = 0; col < SpreadSpawnColumns; col++)
                {
                    float x = minX + col * stepX + Mathf.Sin(phase + row) * 0.6f;
                    float y = minY + row * stepY + Mathf.Cos(phase + col) * 0.6f;
                    Vector3 world = DungeonArenaLayoutRules.ArenaCenter + new Vector3(x, y, 0f);
                    if (!DungeonArenaLayoutRules.IsInsideArena(world))
                    {
                        continue;
                    }

                    positions.Add(world);
                    if (positions.Count >= maxCount)
                    {
                        return positions;
                    }
                }
            }

            return positions;
        }

        public static bool IsInsidePlayableArena(Vector3 world)
        {
            return DungeonArenaLayoutRules.IsInsideArena(world);
        }
    }
}
