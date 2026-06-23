# UI Polish — §P5-C AM007 Night Income Bridge

> **Parent:** [`UI_Polish_Integration_Checkpoints.md`](UI_Polish_Integration_Checkpoints.md)  
> **แผน:** [`UI_Polish_Implementation_Plan_v1_0.md`](UI_Polish_Implementation_Plan_v1_0.md) § Phase 5  
> **สถานะ:** ✅ **OFFICIAL CLOSE** (2026-06-03 · มิ้ว **1114 EM · 44 PM** + GameClock re-verify)

---

## Scope

| # | Checkpoint | EditMode | Manual (มิ้ว) |
|---|------------|----------|---------------|
| P5-C.1 | กลางคืน (18–23) + AM007 active → income ×1.5 | [x] | [x] |
| P5-C.2 | กลางวัน + AM007 active → income ปกติ | [x] | — |
| P5-C.3 | กลางคืน → toast `🎭 โรงละครรายได้คืนนี้ ×1.5 (+XG)` | [x] | [x] |
| P5-C.3b | Gold HUD ขึ้นทุกชม. 18–23 (GameClock fix) | — | [x] |

## ไฟล์ใหม่

| ไฟล์ | บทบาท |
|------|--------|
| `Am007NightIncomeWindowRules.cs` | ช่วงเวลา 18:00–23:00 · multiplier 1.5 |
| `Am007NightPassiveIncomeRules.cs` | คำนวณ bonus (pure rules) |
| `Am007NightIncomeActiveRules.cs` | นับ AM007 บน commercial pad |
| `Am007NightPassiveIncomeBridge.cs` | daily tick multiplier hook |
| `Am007NightPassiveIncomeHourTickBridge.cs` | hourly payout 18–23 · GameClock + TimeSystem |
| `Am007NightIncomeToastBridge.cs` | ToastQueue P4 |
| `Am007NightIncomeGameTimeResolveRules.cs` | HUD hour = GameClock → TimeSystem fallback |
| `Am007NightIncomeHourTickDedupRules.cs` | กันจ่ายซ้ำเมื่อสองนาฬิกา tick พร้อมกัน |
| `Am007NightIncomeGoldToastRules.cs` | toast แสดง `+XXXG` ตอน 18:00 |
| `Am007NightPassiveIncomeRulesTests.cs` | 5 EditMode tests |

## Touch (surgical)

| ไฟล์ | จุด |
|------|-----|
| `PassiveIncomeSystem.cs` | เรียก `Am007NightPassiveIncomeBridge` · toast เมื่อ bonus > 0 |
| `CityBuildingSystem.cs` | `GetPassiveIncomeContribution(buildingId)` |

## Manual (มิ้ว — ผ่าน)

- วาง AM007 → รอ HUD 18:00–23:00 (ไม่กด Shift+]) ✅
- Gold +180G × จำนวนหลัง/ชม. ✅ (20 หลัง → +3,600G ตอน 18:00)
- Toast `🎭 โรงละครรายได้คืนนี้ ×1.5 (+3,600G)` ✅

## Regression

- Filter: `Am007NightPassiveIncomeRulesTests`
- **ผล:** **5/5 Passed** · project EditMode **1114/1114** · PlayMode **44/44** (มิ้ว sign-off)

## Gate §P5-C

- [x] P5-C.1–C.3b ครบ
- [x] มิ้ว manual + regression sign-off

## 🎉 STOP §P5-C OFFICIAL CLOSE — ถัดไป **§P5-D** (AM009 Family Visitor)
