namespace FantasyMerchant.Fishing
{
    /// <summary>Noland (Lake) fishing supply catalog — ราคาซื้อตรง <see cref="FantasyMerchant.Economy.ItemDatabase"/> §L7.</summary>
    public readonly struct NolandShopLine
    {
        public string ItemId { get; }
        public int PriceGold { get; }

        public NolandShopLine(string itemId, int priceGold)
        {
            ItemId = itemId;
            PriceGold = priceGold;
        }
    }

    /// <summary>Static stock 5 รายการ — ใช้คู่กับ <c>NpcShopSystem.TryPurchaseItem</c> (ไม่แตะ core).</summary>
    public static class NolandShopData
    {
        public const string NpcId = "noland";

        public static readonly NolandShopLine[] Stock =
        {
            new NolandShopLine(FishingBaitUseBridge.BasicBaitId, FantasyMerchant.Economy.ItemDatabase.GetNpcBuyPrice(FishingBaitUseBridge.BasicBaitId)),
            new NolandShopLine(FishingBaitUseBridge.SilverBaitId, FantasyMerchant.Economy.ItemDatabase.GetNpcBuyPrice(FishingBaitUseBridge.SilverBaitId)),
            new NolandShopLine(FishingBaitUseBridge.GoldBaitId, FantasyMerchant.Economy.ItemDatabase.GetNpcBuyPrice(FishingBaitUseBridge.GoldBaitId)),
            new NolandShopLine("NolandFishFoodCommon", 5),
            new NolandShopLine("NolandFishFoodSpecial", 25),
        };
    }
}
