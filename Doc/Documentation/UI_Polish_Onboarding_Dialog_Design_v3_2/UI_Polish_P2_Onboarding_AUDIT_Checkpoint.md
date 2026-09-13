# UI Polish §P2 — Pre-Implementation Audit (กันทำซ้ำ)

> **Parent:** [`UI_Polish_Integration_Checkpoints.md`](UI_Polish_Integration_Checkpoints.md) §P2  
> **Updated:** 2026-06-03 · **P2-A–D ✅ OFFICIAL CLOSE**

---

## สรุป

| ชั้น | สถานะ | หมายเหตุ |
|------|--------|----------|
| **PF** Pre-Flight | ✅ ปิดแล้ว | `GameSaveFile` fields · `UIManager.RegisterGate` skeleton |
| **P1-A** Item Pickup | ✅ **อย่าทำซ้ำ** | `ItemPickupPopup*` |
| **P1-B** Interaction Hints | ✅ **อย่าทำซ้ำ** | `InteractionHintUI*` · **OB-T07/T08 ปิดใน P1 แล้ว** |
| **P1-C** Error UX | ✅ **อย่าทำซ้ำ** | `ErrorModal*` · E-T01–T06 |
| **§NC** Collision | 🔄 โค้ดมี · manual ค้าง · **ไม่บล็อก P2** |

---

## P2 — ทำ / ไม่ทำซ้ำ

| Gate | ต้องสร้างใหม่ | อย่าทำซ้ำ (มีแล้ว) |
|------|----------------|-------------------|
| **P2-A §OB1** | `WelcomeModal` · `CoachMarkSystem` · `HighlightOverlay` · `OnboardingSaveBridge` | OB-T07/T08 → P1-B · Farm hint ใช้ `InteractionHintUI` |
| **P2-B §OB2** | `ProgressiveUIGatekeeper` · `LockedPanelModal` · implement `RegisterGate` | Phase gate เดิมใน `GamePhaseManager` (FIX-1) |
| **P2-C §OB3** | `PhaseUnlockPopup` | — |
| **P2-D §OB5** | Day curve + phase popup title fix | ✅ OFFICIAL CLOSE |

### Legacy

| ไฟล์ | การทำ |
|------|--------|
| `TutorialOverlay.cs` | **Suppress** เมื่อ P2 path เปิด (ไม่ rewrite coroutine เดิม) · รอ CoachMark แทน |
| `TutorialOverlay` Phase-1 steps | ไม่ลบ — ปิดชั่วคราวจน CoachMark พร้อม |

---

## OB-T แมปกับงานที่ปิดแล้ว

| Test | ทำที่ไหนแล้ว | P2 ต้องทำ |
|------|--------------|-----------|
| OB-T07 | §P1-B InteractionHint | — |
| OB-T08 | §P1-B `InteractionHintSuppressRules` | — |
| OB-T01–02 | — | WelcomeModal + `isFirstSession` |
| OB-T03–04 | — | CoachMark (หลัง P2-A welcome) |
| OB-T04–05, T11–12 | — | P2-B Gatekeeper |
| OB-T06, T15 | — | P2-C Phase popup |
| OB-T09–10, T13–14 | — | P2-D Day curve |

---

## ลำดับ implement (STOP ทีละ gate)

1. **P2-A (slice 1)** ✅ — Welcome + save + hint block  
2. **P2-A-ENTRY** ✅ — Title + Hero + Character create + black backdrop (2026-06-03)  
3. **P2-A (slice 2)** ✅ — CoachMark · crop popup · WorldFarmTile zone persist (2026-06-03)  
4. **P2-B** ✅ — Gatekeeper + `RegisterGate` (2026-06-03)  
5. **P2-C** ✅ — Phase unlock popup + MikChang hero-bag fix (2026-06-03)  
6. **P2-D** ✅ — Day curve + OB-T09/10/13 (2026-06-03)  

**Checkpoint:** [`UI_Polish_P2A_OB1_VERIFY_Checkpoint.md`](UI_Polish_P2A_OB1_VERIFY_Checkpoint.md)
