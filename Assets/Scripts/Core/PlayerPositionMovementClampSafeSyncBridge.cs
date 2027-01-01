using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Core
{
    /// <summary>After intentional position restore, sync §NC clamp bridges so they do not snap the hero back to spawn.</summary>
    public static class PlayerPositionMovementClampSafeSyncBridge
    {
        public static void Sync(GameObject player, Vector3 worldPosition)
        {
            if (player == null)
            {
                return;
            }

            Vector2 safe = new Vector2(worldPosition.x, worldPosition.y);

            WorldMovementPlayerLateClampBridge late =
                player.GetComponent<WorldMovementPlayerLateClampBridge>();
            late?.SyncSafePosition(safe);

            WorldMovementPlayerFixedClampBridge fixedClamp =
                player.GetComponent<WorldMovementPlayerFixedClampBridge>();
            fixedClamp?.SyncSafePosition(safe);
        }

        /// <summary>
        /// For a hero who is set down somewhere, above all at a door. Somebody walking past that very spot would send them back to where the
        /// clamps saw them last, which in a scene just opened is the middle of the map. A spot inside a wall or off the map stays the clamps' to put right.
        /// </summary>
        public static void SyncUnlessWalled(GameObject player, Vector3 worldPosition)
        {
            if (player == null)
            {
                return;
            }

            float radius = WorldMovementBlockingRules.ResolveBodyRadius(
                player.GetComponent<Rigidbody2D>(), player.GetComponent<Collider2D>());
            if (WorldMovementPlayAreaBoundsRules.IsOutsidePlayArea(worldPosition, radius)
                || LakeBridgeWalkableRules.BlocksHeroMovement(worldPosition))
            {
                return;
            }

            foreach (Collider2D hit in Physics2D.OverlapCircleAll(worldPosition, radius))
            {
                if (!hit.isTrigger && WorldMovementTagBlockingRules.HasSolidTag(hit.transform)
                    && !WorldMovementActorRootRules.TryResolveActorRoot(hit, out _))
                {
                    return;
                }
            }

            Sync(player, worldPosition);
        }
    }
}
