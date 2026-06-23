using System;
using System.Collections.Generic;

namespace FantasyMerchant.Economy
{
    /// <summary>[5a] §FE-9: Robin farm decoration shop inventory from ItemDB tags.</summary>
    public static class FarmEquipmentRobinDecorationShopRules
    {
        public static void CollectShopInventory(List<ItemDbEntry> dst)
        {
            dst?.Clear();
            if (dst == null)
            {
                return;
            }

            ItemDatabase.EnsureLoaded();
            List<ItemDbEntry> all = ItemDatabase.GetAllItemEntriesSnapshot();
            for (int i = 0; i < all.Count; i++)
            {
                ItemDbEntry entry = all[i];
                if (entry == null || !FarmDecorationItemDbRules.IsTierOneBuyable(entry))
                {
                    continue;
                }

                dst.Add(entry);
            }

            dst.Sort((a, b) =>
            {
                string an = ItemDatabase.GetItemDisplayName(a?.id);
                string bn = ItemDatabase.GetItemDisplayName(b?.id);
                return string.Compare(an, bn, StringComparison.OrdinalIgnoreCase);
            });
        }
    }
}
