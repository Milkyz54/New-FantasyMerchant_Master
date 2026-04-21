# Fantasy Merchant & Dungeon Tycoon — System Guide v3
อัปเดต: Seasonal Item Availability (ครบ 100%) + Bug Fixes รอบ B & M

---

## ไฟล์ทั้งหมด

| ไฟล์ | หมวด | หมายเหตุ |
|------|------|---------|
| `GameBootstrapper.cs`      | Core    | Wire ทุกระบบตามลำดับ — แก้ที่นี่ถ้าจะเพิ่ม System ใหม่ |
| `CSVLoader.cs`             | Data    | โหลด CSV ทั้งหมด + parse `seasonAvailable` column |
| `GlobalDataLibrary.cs`     | Data    | O(1) lookup ID → meta |
| `Inventory.cs`             | Economy | Gold + Item + Warehouse (แก้ B1/B4/B5/B6) |
| `EconomicLedger.cs`        | Economy | บันทึกทุก transaction |
| `DynamicMarket.cs`         | Economy | Supply/Demand + Price decay + **Seasonal Guard ครบ** |
| `EnvironmentAffector.cs`   | Economy | Carbon → Fatigue multiplier |
| `BankruptcyManager.cs`     | Economy | Crisis + Loan + Part-time (แก้ B2/B8/B9) |
| `DailyCycleManager.cs`     | Economy | Day-End orchestrator (6 steps) |
| `WarningSystem.cs`         | Economy | Alert events |
| `GameTimeManager.cs`       | Time    | Calendar + Season + Events (แก้ B3) |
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
    └─ BankruptcyManager.RewireEvents()  ← [B2] เรียกหลัง SaveManager เสร็จ
```

---

## DailyCycleManager — 6 Steps

```
ProcessDayEnd()
  ├─ Step1: BuildingInstance.OnDayPassed()        ← decay durability
  ├─ Step2: Inventory.AddGold (passive - upkeep)  ← รายได้สุทธิ
  ├─ Step3: GameTimeManager.TriggerEvent()        ← seasonal event roll
  ├─ Step4: HeroFatigue                           ← fatigue + recovery building
  ├─ Step5: DynamicMarket.ProcessDayEnd()         ← price recovery (freeze out-of-season)
  └─ Step6: WarningSystem.EvaluateAll()           ← building + economy alerts
```

> **[M4]** Step5 จะ **freeze ราคาไอเทม out-of-season** ไว้ ไม่คำนวณ Recovery/ExternalModifier
> จนกว่าจะถึงฤดูกาลที่ไอเทมนั้นเปิดขาย

---

## ✅ Seasonal Item Availability — ครบ 100%

README เดิมระบุว่ารองรับ 70% มีช่องโหว่ 1 จุด  
**ปัจจุบันครบทั้งหมดแล้ว** โดยแก้ใน 3 ไฟล์:

### CSVLoader.cs
- เพิ่ม field `seasonAvailable` ใน `PriceVolatilityData`
- `LoadPrices()` อ่าน column index 7 พร้อม fallback `"All"` (backward compatible)

### DynamicMarket.cs — ครอบคลุม 4 จุด
| จุด | รายละเอียด | สถานะ |
|-----|-----------|-------|
| `MarketEntry.seasonAvailable` | field เก็บค่าจาก CSV | ✅ |
| `IsAvailableInCurrentSeason()` | รองรับ multi-season `"Summer,Winter"` และ case-insensitive | ✅ |
| `SellItem()` | เช็ค season ก่อนอนุญาตให้ขาย | ✅ |
| `BuyItem()` | เช็ค season ก่อนอนุญาตให้ซื้อ [M1] | ✅ |
| `ProcessDayEnd()` | freeze ราคา out-of-season [M4] | ✅ |

### Fixed_Price_Volatility.csv — รูปแบบที่รองรับ
```csv
resourceID,resource,basePrice,volatility,priceRange,trigger,notes,seasonAvailable
RS002,ผักสด,30,ต่ำ,20-50,...,...,All
RS007,ผลไม้เมืองร้อน,80,กลาง,50-120,...,...,Summer
RS008,เห็ดหิมะ,120,สูง,80-200,...,...,Winter
RS009,ดอกไม้ฤดูใบไม้ผลิ,60,ต่ำ,40-90,...,...,Spring
RS010,ผลไม้วิเศษ,50,สูง,...,...,...,Summer,Winter
RS011,หญ้าแคทนิป,15,ต่ำ,...,...,...,Spring,Autumn
```
> ค่าที่ใส่ได้: `All` | `Spring` | `Summer` | `Autumn` | `Winter` | คั่นหลายฤดูด้วย `,`
> ถ้าเว้นว่าง = `All` (ไม่กระทบ CSV เก่า)

---

## Bug Fix Log — รอบ B (Core Systems)

| ID | ไฟล์ | ความรุนแรง | ปัญหาเดิม | สิ่งที่แก้ |
|----|------|-----------|-----------|-----------|
| B1 | `GameBootstrapper` + `Inventory` | 🔴 | `inv.gold = startGold` ไม่ trigger `OnGoldChanged` → BankruptcyManager ไม่รู้ gold เริ่มต้น | เพิ่ม `Inventory.SetStartGold()` ที่ fire event |
| B2 | `GameBootstrapper` + `BankruptcyManager` | 🔴 | `BankruptcyManager.Awake()` subscribe event ก่อน systems wire-up เสร็จ | เพิ่ม `RewireEvents()` เรียกหลัง Bootstrap สุดท้าย |
| B3 | `GameTimeManager` | 🟡 | `startTimeOfDay` apply ใน `Awake()` ก่อน Bootstrapper set ค่า → เวลาเริ่มต้นผิดเสมอ | ย้ายไป `Start()` |
| B4 | `Inventory` | 🔴 | `RemoveItem()` fallback ไป warehouse โดยไม่แจ้ง caller → log ผิด + debug ยาก | ลบ silent fallback ออก |
| B5 | `Inventory` | 🟡 | `WithdrawFromWarehouse()` log ไป Ledger 2 ครั้ง | ใช้ internal transfer โดยตรง |
| B6 | `Inventory` | 🔴 | `DepositToWarehouse()` ไม่เช็ค `HasItem()` ก่อน remove + double-log | เพิ่มเช็ค + ใช้ internal transfer |
| B8 | `BankruptcyManager` | 🔴 | `RepayLoan()` `RemoveAt()` ก่อน invoke event → subscriber รับ stale reference | เก็บ `repaidLoan` ก่อน remove |
| B9 | `BankruptcyManager` | 🟡 | `_passiveIncomePenaltyActive` reset ทันทีแม้ยังมี defaulted loan อื่น | reset เฉพาะเมื่อไม่มี defaulted loan เหลือ |
| B10 | `CSVLoader` | 🔴 | `SplitRow()` ใช้ Substring + skip `"` ด้วย `continue` → content ใน quoted field หาย → column offset | rewrite ด้วย `StringBuilder` |

---

## Bug Fix Log — รอบ M (Market / Seasonal)

| ID | ไฟล์ | ความรุนแรง | ปัญหาเดิม | สิ่งที่แก้ |
|----|------|-----------|-----------|-----------|
| M1 | `DynamicMarket` | 🔴 | `BuyItem()` ไม่มี season guard → ซื้อได้ทุกฤดูแม้ไอเทมเป็น seasonal | เพิ่ม `IsAvailableInCurrentSeason()` |
| M2 | `DynamicMarket` | 🔴 | `BuyItem()` `SpendGold()` ก่อน `AddItem()` → ถ้า slot/weight เต็ม เงินหายไปเลย | เช็ค `CanAddHeroItem()` ก่อน `SpendGold()` |
| M3 | `DynamicMarket` | 🟡 | `IsAvailableInCurrentSeason()` รองรับฤดูเดียว → `"Summer,Winter"` return false เสมอ | split ด้วย `,` รองรับ multi-season |
| M4 | `DynamicMarket` | 🟡 | `ProcessDayEnd()` คำนวณ `RecoverPrice()` + `externalModifier` แม้ไอเทม out-of-season | ข้ามและ freeze ราคาไอเทมนอกฤดู |

---

## API Quick Reference

```csharp
// Save / Load
SaveManager.Instance.SaveGame();
bool loaded = SaveManager.Instance.LoadGame();
bool hasSave = SaveManager.Instance.HasSaveFile();

// Dungeon
DungeonManager.Instance.StartRun(hero);
DungeonManager.Instance.AdvanceFloor();
DungeonManager.Instance.Escape();

// Boss Invasion
BossInvasionManager.Instance.StartFight(heroes);

// Hero
HeroManager.Instance.Recruit("HR001");
var heroes = HeroManager.Instance.GetAvailableHeroes();

// Seasonal Item — ครบแล้ว ใช้ได้เลย
bool canTrade = DynamicMarket.Instance.IsAvailableInCurrentSeason("RS007");
int revenue   = DynamicMarket.Instance.SellItem("RS007", qty);   // return 0 ถ้านอกฤดู
bool bought   = DynamicMarket.Instance.BuyItem("RS007", qty);    // return false ถ้านอกฤดู

// UI: Grey-out ปุ่มซื้อ/ขายก่อน render
sellButton.interactable = DynamicMarket.Instance.IsAvailableInCurrentSeason(resourceID);

// Inventory
Inventory.Instance.SetStartGold(500);          // Bootstrap เท่านั้น
Inventory.Instance.DepositToWarehouse(id, qty);
Inventory.Instance.WithdrawFromWarehouse(id, qty);

// BankruptcyManager
BankruptcyManager.Instance.RewireEvents();     // เรียกหลัง Bootstrap เสร็จ
BankruptcyManager.Instance.RequestEmergencyLoan(200);
BankruptcyManager.Instance.RepayLoan();
```

---

## คำถาม: CSV รองรับ Seasonal Item ครอบคลุมแค่ไหน?

**คำตอบ: ✅ ครบ 100% แล้ว**

| Layer | สถานะ |
|-------|-------|
| CSV column `seasonAvailable` | ✅ เพิ่มแล้ว, backward compatible |
| Parse ใน `CSVLoader.LoadPrices()` | ✅ อ่าน column 7, fallback `"All"` |
| `MarketEntry.seasonAvailable` | ✅ มี field แล้ว |
| `IsAvailableInCurrentSeason()` | ✅ รองรับ single & multi-season |
| `SellItem()` season guard | ✅ block ขายนอกฤดู |
| `BuyItem()` season guard | ✅ block ซื้อนอกฤดู [M1] |
| `ProcessDayEnd()` price freeze | ✅ ราคาไม่ขยับระหว่างปิดฤดู [M4] |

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

## Unity Setup Checklist

```
UNITY INTEGRATION CHECKLIST — Fantasy Merchant v3

[ ] 1. SCENE SETUP
    - สร้าง Scene ชื่อ "Bootstrapper" (Scene แรกใน Build Settings)
    - วาง Empty GameObject ชื่อ "GameBootstrapper" → attach GameBootstrapper.cs
    - ไม่มี Script อื่นใน Scene นี้นอกจาก GameBootstrapper

[ ] 2. CSV FILES
    - วาง Fixed_*.csv ทุกไฟล์ใน Assets/Resources/Data/
    - ตรวจ: ไม่มี BOM (UTF-8 without BOM)
    - ตรวจ: Header อยู่แถวแรก ไม่มี blank row นำหน้า
    - [NEW] Fixed_Price_Volatility.csv ต้องมี column seasonAvailable เป็น column ที่ 8
      - ค่าที่ใช้ได้: All | Spring | Summer | Autumn | Winter | หรือ คั่นหลายฤดูด้วย ,
      - ถ้าไม่มี column นี้ระบบ fallback เป็น "All" อัตโนมัติ (ไม่ crash)

[ ] 3. SCRIPTABLEOBJECT ASSETS
    - สร้าง WeaponDurabilityData asset สำหรับแต่ละอาวุธ
    - สร้าง BuildingDurabilityData asset สำหรับแต่ละอาคาร
    - ตรวจ: buildingID ตรงกับ BLD001-BLD012 ใน BuildingDurability.csv

[ ] 4. NAMESPACE / ENUM CONFLICTS
    - ตรวจ: ไม่มีไฟล์อื่นที่ประกาศ enum ซ้ำ:
      - DurabilityState    → BuildingInstance.cs เท่านั้น
      - InvasionDifficulty → BuildingInstance.cs เท่านั้น
      - TransactionType    → EconomicLedger.cs เท่านั้น
    - ถ้าเจอ CS0101 → หา enum ที่ซ้ำแล้วลบออก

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
    - ถ้า Unity ขึ้น CS0246 → ตรวจลำดับ:
      BuildingInstance.cs ต้องคอมไพล์ก่อน DurabilitySystem.cs, DailyCycleManager.cs
    - แก้: ใส่ BuildingInstance.cs ในโฟลเดอร์ Plugins หรือใช้ Assembly Definition (.asmdef)

[ ] 10. FIRST RUN TEST
    - เปิด Console: กด Play → ต้องเห็น "[GameBootstrapper] ✅ ระบบทั้งหมดพร้อม!"
    - ถ้าเห็น NullReferenceException → เช็ค System ที่ระบุใน Stack Trace
    - วันแรก: กด Play → รอ 1 Game Day → ต้องเห็น "[DailyCycle] === Day End: ===" ใน Console
    - [NEW] ทดสอบ Seasonal: ตั้ง month=6 (Summer) → SellItem("RS007") ต้องสำเร็จ
                              ตั้ง month=1 (Winter) → SellItem("RS007") ต้องคืน 0

[ ] 11. COMMON MISTAKES
    - อย่าใส่ HeroManager.Recruit() ก่อน CSVLoader โหลดเสร็จ
      → โทร Recruit() ใน Start() หรือหลัง OnLoadCompleted event
    - DailyCycleManager.cityBuildings ต้อง populate ก่อน Day End ครั้งแรก
      → เรียก DailyCycleManager.Instance.RegisterBuilding(b) ทันทีที่สร้างอาคาร
    - SaveManager.LoadGame() ต้องเรียกหลัง GameBootstrapper.Awake() เสร็จ
      → เรียกใน Start() ของ GameBootstrapper หรือ Scene ถัดไป
    - [NEW] อย่า assign inv.gold ตรงๆ ใน script อื่น
      → ใช้ Inventory.Instance.AddGold() หรือ SetStartGold() เสมอ
    - [NEW] อย่าเรียก RemoveItem() แล้วคาดหวังว่าจะดึงจาก warehouse อัตโนมัติ
      → ระบุ fromWarehouse:true ถ้าต้องการดึงจากคลัง
```
