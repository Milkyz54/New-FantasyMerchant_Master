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

            // V9 §21.4 — a damaged building shows Repair (40% of investment) on the same button instead of Upgrade.
            BuildingSystem repairSystem = Object.FindFirstObjectByType<BuildingSystem>(FindObjectsInactive.Include);
            if (repairSystem != null && repairSystem.TryGetPlacedRepairCost(instanceGuid.Trim(), out int repairCost))
            {
                LedgerSystem repairLedger = Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
                int repairGold = repairLedger != null ? repairLedger.Gold : 0;
                return repairGold >= repairCost
                    ? new CommercialUpgradeButtonState(true, $"Repair ({repairCost}G)")
                    : new CommercialUpgradeButtonState(false, $"Repair: need {repairCost}G");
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

                if (repairSystem != null && !BuildingRoom.CanGrow(repairSystem, instanceGuid.Trim(), out _))
                {
                    return new CommercialUpgradeButtonState(false, "No room to grow");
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
            if (bs == null)
            {
                return false;
            }

            string guid = instanceGuid.Trim();
            if (bs.IsPlacedDamaged(guid))
            {
                return bs.TryRepairPlaced(guid);
            }

            if (!BuildingRoom.CanGrow(bs, guid, out _))                        // the panel says why; no gold is taken
            {
                return false;
            }

            return bs.TryUpgradePlaced(guid, PlayerStats.Instance);
        }
    }
}
