# Integration Checkpoints — `pr-1` baseline

> ❗ **สถานะระบบปัจจุบัน ให้ยึด** [`Doc/Dev/Project_Systems_Status.md`](Project_Systems_Status.md) **(อัปเดท 2026-12-01)** — ไฟล์นี้เก็บไว้เป็นบันทึกประวัติ

> **Branch:** `pr-1` (clean persistence + zone scope) · **WIP แยก:** `wip/uncommitted-2026-05-16`  
> **อัปเดต:** 2026-05-30 ([5a] OFFICIAL CLOSE · §C + §C-5b OFFICIAL CLOSE · WF-LOOP ปิดครบ)

## Post-Hero master order (มิ้ว — ลำดางานรวม)

| # | ระบบ | เอกสาร checkpoint | สถานะ |
|---|------|-------------------|--------|
| [0] | Phase 4 Utilities §U1–§U7 | `PHASE4_Integration_Checkpoints_FINAL.md` | ✅ OFFICIAL CLOSE (2026-05-22) |
| [1] | Hero HS1–HS13 + WC + FC | `HERO_System_Integration_Checkpoints.md` | ✅ OFFICIAL CLOSE |
| [2] | Merchant MP1–MP5 | `Merchant_Progression_Integration_Checkpoints.md` | ✅ OFFICIAL CLOSE (2026-05-24) |
| [3] | Building data P2 (city buffs) | `Building_P2_Integration_Checkpoints.md` | ✅ OFFICIAL CLOSE (2026-05-20) · EM **729** · PM **44** |
| [4] | UI Polish + Onboarding + Dialog | `UI_Polish_Onboarding_Dialog_Design_v3_2/UI_Polish_Integration_Checkpoints.md` | 🔄 P1 ✅ · P2–P6 ⏳ · **NC ⏸ เลื่อนท้ายสุด** |
| [NC] | World navigation / collision | `World_Navigation_Collision_Integration_Checkpoints.md` | 🔄 code ✅ · manual ค้าง · **เลื่อนท้ายสุด** (2026-05-29) |
| [5a] | FarmEquipment_Craft (ข้อมูล/สูตร) | `FarmEquipment_Craf/FarmEquipment_Craft_Integration_Checkpoints.md` | ✅ **OFFICIAL CLOSE** (2026-05-30) · EM **857** · PM **44** |
| [5b] | Farm Enhancement (ระบบ) | `FarmEnhancement/FarmEnhancement_Integration_Checkpoints.md` | 🔄 **§B ✅ PARTIAL CLOSE** · **§C ✅ OFFICIAL CLOSE (C-3/C-4/C-5/C-5b)** · §D ถัดไป |

> **Daily matrix:** [`FarmEnhancement_Daily_Progress_Matrix.md`](Documentation/FarmEnhancement/FarmEnhancement_Daily_Progress_Matrix.md)
> **Regression ล่าสุด:** EditMode **952/952** · PlayMode **44/44**
> **§D-1 OFFICIAL CLOSE (2026-05-30):** FarmDecorationSystem grid · [`FarmEnhancement_D1_VERIFY_Checkpoint.md`](Documentation/FarmEnhancement/FarmEnhancement_D1_VERIFY_Checkpoint.md)
> **🛑 ถัดไป:** **§D-2 FarmDecorationPanel**

> ลำดางาน: `WORK_Master_Order_After_Hero_v1_0.md`

## Editor Play — HUD / เงินทดสอบ (มิ้ว)

| สิ่งที่เห็น | วิธีใช้ |
|------------|---------|
| **Gold + Day** มุมขวาบน | `RuntimeEconomyHudStrip` (Editor เท่านั้น) — โผล่อัตโนมัติหลังเข้า Play |
| **+10,000 gold** | กด **Shift+G** (แนะนำ) หรือ **F9** — `EditorPlayGoldGrant` รองรับ Input System |
| **ฤดู + อากาศ + Day/Night + เวลา** | แถบ `SeasonWeatherHUD` มุมขวาล่าง — ฤดู · วัน · อากาศ · **Day/Night** · `HH:MM` (`GameClock` 60×) |
| **เมือง / P&amp;L / balance** | กด **C** (`CityDashboardPanel`) |
| **GameHUD เดิม (ทอง/เวลาเดิม)** | ปิดตั้งใจ (`disableLegacyHudRoot`) — อย่าเปิดย้อนโดยไม่จำเป็น |

**ถ้า UI หาย:** ตรวจ Console ไม่มี compile error · อยู่ scene **Main** (ไม่ใช่ Dungeon) · กด Play ใหม่หลัง pull `pr-1` ล่าสุด

---

## กฎ (ไม่แตะโครงสร้างที่เสร็จแล้ว)

- แก้โค้ดเฉพาะจุดที่ checkpoint ล้ม — **ห้าม rewrite ทั้งไฟล์**
- **ห้ามแตะ** frozen: `GameBootstrapper`, `SaveSystem`, `LedgerSystem`, `InventorySystem`, `MarketSystem`, `HeroRosterSystem`, `HeroGradeExchangeSystem`, `CityFinanceSystem`
- ระบบใหม่ → **ไฟล์ใหม่** ไม่แก้ระบบเดิม
- Runtime manual ทำใน Unity Editor บน `pr-1` (ไม่ใช่ `wip/*` จนกว่าจะ merge แยกรอบ)

## สรุปความคืบหน้า checkpoint

| กลุ่ม | ระบบ | EditMode | Manual | สถานะ |
|-------|------|----------|--------|--------|
| A | Bootstrap / Save | §A + §A2 fixtures — รายละเอียด §A–§B block | official close — EditMode + runtime/manual (§A–§B block) | **PASSED** |
| B | Season / Weather / Sleep | §B fixtures — รายละเอียด §A–§B block | official close — EditMode + runtime/manual (§A–§B block) | **PASSED** |
| C | Forest spawns + Wild + Winter | §C1–C3 — รายละเอียด §C block | official close — EditMode + manual (§C block) | **PASSED** |
| D | Farm plot persistence | §D1 — รายละเอียด §D block | official close — EditMode + manual (§D block) | **PASSED** |
| E | Multi-scene zones | §E1 — รายละเอียด §E block | official close — EditMode + manual (§E block) | **PASSED** |
| F | HP death return home | `DeathPenaltyHandler_DoesNotReferenceSleepMainSave` + §F1 `DeathPenaltyPlayModeTests` | official close — รายละเอียด manual §F ด้านล่าง | **PASSED** |
| G | House tier + decoration | `HouseTierSystemTests` + `HouseDecorationSystemTests` | official close — รายละเอียด manual §G ด้านล่าง | **PASSED** |
| H | Economy / City (frozen core) | §H fixtures — รายละเอียด §H block | official close — EditMode + runtime/manual (§H block) | **PASSED** |
| I | Hero / NPC dialogue | §I — EditMode **32/32** (`TestResults-EditMode-SectionI.xml` + `HeroSwapPanelTests` **3/3**) | official close — manual §I block (มิ้ว 2026-05-19) | **PASSED** |
| J | Dungeon + Raid (logic) | §J — EditMode **8/8** (`TestResults-EditMode-SectionJ.xml`) | official close — manual §J block (มิ้ว 2026-05-19) | **PASSED** |
| K | Building placement + UI hooks | §K — EditMode **8/8** (`TestResults-EditMode-SectionK.xml`) + `BuildingPlacementSceneRulesTests` **5/5** | official close — manual §K block (มิ้ว 2026-05-19) · zone split Main/CityIndoor (Stage A smoke) | **PASSED** |
| — | **Stage A** Release Light (official close) | EditMode **186/186** · PlayMode **4/4** · gate **47/47** | manual smoke + position reload มิ้ว 2026-05-19 — Stage A block | **PASSED** |
| — | **Full regression** (`pr-1`) | EditMode **259/259** + PlayMode **44/44** (หลัง §G-fix · 2026-05-20) | §G-fix + Forest/Dungeon/Sleep/Save smoke | **PASSED** |
| — | **Stage B** Production stability (official close) | B-AUTO-1…8 + EditMode **186/186** + PlayMode **4/4** (ณ เวลาปิด Stage B) | B-MAN-1…6 มิ้ว 2026-05-19 | **PASSED** |
| — | **Stage C** Kappa spawn scene gate (Kappa feature round) — **OFFICIAL CLOSE** | `KappaSpawnSceneGateTests` **5/5** · Run All **191/191** (มิ้ว) | official close — EditMode only · ไม่แตะ frozen (มิ้ว 2026-05-19) | **PASSED** |
| — | **Stage C** Combat PlayMode — **OFFICIAL CLOSE** | `CombatPlayModeTests` **4/4** · `EnemyCombatPlayModeTests` **3/3** · PlayMode **11/11** · EditMode **191/191** (มิ้ว) | official close — cherry-pick wip tests · ไม่แตะ frozen · ไม่แก้ runtime (มิ้ว 2026-05-19) | **PASSED** |
| — | **Stage C** City Defense siege PlayMode — **OFFICIAL CLOSE** | `RaidBossSiegePlayModeTests` **4/4** · PlayMode **15/15** · EditMode **191/191** (มิ้ว) | official close — ไฟล์ใหม่บน pr-1 (พอร์ต wip EditMode) · ไม่แตะ frozen (มิ้ว 2026-05-19) | **PASSED** |
| — | **Stage C** Seasonal PlayMode + economy — **OFFICIAL CLOSE** | `SeasonalPlantingPlayModeTests` **18/18** · `SeasonalFungusPlayModeTests` **8/8** · `WildMushroomPlayModeTests` **3/3** · `SeasonalPriceRulesTests` **6/6** · `SeasonalNpcShopItemGateTests` **1/1** · PlayMode **44/44** · EditMode **198/198** (มิ้ว) | official close — cherry-pick wip · rule files ใหม่ 2 · ไม่แตะ frozen (มิ้ว 2026-05-19) | **PASSED** |
| — | **Stage C** HUD tests (EditMode) — **OFFICIAL CLOSE** | `PlayerHpHUDTests` **4/4** · `StaminaHUDTests` **4/4** · `GameHUDTests` **3/3** · `RaidAlertUITests` **6/6** · EditMode **215/215** · PlayMode **44/44** (มิ้ว) | official close — cherry-pick wip · surgical test fix 1 · ไม่แตะ frozen (มิ้ว 2026-05-19) | **PASSED** |
| — | **Day/Night** — ① `GameClock` + HUD | `DayNightTests` **6/6** · EditMode **221/221** · PlayMode **44/44** | มิ้ว Play: เวลาเดิน · UI `HH:MM` · ช่วงวัน **ผ่าน** 2026-05-19 | **PASSED** |
| — | **Day/Night** — ② โคม + Night Market | `DayNightTests` **6/6** (ณ ปิด ②) | มิ้ว Play ผ่าน: โคม 20:30 · ตลาด 21:30 · Main/CityIndoor (2026-05-20) | **PASSED** |
| — | **Day/Night** — ③ แสง + Dungeon มืด | `DayNightTests` **9/9** · EditMode **225/225** | มิ้ว Play ผ่าน: พื้นหลังไล่สีตามเวลา · Dungeon มืด · HUD ใน Dungeon (2026-05-20) | **PASSED** |
| — | **Day/Night** — ④ Farm × night | `FarmDayNightGrowthMultiplierTests` **3/3** | night growth **0.6×** · `FarmSystem` + world plots | **PASSED** |
| — | **Day/Night** — **A2** farm night manual | `FarmDayNightGrowthMultiplierTests` **3/3** | นอนกลางคืน → `Farm growth (night): ×0.6` · โตช้ากว่ากลางวัน | **PASSED** (มิ้ว) |
| — | **Day/Night** — ⑤ Save & Quit เวลาต่อ | `GameClockSaveBridgeTests` **2/2** | Save&Quit → Play ต่อเวลาเดิม (ไม่รีเซ็ต 06:00) | **PASSED** (มิ้ว) |
| — | **Day/Night** — ⑥ Sleep → 06:00 | `GameClockSleepBridgeTests` **1/1** + `SleepPanel` hook | นอนจากเตียง → ตื่น **06:00** วันใหม่ | **PASSED** (มิ้ว) |
| — | **Day/Night** — ⑦ แสงไล่สีไม่ต้องวาร์ป | `DayNightTests` (รวม regression) | อยู่ Main รอเวลาไล่สีโดยไม่เปลี่ยนโซน | **PASSED** (มิ้ว) |
| — | **Raid** — บอสโซนการค้า | `RaidBossSiegePlayModeTests` + spawn rules tests | popup · siege · HUD · spawn เสถียร CityIndoor | **PASSED** (มิ้ว 2026-05-20) |
| — | **CityIndoor** — ร้านค้าไม่สลับ | `CityIndoorShopInteractPriorityRulesTests` + `ShopInteriorSystemTests` | Door_Seed → ShopInterior_Seed · ไม่เด้ง Ape Loan | **PASSED** (มิ้ว 2026-05-20) |
| — | **CityIndoor** — CommercialZone ขยาย + แบ่งโซน | `CityIndoorCommercialZoneLayoutRulesTests` **4/4** · EditMode **252/252** · PlayMode **44/44** | ซ้าย=ร้าน/NPC · ขวา=วางอาคาร · อาแปะซ้ายล่าง · Raid/Market ขวา | **PASSED** (มิ้ว 2026-05-20) |
| — | **Economy** — อาแปะ CityIndoor | `LoanSharkShopLayoutRulesTests` **2/2** + anchor **1/1** | เข้าร้านไม่เด้งร้านอื่น · NPC อาแปะ · E กู้ | **PASSED** (มิ้ว 2026-05-20) |
| — | **Sleep** — ง่วง 02:00 ทั่วโลก | — | 02:00 วาร์ปบ้าน · นอน · ตื่นเตียง 06:00 | **PASSED** (มิ้ว) |
| — | **Day/Night** — ⑧ Forest spawn × night | `ForestDayNightSpawnMultiplierTests` **2/2** | นอนกลางคืน → spawn ป่าเพิ่ม (×1.3) | **PASSED** (มิ้ว 2026-05-20) |
| — | **Day/Night** — ⑨ Dungeon + Night events | `DungeonDayNightCombatMultiplierTests` **2/2** | ดันเจี้ยนกลางคืนแรงขึ้น · Blood Moon drop · ข้อความ night event 20:00 | **PASSED** (มิ้ว 2026-05-20) |
| — | **House door E** — §G-fix (เข้าบ้าน + RB + กล้อง) | `HouseInteriorStaleStateRulesTests` + `HouseInteriorPlayerPositionBridgeTests` + `HouseInteriorActivePlayerResolverTests` | G-fix.1–4 มิ้ว 2026-05-20 | **PASSED** |
| — | **Wild mushroom** — Forest ฤดูฝน + เปลี่ยนฤดู | `WildMushroomPersistenceHardeningTests` + PlayMode **3/3** | Rainy spawn เก็บได้ · Winter แทน · Main ว่างปกติ | **PASSED** (มิ้ว 2026-05-20) |
| — | **Smoke** — Dungeon + Sleep + Save&Quit เวลา | §J PlayMode + `GameClockSaveBridgeTests` | ดันเจี้ยนตี/ดรอป/สรุปวัน · Sleep→06:00 · Save&Quit คงวันเวลา | **PASSED** (มิ้ว 2026-05-20) |
| — | **Path B** — §11 Steam-ready | Validate Build Gate · EditMode **259/259** · PlayMode **44/44** | M1–M3 มิ้ว 2026-05-20 · M4 **N/A** (ไม่มี backup save) | **PASSED** |

**หมายเหตุ:** Stage C wip merge บน `pr-1` ครบชุด PlayMode + HUD EditMode (ดู §WIP ด้านล่าง)

---

## §A — Bootstrap / Core init

**Fixture:** `BootstrapStructureTests`, `BootstrapRuntimeSafetyTests`, `BootstrapOrphanSystemParentFixTests`, `MainSceneWiringTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| A1.1 | DDOL host มี critical singletons หลัง init | `BootstrapStructureTests` | Play Main → Console ไม่มี null bootstrap |
| A1.2 | Orphan singleton reparent หลัง scene load | `BootstrapOrphanSystemParentFixTests` | Main → Forest → กลับ Main |
| A1.3 | `Main` มี `UIManager` reference | `MainSceneWiringTests` | เปิด panel หลักได้ |

**Unity filter:** `BootstrapStructureTests|BootstrapRuntimeSafetyTests|BootstrapOrphanSystemParentFixTests|MainSceneWiringTests`

**STOP:** ผ่าน filter + ไม่มี error ตอนเข้า Main

---

## §A2 — Save / Load (frozen — verify only)

**Fixture:** `SaveSystemTests`, `WeatherSaveRoundTripTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| A2.1 | Save/load round-trip | `SaveSystemTests` | Save & Quit → โหลด → ทอง/วันคง |
| A2.2 | Tamper reject | `SaveSystemTests` | — |
| A2.3 | Weather ไม่ re-roll หลังโหลด | `WeatherSaveRoundTripTests` | Save กลางฤดู → reload อากาศเดิม |

**Unity filter:** `SaveSystemTests|WeatherSaveRoundTripTests`

**STOP:** ไม่แก้ `SaveSystem.cs` — ถ้าล้ม แก้ bridge/จุดเรียกเท่านั้น

---

## §B — Season / Weather / Sleep ordering

**Fixture:** `SeasonSystemTests`, `SeasonEndWarningTests`, `WeatherSeasonRollResolverTests`, `WeatherSystemSeasonArgTests`, `SleepSaveOrderingTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| B1.1 | วงจร 120 วัน / 3 ฤดู | `SeasonSystemTests` | Shift+N หรือ sleep ไม่ข้ามฤดูก่อนวัน 40 |
| B1.2 | เตือนวัน 38/78/118 | `SeasonEndWarningTests` | — |
| B2.1 | Roll ตามฤดู | `WeatherSeasonRollResolverTests` | HUD แสดงอากาศหลัง sleep |
| B2.2 | HeavyRain gate (Kappa บน wip) | `WeatherSystemSeasonArgTests` | — |
| B3.1 | AdvanceDay ก่อน SaveGame ครั้งเดียว | `SleepSaveOrderingTests` | นอน → วัน +1 ครั้ง · ไม่ duplicate save log |

**Unity filter:** `SeasonSystemTests|SeasonEndWarningTests|WeatherSeasonRollResolverTests|WeatherSystemSeasonArgTests|SleepSaveOrderingTests`

**STOP:** sleep ไม่กระโดดวัน · ไม่ save ซ้ำใน log

**§A + §A2 + §B — Status: PASSED (official close 2026-05-18)** — EditMode gate + **runtime / manual verification PASSED** (operator)

**EditMode (combined filter, one batchmode run):**  
`BootstrapStructureTests|BootstrapRuntimeSafetyTests|BootstrapOrphanSystemParentFixTests|MainSceneWiringTests|SaveSystemTests|WeatherSaveRoundTripTests|SeasonSystemTests|SeasonEndWarningTests|WeatherSeasonRollResolverTests|WeatherSystemSeasonArgTests|SleepSaveOrderingTests` — **45/45** passed (`TestResults-EditMode-SectionAB.xml`).

**แยก filter ตามเอกสาร (Test Runner):**  
§A — `BootstrapStructureTests|BootstrapRuntimeSafetyTests|BootstrapOrphanSystemParentFixTests|MainSceneWiringTests` · §A2 — `SaveSystemTests|WeatherSaveRoundTripTests` · §B — `SeasonSystemTests|SeasonEndWarningTests|WeatherSeasonRollResolverTests|WeatherSystemSeasonArgTests|SleepSaveOrderingTests`

**PlayMode:** ไม่มี fixture แยก §A / §B บน `pr-1` (ยืนยันด้วย EditMode + manual ใน Editor).

**Related EditMode fixtures (PlayMode ไม่มีชุดนี้):**  
§A — `BootstrapStructureTests`, `BootstrapRuntimeSafetyTests`, `BootstrapOrphanSystemParentFixTests`, `MainSceneWiringTests` · §A2 — `SaveSystemTests`, `WeatherSaveRoundTripTests` · §B — `SeasonSystemTests`, `SeasonEndWarningTests`, `WeatherSeasonRollResolverTests`, `WeatherSystemSeasonArgTests`, `SleepSaveOrderingTests` (รวม `SleepSaveOrderingTests.CaptureAfterAdvanceDay_PersistsWeatherSeasonAndMushroom` สำหรับ mushroom หลัง advance/save capture)

**Latest runtime / manual verification (operator — Editor, มิ้ว) — PASSED**

- Main scene startup consistent across repeated launches: **OK**  
- No duplicate HUD / UI / player / managers observed: **OK**  
- Bootstrap / runtime initialization stable: **OK**  
- Save & Quit continuity verified repeatedly: **OK**  
- Reload continuity verified repeatedly: **OK**  
- Sleep / day ordering remains correct: **OK**  
- Season progression remains correct: **OK**  
- Weather progression remains correct: **OK**  
- Mushroom seasonal persistence remains correct: **OK**  
- Winter transition remains correct: **OK**  
- No runtime scene duplication observed: **OK**  

**Batchmode (EditMode §A+§A2+§B):** ห้ามใส่ `-quit` คู่ `-runTests` — ตัวอย่าง: `-testResults ".../TestResults-EditMode-SectionAB.xml"` + `-testFilter` เป็นสตริงรวมด้านบน (รูปแบบเดียวกับ §F/§G)

---

## §C — ForestZone seasonal spawns + persistence

### §C1 — Spawn integration

**Fixture:** `ForestSeasonSpawnIntegrationTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| C1.1 | Rainy spawn days 1/4/7 | filter ด้านล่าง | Shift+R → วัน 41 → ForestZone |
| C1.2 | Winter spawn days | filter | Shift+W → วัน 81 → ForestZone |
| C1.3 | Catch-up เมื่อเข้า Forest ทีหลัง | filter | ข้ามวันแล้วค่อยเข้าป่า |

**Unity filter:** `ForestSeasonSpawnIntegrationTests`

### §C2 — Wild mushroom persistence

**Fixture:** `WildMushroomPersistenceHardeningTests`, `WinterSpawnSaveRoundTripTests` (wild field)

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| C2.1 | Same-day spawn skip | Hardening tests | เก็บ 1/4 → Save & Quit → 3 คง |
| C2.2 | Collected ไม่กลับหลัง reload | Hardening tests | ไม่ reroll ชุดใหม่ (`Spawn skipped`) |
| C2.3 | Sleep continuity | + `SleepSaveOrderingTests` | นอนหลังเก็บ |

**Unity filter:** `WildMushroomPersistenceHardeningTests`

### §C3 — Winter forest persistence (`ce2fa12`)

**Fixture:** `WinterForestPersistenceHardeningTests`, `WinterSpawnSaveRoundTripTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| C3.1 | `winterForestLastSpawnDay` round-trip | ทั้ง 2 fixtures | วัน 81 spawn |
| C3.2 | เก็บบางชิ้น → save → reload | Hardening | ตำแหน่งคง |
| C3.3 | Death dungeon → home | manual | winter state ไม่เพี้ยน |

**Unity filter:** `WinterForestPersistenceHardeningTests|WinterSpawnSaveRoundTripTests`

**STOP §C:** วัน 41 + 81 manual ผ่าน + filter ผ่าน

**§C — Status: PASSED (official close 2026-05-18)** — EditMode gate + **runtime / manual verification PASSED** (operator มิ้ว)

**EditMode:** `ForestSeasonSpawnIntegrationTests` **4/4** (`TestResults-ForestSpawn.xml`); `WildMushroomPersistenceHardeningTests` **8/8** (`TestResults-WildMushroom.xml`); `WinterForestPersistenceHardeningTests` **6/6** + `WinterSpawnSaveRoundTripTests` **4/4** (รวมใน `TestResults-FullEditMode.xml` / `TestResults-FixMushroom.xml` ตามรอบรัน)

**PlayMode:** ไม่มี fixture เฉพาะ §C บน `pr-1`.

**Latest runtime / manual verification (operator — Editor, มิ้ว) — PASSED**

- วัน **41** Rainy spawn + wild mushroom ใน ForestZone: **OK**
- วัน **81** Winter forest spawn: **OK**
- เก็บเห็ด/ของป่า → Save & Quit → reload ไม่ reroll (`Spawn skipped` ตามคาด): **OK**
- Catch-up เข้า Forest ทีหลัง: **OK**
- Winter state หลัง dungeon → home: **OK**
- **2026-05-20 regression:** Rainy เห็ดฤดูฝนหายเมื่อเปลี่ยน Winter + spawn ทรัพยากรหนาว · Forest กลับเข้าโซน spawn/sync ปกติ: **OK**

**Batchmode (EditMode §C):** `-testFilter "ForestSeasonSpawnIntegrationTests|WildMushroomPersistenceHardeningTests|WinterForestPersistenceHardeningTests|WinterSpawnSaveRoundTripTests"`

---

## §D — Seasonal farm plot persistence (`c5129ef`, `747c9a2`)

**Fixture:** `FarmPlotPersistenceHardeningTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| D1.1 | Snapshot growth/wilt/watered | filter | ปลูก FP001 → รด → นอน |
| D1.2 | Once-per-day growth tick | filter | Growing Day 1/2 → Ready |
| D1.3 | Save & Quit continuity | filter | reload แปลงคง |
| D1.4 | Registry merge เมื่อ visual หาย | filter | — |
| D1.5 | **Dungeon death → home แปลงไม่หาย** | filter | ตาย → panel → Return Home |

**Unity filter:** `FarmPlotPersistenceHardeningTests`

**STOP:** D1.5 manual ผ่าน (re-verify `747c9a2`)

**§D — Status: PASSED (official close 2026-05-18)** — EditMode gate + **runtime / manual verification PASSED** (operator มิ้ว)

**EditMode:** `FarmPlotPersistenceHardeningTests` — **5/5** passed (`TestResults-FarmPlot.xml`; รอบ `TestResults-FarmLife.xml` ตาม filter farm)

**PlayMode:** ไม่มี fixture เฉพาะ §D บน `pr-1`.

**Latest runtime / manual verification (operator — Editor, มิ้ว) — PASSED**

- ปลูก FP001 → รด → นอน → growth tick / Ready: **OK**
- Save & Quit → reload แปลงคง: **OK**
- Registry merge เมื่อ visual หาย: **OK** (EditMode)
- **D1.5** Dungeon death → Return Home แปลงไม่หาย: **OK**

**Batchmode (EditMode §D):** `-testFilter "FarmPlotPersistenceHardeningTests"`

---

## §E — Multi-scene navigation

**Fixture:** `MultiSceneZoneIntegrationTests`, `ZoneNavContextTests`, `ShopInteriorSystemTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| E1.1 | Teleport guard + player sync | MultiScene + ZoneNav | Main → Forest → กลับ |
| E1.2 | Shop registry / door kind | ShopInterior | Main → CityIndoor → Seed shop → ออก |
| E1.3 | Return position หลัง dungeon จาก Forest | manual | Forest → Dungeon → ตาย/ชนะ → กลับถูก zone |

**Unity filter:** `MultiSceneZoneIntegrationTests|ZoneNavContextTests|ShopInteriorSystemTests`

**STOP:** อย่างน้อย 2 shop archetypes manual (Seed + 1 dual-shop)

**§E — Status: PASSED (official close 2026-05-18)** — EditMode gate + **runtime / manual verification PASSED** (operator มิ้ว)

**EditMode:** `MultiSceneZoneIntegrationTests|ZoneNavContextTests|ShopInteriorSystemTests` — **15/15** passed (`TestResults-SectionE.xml`; 6 + 3 + 6)

**PlayMode:** ไม่มี fixture เฉพาะ §E บน `pr-1`.

**Latest runtime / manual verification (operator — Editor, มิ้ว) — PASSED**

- Main ↔ Forest ↔ กลับ ตำแหน่ง/teleport ถูก: **OK**
- Main → CityIndoor → Seed shop → ออก + dual-shop archetype อีก 1 ร้าน: **OK**
- Forest → Dungeon → ตาย/ชนะ → กลับ zone ถูก: **OK**

**Batchmode (EditMode §E):** `-testFilter "MultiSceneZoneIntegrationTests|ZoneNavContextTests|ShopInteriorSystemTests"`

---

## §F — HP death penalty (return home)

**Fixture:** `DeathPenaltyPlayModeTests` (PlayMode)

| # | Checkpoint | EditMode/Play | Manual |
|---|------------|---------------|--------|
| F1.1 | HP=0 → panel + freeze | PlayMode | Dungeon ตาย |
| F1.2 | Confirm → penalty gold + heal | PlayMode | ทองลด · HP ~35% |
| F1.3 | Warp Main + House spawn | PlayMode | ไม่ sleep อัตโนมัติ |
| F1.4 | ไม่ trigger ซ้ำ | PlayMode | กด confirm ครั้งเดียว |

**Unity filter (PlayMode):** `DeathPenaltyPlayModeTests`

**EditMode (related, §F guard):** `SleepSaveOrderingTests.DeathPenaltyHandler_DoesNotReferenceSleepMainSave` — death flow ต้องไม่เรียก `SaveGame` โดยตรง

**Batchmode:** อย่าใส่ `-quit` ในคำสั่งเดียวกับ `-runTests` ถ้า Editor ปิดก่อน Test Runner จบจะไม่ได้ไฟล์ผล — ให้รันแบบไม่มี `-quit` แล้วปล่อยให้ Unity ปิดหลังเทสเสร็จ (หรือใช้ Test Runner ใน Editor)

**STOP:** manual dungeon ผ่าน + PlayMode 4/4 + EditMode death-ref 1/1

**Status: PASSED (official close 2026-05-18).** Automated: `DeathPenaltyPlayModeTests` **4/4**; `SleepSaveOrderingTests.DeathPenaltyHandler_DoesNotReferenceSleepMainSave` **1/1** (ผล batchmode: `TestResults-PlayMode-SectionF.xml`, `TestResults-EditMode-SectionF-death.xml`).

**Latest manual verification (operator)**

- Dungeon death → return home: OK  
- Inventory persistence: OK  
- Farm plot persistence: OK  
- Save/load after death: OK  
- No duplicate HUD / player / UI / managers: OK  
- Warehouse interaction restored: OK  
- Cow placement restored: OK  
- Watering-can refill at well still works: OK  

**Post-verify note (warehouse / barn E):** อาการกด **E** ที่ warehouse ไปโผล่เติมน้ำ — **สาเหตุ:** `WellInteract` ตั้ง `interactionPriority` สูงกว่า warehouse / barn ในขณะที่ trigger บ่อใน `Main` ทับพื้นที่ใกล้เคียง และ `InteractionManager` เลือก candidate ตาม priority สูงสุดก่อน  
**แก้ (surgical only — `WellInteract.cs`):** ลด `interactionPriority` + ใน `OnEnable` ทำ unregister และรีเซ็ต `playerNearby` ก่อนลงทะเบียนใหม่ (กันสถานะค้าง / stale registration)

---

## §G — House tier + decoration

**Fixture:** `HouseTierSystemTests`, `HouseDecorationSystemTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| G1.1 | Tier 1–3 upgrade + layout | `HouseTierSystemTests` | เข้าบ้าน tier ตรง |
| G1.2 | Placement virtual inventory | `HouseDecorationSystemTests` | วาง/เก็บของ |
| G1.3 | Robin category scroll | manual | แถบหมวดเลื่อนได้ |

**Unity filter:** `HouseTierSystemTests|HouseDecorationSystemTests`

**STOP:** ไม่ duplicate placement หลัง rebuild tier

**Status: PASSED (official close 2026-05-18).** **EditMode:** `HouseTierSystemTests` + `HouseDecorationSystemTests` — **19/19** passed (`TestResults-EditMode-SectionG.xml`). **PlayMode:** ไม่มี fixture เฉพาะ §G บน `pr-1`. **Manual:** ยืนยันใน Editor (มิ้ว)

**Related tests (EditMode only):** `HouseTierSystemTests` — tier save key, `HouseTierSaveBridge` load/save, layout tier1, upgrade costs, `HouseUpgradeService` tier advance + gold, `HousePlacementTierMigration` reclaim out-of-bounds · `HouseDecorationSystemTests` — furniture defs, virtual inventory, `DecorationShopPanel` buy, `HouseDecorationSaveBridge` PlayerPrefs round-trip (inventory + placements).

**Latest manual verification (operator — Editor, มิ้ว)**

- Repeated enter/exit house interior: **OK**  
- House tier upgrade works correctly: **OK**  
- House tier visuals persist correctly: **OK**  
- Furniture / decor placement works: **OK**  
- Furniture rotation works: **OK**  
- Save & Quit works correctly: **OK**  
- Reload preserves decorations correctly: **OK**  
- No duplicate decorations after reload: **OK**  
- No duplicate HUD / UI / player / managers: **OK**  
- Interior transitions remain correct: **OK**  
- Placement interaction remains correct: **OK**  

**หมายเหตุ:** Console ยืนยัน `HouseTierSaveBridge` / `HouseDecorationSaveBridge` restore หลังโหลด; `HouseInteriorManager` enter/exit ตามที่คาด

### §G-fix — House door E vs Sleep — **PASSED (official close 2026-05-20, มิ้ว)**

**สาเหตุ (รอบ 1):** `IsInsideHouse` ค้าง → เปิด `SleepPanel` แทนเข้าบ้าน  
**สาเหตุ (รอบ 2):** `TryEnterHouseFromDoor` ตั้งแค่ `transform` ไม่ sync `Rigidbody2D` → กล้องอยู่ Main  
**สาเหตุ (รอบ 3):** `PlayerPositionMainLateApplyBridge` ดึงตำแหน่งกลับประตูบ้าน 10 เฟรมหลัง warp · พื้นบ้านเป็น Quad 3D มองไม่เห็นในกล้อง 2D  
**สาเหตุ (รอบ 4):** `PlayerStats.Instance` ชี้ hero คนละตัวกับที่เห็นบนจอ

**แก้ (ไฟล์ใหม่ + surgical):** `HouseInteriorActivePlayerResolver` · `HouseInteriorPlayerPositionBridge` · `HouseInteriorMainLateApplyGuardBridge` · `HouseDoorInteractRules` · `CancelPendingApply` · พื้นบ้าน SpriteRenderer 2D

| # | Manual | มิ้ว 2026-05-20 |
|---|--------|----------------|
| G-fix.1 | Main ประตู **E** → พื้นบ้าน + BED + EXIT | **OK** |
| G-fix.2 | เตียง **E** → Sleep | **OK** |
| G-fix.3 | EXIT → Main → **E** เข้าได้อีก | **OK** |
| G-fix.4 | Forest → Main → **E** ประตู | **OK** |

**EditMode:** `HouseInteriorStaleStateRulesTests` + `HouseInteriorPlayerPositionBridgeTests` + `HouseInteriorActivePlayerResolverTests` — รวมใน Run All **259/259** (มิ้ว) · **PlayMode 44/44**

**Unity filter:** `HouseInteriorStaleStateRulesTests|HouseInteriorPlayerPositionBridgeTests|HouseInteriorActivePlayerResolverTests`

**STOP:** ปิดแล้ว — ไม่แตะ `SaveSystem` / `SleepPanel` core

**Batchmode (EditMode §G):** ห้ามใส่ `-quit` คู่ `-runTests` — ตัวอย่าง: `-runTests -testPlatform EditMode -testResults ".../TestResults-EditMode-SectionG.xml" -testFilter "HouseTierSystemTests|HouseDecorationSystemTests"` (เหมือน §F)

---

## §H — Economy / City (frozen cores — verify)

**Fixture:** `MarketSystemTests`, `CityFinanceSystemTests`, `CityBuildingSystemTests`, `PriceVolatilitySystemTests`, `ItemSinkSystemTests`, `DelinquencySystemTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| H1.1 | Ledger income/expense | `BootstrapStructureTests` (ledger) | ซื้อขาย 1 รายการ |
| H1.2 | Building unlock/repair | `CityBuildingSystemTests` | — |
| H1.3 | Volatility pricing | `PriceVolatilitySystemTests` | ขายของราคาเปลี่ยน |
| H1.4 | ขายจากกระเป๋าในแผงร้าน NPC | `NpcShopSellActionsTests` **4/4** | **[x] PASSED** — ร้าน NPC → แท็บ **Sell** → ขายทีละ 1 → ทองขึ้น · ของในกระเป๋าลด (มิ้ว 2026-05-18) |

**Unity filter:** `MarketSystemTests|CityFinanceSystemTests|CityBuildingSystemTests|PriceVolatilitySystemTests|ItemSinkSystemTests|DelinquencySystemTests`

**STOP:** ไม่แตะ frozen economy files

**§H — Status: PASSED (official close 2026-05-18)** — EditMode gate + **runtime / manual verification PASSED** (operator มิ้ว)

**EditMode:** `MarketSystemTests|CityFinanceSystemTests|CityBuildingSystemTests|PriceVolatilitySystemTests|ItemSinkSystemTests|DelinquencySystemTests` — **19/19** passed (`TestResults-EditMode-SectionH.xml`; re-run หลังแก้ UI **19/19** ใน `TestResults-EditMode-SectionH-postfix.xml`).

**PlayMode:** ไม่มี fixture เฉพาะ §H บน `pr-1`.

**Related EditMode fixtures:** `MarketSystemTests`, `CityFinanceSystemTests`, `CityBuildingSystemTests`, `PriceVolatilitySystemTests`, `ItemSinkSystemTests`, `DelinquencySystemTests` — **ห้ามแก้** frozen economy cores (ตาม STOP).

**UI follow-up (inventory / shop list overlap):** `Destroy()` ลบแถวใน `ScrollRect` ถูกเลื่อนไปท้ายเฟรม — สร้างแถวใหม่ในเฟรมเดียวกันทำให้แถว/ปุ่มซ้อน · แก้เฉพาะ `InventoryPanel.cs` + `NpcShopPanel.cs`: ล้างลูกด้วย `DestroyImmediate` ก่อน rebuild

**Inventory / NPC shop sell (H1.4):** ไฟล์ใหม่ `NpcShopSellActions.cs` + แท็บ Buy/Sell ใน `NpcShopPanel` header; ไม่แตะ frozen economy cores · รับซื้อคืนตาม `npcShopId` + `npcBuyPrice` (เมล็ด/สัตว์เลี้ยง/วัสดุที่ไม่มี `sellPrice`) · ขายผ่าน `MarketSystem.SellItem` หรือ fallback `InventorySystem` + `LedgerSystem.RecordIncome("NpcShopSell")` เมื่อ market ยังไม่ bind

**Latest runtime / manual verification (operator — Editor, มิ้ว) — PASSED**

- Enter / exit city shops repeatedly: **OK**  
- Buy flow: **OK** · Gold + inventory update correctly: **OK**  
- **H1.4 Sell จากกระเป๋าในร้าน NPC:** แท็บ **Sell** + `NpcShopSellActions` — ซื้อ/ขาย Materials·Seed·Livestock ได้ · ทองขึ้น/ของลงตามที่ขาย · Console `Sell button clicked` — **OK** (มิ้ว 2026-05-18)  
- Save & Quit after buy/sell; items persist in inventory: **OK**  
- No duplicate HUD / player / managers: **OK**  
- No duplicate merchants / shop runtime objects: **OK**  
- Main ↔ City ↔ shop transitions: **OK**  
- Inventory / shop list UI overlap (Place / Buy ghosting): **fixed** (`DestroyImmediate` clear) — เปิดกระเป๋าในร้าน / เข้า-ออกร้านซ้ำแล้วไม่ซ้อน  

**Post-fix manual checklist (Editor)**

- Open inventory repeatedly inside shops; enter/exit shops repeatedly; buy repeatedly  
- **NPC shop:** สลับแท็บ **Buy** / **Sell**; รายการขายไม่ซ้อนกับโหมดซื้อ  
- Inventory list / shop list: **no overlapping rows or duplicate panels**  
- **[x] H1.4:** ร้าน NPC (Materials / Seed / Livestock) → แท็บ **Sell** → **Sell** ทีละ 1 → ทอง + รายการอัปเดต — **PASSED** (มิ้ว)  
- Transactions + Save & Quit + reload: **still OK**  

**Batchmode (EditMode §H):** ห้ามใส่ `-quit` คู่ `-runTests` — `-testResults ".../TestResults-EditMode-SectionH.xml"` + `-testFilter "MarketSystemTests|CityFinanceSystemTests|CityBuildingSystemTests|PriceVolatilitySystemTests|ItemSinkSystemTests|DelinquencySystemTests"` · **add-on H1.4:** `-testFilter "NpcShopSellActionsTests"` (**4/4** ผ่านใน Editor มิ้ว)

---

## §I — Hero / NPC (baseline)

**Fixture:** `HeroSystemsTests`, `NPCRelationshipSystemTests`, `DialogueSystemTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| I1.1 | Roster switch | `HeroSystemsTests` **11/11** + `HeroSwapPanelTests` **3/3** | **[x] PASSED** (มิ้ว) |
| I1.2 | City defense assign = data only | `HeroSystemsTests` | **[x] PASSED** (EditMode) |
| I1.3 | Relationship + dialogue | `NPCRelationshipSystemTests` **12/12** + `DialogueSystemTests` **6/6** | **[x] PASSED** (มิ้ว) |

**Unity filter:** `HeroSystemsTests|NPCRelationshipSystemTests|DialogueSystemTests`

**STOP §I:** filter **32/32** + manual I1.1–I1.3 ผ่าน — **official close (2026-05-19, มิ้ว)**

**§I — PASSED (2026-05-19)** — EditMode **32/32** + manual I1.1 Swap Hero · I1.2 city defense (EditMode data-only) · I1.3 E/F/R

**EditMode (รวม filter):** **32/32** passed — `HeroSystemsTests` **11/11**, `NPCRelationshipSystemTests` **12/12**, `DialogueSystemTests` **6/6**, `HeroSwapPanelTests` **3/3** (`TestResults-HeroSwap.xml`)

**PlayMode:** ไม่มี fixture เฉพาะ §I บน `pr-1`.

**Related EditMode fixtures:** `HeroSystemsTests`, `NPCRelationshipSystemTests`, `DialogueSystemTests`, `HeroSwapPanelTests` — **ห้ามแก้** frozen `HeroRosterSystem`, `HeroGradeExchangeSystem` (ตาม STOP เอกสาร)

**Hero swap UI (I1.1 add-on):** `HeroSwapPanel.cs` + `HeroSwapUiRules.cs` + `HeroSwapPortraitSprites.cs` — portrait · **In use** badge · header/scroll/footer แยก inset ชัด

**I1.2 city defense (PASSED — EditMode only, ไม่มี manual UI บน `pr-1`):** `HeroSystemsTests.HeroRoster_CanSwitchDungeonHero_AndAssignCityDefense` · flag ใน roster · **ไม่** ลด siege (`CityDefenseSystem` ไม่อ่าน `GetCityDefenseHeroes()`)

**Manual checklist (Editor — มิ้ว)**

| # | ขั้นตอน | คาดหวัง | สถานะ |
|---|---------|---------|--------|
| I1.1 | กด **Swap Hero** / **H** → **Select** · **X** / ESC | hero เปลี่ยน · cooldown ใน footer | **[x] PASSED** (มิ้ว) |
| I1.2 | city defense (EditMode) | flag roster · ไม่ลด siege | **[x] PASSED** (EditMode) |
| I1.3a | **E** คุย NPC | `DialoguePanel` · วันละครั้ง | **[x] PASSED** |
| I1.3b | **F** ให้ของ | ของหาย · heart อัปเดต | **[x] PASSED** |
| I1.3c | **R** relationship | การ์ด NPC + หัวใจ | **[x] PASSED** |
| I1.3d | Save & Quit → reload | relationship คง | (optional) |
| I1.3 | **E** · **F** · **R** | รวม | **[x] PASSED** (มิ้ว) |

**Batchmode (EditMode §I):** `-testResults ".../TestResults-EditMode-SectionI.xml"` + `-testFilter "HeroSystemsTests|NPCRelationshipSystemTests|DialogueSystemTests|HeroSwapPanelTests"`

---

## §J — Dungeon + Raid (logic baseline on `pr-1`)

**Fixture:** `DungeonSystemTests`, `BossRaidManagerTests`, `BossHeartSystemTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| J1.1 | Dungeon + exit ForestZone | `DungeonSystemTests` **2/2** | **[x] PASSED** (มิ้ว) |
| J1.2 | Raid warning / boss / banners | `BossRaidManagerTests` **3/3** | **[x] PASSED** (มิ้ว) |
| J1.3 | Boss heart roll | `BossHeartSystemTests` **3/3** | **[x] PASSED** (EditMode) |

**Unity filter:** `DungeonSystemTests|BossRaidManagerTests|BossHeartSystemTests`

**§J — PASSED (2026-05-19)** — EditMode **8/8** + manual J1.1–J1.3 (มิ้ว) · batchmode `TestResults-EditMode-SectionJ.xml`

**ชั้นดันเจี้ยนเพิ่ม (out of scope §J):** การเพิ่ม floor/ชั้นใหม่ = งาน content หลัง integration ครบ — **ไม่บล็อก** §J baseline · ทดสอบความเสถียรของ logic + scene ปัจจุบันได้ก่อน · เพิ่มชั้นทีหลัง = CSV/spawn/scene ไม่ต้อง rewrite core

**Hotfix (2026-05-19):**
- ออก dungeon → `DungeonNavContext` + `ZoneSceneTeleport` กลับ **ForestZone** หน้า gate (ไม่ใช่ Main)
- Raid boss: placeholder sprite เมื่อ prefab ไม่มี sprite
- `Raid active!` / `Victory!` หายหลัง **5 วินาที**
- ไอเทมเพิ่มหลัง sleep/save: มักเป็น `[Marriage] Spouse daily gift` — ไม่ใช่ duplicate bug

**สิ่งที่ §J ครอบคลุมตอนนี้ (ไม่ใช่ full MMO dungeon):**
- Drop ตาม floor ใน CSV (`TryGrantItemDropsForCurrentFloor` / monster drops)
- Raid schedule → Warning state จาก CSV
- Boss heart table + roll/grant

**ยังไม่อยู่ใน §J `pr-1` (wip / manual ภายหลัง):**
- PlayMode combat loop เต็ม dungeon/spawner (`MonsterSpawner` manual) — `CombatPlayModeTests` / `EnemyCombatPlayModeTests` บน `pr-1` แล้ว (**7/7**)
- Siege ทำลายอาคารเต็มรูปแบบ (`RaidBossSiegeIntegrationTests` บน wip)
- ชั้น floor ใหม่หลายระดับ (content)

**Manual checklist (Editor — มิ้ว)**

| # | ขั้นตอน | คาดหวัง | สถานะ |
|---|---------|---------|--------|
| J1.1a | ForestZone → **Dungeon** | โหลด · ต่อสู้ได้ | **[x] PASSED** |
| J1.1b | ฆ่ามอน · loot | ของเข้ากระเป๋า | **[x] PASSED** |
| J1.1c | **Exit Dungeon** | กลับ **ForestZone** หน้า gate | **[x] PASSED** (มิ้ว) |
| J1.1d | Sleep · Save & Quit | วัน/ของ OK · spouse gift = ปกติ | **[x] PASSED** |
| J1.2a | Raid warning | countdown OK | **[x] PASSED** |
| J1.2b | บอสเกิด | เห็นตัว + HP bar | **[x] PASSED** (มิ้ว) |
| J1.2c | ฆ่าบอส | Victory / Raid active ~5s หาย | **[x] PASSED** (มิ้ว) |
| J1.2 | รวม raid | — | **[x] PASSED** (มิ้ว) |
| J1.3 | Boss heart | EditMode | **[x] PASSED** |

**Batchmode (EditMode §J):**
```bash
"/Applications/Unity/Hub/Editor/6000.3.12f1/Unity.app/Contents/MacOS/Unity" \
  -batchmode -nographics \
  -projectPath "/Users/lelux/New-FantasyMerchant_Master" \
  -runTests -testPlatform EditMode \
  -testResults "/Users/lelux/New-FantasyMerchant_Master/TestResults-EditMode-SectionJ.xml" \
  -testFilter "DungeonSystemTests|BossRaidManagerTests|BossHeartSystemTests"
```

**STOP §J:** filter **8/8** + manual J1.1–J1.3 ผ่าน — **official close (2026-05-19, มิ้ว)**

**ถัดไป:** §K — Building placement + UI hooks

**หมายเหตุ (ไม่บล็อก §J):** siege PlayMode `RaidBossSiegePlayModeTests` **4/4** บน `pr-1` · `CityDefenseSystemTests` (EditMode) ยังบน wip · ชั้นดันเจี้ยนเพิ่ม = content หลัง integration

---

## §K — Building placement + UI hooks

**Fixture:** `BuildingPlacementSceneRulesTests`, `BuildingPlacementVisualScopeTests`, `UiEventSystemEnsureTests`, `TrashPanelTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| K1.1 | Placement + scene-scoped markers | `BuildingPlacementSceneRulesTests` **3/3** + `BuildingPlacementVisualScopeTests` **2/2** | **[x] PASSED** (มิ้ว) |
| K1.2 | EventSystem after zone load | `UiEventSystemEnsureTests` **1/1** | **[x] PASSED** (มิ้ว) |
| K1.3 | Trash discard | `TrashPanelTests` **2/2** | **[x] PASSED** (มิ้ว) |

**Unity filter:** `BuildingPlacementSceneRulesTests|BuildingPlacementVisualScopeTests|UiEventSystemEnsureTests|TrashPanelTests`

**§K — PASSED (2026-05-19)** — EditMode **8/8** + manual K1.1–K1.3 (มิ้ว) · batchmode `TestResults-EditMode-SectionK.xml`

**Stage A zone split (2026-05-19, หลัง §K close):** FP001/AF001 → Main เท่านั้น · อาคารพาณิชย์ → CityIndoor เท่านั้น — `BuildingPlacementSceneRulesTests` **5/5** + manual มิ้ว **PASSED** (ดู Stage A block)

**Hotfix (2026-05-19):** อาคารที่วางใน **Main** ไม่โผล่ใน **CityIndoor** — `placementSceneName` + `BuildingPlacementVisualScope` กรอง marker ตาม scene

**Logic (ไม่แตะ frozen `BuildingSystem` core):**
- `BuildingPlacementSceneRules` — วางได้เฉพาะ **Main** + **CityIndoor**
- `BuildingPlacementMode.Begin` — abort + warning ถ้า scene ไม่อนุญาต
- `ZoneTransitionRuntimeGuard` → `UiEventSystemEnsure.EnsureExists()` หลังโหลด scene
- `TrashCanInteract` (Main) → **E** เปิด `TrashPanel` · `TryDiscardFromInventory`

**Manual checklist (Editor — มิ้ว)**

| # | ขั้นตอน | คาดหวัง | สถานะ |
|---|---------|---------|--------|
| K1.1a | **Main** — **Place** building | วางได้ (จุดเล็ก OK) | **[x] PASSED** |
| K1.1b | **CityIndoor** ไม่เห็น marker จาก Main | ไม่มีจุดซ้ำ · กลับ Main จุดคงเดิม | **[x] PASSED** (มิ้ว re-test) |
| K1.1c | **ForestZone** — **Place** | `Begin aborted` | **[x] PASSED** |
| K1.2a | เปลี่ยน scene · UI | ไม่ค้าง | **[x] PASSED** |
| K1.2b | กด **I** — Inventory คลิกได้ | Place/Close OK | **[x] PASSED** |
| K1.3a | ถังขยะ **E** | TrashPanel เปิด | **[x] PASSED** |
| K1.3b | ทิ้งของ 1 ชิ้น | ของลด | **[x] PASSED** |

**Batchmode (EditMode §K):** filter รวม `BuildingPlacementVisualScopeTests`
```bash
"/Applications/Unity/Hub/Editor/6000.3.12f1/Unity.app/Contents/MacOS/Unity" \
  -batchmode -nographics \
  -projectPath "/Users/lelux/New-FantasyMerchant_Master" \
  -runTests -testPlatform EditMode \
  -testResults "/Users/lelux/New-FantasyMerchant_Master/TestResults-EditMode-SectionK.xml" \
  -testFilter "BuildingPlacementSceneRulesTests|BuildingPlacementVisualScopeTests|UiEventSystemEnsureTests|TrashPanelTests"
```

**STOP §K:** filter **8/8** + manual K1.1–K1.3 ผ่าน — **official close (2026-05-19, มิ้ว)**

**ถัดไป:** Full regression gate — **PASSED** (ดูด้านล่าง) · wip merge แยกรอบ (§WIP)

---

## Full regression gate (`pr-1`)

หลังครบทุก § ด้านบน (A–K):

| Platform | คำสั่ง filter | ผลล่าสุด (2026-05-19) | สถานะ |
|----------|---------------|------------------------|--------|
| EditMode | Run All | **191/191** (หลัง Stage C · +`KappaSpawnSceneGateTests` **5**; ก่อน C **186/186** · ก่อน Stage A smoke **181/181** `TestResults-EditMode-FullRegression-2026-05-19.xml`) | **PASSED** (มิ้ว) |
| PlayMode | Run All | **44/44** (มิ้ว Test Runner 2026-05-19; batchmode `TestResults-StageC-HUD-PlayMode-Full.xml`) | **PASSED** |
| EditMode | Run All | **215/215** (มิ้ว Test Runner 2026-05-19; batchmode `TestResults-StageC-HUD-EditMode-Full.xml`) | **PASSED** |

**Full regression — PASSED (2026-05-19, มิ้ว)** — §A–§K + Stage A/B + Stage C (through **HUD OFFICIAL CLOSE**) · EditMode **215/215** · PlayMode **44/44**

### Known failures (ประวัติ 2026-05-18 — ผ่านแล้วในรอบ 2026-05-19)

รอบ `TestResults-EditMode-FullRegression-2026-05-19.xml` **0 fail** — รายการเดิมด้านล่างไม่ reproduce แล้ว (เก็บเป็นอ้างอิง):

| Test | หมายเหตุ (เดิม) |
|------|----------------|
| `FarmLifecycleTests.WateredTile_GrowsOnDayAdvance_AndBecomesReady` | seasonal growth path |
| `FarmPlotPersistenceHardeningTests.SaveSystem_CaptureAndApply_RoundTripsSeasonalFarmPlotFields` | fungus/growth save fields |
| `HeroSystemsTests.HeroGradeExchange_CanAutoResolveDependencies` | dependency wiring |

**CLI (Mac):**
```bash
# อย่าใส่ -quit — จะทำให้ batchmode ออกก่อนเขียน TestResults
"/Applications/Unity/Hub/Editor/6000.3.12f1/Unity.app/Contents/MacOS/Unity" \
  -batchmode -nographics \
  -projectPath "/Users/lelux/New-FantasyMerchant_Master" \
  -runTests -testPlatform EditMode \
  -testResults "/Users/lelux/New-FantasyMerchant_Master/TestResults-EditMode-FullRegression-2026-05-19.xml"
```

**PlayMode (regression):**
```bash
"/Applications/Unity/Hub/Editor/6000.3.12f1/Unity.app/Contents/MacOS/Unity" \
  -batchmode -nographics \
  -projectPath "/Users/lelux/New-FantasyMerchant_Master" \
  -runTests -testPlatform PlayMode \
  -testResults "/Users/lelux/New-FantasyMerchant_Master/TestResults-PlayMode-FullRegression-2026-05-19.xml" \
  -testFilter "DeathPenaltyPlayModeTests"
```

**§F เท่านั้น (PlayMode + EditMode death-ref):**
```bash
"/Applications/Unity/Hub/Editor/6000.3.12f1/Unity.app/Contents/MacOS/Unity" \
  -batchmode -nographics \
  -projectPath "/Users/lelux/New-FantasyMerchant_Master" \
  -runTests -testPlatform PlayMode \
  -testResults "/Users/lelux/New-FantasyMerchant_Master/TestResults-PlayMode-SectionF.xml" \
  -testFilter "DeathPenaltyPlayModeTests"
"/Applications/Unity/Hub/Editor/6000.3.12f1/Unity.app/Contents/MacOS/Unity" \
  -batchmode -nographics \
  -projectPath "/Users/lelux/New-FantasyMerchant_Master" \
  -runTests -testPlatform EditMode \
  -testResults "/Users/lelux/New-FantasyMerchant_Master/TestResults-EditMode-SectionF-death.xml" \
  -testFilter "DeathPenaltyHandler_DoesNotReferenceSleepMainSave"
```

---

## §M — WIP cherry-pick (ทีละ commit)

| § | ระบบ | Commit | EditMode | สถานะ | วันที่ |
|---|------|--------|----------|--------|--------|
| §M1 | Sleep Save Ordering | d0ac85f | EditMode SleepSaveOrderingTests | **PASSED** | 2026-05-19 |
| §M2 | Bootstrap / DDOL fixes | 969820a, fd2f7ad | EditMode BootstrapOrphanSystemParentFixTests + BootstrapRuntimeSafetyTests + UiEventSystemEnsureTests | **PASSED** | 2026-05-19 |
| §M3 | Weather System | 6a97b63 | EditMode WeatherSaveRoundTripTests + WeatherSeasonRollResolverTests + WeatherSystemDebugTests + WeatherSystemSeasonArgTests | **PASSED** | 2026-05-19 |
| §M4 | Zone Teleport fixes | 4d6b9f1, 25a3242 | EditMode ZoneNavContextTests + MultiSceneZoneIntegrationTests | **PASSED** | 2026-05-19 |
| §M5 | Multi-scene Zone Layout + Shop Interiors | 9a4020a | EditMode ShopInteriorSystemTests + MultiSceneZoneIntegrationTests | **PASSED** | 2026-05-19 |
| §M6 | Building Placement Gate | 2f09f83 | EditMode BuildingPlacementSceneRulesTests + CityBuildingSystemTests | **PASSED** | 2026-05-19 |
| §M7 | ForestZone Seasonal Spawns | 15dc68b, 4e53a5b | EditMode ForestSeasonSpawnIntegrationTests | **PASSED** | 2026-05-19 |
| §M8 | Wild Mushroom Persistence | 85de901, a88149a | EditMode WildMushroomPersistenceHardeningTests + WildMushroomSaveRoundTripTests + WildMushroomSpawnRulesTests + WildMushroomDailySummaryTrackerTests + WildMushroomMainZoneTests | **PASSED** | 2026-05-19 |
| §M9 | Winter Forest Persistence | ce2fa12, 98fc36a | EditMode WinterForestPersistenceHardeningTests + WinterForestSpawnRulesTests + WinterForestDailySummaryTrackerTests + WinterSpawnSaveRoundTripTests | **PASSED** | 2026-05-19 |
| §M10 | Farm Plot Persistence | c5129ef, 66eb49f, 747c9a2, e73d6ac | EditMode FarmPlotPersistenceHardeningTests + FarmLifecycleTests | **PASSED** | 2026-05-19 |
| §M11 | House Expansion Tiers | 6395a1f | EditMode HouseTierSystemTests | **PASSED** | 2026-05-19 |
| §M12 | Death Penalty Flow | 7190bc8 | EditMode DeathPenaltyTests + PlayerHpHUDTests / PlayMode DeathPenaltyPlayModeTests | **PASSED** | 2026-05-19 |
| §M13 | House Decoration v1 | 507d5e5 | EditMode HouseDecorationSystemTests | **PASSED** | 2026-05-19 |
| §M14 | WIP Snapshot | 2131f04 (not merged — Not for merge into pr-1) | Full Regression EditMode 181/181 + PlayMode 4/4 | **PASSED** | 2026-05-19 |

---

## §WIP — ระบบที่ checkpoint บน branch แยก

Branch: `wip/uncommitted-2026-05-16` (commit `2131f04`) — **ไม่ merge เข้า `pr-1` จนกว่า scoped + เทสผ่าน**

| ระบบ | Fixture บน wip | หมายเหตุ |
|------|----------------|----------|
| Kappa A6 | `KappaSpawnSystemTests`, `KappaNpcInteractionTests`, `KappaBuffSystemTests` | manual 5/5 บันทึกแล้ว |
| Combat PlayMode | `CombatPlayModeTests`, `EnemyCombatPlayModeTests` | merge แล้วบน `pr-1` — **OFFICIAL CLOSE** (มิ้ว 2026-05-19) |
| City Defense / Raid siege | `CityDefenseSystemTests`, `RaidBossSiegeIntegrationTests` (EditMode บน wip) · `RaidBossSiegePlayModeTests` **4/4** บน `pr-1` | siege PlayMode **OFFICIAL CLOSE** (มิ้ว 2026-05-19) |
| Seasonal crop/fungus PlayMode | `SeasonalPlantingPlayModeTests`, `SeasonalFungusPlayModeTests`, `WildMushroomPlayModeTests` | **OFFICIAL CLOSE** บน `pr-1` (มิ้ว 2026-05-19) |
| Seasonal economy (rules) | `SeasonalPriceRulesTests`, `SeasonalNpcShopItemGateTests` | **OFFICIAL CLOSE** (+ `SeasonalPriceRules`, `SeasonalNpcShopItemGate` ไฟล์ใหม่) |
| HUD | `PlayerHpHUDTests`, `StaminaHUDTests`, `GameHUDTests`, `RaidAlertUITests` | **OFFICIAL CLOSE** บน `pr-1` (มิ้ว 2026-05-19) |
| Marriage / Loan shark | `MarriageSystemTests`, `LoanSharkPersistenceTests` | — |

เมื่อเริ่ม merge จาก wip → คัด **1 ระบบ / 1 commit** แล้วเพิ่ม § ในไฟล์นี้

---

## บันทึกการรัน (กรอกหลังทำ)

| วันที่ | Branch | § ที่ทำ | EditMode | PlayMode | Manual | ผู้ทดสอบ |
|--------|--------|---------|----------|----------|--------|----------|
| 2026-05-18 | `pr-1` | §F **PASSED** | `DeathPenaltyHandler_DoesNotReferenceSleepMainSave` **1/1** (`TestResults-EditMode-SectionF-death.xml`) | `DeathPenaltyPlayModeTests` **4/4** (`TestResults-PlayMode-SectionF.xml`) | death→home, persist, save/reload, no dupes, warehouse+cow+well refill OK; WellInteract priority follow-up (operator) | มิ้ว |
| 2026-05-18 | `pr-1` | §G **PASSED** | `HouseTierSystemTests` + `HouseDecorationSystemTests` **19/19** (`TestResults-EditMode-SectionG.xml`) | — | enter/exit; tier upgrade+visuals; place+rotate decor; save/reload; no decor dupes; no HUD/UI/player/manager dupes; transitions+placement OK (มิ้ว) | มิ้ว |
| 2026-05-18 | `pr-1` | §A+§A2+§B **PASSED** | combined filter **45/45** (`TestResults-EditMode-SectionAB.xml`) | — | Main/save/reload/sleep/season/weather/mushroom/winter; no HUD/UI/player/manager/scene dupes (runtime+manual OK, มิ้ว) | มิ้ว |
| 2026-05-18 | `pr-1` | §C **PASSED** | Forest **4/4** + Wild mushroom **8/8** + Winter **6/6** + round-trip **4/4** (`TestResults-ForestSpawn.xml`, `TestResults-WildMushroom.xml`, `TestResults-FullEditMode.xml`) | — | วัน 41/81 Forest; mushroom save/reload; winter persist; catch-up; death→home winter OK | มิ้ว |
| 2026-05-18 | `pr-1` | §D **PASSED** | `FarmPlotPersistenceHardeningTests` **5/5** (`TestResults-FarmPlot.xml`) | — | FP001 plant/water/sleep; save/reload; D1.5 death→home แปลงคง | มิ้ว |
| 2026-05-18 | `pr-1` | §E **PASSED** | MultiScene+ZoneNav+ShopInterior **15/15** (`TestResults-SectionE.xml`) | — | Main↔Forest↔City; Seed + dual shop; dungeon return zone OK | มิ้ว |
| 2026-05-18 | `pr-1` | §H **PASSED** | §H filter **19/19** (`TestResults-EditMode-SectionH.xml`; post-UI **19/19** `TestResults-EditMode-SectionH-postfix.xml`) | — | shops buy/sell path, gold+inv, save/reload, transitions; inv/shop list overlap fixed (`DestroyImmediate`, มิ้ว) | มิ้ว |
| 2026-05-18 | `pr-1` | §H **H1.4** NPC shop sell tab **PASSED** | `NpcShopSellActionsTests` **4/4** (Editor มิ้ว) · §H core filter **19/19** | — | Buy/Sell tab; ขายทีละ 1; ทองขึ้น·ของลง; Materials/Seed/Livestock; `Sell button clicked` log OK | มิ้ว |
| 2026-05-19 | `pr-1` | **Full regression gate** | EditMode **181/181** · PlayMode **4/4** | `TestResults-EditMode-FullRegression-2026-05-19.xml` · `TestResults-PlayMode-FullRegression-2026-05-19.xml` | หลัง §A–§K ครบ | **PASSED** (มิ้ว) |
| 2026-05-19 | `pr-1` | **§K official close** | filter **8/8** (`TestResults-EditMode-SectionK.xml`) | — | Place Main · ไม่ leak CityIndoor · Forest block · trash · UI | **PASSED** (มิ้ว) |
| 2026-05-19 | `pr-1` | §K hotfix placement scene scope | filter **8/8** (re-run) | — | `BuildingPlacementVisualScope` + `placementSceneName` | มิ้ว |
| 2026-05-19 | `pr-1` | **§J official close** | filter **8/8** (`TestResults-EditMode-SectionJ.xml`) | — | J1.1c Forest exit · J1.2b boss visible · J1.2c banners 5s · sleep/save OK | **PASSED** (มิ้ว) |
| 2026-05-19 | `pr-1` | §J hotfix + manual | filter **8/8** (re-run) | — | dungeon→ForestZone · boss sprite · raid UI 5s | มิ้ว |
| 2026-05-19 | `pr-1` | **Stage A** Release Light §1–§8 | EditMode **181/181** · gate filter **47/47** · PlayMode **4/4** | `TestResults-StageA-*.xml` | Release checklist **22/32** · manual long-session re-verify แนะนำ | agent |
| 2026-05-19 | `pr-1` | **Stage A** smoke fixes (placement + gold) | `BuildingPlacementSceneRulesTests` **5/5** · EditMode **186/186** | Test Runner มิ้ว | Main/CityIndoor zone · Save & Quit ×3 ทองคง · **PASSED** | มิ้ว |
| 2026-05-30 | `pr-1` | **§D-1** FarmDecorationSystem | `FarmEnhancementD1RulesTests` **10/10** · Run All **952/952** | PlayMode **44/44** | grid place/remove · EditMode DDOL guard · **PASSED** | มิ้ว |
| 2026-05-30 | `pr-1` | **§C-5b** Save & Quit position (Barn) | `PlayerPositionBarnNavPersistBridgeTests` **3/3** · Run All **942/942** | PlayMode **44/44** | Main/Barn/Forest/Lake/CityIndoor/House · Save & Quit → Play คืนจุดเดิม · **PASSED** | มิ้ว |
| 2026-05-19 | `pr-1` | **Player position** Save & Quit reload | `PlayerPositionSaveBridgeTests` **3/3** | PlayMode **4/4** (หลัง `PlayModeTestRuntimeGuard`) | ESC save คืนจุดเดิม · **PASSED** | มิ้ว |
| 2026-05-19 | `pr-1` | **Stage A official close** | EditMode **186/186** · PlayMode **4/4** · gate **47/47** | มิ้ว manual smoke ครบ | **PASSED** | มิ้ว |
| 2026-05-19 | `pr-1` | **Stage B** automated (production stability) | filter B-AUTO-1…8 (รวมใน **186/186** ณ batch) | batchmode exit 0 | **PASSED** (automated only) | agent |
| 2026-05-19 | `pr-1` | **Stage C OFFICIAL CLOSE** (Kappa feature round) | EditMode **191/191** | Test Runner มิ้ว | `KappaSpawnSceneGateTests` **5/5** · ไม่บังคับ runtime Forest smoke (ดู Stage C block) | มิ้ว |
| 2026-05-19 | `pr-1` | **Stage C** Combat PlayMode integration | PlayMode **7/7** · EditMode **191/191** | batchmode `TestResults-StageC-Combat-PlayMode.xml` · cherry-pick wip tests only | ไม่แตะ frozen · ไม่แก้ runtime | agent |
| 2026-05-19 | `pr-1` | **Stage C Combat OFFICIAL CLOSE** | PlayMode **11/11** · EditMode **191/191** | Test Runner มิ้ว | `CombatPlayModeTests` **4/4** · `EnemyCombatPlayModeTests` **3/3** · `DeathPenaltyPlayModeTests` **4/4** | มิ้ว |
| 2026-05-19 | `pr-1` | **Stage C** City Defense siege PlayMode integration | PlayMode **4/4** · full **15/15** · EditMode **191/191** | batchmode `TestResults-StageC-CityDefense-*.xml` | `RaidBossSiegePlayModeTests` ใหม่ (พอร์ต wip EditMode) · ไม่แตะ frozen | agent |
| 2026-05-19 | `pr-1` | **Stage C City Defense OFFICIAL CLOSE** | PlayMode **15/15** · EditMode **191/191** | Test Runner มิ้ว | `RaidBossSiegePlayModeTests` **4/4** | มิ้ว |
| 2026-05-19 | `pr-1` | **Stage C** Seasonal PlayMode + economy integration | PlayMode **29/29** · economy **7/7** · full **44/44** · **198/198** | batchmode `TestResults-StageC-Seasonal-*.xml` | cherry-pick wip · rule files ใหม่ 2 · ไม่แตะ frozen | agent |
| 2026-05-19 | `pr-1` | **Stage C Seasonal OFFICIAL CLOSE** | PlayMode **44/44** · EditMode **198/198** | Test Runner มิ้ว | seasonal **29** + economy **7** | มิ้ว |
| 2026-05-19 | `pr-1` | **Stage C** HUD tests integration | HUD **17/17** · EditMode **215/215** · PlayMode **44/44** | batchmode `TestResults-StageC-HUD-*.xml` | cherry-pick wip · `RaidAlertUITests` fix 1 | agent |
| 2026-05-19 | `pr-1` | **Stage C HUD OFFICIAL CLOSE** | EditMode **215/215** · PlayMode **44/44** | Test Runner มิ้ว | HUD **17/17** | มิ้ว |
| 2026-05-19 | `pr-1` | **§I official close** | filter **32/32** + `HeroSwapPanelTests` **3/3** | — | I1.1 Swap Hero · I1.2 EditMode defense · I1.3 E/F/R | **PASSED** |
| 2026-05-19 | `pr-1` | §I **HeroSwapPanel** layout v2 | `HeroSwapPanelTests` **3/3** | — | header/scroll/footer inset · row 88px · footer VLG | — |
| 2026-05-18 | `pr-1` | §I **HeroSwapPanel** add-on | `HeroSwapPanelTests` (initial) | — | UI: Swap Hero / H → Select / X | — |
| 2026-05-20 | `pr-1` | **§G-fix OFFICIAL CLOSE** (house door E) | `HouseInterior*` **3/3** + Run All **259/259** | PlayMode **44/44** | G-fix.1–4 · Forest เห็ด · Dungeon · เปลี่ยนฤดู · Sleep 06:00 · Save&Quit เวลา | **PASSED** (มิ้ว) |
| 2026-05-20 | `pr-1` | **Day/Night ⑧⑨ OFFICIAL CLOSE** | `ForestDayNightSpawnMultiplierTests` **2/2** · `DungeonDayNightCombatMultiplierTests` **2/2** | — | ⑧ spawn ป่า ×1.3 กลางคืน · ⑨ dungeon แรงขึ้น · Blood Moon · night event 20:00 | **PASSED** (มิ้ว) |
| 2026-05-20 | `pr-1` | **Path B §11 build compile fix** | EditMode **259/259** | — | `FantasyMerchant.Tools.Editor.asmdef` · Tests.Editor ref · `SteamReadyBuildPipeline` preflight | agent |
| 2026-05-20 | `pr-1` | **Path B §11 OFFICIAL CLOSE** | — | — | M1–M3 มิ้ว · M4 N/A (ไม่มี backup save) | **PASSED** (มิ้ว) |
| 2026-05-20 | `pr-1` | **Path B §11 AUTO** | Validate Build Gate · EditMode **259/259** · PlayMode **44/44** | — | รวมใน **Path B §11 OFFICIAL CLOSE** แถวถัดไป | agent |
| | `pr-1` | | | | | |

---

## Stage A — Stability / Release Light — **OFFICIAL CLOSE (2026-05-19, มิ้ว)**

**Scope:** Release §1–§8 lightweight verification · regression stability · ไม่รวม §10–11 · ไม่ merge wip · ไม่แตะ frozen cores

**สถานะ:** **PASSED** — automated + manual smoke + post-fix regression ครบ

### Automated (2026-05-19)

| Run | Result | หลักฐาน |
|-----|--------|---------|
| EditMode full (ก่อน smoke) | **181/181 PASSED** | `TestResults-StageA-FullEditMode.xml` |
| EditMode full (หลัง close) | **191/191 PASSED** | Test Runner มิ้ว (หลัง Stage C, 2026-05-19) |
| PlayMode death | **4/4 PASSED** | Test Runner มิ้ว (2026-05-19; หลัง `PlayModeTestRuntimeGuard`) |
| Release §1–§8 gate filter | **47/47 PASSED** | `TestResults-StageA-ReleaseGates.xml` |
| Stage A fixtures | `BuildingPlacementSceneRulesTests` **5/5** · `PlayerPositionSaveBridgeTests` **3/3** · `SaveSystemTests` · `SleepSaveOrderingTests` | รวมใน Run All **191/191** (หลัง Stage C) |

### Release §1–§8 gate tally (checklist)

| § | ติ๊กแล้ว | ค้าง | หมายเหตุ |
|---|---------|------|----------|
| §1 Core | 2/4 | Validate menu · runtime dup smoke | bootstrap + Data path verified |
| §2 Economy | 5/5 | — | EditMode + §H manual cross-ref |
| §3 City | 2/3 | CityDefense siege route | `CityDefenseSystemTests` บน wip |
| §4 Time | 2/3 | `TimeSystem` hour suite | DailyCycle + BossRaid CSV |
| §5 Combat | 4/7 | PlayerCombat · MonsterSpawner · Dungeon return | BossRaid/BossHeart EditMode; death PlayMode 4/4 |
| §6 Farm | 3/3 | — | FarmLifecycle + Stamina + §D manual |
| §7 UI | 2/3 | GameHUD live manual (legacy ปิด) | UIManager + `RaidAlertUITests` automated; §H overlap fix คงอยู่ |
| §8 Save | 3/3 | — | SaveSystemTests + zone bootstrap |

**รวม §1–§8:** **22/32** รายการติ๊กใน `Release_Readiness_Checklist.md` (อัปเดต 2026-05-19)

### Manual long-session smoke (operator)

Cross-ref ผ่านแล้วใน §A–§H (2026-05-18/19): transitions · save/reload · buy/sell · farm · decor · sleep · death→home · no HUD/UI/player/manager dupes (§H inv/shop overlap fix)

**Stage A manual smoke fixes (2026-05-19 — มิ้ว report → surgical code):**

| ปัญหา | แก้ | ไฟล์ |
|--------|-----|------|
| อาคารพาณิชย์วางได้ใน Main · แปลงผักวางได้ใน CityIndoor | `BuildingPlacementSceneRules`: FP001/AF001 → **Main** เท่านั้น · อื่น ๆ → **CityIndoor** เท่านั้น | `BuildingPlacementSceneRules.cs`, `BuildingSystem.cs`, `BuildingPlacementMode.cs` + tests |
| Save & Quit แล้วทองลดผิด | `SaveLedgerWireBridge` ก่อน save · `SaveLoadQuietPeriodBridge` + `BuildingOpexLoadGuard` กัน OPEX ชั่วคราวหลังโหลด | ไฟล์ใหม่ 3 + `PauseMenuSetup`, `SleepMainSaveInvoker`, `BuildingSystem.HandleHourChanged` |

**EditMode (Test Runner มิ้ว 2026-05-19):** Run All **191/191** (หลัง Stage C) · PlayMode **4/4**

**Stage A operator re-verify — PASSED (มิ้ว 2026-05-19):**

- [x] **Main:** วางแปลง (FP001) ได้ · วางร้าน/ธนาคาร (EC003) **ไม่ได้**
- [x] **CityIndoor:** วางร้านได้ · วางแปลง **ไม่ได้**
- [x] **Save & Quit ×3:** ทองเท่าค่าตอน save (ไม่หายทันทีหลังเข้าเกม)
- [x] **Save & Quit:** ฮีโร่อยู่ตำแหน่งเดิมหลังเข้าเกมใหม่ (`PlayerPositionSaveBridge` + `PlayerPositionRestoreBridge`)

**Stage A code fixes (surgical, ไม่แตะ frozen cores):**

| หัวข้อ | ไฟล์หลัก |
|--------|----------|
| โซนวางอาคาร Main vs CityIndoor | `BuildingPlacementSceneRules.cs` + callers |
| ทองไม่ลดหลัง reload | `SaveLedgerWireBridge`, `SaveLoadQuietPeriodBridge`, `BuildingOpexLoadGuard` |
| ตำแหน่งหลัง Save & Quit | `PlayerPositionSaveBridge`, `PlayerPositionRestoreBridge`, `PlayerPositionQuitPersistBridge`, `PlayerPositionBarnNavPersistBridge`, `PlayModeTestRuntimeGuard` |
| PlayMode test ไม่ค้าง | `PlayModeTestRunnerHook` (Editor) — ไม่ hijack InitTestScene |

### Duplication guards (code review — no change)

- `InventoryPanel` / `NpcShopPanel`: `DestroyImmediate` ก่อน rebuild scroll rows
- DDOL panels: `Instance` destroy-on-duplicate ใน `Awake`
- `MultiSceneZoneIntegrationTests.SceneBootstrapPersistence_InteractionManager_SingleInstanceAfterEnsure`
- `BootstrapOrphanSystemParentFix` reparent orphans หลัง scene load

**STOP Stage A — OFFICIAL CLOSE** — manual + EditMode **186/186** + PlayMode **4/4** ครบ (มิ้ว 2026-05-19) · §10 ปิดผ่าน **Stage B official close** (2026-05-19) · **อัปเดต 2026-05-20:** §11 Steam-ready = **Path B OFFICIAL CLOSE** มิ้วแล้ว (ดูส่วน **Path B §11** ด้านล่าง) · checkpoint บันทึกแล้ว

---

## Stage B — Production Stability — **OFFICIAL CLOSE (2026-05-19, มิ้ว)**

**Scope:** long-session runtime hardening · scene load/unload · DDOL/orphan cleanup · Save & Quit torture · transition safety · ไม่รวม Stage C/D/E · ไม่ merge wip · ไม่แตะ frozen cores

**Prerequisite:** Stage A **PASSED** · §A–§K **PASSED** · EditMode **186/186** · PlayMode **4/4**

**สถานะ:** **PASSED** — B-AUTO + B-MAN ครบ · `Release_Readiness_Checklist.md` §10 runtime gates ติ๊กแล้ว · **อัปเดต 2026-05-20:** §11 = **Path B OFFICIAL CLOSE** มิ้วแล้ว

### Stage B automated gates (EditMode)

**Unity filter:**

`BootstrapOrphanSystemParentFixTests|BootstrapRuntimeSafetyTests|BootstrapStructureTests|MultiSceneZoneIntegrationTests|SaveSystemTests|SleepSaveOrderingTests|PlayerPositionSaveBridgeTests|ZoneNavContextTests|ShopInteriorSystemTests|HouseDecorationSystemTests`

| Gate | Fixture / หลักฐาน | สถานะ |
|------|-------------------|--------|
| B-AUTO-1 | DDOL orphan reparent — `BootstrapOrphanSystemParentFixTests` | **PASSED** (รวมใน Run All **191/191** — มิ้ว หลัง Stage C) |
| B-AUTO-2 | Bootstrap init safety — `BootstrapRuntimeSafetyTests`, `BootstrapStructureTests` | **PASSED** (รวมใน **191/191**) |
| B-AUTO-3 | Multi-scene teleport + return chain + InteractionManager single instance — `MultiSceneZoneIntegrationTests` **6/6** | **PASSED** (รวมใน **191/191**) |
| B-AUTO-4 | Save round-trip + tamper reject — `SaveSystemTests` | **PASSED** (รวมใน **191/191**) |
| B-AUTO-5 | Sleep save ordering (no duplicate main save) — `SleepSaveOrderingTests` | **PASSED** (รวมใน **191/191**) |
| B-AUTO-6 | Player position bridge serialize — `PlayerPositionSaveBridgeTests` **3/3** | **PASSED** (รวมใน **191/191**) |
| B-AUTO-7 | Zone nav + shop interior wiring — `ZoneNavContextTests`, `ShopInteriorSystemTests` | **PASSED** (รวมใน **191/191**) |
| B-AUTO-8 | Decoration virtual inventory round-trip — `HouseDecorationSystemTests` | **PASSED** (รวมใน **191/191**) |

**Batchmode + Test Runner (2026-05-19):** filter exit 0 · Run All **191/191** (มิ้ว หลัง Stage C) · PlayMode **4/4** (มิ้ว)

### Stage B code-review guards (no change — cross-ref Stage A)

| Guard | ที่มา |
|-------|--------|
| UI list rebuild | `InventoryPanel` / `NpcShopPanel` — `DestroyImmediate` ก่อน scroll rows |
| DDOL singleton dup | `Instance` destroy-on-duplicate ใน `Awake` (panels / managers) |
| InteractionManager | `MultiSceneZoneIntegrationTests.SceneBootstrapPersistence_InteractionManager_SingleInstanceAfterEnsure` |
| Orphan reparent | `BootstrapOrphanSystemParentFix` หลัง `sceneLoaded` |
| PlayMode InitTestScene | `PlayModeTestRuntimeGuard` — ไม่ `LoadScene` ทับ Test Runner |

### Stage B manual gates (operator — long session)

**B-MAN-1…6 — PASSED (มิ้ว 2026-05-19)**

#### B-MAN-1 — Launch / Save torture

- [x] Launch Main ซ้ำ ๆ (≥5) — ไม่มี HUD/player/manager ซ้อน (มิ้ว 2026-05-19)
- [x] Rapid Save & Quit (≥5) — ทอง/inventory คง (มิ้ว 2026-05-19)
- [x] Reload loops (≥5) — ไม่เพี้ยนหลังช่วงเวลา (มิ้ว 2026-05-19)
- [x] **Main:** Save & Quit คืนตำแหน่งเดิม — `PlayerPositionMainLateApplyBridge` + `ZoneSceneTeleport` (PlayerStats-first) · re-verify มิ้ว **PASSED**

#### B-MAN-2 — Scene transitions

- [x] Main ↔ City ↔ Shop ซ้ำ ๆ — ไม่ค้าง · ไม่ duplicate shop runtime (มิ้ว 2026-05-19)
- [x] Main ↔ Forest ↔ Dungeon ซ้ำ ๆ — return chain ถูก (มิ้ว 2026-05-19)
- [x] House enter/exit ซ้ำ ๆ — decor ไม่ซ้อน · rotation ใช้ได้ (มิ้ว 2026-05-19)

#### B-MAN-3 — Runtime cleanup

- [x] ไม่มี orphan objects หลัง transition (มิ้ว 2026-05-19)
- [x] ไม่มี DDOL duplication (bootstrap / panels / managers) (มิ้ว 2026-05-19)
- [x] ไม่มี player duplicate (มิ้ว 2026-05-19)
- [x] ไม่มี decoration duplicate (มิ้ว 2026-05-19)

#### B-MAN-4 — Continuity (long session)

- [x] inventory · gold · farm · decor · weather · season คงหลัง loop ยาว (มิ้ว 2026-05-19)
- [x] dungeon return continuity หลังหลายรอบ (มิ้ว 2026-05-19)

#### B-MAN-5 — Interaction persistence

- [x] NPC interact prompts (มิ้ว 2026-05-19)
- [x] shop prompts (มิ้ว 2026-05-19)
- [x] sleep prompts (มิ้ว 2026-05-19)
- [x] decoration controls (มิ้ว 2026-05-19)
- [x] farming interactions (มิ้ว 2026-05-19)

#### B-MAN-6 — Runtime safety

- [x] ไม่มี NullReference / MissingReference (มิ้ว 2026-05-19)
- [x] ไม่มี console spam หลังเล่น ≥1 วันในเกม (มิ้ว 2026-05-19)
- [x] ไม่มี transition deadlock (มิ้ว 2026-05-19)
- [x] ไม่มี delayed corruption หลัง Save & Quit หลายรอบ (มิ้ว 2026-05-19)

**Cross-ref Stage A (ไม่แทน Stage B):** boot / zone / gold / position ผ่านแล้วใน Stage A smoke — Stage B ต้อง **long-session + repeated** torture แยกต่างหาก

### Release §10 mapping (ปิดแล้ว — Stage B official close 2026-05-19)

| Release §10 item | Stage B gate |
|------------------|------------|
| Console ไม่มี blocking errors | B-MAN-6 |
| Main → Dungeon → Main | B-MAN-2 |
| Loops ไม่มี runtime exceptions | B-MAN-4 / B-MAN-6 |
| GitHub main + checklist | นอก scope Stage B — `Release_Readiness_Checklist.md` §10 |

**STOP Stage B — OFFICIAL CLOSE** — B-AUTO + B-MAN ครบ · EditMode **186/186** · PlayMode **4/4** · Release §10 runtime gates ติ๊กใน checklist · **อัปเดต 2026-05-20:** §11 = **Path B OFFICIAL CLOSE** มิ้วแล้ว (ไม่ขยาย Stage D/E ณ เวลาปิด Stage B)

---

## Stage C — Feature Integration — **OFFICIAL CLOSE (2026-05-19, มิ้ว)**

**Feature scope (หนึ่งระบบ):** **Kappa spawn scene gate** — ลอจิก `KappaSpawnSceneGate` (HeavyRain gate · Forest scene name · ค้นหา Water ใน scene) ไม่มีเทสต์เฉพาะมาก่อน

**สถานะ:** **PASSED** — `KappaSpawnSceneGateTests` **5/5** · Run All EditMode **191/191** (มิ้ว) · **OFFICIAL CLOSE** สำหรับรอบ Kappa gate tests บน `pr-1` (ไม่ merge wip Kappa suite ในรอบนี้)

**Frozen:** ไม่แตะ `GameBootstrapper`, `SaveSystem`, `LedgerSystem`, `InventorySystem`, `MarketSystem`, `HeroRosterSystem`, `HeroGradeExchangeSystem`, `CityFinanceSystem`

### Stage C — touched files

| ไฟล์ | การเปลี่ยน |
|------|------------|
| `Assets/Tests/Editor/KappaSpawnSceneGateTests.cs` | **ใหม่** — EditMode **5** cases |
| `Doc/Dev/Integration_Checkpoints.md` | ส่วน Stage C + แถวสรุป · **OFFICIAL CLOSE** (ไม่ลบ Stage A/B) |
| `Doc/Dev/Release_Readiness_Checklist.md` | แถว snapshot Stage C — **OFFICIAL CLOSE** |

**Production runtime:** ไม่แก้ `KappaSpawnSceneGate.cs` / `KappaSpawnSystem.cs` — ไม่มี runtime cause ที่ต้อง patch ในรอบนี้

### Stage C — tests executed

**Unity filter:** `KappaSpawnSceneGateTests` — **5/5 PASSED** (batchmode exit 0, 2026-05-19)

**Run All (มิ้ว):** EditMode **191/191 PASSED** — รวม `KappaSpawnSceneGateTests` **5/5** (Test Runner 2026-05-19)

### Stage C — manual / localized smoke (ฟีเจอร์นี้)

- ไม่บังคับ torture ใหม่ — Kappa ยังขึ้นกับ HeavyRain + ForestZone + placeholder ตาม runtime เดิม
- ถ้าเล่นจริง: ฤดู HeavyRain → เข้า ForestZone → ตรวจ placeholder / spawn log (นอก scope เทสต์ EditMode นี้)

### Checkpoint update summary

- เพิ่ม **Stage C** หลัง Stage B STOP
- ตารางสรุปด้านบน: แถว Stage C **PASSED** → **OFFICIAL CLOSE (มิ้ว 2026-05-19)**
- Stage A / B คงข้อความเดิม · `Release_Readiness_Checklist.md` แถว Stage C = OFFICIAL CLOSE

**STOP Stage C — OFFICIAL CLOSE (Kappa)** — Kappa feature round (gate tests) ครบ · Run All **191/191** ยืนยันมิ้ว · ไม่ขยายฟีเจอร์ถัดไปในรอบ Kappa

---

## Stage C — Combat PlayMode Integration — **OFFICIAL CLOSE (2026-05-19, มิ้ว)**

**Feature scope (หนึ่งระบบ):** merge **Combat PlayMode tests** จาก `wip/uncommitted-2026-05-16` → `pr-1` — ครอบ `PlayerCombat` + `SimpleEnemy` บน runtime ที่มีอยู่แล้ว

**สถานะ:** **PASSED** — PlayMode **11/11** (มิ้ว Test Runner) · EditMode **191/191** (มิ้ว) · **OFFICIAL CLOSE** สำหรับรอบ Combat PlayMode บน `pr-1`

**Frozen:** ไม่แตะ `GameBootstrapper`, `SaveSystem`, `LedgerSystem`, `InventorySystem`, `MarketSystem`, `HeroRosterSystem`, `HeroGradeExchangeSystem`, `CityFinanceSystem`

### Stage C Combat — touched files

| ไฟล์ | การเปลี่ยน |
|------|------------|
| `Assets/Tests/PlayMode/CombatPlayModeTests.cs` | **ใหม่บน pr-1** — cherry-pick จาก wip (**4** cases) |
| `Assets/Tests/PlayMode/EnemyCombatPlayModeTests.cs` | **ใหม่บน pr-1** — cherry-pick จาก wip (**3** cases) |
| `Doc/Dev/Integration_Checkpoints.md` | ส่วน Stage C Combat + แถวสรุป · **OFFICIAL CLOSE** (ไม่ลบ Kappa / A / B) |
| `Doc/Dev/Release_Readiness_Checklist.md` | แถว Stage C Combat — **OFFICIAL CLOSE** |

**Production runtime:** ไม่แก้ — `PlayerCombat.cs`, `SimpleEnemy.cs`, `PlayerController.cs`, `PlayerStats.cs` บน pr-1 ใช้ได้กับเทสต์โดยไม่ต้อง patch

### Stage C Combat — gap (pr-1 vs wip)

| บน `pr-1` (ก่อน merge) | บน wip | หลังรอบนี้ |
|-------------------------|--------|------------|
| `DeathPenaltyPlayModeTests` **4/4** | + `CombatPlayModeTests` **4** + `EnemyCombatPlayModeTests` **3** | PlayMode **11/11** บน `pr-1` |
| Runtime combat มีครบ (`PlayerCombat`, `SimpleEnemy`, `MonsterSpawner`, `DungeonSystem`) | เทสต์ PlayMode ยังไม่อยู่บน branch | เทสต์ย้ายมาแล้ว · runtime ไม่เปลี่ยน |
| EditMode **191/191** | wip มีชุดใหญ่กว่า (307) — **ไม่ merge** ในรอบนี้ | EditMode **191/191** คงเดิม |

### Stage C Combat — tests executed

**Unity filter (PlayMode):** `CombatPlayModeTests|EnemyCombatPlayModeTests` — **7/7 PASSED** (`TestResults-StageC-Combat-PlayMode.xml`, batchmode exit 0)

**PlayMode (pr-1 full combat+death):** `DeathPenaltyPlayModeTests|CombatPlayModeTests|EnemyCombatPlayModeTests` — **11/11 PASSED** (มิ้ว Test Runner 2026-05-19; batchmode `TestResults-StageC-PlayMode-Full.xml`)

**EditMode Run All:** **191/191 PASSED** (มิ้ว Test Runner 2026-05-19; batchmode `TestResults-StageC-EditMode-Full.xml`) — ไม่เพิ่มเทสต์ EditMode

### Stage C Combat — runtime verification

- เทสต์สร้าง player/enemy แบบ isolated (reflection `TryAttack` / `ApplyAttack`) — **ไม่โหลด Dungeon scene**
- Manual dungeon loop (spawner, floor clear) — **นอก scope** รอบนี้ (ยังอ้าง §J manual / wip สำหรับ siege PlayMode)

### Checkpoint update summary

- แถวสรุปด้านบน: **Stage C Combat PlayMode** **PASSED** → **OFFICIAL CLOSE (มิ้ว 2026-05-19)**
- Full regression PlayMode: **4/4** → **11/11** (Death **4** + Combat **4** + Enemy **3**)
- Stage C Kappa OFFICIAL CLOSE block **ไม่แก้ข้อความเดิม**

**STOP Stage C — OFFICIAL CLOSE (Combat PlayMode)** — cherry-pick tests · มิ้วยืนยัน Test Runner **11/11** + EditMode **191/191** · ไม่ขยาย City Defense / Seasonal / HUD ในรอบ Combat

---

## Stage C — City Defense Siege PlayMode Integration — **OFFICIAL CLOSE (2026-05-19, มิ้ว)**

**Feature scope (หนึ่งระบบ):** **City Defense / boss siege PlayMode** — ครอบ `RaidBossEnemy` → `CityDefenseSystem` → durability / ruin / `BossRaidManager` fail path

**สถานะ:** **PASSED** — `RaidBossSiegePlayModeTests` **4/4** · PlayMode **15/15** · EditMode **191/191** (มิ้ว Test Runner) · **OFFICIAL CLOSE** สำหรับรอบ City Defense siege PlayMode บน `pr-1`

**Frozen:** ไม่แตะ `GameBootstrapper`, `SaveSystem`, `LedgerSystem`, `InventorySystem`, `MarketSystem`, `HeroRosterSystem`, `HeroGradeExchangeSystem`, `CityFinanceSystem`

### Gap (pr-1 vs wip)

| บน `pr-1` (ก่อน) | บน wip | หลังรอบนี้ |
|------------------|--------|------------|
| Runtime: `CityDefenseSystem`, `RaidBossEnemy`, `BossRaidManager` | เหมือนกัน | **ไม่แก้ runtime** |
| ไม่มี PlayMode siege tests | **ไม่มี PlayMode siege tests** — มีแค่ `RaidBossSiegeIntegrationTests` (**EditMode** 4) | **`RaidBossSiegePlayModeTests`** ใหม่บน pr-1 (**4** cases · พอร์ตจาก wip EditMode) |
| PlayMode **11/11** | — | PlayMode **15/15** |

**หมายเหตุเอกสารเก่า:** ข้อความ “siege PlayMode บน wip” หมายถึง **EditMode** `RaidBossSiegeIntegrationTests` — ไม่มีไฟล์ `*PlayMode*siege` บน wip ให้ cherry-pick ตรง ๆ

### Stage C City Defense — touched files

| ไฟล์ | การเปลี่ยน |
|------|------------|
| `Assets/Tests/PlayMode/RaidBossSiegePlayModeTests.cs` | **ใหม่** — PlayMode **4** cases (พอร์ต wip `RaidBossSiegeIntegrationTests`) |
| `Doc/Dev/Integration_Checkpoints.md` | ส่วน Stage C City Defense + แถวสรุป · **OFFICIAL CLOSE** |
| `Doc/Dev/Release_Readiness_Checklist.md` | แถว Stage C City Defense — **OFFICIAL CLOSE** |

**Production runtime:** ไม่แก้ — ใช้ `CityDefenseSystem` / `RaidBossEnemy` / `BossRaidManager` บน pr-1 ตามเดิม

### Stage C City Defense — tests executed

**Unity filter (PlayMode):** `RaidBossSiegePlayModeTests` — **4/4 PASSED** (`TestResults-StageC-CityDefense-PlayMode.xml`)

**PlayMode Run All:** **15/15 PASSED** (มิ้ว Test Runner 2026-05-19; batchmode `TestResults-StageC-CityDefense-PlayMode-Full.xml`)

**EditMode Run All:** **191/191 PASSED** (มิ้ว Test Runner 2026-05-19; batchmode `TestResults-StageC-CityDefense-EditMode.xml`)

### Stage C City Defense — runtime verification

- Harness แยก (boss + building + city/defense) — **ไม่โหลด Main / full raid schedule**
- Manual full siege ในเมืองจริง — **นอก scope** รอบนี้

### Checkpoint update summary

- แถวสรุปด้านบน: **Stage C City Defense siege PlayMode** **PASSED** → **OFFICIAL CLOSE (มิ้ว 2026-05-19)**
- Full regression PlayMode: **11/11** → **15/15** (+ siege **4**)
- Stage C Kappa / Combat OFFICIAL CLOSE blocks **ไม่แก้ข้อความเดิม**

**STOP Stage C — OFFICIAL CLOSE (City Defense siege PlayMode)** — มิ้วยืนยัน Test Runner **15/15** + EditMode **191/191** · ไม่ขยาย Seasonal / HUD ในรอบ City Defense

---

## Stage C — Seasonal PlayMode + Economy Integration — **OFFICIAL CLOSE (2026-05-19, มิ้ว)**

**Feature scope (หนึ่งระบบ):** merge **Seasonal PlayMode** (planting / fungus / wild mushroom rules) + **seasonal economy** EditMode (`SeasonalPriceRules`, `SeasonalNpcShopItemGate`)

**สถานะ:** **PASSED** — PlayMode seasonal **29/29** · economy EditMode **7/7** · Run All **44/44** PlayMode · **198/198** EditMode (มิ้ว Test Runner) · **OFFICIAL CLOSE** สำหรับรอบ Seasonal PlayMode + economy บน `pr-1`

**Frozen:** ไม่แตะ `GameBootstrapper`, `SaveSystem`, `LedgerSystem`, `InventorySystem`, `MarketSystem`, `HeroRosterSystem`, `HeroGradeExchangeSystem`, `CityFinanceSystem`

### Gap (pr-1 vs wip)

| บน `pr-1` (ก่อน) | บน wip | หลังรอบนี้ |
|------------------|--------|------------|
| PlayMode **15/15** (death + combat + siege) | + `SeasonalPlantingPlayModeTests` **18** · `SeasonalFungusPlayModeTests` **8** · `WildMushroomPlayModeTests` **3** | PlayMode **44/44** |
| ไม่มี `SeasonalPriceRules` / gate | `SeasonalPriceRulesTests` **6** · `SeasonalNpcShopItemGateTests` **1** + runtime rules | EditMode **198/198** (+**7**) |
| Farm/season logic บน pr-1 | PlayMode เทสต์ logic layer บน wip | cherry-pick PlayMode จาก wip |

### Stage C Seasonal — touched files

| ไฟล์ | การเปลี่ยน |
|------|------------|
| `Assets/Tests/PlayMode/SeasonalPlantingPlayModeTests.cs` | cherry-pick wip (**18**) |
| `Assets/Tests/PlayMode/SeasonalFungusPlayModeTests.cs` | cherry-pick wip (**8**) |
| `Assets/Tests/PlayMode/WildMushroomPlayModeTests.cs` | cherry-pick wip (**3**) |
| `Assets/Tests/Editor/SeasonalPriceRulesTests.cs` | cherry-pick wip (**6**) |
| `Assets/Tests/Editor/SeasonalNpcShopItemGateTests.cs` | cherry-pick wip (**1**) |
| `Assets/Scripts/Economy/SeasonalPriceRules.cs` | **ใหม่** — dependency สำหรับ economy tests (ไม่แก้ `MarketSystem`) |
| `Assets/Scripts/Economy/SeasonalNpcShopItemGate.cs` | **ใหม่** — dependency สำหรับ economy tests |
| `Doc/Dev/Integration_Checkpoints.md` | ส่วน Stage C Seasonal · **OFFICIAL CLOSE** |
| `Doc/Dev/Release_Readiness_Checklist.md` | แถว Stage C Seasonal — **OFFICIAL CLOSE** |

**Production runtime:** ไม่แก้ frozen cores · ไม่ wire `SeasonalSellPriceResolver` / `PriceVolatilitySystem` ในรอบนี้

### Stage C Seasonal — tests executed

**PlayMode filter:** `SeasonalPlantingPlayModeTests|SeasonalFungusPlayModeTests|WildMushroomPlayModeTests` — **29/29 PASSED** (`TestResults-StageC-Seasonal-PlayMode.xml`)

**EditMode filter (economy):** `SeasonalPriceRulesTests|SeasonalNpcShopItemGateTests` — **7/7 PASSED** (`TestResults-StageC-Seasonal-Economy-EditMode.xml`)

**Run All:** PlayMode **44/44** · EditMode **198/198** (มิ้ว Test Runner 2026-05-19; batchmode `TestResults-StageC-Seasonal-*-Full.xml`)

### Stage C Seasonal — runtime verification

- PlayMode เทสต์เรียก **logic layer** (`SeasonalCropPlantingRules`, `SeasonalFungusRules`, `WildMushroomSpawnRules`) — ไม่โหลด Main / full farm scene
- Manual ปลูก/ฤดู/ร้านขาย — ยืนยันแล้วใน §B–§D manual (ไม่บังคับซ้ำรอบนี้)

### Checkpoint update summary

- แถวสรุปด้านบน: **Stage C Seasonal** **PASSED** → **OFFICIAL CLOSE (มิ้ว 2026-05-19)**
- Full regression: PlayMode **15/15** → **44/44** (+ seasonal **29**) · EditMode **191/191** → **198/198** (+ economy **7**)
- Stage C Kappa / Combat / City Defense blocks **ไม่แก้ข้อความเดิม**

**STOP Stage C — OFFICIAL CLOSE (Seasonal PlayMode + economy)** — มิ้วยืนยัน Test Runner **44/44** + EditMode **198/198** · ไม่ขยาย HUD ในรอบ Seasonal

---

## Stage C — HUD Tests Integration — **OFFICIAL CLOSE (2026-05-19, มิ้ว)**

**Feature scope (หนึ่งระบบ):** merge **HUD EditMode tests** — `PlayerHpHUD`, `StaminaHUD`, legacy `GameHUD`, `RaidAlertUI`

**สถานะ:** **PASSED** — HUD filter **17/17** · Run All EditMode **215/215** · PlayMode **44/44** (มิ้ว Test Runner) · **OFFICIAL CLOSE** สำหรับรอบ HUD tests บน `pr-1`

**Frozen:** ไม่แตะ `GameBootstrapper`, `SaveSystem`, `LedgerSystem`, `InventorySystem`, `MarketSystem`, `HeroRosterSystem`, `HeroGradeExchangeSystem`, `CityFinanceSystem`

### Gap (pr-1 vs wip)

| บน `pr-1` (ก่อน) | บน wip | หลังรอบนี้ |
|------------------|--------|------------|
| Runtime HUD มีครบ (`PlayerHpHUD`, `StaminaHUD`, `GameHUD`, `RaidAlertUI`) | เหมือนกัน | **ไม่แก้ runtime** (ยกเว้น test fix) |
| ไม่มี HUD EditMode tests | `PlayerHpHUDTests` **4** · `StaminaHUDTests` **4** · `GameHUDTests` **3** · `RaidAlertUITests` **6** | cherry-pick ทั้ง 4 ไฟล์ |
| EditMode **198/198** | — | EditMode **215/215** (+**17**) |
| ไม่มี HUD **PlayMode** tests บน wip | — | PlayMode **44/44** คงเดิม |

### Stage C HUD — touched files

| ไฟล์ | การเปลี่ยน |
|------|------------|
| `Assets/Tests/Editor/PlayerHpHUDTests.cs` | cherry-pick wip (**4**) |
| `Assets/Tests/Editor/StaminaHUDTests.cs` | cherry-pick wip (**4**) |
| `Assets/Tests/Editor/GameHUDTests.cs` | cherry-pick wip (**3**) |
| `Assets/Tests/Editor/RaidAlertUITests.cs` | cherry-pick wip (**6**) + surgical fix `ShowVictory_HidesAfter5s` → `HideTransientMessagesRoutine` (pr-1 API) |
| `Doc/Dev/Integration_Checkpoints.md` | ส่วน Stage C HUD · **OFFICIAL CLOSE** |
| `Doc/Dev/Release_Readiness_Checklist.md` | แถว Stage C HUD — **OFFICIAL CLOSE** |

**Production runtime:** ไม่แก้ — `RaidAlertUI` บน pr-1 ใช้ `HideTransientMessagesRoutine` แทน local iterator บน wip

### Stage C HUD — tests executed

**EditMode filter:** `PlayerHpHUDTests|StaminaHUDTests|GameHUDTests|RaidAlertUITests` — **17/17 PASSED** (`TestResults-StageC-HUD-EditMode.xml`)

**Run All:** EditMode **215/215** · PlayMode **44/44** (มิ้ว Test Runner 2026-05-19; batchmode `TestResults-StageC-HUD-*-Full.xml`)

### Stage C HUD — runtime verification

- EditMode เทสต์สร้าง Canvas/HUD แบบ isolated — ไม่โหลด Main scene
- §J manual raid banners 5s — ยืนยันแล้วใน manual (ไม่บังคับซ้ำ)

### Checkpoint update summary

- แถวสรุปด้านบน: **Stage C HUD** **PASSED** → **OFFICIAL CLOSE (มิ้ว 2026-05-19)**
- Full regression: EditMode **198/198** → **215/215** (+HUD **17**) · PlayMode **44/44** คงเดิม
- Stage C Kappa / Combat / City Defense / Seasonal blocks **ไม่แก้ข้อความเดิม**

**STOP Stage C — OFFICIAL CLOSE (HUD tests)** — มิ้วยืนยัน Test Runner **215/215** + **44/44** · ไม่ขยายฟีเจอร์ใหม่ (fishing / lake / dungeon) · ไม่ merge wip snapshot ทั้งก้อน

---

## Day/Night System — Integration (2026-05-19)

**Feature scope:** `GameClock` (60×) · `DayNightSystem` · `NightMarketController` · `NightEventSystem` · `DayNightVisuals` · runtime UI ใน `SeasonWeatherHUD`

**สถานะ:** **OFFICIAL CLOSE (2026-05-20, มิ้ว)** — ①–⑨ + **A2** + ⑤⑥⑦ manual ครบ · EditMode **259/259** · PlayMode **44/44**

### ① GameClock + HUD — **PASSED (มิ้ว Play 2026-05-19)**

- [x] `DayNightTests` **6/6** · EditMode **221/221** · PlayMode **44/44**
- [x] นาฬิกาเดินใน Play (`GameClockRuntimeHost` · เช่น 06:xx → 12:57)
- [x] `SeasonWeatherHUD` — ฤดู · วัน · อากาศ · **ช่วงวัน** (Day · Peak ฯลฯ) · `HH:MM`
- [x] Manual: รอ **20:00** → ข้อความ **Night** | **PASSED** (มิ้ว 2026-05-20)

**STOP ①** — ไม่ขยาย โคม/ตลาดในรอบนี้

### ② NightMarket + Street lamps — **PASSED (code + runtime bootstrap 2026-05-20)**

- [x] `NightMarketController.AssignRoots` + เปิด/ปิดตามชั่วโมง (20:00 โคม · 21:00 ตลาด)
- [x] `NightMarketRuntimeBootstrap` — สร้าง `NightMarketRuntimeRoot` บน **Main** / **CityIndoor** (placeholder sprites)
- [x] `DayNightTests` **6/6** รวม `TestAssignRoots_TogglesLampsAndMarket`
- [x] Manual มิ้ว Play: **20:30** โคมเหลือง (`StreetLamps`) · **21:30** แผงม่วง (`NightMarket/Stall`) · Main + CityIndoor (2026-05-20)

**STOP ②** — ไม่ขยาย `DayNightVisuals` ในรอบนี้

### ③ DayNightVisuals + Dungeon มืดคงที่ — **PASSED (code 2026-05-20)**

- [x] `DayNightVisuals` — gradient/curve ตามชั่วโมง · `Camera.main` background ในเมือง
- [x] Zone **Dungeon** — `ignoreGlobalLight` · ambient มืดคงที่ · ปิด directional light
- [x] `DayNightVisualsRuntimeBootstrap` — map scene → zone (Main/CityIndoor=City · Dungeon · ForestZone)
- [x] `DayNightTests` **9/9** รวม dungeon/city/ResolveZoneId
- [x] Manual มิ้ว Play: พื้นหลัง **ค่อยๆ เปลี่ยนสี** ตาม `GameClock` (Main) · Dungeon **มืดคงที่** (2026-05-20)
- [x] Manual มิ้ว: `SeasonWeatherHUD` ใน **Dungeon** (Dungeon · Day/Night · `HH:MM`) (2026-05-20)

**STOP ③** — ไม่ wire farm/dungeon multipliers ในรอบนี้

### ④ Farm × night + **A2** manual — **PASSED (มิ้ว 2026-05-20)**

- [x] `FarmDayNightGrowthMultiplier` — `DayNightMultiplierType.Farming` (night **0.6×**, day **1.0×**)
- [x] `FarmSystem.HandleDayAdvanced` + `FarmPlotWorldInteract` world plots ใช้ multiplier
- [x] `FarmDayNightGrowthMultiplierTests` **3/3**
- [x] **A2** Manual: นอนกลางคืน → status `Farm growth (night): ×0.6` · ผักโตช้ากว่านอนกลางวัน (`FarmDayNightGrowthNoticeBridge`) | **PASSED** (มิ้ว ก่อนรอบอาแปะ)

**STOP ④** — ไม่ขยาย dungeon/forest ในรอบนี้

### Files (new)

| ไฟล์ | หน้าที่ |
|------|--------|
| `Environment/GameClock.cs` | นาฬิกา + calendar + events |
| `Environment/DayNightSystem.cs` | multipliers · `IsNight` / `IsMidnight` |
| `Environment/DayNightVisuals.cs` | แสง global + zone ambient |
| `Environment/NightMarketController.cs` | โคม 20:00–07:00 · ตลาด 21:00–05:00 |
| `Environment/NightEventSystem.cs` | random night events · Blood Moon |
| `Environment/GameClockRuntimeHost.cs` | DDOL spawn clock + day/night ตอน Play |
| `Environment/NightMarketRuntimeBootstrap.cs` | placeholder โคม/ตลาด + wire controller |
| `Environment/DayNightVisualsDefaults.cs` | default gradient + dungeon profile |
| `Environment/DayNightVisualsRuntimeBootstrap.cs` | scene zone + global light |
| `Tests/Editor/DayNightTests.cs` | EditMode **9** |

### Files (surgical)

| ไฟล์ | จุดแก้ |
|------|--------|
| `UI/SeasonWeatherHUD.cs` | Day/Night + `HH:MM` · **Dungeon** HUD 3 บรรทัด |
| `Tests/Editor/SeasonWeatherHUDDungeonTests.cs` | EditMode **1** |
| `Environment/NightMarketController.cs` | `AssignRoots()` |
| `Environment/DayNightVisuals.cs` | `ApplyForTime` · `ConfigureDefaults` · camera bg |

### Integration checklist (รวม)

- [x] `DayNightTests` **6/6** (EditMode)
- [x] Run All EditMode **221/221** · PlayMode **44/44** (มิ้ว)
- [x] **①** `GameClockRuntimeHost` + `SeasonWeatherHUD` — มิ้ว Play ผ่าน (2026-05-19)
- [x] **A1** รอ **20:00** → HUD ขึ้น **Night** | **PASSED** (มิ้ว 2026-05-20)
- [x] **②** `NightMarketRuntimeBootstrap` + `AssignRoots` (มิ้ว Play ผ่าน 2026-05-20)
- [x] **③** `DayNightVisualsRuntimeBootstrap` + Dungeon profile + Dungeon HUD (มิ้ว Play ผ่าน 2026-05-20)
- [x] **④** Farm × night growth multiplier
- [x] **A2** farm night manual (growth notice + ช้ากว่ากลางวัน) | **PASSED** (มิ้ว)
- [x] **⑤** Save & Quit เวลาต่อ | **PASSED** (มิ้ว)
- [x] **⑥** Sleep → 06:00 | **PASSED** (มิ้ว)
- [x] **⑦** แสงไล่สีไม่วาร์ป | **PASSED** (มิ้ว)
- [x] **⑧** forest spawn × night (`ForestDayNightSpawnMultiplier`) | EditMode **2/2** | **PASSED** (มิ้ว 2026-05-20)
- [x] **⑨** dungeon combat + Blood Moon + night event UI | `DungeonDayNightCombatMultiplierTests` **2/2** · `NightEventRuntimeBootstrap` | **PASSED** (มิ้ว 2026-05-20)

### ⑧ Forest spawn × night — **PASSED (มิ้ว 2026-05-20)**

- [x] `ForestDayNightSpawnMultiplierTests` **2/2**
- [x] Manual: นอนกลางคืน → wild mushroom / winter forest spawn count **×1.3** (Rainy/Winter ตามฤดู)

**STOP ⑧**

### ⑨ Dungeon + Night events — **PASSED (มิ้ว 2026-05-20)**

- [x] `DungeonDayNightCombatMultiplierTests` **2/2**
- [x] Manual: ดันเจี้ยนกลางคืนมอนสเตอร์แรงขึ้น · **Blood Moon** drop · ข้อความ night event **20:00**

**STOP ⑨** — **Day/Night integration ปิดครบ ①–⑨**

### เมื่อไหร่ “ใช้ได้จริง” ในเกม

| ความสามารถ | ตอนนี้ (หลังรอบนี้) | รอบถัดไป |
|------------|-------------------|----------|
| ดูเวลา + Day/Night บน HUD | ✅ Play ทันที | — |
| นาฬิกาเดิน 60× | ✅ | — |
| Multipliers (farm/dungeon/forest) | Farm **0.6×** night ✅ · Forest spawn **×1.3** night ✅ · Dungeon combat/drop night ✅ | tourism ฯลฯ ภายหลัง |
| โคม / Night Market เปิดปิด | ✅ runtime bootstrap Main/CityIndoor | แทนที่ด้วย art ใน scene ทีหลังได้ |
| แสงกลางวัน/กลางคืน | ✅ พื้นหลังไล่สีตามเวลา · dungeon มืดคงที่ | มิ้ว Play ผ่าน 2026-05-20 |
| ข้ามวันนอนหลับ (`DailyCycle`) vs นาฬิกา | แยกกัน (ไม่ sync อัตโนมัติ) | ออกแบบรอบ merge ภายหลัง |

**STOP Day/Night — OFFICIAL CLOSE (2026-05-20)** — ①–⑨ manual ครบ · ไม่ wire `GameBootstrapper` · ไม่ merge กับ `DailyCycleSystem` ในรอบนี้

---

## Path B — §11 Steam-Ready Platform Gate (2026-05-20)

**Scope:** `Release_Readiness_Checklist.md` §11 (ไม่มี Steam SDK) · ไม่แตะ frozen cores

**สถานะ:** **AUTO ผ่าน** · **MANUAL รอมิ้ว** (Win/macOS build + HUD flow + save backup)

### §11-B-AUTO — Automated (agent 2026-05-20)

| # | Gate | ผล |
|---|------|-----|
| B11-A1 | `PlayerSettings` production metadata (`MilkyzStudio` · `com.milkyzstudio.fantasymerchant`) | **PASSED** |
| B11-A2 | `FantasyMerchant/Build/Validate Build Gate` (batchmode `SteamReadyBuildPipeline.ValidateBuildGate`) | **PASSED** — log `unity-pathb-validate-gate.log` |
| B11-A3 | EditMode Run All | **259/259** — `TestResults-PathB-EditMode.xml` |
| B11-A4 | PlayMode Run All | **44/44** — `TestResults-PathB-PlayMode.xml` |
| B11-A5 | **Player build compile** — แยก `Tools/Editor` ออกจาก `FantasyMerchant.Runtime` | `FantasyMerchant.Tools.Editor.asmdef` + `FantasyMerchant.Tests.Editor.asmdef` ref · `SteamReadyBuildPipeline` ตรวจ `IsBuildTargetSupported` | **PASSED** — EditMode **259/259** (`TestResults-FullAfterToolsAsmdef.xml`) |

**หมายเหตุ build Windows บน Mac:** ถ้ายัง error หลัง compile ผ่าน — ติดตั้ง **Windows Build Support (Mono หรือ IL2CPP)** ใน Unity Hub → Installs → เวอร์ชันนี้ → Add modules (ข้อความ error จะบอกชัดขึ้นหลัง patch)

**Batchmode Validate Build Gate:**

```bash
"/Applications/Unity/Hub/Editor/6000.3.12f1/Unity.app/Contents/MacOS/Unity" \
  -batchmode -nographics -projectPath "/Users/lelux/New-FantasyMerchant_Master" \
  -executeMethod FantasyMerchant.Editor.SteamReadyBuildPipeline.ValidateBuildGate \
  -logFile "unity-pathb-validate-gate.log"
```

**STOP B11-AUTO** — รอบ agent: compile + regression ผ่านแล้ว · ลอง **Build Windows/macOS** ใน Editor อีกครั้ง (ถ้า Windows บน Mac ยังล้ม = ติดตั้ง module ใน Hub)

### §11-B-MAN — Manual (operator — มิ้ว)

| # | Checkpoint | วิธี | สถานะ |
|---|------------|------|--------|
| B11-M1 | **Windows** Steam-ready build | `FantasyMerchant/Build/Windows (Steam Ready)` → `Builds/Windows/` (`.exe` ตาม log เช่น `New-FantasyMerchant_Master.exe` หรือ `FantasyMerchant.exe`) | **PASSED** (มิ้ว 2026-05-20) — log `Build succeeded: StandaloneWindows64` |
| B11-M2 | **macOS** Steam-ready build | `FantasyMerchant/Build/macOS (Steam Ready)` → `Builds/macOS/` (`.app` ตาม log) | **PASSED** (มิ้ว 2026-05-20) — log `Build succeeded: StandaloneOSX` |
| B11-M3 | **HUD flow** | เปิด **player build** → นอน → **Daily Summary** · dungeon → **return** | **PASSED** (มิ้ว 2026-05-20) |
| B11-M4 | **Save backup fallback** | *ไม่ใช่* Sleep / Save&Quit อย่างเดียว — ดูด้านล่าง | **N/A** — `SaveSystem` ไม่มีไฟล์/ key สำรองแยกเมื่อ save หลักหาย (มีแค่ `FantasyMerchant.SaveFile` ใน PlayerPrefs) |

**STOP Path B §11 — OFFICIAL CLOSE (มิ้ว 2026-05-20)** — M1–M3 ผ่าน · M4 **N/A** (ไม่มีระบบโหลดจาก backup เมื่อ save หลักหาย — คนละเรื่องกับ Sleep / Save&Quit ที่เป็น save หลักปกติ) · **Day/Night ปิด official แล้ว (①–⑨)** แยกจาก §11

---

## WIP Merge Summary (2026-05-19)
| § | ระบบ | สถานะ |
|---|------|--------|
| §M1 | Sleep Save Ordering | PASSED |
| §M2 | Bootstrap / DDOL fixes | PASSED |
| §M3 | Weather System | PASSED |
| §M4 | Zone Teleport fixes | PASSED |
| §M5 | Multi-scene Zone Layout + Shop Interiors | PASSED |
| §M6 | Building Placement Gate | PASSED |
| §M7 | ForestZone Seasonal Spawns | PASSED |
| §M8 | Wild Mushroom Persistence | PASSED |
| §M9 | Winter Forest Persistence | PASSED |
| §M10 | Farm Plot Persistence | PASSED |
| §M11 | House Expansion Tiers | PASSED |
| §M12 | Death Penalty Flow | PASSED |
| §M13 | House Decoration v1 | PASSED |
| §M14 | WIP Snapshot | PASSED (regression only — commit not merged by design) |

Full Regression: EditMode **259/259** + PlayMode **44/44** — PASSED (Path B §11 auto gate, 2026-05-20)
