using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Dungeon floor pickups → active hero bag (I) with bag-full block (§P1-C).</summary>
    public static class DungeonItemPickupHeroBagBridge
    {
        public static bool CanCollectToActiveHeroBag(string itemId, int quantity)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0)
            {
                return false;
            }

            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            return !ItemPickupPopupUiRules.ShouldBlockHeroBagPickup(heroId, itemId.Trim(), quantity);
        }

        public static bool TryCollectToActiveHeroBag(string itemId, int quantity)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0)
            {
                return false;
            }

            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            string id = itemId.Trim();
            int qty = Mathf.Max(1, quantity);

            if (ItemPickupPopupUiRules.ShouldBlockHeroBagPickup(heroId, id, qty))
            {
                ErrorToastBridge.ShowBagFull();
                return false;
            }

            if (!HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero(id, qty))
            {
                ErrorToastBridge.ShowBagFull();
                return false;
            }

            ItemPickupNotifyBridge.NotifyDungeonCollected(id, qty);
            return true;
        }
    }
}
