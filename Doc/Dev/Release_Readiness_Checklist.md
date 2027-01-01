# Fantasy Merchant - Release Readiness Checklist

> [22 ธันวาคม 2026 · เศรษฐกิจ หนี้ ความทนรายฮีโร่และฉาก Dungeon จริง](Weather_Economy_Handoff_2026-12-21.md) · integration/home-mac-2026-12-21 · Mac ผ่าน 2,196 กรณีรวม Explicit · รวมเข้า `main` แล้วที่ `40e6d50` · Windows รอเครื่องบ้าน · ตัวเลขเก่าเป็นประวัติ

> **21 ธันวาคม 2026 เวลา 21:21 น. ไทย** [บันทึกงานและรายการตรวจหลังรวม 19 หมวด](Weather_Economy_Handoff_2026-12-21.md) · feature/v9-weather-synergy · Mac ผ่าน EditMode 2,028/2,028 และ PlayMode 71/71 ปรับชั้น 1–10, WT002 และฟาร์ม จำลอง 120 × 120 วัน ยังรอตรวจ Windows และงานที่บ้าน ผลรอบก่อนด้านล่างเป็นประวัติ

> **21 ธ.ค. 2026 · feature/v9-synergy** ดู [กฎทั้ง 10 คู่และวิธีทดสอบต่อ](Synergy_V9_Handoff.md) สำหรับสาขานี้ 75966b0 ผ่าน Synergy 39/39 และ PlayMode 70/70 · EditMode 1851/1852 ติดเคส PlayerPrefs บน Mac ที่ล้มเหลวบน main เดิมด้วย ข้อมูล SY007 และ Crit ด้านล่างเป็นประวัติก่อนปรับ SY005 เป็นรายได้ห้องทดลอง และ SY009 เป็น ATK

Use this checklist before tagging a production build.

**See also:** [`Project_Systems_Status.md`](Project_Systems_Status.md) — สรุปสถานะระบบในโปรเจกต์แบบอ่านง่าย (สแนปช็อต; **ไม่แทนที่**รายการติ๊กด้านล่าง)

## Verification snapshot (2027-01-01) — ล่าสุด

| Gate | สถานะ | หมายเหตุ |
|------|--------|----------|
| EditMode regression | ✅ | **3,089 ผ่าน · 0 ไม่ผ่าน · 2 ข้าม** (จำลองเศรษฐกิจ เรียกโดยชื่อแยกในแถวล่าง) |
| PlayMode regression | ✅ | **499/499 ผ่าน** ตัวพาฮีโร่ออกจากกำแพงทำงานในทุกเทสแล้ว |
| §16.3 Simulation 7/30/90 วัน | ✅ | เรียกโดยชื่อ 2/2 · 288 รอบ ไม่มีรอบไหนเงินติดลบ · ตัวเลขตรงกับ 30 ธันวาคม 2026 ทุกบรรทัด |
| ดันเจี้ยนชั้น 7–10 | ✅ | เรียกโดยชื่อ 1/1 |
| ปิดเกมเปิดใหม่ และกู้ข้อมูล | ✅ | เข้าออก Play mode จริง 16 ข้อ ข้อมูลข้างเซฟ 15 ข้อ และเซฟแล้วเปิดใหม่ใน 29 ที่ |
| บ้านทุกหลังของ Pawprint Harbor | ✅ | เดินเข้าออกครบ 28 ประตูในเกมที่เปิดตามปกติ |
| เดินด้วยตัวฮีโร่จริงในเมืองใหม่ | ✅ | ถึงทุกคน ทุกประตู และทุกของใน Plumhollow, Pearlmere และ Pawprint Harbor รวมสะพาน 13 แห่ง |
| Build Windows | ✅ | 25 ฉาก จากสำเนาเทส · เล่นต่อในตัวที่ Build เจ็ดรอบด้วยปุ่มจริง ปิดแบบ Save & Quit กดกากบาท และตัดกลางคัน กลับมาถูกต้องทุกรอบ |
| Build macOS | ☐ | รอบนี้ไม่ได้ทำ |
| เตือนก่อนเกมใหม่แทนที่เกมเก่า | ✅ | เปิดปิดเกมจริงห้ารอบ คลิกจริง ครบสิบภาษา |
| อีกเจ็ดเรื่องที่เจ้าของอนุมัติ | 🟡 | ทำทีละข้อตามลำดับ สถานะอยู่ใน [Eight_Decisions.md](Final_Audit_2027-01/Eight_Decisions.md) |

รายละเอียด ความเสี่ยง และเรื่องที่รอเจ้าของ อยู่ใน [Final_Audit_2027-01](Final_Audit_2027-01/README.md)

---

## Verification snapshot (2026-12-04) — ประวัติ

| Gate | สถานะ | หมายเหตุ |
|------|--------|----------|
| EditMode regression | ✅ | **1600/1600 passed** — owner รัน Test Runner เอง (2026-12-04) |
| PlayMode regression | ✅ | **50/50 passed** — owner รัน Test Runner เอง (2026-12-04) |
| `main` | ✅ | `11744b3` · push ขึ้น GitHub แล้ว |
| Zone transition persistence | ✅ | DUN-VIT-1 · BARN-VIT-1 · FARM-TILE-PERSIST-1 — owner เทสในเกมครบ + ยืนยันจากไฟล์เซฟ |

> ยังไม่ได้ทำรอบนี้: **§16.3 Simulation 7/30/90 วัน** (เกณฑ์รายได้ต่อวัน) · Hero City Defense ยังไม่มีผลต่อการรบ · passive income §9.2 multipliers · `saveRevision` + backups · จุดเสี่ยง `WorldFarmTileSaveBridge.ReplaceRuntimeTiles` (owner เลือกพักไว้ก่อน)

---

## Verification snapshot (2026-05-22) — ประวัติ · ไม่แทนที่ ship gates

| Gate | สถานะ | หมายเหตุ |
|------|--------|----------|
| EditMode regression | ✅ | **514/514 passed** — `Logs/release-editmode-all.xml` (2026-05-22 · agent CLI หลัง Phase 4) |
| PlayMode regression | ✅ | **44/44 passed** — `Logs/release-playmode-all.xml` (2026-05-22) |
| Phase 4 Utilities §U1–§U7 | ✅ | `PHASE4_Integration_Checkpoints.md` — **OFFICIAL CLOSE** 2026-05-22 |
| Release hygiene R-A/B | ✅ | `RELEASE_Integration_Checkpoints.md` — regression + Validate Gate |
| Release hygiene R-C macOS build | ✅ auto · ☐ manual | `Builds/macOS/FantasyMerchant.app` · `Logs/release-macos-build.log` |
| Phase 3 Economy + Loan | ✅ | `PHASE3_Integration_Checkpoints.md` — **OFFICIAL CLOSE** §P3.1–P3.4 |
| Post-P3 parallel tracks | ✅ | `POST_PHASE3_Parallel_Integration_Checkpoints.md` — **OFFICIAL CLOSE** A · B · C (มิ้ว 2026-05-22) |
| HP death penalty (return home) | ✅ | `DeathPenaltyHandler` + `DeathPenaltyPlayModeTests` (4); manual dungeon confirm ผ่าน (2026-05-18) |
| Bootstrap / building / UI scene hooks | ✅ | `BootstrapOrphanSystemParentFixTests`, `BuildingPlacementSceneRulesTests` (3), `UiEventSystemEnsureTests` (1) |
| Sleep save ordering | ✅ | `SleepSaveOrderingTests` (6) — AdvanceDay ก่อน main save; กัน duplicate `SaveGame` |
| Multi-scene zones (Forest / CityIndoor / shops) | ✅ | **15** EditMode zone tests; **19** scenes ใน build — `MultiSceneZoneLayout.md` |
| City Defense / Raid EditMode | ✅ | `CityDefenseSystemTests` (5), `RaidBossSiegeIntegrationTests` (4), `BossRaidManagerTests` (6) — ไม่แตะ gameplay code |
| Combat PlayMode | ✅ | `CombatPlayModeTests` (4), `EnemyCombatPlayModeTests` (3) — ครอบคลุม `CombatRuntimeSafetyTests` 2 skip (Physics2D / stamina hit) |
| ForestZone seasonal spawns | ✅ | `ForestSeasonSpawnIntegrationTests` (4); manual ฤดูฝน วัน 41 + ฤดูหนาว วัน 81 (2026-05-18) |
| Wild mushroom persistence | ✅ | `WildMushroomPersistenceHardeningTests` (6); manual วัน 41: เก็บ 1/4 → save 3 → reload 3 · `Spawn skipped` ไม่ชุดใหม่ (2026-05-18) |
| Winter forest persistence | ✅ | commit `ce2fa12` · `WinterForestPersistenceHardeningTests` (6) + `WinterSpawnSaveRoundTripTests` (4); `winterForestLastSpawnDay` + same-day spawn skip; manual วัน 81 ผ่าน (2026-05-18) |
| Seasonal farm plot persistence | ✅ | `c5129ef` + `747c9a2` (death→home แปลงไม่หาย) · `FarmPlotPersistenceHardeningTests` (5); manual ครบ (2026-05-18) |
| Season / weather / mushroom manual | ✅ | บันทึกใน [`SeasonFarmCraft_Implementation_Checklist.md`](../Documentation/SeasonFarmCraft_Implementation_Checklist.md) release smoke |
| §1–8, §10 ด้านล่าง | ✅ | Post–P3 Track **C** + Phase 4 regression **514+44** (2026-05-22) |
| **§11 Steam-ready** | ✅ | **OFFICIAL CLOSE มิ้ว 2026-05-20** · **re-verify macOS build 2026-05-22** — `Logs/release-macos-build.log` · Win = มิ้ว rebuild ถ้าต้องการ depot |
| **Stage A (pr-1) — OFFICIAL CLOSE** | ✅ | EditMode **186/186** · PlayMode **4/4** · gate **47/47** · manual มิ้ว 2026-05-19 |
| **Stage B (pr-1) — automated** | ✅ | B-AUTO-1…8 — ยัง PASSED ใน Run All **191/191** (มิ้ว หลัง Stage C; ณ ปิด Stage B = **186/186**) |
| **Stage B (pr-1) — manual + official close** | ✅ | B-MAN-1…6 long-session + Main Save & Quit position — มิ้ว 2026-05-19 |
| **Stage C (pr-1) — OFFICIAL CLOSE** | ✅ | Kappa spawn scene gate (feature round) · `KappaSpawnSceneGateTests` **5/5** · EditMode **191/191** (มิ้ว Test Runner 2026-05-19) — `Integration_Checkpoints.md` |
| **Stage C (pr-1) — Combat PlayMode OFFICIAL CLOSE** | ✅ | `CombatPlayModeTests` **4/4** · `EnemyCombatPlayModeTests` **3/3** · PlayMode **11/11** · EditMode **191/191** (มิ้ว Test Runner 2026-05-19) — tests only, no runtime edits |
| **Stage C (pr-1) — City Defense siege PlayMode OFFICIAL CLOSE** | ✅ | `RaidBossSiegePlayModeTests` **4/4** · PlayMode **15/15** · EditMode **191/191** (มิ้ว Test Runner 2026-05-19) — tests only, no runtime edits |
| **Stage C (pr-1) — Seasonal PlayMode + economy OFFICIAL CLOSE** | ✅ | PlayMode **29/29** seasonal · EditMode **7/7** economy · full **44/44** · **198/198** (มิ้ว Test Runner 2026-05-19) |
| **Stage C (pr-1) — HUD tests OFFICIAL CLOSE** | ✅ | `PlayerHpHUDTests` **4/4** · `StaminaHUDTests` **4/4** · `GameHUDTests` **3/3** · `RaidAlertUITests` **6/6** · EditMode **215/215** · PlayMode **44/44** (มิ้ว Test Runner 2026-05-19) |
| **Day/Night ①** `GameClock` + HUD | ✅ | `DayNightTests` **5/5** · EditMode **220/220** · PlayMode **44/44** · มิ้ว Play: เวลาเดิน + ช่วงวันบน HUD **ผ่าน** (2026-05-19) |
| **Day/Night ②** โคม + Night Market | ✅ | มิ้ว Play: โคม 20:30 · ตลาด 21:30 (2026-05-20) |
| **Day/Night ③** แสง + Dungeon มืด + HUD | ✅ | มิ้ว Play: พื้นหลังไล่สี · Dungeon มืด · HUD ใน Dungeon (2026-05-20) |
| **Day/Night ④** Farm × night | ✅ | `FarmDayNightGrowthMultiplierTests` **3/3** · night growth **0.6×** (2026-05-20) |
| **Day/Night ⑧** Forest spawn × night | ✅ | `ForestDayNightSpawnMultiplierTests` **2/2** · manual spawn ป่า **×1.3** กลางคืน — มิ้ว **2026-05-20** |
| **Day/Night ⑨** Dungeon + Night events | ✅ | `DungeonDayNightCombatMultiplierTests` **2/2** · dungeon กลางคืน · Blood Moon · night event 20:00 — มิ้ว **2026-05-20** |
| **Day/Night ①–⑨** official close | ✅ | ครบ manual + EditMode **259/259** · PlayMode **44/44** — `Integration_Checkpoints.md` Day/Night block |
| **§G-fix** House door E (interior warp) | ✅ | `HouseInterior*` tests · manual G-fix.1–4 + Forest/Dungeon/Sleep/Save smoke — มิ้ว **2026-05-20** (`Integration_Checkpoints.md` §G-fix) |
| **§10 Final production (runtime)** | ✅ | Stage B official close — มิ้ว 2026-05-19 (`Integration_Checkpoints.md`) |

**Manual ที่ผ่านแล้ว (scope ฤดู/ฟาร์ม — ไม่ใช่ ship gate ทั้งเกม):** Save & Quit คงฤดู/อากาศ/วัน · sleep ไม่ข้ามฤดูก่อนครบรอบ · ForestZone spawn/collect วัน 41/81 · เห็ดเก็บแล้วไม่กลับ ที่เหลือคงหลัง reload · นอนแล้ว clear ฤดูที่ไม่ตรง (Rainy↔Winter)

**Winter persistence manual smoke (`ce2fa12` — ผ่าน 2026-05-18):**

- [x] Shift+W → winter day 81 → เข้า ForestZone → winter resources spawn
- [x] เก็บบางชิ้น (เช่น Winter Mushroom) — ชิ้นที่เก็บหาย
- [x] Save & Quit → reload — ชิ้นที่เก็บไม่กลับ · ชิ้นที่เหลือคงตำแหน่งเดิม (ไม่ reroll ชุดใหม่)
- [x] นอน (sleep save) — ไม่ duplicate spawn วันเดียวกัน (`Spawn skipped` ใน console เมื่อเหมาะสม)
- [x] ตายใน dungeon → death panel → Return Home — winter state ไม่เพี้ยน

**Stage A manual smoke (`pr-1` — ผ่าน 2026-05-19, มิ้ว):**

- [x] Boot / Main ↔ City ↔ Shop / House / Farm / Forest / Death — ตาม operator checklist (ไม่มี HUD/player/manager ซ้อน · Console ไม่แดง)
- [x] **§G-fix (2026-05-20):** Main ประตูบ้าน **E** → interior + เตียง Sleep · EXIT/re-enter · Forest→Main ประตู · เห็ดฤดูฝน/หนาว · Dungeon · Save&Quit เวลา
- [x] โซนวางอาคาร: แปลงผัก **Main** เท่านั้น · อาคารพาณิชย์ **CityIndoor** เท่านั้น
- [x] Save & Quit ×3: ทองคง · ฮีโร่อยู่ตำแหน่งเดิม (`PlayerPositionSaveBridge` + `PlayerPositionMainLateApplyBridge` บน Main · **§C-5b** Barn interior 2026-05-30)
- [x] PlayMode regression: `DeathPenaltyPlayModeTests` **4/4** (หลัง `PlayModeTestRuntimeGuard`)

**Farm plot persistence manual smoke (`c5129ef` + `747c9a2` — ผ่าน 2026-05-18):**

- [x] ซื้อเมล็ด → ปลูก FP001 → รดน้ำ → เติมบัวที่ well
- [x] นอน (sleep) — วันไม่กระโดด · ผักโตตามรอบ (Growing Day 1/2 → Ready)
- [x] เก็บเกี่ยว (Cucumber ฯลฯ) — แปลงว่างหลัง harvest
- [x] Save & Quit → reload — วัน/ฤดู/แปลงคงต่อเนื่อง
- [x] ตาย dungeon → death panel → Return Home — **แปลงผักไม่หาย** (re-verify หลัง `747c9a2`)

## 1) Core Architecture

- [x] `GameBootstrapper` initializes every critical singleton without null errors. — **Stage A 2026-05-19:** `BootstrapRuntimeSafetyTests`, `BootstrapStructureTests` (47-gate filter)
- [x] `Tools/FantasyMerchant/Validate/Validate Main Bootstrap References` passes. — **AUTO 2026-05-22** CLI `BootstrapReferenceValidator` · `Logs/track-c-bootstrap-validate.log` (exit 0)
- [ ] No duplicate runtime classes in `Assets/Scripts`. — DDOL singleton guards + `MultiSceneZoneIntegrationTests` (InteractionManager) — **long-session runtime smoke ยังต้อง operator**
- [x] Runtime data source is only `Assets/Resources/Data`. — **Stage A 2026-05-19:** `CsvDataLibrary` → `Resources.LoadAll("Data")`; gameplay tables ใช้ `Data/` path

## 2) Core Economy Loop

- [x] `InventorySystem` add/remove/get count works in runtime and tests. — **Stage A:** `SaveSystemTests.SavesAndRestores_InventoryItems`; §H manual buy/sell continuity (2026-05-18)
- [x] `LedgerSystem` records income/expense correctly. — **Stage A:** `BootstrapStructureTests.LedgerSystem_TracksIncomeAndExpense`; `NpcShopSellActionsTests`
- [x] `MarketSystem` applies volatility pricing (`PriceVolatilitySystem`). — **Stage A:** `MarketSystemTests`, `PriceVolatilitySystemTests`
- [x] `ItemSinkSystem` consumes items and records sink value. — **Stage A:** `ItemSinkSystemTests`
- [x] `PassiveIncomeSystem` tier scaling works. — **Stage A:** `CityBuildingSystemTests.Unlock_AmusementPark_ImprovesPassiveIncomeMultiplier`

## 3) City + Penalty Systems

- [x] `CityBuildingSystem.Unlock()` consumes required heart item. — **Stage A:** `CityBuildingSystemTests.Unlock_ConsumesRequiredHeartFromInventory`
- [x] `CityBuildingSystem.TryRepairBuilding()` spends gold through ledger. — **Stage A:** `CityBuildingSystemTests.TryRepairDamagedBuilding_ConsumesConfiguredCosts_AndClearsDamage`
- [x] Boss raid city reach event routes through `CityDefenseSystem`. — **Stage C City Defense OFFICIAL CLOSE:** `RaidBossSiegePlayModeTests` **4/4** on `pr-1` (มิ้ว Test Runner 2026-05-19)

## 4) Time + Events

- [ ] `TimeSystem` hour progression and event callback works. — อาศัย `BossRaidManagerTests` บางส่วน; ไม่มี `TimeSystemTests` ชื่อตรง
- [x] `DailyCycleSystem` day advancement event triggers listeners. — **Stage A:** `EnvironmentSystemsTests.DailyCycle_AdvanceDay_UpdatesEnvironmentMultipliers`; `FarmLifecycleTests`
- [x] `BossRaidManager` triggers only from `BossEventTable.csv`. — **Stage A:** `BossRaidManagerTests.Initialize_LoadsWavesFromCsv`, `HourMatchingCsv_TransitionsToWarning`

## 5) Combat + Dungeon

- [x] `PlayerCombat` damages `IHittable` targets. — **Stage C Combat OFFICIAL CLOSE:** `CombatPlayModeTests` **4/4** on `pr-1` (มิ้ว Test Runner 2026-05-19)
- [ ] `MonsterSpawner` tracks active enemies and defeat events. — wip PlayMode; ต้อง manual dungeon loop
- [ ] `DungeonSystem` grants clear reward and returns to `Main`. — `DungeonSystemTests` ครอบ drops เท่านั้น; §J manual exit ผ่าน (2026-05-19) แต่ gate นี้ยังไม่ติ๊ก automated
- [x] `BossRaidManager` warning/active/clear flow runs without null references. — **Stage A:** `BossRaidManagerTests` (warning transitions)
- [x] Soft-intro raid mode can complete warning phase without immediate attack (when enabled). — **Stage A:** `BossRaidManagerTests.SoftIntroWarning_StartsWarningState`
- [x] `BossHeartManager` roll+grant flow works with pity stacks. — **Stage A:** `BossHeartSystemTests` (grant + table load)
- [x] First Boss Heart onboarding flow guarantees first drop and shows celebration status. — **Stage A:** `BossHeartSystemTests.BossHeartManager_GuaranteesFirstDrop_EvenAtZeroRate`

## 6) Farm + Resource + Crafting

- [x] `FarmSystem` plant/water/harvest respects stamina costs from CSV. — **Stage A:** `FarmLifecycleTests`, `StaminaCostTableTests`; §D manual (2026-05-18)
- [x] `FarmTile` state transitions (`Planted/Watered/Ready`) are correct. — **Stage A:** `FarmLifecycleTests.WateredTile_GrowsOnDayAdvance_AndBecomesReady`
- [x] Harvest result enters `InventorySystem`. — **Stage A:** `FarmLifecycleTests` (yield assertions)

## 7) UI Signature Features

- [x] `UIManager` panel controls (`Show/Hide/Toggle`) are functional. — **Stage A:** `MainSceneWiringTests.MainScene_UIManagerGlobalStatusText_IsAssigned`; §H manual panel open/close
- [ ] `GameHUD` updates gold/time/stamina live. — legacy `GameHUD` ปิด; HUD จริง = `PlayerHpHUD`/`StaminaHUD`/`RuntimeEconomyHudStrip` (Editor) — ต้อง manual
- [x] `RaidAlertUI` warning and victory states show as expected. — **Stage C HUD OFFICIAL CLOSE:** `RaidAlertUITests` **6/6** on `pr-1` (มิ้ว Test Runner 2026-05-19); §J manual banners 5s (2026-05-19)

## 8) Save / Load Integrity

- [x] `SaveSystem` initialize/save/load calls do not throw exceptions. — **Stage A:** `SaveSystemTests` (round-trip suites); ไม่แก้ `SaveSystem.cs` (frozen)
- [x] Tampered save payload signature is rejected safely (no corrupted state applied). — **Stage A:** `SaveSystemTests.LoadGame_IgnoresTamperedPayloadSignature`
- [x] Scene transition (`Main` <-> `Dungeon`) does not break bootstrap wiring. — **Stage A:** `MultiSceneZoneIntegrationTests` (bootstrap persistence, return chain); §E manual transitions (2026-05-18)

## 9) Automated Test Gate (EditMode)

- [x] `MainSceneWiringTests` passes.
- [x] `BootstrapRuntimeSafetyTests` passes.
- [x] `BootstrapStructureTests` passes.
- [x] `StaminaCostTableTests` / `FarmLifecycleTests` pass.
- [x] `BossRaidManagerTests` / `BossHeartSystemTests` pass.
- [x] `CityDefenseSystemTests` (5) — siege durability, multiplier, repair, ruin.
- [x] `RaidBossSiegeIntegrationTests` (4) — boss siege → ruin event → manager fail path.
- [x] `BossRaidManagerTests` expanded (6) — clear gold, ruin fail, no gold on fail/timeout.
- [x] `HouseDecorationSystemTests` / `HouseTierSystemTests` (7) pass.
- [x] `BootstrapOrphanSystemParentFixTests` / `BuildingPlacementSceneRulesTests` / `UiEventSystemEnsureTests` pass.
- [x] `ZoneNavContextTests` (3) / `ShopInteriorSystemTests` (6) / `MultiSceneZoneIntegrationTests` (6) pass.
- [x] `SleepSaveOrderingTests` (6) — sleep AdvanceDay before main save; duplicate save blocked.
- [x] `ForestSeasonSpawnIntegrationTests` (4) — rainy/winter spawn days; resolver wiring.
- [x] `WildMushroomPersistenceHardeningTests` (6) — dedupe, collected persistence, last spawn day save field.
- [x] `WinterForestPersistenceHardeningTests` (6) — dedupe, collected persistence, same-day spawn skip, `winterForestLastSpawnDay` round-trip.
- [x] `FarmPlotPersistenceHardeningTests` (5) — snapshot round-trip, runtime registry merge, once-per-day growth tick, SaveSystem farm fields.
- [x] `MarketSystemTests` / `SaveSystemTests` / `BossHeartSystemTests` pass.

### PlayMode automated gate

- [x] `CombatPlayModeTests` (4) — `PlayerCombat` hit, stamina spend/gate, `OverlapCircle` hits enemy.
- [x] `EnemyCombatPlayModeTests` (3) — enemy attack reduces player HP, lethal destroy, defeat event once.
- [x] `DeathPenaltyPlayModeTests` (4) — HP=0 panel/freeze, confirm penalty+heal+warp, no duplicate flow, penalty calc.
- [x] Season / mushroom PlayMode suites (29 legacy + 11 combat/death = **40** total) — `TestResults-PlayMode-Full.xml`.

**หลักฐานล่าสุด:** EditMode **514/514** · PlayMode **44/44** (2026-05-22 · `Logs/release-editmode-all.xml` · `Logs/release-playmode-all.xml`). Re-run ก่อน tag production.

**หมายเหตุ (ยังไม่ติ๊ก §3 / §5 manual):** Hero `assignedToCityDefense` = UI/Data only — ไม่ใช่ combat defense; §3 “city reach through CityDefenseSystem” และ §5 “warning/active/clear in Play” ยังต้อง manual smoke ก่อน production tag.

### Recommended CLI command

Do **not** pass `-quit` together with `-runTests` on Unity 6: the editor can exit before tests start (see [Editor command line: `-quit`](https://docs.unity3d.com/6000.6/Documentation/Manual/EditorCommandLineArguments.html)). The test run still exits the process when finished.

`Unity.exe -batchmode -nographics -projectPath "c:\FantasyMerchant" -runTests -testPlatform EditMode -testResults "c:\FantasyMerchant\Logs\editmode-test-results.xml" -logFile "c:\FantasyMerchant\Logs\editmode-test-run.log"`

## 10) Final Production Gate

**Stage B official close (2026-05-19, มิ้ว):** runtime gates ด้านล่างติ๊กแล้ว — หลักฐาน `Integration_Checkpoints.md` Stage B (B-MAN-1…6) + EditMode **186/186** + PlayMode **4/4** (ณ เวลาปิด Stage B). **Stage C OFFICIAL CLOSE (มิ้ว):** Kappa feature round — EditMode **191/191** · `KappaSpawnSceneGateTests` **5/5**. **Stage C Combat OFFICIAL CLOSE (มิ้ว):** PlayMode **11/11** · EditMode **191/191** — ดู `Integration_Checkpoints.md` Stage C Combat block. **Stage C City Defense siege OFFICIAL CLOSE (มิ้ว):** `RaidBossSiegePlayModeTests` **4/4** · PlayMode **15/15** · EditMode **191/191** — ดู Stage C City Defense block. **Stage C Seasonal PlayMode + economy OFFICIAL CLOSE (มิ้ว):** PlayMode **44/44** · EditMode **198/198** — ดู `Integration_Checkpoints.md` Stage C Seasonal block. **Stage C HUD OFFICIAL CLOSE (มิ้ว):** EditMode **215/215** · PlayMode **44/44** — ดู Stage C HUD block. **Day/Night (มิ้ว):** `DayNightTests` **5/5** · EditMode **220/220** — ดู `Integration_Checkpoints.md` Day/Night block.

- [x] Unity Console has no blocking errors at startup and after one in-game day. — **Stage B:** B-MAN-6 (มิ้ว 2026-05-19)
- [x] `Main` -> `Dungeon` -> `Main` loop passes. — **Stage B:** B-MAN-2 (มิ้ว 2026-05-19)
- [x] Farm, raid, dungeon, economy, and UI loops run without runtime exceptions. — **Stage B:** B-MAN-4 / B-MAN-6 (มิ้ว 2026-05-19)
- [ ] GitHub `main` includes latest code and checklist updates. — operator / release process (นอก scope Stage B)

## 11) Steam-Ready Platform Gate (without Steam SDK)

- [x] `ProjectSettings.asset` uses production metadata (company + identifier not template). — **AUTO 2026-05-20:** `MilkyzStudio` · `com.milkyzstudio.fantasymerchant`
- [x] Unity menu `FantasyMerchant/Build/Validate Build Gate` passes. — **AUTO 2026-05-20:** batchmode `SteamReadyBuildPipeline.ValidateBuildGate` · `unity-pathb-validate-gate.log`
- [x] Windows build generated by `FantasyMerchant/Build/Windows (Steam Ready)`. — **PASSED มิ้ว 2026-05-20** — log `Build succeeded: StandaloneWindows64` → โฟลเดอร์ `Builds/Windows/` (ชื่อ `.exe` ตาม `PlayerSettings.productName` / pipeline)
- [x] macOS build generated by `FantasyMerchant/Build/macOS (Steam Ready)`. — **PASSED มิ้ว 2026-05-20** — log `Build succeeded: StandaloneOSX` → `Builds/macOS/*.app`
- [x] Runtime HUD flow works: Main Menu -> Gameplay -> Summary/FailState. — **PASSED มิ้ว 2026-05-20** — บน **player build**: นอน → Daily Summary · dungeon → return (prototype ไม่มี Main Menu แยก)
- [x] Save fallback path tested by loading from latest backup when main save is missing. — **N/A (ยืนยัน 2026-05-20)** — `SaveSystem` ไม่มีชุด backup แยกเมื่อ save หลักหาย · **Sleep / Save&Quit = save หลักปกติ** (ไม่ใช่ข้อทดสอบข้อนี้)

**Path B §11 — OFFICIAL CLOSE (มิ้ว 2026-05-20):** M1–M3 ครบ · M4 N/A · EditMode **259/259** · PlayMode **44/44** · Validate Build Gate ผ่าน

**Build compile fix (agent 2026-05-20):** `FantasyMerchant.Tools.Editor.asmdef` แยก `Assets/Scripts/Tools/Editor/*` ออกจาก runtime assembly (กัน `UnityEditor` ถูกดึงเข้า standalone) · `SteamReadyBuildPipeline` ตรวจ `BuildPipeline.IsBuildTargetSupported` ก่อน build (ข้อความชี้ Unity Hub modules)
