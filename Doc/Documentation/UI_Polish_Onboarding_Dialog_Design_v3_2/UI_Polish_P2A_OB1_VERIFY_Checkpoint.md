# UI Polish — §P2-A §OB1 First Session VERIFY Checkpoint

> **Parent:** [`UI_Polish_P2_Onboarding_AUDIT_Checkpoint.md`](UI_Polish_P2_Onboarding_AUDIT_Checkpoint.md)

---

## Scope (slice 1 — 2026-05-29)

- `OnboardingSaveBridge` + `OnboardingGameSaveWireBridge` → `GameSaveFile` (ไม่ใช้ PlayerPrefs)
- `WelcomeModal` (runtime DDOL · EN copy)
- `OnboardingLegacyTutorialSuppressBridge` → `TutorialOverlay` ไม่รันคู่กับ OB1 ใหม่

**ถัดไป:** **P2-A slice 2** — `CoachMarkSystem` + `HighlightOverlay` · OB-T03/T14 (ENTRY ✅ 2026-06-03)

---

## EditMode

- [x] `OnboardingSaveBridgeTests` — save round-trip · welcome flag
- [ ] Run filter: `OnboardingSaveBridgeTests`

---

## Manual — slice 1

- [x] **OB-T01:** Welcome ขึ้น · **ไม่มี** hint ซ้อน (`OnboardingWelcomeUiBlockRules`) — มิ้ว re-check 2026-05-29
- [x] **OB-T02:** หลัง Start → Save & Quit → Load → Welcome **ไม่**ขึ้นอีก (มิ้ว 2026-05-29)
- [x] Regression: หลังปิด Welcome → hints [E]/[F] กลับมาปกติ (มิ้ว 2026-05-29)
- [x] Regression: `TutorialOverlay` suppress คู่ OB1 ใหม่ (code)

### OB-T01 vs Stardew title (scope มิ้ว)

| แผน design v3.2 (ตอนนี้) | ที่มิ้วอยากได้ |
|---------------------------|----------------|
| Welcome modal หลังโหลด **Main** (popup EN) | หน้า **Title / ภาพพื้นหลัง** แบบ Stardew (Asset Store) |
| ยังไม่มี | **สร้าง/แต่งตัวฮีโร่ก่อน**เข้าเมือง |

→ แยก gate **`P2-A-ENTRY`** (Title scene + Hero create) — **ยังไม่ implement** · slice 1 = Welcome + save เท่านั้น

---

## 🎉 STOP §P2-A slice 1 — OFFICIAL CLOSE (2026-05-29)

- EditMode **1008/1008** · PlayMode **44/44** (มิ้ว)
- Manual OB-T01/T02 + hint regression ✅
- **ถัดไป:** [`UI_Polish_P2A_ENTRY_Scope_Checkpoint.md`](UI_Polish_P2A_ENTRY_Scope_Checkpoint.md) (ก่อน CoachMark)
