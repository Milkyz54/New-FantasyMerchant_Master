using FantasyMerchant.Equipment;

namespace FantasyMerchant.Inventory
{
    /// <summary>Maps legacy global tier store onto single-stack gear slots after load (§HS9b).</summary>
    public static class HeroInventorySaveTierLegacyBridge
    {
        public static void ApplyLegacyGlobalTiersToBag(HeroItemSlot[] bag)
        {
            if (bag == null)
            {
                return;
            }

            for (int i = 0; i < bag.Length; i++)
            {
                if (bag[i].IsEmpty || !HeroInventoryGearTierStackRules.UsesPerTierStacks(bag[i].itemId))
                {
                    continue;
                }

                if (bag[i].upgradeTier > 0)
                {
                    continue;
                }

                int globalTier = EquipmentUpgradeTierStore.GetTier(bag[i].itemId);
                if (globalTier <= 0)
                {
                    continue;
                }

                if (CountStacksForItem(bag, bag[i].itemId) == 1)
                {
                    bag[i].upgradeTier = globalTier;
                }
            }
        }

        private static int CountStacksForItem(HeroItemSlot[] bag, string itemId)
        {
            int count = 0;
            for (int i = 0; i < bag.Length; i++)
            {
                if (!bag[i].IsEmpty &&
                    string.Equals(bag[i].itemId, itemId, System.StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                }
            }

            return count;
        }
    }
}
