# 🎣 Phase 1 — Lake Zone Integration Checkpoints
> Branch: `pr-1` · เริ่ม: 2026-05-20 · **🎉 Phase 1 Lake Zone §L1–§L10 — OFFICIAL CLOSE (มิ้ว 2026-05-20)** · EditMode **309/309** · PlayMode **44/44**

> **Path B — §L1 + §L2 OFFICIAL CLOSE (มิ้ว 2026-05-20):** ItemDB fish + `FishingSystem` core — EditMode **267/267** · PlayMode **44/44** · runtime `_FishingTest` + `[FishTest]` + Inventory ยืนยันแล้ว
>
> **§L3 OFFICIAL CLOSE (มิ้ว 2026-05-20):** `FishingMiniGameUITests` **6/6** · EditMode **273/273** · PlayMode **44/44** (ยืนยัน operator) · **ไม่มีโซนทะเลสาบ** — manual แบบกด Space / hint บนจอ **เลื่อนไป §L4+** เมื่อมี scene + UI hook
>
> **§L4 OFFICIAL CLOSE (มิ้ว 2026-05-20):** `FishingSpotTests` **3/3** · EditMode **276/276** · PlayMode **44/44** — manual L4.4–L4.5 **เลื่อน §L8** (LakeZone + trigger จริง)
>
> **§L5 OFFICIAL CLOSE (มิ้ว 2026-05-20):** `FishingDayNightTests` **3/3** · EditMode **279/279** · PlayMode **44/44** · manual **L5.2 ผ่านที่ §L10.6** (Lake กลางคืน · Night 20:45 · F+Space บนสะพาน)
>
> **§L6 EditMode (agent 2026-05-20):** `FishingRandomEventTests` **3/3** · EditMode **282/282** — manual L6.4 **เลื่อน** จนมี catch flow + `[I]`
>
> **§L6 OFFICIAL CLOSE (มิ้ว 2026-05-20):** `FishingRandomEvent` + tests · EditMode **282/282** · PlayMode **44/44** (ยืนยัน operator) · manual L6.4 **เลื่อน**
>
> **§L7 OFFICIAL CLOSE (มิ้ว 2026-05-20):** `NolandShopData` + `ItemDB` `Noland*` + `NolandShopTests` **2/2** · EditMode **284/284** · PlayMode **44/44** (ยืนยัน operator Test Runner) · manual L7.3–L7.5 **เลื่อน** จนมี LakeZone + Noland interact
>
> **§L8.1 OFFICIAL CLOSE (มิ้ว 2026-05-20):** `LakeZone` ใน Build Settings · `LakeZoneBuildSettingsTests` **1/1** · EditMode **285/285** · PlayMode **44/44** (ยืนยัน operator Test Runner) → ไป **L8.2**
>
> **§L8.2 OFFICIAL CLOSE (มิ้ว 2026-05-20):** Forest → Lake E · `LakeZoneNavigationTests` **2/2** · `LakeZoneLayoutTests` · EditMode **297/297** · PlayMode **44/44**
>
> **§L8.3 OFFICIAL CLOSE (มิ้ว 2026-05-20):** Lake → Forest หน้า **LakeZoneGate** · spawn bridges (`ZoneWarpSpawn*` · `ForestZoneLakeReturnSpawnFinalizeBridge`)
>
> **§L8-HUB OFFICIAL CLOSE (มิ้ว 2026-05-20):** Main → CityIndoor หน้า **CityExitDoor** · Main → Forest หน้า **ForestExitPortal** · CommercialZone **72×22** (`CityIndoorCommercialZoneLayoutRules` · `CityIndoorMainHubSpawnFinalizeBridge`)
>
> **§L8.4 OFFICIAL CLOSE (มิ้ว 2026-05-20):** Pause → Save & Quit → Play — ตำแหน่งคงใน **LakeZone** · **ForestZone** · **CityIndoor (โซนการค้า)** · **Main** · `PlayerPositionSaveBridge` + `PauseMenuSetup`
>
> **§L8.5 OFFICIAL CLOSE (มิ้ว 2026-05-20):** วน Main ↔ City ↔ Forest ↔ Lake · Player ตัวเดียว · ไม่ duplicate HUD/InteractionManager · warp ถูกทุกจุด
>
> **§L9 OFFICIAL CLOSE (มิ้ว 2026-05-20):** Run All EditMode **297/297** · PlayMode **44/44** (operator Test Runner ยืนยัน)
>
> **§L10 OFFICIAL CLOSE (มิ้ว 2026-05-20):** L10.1–**L10.6** manual ผ่านครบ · UI **English** · EditMode **309/309** · PlayMode **44/44**
>
> **🎉 Phase 1 Lake Zone (§L1–§L10) — OFFICIAL CLOSE** · **Phase Dungeon (§Dg1–§Dg13) — OFFICIAL CLOSE** (มิ้ว 2026-05-21 · **391/391** · **44/44** · `PHASE_Dungeon_Integration_Checkpoints.md`)
>
> **Post–P3 re-verify OFFICIAL CLOSE (มิ้ว 2026-05-22):** Lake §L1–§L10 — `POST_PHASE3_Parallel_Integration_Checkpoints.md` Track A

---

## กฎ (เหมือน Integration_Checkpoints.md หลัก)

- แก้โค้ดเฉพาะจุดที่ checkpoint ล้ม — **ห้าม rewrite ทั้งไฟล์**
- ระบบใหม่ → **ไฟล์ใหม่** ไม่แก้ระบบเดิม
- **ห้ามแตะ frozen:** `GameBootstrapper`, `SaveSystem`, `LedgerSystem`, `InventorySystem`, `MarketSystem`, `NpcShopSystem` core
- test ทีละระบบ → verify runtime → STOP

---

## สรุปความคืบหน้า

| ระบบ | EditMode | Manual | สถานะ |
|------|----------|--------|--------|
| §L1 ItemDB — fish items | [x] | [x] | **OFFICIAL CLOSE** (2026-05-20 · `FishingItemDbTests` · EditMode baseline 262 → รวม L1) |
| §L2 FishingSystem core (rarity roll) | [x] | [x] | **OFFICIAL CLOSE** (2026-05-20 · `FishingSystemTests` 5/5 · EditMode **267/267** · PlayMode **44/44** · runtime `[FishTest]` + Inventory) |
| §L3 FishingMiniGameUI (timing bar) | [x] | [x] | **OFFICIAL CLOSE** (2026-05-20 · `FishingMiniGameUITests` 6/6 · **273/273** · PlayMode **44/44** · ไม่มี Lake — L3.4–L3.6 ในเกม → §L4+) |
| §L4 FishingSpot (trigger + scene) | [x] | [x] | **OFFICIAL CLOSE** (2026-05-20 · `FishingSpotTests` 3/3 · **276/276** · PlayMode **44/44** · manual L4.4–L4.5 → §L8) |
| §L5 Day/Night fishing bonus | [x] | [x] | **OFFICIAL CLOSE** (2026-05-20 · `FishingDayNightTests` 3/3 · manual **L5.2 → L10.6 ผ่าน**) |
| §L6 Random Event (หอย/ปลาดาว) | [x] | [x] | **OFFICIAL CLOSE** (2026-05-20 · `FishingRandomEventTests` 3/3 · **282/282** · PlayMode **44/44** · manual L6.4 → Lake/catch) |
| §L7 Noland NPC Shop | [x] | [x] | **OFFICIAL CLOSE** (2026-05-20 · `NolandShopTests` 2/2 · **284/284** · PlayMode **44/44** · manual L7.3–L7.5 → Lake/Noland scene) |
| §L8 LakeZone scene + navigation | [x] | [x] | **OFFICIAL CLOSE** (2026-05-20 · L8.1–L8.5 + hub · **297/297** · **44/44**) |
| §L9 Full regression | [x] | [x] | **OFFICIAL CLOSE** (2026-05-20 · **297/297** · **44/44**) |
| **Phase 1 Lake Zone (รวม §L1–§L10)** | [x] | [x] | **🎉 OFFICIAL CLOSE** (2026-05-20 · **309/309** · **44/44**) |
| §L10 Lake Content (playable) | [x] | [x] | **OFFICIAL CLOSE** (มิ้ว · L10.1–**L10.6** ครบ) |

---

## §L1 — ItemDB fish items

**Scope:** เพิ่ม fish items, หอยทะเล, ปลาดาว ใน `ItemDB.json` — **ไม่แก้ logic ของ ItemDB loader**

**Items ที่ต้องเพิ่ม:**

| item_id | name | rarity | sellPrice |
|---------|------|--------|-----------|
| fish_red | ปลาแดง | common | 9G |
| fish_carp | ปลาคาร์ป | common | 13G |
| fish_gold | ปลาทอง | rare | 45G |
| fish_marlin | ปลากระโทง | rare | 63G |
| fish_dragon | ปลามังกร | legendary | 270G |
| fish_sword | ปลาดาบ | legendary | 225G |
| shell | หอยทะเล | common | 13G |
| starfish | ปลาดาว | rare | 90G |

**Fixture:** `FishingItemDbTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| L1.1 | fish items โหลดได้จาก ItemDB ไม่มี null | `FishingItemDbTests` | — |
| L1.2 | sellPrice ถูกต้องทุก item | `FishingItemDbTests` | — |
| L1.3 | rarity field ถูกต้อง (common/rare/legendary) | `FishingItemDbTests` | — |

**Unity filter:** `FishingItemDbTests`

**STOP §L1 — OFFICIAL CLOSE (มิ้ว 2026-05-20):** `FishingItemDbTests` ผ่าน · EditMode **262/262** (ช่วง L1) · PlayMode **44/44** · operator verify Test Runner

**บันทึกรัน:** `FishingItemDbTests` 3/3 · EditMode ทั้งชุดหลัง L1 **262/262** ผ่าน

---

## §L2 — FishingSystem core (rarity roll)

**Scope:** `FishingSystem.cs` ใหม่ — rarity roll, drop rate, inventory integration
**ห้ามแตะ:** `InventorySystem` core

**Fixture:** `FishingSystemTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| L2.1 | Common ~78–82% (10k rolls) | `RollFish_CommonRate_IsCorrectDistribution` | — |
| L2.2 | Rare ~16–20% (10k rolls) | `RollFish_RareRate_IsCorrectDistribution` | — |
| L2.3 | Legendary ~1–3% (10k rolls) | `RollFish_LegendaryRate_IsCorrectDistribution` | — |
| L2.4 | itemId จาก roll อยู่ใน ItemDB | `RollFish_ReturnsValidItemId` | — |
| L2.5 | `GrantFishToInventory` → inventory +1 | `GrantFish_AddsItemToInventory` | runtime `_FishingTest` + `[I]` Carp x1 (มิ้ว 2026-05-20) |

**Unity filter:** `FishingSystemTests`

**STOP §L2 — OFFICIAL CLOSE (มิ้ว 2026-05-20):** `FishingSystemTests` **5/5** · EditMode **267/267** · PlayMode **44/44** · Console `[FishTest] rolled: fish_carp` (ตัวอย่างรัน) + granted + Inventory ยืนยัน → ไป §L3

**Runtime verify (ชั่วคราว — ห้าม commit):** `FishingSystemRuntimeTest.cs` — ปิดแล้วตาม checklist · หลัง verify แล้ว **ลบ GO `_FishingTest` + ลบสคริปต์ชั่วคราว** ก่อน commit · `.git/info/exclude` ใช้กันเผลอ stage (เฉพาะเครื่องที่ตั้งค่าไว้)

**บันทึกรัน:** `FishingSystemTests` 5/5 · EditMode **267/267** · หมายเหตุ CLI: อย่าใส่ `-quit` คู่กับ `-runTests` ก่อนรันเทส (Unity ปิดก่อนรันได้)

---

## §L3 — FishingMiniGameUI (timing bar)

**Scope:** `FishingMiniGameUI.cs` ใหม่ — green zone width, hit test, miss/hint — **ไม่แตะ UI เดิม / ไม่แตะ `FishingSystem.cs`**
**หมายเหตุ:** `FishRarity` ยังไม่มีใน `FishingSystem.cs` — ประกาศใน `FishingMiniGameUI.cs` เป็นจุดเดียว (พร้อมย้าย/แชร์ภายหลังเมื่อ `FishingSystem` อ้าง rarity แบบ enum)

**Fixture:** `FishingMiniGameUITests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| L3.1 | GreenZone Common = 35% | `GreenZoneWidth_Common_Is35Percent` | — |
| L3.2 | GreenZone Rare = 20% | `GreenZoneWidth_Rare_Is20Percent` | — |
| L3.3 | GreenZone Legendary = 10% | `GreenZoneWidth_Legendary_Is10Percent` | — |
| L3.4 | Hit เมื่อ indicator อยู่ใน green zone | `IsHit_IndicatorInsideGreenZone_ReturnsTrue` | **เลื่อน §L4+** (กด Space บน UI จริง — ยังไม่มีโซนทะเลสาบ) |
| L3.5 | Miss เมื่อ indicator นอก green zone | `IsHit_IndicatorOutsideGreenZone_ReturnsFalse` | **เลื่อน §L4+** |
| L3.6 | พลาด 3 ครั้ง → hint flag | `RegisterMiss_ThreeTimes_SetsHintFlag` | **เลื่อน §L4+** (hint text บน Canvas จริง) |

**Unity filter:** `FishingMiniGameUITests`

**STOP §L3 — OFFICIAL CLOSE (มิ้ว 2026-05-20):** EditMode **`FishingMiniGameUITests` 6/6** · Run All EditMode **273/273** · PlayMode **44/44** — ขอบเขต §L3 = logic API + EditMode ครบ · manual เกมจริง L3.4–L3.6 **บันทึกเป็นงาน §L4+** → ไป §L4

**บันทึกรัน:** `FishingMiniGameUITests` 6/6 · EditMode **273/273** · operator verify Test Runner (ภาพ 2026-05-20)

---

## §L4 — FishingSpot (trigger + scene placement)

**Scope:** `FishingSpot.cs` ใหม่ — `Collider2D` trigger, `FishRarity` โซน, `ShouldShowFishingPrompt` สำหรับ HUD กด **F** (placeholder ใน `Update`)  
**หมายเหตุ:** **`LakeZone.unity`** และ navigation ยังอยู่ **§L8** — รอบนี้ไม่สร้าง scene

**Fixture:** `FishingSpotTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| L4.1 | `FishingSpot_Common` → rarity Common | `FishingSpot_Common_DefinesRarityCommon` | — |
| L4.2 | `FishingSpot_Rare` → rarity Rare | `FishingSpot_Rare_DefinesRarityRare` | — |
| L4.3 | `FishingSpot_Legendary` → rarity Legendary | `FishingSpot_Legendary_DefinesRarityLegendary` | — |
| L4.4 | เดินเข้า trigger → แสดง prompt [F] | — | เห็น HUD / `ShouldShowFishingPrompt` หรือข้อความ "กด F เพื่อตกปลา" (เมื่อมี scene) |
| L4.5 | เดินออก trigger → ซ่อน prompt | — | prompt หาย / `ShouldShowFishingPrompt` = false |

**Unity filter:** `FishingSpotTests`

**STOP §L4 — OFFICIAL CLOSE (มิ้ว 2026-05-20):** `FishingSpotTests` **3/3** · Run All EditMode **276/276** · PlayMode **44/44** (ยืนยัน operator) · manual L4.4–L4.5 **เลื่อน §L8** → ไป §L5

**บันทึกรัน:** `FishingSpotTests` 3/3 · EditMode **276/276** ผ่าน

---

## §L5 — Day/Night fishing bonus

**Scope:** `FishingSystem` + `DayNightSystem` — Legendary rate +5% กลางคืน
**ห้ามแตะ:** `DayNightSystem.cs` (ระบบเดิม PASSED แล้ว)

**Fixture:** `FishingDayNightTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| L5.1 | กลางวัน `fish_dragon` ~1.5% (marginal) | `LegendaryRate_Day_DragonNearOnePointFivePercent` | — |
| L5.2 | กลางคืน `fish_dragon` ~6.5% (+night bonus) | `LegendaryRate_Night_DragonNearSixPointFivePercent` | **ผ่าน (มิ้ว · §L10.6)** — Lake กลางคืน · HUD **Night** · F+Space บนสะพาน |
| L5.3 | `DayNightSystem` = null → roll ได้ ไม่ crash | `DayNightSystem_Null_DoesNotThrowAndRolls` | — |

**Unity filter:** `FishingDayNightTests`

**STOP §L5 — OFFICIAL CLOSE (มิ้ว 2026-05-20):** `FishingDayNightTests` **3/3** · Run All **279/279** · PlayMode **44/44** · manual L5.2 **ผ่าน §L10.6** → ไป §L6

**บันทึกรัน:** `FishingDayNightTests` 3/3 · EditMode **279/279** · night bonus `2f/30f` บน `legTotal` เพื่อ `fish_dragon` ≈ 6.5% · operator ยืนยัน Test Runner **279** + PlayMode **44** (ภาพ 2026-05-20)

---

## §L6 — Random Event (หอย/ปลาดาว)

**Scope:** `FishingRandomEvent.cs` ใหม่ — ความน่าจะเป็นรวม **15%** (`shell` **10%** + `starfish` **5%**) · ยัง **ไม่ผูก** เข้า `FishingSystem.RollFishItemId` (รอ flow ตกปลาจบใน Lake)

**Fixture:** `FishingRandomEventTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| L6.1 | special รวม ~13–17% (40k rolls) | `RandomEvent_TotalSpecialRate_IsNearFifteenPercent` | — |
| L6.2 | เมื่อ special → id อยู่ใน ItemDB | `RandomEvent_WhenSpecial_DropsShellOrStarfishInItemDb` | — |
| L6.3 | เมื่อ special → shell ~2/3 ของ special | `RandomEvent_WhenSpecial_ShellRoughlyTwoThirdsOfSpecials` | — |
| L6.4 | item เข้า Inventory ถูกต้อง | — | เห็น หอย/ปลาดาว ใน `[I]` (เลื่อน — ผูก `GrantFishToInventory` ตอนมี catch flow) |

**Unity filter:** `FishingRandomEventTests`

**STOP §L6 — OFFICIAL CLOSE (มิ้ว 2026-05-20):** `FishingRandomEventTests` **3/3** · Run All **282/282** · PlayMode **44/44** (ยืนยัน operator) · manual L6.4 **เลื่อน** → ไป §L7

**บันทึกรัน (agent 2026-05-20):** `FishingRandomEvent` · `FishingRandomEventTests` 3/3 · EditMode **282/282** · operator ยืนยัน **282** + PlayMode **44** (ภาพ 2026-05-20)

---

## §L7 — Noland NPC Shop

**Scope:** `NolandShopData.cs` ใหม่ — ใช้ `NpcShopSystem` เดิม ไม่แก้ core
**ห้ามแตะ:** `NpcShopSystem`, `MarketSystem`, `LedgerSystem`

**Fixture:** `NolandShopTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| L7.1 | NolandShopData มีสินค้าครบ 5 รายการ | `NolandShopTests` | — |
| L7.2 | ราคาถูกต้องทุก item (เบ็ดธรรมดา 30G ฯลฯ) | `NolandShopTests` | — |
| L7.3 | ซื้อเบ็ดธรรมดา → ทองลด 30G · เบ็ดเข้า Inventory | — | **เลื่อน §L8+** (กด E ที่ Noland — ยังไม่มี NPC/scene) |
| L7.4 | ซื้อเบ็ดเงิน → Rare rate +5% ใช้ได้จริง | — | **เลื่อน §L8+** |
| L7.5 | Save & Quit → เบ็ดยังอยู่ใน Inventory | — | **เลื่อน §L8+** |

**Unity filter:** `NolandShopTests`

**STOP §L7 — OFFICIAL CLOSE (มิ้ว 2026-05-20):** `NolandShopTests` **2/2** · Run All **284/284** · PlayMode **44/44** (ยืนยัน operator) · manual L7.3–L7.5 **เลื่อน** จนมี LakeZone + Noland interact → **เริ่ม §L8**

**บันทึกรัน (agent 2026-05-20):** `NolandShopData` · `ItemDB` 5 รายการ `Noland*` · `NolandShopTests` 2/2 · EditMode **284/284** · operator ยืนยัน **284** + PlayMode **44** (ภาพ 2026-05-20) · batchmode: อย่าใส่ `-quit` คู่กับ `-runTests`

---

## §L8 — LakeZone scene + navigation

> **สถานะ (มิ้ว 2026-05-20):** **L8.1–L8.4 + hub spawn ปิดแล้ว** · ถัดไป **L8.5** (transition ไม่ duplicate) → **§L9** regression · **ห้าม** แก้ `ForestZone.unity` / `ZoneSceneTeleport` / `ZoneNavContext` core

**Scope:** `LakeZone.unity` scene ใหม่ + trigger เข้าจาก ForestZone
**ห้ามแตะ:** `ForestZone.unity`, `ZoneSceneTeleport`, `ZoneNavContext` core

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| L8.1 | LakeZone อยู่ใน Build Settings | `LakeZoneBuildSettingsTests` | File → Build Settings → เห็น LakeZone (ยืนยัน operator) |
| L8.2 | เดินเข้า trigger ใน ForestZone → โหลด LakeZone | `LakeZoneNavigationTests` · `LakeZoneLayoutTests` | ForestZone ป่าใหญ่ → **LakeZoneGate** กลางล่าง → **E** → LakeZone ทะเลทราย+**SeaZone** |
| L8.3 | ออกจาก LakeZone → กลับ ForestZone ถูก position | `LakeZoneLayoutTests` | LakeZone → **LakeForestExitGate** (เขียว) → **E** → Forest หน้า **LakeZoneGate** |
| L8.4 | Save & Quit ใน LakeZone → reload → position ถูก | manual | ตำแหน่งคง |
| L8.5 | ไม่มี HUD/player/manager duplicate หลัง transition | manual | Console ไม่แดง |
| L8.H1 | Main → CityIndoor — spawn หน้า **CityExitDoor** | `CityIndoorCommercialZoneLayoutRulesTests` | CommerceHubGate → E → ไม่กลางแมพ (**มิ้ว ผ่าน**) |
| L8.H2 | Main → ForestZone — spawn หน้า **ForestExitPortal** | `LakeZoneLayoutTests` (spawn resolve) | ForestZoneGate → E → ไม่กลางแมพ (**มิ้ว ผ่าน**) |
| L8.H3 | CommercialZone ขยาย **72×22** (เท่า ForestTrail) | `CityIndoorCommercialZoneLayoutRulesTests` | พื้นโซนการค้ากว้าง (**มิ้ว ผ่าน**) |

**Unity filter (L8.1):** `LakeZoneBuildSettingsTests` · **(L8.2):** `LakeZoneNavigationTests` · **(L8 layout/spawn):** `LakeZoneLayoutTests` · **(hub/commercial):** `CityIndoorCommercialZoneLayoutRulesTests`

**STOP §L8.3 — OFFICIAL CLOSE (มิ้ว 2026-05-20):** Lake → Forest หน้า **LakeZoneGate** · `LakeForestExitWarp` · `ZoneWarpSpawnPositionResolver` · `ForestZoneLakeReturnSpawnFinalizeBridge` · EditMode **297/297** · PlayMode **44/44**

**STOP §L8.2 — OFFICIAL CLOSE (มิ้ว 2026-05-20):** Forest → Lake · `LakeZoneNavigationTests` **2/2** · `LakeZoneGate` runtime · มิ้วยืนยันในเกม

**STOP §L8-HUB — OFFICIAL CLOSE (มิ้ว 2026-05-20):** `CommerceHubWarp` + `ForestZoneWarp` → `ZoneWarpSpawnKind` (`CityFromMain` / `ForestFromMain`) · `CityIndoorMainHubSpawnFinalizeBridge` · Commercial **72×22** · manual CZ-2 / FZ-M / FZ-L ผ่านทั้งสาม

**บันทึกรัน L8.2:** `ForestLakeZoneEntryWarp` · `ForestLakeZoneEntryBootstrap` (สร้าง gate ใน `SceneManager.sceneLoaded` — หลีกเลี่ยง race กับ `ForestZoneSceneBootstrap`) · ไม่แตะ `ForestZone.unity` / `ZoneSceneTeleport`

**STOP §L8.1 — OFFICIAL CLOSE (มิ้ว 2026-05-20):** `LakeZoneBuildSettingsTests` **1/1** · Run All **285/285** · PlayMode **44/44** (ยืนยัน operator) · `LakeZone.unity` + `.meta` · `EditorBuildSettings` → ไป **L8.2**

**บันทึกรัน:** agent: `LakeNavContext` · `LakeZoneBuildSettingsTests` 1/1 · operator: EditMode **285** + PlayMode **44** (ภาพ 2026-05-20)

**บันทึกรัน L8.3/spawn (agent 2026-05-20):** `ZoneWarpSpawnKind` · `ZoneWarpSpawnPositionResolver` · `ZoneWarpSpawnLateApplyBridge` · `ForestZoneLakeReturnSpawnFinalizeBridge` · `CityIndoorMainHubSpawnFinalizeBridge` · `ForestZoneExpandedLayoutRules` / `CityIndoorCommercialZoneLayoutRules` — ไม่แตะ `ZoneSceneTeleport` core

**STOP §L8.4 — OFFICIAL CLOSE (มิ้ว 2026-05-20):** Save & Quit แล้ว Play — ฮีโร่คงตำแหน่งใน LakeZone · ForestZone · CityIndoor · Main · EditMode **297/297** · PlayMode **44/44** (operator ยืนยัน)

**บันทึกรัน L8.4:** `PlayerPositionSaveBridge` · `PauseMenuSetup` (CaptureAndSave ตอน quit) · `PlayerPositionRestoreBridge` (restore หลัง bootstrap) — ไม่แตะ `SaveSystem` core

**STOP §L8.5 — OFFICIAL CLOSE (มิ้ว 2026-05-20):** Main→City→Main · Main→Forest→Lake→Forest→Main · Hierarchy: Player ตัวเดียว · InteractionManager ไม่ซ้ำ · ไม่ค้างเมนู

**STOP §L8 (ทั้งเฟส) — OFFICIAL CLOSE (มิ้ว 2026-05-20):** L8.1–L8.5 + hub spawn/commercial ครบ

---

## §L9 — Full regression

| Platform | ผลที่คาด | ผลจริง (มิ้ว 2026-05-20) |
|----------|---------|-------------------------|
| EditMode Run All | **297/297** | **297/297** ✅ |
| PlayMode Run All | **44/44** | **44/44** ✅ |

**Unity filter:** Run All (EditMode) · Run All (PlayMode) · หรือ `LakeZone` + `Fishing` + `MultiSceneZoneIntegrationTests`

**STOP §L9 — OFFICIAL CLOSE (มิ้ว 2026-05-20):** ไม่มี regression · operator ยืนยัน Test Runner

---

## 🎉 Phase 1 Lake Zone — OFFICIAL CLOSE

| รายการ | สถานะ |
|--------|--------|
| §L1–§L7 Fishing + Noland data | **CLOSE** |
| §L8 LakeZone + navigation + spawn + save | **CLOSE** |
| §L9 Regression | **CLOSE** |
| §L10 Lake playable (shop · bridge · beach · fish food · **night fish**) | **CLOSE** (มิ้ว 2026-05-20 · L10.1–L10.6) |
| Baseline สุดท้าย | EditMode **309/309** · PlayMode **44/44** |

---

## §L10 — Lake Zone Content (Playable)

> **Scope (agent 2026-05-20):** ไฟล์ใหม่ — `LakeZoneContentLayoutRules` · `LakeZoneContentBootstrap` · `NolandLakeMerchantNpc` · `FishingSpotLakeDriver` · `FishingLakePlaySession` · แตะเฉพาะจุด: `NpcMerchantShopKind` · `ItemDatabase` tag · `ItemDB.json` npcShopId · `NpcShopPanel` title

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| L10.1 | ร้านอุปกรณ์ตกปลา → **E** เข้า interior → Noland เดินในร้าน → **E** เปิด Panel ซื้อของ | `LakeZoneContentLayoutTests` · `NolandShopTests` · `LakeNolandShopInteriorRulesTests` | Lake → ร้านน้ำตาลซ้าย → **E** ประตู → ในร้าน **E** ที่ Noland → ซื้อเบ็ด → `[I]` → **E** ออกที่ **Exit_Door** → กลับ **LakeZone** (ไม่ใช่ CityIndoor) |
| L10.2 | สะพาน **LakeFishingBridge** ยื่นเข้า **SeaZone** | `LakeZoneContentLayoutTests` | เห็นสะพานไม้จากทรายไปทะเล |
| L10.3 | สะพาน — **F** + **Space** ตกปลา | `LakeFishingBridgeCastRulesTests` | **ผ่าน (มิ้ว)** — ไม่มีจุดสีม่วง/ฟ้า/เหลืองกลางน้ำ (ซ่อน rarity spot) |
| L10.4 | ชายหาด — **E** เก็บหอย/ปลาดาว | `LakeBeachMaterialLayoutRulesTests` | **ผ่าน (มิ้ว)** |
| L10.5 | `[I]` fish food → **Use** scatter (shore/bridge) | `LakeFishFoodUseRulesTests` | **ผ่าน (มิ้ว)** · UI English |
| L10.6 | กลางคืนใน Lake — **F** + **Space** ตกปลา (L5.2 night bonus) | `FishingDayNightTests` | **ผ่าน (มิ้ว)** — HUD **Night** (เช่น 20:45) · สะพาน · เหยื่อจาก Noland · ตกปลาได้ |

**Unity filter:** `LakeZoneContentLayoutTests` · `NolandShopTests` · `LakeNolandShopInteriorRulesTests` · `LakeFishingBridgeCastRulesTests` · `LakeBeachMaterialLayoutRulesTests` · `LakeFishFoodUseRulesTests`

**§L10 OFFICIAL CLOSE (มิ้ว 2026-05-20):** ร้าน Noland · สะพาน F+Space · ชายหาด E · โปรยอาหารปลา · **กลางคืนตกปลา (L10.6)** · Save&Quit (§L8.4) · UI English

**เลื่อน (polish ไม่บล็อก):** warning font `\U0001F504` ใน CooldownText

---

## §L10 — OFFICIAL CLOSE (สรุป)

| รายการ | สถานะ |
|--------|--------|
| §L10.1–L10.6 manual | **ผ่าน (มิ้ว)** |
| L10.6 night fishing (L5.2) | **ผ่าน (มิ้ว)** |
| EditMode | **309/309** |
| PlayMode | **44/44** |
| Phase 1 Lake Zone | **สมบูรณ์ (Plan B playable)** |

**Dungeon:** `PHASE_Dungeon_Integration_Checkpoints.md` — **OFFICIAL CLOSE** (2026-05-21 · §Dg1–§Dg13 · **391/391** · **44/44**)

**Phase 3 + Post–P3:** `PHASE3_Integration_Checkpoints.md` · `POST_PHASE3_Parallel_Integration_Checkpoints.md` — **OFFICIAL CLOSE** (2026-05-22)

---

## บันทึกการรัน

| วันที่ | Branch | § | EditMode | PlayMode | Manual | ผู้ทดสอบ |
|--------|--------|---|----------|----------|--------|----------|
| 2026-05-20 | `pr-1` | §L7 | **284/284** | **44/44** | L7.3–L7.5 เลื่อน | มิ้ว (Test Runner) |
| 2026-05-20 | `pr-1` | §L8.1 | **285/285** | **44/44** | Build Settings + Test Runner | มิ้ว |
| 2026-05-20 | `pr-1` | §L8.2 | `LakeZoneNavigationTests` 2/2 (คาด Run All **287**) | — | Forest→Lake E | agent |
| 2026-05-20 | `pr-1` | §L8.2 | **297/297** | **44/44** | Forest→Lake E | มิ้ว |
| 2026-05-20 | `pr-1` | §L8.3 | **297/297** | **44/44** | Lake→Forest spawn | มิ้ว |
| 2026-05-20 | `pr-1` | §L8-HUB | **297/297** | **44/44** | Main→City/Forest spawn + Commercial 72×22 | มิ้ว |
| 2026-05-20 | `pr-1` | §L8.4 | **297/297** | **44/44** | Save&Quit 4 โซน (Lake/Forest/City/Main) | มิ้ว |
| 2026-05-20 | `pr-1` | §L8.5 | **297/297** | **44/44** | Main↔City↔Forest↔Lake · ไม่ duplicate | มิ้ว |
| 2026-05-20 | `pr-1` | §L9 | **297/297** | **44/44** | Run All Test Runner | มิ้ว |
| 2026-05-20 | `pr-1` | **Phase 1** | **297/297** | **44/44** | §L1–§L9 OFFICIAL CLOSE | มิ้ว |
| 2026-05-20 | `pr-1` | §L10 | **300/300** | — | ร้าน+สะพาน+spot EditMode | agent |
| 2026-05-20 | `pr-1` | §L10 L10.1 fix | **302/302** | — | Noland interior + exit→Lake | agent |
| 2026-05-20 | `pr-1` | §L10 L10.3–L10.5 | **309/309** | **44/44** | สะพาน · ชายหาด · fish food · English UI | มิ้ว |
| 2026-05-20 | `pr-1` | **§L10 + Phase 1** | **309/309** | **44/44** | **OFFICIAL CLOSE** | มิ้ว |
| 2026-05-20 | `pr-1` | §L10.6 | **309/309** | **44/44** | Lake กลางคืน · Night · F+Space สะพาน · L5.2 manual | มิ้ว |
| 2026-05-20 | `pr-1` | **Phase 1 FINAL** | **309/309** | **44/44** | §L1–§L10 + L10.6 — **จบ Phase 1** | มิ้ว |
