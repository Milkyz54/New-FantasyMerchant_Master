using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>§C-5 — grant livestock product quantity from bond rolls at collect time.</summary>
    public static class AnimalAffectionProductionBridge
    {
        public static int GrantCollectedProduct(InventorySystem inventory, string productItemId, int affection)
        {
            if (inventory == null || string.IsNullOrWhiteSpace(productItemId))
            {
                return 0;
            }

            int quantity = ResolveCollectQuantityWithRuntimeRolls(affection);
            if (quantity > 0)
            {
                inventory.AddItem(productItemId, quantity);
            }

            return quantity;
        }

        public static int ResolveCollectQuantityWithRuntimeRolls(int affection)
        {
            return AnimalAffectionProductionRules.ResolveCollectQuantity(
                affection,
                Random.Range(0, 100),
                Random.Range(0, 100));
        }

        public static string FormatCollectedSummaryLine(string productItemId, int quantity)
        {
            string name = ItemDatabase.GetItemDisplayName(productItemId);
            int qty = quantity < 1 ? 1 : quantity;
            return $"Collected {name} x{qty}";
        }
    }
}
