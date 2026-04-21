// GlobalDataLibrary.cs
// คลังข้อมูลกลาง — ค้นหา ItemID → ชื่อ / Icon / ราคาฐาน ได้ทันที
// ใช้ร่วมกับ CSVLoader; ต้องวาง GameObject นี้ไว้ใน Scene ก่อน CSVLoader ทำงาน

using System.Collections.Generic;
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
        BuildResourceItems(csv);
        BuildBuildingMeta();
        BuildHeroMeta(csv);
        BuildServiceMeta();
        Debug.Log($"[GlobalDataLibrary] Items={Items.Count} Buildings={Buildings.Count} " +
                  $"Heroes={Heroes.Count} Services={Services.Count}");
    }

    // ===== ITEMS (จาก PriceVolatility + ItemSinks) =====
    void BuildResourceItems(CSVLoader csv)
    {
        if (csv.Prices == null) return;
        foreach (var p in csv.Prices)
        {
            if (string.IsNullOrWhiteSpace(p.resourceID) || p.resourceID.StartsWith("RS00")) continue;
            Items[p.resourceID] = new ItemMeta
            {
                itemID    = p.resourceID,
                nameTH    = p.resource,
                iconPath  = $"Icons/Resource/{p.resourceID}",
                basePrice = p.basePrice,
                category  = "resource"
            };
        }

        // consumables จาก Item Sinks (hardcode จาก CSV)
        var sinks = new[]
        {
            ("IS_001","ชุดซ่อมบำรุงเร่งด่วน",   500f, "consumable"),
            ("IS_002","ใบอนุญาตการค้าพิเศษ",    2000f,"consumable"),
            ("IS_003","ยาชูใจฮีโร่ระดับสูง",     1500f,"consumable"),
            ("IS_004","เครื่องหอมดึงดูดลูกค้า", 1000f,"consumable"),
            ("IS_005","กล่องสุ่มชิ้นส่วนในตำนาน",5000f,"consumable"),
            ("RP009", "วัสดุซ่อม A",              50f,  "building_mat"),
            ("RP010", "วัสดุซ่อม B",              80f,  "building_mat"),
        };
        foreach (var (id, name, price, cat) in sinks)
            Items[id] = new ItemMeta { itemID=id, nameTH=name, iconPath=$"Icons/Item/{id}", basePrice=price, category=cat };
    }

    // ===== BUILDINGS (จาก Fixed_Assets_Maintenance + Fixed_City_Passive_Income) =====
    void BuildBuildingMeta()
    {
        // ข้อมูลรวมจาก 2 CSV ที่โหลดแล้ว
        var raw = new[]
        {
            ("BLD001","บ้านพัก",         5,1,100,1f,50,20,"RP009","Icons/Building/BLD001"),
            ("BLD002","ตลาด",            10,3,150,2f,75,50,"RP009","Icons/Building/BLD002"),
            ("BLD003","สวนสนุก",         15,5,200,3f,100,100,"RP009","Icons/Building/BLD003"),
            ("BLD004","โรงเตี๊ยม",       8,2,120,2f,60,40,"RP010","Icons/Building/BLD004"),
            ("BLD005","สปาระดับสูง",     12,3,180,3f,90,80,"RP010","Icons/Building/BLD005"),
        };
        foreach (var (id,name,income,upkeep,maxDur,decay,threshold,repairGold,repairItem,icon) in raw)
            Buildings[id] = new BuildingMeta
            {
                buildingID          = id,   nameTH            = name,
                iconPath            = icon, passiveIncomePerSec = income,
                upkeepPerSec        = upkeep, maxDurability   = maxDur,
                decayRatePerTick    = decay,  repairThresholdPct = threshold,
                repairGoldCost      = repairGold, repairItemID = repairItem
            };
    }

    // ===== HEROES (จาก Fixed_Hero_Types) =====
    void BuildHeroMeta(CSVLoader csv)
    {
        var raw = new[]
        {
            ("HR001","นักรบ","Tank","Common",120,10,"Icons/Hero/HR001"),
            ("HR002","นักธนู","DPS","Common",80,15,"Icons/Hero/HR002"),
            ("HR003","จอมเวท","Burst","Rare",70,25,"Icons/Hero/HR003"),
            ("HR004","พาลาดิน","Tank/Support","Rare",140,12,"Icons/Hero/HR004"),
            ("HR005","นักลอบสังหาร","DPS","Epic",90,30,"Icons/Hero/HR005"),
            ("HR006","อัศวินมังกร","Hybrid","Legendary",180,35,"Icons/Hero/HR006"),
        };
        foreach (var (id,name,role,grade,hp,atk,icon) in raw)
            Heroes[id] = new HeroMeta { heroID=id, nameTH=name, role=role, grade=grade,
                                        baseHP=hp, baseATK=atk, iconPath=icon };
    }

    // ===== SERVICES (จาก Fixed_Recovery_City) =====
    void BuildServiceMeta()
    {
        var raw = new[]
        {
            ("SE001","อาบน้ำแร่ร้อน",  0.40f, 50f, 25, 3f),
            ("SV001","โรงเตี๊ยม",      0.25f, 30f, 10, 2f),
            ("SV002","ร้านอาหาร",      0.20f, 20f, 15, 2f),
            ("SE002","Spa ระดับสูง",   0.70f,100f, 60, 5f),
            ("EV001","Festival Event", 1.00f, 80f,  0, 0f),
        };
        foreach (var (id,name,fatRed,stamRest,gold,dur) in raw)
            Services[id] = new ServiceMeta
            {
                serviceID = id, nameTH = name,
                fatigueReducePct = fatRed, staminaRestore = stamRest,
                goldCost = gold, durationMinutes = dur
            };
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
}
