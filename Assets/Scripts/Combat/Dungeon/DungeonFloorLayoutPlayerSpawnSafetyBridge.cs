using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Depenetrates player from wall colliders after warp teleport.</summary>
    public static class DungeonFloorLayoutPlayerSpawnSafetyBridge
    {
        private static readonly Collider2D[] OverlapScratch = new Collider2D[8];

        public static Vector3 ResolveSafeStandPosition(int floor, Vector3 desired)
        {
            Vector3 snapped = DungeonFloorLayoutWalkableRules.ClampToNearestWalkable(floor, desired);
            return DepenetrateFromWalls(snapped, 0.42f);
        }

        public static void ApplySafeTeleport(GameObject player, int floor, Vector3 world)
        {
            if (player == null)
            {
                return;
            }

            Vector3 safe = ResolveSafeStandPosition(floor, world);
            safe.z = player.transform.position.z;
            player.transform.position = safe;
            if (player.TryGetComponent(out Rigidbody2D rb))
            {
                rb.position = safe;
                rb.linearVelocity = Vector2.zero;
            }
        }

        private static Vector3 DepenetrateFromWalls(Vector3 position, float radius)
        {
            int mask = DungeonEnemyWallCollisionRules.BlockingLayerMask;
            for (int attempt = 0; attempt < 12; attempt++)
            {
                int count = Physics2D.OverlapCircleNonAlloc(position, radius, OverlapScratch, mask);
                if (count == 0)
                {
                    return position;
                }

                Vector2 push = Vector2.zero;
                for (int i = 0; i < count; i++)
                {
                    Collider2D hit = OverlapScratch[i];
                    if (hit == null || hit.isTrigger)
                    {
                        continue;
                    }

                    Vector2 closest = hit.ClosestPoint(position);
                    Vector2 away = (Vector2)position - closest;
                    if (away.sqrMagnitude < 0.0001f)
                    {
                        away = Vector2.right;
                    }

                    push += away.normalized * 0.2f;
                }

                position += (Vector3)push;
            }

            return position;
        }
    }
}
