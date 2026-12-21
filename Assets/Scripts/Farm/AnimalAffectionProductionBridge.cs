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

        /// <summary>
        /// FoodCraft_BuffSystem "เนื้อไก่ | Animal Farm (ไก่) | รอบเก็บ 1 วัน": the chicken's meat comes with its egg.
        /// Nothing gave chicken meat, so five dishes and the four made from grilled chicken could never be cooked.
        /// </summary>
        /// <returns>The collection line for the day's summary, or null when the animal gives nothing more.</returns>
        public static string GrantByproduct(InventorySystem inventory, AnimalFarmDefJson def)
        {
            if (inventory == null || def == null || string.IsNullOrWhiteSpace(def.byproductItemId))
            {
                return null;
            }

            inventory.AddItem(def.byproductItemId.Trim(), 1);
            return FormatCollectedSummaryLine(def.byproductItemId.Trim(), 1);
        }

        /// <summary>
        /// The collect path. Since the Mac's 2026-12-21 fix the product goes to the hero bag, so the byproduct follows
        /// it there; only a full bag sends it to the main store, which has no slot limit, so nothing is lost.
        /// </summary>
        public static string GrantByproductWithProduct(InventorySystem inventory, AnimalFarmDefJson def)
        {
            if (def == null || string.IsNullOrWhiteSpace(def.byproductItemId))
            {
                return null;
            }

            string id = def.byproductItemId.Trim();
            if (!FarmPlotHeroBagBridge.AddHarvest(id, 1))
            {
                if (inventory == null)
                {
                    return null;
                }

                inventory.AddItem(id, 1);
            }

            return FormatCollectedSummaryLine(id, 1);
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
