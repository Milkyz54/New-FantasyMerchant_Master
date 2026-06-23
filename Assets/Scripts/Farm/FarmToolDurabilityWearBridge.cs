using System;
using FantasyMerchant.Equipment;
using FantasyMerchant.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>§A-5: farm-tool wear + refresh Hand slot bar when the equipped tool is worn.</summary>
    public static class FarmToolDurabilityWearBridge
    {
        public static void ApplyWear(string itemId, int damageAmount)
        {
            if (damageAmount <= 0 || string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            string trimmed = itemId.Trim();
            bool refreshHandSlot = ShouldRefreshHandSlot(trimmed);
            EquipmentDurabilityStore.ApplyWear(trimmed, damageAmount);

            if (refreshHandSlot)
            {
                HeroActiveInventoryPanel.Instance?.RefreshIfOpen();
            }
        }

        public static bool ShouldRefreshHandSlot(string wornItemId)
        {
            string equipped = FarmToolSystem.ResolveEquippedToolId();
            return !string.IsNullOrWhiteSpace(equipped)
                && string.Equals(equipped.Trim(), wornItemId?.Trim(), StringComparison.OrdinalIgnoreCase);
        }
    }
}
