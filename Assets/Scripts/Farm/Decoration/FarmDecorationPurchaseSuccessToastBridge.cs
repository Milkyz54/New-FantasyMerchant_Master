using FantasyMerchant.Economy;
using FantasyMerchant.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>Toast after Robin farm decoration purchase — directs player to Tab panel.</summary>
    public static class FarmDecorationPurchaseSuccessToastBridge
    {
        public static void ShowPurchased(string itemId)
        {
            string name = ItemDatabase.GetItemDisplayName(itemId);
            ErrorToastBridge.Show($"Purchased {name}! Press Tab → Farm category to view and place.");
        }
    }
}
