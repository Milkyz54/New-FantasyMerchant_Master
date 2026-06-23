# UI Polish — §P3-C Buff Stack Cap Dialogue



> **Parent:** [`UI_Polish_Integration_Checkpoints.md`](UI_Polish_Integration_Checkpoints.md)  

> **สถานะ:** ✅ **OFFICIAL CLOSE** (2026-06-06 · มิ้ว manual ครบ)



---



## EditMode / PlayMode



- [x] **1068/1068** EditMode · **44/44** PlayMode



## Scope



| # | Checkpoint | สถานะ |

|---|------------|--------|

| P3-C.1 | `BuffStackCapRules` — AM001 cap 4 · AM003 cap 3 | [x] code + tests (3) |

| P3-C.2 | `BuffStackCapDialogue` + placement notify bridge | [x] code |

| P3-C.3 | stack == cap → dialogue | [x] มิ้ว AM001×4 · AM003×3 · Carousel×4 |

| P3-C.4 | stack &lt; cap → ไม่ขึ้น | [x] มิ้ว |



## ไฟล์ใหม่



`BuffStackCapRules` · `BuffStackCapDialogueCopyRules` · `BuffStackCapDialogue` · `BuffStackCapPlacementNotifyBridge` · tests (3)



## Touch



- `BuildingPlacementHeroBagBridge.cs` — notify หลัง place สำเร็จ



## Session gate fixes (P3-C มิ้ว · HS6c / P1-B)



| รายการ | ไฟล์ |

|--------|------|

| Building shop merchant Lv hydrate | `NpcShopBuildingMerchantLevelBridge` · `MerchantProgressionRuntimeBootstrap` · tests |

| Shop buy → hero bag (no double expense) | `NpcShopSystem` · `BuildingSystem.TryBuyFromNpc` |

| เก็บ building กลับ → hero bag [I] | `BuildingPlacedReturnToHeroBagBridge` (ใหม่) · `BuildingSystem.TryReturnPlacedToInventory` · tests |

| Hint [E] ทุกโซน (Coach Mark ไม่ block) | `InteractionHintSuppressRules` |

| Season/Weather HUD หลัง ENTRY | `OnboardingEntryWorldBackdropBridge` |



## Manual smoke



- [x] วาง AM001 ครบ 4 → dialogue

- [x] วาง AM003 ครบ 3 → dialogue (Haunted House x3)

- [x] วางไม่ถึง cap → ไม่ขึ้น

- [x] เก็บ building กลับ → [I] เห็น token

- [x] Hint [E] ทุกโซน



## 🎉 STOP §P3-C OFFICIAL CLOSE



ถัดไป **§P3-D** [`UI_Polish_P3D_DialoguePanelTMP_Scope_Checkpoint.md`](UI_Polish_P3D_DialoguePanelTMP_Scope_Checkpoint.md)

