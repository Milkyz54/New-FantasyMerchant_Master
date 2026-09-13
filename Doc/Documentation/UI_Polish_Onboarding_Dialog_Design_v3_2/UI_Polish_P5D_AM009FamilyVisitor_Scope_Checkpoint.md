# UI Polish — §P5-D AM009 Family Visitor Bridge

> **Parent:** [`UI_Polish_Integration_Checkpoints.md`](UI_Polish_Integration_Checkpoints.md)  
> **แผน:** [`UI_Polish_Implementation_Plan_v1_0.md`](UI_Polish_Implementation_Plan_v1_0.md) § Phase 5  
> **สถานะ:** ✅ **OFFICIAL CLOSE** (2026-06-03 · มิ้ว **1120 EM · 44 PM** + Day 13 manual)

---

## Scope

| # | Checkpoint | EditMode | Manual (มิ้ว) |
|---|------------|----------|---------------|
| P5-D.1 | AM009 active → visitor spending = base × 1.3 | [x] | [x] |
| P5-D.2 | ไม่มี AM009 → ไม่มี multiplier | [x] | — |
| P5-D.3 | Daily Summary → `Family Tourism Bonus: +XXG` | — | [x] |

## ไฟล์ใหม่

| ไฟล์ | บทบาท |
|------|--------|
| `Am009FamilyVisitorWindowRules.cs` | AM009 · ×1.3 · 5G/visitor/day |
| `Am009FamilyVisitorSpendingRules.cs` | คำนวณ base + bonus (pure rules) |
| `Am009FamilyVisitorActiveRules.cs` | นับ AM009 บน commercial pad |
| `Am009FamilyVisitorDailyBridge.cs` | record ledger + summary store |
| `Am009FamilyVisitorDailyApplyDedupRules.cs` | dedup — mark เฉพาะเมื่อ apply สำเร็จ |
| `Am009FamilyVisitorDailySummaryStore.cs` | bonus สำหรับ summary |
| `Am009FamilyVisitorSleepPreSummaryBridge.cs` | hook ก่อน sleep summary |
| `DailySummaryAm009FamilyTourismFormatBridge.cs` | บรรทัด bonus ใน panel |
| `DailySummaryAm009FamilyTourismSleepPanelBridge.cs` | ส่ง bonus จาก SleepPanel → summary |
| `Am009FamilyVisitorSpendingRulesTests.cs` | 6 EditMode tests |

## Touch (surgical)

| ไฟล์ | จุด |
|------|-----|
| `DailySummaryPanel.cs` | append family tourism line (SleepPanel bridge ก่อน store) |
| `SleepPanel.cs` | `TryApplyForConcludingDay` หลัง snapshot ก่อน `AdvanceDay` · `SetPendingBonus` ก่อน summary |

## Root cause (มิ้วรอบ 1–2 ไม่ผ่าน)

1. `TryApply` ถูกเรียก **ก่อน** `CaptureDayStartSnapshot` → Gold earned = 0
2. Dedup mark วันแม้ไม่มี AM009
3. `dayIndex` ใช้หลัง `AdvanceDay` (ผิดวัน) + `SleepSequenceRoutine` เรียก apply ซ้ำหลัง summary
4. Detect AM009 — ใช้ `BuildingPlacementRuntimeResolver` + `GetCountForBuildingId`
5. Bonus ส่งเข้า summary ผ่าน `DailySummaryAm009FamilyTourismSleepPanelBridge` (กัน store race)

## Regression

- Filter: `Am009FamilyVisitorSpendingRulesTests`
- **ผล:** **6/6 Passed** · project EditMode **1120/1120** · PlayMode **44/44** (มิ้ว sign-off)

## Manual (มิ้ว — ผ่าน)

- วาง **AM009** บน commercial pad ✅
- Sleep Day 13 → `Gold earned: +120` · `Family Tourism Bonus: +120G` ✅

## Gate §P5-D

- [x] P5-D.1–D.3 ครบ
- [x] มิ้ว manual + regression sign-off

## 🎉 STOP §P5-D OFFICIAL CLOSE — ถัดไป **§P5-E** (WorldEventNotification)
