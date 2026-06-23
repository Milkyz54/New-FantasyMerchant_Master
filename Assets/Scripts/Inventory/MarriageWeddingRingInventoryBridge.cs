using FantasyMerchant.Economy;

namespace FantasyMerchant.Inventory
{
    /// <summary>
    /// Resolves the Wedding Ring across the active hero bag (new, visible storage —
    /// §HS6c) and the legacy merchant <see cref="InventorySystem"/> (older saves /
    /// debug setup). Lets <c>MarriageSystem</c> stay source-agnostic so proposing
    /// works whether the ring was bought after the hero-bag fix or already sat in
    /// the merchant inventory beforehand.
    /// </summary>
    public static class MarriageWeddingRingInventoryBridge
    {
        public static bool HasWeddingRing(string ringItemId)
        {
            if (string.IsNullOrWhiteSpace(ringItemId))
            {
                return false;
            }

            return HeroBagCount(ringItemId) > 0 || MerchantCount(ringItemId) > 0;
        }

        /// <summary>
        /// Removes one ring, preferring the hero bag. <paramref name="fromHeroBag"/>
        /// records the source so a failed marriage can refund it to the same place.
        /// </summary>
        public static bool TryConsumeWeddingRing(string ringItemId, out bool fromHeroBag)
        {
            fromHeroBag = false;
            if (string.IsNullOrWhiteSpace(ringItemId))
            {
                return false;
            }

            string id = ringItemId.Trim();
            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv != null)
            {
                string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
                if (heroInv.CountItem(heroId, id) > 0 && heroInv.TryRemoveItem(heroId, id, 1))
                {
                    fromHeroBag = true;
                    HeroInventorySaveBridge.CaptureAndSave();
                    return true;
                }
            }

            InventorySystem merchant = InventorySystem.Instance;
            if (merchant != null && merchant.GetCount(id) > 0 && merchant.RemoveItem(id, 1))
            {
                return true;
            }

            return false;
        }

        public static void RefundWeddingRing(string ringItemId, bool toHeroBag)
        {
            if (string.IsNullOrWhiteSpace(ringItemId))
            {
                return;
            }

            string id = ringItemId.Trim();
            if (toHeroBag)
            {
                if (HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero(id, 1))
                {
                    HeroInventorySaveBridge.CaptureAndSave();
                    return;
                }
            }

            InventorySystem.Instance?.AddItem(id, 1);
        }

        private static int HeroBagCount(string id)
        {
            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv == null)
            {
                return 0;
            }

            return heroInv.CountItem(HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId(), id.Trim());
        }

        private static int MerchantCount(string id)
        {
            InventorySystem merchant = InventorySystem.Instance;
            return merchant != null ? merchant.GetCount(id.Trim()) : 0;
        }
    }
}
