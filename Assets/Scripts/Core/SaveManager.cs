// SaveManager.cs
// "หัวหน้า" ที่รวบรวมข้อมูลจากทุก Singleton แล้วเขียน/อ่านไฟล์ .json
// ใช้ Application.persistentDataPath → ทำงานได้ทั้ง PC, Mac, Mobile
//
// DESIGN: SaveManager รู้จักทุก System แต่ทุก System ไม่รู้จัก SaveManager
//         = Dependency ไหลทางเดียว (SaveManager → Systems)

using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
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
    public bool   isOverclocked;
    public int    overclockDaysRemaining;
    public float  overclockMultiplier;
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
    public string grade;
    public string trait;
    public WeaponSaveData equippedWeapon;
}

[Serializable]
public class EconomySaveData
{
    public int   carbonLevel;
    public int   missedSalaryCount;  // ดึงจาก HeroManager (exposed ผ่าน property)
    public int   outstandingUpkeepDebt;
    public int   missedUpkeepDays;
}

[Serializable]
public class WorldStateSaveData
{
    public WeatherType weather;
    public List<ActiveSeasonalEvent> activeEvents = new();
}

[Serializable]
public class BankruptcySaveData
{
    public List<LoanRecord> loans = new();
    public bool passivePenaltyActive;
}

[Serializable]
public class FarmSaveData
{
    public List<FarmPlotState> plots = new();
}

[Serializable]
public class GatheringSaveData
{
    public List<GatheringNodeState> nodes = new();
}

[Serializable]
public class BlackMarketSaveData
{
    public List<InsiderTip> availableTips = new();
    public List<MarketBubble> activeBubbles = new();
}

[Serializable]
public class PlayerSessionSaveData
{
    public string profileID;
    public string displayName;
}

[Serializable]
public class EquipmentSaveData
{
    public List<WeaponSaveData> storedWeapons = new();
}

[Serializable]
public class DisplaySettingsSaveData
{
    public int width;
    public int height;
    public bool fullscreen;
    public float masterVolume = 1f;
}

[Serializable]
public class GameSaveFile
{
    public string          saveVersion   = "1.2";
    public string          saveTimestamp;
    public string          integrityHash;
    public PlayerSessionSaveData player;
    public InventorySaveData inventory;
    public TimeSaveData      time;
    public MarketSaveData    market;
    public List<BuildingSaveData> buildings = new();
    public List<HeroSaveData>     heroes    = new();
    public EconomySaveData        economy;
    public WorldStateSaveData     world;
    public BankruptcySaveData     bankruptcy;
    public BlackMarketSaveData    blackMarket;
    public FarmSaveData           farm;
    public GatheringSaveData      gathering;
    public EquipmentSaveData      equipment;
    public DisplaySettingsSaveData settings;
}

[Serializable]
class SaveVersionHeader
{
    public string saveVersion;
}

// ==================== SaveManager ====================

public class SaveManager : MonoBehaviour
{
    public const string CurrentSaveVersion = "1.3";
    public static SaveManager Instance { get; private set; }

    [Header("Settings")]
    [Tooltip("ชื่อไฟล์ save (ไม่ต้องใส่ .json)")]
    public string saveFileName  = "gamesave";
    [Tooltip("เซฟอัตโนมัติทุกกี่นาที real-time (0 = ปิด)")]
    public float  autoSaveIntervalMinutes = 0f;
    [Tooltip("เซฟอัตโนมัติเมื่อขึ้นวันใหม่/เที่ยงคืน")]
    public bool autoSaveAtMidnight = true;
    [Header("Backup")]
    [Tooltip("เก็บจำนวน backup save ล่าสุด (timestamped files) ระหว่าง autosaves)")]
    public int maxSaveBackups = 3;

    private string EffectiveSaveFileName
    {
        get
        {
            var raw = LoginManager.Instance?.CurrentSaveFileStem ?? saveFileName;
            return SanitizeSaveFileStem(raw);
        }
    }
    private string SavePath => Path.Combine(Application.persistentDataPath, $"{EffectiveSaveFileName}.json");
    private float  _autoSaveTimer;
    private Action<CalendarDate> _onDayEndHandler;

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
        // Auto-save ตาม DayEnd ด้วย (ก็คือข้ามวัน/เที่ยงคืนในเกม)
        if (autoSaveAtMidnight && GameTimeManager.Instance != null)
        {
            _onDayEndHandler = _ => SaveGame();
            GameTimeManager.Instance.OnDayEnd += _onDayEndHandler;
        }
    }

    void OnDestroy()
    {
        if (GameTimeManager.Instance != null && _onDayEndHandler != null)
            GameTimeManager.Instance.OnDayEnd -= _onDayEndHandler;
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
                saveVersion   = CurrentSaveVersion,
                saveTimestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                player        = CollectPlayerSession(),
                inventory     = CollectInventory(),
                time          = CollectTime(),
                market        = CollectMarket(),
                buildings     = CollectBuildings(),
                heroes        = CollectHeroes(),
                blackMarket   = CollectBlackMarket(),
                economy       = CollectEconomy(),
                world         = CollectWorld(),
                bankruptcy    = CollectBankruptcy(),
                farm          = CollectFarm(),
                gathering     = CollectGathering(),
                equipment     = CollectEquipment(),
                settings      = CollectDisplaySettings(),
            };

            file.integrityHash = ComputeIntegrityHash(file);

            string json = JsonUtility.ToJson(file, prettyPrint: true);

            // Ensure directory exists
            try { var dir = Path.GetDirectoryName(SavePath); if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir); } catch { }

            WriteJsonAtomically(SavePath, json);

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
        if (!TryResolveLoadCandidate(out string loadPath))
        {
            Debug.Log("[Save] ไม่พบไฟล์ save — เริ่มเกมใหม่");
            return false;
        }

        try
        {
            string json = File.ReadAllText(loadPath);
            string migratedJson = PrepareJsonForLoad(json);
            var    file = JsonUtility.FromJson<GameSaveFile>(migratedJson);

            if (file == null) throw new Exception("parse failed");

            // validate loaded content
            if (!ValidateGameSave(file))
            {
                Debug.LogError("[Save] Invalid save file content");
                throw new Exception("invalid save content");
            }

            ValidateProfile(file.player);

            ApplyInventory(file.inventory);
            ApplyTime(file.time);
            ApplyMarket(file.market);
            ApplyBuildings(file.buildings);
            ApplyHeroes(file.heroes);
            ApplyBlackMarket(file.blackMarket);
            ApplyEconomy(file.economy);
            ApplyWorld(file.world);
            ApplyBankruptcy(file.bankruptcy);
            ApplyFarm(file.farm);
            ApplyGathering(file.gathering);
            ApplyEquipment(file.equipment);
            ApplyDisplaySettings(file.settings);
            WarningSystem.Instance?.EvaluateAll(DailyCycleManager.Instance?.cityBuildings ?? new List<BuildingInstance>());

            if (!string.Equals(loadPath, SavePath, StringComparison.Ordinal))
                Debug.LogWarning($"[Save] โหลดจาก backup file: {loadPath}");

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
        {
            try { File.Delete(SavePath); }
            catch (Exception ex)
            {
                Debug.LogError($"[Save] ❌ ลบ save ไม่สำเร็จ: {ex.Message}");
                OnSaveError?.Invoke(ex.Message);
                return;
            }
        }
        Debug.Log("[Save] ลบ save file แล้ว");
    }

    // ==================== COLLECT (System → SaveData) ====================

    InventorySaveData CollectInventory()
    {
        var inv = Inventory.Instance;
        if (inv == null) return new InventorySaveData();

        // ดึงผ่าน ToJson แล้ว parse — reuse logic ที่มีอยู่แล้ว
        var raw  = JsonUtility.FromJson<InventoryRawSave>(inv.ToJson());
        if (raw == null) raw = new InventoryRawSave();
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
            var (isOc, days, mult) = b.GetOverclockData();
            list.Add(new BuildingSaveData
            {
                buildingID        = b.data.buildingID,
                currentDurability = b.SaveDurability(),
                isOverclocked     = isOc,
                overclockDaysRemaining = days,
                overclockMultiplier = mult
            });
        }
        return list;
    }

    BlackMarketSaveData CollectBlackMarket()
    {
        return new BlackMarketSaveData
        {
            availableTips = BlackMarketManager.Instance?.availableTips ?? new List<InsiderTip>(),
            activeBubbles = BlackMarketManager.Instance?.activeBubbles ?? new List<MarketBubble>()
        };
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
                status        = s.status,
                grade         = s.grade,
                trait         = s.trait,
                equippedWeapon = s.equippedWeapon
            });
        }
        return list;
    }

    EconomySaveData CollectEconomy()
    {
        return new EconomySaveData
        {
            carbonLevel       = EnvironmentAffector.Instance?.CarbonLevel ?? 0,
            missedSalaryCount = HeroManager.Instance?.MissedSalaryCount   ?? 0,
            outstandingUpkeepDebt = DailyCycleManager.Instance?.OutstandingUpkeepDebt ?? 0,
            missedUpkeepDays = DailyCycleManager.Instance?.MissedUpkeepDays ?? 0,
        };
    }

    WorldStateSaveData CollectWorld()
    {
        return new WorldStateSaveData
        {
            weather = WeatherManager.Instance?.CurrentWeather ?? WeatherType.Clear,
            activeEvents = GameTimeManager.Instance?.ActiveEvents != null
                ? new List<ActiveSeasonalEvent>(GameTimeManager.Instance.ActiveEvents)
                : new List<ActiveSeasonalEvent>()
        };
    }

    BankruptcySaveData CollectBankruptcy()
    {
        return new BankruptcySaveData
        {
            loans = BankruptcyManager.Instance?.GetActiveLoans() ?? new List<LoanRecord>(),
            passivePenaltyActive = BankruptcyManager.Instance?.PassivePenaltyActive ?? false
        };
    }

    FarmSaveData CollectFarm()
    {
        return new FarmSaveData
        {
            plots = FarmManager.Instance?.GetSaveData() ?? new List<FarmPlotState>()
        };
    }

    GatheringSaveData CollectGathering()
    {
        return new GatheringSaveData
        {
            nodes = ResourceGathering.Instance?.GetSaveData() ?? new List<GatheringNodeState>()
        };
    }

    EquipmentSaveData CollectEquipment()
    {
        return new EquipmentSaveData
        {
            storedWeapons = EquipmentManager.Instance?.GetStoredWeaponSaves() ?? new List<WeaponSaveData>()
        };
    }

    DisplaySettingsSaveData CollectDisplaySettings()
    {
        return new DisplaySettingsSaveData
        {
            width = Screen.currentResolution.width,
            height = Screen.currentResolution.height,
            fullscreen = Screen.fullScreen,
            masterVolume = AudioListener.volume
        };
    }

    PlayerSessionSaveData CollectPlayerSession()
    {
        return new PlayerSessionSaveData
        {
            profileID = LoginManager.Instance?.CurrentProfile?.profileID ?? string.Empty,
            displayName = LoginManager.Instance?.CurrentDisplayName ?? "Player"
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
        // Use GameTimeManager.LoadCalendar to validate and reset internal tick accumulator
        GameTimeManager.Instance.LoadCalendar(data.day, data.month, data.year, data.timeOfDay);
    }

    void ApplyMarket(MarketSaveData data)
    {
        if (data == null || DynamicMarket.Instance == null) return;
        var entries = DynamicMarket.Instance.GetAllEntries();
        foreach (var saved in data.entries ?? new List<MarketEntrySave>())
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
        DailyCycleManager.Instance.EnsureDefaultBuildings();
        foreach (var saved in data ?? new List<BuildingSaveData>())
        {
            var b = DailyCycleManager.Instance.GetOrCreateBuilding(saved.buildingID);
            b?.LoadDurability(saved.currentDurability);
            b?.SetOverclockData(saved.isOverclocked, saved.overclockDaysRemaining, saved.overclockMultiplier);
        }
    }

    void ApplyBlackMarket(BlackMarketSaveData data)
    {
        if (BlackMarketManager.Instance == null || data == null) return;
        BlackMarketManager.Instance.availableTips = data.availableTips ?? new List<InsiderTip>();
        BlackMarketManager.Instance.activeBubbles = data.activeBubbles ?? new List<MarketBubble>();
    }

    void ApplyHeroes(List<HeroSaveData> data)
    {
        if (HeroManager.Instance == null) return;
        HeroManager.Instance.ResetRoster();
        if (data == null) return;
        foreach (var saved in data ?? new List<HeroSaveData>())
        {
            HeroManager.Instance.RestoreHero(new HeroInstance.SaveData
            {
                heroID        = saved.heroID,
                level         = saved.level,
                exp           = saved.exp,
                currentHP     = saved.currentHP,
                currentStamina = saved.currentStamina,
                fatigue       = saved.fatigue,
                status        = saved.status,
                grade         = saved.grade,
                trait         = saved.trait,
                equippedWeapon = saved.equippedWeapon
            });
        }
    }

    void ApplyEconomy(EconomySaveData data)
    {
        if (data == null) return;
        EnvironmentAffector.Instance?.LoadCarbon(data.carbonLevel);
        HeroManager.Instance?.SetMissedSalaryCount(data.missedSalaryCount);
        DailyCycleManager.Instance?.LoadUpkeepPenaltyState(data.outstandingUpkeepDebt, data.missedUpkeepDays);
    }

    void ApplyWorld(WorldStateSaveData data)
    {
        if (data == null) return;
        WeatherManager.Instance?.LoadWeather(data.weather);
        GameTimeManager.Instance?.LoadActiveEvents(data.activeEvents);
        DailyCycleManager.Instance?.RefreshEventMarketModifiers();
        DynamicMarket.Instance?.RefreshContextModifiers(broadcast: false);
        WarningSystem.Instance?.RefreshActiveEventAlerts();
    }

    void ApplyBankruptcy(BankruptcySaveData data)
    {
        if (data == null) return;
        BankruptcyManager.Instance?.LoadLoans(data.loans, data.passivePenaltyActive);
    }

    void ApplyFarm(FarmSaveData data)
    {
        if (data == null) return;
        FarmManager.Instance?.LoadFarm(data.plots);
    }

    void ApplyGathering(GatheringSaveData data)
    {
        if (data == null) return;
        ResourceGathering.Instance?.LoadNodes(data.nodes);
    }

    void ApplyEquipment(EquipmentSaveData data)
    {
        EquipmentManager.Instance?.LoadStoredWeapons(data?.storedWeapons);
    }

    void ApplyDisplaySettings(DisplaySettingsSaveData data)
    {
        if (data == null) return;
        int width = Mathf.Max(800, data.width);
        int height = Mathf.Max(600, data.height);
        AudioListener.volume = Mathf.Clamp01(data.masterVolume);
        Screen.SetResolution(width, height, data.fullscreen);
    }

    void ValidateProfile(PlayerSessionSaveData data)
    {
        if (data == null) return;
        var current = LoginManager.Instance?.CurrentProfile;
        if (current == null) return;
        if (!string.IsNullOrWhiteSpace(data.profileID) && data.profileID != current.profileID)
        {
            Debug.LogWarning(
                $"[Save] โปรไฟล์ในเซฟ ({data.displayName}) ไม่ตรงกับโปรไฟล์ปัจจุบัน ({current.displayName}) แต่จะพยายามโหลดต่อ");
        }
    }

    string PrepareJsonForLoad(string json)
    {
        string version = ExtractSaveVersion(json);
        if (string.IsNullOrWhiteSpace(version))
        {
            Debug.LogWarning("[Save] ไม่พบ saveVersion ในไฟล์ — จะลองโหลดแบบ legacy");
            version = "1.0";
        }

        if (version == CurrentSaveVersion)
            return json;

        if (TryMigrateSaveJson(json, version, out string migratedJson, out string migrationNote))
        {
            Debug.LogWarning($"[Save] migrated save {version} -> {CurrentSaveVersion} | {migrationNote}");
            return migratedJson;
        }

        throw new Exception($"unsupported save version: {version}");
    }

    string ExtractSaveVersion(string json)
    {
        if (string.IsNullOrWhiteSpace(json)) return string.Empty;
        try
        {
            var header = JsonUtility.FromJson<SaveVersionHeader>(json);
            return header?.saveVersion ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    bool TryMigrateSaveJson(string json, string fromVersion, out string migratedJson, out string migrationNote)
    {
        migratedJson = json;
        migrationNote = "no-op";

        switch (fromVersion)
        {
            case "1.0":
            case "1.1":
                // v1.0/v1.1 -> v1.2:
                // ใช้โครงเดิมได้ เพราะฟิลด์ใหม่เป็น optional และมี fallback ตอน Apply*
                migrationNote = "legacy save uses compatible defaults for newer optional fields";
                return true;
            case "1.2":
                // v1.2 -> v1.3:
                // โครง JSON ยัง compatible แต่บังคับให้เวอร์ชันใหม่ถูกเขียนกลับในรอบ save ถัดไป
                migrationNote = "compatible with v1.3; version tag will be refreshed on next save";
                return true;
            default:
                migrationNote = "missing migration path";
                return false;
        }
    }

    void WriteJsonAtomically(string path, string outJson)
    {
        var tmpPath = path + ".tmp";

        try
        {
            File.WriteAllText(tmpPath, outJson);

            if (File.Exists(path))
            {
                try { CreateTimestampedBackup(path); PruneBackups(); }
                catch (Exception backupEx)
                {
                    Debug.LogWarning($"[Save] Backup failed before replace: {backupEx.Message}");
                }

                try { File.Replace(tmpPath, path, null); return; }
                catch (Exception replaceEx)
                {
                    Debug.LogWarning($"[Save] File.Replace failed, using move fallback: {replaceEx.Message}");
                    try { File.Delete(path); } catch { }
                }
            }

            File.Move(tmpPath, path);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[Save] atomic save failed, falling back to simple write: {ex.Message}");
            try
            {
                if (File.Exists(tmpPath))
                {
                    try { File.Delete(path); } catch { }
                    File.Move(tmpPath, path);
                }
                else
                {
                    File.WriteAllText(path, outJson);
                }
            }
            catch (Exception inner)
            {
                Debug.LogError($"[Save] final write failed: {inner.Message}");
                throw;
            }
        }
    }

    void CreateTimestampedBackup(string path)
    {
        try
        {
            if (!File.Exists(path)) return;
            var dir = Path.GetDirectoryName(path);
            var stem = Path.GetFileNameWithoutExtension(path);
            var ext = Path.GetExtension(path);
            var ts = DateTime.Now.ToString("yyyyMMddHHmmss");
            var bak = Path.Combine(dir, $"{stem}.bak.{ts}{ext}");
            File.Copy(path, bak);
            Debug.Log($"[Save] Created backup: {bak}");
        }
        catch (Exception ex) { Debug.LogWarning($"[Save] Backup failed: {ex.Message}"); }
    }

    void PruneBackups()
    {
        try
        {
            var dir = Path.GetDirectoryName(SavePath);
            var stem = Path.GetFileNameWithoutExtension(SavePath);
            var ext = Path.GetExtension(SavePath);
            var pattern = $"{stem}.bak.*{ext}";
            var files = Directory.GetFiles(dir, $"{stem}.bak.*{ext}");
            System.Array.Sort(files, (a,b) => StringComparer.OrdinalIgnoreCase.Compare(b,a)); // newest first by name (timestamped)
            for (int i = maxSaveBackups; i < files.Length; i++)
            {
                try { File.Delete(files[i]); } catch { }
            }
        }
        catch { }
    }

    bool ValidateGameSave(GameSaveFile file)
    {
        if (file == null) { Debug.LogWarning("[Save] null save file"); return false; }
        if (!ValidateIntegrity(file)) { Debug.LogWarning("[Save] integrity hash mismatch"); return false; }
        if (file.inventory == null) { Debug.LogWarning("[Save] inventory section missing"); return false; }
        if (file.time == null) { Debug.LogWarning("[Save] time section missing"); return false; }
        if (file.time.timeOfDay < 0f || file.time.timeOfDay >= 24f) { Debug.LogWarning("[Save] invalid timeOfDay"); return false; }
        if (file.time.month < 1 || file.time.month > 12) { Debug.LogWarning("[Save] invalid month"); return false; }
        if (file.time.day < 1 || file.time.day > 31) { Debug.LogWarning("[Save] invalid day"); return false; }

        if (!ValidateItems(file.inventory.heroItems, "heroItems")) return false;
        if (!ValidateItems(file.inventory.warehouseItems, "warehouseItems")) return false;

        if (file.heroes != null)
        {
            foreach (var h in file.heroes)
            {
                if (string.IsNullOrWhiteSpace(h.heroID)) { Debug.LogWarning("[Save] hero with empty id"); return false; }
                if (h.level < 1 || h.level > 999) { Debug.LogWarning($"[Save] hero {h.heroID} invalid level {h.level}"); return false; }
                if (h.currentHP < 0) { Debug.LogWarning($"[Save] hero {h.heroID} negative hp"); return false; }
                if (h.currentStamina < 0) { Debug.LogWarning($"[Save] hero {h.heroID} negative stamina"); return false; }
            }
        }

        return true;
    }

    bool ValidateIntegrity(GameSaveFile file)
    {
        if (file == null) return false;
        if (string.IsNullOrWhiteSpace(file.integrityHash))
            return true; // legacy save

        string actual = ComputeIntegrityHash(file);
        return string.Equals(file.integrityHash, actual, StringComparison.Ordinal);
    }

    string ComputeIntegrityHash(GameSaveFile file)
    {
        if (file == null) return string.Empty;

        string existingHash = file.integrityHash;
        file.integrityHash = string.Empty;
        string normalized = JsonUtility.ToJson(file, prettyPrint: false);
        file.integrityHash = existingHash;

        byte[] bytes = Encoding.UTF8.GetBytes(normalized);
        using var sha = SHA256.Create();
        byte[] hash = sha.ComputeHash(bytes);
        var sb = new StringBuilder(hash.Length * 2);
        foreach (byte b in hash) sb.Append(b.ToString("X2"));
        return sb.ToString();
    }

    bool TryResolveLoadCandidate(out string resolvedPath)
    {
        resolvedPath = SavePath;
        if (File.Exists(SavePath))
            return true;

        var backup = GetMostRecentBackup();
        if (string.IsNullOrWhiteSpace(backup))
            return false;

        resolvedPath = backup;
        return true;
    }

    string GetMostRecentBackup()
    {
        try
        {
            var dir = Path.GetDirectoryName(SavePath);
            if (string.IsNullOrWhiteSpace(dir) || !Directory.Exists(dir))
                return string.Empty;

            var stem = Path.GetFileNameWithoutExtension(SavePath);
            var ext = Path.GetExtension(SavePath);
            var files = Directory.GetFiles(dir, $"{stem}.bak.*{ext}");
            if (files.Length == 0)
                return string.Empty;

            Array.Sort(files, (a, b) => StringComparer.OrdinalIgnoreCase.Compare(b, a));
            return files[0];
        }
        catch
        {
            return string.Empty;
        }
    }

    bool ValidateItems(List<ItemStack> items, string sectionName)
    {
        if (items == null) return true;

        foreach (var item in items)
        {
            if (item == null)
            {
                Debug.LogWarning($"[Save] {sectionName} contains null item");
                return false;
            }
            if (string.IsNullOrWhiteSpace(item.itemID))
            {
                Debug.LogWarning($"[Save] {sectionName} contains item with empty id");
                return false;
            }
            if (item.quantity < 0)
            {
                Debug.LogWarning($"[Save] {sectionName} contains negative quantity for {item.itemID}");
                return false;
            }
        }

        return true;
    }

    static string SanitizeSaveFileStem(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return "gamesave";

        string fileNameOnly = Path.GetFileNameWithoutExtension(input);
        if (string.IsNullOrWhiteSpace(fileNameOnly))
            return "gamesave";

        var chars = new List<char>(fileNameOnly.Length);
        foreach (char ch in fileNameOnly)
        {
            chars.Add(char.IsLetterOrDigit(ch) || ch == '_' || ch == '-' ? ch : '_');
        }

        string sanitized = new string(chars.ToArray()).Trim('_');
        return string.IsNullOrWhiteSpace(sanitized) ? "gamesave" : sanitized;
    }
}
