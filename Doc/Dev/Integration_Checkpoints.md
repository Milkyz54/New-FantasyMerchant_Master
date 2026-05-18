# Integration Checkpoints — `pr-1` baseline

> **Branch:** `pr-1` (clean persistence + zone scope) · **WIP แยก:** `wip/uncommitted-2026-05-16`  
> **อัปเดต:** 2026-05-16 · **วิธีใช้:** ทำทีละระบบ → รัน EditMode filter → manual ตามคอลัมน์ → ติ๊ก `[x]` → **STOP** ก่อนระบบถัดไป

## กฎ (ไม่แตะโครงสร้างที่เสร็จแล้ว)

- แก้โค้ดเฉพาะจุดที่ checkpoint ล้ม — **ห้าม rewrite ทั้งไฟล์**
- **ห้ามแตะ** frozen: `GameBootstrapper`, `SaveSystem`, `LedgerSystem`, `InventorySystem`, `MarketSystem`, `HeroRosterSystem`, `HeroGradeExchangeSystem`, `CityFinanceSystem`
- ระบบใหม่ → **ไฟล์ใหม่** ไม่แก้ระบบเดิม
- Runtime manual ทำใน Unity Editor บน `pr-1` (ไม่ใช่ `wip/*` จนกว่าจะ merge แยกรอบ)

## สรุปความคืบหน้า checkpoint

| กลุ่ม | ระบบ | EditMode | Manual | สถานะ |
|-------|------|----------|--------|--------|
| A | Bootstrap / Save | §A1–A2 | startup | ⏳ |
| B | Season / Weather / Sleep | §B1–B3 | save+sleep | ⏳ |
| C | Forest spawns + Wild + Winter | §C1–C3 | วัน 41/81 | ⏳ |
| D | Farm plot persistence | §D1 | FP001+death | ⏳ |
| E | Multi-scene zones | §E1 | Main↔zones | ⏳ |
| F | HP death return home | §F1 | PlayMode | ⏳ |
| G | House tier + decoration | §G1 | interior | ⏳ |
| H | Economy / City (frozen core) | §H1 | shop sell | ⏳ |
| I | Hero / NPC dialogue | §I1 | talk/gift | ⏳ |
| J | Dungeon + Raid (logic) | §J1 | dungeon loop | ⏳ |

**หมายเหตุ:** Kappa, Combat PlayMode, City Defense siege, Seasonal PlayMode ชุดใหญ่ — อยู่บน `wip/uncommitted-2026-05-16` จนกว่าจะ merge แยกรอบ (ดู §WIP ด้านล่าง)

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

**STOP:** manual dungeon ผ่าน + PlayMode 4/4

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

---

## §H — Economy / City (frozen cores — verify)

**Fixture:** `MarketSystemTests`, `CityFinanceSystemTests`, `CityBuildingSystemTests`, `PriceVolatilitySystemTests`, `ItemSinkSystemTests`, `DelinquencySystemTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| H1.1 | Ledger income/expense | `BootstrapStructureTests` (ledger) | ซื้อขาย 1 รายการ |
| H1.2 | Building unlock/repair | `CityBuildingSystemTests` | — |
| H1.3 | Volatility pricing | `PriceVolatilitySystemTests` | ขายของราคาเปลี่ยน |

**Unity filter:** `MarketSystemTests|CityFinanceSystemTests|CityBuildingSystemTests|PriceVolatilitySystemTests|ItemSinkSystemTests|DelinquencySystemTests`

**STOP:** ไม่แตะ frozen economy files

---

## §I — Hero / NPC (baseline)

**Fixture:** `HeroSystemsTests`, `NPCRelationshipSystemTests`, `DialogueSystemTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| I1.1 | Roster switch | `HeroSystemsTests` | สลับ hero |
| I1.2 | City defense assign = data only | `HeroSystemsTests` | ไม่ลด siege (คาดหวัง) |
| I1.3 | Relationship + dialogue | NPC + Dialogue tests | คุย + ให้ของ 1 ครั้ง |

**Unity filter:** `HeroSystemsTests|NPCRelationshipSystemTests|DialogueSystemTests`

---

## §J — Dungeon + Raid (logic baseline on `pr-1`)

**Fixture:** `DungeonSystemTests`, `BossRaidManagerTests`, `BossHeartSystemTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| J1.1 | Dungeon clear reward path | `DungeonSystemTests` | เคลียร์ห้อง → กลับ |
| J1.2 | Raid schedule / gold / fail | `BossRaidManagerTests` | warning UI (ถ้ามี event) |
| J1.3 | Boss heart roll | `BossHeartSystemTests` | — |

**Unity filter:** `DungeonSystemTests|BossRaidManagerTests|BossHeartSystemTests`

**STOP:** full raid scene loop ยังเป็น Release §5 manual (ขยายบน wip)

---

## §K — Building placement + UI hooks

**Fixture:** `BuildingPlacementSceneRulesTests`, `UiEventSystemEnsureTests`, `TrashPanelTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| K1.1 | Placement เฉพาะ Main + CityIndoor | filter | วางอาคารใน Forest ต้องถูกบล็อก |
| K1.2 | EventSystem หลัง scene load | `UiEventSystemEnsureTests` | เปิด Inventory คลิกได้ |
| K1.3 | Trash panel | `TrashPanelTests` | ทิ้งของ 1 ชิ้น |

**Unity filter:** `BuildingPlacementSceneRulesTests|UiEventSystemEnsureTests|TrashPanelTests`

---

## Full regression gate (`pr-1`)

หลังครบทุก § ด้านบน:

| Platform | คำสั่ง filter | คาดหวัง |
|----------|---------------|---------|
| EditMode | Run All | **167/170** pass (2026-05-18 `TestResults-EditMode-pr1.xml`) — **3 fail** ดู §Known failures |
| PlayMode | Run All | **4/4** (`DeathPenaltyPlayModeTests` only on `pr-1`) |

### Known failures (pr-1 — แก้ทีละจุด ห้าม rewrite)

| Test | หมายเหตุ |
|------|----------|
| `FarmLifecycleTests.WateredTile_GrowsOnDayAdvance_AndBecomesReady` | หลัง sync Farm จาก wip — ตรวจ seasonal growth path |
| `FarmPlotPersistenceHardeningTests.SaveSystem_CaptureAndApply_RoundTripsSeasonalFarmPlotFields` | ตรวจ capture ฟิลด์ fungus/growth ใน SaveSystem |
| `HeroSystemsTests.HeroGradeExchange_CanAutoResolveDependencies` | แยกจาก farm scope — ตรวจ dependency wiring |

**CLI (Mac):**
```bash
"/Applications/Unity/Hub/Editor/6000.3.12f1/Unity.app/Contents/MacOS/Unity" \
  -batchmode -nographics \
  -projectPath "/Users/lelux/New-FantasyMerchant_Master" \
  -runTests -testPlatform EditMode \
  -testResults "/Users/lelux/New-FantasyMerchant_Master/TestResults-EditMode-pr1.xml"
```

---

## §WIP — ระบบที่ checkpoint บน branch แยก

Branch: `wip/uncommitted-2026-05-16` (commit `2131f04`) — **ไม่ merge เข้า `pr-1` จนกว่า scoped + เทสผ่าน**

| ระบบ | Fixture บน wip | หมายเหตุ |
|------|----------------|----------|
| Kappa A6 | `KappaSpawnSystemTests`, `KappaNpcInteractionTests`, `KappaBuffSystemTests` | manual 5/5 บันทึกแล้ว |
| Combat PlayMode | `CombatPlayModeTests`, `EnemyCombatPlayModeTests` | — |
| City Defense / Raid siege | `CityDefenseSystemTests`, `RaidBossSiegeIntegrationTests` | — |
| Seasonal crop/fungus PlayMode | `SeasonalPlantingPlayModeTests`, `SeasonalFungusPlayModeTests` | — |
| HUD | `PlayerHpHUDTests`, `StaminaHUDTests`, `GameHUDTests` | — |
| Marriage / Loan shark | `MarriageSystemTests`, `LoanSharkPersistenceTests` | — |

เมื่อเริ่ม merge จาก wip → คัด **1 ระบบ / 1 commit** แล้วเพิ่ม § ในไฟล์นี้

---

## บันทึกการรัน (กรอกหลังทำ)

| วันที่ | Branch | § ที่ทำ | EditMode | PlayMode | Manual | ผู้ทดสอบ |
|--------|--------|---------|----------|----------|--------|----------|
| | `pr-1` | | | | | |
