using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.Utilities
{
    /// <summary>Grants blueprint tokens to <see cref="InventorySystem"/> after MikChang purchase (§U2 runtime).</summary>
    public static class MikChangShopInventoryBridge
    {
        public static void GrantBlueprintToken(string buildingCode)
        {
            if (string.IsNullOrWhiteSpace(buildingCode))
            {
                return;
            }

            InventorySystem inv = ResolveInventory();
            if (inv == null)
            {
                Debug.LogWarning("[MikChangShopInventoryBridge] GrantBlueprintToken: no InventorySystem.");
                return;
            }

            HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero(buildingCode.Trim(), 1);
        }

        public static bool TryConsumeBlueprintToken(string buildingCode)
        {
            if (string.IsNullOrWhiteSpace(buildingCode))
            {
                return false;
            }

            if (UtilityBlueprintHeroBagConsumeBridge.TryConsumeFromActiveHero(buildingCode))
            {
                return true;
            }

            InventorySystem inv = ResolveInventory();
            return inv != null && inv.RemoveItem(buildingCode.Trim(), 1);
        }

        public static InventorySystem ResolveInventory()
        {
            if (InventorySystem.Instance != null)
            {
                return InventorySystem.Instance;
            }

            return Object.FindFirstObjectByType<InventorySystem>(FindObjectsInactive.Include);
        }
    }
}
