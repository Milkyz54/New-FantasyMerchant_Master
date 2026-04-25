using FantasyMerchant.Economy;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.City
{
    public class CityBuildingSystem : MonoBehaviour
    {
        private ILedgerSystem ledger;
        private IInventorySystem inventory;
        private readonly HashSet<string> unlockedBuildingIds = new HashSet<string>();

        public void Initialize(ILedgerSystem ledgerSystem, IInventorySystem inventorySystem)
        {
            ledger = ledgerSystem;
            inventory = inventorySystem;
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
    }
}
