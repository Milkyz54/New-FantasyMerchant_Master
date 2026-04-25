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

        [System.Serializable]
        private class BuildingMaintenanceConfig
        {
            public string buildingId;
            public int tier = 1;
            public int dailyMaintenanceCost;
        }

        [System.Serializable]
        private class BuildingRepairCostConfig
        {
            public string buildingId;
            public int tier = 1;
            public int goldCost;
            public string heartId = "HEART_T1";
            public int heartAmount = 0;
        }

        [SerializeField] private TextAsset buildingBonusCsv;
        [SerializeField] private string buildingBonusCsvPath = "Data/BuildingBuffs";
        [SerializeField] private TextAsset buildingUpgradeCostCsv;
        [SerializeField] private string buildingUpgradeCostCsvPath = "Data/BuildingUpgradeCosts";
        [SerializeField] private TextAsset buildingMaintenanceCsv;
        [SerializeField] private string buildingMaintenanceCsvPath = "Data/BuildingMaintenanceCosts";
        [SerializeField] private TextAsset buildingRepairCostCsv;
        [SerializeField] private string buildingRepairCostCsvPath = "Data/BuildingRepairCosts";
        [SerializeField] private List<BuildingBonusConfig> buildingBonuses = new List<BuildingBonusConfig>();
        [SerializeField] private List<BuildingUpgradeCostConfig> buildingUpgradeCosts = new List<BuildingUpgradeCostConfig>();
        [SerializeField] private List<BuildingMaintenanceConfig> buildingMaintenance = new List<BuildingMaintenanceConfig>();
        [SerializeField] private List<BuildingRepairCostConfig> buildingRepairCosts = new List<BuildingRepairCostConfig>();

        private ILedgerSystem ledger;
        private IInventorySystem inventory;
        private readonly HashSet<string> unlockedBuildingIds = new HashSet<string>();
        private readonly HashSet<string> damagedBuildingIds = new HashSet<string>();
        private readonly Dictionary<string, int> buildingTiers = new Dictionary<string, int>();
        private int delinquentDays;

        public void Initialize(ILedgerSystem ledgerSystem, IInventorySystem inventorySystem)
        {
            ledger = ledgerSystem;
            inventory = inventorySystem;
            LoadBuildingBonuses();
            LoadBuildingUpgradeCosts();
            LoadBuildingMaintenanceCosts();
            LoadBuildingRepairCosts();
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
            LoadBuildingMaintenanceCosts();
            LoadBuildingRepairCosts();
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

        public bool TryGetNextUpgradeCost(string buildingId, out int targetTier, out string heartId, out int heartAmount)
        {
            targetTier = 0;
            heartId = string.Empty;
            heartAmount = 0;
            if (string.IsNullOrWhiteSpace(buildingId) || !unlockedBuildingIds.Contains(buildingId))
            {
                return false;
            }

            int currentTier = GetBuildingTier(buildingId);
            int nextTier = currentTier + 1;
            BuildingUpgradeCostConfig cost = FindUpgradeCost(buildingId, nextTier);
            if (cost == null)
            {
                return false;
            }

            targetTier = Mathf.Max(1, cost.targetTier);
            heartId = cost.heartId;
            heartAmount = Mathf.Max(1, cost.heartAmount);
            return true;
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

        public int GetDailyMaintenanceCost()
        {
            int total = 0;
            foreach (string buildingId in unlockedBuildingIds)
            {
                int tier = GetBuildingTier(buildingId);
                total += GetMaintenanceCostForTier(buildingId, tier);
            }

            return Mathf.Max(0, total);
        }

        public void SetDelinquentDays(int days)
        {
            delinquentDays = Mathf.Max(0, days);
        }

        public float GetDelinquencyPenaltyMultiplier()
        {
            // 10% passive penalty per delinquent day, clamped to preserve playability.
            return Mathf.Clamp01(1f - (delinquentDays * 0.1f));
        }

        public bool IsBuildingDamaged(string buildingId)
        {
            return !string.IsNullOrWhiteSpace(buildingId) && damagedBuildingIds.Contains(buildingId);
        }

        public bool MarkBuildingDamaged(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId) || !unlockedBuildingIds.Contains(buildingId))
            {
                return false;
            }

            damagedBuildingIds.Add(buildingId);
            return true;
        }

        public bool RepairDamagedBuilding(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return false;
            }

            return damagedBuildingIds.Remove(buildingId);
        }

        public bool TryRepairDamagedBuilding(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId) || !damagedBuildingIds.Contains(buildingId) || ledger == null)
            {
                return false;
            }

            int tier = Mathf.Max(1, GetBuildingTier(buildingId));
            BuildingRepairCostConfig repairCost = FindRepairCost(buildingId, tier);
            if (repairCost == null)
            {
                return RepairDamagedBuilding(buildingId);
            }

            if (repairCost.goldCost > 0 && !ledger.TryRecordExpense("BuildingRepair", repairCost.goldCost))
            {
                return false;
            }

            if (repairCost.heartAmount > 0)
            {
                if (inventory == null)
                {
                    inventory = FindAnyObjectByType<InventorySystem>();
                }

                if (inventory == null || string.IsNullOrWhiteSpace(repairCost.heartId) || !inventory.RemoveItem(repairCost.heartId, repairCost.heartAmount))
                {
                    // Refund gold if heart part fails.
                    if (repairCost.goldCost > 0)
                    {
                        ledger.RecordIncome("BuildingRepairRefund", repairCost.goldCost);
                    }

                    return false;
                }
            }

            return RepairDamagedBuilding(buildingId);
        }

        public bool TryGetRepairCost(string buildingId, out int goldCost, out string heartId, out int heartAmount)
        {
            goldCost = 0;
            heartId = string.Empty;
            heartAmount = 0;
            if (string.IsNullOrWhiteSpace(buildingId) || !damagedBuildingIds.Contains(buildingId))
            {
                return false;
            }

            int tier = Mathf.Max(1, GetBuildingTier(buildingId));
            BuildingRepairCostConfig repairCost = FindRepairCost(buildingId, tier);
            if (repairCost == null)
            {
                return false;
            }

            goldCost = Mathf.Max(0, repairCost.goldCost);
            heartId = repairCost.heartId;
            heartAmount = Mathf.Max(0, repairCost.heartAmount);
            return true;
        }

        public string ApplyApeSabotage()
        {
            if (unlockedBuildingIds.Count == 0)
            {
                return string.Empty;
            }

            List<string> candidates = new List<string>(unlockedBuildingIds);
            int index = Random.Range(0, candidates.Count);
            string target = candidates[index];
            damagedBuildingIds.Add(target);

            // Tier damage represents broken facilities that require recovery.
            if (buildingTiers.TryGetValue(target, out int tier) && tier > 1)
            {
                buildingTiers[target] = tier - 1;
            }

            return target;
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
                if (config == null || !unlockedBuildingIds.Contains(config.buildingId) || damagedBuildingIds.Contains(config.buildingId))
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

        private void LoadBuildingMaintenanceCosts()
        {
            TextAsset source = buildingMaintenanceCsv != null ? buildingMaintenanceCsv : Resources.Load<TextAsset>(buildingMaintenanceCsvPath);
            if (source == null)
            {
                EnsureDefaultMaintenanceCosts();
                return;
            }

            List<BuildingMaintenanceConfig> loaded = new List<BuildingMaintenanceConfig>();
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

                if (!int.TryParse(cols[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int tier))
                {
                    tier = 1;
                }

                if (!int.TryParse(cols[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int cost))
                {
                    cost = 0;
                }

                loaded.Add(new BuildingMaintenanceConfig
                {
                    buildingId = id,
                    tier = Mathf.Max(1, tier),
                    dailyMaintenanceCost = Mathf.Max(0, cost)
                });
            }

            buildingMaintenance = loaded.Count > 0 ? loaded : new List<BuildingMaintenanceConfig>();
            if (buildingMaintenance.Count == 0)
            {
                EnsureDefaultMaintenanceCosts();
            }
        }

        private void LoadBuildingRepairCosts()
        {
            TextAsset source = buildingRepairCostCsv != null ? buildingRepairCostCsv : Resources.Load<TextAsset>(buildingRepairCostCsvPath);
            if (source == null)
            {
                EnsureDefaultRepairCosts();
                return;
            }

            List<BuildingRepairCostConfig> loaded = new List<BuildingRepairCostConfig>();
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

                if (!int.TryParse(cols[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int tier))
                {
                    tier = 1;
                }

                if (!int.TryParse(cols[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int goldCost))
                {
                    goldCost = 0;
                }

                string heartId = "HEART_T1";
                if (cols.Length >= 4)
                {
                    heartId = cols[3].Trim();
                }

                int heartAmount = 0;
                if (cols.Length >= 5)
                {
                    int.TryParse(cols[4].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out heartAmount);
                }

                loaded.Add(new BuildingRepairCostConfig
                {
                    buildingId = id,
                    tier = Mathf.Max(1, tier),
                    goldCost = Mathf.Max(0, goldCost),
                    heartId = heartId,
                    heartAmount = Mathf.Max(0, heartAmount)
                });
            }

            buildingRepairCosts = loaded.Count > 0 ? loaded : new List<BuildingRepairCostConfig>();
            if (buildingRepairCosts.Count == 0)
            {
                EnsureDefaultRepairCosts();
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

        private void EnsureDefaultMaintenanceCosts()
        {
            if (buildingMaintenance.Count > 0)
            {
                return;
            }

            buildingMaintenance = new List<BuildingMaintenanceConfig>
            {
                new BuildingMaintenanceConfig { buildingId = "AMUSEMENT_PARK", tier = 1, dailyMaintenanceCost = 20 },
                new BuildingMaintenanceConfig { buildingId = "AMUSEMENT_PARK", tier = 2, dailyMaintenanceCost = 35 },
                new BuildingMaintenanceConfig { buildingId = "AMUSEMENT_PARK", tier = 3, dailyMaintenanceCost = 55 },
                new BuildingMaintenanceConfig { buildingId = "WATCH_TOWER", tier = 1, dailyMaintenanceCost = 15 },
                new BuildingMaintenanceConfig { buildingId = "WATCH_TOWER", tier = 2, dailyMaintenanceCost = 25 },
                new BuildingMaintenanceConfig { buildingId = "WATCH_TOWER", tier = 3, dailyMaintenanceCost = 40 }
            };
        }

        private void EnsureDefaultRepairCosts()
        {
            if (buildingRepairCosts.Count > 0)
            {
                return;
            }

            buildingRepairCosts = new List<BuildingRepairCostConfig>
            {
                new BuildingRepairCostConfig { buildingId = "AMUSEMENT_PARK", tier = 1, goldCost = 60, heartId = "HEART_T1", heartAmount = 0 },
                new BuildingRepairCostConfig { buildingId = "AMUSEMENT_PARK", tier = 2, goldCost = 100, heartId = "HEART_T2", heartAmount = 1 },
                new BuildingRepairCostConfig { buildingId = "AMUSEMENT_PARK", tier = 3, goldCost = 160, heartId = "HEART_T3", heartAmount = 1 },
                new BuildingRepairCostConfig { buildingId = "WATCH_TOWER", tier = 1, goldCost = 50, heartId = "HEART_T1", heartAmount = 0 },
                new BuildingRepairCostConfig { buildingId = "WATCH_TOWER", tier = 2, goldCost = 90, heartId = "HEART_T2", heartAmount = 1 },
                new BuildingRepairCostConfig { buildingId = "WATCH_TOWER", tier = 3, goldCost = 140, heartId = "HEART_T3", heartAmount = 1 }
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

        private int GetMaintenanceCostForTier(string buildingId, int tier)
        {
            int bestTier = 0;
            int bestCost = 0;
            for (int i = 0; i < buildingMaintenance.Count; i++)
            {
                BuildingMaintenanceConfig config = buildingMaintenance[i];
                if (config == null || config.buildingId != buildingId)
                {
                    continue;
                }

                if (config.tier <= tier && config.tier >= bestTier)
                {
                    bestTier = config.tier;
                    bestCost = config.dailyMaintenanceCost;
                }
            }

            return Mathf.Max(0, bestCost);
        }

        private BuildingRepairCostConfig FindRepairCost(string buildingId, int tier)
        {
            BuildingRepairCostConfig best = null;
            for (int i = 0; i < buildingRepairCosts.Count; i++)
            {
                BuildingRepairCostConfig config = buildingRepairCosts[i];
                if (config == null || config.buildingId != buildingId)
                {
                    continue;
                }

                if (config.tier <= tier && (best == null || config.tier > best.tier))
                {
                    best = config;
                }
            }

            return best;
        }
    }
}
