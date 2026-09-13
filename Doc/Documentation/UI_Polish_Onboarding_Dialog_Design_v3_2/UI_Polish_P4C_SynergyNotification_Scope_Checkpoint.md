# UI Polish — §P4-C Synergy Notification UI

> **Parent:** [`UI_Polish_Integration_Checkpoints.md`](UI_Polish_Integration_Checkpoints.md)  
> **สถานะ:** ✅ **OFFICIAL CLOSE** (2026-06-03 · มิ้ว **ปิดจากรูป manual เดิม**)

---

## Scope

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| P4-C.1 | วางคู่ synergy → toast + glow + bonus popup | [x] | [x] RS001+SV003 re-verify |
| P4-C.2 | เก็บ/ขายอาคาร → toast ปิด + glow หาย | [x] | [x] Store in bag |
| P4-C.3 | SY009 rare → "exceeds cap" | [x] | [x] AM003+AM006 |
| P4-C.4 | bonus popup กลางจอ 3s (+20% ResidentSpending) | [x] 2 tests | [x] มิ้ว |

## ไฟล์ (รวม bonus popup)

| ไฟล์ | บทบาท |
|------|--------|
| `SynergyNotificationUI.cs` | subscribe activate/deactivate |
| `SynergyNotificationUiRules.cs` | toast copy + 3s |
| `SynergyNotificationToastBridge.cs` | ToastQueue top |
| `SynergyNotificationBonusFormatRules.cs` | `+20% ResidentSpending` |
| `SynergyNotificationBonusToastBridge.cs` | popup กลางจอ 3s |
| `SynergyNotificationGlowBridge.cs` | golden tint |
| `SynergyNotificationGlowMarkerResolveBridge.cs` | RS001 marker lookup |
| `BuildingSynergyPlacementLateSubscribeBridge.cs` | late subscribe |
| `CommercialPadPlacedBuildingPostPlaceClickBridge.cs` | LMB collider retrofit |

## Regression

- **EditMode:** **1095/1095** · **PlayMode:** **44/44** (มิ้ว re-verify 2026-06-03)
- Toast duration: **3s** (activate + deactivate)
- Toast synergy **English only** (reuse `BuildingInfoPanelSynergyTabEnglishCopyRules`)

## 🎉 STOP §P4-C OFFICIAL CLOSE — ถัดไป **§P4-D**
