using System;
using System.Collections.Generic;
using FantasyMerchant.Equipment;
using FantasyMerchant.Inventory;

namespace FantasyMerchant.UI
{
    /// <summary>Refine tab rows: one row per (itemId, tier) stack that can still upgrade (§HS9b).</summary>
    public static class NpcCraftWorkstationRefineListBridge
    {
        public static List<(string itemId, int tier, int qty)> CollectRefinableRows()
        {
            return CollectGearStacks(refinableOnly: true);
        }

        /// <summary>Repair tab: everything worn, and the farm tools in the hero bag.</summary>
        public static List<(string itemId, int tier, int qty)> CollectAllGearStacks()
        {
            return CollectGearStacks(refinableOnly: false);
        }

        private static List<(string itemId, int tier, int qty)> CollectGearStacks(bool refinableOnly)
        {
            var rows = new List<(string itemId, int tier, int qty)>();
            MergeHeroBag(rows, withFarmTools: !refinableOnly);
            MergeWardrobe(rows);
            if (refinableOnly)
            {
                rows.RemoveAll(r => !EquipmentUpgradeRules.CanUpgrade(r.tier));
            }
            rows.Sort((a, b) =>
            {
                int cmp = string.Compare(a.itemId, b.itemId, StringComparison.OrdinalIgnoreCase);
                return cmp != 0 ? cmp : a.tier.CompareTo(b.tier);
            });
            return rows;
        }

        private static void MergeHeroBag(List<(string itemId, int tier, int qty)> rows, bool withFarmTools)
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
                if (bag[i].IsEmpty
                    || (!WardrobeRules.CanAccept(bag[i].itemId)
                        && !(withFarmTools && EquipmentDurabilityRules.TryGetFarmTool(bag[i].itemId, out _))))
                {
                    continue;
                }

                int tier = HeroInventoryGearTierStackRules.GetSlotTier(bag[i]);
                AddOrMerge(rows, bag[i].itemId, tier, bag[i].quantity);
            }
        }

        private static void MergeWardrobe(List<(string itemId, int tier, int qty)> rows)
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

                int tier = HeroInventoryGearTierStackRules.GetSlotTier(slots[i]);
                AddOrMerge(rows, slots[i].itemId, tier, slots[i].quantity);
            }
        }

        private static void AddOrMerge(List<(string itemId, int tier, int qty)> rows, string itemId, int tier, int qty)
        {
            string id = itemId.Trim();
            for (int r = 0; r < rows.Count; r++)
            {
                if (string.Equals(rows[r].itemId, id, StringComparison.OrdinalIgnoreCase) && rows[r].tier == tier)
                {
                    rows[r] = (id, tier, rows[r].qty + qty);
                    return;
                }
            }

            rows.Add((id, tier, qty));
        }
    }
}
