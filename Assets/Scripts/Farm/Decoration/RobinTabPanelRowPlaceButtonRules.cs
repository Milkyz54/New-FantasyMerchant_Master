namespace FantasyMerchant.Farm
{
    public static class RobinTabPanelRowPlaceButtonRules
    {
        public static string ResolveButtonLabel(bool isHouseFurniture, bool canPlaceNow) =>
            canPlaceNow ? "Place" : isHouseFurniture ? "View" : "Place";

        public static bool CanPlaceNow(bool isHouseFurniture) =>
            isHouseFurniture
                ? RobinTabPanelCategoryRules.CanPlaceCategoryNow(RobinTabPanelCategoryRules.Category.HouseInterior)
                : !FarmDecorationPanelHouseInteriorScopeRules.IsInsideHouseInterior();
    }
}
