using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;

namespace FantasyMerchant.UI
{
    /// <summary>Display helpers for <see cref="EquipmentPanel"/> (§HS9 wardrobe equip).</summary>
    public static class EquipmentPanelUiRules
    {
        public static string FormatItemWithTier(string itemId, int upgradeTier = -1)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return string.Empty;
            }

            string name = ItemDetailPanelDisplayResolver.ResolveTitle(itemId);
            int tier = upgradeTier >= 0
                ? upgradeTier
                : EquipmentUpgradeTierStore.GetTier(itemId);
            return EquipmentUpgradeRules.FormatDisplayName(name, tier);
        }

        public static string FormatBonusLine(string itemId)
        {
            string ring = FantasyMerchant.Hero.HeroStatsAndRingsRules.DescribeRing(itemId);
            if (!string.IsNullOrEmpty(ring))
            {
                return ring;
            }

            if (!EquipmentDefenseDamageBridge.TryGetBonuses(itemId, out int baseAtk, out int baseDef))
            {
                return "no bonus";
            }

            int tier = EquipmentUpgradeTierStore.GetTier(itemId);
            int atk = EquipmentUpgradeRules.ComputeAttackBonus(baseAtk, tier);
            int def = EquipmentUpgradeRules.ComputeDefenseBonus(baseDef, tier);
            if (atk > 0 && def > 0)
            {
                return $"ATK +{atk}, DEF +{def}";
            }

            if (atk > 0)
            {
                return $"ATK +{atk}";
            }

            if (def > 0)
            {
                return $"DEF +{def}";
            }

            return "no bonus";
        }
    }
}
