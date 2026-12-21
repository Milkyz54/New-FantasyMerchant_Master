# Season / Farm / Craft — Implementation checklist

อ้างอิงแผนหลัก: [`SeasonSystem_FarmAndCraft.md`](SeasonSystem_FarmAndCraft.md) (รวม §14 ลำดับ implement)

**วิธีใช้:** ติ๊ก `[x]` เมื่อ **ฟีเจอร์ครบตามขอบเขตในแถวนั้น** และ **เทสที่ตกลงกันแล้วผ่าน** (EditMode / Play ตามคอลัมน์) แล้วค่อยอัปเดต commit / PR คำอธิบายสั้น ๆ ได้

**อัปเดตล่าสุดในไฟล์นี้:** Phase 1–8 + farm/wild/winter persistence — save continuity + death→home แปลงคง — 2026-05-18 · **โปรเจกต์รวม EditMode:** **305/307** (2 skipped) — ดู `Doc/Dev/Project_Systems_Status.md` §12

_Last reviewed: 2026-05-16 (audit doc sync)_

---

## Legend

| สัญลักษณ์ | ความหมาย |
|-----------|-----------|
| `[ ]` | ยังไม่เสร็จ / ยังไม่ติ๊กเทส |
| `[x]` | เสร็จและผ่านเกณฑ์เทสที่ระบุในแถว |
| N/A | ยังไม่มีเทสอัตโนมัติ — ใช้ Play / manual ตามคอลัมน์ |

---

## Phase overview

| Phase | หัวข้อ (อ้าง md) | EditMode | Play / manual |
|-------|------------------|----------|---------------|
| 1 | §2 วงจรฤดู (+ §12 แจ้งเตือน/ตัดฤดู) | `SeasonSystemTests`, `SeasonEndWarningTests` | ✅ sleep ข้ามฤดู (2026-05-17) |
| 2 | §3 สภาพอากาศ (+ §12 HUD) | `WeatherSeasonRollResolverTests`, `WeatherSaveRoundTripTests`, … | ✅ Save & Quit อากาศคงเดิม |
| 3 | §8 รดน้ำตามฤดู | `SeasonalWateringRulesTests`, `FarmTileSeasonalWateringTests` | แปลง / ฝน / ข้ามวัน |
| 4 | §4–§7, §7 ตารางพืช | `SeasonalCropRulesTests`, PlayMode planting | ปลูก/ห้ามปลูกตามฤดู |
| 5 | §9 เชื้อรา | `SeasonalFungusRulesTests`, `FungusSaveRoundTripTests`, PlayMode | หลัง HeavyRain + ยา |
| 5.5 | §5.5 เห็ดป่า | `WildMushroom*` + `ForestSeasonSpawnIntegrationTests` | ✅ ฤดูฝน วัน 41 spawn + เก็บ (2026-05-18) |
| 6 | §11 Stamina ตามฤดู/อากาศ | N/A (ยกเลิก) | N/A |
| 7 | §10 ราคาตามฤดู | `SeasonalPriceRulesTests` | ขายของข้ามฤดู |
| 8 | §6.4 Winter spawn + §13 ไอเทม | `WinterForest*` + `ForestSeasonSpawnIntegrationTests` | ✅ ฤดูหนาว วัน 81 spawn + เก็บ (2026-05-18) |

---

## Phase 1 — Season cycle (§2, §12)

- [x] นับวันในรอบ 120 วัน (3×40) และ loop วัน 121 → ฤดู Summer อีกครั้ง (`SeasonSystem`)
- [x] `DayInSeason`, `IsSeasonEndWarning` (วัน ≥ 38 ในฤดู)
- [x] แจ้งเตือนล่วงหน้า 2 วัน (วัน 38, 78, 118) ตาม §2 — `DailyCycleSystem` + `UIManager.ShowPrompt`
- [x] สีพื้นหลัง Camera ตามฤดู + บอกเปลี่ยนฤดูวัน 40/80/120 (`SeasonAmbientColorSystem` — แทนหน้าจอ/ซีนแยก; sleep / save-load / debug hotkey)
- [x] Sleep → `AdvanceDay` → `SaveGame` ครั้งเดียว (`SleepMainSaveInvoker` + `SleepSaveOrderingGuard`; อากาศ/เห็ดจับใน `CaptureCurrentState` หลัง advance)
- [x] ForestZone seasonal spawns — `DailyCycleEnvironmentResolver` + winter/rainy coordinators; `ForestSeasonSpawnIntegrationTests` (4)
- [x] EditMode: `SeasonSystemTests`, `SeasonEndWarningTests` ผ่าน

**Phase 1 สรุป:** ครบตาม §2 / §12 — ไม่มีหน้าจอเปลี่ยนฤดูแยก (ใช้สีพื้นหลัง)

---

## Phase 2 — Weather (§3, §12)

- [x] ต้นวัน (ผ่าน `DailyCycleSystem`) เรียก roll หลังอัปเดตฤดู และส่ง `SeasonType` เข้า `WeatherSystem.RollWeather` (แบบ A)
- [x] `Random.InitState` ผสม `currentDay` + `season` (seed แยกตามฤดู)
- [x] ตารางน้ำหนักสภาพอากาศ **ต่อฤดู** ตาม §3 — ใช้ [`WeatherSeasonRollResolver.cs`](../../Assets/Scripts/Environment/WeatherSeasonRollResolver.cs) (ฤดูฝนใน doc รวม 90%; roll 90–99 map เป็น `Drizzle` เพื่อให้วงล้อ 0–99 ครบ)
- [x] ประเภทอากาศ doc → `WeatherType`: W01 `Sunny`, W02 `Cloudy`, W03 `Scorching`, W04 `Drizzle`, W05 `SteadyRain`, W06 `HeavyRain`, W07 `Foggy`, W08 `Brisk`, W09 `Freezing` (`Rainy`/`Storm` เก็บไว้สำหรับ debug/legacy)
- [x] HUD: SeasonWeatherHUD (runtime auto-spawn)
- [x] EditMode: `WeatherSeasonRollResolverTests`, `WeatherSystemSeasonArgTests`, `EnvironmentSystemsTests`; `KappaSpawnSystemTests` ยืนยันเฉพาะ `HeavyRain` สำหรับกัปปะ
- [x] Save/load อากาศไม่สุ่มใหม่ — `WeatherSaveBridge` + `currentWeather` ในเซฟ
- [x] EditMode: `WeatherSaveRoundTripTests` (4 tests)

**Phase 2 สรุป:** logic + HUD + เทสครบ — ผ่านเกณฑ์ doc §3 / §12.1

---

## Phase 3 — Seasonal watering (§8)

- [x] ความถี่รดน้ำตามฤดู (ร้อน / ฝน / หนาว) — [`SeasonalWateringRules.cs`](../../Assets/Scripts/Farm/SeasonalWateringRules.cs) + partial บน `FarmTile` / `FarmPlotWorldInteract`
- [x] ผลเมื่อไม่รดน้ำ (ลด growth / เหี่ยว ตาม §8) — dry scale + wilt (ฤดูร้อน 2 วันแห้ง)
- [x] รดน้ำอัตโนมัติวันฝน (Drizzle / SteadyRain / HeavyRain + legacy Rainy)
- [x] วันร้อนจัด — หักบัวรดน้ำ 2 ชาร์จ — [`WateringCanSeasonalConsume.cs`](../../Assets/Scripts/Farm/WateringCanSeasonalConsume.cs)
- [x] EditMode: `SeasonalWateringRulesTests`, `FarmTileSeasonalWateringTests` (+ `FarmLifecycleTests` regression)
- [x] Farm plot save continuity — `FarmPlotPersistenceBridge` + extended `FarmPlotSnapshot`; once-per-day growth guard — `c5129ef` ✅ 2026-05-18
- [x] Dungeon death→home แปลงไม่หาย — runtime snapshot registry + `DungeonGate` cache — `747c9a2` — manual re-verify ผ่าน ✅ 2026-05-18

---

## Phase 4 — Crops (§4–§7, §7)

- [x] Growth modifier รายพืช + ฤดู (ตาราง §4, §5, §6, §7)
- [x] ห้ามปลูกพืชตามรายการฤดูหนาว (§6.2)
- [x] AG002 ปลูกได้เฉพาะวันแดดจัด (W01) (§4.2)
- [x] ข้อความ UI เมื่อพยายามปลูกผิดฤดู (§6.2)

---

## Phase 5 — Fungus (§9)

- [x] หลัง HeavyRain — เช็คต้นวันถัดไป ต่อแปลง (ความน่าจะเป็น §9.1)
- [x] สถานะเชื้อรา + ผลต่อ yield / ตาย (§9.2)
- [x] ปุ๋ยต้านเชื้อรา (§9.3) + ไอเทม TL002 (§13)
- [x] HeavyRain ซ้ำขณะมีเชื้อรา — โอกาส 50% (§9.4)
- [x] Save/Load fungus state round-trip (FungusSaveRoundTripTests 3/3)

> **2026-12-21 (ตรวจอากาศ · §WEATHER-AUDIT):** ทั้งหมดข้างบนผูกกับแปลง FP001 ซึ่ง FarmEnhancement v1.3 ถอดออกจากร้านแล้ว ("ต้องขุดด้วยจอบเท่านั้น") จึงไม่เคยเกิดในเกมใหม่ และ TL002 ไม่เคยมีใน `ItemDB.json` ของ main (ข้อมูลอยู่แค่สาขา `wip/uncommitted-2026-05-16`) · owner: ต่อเข้าแปลงจอบ — `WorldFarmTile.Fungus.cs` · `WorldFarmTileFungusRules.cs` · `WorldFarmTileFungusV9Tests` · TL002 ขาย 20 G ร้านเมล็ดเฉพาะฤดูฝน (ตามที่ owner เลือกตอนรวมกับ Mac)

---

## Phase 5.5 — Wild mushrooms (§5.5)

- [x] Spawn ทุก 3 วันในฤดูฝน, จำนวนจุด 3–6, โซนป่า/ทุ่ง
- [x] TTL 3 วัน, น้ำหนักชนิดเห็ด (§5.5)
- [x] เห็ดมีพิษ — ไม่เก็บ + ข้อความ (§5.5)
- [x] สูตรคราฟ FD-NEW03 / FD-NEW04 (§5.5) + ไอเทมที่เกี่ยว (§13) — **2026-12-21:** ข้อมูลไม่เคยเข้า main ใส่คืนตามแผน (ซุปเห็ด 105 · ซุปเห็ดทอง 155) · เห็ดที่เก็บได้เข้ากระเป๋าเป็น Common/Forest/Golden Mushroom
- [x] Save/load snapshot — `WildMushroomSaveRoundTripTests` + manual ForestZone ✅ 2026-05-17
- [x] Spawn ตามฤดูจริง (ไม่ใช้ Shift+M) — วัน 1/4/7 ของฤดูฝน; `DailyCycleEnvironmentResolver` ✅ 2026-05-18
- [x] Persistence hardening — `WildMushroomPersistenceBridge` + `wildMushroomLastSpawnDay`; `WildMushroomPersistenceHardeningTests` (6) ✅ 2026-05-18
- [x] Manual วัน 41: spawn 4 → เก็บ 1 → Save & Quit (`capture 3`) → reload (`restored 3`, ไม่ชุดใหม่) ✅ 2026-05-18

---

## Phase 6 — Stamina (§11) — ยกเลิก (ไม่ทำ)

- N/A ตัวคูณ drain ตามฤดู / ช่วงเวลาในเกม / W03, W08, W09
- N/A เชื่อมอาหาร FD-ST01 / FD-ST02 ตาม §11

---

## Phase 7 — Seasonal prices (§10)

- [x] ตารางราคาต่อสินค้าและฤดู (หรือ data-driven) ตาม §10
- [x] เชื่อม NPC / `MarketSystem` ให้สอดคล้อง — `SeasonalSellPriceResolver`, `PriceVolatilitySystem`

---

## Phase 8 — Winter spawn + new items (§6.4, §13)

- [x] Spawn rate ปลา / ทรัพยากรฤดูหนาว
- [x] กวาง / เนื้อกวาง / เห็ดหนาว และสูตร FD-NEW01 / FD-NEW02 — **2026-12-21:** สูตรใส่คืนตามแผน (สตูว์เห็ดหนาว 220 +35 stamina · ซุปกวาง 130 +45 HP) คราฟต์จากกระเป๋าฮีโร่
- [x] ไอเทมและ NPC ขายปุ๋ยต้านเชื้อราตาม §13 — `SeasonalNpcShopItemGate` (Rainy only) — **2026-12-21:** เพิ่งมีไอเทมจริง 20 G ร้านเมล็ด · ตัวกรองฤดูอยู่ใน `ItemDatabase.CollectNpcMerchantShopInventory` (Mac)
- [x] ForestZone spawn ฤดูหนาว — `WinterForestSpawnCoordinator` + manual วัน 81 ✅ 2026-05-18
- [x] Persistence hardening — `WinterForestPersistenceBridge` + `winterForestLastSpawnDay`; **same-day reroll prevention** (`TryBeginSpawnBatch`); `WinterForestPersistenceHardeningTests` (6) ✅ 2026-05-18
- [x] Save continuity stable — เก็บบางชิ้น → Save & Quit → reload คงตำแหน่ง · ไม่ชุดใหม่ · sleep save ปกติ · commit `ce2fa12` — manual ผ่าน ✅ 2026-05-18

---

## Editor debug hotkeys (เทสเท่านั้น — `#if UNITY_EDITOR`)

| ปุ่ม | ใช้เมื่อ |
|------|----------|
| **Shift+R** | กระโดดฤดูฝน (วัน 41) — ตามด้วยเข้า Forest หรือ **Shift+N** |
| **Shift+W** | กระโดดฤดูหนาว (วัน 81) — ตามด้วยเข้า Forest หรือ **Shift+N** |
| **Shift+N** | เลื่อนวัน 1 วัน (เรียก `AdvanceDay` + spawn จริง) |
| **Shift+Y** | บังคับ spawn ของป่าหนาว (debug) |
| **Shift+M** | บังคับเห็ดฝน — **อย่าใช้** ถ้าอยากเทส “ตามฤดู” (ไม่สน season) |

---

## ข้อยกเว้นตามเอกสาร (ไม่ต้องทำซ้ำใน checklist นี้)

- ระบบกัปปะ **HeavyRain** — ถือว่ามีแล้ว; แตะเฉพาะเมื่อผูก Phase 2/5 โดยไม่รื้อของเดิม

---

## Integration checkpoints (save/load + ฤดู/อากาศ)

| ระบบ | พฤติกรรมที่ยืนยันแล้ว | EditMode |
|------|------------------------|----------|
| ฤดูกาล | เปลี่ยนเฉพาะเมื่อ `AdvanceDay()`; โหลดเซฟใช้ `RefreshSeason(currentDay)` จาก `totalGameDaysElapsed` เท่านั้น — ไม่ข้ามฤดูเมื่อ Save & Quit | `SeasonSystemTests`, `WeatherSaveRoundTripTests.ApplyLoadedTotalDaysElapsed_RefreshesSeasonFromDayTicksOnly` |
| อากาศ | บันทึก `GameSaveFile.currentWeather`; โหลดผ่าน `WeatherSaveBridge` — ไม่ `RollWeather` ใหม่ | `WeatherSaveRoundTripTests` (4 tests) |
| HUD / สีพื้นหลัง | หลังโหลดสอดคล้องวัน/ฤดู/อากาศ (wired field + deferred refresh) | manual Play ✅ 2026-05-17 |
| เห็ดป่า | snapshot + `wildMushroomLastSpawnDay`; same-day reroll prevention | `WildMushroomPersistenceHardeningTests` (6) + manual วัน 41 ✅ 2026-05-18 |
| Winter spawn / persistence | snapshot + `winterForestLastSpawnDay`; same-day reroll prevention; catch-up เข้า ForestZone | `WinterForestPersistenceHardeningTests` (6), `WinterSpawnSaveRoundTripTests` (4) + manual วัน 81 ✅ 2026-05-18 |
| Save continuity (wild + winter) | เก็บแล้วไม่กลับ · ที่เหลือคงหลัง Save & Quit / sleep | manual + `SleepSaveOrderingTests` (6) ✅ 2026-05-18 |
| Farm plot (FP001) | growthProgress + watered/wilt + once-per-day tick; death→home ไม่เสียแปลง | `FarmPlotPersistenceHardeningTests` (5) + manual ผ่าน ✅ 2026-05-18 |
| Sleep save | AdvanceDay ก่อน main save ครั้งเดียว | `SleepSaveOrderingTests` (6) |

---

## Release smoke (หลัง Phase ที่เกี่ยวข้องเสร็จ)

- [x] Play: ข้ามวันอย่างน้อยหนึ่งรอบฤดู (1→41→81→121) ไม่ error — manual 2026-05-17 (sleep จนฤดูเปลี่ยน Summer→Rainy→Winter)
- [x] Save / load กลางรอบฤดู — ฤดู + อากาศ + วันเหมือนเดิมเมื่อ Save & Quit (ไม่นอน) — manual 2026-05-17
- [x] Sleep วัน 2 ในรอบฤดู — ฤดูไม่เปลี่ยน — manual 2026-05-17
- [x] ForestZone: เห็ดป่าหลัง Save & Quit (ไม่นอน) → โหลด → เห็ดยังอยู่ — manual 2026-05-17
- [x] ForestZone: ฤดูฝน วัน 41 + ฤดูหนาว วัน 81 — spawn, เก็บ, นอน, summary — manual 2026-05-18
- [x] Winter วัน 81: เก็บบางชิ้น → Save & Quit → reload คงตำแหน่ง · ไม่ reroll (`Spawn skipped`) — manual 2026-05-18
- [x] ตาย dungeon → death panel → กลับบ้าน — winter + farm plots ไม่เพี้ยน (`747c9a2` re-verify) — manual 2026-05-18
- [x] Farm FP001: ปลูก → รดน้ำ/เติมบัว → นอน (วันไม่กระโดด) → เก็บเกี่ยว → Save & Quit — manual 2026-05-18
- [x] Test Runner EditMode: **305/307** (2 skipped) · PlayMode **40/40** — 2026-05-18
