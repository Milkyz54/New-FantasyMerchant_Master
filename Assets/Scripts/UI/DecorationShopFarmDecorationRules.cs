using System;
using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;

namespace FantasyMerchant.UI
{
    /// <summary>§D-4 — farm decoration catalog inside Robin <see cref="DecorationShopPanel"/>.</summary>
    public static class DecorationShopFarmDecorationRules
    {
        public static string CategoryKey => FarmDecorationItemDbRules.Category;

        public const string CategoryDisplayName = "Farm Decoration";

        public static bool IsFarmDecorationCategory(string categoryKey) =>
            !string.IsNullOrWhiteSpace(categoryKey)
            && string.Equals(categoryKey.Trim(), CategoryKey, StringComparison.OrdinalIgnoreCase);

        public static void CollectCatalog(List<ItemDbEntry> dst) =>
            FarmEquipmentRobinDecorationShopRules.CollectShopInventory(dst);

        public static int CountOwnedInTab(string itemId) =>
            FarmDecorationTabInventoryBridge.CountOwned(itemId);
    }
}
