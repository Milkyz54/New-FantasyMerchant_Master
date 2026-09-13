using System;
using System.Collections.Generic;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Trash can reads/discards from active hero bag (I), not legacy merchant inventory.</summary>
    public static class TrashPanelHeroBagBridge
    {
        public readonly struct TrashBagRow
        {
            public readonly string ItemId;
            public readonly int Quantity;

            public TrashBagRow(string itemId, int quantity)
            {
                ItemId = itemId;
                Quantity = quantity;
            }
        }

        public static string ResolveActiveHeroId()
        {
            return HeroUnlockStateSystem.Instance?.ActiveHeroId ?? HeroProgressionRules.MerchantHeroId;
        }

        public static bool UsesHeroBag()
        {
            return HeroInventorySystem.Instance != null;
        }

        public static TrashBagRow[] CaptureAggregatedRows()
        {
            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv == null)
            {
                return Array.Empty<TrashBagRow>();
            }

            string heroId = ResolveActiveHeroId();
            IReadOnlyList<HeroItemSlot> bag = heroInv.GetBagReadOnly(heroId);
            if (bag == null || bag.Count == 0)
            {
                return Array.Empty<TrashBagRow>();
            }

            var totals = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < bag.Count; i++)
            {
                HeroItemSlot slot = bag[i];
                if (slot.IsEmpty || string.IsNullOrWhiteSpace(slot.itemId) || slot.quantity <= 0)
                {
                    continue;
                }

                string id = slot.itemId.Trim();
                totals[id] = (totals.TryGetValue(id, out int existing) ? existing : 0) + slot.quantity;
            }

            if (totals.Count == 0)
            {
                return Array.Empty<TrashBagRow>();
            }

            var rows = new TrashBagRow[totals.Count];
            int index = 0;
            foreach (KeyValuePair<string, int> pair in totals)
            {
                rows[index++] = new TrashBagRow(pair.Key, pair.Value);
            }

            Array.Sort(rows, (a, b) => string.Compare(
                Economy.ItemDatabase.GetItemDisplayName(a.ItemId),
                Economy.ItemDatabase.GetItemDisplayName(b.ItemId),
                StringComparison.OrdinalIgnoreCase));
            return rows;
        }

        public static bool TryDiscard(string itemId, int quantity)
        {
            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv == null || string.IsNullOrWhiteSpace(itemId) || quantity <= 0)
            {
                return false;
            }

            string heroId = ResolveActiveHeroId();
            bool removed = heroInv.TryRemoveItem(heroId, itemId.Trim(), quantity);
            if (removed)
            {
                HeroActiveInventoryPanel.Instance?.RefreshIfOpen();
            }

            return removed;
        }
    }
}
