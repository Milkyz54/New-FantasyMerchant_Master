using System;
using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;

namespace FantasyMerchant.UI
{
    public readonly struct EquipmentPanelWardrobeRow
    {
        public readonly string itemId;
        public readonly int quantity;

        public EquipmentPanelWardrobeRow(string itemId, int quantity)
        {
            this.itemId = itemId;
            this.quantity = quantity;
        }
    }

    /// <summary>Lists equippable rows from shared wardrobe for <see cref="EquipmentPanel"/>.</summary>
    public static class EquipmentPanelWardrobeListBridge
    {
        public static List<EquipmentPanelWardrobeRow> CollectEquippableRows()
        {
            var rows = new List<EquipmentPanelWardrobeRow>();
            WardrobeSystem wardrobe = WardrobeSystem.Instance;
            EquipmentSystem eq = EquipmentSystem.Instance;
            if (wardrobe == null || eq == null)
            {
                return rows;
            }

            var merged = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var slots = wardrobe.GetSlotsReadOnly();
            for (int i = 0; i < slots.Count; i++)
            {
                if (slots[i].IsEmpty || !eq.IsEquippable(slots[i].itemId))
                {
                    continue;
                }

                string id = slots[i].itemId.Trim();
                if (merged.TryGetValue(id, out int qty))
                {
                    merged[id] = qty + slots[i].quantity;
                }
                else
                {
                    merged[id] = slots[i].quantity;
                }
            }

            foreach (KeyValuePair<string, int> pair in merged)
            {
                if (pair.Value > 0)
                {
                    rows.Add(new EquipmentPanelWardrobeRow(pair.Key, pair.Value));
                }
            }

            rows.Sort((a, b) => string.Compare(a.itemId, b.itemId, StringComparison.OrdinalIgnoreCase));
            return rows;
        }
    }
}
