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

        /// <summary>V9 Q18 — explicit reason when the buy-back cap makes the item worth 0.</summary>
        public static string FormatZeroValue(string label)
        {
            return $"Cannot sell {label}: its buy-back value is 0 gold (shop price too low to sell back).";
        }

        public static string FormatFailed(string label, int amount)
        {
            return $"Sell failed: {label} x{(amount < 1 ? 1 : amount)}";
        }
    }
}
