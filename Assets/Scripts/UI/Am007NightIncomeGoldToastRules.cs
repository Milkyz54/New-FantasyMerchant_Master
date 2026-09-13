namespace FantasyMerchant.UI
{
    /// <summary>§P5-C — optional gold line so HUD change is visible when night income pays.</summary>
    public static class Am007NightIncomeGoldToastRules
    {
        public static string FormatNightWindowToast(int payoutGold)
        {
            if (payoutGold > 0)
            {
                return $"{Am007NightIncomeToastBridge.ToastMessage} (+{payoutGold:N0}G)";
            }

            return Am007NightIncomeToastBridge.ToastMessage;
        }
    }
}
