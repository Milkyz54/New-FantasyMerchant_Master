using FantasyMerchant.Inventory;

namespace FantasyMerchant.Utilities
{
    /// <summary>Consume MikChang blueprint tokens from active hero bag (§HS6c).</summary>
    public static class UtilityBlueprintHeroBagConsumeBridge
    {
        public static bool TryConsumeFromActiveHero(string buildingCode)
        {
            if (string.IsNullOrWhiteSpace(buildingCode))
            {
                return false;
            }

            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv == null)
            {
                return false;
            }

            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            string id = buildingCode.Trim();
            if (heroInv.CountItem(heroId, id) < 1)
            {
                return false;
            }

            return heroInv.TryRemoveItem(heroId, id, 1);
        }
    }
}
