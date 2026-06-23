using FantasyMerchant.House;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>§D-4 — player proximity to Robin (ConstructionShopNpc) for farm decoration shop.</summary>
    public static class FarmRobinDecorationShopProximityRules
    {
        public const float RobinInteractionRange = 2.6f;

        public static bool IsPlayerNearRobin(Vector3 playerWorldPos, Vector3 robinWorldPos) =>
            Vector3.Distance(playerWorldPos, robinWorldPos) <= RobinInteractionRange;

        public static bool TryGetRobinWorldPosition(out Vector3 robinWorldPos)
        {
            ConstructionShopNpc robin =
                Object.FindFirstObjectByType<ConstructionShopNpc>(FindObjectsInactive.Include);
            if (robin == null)
            {
                robinWorldPos = default;
                return false;
            }

            robinWorldPos = robin.transform.position;
            return true;
        }

        public static bool IsRobinHouseShopOpen()
        {
            ConstructionShopNpc robin =
                Object.FindFirstObjectByType<ConstructionShopNpc>(FindObjectsInactive.Include);
            return robin != null && robin.IsShopOpen;
        }
    }
}
