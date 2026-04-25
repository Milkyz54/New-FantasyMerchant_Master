using FantasyMerchant.Economy;
using System.Collections.Generic;
using System.Globalization;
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

        [SerializeField] private TextAsset buildingBonusCsv;
        [SerializeField] private string buildingBonusCsvPath = "Data/BuildingBuffs";
        [SerializeField] private List<BuildingBonusConfig> buildingBonuses = new List<BuildingBonusConfig>();

        private ILedgerSystem ledger;
        private IInventorySystem inventory;
        private readonly HashSet<string> unlockedBuildingIds = new HashSet<string>();

        public void Initialize(ILedgerSystem ledgerSystem, IInventorySystem inventorySystem)
        {
            ledger = ledgerSystem;
            inventory = inventorySystem;
            LoadBuildingBonuses();
        }

        // Backward-compatible signature used by older tests/tools.
        public void Initialize(ILedgerSystem ledgerSystem)
        {
            ledger = ledgerSystem;
            if (inventory == null)
            {
                inventory = FindAnyObjectByType<InventorySystem>();
            }

            LoadBuildingBonuses();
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

        private void LoadBuildingBonuses()
        {
            TextAsset source = buildingBonusCsv != null ? buildingBonusCsv : Resources.Load<TextAsset>(buildingBonusCsvPath);
            if (source == null)
            {
                EnsureDefaultBonuses();
                return;
            }

            List<BuildingBonusConfig> loaded = new List<BuildingBonusConfig>();
            string[] lines = source.text.Split('\n');
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] cols = line.Split(',');
                if (cols.Length < 3)
                {
                    continue;
                }

                string id = cols[0].Trim();
                if (string.IsNullOrWhiteSpace(id))
                {
                    continue;
                }

                if (!float.TryParse(cols[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float passive))
                {
                    passive = 1f;
                }

                if (!float.TryParse(cols[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float defense))
                {
                    defense = 1f;
                }

                loaded.Add(new BuildingBonusConfig
                {
                    buildingId = id,
                    passiveIncomeMultiplier = Mathf.Max(0.1f, passive),
                    defenseMultiplier = Mathf.Max(0.1f, defense)
                });
            }

            buildingBonuses = loaded.Count > 0 ? loaded : new List<BuildingBonusConfig>();
            if (buildingBonuses.Count == 0)
            {
                EnsureDefaultBonuses();
            }
        }

        private void EnsureDefaultBonuses()
        {
            if (buildingBonuses.Count > 0)
            {
                return;
            }

            buildingBonuses = new List<BuildingBonusConfig>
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
        }
    }
}
