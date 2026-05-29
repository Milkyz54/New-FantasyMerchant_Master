using FantasyMerchant.Inventory;
using System;

namespace FantasyMerchant.Equipment
{
    /// <summary>Upgrade source: hero bag (I) or home wardrobe storage (§HS9).</summary>
    public static class EquipmentUpgradeItemResolveBridge
    {
        public static bool HasItemForUpgrade(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            string id = itemId.Trim();
            if (CountInHeroBag(id) > 0)
            {
                return true;
            }

            return HasInWardrobe(id);
        }

        private static int CountInHeroBag(string itemId)
        {
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            if (hero == null)
            {
                return 0;
            }

            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            return hero.CountItem(heroId, itemId);
        }

        private static bool HasInWardrobe(string itemId)
        {
            WardrobeSystem wardrobe = WardrobeSystem.Instance;
            if (wardrobe == null)
            {
                return false;
            }

            var slots = wardrobe.GetSlotsReadOnly();
            for (int i = 0; i < slots.Count; i++)
            {
                if (slots[i].IsEmpty)
                {
                    continue;
                }

                if (string.Equals(slots[i].itemId, itemId, StringComparison.OrdinalIgnoreCase) && slots[i].quantity > 0)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
