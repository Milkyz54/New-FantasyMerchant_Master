using FantasyMerchant.Combat.Dungeon;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>§NC-A — fence colliders around placed AF001 livestock pens on Main.</summary>
    public static class WorldMovementLivestockPenBoundaryRules
    {
        private const string PenBoundaryRootName = "PenMovementBoundary";
        private const float WallThickness = 0.22f;

        public static void EnsurePenFence(Transform penRoot)
        {
            if (penRoot == null)
            {
                return;
            }

            Transform existing = penRoot.Find(PenBoundaryRootName);
            if (existing != null)
            {
                EnsureFenceWalkable(existing);
                return;
            }

            if (!TryGetPenHalfExtents(penRoot, out float halfW, out float halfH))
            {
                return;
            }

            GameObject boundaryRoot = new GameObject(PenBoundaryRootName);
            boundaryRoot.transform.SetParent(penRoot, false);
            boundaryRoot.transform.localPosition = Vector3.zero;

            float spanW = halfW * 2f + WallThickness * 2f;
            float roomH = halfH * 2f;
            CreateFenceWall(boundaryRoot.transform, "PenWall_N",
                new Vector3(0f, halfH + WallThickness * 0.5f, 0f),
                new Vector3(spanW, WallThickness, 1f));
            CreateFenceWall(boundaryRoot.transform, "PenWall_S",
                new Vector3(0f, -halfH - WallThickness * 0.5f, 0f),
                new Vector3(spanW, WallThickness, 1f));
            CreateFenceWall(boundaryRoot.transform, "PenWall_E",
                new Vector3(halfW + WallThickness * 0.5f, 0f, 0f),
                new Vector3(WallThickness, roomH, 1f));
            CreateFenceWall(boundaryRoot.transform, "PenWall_W",
                new Vector3(-halfW - WallThickness * 0.5f, 0f, 0f),
                new Vector3(WallThickness, roomH, 1f));
        }

        private static bool TryGetPenHalfExtents(Transform penRoot, out float halfW, out float halfH)
        {
            halfW = 0f;
            halfH = 0f;
            SpriteRenderer sr = penRoot.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
            {
                Bounds b = sr.bounds;
                float sx = Mathf.Max(Mathf.Abs(penRoot.lossyScale.x), 0.01f);
                float sy = Mathf.Max(Mathf.Abs(penRoot.lossyScale.y), 0.01f);
                halfW = b.extents.x / sx;
                halfH = b.extents.y / sy;
                return halfW > 0.15f && halfH > 0.15f;
            }

            halfW = Mathf.Clamp(Mathf.Abs(penRoot.localScale.x) * 0.42f, 0.35f, 2.8f);
            halfH = Mathf.Clamp(Mathf.Abs(penRoot.localScale.y) * 0.36f, 0.28f, 2.4f);
            return true;
        }

        private static void CreateFenceWall(Transform parent, string name, Vector3 localPos, Vector3 localScale)
        {
            GameObject wall = new GameObject(name);
            wall.transform.SetParent(parent, false);
            wall.transform.localPosition = localPos;
            wall.transform.localScale = localScale;

            BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            DungeonFloorLayoutPhysics.ApplyGroundLayer(wall);
        }

        private static void EnsureFenceWalkable(Transform boundaryRoot)
        {
            if (boundaryRoot == null)
            {
                return;
            }

            for (int i = 0; i < boundaryRoot.childCount; i++)
            {
                Transform wall = boundaryRoot.GetChild(i);
                if (wall == null || !wall.name.StartsWith("PenWall_", System.StringComparison.Ordinal))
                {
                    continue;
                }

                BoxCollider2D col = wall.GetComponent<BoxCollider2D>();
                if (col != null)
                {
                    col.isTrigger = true;
                }

                WorldMovementBlockingColliderMarker marker =
                    wall.GetComponent<WorldMovementBlockingColliderMarker>();
                if (marker != null)
                {
                    Object.Destroy(marker);
                }
            }
        }
    }
}
