using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;

namespace FantasyMerchant.NPC
{
    /// <summary>Resolves BossHeart from active hero bag first, then merchant inventory (§HS11).</summary>
    public static class ZincraeBossHeartInventoryBridge
    {
        public static int GetAvailableCount(string itemId = ZincraeBossHeartUseBridge.BossHeartItemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return 0;
            }

            if (BossHeartItemRules.IsAnyHeartToken(itemId))
            {
                // V9 §26 H1: Zincrae accepts HEART_T1–3 (legacy BossHeart = T1).
                return BossHeartItemRules.CountAllInHeroBag(HeroInventorySystem.Instance, HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId())
                    + BossHeartItemRules.CountAll(InventorySystem.Instance);
            }

            int count = 0;
            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv != null)
            {
                count += CountInHeroBag(heroInv, HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId(), itemId);
            }

            InventorySystem merchant = InventorySystem.Instance;
            if (merchant != null)
            {
                count += merchant.GetCount(itemId);
            }

            return count;
        }

        public static bool TryConsumeOne(string itemId = ZincraeBossHeartUseBridge.BossHeartItemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            if (BossHeartItemRules.IsAnyHeartToken(itemId))
            {
                return BossHeartItemRules.TryConsumeOneLowest(
                    HeroInventorySystem.Instance,
                    HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId(),
                    InventorySystem.Instance,
                    out _);
            }

            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv != null
                && heroInv.TryRemoveItem(
                    HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId(),
                    itemId.Trim(),
                    1))
            {
                return true;
            }

            InventorySystem merchant = InventorySystem.Instance;
            return merchant != null && merchant.RemoveItem(itemId, 1);
        }

        private static int CountInHeroBag(HeroInventorySystem heroInv, string heroId, string itemId)
        {
            int total = 0;
            System.Collections.Generic.IReadOnlyList<HeroItemSlot> bag = heroInv.GetBagReadOnly(heroId);
            for (int i = 0; i < bag.Count; i++)
            {
                HeroItemSlot slot = bag[i];
                if (!slot.IsEmpty
                    && string.Equals(slot.itemId, itemId, System.StringComparison.OrdinalIgnoreCase))
                {
                    total += slot.quantity;
                }
            }

            return total;
        }
    }
}
