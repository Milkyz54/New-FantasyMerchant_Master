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

        /// <summary>How far this spot is from the nearest wall, up to the radius, and where that wall begins; 0 inside one.</summary>
        public static float Clearance(Vector2 worldPosition, float radius, out Vector2 nearest)
        {
            float clear = radius;
            nearest = worldPosition;
            foreach (Collider2D wall in Physics2D.OverlapCircleAll(worldPosition, radius, BlockingLayerMask))
            {
                if (wall.isTrigger) continue;
                Vector2 edge = wall.ClosestPoint(worldPosition);
                float far = Vector2.Distance(worldPosition, edge);
                if (far < clear) (clear, nearest) = (far, edge);
            }
            return clear;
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

            // From a good place nobody is put back on the far side of a wall: two radii are more than most walls are thick.
            bool safe = !OverlapsBlockingTerrain(fallback, radius);
            for (int i = 0; i < offsets.Length; i++)
            {
                candidate = desired + offsets[i];
                if (!OverlapsBlockingTerrain(candidate, radius) && !(safe && DungeonWallBetweenRules.Between(fallback, candidate)))
                {
                    return candidate;
                }
            }

            return fallback;
        }
    }
}
