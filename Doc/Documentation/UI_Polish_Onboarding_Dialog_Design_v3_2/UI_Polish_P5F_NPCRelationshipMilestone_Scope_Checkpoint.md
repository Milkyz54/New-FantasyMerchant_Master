# UI Polish — §P5-F NPC Relationship Milestone

> **Parent:** [`UI_Polish_Integration_Checkpoints.md`](UI_Polish_Integration_Checkpoints.md)  
> **แผน:** [`UI_Polish_Implementation_Plan_v1_0.md`](UI_Polish_Implementation_Plan_v1_0.md) § Phase 5  
> **สถานะ:** ✅ **OFFICIAL CLOSE** — 2026-06-18 (EditMode + PlayMode manual ผ่านครบ)

---

## Scope

| # | Checkpoint | EditMode | Manual (มิ้ว) |
|---|------------|----------|---------------|
| P5-F.1 | Heart level ขึ้น → milestone toast | [x] | [x] |
| P5-F.2 | Marriage accept / reject → milestone toast | [x] | [x] |

## ไฟล์ใหม่

| ไฟล์ | บทบาท |
|------|--------|
| `NPCRelationshipMilestoneRules.cs` | copy EN · heart / marriage |
| `NPCRelationshipMilestone.cs` | `ShowHeartMilestone` / marriage toasts |
| `NPCRelationshipMilestoneHeartTrackRules.cs` | detect red-heart increase |
| `NPCRelationshipMilestoneHeartSubscribeBridge.cs` | `OnRelationshipChanged` |
| `NPCRelationshipMilestoneMarriageSubscribeBridge.cs` | `OnMarriageOccurred` |
| `NPCRelationshipMilestoneMarriageRejectBridge.cs` | propose fail toast |
| `NPCRelationshipMilestoneRulesTests.cs` | 4 EditMode tests |

## Touch (surgical)

| ไฟล์ | จุด |
|------|-----|
| `ProposeInteraction.cs` | reject → `NPCRelationshipMilestoneMarriageRejectBridge` |

## Regression

- Filter: `NPCRelationshipMilestoneRulesTests`
- **คาดหวัง:** **4/4** · project EditMode **1133/1133** (1129 + 4)

## Manual (มิ้ว) — ✅ ผ่าน

- [x] ให้ของขวัญ Puri จน red heart ขึ้น → toast `Relationship improved!`
- [x] ขอแต่งงานสำเร็จ → toast `said yes!`
- [x] ขอแต่งงานไม่ผ่าน (pink < 10) → toast `Too soon...`

## Gate §P5-F

- [x] P5-F.1–F.2 EditMode
- [x] มิ้ว PlayMode manual + regression sign-off

## ✅ OFFICIAL CLOSE §P5-F — 2026-06-18 · ถัดไป **§P6**
