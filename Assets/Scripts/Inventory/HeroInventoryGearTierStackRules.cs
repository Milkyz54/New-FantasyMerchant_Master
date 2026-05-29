using FantasyMerchant.Equipment;

namespace FantasyMerchant.Inventory
{
    /// <summary>Hero bag / wardrobe stacking: gear splits by upgrade tier; other items stack by id only (§HS9b).</summary>
    public static class HeroInventoryGearTierStackRules
    {
        public static bool UsesPerTierStacks(string itemId)
        {
            return WardrobeRules.CanAccept(itemId);
        }

        public static int NormalizeTier(string itemId, int upgradeTier)
        {
            if (!UsesPerTierStacks(itemId))
            {
                return 0;
            }

            return System.Math.Max(0, System.Math.Min(upgradeTier, EquipmentUpgradeRules.GetMaxTier()));
        }

        public static bool SlotsMatchForStack(in HeroItemSlot slot, string itemId, int upgradeTier)
        {
            if (slot.IsEmpty || string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            if (!string.Equals(slot.itemId, itemId.Trim(), System.StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (!UsesPerTierStacks(itemId))
            {
                return true;
            }

            return slot.upgradeTier == NormalizeTier(itemId, upgradeTier);
        }

        public static int GetSlotTier(in HeroItemSlot slot)
        {
            if (slot.IsEmpty)
            {
                return 0;
            }

            return NormalizeTier(slot.itemId, slot.upgradeTier);
        }
    }
}
