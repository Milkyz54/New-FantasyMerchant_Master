namespace FantasyMerchant.UI
{
    /// <summary>Opens hero detail from inventory UI (HS6b).</summary>
    public static class HeroDetailPanelOpenBridge
    {
        public static bool IsOpen => HeroDetailPanel.Instance && HeroDetailPanel.Instance.IsPanelOpen;

        public static void Toggle()
        {
            HeroDetailPanel.Instance?.Toggle();
        }

        public static void Open()
        {
            HeroDetailPanel.Instance?.Open();
        }

        public static void Close()
        {
            HeroDetailPanel.Instance?.Close();
        }
    }
}
