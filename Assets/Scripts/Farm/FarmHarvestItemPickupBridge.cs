using FantasyMerchant.Inventory;
using FantasyMerchant.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>Shows §P1-A pickup UI after farm harvest to hero bag.</summary>
    public static class FarmHarvestItemPickupBridge
    {
        public static bool TryAddHarvestWithPickupFeedback(string itemId, int quantity)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0)
            {
                return false;
            }

            string heroId = FarmPlotHeroBagBridge.ResolveActiveHeroId();
            if (ItemPickupPopupUiRules.ShouldBlockHeroBagPickup(heroId, itemId, quantity))
            {
                ItemPickupNotifyBridge.NotifyHeroBagFull(itemId, quantity);
                return false;
            }

            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv == null || !heroInv.TryAddItem(heroId, itemId.Trim(), quantity))
            {
                ItemPickupNotifyBridge.NotifyHeroBagFull(itemId, quantity);
                return false;
            }

            ItemPickupNotifyBridge.NotifyHeroBagCollected(itemId, quantity);
            return true;
        }
    }
}
