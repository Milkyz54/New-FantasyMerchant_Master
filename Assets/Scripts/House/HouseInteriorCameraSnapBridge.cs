using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.House
{
    public static class HouseInteriorCameraSnapBridge
    {
        public static void SnapMainCameraToPlayer()
        {
            Camera main = Camera.main;
            if (main == null)
            {
                return;
            }

            CameraFollow2D follow = main.GetComponent<CameraFollow2D>();
            if (follow != null)
            {
                follow.ForceSnapToTarget();
                return;
            }

            PlayerStats player = PlayerStats.Instance ??
                Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            if (player == null)
            {
                return;
            }

            Vector3 p = player.transform.position;
            main.transform.position = new Vector3(p.x, p.y, main.transform.position.z);
        }
    }
}
