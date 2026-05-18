# Fantasy Merchant - Release Readiness Checklist

Use this checklist before tagging a production build.

**See also:** [`Project_Systems_Status.md`](Project_Systems_Status.md) — สรุปสถานะระบบในโปรเจกต์แบบอ่านง่าย (สแนปช็อต; **ไม่แทนที่**รายการติ๊กด้านล่าง)

## Verification snapshot (2026-05-18) — ไม่แทนที่ ship gates

| Gate | สถานะ | หมายเหตุ |
|------|--------|----------|
| EditMode regression | ✅ | **307** tests · **305 passed** · **0 failed** · **2 skipped** (`CombatRuntimeSafetyTests`) — baseline Run All 2026-05-18; source 307 attrs — **re-run Run All** ก่อน merge (saved XML 276 ยัง stale) |
| PlayMode regression | ✅ | **40/40 passed** · `TestResults-PlayMode-Full.xml` |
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
| §1–8, §10–11 ด้านล่าง | ⏳ | ยังไม่ติ๊กครบ — ต้องยืนยันก่อน production tag |

**Manual ที่ผ่านแล้ว (scope ฤดู/ฟาร์ม — ไม่ใช่ ship gate ทั้งเกม):** Save & Quit คงฤดู/อากาศ/วัน · sleep ไม่ข้ามฤดูก่อนครบรอบ · ForestZone spawn/collect วัน 41/81 · เห็ดเก็บแล้วไม่กลับ ที่เหลือคงหลัง reload · นอนแล้ว clear ฤดูที่ไม่ตรง (Rainy↔Winter)

**Winter persistence manual smoke (`ce2fa12` — ผ่าน 2026-05-18):**

- [x] Shift+W → winter day 81 → เข้า ForestZone → winter resources spawn
- [x] เก็บบางชิ้น (เช่น Winter Mushroom) — ชิ้นที่เก็บหาย
- [x] Save & Quit → reload — ชิ้นที่เก็บไม่กลับ · ชิ้นที่เหลือคงตำแหน่งเดิม (ไม่ reroll ชุดใหม่)
- [x] นอน (sleep save) — ไม่ duplicate spawn วันเดียวกัน (`Spawn skipped` ใน console เมื่อเหมาะสม)
- [x] ตายใน dungeon → death panel → Return Home — winter state ไม่เพี้ยน

**Farm plot persistence manual smoke (`c5129ef` + `747c9a2` — ผ่าน 2026-05-18):**

- [x] ซื้อเมล็ด → ปลูก FP001 → รดน้ำ → เติมบัวที่ well
- [x] นอน (sleep) — วันไม่กระโดด · ผักโตตามรอบ (Growing Day 1/2 → Ready)
- [x] เก็บเกี่ยว (Cucumber ฯลฯ) — แปลงว่างหลัง harvest
- [x] Save & Quit → reload — วัน/ฤดู/แปลงคงต่อเนื่อง
- [x] ตาย dungeon → death panel → Return Home — **แปลงผักไม่หาย** (re-verify หลัง `747c9a2`)

## 1) Core Architecture

- [ ] `GameBootstrapper` initializes every critical singleton without null errors.
- [ ] `Tools/FantasyMerchant/Validate/Validate Main Bootstrap References` passes.
- [ ] No duplicate runtime classes in `Assets/Scripts`.
- [ ] Runtime data source is only `Assets/Resources/Data`.

## 2) Core Economy Loop

- [ ] `InventorySystem` add/remove/get count works in runtime and tests.
- [ ] `LedgerSystem` records income/expense correctly.
- [ ] `MarketSystem` applies volatility pricing (`PriceVolatilitySystem`).
- [ ] `ItemSinkSystem` consumes items and records sink value.
- [ ] `PassiveIncomeSystem` tier scaling works.

## 3) City + Penalty Systems

- [ ] `CityBuildingSystem.Unlock()` consumes required heart item.
- [ ] `CityBuildingSystem.TryRepairBuilding()` spends gold through ledger.
- [ ] Boss raid city reach event routes through `CityDefenseSystem`.

## 4) Time + Events

- [ ] `TimeSystem` hour progression and event callback works.
- [ ] `DailyCycleSystem` day advancement event triggers listeners.
- [ ] `BossRaidManager` triggers only from `BossEventTable.csv`.

## 5) Combat + Dungeon

- [ ] `PlayerCombat` damages `IHittable` targets.
- [ ] `MonsterSpawner` tracks active enemies and defeat events.
- [ ] `DungeonSystem` grants clear reward and returns to `Main`.
- [ ] `BossRaidManager` warning/active/clear flow runs without null references.
- [ ] Soft-intro raid mode can complete warning phase without immediate attack (when enabled).
- [ ] `BossHeartManager` roll+grant flow works with pity stacks.
- [ ] First Boss Heart onboarding flow guarantees first drop and shows celebration status.

## 6) Farm + Resource + Crafting

- [ ] `FarmSystem` plant/water/harvest respects stamina costs from CSV.
- [ ] `FarmTile` state transitions (`Planted/Watered/Ready`) are correct.
- [ ] Harvest result enters `InventorySystem`.

## 7) UI Signature Features

- [ ] `UIManager` panel controls (`Show/Hide/Toggle`) are functional.
- [ ] `GameHUD` updates gold/time/stamina live.
- [ ] `RaidAlertUI` warning and victory states show as expected.

## 8) Save / Load Integrity

- [ ] `SaveSystem` initialize/save/load calls do not throw exceptions.
- [ ] Tampered save payload signature is rejected safely (no corrupted state applied).
- [ ] Scene transition (`Main` <-> `Dungeon`) does not break bootstrap wiring.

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

**หลักฐานล่าสุด:** EditMode 2026-05-18 — **305 passed / 0 failed / 2 skipped (307 total)** · PlayMode — **40/40**. Re-run ก่อน merge/release.

**หมายเหตุ (ยังไม่ติ๊ก §3 / §5 manual):** Hero `assignedToCityDefense` = UI/Data only — ไม่ใช่ combat defense; §3 “city reach through CityDefenseSystem” และ §5 “warning/active/clear in Play” ยังต้อง manual smoke ก่อน production tag.

### Recommended CLI command

Do **not** pass `-quit` together with `-runTests` on Unity 6: the editor can exit before tests start (see [Editor command line: `-quit`](https://docs.unity3d.com/6000.6/Documentation/Manual/EditorCommandLineArguments.html)). The test run still exits the process when finished.

`Unity.exe -batchmode -nographics -projectPath "c:\FantasyMerchant" -runTests -testPlatform EditMode -testResults "c:\FantasyMerchant\Logs\editmode-test-results.xml" -logFile "c:\FantasyMerchant\Logs\editmode-test-run.log"`

## 10) Final Production Gate

- [ ] Unity Console has no blocking errors at startup and after one in-game day.
- [ ] `Main` -> `Dungeon` -> `Main` loop passes.
- [ ] Farm, raid, dungeon, economy, and UI loops run without runtime exceptions.
- [ ] GitHub `main` includes latest code and checklist updates.

## 11) Steam-Ready Platform Gate (without Steam SDK)

- [ ] `ProjectSettings.asset` uses production metadata (company + identifier not template).
- [ ] Unity menu `FantasyMerchant/Build/Validate Build Gate` passes.
- [ ] Windows build generated by `FantasyMerchant/Build/Windows (Steam Ready)`.
- [ ] macOS build generated by `FantasyMerchant/Build/macOS (Steam Ready)`.
- [ ] Runtime HUD flow works: Main Menu -> Gameplay -> Summary/FailState.
- [ ] Save fallback path tested by loading from latest backup when main save is missing.
