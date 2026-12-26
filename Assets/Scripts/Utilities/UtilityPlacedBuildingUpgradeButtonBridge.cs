using FantasyMerchant.Economy;

namespace FantasyMerchant.Utilities
{
    public readonly struct UtilityUpgradeButtonState
    {
        public readonly bool Interactable;
        public readonly string Label;

        public UtilityUpgradeButtonState(bool interactable, string label)
        {
            Interactable = interactable;
            Label = label ?? "Upgrade";
        }
    }

    /// <summary>Upgrade button label + interactable (phase, gold, materials).</summary>
    public static class UtilityPlacedBuildingUpgradeButtonBridge
    {
        public static UtilityUpgradeButtonState Resolve(UtilityService service)
        {
            if (service == null || !service.IsBuilt)
            {
                return new UtilityUpgradeButtonState(false, "Upgrade");
            }

            UtilityUaPhaseSyncBridge.SyncFromBuiltRegistry();

            UtilityTierEntry next = service.GetNextTierEntry();
            if (next == null)
            {
                return new UtilityUpgradeButtonState(false, "Max tier");
            }

            if (!service.CanUpgradeTier(out string blockReason))
            {
                string locked = string.IsNullOrWhiteSpace(blockReason) ? "Locked" : blockReason;
                return new UtilityUpgradeButtonState(false, locked);
            }

            LedgerSystem ledger = MikChangShopLedgerBridge.ResolveLedger();
            int gold = ledger != null ? ledger.Gold : 0;
            int cost = next.buildOrUpgradeCostGold;
            if (gold < cost)
            {
                return new UtilityUpgradeButtonState(false, $"Need {cost}G");
            }

            if (!HasUpgradeMaterials(next))
            {
                return new UtilityUpgradeButtonState(
                    false,
                    $"Need {ItemDatabase.GetItemDisplayName(next.materialItemId)} x{next.materialCount}");
            }

            return new UtilityUpgradeButtonState(true, $"Upgrade Tier {next.tier} ({cost}G)");
        }

        public static bool TryExecuteUpgrade(UtilityService service)
        {
            UtilityUpgradeButtonState state = Resolve(service);
            if (!state.Interactable || service == null)
            {
                return false;
            }

            LedgerSystem ledger = MikChangShopLedgerBridge.ResolveLedger();
            if (ledger == null || !service.TryUpgradeTier(ledger, out _))
            {
                return false;
            }

            UtilityPlacedBuildingSaveBridge.CaptureAndSave();
            UtilitiesManager.NotifyServiceChanged(service);
            return true;
        }

        private static bool HasUpgradeMaterials(UtilityTierEntry next)
        {
            if (next == null || string.IsNullOrWhiteSpace(next.materialItemId) || next.materialCount < 1)
            {
                return true;
            }

            InventorySystem inv = MikChangShopInventoryBridge.ResolveInventory();
            return inv != null && inv.GetCount(next.materialItemId.Trim()) >= next.materialCount;
        }
    }
}
