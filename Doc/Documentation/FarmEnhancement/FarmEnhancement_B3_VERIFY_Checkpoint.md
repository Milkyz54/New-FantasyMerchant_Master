# Farm Enhancement — §B-3 Shovel Remove Decoration VERIFY Checkpoint

> **Parent:** [`FarmEnhancement_Integration_Checkpoints.md`](FarmEnhancement_Integration_Checkpoints.md) · [`FarmEnhancement_D6_VERIFY_Checkpoint.md`](FarmEnhancement_D6_VERIFY_Checkpoint.md)
> **Design:** [`FarmEnhancement_Design_v1_3.md`](FarmEnhancement_Design_v1_3.md) §B-3
> **Updated:** 2026-05-31 (OFFICIAL CLOSE)

---

## Scope

§B-3 — สวม **Shovel** / **RareShovel** → **LMB** บน farm decoration บน **Main outdoor** → รื้อ → ของกลับ **Tab inventory** (Robin panel)

**กฎ:**
- สร้างไฟล์ใหม่เท่านั้น — **ไม่ rewrite** `FarmDecorationSystem.cs`
- Wire ผ่าน `FarmDecorationSystem.TryRemoveAt` (§D-1 มี logic คืน Tab แล้ว)
- ไม่แตะ `SaveSystem.cs`

**ไฟล์ใหม่:**
- `FarmShovelDecorationRemoveRules.cs`
- `FarmShovelDecorationRemoveInputBridge.cs`
- `FarmEnhancementB3RulesTests.cs`

---

## EditMode

- [x] rules: UI block · house interior block · LMB button gate
- [x] `TryRemoveAtCell` คืน Tab inventory (regression จาก D-1)
- [x] Run All regression **997/997** EditMode · **44/44** PlayMode (2026-05-31)

## Manual checklist — ✅ OFFICIAL CLOSE 2026-05-31 (มิ้ว)

- [x] วาง decoration 1 ชิ้น → **LMB** (Shovel equipped) → หายจาก map
- [x] Tab inventory +1 (ไม่เข้า hero bag)
- [x] ไม่รื้อเมื่อ: ไม่มี Shovel · Robin shop เปิด · Tab pending placement · cursor บน UI

### Regression

- [x] EditMode **997/997** · PlayMode **44/44**

---

## ✅ OFFICIAL CLOSE §B-3 (Shovel LMB รื้อ Decoration)

**วันที่ปิด:** 2026-05-31  
**Defer:** `ShovelAction.cs` facade (thin delegate) — ไม่ block runtime
