using System.Collections.Generic;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;

namespace FantasyMerchant.NPC
{
    /// <summary>Gift menu reads/removes from active hero bag (I), not merchant <see cref="Economy.InventorySystem"/>.</summary>
    public static class GiftInteractionHeroBagBridge
    {
        public struct ItemRow
        {
            public string ItemId;
            public int Quantity;
        }

        public static string ResolveActiveHeroId()
        {
            return HeroUnlockStateSystem.Instance?.ActiveHeroId ?? HeroProgressionRules.MerchantHeroId;
        }

        public static int CountItem(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return 0;
            }

            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv == null)
            {
                return 0;
            }

            return heroInv.CountItem(ResolveActiveHeroId(), itemId.Trim());
        }

        public static bool TryRemoveItem(string itemId, int quantity)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0)
            {
                return false;
            }

            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv == null)
            {
                return false;
            }

            return heroInv.TryRemoveItem(ResolveActiveHeroId(), itemId.Trim(), quantity);
        }

        public static bool TryRestoreItem(string itemId, int quantity)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0)
            {
                return false;
            }

            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv == null)
            {
                return false;
            }

            return heroInv.TryAddItem(ResolveActiveHeroId(), itemId.Trim(), quantity);
        }

        public static void CollectGiftableItems(List<ItemRow> outRows)
        {
            outRows?.Clear();
            if (outRows == null)
            {
                return;
            }

            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv == null)
            {
                return;
            }

            IReadOnlyList<HeroItemSlot> bag = heroInv.GetBagReadOnly(ResolveActiveHeroId());
            if (bag == null)
            {
                return;
            }

            for (int i = 0; i < bag.Count; i++)
            {
                HeroItemSlot slot = bag[i];
                if (slot.IsEmpty || slot.quantity <= 0 || string.IsNullOrWhiteSpace(slot.itemId))
                {
                    continue;
                }

                string id = slot.itemId.Trim();
                int existingIndex = FindRowIndex(outRows, id);
                if (existingIndex >= 0)
                {
                    ItemRow row = outRows[existingIndex];
                    row.Quantity += slot.quantity;
                    outRows[existingIndex] = row;
                }
                else
                {
                    outRows.Add(new ItemRow { ItemId = id, Quantity = slot.quantity });
                }
            }

            outRows.Sort((a, b) => string.Compare(a.ItemId, b.ItemId, System.StringComparison.OrdinalIgnoreCase));
        }

        private static int FindRowIndex(List<ItemRow> rows, string itemId)
        {
            for (int i = 0; i < rows.Count; i++)
            {
                if (string.Equals(rows[i].ItemId, itemId, System.StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
