using FantasyMerchant.Core;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>§L8 — ย้ายฮีโร่หน้า portal/gate หลังขยาย ForestTrail แล้ว.</summary>
    public static class ForestZoneLakeReturnSpawnFinalizeBridge
    {
        public static void ApplyAfterLayoutIfPending()
        {
            ZoneWarpSpawnKind kind = ZoneWarpSpawnKind.None;
            if (ZoneWarpSpawnLateApplyBridge.HasPending(ZoneWarpSpawnKind.ForestFromLake))
            {
                kind = ZoneWarpSpawnKind.ForestFromLake;
            }
            else if (ZoneWarpSpawnLateApplyBridge.HasPending(ZoneWarpSpawnKind.ForestFromMain))
            {
                kind = ZoneWarpSpawnKind.ForestFromMain;
            }

            if (kind == ZoneWarpSpawnKind.None)
            {
                return;
            }

            Vector3 target = ZoneWarpSpawnPositionResolver.Resolve(kind);
            target.z = 0f;

            PlayerStats stats = PlayerStats.Instance ??
                Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            if (stats == null)
            {
                return;
            }

            ZoneSceneTeleport.ApplyToPlayer(stats.gameObject, target);
        }
    }
}
