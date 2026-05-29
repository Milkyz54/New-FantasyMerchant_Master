using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;

namespace FantasyMerchant.Equipment
{
    /// <summary>Counts / consumes repair ores from hero bag (I) then merchant stash (§HS9b).</summary>
    public static class DurabilityRepairMaterialBridge
    {
        public static int CountItem(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return 0;
            }

            string id = itemId.Trim();
            int total = CountInHeroBag(id);
            InventorySystem merchant = InventorySystem.Instance;
            if (merchant != null)
            {
                total += merchant.GetCount(id);
            }

            return total;
        }

        public static bool TryConsume(string itemId, int quantity)
        {
            if (quantity <= 0 || string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            string id = itemId.Trim();
            int remaining = quantity;
            remaining -= TryRemoveFromHeroBag(id, remaining);
            if (remaining <= 0)
            {
                return true;
            }

            InventorySystem merchant = InventorySystem.Instance;
            return merchant != null && merchant.RemoveItem(id, remaining);
        }

        private static int CountInHeroBag(string itemId)
        {
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            if (hero == null)
            {
                return 0;
            }

            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            return hero.CountItem(heroId, itemId);
        }

        private static int TryRemoveFromHeroBag(string itemId, int quantity)
        {
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            if (hero == null || quantity <= 0)
            {
                return 0;
            }

            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            int have = hero.CountItem(heroId, itemId);
            int take = UnityEngine.Mathf.Min(have, quantity);
            if (take <= 0)
            {
                return 0;
            }

            return hero.TryRemoveItem(heroId, itemId, take) ? take : 0;
        }
    }
}
