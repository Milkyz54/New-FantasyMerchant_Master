using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Inventory
{
    /// <summary>
    /// Boss hearts → the bag the player can actually open.
    ///
    /// <c>GameBootstrapper</c> hands <c>BossHeartManager</c> the legacy <c>InventorySystem</c>, and the
    /// manager granted the heart there. [I] opens the hero bag, so a heart won in a dungeon was taken,
    /// counted in the day's report, and then found nowhere — the same split that hid world pickups
    /// before <c>WorldItemPickupHeroBagBridge</c>.
    ///
    /// The legacy inventory stays as the fallback: if the hero bag cannot take it, the heart is still
    /// stored rather than lost, and the player is told.
    /// </summary>
    public static class BossHeartHeroBagGrantBridge
    {
        public static bool TryGrantToActiveHeroBag(string heartId, int quantity, IInventorySystem fallback)
        {
            if (string.IsNullOrWhiteSpace(heartId) || quantity <= 0)
            {
                return false;
            }

            string id = heartId.Trim();
            int qty = Mathf.Max(1, quantity);

            // One door: the gateway owns the hero-bag grant and its checks (§11.3).
            if (InventoryGateway.TryAddTo(InventoryOwner.HeroBag, id, qty))
            {
                return true;
            }

            // Bag full or no active hero — keep the old destination so the reward is not lost.
            fallback?.AddItem(id, qty);
            ErrorToastBridge.ShowBagFull();
            return false;
        }
    }
}
