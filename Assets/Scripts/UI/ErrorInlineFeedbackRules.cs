namespace FantasyMerchant.UI
{
    /// <summary>Inline blocked feedback under shop/craft buttons (§P1-C.4).</summary>
    public static class ErrorInlineFeedbackRules
    {
        public static string FormatBuyBlockedInsufficientGold(int requiredGold, int currentGold)
        {
            int shortage = requiredGold - currentGold;
            if (shortage < 0)
            {
                shortage = 0;
            }

            return $"Not enough gold (short {shortage:N0}G)";
        }

        public static string FormatBuyBlockedGate(string gateHint)
        {
            return string.IsNullOrWhiteSpace(gateHint) ? string.Empty : gateHint.Trim();
        }
    }
}
