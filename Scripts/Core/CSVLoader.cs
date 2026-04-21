// CSVLoader.cs  (v2 — Singleton + เพิ่ม Boss / HeroTypes / Assets loaders)
// โหลด CSV ที่ fix แล้วทุกไฟล์เข้า Runtime Data
// วางไฟล์ CSV ทั้งหมดใน Assets/Resources/Data/

using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

// ===== DATA CLASSES =====

[System.Serializable]
public class MonsterData
{
    public string monsterID, monsterType, levelRange, dropItem, iconPath, notes;
    public int    hp, atk;
    public string dropGoldRange;
    public float  dropRate;
}

[System.Serializable]
public class DungeonFloorData
{
    public string dungeonID, difficulty;
    [CsvHeader("Floor")]
    public int    floorNumber;
    public int    enemyHP, rewardGold, staminaCost;
    public float  rareDropRate;
}

[System.Serializable]
public class StaminaActivityData
{
    public string activityID, activity, reward, risk, notes;
    public int    staminaCost;
    public int    carbonCost; // เพิ่ม: ส่งให้ EnvironmentAffector
}

[System.Serializable]
public class PriceVolatilityData
{
    public string resourceID, resource, volatility, priceRange, trigger, notes;
    public float  basePrice;

    // "All" | "Spring" | "Summer" | "Autumn" | "Winter"
    // ถ้าเว้นว่างหรือไม่มี column → ขายได้ทุกฤดู
    public string seasonAvailable;
}

[System.Serializable]
public class EventSeasonData
{
    public string id, nameTH, type, priceEffect, marketStrategy;
    public int    carbonImpact, durationDays, sentimentScore;
}

[System.Serializable]
public class HeroFatigueData
{
    public string fatigueID, effect, trigger, recoveryMethod;
    public float  staminaRegen, combatEfficiency, costGold;
    [CsvHeader("Time")]
    public float  time_hours;
}

[System.Serializable]
public class BossData
{
    public string bossID, bossName, difficulty, dropItem, special, notes, iconPath;
    public int    level, hp, atk, rewardGold;
    public float  dropRate;
}

[System.Serializable]
public class HeroTypeData
{
    public string heroID, heroType, role, grade, skill, scaling, notes, iconPath;
    public int    baseHP, baseATK, costGold;
}

[System.Serializable]
public class AssetMaintenanceData
{
    public string buildingID, buildingName, repairItemID, iconPath;
    public int    durabilityMax, repairCostGold, repairTimeMinutes;
    public float  decayRatePerCycle;
    public int    repairThresholdPct;
    public string effectIfNotRepaired;
}

[System.Serializable]
public class CityPassiveIncomeData
{
    public string buildingID, building, passiveIncome, upkeep, effect, iconPath;
    public int cost, capPct, passiveIncome_num;
}

[System.Serializable]
public class RecoveryServiceData
{
    public string serviceID, serviceName, effect, notes;
    public float fatigueReduce, staminaRestore, duration;
    public int cost;
}

[System.Serializable]
public class UtilityItemData
{
    public string utilityItemID, nameTH, effectType, iconPath, notes;
    public int growthDays, yieldBonus, goldCostModifierPct;
}

[System.Serializable]
public class EquipmentItemData
{
    public string equipmentItemID, nameTH, role, repairItem1ID, repairItem2ID, iconPath;
    public int maxDurability, lossNormal, lossDungeon, lossBoss;
    public int repairItem1Qty, repairItem2Qty, repairGoldCost, maxUpgradeLevel;
    public float baseAtkBonusPct, baseDefBonusPct;
}

[System.Serializable]
public class UpgradeRecipeData
{
    public string upgradeID, targetEquipmentID, material1ID, material2ID, notes;
    public int level, goldCost, material1Qty, material2Qty, durabilityBonus;
    public float atkBonusPct, defBonusPct;
}

[System.Serializable]
public class HeroGradeRollData
{
    public string catalystItemID, grade, nameTH, notes;
    public int weight;
}

// ===== MAIN LOADER (Singleton) =====

public class CSVLoader : MonoBehaviour
{
    public static CSVLoader Instance { get; private set; }

    // Runtime collections
    public List<MonsterData>         Monsters       { get; private set; }
    public List<DungeonFloorData>    DungeonFloors  { get; private set; }
    public List<StaminaActivityData> Activities     { get; private set; }
    public List<PriceVolatilityData> Prices         { get; private set; }
    public List<EventSeasonData>     Events         { get; private set; }
    public List<HeroFatigueData>     FatigueLevels  { get; private set; }
    public List<BossData>            Bosses         { get; private set; }
    public List<HeroTypeData>        HeroTypes      { get; private set; }
    public List<AssetMaintenanceData> Assets        { get; private set; }
    public List<CraftingRecipeData>  CraftingRecipes { get; private set; }
    public List<CityPassiveIncomeData> CityPassiveIncomes { get; private set; }
    public List<RecoveryServiceData> RecoveryServices { get; private set; }
    public List<UtilityItemData> UtilityItems { get; private set; }
    public List<EquipmentItemData> EquipmentItems { get; private set; }
    public List<UpgradeRecipeData> UpgradeRecipes { get; private set; }
    public List<HeroGradeRollData> HeroGradeRolls { get; private set; }

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadAll();
    }

    void LoadAll()
    {
        Monsters      = LoadMonsters();
        DungeonFloors = LoadDungeons();
        Activities    = LoadStamina();
        Prices        = LoadPrices();
        Events        = LoadEvents();
        FatigueLevels = LoadFatigue();
        Bosses        = LoadBosses();
        HeroTypes     = LoadHeroTypes();
        Assets        = LoadAssets();
        CraftingRecipes = LoadCraftingRecipes();
        CityPassiveIncomes = LoadCityPassiveIncome();
        RecoveryServices = LoadRecoveryServices();
        UtilityItems = LoadUtilityItems();
        EquipmentItems = LoadEquipmentItems();
        UpgradeRecipes = LoadUpgradeRecipes();
        HeroGradeRolls = LoadHeroGradeRolls();

        Debug.Log($"[CSVLoader] โหลดครบ: " +
                  $"Monster={Monsters.Count} Dungeon={DungeonFloors.Count} " +
                  $"Activity={Activities.Count} Price={Prices.Count} " +
                  $"Event={Events.Count} Fatigue={FatigueLevels.Count} " +
                  $"Boss={Bosses.Count} Hero={HeroTypes.Count} Asset={Assets.Count} Craft={CraftingRecipes.Count} " +
                  $"CityIncome={CityPassiveIncomes.Count} Recovery={RecoveryServices.Count} " +
                  $"Utility={UtilityItems.Count} Equipment={EquipmentItems.Count} Upgrade={UpgradeRecipes.Count} " +
                  $"HeroGradeRoll={HeroGradeRolls.Count}");

        ValidateLoadedData();
    }

    // ===== HELPERS =====

    static string[] GetLines(string resourcePath)
    {
        var asset = Resources.Load<TextAsset>(resourcePath);
        if (asset != null)
            return asset.text.Replace("\r\n", "\n").Split('\n');

        string fileName = Path.GetFileName(resourcePath) + ".csv";
        string[] fallbackPaths =
        {
            Path.Combine(Application.dataPath, "Resources", "Data", fileName),
            Path.Combine(Application.dataPath, "Data", fileName),
            Path.Combine(Directory.GetCurrentDirectory(), "Data", fileName),
            Path.Combine(Directory.GetCurrentDirectory(), "Assets", "Resources", "Data", fileName),
        };

        foreach (var fallbackPath in fallbackPaths)
        {
            if (!File.Exists(fallbackPath)) continue;
            try
            {
                return File.ReadAllText(fallbackPath).Replace("\r\n", "\n").Split('\n');
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[CSVLoader] อ่าน fallback csv ไม่สำเร็จ: {fallbackPath} | {ex.Message}");
            }
        }

        Debug.LogError($"[CSVLoader] ไม่พบ {resourcePath} ทั้งใน Resources/ และ fallback file paths");
        return System.Array.Empty<string>();
    }

    static string[] SplitRow(string line)
    {
        // [B10 FIX] เดิม: ใช้ start index ร่วมกับการ skip '"' ด้วย continue
        // → เมื่อเจอ " จะข้ามตัวอักษรนั้น แต่ start ยังชี้ก่อนหน้า " → Substring ยาวเกิน
        // แก้: สะสม characters ลง buffer แทนการใช้ Substring
        var result  = new List<string>();
        var current = new System.Text.StringBuilder();
        bool inQ    = false;
        for (int i = 0; i < line.Length; i++)
        {
            char ch = line[i];
            if (ch == '"')
            {
                // Handle escaped double-quote inside quoted field (""")
                if (inQ && i + 1 < line.Length && line[i + 1] == '"')
                {
                    current.Append('"');
                    i++; // skip escaped quote
                    continue;
                }
                inQ = !inQ;
                continue; // don't add the quote itself
            }
            if (ch == ',' && !inQ)
            {
                result.Add(current.ToString().Trim());
                current.Clear();
            }
            else
            {
                current.Append(ch);
            }
        }
        result.Add(current.ToString().Trim());
        return result.ToArray();
    }

    static float ParseFloat(string s)
    {
        s = ExtractNumericToken(s);
        return float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out float v) ? v : 0f;
    }

    static int ParseInt(string s)
    {
        s = ExtractNumericToken(s);
        return int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out int v) ? v : 0;
    }

    static string ExtractNumericToken(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return "0";
        string cleaned = s.Trim().Replace("%", "").Replace(",", "");
        var match = Regex.Match(cleaned, @"[-+]?\d+(\.\d+)?");
        return match.Success ? match.Value : "0";
    }

    // ===== LOADERS =====

    static List<MonsterData> LoadMonsters()
    {
        var list  = new List<MonsterData>();
        var lines = GetLines("Data/Fixed_Monster_Types");
        for (int i = 1; i < lines.Length; i++)
        {
            var c = SplitRow(lines[i]);
            if (c.Length < 9 || string.IsNullOrWhiteSpace(c[0])) continue;
            list.Add(new MonsterData
            {
                monsterID    = c[0], monsterType  = c[1], levelRange = c[2],
                hp           = ParseInt(c[3]),   atk       = ParseInt(c[4]),
                dropGoldRange = c[5].Trim(),
                dropItem     = c[6].Trim(),
                dropRate     = ParseFloat(c[7]),
                notes        = c[8].Trim(),
                iconPath     = c.Length > 9 ? c[9].Trim() : ""
            });
        }
        return list;
    }

    static List<DungeonFloorData> LoadDungeons()
        => CsvReflectionMapper.LoadFromResources<DungeonFloorData>(
            "Data/Fixed_Dungeon_Table",
            row => !string.IsNullOrWhiteSpace(row.dungeonID) && row.dungeonID.StartsWith("DN"));

    static List<StaminaActivityData> LoadStamina()
    {
        var list  = new List<StaminaActivityData>();
        var lines = GetLines("Data/Fixed_Stamina_Cost");
        for (int i = 1; i < lines.Length; i++)
        {
            var c = SplitRow(lines[i]);
            if (c.Length < 6 || string.IsNullOrWhiteSpace(c[0])) continue;
            list.Add(new StaminaActivityData
            {
                activityID  = c[0], activity    = c[1].Trim(),
                staminaCost = (int)ParseFloat(c[2]),
                reward      = c[3].Trim(), risk = c[4].Trim(), notes = c[5].Trim(),
                // carbon: estimate จาก stamina cost ถ้าไม่มีใน CSV
                carbonCost  = c.Length > 6 ? ParseInt(c[6]) : (int)(ParseFloat(c[2]) * 0.1f)
            });
        }
        return list;
    }

    static List<PriceVolatilityData> LoadPrices()
    {
        var list  = new List<PriceVolatilityData>();
        var lines = GetLines("Data/Fixed_Price_Volatility");
        for (int i = 1; i < lines.Length; i++)
        {
            var c = SplitRow(lines[i]);
            if (c.Length < 7 || string.IsNullOrWhiteSpace(c[0])) continue;
            // skip comment rows
            if (!c[0].StartsWith("RS") || c[0].Length > 5) continue;
            list.Add(new PriceVolatilityData
            {
                resourceID      = c[0], resource        = c[1].Trim(),
                basePrice       = ParseFloat(c[2]),     volatility      = c[3].Trim(),
                priceRange      = c[4].Trim(),          trigger         = c[5].Trim(),
                notes           = c[6].Trim(),
                seasonAvailable = c.Length > 7 ? c[7].Trim() : "All" // fallback = ขายได้ทุกฤดู
            });
        }
        return list;
    }

    static List<EventSeasonData> LoadEvents()
    {
        var list  = new List<EventSeasonData>();
        var lines = GetLines("Data/Fixed_Events_Season");
        for (int i = 1; i < lines.Length; i++)
        {
            var c = SplitRow(lines[i]);
            if (c.Length < 8 || string.IsNullOrWhiteSpace(c[0])) continue;
            list.Add(new EventSeasonData
            {
                id             = c[0], nameTH         = c[1].Trim(),
                type           = c[2].Trim(),
                carbonImpact   = ParseInt(c[3]),
                durationDays   = ParseInt(c[4]),
                sentimentScore = ParseInt(c[5]),
                priceEffect    = c[6].Trim(), marketStrategy = c[7].Trim()
            });
        }
        return list;
    }

    static List<HeroFatigueData> LoadFatigue()
        => CsvReflectionMapper.LoadFromResources<HeroFatigueData>(
            "Data/Fixed_Hero_Fatigue",
            row => !string.IsNullOrWhiteSpace(row.fatigueID) && row.fatigueID.StartsWith("FTG"));

    static List<BossData> LoadBosses()
    {
        var list = CsvReflectionMapper.LoadFromResources<BossData>(
            "Data/Fixed_Boss_Types",
            row => !string.IsNullOrWhiteSpace(row.bossID) && row.bossID.StartsWith("BS"));

        for (int i = 0; i < list.Count; i++)
            list[i].level = i + 1;

        return list;
    }

    static List<HeroTypeData> LoadHeroTypes()
        => CsvReflectionMapper.LoadFromResources<HeroTypeData>(
            "Data/Fixed_Hero_Types",
            row => !string.IsNullOrWhiteSpace(row.heroID) && row.heroID.StartsWith("HR"));

    static List<AssetMaintenanceData> LoadAssets()
    {
        var list  = new List<AssetMaintenanceData>();
        var lines = GetLines("Data/Fixed_Assets_Maintenance");
        for (int i = 1; i < lines.Length; i++)
        {
            var c = SplitRow(lines[i]);
            if (c.Length < 10 || string.IsNullOrWhiteSpace(c[0]) || !c[0].StartsWith("BLD")) continue;
            // parse decay rate: "-1 / 2 นาที" → 1f
            float decay = 1f;
            if (c[3].Contains("-")) decay = ParseFloat(c[3].Split('/')[0].Replace("-","").Trim());
            int threshold = ParseInt(c[4].Replace("<","").Trim());

            list.Add(new AssetMaintenanceData
            {
                buildingID           = c[0], buildingName  = c[1].Trim(),
                durabilityMax        = ParseInt(c[2]),
                decayRatePerCycle    = decay,
                repairThresholdPct   = threshold,
                repairCostGold       = ParseInt(c[5]),
                repairTimeMinutes    = ParseInt(c[6].Replace(" นาที","")),
                effectIfNotRepaired  = c[7].Trim(),
                repairItemID         = c[8].Trim(),
                iconPath             = c.Length > 9 ? c[9].Trim() : ""
            });
        }
        return list;
    }

    static List<CraftingRecipeData> LoadCraftingRecipes()
        => CsvReflectionMapper.LoadFromResources<CraftingRecipeData>(
            "Data/Fixed_Crafting_Recipes",
            row => !string.IsNullOrWhiteSpace(row.recipeID) && row.recipeID.StartsWith("CR"));

    static List<CityPassiveIncomeData> LoadCityPassiveIncome()
    {
        var list = new List<CityPassiveIncomeData>();
        var lines = GetLines("Data/Fixed_City_Passive_Income");
        for (int i = 1; i < lines.Length; i++)
        {
            var c = SplitRow(lines[i]);
            if (c.Length < 9 || string.IsNullOrWhiteSpace(c[0]) || !c[0].StartsWith("BLD")) continue;
            list.Add(new CityPassiveIncomeData
            {
                buildingID = c[0].Trim(),
                building = c[1].Trim(),
                cost = ParseInt(c[2]),
                passiveIncome = c[3].Trim(),
                capPct = ParseInt(c[4]),
                upkeep = c[5].Trim(),
                effect = c[6].Trim(),
                iconPath = c[7].Trim(),
                passiveIncome_num = ParseInt(c[8])
            });
        }
        return list;
    }

    static List<RecoveryServiceData> LoadRecoveryServices()
    {
        var list = new List<RecoveryServiceData>();
        var lines = GetLines("Data/Fixed_Recovery_City");
        for (int i = 1; i < lines.Length; i++)
        {
            var c = SplitRow(lines[i]);
            if (c.Length < 8 || string.IsNullOrWhiteSpace(c[0])) continue;
            if (!(c[0].StartsWith("SE") || c[0].StartsWith("SV") || c[0].StartsWith("EV"))) continue;

            list.Add(new RecoveryServiceData
            {
                serviceID = c[0].Trim(),
                serviceName = c[1].Trim(),
                effect = c[2].Trim(),
                fatigueReduce = ParseFloat(c[3]),
                staminaRestore = ParseFloat(c[4]),
                cost = ParseInt(c[5]),
                duration = ParseFloat(c[6]),
                notes = c[7].Trim()
            });
        }
        return list;
    }

    static List<UtilityItemData> LoadUtilityItems()
        => CsvReflectionMapper.LoadFromResources<UtilityItemData>(
            "Data/Fixed_Utility_Items",
            row => !string.IsNullOrWhiteSpace(row.utilityItemID) && row.utilityItemID.StartsWith("UT"));

    static List<EquipmentItemData> LoadEquipmentItems()
        => CsvReflectionMapper.LoadFromResources<EquipmentItemData>(
            "Data/Fixed_Equipment_Items",
            row => !string.IsNullOrWhiteSpace(row.equipmentItemID) && row.equipmentItemID.StartsWith("EQ"));

    static List<UpgradeRecipeData> LoadUpgradeRecipes()
        => CsvReflectionMapper.LoadFromResources<UpgradeRecipeData>(
            "Data/Fixed_Upgrade_Recipes",
            row => !string.IsNullOrWhiteSpace(row.upgradeID) && row.upgradeID.StartsWith("UPG_"));

    static List<HeroGradeRollData> LoadHeroGradeRolls()
        => CsvReflectionMapper.LoadFromResources<HeroGradeRollData>(
            "Data/Fixed_Hero_Grade_Rolls",
            row => !string.IsNullOrWhiteSpace(row.catalystItemID) && row.weight > 0);

    // ===== QUERY HELPERS =====

    public MonsterData GetMonster(string id)
        => Monsters?.FirstOrDefault(m => m.monsterID == id);

    public DungeonFloorData GetDungeonFloor(string id)
        => DungeonFloors?.FirstOrDefault(d => d.dungeonID == id);

    public PriceVolatilityData GetPrice(string resourceID)
        => Prices?.FirstOrDefault(p => p.resourceID == resourceID);

    public BossData GetBoss(string id)
        => Bosses?.FirstOrDefault(b => b.bossID == id);

    public HeroTypeData GetHeroType(string id)
        => HeroTypes?.FirstOrDefault(h => h.heroID == id);

    public StaminaActivityData GetActivity(string id)
        => Activities?.FirstOrDefault(a => a.activityID == id);

    public CraftingRecipeData GetCraftingRecipe(string recipeID)
        => CraftingRecipes?.FirstOrDefault(r => r.recipeID == recipeID);

    public UtilityItemData GetUtilityItem(string id)
        => UtilityItems?.FirstOrDefault(u => u.utilityItemID == id);

    public EquipmentItemData GetEquipmentItem(string id)
        => EquipmentItems?.FirstOrDefault(e => e.equipmentItemID == id);

    public UpgradeRecipeData GetUpgradeRecipe(string equipmentID, int level)
        => UpgradeRecipes?.FirstOrDefault(r => r.targetEquipmentID == equipmentID && r.level == level);

    public List<HeroGradeRollData> GetHeroGradeRolls(string catalystItemID)
        => HeroGradeRolls?.Where(r => r.catalystItemID == catalystItemID).ToList() ?? new List<HeroGradeRollData>();

    public MonsterData RollMonsterDrop(string monsterID)
    {
        var m = GetMonster(monsterID);
        return (m != null && Random.value <= m.dropRate) ? m : null;
    }

    void ValidateLoadedData()
    {
        ValidatePrices();
        ValidateBosses();
        ValidateHeroTypes();
        ValidateAssets();
        ValidateHeroGradeRolls();
    }

    void ValidatePrices()
    {
        for (int i = 0; i < (Prices?.Count ?? 0); i++)
        {
            var row = Prices[i];
            if (row == null) continue;
            int csvRow = i + 2;
            if (string.IsNullOrWhiteSpace(row.resourceID) || string.IsNullOrWhiteSpace(row.resource))
                Debug.LogWarning($"[CSVLoader][Fixed_Price_Volatility.csv:{csvRow}] resourceID/resource ว่าง");
            if (row.basePrice <= 0f)
                Debug.LogWarning($"[CSVLoader][Fixed_Price_Volatility.csv:{csvRow}] basePrice ไม่ถูกต้องสำหรับ {row.resourceID}");
        }
    }

    void ValidateBosses()
    {
        for (int i = 0; i < (Bosses?.Count ?? 0); i++)
        {
            var row = Bosses[i];
            if (row == null) continue;
            int csvRow = i + 2;
            if (string.IsNullOrWhiteSpace(row.bossID) || string.IsNullOrWhiteSpace(row.bossName))
                Debug.LogWarning($"[CSVLoader][Fixed_Boss_Types.csv:{csvRow}] bossID/bossName ว่าง");
            if (row.hp <= 0 || row.atk <= 0)
                Debug.LogWarning($"[CSVLoader][Fixed_Boss_Types.csv:{csvRow}] hp/atk ไม่ถูกต้องสำหรับ {row.bossID}");
            if (string.IsNullOrWhiteSpace(row.dropItem))
                Debug.LogWarning($"[CSVLoader][Fixed_Boss_Types.csv:{csvRow}] dropItem ว่างสำหรับ {row.bossID}");
        }
    }

    void ValidateHeroTypes()
    {
        for (int i = 0; i < (HeroTypes?.Count ?? 0); i++)
        {
            var row = HeroTypes[i];
            if (row == null) continue;
            int csvRow = i + 2;
            if (string.IsNullOrWhiteSpace(row.heroID) || string.IsNullOrWhiteSpace(row.heroType))
                Debug.LogWarning($"[CSVLoader][Fixed_Hero_Types.csv:{csvRow}] heroID/heroType ว่าง");
            if (row.baseHP <= 0 || row.baseATK <= 0)
                Debug.LogWarning($"[CSVLoader][Fixed_Hero_Types.csv:{csvRow}] baseHP/baseATK ไม่ถูกต้องสำหรับ {row.heroID}");
            if (string.IsNullOrWhiteSpace(row.grade))
                Debug.LogWarning($"[CSVLoader][Fixed_Hero_Types.csv:{csvRow}] grade ว่างสำหรับ {row.heroID}");
        }
    }

    void ValidateAssets()
    {
        for (int i = 0; i < (Assets?.Count ?? 0); i++)
        {
            var row = Assets[i];
            if (row == null) continue;
            int csvRow = i + 2;
            if (string.IsNullOrWhiteSpace(row.buildingID) || string.IsNullOrWhiteSpace(row.buildingName))
                Debug.LogWarning($"[CSVLoader][Fixed_Assets_Maintenance.csv:{csvRow}] buildingID/buildingName ว่าง");
            if (row.durabilityMax <= 0)
                Debug.LogWarning($"[CSVLoader][Fixed_Assets_Maintenance.csv:{csvRow}] durabilityMax ไม่ถูกต้องสำหรับ {row.buildingID}");
        }
    }

    void ValidateHeroGradeRolls()
    {
        for (int i = 0; i < (HeroGradeRolls?.Count ?? 0); i++)
        {
            var row = HeroGradeRolls[i];
            if (row == null) continue;
            int csvRow = i + 2;
            if (string.IsNullOrWhiteSpace(row.catalystItemID))
                Debug.LogWarning($"[CSVLoader][Fixed_Hero_Grade_Rolls.csv:{csvRow}] catalystItemID ว่าง");
            if (string.IsNullOrWhiteSpace(row.grade))
                Debug.LogWarning($"[CSVLoader][Fixed_Hero_Grade_Rolls.csv:{csvRow}] grade ว่างสำหรับ catalyst {row.catalystItemID}");
            if (row.weight <= 0)
                Debug.LogWarning($"[CSVLoader][Fixed_Hero_Grade_Rolls.csv:{csvRow}] weight ต้องมากกว่า 0");
        }
    }
}
