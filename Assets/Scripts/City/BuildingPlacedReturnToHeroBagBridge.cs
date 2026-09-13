using FantasyMerchant.Inventory;

namespace FantasyMerchant.City
{
    /// <summary>Picked-up placed building tokens → active hero bag (HS6c).</summary>
    public static class BuildingPlacedReturnToHeroBagBridge
    {
        public static bool CanFitInActiveHeroBag(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return false;
            }

            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            return HeroInventoryBagSpaceRules.CanFit(heroId, buildingId.Trim(), 1);
        }

        public static bool TryGrantReturnedBuilding(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return false;
            }

            return HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero(buildingId.Trim(), 1);
        }
    }
}
