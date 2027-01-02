namespace FantasyMerchant.Economy
{
    /// <summary>
    /// Merchant EXP from selling items (MP4). V9 J2: daily cumulative cap — EXP = min(floor(day sale gold ÷ 50), 150),
    /// granted incrementally per sale. Only sale paths call this (no EXP from refunds, loans, SaveLoadSync, PassiveIncome).
    /// Day tally is persisted (EconomyV9SaveBridge) and reset by DailySettlementCoordinator.
    /// </summary>
    public static class MerchantExpSaleBridge
    {
        public static int SaleGoldToday { get; private set; }

        public static void OnSaleGoldEarned(int totalGold)
        {
            if (totalGold <= 0)
            {
                return;
            }

            UI.TrophyBook.Sale(totalGold);
            int exp = MerchantExpRules.GetExpForSale(SaleGoldToday, totalGold);
            long next = (long)SaleGoldToday + totalGold;
            SaleGoldToday = next > int.MaxValue ? int.MaxValue : (int)next;
            MerchantExpGrantBridge.TryGrant(exp, "sale");
        }

        public static void ResetForNewDay()
        {
            SaleGoldToday = 0;
        }

        public static void RestoreFromSave(int saleGoldToday)
        {
            SaleGoldToday = saleGoldToday < 0 ? 0 : saleGoldToday;
        }
    }
}
