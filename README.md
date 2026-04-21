# Fantasy Merchant & Dungeon Tycoon — System Guide v3
อัปเดต: Seasonal Item Availability (ครบ 100%) + Bug Fixes รอบ B & M

> เอกสารนี้อธิบายสถานะ implementation ปัจจุบันของรีโปเป็นหลัก
> ถ้ามีระบบที่วางแผนจะทำเพิ่ม ควรแยกไว้ใน section `Planned / TODO` ต่างหาก

---

## Project Structure

รีโปนี้จัดใหม่ให้แยกส่วนชัดเจนขึ้น:

- `Scripts/Core` ระบบ bootstrap, save/load, เวลา, data library
- `Scripts/Core/GameSessionManager.cs` ตัวเริ่ม session: โหลดเซฟเดิมหรือ seed world เริ่มต้นให้อัตโนมัติ
- `Scripts/Core/LoginManager.cs` local profile login สำหรับเข้าเกมและแยก save ต่อผู้เล่น
- `Scripts/Economy` ระบบ inventory, market, ledger, environment, warning, crafting, positive notifications, daily cycle
- `Scripts/Combat` ระบบ hero, dungeon, boss invasion, combat math
- `Scripts/Hero` ระบบ fatigue / recovery ของฮีโร่
- `Data/Fixed_Hero_Grade_Rolls.csv` ตารางสุ่มเกรดฮีโร่จากหัวใจบอส
- `Scripts/Farm` ระบบปลูก/เก็บและ gathering node
- `Scripts/Items` ระบบ equip / upgrade / runtime item helpers
- `Scripts/City` durability และ runtime state ของอาคาร
- `Scripts/UI` ตัวเชื่อม warning/notification/health bar และ dashboard
- `Data` CSV ที่ใช้เป็น source data รวม crafting recipes
- `Docs/Architecture` แผนภาพโครงสร้างระบบ
- `Docs/Checklists` checklist สำหรับเปิดใน Unity และทดสอบจริง
- `Docs/Concept` ไฟล์ PDF concept game และ raw product catalog อ้างอิง
- `Docs/Patches` ไฟล์ patch/reference เก่าที่เก็บไว้เป็นเอกสารประกอบ

ไฟล์ `DailyCycleManager_FatiguePatch.cs` ถูกเก็บเป็น reference ใน `Docs/Patches`
เพื่อไม่ให้สับสนว่าเป็น runtime script หลัก

---

## Implementation Status

### Implemented Now
- Core runtime: bootstrap, local profile login, session flow, save/load, game time, weather
- Economy loop: inventory, warehouse, ledger, dynamic market, environment, bankruptcy, warnings
- Combat loop: heroes, dungeon, boss invasion, centralized combat math
- Hero progression: grade roll / reroll จากหัวใจบอส พร้อม save/load grade
- City/Farm/Items: buildings, durability, farming, gathering, crafting, equipment, upgrades
- UI bridges: warnings, notifications, building health, economy dashboard, price ticker

### Partially Implemented / Needs Unity Wiring
- UI prefab bindings และ scene references ยังต้องผูกใน Inspector ของ Unity
- Dashboard และ ticker พร้อมใช้ แต่ยังเป็น lightweight analytics ไม่ใช่กราฟ production เต็มรูปแบบ
- Local login เป็น profile system แบบออฟไลน์ในเครื่อง ยังไม่ใช่ online account/backend auth

### Planned / Nice To Have
- ระบบ login UI เต็มรูปแบบบนหน้า title/menu
- forecast/comparison widgets เพิ่มใน dashboard
- unique equipment instance เต็มรูปแบบสำหรับของที่ถอดเก็บรายชิ้น

---

## Runtime Files Present

| ไฟล์ | หมวด | หมายเหตุ |
|------|------|---------|
| `GameBootstrapper.cs`      | Core    | Wire ทุกระบบตามลำดับ — แก้ที่นี่ถ้าจะเพิ่ม System ใหม่ |
| `CSVLoader.cs`             | Data    | โหลด CSV ทั้งหมด + parse `seasonAvailable` column |
| `GlobalDataLibrary.cs`     | Data    | O(1) lookup ID → meta |
| `GameSessionManager.cs`    | Core    | คุม new game / auto-load / starter world state |
| `LoginManager.cs`          | Core    | local profile login + per-profile save slot |
| `Inventory.cs`             | Economy | Gold + Item + Warehouse (แก้ B1/B4/B5/B6) |
| `EconomicLedger.cs`        | Economy | บันทึกทุก transaction |
| `DynamicMarket.cs`         | Economy | Supply/Demand + Price decay + **Seasonal Guard ครบ** |
| `EnvironmentAffector.cs`   | Economy | Carbon → Fatigue multiplier |
| `BankruptcyManager.cs`     | Economy | Crisis + Loan + Part-time (แก้ B2/B8/B9) |
| `DailyCycleManager.cs`     | Economy | Day-End orchestrator (5 steps) |
| `WarningSystem.cs`         | Economy | Alert events |
| `CraftingManager.cs`       | Economy | ตรวจสูตรคราฟ + หักวัตถุดิบ/ความทนทานอาคาร |
| `CraftSystem.cs`           | Economy | alias ตามชื่อในแผนเกม ใช้งานร่วมกับ CraftingManager |
| `NotificationSystem.cs`    | Economy | Positive feedback เช่นเลเวลอัป/คราฟสำเร็จ/กำไรสูง |
| `GameTimeManager.cs`       | Time    | Calendar + Season + Events (แก้ B3) |
| `BuildingInstance.cs`      | City    | Runtime state ของอาคาร |
| `DurabilitySystem.cs`      | City    | WeaponDurabilityData + WeaponInstance |
| `HeroInstance.cs`          | Combat  | Runtime state ของฮีโร่ |
| `HeroManager.cs`           | Combat  | Roster + Salary + Morale |
| `CombatMath.cs`            | Combat  | รวมสูตรคำนวณดาเมจไว้จุดเดียว |
| `CombatCalculator.cs`      | Combat  | alias ตามชื่อในแผนเกม ชี้เข้าระบบสูตรต่อสู้เดียวกัน |
| `HeroFatigueSystem.cs`     | Hero    | stress, recovery, debuff orchestration |
| `FarmManager.cs`           | Farm    | ปลูก/เก็บผลผลิต, season/weather modifier |
| `ResourceGathering.cs`     | Farm    | ขุดแร่/ตกปลา/ตัดไม้ พร้อม stamina cost |
| `EquipmentManager.cs`      | Items   | แปลง item อาวุธเป็น WeaponInstance, equip/unequip ให้ฮีโร่ |
| `UpgradeManager.cs`        | Items   | ใช้วัตถุดิบและทองเพื่ออัปเกรดอุปกรณ์ที่สวมอยู่ |
| `DungeonManager.cs`        | Combat  | Floor progression + Drop + Midnight |
| `BossInvasionManager.cs`   | Combat  | City defense event 10/15/20 |
| `SaveManager.cs`           | Persist | เซฟ/โหลด JSON ทุก System |
| `WarningUIController.cs`   | UI      | Bridge: WarningSystem → UI prefab |
| `NotificationUIController.cs` | UI   | Bridge: NotificationSystem → UI prefab |
| `BuildingHealthBar.cs`     | UI      | Health bar + VFX smoke/fire |
| `EconomyDashboardUI.cs`    | UI      | P&L summary + industry pie + recent bars |
| `PriceTickerUI.cs`         | UI      | แสดงราคาแบบ realtime จาก DynamicMarket |

Data ใหม่ที่เพิ่ม:
- `Fixed_Utility_Items.csv` สำหรับไอเทมรดน้ำ/ตัวช่วยคราฟ
- `Fixed_Equipment_Items.csv` สำหรับข้อมูลอุปกรณ์ที่ equip ได้
- `Fixed_Upgrade_Recipes.csv` สำหรับสูตรอัปเกรดอุปกรณ์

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
8.  WeatherManager         ← independent แต่ส่งผลกับ farm / market / dashboard
9.  BankruptcyManager      ← ต้องหลัง Inventory
10. WarningSystem          ← ต้องหลัง Bankruptcy + Environment
11. NotificationSystem     ← positive feedback
12. DailyCycleManager      ← orchestrator รอทุกคน
13. HeroManager            ← ต้องหลัง Inventory + DailyCycle
14. HeroFatigueSystem      ← ต้องหลัง HeroManager
15. FarmManager / ResourceGathering
16. CraftingManager / EquipmentManager / UpgradeManager
17. DungeonManager         ← ต้องหลัง HeroManager
18. BossInvasionManager    ← ต้องหลัง DailyCycle (cityBuildings sync)
19. LoginManager           ← local profile flow
20. SaveManager            ← ต้องหลัง systems หลัก
21. GameSessionManager     ← auto-login → load save / seed world
    └─ BankruptcyManager.RewireEvents()  ← [B2] เรียกหลัง bootstrap เสร็จ
```

> หมายเหตุ: ในโค้ดจริง `LoginManager` ถูกสร้างก่อน `SaveManager` และ `GameSessionManager`
> เพื่อให้ save file name แยกตาม profile ได้ตั้งแต่เริ่ม session

---

## World Boot Flow

เมื่อเปิดเกม:

1. `CSVLoader` จะลองโหลดจาก `Resources/Data/*.csv`
2. ถ้าไม่มี asset ใน `Resources` จะ fallback ไปอ่านจากโฟลเดอร์ `Data/` ของรีโปโดยตรง
3. `GlobalDataLibrary` จะ rebuild item/building/hero/service catalogs จาก CSV
4. `DynamicMarket` จะ initialize ข้อมูลราคาเริ่มต้นจาก CSV
5. `LoginManager` จะ auto-login โปรไฟล์ล่าสุด หรือสร้างโปรไฟล์ local เริ่มต้นให้
6. `GameSessionManager` จะ:
   - โหลดเซฟเดิม ถ้ามี
   - ถ้าไม่มีเซฟ จะ seed ฮีโร่เริ่มต้น + starter items + เมืองเริ่มต้นให้
7. `NormalizeWorldState()` จะเติม buildings / farm plots / gathering nodes ที่ขาดให้ครบ
```

---

## DailyCycleManager — Current Steps

```
ProcessDayEnd()
  ├─ Step1: BuildingInstance.OnDayPassed()        ← decay durability
  ├─ Step2: Passive income + upkeep settlement     ← รายรับ/รายจ่ายเมือง
  ├─ Step3: GameTimeManager.TriggerEvent()        ← seasonal event roll
  ├─ Step4: DynamicMarket.ProcessDayEnd()         ← price recovery (freeze out-of-season)
  └─ Step5: WarningSystem.EvaluateAll()           ← building + economy alerts
```

> **[M4]** Step4 จะ **freeze ราคาไอเทม out-of-season** ไว้ ไม่คำนวณ Recovery/ExternalModifier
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

## Applied Fix Log — รอบ B (Core Systems)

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

## Applied Fix Log — รอบ M (Market / Seasonal)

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

## คำถาม: Decoupling — วิธีที่ WeatherManager เชื่อมกับระบบเศรษฐกิจโดยไม่ผูกกันแน่น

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
- ถ้าจะขยาย weather logic เพิ่ม ก็ไม่ต้องรื้อ DynamicMarket

**ตัวอย่าง pattern ถ้าจะขยาย WeatherManager เพิ่มโดยไม่รื้อโครงสร้าง:**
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
    - แนะนำ: วาง Fixed_*.csv ทุกไฟล์ใน Assets/Resources/Data/
    - ถ้ายังอยู่ในโฟลเดอร์ Data/ ที่ root ของโปรเจกต์ ระบบมี fallback loader ให้แล้ว
    - ตรวจ: ไม่มี BOM (UTF-8 without BOM)
    - ตรวจ: Header อยู่แถวแรก ไม่มี blank row นำหน้า
    - [NEW] Fixed_Price_Volatility.csv ต้องมี column seasonAvailable เป็น column ที่ 8
      - ค่าที่ใช้ได้: All | Spring | Summer | Autumn | Winter | หรือ คั่นหลายฤดูด้วย ,
      - ถ้าไม่มี column นี้ระบบ fallback เป็น "All" อัตโนมัติ (ไม่ crash)

[ ] 3. SCRIPTABLEOBJECT ASSETS
    - ไม่จำเป็นต้องสร้าง WeaponDurabilityData asset เอง ถ้าใช้ flow CSV + runtime creation ปัจจุบัน
    - ไม่จำเป็นต้องสร้าง BuildingDurabilityData asset เอง ถ้าใช้ flow runtime seed ปัจจุบัน
    - สร้าง asset เพิ่มเฉพาะกรณีที่อยาก override ค่า runtime สำหรับ prefab/scene เฉพาะทาง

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
    - save file จะถูกตั้งชื่อตาม profile เช่น `gamesave_player.json`
    - profile database อยู่ที่ `login_profiles.json`
    - ตรวจ: ถ้าเปลี่ยนชื่อ Company/Product ใน PlayerSettings → path เปลี่ยน → save file หาไม่เจอ

[ ] 9. COMPILATION ORDER (สำคัญมาก)
    - ถ้า Unity ขึ้น CS0246 / CS0101 ให้เช็ค enum/class ซ้ำก่อน
    - โปรเจกต์นี้ไม่ได้ต้องพึ่ง compile order พิเศษ ถ้ามี error มักเป็น reference หรือไฟล์ซ้ำมากกว่า

[ ] 10. FIRST RUN TEST
    - เปิด Console: กด Play → ต้องเห็น "[GameBootstrapper] ✅ ระบบทั้งหมดพร้อม!"
    - ต้องเห็น log local profile login หรือ auto-create profile
    - ถ้าไม่มี save file: ต้องเห็น starter heroes + starter warehouse items + default buildings ถูกสร้างเอง
    - ถ้าเห็น NullReferenceException → เช็ค System ที่ระบุใน Stack Trace
    - วันแรก: กด Play → รอ 1 Game Day → ต้องเห็น "[DailyCycle] === Day End: ===" ใน Console
    - ข้ามวันใหม่แล้วต้องมี autosave ถ้า `autoSaveAtMidnight = true`
    - [NEW] ทดสอบ Seasonal: ตั้ง month=6 (Summer) → SellItem("RS007") ต้องสำเร็จ
                              ตั้ง month=1 (Winter) → SellItem("RS007") ต้องคืน 0

[ ] 11. COMMON MISTAKES
    - อย่าใส่ HeroManager.Recruit() ก่อน CSVLoader โหลดเสร็จ
      → โทร Recruit() ใน Start() หรือหลัง OnLoadCompleted event
    - ถ้าใช้ flow ปกติ ไม่ต้อง populate DailyCycleManager.cityBuildings เอง
      → GameSessionManager + DailyCycleManager จะ seed default buildings ให้อัตโนมัติ
      → เรียก RegisterBuilding() เฉพาะกรณีมี building ใหม่ที่สร้างกลางเกม
    - SaveManager.LoadGame() ต้องเรียกหลัง GameBootstrapper.Awake() เสร็จ
      → ตอนนี้ GameSessionManager จัดการให้แล้ว ไม่ต้องเรียกซ้ำเองใน scene อื่น
    - [NEW] อย่า assign inv.gold ตรงๆ ใน script อื่น
      → ใช้ Inventory.Instance.AddGold() หรือ SetStartGold() เสมอ
    - [NEW] อย่าเรียก RemoveItem() แล้วคาดหวังว่าจะดึงจาก warehouse อัตโนมัติ
      → ระบุ fromWarehouse:true ถ้าต้องการดึงจากคลัง
```
