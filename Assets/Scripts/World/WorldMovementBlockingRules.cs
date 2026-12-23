using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.NPC;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>§NC-A/B/C — overlap ก่อนเลื่อนตำแหน่ง (open world, ไม่รวม dungeon grid).</summary>
    public static class WorldMovementBlockingRules
    {
        public const float DefaultBodyRadius = 0.25f;

        public static int BlockingTerrainLayerMask =>
            (1 << DungeonFloorLayoutPhysics.GroundLayer) | (1 << 0);

        public static bool IsIgnoredCollider(Collider2D hit, Collider2D ignoreCollider)
        {
            if (hit == null)
            {
                return true;
            }

            if (WorldMovementActorRootRules.SharesMovementBody(hit, ignoreCollider))
            {
                return true;
            }

            return WorldMovementWarpWalkableRules.IsWarpWalkableObject(hit.gameObject)
                || IsWarpWalkableHierarchy(hit.transform);
        }

        public static bool OverlapsBlockingTerrain(Vector2 worldPosition, float radius, Collider2D ignoreCollider)
        {
            return WorldMovementTagBlockingRules.OverlapsSolid(worldPosition, radius, ignoreCollider);
        }

        private static bool IsWarpWalkableHierarchy(Transform t)
        {
            while (t != null)
            {
                if (WorldMovementWarpWalkableRules.IsWarpWalkableObject(t.gameObject))
                {
                    return true;
                }

                t = t.parent;
            }

            return false;
        }

        public static bool OverlapsBlockingActor(
            Vector2 worldPosition,
            float radius,
            int selfInstanceId,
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
                if (!IsActorBlockingCollider(hit, ignoreCollider, selfInstanceId))
                {
                    continue;
                }

                return true;
            }

            return false;
        }

        public static bool WouldBlockPosition(
            Vector2 worldPosition,
            float radius,
            int selfInstanceId,
            Collider2D ignoreCollider)
        {
            WorldMovementPhysicsSyncRules.SyncBeforeBlockingQuery();
            if (WorldMovementPlayAreaBoundsRules.IsOutsidePlayArea(worldPosition, radius))
            {
                return true;
            }

            if (LakeBridgeWalkableRules.BlocksHeroMovement(worldPosition))
            {
                return true;
            }

            return WorldMovementTagBlockingRules.OverlapsSolid(worldPosition, radius, ignoreCollider);
        }

        public static Vector2 ResolveMovement(
            Vector2 from,
            Vector2 to,
            float radius,
            int selfInstanceId,
            Collider2D ignoreCollider)
        {
            if (!WorldMovementBlockingScenePolicyRules.ShouldApplyOpenWorldBlocking())
            {
                return to;
            }

            // A legacy spawn inside new scenery can step out, but never leap over a second obstacle.
            bool guardTerrain = WorldMovementBlockingScenePolicyRules.IsForestScene()
                || WorldMovementBlockingScenePolicyRules.IsLakeBiomeScene()
                || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == FantasyMerchant.Map.CityNavContext.CityIndoorSceneName;
            if (guardTerrain && WorldMovementTagBlockingRules.OverlapsSolid(from, radius, ignoreCollider))
            {
                to = Vector2.MoveTowards(from, to, radius);
                // At an edge, only let a trapped body retreat. A centre already inside
                // a collider must still be able to reach its edge after loading an old save.
                foreach (Collider2D hit in Physics2D.OverlapCircleAll(to, radius))
                {
                    if (hit.isTrigger || WorldMovementActorRootRules.SharesMovementBody(hit, ignoreCollider)
                        || !WorldMovementTagBlockingRules.HasSolidTag(hit.transform)) continue;
                    float before = (hit.ClosestPoint(from) - from).sqrMagnitude;
                    if (before > .000001f && (hit.ClosestPoint(to) - to).sqrMagnitude <= before)
                        return from;
                }
                return WorldMovementPlayAreaBoundsRules.IsOutsidePlayArea(to, radius) ? from : to;
            }

            if (!WouldBlockPosition(to, radius, selfInstanceId, ignoreCollider)
                && !WorldMovementTagBlockingRules.SegmentHitsSolid(
                    from, to, radius, ignoreCollider))
            {
                return to;
            }

            // Sliding must not skip a narrow forest or shore obstacle when the endpoint is clear.
            Vector2 slideX = new Vector2(to.x, from.y);
            if (!WouldBlockPosition(slideX, radius, selfInstanceId, ignoreCollider)
                && (!guardTerrain || !WorldMovementTagBlockingRules.SegmentHitsSolid(from, slideX, radius, ignoreCollider)))
            {
                return slideX;
            }

            Vector2 slideY = new Vector2(from.x, to.y);
            if (!WouldBlockPosition(slideY, radius, selfInstanceId, ignoreCollider)
                && (!guardTerrain || !WorldMovementTagBlockingRules.SegmentHitsSolid(from, slideY, radius, ignoreCollider)))
            {
                return slideY;
            }

            if (WorldMovementStuckEscapeRules.AllowMoveWhileStuck(
                WouldBlockPosition(from, radius, selfInstanceId, ignoreCollider)))
            {
                return to;
            }

            return from;
        }

        public static float ResolveBodyRadius(Rigidbody2D body, Collider2D primaryCollider)
        {
            if (primaryCollider is CircleCollider2D circle && !circle.isTrigger)
            {
                float scale = body != null
                    ? Mathf.Max(body.transform.lossyScale.x, body.transform.lossyScale.y)
                    : Mathf.Max(circle.transform.lossyScale.x, circle.transform.lossyScale.y);
                return Mathf.Max(DefaultBodyRadius, circle.radius * scale);
            }

            if (primaryCollider is BoxCollider2D box && !box.isTrigger)
            {
                Vector2 size = Vector2.Scale(box.size, box.transform.lossyScale);
                return Mathf.Max(DefaultBodyRadius, Mathf.Min(size.x, size.y) * 0.5f);
            }

            return DefaultBodyRadius;
        }

        private static bool IsActorBlockingCollider(Collider2D hit, Collider2D ignoreCollider, int selfInstanceId)
        {
            if (hit == null || WorldMovementActorRootRules.SharesMovementBody(hit, ignoreCollider))
            {
                return false;
            }

            if (hit.isTrigger)
            {
                return WorldMovementActorTriggerBlockingRules.IsBlockingNpcTrigger(
                    hit,
                    ignoreCollider,
                    selfInstanceId);
            }

            if (!WorldMovementActorRootRules.TryResolveActorRoot(hit, out GameObject owner))
            {
                return false;
            }

            if (owner.GetInstanceID() == selfInstanceId)
            {
                return false;
            }

            return WorldMovementActorRootRules.IsActorRoot(owner);
        }
    }
}
