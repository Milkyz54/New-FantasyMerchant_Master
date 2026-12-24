using FantasyMerchant.Utilities;
using UnityEngine;

namespace FantasyMerchant.City
{
    public static class CommercialPadPlacedBuildingClickDispatchBridge
    {
        public static bool TryHandleLeftClick(Vector2 world)
        {
            if (!CommercialPadPlacedBuildingPickBridge.TryPick(world, out CommercialPadPlacedBuildingPick pick)
                || pick == null)
            {
                return false;
            }

            if (pick.IsUtility)
            {
                UtilityPlacedBuildingUpgradeBridge.TryOpenUpgradePanel(
                    pick.BuildingId,
                    pick.MarkerRoot);
                return true;
            }

            CommercialPadPlacedBuildingPanel.EnsureInstance().Open(pick);
            CommercialPadPlacedBuildingPanel.KeepNear(pick.MarkerRoot != null ? pick.MarkerRoot.transform : null);
            return true;
        }
    }
}
