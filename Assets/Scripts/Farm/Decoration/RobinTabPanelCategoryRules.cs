using FantasyMerchant.House;

namespace FantasyMerchant.Farm
{
    /// <summary>§D-4 — Tab panel categories (farm outdoor vs house interior).</summary>
    public static class RobinTabPanelCategoryRules
    {
        public enum Category
        {
            FarmOutdoor = 0,
            HouseInterior = 1
        }

        public static Category ResolveDefaultCategory()
        {
            return FarmDecorationPanelHouseInteriorScopeRules.IsInsideHouseInterior()
                ? Category.HouseInterior
                : Category.FarmOutdoor;
        }

        public static string GetDisplayName(Category category) =>
            category == Category.HouseInterior ? "House" : "Farm";

        public static bool MatchesCandidate(
            FarmDecorationPanelCandidateRules.DecorationCandidate candidate,
            Category category)
        {
            RobinTabInventoryCatalogRules.EntryKind kind = candidate.Kind;
            return category == Category.HouseInterior
                ? kind == RobinTabInventoryCatalogRules.EntryKind.HouseFurniture
                : kind == RobinTabInventoryCatalogRules.EntryKind.FarmOutdoor;
        }

        public static bool CanPlaceCategoryNow(Category category) =>
            category == Category.FarmOutdoor
                ? !FarmDecorationPanelHouseInteriorScopeRules.IsInsideHouseInterior()
                : FarmDecorationPanelHouseInteriorScopeRules.IsInsideHouseInterior()
                    && HouseInteriorManager.Instance != null
                    && HouseInteriorManager.Instance.IsInsideHouse;
    }
}
