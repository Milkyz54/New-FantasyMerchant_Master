namespace FantasyMerchant.UI
{
    /// <summary>Shows a hint when [L] is pressed but the economy dashboard is still locked.</summary>
    public static class EconomyDashboardToggleBlockedNoticeBridge
    {
        public static void NotifyBlocked()
        {
            UIManager.Instance?.ShowPrompt(
                "Economy dashboard locked — reach Phase 3, or build Power Station + Waste Center (UT001+UT002) first.");
        }
    }
}
