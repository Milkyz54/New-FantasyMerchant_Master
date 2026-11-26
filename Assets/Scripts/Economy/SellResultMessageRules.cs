namespace FantasyMerchant.Economy
{
    /// <summary>V9 K3 (§4.1/§14) — post-sale text always shows the gold actually committed to the Ledger (same quote), not the base price.</summary>
    public static class SellResultMessageRules
    {
        public static string FormatSold(string label, int amount, int goldPaid)
        {
            int n = amount < 1 ? 1 : amount;
            int perPiece = n > 0 ? goldPaid / n : goldPaid;
            return n == 1
                ? $"Sold {label} x1 for {goldPaid} gold"
                : $"Sold {label} x{n} for {goldPaid} gold (~{perPiece} each)";
        }

        public static string FormatFailed(string label, int amount)
        {
            return $"Sell failed: {label} x{(amount < 1 ? 1 : amount)}";
        }
    }
}
