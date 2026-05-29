namespace FantasyMerchant.Utilities
{
    public enum UtilityPopupKind
    {
        None = 0,
        Tooltip = 1,
        InfoPanel = 2,
        UpgradePanel = 3
    }

    /// <summary>Exclusive popup state for Tooltip / InfoPanel / UpgradePanel (§U3).</summary>
    public static class UtilityPopupManager
    {
        public static UtilityPopupKind ActiveKind { get; private set; } = UtilityPopupKind.None;

        public static bool CanShowTooltip =>
            ActiveKind == UtilityPopupKind.None || ActiveKind == UtilityPopupKind.Tooltip;

        public static bool CanShowInfoPanel =>
            ActiveKind == UtilityPopupKind.None || ActiveKind == UtilityPopupKind.InfoPanel;

        public static void NotifyTooltipOpening()
        {
            if (ActiveKind == UtilityPopupKind.InfoPanel)
            {
                UtilityInfoPanel.EnsureInstance().CloseImmediate();
            }

            ActiveKind = UtilityPopupKind.Tooltip;
        }

        public static void NotifyTooltipClosed()
        {
            if (ActiveKind == UtilityPopupKind.Tooltip)
            {
                ActiveKind = UtilityPopupKind.None;
            }
        }

        public static void NotifyInfoPanelOpening()
        {
            UtilityTooltip.EnsureInstance().HideImmediate();
            ActiveKind = UtilityPopupKind.InfoPanel;
        }

        public static void NotifyInfoPanelClosed()
        {
            if (ActiveKind == UtilityPopupKind.InfoPanel)
            {
                ActiveKind = UtilityPopupKind.None;
            }
        }

        public static void NotifyUpgradePanelOpening()
        {
            UtilityTooltip.EnsureInstance().HideImmediate();
            UtilityInfoPanel.EnsureInstance().CloseImmediate();
            ActiveKind = UtilityPopupKind.UpgradePanel;
        }

        public static void NotifyUpgradePanelClosed()
        {
            if (ActiveKind == UtilityPopupKind.UpgradePanel)
            {
                ActiveKind = UtilityPopupKind.None;
            }
        }

        public static void CloseAllShopPopups()
        {
            UtilityTooltip.EnsureInstance().HideImmediate();
            UtilityInfoPanel.EnsureInstance().CloseImmediate();
            if (ActiveKind == UtilityPopupKind.Tooltip || ActiveKind == UtilityPopupKind.InfoPanel)
            {
                ActiveKind = UtilityPopupKind.None;
            }
        }

        public static void ResetForTests()
        {
            ActiveKind = UtilityPopupKind.None;
        }
    }
}
