using FantasyMerchant.Combat.Dungeon;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>§NC — sprite-only room bars / interior walls become solid colliders at runtime.</summary>
    public static class WorldMovementInteriorSolidWallBridge
    {
        public static void EnsureSolidInteriorWalls()
        {
            SpriteRenderer[] renderers = Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);
            for (int i = 0; i < renderers.Length; i++)
            {
                SpriteRenderer sr = renderers[i];
                if (sr == null
                    || WorldMovementWarpWalkableRules.IsWarpWalkableObject(sr.gameObject)
                    || !ShouldSolidify(sr.gameObject.name))
                {
                    continue;
                }

                EnsureSolidWall(sr.gameObject);
            }
        }

        private static bool ShouldSolidify(string objectName)
        {
            if (string.IsNullOrEmpty(objectName))
            {
                return false;
            }

            if (objectName.StartsWith("RoomBounds_", System.StringComparison.Ordinal)
                || objectName.StartsWith("Wall_", System.StringComparison.Ordinal))
            {
                return true;
            }

            return false;
        }

        private static void EnsureSolidWall(GameObject go)
        {
            if (go.GetComponent<WorldMovementBlockingColliderMarker>() != null)
            {
                return;
            }

            Collider2D existing = go.GetComponent<Collider2D>();
            if (existing != null && !existing.isTrigger)
            {
                DungeonFloorLayoutPhysics.ApplyGroundLayer(go);
                go.AddComponent<WorldMovementBlockingColliderMarker>();
                return;
            }

            BoxCollider2D col = go.GetComponent<BoxCollider2D>();
            if (col == null)
            {
                col = go.AddComponent<BoxCollider2D>();
            }

            col.isTrigger = false;
            Vector3 scale = go.transform.lossyScale;
            col.size = new Vector2(Mathf.Max(0.2f, Mathf.Abs(scale.x)), Mathf.Max(0.2f, Mathf.Abs(scale.y)));
            DungeonFloorLayoutPhysics.ApplyGroundLayer(go);
            go.AddComponent<WorldMovementBlockingColliderMarker>();
        }
    }
}
