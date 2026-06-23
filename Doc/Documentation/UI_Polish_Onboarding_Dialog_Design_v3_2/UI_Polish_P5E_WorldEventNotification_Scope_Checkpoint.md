# UI Polish — §P5-E World Event Notifications

> **Parent:** [`UI_Polish_Integration_Checkpoints.md`](UI_Polish_Integration_Checkpoints.md)  
> **แผน:** [`UI_Polish_Implementation_Plan_v1_0.md`](UI_Polish_Implementation_Plan_v1_0.md) § Phase 5  
> **สถานะ:** ✅ **OFFICIAL CLOSE** (2026-06-03 · มิ้ว **1129 EM · 44 PM** + manual ครบ)

---

## Scope

| # | Checkpoint | EditMode | Manual (มิ้ว) |
|---|------------|----------|---------------|
| P5-E.1 | Blood Moon trigger → notification ถูกประเภท | [x] | [x] |
| P5-E.2 | Carbon Crisis trigger → notification + warning icon | [x] | [x] |

## ไฟล์ใหม่

| ไฟล์ | บทบาท |
|------|--------|
| `WorldEventNotificationType.cs` | enum: BloodMoon · Kappa · Festival · CarbonCrisis |
| `WorldEventNotificationRules.cs` | map night event · carbon band · copy/style (**EN**) |
| `WorldEventNotification.cs` | `Show(type)` → ToastQueue |
| `WorldEventNotificationNightEventSubscribeBridge.cs` | Blood Moon / Festival → toast |
| `WorldEventNotificationCarbonCrisisDayBridge.cs` | day advance → crisis warning |
| `WorldEventNotificationCarbonCrisisDedupRules.cs` | 1 toast / display day |
| `WorldEventNotificationKappaNotifyBridge.cs` | Kappa spawn hook |
| `WorldEventNotificationRulesTests.cs` | 5 EditMode tests |
| `EditorPlayNightEventTestGrant.cs` | Shift+8 force Night Festival (Editor manual) |
| `KappaSpawnForestResolveRules.cs` | ForestZone pond gate สำหรับ Kappa |
| `KappaSpawnForestResolveRulesTests.cs` | 3 EditMode tests |
| `KappaNpcSpawnVisualRules.cs` | sprite ม่วงบน placeholder ตอน spawn |
| `KappaNpcSpawnVisualRulesTests.cs` | 1 EditMode test |

## Touch (surgical)

| ไฟล์ | จุด |
|------|-----|
| `KappaSpawnSystem.cs` | spawn visual + Forest gate + notify |
| `CityDashboardPanel.cs` | แสดง `Net Carbon: {value}` กด **C** |

## Regression

- **ผล:** **1129/1129 EM** · **44/44 PM** (มิ้ว sign-off)

## Manual (มิ้ว — ผ่าน)

- [x] P5-E.1 Blood Moon toast
- [x] P5-E.2 Night Festival (**Shift+8**)
- [x] P5-E.3 Kappa ม่วง ForestZone pond
- [x] P5-E.4 Carbon Crisis — วาง production **×5** → toast `Net Carbon: 275` (มิ้ว)

### ดูค่า Carbon

- กด **C** → **City Dashboard** → บรรทัด **Net Carbon: {ค่าจริง}** (Pollution bar cap 100%)
- Toast วิกฤตแสดงค่าเต็มตอน Sleep/day advance

## Gate §P5-E

- [x] P5-E.1–E.4 ครบ
- [x] Toast copy **English** (post-close polish)
- [x] มิ้ว manual + regression sign-off

## 🎉 STOP §P5-E OFFICIAL CLOSE — ถัดไป **§P5-F** (NPCRelationshipMilestone)
