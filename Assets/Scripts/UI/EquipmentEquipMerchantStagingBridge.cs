using FantasyMerchant.Economy;

namespace FantasyMerchant.UI
{
    /// <summary>Stages one item on <see cref="InventorySystem.Instance"/> for <see cref="EquipmentSystem.Equip"/>.</summary>
    public static class EquipmentEquipMerchantStagingBridge
    {
        public static bool TryStageOne(string itemId, out string message)
        {
            message = string.Empty;
            InventorySystem merchant = InventorySystem.Instance;
            if (merchant == null)
            {
                message = "Merchant inventory unavailable.";
                return false;
            }

            if (merchant.GetCount(itemId) < 1)
            {
                merchant.AddItem(itemId, 1);
            }

            if (merchant.GetCount(itemId) < 1)
            {
                message = "Could not stage item on merchant inventory.";
                return false;
            }

            return true;
        }

        public static void ClearStagedOne(string itemId)
        {
            InventorySystem merchant = InventorySystem.Instance;
            if (merchant == null)
            {
                return;
            }

            if (merchant.GetCount(itemId) > 0)
            {
                merchant.RemoveItem(itemId, 1);
            }
        }
    }
}
