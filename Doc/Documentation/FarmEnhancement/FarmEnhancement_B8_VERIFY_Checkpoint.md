# Farm Enhancement — §B-8 VERIFY Checkpoint (Fishing integrate · Audit)

> **ประเภท:** B-8a ✅ **OFFICIAL CLOSE** · B-8b ✅ **OFFICIAL CLOSE** 2026-05-30
> **อัปเดต:** 2026-05-30 · branch `pr-1`
> **Design:** [`FarmEnhancement_Design_v1_3.md`](FarmEnhancement_Design_v1_3.md) B-8 · Lake §L1–L10 ปิดแล้ว
> **หลัง:** §B-1 ✅ OFFICIAL CLOSE 2026-05-30

---

## Audit — สิ่งที่มีอยู่แล้ว (Lake แยก)

| ตรวจ | หลักฐาน | สถานะ |
|------|---------|--------|
| RMB equip FishingRod / RareFishingRod | `FarmToolEquipRules` · `FarmFishingRodItemDbRules` · §A/FPF | ✅ |
| [F] ที่ Lake | `FishingSpotLakeDriver.cs` → `FishingLakePlaySession` | ✅ (ไม่เช็ค rod equip) |
| Bait consume | `FishingBaitUseBridge.TryConsumeBaitForCast` | ✅ |
| Drop roll | `FishingSystem.cs` (`fish_*` ids) | ✅ Lake path |
| Legendary HUD | `FishingUtilityWaterLegendaryHudBridge` | ✅ |
| Rod LMB dispatch off | `FarmToolSystemDispatchRules` (FishingRod = [F] only) | ✅ |

## ช่องว่าง vs design B-8

| # | design | ช่องว่าง |
|---|--------|----------|
| 1 | RMB rod → equip แล้ว **[F] ต้องมี rod ใน tool slot** | `FishingSpotLakeDriver` ไม่เช็ค `FarmToolSystem` |
| 2 | Rod durability −1 ต่อ cast | ไม่มี `FarmToolDurabilityWearBridge` ใน fishing path |
| 3 | `FishingAction.cs` facade | ไม่มี |
| 4 | Fish id FI-CM01/RA01/LE01 | runtime ยัง `fish_red` / `fish_carp` / … |
| 5 | Winter hint "น้ำแข็งตัว" | ยังไม่ครบ design |
| 6 | `FishingSpotInteractable.cs` | ไม่มี (Lake ใช้ `FishingSpot` + driver) |

---

## แนะนำ split gate (เหมือน B-1)

| Gate | Scope | ประเภท |
|------|--------|--------|
| **B-8a** | Rod equip gate + wear ต่อ cast + `FishingAction` facade | implement · touch `FishingSpotLakeDriver` เท่านั้น |
| **B-8b** | FI item id map · winter hint · legendary popup polish | implement ทีหลัง |

---

## B-8a — ✅ OFFICIAL CLOSE 2026-05-30

| รายการ | สถานะ |
|--------|--------|
| Rod equip gate + bait toast + wear | ✅ |
| `FishingAction` · `FishingCastReadinessRules` · bait hint | ✅ |
| EditMode | **896/896** · PlayMode **44/44** |

### Manual B-8a — ✅ มิ้ว sign-off 2026-05-30

```
[x] RMB FishingRod → tool slot
[x] Bait (Noland shop / Shift+B) ใน hero bag (I)
[x] Lake F → timing bar → Space → จับปลาได้ (Goldfish capture)
[x] ไม่ equip rod → toast (ก่อนหน้า)
[x] Used Basic Bait + Lake regression
```

---

## B-8b — ✅ OFFICIAL CLOSE 2026-05-30

| รายการ | ไฟล์ |
|--------|------|
| Lake roll → CatchFishCommon/Rare/Legendary | `FishingLakeCatchIdRules.cs` |
| Winter common spot frozen hint (EN) | `FishingSpotWinterHintRules.cs` |
| Grant mapped id | `FishingLakePlaySession.cs` (1 จุด) |
| Block cast + hint | `FishingAction.cs` · `FishingSpot.cs` · `FishingSpotLakeDriver.cs` |
| EditMode B-8b | `FishingLakeCatchIdRulesTests` + `FishingSpotWinterHintRulesTests` **4/4** |

### Manual B-8b — ✅ มิ้ว sign-off 2026-05-30

```
[x] จับปลา → **Common Fish** (CatchFishCommon / FI-CM01) ใน bag · ไม่ใช่ fish_red
[x] Winter + Common spot (ท่าเรือต้นสะพาน) → "Water is frozen — cannot fish" · F blocked
[x] Winter + Rare spot = **FishingSpot_Rare** ปลายสะพานกลาง (เดินต่อจากจุด Common) · ยัง Cast line ได้
[x] B-8a regression (rod + bait + cast)
```

> **Rare spot ใน LakeZone:** สะพาน `LakeFishingBridge` มี 3 trigger — **Common** (ต้นสะพาน) · **Rare** (กลางสะพาน) · **Legendary** (ปลายสะพาน) — สร้างโดย `LakeZoneContentBootstrap` / `FishingSpot_Rare`

```
§C-3 ✅ OFFICIAL CLOSE 2026-05-30 · §C-4 ✅ OFFICIAL CLOSE 2026-05-30 · ถัดไป **§C-5** (§B ✅ PARTIAL OFFICIAL CLOSE 2026-05-30)
```
