using FantasyMerchant.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>Toast after Robin house furniture purchase — directs player to Tab panel.</summary>
    public static class HouseDecorationPurchaseSuccessToastBridge
    {
        public static void ShowPurchased(string furnitureId, string displayName)
        {
            string name = string.IsNullOrWhiteSpace(displayName) ? furnitureId : displayName.Trim();
            ErrorToastBridge.Show($"Purchased {name}! Press Tab → House category to view and place.");
        }
    }
}
