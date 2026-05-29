using FantasyMerchant.Hero;

namespace FantasyMerchant.Inventory
{
    /// <summary>Non-mutating hero bag capacity checks (§FC-B).</summary>
    public static class HeroInventoryBagSpaceRules
    {
        public static bool CanFit(string heroId, string itemId, int quantity)
        {
            if (string.IsNullOrWhiteSpace(heroId) || quantity <= 0 ||
                !HeroInventoryRules.CanAcceptInHeroBag(itemId))
            {
                return false;
            }

            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv == null)
            {
                return false;
            }

            string id = itemId.Trim();
            int tier = HeroInventoryGearTierStackRules.NormalizeTier(id, 0);
            var bag = heroInv.GetBagReadOnly(heroId.Trim());
            if (bag == null || bag.Count == 0)
            {
                return false;
            }

            for (int i = 0; i < bag.Count; i++)
            {
                if (HeroInventoryGearTierStackRules.SlotsMatchForStack(bag[i], id, tier))
                {
                    return true;
                }
            }

            for (int i = 0; i < bag.Count; i++)
            {
                if (bag[i].IsEmpty)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
