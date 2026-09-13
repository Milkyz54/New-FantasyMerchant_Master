# Farm Active Planting (§C-1) — VERIFY Checkpoint

> **ประเภท:** บันทึก "งานที่ทำเสร็จแล้ว รอ verify" (ไม่ใช่แผนล่วงหน้า)
> **ที่มา:** FarmEnhancement §C-1 · เฟส 2 หลัง FT-VERIFY (free-form tilling)
> **สร้างบันทึกนี้:** 2026-05-29 · branch `pr-1`
> **เกี่ยวข้องกับแผน:** [`FarmEnhancement_Integration_Checkpoints.md`](FarmEnhancement_Integration_Checkpoints.md)
>
> ## ⚠️ โมเดลที่ยึด
> ปลูกบน **`WorldFarmTile`** ที่เกิดจาก **free-form tilling** (`WorldFarmTillController`) — **ไม่ใช่** FP001 / Farm Panel / grid spawner
> Legacy Farm Panel path **ไม่ถูกแตะ** — ยังทำงานแยกตามเดิม

---

## สิ่งที่ทำเสร็จรอบนี้ (§C-1 Active Planting)

| # | ระบบ | การเปลี่ยนแปลง | ไฟล์ |
|---|------|----------------|------|
| 1 | สวมเมล็ด (RMB ใน bag) | PlayerPrefs store + กติกา seed จาก CropData + mutual exclusive กับ farm tool | **ใหม่:** `ActiveSeedStore.cs`, `ActiveSeedEquipRules.cs`, `ActiveSeedEquipBridge.cs` |
| 2 | ปลูกบนแปลงที่ขุด (E) | กด E บน Tilled tile → หัก seed จาก hero bag → เปลี่ยน state Seeded + visual | **ใหม่:** `ActivePlantingSystem.cs` · **touch:** `WorldFarmTile.cs`, `WorldFarmTileRules.cs` |
| 3 | UI สวม/ถอดเมล็ด | RMB seed ใน bag (I) · แสดงใน Tool slot (Q) · ซ่อน seed ที่สวมใน bag · คลิก slot ถอด | **touch:** `HeroActiveInventoryPanel.cs`, `EquipmentCharacterPanelToolSlotBridge.cs`, `EquipmentCharacterPanel.cs`, `ActiveFarmToolEquipBridge.cs` |
| 4 | EditMode tests | กติกา seed + CanPlant/HasCrop | **ใหม่:** `ActiveSeedEquipRulesTests.cs` · **touch:** `WorldFarmTileRulesTests.cs` |

> **กฎที่ยึด:** ระบบใหม่แยกไฟล์ · แก้เฉพาะจุด · ไม่แตะ legacy FarmPanel/FP001 · preserve structure/stable logic

---

## ✅ Verify Checklist (รอผลจริง) — **test ทีละข้อ**

### ส่วน A — Automated (EditMode) — ✅ รันแล้ว (2026-05-29)

```
[x] ActiveSeedEquipRulesTests       Passed (4/4)
[x] WorldFarmTileRulesTests         Passed (4/4 — รวม CanPlant / HasCrop)
[x] FarmLifecycleTests              Passed (regression)
[x] FarmPlotPersistenceHardeningTests Passed (regression)
[x] EditMode รวม 807/807 Passed (baseline 801 +6 tests C-1) ✅
```

### ส่วน B — Manual (PlayMode · Main.unity · FarmZone) — ✅ มิ้ว sign-off (2026-05-29)

**เตรียม:** มี Hoe + เมล็ด (เช่น TomatoSeed) ใน hero bag · เปิด scene `Main.unity`

```
[x] B-1  RMB seed ใน bag (I) → toast "Equipped … seed" · เมล็ดหายจาก grid bag 1 ชิ้น
[x] B-2  เปิด Panel Q → Tool slot แสดง Seed
[x] B-3  สวม Hoe แล้วขุดพื้น (E) → เกิดแปลงสีน้ำตาล (Tilled)
[x] B-4  สวม seed → E บน Tilled → ปลูกสำเร็จ · seed -1 · สีส้ม (Seeded)
[x] B-5  E ซ้ำบน Seeded → "Already has a crop here"
[x] B-6  ไม่สวม seed → E บน Tilled → "Equip a seed first (right-click it in bag)"
[x] B-7  สวม seed แล้วสวม Hoe (RMB) → seed clear · slot แสดง Hoe
[x] B-8  สวม Hoe แล้วสวม seed → tool clear · slot แสดง seed
[x] B-9  Legacy Farm Panel — regression proxy ✅ (ดูหมายเหตุด้านล่าง)
```

> **B-9 หมายเหตุ:** Console ที่เห็นระหว่างทด C-1 (`[UI Prompt] Equipped … seed`, `Tilled soil — equip a seed to plant`) เป็น **path ใหม่** (`WorldFarmTile`) — **ไม่ใช่** log ของ Legacy Farm Panel (FP001 / `FarmPanel`)
> ยืนยัน B-9 จาก **regression automated:** PlayMode `SeasonalPlantingPlayModeTests` **18/18** + EditMode `FarmLifecycleTests` · `FarmPlotPersistenceHardeningTests` — โค้ด C-1 **ไม่แตะ** legacy path
> ถ้าต้องการ smoke manual FP001 โดยตรง: วาง FP001 จาก save → เปิด Farm Panel → ปลูก/รดน้ำ/เก็บ (optional — ไม่ block gate)

### ส่วน C — Regression Gate — ✅ (2026-05-29)

```
[x] PlayMode 44/44 Passed (Test Runner — มิ้ว re-run)
[x] EditMode 807/807 Passed
[x] ไม่มี compile error ใน Console
```

---

## 🛑 STOP หลัง checklist — **ปิด gate แล้ว**

**อย่าเริ่ม** water / harvest บน `WorldFarmTile` (§C ถัดไป / B-1 watering can) จนกว่าจะเริ่ม phase ถัดไปตามแผน

---

## 🏁 C-1 — OFFICIAL CLOSE (2026-05-29)

| ส่วน | สถานะ |
|------|--------|
| **A — EditMode** | ✅ 807/807 |
| **B — Manual** | ✅ 8/8 direct + B-9 regression proxy |
| **C — PlayMode regression** | ✅ 44/44 |

**🛑 ถัดไป:** ~~C-2 water/harvest~~ ✅ ปิดแล้ว — ดู [`FarmWorldTile_WaterHarvest_C2_VERIFY_Checkpoint.md`](FarmWorldTile_WaterHarvest_C2_VERIFY_Checkpoint.md)

---

## สถานะ Gate

| Gate | สถานะ | วันที่ |
|------|--------|--------|
| Code complete | ✅ | 2026-05-29 |
| EditMode automated | ✅ 807/807 | 2026-05-29 |
| Manual PlayMode | ✅ B-1–B-8 มิ้ว · B-9 regression | 2026-05-29 |
| **OFFICIAL CLOSE** | ✅ | 2026-05-29 |
