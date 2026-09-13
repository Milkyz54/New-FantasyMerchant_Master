using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;

namespace FantasyMerchant.NPC
{
    /// <summary>Consumes one mushroom from hero bag (I) then merchant stash (§HS10).</summary>
    public static class ZincraeMushroomItemBridge
    {
        public static bool TryConsumeOne(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            string id = itemId.Trim();
            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            if (hero != null && hero.TryRemoveItem(heroId, id, 1))
            {
                return true;
            }

            InventorySystem merchant = InventorySystem.Instance;
            return merchant != null && merchant.GetCount(id) > 0 && merchant.RemoveItem(id, 1);
        }
    }
}
