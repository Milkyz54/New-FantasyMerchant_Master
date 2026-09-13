using FantasyMerchant.City;
using FantasyMerchant.Inventory;

namespace FantasyMerchant.UI
{
    /// <summary>Right-click hero bag slot → ghost placement (§HS6c).</summary>
    public static class HeroBagRightClickPlacementBridge
    {
        public static void TryBeginFromHeroBag(string heroId, string itemId)
        {
            if (string.IsNullOrWhiteSpace(heroId) || string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            if (!HeroBagPlacementRules.IsPlaceEligible(itemId))
            {
                return;
            }

            if (BuildingPlacementHeroBagBridge.CountActiveHeroItem(itemId) < 1)
            {
                return;
            }

            HeroActiveInventoryPanel.Instance?.Close();
            ItemDetailPanelOpenBridge.Close();

            BuildingPlacementMode.EnsureReady();
            BuildingPlacementMode mode = BuildingPlacementMode.Instance;
            if (mode == null)
            {
                return;
            }

            mode.Begin(itemId.Trim(), reopenInventory =>
            {
                if (reopenInventory)
                {
                    HeroActiveInventoryPanel.Instance?.Open();
                }
            });
        }
    }
}
