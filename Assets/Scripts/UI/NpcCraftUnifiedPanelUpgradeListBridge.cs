using System;
using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;

namespace FantasyMerchant.UI
{
    /// <summary>Upgrade tab rows from hero bag + home wardrobe (§HS9).</summary>
    public static class NpcCraftUnifiedPanelUpgradeListBridge
    {
        public static List<(string itemId, int qty)> CollectUpgradeRows()
        {
            var rows = new List<(string itemId, int qty)>();
            MergeHeroBag(rows);
            MergeWardrobe(rows);
            rows.Sort((a, b) => string.Compare(a.itemId, b.itemId, StringComparison.OrdinalIgnoreCase));
            return rows;
        }

        private static void MergeHeroBag(List<(string itemId, int qty)> rows)
        {
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            if (hero == null)
            {
                return;
            }

            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            var bag = hero.GetBagReadOnly(heroId);
            for (int i = 0; i < bag.Count; i++)
            {
                if (bag[i].IsEmpty || !WardrobeRules.CanAccept(bag[i].itemId))
                {
                    continue;
                }

                AddOrMerge(rows, bag[i].itemId, bag[i].quantity);
            }
        }

        private static void MergeWardrobe(List<(string itemId, int qty)> rows)
        {
            WardrobeSystem wardrobe = WardrobeSystem.Instance;
            if (wardrobe == null)
            {
                return;
            }

            var slots = wardrobe.GetSlotsReadOnly();
            for (int i = 0; i < slots.Count; i++)
            {
                if (slots[i].IsEmpty || !WardrobeRules.CanAccept(slots[i].itemId))
                {
                    continue;
                }

                AddOrMerge(rows, slots[i].itemId, slots[i].quantity);
            }
        }

        private static void AddOrMerge(List<(string itemId, int qty)> rows, string itemId, int qty)
        {
            string id = itemId.Trim();
            for (int r = 0; r < rows.Count; r++)
            {
                if (string.Equals(rows[r].itemId, id, StringComparison.OrdinalIgnoreCase))
                {
                    rows[r] = (id, rows[r].qty + qty);
                    return;
                }
            }

            rows.Add((id, qty));
        }
    }
}
