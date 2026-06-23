# Farm Enhancement — §C-3 VERIFY Checkpoint (Animal Feed Active)

> **ประเภท:** C-3a ✅ **OFFICIAL CLOSE 2026-05-30** · C-3 UI ✅ **OFFICIAL CLOSE 2026-05-30** · C-3b context menu ⏳ **defer**
> **Design:** [`FarmEnhancement_Design_v1_3.md`](FarmEnhancement_Design_v1_3.md) §4.1 · §4.3
> **หลัง:** §B ✅ PARTIAL OFFICIAL CLOSE 2026-05-30

---

## C-3a — ✅ OFFICIAL CLOSE 2026-05-30

| Gate | ผล |
|------|-----|
| EditMode C-3 suite | ✅ **917/917** (รวม capacity/feed/layout/UI format tests · มิ้ว 2026-05-30) |
| PlayMode regression | ✅ **44/44** (มิ้ว 2026-05-30) |
| Manual feed hero bag (E + Barn panel) | ✅ มิ้ว |
| Pen enter / visual / animal size / interact | ✅ มิ้ว |
| Pen cap 4 ตัว/คอก + toast | ✅ มิ้ว |

### Manual sign-off (มิ้ว 2026-05-30)

| รายการ | ผล |
|--------|-----|
| StrawFeed → วัว+ไก่+หมู · hero bag -3 | ✅ |
| FlowerFeed → ผึ้ง · hero bag -1 | ✅ |
| E pet/feed · Barn panel Feed | ✅ |
| Enter pen · เดินเข้าคอก · ขอบเขตพื้น · จุดสัตว์ 50% hero | ✅ |
| ใส่สัตว์ครบ 4 ตัว/คอก → ตัวที่ 5 ไม่ได้ · toast "Pen full (max 4 animals)" | ✅ |

---

## C-3 UI — ✅ OFFICIAL CLOSE 2026-05-30

Warehouse Animals tab picker + NPC shop scroll UX — รายละเอียด manual ครบใน [`FarmEnhancement_C3Ui_VERIFY_Checkpoint.md`](FarmEnhancement_C3Ui_VERIFY_Checkpoint.md)

| Gate | ผล |
|------|-----|
| EditMode | ✅ **917/917** |
| PlayMode | ✅ **44/44** |
| Animals tab UX (picker / scroll / labels) | ✅ มิ้ว |
| NPC shop scroll (wheel + scrollbar) | ✅ มิ้ว |

---

## Add-on — จำกัด 4 ตัว/คอก

| รายการ | ไฟล์ |
|--------|------|
| AF001 max 4 slots (clamp + assign guard) | `LivestockPenCapacityRules.cs` |
| Register/save slot count | `AnimalFarmSystem` (2 จุด) · `BuildingDB.json` AF001 `capacity:4` |
| UI toast เมื่อคอกเต็ม | `FarmAnimalsTabLivestockCandidateRules.ShowAssignFailure` |

---

## ไฟล์หลัก C-3a

| รายการ | ไฟล์ |
|--------|------|
| Feed hold + facade | `ActiveAnimalFeedEquipRules` · `AnimalFeedAction` · `AnimalFeedHeroBagBridge` |
| Barn panel feed | `AnimalBarnPanelFeedBridge` |
| Pen visual / size | `LivestockPenAnimalProxyLayoutRules` · `LivestockPenInteriorFloorVisualRules` · `BarnInteriorPenVisualRules` |
| Pen cap | `LivestockPenCapacityRules` |

## ไฟล์หลัก C-3 UI

| รายการ | ไฟล์ |
|--------|------|
| Pen/slot labels | `FarmAnimalsTabUiFormatRules` |
| Livestock picker | `FarmAnimalsTabLivestockCandidateRules` · `FarmAnimalsTabLivestockPickerBridge` |
| Animals tab scroll | `FarmAnimalsTabScrollBridge` |
| Shop scroll | `NpcShopPanelScrollBridge` |

---

## C-3b — ⏳ defer (ยังไม่ปิด)

**Context menu shared straw picker** — ตาม design §4.3 · ทำหลัง **§C-5** (หรือคู่ขนาน)

---

## 🛑 STOP §C-3

✅ **C-3a + C-3 UI OFFICIAL CLOSE 2026-05-30** · EM **917/917** · PM **44/44**

**§C-4:** ✅ **OFFICIAL CLOSE 2026-05-30** · **ถัดไป §C-5**
