namespace FantasyMerchant.Farm
{
    /// <summary>§D-4 — Tab inventory opens after Robin shop closes (X or Tab Inventory button).</summary>
    public static class RobinShopTabInventoryAfterShopBridge
    {
        public static void CloseTabPanelIfOpen()
        {
            FarmDecorationPanel panel = FarmDecorationPanel.Instance;
            if (panel != null && panel.IsOpen)
            {
                panel.Close();
            }
        }

        public static void OpenTabInventoryPanel()
        {
            if (!FarmDecorationPanelZoneRules.CanUseDecorationPanelRuntime())
            {
                return;
            }

            FarmDecorationPanel panel = FarmDecorationPanel.EnsureInstance();
            panel?.OpenWithCategory(RobinTabPanelCategoryRules.ResolveDefaultCategory());
        }
    }
}
