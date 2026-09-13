using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.Inventory
{
    /// <summary>Grants shop/building purchases to the active hero bag (§HS6c unified bag).</summary>
    public static class HeroInventoryNpcShopGrantBridge
    {
        public static string ResolveActiveHeroId()
        {
            return HeroUnlockStateSystem.Instance?.ActiveHeroId ?? HeroProgressionRules.MerchantHeroId;
        }

        public static bool TryGrantToActiveHero(string itemId, int quantity)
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
    }
}
