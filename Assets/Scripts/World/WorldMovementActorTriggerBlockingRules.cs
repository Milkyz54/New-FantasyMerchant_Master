using FantasyMerchant.NPC;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>§NC — block movement into NPC interact triggers (not warp triggers).</summary>
    public static class WorldMovementActorTriggerBlockingRules
    {
        public static bool IsBlockingNpcTrigger(Collider2D hit, Collider2D ignoreCollider, int selfInstanceId)
        {
            if (hit == null || !hit.isTrigger)
            {
                return false;
            }

            if (WorldMovementBlockingRules.IsIgnoredCollider(hit, ignoreCollider))
            {
                return false;
            }

            if (!WorldMovementActorRootRules.TryResolveActorRoot(hit, out GameObject owner))
            {
                return false;
            }

            if (owner.GetInstanceID() == selfInstanceId)
            {
                return false;
            }

            if (WorldMovementWarpWalkableRules.IsWarpWalkableObject(owner))
            {
                return false;
            }

            return WorldMovementActorRootRules.IsActorRoot(owner);
        }
    }
}
