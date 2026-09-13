using System;
using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Inventory;

namespace FantasyMerchant.UI
{
    public readonly struct EquipmentPanelHeroBagRow
    {
        public readonly string itemId;
        public readonly int quantity;
        public readonly int upgradeTier;

        public EquipmentPanelHeroBagRow(string itemId, int quantity, int upgradeTier = 0)
        {
            this.itemId = itemId;
            this.quantity = quantity;
            this.upgradeTier = upgradeTier;
        }
    }

    /// <summary>Lists equippable rows from active hero bag for <see cref="EquipmentPanel"/>.</summary>
    public static class EquipmentPanelHeroBagListBridge
    {
        public static List<EquipmentPanelHeroBagRow> CollectEquippableRows()
        {
            var rows = new List<EquipmentPanelHeroBagRow>();
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            EquipmentSystem eq = EquipmentSystem.Instance;
            if (hero == null)
            {
                return rows;
            }

            EquipmentSystemRuntimeEnsureBridge.EnsureEquipDataLoaded();
            eq = EquipmentSystem.Instance;
            if (eq == null)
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

                string rowId = bag[i].itemId.Trim();
                if (!eq.IsEquippable(rowId)
                    && !WeaponCraftByHeroRules.TryResolveFiveSlotKind(rowId, out _))
                {
                    continue;
                }

                if (!WeaponCraftByHeroRules.CanHeroEquip(rowId, heroId))
                {
                    continue;
                }

                string id = bag[i].itemId.Trim();
                int tier = HeroInventoryGearTierStackRules.GetSlotTier(bag[i]);
                rows.Add(new EquipmentPanelHeroBagRow(id, bag[i].quantity, tier));
            }

            rows.Sort((a, b) =>
            {
                int cmp = string.Compare(a.itemId, b.itemId, StringComparison.OrdinalIgnoreCase);
                return cmp != 0 ? cmp : a.upgradeTier.CompareTo(b.upgradeTier);
            });
            return rows;
        }
    }
}
