# Farm Enhancement — §FPF VERIFY Checkpoint

> **ประเภท:** บันทึก gate §FPF (Pre-Flight)
> **สร้าง:** 2026-05-30 · branch `pr-1`
> **หลัง:** [5a] FarmEquipment_Craft OFFICIAL CLOSE (2026-05-30)

---

## สิ่งที่ทำ

| § | งาน | touch / ไฟล์ใหม่ |
|---|-----|------------------|
| FPF-1 | `ItemType.FarmTool` + `ItemType.Seed` | verify `ItemType.cs` (FE-PF-4) |
| FPF-7 | `FarmToolSubType` enum | verify `ItemType.cs` (FE-PF-4) |
| FPF-2 | RMB priority (FarmTool → Seed → Equipment) | **ใหม่** `HeroBagRmbPriorityRules.cs` · `HeroBagRmbPriorityBridge.cs` · touch `HeroActiveInventoryPanel.cs` · `ItemDetailPanel.cs` (doc ref) · `FarmToolEquipRules.cs` (+FishingRod) |
| FPF-3 | TL001 deprecated + ไม่อยู่ใน shop | verify จาก [5a] §FE-8 (ItemDB + MaterialShop) |
| FPF-4 | `animalAffection[]` field | touch `GameSaveFile.cs` (+`AnimalAffectionSnapshot`) |
| FPF-5/6 | P1-A / P1-B | verify ปิดแล้ว (2026-05-26) |

**ไฟล์ใหม่ (tests):** `FarmEnhancementFpfValidationTests.cs` (5 tests)

---

## ✅ Verify Checklist

```
[x] FPF-1 · FPF-7 enum/rules verify (ItemTypeRulesTests + FpfValidation)
[x] FPF-2 HeroBagRmbPriorityRules + Bridge wired
[x] FPF-3 TL001 deprecated · not in MaterialShop
[x] FPF-4 GameSaveFile.animalAffection[] field added
[x] FPF-5 · FPF-6 P1-A/B already closed
[x] FarmEnhancementFpfValidationTests Passed (5/5)
[x] EditMode Test Runner 863/863 Passed — มิ้ว sign-off (2026-05-30 · capture)
[x] PlayMode Test Runner 44/44 Passed — มิ้ว sign-off (2026-05-30 · capture)
[x] Manual RMB equip tools + seeds — มิ้ว (2026-05-30 · capture)
[x] FarmLifecycleTests + FarmPlotPersistenceHardeningTests — รวมใน Run All 863
```

---

## 🏁 §FPF — OFFICIAL CLOSE (2026-05-30)

```
วันที่ปิด: 2026-05-30
EditMode: 863/863   (sign-off: มิ้ว · Test Runner capture)
PlayMode: 44/44     (sign-off: มิ้ว · Test Runner capture)
Manual: RMB equip Axe/Hoe/Shovel/Sickle/WateringCan + Grass/Lettuce seed · Steel Sword equip
```

**🛑 STOP — ถัดไป §A** · [`FarmEnhancement_A_VERIFY_Checkpoint.md`](FarmEnhancement_A_VERIFY_Checkpoint.md)
