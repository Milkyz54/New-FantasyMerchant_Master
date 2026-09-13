# Farm Equipment — §FE-PF + §FE-1 VERIFY Checkpoint

> **ประเภท:** บันทึก gate ปิด §FE-PF (Pre-Flight) + §FE-1 (วัตถุดิบ ItemDB)
> **แผน:** [`FarmEquipment_Craft_Integration_Checkpoints.md`](FarmEquipment_Craft_Integration_Checkpoints.md) · spec [`FarmEquipment_CraftRecipes_v1_0.md`](FarmEquipment_CraftRecipes_v1_0.md)
> **สร้าง:** 2026-05-30 · branch `pr-1` · Unity 6000.3.12f1

---

## สิ่งที่ทำ (surgical — ไม่แตะ frozen / ระบบเดิม)

| § | งาน | ไฟล์ |
|---|-----|------|
| **FE-PF-4** | `ItemType` enum (+ `FarmTool`, `Seed`) · `FarmToolSubType` enum | **ใหม่:** `Assets/Scripts/Economy/ItemType.cs` |
| **FE-PF-4** | map `ItemDbEntry.category` → `ItemType` · tool id → `FarmToolSubType` | **ใหม่:** `Assets/Scripts/Economy/ItemTypeRules.cs` |
| **FE-1.1** | MT-ST01 หิน (8G) — runtime id `GatherStone` | **touch:** `Assets/Resources/Data/ItemDB.json` (entry เดียว) |
| **FE-1.1–1.2** | MT-GR01/CL01/WD02/FB01 | มีอยู่แล้ว — verify ผ่าน test |
| **FE-1.3** | MT001–MT008 ไม่เปลี่ยน | verify ผ่าน test |

### หมายเหตุ (out of scope รอบนี้)

- `StoneOre` (docId MT002b) **ยังเป็น** mineral ดันgeons/repair — **ไม่** map เป็น MT-ST01
- `FarmGatherRules` ยัง drop `StoneOre` จาก Rock — เปลี่ยนเป็น `GatherStone` ทำตอน §B-2 / shovel gather ภายหลัง
- `ItemTypeRules` **ยังไม่ wire** เข้า UI/RMB (FPF-1/2 ของ FarmEnhancement)

---

## ✅ Verify Checklist

### ส่วน A — Automated (EditMode) — ✅ 2026-05-30

```
[x] FarmEquipmentMaterialItemDbTests   Passed  (FE-1.1–1.3 docId/price/rarity/npcBuy)
[x] ItemTypeRulesTests                 Passed  (FE-PF-4 Seed/FarmTool + subType)
[x] FarmToolItemDbTests                Passed  (regression — tools/materials เดิม)
[x] EditMode รวม 819/819 Passed (baseline 814 +5 tests) ✅
```

ผล: `Logs/editmode-full-fe-pf-fe1-results.xml` · filter run: `Logs/editmode-fe-pf-fe1-results.xml` (10/10)

Regression fixtures (จาก full run):

```
[x] FarmLifecycleTests                 Passed
[x] FarmPlotPersistenceHardeningTests  Passed
[x] SaveSystemTests / MarketSystemTests / MainSceneWiringTests — Passed (full suite)
```

### ส่วน B — Runtime / Regression (มิ้ว sign-off)

```
[x] ItemDB.json parse — GatherStone + entry เดิมโหลดผ่าน ItemDatabase.EnsureLoaded() (EditMode tests)
[x] EditMode Test Runner 819/819 Passed — มิ้ว sign-off (2026-05-30 · ภาพ capture)
[x] PlayMode Test Runner 44/44 Passed — มิ้ว sign-off (2026-05-30 · ภาพ capture)
```

---

## 🛑 STOP Gate

```
[x] §FE-PF-1–4 ครบ
[x] §FE-1.1–1.3 ครบ
[x] EditMode 819/819 ≥ baseline 814
[x] ไม่แตะ frozen core · ไม่ rewrite ItemDB
```

**🛑 STOP — ถัดไป:** [5a] §FE-2 (ปลา FI-CM01/RA01/LE01) · ดู [`FarmEquipment_Craft_Integration_Checkpoints.md`](FarmEquipment_Craft_Integration_Checkpoints.md)

```
วันที่ปิด: 2026-05-30
EditMode: 819/819   (sign-off: มิ้ว · Test Runner capture)
PlayMode: 44/44     (sign-off: มิ้ว · Test Runner capture)
```

## 🏁 §FE-PF + §FE-1 — OFFICIAL CLOSE (2026-05-30)

---

*ห้ามข้าม STOP · อัปเดต integration doc พร้อมหลักฐาน test*
