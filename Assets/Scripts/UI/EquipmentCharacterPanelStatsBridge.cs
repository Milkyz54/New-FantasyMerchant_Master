using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;

namespace FantasyMerchant.UI
{
    /// <summary>ATK/DEF summary lines for <see cref="EquipmentCharacterPanel"/>.</summary>
    public static class EquipmentCharacterPanelStatsBridge
    {
        public static string BuildSummaryBlock()
        {
            EquipmentSystem eq = EquipmentSystem.Instance;
            if (eq == null)
            {
                return "ATK —\nDEF —";
            }

            int atk = SumAttack(eq);
            int def = EquipmentDefenseDamageBridge.GetWornDefense();
            return $"ATK {atk}   DEF {def}";
        }

        private static int SumAttack(EquipmentSystem eq)
        {
            int atk = 0;
            int def = 0;
            AddBonuses(eq, eq.EquippedWeaponId, ref atk, ref def);
            AddBonuses(eq, eq.EquippedArmorId, ref atk, ref def);
            return atk;
        }

        private static void AddBonuses(EquipmentSystem eq, string itemId, ref int atk, ref int def)
        {
            if (eq == null || string.IsNullOrWhiteSpace(itemId) || EquipmentBrokenGearRules.IsBroken(itemId))
            {
                return;
            }

            if (!eq.TryGetBonuses(itemId, out int baseAtk, out int baseDef))
            {
                return;
            }

            int tier = EquipmentUpgradeTierStore.GetTier(itemId);
            atk += EquipmentUpgradeRules.ComputeAttackBonus(baseAtk, tier);
            def += EquipmentUpgradeRules.ComputeDefenseBonus(baseDef, tier);
        }

    }
}
