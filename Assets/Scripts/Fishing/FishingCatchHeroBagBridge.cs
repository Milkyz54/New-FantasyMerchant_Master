using FantasyMerchant.Farm;
using FantasyMerchant.Inventory;

namespace FantasyMerchant.Fishing
{
    /// <summary>Grants caught fish/shell to active hero bag (§HS6c).</summary>
    public static class FishingCatchHeroBagBridge
    {
        public static bool TryStoreAndAwardExperience(string itemId)
        {
            if (!TryGrantToActiveHero(itemId)) return false;
            FantasyMerchant.Hero.FishingSkillExpBridge.NotifyFishCaught(itemId);
            return true;
        }

        public static bool TryGrantToActiveHero(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv == null)
            {
                return false;
            }

            return heroInv.TryAddItem(
                FarmPlotHeroBagBridge.ResolveActiveHeroId(),
                itemId.Trim(),
                1);
        }
    }
}
