using System;
using UnityEngine;

namespace FantasyMerchant.City
{
    [Serializable]
    public class BuildingEntryJson
    {
        public string id;
        public string nameTh;
        public string nameEn;
        public string category;
        public int gridW;
        public int gridH;
        public int npcBuyPrice;
        public string npcShopId;
        public int sellBackPrice;
        public int capacity;
        public int incomePerHour;
        public string primaryEffect;
        public int carbonProduction;
        public int carbonOffset;
        public int durability;
        public int sentiment;
        public string secondaryEffect;
        public int unlockLevel;
        public int heroUnlockLevel;
        public int opexGold;
        public int opexIntervalHours;
        /// <summary>V9 §9.2–9.3 (C10, K1) — gold income per game day (paid once in daily settlement on real play days). Missing = 0.</summary>
        public int incomePerDay;
        /// <summary>V9 §9.2–9.4 (C10, K1) — opex per game day (charged once in daily settlement). Missing = 0. Legacy incomePerHour/opexGold are no longer read by the daily path.</summary>
        public int opexPerDay;
    }

    [Serializable]
    public class BuildingDbRootJson
    {
        public int schemaVersion;
        public string source;
        public BuildingEntryJson[] buildings;
    }

    [Serializable]
    public class BuffCapsJson
    {
        public int atkPercent;
        public int defPercent;
        public int critPercent;
        public int staminaPercent;
        public int staminaRegenFlat;
        public int happinessFlat;
        public int allStatsPercent;
        public int tourismPercent;
        public int speedPercent;
        public int cooldownReducePercent;
    }

    [Serializable]
    public class AmusementBuffRowJson
    {
        public string buildingId;
        public int happinessPerCopy;
        public int atkPercentPerCopy;
        public int critPercentPerCopy;
        public int staminaRegenFlatPerCopy;
        public int defPercentPerCopy;
        public int staminaPercentPerCopy;
        public int allStatsPercentIfAny;
        public int maxCopiesForAllStatsBonus;
        public int tourismPercentPerCopy;
        public int speedPercentPerCopy;
        public int cooldownReducePercentPerCopy;
    }

    [Serializable]
    public class BuildingCityBuffRootJson
    {
        public int schemaVersion;
        public string source;
        public BuffCapsJson caps;
        public AmusementBuffRowJson[] perBuilding;
    }

    [Serializable]
    public class BuildingUpgradeRowJson
    {
        public string fromId;
        public string toId;
        public int goldCost;
        public int requiredPlayerLevel;
    }

    [Serializable]
    public class BuildingUpgradeRootJson
    {
        public int schemaVersion;
        public string source;
        public BuildingUpgradeRowJson[] rows;
    }

    [Serializable]
    public class SentimentBandJson
    {
        public int minInclusive;
        public int maxInclusive;
        public string label;
        public float passiveIncomeMultiplier;
        public bool blockProduction;
    }

    [Serializable]
    public class CarbonBandJson
    {
        public int minInclusive;
        public int maxInclusive;
        public string label;
        public int sentimentBonusAllBuildings;
        public int sentimentPenaltyResidential;
        public int sentimentPenaltyAll;
        public bool blockNewBuildings;
        /// <summary>What the traders of Plumhollow and Pearlmere pay for goods from a city with this air; 0 in the file counts as 1.</summary>
        public float traderPriceMultiplier;
    }

    [Serializable]
    public class BuildingRulesRootJson
    {
        public int schemaVersion;
        public string source;
        public SentimentBandJson[] sentimentBands;
        public CarbonBandJson[] carbonBands;
        public string netCarbonFormula;
    }

    public static class BuildingDataCatalog
    {
        private const string BuildingDbPath = "Data/BuildingDB";
        private const string CityBuffPath = "Data/BuildingCityBuffData";
        private const string UpgradePath = "Data/BuildingUpgradeTable";
        private const string RulesPath = "Data/BuildingRules";

        private static bool loaded;
        private static BuildingDbRootJson db;
        private static BuildingCityBuffRootJson cityBuff;
        private static BuildingUpgradeRootJson upgrades;
        private static BuildingRulesRootJson rules;

        public static void EnsureLoaded()
        {
            if (loaded)
            {
                return;
            }

            db = Load<BuildingDbRootJson>(BuildingDbPath);
            cityBuff = Load<BuildingCityBuffRootJson>(CityBuffPath);
            upgrades = Load<BuildingUpgradeRootJson>(UpgradePath);
            rules = Load<BuildingRulesRootJson>(RulesPath);
            loaded = true;
        }

        private static T Load<T>(string path) where T : class
        {
            TextAsset ta = Resources.Load<TextAsset>(path);
            if (ta == null || string.IsNullOrWhiteSpace(ta.text))
            {
                Debug.LogWarning("[BuildingDataCatalog] Missing Resources/" + path);
                return null;
            }

            try
            {
                return JsonUtility.FromJson<T>(ta.text);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[BuildingDataCatalog] Parse failed " + path + ": " + ex.Message);
                return null;
            }
        }

        public static BuildingDbRootJson Database => db;
        public static BuildingCityBuffRootJson CityBuff => cityBuff;
        public static BuildingUpgradeRootJson Upgrades => upgrades;
        public static BuildingRulesRootJson Rules => rules;

        public static bool TryGetBuilding(string buildingId, out BuildingEntryJson entry)
        {
            EnsureLoaded();
            entry = null;
            if (string.IsNullOrWhiteSpace(buildingId) || db?.buildings == null)
            {
                return false;
            }

            for (int i = 0; i < db.buildings.Length; i++)
            {
                BuildingEntryJson b = db.buildings[i];
                if (b != null && string.Equals(b.id, buildingId.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    entry = b;
                    return true;
                }
            }

            return false;
        }

        public static string GetBuildingDisplayName(BuildingEntryJson b)
        {
            if (b == null)
            {
                return string.Empty;
            }

            if (!string.IsNullOrWhiteSpace(b.nameEn))
            {
                return b.nameEn.Trim();
            }

            return string.IsNullOrWhiteSpace(b.id) ? string.Empty : b.id.Trim();
        }

        public static string GetBuildingDisplayName(string buildingId)
        {
            if (TryGetBuilding(buildingId, out BuildingEntryJson b) && b != null)
            {
                return GetBuildingDisplayName(b);
            }

            return string.IsNullOrWhiteSpace(buildingId) ? string.Empty : buildingId.Trim();
        }
    }
}
