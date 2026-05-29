# 🗺️ Game Design Master Overview
### City & Lake Expansion — All Phases + Systems
> อัปเดต: Day/Night ครอบคลุมทั้งโลก + In-Game Clock · Dungeon 10 ชั้น · Monster Scaling

---

## Build Order (สำคัญ)

```
① GameClock + DayNightSystem   ← สร้างก่อนทุกอย่าง
② Phase 1: Lake Zone
③ SYSTEM: Dungeon (10 floors)
④ Phase 2: Ambient City Population
⑤ Phase 3: Economy UI Dashboard
⑥ Phase 4: Utilities
```

---

## Phase & System Roadmap

| # | ชื่อ | Scope | Dependencies |
|---|------|-------|-------------|
| Pre | 🌙 Day/Night + ⏰ GameClock | Core | — |
| Phase 1 | 🎣 Lake Zone | PlanB | DayNightSystem, InventorySystem, NpcShopSystem |
| System | 🏚️ Dungeon 10 Floors | PlanB (F1–8) / PlanA (F9–10) | DayNightSystem, MonsterDropSystem |
| Phase 2 | 🏙️ Ambient City Population | PlanB | DayNightSystem, DistrictSetup |
| Phase 3 | 📊 Economy UI Dashboard | PlanB | EconomyDashboard.cs เดิม, ทุกระบบ |
| Phase 4 | ⚡ Utilities | PlanB | HappinessSystem, MaintenanceSystem |

---

## In-Game Time Reference

```
1 นาที real = 1 ชั่วโมง game  (TimeScale 60×)
1 วัน game  = 24 นาที real

Timeline:
  05:00 Dawn      → 07:00 Morning → 12:00 Noon (Peak)
  18:00 Dusk      → 20:00 Night ★ → 00:00 Midnight ★★
  (★ Night Market เปิด 21:00, ★★ Dungeon +40% stats)
```

---

## Dungeon Floors Summary

| Floor | Monster หลัก | Scope | Unlock |
|-------|-------------|-------|--------|
| 1–3 | Slime, Goblin, Wolf | PlanB | เริ่มเกม |
| 4–6 | Skeleton, Orc, Elemental | PlanB | Clear boss |
| 7–8 | Variants (+) | PlanB | Clear boss |
| 9–10 | Phantom (MS007) | **PlanA** | Phase 3 + กรรไกรทอง |

**Stat scaling:** HP +15%/floor · ATK +12%/floor · Drop +10%/floor
**Night bonus:** ×1.2 (20–24h) · ×1.4 midnight (00–05h)

---

## System Dependency Map

```
GameClock (Pre)
  └── DayNightSystem (Pre)
        ├── → FishingSystem (Phase 1)        Legendary +5% กลางคืน
        ├── → DungeonFloor (Dungeon)         Monster stats ×1.2/×1.4
        ├── → PedestrianSpawner (Phase 2)    Density ×0.2 กลางคืน
        ├── → EconomyDashboard (Phase 3)     [L] + time indicator
        ├── → UtilitiesManager (Phase 4)     Street lamp cost
        └── → NightMarketController          เปิด 21:00–05:00

Dungeon System
  ├── → DungeonScaling.cs                   HP/ATK formula
  ├── → MonsterDropSystem                   Drop items per floor
  ├── → DungeonProgressManager             Unlock F1→F10
  ├── → DungeonLootTaxTracker (Phase 3)    Tax 12% ทุก drop ขาย
  └── → InventorySystem                    รับ drops

Phase 1: Lake Zone
  FishingSystem ──→ InventorySystem, ItemDB, DayNightSystem
  NolandShop ────→ NpcShopSystem

Phase 2: Ambient City Population
  PedestrianSpawner ──→ DistrictManager, DayNightSystem
  PedestrianCount ───→ VisitorTracker (Phase 3)

Phase 3: Economy Dashboard  [L key]
  EconomyDashboard.cs (แก้ไขเดิม) + MetricTile, SparklineChart
  ConsumptionTracker ──→ ShopSystem + FishingSystem
  ProductionTracker ───→ FishingSystem + MonsterDropSystem
  DungeonLootTaxTracker → MonsterDropSystem (12% tax)

Phase 4: Utilities
  ElectricityService ──→ DayNightSystem (night demand +30%)
  WaterService ────────→ LakeZone (bonus efficiency)
  TransportService ────→ TourismTracker (Phase 3)
  SanitationService ───→ PedestrianSystem (Phase 2)
```

---

## Balance Table (ทั้งหมด)

| System | Gold Gain | Gold Sink | Net | Risk | Day | Night | Midnight |
|--------|----------|-----------|-----|------|-----|-------|---------|
| Farming | +15/min | 0 | +15 | Low | ×1.0 | ×0.6 | ×0.6 |
| Dungeon F1 | +25/run | -10 fail | +15 | Med | ×1.0 | ×1.2 | ×1.4 |
| Dungeon F10 | +500+/run | — | High | VHigh | ×1.0 | ×1.2 | ×1.4 |
| City | +Passive | Upkeep | Stable | Low | ×1.0 | ×0.8 | ×0.8 |
| Craft | 0 | -Gold | Sink | Low | ×1.0 | ×1.0 | ×1.0 |
| Fishing | +10–300 | -5 bait | ~+20 | Low | ×1.0 | Leg +5% | Leg +5% |
| Monster Drop | +24–180/kill | 0 | Pos | Med-High | ×1.0 | ×1.2 | ×1.4 |
| Tourism | +Fee | 0 | Pos | Low | ×1.0 | ×0.0 | ×0.0 |
| Night Market | +Rare | 0 | Var | Med | ❌ | ✅ | ✅ |

---

## Commercial District (ขนาดใหญ่)

```
Commercial District
  ├── Market Row          ร้านค้าทั่วไป
  ├── Craft Quarter       Workshop, Blacksmith
  ├── Trade Harbor        รับซื้อ Monster Drop + Fish
  ├── Inn & Tavern Row    Tourism anchor
  └── Night Market        เปิด 21:00–05:00 (NightMarketController)
```

Large District multiplier: ×2.0 Consumption · +180% Tax Revenue · 130G/day maintenance

---

## All Files Summary

### Pre-Phase — Clock & Day/Night
`GameClock.cs` · `DayNightSystem.cs` · `DayNightVisuals.cs`
`NightMarketController.cs` · `NightEventSystem.cs` · `DayNightTests.cs`

### Dungeon System
`DungeonScaling.cs` · `DungeonFloor.cs` · `DungeonProgressManager.cs`
`BossController.cs` · `FloorSelectorUI.cs` · `DungeonAmbientProfile.cs`
`FloorData_01–10.asset` · `DungeonSystemTests.cs`

### Phase 1 — Lake Zone
`LakeZone.unity` (Build Settings §L8.1) · `LakeNavContext.cs` · `FishingSystem.cs` · `FishingMiniGameUI.cs` · `FishingSpot.cs` · `FishingRandomEvent.cs`
`NolandShopData.cs`
`ItemDB.json` (fish + หอย + ปลาดาว + Noland supply) · `PriceVolatility.json` · `FishingSystemTests.cs` · `FishingMiniGameUITests.cs` · `FishingSpotTests.cs` · `FishingDayNightTests.cs` · `FishingRandomEventTests.cs` · `NolandShopTests.cs`
**Integration:** Phase 1 · Dungeon · Phase 2 · Phase 3 · Post–P3 parallel — **OFFICIAL CLOSE** (ดูตาราง Design Documents ด้านล่าง)

### Phase 2 — Ambient City Population ✅ OFFICIAL CLOSE (2026-05-21)
`CityIndoor` pedestrians · `PedestrianEveningDepartRules` (21:30 empty) · EditMode **16/16**

### Phase 3 — Economy UI Dashboard ✅ OFFICIAL CLOSE (2026-05-22)
`EconomyDashboard.cs` (**แก้ไขเดิม**) · `MetricTile.cs` · `SparklineChart.cs`
`EconomyAlertSystem.cs` · `EconomyHistoryManager.cs`
`ConsumptionTracker.cs` · `ProductionTracker.cs` · `HappinessSystem.cs`
`TaxSystem.cs` · `MaintenanceSystem.cs` · `TourismTracker.cs` · `VisitorTracker.cs`
`DungeonLootTaxTracker.cs` · `CommercialDistrictConfig.cs` · `EconomySystemTests.cs`

### Phase 4 — Utilities
`UtilityService.cs` · `ElectricityService.cs` · `WaterService.cs`
`TransportService.cs` · `SanitationService.cs` · `UtilitiesManager.cs`
`UtilitiesUI.cs` · `UpgradePanel.cs` · `UtilitiesSystemTests.cs`

---

## Design Documents

| ไฟล์ | เนื้อหา |
|------|--------|
| `MASTER_Overview.md` | ไฟล์นี้ |
| `SYSTEM_DayNight.md` | GameClock, world coverage, time periods, multipliers |
| `SYSTEM_Dungeon.md` | 10 floors, stat scaling, boss drops, PlanA/B |
| `SYSTEM_MonsterEconomy.md` | Monster drops → Economy, DungeonLootTax, ItemDB |
| `PHASE1_LakeZone.md` | Fishing, Noland, Day/Night bonus |
| `PHASE1_Integration_Checkpoints.md` | **§L1–§L10 OFFICIAL CLOSE** (2026-05-20 · **309/309** · **44/44**) |
| `PHASE_Dungeon_Integration_Checkpoints.md` | **Phase Dungeon OFFICIAL CLOSE** (2026-05-21 · §Dg1–§Dg13 · **391/391** · **44/44**) |
| `PHASE2_Integration_Checkpoints.md` | **Phase 2 OFFICIAL CLOSE** — §Ac1–§Ac4 |
| `PHASE2_AmbientCityPopulation.md` | Design · CityIndoor shop lane |
| `PHASE2_AmbientCityPopulation.md` | Pedestrians, districts, density |
| `PHASE3_EconomyUI_Dashboard.md` | Dashboard [L], 7 metrics, .cs integration |
| `PHASE3_Integration_Checkpoints.md` | **Phase 3 OFFICIAL CLOSE** (§P3.1–P3.4 · 2026-05-22 · **426/426** · **44/44**) |
| `POST_PHASE3_Parallel_Integration_Checkpoints.md` | **OFFICIAL CLOSE** (มิ้ว 2026-05-22 · Lake · Dungeon · Release) |
| `PHASE4_Utilities.md` | Utilities design (มิ้ว) |
| `PHASE4_Integration_Checkpoints.md` | **§U1–§U2 CLOSE** · **§U3** Popup — `UtilitiesU3Tests` |
