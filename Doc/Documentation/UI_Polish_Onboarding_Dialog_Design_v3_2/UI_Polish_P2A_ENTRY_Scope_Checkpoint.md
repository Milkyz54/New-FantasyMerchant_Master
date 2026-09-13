# UI Polish — §P2-A-ENTRY Title + Hero + Character Create

> **Parent:** [`UI_Polish_P2A_OB1_VERIFY_Checkpoint.md`](UI_Polish_P2A_OB1_VERIFY_Checkpoint.md)  
> **สถานะ:** ✅ **OFFICIAL CLOSE** (2026-06-03) — Title → Hero → Character Create · black backdrop · slot bridge

---

## เป้าหมาย (Stardew-like entry)

```
[Title / พื้นหลังดำ]
  → [เลือกฮีโร่]
  → [สร้างตัวละคร (ชื่อ/ฟาร์ม/appearance)]
  → [เข้า Main / เริ่มผจญภัย]
  → (ถัดไป) CoachMark slice 2
```

---

## ไฟล์ (implement v1 — overlay + slot bridge)

| ไฟล์ | บทบาท |
|------|--------|
| `OnboardingEntryFlowRules.cs` | gate Title / Hero / Character / Welcome |
| `OnboardingEntryCopyRules.cs` | EN copy |
| `OnboardingTitleScreenModal.cs` | Title (`New Game` / `Play The Old One`) |
| `OnboardingHeroCreateModal.cs` | เลือก hero จาก `HeroUnlockStateSystem` |
| `OnboardingCharacterCreateModal.cs` | สร้างตัวละคร (Name/Surname/Farm/Favorite/Gender + appearance) |
| `OnboardingCharacterCreateSaveBridge.cs` | persist character fields ลง `GameSaveFile` |
| `OnboardingCharacterHairColorPlayerOverlayBridge.cs` | runtime hair color/style marker บน player |
| `OnboardingEntrySaveSlotBridge.cs` | `New Game` / `Play The Old One` (2-slot bridge) |
| `OnboardingEntryWorldBackdropRules.cs` | กำหนดเมื่อซ่อนโลก/HUD |
| `OnboardingEntryWorldBackdropBridge.cs` | จอดำ + ปิดกล้อง/HUD + placeholder black camera |
| `OnboardingEntryRuntimeBridge.cs` | schedule หลัง load |
| `OnboardingEntryFlowRulesTests.cs` | EditMode 5 tests |
| `OnboardingEntryWorldBackdropRulesTests.cs` | EditMode 2 tests |

**Touch (surgical):** `OnboardingSaveBridge` · `OnboardingWelcomeUiBlockRules` · `OnboardingGameSaveWireBridge` · `PauseMenuSetup` · `GameSaveFile` · `FarmDecorationPanelInputBridge` (Tab block) · `InteractionManager` / panels / `TalkInteraction` (hotkey block)

---

## Manual ✅ (2026-06-03)

- [x] New game → Title → Hero → Character Create → Main · จอดำ ไม่เห็นโลก/HUD
- [x] Title (`New Game` / `Play The Old One`) ตาม profile state
- [x] Character Create: Name/Surname/Farm/Favorite/Gender ไม่ทับ · Hair + Hair Color แยก
- [x] Character Create: พิมพ์ชื่อ → ไม่เดินเกม · Tab ไม่เปิด Robin panel · hotkey ไม่เด้ง panel
- [x] Hair Color persist + เห็นความต่างในเกม (overlay)
- [x] `Play The Old One` → Hero select บนจอดำ → Next → เข้าเซฟเดิม (ไม่ Character Create)
- [x] Save&Quit จากโซนใด → `Play The Old One` กลับโซน/ตำแหน่งเดิม
- [x] Save&Quit → เข้าใหม่ (ไม่มี entry flow) → เข้าเกมตรง ไม่มีจอดำค้าง
- [x] หลังยืนยัน Character Create → เห็นโลก + HUD

## EditMode

- [x] `OnboardingEntryFlowRulesTests` (5)
- [x] `OnboardingEntryWorldBackdropRulesTests` (2)
- [x] Full EditMode regression **1015/1015** (2026-06-03)
- [x] PlayMode **44/44**

## Polish (post-verify)

- [x] ซ่อน `Rest: Standing (Z)` ระหว่าง entry (`HeroSitRestStatusHudBridge` ใน backdrop bridge)
- [x] แก้ข้อความ Unity `Display 1 No cameras rendering` — placeholder `EntryBlackCamera` (ไม่ใช่ error ใน build)

---

## 🎉 STOP §P2-A-ENTRY — OFFICIAL CLOSE (2026-06-03)

**ถัดไป:** **P2-A slice 2** — `CoachMarkSystem` + `HighlightOverlay` · OB-T03 / OB-T14  
**Audit:** [`UI_Polish_P2_Onboarding_AUDIT_Checkpoint.md`](UI_Polish_P2_Onboarding_AUDIT_Checkpoint.md)
