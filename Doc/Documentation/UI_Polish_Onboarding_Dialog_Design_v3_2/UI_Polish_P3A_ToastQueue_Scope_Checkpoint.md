# UI Polish — §P3-A Unified Toast Queue



> **Parent:** [`UI_Polish_Integration_Checkpoints.md`](UI_Polish_Integration_Checkpoints.md)  

> **สถานะ:** ✅ **OFFICIAL CLOSE** (2026-06-03 · มิ้ว manual ครบ)



---



## EditMode / PlayMode



- [x] **1060/1060** EditMode · **44/44** PlayMode



## Manual smoke



| # | Test | สถานะ |

|---|------|--------|

| Gold ไม่พอ | building shop แดง + toast | [x] มิ้ว |

| Bag เต็ม | livestock toast | [x] มิ้ว |

| Craft toast | overlay เหนือ H panel · success/fail | [x] มิ้ว |

| List scroll | recipe list sensitivity 400 | [x] มิ้ว |

| Editor hotkeys | Shift+C/F/W + C dashboard | [x] มิ้ว |



## เทสคราฟ — ของในเป๋า [I] (Editor Play)



| วิธี | รายละเอียด |

|------|------------|

| **Shift+C** | craft test kit → [I] |

| **Shift+F** | food craft mats |

| **Shift+W** | weapon mats · ไม่เดินหน้า |

| เมนู | `FantasyMerchant → Debug → P3-A → Grant Craft Test Kit` |



**Grant hotkey host:** `EditorPlayShiftGrantHotkeyBridge` (always-on — onboarding ปิด `RuntimeEconomyHudStrip`)  

**Craft toast:** `CraftStationResultToastBridge` overlay sort 32766 · กลางจอ  

**Scroll:** `NpcCraftWorkstationListScrollBridge`



## ไฟล์ใหม่ (P3-A)



| กลุ่ม | ไฟล์ |

|--------|------|

| Core | `ToastQueueManager` · `ToastQueueDisplayBridge` · rules · tests (4) |

| Craft test | `EditorPlayCraftTestKitGrant` · `P3AManualCraftTestEditorMenu` · `EditorPlayShiftGrantHotkeyBridge` · `EditorPlayShiftHotkeyRules` |

| Craft UX | `NpcCraftWorkstationListScrollBridge` · `CraftStationCraftButtonInteractRules` |



## 🎉 STOP §P3-A OFFICIAL CLOSE



ถัดไป **§P3-B** [`UI_Polish_P3B_BossVictory_Scope_Checkpoint.md`](UI_Polish_P3B_BossVictory_Scope_Checkpoint.md)


