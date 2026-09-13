# Integration Checkpoint — Fix: F8 TestItemGranter → Hero Bag

> **วันที่:** 2026-06-18 · **ประเภท:** Bug fix (Editor test tool) · **สถานะ:** ✅ EditMode ผ่าน · ✅ runtime manual ผ่าน (มิ้ว) · **CLOSED**

---

## อาการ

กด **F8** ใน Play Mode — console ขึ้น `[TestItemGranter] Added editor test ingredients (F8)` แต่ของ **ไม่เข้ากระเป๋าฮีโร่จริง** (Hero Bag panel ว่าง)

## Root cause

| # | สาเหตุ | ไฟล์ |
|---|--------|------|
| 1 | F8 เพิ่มของเข้า **merchant `InventorySystem`** (`inv.AddItem`) แต่ Hero Bag panel อ่านจาก **`HeroInventorySystem`** (คนละคลัง — แยกตั้งแต่ HS5) | `Assets/Scripts/Tools/TestItemGranter.cs` |
| 2 | item id 3 ตัวไม่มีจริงใน `ItemDB.json` → `CanAcceptInHeroBag` reject: `Fish`, `ChiliPepper`, `Bread` | เดียวกัน |

เครื่องมือ grant อื่นที่ถูก (Shift+C, Shift+F) ใช้ `HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero()` อยู่แล้ว — F8 ไม่ได้ใช้

## การแก้ (เฉพาะจุด · ไม่ rewrite · ไม่แตะระบบอื่น)

**ไฟล์ที่แก้:** `Assets/Scripts/Tools/TestItemGranter.cs` (ไฟล์ต้นเหตุตัวเดียว)

1. เปลี่ยน grant ปลายทางจาก merchant `InventorySystem.AddItem` → `HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero` (เข้ากระเป๋าฮีโร่ที่ active)
2. เปลี่ยน guard จาก `InventorySystem` → `HeroInventorySystem.Instance`
3. แก้ item id ที่ไม่มีจริง:
   - `Fish` → `FishMeat`
   - `ChiliPepper` → `Chili`
   - `Bread` → `ChickenMeat`
4. นับ `granted` + log/warn ตาม pattern เดียวกับ Shift+C/F

**ไฟล์ใหม่:** `Assets/Tests/Editor/TestItemGranterHeroBagGrantTests.cs` (2 EditMode tests)

> ไม่แตะ: `InventorySystem`, `HeroInventorySystem`, `HeroInventoryNpcShopGrantBridge`, `ItemDB.json` หรือเครื่องมือ grant อื่น

## Regression

| ชุด | ผล | ไฟล์ |
|-----|-----|------|
| Filter `TestItemGranterHeroBagGrantTests` | **2/2** | `TestResults-F8-fix.xml` |
| Full EditMode | **1135/1135** (1133 + 2) | `TestResults-F8-FullEditMode.xml` |
| PlayMode | 44/44 (ไม่กระทบ — editor tool) | — |

## Manual (มิ้ว) — ✅ ผ่าน

- [x] Play Mode → กด **F8** → เปิด Hero Bag (**I**) → เห็นของครบ 13 รายการ
- [x] console ขึ้น `Added N editor test ingredient stacks to hero bag (I) (F8)`

## ✅ CLOSED — 2026-06-18 (manual ผ่าน)
