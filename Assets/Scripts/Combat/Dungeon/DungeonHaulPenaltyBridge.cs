using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>
    /// Removes half the dungeon haul from the active hero's bag. Called when the player dies and when the
    /// night runs out on them — the two ways a run can end badly.
    /// Reads the bag first and removes afterwards, because removing while enumerating the live slot list
    /// would skip entries as it compacts.
    /// </summary>
    public static class DungeonHaulPenaltyBridge
    {
        public static int ApplyHaulLoss(string reason)
        {
            HeroInventorySystem bags = HeroInventorySystem.Instance;
            if (bags == null)
            {
                return 0;
            }

            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            if (string.IsNullOrWhiteSpace(heroId))
            {
                return 0;
            }

            IReadOnlyList<HeroItemSlot> bag = bags.GetBagReadOnly(heroId);
            if (bag == null || bag.Count == 0)
            {
                return 0;
            }

            var losses = new List<(string itemId, int quantity, int tier)>();
            for (int i = 0; i < bag.Count; i++)
            {
                HeroItemSlot slot = bag[i];
                if (slot.IsEmpty || !IsPenalised(slot.itemId))
                {
                    continue;
                }

                int lost = DungeonHaulPenaltyRules.ResolveLostQuantity(slot.quantity);
                if (lost > 0)
                {
                    losses.Add((slot.itemId, lost, slot.upgradeTier));
                }
            }

            int total = 0;
            for (int i = 0; i < losses.Count; i++)
            {
                if (bags.TryRemoveItem(heroId, losses[i].itemId, losses[i].quantity, losses[i].tier))
                {
                    total += losses[i].quantity;
                }
            }

            UIManager.Instance?.ShowPrompt(DungeonHaulPenaltyRules.BuildLossMessage(reason, total));
            return total;
        }

        private static bool IsPenalised(string itemId)
        {
            ItemDatabase.EnsureLoaded();
            return ItemDatabase.TryGetItem(itemId, out ItemDbEntry entry)
                && entry != null
                && DungeonHaulPenaltyRules.IsPenalisedCategory(entry.category);
        }
    }
}
