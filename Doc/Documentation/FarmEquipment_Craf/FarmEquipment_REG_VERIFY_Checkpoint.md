# Farm Equipment — §REG VERIFY Checkpoint

> **ประเภท:** บันทึก gate §REG · validation ก่อน OFFICIAL CLOSE [5a]
> **สร้าง:** 2026-05-30 · branch `pr-1`

---

## สิ่งที่ validate

| รายการ | หลักฐาน |
|--------|---------|
| JSON catalogs load | `FarmEquipmentRegValidationTests.Reg_FarmEquipmentJsonCatalogs_LoadWithoutError` |
| Recipe refs ครบ · no dangling | `Reg_AllFarmEquipmentRecipes_HaveValidItemRefs` |
| Legacy MT001–MT008 · TL001 deprecated · FP001 not buyable | `Reg_LegacyMineralsAndDeprecatedItems_Preserved` |
| FD-HP01 → CatchFishCommon · T01_AutoWater removed | `Reg_FdHp01_UsesCatchFishCommon_NotFishMeat` |
| TL001 save migration | §FE-8 `FarmEquipmentFe8DeprecatedTl001Tests` |

**ไฟล์ใหม่:** `FarmEquipmentRegValidationTests.cs` (4 tests)

---

## ✅ Verify Checklist

```
[x] FarmEquipmentRegValidationTests Passed (4/4)
[x] §FE-PF ถึง §FE-9 ปิดครบ
[x] EditMode Test Runner 857/857 Passed — มิ้ว sign-off (2026-05-30 · capture)
[x] PlayMode Test Runner 44/44 Passed — มิ้ว sign-off (2026-05-30 · capture)
```

---

## 🏁 [5a] Farm Equipment & Craft — OFFICIAL CLOSE (2026-05-30)

```
วันที่ปิด: 2026-05-30
EditMode: 857/857   (sign-off: มิ้ว · Test Runner capture)
PlayMode: 44/44     (sign-off: มิ้ว · Test Runner capture)
```

**🛑 STOP — ถัดไป FarmEnhancement §FPF**
