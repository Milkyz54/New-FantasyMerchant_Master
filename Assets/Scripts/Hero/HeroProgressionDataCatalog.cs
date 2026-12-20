using System;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    [Serializable]
    public class MonsterKillExpRowJson
    {
        public string monsterTypeId;
        public int exp;
    }

    [Serializable]
    public class HeroProgressionRootJson
    {
        public int schemaVersion;
        public int maxLevel;
        public int[] levelThresholds;
        public MonsterKillExpRowJson[] dungeonKillExp;
        public int maxStaminaBase;
        public int maxStaminaPerLevel;
        public int swapCooldownSeconds;
        public int sitRestStaminaPerTick;
        public float sitRestTickIntervalSeconds;
    }

    [Serializable]
    public class HeroRosterEntryJson
    {
        public string id;
        public string name;
        public string grade;
        public int baseHP;
        public int baseATK;
        public float atkScaling;
        public string unlockType;
        public int gacha_weight;
    }

    [Serializable]
    public class HeroRosterRootJson
    {
        public int schemaVersion;
        public HeroRosterEntryJson[] heroes;
    }

    [Serializable]
    public class GrowDaysExpRowJson
    {
        public int growDays;
        public int exp;
    }

    [Serializable]
    public class CropSkillOverrideRowJson
    {
        public string cropId;
        public int plantExp;
        public int harvestExp;
    }

    [Serializable]
    public class FishTypeExpRowJson
    {
        public string fishTypeId;
        public int exp;
    }

    [Serializable]
    public class SkillMilestoneBonusJson
    {
        public int level;
        public string type;
        public float value;
    }

    [Serializable]
    public class FarmingSkillConfigJson
    {
        public int maxLevel;
        public int[] levelThresholds;
        public GrowDaysExpRowJson[] plantExpByGrowDays;
        public GrowDaysExpRowJson[] harvestExpByGrowDays;
        public CropSkillOverrideRowJson[] cropOverrides;
        public SkillMilestoneBonusJson[] milestoneBonuses;
    }

    [Serializable]
    public class FishingSkillConfigJson
    {
        public int maxLevel;
        public int[] levelThresholds;
        public FishTypeExpRowJson[] catchExpByFishType;
        public SkillMilestoneBonusJson[] milestoneBonuses;
    }

    [Serializable]
    public class SkillProgressionRootJson
    {
        public int schemaVersion;
        public FarmingSkillConfigJson farming;
        public FishingSkillConfigJson fishing;
    }

    [Serializable]
    public class ZincraeSpawnRootJson
    {
        public int schemaVersion;
        public float spawnChancePerNightMarket;
        public float bossHeartDropChance;
        public int bossHeartDropAmount;
        public string activeOnlyDuring;
        public string spawnPointTag;
        public bool randomizeSpawnPoint;
    }

    [Serializable]
    public class MushroomHeartRowJson
    {
        public string itemId;
        public int hearts;
    }

    [Serializable]
    public class FriendshipTierRowJson
    {
        public int min;
        public int max;
        public string label;
    }

    [Serializable]
    public class ZincraeFriendshipRootJson
    {
        public int schemaVersion;
        public int maxHearts;
        public int giftsPerVisit;
        public MushroomHeartRowJson[] mushroomHearts;
        public FriendshipTierRowJson[] friendshipTiers;
    }

    [Serializable]
    public class DurabilityRepairTierJson
    {
        public int damageMinPct;
        public int damageMaxPct;
        public int gold;
        public int ironOre;
        public int stoneOre;
    }

    [Serializable]
    public class DurabilityLossPerActionJson
    {
        public int weapon_attack;
        public int armor_hit;
        public int ring_passive;
        public int tool_use;
        public int golden_scissors;
    }

    [Serializable]
    public class DurabilityRepairRootJson
    {
        public int schemaVersion;
        public int maxDurability;
        public int repairRestoresTo;
        public int[] repairCostByUpgradeLevel;
        public string repairMaterial;
        public DurabilityLossPerActionJson durabilityLossPerAction;
        public int ringDecayIntervalSeconds;
        public int brokenThreshold;
        public int warningThreshold;
        public DurabilityRepairTierJson[] repairTiers;
        public string[] allowedItemTypes;
        public string[] repairMaterials;
    }

    [Serializable]
    public class UpgradeCostByWeaponTierJson
    {
        public int[] Common;
        public int[] Rare;
        public int[] Epic;
        public int[] Legendary;
    }

    [Serializable]
    public class EquipmentUpgradeRootJson
    {
        public int schemaVersion;
        public int maxTier;
        public UpgradeCostByWeaponTierJson upgradeCostByWeaponTier;
        public int[] upgradeCostGold;
        public float[] atkMultPerTier;
        public float[] defMultPerTier;
        public int defenseHalfDamageAt;
        public float[] successRatePerTier;
        public string failPenalty;
        public bool tierRegressionOnFail;
        public int tierRegressionAmount;
    }

    /// <summary>Loads Hero System JSON from Resources/Data (HS1).</summary>
    public static class HeroProgressionDataCatalog
    {
        private const string HeroProgressionPath = "Data/HeroProgressionData";
        private const string HeroRosterPath = "Data/HeroRosterData";
        private const string SkillProgressionPath = "Data/SkillProgressionData";
        private const string ZincraeSpawnPath = "Data/ZincraeSpawnData";
        private const string ZincraeFriendshipPath = "Data/ZincraeFriendshipData";
        private const string DurabilityRepairPath = "Data/DurabilityRepairData";
        private const string EquipmentUpgradePath = "Data/EquipmentUpgradeData";

        private static bool loaded;
        private static HeroProgressionRootJson heroProgression;
        private static HeroRosterRootJson heroRoster;
        private static SkillProgressionRootJson skillProgression;
        private static ZincraeSpawnRootJson zincraeSpawn;
        private static ZincraeFriendshipRootJson zincraeFriendship;
        private static DurabilityRepairRootJson durabilityRepair;
        private static EquipmentUpgradeRootJson equipmentUpgrade;

        public static void EnsureLoaded()
        {
            if (loaded)
            {
                return;
            }

            heroProgression = Load<HeroProgressionRootJson>(HeroProgressionPath);
            heroRoster = Load<HeroRosterRootJson>(HeroRosterPath);
            skillProgression = Load<SkillProgressionRootJson>(SkillProgressionPath);
            zincraeSpawn = Load<ZincraeSpawnRootJson>(ZincraeSpawnPath);
            zincraeFriendship = Load<ZincraeFriendshipRootJson>(ZincraeFriendshipPath);
            durabilityRepair = Load<DurabilityRepairRootJson>(DurabilityRepairPath);
            equipmentUpgrade = Load<EquipmentUpgradeRootJson>(EquipmentUpgradePath);
            loaded = true;
        }

        public static void ResetForTests()
        {
            loaded = false;
            heroProgression = null;
            heroRoster = null;
            skillProgression = null;
            zincraeSpawn = null;
            zincraeFriendship = null;
            durabilityRepair = null;
            equipmentUpgrade = null;
        }

        public static HeroProgressionRootJson HeroProgression => Get(ref heroProgression, HeroProgressionPath);
        public static HeroRosterRootJson HeroRoster => Get(ref heroRoster, HeroRosterPath);
        public static SkillProgressionRootJson SkillProgression => Get(ref skillProgression, SkillProgressionPath);
        public static ZincraeSpawnRootJson ZincraeSpawn => Get(ref zincraeSpawn, ZincraeSpawnPath);
        public static ZincraeFriendshipRootJson ZincraeFriendship => Get(ref zincraeFriendship, ZincraeFriendshipPath);
        public static DurabilityRepairRootJson DurabilityRepair => Get(ref durabilityRepair, DurabilityRepairPath);
        public static EquipmentUpgradeRootJson EquipmentUpgrade => Get(ref equipmentUpgrade, EquipmentUpgradePath);

        private static T Get<T>(ref T cache, string path) where T : class
        {
            EnsureLoaded();
            if (cache != null)
            {
                return cache;
            }

            cache = Load<T>(path);
            return cache;
        }

        private static T Load<T>(string path) where T : class
        {
            TextAsset ta = Resources.Load<TextAsset>(path);
            if (ta == null || string.IsNullOrWhiteSpace(ta.text))
            {
                Debug.LogWarning("[HeroProgressionDataCatalog] Missing Resources/" + path);
                return null;
            }

            try
            {
                return JsonUtility.FromJson<T>(ta.text);
            }
            catch (Exception ex)
            {
                Debug.LogError("[HeroProgressionDataCatalog] Parse failed " + path + ": " + ex.Message);
                return null;
            }
        }
    }
}
