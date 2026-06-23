namespace FantasyMerchant.Farm
{
    public static class RobinTabPanelOpenBridge
    {
        public static void OpenCategory(RobinTabPanelCategoryRules.Category category)
        {
            FarmDecorationPanel panel = FarmDecorationPanel.EnsureInstance();
            panel?.OpenWithCategory(category);
        }
    }
}
