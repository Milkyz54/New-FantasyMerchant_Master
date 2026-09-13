# Implementation Plan v1.0 — Repo Map (Path A)

**Fantasy Merchant** | อ้างอิง: `UI_Polish_Implementation_Plan_v1_0.md` · Design v3.2  
**วัตถุประสงค์:** แมปชื่อในแผน → ไฟล์/ระบบจริงใน repo · ลด hook ผิดไฟล์

---

## กฎ frozen (`AGENTS.md`)

ห้ามแก้โดยไม่ approve: `GameBootstrapper`, `SaveSystem`, `LedgerSystem`, `InventorySystem`, `MarketSystem`, `HeroRosterSystem`, `HeroGradeExchangeSystem`, `CityFinanceSystem`

| ความต้องการ | วิธีที่อนุญาต |
|-------------|----------------|
| Save/Load error UX | ไฟล์ใหม่ `SaveSystemErrorNotifyBridge.cs` — hook 1 จุดใน `SaveSystem` **เมื่อมิ้ว approve** หรือ subscribe event ที่มีอยู่ |
| Onboarding save | ไฟล์ใหม่ `OnboardingSaveBridge.cs` + fields ใน `GameSaveFile.cs` (ไม่ frozen) |

---

## แมปชื่อระบบ (แผน → repo)

| แผน / Design อ้าง | Repo จริง | Hook แนะนำ |
|-------------------|-----------|------------|
| `MonsterDropSystem.cs` | **`Combat/Dungeon/DungeonSystem.cs`** | `TryGrantItemDropsForMonster`, floor pickup collect |
| Item pickup (§P1-A ✅) | **`DungeonItemPickup.cs`** · **`FarmPlotHeroBagBridge`** · `FarmPlotWorldInteract` · `FarmSystem` | `ItemPickupNotifyBridge` · `FarmHarvestItemPickupBridge` |
| Trash Can (§P1-A.fix ✅) | **`TrashPanel.cs`** + **`TrashPanelHeroBagBridge.cs`** | hero bag (I) ไม่ใช่ legacy `InventorySystem` |
| `AmusementBuffSystem.cs` | **`City/BuildingCityBuff*.cs`** + `BuildingSystem.PlacementsChanged` | `BuildingCityBuffApplyBridge`, `BuildingCityBuffAggregateRules` |
| `TourismSystem.cs` | **`BuildingCityBuffTourismBridge`**, `EconomyDashboardUtilityTourismBridge` | ไม่สร้าง TourismSystem ใหม่ |
| `TransactionFeedback.cs` | **ยังไม่มี** | สร้างใหม่ `Assets/Scripts/UI/TransactionFeedback.cs` |
| `InputManager.GetCurrentKeyLabel()` | **ยังไม่มี** | สร้างใหม่ `InputKeyLabelBridge.cs` — **รอบ 1: PC [E]/[F] เท่านั้น** |
| Synergy `CityBuildingSystem` events | **`City/BuildingSystem.cs`** | `PlacementsChanged` + bridge ใหม่ `BuildingSynergyPlacementBridge.cs` |
| `CityBuildingSystem` | ระบบอาคารเมือง/หัวใจ/tier แยก | **ไม่ใช่** จุดวางสวนสนุก commercial pad |

---

## แมป Panel / UI keys (Gatekeeper + OnboardingData.json)

| แผน / Design | Runtime class / key |
|--------------|---------------------|
| `HeroSwapPanel` [J] | **`HeroActiveSwapPanel`** (`HeroSelectPanelOpenBridge`) |
| `HeroSwapPanel` [H] dungeon | `HeroSwapPanel` |
| `WardrobePanel` | **`HouseWardrobePanel`** |
| `FoodCraftPanel` | **`NpcCraftUnifiedPanel`** / craft stations |
| `FarmPanel` [E] | **`FarmInteraction`** + `Farm/FarmPanel.cs` |
| `EconomyDashboard` [L] | `EconomyDashboard` |
| `InventoryPanel` [I] | **`HeroActiveInventoryPanel`** (hero bag หลัก) |

---

## นโยบาย gate (v3.2.1 — Path A)

| หัวข้อ | กฎ |
|--------|-----|
| **Phase 2 / สร้างเมือง** | ปลดล็อกด้วย **`GamePhaseManager`** (เดิม) — `PhaseUnlockPopup` แจ้งเมื่อ phase เปลี่ยน |
| **วันที่ 10 (§OB5)** | **แนะนำ/เนื้อเรื่อง** ใน day curve — **ไม่แทน** Phase gate (OB-T09 = ตรวจว่า building ยังถูก Phase 2 ไม่ใช่ day 10 ล็อกซ้ำ) |
| **Hero [J] panel** | Gatekeeper: **วันที่ 3 หรือ Lv.2** (§OB2) |
| **วันที่ 8** | แนะนำ “ฮีโร่คนที่ 2” ใน curve — **ไม่ใช่** วัน unlock panel [J] (OB-T10 ทดสอบ load วัน 8 ว่า unlock จาก save คงอยู่) |

---

## Scope รอบ 1 (MVP — Path A)

**ทำใน Plan Phase 1–6**

**เลื่อนหลัง Phase 4 close (MVP+):**

- Design §12 Production / R&D / Waste popup  
- Design §13 Misc บางรายการ (ยกเว้นที่ Plan ระบุชัดใน Phase 5)  
- `ProductionItemPickup.cs` (อยู่ในรายการไฟล์ใหม่ แต่ไม่มี task ใน Phase 1–5)

---

## เอกสารแหล่งเดียว (ใช้ชุดนี้)

| ใช้ | ไม่ใช้เป็นแหล่ง implement |
|-----|---------------------------|
| `UI_Polish_Onboarding_Dialog_Design_v3_2.md` | `UI_Polish_and_Onboarding_Design_v1_1.md` (archive) |
| `UI_Polish_Implementation_Plan_v1_0.md` | `UI_Polish_and_Onboarding_DevPlan_v1_1.md` (stale P2/P3) |
| `UI_Polish_Integration_Checkpoints.md` (ไฟล์นี้คู่กัน) | — |
| `Implementation_Plan_v1_0_Repo_Map.md` | — |

---

*Path A approved by miu — ใช้คู่กับ `UI_Polish_Integration_Checkpoints.md` ทุก Phase*
