namespace FantasyMerchant.UI
{
    /// <summary>Single entry to open progression hero swap UI (HS3 — H and J share same panel).</summary>
    public static class HeroSwapUnifiedOpenBridge
    {
        public static bool TryOpenProgressionHeroPanel()
        {
            if (OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys)
            {
                return false;
            }

            HeroActiveSwapPanel active = HeroActiveSwapPanel.Instance;
            if (active == null)
            {
                return false;
            }

            // The panel's day-3 / Lv.2 gate belongs to the panel, not to the key that opens it.
            // HeroActiveSwapPanel checks it on J and then opens itself directly, so this call is the
            // only one on this path - the locked message cannot appear twice for one keypress.
            if (!ProgressiveUIGatekeeperPanelOpenBridge.TryOpenOrShowLocked(
                    ProgressiveUIGatekeeperRules.HeroActiveSwapPanelKey))
            {
                return false;
            }

            HeroSwapPanel legacy = HeroSwapPanel.Instance;
            if (legacy != null)
            {
                legacy.ClosePanel();
            }

            active.OpenPanel();
            return true;
        }

        public static void ToggleProgressionHeroPanel()
        {
            if (OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys)
            {
                return;
            }

            HeroActiveSwapPanel active = HeroActiveSwapPanel.Instance;
            if (active == null)
            {
                return;
            }

            if (active.IsPanelOpen)
            {
                active.ClosePanel();
                return;
            }

            TryOpenProgressionHeroPanel();
        }
    }
}
