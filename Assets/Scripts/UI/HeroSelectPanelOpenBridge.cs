namespace FantasyMerchant.UI
{
    /// <summary>HS13 entry — opens progression hero select (<see cref="HeroActiveSwapPanel"/>).</summary>
    public static class HeroSelectPanelOpenBridge
    {
        public static bool Open()
        {
            return HeroSwapUnifiedOpenBridge.TryOpenProgressionHeroPanel();
        }

        public static void Toggle()
        {
            HeroSwapUnifiedOpenBridge.ToggleProgressionHeroPanel();
        }
    }
}
