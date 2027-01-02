using FantasyMerchant.Economy;
using FantasyMerchant.Core;
using FantasyMerchant.UI;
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
        [SerializeField] private ItemSinkSystem itemSinkSystem;

        private ILedgerSystem ledger;
        private IInventorySystem inventory;
        private readonly HashSet<string> unlockedBuildingIds = new HashSet<string>();
        private readonly HashSet<string> damagedBuildingIds = new HashSet<string>();
        private readonly Dictionary<string, int> buildingRaidDurabilityCurrent = new Dictionary<string, int>();
        private readonly Dictionary<string, int> buildingRaidDurabilityMax = new Dictionary<string, int>();
        [SerializeField] private int defaultRaidDurabilityMax = 100;
        private readonly Dictionary<string, int> buildingTiers = new Dictionary<string, int>();
        private int delinquentDays;
        private int lastApeSabotageDayIndex = -1;
        private const string Phase3UnlockAnnouncement = "The city has grown! Watch out... a boss raid is coming.";

        public int UnlockedBuildingCount => unlockedBuildingIds.Count;

        public void Initialize(ILedgerSystem ledgerSystem, IInventorySystem inventorySystem)
        {
            ledger = ledgerSystem;
            inventory = inventorySystem;
            LoadBuildingBonuses();
            LoadBuildingUpgradeCosts();
            LoadBuildingMaintenanceCosts();
            LoadBuildingRepairCosts();
        }

        public void Initialize(ILedgerSystem ledgerSystem, IInventorySystem inventorySystem, ItemSinkSystem sinkSystem)
        {
            itemSinkSystem = sinkSystem;
            Initialize(ledgerSystem, inventorySystem);
        }

        // Backward-compatible signature used by older tests/tools.
        public void Initialize(ILedgerSystem ledgerSystem)
        {
            ledger = ledgerSystem;
            LoadBuildingBonuses();
            LoadBuildingUpgradeCosts();
            LoadBuildingMaintenanceCosts();
            LoadBuildingRepairCosts();
        }

        /// <summary>V9 H — unlocked buildings with tier + damaged flag for <see cref="GameSaveFile.cityBuildingStates"/>.</summary>
        public CityBuildingStateSnapshot[] CaptureStateForSave()
        {
            List<string> ids = new List<string>(unlockedBuildingIds);
            ids.Sort(System.StringComparer.Ordinal);
            CityBuildingStateSnapshot[] rows = new CityBuildingStateSnapshot[ids.Count];
            for (int i = 0; i < ids.Count; i++)
            {
                string id = ids[i];
                rows[i] = new CityBuildingStateSnapshot
                {
                    buildingId = id,
                    tier = Mathf.Max(1, GetBuildingTier(id)),
                    isDamaged = damagedBuildingIds.Contains(id)
                };
            }

            return rows;
        }

        /// <summary>
        /// V9 H — replaces unlocked/tier/damaged state from save. Does not touch the ledger or inventory
        /// (no sink income, no repair cost, no phase announcement) so loading never pays twice.
        /// </summary>
        public void RestoreStateFromSave(CityBuildingStateSnapshot[] rows)
        {
            unlockedBuildingIds.Clear();
            buildingTiers.Clear();
            damagedBuildingIds.Clear();
            buildingRaidDurabilityCurrent.Clear();
            buildingRaidDurabilityMax.Clear();
            if (rows == null)
            {
                return;
            }

            for (int i = 0; i < rows.Length; i++)
            {
                CityBuildingStateSnapshot row = rows[i];
                if (row == null || string.IsNullOrWhiteSpace(row.buildingId))
                {
                    continue;
                }

                string id = row.buildingId.Trim();
                unlockedBuildingIds.Add(id);
                buildingTiers[id] = Mathf.Max(1, row.tier);
                if (row.isDamaged)
                {
                    damagedBuildingIds.Add(id);
                }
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
            if (string.IsNullOrWhiteSpace(buildingId) || string.IsNullOrWhiteSpace(requiredHeartId) || inventory == null)
            {
                return false;
            }

            if (unlockedBuildingIds.Contains(buildingId))
            {
                return true;
            }

            if (!FantasyMerchant.Inventory.BossHeartItemRules.TryConsumeTier(inventory, requiredHeartId, 1)) // V9 R6 Q22: legacy BossHeart = T1
            {
                return false;
            }

            unlockedBuildingIds.Add(buildingId);
            if (!buildingTiers.ContainsKey(buildingId))
            {
                buildingTiers[buildingId] = 1;
            }

            RecordSinkOrLedgerIncome("HeartSink", sinkValue);

            CheckPhase3Unlock();
            return true;
        }

        public float GetPassiveIncomeMultiplier()
        {
            return GetCombinedMultiplier(config => config.passiveIncomeMultiplier);
        }

        /// <summary>
        /// Plan V9 §9.1 item 3: base × multiplier. The multiplier itself (1.10, 1.20 …) used to be added up
        /// as gold, so a Watch Tower, which earns nothing by design, paid 1 a day. The heart buildings have
        /// no income of their own in BuildingDB; what they raise is the income of the placed buildings,
        /// through <see cref="GetPassiveIncomeMultiplier"/>.
        /// </summary>
        public float GetPassiveIncomePerDayFromCsv()
        {
            float total = 0f;
            foreach (string buildingId in unlockedBuildingIds)
            {
                if (damagedBuildingIds.Contains(buildingId))
                {
                    continue;
                }

                int tier = Mathf.Max(1, GetBuildingTier(buildingId));
                BuildingBonusConfig config = FindBonusConfigForTier(buildingId, tier);
                if (config != null)
                {
                    total += GetBaseIncomePerDay(buildingId) * Mathf.Max(0f, config.passiveIncomeMultiplier);
                }
            }

            return total;
        }

        /// <summary>§P5-C — passive income CSV contribution for one unlocked building (0 if missing/damaged).</summary>
        public float GetPassiveIncomeContribution(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId)
                || !unlockedBuildingIds.Contains(buildingId)
                || damagedBuildingIds.Contains(buildingId))
            {
                return 0f;
            }

            int tier = Mathf.Max(1, GetBuildingTier(buildingId));
            BuildingBonusConfig config = FindBonusConfigForTier(buildingId, tier);
            return config != null
                ? GetBaseIncomePerDay(buildingId) * Mathf.Max(0f, config.passiveIncomeMultiplier)
                : 0f;
        }

        private static float GetBaseIncomePerDay(string buildingId)
        {
            BuildingDataCatalog.EnsureLoaded();
            return BuildingDataCatalog.TryGetBuilding(buildingId, out BuildingEntryJson entry) && entry != null
                ? Mathf.Max(0, entry.incomePerDay)
                : 0f;
        }

        /// <summary>Passive income base from unlocked Residential-category buildings only (§U4 water scale).</summary>
        public float GetResidentialPassiveIncomePerDayFromCsv()
        {
            BuildingDataCatalog.EnsureLoaded();
            float total = 0f;
            foreach (string buildingId in unlockedBuildingIds)
            {
                if (damagedBuildingIds.Contains(buildingId))
                {
                    continue;
                }

                if (!BuildingDataCatalog.TryGetBuilding(buildingId, out BuildingEntryJson entry)
                    || entry == null
                    || !string.Equals(entry.category, "Residential", System.StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                int tier = Mathf.Max(1, GetBuildingTier(buildingId));
                BuildingBonusConfig config = FindBonusConfigForTier(buildingId, tier);
                if (config != null)
                {
                    total += GetBaseIncomePerDay(buildingId) * Mathf.Max(0f, config.passiveIncomeMultiplier);
                }
            }

            return total;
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
                // V9 §21.3 (C03): damaged buildings earn nothing and are not charged maintenance until repaired.
                if (damagedBuildingIds.Contains(buildingId))
                {
                    continue;
                }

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

        /// <summary>Raid / siege damage: reduces durability; when it hits 0 the structure is ruined (repairable).</summary>
        public bool ApplyRaidDamage(string buildingId, int damage, out bool structureDestroyed)
        {
            structureDestroyed = false;
            if (string.IsNullOrWhiteSpace(buildingId) || damage <= 0)
            {
                return false;
            }

            EnsureRaidDurability(buildingId);
            int next = buildingRaidDurabilityCurrent[buildingId] - damage;
            buildingRaidDurabilityCurrent[buildingId] = Mathf.Max(0, next);

            if (buildingRaidDurabilityCurrent[buildingId] <= 0)
            {
                structureDestroyed = true;
                damagedBuildingIds.Add(buildingId);
            }

            return true;
        }

        public int GetRaidDurability(string buildingId, out int maxDurability)
        {
            maxDurability = 0;
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return 0;
            }

            EnsureRaidDurability(buildingId);
            maxDurability = buildingRaidDurabilityMax.TryGetValue(buildingId, out int max) ? max : defaultRaidDurabilityMax;
            return buildingRaidDurabilityCurrent.TryGetValue(buildingId, out int cur) ? cur : maxDurability;
        }

        private void EnsureRaidDurability(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId) || buildingRaidDurabilityMax.ContainsKey(buildingId))
            {
                return;
            }

            int max = Mathf.Max(1, defaultRaidDurabilityMax);
            buildingRaidDurabilityMax[buildingId] = max;
            buildingRaidDurabilityCurrent[buildingId] = max;
        }

        private void ResetRaidDurability(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return;
            }

            if (!buildingRaidDurabilityMax.TryGetValue(buildingId, out int max))
            {
                max = Mathf.Max(1, defaultRaidDurabilityMax);
                buildingRaidDurabilityMax[buildingId] = max;
            }

            buildingRaidDurabilityCurrent[buildingId] = max;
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

            bool removed = damagedBuildingIds.Remove(buildingId);
            if (removed)
            {
                if (GetRaidDurability(buildingId, out _) == 0) UI.TrophyBook.Did(22);
                ResetRaidDurability(buildingId);
            }

            return removed;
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
                if (inventory == null || string.IsNullOrWhiteSpace(repairCost.heartId) || !FantasyMerchant.Inventory.BossHeartItemRules.TryConsumeTier(inventory, repairCost.heartId, repairCost.heartAmount)) // V9 R6 Q22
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

        /// <summary>
        /// Gold to mend what raids and the lender did to a building that stands in town: the full repair price for a ruin,
        /// its share for one that is only battered. False when it is whole.
        /// </summary>
        public bool TryGetTownRepairCost(string buildingId, out int goldCost)
        {
            goldCost = 0;
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return false;
            }

            string dataId = CommercialPadApeSabotageBuildingIdBridge.ToDataBuildingId(buildingId);
            int left = GetRaidDurability(buildingId, out int max);
            bool ruined = damagedBuildingIds.Contains(buildingId) || damagedBuildingIds.Contains(dataId);
            if (!ruined && left >= max)
            {
                return false;
            }

            BuildingRepairCostConfig price = FindRepairCost(dataId, Mathf.Max(1, GetBuildingTier(dataId)));
            float share = ruined ? 1f : 1f - (float)left / max;
            goldCost = price == null ? 0 : Mathf.CeilToInt(Mathf.Max(0, price.goldCost) * share);
            return true;
        }

        /// <summary>Pays for and does that repair. Never charges for a building that is whole.</summary>
        public bool TryRepairInTown(string buildingId)
        {
            if (ledger == null || !TryGetTownRepairCost(buildingId, out int goldCost)
                || (goldCost > 0 && !ledger.TryRecordExpense("BuildingRepair", goldCost)))
            {
                return false;
            }

            if (GetRaidDurability(buildingId, out _) == 0) UI.TrophyBook.Did(22);
            damagedBuildingIds.Remove(buildingId);
            damagedBuildingIds.Remove(CommercialPadApeSabotageBuildingIdBridge.ToDataBuildingId(buildingId));
            ResetRaidDurability(buildingId);
            return true;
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

        /// <summary>Legacy single-building sabotage (commercial-pad candidates). The V9 daily rule lives in <see cref="LoanApeSabotageExecutor"/>.</summary>
        public string ApplyApeSabotage()
        {
            return CommercialPadApeSabotageBridge.TryApply(this);
        }

        /// <summary>V9 §21.2 — damages one building without tier loss. Already-damaged buildings are not hit again (returns empty).</summary>
        public string ApplyApeSabotageToBuildingId(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId) || !unlockedBuildingIds.Contains(buildingId))
            {
                return string.Empty;
            }

            return damagedBuildingIds.Add(buildingId) ? buildingId : string.Empty;
        }

        /// <summary>V9 §21.2 — unlocked buildings that are not damaged (Ape candidates), ordinal order.</summary>
        public List<string> GetUndamagedUnlockedBuildingIds()
        {
            List<string> ids = new List<string>();
            foreach (string id in unlockedBuildingIds)
            {
                if (!damagedBuildingIds.Contains(id))
                {
                    ids.Add(id);
                }
            }

            ids.Sort(System.StringComparer.Ordinal);
            return ids;
        }

        /// <summary>V9 §21.2 — last game day index the Ape sabotage ran (-1 = never). Persisted via CityBuildingSaveBridge.</summary>
        public int LastApeSabotageDayIndex => lastApeSabotageDayIndex;

        public void MarkApeSabotageDay(int dayIndex)
        {
            lastApeSabotageDayIndex = dayIndex < 0 ? -1 : dayIndex;
        }

        private bool UpgradeBuildingTier(string buildingId, string requiredHeartId, int sinkValue, int heartAmount)
        {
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
            if (!FantasyMerchant.Inventory.BossHeartItemRules.TryConsumeTier(inventory, requiredHeartId, requiredAmount)) // V9 R6 Q22
            {
                return false;
            }

            buildingTiers[buildingId] = currentTier + 1;
            if (currentTier + 1 == maxTier) UI.TrophyBook.Did(19);
            RecordSinkOrLedgerIncome("BuildingTierSink", sinkValue);

            return true;
        }

        private void RecordSinkOrLedgerIncome(string sinkSource, int sinkValue)
        {
            if (sinkValue <= 0)
            {
                return;
            }

            if (itemSinkSystem != null)
            {
                itemSinkSystem.RecordSink(sinkSource, sinkValue);
            }
            else
            {
                ledger?.RecordIncome(sinkSource, sinkValue);
            }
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
                buildingBonuses = new List<BuildingBonusConfig>();
                Debug.LogWarning("[CityBuildingSystem] BuildingBuffs CSV missing.");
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
        }

        private void LoadBuildingUpgradeCosts()
        {
            TextAsset source = buildingUpgradeCostCsv != null ? buildingUpgradeCostCsv : Resources.Load<TextAsset>(buildingUpgradeCostCsvPath);
            if (source == null)
            {
                buildingUpgradeCosts = new List<BuildingUpgradeCostConfig>();
                Debug.LogWarning("[CityBuildingSystem] BuildingUpgradeCosts CSV missing.");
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
        }

        private void LoadBuildingMaintenanceCosts()
        {
            TextAsset source = buildingMaintenanceCsv != null ? buildingMaintenanceCsv : Resources.Load<TextAsset>(buildingMaintenanceCsvPath);
            if (source == null)
            {
                buildingMaintenance = new List<BuildingMaintenanceConfig>();
                Debug.LogWarning("[CityBuildingSystem] BuildingMaintenanceCosts CSV missing.");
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
        }

        private void LoadBuildingRepairCosts()
        {
            TextAsset source = buildingRepairCostCsv != null ? buildingRepairCostCsv : Resources.Load<TextAsset>(buildingRepairCostCsvPath);
            if (source == null)
            {
                buildingRepairCosts = new List<BuildingRepairCostConfig>();
                Debug.LogWarning("[CityBuildingSystem] BuildingRepairCosts CSV missing.");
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
        }

        private void CheckPhase3Unlock()
        {
            if (UnlockedBuildingCount >= 3 && GamePhaseManager.Current == GamePhase.Phase2)
            {
                GamePhaseManager.Instance?.TryAdvance(GamePhase.Phase3);
                UIManager.Instance?.ShowAnnouncement(Phase3UnlockAnnouncement);
            }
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

        private BuildingBonusConfig FindBonusConfigForTier(string buildingId, int tier)
        {
            BuildingBonusConfig best = null;
            for (int i = 0; i < buildingBonuses.Count; i++)
            {
                BuildingBonusConfig config = buildingBonuses[i];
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
