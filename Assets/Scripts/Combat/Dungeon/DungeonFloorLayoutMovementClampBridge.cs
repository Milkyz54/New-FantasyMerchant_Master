using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    public static class DungeonFloorLayoutMovementClampBridge
    {
        public static void EnsureOnPlayer()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                return;
            }

            DungeonPathMovementClampBridge.DisableOnPlayer();

            if (!DungeonFloorLayoutMovementClampPolicyRules.EnableRuntimeGridSnap)
            {
                DisableOnPlayer();
                return;
            }

            if (!player.TryGetComponent(out DungeonFloorLayoutMovementClamp _))
            {
                player.AddComponent<DungeonFloorLayoutMovementClamp>();
            }
        }

        public static void DisableOnPlayer()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                return;
            }

            if (!player.TryGetComponent(out DungeonFloorLayoutMovementClamp clamp))
            {
                return;
            }

            if (Application.isPlaying)
            {
                Object.Destroy(clamp);
            }
            else
            {
                Object.DestroyImmediate(clamp);
            }
        }
    }
}
