using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Resolves merchant inventory for unified craft panel (§HS9).</summary>
    public static class NpcCraftUnifiedPanelInventoryBridge
    {
        public static InventorySystem ResolveMerchantInventory()
        {
            if (InventorySystem.Instance != null)
            {
                return InventorySystem.Instance;
            }

            return Object.FindFirstObjectByType<InventorySystem>(FindObjectsInactive.Include);
        }
    }
}
