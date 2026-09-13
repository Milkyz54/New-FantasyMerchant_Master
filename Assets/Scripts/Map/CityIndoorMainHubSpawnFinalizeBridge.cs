using FantasyMerchant.Core;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>ย้ายฮีโร่หน้า CityExitDoor หลัง CommercialZone พร้อมแล้ว (เข้าจาก Main).</summary>
    public static class CityIndoorMainHubSpawnFinalizeBridge
    {
        public static void ApplyAfterCommercialZoneIfPending()
        {
            if (!ZoneWarpSpawnLateApplyBridge.HasPending(ZoneWarpSpawnKind.CityFromMain))
            {
                return;
            }

            Vector3 target = ZoneWarpSpawnPositionResolver.Resolve(ZoneWarpSpawnKind.CityFromMain);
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
