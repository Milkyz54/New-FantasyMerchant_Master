using FantasyMerchant.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>Robin shop open — Tab panel layer/sort and hint suppression use this flag.</summary>
    public static class RobinShopTabPanelToggleBridge
    {
        public static bool ShouldHandleTabWhileRobinShopOpen() =>
            DecorationShopPanelVisibilityRules.IsAnyOpen;
    }
}
