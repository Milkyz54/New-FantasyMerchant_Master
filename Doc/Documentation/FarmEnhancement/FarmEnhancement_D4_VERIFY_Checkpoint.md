# Farm Enhancement — §D-4 Robin Farm Decoration Shop VERIFY Checkpoint

> **Parent:** [`FarmEnhancement_Integration_Checkpoints.md`](FarmEnhancement_Integration_Checkpoints.md) · [`FarmEnhancement_D3_VERIFY_Checkpoint.md`](FarmEnhancement_D3_VERIFY_Checkpoint.md)
> **Design:** [`FarmEnhancement_Design_v1_3.md`](FarmEnhancement_Design_v1_3.md) §7.1 · §5.2 tier-1 ×7
> **Data:** [`FarmEquipment_FE9_VERIFY_Checkpoint.md`](../FarmEquipment_Craf/FarmEquipment_FE9_VERIFY_Checkpoint.md) (ItemDB tags จาก [5a])
> **Updated:** 2026-05-31 · **OFFICIAL CLOSE manual มิ้ว 2026-05-31**

---

## Scope

§D-4 — Robin ขาย **farm decoration tier-1 ×7** + house furniture · ซื้อเข้า **Tab inventory** (ไม่เข้า hero bag) · วางผ่าน §D-2 Tab panel / ปุ่ม **Tab Inventory** ในร้าน

**ไม่มี `NpcShopData.json`** ในโปรเจกต์ — catalog มาจาก `ItemDB.json` tag `RobinFarmDecorationShop` (เหมือน [5a] §FE-9)

**ไฟล์ใหม่ (`Assets/Scripts/Farm/Robin/`):**
- `FarmRobinDecorationShopOpenBridge.cs` — เปิด `NpcShopPanel`
- `FarmRobinDecorationShopProximityRules.cs` — ระยะ Robin
- `DecorationShopFarmDecorationRules.cs` · `DecorationShopFarmDecorationPurchaseBridge.cs` — farm deco ใน Robin shop
- `FarmRobinDecorationShopInteractRules.cs` — unified shop flag

**Hotfix (D-4 unified):** กด **E** → `DecorationShopPanel` เดียว · หมวด **Farm Decoration** (7 รายการ) + หมวดเฟอร์นิเจอร์บ้าน · ซื้อ farm deco / house furniture → **Tab inventory** (ไม่เข้า hero bag)

**Hotfix (D-4 Tab unification):** ปุ่ม **Y ยกเลิก** · **Tab** เปิด `FarmDecorationPanel` ทั้ง Main และในบ้าน · หมวด **Farm (outdoor)** / **House (interior)** · house วางด้วย **Q/R + LMB** · farm หมุน **Shift+Q/R** (popup 3s) · เก็บของเข้า Tab (virtual inventory เดิม)

**ไฟล์ใหม่ (Tab unification):**
- `RobinTabPanelCategoryRules.cs` · `RobinTabPanelCategoryBuildBridge.cs` · `RobinTabHousePlacementBridge.cs`
- `RobinTabPanelOpenBridge.cs` · `RobinTabPanelRefreshBridge.cs` · `RobinTabPanelInventoryListenBridge.cs`
- `FarmDecorationRotationInputBridge.cs` · `FarmDecorationRotationHintToastBridge.cs`

**Hotfix (Tab in Robin shop + RMB rotate):** Tab ขณะร้านเปิด toggle ครั้งเดียว (ไม่ double-toggle) · farm หมุน **RMB** · ไม่ใช้ปุ่ม unicode

**Hotfix (Tab Inventory in shop):** ปุ่ม **Tab Inventory** สลับดูของที่ซื้อใน panel (Farm/House tabs) · แก้ scroll ทับปุ่มซ้าย · คอลัมน์ **Tab: N** ในร้าน

**Hotfix (Decorate House):** นอกบ้าน → owned view แท็บ **House** · ในบ้าน → decoration mode + Tab House

**ไฟล์ใหม่ (D-4 polish):**
- `DecorationShopOwnedInventoryViewBridge.cs` · `DecorationShopPanelLeftNavLayerBridge.cs`
- `DecorationShopDecorateHouseClickRules.cs` · `FarmDecorationPanelTabInputDetectRules.cs`

---

- [x] `FarmEnhancementD4RulesTests` (15+) · owned view · Tab detect · decorate house rules
- [x] `FarmDecorationPanelZoneRulesTests` — Tab ใช้ได้ในบ้าน (Main scene)
- [x] Run All regression **979/979** EditMode · **44/44** PlayMode (2026-05-31 · manual sign-off)

**Touch (เฉพาะจุด):** `DecorationModeController` (Y retired) · `FarmDecorationPanel*` · `DecorationShopPanel` · `HouseInteriorManager`

## Manual checklist — ✅ OFFICIAL CLOSE 2026-05-31 (มิ้ว)

### Robin shop
- [x] Farm + house แถว icon/Detail · owned **`Tab: N`** · toast หลังซื้อ
- [x] **Tab Inventory** → owned · Farm/House · **Back to Shop**
- [x] **Decorate House** (นอกบ้าน) → owned view แท็บ **House**
- [x] icon/name ใน owned view → Detail

### Tab panel — Farm / House (§D-2 regression)
- [x] **Tab** → Farm/House · farm RMB + LMB · house Q/R + LMB · pickup → Tab
- [x] **Y** ไม่ทำอะไร · hero bag [I] ไม่มีของ Robin

---

## ✅ OFFICIAL CLOSE §D-4

**วันที่ปิด:** 2026-05-31 · **มิ้ว manual sign-off**  
**EditMode:** 979/979 · **PlayMode:** 44/44  
**ถัดไป:** **§D-6 Decoration Save/Load** → [`FarmEnhancement_D6_VERIFY_Checkpoint.md`](FarmEnhancement_D6_VERIFY_Checkpoint.md)
