namespace FantasyMerchant.UI
{
    /// <summary>Opens <see cref="ItemDetailPanel"/> from inventory row / slot clicks.</summary>
    public static class ItemDetailPanelOpenBridge
    {
        public static void Show(string itemId, int quantity = 1, int upgradeTier = -1)
        {
            ItemDetailPanel.Instance?.ShowItem(itemId, quantity, upgradeTier);
        }

        public static void Close()
        {
            ItemDetailPanel.Instance?.Close();
        }
    }
}
