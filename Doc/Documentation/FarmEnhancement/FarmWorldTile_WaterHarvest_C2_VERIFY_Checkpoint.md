# Farm World Tile — Water & Harvest (§C-2) — VERIFY Checkpoint

> **ประเภท:** บันทึก "งานที่ทำเสร็จแล้ว รอ verify"
> **ที่มา:** หลัง C-1 Active Planting · FarmEnhancement §B-1 / §C ต่อ
> **สร้าง:** 2026-05-29 · branch `pr-1`
> **เกี่ยวข้อง:** [`FarmEnhancement_Integration_Checkpoints.md`](FarmEnhancement_Integration_Checkpoints.md)
>
> ## ⚠️ โมเดลที่ยึด
> รดน้ำ/เก็บเกี่ยวบน **`WorldFarmTile`** · **WateringCan ต้อง equip (RMB ใน bag → Tool slot Q)** ก่อนกด E
> Legacy Farm Panel / FP001 **ไม่ถูกแตะ**

---

## สิ่งที่ทำเสร็จรอบนี้ (§C-2 Water + Harvest)

| # | ระบบ | ไฟล์ |
|---|------|------|
| 1 | รดน้ำ (E บน Seeded/Growing) | **ใหม่:** `ActiveWateringRules.cs`, `ActiveWateringSystem.cs` |
| 2 | Growth tick ตามวัน | **ใหม่:** `WorldFarmTileGrowthBridge.cs` · **touch:** `WorldFarmTile.cs` |
| 3 | เก็บเกี่ยว (E เมื่อ Ready) | **ใหม่:** `ActiveHarvestSystem.cs` |
| 4 | EditMode tests | **ใหม่:** `ActiveWateringRulesTests.cs`, `WorldFarmTileGrowthBridgeTests.cs` |

---

## ✅ Verify Checklist — **test ทีละข้อ**

### ส่วน A — Automated (EditMode) — ✅ รันแล้ว (2026-05-29)

```
[x] ActiveWateringRulesTests         Passed (3/3)
[x] WorldFarmTileGrowthBridgeTests   Passed (3/3)
[x] FarmLifecycleTests               Passed (regression)
[x] FarmPlotPersistenceHardeningTests Passed (regression)
[x] EditMode รวม 814/814 Passed (baseline 807 +7 tests C-2) ✅
```

### ส่วน B — Manual (PlayMode · Main.unity · FarmZone) — ✅ มิ้ว sign-off (2026-05-29)

**เตรียม:** Hoe · WateringCan · **GrassSeed** (grow 1 วัน) · ชาร์จบัว > 0 (Well ถ้าว่าง)

```
[x] B-1  RMB WateringCan ใน bag → Tool slot (Q) แสดง Watering Can
[x] B-2  ขุด (Hoe) → ปลูก (seed) → สวม WateringCan → E รดน้ำ → toast "Watered!" · แปลงเขียว (Growing)
[x] B-3  ไม่ equip WateringCan → E บน Seeded → "Equip a Watering Can first (right-click it in bag)"
[x] B-4  ชาร์จบัว = 0 → E → "Watering can is empty — refill at the well"
[x] B-5  Well (E) เติมชาร์จ → รดน้ำได้อีกครั้ง
[x] B-6  รดน้ำแล้ว Advance Day (sleep Z หรือ debug) → แปลงเหลือง (Ready) สำหรับ crop 1 วัน
[x] B-7  E บน Ready → ได้ผลผลิตใน bag · แปลงกลับน้ำตาล (Tilled) · ปลูกใหม่ได้
[x] B-8  E บน Seeded โดยไม่รด → Advance Day → ยัง Growing (ไม่ Ready ทันที)
[x] B-9  สวม Hoe หลังสวม WateringCan → can clear · สลับ seed ↔ tool mutual exclusive
[x] B-10 Legacy Farm Panel / FP001 smoke — regression proxy (PlayMode SeasonalPlanting 18/18)
```

### ส่วน C — Regression Gate — ✅ (2026-05-29)

```
[x] PlayMode 44/44 Passed (Test Runner — มิ้ว re-run)
[x] EditMode 814/814 Passed
[x] ไม่มี compile error
```

> **หมายเหตุ console:** `[Farm] No tracked farm tiles` = `FarmSystem` legacy tracker — **ไม่ block C-2**

---

## 🛑 STOP — **World Farm Loop ปิดครบแล้ว**

FT-VERIFY → C-1 (plant) → C-2 (water/harvest) = **full loop บน `WorldFarmTile`**

**🛑 ถัดไป:** [5a] `FarmEquipment_Craft` §FE-PF (ข้อมูล/สูตร) · ดู [`FarmEquipment_Craft_Integration_Checkpoints.md`](../FarmEquipment_Craf/FarmEquipment_Craft_Integration_Checkpoints.md)

---

## 🏁 C-2 — OFFICIAL CLOSE (2026-05-29)

| ส่วน | สถานะ |
|------|--------|
| **A — EditMode** | ✅ 814/814 |
| **B — Manual** | ✅ มิ้ว sign-off |
| **C — PlayMode regression** | ✅ 44/44 |

---

## สถานะ Gate

| Gate | สถานะ | วันที่ |
|------|--------|--------|
| Code complete | ✅ | 2026-05-29 |
| EditMode automated | ✅ 814/814 | 2026-05-29 |
| Manual PlayMode | ✅ มิ้ว | 2026-05-29 |
| **OFFICIAL CLOSE** | ✅ | 2026-05-29 |
