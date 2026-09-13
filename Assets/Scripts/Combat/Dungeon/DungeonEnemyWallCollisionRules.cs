using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Shared overlap rules for dungeon walls, trees, and locked boss doors.</summary>
    public static class DungeonEnemyWallCollisionRules
    {
        public const float DefaultBodyRadius = 0.48f;

        public static int BlockingLayerMask =>
            1 << DungeonFloorLayoutPhysics.GroundLayer;

        public static bool OverlapsBlockingTerrain(Vector2 worldPosition, float radius)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(worldPosition, radius, BlockingLayerMask);
            if (hits == null || hits.Length == 0)
            {
                return false;
            }

            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D hit = hits[i];
                if (hit == null || hit.isTrigger)
                {
                    continue;
                }

                return true;
            }

            return false;
        }

        public static Vector2 ResolveSafePosition(Vector2 desired, Vector2 fallback, float radius, int maxIterations = 6)
        {
            Vector2 candidate = desired;
            if (!OverlapsBlockingTerrain(candidate, radius))
            {
                return candidate;
            }

            Vector2[] offsets =
            {
                Vector2.left * radius,
                Vector2.right * radius,
                Vector2.up * radius,
                Vector2.down * radius,
                Vector2.left * radius * 2f,
                Vector2.right * radius * 2f,
            };

            for (int i = 0; i < offsets.Length; i++)
            {
                candidate = desired + offsets[i];
                if (!OverlapsBlockingTerrain(candidate, radius))
                {
                    return candidate;
                }
            }

            return fallback;
        }
    }
}
