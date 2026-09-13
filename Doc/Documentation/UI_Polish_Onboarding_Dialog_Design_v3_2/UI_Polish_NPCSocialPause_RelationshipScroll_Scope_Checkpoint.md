# UI Polish — NPC Social Pause + Relationship Scroll + Gift

> **Parent:** [`UI_Polish_Integration_Checkpoints.md`](UI_Polish_Integration_Checkpoints.md)  
> **สถานะ:** ✅ **OFFICIAL CLOSE** (2026-06-03 · มิ้ว)

---

## Scope

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| NS-1 | NPC หยุดเดินตอนคุย (T) / มอบของขวัญ (F) · เดินต่อหลังปิด | [x] 3 tests | [x] มิ้ว |
| NS-2 | Relationship panel (R) — scroll wheel ทำงาน + เร็วขึ้น | [x] viewport fix | [x] มิ้ว |
| NS-3 | มอบของขวัญ → ลดไอเทม hero bag (I) | [x] 3 tests | [x] มิ้ว |
| NS-4 | มอบของขวัญสำเร็จ → toast **Thank you!** 3 วิ | [x] code | [x] มิ้ว |

## ไฟล์ใหม่

| ไฟล์ | บทบาท |
|------|--------|
| `NpcSocialInteractWanderPauseRules.cs` | pause set แยกจาก shop |
| `NpcSocialInteractWanderPauseBridge.cs` | pause/resume ตอน dialogue + gift |
| `RelationshipPanelScrollBridge.cs` | viewport child + scrollSensitivity 400 |
| `NpcSocialInteractWanderPauseRulesTests.cs` | 3 tests |
| `GiftInteractionHeroBagBridge.cs` | hero bag (I) read/remove/restore |
| `GiftInteractionThankYouToastBridge.cs` | Thank you! toast 3s |
| `GiftInteractionHeroBagBridgeTests.cs` | 3 tests |

## Touch (surgical)

| ไฟล์ | จุดแก้ |
|------|--------|
| `ShopNpcWander.cs` | เช็ค social pause ใน `Update` |
| `TalkInteraction.cs` | `PauseWanderForNpc` ก่อนเปิด dialogue |
| `DialoguePanel.cs` | `OnDialogueClosed` ใน `SetVisible(false)` |
| `GiftInteraction.cs` | hero bag bridge + thank-you toast |
| `RelationshipPanel.cs` | viewport child + scroll bridge |

## Regression

- **EditMode:** **1074/1074** (มิ้ว 2026-06-03)
- **PlayMode:** **44/44** (มิ้ว 2026-06-03)

## Manual smoke (verified)

- [x] เข้า shop — NPC เดินปกติ
- [x] **T** คุย → NPC หยุด · ปิด dialogue → เดินต่อ
- [x] **F** มอบของขวัญ → NPC หยุด · ปิด/มอบเสร็จ → เดินต่อ
- [x] **F** มอบของขวัญ → hero bag (I) **ลด 1**
- [x] มอบสำเร็จ → popup **Thank you!** ~3 วิ
- [x] **R** Relationships — scroll wheel เลื่อนรายการได้ (10+ NPC)

## 🎉 STOP — OFFICIAL CLOSE
