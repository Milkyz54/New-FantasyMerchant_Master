using System;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// §A-1: central farm-tool API — RMB equip (via existing bridge) and LMB world-action dispatch rules.
    /// Does not replace gather/water/till systems; routes callers through one facade without touching frozen inventory.
    /// </summary>
    public static class FarmToolSystem
    {
        public static bool TryEquipFromHeroBag(string itemId) =>
            ActiveFarmToolEquipBridge.TryEquipFromHeroBag(itemId);

        public static bool Unequip() => ActiveFarmToolEquipBridge.Unequip();

        public static string ResolveEquippedToolId() =>
            ActiveFarmToolEquipBridge.ResolveEquippedToolId();

        public static bool TryGetEquippedSubType(out FarmToolSubType subType)
        {
            subType = FarmToolSubType.None;
            string id = ResolveEquippedToolId();
            if (string.IsNullOrWhiteSpace(id))
            {
                return false;
            }

            return ItemTypeRules.TryGetFarmToolSubType(id, out subType);
        }

        /// <summary>False when no tool, or when FishingRod is equipped (lake fishing uses [F]).</summary>
        public static bool CanDispatchLmbWorldAction()
        {
            if (!TryGetEquippedSubType(out FarmToolSubType subType))
            {
                return false;
            }

            return FarmToolSystemDispatchRules.CanDispatchLmbForSubType(subType);
        }

        public static bool IsEquippedTool(string requiredToolId)
        {
            if (string.IsNullOrWhiteSpace(requiredToolId))
            {
                return false;
            }

            string equipped = ResolveEquippedToolId();
            return !string.IsNullOrWhiteSpace(equipped)
                && string.Equals(equipped.Trim(), requiredToolId.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        public static FarmGatherOutcome ResolveEquippedGatherOutcome(string requiredToolId)
        {
            string equipped = ResolveEquippedToolId();
            int owned = string.IsNullOrWhiteSpace(equipped) ? 0 : FarmPlotHeroBagBridge.CountItem(equipped);
            int durability = string.IsNullOrWhiteSpace(requiredToolId)
                ? 0
                : EquipmentDurabilityStore.GetCurrent(requiredToolId);
            return FarmGatherRules.ResolveEquippedOutcome(equipped, requiredToolId, owned, durability);
        }
    }
}
