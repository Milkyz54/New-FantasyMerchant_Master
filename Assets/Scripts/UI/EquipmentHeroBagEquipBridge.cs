using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Equip / unequip using active hero bag (I) — §HS9 Q panel.</summary>
    public static class EquipmentHeroBagEquipBridge
    {
        public static bool TryEquipFromHeroBag(string itemId, int upgradeTier, out string message)
        {
            message = string.Empty;
            if (string.IsNullOrWhiteSpace(itemId))
            {
                message = "No item selected.";
                return false;
            }

            string id = itemId.Trim();
            int tier = HeroInventoryGearTierStackRules.NormalizeTier(id, upgradeTier);
            EquipmentSystemRuntimeEnsureBridge.EnsureEquipDataLoaded();
            EquipmentSystem eq = EquipmentSystem.Instance;
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            if (eq == null || hero == null || InventorySystem.Instance == null)
            {
                message = "Equipment or hero bag unavailable.";
                return false;
            }

            if (!eq.IsEquippable(id))
            {
                message = "Not equippable — craft weapon/armor (H) first.";
                return false;
            }

            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            if (!eq.TryGetSlotForItem(id, out EquipmentSlot slot))
            {
                message = "Item is not registered as weapon/armor in ItemDB.";
                return false;
            }

            string previous = eq.GetEquippedItemId(slot);
            if (!string.IsNullOrWhiteSpace(previous))
            {
                string prevId = previous.Trim();
                int prevTier = EquipmentUpgradeTierStore.GetTier(prevId);
                if (!hero.TryAddItem(heroId, prevId, 1, prevTier))
                {
                    message = "Hero bag full — make room to swap equipped gear.";
                    return false;
                }

                eq.ReleaseEquippedSlot(slot);
            }

            if (!hero.TryRemoveItem(heroId, id, 1, tier))
            {
                message = "Not in hero bag (I) — craft (H) or withdraw from home wardrobe.";
                return false;
            }

            if (!EquipmentEquipMerchantStagingBridge.TryStageOne(id, out message))
            {
                hero.TryAddItem(heroId, id, 1, tier);
                return false;
            }

            if (!eq.Equip(id))
            {
                EquipmentEquipMerchantStagingBridge.ClearStagedOne(id);
                hero.TryAddItem(heroId, id, 1, tier);
                message = "Could not equip — check merchant inventory (ItemDB slot: " + slot + ").";
                return false;
            }

            EquipmentUpgradeTierStore.SetTier(id, tier);
            EquipmentUpgradeCombatBonusBridge.SyncEquippedTierBonuses();
            EquipmentEquipUiRefreshBridge.RefreshOpenPanels();
            message = "Equipped " + EquipmentUpgradeRules.FormatDisplayName(
                ItemDatabase.GetItemDisplayName(id), tier) + ".";
            return true;
        }

        public static bool TryUnequipToHeroBag(EquipmentSlot slot, out string message)
        {
            message = string.Empty;
            EquipmentSystem eq = EquipmentSystem.Instance;
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            InventorySystem merchant = InventorySystem.Instance;
            if (eq == null || hero == null || merchant == null)
            {
                message = "Equipment or hero bag unavailable.";
                return false;
            }

            string equipped = eq.GetEquippedItemId(slot);
            if (string.IsNullOrWhiteSpace(equipped))
            {
                message = $"{slot} slot is empty.";
                return false;
            }

            string id = equipped.Trim();
            int returnTier = EquipmentUpgradeTierStore.GetTier(id);
            if (!eq.ReleaseEquippedSlot(slot))
            {
                message = "Could not unequip.";
                return false;
            }

            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            if (!hero.TryAddItem(heroId, id, 1, returnTier))
            {
                if (!EquipmentEquipMerchantStagingBridge.TryStageOne(id, out _))
                {
                    message = "Hero bag full.";
                    return false;
                }

                if (!eq.Equip(id))
                {
                    EquipmentEquipMerchantStagingBridge.ClearStagedOne(id);
                    message = "Hero bag full — could not restore equipped item.";
                    return false;
                }

                message = "Hero bag full — item re-equipped.";
                return false;
            }

            EquipmentEquipMerchantStagingBridge.ClearStagedOne(id);

            EquipmentUpgradeCombatBonusBridge.SyncEquippedTierBonuses();
            EquipmentEquipUiRefreshBridge.RefreshOpenPanels();
            message = "Unequipped → hero bag (I).";
            return true;
        }

    }
}
