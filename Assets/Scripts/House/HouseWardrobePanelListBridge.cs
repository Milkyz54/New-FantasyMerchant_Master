using System;
using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;

namespace FantasyMerchant.House
{
    public readonly struct HouseWardrobeHeroBagRow
    {
        public readonly string itemId;
        public readonly int quantity;
        public readonly int upgradeTier;
        public readonly bool canDeposit;

        public HouseWardrobeHeroBagRow(string itemId, int quantity, int upgradeTier, bool canDeposit)
        {
            this.itemId = itemId;
            this.quantity = quantity;
            this.upgradeTier = upgradeTier;
            this.canDeposit = canDeposit;
        }
    }

    public readonly struct HouseWardrobeStoredRow
    {
        public readonly string itemId;
        public readonly int quantity;
        public readonly int upgradeTier;

        public HouseWardrobeStoredRow(string itemId, int quantity, int upgradeTier)
        {
            this.itemId = itemId;
            this.quantity = quantity;
            this.upgradeTier = upgradeTier;
        }
    }

    /// <summary>Row data for <see cref="HouseWardrobePanel"/> lists.</summary>
    public static class HouseWardrobePanelListBridge
    {
        public static List<HouseWardrobeHeroBagRow> CollectHeroBagRows()
        {
            var rows = new List<HouseWardrobeHeroBagRow>();
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            if (hero == null)
            {
                return rows;
            }

            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            var bag = hero.GetBagReadOnly(heroId);
            for (int i = 0; i < bag.Count; i++)
            {
                if (bag[i].IsEmpty)
                {
                    continue;
                }

                string id = bag[i].itemId.Trim();
                int tier = HeroInventoryGearTierStackRules.GetSlotTier(bag[i]);
                rows.Add(new HouseWardrobeHeroBagRow(id, bag[i].quantity, tier, WardrobeRules.CanAccept(id)));
            }

            rows.Sort((a, b) =>
            {
                int cmp = string.Compare(a.itemId, b.itemId, StringComparison.OrdinalIgnoreCase);
                return cmp != 0 ? cmp : a.upgradeTier.CompareTo(b.upgradeTier);
            });
            return rows;
        }

        public static List<HouseWardrobeStoredRow> CollectWardrobeRows()
        {
            var rows = new List<HouseWardrobeStoredRow>();
            WardrobeSystem wardrobe = WardrobeSystem.Instance;
            if (wardrobe == null)
            {
                return rows;
            }

            var slots = wardrobe.GetSlotsReadOnly();
            for (int i = 0; i < slots.Count; i++)
            {
                if (slots[i].IsEmpty)
                {
                    continue;
                }

                string id = slots[i].itemId.Trim();
                int tier = HeroInventoryGearTierStackRules.GetSlotTier(slots[i]);
                rows.Add(new HouseWardrobeStoredRow(id, slots[i].quantity, tier));
            }

            rows.Sort((a, b) =>
            {
                int cmp = string.Compare(a.itemId, b.itemId, StringComparison.OrdinalIgnoreCase);
                return cmp != 0 ? cmp : a.upgradeTier.CompareTo(b.upgradeTier);
            });
            return rows;
        }

        public static string FormatHeroBagRowLabel(string itemId, int quantity, int upgradeTier, bool canDeposit)
        {
            string title = ResolveTitle(itemId, upgradeTier);
            string suffix = canDeposit ? "  (RMB deposit)" : "  (not storable)";
            return title + " x" + quantity + suffix;
        }

        public static string FormatStoredRowLabel(string itemId, int quantity, int upgradeTier)
        {
            return ResolveTitle(itemId, upgradeTier) + " x" + quantity + "  (RMB withdraw)";
        }

        private static string ResolveTitle(string itemId, int upgradeTier)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return string.Empty;
            }

            string title = EquipmentPanelUiRules.FormatItemWithTier(itemId, upgradeTier);
            if (!string.IsNullOrWhiteSpace(title))
            {
                return title;
            }

            ItemDatabase.EnsureLoaded();
            return ItemDatabase.TryGetItem(itemId, out ItemDbEntry entry) && entry != null
                ? entry.nameEn
                : itemId;
        }
    }
}
