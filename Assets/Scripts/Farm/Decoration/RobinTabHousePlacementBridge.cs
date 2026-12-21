using FantasyMerchant.House;
using FantasyMerchant.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>House furniture placement from Tab panel (replaces Y inventory panel).</summary>
    public static class RobinTabHousePlacementBridge
    {
        public static bool TryBeginPlacementFromTab(string furnitureId)
        {
            if (string.IsNullOrWhiteSpace(furnitureId))
            {
                return false;
            }

            if (!RobinTabPanelCategoryRules.CanPlaceCategoryNow(RobinTabPanelCategoryRules.Category.HouseInterior))
            {
                ErrorToastBridge.Show("Enter your house, press Tab, choose House, then select furniture to place.");
                return false;
            }

            HouseDecorationSystem sys = HouseDecorationSystem.Instance;
            if (sys == null)
            {
                ErrorToastBridge.Show("Decoration systems unavailable.");
                return false;
            }

            sys.EnterDecorationMode();
            sys.CancelPlacement();
            sys.PickUpFromInventory(furnitureId.Trim());
            if (!sys.HasPendingPlacement)
            {
                ErrorToastBridge.Show("You don't own that furniture item.");
                return false;
            }

            ErrorToastBridge.Show("Q/R rotate · LMB move/place · RMB cancel/store");
            RobinTabPanelRefreshBridge.RefreshIfOpen();
            return true;
        }
    }
}
