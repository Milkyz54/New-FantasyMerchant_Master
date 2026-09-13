# UI Polish — §P2-D Day Unlock Curve

> **Parent:** [`UI_Polish_Integration_Checkpoints.md`](UI_Polish_Integration_Checkpoints.md)  
> **สถานะ:** ✅ **OFFICIAL CLOSE** (2026-06-03)

---

## Manual (OB-T)

| # | Test | สถานะ | หมายเหตุ |
|---|------|--------|----------|
| OB-T09 | วัน 10 / Phase 2 แนะนำ | [x] มิ้ว | ไม่เห็น toast Day 10 — ยอมรับ **Phase 2 unlocked!** modal (รูป 3) แทน narrative · city ยัง Phase gate |
| OB-T10 | Load วัน 8 · Hero swap | [x] มิ้ว | |
| OB-T13 | New game / Welcome | [x] มิ้ว | รูป 6 — title + flow ใหม่ |

## Fix หลัง manual (รูป 5)

**อาการ:** Phase 2 popup ทับ title screen (New Game / Play Old)

**สาเหตุ:** popup DDOL ค้าง + phase advance ตอน restore UT001/UT002 ขณะ entry UI เปิด

**แก้ (ไฟล์ใหม่ + จุดเล็ก):**
- `PhaseUnlockPopupShowRules` · `PhaseUnlockPopupRestoreSuppressBridge`
- `OnboardingNewGameSessionResetBridge` — reset phase/registry ตอน New Game
- `PhaseUnlockPopupListenBridge` · `OnboardingTitleScreenModal.Present` · `UtilityPlacedBuildingSaveBridge` restore wrap

## EditMode

- [x] **1055/1055** (+2 `PhaseUnlockPopupShowRulesTests`) · PlayMode **44/44** (มิ้ว)

## 🎉 STOP §P2-D OFFICIAL CLOSE

Gate **Phase 2 Onboarding** — รอ OB-T14 / gate checklist ก่อน Phase 3
