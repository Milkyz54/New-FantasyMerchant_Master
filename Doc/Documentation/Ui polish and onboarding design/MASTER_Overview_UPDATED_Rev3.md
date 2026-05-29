# 🗺️ Game Design Master Overview
### City & Lake Expansion — All Phases + Systems
> อัปเดต: **2026-05-22 (Rev 3)** · สอดคล้องกับ DevPlan v1.1 + Design v1.1 · Toast Queue · OB3 Build Order · Synergy Distance Rule

---

## Build Order (สำคัญ)

```
① GameClock + DayNightSystem   ← สร้างก่อนทุกอย่าง
② Phase 1: Lake Zone
③ SYSTEM: Dungeon (10 floors)
④ Phase 2: Ambient City Population
⑤ Phase 3: Economy UI Dashboard
⑥ Phase 4: Utilities
⑥b **Hero System** — อิงมิ้ว [`Hero_System_Design_v1_7.md`](../Hero_System_Design_/Hero_System_Design_v1_7.md) + DevPlan v1.4  
⑥c Merchant Progression → UI Polish + Building buff/synergy · ลำดางาน [`WORK_Master_Order_After_Hero_v1_0.md`](Ui%20polish%20and%20onboarding%20design/WORK_Master_Order_After_Hero_v1_0.md)
   UI Polish M3     +  Onboarding §OB4–OB5   ← ทำคู่กัน
   UI Polish M4     →  Onboarding §OB3        ← §OB3 ต้องรอ M4-T5 ก่อน
⑧ Onboarding §OB6 Regression                 ← ทำสุดท้าย
```
> ⚠️ §OB3 (Phase Unlock hooks) ต้องรอ M4-T5 (`PhaseUnlockPopup.cs`) เสร็จก่อนเสมอ

---

## Phase & System Roadmap

| # | ชื่อ | Scope | Status | Dependencies |
|---|------|-------|--------|-------------|
| Pre | 🌙 Day/Night + ⏰ GameClock | Core | ✅ OFFICIAL CLOSE | — |
| Phase 1 | 🎣 Lake Zone | PlanB | ✅ OFFICIAL CLOSE (2026-05-20) | DayNightSystem, InventorySystem, NpcShopSystem |
| System | 🏚️ Dungeon 10 Floors | PlanB (F1–8) / PlanA (F9–10) | ✅ OFFICIAL CLOSE (2026-05-21) | DayNightSystem, MonsterDropSystem |
| Phase 2 | 🏙️ Ambient City Population | PlanB | ✅ OFFICIAL CLOSE (2026-05-21) | DayNightSystem, DistrictSetup |
| Phase 3 | 📊 Economy UI Dashboard | PlanB | ✅ OFFICIAL CLOSE (2026-05-22) | EconomyDashboard.cs เดิม, ทุกระบบ |
| Phase 4 | ⚡ Utilities | PlanB | 🔄 §U4/U6/U7 WIP | HappinessSystem, MaintenanceSystem |
| UI Polish | 🎨 Feedback & Polish | M1–M4 | 🔜 หลัง Phase 4 | Phase 1–4 ทั้งหมด |
| Onboarding | 🧭 Player Guidance | §OB1–OB6 | 🔜 ทำคู่กับ M1–M4 | UI Polish M1–M2 (§OB1–2), M3 (§OB4–5), M4-T5 (§OB3), M4 ครบ (§OB6) |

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

## Onboarding Unlock Curve (Day 1–14)

```
Day 1–3  "รู้จักโลก"
  → Farm + Forest + Sleep + ร้านค้า 1 ร้าน + Hero slot 1
  → UI Active: InteractionHintUI [E/F] เท่านั้น

Day 4–7  "สร้างฐาน"
  → City Pad slot 1 + Lake + Fishing + Dungeon F1
  → UI Unlock: Item Pickup Popup, Building Info Panel, Boss Victory Panel

Day 8–14 "เข้าใจเศรษฐกิจ"
  → Economy Dashboard + Utility UT001 + UT002 + Night Market
  → UI Unlock: Buff Toast, City Buff Reminder, Phase Unlock Popup

Day 15+  "ผู้เล่นเป็นใหญ่"
  → ทุกระบบที่เหลือตาม progression ปกติ
```

---

## Dungeon Floors Summary

| Floor | Monster หลัก | Scope | Unlock |
|-------|-------------|-------|--------|
| 1–3 | Slime, Goblin, Wolf | PlanB | เริ่มเกม (Day 6) |
| 4–6 | Skeleton, Orc, Elemental | PlanB | Clear boss F1–3 |
| 7–8 | Variants (+) | PlanB | Clear boss F4–6 |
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
        └── → NightMarketController          เปิด 21:00–05:00 (ต้อง UT001 T1+)

UI Polish Layer (Phase 7)
  M1: ItemPickupPopup · InteractionHintUI[contextLabel] · BossVictoryPanel · BuffNotificationToast
      ToastQueueManager (max 4 toast · priority queue · ใช้ร่วมกับ M2–M4 ทั้งหมด)
  M2: BuildingInfoPanel · CityBuffReminderUI · ProductionItemPickup · RDActivatePopup
  M3: BuffStackCapDialogue[cap จาก BuildingCityBuffData + BuildingSystem count] · BuildingSynergySystem[Manhattan ≤5 center tiles] · SynergyNotificationUI
  M4: BuildingDurabilityWarning · NPCRelationshipMilestone · AnimalFarmProducePopup
      PhaseUnlockPopup · EcoCityPopup · Daily Summary Edge Cases

Onboarding Layer (Phase 8 — ทำคู่กับ M1–M4)
  §OB1  FirstSessionGuide ──→ GameBootstrapper (hook เท่านั้น)
  §OB2  OnboardingUIGatekeeper ──→ UI prefabs (SetActive เท่านั้น)
  §OB3  PhaseUnlockPopup hooks ──→ event sources ทุก Phase  ⚠️ ต้องรอ M4-T5 ก่อน
  §OB4  InteractionHintUI contextLabel ──→ Gate/NPC/Utility objects
  §OB5  OnboardingDayGateResolver ──→ DailyCycleSystem (hook เท่านั้น)
        + Debug skip-to-day [Ctrl+Shift+D] (#if UNITY_EDITOR)
  §OB6  Full Regression Day 1–14
```

---

## All Files Summary

### Pre-Phase — Clock & Day/Night
`GameClock.cs` · `DayNightSystem.cs` · `DayNightVisuals.cs`
`NightMarketController.cs` · `NightEventSystem.cs` · `DayNightTests.cs`

### Dungeon System
`DungeonScaling.cs` · `DungeonFloor.cs` · `DungeonProgressManager.cs`
`BossController.cs` · `FloorSelectorUI.cs` · `DungeonAmbientProfile.cs`
`FloorData_01–10.asset` · `DungeonSystemTests.cs`

### Phase 1 — Lake Zone ✅ OFFICIAL CLOSE
`LakeZone.unity` · `FishingSystem.cs` · `FishingMiniGameUI.cs` · `NolandShopData.cs`
`ItemDB.json` · `FishingSystemTests.cs` · (+ 5 more test files)

### Phase 2 — Ambient City Population ✅ OFFICIAL CLOSE (2026-05-21)
`CityIndoor` pedestrians · `PedestrianEveningDepartRules` · EditMode **16/16**

### Phase 3 — Economy UI Dashboard ✅ OFFICIAL CLOSE (2026-05-22)
`EconomyDashboard.cs` · `MetricTile.cs` · `SparklineChart.cs`
`ConsumptionTracker.cs` · `ProductionTracker.cs` · `HappinessSystem.cs`
`TaxSystem.cs` · `MaintenanceSystem.cs` · `TourismTracker.cs`
`DungeonLootTaxTracker.cs` · `EconomySystemTests.cs`

### Phase 4 — Utilities 🔄 §U4/U6/U7 WIP
`UtilityService.cs` · `UtilitiesManager.cs` · `ElectricityService.cs` · `SanitationService.cs`
`WaterService.cs` · `TransportService.cs` · `UtilityServiceConfig.asset`
`MikChangShop.cs` · `MikChangShopPanel.cs` · `UtilityBlueprintData.asset`
`UtilityTooltip.cs` · `UtilityInfoPanel.cs` · `UtilityPopupManager.cs`
`UpgradePanel.cs` · `UtilitiesSystemTests.cs`

### UI Polish — M1–M4 🔜
**M1:** `ItemPickupPopup.cs` · `InteractionHintUI.cs` · `BossVictoryPanel.cs` · `BuffNotificationToast.cs` · `ToastQueueManager.cs`
**M2:** `BuildingInfoPanel.cs` · `CityBuffReminderUI.cs` · `ProductionItemPickup.cs` · `RDActivatePopup.cs`
**M3:** `BuffStackCapDialogue.cs` · `BuildingSynergySystem.cs` · `SynergyNotificationUI.cs`
**M4:** `BuildingDurabilityWarning.cs` · `NPCRelationshipMilestone.cs` · `AnimalFarmProducePopup.cs`
`PhaseUnlockPopup.cs` · `EcoCityPopup.cs`

### Onboarding — §OB1–OB6 🔜
`FirstSessionGuide.cs` · `OnboardingUIGatekeeper.cs` · `OnboardingDayGateResolver.cs`
*(PhaseUnlockPopup.cs ใช้ร่วมกับ M4-T5 — §OB3 implement หลัง M4-T5 เสร็จเท่านั้น)*

---

## Design Documents

| ไฟล์ | เนื้อหา | Status |
|------|--------|--------|
| `MASTER_Overview.md` | ไฟล์นี้ | ✅ อัปเดต 2026-05-22 Rev3 |
| `PHASE1_Integration_Checkpoints.md` | §L1–§L10 | ✅ OFFICIAL CLOSE |
| `PHASE_Dungeon_Integration_Checkpoints.md` | §Dg1–§Dg13 | ✅ OFFICIAL CLOSE |
| `PHASE2_Integration_Checkpoints.md` | §Ac1–§Ac4 | ✅ OFFICIAL CLOSE |
| `PHASE3_Integration_Checkpoints.md` | §P3.1–P3.4 | ✅ OFFICIAL CLOSE |
| `POST_PHASE3_Parallel_Integration_Checkpoints.md` | Tracks A/B/C | ✅ OFFICIAL CLOSE |
| `PHASE4_Integration_Checkpoints.md` | §U1–§U7 | 🔄 §U4/U6/U7 WIP |
| **`UI_Polish_and_Onboarding_Design_v1.1.md`** | **Design ครบ: UI Polish M1–M4 + Onboarding §OB1–6 + Dialog Master Pool + Toast Queue Policy** | ✅ v1.2 (2026-05-20) |
| **`UI_Polish_and_Onboarding_DevPlan_v1.1.md`** | **Dev Plan รวม: Checkpoint ทุก task + ไฟล์ทั้งหมด + Cap Source · Distance Rule · OB3 Build Order · Data pass P0–P4** | ✅ v1.2 (2026-05-20) |
| **`Hero_System_Design_v1_7.md`** | Hero/Skill EXP · Dual Gate AM · HUD | ✅ มิ้ว |
| **`Hero_System_DevPlan_v1_4.md`** | HS1–HS13 checkpoints | ✅ มิ้ว |
| **`Building_Catalog_Data_Spec_v1_0.md`** | AM · Dual Gate · ราคา · Synergy | ✅ v1.2 |
| **`Merchant_Progression_Design_v1_1.md`** | Merchant Lv. only (ไม่มี dungeon/farm EXP) | ✅ |
| **`Merchant_Progression_DevPlan_v1_1.md`** | MP0b–MP5 · HS12 แยก Dual Gate | ✅ |
| **`WORK_Master_Order_After_Hero_v1_0.md`** | ลำดางานรวมหลัง Hero design | ✅ |
| **`UI_Polish_P1_BuildingDB_Integration_Checkpoint.md`** | P1 ร้าน+ราคา (ข้าม B → MP5+HS12) | 🔄 |

> ⚠️ ไฟล์เก่าที่ถูกรวม (ยังใช้ได้ เป็น archive):
> `UI_Feedback_Polish_Design_v2.2.md` · `UI_Polish_Dev_Plan_v1.0.md` · `ONBOARDING_Design_and_Plan.md`
> `UI_Polish_and_Onboarding_Design_v1.0.md` · `UI_Polish_and_Onboarding_DevPlan_v1.0.md`

---

## Project Health (อัปเดต 2026-05-22 Rev2)

| Dimension | Score | หมายเหตุ |
|-----------|-------|---------|
| Architecture & stability | 8.5/10 | 480/44 tests · OFFICIAL CLOSE discipline |
| System interconnection | 8.5/10 | Bridge pattern ทำงานดี |
| Test/process discipline | 9/10 | ดีที่สุดใน project |
| Content breadth | 6.5/10 | Data-rich แต่ endgame thin |
| UX / onboarding | **7/10*** | *หลังมี Dialog Master Pool + Design ครบ |
| Visual production | 4/10 | Asset pass ยังไม่ได้ทำ |
| Ship/EA readiness | 5.5/10 | หลัง Phase 4 + UI Polish + OB → ~7/10 |

**Next priority:**
```
1. Phase 4 §U4 → §U6 → §U7              (ปิดก่อน)
2. M1 Core Feel + §OB1–OB2              (คู่กัน)
3. M2 City Clarity
4. M3 Strategic Depth + §OB4–OB5        (คู่กัน)
5. M4 Polish & QoL → §OB3 → §OB6       (ลำดับนี้เท่านั้น — §OB3 รอ M4-T5)
6. Asset Pass → Early Access
```
