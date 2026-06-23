using FantasyMerchant.Economy;

using FantasyMerchant.Farm;

using UnityEngine;



namespace FantasyMerchant.UI

{

    /// <summary>Buy farm decoration from Robin shop into Tab inventory (not hero bag).</summary>

    public static class DecorationShopFarmDecorationPurchaseBridge

    {

        public static bool TryPurchase(string itemId, out string message)

        {

            message = "Shop systems unavailable.";

            ItemDatabase.EnsureLoaded();

            if (string.IsNullOrWhiteSpace(itemId))

            {

                message = "Unknown item.";

                return false;

            }



            string trimmed = itemId.Trim();

            LedgerSystem ledger = LedgerSystem.Instance;

            if (ledger == null)

            {

                return false;

            }



            int price = ItemDatabase.GetNpcBuyPrice(trimmed);

            if (price <= 0)

            {

                message = "Item is not for sale.";

                return false;

            }



            if (ledger.GetBalance() < price)

            {

                message = "Not enough gold (need " + price + "g, have " + ledger.GetBalance() + "g).";

                return false;

            }



            if (!ledger.TryRecordExpense("RobinFarmDeco_Buy_" + trimmed, price))

            {

                message = "Could not deduct gold.";

                return false;

            }



            FarmDecorationTabInventoryBridge.GrantPurchased(trimmed, 1);

            string display = ItemDatabase.GetItemDisplayName(trimmed);

            message = "Purchased " + display + " — press Tab to place.";

            FarmDecorationPurchaseSuccessToastBridge.ShowPurchased(trimmed);
            RobinTabPanelRefreshBridge.RefreshIfOpen();
            return true;

        }

    }

}


