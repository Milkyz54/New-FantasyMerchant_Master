namespace FantasyMerchant.UI
{
    /// <summary>§P2-B — single entry for panels to respect day/progress gates before opening.</summary>
    public static class ProgressiveUIGatekeeperPanelOpenBridge
    {
        public static bool TryOpenOrShowLocked(string panelKey)
        {
            ProgressiveUIGatekeeperRegisterBridge.EnsureDefaultsRegistered();
            return ProgressiveUIGatekeeper.TryOpenOrShowLocked(panelKey);
        }
    }
}
