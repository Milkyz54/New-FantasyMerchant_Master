using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>§NC — block movement when overlapping Tag "Solid" (non-trigger).</summary>
    public static class WorldMovementTagBlockingRules
    {
        public static bool OverlapsSolid(
            Vector2 worldPosition,
            float radius,
            Collider2D ignoreCollider)
        {
            WorldMovementPhysicsSyncRules.SyncBeforeBlockingQuery();
            Collider2D[] hits = Physics2D.OverlapCircleAll(worldPosition, radius);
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

                if (WorldMovementActorRootRules.SharesMovementBody(hit, ignoreCollider))
                {
                    continue;
                }

                if (HasSolidTag(hit.transform))
                {
                    return true;
                }
            }

            return false;
        }

        public static bool SegmentHitsSolid(
            Vector2 from,
            Vector2 to,
            float radius,
            Collider2D ignoreCollider)
        {
            Vector2 delta = to - from;
            float distance = delta.magnitude;
            if (distance <= 0.0001f)
            {
                return OverlapsSolid(to, radius, ignoreCollider);
            }

            RaycastHit2D[] hits = Physics2D.CircleCastAll(from, radius, delta / distance, distance);
            if (hits == null || hits.Length == 0)
            {
                return false;
            }

            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D col = hits[i].collider;
                if (col == null || col.isTrigger)
                {
                    continue;
                }

                if (WorldMovementActorRootRules.SharesMovementBody(col, ignoreCollider))
                {
                    continue;
                }

                if (HasSolidTag(col.transform))
                {
                    return true;
                }
            }

            return false;
        }

        public static bool HasSolidTag(Transform t)
        {
            return WorldMovementFarmTileSolidInheritanceRules.HasSolidTagOnCollider(t);
        }

        public static bool HasTriggerTag(Transform t)
        {
            while (t != null)
            {
                if (t.CompareTag(WorldMovementTagDefinitions.Trigger))
                {
                    return true;
                }

                t = t.parent;
            }

            return false;
        }
    }
}
