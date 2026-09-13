namespace FantasyMerchant.Farm
{
    /// <summary>Tab panel must render above Robin shop when both are open.</summary>
    public static class RobinTabPanelLayerRules
    {
        public const int DefaultSortingOrder = 32500;
        public const int AboveRobinShopSortingOrder = short.MaxValue - 20;

        public static int ResolveSortingOrder(bool robinShopOpen) =>
            robinShopOpen ? AboveRobinShopSortingOrder : DefaultSortingOrder;
    }
}
