using FantasyMerchant.Core;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// House enter/exit must move <see cref="Rigidbody2D.position"/> — <see cref="CameraFollow2D"/> tracks RB, not transform alone.
    /// </summary>
    public static class HouseInteriorPlayerPositionBridge
    {
        public static void SnapPlayerToWorld(Vector3 worldPosition)
        {
            PlayerPositionMainLateApplyBridge.CancelPendingApply();
            HouseInteriorMainLateApplyGuardBridge.ArmReSnapFrames();

            PlayerStats player = HouseInteriorActivePlayerResolver.Resolve();
            if (player == null)
            {
                return;
            }

            GameObject go = player.gameObject;
            worldPosition.z = 0f;
            Rigidbody2D rb = go.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.position = worldPosition;
            }

            go.transform.position = worldPosition;
            Physics2D.SyncTransforms();
            HouseInteriorCameraSnapBridge.SnapMainCameraToPlayer();
        }
    }
}
