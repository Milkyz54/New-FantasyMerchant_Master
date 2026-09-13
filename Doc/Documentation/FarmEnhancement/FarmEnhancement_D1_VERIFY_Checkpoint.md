# Farm Enhancement — §D-1 FarmDecorationSystem VERIFY Checkpoint

> **Parent:** [`FarmEnhancement_Integration_Checkpoints.md`](FarmEnhancement_Integration_Checkpoints.md)
> **Design:** [`FarmEnhancement_Design_v1_3.md`](FarmEnhancement_Design_v1_3.md) §5
> **Updated:** 2026-05-30 · ✅ **OFFICIAL CLOSE**

---

## Scope

§D-1 — วาง / รื้อ decoration บน **grid 1×1** ใน **Main** (consume / return hero bag)

**ไฟล์ใหม่ (`Assets/Scripts/Farm/Decoration/`):**
- `FarmDecorationSystem.cs` — place · remove · pending item (for §D-2 panel)
- `FarmDecorationGridRules.cs` · `FarmDecorationPlacementRules.cs`
- `FarmDecorationHeroBagBridge.cs` · `FarmDecorationVisualBridge.cs` · `FarmDecorationVisualRules.cs`
- `FarmDecorationPlacedEntry.cs` · `FarmDecorationRuntimeBootstrap.cs`

**Touch (เฉพาะจุด):** `FarmSystem.Initialize()` → `FarmDecorationRuntimeBootstrap.EnsureInitialized()`

**Hotfix (EditMode regression):** `DontDestroyOnLoad` + bootstrap เฉพาะ `Application.isPlaying`

---

## EditMode

- [x] `FarmEnhancementD1RulesTests` — grid · placement · system
- [x] Run All **952/952** · regression `BootstrapRuntimeSafetyTests` · `FarmLifecycleTests` ผ่าน

**Unity filter:** `FarmEnhancementD1RulesTests`

---

## Manual checklist — ✅ ผ่าน (sign-off 2026-05-30)

- [x] EditMode **952/952** · PlayMode **44/44**
- [x] §C / §B regression ไม่แตก
- [x] Core API place/remove/pending พร้อมสำหรับ §D-2 panel

---

## 🛑 STOP §D-1

✅ **OFFICIAL CLOSE 2026-05-30** · EM **952/952** · PM **44/44**

**ถัดไป:** **§D-2 FarmDecorationPanel**
