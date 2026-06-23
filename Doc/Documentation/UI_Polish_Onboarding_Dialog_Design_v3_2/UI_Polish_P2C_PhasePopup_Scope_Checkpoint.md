# UI Polish — §P2-C Phase Unlock Popup

> **Parent:** [`UI_Polish_Integration_Checkpoints.md`](UI_Polish_Integration_Checkpoints.md)  
> **สถานะ:** ✅ **OFFICIAL CLOSE** (2026-06-03)

---

## เป้าหมาย

แสดง popup เมื่อ `GamePhaseManager` เปลี่ยน Phase (§OB3) · ฟัง `OnPhaseChanged` (ไม่แตะ `GamePhaseManager.cs`)

## ไฟล์ใหม่

| ไฟล์ | บทบาท |
|------|--------|
| `PhaseUnlockPopupCopyRules.cs` | title/body ต่อ phase |
| `PhaseUnlockPopup.cs` | runtime modal |
| `PhaseUnlockPopupListenBridge.cs` | subscribe `OnPhaseChanged` |
| `PhaseUnlockPopupCopyRulesTests.cs` | EditMode 2 tests |

## Manual (OB-T)

| # | Test | สถานะ | หมายเหตุ |
|---|------|--------|----------|
| OB-T06 | Phase 1→2 | [x] มิ้ว | วาง **UT001+UT002** บน commercial pad สำเร็จ (รูป 3) · `UtilityUaPhaseSyncBridge` advance Phase 2 |
| OB-T15 | Force Phase 3 | [x] มิ้ว | รูป Phase 3 popup + Continue |

**หมายเหตุ OB-T06:** บรรทัด console `MerchantExp … Lv.2` = **เลเวลพ่อค้า (XP)** ไม่ใช่ Game Phase — ถ้าเห็น modal **"Phase 2 unlocked!"** = popup ตรงสเปก

## MikChang hero-bag fix

✅ [`UI_Polish_MikChangShop_HeroBag_VERIFY_Checkpoint.md`](UI_Polish_MikChangShop_HeroBag_VERIFY_Checkpoint.md) — OFFICIAL CLOSE

## EditMode

- [x] `PhaseUnlockPopupCopyRulesTests` (2)
- [x] `UtilityBlueprintHeroBagGrantRulesTests` (3)
- [x] Run All **1045/1045** · PlayMode **44/44** (มิ้ว)

## Follow-up (รูป 5)

- `PhaseUnlockPopupShowRules` — ไม่แสดงทับ title / restore
- `OnboardingNewGameSessionResetBridge` — New Game รีเซ็ต phase + registry

## 🎉 STOP §P2-C OFFICIAL CLOSE
