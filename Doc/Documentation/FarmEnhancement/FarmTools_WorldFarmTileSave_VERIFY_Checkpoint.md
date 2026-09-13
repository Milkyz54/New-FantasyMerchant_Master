# Farm Tools — WorldFarmTile Save/Load VERIFY Checkpoint

> **Parent:** [`FarmEnhancement_Integration_Checkpoints.md`](FarmEnhancement_Integration_Checkpoints.md) · [`FarmTools_FreeformTilling_VERIFY_Checkpoint.md`](FarmTools_FreeformTilling_VERIFY_Checkpoint.md)
> **Updated:** 2026-05-31 (OFFICIAL CLOSE)

---

## Scope

Free-form **`WorldFarmTile`** (ขุดด้วย Hoe + E ผ่าน `WorldFarmTillController`) **persist** หลัง Save & Quit → Load

**แยกจาก:** `farmPlots[]` / FP001 legacy path

**กฎ:**
- `WorldFarmTileSaveBridge.cs` + `WorldFarmTileRestoreRuntimeBootstrap.cs` (ไฟล์ใหม่)
- เพิ่ม `WorldFarmTileSnapshot` + `worldFarmTiles[]` ใน **`GameSaveFile.cs`** เท่านั้น
- Wire ผ่าน **`GameSaveHeroEquipmentWireBridge`** — **ไม่ rewrite** `SaveSystem.cs`
- Touch เฉพาะจุด: `WorldFarmTile.BuildSnapshot` / `RestoreFromSnapshot` · `WorldFarmTillController` cell register

**ไฟล์ใหม่:**
- `WorldFarmTileSaveBridge.cs`
- `WorldFarmTileRestoreRuntimeBootstrap.cs`
- `FarmEnhancementWorldFarmTileSaveRulesTests.cs`

---

## EditMode

- [x] `BuildSnapshot` / `RestoreFromSnapshot` round-trip
- [x] save bridge populate + apply spawns tiles on Main scene
- [x] empty save clears runtime tiles (`DestroyImmediate` ใน EditMode)
- [x] Run All regression **997/997** EditMode · **44/44** PlayMode (2026-05-31)

## Manual checklist — ✅ OFFICIAL CLOSE 2026-05-31 (มิ้ว)

- [x] Hoe + E ขุดดิน 2–3 จุด
- [x] **Save & Quit → Load** → ดินยังอยู่ · till ซ้ำ cell เดิมไม่ได้
- [~] ปลูก/รด/เก็บ 1 tile → save/load — **waive** (optional)
- [~] FP001 legacy regression — **waive** (ไม่กระทบ path ใหม่)

### Regression

- [x] EditMode **997/997** · PlayMode **44/44**

---

## ✅ OFFICIAL CLOSE WorldFarmTile Save/Load

**วันที่ปิด:** 2026-05-31 · `worldFarmTiles[]` ใน `GameSaveFile`
