using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Inventory
{
    /// <summary>
    /// World pickups (mushrooms, winter forest resources, beach materials) → active hero bag.
    ///
    /// The bag the player opens with [I] is the hero bag: <c>InventoryPanel</c> routes that key to
    /// <c>HeroInventoryPanelOpenBridge.ToggleHeroBagPanel</c>. Dungeon loot already goes there through
    /// <c>DungeonItemPickupHeroBagBridge</c>, but world pickups still called
    /// <c>Economy.InventorySystem.AddItem</c>, so the item was taken and then showed up nowhere the
    /// player could see. This is the same bridge in the same shape for the overworld, keeping the one
    /// visible bag as the single place picked-up items land.
    /// </summary>
    public static class WorldItemPickupHeroBagBridge
    {
        public static bool CanCollectToActiveHeroBag(string itemId, int quantity)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0)
            {
                return false;
            }

            return InventoryGateway.CanCollectFieldPickup(itemId, quantity);
        }

        /// <summary>
        /// Adds to the active hero's bag. Shows the bag-full toast and returns false when it will not
        /// fit, so the caller leaves the world object in place instead of destroying the item.
        /// </summary>
        public static bool TryCollectToActiveHeroBag(string itemId, int quantity)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0)
            {
                return false;
            }

            int qty = Mathf.Max(1, quantity);

            // One door: the gateway owns the hero-bag grant and its checks (§11.3).
            if (!InventoryGateway.TryCollectFieldPickup(itemId, qty))
            {
                ErrorToastBridge.ShowBagFull();
                return false;
            }

            DailyItemPickupTracker.Record(qty);
            return true;
        }
    }
}
