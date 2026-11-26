using System.Collections.Generic;
using FantasyMerchant.Economy;

namespace FantasyMerchant.Inventory
{
    /// <summary>
    /// V9 §26 H1 — one Boss Heart ID family: <c>HEART_T1</c>, <c>HEART_T2</c>, <c>HEART_T3</c>.
    /// The legacy generic <c>BossHeart</c> (old saves / old drops) is READ as T1 — never migrated in storage,
    /// never cloned. Consumers that accept "any heart" (Golden Scissors, Magic Fruit seed, Zincrae) use the
    /// lowest tier first: legacy BossHeart → T1 → T2 → T3. InventorySystem is only used through its public API.
    /// </summary>
    public static class BossHeartItemRules
    {
        public const string HeartT1 = "HEART_T1";
        public const string HeartT2 = "HEART_T2";
        public const string HeartT3 = "HEART_T3";
        public const string LegacyBossHeart = "BossHeart";

        /// <summary>Lowest tier first; legacy BossHeart counts as T1 and is spent before real T1.</summary>
        public static readonly string[] ConsumeOrder = { LegacyBossHeart, HeartT1, HeartT2, HeartT3 };

        public static bool IsHeartId(string itemId)
        {
            return ResolveTier(itemId) > 0;
        }

        /// <summary>Recipe / seed token that means "any Boss Heart tier" (data keeps the old id).</summary>
        public static bool IsAnyHeartToken(string itemId)
        {
            return Is(itemId, LegacyBossHeart);
        }

        /// <summary>1/2/3 for hearts (legacy BossHeart = 1), 0 otherwise.</summary>
        public static int ResolveTier(string itemId)
        {
            if (Is(itemId, LegacyBossHeart) || Is(itemId, HeartT1))
            {
                return 1;
            }

            if (Is(itemId, HeartT2))
            {
                return 2;
            }

            return Is(itemId, HeartT3) ? 3 : 0;
        }

        /// <summary>Owned count of a tier id where T1 includes legacy BossHeart (read-side mapping).</summary>
        public static int CountTier(IInventorySystem inventory, string tierId)
        {
            if (inventory == null || string.IsNullOrWhiteSpace(tierId))
            {
                return 0;
            }

            int count = inventory.GetCount(tierId.Trim());
            if (Is(tierId, HeartT1))
            {
                count += inventory.GetCount(LegacyBossHeart);
            }

            return count;
        }

        public static int CountAll(InventorySystem inventory)
        {
            if (inventory == null)
            {
                return 0;
            }

            int total = 0;
            for (int i = 0; i < ConsumeOrder.Length; i++)
            {
                total += inventory.GetCount(ConsumeOrder[i]);
            }

            return total;
        }

        /// <summary>Removes <paramref name="quantity"/> hearts of ANY tier, lowest first. All or nothing (rolls back on a partial failure).</summary>
        public static bool TryConsumeLowest(InventorySystem inventory, int quantity)
        {
            return TryConsumeFromOrder(inventory, ConsumeOrder, quantity);
        }

        /// <summary>Removes <paramref name="quantity"/> of a specific tier id; HEART_T1 may be paid with legacy BossHeart first.
        /// V9 R6 Q22: takes IInventorySystem so CityBuildingSystem (which holds the interface) can use it.</summary>
        public static bool TryConsumeTier(IInventorySystem inventory, string tierId, int quantity)
        {
            if (string.IsNullOrWhiteSpace(tierId))
            {
                return false;
            }

            string[] order = Is(tierId, HeartT1) ? new[] { LegacyBossHeart, HeartT1 } : new[] { tierId.Trim() };
            return TryConsumeFromOrder(inventory, order, quantity);
        }

        /// <summary>Hero bag count of every heart id.</summary>
        public static int CountAllInHeroBag(HeroInventorySystem heroInventory, string heroId)
        {
            if (heroInventory == null)
            {
                return 0;
            }

            int total = 0;
            for (int i = 0; i < ConsumeOrder.Length; i++)
            {
                total += heroInventory.CountItem(heroId, ConsumeOrder[i]);
            }

            return total;
        }

        /// <summary>
        /// Zincrae / seed use: one heart of any tier, lowest tier first; within a tier the hero bag is used before the
        /// merchant inventory (same order the Zincrae bridge used before). Returns the id actually removed.
        /// </summary>
        public static bool TryConsumeOneLowest(
            HeroInventorySystem heroInventory,
            string heroId,
            InventorySystem merchantInventory,
            out string consumedId)
        {
            consumedId = null;
            for (int i = 0; i < ConsumeOrder.Length; i++)
            {
                string id = ConsumeOrder[i];
                if (heroInventory != null && heroInventory.CountItem(heroId, id) > 0 && heroInventory.TryRemoveItem(heroId, id, 1))
                {
                    consumedId = id;
                    return true;
                }

                if (merchantInventory != null && merchantInventory.GetCount(id) > 0 && merchantInventory.RemoveItem(id, 1))
                {
                    consumedId = id;
                    return true;
                }
            }

            return false;
        }

        private static bool TryConsumeFromOrder(IInventorySystem inventory, string[] order, int quantity)
        {
            if (inventory == null || quantity <= 0)
            {
                return quantity <= 0;
            }

            int available = 0;
            for (int i = 0; i < order.Length; i++)
            {
                available += inventory.GetCount(order[i]);
            }

            if (available < quantity)
            {
                return false;
            }

            var removed = new List<KeyValuePair<string, int>>();
            int remaining = quantity;
            for (int i = 0; i < order.Length && remaining > 0; i++)
            {
                int take = System.Math.Min(remaining, inventory.GetCount(order[i]));
                if (take <= 0)
                {
                    continue;
                }

                if (!inventory.RemoveItem(order[i], take))
                {
                    // Roll back what was already taken — hearts are never lost.
                    for (int r = 0; r < removed.Count; r++)
                    {
                        inventory.AddItem(removed[r].Key, removed[r].Value);
                    }

                    return false;
                }

                removed.Add(new KeyValuePair<string, int>(order[i], take));
                remaining -= take;
            }

            return remaining == 0;
        }

        private static bool Is(string a, string b)
        {
            return !string.IsNullOrWhiteSpace(a) && string.Equals(a.Trim(), b, System.StringComparison.OrdinalIgnoreCase);
        }
    }
}
