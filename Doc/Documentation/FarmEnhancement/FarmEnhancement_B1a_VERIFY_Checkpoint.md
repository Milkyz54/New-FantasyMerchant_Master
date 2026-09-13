# Farm Enhancement — §B-1a VERIFY Checkpoint (Rare Watering Can · 1×1 parity)

> **ประเภท:** ✅ **OFFICIAL CLOSE** 2026-05-30 · branch `pr-1`
> **แยกจาก B-1b:** 1×3 area · Scorching no-double-charge · `WateringCanAction` facade
> **อ้างอิง:** [`FarmEnhancement_B_VERIFY_Checkpoint.md`](FarmEnhancement_B_VERIFY_Checkpoint.md) · [`FarmWorldTile_WaterHarvest_C2_VERIFY_Checkpoint.md`](FarmWorldTile_WaterHarvest_C2_VERIFY_Checkpoint.md)

---

## Scope B-1a (IN)

| รายการ | สถานะ |
|--------|--------|
| `RareWateringCan` (WC02) RMB equip → Tool slot | ✅ code |
| E รดน้ำ 1×1 บน `WorldFarmTile` (เหมือน WC01) | ✅ code (reuse `ActiveWateringSystem`) |
| Well refill เมื่อมี Rare ใน bag (ไม่ต้องมี Common) | ✅ code |
| EditMode rules tests | ✅ **888/888** |
| Manual runtime (มิ้ว) | ✅ **OFFICIAL 2026-05-30** |

## Scope B-1b (OUT — gate ถัดไป)

| รายการ | สถานะ |
|--------|--------|
| รด 1×3 (adjacent tiles) | ⏳ B-1b |
| ฤดูร้อน WC02 ไม่หักชาร์จคู่ | ⏳ B-1b |
| `WateringCanAction.cs` facade | ⏳ B-1b |
| Water wear ผ่าน `FarmToolDurabilityWearBridge` | ⏳ B-1b |
| Legacy `FarmPlotWorldInteract` (FP001 panel) Rare parity | ⏳ optional B-1b |

---

## Root cause (audit)

| จุด | ปัญหาเดิม |
|-----|-----------|
| `FarmToolEquipRules` | รับแค่ `"WateringCan"` |
| `ActiveWateringRules.IsWateringCanEquipped` | รับแค่ common |
| `WellInteract` | `CountItem("WateringCan")` เท่านั้น |

---

## Code changes (surgical)

| ไฟล์ | การเปลี่ยน |
|------|------------|
| **`WateringCanToolRules.cs`** *(ใหม่)* | `IsWateringCanItemId` · `HeroBagOwnsAnyWateringCan` |
| `FarmToolEquipRules.cs` | delegate equip check → `WateringCanToolRules` |
| `ActiveWateringRules.cs` | delegate `IsWateringCanEquipped` |
| `WellInteract.cs` | bag check → `HeroBagOwnsAnyWateringCan` |
| `WateringCanToolRulesTests.cs` *(ใหม่)* | 4 tests |
| **`EditorPlayRareWateringCanGrant.cs`** *(ใหม่)* | Shift+K dev grant (Editor only) |

**ไม่แตะ:** frozen cores · `ActiveWateringSystem` logic · seasonal consume · legacy FP001 panel

---

## EditMode

```
Filter: WateringCanToolRulesTests|ActiveWateringRulesTests|FarmToolEquipRulesTests → 14/14 Passed
Full EditMode: 888/888 Passed (มิ้ว · Test Runner 2026-05-30)
PlayMode: 44/44 Passed (มิ้ว · 2026-05-30)
```

---

## Manual checklist — ✅ มิ้ว sign-off 2026-05-30

> เตรียม `RareWateringCan`: craft `FE-TL-WC02` **หรือ Editor Play Shift+K**

```
[x] 1. RareWateringCan ใน bag (ไม่มี common) — Shift+K
[x] 2. RMB Rare → Tool slot (Q)
[x] 3. ปลูก → E Water → charge · tile watered
[x] 4. Well refill ได้
[x] 5. WC01 regression: ขุด → ปลูก → รด → เก็บเกี่ยว ครบ
[x] 6. Scorching 2× charge WC01 (B-1b จะแก้ WC02 summer)
```

---

## 🛑 STOP §B-1a — ✅ OFFICIAL CLOSE 2026-05-30

```
Code: WateringCanToolRules + EditorPlayRareWateringCanGrant (Shift+K)
EditMode: 888/888 · PlayMode: 44/44
Manual: มิ้ว sign-off 2026-05-30
ถัดไป: §B-1b
```
