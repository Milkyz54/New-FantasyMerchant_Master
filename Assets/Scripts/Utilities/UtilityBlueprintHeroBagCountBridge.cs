using FantasyMerchant.Inventory;

namespace FantasyMerchant.Utilities
{
    /// <summary>§U2 — MikChang blueprint tokens live in active hero bag (not legacy <see cref="InventorySystem"/>).</summary>
    public static class UtilityBlueprintHeroBagCountBridge
    {
        public static int CountInActiveHero(string buildingCode)
        {
            if (string.IsNullOrWhiteSpace(buildingCode))
            {
                return 0;
            }

            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv == null)
            {
                return 0;
            }

            return heroInv.CountItem(
                HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId(),
                buildingCode.Trim());
        }

        public static bool HasTokenInActiveHero(string buildingCode) =>
            CountInActiveHero(buildingCode) > 0;
    }
}
