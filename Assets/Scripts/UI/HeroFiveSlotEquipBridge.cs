using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Inventory;

namespace FantasyMerchant.UI
{
    /// <summary>Equip head / ring slots and hero-lock weapons (WeaponCraft v1.3).</summary>
    public static class HeroFiveSlotEquipBridge
    {
        public static bool TryEquipFromHeroBag(string itemId, int upgradeTier, out string message)
        {
            message = string.Empty;
            if (!WeaponCraftByHeroRules.TryResolveFiveSlotKind(itemId, out EquipmentFiveSlotKind slot))
            {
                message = "Not a five-slot item.";
                return false;
            }

            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            if (!WeaponCraftByHeroRules.CanHeroEquip(itemId, heroId))
            {
                message = "This gear is locked to another hero.";
                return false;
            }

            if (slot == EquipmentFiveSlotKind.Weapon || slot == EquipmentFiveSlotKind.Body)
            {
                return EquipmentHeroBagEquipBridge.TryEquipFromHeroBag(itemId, upgradeTier, out message);
            }

            return TryEquipExtendedSlot(itemId, upgradeTier, slot, heroId, out message);
        }

        public static bool TryUnequip(EquipmentFiveSlotKind slot, out string message)
        {
            message = string.Empty;
            if (slot == EquipmentFiveSlotKind.Weapon)
            {
                return EquipmentHeroBagEquipBridge.TryUnequipToHeroBag(EquipmentSlot.Weapon, out message);
            }

            if (slot == EquipmentFiveSlotKind.Body)
            {
                return EquipmentHeroBagEquipBridge.TryUnequipToHeroBag(EquipmentSlot.Armor, out message);
            }

            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            string equipped = HeroFiveSlotEquipmentStore.GetEquipped(heroId, slot);
            if (string.IsNullOrWhiteSpace(equipped))
            {
                message = FormatSlotLabel(slot) + " slot is empty.";
                return false;
            }

            string id = equipped.Trim();
            int tier = EquipmentUpgradeTierStore.GetTier(id);
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            if (hero == null || !hero.TryAddItem(heroId, id, 1, tier))
            {
                message = "Hero bag full — cannot unequip.";
                return false;
            }

            HeroFiveSlotEquipmentStore.ClearSlot(heroId, slot);
            EquipmentEquipUiRefreshBridge.RefreshOpenPanels();
            message = "Unequipped → hero bag (I).";
            return true;
        }

        private static bool TryEquipExtendedSlot(
            string itemId,
            int upgradeTier,
            EquipmentFiveSlotKind slot,
            string heroId,
            out string message)
        {
            message = string.Empty;
            int tier = HeroInventoryGearTierStackRules.NormalizeTier(itemId, upgradeTier);
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            if (hero == null)
            {
                message = "Hero bag unavailable.";
                return false;
            }

            EquipmentFiveSlotKind target = slot;
            if (slot == EquipmentFiveSlotKind.RingLeft)
            {
                string left = HeroFiveSlotEquipmentStore.GetEquipped(heroId, EquipmentFiveSlotKind.RingLeft);
                string right = HeroFiveSlotEquipmentStore.GetEquipped(heroId, EquipmentFiveSlotKind.RingRight);
                if (!string.IsNullOrWhiteSpace(left) && string.IsNullOrWhiteSpace(right))
                {
                    target = EquipmentFiveSlotKind.RingRight;
                }
            }

            string previous = HeroFiveSlotEquipmentStore.GetEquipped(heroId, target);
            if (!string.IsNullOrWhiteSpace(previous))
            {
                string prevId = previous.Trim();
                int prevTier = EquipmentUpgradeTierStore.GetTier(prevId);
                if (!hero.TryAddItem(heroId, prevId, 1, prevTier))
                {
                    message = "Hero bag full — make room to swap.";
                    return false;
                }
            }

            if (!hero.TryRemoveItem(heroId, itemId, 1, tier))
            {
                message = "Not in hero bag (I).";
                return false;
            }

            HeroFiveSlotEquipmentStore.SetEquipped(heroId, target, itemId);
            EquipmentUpgradeTierStore.SetTier(itemId, tier);
            EquipmentEquipUiRefreshBridge.RefreshOpenPanels();
            message = "Equipped " + EquipmentCharacterPanelEnglishBridge.FormatItemWithTier(itemId, tier) + ".";
            return true;
        }

        private static string FormatSlotLabel(EquipmentFiveSlotKind slot)
        {
            switch (slot)
            {
                case EquipmentFiveSlotKind.Body:
                    return "Body";
                case EquipmentFiveSlotKind.Head:
                    return "Head";
                case EquipmentFiveSlotKind.RingLeft:
                    return "Ring L";
                case EquipmentFiveSlotKind.RingRight:
                    return "Ring R";
                default:
                    return "Weapon";
            }
        }
    }
}
