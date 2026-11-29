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

            // "Items collected" in the daily report only ever counted farm harvest, so a dungeon run
            // full of loot read as nothing. LedgerSystem is locked, so the count goes here.
            DailyItemPickupTracker.Record(qty);
            ItemPickupNotifyBridge.NotifyDungeonCollected(id, qty);
            return true;
        }
    }
}
