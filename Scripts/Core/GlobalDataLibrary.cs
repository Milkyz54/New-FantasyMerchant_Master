// GlobalDataLibrary.cs
// คลังข้อมูลกลาง — ค้นหา ItemID → ชื่อ / Icon / ราคาฐาน ได้ทันที
// ใช้ร่วมกับ CSVLoader; ต้องวาง GameObject นี้ไว้ใน Scene ก่อน CSVLoader ทำงาน

using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// ==================== Meta Records ====================

[System.Serializable]
public class ItemMeta
{
    public string itemID;
    public string nameTH;
    public string iconPath;
    public float  basePrice;
    public string category; // "resource" | "consumable" | "gear" | "building_mat"
}

[System.Serializable]
public class BuildingMeta
{
    public string buildingID;
    public string nameTH;
    public string iconPath;
    public int    passiveIncomePerSec;
    public int    upkeepPerSec;
    public int    maxDurability;
    public float  decayRatePerTick;   // หน่วยเดียวกับ Maintenance Cycle (ทุก 2 นาที)
    public int    repairThresholdPct;
    public int    repairGoldCost;
    public string repairItemID;
}

[System.Serializable]
public class HeroMeta
{
    public string heroID;
    public string nameTH;
    public string iconPath;
    public string role;
    public string grade;
    public int    baseHP;
    public int    baseATK;
}

[System.Serializable]
public class ServiceMeta
{
    public string serviceID;
    public string nameTH;
    public float  fatigueReducePct;
    public float  staminaRestore;
    public int    goldCost;
    public float  durationMinutes;
}

// ==================== Main Library ====================

public class GlobalDataLibrary : MonoBehaviour
{
    public static GlobalDataLibrary Instance { get; private set; }

    // Dictionaries สำหรับ O(1) lookup
    public Dictionary<string, ItemMeta>     Items     { get; private set; } = new();
    public Dictionary<string, BuildingMeta> Buildings { get; private set; } = new();
    public Dictionary<string, HeroMeta>     Heroes    { get; private set; } = new();
    public Dictionary<string, ServiceMeta>  Services  { get; private set; } = new();

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // เรียกหลังจาก CSVLoader โหลดเสร็จ (ใน Start หรือ event)
    public void BuildFromCSV(CSVLoader csv)
    {
        Items.Clear();
        Buildings.Clear();
        Heroes.Clear();
        Services.Clear();

        BuildResourceItems(csv);
        BuildBuildingMeta(csv);
        BuildHeroMeta(csv);
        BuildServiceMeta(csv);
        Debug.Log($"[GlobalDataLibrary] Items={Items.Count} Buildings={Buildings.Count} " +
                  $"Heroes={Heroes.Count} Services={Services.Count}");
    }

    // ===== ITEMS (จาก PriceVolatility + ItemSinks) =====
    void BuildResourceItems(CSVLoader csv)
    {
        if (csv?.Prices == null) return;
        foreach (var p in csv.Prices)
        {
            if (string.IsNullOrWhiteSpace(p.resourceID) || p.resourceID == "RS001") continue;
            if (p.basePrice <= 0f || string.IsNullOrWhiteSpace(p.resource)) continue;
            EnsureItemMeta(p.resourceID, p.resource, p.basePrice, $"Icons/Resource/{p.resourceID}", "resource");
        }

        foreach (var asset in csv.Assets ?? Enumerable.Empty<AssetMaintenanceData>())
        {
            if (asset == null || string.IsNullOrWhiteSpace(asset.repairItemID)) continue;
            EnsureItemMeta(asset.repairItemID, GetDefaultItemName(asset.repairItemID), 80f,
                $"Icons/Item/{asset.repairItemID}", "building_mat");
        }

        foreach (var recipe in csv.CraftingRecipes ?? Enumerable.Empty<CraftingRecipeData>())
        {
            if (recipe == null) continue;

            EnsureItemMeta(recipe.outputItemID, recipe.outputNameTH, Mathf.Max(1f, recipe.goldCost),
                $"Icons/Item/{recipe.outputItemID}", InferCategory(recipe.outputItemID));

            EnsureCraftIngredient(recipe.input1ID);
            EnsureCraftIngredient(recipe.input2ID);
            EnsureCraftIngredient(recipe.input3ID);
        }

        foreach (var monster in csv.Monsters ?? Enumerable.Empty<MonsterData>())
            EnsureDropItems(monster?.dropItem);

        foreach (var boss in csv.Bosses ?? Enumerable.Empty<BossData>())
            EnsureDropItems(boss?.dropItem);

        foreach (var utility in csv.UtilityItems ?? Enumerable.Empty<UtilityItemData>())
        {
            if (utility == null || string.IsNullOrWhiteSpace(utility.utilityItemID)) continue;
            EnsureItemMeta(utility.utilityItemID, utility.nameTH, Mathf.Max(1f, 60f),
                utility.iconPath, "utility");
        }

        foreach (var equipment in csv.EquipmentItems ?? Enumerable.Empty<EquipmentItemData>())
        {
            if (equipment == null || string.IsNullOrWhiteSpace(equipment.equipmentItemID)) continue;
            EnsureItemMeta(equipment.equipmentItemID, equipment.nameTH, Mathf.Max(1f, 180f),
                equipment.iconPath, "equipment");
        }

        var defaults = new Dictionary<string, float>
        {
            ["BH001"] = 220f,
            ["BH002"] = 480f,
            ["BH003"] = 960f,
            ["IS_001"] = 500f,
            ["IS_002"] = 2000f,
            ["IS_003"] = 1500f,
            ["IS_004"] = 1000f,
            ["IS_005"] = 5000f,
            ["RP009"] = 50f,
            ["RP010"] = 80f,
        };
        foreach (var kv in defaults)
        {
            EnsureItemMeta(kv.Key, GetDefaultItemName(kv.Key), kv.Value,
                $"Icons/Item/{kv.Key}", InferCategory(kv.Key));
        }
    }

    // ===== BUILDINGS (จาก Fixed_Assets_Maintenance + Fixed_City_Passive_Income) =====
    void BuildBuildingMeta(CSVLoader csv)
    {
        if (csv?.Assets == null) return;

        foreach (var asset in csv.Assets)
        {
            if (asset == null || string.IsNullOrWhiteSpace(asset.buildingID)) continue;
            var income = csv.CityPassiveIncomes?.Find(x => x.buildingID == asset.buildingID);

            Buildings[asset.buildingID] = new BuildingMeta
            {
                buildingID = asset.buildingID,
                nameTH = asset.buildingName,
                iconPath = string.IsNullOrWhiteSpace(asset.iconPath) ? $"Icons/Building/{asset.buildingID}" : asset.iconPath,
                passiveIncomePerSec = income?.passiveIncome_num ?? 0,
                upkeepPerSec = income != null ? ExtractPerDayValue(income.upkeep) : 0,
                maxDurability = asset.durabilityMax,
                decayRatePerTick = asset.decayRatePerCycle,
                repairThresholdPct = asset.repairThresholdPct,
                repairGoldCost = asset.repairCostGold,
                repairItemID = asset.repairItemID
            };
        }
    }

    // ===== HEROES (จาก Fixed_Hero_Types) =====
    void BuildHeroMeta(CSVLoader csv)
    {
        if (csv?.HeroTypes == null) return;
        foreach (var hero in csv.HeroTypes)
        {
            if (hero == null || string.IsNullOrWhiteSpace(hero.heroID)) continue;
            Heroes[hero.heroID] = new HeroMeta
            {
                heroID = hero.heroID,
                nameTH = hero.heroType,
                role = hero.role,
                grade = hero.grade,
                baseHP = hero.baseHP,
                baseATK = hero.baseATK,
                iconPath = hero.iconPath
            };
        }
    }

    // ===== SERVICES (จาก Fixed_Recovery_City) =====
    void BuildServiceMeta(CSVLoader csv)
    {
        if (csv?.RecoveryServices == null) return;
        foreach (var service in csv.RecoveryServices)
        {
            if (service == null || string.IsNullOrWhiteSpace(service.serviceID)) continue;
            Services[service.serviceID] = new ServiceMeta
            {
                serviceID = service.serviceID,
                nameTH = service.serviceName,
                fatigueReducePct = Mathf.Abs(service.fatigueReduce) / 100f,
                staminaRestore = service.staminaRestore,
                goldCost = service.cost,
                durationMinutes = service.duration
            };
        }
    }

    // ==================== Query helpers ====================

    public string GetItemName(string itemID)
        => Items.TryGetValue(itemID, out var m) ? m.nameTH : itemID;

    public string GetItemIcon(string itemID)
        => Items.TryGetValue(itemID, out var m) ? m.iconPath : "Icons/Default";

    public float GetItemBasePrice(string itemID)
        => Items.TryGetValue(itemID, out var m) ? m.basePrice : 1f;

    public string GetBuildingName(string buildingID)
        => Buildings.TryGetValue(buildingID, out var m) ? m.nameTH : buildingID;

    public BuildingMeta GetBuilding(string buildingID)
        => Buildings.TryGetValue(buildingID, out var m) ? m : null;

    public HeroMeta GetHero(string heroID)
        => Heroes.TryGetValue(heroID, out var m) ? m : null;

    public ServiceMeta GetService(string serviceID)
        => Services.TryGetValue(serviceID, out var m) ? m : null;

    static int ExtractPerDayValue(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return 0;
        string digits = System.Text.RegularExpressions.Regex.Match(raw, @"[-+]?\d+").Value;
        return int.TryParse(digits, out int value) ? value : 0;
    }

    void EnsureCraftIngredient(string itemID)
    {
        if (string.IsNullOrWhiteSpace(itemID)) return;
        EnsureItemMeta(itemID, GetDefaultItemName(itemID), GetDefaultItemPrice(itemID),
            $"Icons/Item/{itemID}", InferCategory(itemID));
    }

    void EnsureDropItems(string rawDropList)
    {
        if (string.IsNullOrWhiteSpace(rawDropList)) return;

        foreach (var token in rawDropList.Split('/'))
        {
            string itemID = token.Trim();
            if (string.IsNullOrWhiteSpace(itemID)) continue;

            if (Items.TryGetValue(itemID, out var priced))
            {
                EnsureItemMeta(itemID, priced.nameTH, priced.basePrice, priced.iconPath, priced.category);
                continue;
            }

            EnsureItemMeta(itemID, GetDefaultItemName(itemID), GetDefaultItemPrice(itemID),
                $"Icons/Item/{itemID}", InferCategory(itemID));
        }
    }

    void EnsureItemMeta(string itemID, string nameTH, float basePrice, string iconPath, string category)
    {
        if (string.IsNullOrWhiteSpace(itemID) || Items.ContainsKey(itemID)) return;
        Items[itemID] = new ItemMeta
        {
            itemID = itemID,
            nameTH = string.IsNullOrWhiteSpace(nameTH) ? itemID : nameTH,
            iconPath = string.IsNullOrWhiteSpace(iconPath) ? "Icons/Default" : iconPath,
            basePrice = Mathf.Max(1f, basePrice),
            category = string.IsNullOrWhiteSpace(category) ? "misc" : category
        };
    }

    static string InferCategory(string itemID)
    {
        if (string.IsNullOrWhiteSpace(itemID)) return "misc";
        if (itemID.StartsWith("RS")) return "resource";
        if (itemID.StartsWith("RP")) return "building_mat";
        if (itemID.StartsWith("IS")) return "consumable";
        if (itemID.StartsWith("UT")) return "utility";
        if (itemID.StartsWith("EQ")) return "equipment";
        if (itemID.StartsWith("BH")) return "rare_material";
        return "misc";
    }

    static float GetDefaultItemPrice(string itemID) => itemID switch
    {
        "RS002" => 30f,
        "RS003" => 24f,
        "RS004" => 60f,
        "RS005" => 120f,
        "RS006" => 180f,
        "RP009" => 50f,
        "RP010" => 80f,
        "UT001" => 60f,
        "UT002" => 140f,
        "UT003" => 180f,
        "EQ001" => 260f,
        "EQ002" => 250f,
        "EQ003" => 420f,
        "BH001" => 220f,
        "BH002" => 480f,
        "BH003" => 960f,
        "IS_001" => 500f,
        "IS_002" => 2000f,
        "IS_003" => 1500f,
        "IS_004" => 1000f,
        "IS_005" => 5000f,
        _ => 25f
    };

    static string GetDefaultItemName(string id) => id switch
    {
        "RS002" => "ไม้",
        "RS003" => "อาหาร",
        "RS004" => "เหล็ก",
        "RS005" => "คริสตัล",
        "RS006" => "ผลไม้วิเศษ",
        "UT001" => "บัวรดน้ำพื้นฐาน",
        "UT002" => "น้ำยาบำรุงพืช",
        "UT003" => "ชุดเครื่องมือช่างคราฟ",
        "EQ001" => "ดาบตลาดเหล็ก",
        "EQ002" => "คันธนูนักเก็บเกี่ยว",
        "EQ003" => "คทาผลึกพาณิชย์",
        "BH001" => "หัวใจบอสแตกสลาย",
        "BH002" => "หัวใจบอสแข็งแกร่ง",
        "BH003" => "หัวใจราชันบอส",
        "IS_001" => "ชุดซ่อมบำรุงเร่งด่วน",
        "IS_002" => "ใบอนุญาตการค้าพิเศษ",
        "IS_003" => "ยาชูใจฮีโร่ระดับสูง",
        "IS_004" => "เครื่องหอมดึงดูดลูกค้า",
        "IS_005" => "กล่องสุ่มชิ้นส่วนในตำนาน",
        "RP009" => "วัสดุซ่อม A",
        "RP010" => "วัสดุซ่อม B",
        _ => id
    };
}
