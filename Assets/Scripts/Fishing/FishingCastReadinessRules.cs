using FantasyMerchant.Equipment;
using FantasyMerchant.Farm;

namespace FantasyMerchant.Fishing
{
    /// <summary>B-8a: rod + bait readiness before lake cast (no consume).</summary>
    public static class FishingCastReadinessRules
    {
        public static bool TryValidateEquippedRod(string equippedToolId, out string blockMessage)
        {
            blockMessage = string.Empty;
            if (!FishingRodToolRules.IsFishingRodEquipped(equippedToolId))
            {
                blockMessage = "Equip a Fishing Rod first (right-click it in bag)";
                return false;
            }

            int owned = FarmPlotHeroBagBridge.CountItem(equippedToolId);
            int durability = EquipmentDurabilityStore.GetCurrent(equippedToolId);
            FarmGatherOutcome outcome = FarmGatherRules.ResolveEquippedOutcome(
                equippedToolId,
                equippedToolId,
                owned,
                durability);
            if (outcome == FarmGatherOutcome.ToolBroken)
            {
                blockMessage = "Fishing rod is broken — repair it";
                return false;
            }

            return true;
        }
    }
}
