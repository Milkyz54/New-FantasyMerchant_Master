// SaveManager.cs
// "หัวหน้า" ที่รวบรวมข้อมูลจากทุก Singleton แล้วเขียน/อ่านไฟล์ .json
// ใช้ Application.persistentDataPath → ทำงานได้ทั้ง PC, Mac, Mobile
//
// DESIGN: SaveManager รู้จักทุก System แต่ทุก System ไม่รู้จัก SaveManager
//         = Dependency ไหลทางเดียว (SaveManager → Systems)

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// ==================== Save Data Containers ====================

[Serializable]
public class InventorySaveData
{
    public int            gold;
    public List<ItemStack> heroItems      = new();
    public List<ItemStack> warehouseItems = new();
}

[Serializable]
public class TimeSaveData
{
    public int   day;
    public int   month;
    public int   year;
    public float timeOfDay;
}

[Serializable]
public class MarketEntrySave
{
    public string resourceID;
    public float  currentPrice;
    public float  externalModifier;
}

[Serializable]
public class MarketSaveData
{
    public List<MarketEntrySave> entries = new();
}

[Serializable]
public class BuildingSaveData
{
    public string buildingID;
    public int    currentDurability;
}

[Serializable]
public class HeroSaveData
{
    public string heroID;
    public int    level;
    public int    exp;
    public int    currentHP;
    public int    currentStamina;
    public float  fatigue;
    public string status;
}

[Serializable]
public class EconomySaveData
{
    public int   carbonLevel;
    public int   missedSalaryCount;  // ดึงจาก HeroManager (exposed ผ่าน property)
}

[Serializable]
public class GameSaveFile
{
    public string          saveVersion   = "1.0";
    public string          saveTimestamp;
    public InventorySaveData inventory;
    public TimeSaveData      time;
    public MarketSaveData    market;
    public List<BuildingSaveData> buildings = new();
    public List<HeroSaveData>     heroes    = new();
    public EconomySaveData        economy;
}

// ==================== SaveManager ====================

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    [Header("Settings")]
    [Tooltip("ชื่อไฟล์ save (ไม่ต้องใส่ .json)")]
    public string saveFileName  = "gamesave";
    [Tooltip("เซฟอัตโนมัติทุกกี่นาที real-time (0 = ปิด)")]
    public float  autoSaveIntervalMinutes = 5f;

    private string SavePath => Path.Combine(Application.persistentDataPath, $"{saveFileName}.json");
    private float  _autoSaveTimer;

    // Events
    public event Action OnSaveCompleted;
    public event Action OnLoadCompleted;
    public event Action<string> OnSaveError;   // error message

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        // Auto-save ตาม DayEnd ด้วย (ไม่ใช่แค่ timer)
        if (GameTimeManager.Instance != null)
            GameTimeManager.Instance.OnDayEnd += _ => SaveGame();
    }

    void OnDestroy()
    {
        if (GameTimeManager.Instance != null)
            GameTimeManager.Instance.OnDayEnd -= _ => SaveGame();
    }

    void Update()
    {
        if (autoSaveIntervalMinutes <= 0f) return;
        _autoSaveTimer += Time.deltaTime;
        if (_autoSaveTimer >= autoSaveIntervalMinutes * 60f)
        {
            _autoSaveTimer = 0f;
            SaveGame();
        }
    }

    // ==================== SAVE ====================

    /// <summary>เซฟทุก System ลงไฟล์ JSON — thread-safe สำหรับ main thread</summary>
    public void SaveGame()
    {
        try
        {
            var file = new GameSaveFile
            {
                saveVersion   = "1.0",
                saveTimestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                inventory     = CollectInventory(),
                time          = CollectTime(),
                market        = CollectMarket(),
                buildings     = CollectBuildings(),
                heroes        = CollectHeroes(),
                economy       = CollectEconomy(),
            };

            string json = JsonUtility.ToJson(file, prettyPrint: true);
            File.WriteAllText(SavePath, json);

            Debug.Log($"[Save] ✅ บันทึกแล้วที่ {SavePath}");
            OnSaveCompleted?.Invoke();
        }
        catch (Exception ex)
        {
            Debug.LogError($"[Save] ❌ เซฟล้มเหลว: {ex.Message}");
            OnSaveError?.Invoke(ex.Message);
        }
    }

    // ==================== LOAD ====================

    /// <summary>โหลดจากไฟล์ — return false ถ้าไม่พบไฟล์</summary>
    public bool LoadGame()
    {
        if (!File.Exists(SavePath))
        {
            Debug.Log("[Save] ไม่พบไฟล์ save — เริ่มเกมใหม่");
            return false;
        }

        try
        {
            string json = File.ReadAllText(SavePath);
            var    file = JsonUtility.FromJson<GameSaveFile>(json);

            if (file == null) throw new Exception("parse failed");

            ApplyInventory(file.inventory);
            ApplyTime(file.time);
            ApplyMarket(file.market);
            ApplyBuildings(file.buildings);
            ApplyHeroes(file.heroes);
            ApplyEconomy(file.economy);

            Debug.Log($"[Save] ✅ โหลดสำเร็จ (saved: {file.saveTimestamp})");
            OnLoadCompleted?.Invoke();
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogError($"[Save] ❌ โหลดล้มเหลว: {ex.Message}");
            OnSaveError?.Invoke(ex.Message);
            return false;
        }
    }

    public bool HasSaveFile() => File.Exists(SavePath);

    public void DeleteSave()
    {
        if (File.Exists(SavePath))
            File.Delete(SavePath);
        Debug.Log("[Save] ลบ save file แล้ว");
    }

    // ==================== COLLECT (System → SaveData) ====================

    InventorySaveData CollectInventory()
    {
        var inv = Inventory.Instance;
        if (inv == null) return new InventorySaveData();

        // ดึงผ่าน ToJson แล้ว parse — reuse logic ที่มีอยู่แล้ว
        var raw  = JsonUtility.FromJson<InventoryRawSave>(inv.ToJson());
        return new InventorySaveData
        {
            gold          = raw.gold,
            heroItems     = raw.heroItems,
            warehouseItems = raw.warehouseItems
        };
    }

    // helper class ตรงกับ Inventory.SaveData (private class reuse via JSON)
    [Serializable] class InventoryRawSave
    {
        public int gold;
        public List<ItemStack> heroItems      = new();
        public List<ItemStack> warehouseItems = new();
    }

    TimeSaveData CollectTime()
    {
        var t = GameTimeManager.Instance?.Now;
        if (t == null) return new TimeSaveData { day=1, month=1, year=1, timeOfDay=8f };
        return new TimeSaveData { day=t.day, month=t.month, year=t.year, timeOfDay=t.timeOfDay };
    }

    MarketSaveData CollectMarket()
    {
        var save = new MarketSaveData();
        var entries = DynamicMarket.Instance?.GetAllEntries();
        if (entries == null) return save;
        foreach (var kv in entries)
            save.entries.Add(new MarketEntrySave
            {
                resourceID       = kv.Key,
                currentPrice     = kv.Value.currentPrice,
                externalModifier = kv.Value.externalModifier
            });
        return save;
    }

    List<BuildingSaveData> CollectBuildings()
    {
        var list = new List<BuildingSaveData>();
        var buildings = DailyCycleManager.Instance?.cityBuildings;
        if (buildings == null) return list;
        foreach (var b in buildings)
        {
            if (b?.data == null) continue;
            list.Add(new BuildingSaveData
            {
                buildingID        = b.data.buildingID,
                currentDurability = b.SaveDurability()
            });
        }
        return list;
    }

    List<HeroSaveData> CollectHeroes()
    {
        var list = new List<HeroSaveData>();
        var heroes = HeroManager.Instance?.Heroes;
        if (heroes == null) return list;
        foreach (var h in heroes)
        {
            var s = h.ToSave();
            list.Add(new HeroSaveData
            {
                heroID        = s.heroID,
                level         = s.level,
                exp           = s.exp,
                currentHP     = s.currentHP,
                currentStamina = s.currentStamina,
                fatigue       = s.fatigue,
                status        = s.status
            });
        }
        return list;
    }

    EconomySaveData CollectEconomy()
    {
        return new EconomySaveData
        {
            carbonLevel       = EnvironmentAffector.Instance?.CarbonLevel ?? 0,
            missedSalaryCount = HeroManager.Instance?.MissedSalaryCount   ?? 0
        };
    }

    // ==================== APPLY (SaveData → System) ====================

    void ApplyInventory(InventorySaveData data)
    {
        if (data == null || Inventory.Instance == null) return;
        // reconstruct JSON ที่ Inventory.FromJson รับได้
        var raw  = new InventoryRawSave
            { gold=data.gold, heroItems=data.heroItems, warehouseItems=data.warehouseItems };
        Inventory.Instance.FromJson(JsonUtility.ToJson(raw));
    }

    void ApplyTime(TimeSaveData data)
    {
        if (data == null || GameTimeManager.Instance == null) return;
        var now = GameTimeManager.Instance.Now;
        now.day       = data.day;
        now.month     = data.month;
        now.year      = data.year;
        now.timeOfDay = data.timeOfDay;
    }

    void ApplyMarket(MarketSaveData data)
    {
        if (data == null || DynamicMarket.Instance == null) return;
        var entries = DynamicMarket.Instance.GetAllEntries();
        foreach (var saved in data.entries)
        {
            if (entries.TryGetValue(saved.resourceID, out var entry))
            {
                entry.currentPrice     = saved.currentPrice;
                entry.externalModifier = saved.externalModifier;
            }
        }
    }

    void ApplyBuildings(List<BuildingSaveData> data)
    {
        if (data == null || DailyCycleManager.Instance == null) return;
        var buildings = DailyCycleManager.Instance.cityBuildings;
        foreach (var saved in data)
        {
            var b = buildings.Find(x => x.data?.buildingID == saved.buildingID);
            b?.LoadDurability(saved.currentDurability);
        }
    }

    void ApplyHeroes(List<HeroSaveData> data)
    {
        if (data == null || HeroManager.Instance == null) return;
        foreach (var saved in data)
        {
            var hero = HeroManager.Instance.GetHero(saved.heroID);
            if (hero == null) continue;
            hero.LoadSave(new HeroInstance.SaveData
            {
                heroID        = saved.heroID,
                level         = saved.level,
                exp           = saved.exp,
                currentHP     = saved.currentHP,
                currentStamina = saved.currentStamina,
                fatigue       = saved.fatigue,
                status        = saved.status
            });
        }
    }

    void ApplyEconomy(EconomySaveData data)
    {
        if (data == null) return;
        if (EnvironmentAffector.Instance != null)
        {
            // reset carbon แล้ว add ค่าที่ save ไว้
            EnvironmentAffector.Instance.ReduceCarbon(999999);
            EnvironmentAffector.Instance.AddCarbon(data.carbonLevel, "load");
        }
        HeroManager.Instance?.SetMissedSalaryCount(data.missedSalaryCount);
    }
}
