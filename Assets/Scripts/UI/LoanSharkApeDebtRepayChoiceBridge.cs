namespace FantasyMerchant.UI
{
    /// <summary>Pay outstanding debt from the Ape interior debt panel.</summary>
    public static class LoanSharkApeDebtRepayChoiceBridge
    {
        public static bool TryPayDebtFromApePanel()
        {
            bool ok = FantasyMerchant.Map.LoanSharkDebtRepayBridge.TryPayFullOutstandingDebt(out string status);
            LoanSharkApeDebtRepayPanel.SetStatusMessage(status);
            if (ok)
            {
                LoanSharkApeDebtRepayPanel.HidePanel();
            }

            return ok;
        }
    }
}
