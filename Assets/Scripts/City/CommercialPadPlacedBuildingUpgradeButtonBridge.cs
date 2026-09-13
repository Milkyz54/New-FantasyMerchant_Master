using FantasyMerchant.Economy;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.City
{
    public readonly struct CommercialUpgradeButtonState
    {
        public readonly bool Interactable;
        public readonly string Label;

        public CommercialUpgradeButtonState(bool interactable, string label)
        {
            Interactable = interactable;
            Label = label ?? "Upgrade";
        }
    }

    public static class CommercialPadPlacedBuildingUpgradeButtonBridge
    {
        public static CommercialUpgradeButtonState Resolve(string buildingId, string instanceGuid)
        {
            if (string.IsNullOrWhiteSpace(buildingId) || string.IsNullOrWhiteSpace(instanceGuid))
            {
                return new CommercialUpgradeButtonState(false, "Upgrade");
            }

            BuildingDataCatalog.EnsureLoaded();
            BuildingUpgradeRootJson upgrades = BuildingDataCatalog.Upgrades;
            if (upgrades?.rows == null)
            {
                return new CommercialUpgradeButtonState(false, "No upgrade");
            }

            string id = buildingId.Trim();
            for (int i = 0; i < upgrades.rows.Length; i++)
            {
                BuildingUpgradeRowJson row = upgrades.rows[i];
                if (row == null || !string.Equals(row.fromId, id, System.StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                int playerLevel = PlayerStats.Instance != null ? PlayerStats.Instance.Level : 0;
                if (playerLevel < row.requiredPlayerLevel)
                {
                    return new CommercialUpgradeButtonState(
                        false,
                        $"Need Lv {row.requiredPlayerLevel}");
                }

                LedgerSystem ledger = Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
                int gold = ledger != null ? ledger.Gold : 0;
                if (gold < row.goldCost)
                {
                    return new CommercialUpgradeButtonState(false, $"Need {row.goldCost}G");
                }

                return new CommercialUpgradeButtonState(true, $"Upgrade ({row.goldCost}G)");
            }

            return new CommercialUpgradeButtonState(false, "Max tier");
        }

        public static bool TryExecuteUpgrade(string instanceGuid)
        {
            if (string.IsNullOrWhiteSpace(instanceGuid))
            {
                return false;
            }

            BuildingSystem bs = Object.FindFirstObjectByType<BuildingSystem>(FindObjectsInactive.Include);
            return bs != null && bs.TryUpgradePlaced(instanceGuid.Trim(), PlayerStats.Instance);
        }
    }
}
