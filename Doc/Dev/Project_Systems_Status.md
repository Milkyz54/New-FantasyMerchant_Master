# Fantasy Merchant — สถานะระบบในโปรเจกต์ (สแนปช็อต)

> ## ⚠️ บล็อกนี้ค้างที่ 2026-05-29 — สถานะล่าสุดอยู่ที่อื่น
>
> **อ่านสถานะปัจจุบันที่:** [`FantasyMerchant_MasterPlan_v7.md` §สถานะปัจจุบัน](../Documentation/FantasyMerchant_MasterPlan_v7.md) (sync 2026-11-28)
>
> เหตุผลที่ไม่ก๊อปมาไว้ซ้ำ: การมีตารางสถานะ 2 ที่คือสาเหตุที่มันหลุดจากกันมาแล้วรอบหนึ่ง
> สรุปสั้น ณ 2026-11-28 — EditMode **1,243/1,243** · PlayMode **44/44** · ดันเจี้ยน **20 ชั้น** ·
> ค้าง: manual verify ของ Core Loop Rebalance + Phase NC และ **กราฟิกยังเป็นสี่เหลี่ยมสีล้วนทั้งเกม**
>
> ## 🔖 สถานะปัจจุบัน (อัปเดต 2026-05-29 · branch `pr-1`) — บันทึกประวัติ
>
> **รายงานส่งต่องาน (อ่านก่อนถ้าเป็นคนใหม่):** [`Project_Handoff_Report_2026-09-13.md`](Project_Handoff_Report_2026-09-13.md)
>
> **Daily matrix (กันสับสน):** [`FarmEnhancement_Daily_Progress_Matrix.md`](../Documentation/FarmEnhancement/FarmEnhancement_Daily_Progress_Matrix.md)
>
> ตารางรายละเอียด §1–§12 ด้านล่าง = audit รอบ **2026-05-16/05-18** — ใช้บล็อกนี้เป็น **ภาพรวมล่าสุด**
>
> | # | ชุดงานใหญ่ | สถานะ |
> |---|------------|--------|
> | [0] | Phase 4 Utilities (§U1–U7) | ✅ OFFICIAL CLOSE (2026-05-22) |
> | [1] | Hero System (HS1–HS13) | ✅ OFFICIAL CLOSE (2026-05-24) |
> | [2] | Merchant Progression (MP1–MP5) | ✅ OFFICIAL CLOSE (2026-05-24) |
> | [3] | Building data P2 (buff JSON) | ✅ OFFICIAL CLOSE (2026-05-20) |
> | [4] | UI Polish P1-A/B/C | ✅ OFFICIAL CLOSE (2026-05-26) |
> | [4] | UI Polish P1–P6 (+ bug fix F8 · Wedding Shop · Propose) | ✅ **OFFICIAL CLOSE** (2026-06-23 · EM 1142 · PM 44) |
> | [4] | Phase NC (World Collision) | 🔄 **กำลังทำ** — โค้ด ✅ · Fix 3–7 ลง · NC-A.6 (`[E]` warp) ผ่าน · manual NC-A.1–A.7 + coverage ค้าง |
> | [5a] | FarmEquipment_Craft (ข้อมูล/สูตร) | ✅ **OFFICIAL CLOSE** (2026-05-30) |
> | [5b] | Farm Enhancement (ระบบฟาร์มใหม่) | ✅ **OFFICIAL CLOSE** (2026-05-29 · §REG · EM 1005 · PM 44) |
>
> **Regression ล่าสุด:** EditMode **1162/1162** · PlayMode **44/44** (2026-08-26 · Phase NC Fix 6) · ⏳ Fix 7 คาด EditMode **1169**

> **อัปเดตล่าสุด (audit เดิม):** 2026-05-16 · **รีเฟรชรอบนี้:** full project audit + doc sync — seasonal farm (`c5129ef` + `747c9a2`) · winter/wild mushroom persistence · regression baseline **305/307** EditMode (2 skip) · **40/40** PlayMode (`TestResults-PlayMode-Full.xml` 2026-05-18)  
> **แผนงานบ้าน / Robin (รายละเอียด):** [`HouseDecoration_ImplementationPlan.md`](../Documentation/HouseDecoration_ImplementationPlan.md)

> **วิธีใช้:** อ่านเป็นตาราง checklist — **ไม่แทนที่** `Release_Readiness_Checklist.md` (เกณฑ์ก่อนปล่อยยังต้องติ๊กแยกตามนั้น)  
> **Integration checkpoints (ทีละระบบ):** [`Integration_Checkpoints.md`](Integration_Checkpoints.md) · WIP แยก branch `wip/uncommitted-2026-05-16`

## ความคืบหน้าโปรเจกต์โดยประมาณ (%)

> ตัวเลขเป็น **ประมาณการสื่อสารภายในทีม** ไม่ใช่ metric ทางบัญชี — แยกมิติเพื่อลดความเข้าใจผิดจาก “เลขเดียว”

### นิยาม “100%” — ทั้งโปรเจกต์ที่นับ

| เป้า | ความหมายของ 100% |
|------|-------------------|
| **Baseline (เกมหลักใน repo ตอนนี้)** | โค้ด + integration ตามที่ scoped อยู่ในโปรเจกต์นี้ + แผน House Post-v1 — **ไม่รวม** DLC ที่ตัดออกแล้ว (เช่น คู่แต่งงานเดินในบ้าน) |
| **Ship-ready** | `Release_Readiness_Checklist.md` ติ๊กครบ + build / Steam gates ผ่าน |

### มิติย่อย (อัปเดตล่าสุด)

| มิติ | โดยประมาณ | หมายเหตุสั้น ๆ |
|------|------------|----------------|
| ฟีเจอร์หลักในโค้ด + regression (EditMode **307** + PlayMode **40**) | **~88%** | EditMode **305/307** (2 skip); PlayMode **40/40**; farm + ป่า persistence + sleep save ใน `pr-1` แล้ว |
| House / Decoration / Tier / Robin (Post-v1 ตามแผน) | **~90%** | ชุดที่ปิด checklist แล้ว + ขอบเขตห้อง + แถบหมวดร้าน — **ไม่รวม** “คู่แต่งงานในบ้าน” (**ย้ายเป็น DLC** ไม่ใช่ baseline) |
| พร้อมปล่อย (ship-ready ตาม `Release_Readiness_Checklist.md`) | **~30%** | รายการส่วนใหญ่ยัง `[ ]` + build / Steam gates |
| Master Plan v7 (Phase A / art / DLC) | **~45%** | อ้าง `FantasyMerchant_MasterPlan_v7.md` — Phase A / asset / DLC ยังมีช่องงาน |

### เลขรวม “ทั้งโปรเจกต์” (baseline)

| มุมมอง | % จาก baseline | อธิบายสั้น ๆ |
|--------|-----------------|--------------|
| **รวม — เน้น “ของใน repo + regression”** | **~60%** | โค้ดหลัก + EditMode/PlayMode regression; City Defense / Raid siege มีเทสแล้ว — ยังเหลือ polish, combat Play, unified save story |
| **รวม — เน้น “พร้อมปล่อย”** | **~30%** | `Release_Readiness_Checklist.md` §1–8, 10–11 ยังไม่ติ๊ก; §9 automated gate ผ่านแล้ว |

**ถ้าต้องการเลขเดียวตอบคำถาม “คืบหน้ากี่ % แล้ว”:** ใช้ **~60%** ของ **baseline เกมหลัก** — หรือ **~30%** ถ้าถามว่า **ใกล้ปล่อยแค่ไหน**

### อัปเดตล่าสุด (audit เครื่องใหม่ 2026-05-29)

| Platform | Total | Passed | Failed | Skipped | หลักฐาน |
|----------|-------|--------|--------|---------|---------|
| **EditMode (`pr-1` · เครื่องใหม่)** | **814** | **814** | **0** | **0** | `TestResults_C2b.xml` 2026-05-29 · หลัง C-2 |
| **EditMode (C-1 baseline)** | **807** | **807** | **0** | **0** | 2026-05-29 · หลัง C-1 |
| **EditMode (UI Polish baseline)** | 771 | 771 | 0 | 0 | 2026-05-26 |
| **PlayMode (2026-05-29 มิ้ว re-run)** | **44** | **44** | **0** | **0** | Test Runner PlayMode tab |

**Scoped integration EditMode (2026-05-18):** `FarmPlotPersistenceHardeningTests` (5), `WildMushroomPersistenceHardeningTests` (6), `WinterForestPersistenceHardeningTests` (6), `SleepSaveOrderingTests` (6), `ForestSeasonSpawnIntegrationTests` (4), `WildMushroomSaveRoundTripTests` (4), `WinterSpawnSaveRoundTripTests` (4), zone/bootstrap/house tier suites

**PlayMode (2026-05-18):** `CombatPlayModeTests` (4), `EnemyCombatPlayModeTests` (3), `DeathPenaltyPlayModeTests` (4), `SeasonalPlantingPlayModeTests` (18), `SeasonalFungusPlayModeTests` (8), `WildMushroomPlayModeTests` (3)

**City Defense / Raid EditMode:** `CityDefenseSystemTests` (5), `RaidBossSiegeIntegrationTests` (4), `BossRaidManagerTests` (6)

**HUD EditMode:** `GameHUDTests` (3), `PlayerHpHUDTests` (4), `StaminaHUDTests` (4), `RaidAlertUITests` (6)

**Build Settings (19 scenes):** Main, Dungeon, Barn, ForestZone, CityIndoor, ShopInterior_×14 — ดู `ProjectSettings/EditorBuildSettings.asset`

**ฟีเจอร์ย้ายขอบเขต:** “คู่แต่งงานเดินในบ้าน” — **ไม่อยู่ใน baseline / ship scope ปัจจุบัน** — เก็บเป็น **DLC** (checklist รอใน §9 ด้านล่างเมื่อจะทำ DLC รอบนั้น)

---

## คำอธิบายสัญลักษณ์

| สัญลักษณ์ | ความหมาย |
|-----------|-----------|
| ✅ | มี **EditMode tests** ครอบคลุมชัด / หรือมี **manual + tests** บันทึกในแผน House — และชุด `FantasyMerchant.Tests.Editor` รันผ่านได้ (ดูด้านล่าง) |
| 🟡 | มีโค้ดในโปรเจกต์ — **ไม่มี test fixture ตั้งชื่อตรงกับระบบ** หรืออาศัย wiring / integration อย่างเดียว — ควร **Play / manual** ก่อนปล่อย |
| ⏳ | อยู่ใน **Release Readiness** เป็นเกณฑ์ — ในไฟล์ต้นฉบับยังเป็น `[ ]` ไม่ได้บันทึกว่า gate ผ่านแล้ว |
| 🔒 | **Backlog / DLC / Phase ถัดไป** ตาม Master Plan — ไม่ได้สรุปว่า “เสร็จในโค้ด” |

**ชุดอัตโนมัติ:** EditMode **72** fixture files / **307** cases (290 `[Test]` + 17 `[UnityTest]`) · PlayMode **6** fixture files / **40** cases ใน runner (41 attrs ใน source) — รันตาม `Doc/Dev/Release_Readiness_Checklist.md` §9 · **Re-run Run All ก่อน merge** (saved `TestResults-FullEditMode.xml` ยังเป็น 276/276 จากรอบก่อนเพิ่มเทส)

---

## 1) Core / Bootstrap / Scene

| ระบบ / หัวข้อ | สถานะ | หมายเหตุ |
|----------------|--------|----------|
| `GameBootstrapper` + critical singletons | ✅ | `BootstrapRuntimeSafetyTests`, `BootstrapStructureTests` |
| `BootstrapOrphanSystemParentFix` (DDOL reparent หลัง scene load) | ✅ | `BootstrapOrphanSystemParentFixTests` (1) — เรียกซ้ำจาก zone teleport / test hotkey |
| `Main` wiring (รวม `UIManager` reference) | ✅ | `MainSceneWiringTests` |
| `SaveSystem` load/save/tamper path | ✅ | `SaveSystemTests`, `WeatherSaveRoundTripTests`, wild/winter/fungus save suites |
| `SaveSystem` / `GameSaveFile` แก้ไขโดยไม่รีวิว | 🔒 | ตาม `AGENTS.md` — frozen; เพิ่ม field/hook เท่านั้น |
| PlayerPrefs bridges (house / NPC / heart events) | 🟡 | แยก key จาก main save — ทำงาน; ความเสี่ยง desync ตอน Save & Quit |

---

## 2) Economy / ตลาด / เมือง (ตัวเลข)

| ระบบ | สถานะ | Test / หลักฐาน |
|------|--------|------------------|
| `LedgerSystem` (บันทึกรายรับรายจ่าย) | ✅ | `BootstrapStructureTests.LedgerSystem_TracksIncomeAndExpense` |
| `InventorySystem` | ✅ | ใช้ในหลาย suite + `TrashPanelTests` + `SaveSystemTests` ฯลฯ |
| `MarketSystem` | ✅ | `MarketSystemTests` |
| `PriceVolatilitySystem` | ✅ | `PriceVolatilitySystemTests` |
| `ItemSinkSystem` | ✅ | `ItemSinkSystemTests` |
| `CityFinanceSystem` | ✅ | `CityFinanceSystemTests` |
| `CityBuildingSystem` (unlock / upgrade / repair / passive multiplier) | ✅ | `CityBuildingSystemTests` |
| `BuildingPlacementSceneRules` (Main + CityIndoor only) | ✅ | `BuildingPlacementSceneRulesTests` (3) — `BuildingPlacementRuntimeResolver` + UI click guard ใน `BuildingPlacementMode` |
| `PassiveIncomeSystem` (runtime loop แยกจาก multiplier ใน city tests) | 🟡 | ถูกอ้างถึงผ่าน city/building tests — **ไม่มี** `PassiveIncomeSystemTests.cs` ชื่อตรง |
| `DelinquencySystem` | ✅ | `DelinquencySystemTests` |

---

## 3) เวลา / รอบวัน / สิ่งแวดล้อม

| ระบบ | สถานะ | หมายเหตุ |
|------|--------|----------|
| `DailyCycleSystem` | ✅ | `CityFinanceSystemTests`, `FarmLifecycleTests`, `EnvironmentSystemsTests` |
| `TimeSystem` | 🟡 | ปรากฏใน `BossRaidManagerTests`, `BootstrapRuntimeSafetyTests` — **ไม่มี** suite ชื่อ `TimeSystemTests` |
| `SeasonSystem` / `WeatherSystem` | ✅ | `SeasonSystemTests`, `SeasonEndWarningTests`, `WeatherSeasonRollResolverTests`, `WeatherSaveRoundTripTests`; manual Save & Quit + sleep cycle ผ่าน (2026-05-17) |
| `WeatherSaveBridge` + `currentWeather` ในเซฟ | ✅ | โหลดไม่ re-roll อากาศ; legacy `-1` re-roll ครั้งเดียว |
| **Sleep save ordering** | ✅ | `SleepSaveOrderingGuard` + `SleepMainSaveInvoker` — AdvanceDay → SaveGame ครั้งเดียว; `SleepSaveOrderingTests` (6) |
| Multi-scene zones (Forest / CityIndoor / ShopInterior) | ✅ | **15** EditMode (`MultiSceneZoneIntegrationTests` 6 + `ZoneNavContextTests` 3 + `ShopInteriorSystemTests` 6); `ZoneSceneTeleport` + `ZoneTransitionRuntimeGuard`; **19** scenes ใน build — [`MultiSceneZoneLayout.md`](MultiSceneZoneLayout.md) |
| **ForestZone seasonal spawns** | ✅ | ฤดูฝน → `WildMushroomSpawnCoordinator`; ฤดูหนาว → `WinterForestSpawnCoordinator`; `DailyCycleEnvironmentResolver`; spawn วัน 1/4/7 ของฤดู; catch-up เข้า ForestZone; `ForestSeasonSpawnIntegrationTests` (4) + manual วัน 41/81 ผ่าน (2026-05-18) |
| `WildMushroom` / `WinterForest` world save | ✅ | `WildMushroomPersistenceBridge` + `wildMushroomLastSpawnDay`; `WinterForestPersistenceBridge` + `winterForestLastSpawnDay`; **same-day reroll prevention** (`TryBeginSpawnBatch` / `winterForestLastSpawnDay`); dedupe + catch-up guard |
| **Winter forest persistence hardening** | ✅ | commit **`ce2fa12`** · EditMode `WinterForestPersistenceHardeningTests` (6) + `WinterSpawnSaveRoundTripTests` (4) · manual วัน 81: spawn → เก็บบางชิ้น → Save & Quit คงตำแหน่ง/ไม่ชุดใหม่ → นอน → ตาย dungeon กลับบ้าน ผ่าน (2026-05-18) |
| **Winter persistence — integration checkpoints** | ✅ | 1 spawn day guard · 2 collected/despawn ใน snapshot · 3 sleep/save continuity · 4 season spawn integrity · 5 multi-scene catch-up · 6 EditMode 19/19 filter · 7 manual smoke ผ่าน |

---

## 4) ฟาร์ม / stamina ตาราง

| ระบบ | สถานะ | หมายเหตุ |
|------|--------|----------|
| วงจรฟาร์ม + stamina จาก CSV | ✅ | `FarmLifecycleTests`, `StaminaCostTableTests` — **807/807 regression ผ่าน 2026-05-29** |
| **Seasonal farm plot persistence (FP001)** | ✅ | `c5129ef` · `747c9a2` — `FarmPlotPersistenceHardeningTests` Passed |
| **Farm plot — integration checkpoints** | ✅ | manual ผ่าน 2026-05-18 |
| **🆕 Farm Tools + Gather + Free-form Tilling (2026-05-29)** | ✅ | **FT-VERIFY OFFICIAL CLOSE** — EM 801/801 · PM 44/44 |
| **🆕 C-2 Water/Harvest — รดน้ำ→เก็บบน free-form tile (2026-05-29)** | ✅ | **C-2 OFFICIAL CLOSE** — EM 814/814 · PM 44/44 · equip WateringCan |
| **World Farm Loop (FT-VERIFY→C-1→C-2)** | ✅ | ขุด→ปลูก→รด→เก็บ บน `WorldFarmTile` |
| ↳ Tool equip (RMB/ช่อง Tool) | ✅ | `ActiveFarmToolStore`, `FarmToolEquipRules`, `FarmToolEquipRulesTests` · manual ผ่าน |
| ↳ Gather nodes §B B-2/4/5 | ✅ partial | FT-2 29/05 + **§B OFFICIAL re-verify 30/05** มิ้ว |
| ↳ Free-form tilling §B B-6 | ✅ partial | FT-VERIFY 29/05 + **§B OFFICIAL re-verify 30/05** มิ้ว |
| ↳ FP001 ออกจาก Building Shop | ✅ | manual ผ่าน |
| ↳ Durability ใน item detail | ✅ | manual ผ่าน |
| `FarmSystem` / `FarmTile` / plot UI ทั้งหมดใน Play | 🟡 | logic หลักมีเทสต์ — edge case / UI ควร manual |
| **Stamina หมด → กลับบ้าน + sleep** | ✅ | `StaminaDepletionHandler` — prompt แล้ว warp `Main` + `SleepSequence.Begin()` (ไม่ใช่ HP) |
| **HP หมด → panel + กลับบ้าน + ค่ารักษา** | ✅ | `DeathPenaltyHandler` + `DeathPenaltyPanel` — freeze input, confirm, หักทอง 5% (cap 50), warp `Main` + `HouseSpawn`/`House`, heal ~35% max HP; **ไม่** sleep / game over; manual dungeon ผ่าน (2026-05-18) |
| **HP death — integration checkpoints** | ✅ | 1 trigger (`PlayerStats`) · 2 panel · 3 warp home · 4 penalty+heal · 5 dungeon/forest/main (manual) · 6 `DeathPenaltyPlayModeTests` 4/4 · 7 EditMode regression 305+2 skip |
| **กด F กินอาหาร** (`PlayerStats`) | 🟡 | HP (+ stamina ถ้า ItemDB มี bonus); **ทุก zone**; Orange/Bread ไม่มีใน `ItemDB.json` → fallback heal **+20 HP** — **ไม่มี** food tests |

---

## 5) Dungeon / Combat / Raid / Boss Heart

| ระบบ | สถานะ | ความสมบูรณ์โดยประมาณ | หมายเหตุ |
|------|--------|----------------------|----------|
| `DungeonSystem` (รางวัล clear) | ✅ | — | `DungeonSystemTests` |
| **Dungeon floor layouts 1–10** (ASCII · warp · walk · connectivity) | ✅ | — | §Dg8–§Dg13 **OFFICIAL CLOSE** (มิ้ว 2026-05-21 · **391/391** · **44/44**) — `PHASE_Dungeon_Integration_Checkpoints.md` |
| **City Defense** (`CityDefenseSystem` siege/repair + building-tier multiplier) | ✅ | **~65%** | `CityDefenseSystemTests` (5); defense จาก **อาคารเมือง tier** — **Hero `assignedToCityDefense` = UI/Data only** (`HeroSystemsTests` assign flag เท่านั้น ไม่มีผล combat) |
| **Raid integration** (boss siege → ruin → manager fail/clear) | ✅ | **~70%** | `RaidBossSiegeIntegrationTests` (4), `BossRaidManagerTests` (6), `BossRaidTimerTests`, `RaidPersistenceTests`, `RaidAlertUITests` (6); save กลาง raid = abort on load (Option B) |
| `BossRaidManager` (schedule / warning / gold / fail) | ✅ | — | รวมในแถว Raid integration ด้านบน |
| `BossHeartManager` / ตารางหัวใจ | ✅ | — | `BossHeartSystemTests` |
| **Combat PlayMode** (`PlayerCombat` overlap/stamina + enemy→player damage) | ✅ | **~60%** | `CombatPlayModeTests` (4), `EnemyCombatPlayModeTests` (3); `CombatRuntimeSafetyTests` 2 skip ใน EditMode → ครอบคลุมใน PlayMode |
| `PlayerCombat` / `MonsterSpawner` **ใน Dungeon scene จริง** | ✅ | — | §Dg1–§Dg13 manual ผ่าน (มิ้ว 2026-05-21 · Forest→Dungeon→ชั้น 1–10) |
| Raid warning → active → clear **ใน Play ครบ scene** | 🟡 | — | EditMode ครอบ logic หลักแล้ว — manual / Play smoke ยัง ⏳ Release §3–5, §10 |

---

## 6) Hero / Roster

| ระบบ | สถานะ | หมายเหตุ |
|------|--------|----------|
| `HeroRosterSystem` / switch / city defense assign | ✅ | `HeroSystemsTests` — **city defense assign = UI/Data only** (ไม่ลด siege damage / ไม่เข้า `GetDefenseMultiplier`) |
| `HeroGradeExchangeSystem` / `HeroRosterManager` ละเอียดทุกเส้นทาง | 🟡 | บาง path อาจไม่ครอบคลุม — manual ตามความเสี่ยง |

---

## 7) NPC / บทสนทนา / ความสัมพันธ์

| ระบบ | สถานะ | หมายเหตุ |
|------|--------|----------|
| `DialogueCatalog` / dialogue flow ที่ทดสอบได้แยก | ✅ | `DialogueSystemTests` |
| `NPCRelationshipSystem` | ✅ | `NPCRelationshipSystemTests` |
| `KappaSpawnSystem` / `KappaNpc` / `KappaBuffSystem` (A6) | ✅ | Assembly **245/247**; Kappa suites **19/19**; Manual Play **5/5** — [`KappaSystem_Implementation_Checklist.md`](../Documentation/KappaSystem_Implementation_Checklist.md) |
| NPC อื่น (`MarriageSystem`, loan ape) ใน Play ครบทุกเคส | 🟡 | มีโค้ด — manual ตามความเสี่ยง |

---

## 8) UI (ทั่วไป)

| ระบบ | สถานะ | หมายเหตุ |
|------|--------|----------|
| `UIManager` ใน Main scene | ✅ | `MainSceneWiringTests` (มี assertion เกี่ยวกับ UIManager) |
| `SeasonWeatherHUD` (runtime auto-spawn) | ✅ | manual หลัง load/sleep ผ่าน; ไม่มี EditMode fixture ชื่อตรง |
| **`GameHUD` (legacy)** | ✅ | **ปิดตัวเอง** (`disableLegacyHudRoot = true` → inactive ใน `Awake`); **ไม่มีใน `Main.unity`** — `GameHUDTests` (3) |
| **`PlayerHpHUD` + `StaminaHUD` (ใช้งานจริงใน Main)** | ✅ | HP/Stamina bars ใน Main scene — `PlayerHpHUDTests` (4), `StaminaHUDTests` (4) |
| `RaidAlertUI` | ✅ | `RaidAlertUITests` (6); Release §7 signature HUD ยัง ⏳ manual |
| `GameHUD` gold/time/day lines (ถ้าเปิด legacy) | 🟡 | โค้ดมีแต่ legacy ปิด — ไม่ใช่ HUD หลักในเกม |
| `TrashPanel` | ✅ | `TrashPanelTests` |
| `UiEventSystemEnsure` (สร้าง EventSystem หลัง scene load) | ✅ | `UiEventSystemEnsureTests` (1) — `AfterSceneLoad` hook; `InventoryPanel` เรียกซ้ำเมื่อเปิด (commit แยก) |

---

## 9) บ้าน / แต่งบ้าน / Robin (House Decoration + Post-v1)

| หัวข้อ | สถานะ | หมายเหตุ |
|--------|--------|----------|
| House Decoration v1 (virtual inventory, placement) | ✅ | `HouseDecorationSystemTests` + แผนใน `HouseDecoration_ImplementationPlan.md` |
| Phase 2A–2E (tier 3 ระดับ, save แยก key, upgrade ทอง, migration, layout) | ✅ | `HouseTierSystemTests` + manual checklist ในแผน |
| ขอบเขตห้อง / tier label ใน interior | ✅ | manual ผ่าน (บันทึกในแชทก่อนหน้า) — **ไม่มี** visual regression test |
| Robin — แถบหมวดหมู่ (scroll + mask) | ✅ | manual checklist ใน `HouseDecoration_ImplementationPlan.md` § Integration Robin |
| `DecorationShopPanel` logic ทั้งแผง (ทุกปุ่ม) | 🟡 | **ไม่มี** `DecorationShopPanelTests.cs` — พึ่ง manual |
| **คู่แต่งงานในบ้าน** (NPC เดินเล่นใน procedural interior แบบ cosmetic) | 🔒 | **DLC / backlog** — ไม่ทำใน baseline; ยังไม่มีในโค้ด; เมื่อทำ DLC ใช้ checklist §9 ด้านล่าง |

### Integration checkpoints (DLC / backlog) — Marriage × House interior

ใช้เมื่อเริ่ม **DLC หรือรอบงานแยก** ตามสเปค “แค่เดินไปมาในบ้าน ไม่ทำหน้าที่อื่น” — **ไม่ใช่ scope เกมหลักปัจจุบัน**

1. **เข้าบ้าน:** ถ้า `MarriageSystem.GetMarriedNpcId()` มีค่า → สร้างตัวแทน spouse ภายใต้ `HouseInterior_Runtime` (หรือระบบใหม่ในไฟล์แยก) พร้อม teardown เมื่อ `ExitHouse`  
2. **ขอบเขต:** เดินเฉพาะใน bounds เดียวกับ tier ปัจจุบัน (อ้าง `HouseLayoutResolver` / placement bounds) — ไม่บังคับ interact  
3. **ออกบ้าน / rebuild tier:** ลบหรือ respawn spouse ให้ไม่ค้าง / ไม่ duplicate  
4. **เซฟ:** ถ้าเป็น cosmetic อย่างเดียว — ไม่บันทึกตำแหน่ง NPC ใน save หลัก (ลด coupling กับ `SaveSystem`)  
5. **Regression:** แต่งงานแล้ว + ยังไม่แต่ง + เข้า–ออกบ้าน + sleep + `HouseTierSystem` — Play smoke + EditMode ชุดเดิมผ่าน  

**Stop:** หลัง checklist ครบในรอบ DLC + อัปเดตแถวตารางด้านบนเป็น ✅ หรือ 🟡 พร้อมหลักฐาน

---

## 10) เกณฑ์ก่อนปล่อย (Production / Steam-ready)

| หัวข้อ | สถานะ | อ้างอิง |
|--------|--------|---------|
| Console สะอาดหลัง startup + 1 วันในเกม | ✅ | Stage B B-MAN-6 มิ้ว 2026-05-19 — `Release_Readiness_Checklist.md` §10 |
| Loop `Main` ↔ `Dungeon` | ✅ | Stage B B-MAN-2 มิ้ว 2026-05-19 — §10 |
| Validate Build Gate / Steam-ready build | ✅ | §11 มิ้ว 2026-05-20 · **re-verify 2026-05-22** — `Logs/release-validate-gate.log` · `Builds/macOS/FantasyMerchant.app` |
| Release hygiene (R-A/B) | ✅ | `RELEASE_Integration_Checkpoints.md` — **514+44** post Phase 4 |
| Player build smoke (R-C) | ⏳ | มิ้ว — เปิด `.app` ไม่ใช่ Editor |
| รายการ §1–§8 ใน Release checklist | ⏳ | บางแถวยัง `[ ]` ในไฟล์ต้นฉบับ — regression ผ่านแล้ว |

---

## 11) Master Plan (v7) — ขอบเขตเกม vs implementation

| หัวข้อ | สถานะ | หมายเหตุ |
|--------|--------|----------|
| Core loop / Step 0–10 ตามเอกสาร | 🔒 / 🟡 | อ่าน `FantasyMerchant_MasterPlan_v7.md` — Phase A features, Art/Sound ยังเป็น ⏳/รอ asset |
| DLC / ฟีเจอร์ Part 5 | 🔒 | ไม่ได้สรุปใน repo นี้ว่า implement ครบ — **รวม “คู่แต่งงานเดินในบ้าน” ตามการตัดสินใจล่าสุด** |

---

## 12) Scoped integration commits (2026-05-18) — ใน `pr-1` แล้ว

| Commit (สรุป) | ระบบ | Tests หลัก |
|---------------|------|------------|
| HP death penalty | `DeathPenaltyHandler`, `DeathPenaltyPanel` | `DeathPenaltyPlayModeTests` (4) |
| Bootstrap orphan fix | `BootstrapOrphanSystemParentFix` | (1) |
| Building placement zones | `BuildingPlacementSceneRules`, `CityNavContext` | (3) |
| UI EventSystem | `UiEventSystemEnsure` | (1) |
| Season / weather save | `WeatherSaveBridge`, `WeatherSeasonRollResolver`, 3-season `SeasonSystem` | Season/weather EditMode suites |
| House tier 1–3 | `HouseTierSystem`, layout JSON, Robin expansion UI | `HouseTierSystemTests` (7) |
| Multi-scene zones | Forest/CityIndoor/ShopInterior×14, nav contexts, teleports | **15** zone EditMode tests |
| Zone teleport hotfix | `ApplyToPlayer(GameObject, Vector3)` | รวมใน `MultiSceneZoneIntegrationTests` |
| Sleep save ordering | `SleepSaveOrderingGuard`, `SleepMainSaveInvoker` | `SleepSaveOrderingTests` (6) |
| ForestZone seasonal spawns | `DailyCycleEnvironmentResolver`, coordinators catch-up | `ForestSeasonSpawnIntegrationTests` (4) + manual ฤดูฝน/หนาว |
| Wild mushroom persistence | `WildMushroomPersistenceBridge`, `wildMushroomLastSpawnDay` | `WildMushroomPersistenceHardeningTests` (6) + manual partial collect/save/reload |
| Winter forest persistence (`ce2fa12`) | `WinterForestPersistenceBridge`, `winterForestLastSpawnDay`, same-day spawn skip | `WinterForestPersistenceHardeningTests` (6) + `WinterSpawnSaveRoundTripTests` (4) + manual วัน 81 |
| Seasonal farm plot persistence (`c5129ef`, `747c9a2`) | `FarmPlotPersistenceBridge`, runtime snapshot registry, `DungeonGate` cache | `FarmPlotPersistenceHardeningTests` (5) + manual ครบรวม death→home |

**WIP แยก branch แล้ว (2026-05-16):** `wip/uncommitted-2026-05-16` @ `2131f04` — farm/combat/NPC/UI + seasonal economy; merge ทีละระบบจาก checkpoint §WIP

---

## สรุปสั้น ๆ สำหรับทีม

- **ความคืบหน้ารวม baseline:** **~68%** (repo + regression 807/807 · farm C-1 ปิด) · **~30%** (ship-ready)
- **อัตโนมัติ:** EditMode **814/814** (2026-05-29) · PlayMode **44/44** (2026-05-29)
- **`pr-1` working tree:** สะอาด (WIP ย้ายไป `wip/uncommitted-2026-05-16`) — รัน checkpoint ตาม `Integration_Checkpoints.md`
- **Seasonal farm plot persistence (`c5129ef`, `747c9a2`):** ปลูก/รด/เก็บ/นอน/Save & Quit ผ่าน · ตาย dungeon → กลับบ้าน **แปลงผักไม่หาย** — manual re-verify ผ่าน
- **เห็ดป่า persistence:** เก็บบางดอก · ที่เหลือคงหลัง Save & Quit · ไม่ reroll ชุดใหม่วันเดียวกัน — manual ผ่าน
- **Winter forest persistence (`ce2fa12`):** เก็บบางชิ้น · ที่เหลือคงตำแหน่งหลัง Save & Quit · `[WinterForest] Spawn skipped` ไม่ reroll วันเดียวกัน · sleep save ปกติ · ตาย dungeon → panel → กลับบ้าน — manual ผ่าน
- **ForestZone:** ฤดูฝนวัน 41 · ฤดูหนาววัน 81 — spawn/collect/นอน ผ่าน
- **HP death:** panel + penalty + warp home — `DeathPenaltyPlayModeTests` (4) + manual dungeon ผ่าน
- **Combat PlayMode:** overlap + stamina + enemy attack มีเทสแล้ว — EditMode 2 skip ครอบคลุมใน PlayMode
- **City Defense / Raid:** EditMode siege + ruin + clear/fail/gold ครอบแล้ว — Hero city defense ยังเป็น data/UI เท่านั้น
- **HUD:** `GameHUD` = legacy (ปิด) · `PlayerHpHUD` + `StaminaHUD` = ใช้งานจริงใน Main
- **Manual ผ่านแล้ว (season/farm scope):** Save & Quit ฤดู/อากาศ/วัน; sleep ไม่ข้ามฤดูก่อนครบรอบ; ForestZone เห็ดคงอยู่หลังโหลด — ดู [`SeasonFarmCraft_Implementation_Checklist.md`](../Documentation/SeasonFarmCraft_Implementation_Checklist.md)
- **Multi-scene:** commit แล้ว — manual smoke Main↔Forest↔City↔Shop แนะนำก่อน release
- **ยังต้องคนเล่น:** shop interior ทุก archetype (14), Release §1–8 / §10–11
- **บ้าน + Robin tier:** ผ่านชุดที่บันทึก (manual + tier/deco tests)
- **แต่งงาน × บ้าน (เดินในบ้าน):** **DLC** — ดู §9 checklist “DLC / backlog”

เมื่อมีการ merge / release รอบใหม่ ให้ **อัปเดตวันที่บรรทัดบน** และติ๊กยืนยันใน `Release_Readiness_Checklist.md` แยกตามจริง
