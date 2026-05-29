using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>§Dg2 — wide dungeon arena, clear bounds, center monster spawns, stairs at NE edge only.</summary>
    public static class DungeonArenaLayoutRules
    {
        public const string ArenaRootName = "DungeonArenaRuntime";
        public const string BoundsRootName = "DungeonArenaBounds";
        public const string SpawnGridRootName = "DungeonMonsterSpawnGrid";
        public const string GroundObjectName = "DungeonGround";

        public static readonly Vector3 ArenaCenter = Vector3.zero;
        public static readonly Vector3 GroundScale = new Vector3(36f, 26f, 1f);
        public static readonly Color GroundColor = new Color32(0x2A, 0x24, 0x1E, 0xFF);
        public static readonly Color BoundaryColor = new Color32(0x10, 0x10, 0x10, 0xFF);

        /// <summary>Half-size of playable floor (world units).</summary>
        public static readonly Vector2 ArenaHalfExtents = new Vector2(17f, 12f);

        /// <summary>Monsters spawn inside this inner rectangle (away from walls/stairs).</summary>
        public static readonly Vector2 SpawnInnerHalfExtents = new Vector2(11f, 7.5f);

        public static readonly float WallThickness = 0.65f;
        public static readonly float StairsEdgeInset = 2f;

        public static readonly int SpawnGridColumns = 5;
        public static readonly int SpawnGridRows = 4;

        public static Vector3 GetStairsWorldPosition()
        {
            return new Vector3(
                ArenaHalfExtents.x - StairsEdgeInset,
                ArenaHalfExtents.y - StairsEdgeInset,
                0f);
        }

        public static float GetMonsterFallbackSpawnRadius()
        {
            return Mathf.Max(SpawnInnerHalfExtents.x, SpawnInnerHalfExtents.y) * 0.92f;
        }

        public static bool IsInsideSpawnZone(Vector3 worldPosition)
        {
            Vector3 local = worldPosition - ArenaCenter;
            return Mathf.Abs(local.x) <= SpawnInnerHalfExtents.x &&
                   Mathf.Abs(local.y) <= SpawnInnerHalfExtents.y;
        }

        public static bool IsInsideArena(Vector3 worldPosition)
        {
            Vector3 local = worldPosition - ArenaCenter;
            return Mathf.Abs(local.x) <= ArenaHalfExtents.x &&
                   Mathf.Abs(local.y) <= ArenaHalfExtents.y;
        }

        public static IReadOnlyList<Vector3> BuildSpawnGridPositions()
        {
            var positions = new List<Vector3>(SpawnGridColumns * SpawnGridRows);
            for (int row = 0; row < SpawnGridRows; row++)
            {
                float v = SpawnGridRows <= 1 ? 0.5f : row / (float)(SpawnGridRows - 1);
                float y = Mathf.Lerp(-SpawnInnerHalfExtents.y, SpawnInnerHalfExtents.y, v);
                for (int col = 0; col < SpawnGridColumns; col++)
                {
                    float u = SpawnGridColumns <= 1 ? 0.5f : col / (float)(SpawnGridColumns - 1);
                    float x = Mathf.Lerp(-SpawnInnerHalfExtents.x, SpawnInnerHalfExtents.x, u);
                    positions.Add(ArenaCenter + new Vector3(x, y, 0f));
                }
            }

            return positions;
        }

        public static IReadOnlyList<(Vector3 center, Vector2 size)> GetBoundaryWallSegments()
        {
            float w = ArenaHalfExtents.x * 2f + WallThickness;
            float h = ArenaHalfExtents.y * 2f + WallThickness;
            float yWall = ArenaHalfExtents.y + WallThickness * 0.5f;
            float xWall = ArenaHalfExtents.x + WallThickness * 0.5f;
            return new[]
            {
                (new Vector3(0f, yWall, 0f), new Vector2(w, WallThickness)),
                (new Vector3(0f, -yWall, 0f), new Vector2(w, WallThickness)),
                (new Vector3(xWall, 0f, 0f), new Vector2(WallThickness, h)),
                (new Vector3(-xWall, 0f, 0f), new Vector2(WallThickness, h))
            };
        }
    }
}
