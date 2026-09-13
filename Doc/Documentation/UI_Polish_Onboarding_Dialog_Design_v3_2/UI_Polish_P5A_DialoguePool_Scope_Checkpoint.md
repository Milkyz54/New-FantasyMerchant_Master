# UI Polish — §P5-A Dialogue Pool JSON

> **Parent:** [`UI_Polish_Integration_Checkpoints.md`](UI_Polish_Integration_Checkpoints.md)  
> **แผน:** [`UI_Polish_Implementation_Plan_v1_0.md`](UI_Polish_Implementation_Plan_v1_0.md) § Phase 5  
> **สถานะ:** ✅ **OFFICIAL CLOSE** (2026-06-03 · มิ้ว regression **1105 EM · 44 PM**)

---

## Scope

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| P5-A.1 | `DialogueData.json` — NPC อาแปะ anti-repeat (ไม่ซ้ำ 3 ครั้งติด) | [x] | — |
| P5-A.2 | `SystemDialogData.json` — marriage dialog pool ครบ 10 dateable | [x] | — |
| P5-A.3 | ไม่มี registered NPC return null dialog | [x] | — |
| P5-A.4 | `HeroSpeechPool.json` — 17 triggers (10 general + 7 class) | [x] | — |
| P5-A.5 | `HeartEventData.json` — Zincrae milestones §19.4 | [x] | — |

## ไฟล์ใหม่

| ไฟล์ | บทบาท |
|------|--------|
| `Assets/Resources/Data/HeroSpeechPool.json` | Hero speech bubble pool §19.2 |
| `Assets/Resources/Data/SystemDialogData.json` | Confirm/Info + marriage §19.3–19.4 |
| `HeroSpeechPoolJson.cs` / `HeroSpeechPoolCatalog.cs` | load + lookup |
| `HeroSpeechPoolPickRules.cs` / `DialogueAntiRepeatPickRules.cs` | anti-repeat picker |
| `HeroSpeechPoolCoverageRules.cs` | expected trigger counts |
| `SystemDialogDataJson.cs` / `SystemDialogDataCatalog.cs` | system dialog lookup |
| `SystemDialogDataCoverageRules.cs` | marriage id validation |
| `LoanSharkApeDialogStageRules.cs` | debt state → DialogueCatalog stage |
| `DialogueDataCoverageRules.cs` | 16 NPC coverage list |
| `DialoguePoolCatalogTests.cs` | 6 P5-A tests |

## Touch (surgical)

| ไฟล์ | จุด |
|------|-----|
| `DialogueData.json` | append 6 NPC entries (ape, kappa, zincrae, ambient ×3) |
| `HeartEventData.json` | append Zincrae heart events |
| `DialogueSystemTests.cs` | NPC count 10 → 16 |

## Regression

- Filter: `DialoguePoolCatalogTests|DialogueSystemTests`
- **ผล:** **12/12 Passed** · project EditMode **1105/1105** · PlayMode **44/44** (มิ้ว 2026-06-03)

## Gate §P5-A

- [x] P5-A.1–A.5 ครบ
- [x] EditMode tests ผ่าน

## 🎉 STOP §P5-A OFFICIAL CLOSE — ถัดไป **§P5-B** (`HeroSpeechBubble.cs`)
