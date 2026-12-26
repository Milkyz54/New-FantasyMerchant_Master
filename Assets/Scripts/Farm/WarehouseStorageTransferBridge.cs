using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>Withdraw merchant warehouse storage stacks into the active hero bag (I).</summary>
    public static class WarehouseStorageTransferBridge
    {
        public static bool TryWithdrawOneToHeroBag(string itemId, out string message)
        {
            return TryWithdrawToHeroBag(itemId, 1, out message);
        }

        public static bool TryWithdrawToHeroBag(string itemId, int quantity, out string message)
        {
            message = string.Empty;
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0)
            {
                message = "Invalid item.";
                return false;
            }

            InventorySystem merchant = InventorySystem.Instance;
            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (merchant == null || heroInv == null)
            {
                message = "Storage or hero bag unavailable.";
                return false;
            }

            string id = itemId.Trim();
            int have = merchant.GetCount(id);
            if (have < quantity)
            {
                message = "Not enough in storage.";
                return false;
            }

            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            if (!heroInv.TryAddItem(heroId, id, quantity))
            {
                message = "Hero bag full (I).";
                return false;
            }

            if (!merchant.RemoveItem(id, quantity))
            {
                heroInv.TryRemoveItem(heroId, id, quantity);
                message = "Could not remove from storage.";
                return false;
            }

            ItemDatabase.EnsureLoaded();
            message = $"Moved {ItemDetailPanelDisplayResolver.ResolveTitle(id)} x{quantity} to hero bag (I).";
            HeroActiveInventoryPanel.Instance?.RefreshIfOpen();
            return true;
        }
    }
}
