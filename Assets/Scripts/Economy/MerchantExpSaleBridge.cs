namespace FantasyMerchant.Economy
{
    /// <summary>Merchant EXP from selling items (MP4).</summary>
    public static class MerchantExpSaleBridge
    {
        public static void OnSaleGoldEarned(int totalGold)
        {
            int exp = MerchantExpRules.GetExpFromSaleGold(totalGold);
            MerchantExpGrantBridge.TryGrant(exp, "sale");
        }
    }
}
