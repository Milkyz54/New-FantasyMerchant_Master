namespace FantasyMerchant.UI
{
    /// <summary>Decorate House button — in-house vs shop-owned preview.</summary>
    public static class DecorationShopDecorateHouseClickRules
    {
        public const string OwnedHousePreviewHint =
            "Owned house furniture — enter your house to place (Tab → House).";

        public const string EnterHouseToPlaceHint =
            "Enter your house first, then Tab → House to place furniture.";

        public static bool CanEnterInHouseDecorationMode(
            FantasyMerchant.House.HouseInteriorManager houseInterior)
        {
            return houseInterior != null && houseInterior.IsInsideHouse;
        }
    }
}
