using FantasyMerchant.Economy;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.City
{
    public class CityBuildingSystem : MonoBehaviour
    {
        [System.Serializable]
        private class BuildingBonusConfig
        {
            public string buildingId;
            public float passiveIncomeMultiplier = 1f;
            public float defenseMultiplier = 1f;
        }

        [SerializeField] private List<BuildingBonusConfig> buildingBonuses = new List<BuildingBonusConfig>
        {
            new BuildingBonusConfig
            {
                buildingId = "AMUSEMENT_PARK",
                passiveIncomeMultiplier = 1.2f,
                defenseMultiplier = 1f
            },
            new BuildingBonusConfig
            {
                buildingId = "WATCH_TOWER",
                passiveIncomeMultiplier = 1f,
                defenseMultiplier = 1.15f
            }
        };

        private ILedgerSystem ledger;
        private IInventorySystem inventory;
        private readonly HashSet<string> unlockedBuildingIds = new HashSet<string>();

        public void Initialize(ILedgerSystem ledgerSystem, IInventorySystem inventorySystem)
        {
            ledger = ledgerSystem;
            inventory = inventorySystem;
        }

        // Backward-compatible signature used by older tests/tools.
        public void Initialize(ILedgerSystem ledgerSystem)
        {
            ledger = ledgerSystem;
            if (inventory == null)
            {
                inventory = FindAnyObjectByType<InventorySystem>();
            }
        }

        public bool TryRepairBuilding(int repairCost)
        {
            if (ledger == null || repairCost <= 0)
            {
                return false;
            }

            return ledger.TryRecordExpense("CityRepair", repairCost);
        }

        public bool Unlock(string buildingId, string requiredHeartId, int sinkValue = 0)
        {
            if (inventory == null)
            {
                inventory = FindAnyObjectByType<InventorySystem>();
            }

            if (string.IsNullOrWhiteSpace(buildingId) || string.IsNullOrWhiteSpace(requiredHeartId) || inventory == null)
            {
                return false;
            }

            if (unlockedBuildingIds.Contains(buildingId))
            {
                return true;
            }

            if (!inventory.RemoveItem(requiredHeartId, 1))
            {
                return false;
            }

            unlockedBuildingIds.Add(buildingId);
            if (sinkValue > 0)
            {
                ledger?.RecordIncome("HeartSink", sinkValue);
            }

            return true;
        }

        public float GetPassiveIncomeMultiplier()
        {
            return GetCombinedMultiplier(config => config.passiveIncomeMultiplier);
        }

        public float GetDefenseMultiplier()
        {
            return GetCombinedMultiplier(config => config.defenseMultiplier);
        }

        private float GetCombinedMultiplier(System.Func<BuildingBonusConfig, float> selector)
        {
            float value = 1f;
            for (int i = 0; i < buildingBonuses.Count; i++)
            {
                BuildingBonusConfig config = buildingBonuses[i];
                if (config == null || !unlockedBuildingIds.Contains(config.buildingId))
                {
                    continue;
                }

                value *= Mathf.Max(0.1f, selector(config));
            }

            return Mathf.Max(0.1f, value);
        }
    }
}
