using System;
using System.Collections.Generic;
using FantasyMerchant.Economy;

namespace FantasyMerchant.Story
{
    public static class HollowCoinDelivery
    {
        // Only run on confirmation. The page is the permanent coin, never a tradable stack.
        public static bool Confirm(DebtJournal book, InventorySystem inventory,
            IReadOnlyDictionary<string, int> shipment, int day, int hour, bool raid, Func<bool> persist)
        {
            if (book == null || !inventory || persist == null || book.HasPage(1) ||
                !book.Wagon.AtDoor(day, hour, raid) || !NightpawVisit.Accepts(shipment, inventory.GetCount))
                return false;

            var removed = new List<KeyValuePair<string, int>>();
            bool committed = false;
            try
            {
                foreach (var row in shipment)
                {
                    if (!inventory.RemoveItem(row.Key, row.Value)) return false;
                    removed.Add(row);
                }
                committed = book.CommitCoin(persist);
                return committed;
            }
            finally
            {
                if (!committed)
                    foreach (var row in removed) inventory.AddItem(row.Key, row.Value);
            }
        }
    }
}
