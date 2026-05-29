using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Floor drops stay on the floor they spawned — clear when changing dungeon floor.</summary>
    public static class DungeonItemPickupFloorChangeCleanupBridge
    {
        public static void ClearPickupsOnFloorTransition()
        {
            DungeonItemPickup[] pickups = Object.FindObjectsByType<DungeonItemPickup>(FindObjectsSortMode.None);
            for (int i = 0; i < pickups.Length; i++)
            {
                DungeonItemPickup pickup = pickups[i];
                if (pickup == null)
                {
                    continue;
                }

                if (Application.isPlaying)
                {
                    Object.Destroy(pickup.gameObject);
                }
                else
                {
                    Object.DestroyImmediate(pickup.gameObject);
                }
            }
        }
    }
}
