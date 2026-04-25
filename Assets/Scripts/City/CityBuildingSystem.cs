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
            public int tier = 1;
            public float passiveIncomeMultiplier = 1f;
            public float defenseMultiplier = 1f;
        }

        [System.Serializable]
        private class BuildingUpgradeCostConfig
        {
            public string buildingId;
            public int targetTier = 2;
            public string heartId = "HEART_T1";
            public int heartAmount = 1;
            public int sinkValue;
        }

        [SerializeField] private TextAsset buildingBonusCsv;
        [SerializeField] private string buildingBonusCsvPath = "Data/BuildingBuffs";
        [SerializeField] private TextAsset buildingUpgradeCostCsv;
        [SerializeField] private string buildingUpgradeCostCsvPath = "Data/BuildingUpgradeCosts";
        [SerializeField] private List<BuildingBonusConfig> buildingBonuses = new List<BuildingBonusConfig>();
        [SerializeField] private List<BuildingUpgradeCostConfig> buildingUpgradeCosts = new List<BuildingUpgradeCostConfig>();

        private ILedgerSystem ledger;
        private IInventorySystem inventory;
        private readonly HashSet<string> unlockedBuildingIds = new HashSet<string>();
        private readonly Dictionary<string, int> buildingTiers = new Dictionary<string, int>();

        public void Initialize(ILedgerSystem ledgerSystem, IInventorySystem inventorySystem)
        {
            ledger = ledgerSystem;
            inventory = inventorySystem;
            LoadBuildingBonuses();
            LoadBuildingUpgradeCosts();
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
            LoadBuildingUpgradeCosts();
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
            if (!buildingTiers.ContainsKey(buildingId))
            {
                buildingTiers[buildingId] = 1;
            }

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

        public bool SetBuildingTier(string buildingId, int tier)
        {
            if (string.IsNullOrWhiteSpace(buildingId) || tier <= 0 || !unlockedBuildingIds.Contains(buildingId))
            {
                return false;
            }

            buildingTiers[buildingId] = tier;
            return true;
        }

        public bool UpgradeBuildingTier(string buildingId, string requiredHeartId, int sinkValue = 0)
        {
            return UpgradeBuildingTier(buildingId, requiredHeartId, sinkValue, heartAmount: 1);
        }

        public bool UpgradeBuildingTier(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId) || !unlockedBuildingIds.Contains(buildingId))
            {
                return false;
            }

            int currentTier = GetBuildingTier(buildingId);
            int targetTier = currentTier + 1;
            BuildingUpgradeCostConfig cost = FindUpgradeCost(buildingId, targetTier);
            if (cost == null)
            {
                return false;
            }

            return UpgradeBuildingTier(buildingId, cost.heartId, cost.sinkValue, cost.heartAmount);
        }

        public int GetBuildingTier(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return 0;
            }

            return buildingTiers.TryGetValue(buildingId, out int tier) ? tier : 0;
        }

        public int GetMaxTier(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return 0;
            }

            int max = 0;
            for (int i = 0; i < buildingBonuses.Count; i++)
            {
                BuildingBonusConfig config = buildingBonuses[i];
                if (config != null && config.buildingId == buildingId)
                {
                    max = Mathf.Max(max, config.tier);
                }
            }

            return Mathf.Max(1, max);
        }

        private bool UpgradeBuildingTier(string buildingId, string requiredHeartId, int sinkValue, int heartAmount)
        {
            if (inventory == null)
            {
                inventory = FindAnyObjectByType<InventorySystem>();
            }

            if (string.IsNullOrWhiteSpace(buildingId) ||
                string.IsNullOrWhiteSpace(requiredHeartId) ||
                inventory == null ||
                !unlockedBuildingIds.Contains(buildingId))
            {
                return false;
            }

            int currentTier = GetBuildingTier(buildingId);
            int maxTier = GetMaxTier(buildingId);
            if (currentTier <= 0 || currentTier >= maxTier)
            {
                return false;
            }

            int requiredAmount = Mathf.Max(1, heartAmount);
            if (!inventory.RemoveItem(requiredHeartId, requiredAmount))
            {
                return false;
            }

            buildingTiers[buildingId] = currentTier + 1;
            if (sinkValue > 0)
            {
                ledger?.RecordIncome("BuildingTierSink", sinkValue);
            }

            return true;
        }

        private float GetCombinedMultiplier(System.Func<BuildingBonusConfig, float> selector)
        {
            Dictionary<string, float> bestByBuilding = new Dictionary<string, float>();
            for (int i = 0; i < buildingBonuses.Count; i++)
            {
                BuildingBonusConfig config = buildingBonuses[i];
                if (config == null || !unlockedBuildingIds.Contains(config.buildingId))
                {
                    continue;
                }

                int unlockedTier = buildingTiers.TryGetValue(config.buildingId, out int tier) ? Mathf.Max(1, tier) : 1;
                if (config.tier > unlockedTier)
                {
                    continue;
                }

                float candidate = Mathf.Max(0.1f, selector(config));
                if (bestByBuilding.TryGetValue(config.buildingId, out float existing))
                {
                    bestByBuilding[config.buildingId] = Mathf.Max(existing, candidate);
                }
                else
                {
                    bestByBuilding.Add(config.buildingId, candidate);
                }
            }

            float value = 1f;
            foreach (KeyValuePair<string, float> entry in bestByBuilding)
            {
                value *= entry.Value;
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

                int tier = 1;
                int passiveIndex = 1;
                int defenseIndex = 2;
                if (cols.Length >= 4)
                {
                    if (int.TryParse(cols[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedTier))
                    {
                        tier = Mathf.Max(1, parsedTier);
                    }

                    passiveIndex = 2;
                    defenseIndex = 3;
                }

                if (!float.TryParse(cols[passiveIndex].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float passive))
                {
                    passive = 1f;
                }

                if (!float.TryParse(cols[defenseIndex].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float defense))
                {
                    defense = 1f;
                }

                loaded.Add(new BuildingBonusConfig
                {
                    buildingId = id,
                    tier = tier,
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

        private void LoadBuildingUpgradeCosts()
        {
            TextAsset source = buildingUpgradeCostCsv != null ? buildingUpgradeCostCsv : Resources.Load<TextAsset>(buildingUpgradeCostCsvPath);
            if (source == null)
            {
                EnsureDefaultUpgradeCosts();
                return;
            }

            List<BuildingUpgradeCostConfig> loaded = new List<BuildingUpgradeCostConfig>();
            string[] lines = source.text.Split('\n');
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] cols = line.Split(',');
                if (cols.Length < 4)
                {
                    continue;
                }

                string id = cols[0].Trim();
                if (string.IsNullOrWhiteSpace(id))
                {
                    continue;
                }

                if (!int.TryParse(cols[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int targetTier))
                {
                    continue;
                }

                string heartId = cols[2].Trim();
                if (string.IsNullOrWhiteSpace(heartId))
                {
                    continue;
                }

                if (!int.TryParse(cols[3].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int amount))
                {
                    amount = 1;
                }

                int sink = 0;
                if (cols.Length >= 5)
                {
                    int.TryParse(cols[4].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out sink);
                }

                loaded.Add(new BuildingUpgradeCostConfig
                {
                    buildingId = id,
                    targetTier = Mathf.Max(2, targetTier),
                    heartId = heartId,
                    heartAmount = Mathf.Max(1, amount),
                    sinkValue = Mathf.Max(0, sink)
                });
            }

            buildingUpgradeCosts = loaded.Count > 0 ? loaded : new List<BuildingUpgradeCostConfig>();
            if (buildingUpgradeCosts.Count == 0)
            {
                EnsureDefaultUpgradeCosts();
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
                    tier = 1,
                    passiveIncomeMultiplier = 1.2f,
                    defenseMultiplier = 1f
                },
                new BuildingBonusConfig
                {
                    buildingId = "WATCH_TOWER",
                    tier = 1,
                    passiveIncomeMultiplier = 1f,
                    defenseMultiplier = 1.15f
                }
            };
        }

        private void EnsureDefaultUpgradeCosts()
        {
            if (buildingUpgradeCosts.Count > 0)
            {
                return;
            }

            buildingUpgradeCosts = new List<BuildingUpgradeCostConfig>
            {
                new BuildingUpgradeCostConfig { buildingId = "AMUSEMENT_PARK", targetTier = 2, heartId = "HEART_T2", heartAmount = 1, sinkValue = 50 },
                new BuildingUpgradeCostConfig { buildingId = "AMUSEMENT_PARK", targetTier = 3, heartId = "HEART_T3", heartAmount = 1, sinkValue = 100 },
                new BuildingUpgradeCostConfig { buildingId = "WATCH_TOWER", targetTier = 2, heartId = "HEART_T2", heartAmount = 1, sinkValue = 50 },
                new BuildingUpgradeCostConfig { buildingId = "WATCH_TOWER", targetTier = 3, heartId = "HEART_T3", heartAmount = 1, sinkValue = 100 }
            };
        }

        private BuildingUpgradeCostConfig FindUpgradeCost(string buildingId, int targetTier)
        {
            for (int i = 0; i < buildingUpgradeCosts.Count; i++)
            {
                BuildingUpgradeCostConfig config = buildingUpgradeCosts[i];
                if (config != null && config.buildingId == buildingId && config.targetTier == targetTier)
                {
                    return config;
                }
            }

            return null;
        }
    }
}
