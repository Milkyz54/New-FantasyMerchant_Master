namespace FantasyMerchant.UI
{
    /// <summary>§P2-D — saved panel unlocks from day curve (OB-T10) override day gates after load.</summary>
    public static class ProgressiveUIGatekeeperPersistedUnlockBridge
    {
        public static bool IsPersistentlyUnlocked(string panelKey) =>
            OnboardingSaveBridge.IsPanelUnlocked(panelKey);
    }
}
