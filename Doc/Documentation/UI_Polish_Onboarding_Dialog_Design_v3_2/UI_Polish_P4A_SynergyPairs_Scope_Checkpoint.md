# UI Polish — §P4-A SynergyPairs.json

> **Parent:** [`UI_Polish_Integration_Checkpoints.md`](UI_Polish_Integration_Checkpoints.md)  
> **แผน:** [`UI_Polish_Implementation_Plan_v1_0.md`](UI_Polish_Implementation_Plan_v1_0.md) § Phase 4  
> **สถานะ:** ✅ **OFFICIAL CLOSE** (2026-06-03)

---

## Scope

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| P4-A.1 | `SynergyPairs.json` parse ไม่ error | [x] 5 tests | — |
| P4-A.2 | ทุก building ID ตรง `BuildingDB.json` | [x] | — |
| P4-A.3 | SY009 (AM003+AM006) `isRareSynergy: true` | [x] | — |
| P4-A.4 | ครบ **10 คู่** ตาม Design §15.2 | [x] | — |

## ไฟล์ใหม่

| ไฟล์ | บทบาท |
|------|--------|
| `Assets/Resources/Data/SynergyPairs.json` | 10 synergy pairs tuning |
| `BuildingSynergyPairJson.cs` | JSON DTO |
| `BuildingSynergyPairsCatalog.cs` | load + lookup |
| `BuildingSynergyPairsCatalogRules.cs` | ID validation + rare helper |
| `BuildingSynergyPairsCatalogTests.cs` | 5 tests |

## Touch

ไม่มี — ระบบใหม่ทั้งหมด (ไม่แตะ `BuildingDataCatalog` / `BuildingSystem`)

## Regression

- Filter: `BuildingSynergyPairsCatalogTests|BuildingSynergyBuildingIdValidationTests`
- **ผล:** exit code **0 (Ok)**

## Gate §P4-A

- [x] P4-A.1–A.4 ครบ
- [x] EditMode tests ผ่าน

## 🎉 STOP §P4-A OFFICIAL CLOSE — ถัดไป **§P4-B** (`BuildingSynergySystem`)
