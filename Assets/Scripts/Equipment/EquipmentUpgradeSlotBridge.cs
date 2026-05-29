using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.Equipment
{
    /// <summary>Refine one gear piece from a specific tier stack (§HS9b).</summary>
    public static class EquipmentUpgradeSlotBridge
    {
        public static bool TryUpgradeOneFromStack(string itemId, int sourceTier, out string message)
        {
            message = string.Empty;
            if (string.IsNullOrWhiteSpace(itemId))
            {
                message = "No item selected.";
                return false;
            }

            string id = itemId.Trim();
            int tier = HeroInventoryGearTierStackRules.NormalizeTier(id, sourceTier);
            if (!EquipmentUpgradeRules.CanUpgrade(tier))
            {
                message = "Already at max upgrade tier.";
                return false;
            }

            if (!TryRemoveOneFromSources(id, tier))
            {
                message = "Keep the item in hero bag (I) or home wardrobe.";
                return false;
            }

            int cost = EquipmentUpgradeRules.GetUpgradeCostGold(id, tier);
            LedgerSystem ledger = LedgerSystem.Instance ??
                Object.FindAnyObjectByType<LedgerSystem>();
            if (ledger == null)
            {
                TryRefundOneToSources(id, tier);
                message = "Ledger unavailable.";
                return false;
            }

            if (!ledger.TryRecordExpense("equipment_upgrade", cost))
            {
                TryRefundOneToSources(id, tier);
                message = "Not enough gold.";
                return false;
            }

            int newTier = tier + 1;
            if (EquipmentUpgradeDataV13Rules.IsRiskTier(tier)
                && Random.value > EquipmentUpgradeDataV13Rules.GetSuccessRate(tier))
            {
                newTier = EquipmentUpgradeDataV13Rules.GetTierAfterFailure(tier);
            }

            if (!TryAddOneToSources(id, newTier))
            {
                ledger.RecordIncome("equipment_upgrade_refund", cost);
                TryRefundOneToSources(id, tier);
                message = "Hero bag or wardrobe full.";
                return false;
            }

            EquipmentSystem eq = EquipmentSystem.Instance;
            if (eq != null)
            {
                string weapon = eq.EquippedWeaponId;
                string armor = eq.EquippedArmorId;
                if ((!string.IsNullOrWhiteSpace(weapon) &&
                     string.Equals(weapon, id, System.StringComparison.OrdinalIgnoreCase) &&
                     EquipmentUpgradeTierStore.GetTier(id) == tier) ||
                    (!string.IsNullOrWhiteSpace(armor) &&
                     string.Equals(armor, id, System.StringComparison.OrdinalIgnoreCase) &&
                     EquipmentUpgradeTierStore.GetTier(id) == tier))
                {
                    EquipmentUpgradeTierStore.SetTier(id, newTier);
                    EquipmentUpgradeCombatBonusBridge.SyncEquippedTierBonuses();
                }
            }

            EquipmentUpgradeSaveBridge.CaptureAndSave();
            message = newTier == tier + 1
                ? "Upgraded to +" + newTier + "."
                : "Upgrade failed — regressed to +" + newTier + ".";
            return true;
        }

        private static bool TryRemoveOneFromSources(string itemId, int tier)
        {
            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            if (hero != null && hero.TryRemoveItem(heroId, itemId, 1, tier))
            {
                return true;
            }

            WardrobeSystem wardrobe = WardrobeSystem.Instance;
            return wardrobe != null && wardrobe.TryWithdraw(itemId, 1, tier);
        }

        private static bool TryAddOneToSources(string itemId, int tier)
        {
            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            HeroInventorySystem hero = HeroInventorySystem.Instance;
            if (hero != null && hero.TryAddItem(heroId, itemId, 1, tier))
            {
                return true;
            }

            WardrobeSystem wardrobe = WardrobeSystem.Instance;
            return wardrobe != null && wardrobe.TryDeposit(itemId, 1, tier);
        }

        private static void TryRefundOneToSources(string itemId, int tier)
        {
            TryAddOneToSources(itemId, tier);
        }
    }
}
