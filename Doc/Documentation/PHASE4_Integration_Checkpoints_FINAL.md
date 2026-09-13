# ✅ Phase 4 — Integration Checkpoints (FINAL)
> Utilities System · MikChang Shop · Popup System
> ใช้คู่กับ: `PHASE4_Utilities.md` · `PHASE4_UtilityShop.md`
> Pattern เดียวกับ Phase 1–3 ที่ผ่านมา
>
> **FINAL 2026-05-22** — ผ่าน 2 รอบ review · แก้ไขทั้งหมด 9 จุด (ดูหัวข้อ "จุดที่แก้" ด้านล่าง)

---

## กฎการทำงาน (Cursor Rules)

```
✅ สร้างไฟล์ใหม่เท่านั้นสำหรับระบบใหม่
✅ แตะไฟล์เดิมเฉพาะจุดที่ระบุใน "แตะเฉพาะจุด" เท่านั้น
✅ test ทีละระบบ · verify runtime จริง
✅ stop หลัง checklist แต่ละ §
❌ ห้าม rewrite ไฟล์ที่ดีอยู่แล้ว
❌ ห้ามแตะโครงสร้างหรือ logic ที่ผ่านมาแล้ว (Phase 1–3)
❌ ห้าม skip checkpoint
```

---

## Build Order ภายใน Phase 4

```
§U-A  ก่อน:
  §U1  UtilityService.cs (base) + UtilitiesManager + ElectricityService + SanitationService
  §U2  MikChang Shop + Blueprint System
  §U3  Popup System (Tooltip + InfoPanel)
       ⚠️ §U3 ต้องการ §U2 ผ่านก่อน — InfoPanel ใช้ MikChangShop.cs

§U-B  หลัง §U-A (§U1–§U3) pass ทั้งหมด:
  §U4  WaterService + TransportService
  §U5  Upgrade Panel (กด [E] ที่อาคาร)
  §U6  Full Integration — เชื่อมทุกระบบ + Dashboard
  §U7  Final Regression
```

---

## ไฟล์ใหม่ทั้งหมด (ไม่แตะของเดิม)

| ไฟล์ใหม่ | § | หมายเหตุ |
|---------|---|---------|
| `UtilityService.cs` | §U1 | **Abstract base class** สำหรับ 4 services — `GetHappinessContribution()`, `GetDailyCost()`, Tier property |
| `UtilitiesManager.cs` | §U1 | Core: register 4 services, hook วันใหม่, sum Happiness |
| `ElectricityService.cs` | §U1 | extends `UtilityService` · Tier, Happiness, Night Market, DayNight hook |
| `SanitationService.cs` | §U1 | extends `UtilityService` · Tier, Happiness, Tourism/Pedestrian |
| `WaterService.cs` | §U4 | extends `UtilityService` · Tier, Happiness, Farm/Lake/Residential bonus |
| `TransportService.cs` | §U4 | extends `UtilityService` · Tier, Happiness, Tourism, Pedestrian respawn |
| `UtilityServiceConfig.asset` | §U1 | ScriptableObject: Tier data ทุกบริการ |
| `UpgradePanel.cs` | §U5 | UI กด [E] ที่อาคาร — แสดง tier + upgrade |
| `MikChangShop.cs` | §U2 | NPC Shop logic: ตรวจ Gold, ปลดล็อก Blueprint |
| `MikChangShopPanel.cs` | §U2 | UI Shop Panel: states ปุ่ม, Gold display (`UtilitiesUI.cs` ใน MASTER_Overview.md = ไฟล์เดียวกัน) |
| `MikChangShopInventoryBridge.cs` | §U2 | Grant/consume blueprint token ในกระเป๋า (ไม่แตะ `InventorySystem`) |
| `UtilityBuildingPlacementVisualBridge.cs` | §U2 | Ghost + placed marker UT (ขนาด ~3×) |
| `UtilityBlueprintData.asset` | §U2 | ScriptableObject: ราคา Blueprint, เงื่อนไข |
| `UtilityTooltip.cs` | §U3 | Tooltip hover — ชื่อ, Tier, Daily Cost, ราคา |
| `UtilityInfoPanel.cs` | §U3 | Panel เต็มกด [E] ที่ร้าน — รายละเอียด + ปุ่มซื้อ |
| `UtilityPopupManager.cs` | §U3 | จัดการ Tooltip / InfoPanel / UpgradePanel ไม่ให้ซ้อนกัน |
| `UtilitiesSystemTests.cs` | §U7 | Unit + Integration tests |

> **Note ชื่อไฟล์:**
> - `UtilityService.cs` = abstract base class (ใหม่ — ดู §U1-0)
> - `UtilitiesUI.cs` ที่ระบุใน `MASTER_Overview.md` = `MikChangShopPanel.cs` (ชื่อเดียวกัน ไฟล์เดียวกัน)
> - `UpgradePanel.cs` ตาม `MASTER_Overview.md` (ไม่ใช่ `UtilityServicePanel.cs`)

## แตะของเดิมเฉพาะจุด

| ไฟล์เดิม | แตะตรงไหน | § |
|---------|----------|---|
| `MaintenanceSystem.cs` | เพิ่ม `RegisterUtilityBuilding()` hook เท่านั้น | §U6 |
| `CityScoreManager.cs` | เพิ่ม `SetUtilityHappiness(int)` method เท่านั้น | §U6 |
| `EconomyDashboard.cs` | เพิ่ม utility cost line ใน Maintenance breakdown เท่านั้น | §U6 |
| `NightMarketController.cs` | เพิ่ม `ElectricityService.Tier >= 1` check เท่านั้น | §U6 |
| `LedgerSystem.cs` | อ่าน/หักผ่าน `MikChangShopLedgerBridge` — **ไม่แตะไฟล์** | §U2 |
| `BuildingPlacementSystem.cs` | `BlueprintUnlocked` + built gate | §U2 |
| `BuildingSystem.cs` | `TryPlaceFromInventory` utility delegate เท่านั้น | §U2 |
| `BuildingPlacementMode.cs` | `CreateGhost` — UT ผ่าน `UtilityBuildingPlacementVisualBridge` | §U2 |

---

## §U1 — Core Utilities (§U-A Services)

> สร้าง: `UtilityService.cs` · `UtilitiesManager.cs` · `ElectricityService.cs` · `SanitationService.cs` · `UtilityServiceConfig.asset`

### Checklist §U1

| # | Checkpoint | เงื่อนไข Pass | Mode |
|---|-----------|-------------|------|
| §U1-0 | `UtilityService.cs` abstract base class มี `GetHappinessContribution()`, `GetDailyCost()`, `Tier` property | `ElectricityService` + `SanitationService` extends ได้ · `UtilitiesManager` เรียกผ่าน interface ได้ | EditMode |
| §U1-1 | `UtilitiesManager` อยู่ใน scene · ไม่ throw error | Inspector ไม่มี missing ref | EditMode |
| §U1-2 | `UtilityServiceConfig.asset` โหลดได้ · Tier data ครบทุก service | Inspector แสดงค่าตรง `PHASE4_Utilities.md` | EditMode |
| §U1-3 | `ElectricityService` Tier 1 → `GetHappinessContribution()` == 0 | baseline | EditMode |
| §U1-4 | `ElectricityService` Tier 2 → == +5 | ถูกต้อง | EditMode |
| §U1-5 | `ElectricityService` Tier 3 → == +12 | ถูกต้อง | EditMode |
| §U1-6 | `ElectricityService` Tier 0 → == -10 | penalty ถูกต้อง | EditMode |
| §U1-7 | `SanitationService` Tier 0/1/2/3 → -8/0/+5/+12 | ค่าถูกต้องทุก tier | EditMode |
| §U1-8 | `UtilitiesManager.OnDayAdvanced()` รวม 2 §U-A services: T1+T1 == 0 | sum ถูกต้อง | EditMode |
| §U1-9 | ทั้ง §U-A Tier 0 → sum == -18 (-10 + -8) | penalty รวมถูกต้อง | EditMode |
| §U1-10 | Tier 2 unlock ต้องการ Phase 2 active — ลอง upgrade ก่อน Phase 2 → block | logic return false · (UI test ที่ §U5-11) | EditMode |
| §U1-11 | Tier 3 unlock ต้องการ Phase 3 active — ลอง upgrade ก่อน Phase 3 → block | logic return false · (UI test ที่ §U5-11) | EditMode |
| §U1-12 | `ElectricityService` เชื่อม `DayNightSystem` — กลางคืน night demand +30% | DayNightSystem ได้รับค่า · ไม่กระทบ logic เดิม | Runtime |
| §U1-13 | `SanitationService` Tier 3 → Pedestrian density ×1.1 | PedestrianSpawner ได้รับค่า · Phase 2 logic ไม่เปลี่ยน | Runtime |

> **Note §U1-10/11:** ทดสอบ logic (return false) ที่นี่ · UI (ปุ่ม disabled) ทดสอบที่ §U5-11 — ทั้งสองต้องผ่าน
> **Note §U1-13:** Sanitation cross-system effect อยู่ที่นี่ (service สร้างใน §U1) ไม่ใช่ §U4 · §U6-28 ยืนยันซ้ำใน integration pass

**Stop หลัง §U1 pass ทั้งหมด**

---

## §U2 — MikChang Shop + Blueprint System

> สร้าง: `MikChangShop.cs` · `MikChangShopPanel.cs` · `UtilityBlueprintData.asset`
> แตะเฉพาะจุด: `LedgerSystem.cs` · `BuildingPlacementSystem.cs`

### Checklist §U2

| # | Checkpoint | เงื่อนไข Pass | Mode |
|---|-----------|-------------|------|
| §U2-1 | NPC MikChang อยู่ใน Utility Quarter · Commercial Zone เท่านั้น | ไม่อยู่โซนอื่น | Runtime |
| §U2-2 | กด [E] ที่ MikChang → `MikChangShopPanel` เปิด | Panel แสดงสินค้า 4 รายการ ครบ | Runtime |
| §U2-3 | §U-A (UT001/UT002) แสดงปุ่ม [ซื้อ] ตั้งแต่เริ่มเกม | ไม่ lock โดยไม่มีเหตุ | Runtime |
| §U2-4 | §U-B (UT003/UT004) แสดงปุ่ม [🔒] ก่อน §U-A ผ่าน | tooltip: "ต้องสร้าง §U-A ก่อน" | Runtime |
| §U2-5 | ซื้อ Blueprint UT001 → Gold หัก 3,000G จาก `LedgerSystem` | balance ลดถูกต้อง | Runtime |
| §U2-6 | ซื้อ Blueprint UT002 → Gold หัก 2,000G | balance ลดถูกต้อง | Runtime |
| §U2-7 | ซื้อ Blueprint UT003 → Gold หัก 2,500G | balance ลดถูกต้อง | Runtime |
| §U2-8 | ซื้อ Blueprint UT004 → Gold หัก 2,800G | balance ลดถูกต้อง | Runtime |
| §U2-9 | หลังซื้อ → ปุ่มเปลี่ยนเป็น [✅ ซื้อแล้ว] · disabled | ซื้อซ้ำไม่ได้ | Runtime |
| §U2-10 | Gold ไม่พอ → ปุ่ม [ไม่พอ] · disabled สีแดง · ไม่หักเงิน | ปลอดภัย | Runtime |
| §U2-11 | หลัง §U-A ผ่าน (UT001+UT002 สร้างแล้ว) → §U-B ปลดล็อก | UT003/UT004 ซื้อได้ | Runtime |
| §U2-12 | ซื้อ Blueprint UT001 แล้ว → `BuildingPlacementSystem` อนุญาตวาง UT001 | ไม่ซื้อ → วางไม่ได้ + error msg | Runtime |
| §U2-13 | `UtilityBlueprintData.asset` ราคาและเงื่อนไขตรง `PHASE4_UtilityShop.md` Section 4 | ตรวจ Inspector | EditMode |
| §U2-14 | `LedgerSystem.cs` ที่แตะ — Phase 3 `EconomySystemTests` ยัง pass ทั้งหมด | ไม่มี regression | EditMode |
| §U2-15 | `BuildingPlacementSystem.cs` ที่แตะ — non-Utility buildings วางได้ปกติ | ไม่กระทบ building อื่น | Runtime |

**§U2 OFFICIAL CLOSE** — มิ้ว 2026-05-20 · EditMode **452/452** · `UtilitiesU2Tests` **11/11** · PlayMode **44/44** · runtime §U2-1…§U2-15 confirm

**Stop หลัง §U2 pass ทั้งหมด** — ✅ ผ่านแล้ว · เริ่ม §U3 ได้

---

## §U3 — Popup System (Tooltip + InfoPanel)

> สร้าง: `UtilityTooltip.cs` · `UtilityInfoPanel.cs` · `UtilityPopupManager.cs`
> **Dependency: §U2 ต้องผ่านก่อน** — InfoPanel เรียก `MikChangShop.cs` เพื่อซื้อ Blueprint (§U3-12)
> InfoPanel = กด [E] **ที่ร้าน MikChang (ก่อนซื้อ)** เท่านั้น
> กด [E] **ที่อาคารหลังสร้าง** = `UpgradePanel` (§U5) — คนละ panel

### Checklist §U3

| # | Checkpoint | เงื่อนไข Pass | Mode |
|---|-----------|-------------|------|
| §U3-1 | Hover สินค้าใน Shop → Tooltip แสดงหลัง 0.3s | delay ถูกต้อง · ไม่ flash | Runtime |
| §U3-2 | Tooltip UT001: ชื่อ · Tier · Daily Cost 50G · Blueprint 3,000G | ตรง Section 7 UtilityShop | Runtime |
| §U3-3 | Tooltip UT002: Daily Cost 35G · Blueprint 2,000G | ถูกต้อง | Runtime |
| §U3-4 | Tooltip UT003: Daily Cost 40G · Blueprint 2,500G | ถูกต้อง | Runtime |
| §U3-5 | Tooltip UT004: Daily Cost 45G · Blueprint 2,800G | ถูกต้อง | Runtime |
| §U3-6 | เลื่อน cursor ออก → Tooltip ปิดทันที · ไม่ค้าง | ปกติ | Runtime |
| §U3-7 | กด [E] ที่สินค้าใน Shop → `UtilityInfoPanel` เปิด | แสดง: คืออะไร · effect · penalty · upgrade preview · ราคา | Runtime |
| §U3-8 | InfoPanel UT001 penalty: Street Lamp ดับ · Night Market ปิด · -10 Hap | ตรง PHASE4_Utilities.md §2.3 | Runtime |
| §U3-9 | InfoPanel UT002 penalty: Pedestrian ×0.7 · Tourism ×0.8 · -8 Hap | ตรง §3.3 | Runtime |
| §U3-10 | InfoPanel UT003 penalty: Farm ×0.8 · -6 Hap | ตรง §4.3 | Runtime |
| §U3-11 | InfoPanel UT004 penalty: Tourism ×0.7 · Trade Harbor ×0.85 · -5 Hap | ตรง §5.3 | Runtime |
| §U3-12 | InfoPanel มีปุ่ม [ซื้อ Blueprint Xก] → กดได้ · Gold หักถูกต้อง (เรียก `MikChangShop.cs`) | ซื้อจาก InfoPanel ได้เลย | Runtime |
| §U3-13 | กด [ปิด] หรือ [Esc] → InfoPanel ปิด · ไม่ค้าง | ปกติ | Runtime |
| §U3-14 | Tooltip และ InfoPanel ไม่เปิดพร้อมกัน | `UtilityPopupManager` จัดการถูกต้อง | Runtime |
| §U3-15 | Tooltip / InfoPanel / UpgradePanel เปิดได้ทีละ 1 เท่านั้น | PopupManager บังคับ exclusive | Runtime |
| §U3-16 | Hover อาคารในแมพ (ยังไม่ได้สร้าง / Blueprint ยังไม่ซื้อ) → Tooltip แสดง | ข้อมูลเดียวกับ Shop | Runtime |

**§U3 OFFICIAL CLOSE** — มิ้ว confirm · EditMode **459/459** · `UtilitiesU3Tests` **8/8** · PlayMode **44/44**

**§U5 OFFICIAL CLOSE** — มิ้ว 2026-05-22 · คลิกซ้าย marker · Store in bag · Save&Quit · Sleep · UT001–UT004 บน commercial pad · EditMode **475/475** · PlayMode **44/44**

**Stop หลัง §U3 pass ทั้งหมด** — ✅

---

## §U4 — §U-B Services (Water + Transport)

> สร้าง: `WaterService.cs` · `TransportService.cs` (ทั้งคู่ extends `UtilityService.cs`)
> เงื่อนไข: §U1–§U3 ผ่านทั้งหมดก่อน (รวม §U2 Blueprint System และ §U1 base class)
>
> **Penalty stacking rule:** penalty แต่ละ Service เป็น **override อิสระ** ไม่ multiply ซ้อนกัน
> ตัวอย่าง: Sanitation T0 (Pedestrian ×0.7) + Transport T0 (Tourism ×0.7) = ผล 2 ค่า **แยกกัน** ไม่ใช่ ×0.49

### Checklist §U4

| # | Checkpoint | เงื่อนไข Pass | Mode |
|---|-----------|-------------|------|
| §U4-1 | `WaterService` Tier 0/1/2/3 → -6/0/+5/+12 | ค่าถูกต้องทุก tier | EditMode |
| §U4-2 | `WaterService` Tier 2 → `FarmSystem` multiplier ×1.1 | FarmSystem ได้รับค่าถูกต้อง | Runtime |
| §U4-3 | `WaterService` Tier 3 → Farm ×1.2 | multiplier ถูกต้อง | Runtime |
| §U4-4 | `WaterService` Tier 3 → Legendary fish rate +2% | FishingSystem ได้รับค่า · Phase 1 logic ไม่เปลี่ยน | Runtime |
| §U4-5 | `WaterService` Tier 2 → Residential Revenue ×1.05 | multiplier ถูกต้อง | Runtime |
| §U4-6 | `WaterService` Tier 3 → Residential Revenue ×1.1 | multiplier ถูกต้อง | Runtime |
| §U4-7 | `WaterService` Tier 0 → Farm ×0.8 · Happiness -6/วัน | penalty ถูกต้อง | EditMode |
| §U4-8 | `TransportService` Tier 0/1/2/3 → -5/0/+5/+12 | ค่าถูกต้องทุก tier | EditMode |
| §U4-9 | `TransportService` Tier 2 → `TourismTracker` ×1.2 | TourismTracker ได้รับค่า | Runtime |
| §U4-10 | `TransportService` Tier 3 → Tourism ×1.5 | multiplier ถูกต้อง | Runtime |
| §U4-11 | `TransportService` Tier 2 → Trade Harbor Revenue ×1.1 | multiplier ถูกต้อง | Runtime |
| §U4-12 | `TransportService` Tier 3 → Trade Harbor Revenue ×1.2 | multiplier ถูกต้อง | Runtime |
| §U4-13 | `TransportService` Tier 2 → Pedestrian respawn speed +20% | Phase 2 PedestrianSpawner ได้รับค่า | Runtime |
| §U4-14 | `TransportService` Tier 3 → Pedestrian respawn speed +40% | multiplier ถูกต้อง | Runtime |
| §U4-15 | `TransportService` Tier 0 → Tourism ×0.7 · Harbor ×0.85 · Happiness -5 | penalty ถูกต้อง | EditMode |
| §U4-16 | §U-B build ต้องสร้าง §U-A ก่อน — ลอง build ก่อน §U-A → block | `BuildingPlacementSystem` ป้องกัน | Runtime |
| §U4-17 | `UtilitiesManager.OnDayAdvanced()` รวม 4 services ครบ: T1 ทั้งหมด == 0 | sum ถูกต้อง | EditMode |
| §U4-18 | ทุก Tier 0 → sum == -29 (-10 -8 -6 -5) | penalty รวมถูกต้อง — แต่ละ penalty apply **แยกกัน** ไม่ multiply ซ้อน | EditMode |

**§U4 OFFICIAL CLOSE** — มิ้ว 2026-05-22 · U4-R1..R4 · Dashboard L · Sleep/Save blueprint persist · EditMode **502/502** · PlayMode **44/44**

**Stop หลัง §U4 pass ทั้งหมด** — ✅

---

## §U5 — Upgrade Panel (คลิกซ้าย marker บน pad) — **OFFICIAL CLOSE** มิ้ว 2026-05-22

> Runtime: `UtilityServicePanel` / `CommercialPadPlacedBuildingPanel` — **คลิกซ้าย** ที่วงกลมบน commercial pad (ไม่ใช่ [E] บนแผนที่)
> ปุ่ม: **Upgrade** · **Store in bag** (confirm) · **Close** · MikChang **Sell** blueprint ในกระเป๋า

### Checklist §U5

| # | Checkpoint | เงื่อนไข Pass | Mode |
|---|-----------|-------------|------|
| §U5-1 | กด [E] ที่ UT001 → `UpgradePanel` เปิด | แสดง: Tier ปัจจุบัน · effect · Daily Cost | Runtime |
| §U5-2 | Panel แสดง Upgrade preview (Tier+1): Happiness ที่จะได้ · cost · เงื่อนไข phase | ข้อมูลถูกต้อง | Runtime |
| §U5-3 | Upgrade UT001 T1→T2: กด [Upgrade 8,000G] → Gold หัก · Tier == 2 | `LedgerSystem` -8,000G · service tier เปลี่ยน | Runtime |
| §U5-4 | Upgrade UT002 T1→T2: [Upgrade 6,000G] | -6,000G · tier == 2 | Runtime |
| §U5-5 | Upgrade UT003 T1→T2: [Upgrade 7,000G] | -7,000G · tier == 2 | Runtime |
| §U5-6 | Upgrade UT004 T1→T2: [Upgrade 7,500G] | -7,500G · tier == 2 | Runtime |
| §U5-7 | Upgrade UT001 T2→T3: ต้องมี Crystal×2 + 15,000G | ไม่มี material → ปุ่ม disabled + แสดงที่ขาด | Runtime |
| §U5-8 | Upgrade UT002 T2→T3: ต้องมี IronOre×3 + 12,000G | เช่นเดียวกัน | Runtime |
| §U5-9 | Upgrade UT003 T2→T3: ต้องมี SilverOre×2 + 14,000G | เช่นเดียวกัน | Runtime |
| §U5-10 | Upgrade UT004 T2→T3: ต้องมี BrassGear×4 + **16,000G** | เช่นเดียวกัน — **16,000G** ไม่ใช่ 15,000G | Runtime |
| §U5-11 | Tier 2 unlock ต้องการ Phase 2 active · Tier 3 ต้องการ Phase 3 active | UI ปุ่ม disabled + แสดงเงื่อนไข · (logic test ที่ §U1-10/11) | Runtime |
| §U5-12 | กด [ปิด] หรือ [Esc] → UpgradePanel ปิด · camera/movement ปกติ | ไม่ block input | Runtime |
| §U5-13 | UpgradePanel ≠ InfoPanel ≠ Tooltip — เปิดพร้อมกันไม่ได้ | `UtilityPopupManager` exclusive | Runtime |

**Stop หลัง §U5 pass ทั้งหมด** — ✅ มิ้ว Q1–Q6 + checkpoint รอบก่อน

---

## §U6-UI — Upgrade preview + ปุ่ม Upgrade (subset ก่อน §U6 เต็ม) — **OFFICIAL CLOSE** มิ้ว 2026-05-20

> ไม่แตะ §U5 click/save flows — เฉพาะ body preview, ปุ่ม Upgrade, tier persist

| | |
|--|--|
| EditMode | **480/480** · `UtilityPlacedBuildingUpgradePreviewTests` · `CommercialPadPlacedBuildingUpgradePreviewTests` · `UtilityUaPhaseSyncBridgeTests` · `UtilityPlacedBuildingTierSessionTests` |
| PlayMode | **44/44** |
| Runtime | U6-UI-1..4 มิ้ว confirm — preview · อัปเกรด T1→T2→T3 · Save&Quit · Sleep |

| Code (ใหม่) | `UtilityPlacedBuildingUpgradePreviewBridge` · `CommercialPadPlacedBuildingUpgradePreviewBridge` · `UtilityPlacedBuildingUpgradeButtonBridge` · `CommercialPadPlacedBuildingUpgradeButtonBridge` · `UtilityUaPhaseSyncBridge` |

**Stop — §U6-UI ปิดแล้ว**

---

## §U6 — Full Integration

> แตะเฉพาะจุด: `MaintenanceSystem.cs` · `CityScoreManager.cs` · `EconomyDashboard.cs` · `NightMarketController.cs`

### §U6-A: Maintenance + LedgerSystem

> **อ้างอิง Daily Cost:** T1 = 50/35/40/45G · T2 = 90/65/75/85G · T3 = 160/120/140/150G (ตาม `PHASE4_Utilities.md`)
> "อาคารเดิม 140G/วัน" หมายถึง Commercial District maintenance จาก Phase 3 (ดู `PHASE3_Integration_Checkpoints.md`)

| # | Checkpoint | เงื่อนไข Pass | Mode |
|---|-----------|-------------|------|
| §U6-1 | `MaintenanceSystem.RegisterUtilityBuilding()` เพิ่มแล้ว · ไม่กระทบ logic เดิม | Phase 3 `EconomySystemTests` ยัง pass | EditMode |
| §U6-2 | UT001 T1 daily cost == 50G/วัน ผ่าน MaintenanceSystem → LedgerSystem | หักถูกต้อง | Runtime |
| §U6-3 | UT001 T2 == 90G/วัน · T3 == 160G/วัน | ถูกต้องทั้ง tier | Runtime |
| §U6-4 | UT002 T1/T2/T3 == 35G / 65G / 120G | ถูกต้องทุก tier | Runtime |
| §U6-5 | UT003 T1/T2/T3 == 40G / 75G / 140G | ถูกต้องทุก tier | Runtime |
| §U6-6 | UT004 T1/T2/T3 == 45G / 85G / 150G | ถูกต้องทุก tier | Runtime |
| §U6-7 | ทุกอย่าง T2 → Maintenance Utility รวม == 315G/วัน | 90+65+75+85 = 315 | Runtime |
| §U6-8 | Utility T2 315G + Commercial District maintenance 140G (Phase 3) → รวม 455G/วัน ใน Dashboard | ตรวจสอบค่า 140G กับ `PHASE3_Integration_Checkpoints.md` ก่อน hardcode | Runtime |

### §U6-B: Happiness + CityScoreManager

| # | Checkpoint | เงื่อนไข Pass | Mode |
|---|-----------|-------------|------|
| §U6-9 | `CityScoreManager.SetUtilityHappiness(int)` เพิ่มแล้ว · ไม่กระทบ method เดิม | Phase 3 Happiness tests ยัง pass | EditMode |
| §U6-10 | ทุก T1 → `CityScoreManager.UtilityHappiness` == 0 | baseline | EditMode |
| §U6-11 | ทุก T2 → == +20 (4×5) | ถูกต้อง | EditMode |
| §U6-12 | ทุก T3 → == +48 (4×12) | ถูกต้อง | EditMode |
| §U6-13 | Happiness ไม่ stack ข้ามวัน — `SetUtilityHappiness` overwrite ทุกวัน | วันใหม่ reset ค่าเสมอ | EditMode |
| §U6-14 | ไฟฟ้า T3 + ที่เหลือ T1 → == +12 | mixed tier sum ถูกต้อง | EditMode |

### §U6-C: Dashboard + Alerts

| # | Checkpoint | เงื่อนไข Pass | Mode |
|---|-----------|-------------|------|
| §U6-15 | `EconomyDashboard.cs` utility cost line เพิ่มแล้ว · ไม่กระทบ metric อื่น | Phase 3 dashboard tests ยัง pass | EditMode |
| §U6-16 | กด [L] → Maintenance breakdown มี 4 บรรทัด Utility (UT001–UT004) | ครบ · ค่าถูกต้อง | Runtime |
| §U6-17 | Alert: UT001 T1 → "⚠️ Night Market Revenue ไม่ได้ bonus — Upgrade T3" | แสดงถูกต้อง | Runtime |
| §U6-18 | Alert: Tier 0 ใดๆ → "⚠️ เมืองไม่มีไฟฟ้า / เมืองสกปรก / เมืองขาดน้ำ / ระบบขนส่งไม่มี" | ตรง §2.3/3.3/4.3/5.3 | Runtime |

### §U6-D: Night Market + DayNight

| # | Checkpoint | เงื่อนไข Pass | Mode |
|---|-----------|-------------|------|
| §U6-19 | `NightMarketController.cs` เช็ก `ElectricityService.Tier >= 1` เพิ่มแล้ว | ไม่กระทบ open/close schedule เดิม | EditMode |
| §U6-20 | UT001 Tier 0 → `NightMarketController.CanOpen == false` | Night Market ปิดจริง | Runtime |
| §U6-21 | UT001 Tier 1+ → Night Market เปิดได้ตาม schedule 21:00–05:00 | schedule ปกติ | Runtime |
| §U6-22 | UT001 Tier 3 → Night Market Revenue ×1.3 | multiplier ถูกต้อง | Runtime |
| §U6-23 | UT001 T1/T2 → Dungeon Night Warning ⚠️ แสดง | ตรง Section 2.2 PHASE4_Utilities | Runtime |
| §U6-24 | UT001 T3 → Dungeon Night Warning ไม่แสดง (ไฟสว่างกว่า) | ถูกต้อง | Runtime |
| §U6-25 | `ElectricityService` night demand +30% ส่งถึง `DayNightSystem` ถูกต้อง | DayNightSystem ได้รับค่า · ไม่กระทบ logic อื่น | Runtime |

### §U6-E: Cross-system (Phase 1–2 hooks)

| # | Checkpoint | เงื่อนไข Pass | Mode |
|---|-----------|-------------|------|
| §U6-26 | Transport T2 → `TourismTracker` ×1.2 · Trade Harbor ×1.1 · Phase 3 logic ไม่เปลี่ยน | Phase 3 tests ยัง pass | Runtime |
| §U6-27 | Water T3 → `FishingSystem` Legendary rate +2% · Phase 1 fishing logic ไม่เปลี่ยน | Phase 1 tests ยัง pass | Runtime |
| §U6-28 | Sanitation T3 → Phase 2 Pedestrian density ×1.1 · Phase 2 logic ไม่เปลี่ยน (hook test ซ้ำจาก §U1-13) | Phase 2 tests ยัง pass | Runtime |
| §U6-29 | Water T2/T3 → Residential Revenue ×1.05/×1.1 ถูกต้อง | multiplier ถูกต้อง | Runtime |

### §U6 — OFFICIAL CLOSE (มิ้ว 2026-05-22)

| | |
|--|--|
| EditMode | **514/514** · `UtilitiesU6Tests` **12/12** (รวม `U6_M4`/`U6_M5` notice rules) · `DayNightTests` **9/9** |
| PlayMode | **44/44** |
| Manual | U6-M1..M5 ✅ — dashboard layout · toast มุมซ้ายล่าง Night Market |

| Code (ใหม่) | `UtilityNightMarketNoticeRules` · `UtilityNightMarketNoticeBridge` · `UtilityBottomLeftNoticePanel` · bridges ใน `PHASE4_Integration_Checkpoints.md` |

**Stop — §U6 ปิดแล้ว · ถัดไป §U7**

---

## §U7 — Final Regression — **OFFICIAL CLOSE** (2026-05-22)

> ตรวจว่า Phase 4 ไม่กระทบ Phase 1–3 ที่ปิดไปแล้ว

| # | Checkpoint | ผล | หลักฐาน |
|---|-----------|-----|---------|
| §U7-1 | Phase 1 `FishingSystemTests` | ✅ 5/5 | `Logs/u7-1-fishing.xml` |
| §U7-2 | Phase 2 Pedestrian fixtures | ✅ 14/14 | `Logs/u7-2-pedestrian.xml` |
| §U7-3 | Phase 3 economy suites | ✅ 19/19 | `Logs/u7-3-economy.xml` |
| §U7-4 | `DungeonSystemTests` | ✅ 2/2 | `Logs/u7-4-dungeon.xml` |
| §U7-5 | Phase 4 utility filter (U1–U6 + bridges) | ✅ 96/96 | `Logs/u7-5-utilities.xml` |
| §U7-6 | Runtime smoke loop | ✅ | §U6 U6-M1/M2/M4/M5 manual |
| §U7-7 | Tier 0 edge · Night Market gate | ✅ | `U1-9` · `U4-18` · `U6-20` EditMode |

| Run All | EditMode **514/514** · PlayMode **44/44** | `Logs/u7-editmode-all.xml` · `Logs/u7-playmode-all.xml` |

**Stop — §U7 ปิดแล้ว**

---

## Summary — แตะของเดิม (เฉพาะจุด)

```
MaintenanceSystem.cs       + RegisterUtilityBuilding() เท่านั้น
CityScoreManager.cs        + SetUtilityHappiness(int) เท่านั้น
EconomyDashboard.cs        + utility cost line ใน breakdown เท่านั้น
NightMarketController.cs   + ElectricityService.Tier >= 1 check เท่านั้น
LedgerSystem.cs            + อ่าน/หักเงิน Blueprint เท่านั้น
BuildingPlacementSystem.cs + BlueprintUnlocked check สำหรับ Utility เท่านั้น
```

> Phase 1–3 OFFICIAL CLOSE ไม่ถูกแตะโครงสร้าง
> Phase 4 เป็น layer ใหม่ทั้งหมด เชื่อมผ่าน hook ที่ระบุเท่านั้น

---

## ประวัติการแก้ไขทั้งหมด

### รอบแรก (REVISED)
| จุดที่แก้ | รายละเอียด |
|---------|-----------|
| ชื่อไฟล์ UI | เปลี่ยนเป็น `UpgradePanel.cs` ให้ตรงกับ `MASTER_Overview.md` |
| §U5-10 ราคา UT004 T3 | แก้เป็น 16,000G (ไม่ใช่ 15,000G) |
| §U1 Tier unlock condition | เพิ่ม check Phase 2/3 active ก่อน upgrade ได้ |
| §U1 Tier 0 penalty ครบ | เพิ่ม -10/-8 และทดสอบ sum §U-A Tier 0 == -18 |
| §U4 Residential Revenue | เพิ่ม Water T2/T3 → Residential ×1.05/×1.1 |
| §U4 Pedestrian respawn | เพิ่ม Transport T2/T3 → +20%/+40% |
| §U4 Tier 0 sum รวม | เพิ่มทดสอบ sum -29 ครบ 4 services |
| §U6 DayNight hook | เพิ่ม §U6-25: Electricity night demand +30% → DayNightSystem |
| §U6 Dungeon warning | เพิ่ม §U6-23/24: T1/T2 แสดง warning · T3 ไม่แสดง |
| §U6 Daily cost ครบ tier | ทดสอบ T1/T2/T3 ทุก service ไม่ใช่แค่ T2 |
| §U3/§U5 panel แยกชัดเจน | InfoPanel = ที่ร้าน · UpgradePanel = ที่อาคาร |
| §U7-7 edge case | เพิ่ม Tier 0 ทุกบริการพร้อมกัน |
| Build Order dependency | §U3 ต้องการ §U2 ก่อน |
| `UtilitiesUI.cs` alias | ชี้แจงว่า = `MikChangShopPanel.cs` |
| §U6-8 ที่มา 140G | เพิ่ม note ว่ามาจาก Phase 3 |
| Penalty stacking rule | ระบุ override แยกกัน ไม่ multiply ซ้อน |

### รอบสอง (FINAL)
| จุดที่แก้ | รายละเอียด |
|---------|-----------|
| **`UtilityService.cs` หายไป** | เพิ่มเป็นไฟล์แรกใน §U1 — abstract base class ที่ 4 services ต้อง extend · UtilitiesManager ใช้ polymorphism ผ่าน interface นี้ |
| **§U1-13 Sanitation T3 hook** | เพิ่ม checkpoint ทดสอบ Sanitation T3 → Pedestrian ×1.1 ที่ §U1 (service สร้างที่นี่) · §U6-28 ยืนยันซ้ำ |
| **§U6-26 Harbor missing** | เพิ่ม Trade Harbor ×1.1 ใน §U6-26 (Transport T2) เพื่อให้ครบ integration pass |

---

## OFFICIAL CLOSE (กรอกเมื่อเสร็จ)

```
Phase 4 OFFICIAL CLOSE
วันที่:      2026-05-22
§U1–§U7:    7/7 ✅
§U6-UI:      ✅  (preview + upgrade button + tier persist — แยกจาก §U6 เต็ม)
Tests:       EditMode 514/514 · PlayMode 44/44 (§U7 regression — Logs/u7-*.xml)
Sign-off:    มิ้ว (§U1–§U6 runtime) · agent CLI (§U7)

§U1 OFFICIAL CLOSE — 2026-05-22 · UtilitiesU1Tests 15/15
§U2 OFFICIAL CLOSE — 2026-05-20 · UtilitiesU2Tests 11/11 · runtime confirm
§U3 OFFICIAL CLOSE — มิ้ว confirm · UtilitiesU3Tests 8/8
§U5 OFFICIAL CLOSE — 2026-05-22 · UtilitiesU5Tests 6/6 · Q1–Q6 manual (ทำก่อน §U4)
§U6-UI OFFICIAL CLOSE — 2026-05-20 · U6-UI-1..4 manual · tier session tests
§U4 OFFICIAL CLOSE — 2026-05-22 · UtilitiesU4Tests 15/15 · U4-R1..R4 manual · blueprint persist fix
§U6 OFFICIAL CLOSE — 2026-05-22 · UtilitiesU6Tests 12/12 · U6-M1..M5 manual · Night Market toast
§U7 OFFICIAL CLOSE — 2026-05-22 · U7-1..5 CLI · Run All 514+44 · U7-6/7 via §U6 + U1/U4/U6 tests
```
