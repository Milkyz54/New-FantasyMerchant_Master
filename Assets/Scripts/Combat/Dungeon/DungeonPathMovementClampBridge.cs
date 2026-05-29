using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>§Dg2 — attaches path clamp to player in dungeon.</summary>
    public static class DungeonPathMovementClampBridge
    {
        public static void EnsureOnPlayer()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                return;
            }

            if (!player.TryGetComponent(out DungeonPathMovementClamp _))
            {
                player.AddComponent<DungeonPathMovementClamp>();
            }
        }

        public static void DisableOnPlayer()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                return;
            }

            if (!player.TryGetComponent(out DungeonPathMovementClamp clamp))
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
