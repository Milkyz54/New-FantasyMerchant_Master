# Farm Enhancement — §D-6 Decoration Save/Load VERIFY Checkpoint

> **Parent:** [`FarmEnhancement_Integration_Checkpoints.md`](FarmEnhancement_Integration_Checkpoints.md) · [`FarmEnhancement_D5_VERIFY_Checkpoint.md`](FarmEnhancement_D5_VERIFY_Checkpoint.md)
> **Design:** [`FarmEnhancement_Design_v1_3.md`](FarmEnhancement_Design_v1_3.md) §7 D-6
> **Updated:** 2026-05-31 (implement — หลัง §D-5 OFFICIAL CLOSE)

---

## Scope

§D-6 — บันทึก/โหลด **farm decoration ที่วางบน Main** + **Tab inventory** (Robin ซื้อ) ผ่าน `GameSaveFile`

**กฎ:**
- สร้าง **`FarmDecorationSaveBridge.cs`** (ไฟล์ใหม่)
- เพิ่ม field ใน **`GameSaveFile.cs`** เท่านั้น (`farmDecorations[]` · `farmDecorationTabInventory[]`)
- Wire ผ่าน **`GameSaveHeroEquipmentWireBridge`** — **ไม่ rewrite** `SaveSystem.cs`

**ไฟล์ใหม่:**
- `FarmDecorationSaveBridge.cs`
- `FarmEnhancementD6RulesTests.cs`

---

## EditMode

- [x] round-trip placed entries + Tab inventory
- [x] empty save clears runtime
- [x] Run All regression **989/989** EditMode · **44/44** PlayMode (2026-05-31)

## Manual checklist — ✅ OFFICIAL CLOSE 2026-05-31 (มิ้ว)

- [x] Main → วาง decoration 2–3 ชิ้น
- [x] Robin ซื้อ → Tab inventory คงที่
- [x] **Save & Quit → Load** → ของวาง + Tab counts คงที่
- [x] รื้อ decoration (LMB + Shovel) — ปิดที่ **§B-3** 2026-05-31
- [x] ดินที่ขุด (WorldFarmTile) หลัง load — ปิดที่ **WorldFarmTile save** 2026-05-31

### Regression

- [x] EditMode **989/989** · PlayMode **44/44**

---

## ✅ OFFICIAL CLOSE §D-6 (Decoration Save/Load)

**วันที่ปิด:** 2026-05-31 · scope **decoration + Tab inventory** ผ่าน  
**ถัดไป (นอก §D-6):** **§REG** Farm Enhancement regression gate
