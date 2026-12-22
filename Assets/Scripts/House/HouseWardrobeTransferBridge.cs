using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>Deposit / withdraw between hero bag and home wardrobe (§HS9).</summary>
    public static class HouseWardrobeTransferBridge
    {
        public static bool TryDepositFromHeroBag(string itemId, int upgradeTier, out string message)
        {
            message = string.Empty;
            if (string.IsNullOrWhiteSpace(itemId) || !WardrobeRules.CanAccept(itemId))
            {
                message = "Only weapons and armor can be stored in the wardrobe.";
                return false;
            }

            HeroInventorySystem hero = HeroInventorySystem.Instance;
            WardrobeSystem wardrobe = WardrobeSystem.Instance;
            if (hero == null || wardrobe == null)
            {
                message = "Hero bag or wardrobe unavailable.";
                return false;
            }

            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            string id = itemId.Trim();
            int tier = HeroInventoryGearTierStackRules.NormalizeTier(id, upgradeTier);
            if (hero.CountItem(heroId, id) < 1 || !hero.TryRemoveItem(heroId, id, 1, tier))
            {
                message = "Not in hero bag (I).";
                return false;
            }

            if (!wardrobe.TryDeposit(id, 1, tier))
            {
                hero.TryAddItem(heroId, id, 1, tier);
                message = "Home wardrobe full.";
                return false;
            }

            message = "Deposited to home wardrobe.";
            FantasyMerchant.Equipment.EquipmentDurabilityStore.TransferWardrobe(id, true, false);
            return true;
        }

        public static bool TryWithdrawToHeroBag(string itemId, int upgradeTier, out string message)
        {
            message = string.Empty;
            if (string.IsNullOrWhiteSpace(itemId))
            {
                message = "No item selected.";
                return false;
            }

            HeroInventorySystem hero = HeroInventorySystem.Instance;
            WardrobeSystem wardrobe = WardrobeSystem.Instance;
            if (hero == null || wardrobe == null)
            {
                message = "Hero bag or wardrobe unavailable.";
                return false;
            }

            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            string id = itemId.Trim();
            int tier = HeroInventoryGearTierStackRules.NormalizeTier(id, upgradeTier);
            if (!wardrobe.TryWithdraw(id, 1, tier))
            {
                message = "Not in home wardrobe.";
                return false;
            }

            if (!hero.TryAddItem(heroId, id, 1, tier))
            {
                wardrobe.TryDeposit(id, 1, tier);
                message = "Hero bag full (I).";
                return false;
            }

            message = "Moved to hero bag (I).";
            FantasyMerchant.Equipment.EquipmentDurabilityStore.TransferWardrobe(id, false, false);
            return true;
        }
    }
}
