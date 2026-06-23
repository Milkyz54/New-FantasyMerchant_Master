# Farm Enhancement — §D-5 FarmLightController VERIFY Checkpoint

> **Parent:** [`FarmEnhancement_Integration_Checkpoints.md`](FarmEnhancement_Integration_Checkpoints.md) · [`FarmEnhancement_D4_VERIFY_Checkpoint.md`](FarmEnhancement_D4_VERIFY_Checkpoint.md)
> **Design:** [`FarmEnhancement_Design_v1_3.md`](FarmEnhancement_Design_v1_3.md) §7 · **[R-6]** subscribe event only
> **Updated:** 2026-05-31 · **OFFICIAL CLOSE manual มิ้ว 2026-05-31**

**Hotfix (06:00 ไม่ dim):** ลบ dual subscribe `TimeSystem` · sync จาก `GameClock.Hour` ทุกครั้งที่ชั่วโมงเปลี่ยน (รวม `SetTime` ตื่นนอน)

---

## Scope

§D-5 — ไฟทางเดิน farm decoration **เปิด 20:00 · ปิด 06:00** ตาม `GameClock.OnHourChanged`

**กฎ:**
- สร้าง **`FarmLightController.cs`** (ไฟล์ใหม่)
- **ห้าม rewrite** `GameClock.cs` / `DailyCycleSystem.cs` (frozen/stable)
- Subscribe event เท่านั้น (pattern เดียว `PedestrianDayNightRespawnBridge`)

**ไฟล์ใหม่:**
- `FarmLightController.cs` · `FarmLightControllerRules.cs`
- `FarmPathLightVisual.cs` · `FarmPathLightVisualSyncBridge.cs`
- `FarmEnhancementD5RulesTests.cs`

---

## EditMode

- [x] hour **20** → `ShouldTurnOnAtHour` · `TurnOnAll`
- [x] hour **6** → `ShouldTurnOffAtHour` · `TurnOffAll`
- [x] night window 20–05 · path-light item id · visual tint toggle
- [x] Run All regression **987/987** EditMode · **44/44** PlayMode (2026-05-31 · manual sign-off)

## Manual checklist — ✅ OFFICIAL CLOSE 2026-05-31 (มิ้ว)

- [x] วาง farm light (`FarmDecoLt01`) บน Main
- [x] **20:00 / 22:00** → ไฟสว่าง (เหลือง)
- [x] **06:00** → ไฟ dim (เทา) — hotfix GameClock-only
- [x] กลางวันวางใหม่ → dim ทันที

### Regression

- [x] EditMode **987/987** · PlayMode **44/44**

---

## ✅ OFFICIAL CLOSE §D-5

**วันที่ปิด:** 2026-05-31 · **มิ้ว manual sign-off**  
**EditMode:** 987/987 · **PlayMode:** 44/44  
**ถัดไป:** [`FarmEnhancement_D6_VERIFY_Checkpoint.md`](FarmEnhancement_D6_VERIFY_Checkpoint.md) — **§D-6 Decoration Save/Load**
