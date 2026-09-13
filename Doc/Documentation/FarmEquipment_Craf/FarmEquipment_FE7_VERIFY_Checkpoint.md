# Farm Equipment — §FE-7 VERIFY Checkpoint

> **ประเภท:** บันทึก gate §FE-7 (ปลา → อาหาร · FD-HP01 ใช้ FI-CM01)
> **สร้าง:** 2026-05-30 · branch `pr-1`

---

## สิ่งที่ทำ

| § | งาน | touch |
|---|-----|-------|
| FE-7.1 | FD-HP01 ปลาย่าง: `FishMeat` → `CatchFishCommon` (FI-CM01) + Salt | `FoodCraftRecipes.json` |
| FE-7.1b | FC-HP01 buff mirror (GrilledFish เดียวกัน) | `FoodCraftRecipesBuff_v1.json` |

**ไฟล์ใหม่:** `FarmEquipmentFdHp01RecipeTests.cs` (3 tests)

### หมายเหตุ — ไม่ใช่ "สร้างสูตรอาหารใหม่ทั้งหมด"

- สูตรคราฟอาหาร (FD001–FD008, FD-HP02/03, FD-ST01/02 ฯลฯ) **มีอยู่แล้ว** ใน `FoodCraftRecipes.json` + ระบบ NPC Craft Food tab
- §FE-7 แก้ **1 จุดเชื่อมโยง** ตาม spec [D-6]: ปลาย่างต้องใช้ปลาฟาร์มที่เพิ่มใน §FE-2 แทน `FishMeat` (ไอเทมเก่าที่ไม่มีแหล่งที่มาชัด)

---

## ✅ Verify Checklist

```
[x] FarmEquipmentFdHp01RecipeTests  Passed (3/3)
[x] EditMode Test Runner 843/843 Passed — มิ้ว sign-off (2026-05-30 · capture)
[x] PlayMode Test Runner 44/44 Passed — มิ้ว sign-off (2026-05-30 · capture)
```

---

## 🛑 STOP — ถัดไป **§FE-8** (Deprecated TL001)

```
วันที่ปิด: 2026-05-30
EditMode: 843/843   (sign-off: มิ้ว · Test Runner capture)
PlayMode: 44/44     (sign-off: มิ้ว · Test Runner capture)
```

## 🏁 §FE-7 — OFFICIAL CLOSE (2026-05-30)
