namespace FantasyMerchant.Economy
{
    /// <summary>V9 §4.1 step 9 (K4, Q16) — sale channel multiplier.</summary>
    public enum MarketSellChannel
    {
        Market = 0,
        NpcShop = 1,
        WeddingShop = 2
    }

    public static class MarketChannelRules
    {
        public const double MarketMultiplier = 1.00;
        public const double NpcShopMultiplier = 0.95;
        public const double WeddingShopMultiplier = 1.00;

        public static double Multiplier(MarketSellChannel channel)
        {
            switch (channel)
            {
                case MarketSellChannel.NpcShop:
                    return NpcShopMultiplier;
                case MarketSellChannel.WeddingShop:
                    return WeddingShopMultiplier;
                default:
                    return MarketMultiplier;
            }
        }

        /// <summary>Ledger source per channel (both count as active income). Wedding shop sales are booked by WeddingShopNpc itself (locked), not here.</summary>
        public static string LedgerSource(MarketSellChannel channel)
        {
            return channel == MarketSellChannel.NpcShop ? "NpcShopSell" : "MarketSell";
        }
    }
}
