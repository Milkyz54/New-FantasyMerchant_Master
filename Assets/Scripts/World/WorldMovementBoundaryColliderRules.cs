using FantasyMerchant.Combat.Dungeon;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>§NC-A — invisible perimeter walls matching play-area bounds.</summary>
    public static class WorldMovementBoundaryColliderRules
    {
        private const float WallThickness = 0.5f;

        public static void EnsurePerimeterWalls(Transform parent, Bounds playArea)
        {
            if (parent == null)
            {
                return;
            }

            float halfW = playArea.extents.x;
            float halfH = playArea.extents.y;
            float roomW = halfW * 2f;
            float roomH = halfH * 2f;
            Vector3 center = playArea.center;

            float spanW = roomW + WallThickness * 2f;
            CreateWall(parent, "Wall_North", center + new Vector3(0f, halfH + WallThickness * 0.5f, 0f),
                new Vector3(spanW, WallThickness, 1f));
            CreateWall(parent, "Wall_South", center + new Vector3(0f, -halfH - WallThickness * 0.5f, 0f),
                new Vector3(spanW, WallThickness, 1f));
            CreateWall(parent, "Wall_East", center + new Vector3(halfW + WallThickness * 0.5f, 0f, 0f),
                new Vector3(WallThickness, roomH, 1f));
            CreateWall(parent, "Wall_West", center + new Vector3(-halfW - WallThickness * 0.5f, 0f, 0f),
                new Vector3(WallThickness, roomH, 1f));
        }

        private static void CreateWall(Transform parent, string name, Vector3 worldPos, Vector3 scale)
        {
            GameObject wall = new GameObject(name);
            wall.transform.SetParent(parent, false);
            wall.transform.position = worldPos;
            wall.transform.localScale = scale;

            BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
            col.isTrigger = false;
            DungeonFloorLayoutPhysics.ApplyGroundLayer(wall);
            wall.AddComponent<WorldMovementBlockingColliderMarker>();
            WorldMovementTagApplyRules.TrySetTag(wall, WorldMovementTagDefinitions.Solid);
        }
    }
}
