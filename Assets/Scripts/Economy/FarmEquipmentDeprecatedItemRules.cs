using System;

namespace FantasyMerchant.Economy
{
    /// <summary>[5a] §FE-8 deprecated farm equipment ids and save migration targets.</summary>
    public static class FarmEquipmentDeprecatedItemRules
    {
        public const string DeprecatedAutoWateringCanId = "AutoWateringCan";
        public const string AutoWateringCanReplacementId = FarmToolItemDbRules.WateringCanCommonId;

        public static bool IsDeprecatedAutoWateringCan(string itemId)
        {
            return !string.IsNullOrWhiteSpace(itemId)
                && string.Equals(itemId.Trim(), DeprecatedAutoWateringCanId, StringComparison.OrdinalIgnoreCase);
        }

        public static bool TryGetMigratedItemId(string itemId, out string migratedId)
        {
            if (IsDeprecatedAutoWateringCan(itemId))
            {
                migratedId = AutoWateringCanReplacementId;
                return true;
            }

            migratedId = null;
            return false;
        }
    }
}
