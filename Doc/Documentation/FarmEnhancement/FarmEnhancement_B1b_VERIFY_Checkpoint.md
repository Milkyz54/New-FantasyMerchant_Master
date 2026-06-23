# Farm Enhancement — §B-1b VERIFY Checkpoint (Rare 1×3 · Summer charge · Wear)

> **ประเภท:** ✅ **OFFICIAL CLOSE** 2026-05-30 · branch `pr-1`
> **หลัง:** §B-1a ✅ OFFICIAL CLOSE 2026-05-30
> **Design:** [`FarmEnhancement_Design_v1_3.md`](FarmEnhancement_Design_v1_3.md) TL-WC02

---

## Scope B-1b (IN)

| รายการ | สถานะ |
|--------|--------|
| WC02 รด **1×3** (แนวนอน/แนวตั้ง ผ่าน tile ที่กด E) | ✅ code |
| ฤดูร้อน + Rare + Scorching → **หัก 1** (ไม่หักคู่) | ✅ code |
| `WateringCanAction.cs` facade | ✅ code |
| Water wear ผ่าน `FarmToolDurabilityWearBridge` | ✅ code |
| WC01 ยัง 1×1 | ✅ code |
| Manual runtime (มิ้ว) | ✅ **OFFICIAL 2026-05-30** |

## Scope OUT

| รายการ | หมายเหตุ |
|--------|----------|
| Legacy FP001 panel Rare parity | optional ทีหลัง |
| §B PARTIAL OFFICIAL CLOSE | ✅ 2026-05-30 |

---

## Code changes

| ไฟล์ | การเปลี่ยน |
|------|------------|
| **`WateringCanAction.cs`** *(ใหม่)* | facade: validate · area · consume · wear · toast |
| **`WateringCanAreaRules.cs`** *(ใหม่)* | 1×3 line pick H/V |
| **`WateringCanSeasonalChargeRules.cs`** *(ใหม่)* | WC02 summer Scorching = 1 charge |
| **`WorldFarmTileCellLookupBridge.cs`** *(ใหม่)* | cell → tile map |
| `WateringCanSeasonalConsume.cs` | `TryConsumeForEquippedTool` |
| `WateringCanToolRules.cs` | `IsRareWateringCanItemId` · `WaterDurabilityCost` |
| `ActiveWateringSystem.cs` | delegate → `WateringCanAction` |
| Tests | `WateringCanAreaRulesTests` · `WateringCanSeasonalChargeRulesTests` |

---

## EditMode

```
WateringCanAreaRulesTests + WateringCanSeasonalChargeRulesTests → 6/6 Passed
Full EditMode: 892/892 Passed (TestResults-B1b-FullEditMode.xml · 2026-05-30)
PlayMode: 44/44 Passed (มิ้ว · Test Runner 2026-05-30)
```

---

## Manual checklist — ✅ มิ้ว sign-off 2026-05-30

> Shift+K grant Rare · ขุด **3 ช่องเรียง** · ปลูกทุกช่อง · durability 94/100 ใน capture

```
[x] 1. Rare · E ช่องกลาง → "Watered 3 tiles!" · 3 ช่อง watered
[x] 2. WC01 common → รดแค่ 1 ช่อง
[x] 3. Summer + Scorching + Rare → หัก charge 1
[x] 4. WC01 + Scorching → หัก 2 (regression · ยืนยันร่วมกับ #2 session)
[x] 5. Durability bar บัวลดหลังรด (Rare 94/100)
[x] 6. WF-LOOP regression (ยืนยันร่วม B-1a + session นี้)
```

---

## 🛑 STOP §B-1b — ✅ OFFICIAL CLOSE 2026-05-30

```
EditMode: 892/892 · PlayMode: 44/44
Manual: มิ้ว sign-off 2026-05-30
§B-1 (B-1a+B-1b): ✅ OFFICIAL CLOSE
ถัดไป: §B-8 (Fishing integrate)
```
