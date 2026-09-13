using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// Static state shared between <see cref="BedInteraction"/>, <see cref="HouseInteriorManager"/>,
    /// and <see cref="SleepPanel"/> for wake spawn at the bed (Phase 1B).
    /// </summary>
    public static class HouseInteriorRuntimeState
    {
        public static bool HasPendingWakeWorldPosition { get; private set; }

        public static Vector3 PendingWakeWorldPosition { get; private set; }

        public static void SetPendingWakeWorldPosition(Vector3 worldPosition)
        {
            PendingWakeWorldPosition = worldPosition;
            HasPendingWakeWorldPosition = true;
        }

        public static void ClearPendingWakeWorldPosition()
        {
            HasPendingWakeWorldPosition = false;
        }
    }
}
