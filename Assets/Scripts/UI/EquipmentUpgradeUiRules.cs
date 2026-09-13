using FantasyMerchant.Equipment;
using FantasyMerchant.Economy;

namespace FantasyMerchant.UI
{
    /// <summary>Display helpers for equipment upgrade panel (§HS9).</summary>
    public static class EquipmentUpgradeUiRules
    {
        public static string FormatItemLine(string itemId, int tier)
        {
            string name = ItemDetailPanelDisplayResolver.ResolveTitle(itemId);
            return EquipmentUpgradeRules.FormatDisplayName(name, tier);
        }

        public static string FormatStatPreview(string itemId, int tier)
        {
            EquipmentSystem equip = EquipmentSystem.Instance;
            if (equip == null || !equip.TryGetBonuses(itemId, out int baseAtk, out int baseDef))
            {
                return string.Empty;
            }

            int atk = EquipmentUpgradeRules.ComputeAttackBonus(baseAtk, tier);
            int def = EquipmentUpgradeRules.ComputeDefenseBonus(baseDef, tier);
            return "ATK " + atk + " · DEF " + def;
        }

        public static string FormatUpgradeButtonLabel(int currentTier)
        {
            if (!EquipmentUpgradeRules.CanUpgrade(currentTier))
            {
                return "Max tier reached";
            }

            int cost = EquipmentUpgradeRules.GetUpgradeCostGold(currentTier);
            return "Upgrade (+" + (currentTier + 1) + ") — " + cost + " G";
        }
    }
}
