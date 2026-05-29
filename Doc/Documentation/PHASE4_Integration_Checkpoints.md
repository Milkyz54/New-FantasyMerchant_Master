# Phase 4 — Integration Checkpoints (active)

> **หลัก:** [`PHASE4_Integration_Checkpoints_FINAL.md`](PHASE4_Integration_Checkpoints_FINAL.md)

## §U1 — Core Utilities — **OFFICIAL CLOSE** (มิ้ว 2026-05-22)

| | |
|--|--|
| EditMode | **UtilitiesU1Tests 15/15** |
| PlayMode | **44/44** (regression) |
| Manual §U1-12/13 | รอมิ้ว runtime (ไม่บล็อกปิด §U1) |

---

## §U2 — MikChang Shop + Blueprint — **OFFICIAL CLOSE** (มิ้ว 2026-05-20)

| | |
|--|--|
| EditMode | **452/452** · `UtilitiesU2Tests` **11/11** |
| PlayMode | **44/44** (regression) |
| Runtime | มิ้ว confirm — ซื้อ · กระเป๋า (I) · Place commercial pad · marker/ghost เห็นชัด |

| Code (ใหม่) | `MikChangShop` · `MikChangShopPanel` · `MikChangShopInteractable` · `MikChangShopInventoryBridge` · `MikChangShopLedgerBridge` · `UtilityBlueprintInventorySyncBridge` · `UtilityBuildingPlacementVisualBridge` · `UtilityBlueprintPlacementGateBridge` · `BuildingPlacementSystem` |
| Data | `BuildingDB.json` — UT001–UT004 |
| แตะเดิม (จุดเดียว) | `BuildingSystem.TryPlaceFromInventory` · `BuildingPlacementMode.CreateGhost` (UT ghost) · **ไม่แตะ** `LedgerSystem` · **ไม่แตะ** `InventorySystem` |

**Stop — §U2 ปิดแล้ว · ถัดไป §U3**

---

## §U3 — Popup (Tooltip + InfoPanel) — **OFFICIAL CLOSE** (มิ้ว confirm)

| | |
|--|--|
| EditMode | **459/459** · `UtilitiesU3Tests` **8/8** |
| PlayMode | **44/44** |
| Runtime | ร้าน MikChang · คลิกขวา Info · Buy · pad Tooltip · ไม่ซ้อน popup |

| Code | `UtilityTooltip` · `UtilityInfoPanel` · `UtilityPopupManager` · `UtilityBlueprintInfoCatalog` · `MikChangShopRowPopupBridge` |

**Stop — §U3 ปิดแล้ว**

---

## §U5 — คลิกอาคาร · Store in bag · Save/Sleep · UT001–UT004 — **OFFICIAL CLOSE** (มิ้ว 2026-05-22)

| | |
|--|--|
| EditMode | **475/475** · `UtilitiesU5Tests` **6/6** · `UtilityUbPlacementSleepTests` **3/3** · `CommercialPadPlacedBuildingStoreTests` **2/2** · `PlacedBuildingPanelClickSuppressTests` **1/1** |
| PlayMode | **44/44** (regression) |
| Runtime | มิ้ว confirm Q1–Q6 — วางบน pad · คลิกซ้าย panel · Store in bag · MikChang Sell · Save&Quit · Sleep |

### Manual sign-off (มิ้ว)
| # | รายการ | ผล |
|---|--------|-----|
| A1–A3, B1 | Visual + hover | ✅ |
| C1–C5 | คลิก · panel ไม่เด้งหลังวาง · Store in bag (EN) | ✅ |
| D3 | MikChang Sell | ✅ |
| E1–E3 | Save & Quit โหลดกลับ | ✅ |
| F2–F3 | UI / Esc | ✅ |
| Q1–Q4 | Store in bag + Save&Quit ไม่คืน pad | ✅ |
| Q5–Q6 | Sleep คง markers · เก็บเข้ากระเป๋าหลัง Sleep | ✅ |

| Code (ใหม่ §U5) | `UtilityPlacedBuildingClickRouter` · `CommercialPadPlacedBuildingPanel` · `PlacedBuildingStoreConfirmPanel` · `UtilityPlacedBuildingSaveBridge` (+ merge/filter/sleep capture) · `UtilityUbServicesRuntimeBridge` · `MikChangShopBlueprintSellBridge` |
| UX | คลิกซ้าย marker (ไม่ hover) · ปุ่ม **Store in bag** + confirm · ภาษาอังกฤษ |

**Stop — §U5 ปิดแล้ว (ก่อน §U4 ในลำดับทำงานจริง)**

---

## §U6-UI — Upgrade preview + ปุ่ม Upgrade — **OFFICIAL CLOSE** (มิ้ว 2026-05-20)

| | |
|--|--|
| EditMode | **480/480** · `UtilityPlacedBuildingUpgradePreviewTests` · `CommercialPadPlacedBuildingUpgradePreviewTests` · `UtilityUaPhaseSyncBridgeTests` · `UtilityPlacedBuildingTierSessionTests` |
| PlayMode | **44/44** (regression) |
| Save/Sleep | ✅ (§U5 Q1–Q6 + U6-UI-4) |

| Bug fix | Tier ไม่รีเซ็ตเมื่อเปิด panel ซ้ำ (`UtilitiesManager` init guard) · `CaptureAndSave` หลัง upgrade · Phase 2 sync เมื่อ UT001+UT002 built |

| Code (ใหม่) | `UtilityPlacedBuildingUpgradePreviewBridge` · `CommercialPadPlacedBuildingUpgradePreviewBridge` · `UtilityPlacedBuildingUpgradeButtonBridge` · `CommercialPadPlacedBuildingUpgradeButtonBridge` · `UtilityUaPhaseSyncBridge` |
| แตะเดิม (จุดเดียว) | `UtilitiesManager` · `UtilityBlueprintRegistry.MarkBuilt` · `UtilityServicePanel` / `CommercialPadPlacedBuildingPanel` (refresh + click เท่านั้น) |

### Manual sign-off (มิ้ว)
| # | รายการ | ผล |
|---|--------|-----|
| U6-UI-1 | UT001 T1 → preview T2 + 8,000G | ✅ |
| U6-UI-2 | Commercial → preview upgrade | ✅ |
| U6-UI-3 | T1→T2 แล้วคลิกซ้าย → Tier 2 · ปุ่ม Tier 3 | ✅ |
| U6-UI-4 | Save&Quit / Sleep หลังอัปเกรด → Tier คง | ✅ |

**Stop — §U6-UI ปิดแล้ว · ถัดไป §U4**

---

## §U4 — Water + Transport (§U-B) — **OFFICIAL CLOSE** (มิ้ว 2026-05-22)

| | |
|--|--|
| EditMode | `UtilitiesU4Tests` **15/15** · `FarmUtilityWaterGrowthRulesTests` **2/2** · `UtilityUbPlacementSleepTests` **4/4** · Run All **502/502** |
| PlayMode | **44/44** (regression) |

| Code (ใหม่) | `UtilityUbServicesAccessBridge` · `UtilityUbHappinessAggregateBridge` · `UtilityUbPlacementGateRules` · `FishingUtilityWaterLegendaryBridge` · `PedestrianUtilityTransportScaleRules` · `CityPassiveIncomeUtilityWaterBridge` · `FarmUtilityWaterGrowthRules` · `FarmUtilityWaterGrowthPromptRules` · `FarmUtilityWaterGrowthNoticeBridge` · `UtilityPlacedBuildingPlacementPersistBridge` · `UtilityPlacedBuildingLeaveCityCaptureBridge` · `FishingUtilityWaterLegendaryHudBridge` · `EditorPlayLakeBaitGrant` |
| แตะเดิม (จุดเดียว) | `FarmSystem` · `FarmPlotWorldInteract` · `FishingSystem` · `PassiveIncomeSystem` · `EconomyDashboardRuntimeUiBridge` (Tourism line) · `EconomyDashboardUtilityTourismBridge` · `PedestrianDayNightMultiplier` · `BuildingPlacementSystem` · `UtilitiesManager` · `WaterService`/`TransportService` · `CityBuildingSystem` (method เดียว) · `UtilityBlueprintPlacementGateBridge` |

### Manual sign-off (มิ้ว)
| # | ทำ | ผล |
|---|-----|-----|
| U4-R1 | UT003/004 ไม่ปลดล็อกก่อน UT001+002 | ✅ (lock ที่ร้าน) |
| U4-R2 | Farm `· water ×… (T?)` + growth scale | ✅ (prompt · ไม่ใช่ลดวันใน CSV) |
| U4-R3 | Dashboard Tourism 24 → 43 · T1 → 52 · T2 ×1.2 | ✅ |
| U4-R4 | Lake legendary +2% (Water T3) | ✅ code (`UtilitiesU4Tests`) · Shift+B bait สำหรับมิ้วทด Lake ภายหลัง |
| — | Sleep / Save&Quit · Blueprint ไม่หาย | ✅ (persist bridges) |
| — | Dashboard [L] ก่อน/หลังอัปเกรด | ✅ |

**Stop — §U4 ปิดแล้ว · ถัดไป §U6 (เต็ม) · §U6 ปิดแล้ว → §U7**

---

## §U6 — Full Integration — **OFFICIAL CLOSE** (มิ้ว 2026-05-22)

| | |
|--|--|
| EditMode | **514/514** Run All · `UtilitiesU6Tests` **12/12** · `DayNightTests` **9/9** |
| PlayMode | **44/44** (regression) |

| Code (ใหม่ §U6) | `UtilityMaintenanceSyncBridge` · `UtilityHappinessDayAdvanceBridge` · `UtilityDayAdvanceBridge` · `EconomyDashboardUtilityMaintenanceBridge` · `EconomyDashboardCommercialMaintenanceRules` · `EconomyDashboardUtilityAlertBridge` · `UtilityNightMarketPowerRules` · `UtilityNightMarketNoticeRules` · `UtilityNightMarketNoticeBridge` · `UtilityBottomLeftNoticePanel` |
| แตะเดิม (จุดเดียว) | `CityScoreManager` (+`SetUtilityHappiness`) · `UtilitiesManager` (day advance) · `EconomyDashboardRuntimeUiBridge` (Maintenance ซ้าย · History ขวา) · `EconomyDashboardAlertRules` · `NightMarketController` · `UtilityBlueprintPlacementGateBridge` · `UtilityPlacedBuildingSaveBridge` · `UtilityPlacedBuildingUpgradeButtonBridge` |

> **UT001** = Power Station (ไฟฟ้า) — **ไม่ใช่** Night Market · Night Market เปิดได้เมื่อ UT001 Tier ≥ 1 + ช่วง 21:00–05:00  
> **Toast M4/M5:** `UtilityBottomLeftNoticePanel` (เพราะ `UIManager.ShowGlobalStatus` ซ่อนที่ runtime)

### Manual sign-off (มิ้ว)
| # | ทำ | ผล |
|---|-----|-----|
| U6-M1 | Sleep → Ledger หัก utility maintenance | ✅ |
| U6-M2 | Dashboard L — Maintenance ซ้าย · history ขวา · ไม่ทับ 7 วัน | ✅ |
| U6-M3 | อัป Tier → Tourism / alert ตรง tier | ✅ |
| U6-M4 | ไม่มีไฟฟ้า / T0 → toast + dashboard footer | ✅ (toast ซ้ายล่าง) |
| U6-M5 | UT001 T1+ · 21:00 → toast "Night Market open" | ✅ (log + toast มิ้ว) |

**Stop — §U6 ปิดแล้ว · ถัดไป §U7**

---

## §U7 — Final Regression — **OFFICIAL CLOSE** (agent 2026-05-22 · regression CLI)

| | |
|--|--|
| EditMode Run All | **514/514** — `Logs/u7-editmode-all.xml` |
| PlayMode Run All | **44/44** — `Logs/u7-playmode-all.xml` |

| # | Checkpoint | ผล | หลักฐาน |
|---|-----------|-----|---------|
| U7-1 | Phase 1 `FishingSystemTests` | ✅ **5/5** | `Logs/u7-1-fishing.xml` |
| U7-2 | Phase 2 Pedestrian fixtures | ✅ **14/14** | `Logs/u7-2-pedestrian.xml` |
| U7-3 | Phase 3 economy (`Market` · `CityFinance` · `CityBuilding` · volatility · sink · delinquency) | ✅ **19/19** | `Logs/u7-3-economy.xml` |
| U7-4 | `DungeonSystemTests` | ✅ **2/2** | `Logs/u7-4-dungeon.xml` |
| U7-5 | Phase 4 utilities + dashboard + day/night | ✅ **96/96** | `Logs/u7-5-utilities.xml` |
| U7-6 | Runtime smoke: Sleep · maintenance · dashboard · toast | ✅ | §U6 manual U6-M1/M2/M4/M5 (มิ้ว) |
| U7-7 | Edge Tier 0 ทุกบริการ · Night Market ปิด | ✅ EditMode | `UtilitiesU1Tests` U1-9 · `UtilitiesU4Tests` U4-18 · `UtilitiesU6Tests` U6-20 |

> `UtilitiesSystemTests.cs` ยังไม่มีใน repo — U7-5 ใช้ filter Phase 4 suites แทน (ตรง FINAL intent)

**Stop — §U7 ปิดแล้ว · Phase 4 OFFICIAL CLOSE**

---

## Phase 4 — OFFICIAL CLOSE

```
วันที่:     2026-05-22
§U1–§U7:   7/7 ✅
EditMode:   514/514
PlayMode:   44/44
Sign-off:   มิ้ว (§U1–§U6 runtime) · agent (§U7 regression CLI)
```

**ถัดไป:** [`RELEASE_Integration_Checkpoints.md`](RELEASE_Integration_Checkpoints.md) — R-A/B ผ่าน · รอมิ้ว R-C smoke บน `Builds/macOS/FantasyMerchant.app`

---

## ลำดับปิดจริง vs Build Order (FINAL)

| ลำดับปิดจริง | § | สถานะ |
|-------------|---|--------|
| 1 | §U1 | ✅ |
| 2 | §U2 | ✅ |
| 3 | §U3 | ✅ |
| 4 | **§U5** | ✅ **ไม่ได้ข้าม** — คลิก marker · Store in bag · Save/Sleep |
| 5 | §U6-UI | ✅ |
| 6 | **§U4** | ✅ |
| 7 | **§U6** | ✅ |
| 8 | **§U7** | ✅ |

> Build Order ใน FINAL เรียง §U4 ก่อน §U5 — ทีมทำ **§U5 ก่อน §U4** เพื่อให้ pad/save/upgrade เสถียรก่อน hook ข้ามระบบ

---

> §U6-UI ≠ §U6 เต็ม — preview/ปุ่ม Upgrade ปิดแล้ว · §U6 เต็มปิดแล้ว → ดู §U7 ด้านบน
