namespace FantasyMerchant.Farm
{
    public static class FarmDecorationPanelVisibilityRules
    {
        public static bool IsOpen =>
            FarmDecorationPanel.Instance != null && FarmDecorationPanel.Instance.IsOpen;
    }
}
