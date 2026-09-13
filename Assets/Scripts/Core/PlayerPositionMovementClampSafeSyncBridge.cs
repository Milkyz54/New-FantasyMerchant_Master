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
    }
}
