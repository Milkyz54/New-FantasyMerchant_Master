using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>Physics2D queries need manual sync when Auto Sync Transforms is off.</summary>
    public static class WorldMovementPhysicsSyncRules
    {
        public static void SyncBeforeBlockingQuery()
        {
            Physics2D.SyncTransforms();
        }
    }
}
