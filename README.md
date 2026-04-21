# Fantasy Merchant & Dungeon Tycoon — System Guide v2
อัปเดต: รวม Combat, Save, UI, Fatigue

---

## ไฟล์ทั้งหมด

| ไฟล์ | หมวด | หมายเหตุ |
|------|------|---------|
| `GameBootstrapper.cs`      | Core    | Wire ทุกระบบตามลำดับ — แก้ที่นี่ถ้าจะเพิ่ม System ใหม่ |
| `CSVLoader.cs`             | Data    | โหลด CSV ทั้งหมด |
| `GlobalDataLibrary.cs`     | Data    | O(1) lookup ID → meta |
| `Inventory.cs`             | Economy | Gold + Item + Warehouse |
| `EconomicLedger.cs`        | Economy | บันทึกทุก transaction |
| `DynamicMarket.cs`         | Economy | Supply/Demand + Price decay |
| `EnvironmentAffector.cs`   | Economy | Carbon → Fatigue multiplier |
| `BankruptcyManager.cs`     | Economy | Crisis + Loan + Part-time |
| `DailyCycleManager.cs`     | Economy | Day-End orchestrator (6 steps) |
| `WarningSystem.cs`         | Economy | Alert events |
| `GameTimeManager.cs`       | Time    | Calendar + Season + Events |
| `BuildingInstance.cs`      | City    | Runtime state ของอาคาร |
| `DurabilitySystem.cs`      | City    | WeaponDurabilityData + WeaponInstance |
| `HeroInstance.cs`          | Combat  | Runtime state ของฮีโร่ |
| `HeroManager.cs`           | Combat  | Roster + Salary + Morale |
| `DungeonManager.cs`        | Combat  | Floor progression + Drop + Midnight |
| `BossInvasionManager.cs`   | Combat  | City defense event 10/15/20 |
| `SaveManager.cs`           | Persist | เซฟ/โหลด JSON ทุก System |
| `WarningUIController.cs`   | UI      | Bridge: WarningSystem → UI prefab |
| `BuildingHealthBar.cs`     | UI      | Health bar + VFX smoke/fire |

---

## Dependency Order (GameBootstrapper)

```
1.  CSVLoader              ← ทุกระบบต้องการ
2.  GlobalDataLibrary      ← ต้องหลัง CSV
3.  Inventory              ← ต้องก่อน Ledger
4.  GameTimeManager        ← ต้องก่อน Ledger (timestamp)
5.  EconomicLedger         ← ต้องหลัง Inventory + Time
6.  DynamicMarket          ← ต้องหลัง Ledger
7.  EnvironmentAffector    ← independent
8.  BankruptcyManager      ← ต้องหลัง Inventory
9.  WarningSystem          ← ต้องหลัง Bankruptcy + Env
10. DailyCycleManager      ← orchestrator รอทุกคน
11. HeroManager            ← ต้องหลัง Inventory + DailyCycle
12. DungeonManager         ← ต้องหลัง HeroManager
13. BossInvasionManager    ← ต้องหลัง DailyCycle (cityBuildings sync)
14. SaveManager            ← ต้องสุดท้าย
```

---

## DailyCycleManager — 6 Steps

```
ProcessDayEnd()
  ├─ Step1: BuildingInstance.OnDayPassed()        ← decay durability
  ├─ Step2: Inventory.AddGold (passive - upkeep)  ← รายได้สุทธิ
  ├─ Step3: GameTimeManager.TriggerEvent()        ← seasonal event roll
  ├─ Step4: HeroFatigue                           ← fatigue + recovery building
  ├─ Step5: DynamicMarket.ProcessDayEnd()         ← price recovery
  └─ Step6: WarningSystem.EvaluateAll()           ← building + economy alerts
```

---

## คำถาม: CSV รองรับ Seasonal Item ครอบคลุมแค่ไหน?

**คำตอบสั้น: รองรับ 70% — มีช่องโหว่ 1 จุด**

สิ่งที่มีแล้ว:
- `Fixed_Events_Season.csv` มี `ผลต่อราคาสินค้า` และ `Durability (Duration/Persistence)`
- `Fixed_Price_Volatility.csv` มี `Trigger` column (เช่น "ฤดูกาล", "demand สูง")
- `DailyCycleManager.Step3` → `DynamicMarket.SetEventModifier()` ปรับราคาตาม event ได้แล้ว

สิ่งที่ยังขาด:
- **ไม่มี `seasonalAvailability` field ใน Item CSV** → ไอเทม "ขายได้เฉพาะฤดูร้อน" ยังทำไม่ได้
- วิธีแก้: เพิ่ม column `seasonAvailable` ใน `Fixed_Price_Volatility.csv` เช่น:
  ```
  RS010,ผลไม้เวทมนตร์,50,สูง,...,Summer
  RS011,หญ้าแคทนิป,15,ต่ำ,...,Spring|Autumn
  ```
  แล้วใน `DynamicMarket.SellItem()` เช็ก `GameTimeManager.Instance.CurrentSeason`
  ก่อนอนุญาตให้ขาย

---

## คำถาม: ควรใช้ Pattern ไหน — Singleton vs ScriptableObject?

**คำตอบ: ใช้ทั้งคู่ในบทบาทที่ต่างกัน**

| Pattern | ใช้กับ | เหตุผล |
|---------|--------|--------|
| **Singleton MonoBehaviour** | Systems ที่มี state เปลี่ยนตลอด (Inventory, Market, Time) | ต้องการ Update(), Coroutine, event system |
| **ScriptableObject** | ข้อมูลคงที่ที่ไม่เปลี่ยน (WeaponDurabilityData, BuildingDurabilityData) | แก้ตัวเลขใน Inspector โดยไม่ต้อง recompile, drag-assign ได้ง่าย |
| **Plain C# class** | Runtime instance (HeroInstance, BuildingInstance, WeaponInstance) | ไม่ต้องการ Unity lifecycle, testable, serializable |

**กฎง่ายๆ:**
- "ข้อมูลตั้งต้น (config)" → ScriptableObject
- "ข้อมูล runtime ที่เปลี่ยน" → Plain C# class หรือ Singleton
- "Orchestrator / Manager" → Singleton MonoBehaviour

---

## คำถาม: Decoupling — วิธีแยก WeatherManager ออกจาก ItemEconomy

**Pattern ที่ใช้ในโปรเจกต์นี้: Event-Driven Decoupling**

```
WeatherManager (ส่ง event)
  └─ OnWeatherChanged?.Invoke(WeatherType.Storm)

EnvironmentAffector (ฟัง event — ไม่รู้จัก WeatherManager)
  └─ Subscribe: WeatherManager.OnWeatherChanged += HandleWeather

DynamicMarket (ฟัง event จาก EnvironmentAffector — ไม่รู้จัก Weather)
  └─ EnvironmentAffector.OnLevelChanged → SetEventModifier()
```

ผลลัพธ์:
- WeatherManager ไม่รู้จัก DynamicMarket เลย
- ถ้าเพิ่ม WeatherManager ใหม่ ไม่ต้องแก้ DynamicMarket

**วิธีเพิ่ม WeatherManager โดยไม่รื้อโครงสร้าง:**
```csharp
public class WeatherManager : MonoBehaviour
{
    public static WeatherManager Instance { get; private set; }
    public event Action<Season, float> OnWeatherIntensityChanged;

    void Start()
    {
        // ฟัง season จาก GameTimeManager
        GameTimeManager.Instance.OnDayEnd += d =>
        {
            float intensity = CalculateIntensity(GameTimeManager.Instance.CurrentSeason);
            OnWeatherIntensityChanged?.Invoke(GameTimeManager.Instance.CurrentSeason, intensity);
        };
    }
}

// ใน EnvironmentAffector.Start():
// WeatherManager.Instance.OnWeatherIntensityChanged += (season, intensity) =>
//     AddCarbon(Mathf.RoundToInt(intensity * 10), "weather");
```

---

## Unity Setup Checklist สำหรับ Cursor

คัดลอก checklist นี้ไปให้ Cursor ตรวจสอบ:

```
UNITY INTEGRATION CHECKLIST — Fantasy Merchant

[ ] 1. SCENE SETUP
    - สร้าง Scene ชื่อ "Bootstrapper" (Scene แรกใน Build Settings)
    - วาง Empty GameObject ชื่อ "GameBootstrapper" → attach GameBootstrapper.cs
    - ไม่มี Script อื่นใน Scene นี้นอกจาก GameBootstrapper

[ ] 2. CSV FILES
    - วาง Fixed_*.csv ทุกไฟล์ใน Assets/Resources/Data/
    - ตรวจ: ไม่มี BOM (UTF-8 without BOM) ถ้าเปิดด้วย Notepad จะมีปัญหา
    - ตรวจ: Header อยู่แถวแรก ไม่มี blank row นำหน้า

[ ] 3. SCRIPTABLEOBJECT ASSETS
    - สร้าง WeaponDurabilityData asset สำหรับแต่ละอาวุธ (Create > ItemDatabase > Weapon Durability)
    - สร้าง BuildingDurabilityData asset สำหรับแต่ละอาคาร (Create > ItemDatabase > Building Durability)
    - ตรวจ: buildingID ใน ScriptableObject ตรงกับ BLD001-BLD012 ใน BuildingDurability.csv

[ ] 4. NAMESPACE / ENUM CONFLICTS
    - ตรวจ: ไม่มีไฟล์อื่นใน project ที่ประกาศ enum ซ้ำ:
      - DurabilityState (ประกาศใน BuildingInstance.cs เท่านั้น)
      - InvasionDifficulty (ประกาศใน BuildingInstance.cs เท่านั้น)
      - TransactionType (ประกาศใน EconomicLedger.cs เท่านั้น)
    - ถ้าเจอ CS0101 (duplicate type) → หา enum ที่ซ้ำแล้วลบออก

[ ] 5. TEXTMESHPRO
    - WarningUIController และ BuildingHealthBar ใช้ TextMeshProUGUI
    - ตรวจ: import TMP package (Window > Package Manager > TextMeshPro)

[ ] 6. WARNING SYSTEM UI
    - สร้าง Canvas > Panel "AlertContainer"
    - สร้าง Prefab "AlertItem" ที่มี TextMeshProUGUI และ Image
    - วาง WarningUIController บน Canvas → assign alertPrefab และ alertContainer

[ ] 7. BUILDING HEALTH BARS
    - วาง BuildingHealthBar บน Building GameObject แต่ละหลัง
    - Assign trackedBuilding, healthSlider, smokeVFX, fireVFX ใน Inspector
    - smokeVFX / fireVFX: ควรเป็น Particle System ที่ SetActive(false) เป็น default

[ ] 8. SAVE FILE PATH
    - SaveManager ใช้ Application.persistentDataPath
    - PC: %APPDATA%\..\LocalLow\[Company]\[Product]\gamesave.json
    - ตรวจ: ถ้าเปลี่ยนชื่อ Company/Product ใน PlayerSettings → path เปลี่ยน → save file หาย

[ ] 9. COMPILATION ORDER (สำคัญมาก)
    - ถ้า Unity ขึ้น CS0246 (type not found) → ตรวจลำดับ:
      BuildingInstance.cs ต้องคอมไพล์ก่อน DurabilitySystem.cs, DailyCycleManager.cs
    - แก้: ใส่ BuildingInstance.cs ในโฟลเดอร์ Plugins หรือใช้ Assembly Definition (.asmdef)

[ ] 10. FIRST RUN TEST (ใช้ตรวจใน Play Mode)
    - เปิด Console: กด Play → ต้องเห็น "[GameBootstrapper] ✅ ระบบทั้งหมดพร้อม!"
    - ถ้าเห็น NullReferenceException → เช็ค System ที่ระบุใน Stack Trace
    - ใช้ Debug.Log("[Save] ✅") เพื่อยืนยันว่า SaveManager โหลดได้
    - วันแรก: กด Play → รอ 1 Game Day → ต้องเห็น "[DailyCycle] === Day End: ===" ใน Console

[ ] 11. COMMON MISTAKES
    - อย่าใส่ HeroManager.Recruit() ก่อนที่ CSVLoader โหลด CSV เสร็จ
      → โทร Recruit() ใน Start() หรือหลัง OnLoadCompleted event
    - DailyCycleManager.cityBuildings ต้อง populate ก่อน Day End ครั้งแรก
      → เรียก DailyCycleManager.Instance.RegisterBuilding(b) ทันทีที่สร้างอาคาร
    - SaveManager.LoadGame() ต้องเรียกหลัง GameBootstrapper.Awake() เสร็จ
      → เรียกใน Start() ของ GameBootstrapper หรือ Scene ถัดไป
```

---

## API Quick Reference

```csharp
// Save / Load
SaveManager.Instance.SaveGame();
bool loaded = SaveManager.Instance.LoadGame();
bool hasSave = SaveManager.Instance.HasSaveFile();

// Dungeon
DungeonManager.Instance.StartRun(hero);      // เริ่ม run
DungeonManager.Instance.AdvanceFloor();      // ไปต่อ
DungeonManager.Instance.Escape();            // กลับ

// Boss Invasion
BossInvasionManager.Instance.StartFight(heroes);  // สู้

// Hero
HeroManager.Instance.Recruit("HR001");
var heroes = HeroManager.Instance.GetAvailableHeroes();

// Seasonal item availability (TODO: เพิ่ม column ใน CSV)
// ตัวอย่างโค้ดที่ควรเพิ่ม:
// bool canSell = item.seasonAvailable == "All" ||
//               item.seasonAvailable.Contains(GameTimeManager.Instance.CurrentSeason.ToString());
```
