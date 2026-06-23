namespace FantasyMerchant.Farm
{
    public static class RobinTabPanelRefreshBridge
    {
        public static void RefreshIfOpen()
        {
            FarmDecorationPanel panel = FarmDecorationPanel.Instance;
            if (panel != null && panel.IsOpen)
            {
                panel.RefreshList();
            }
        }
    }
}
