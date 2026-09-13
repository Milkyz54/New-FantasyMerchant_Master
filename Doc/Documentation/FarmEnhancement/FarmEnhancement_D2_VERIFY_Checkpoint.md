# Farm Enhancement — §D-2 FarmDecorationPanel VERIFY Checkpoint

> **Parent:** [`FarmEnhancement_Integration_Checkpoints.md`](FarmEnhancement_Integration_Checkpoints.md) · [`FarmEnhancement_D1_VERIFY_Checkpoint.md`](FarmEnhancement_D1_VERIFY_Checkpoint.md)
> **Design:** [`FarmEnhancement_Design_v1_3.md`](FarmEnhancement_Design_v1_3.md) §5.1
> **Updated:** 2026-05-30 · ✅ **OFFICIAL CLOSE**

---

## Scope

§D-2 — **[Tab]** บน **Main ทั้งแมพ** (Stardew-style farm area) → เปิด/ปิด panel · เลือก decoration จาก hero bag · **LMB** วางบนพื้น

> Farm play area scope: [`FarmEnhancement_MainFarmPlayArea_VERIFY_Checkpoint.md`](FarmEnhancement_MainFarmPlayArea_VERIFY_Checkpoint.md)

**ไฟล์ใหม่:**
- `FarmDecorationPanel.cs` · `FarmDecorationPanelBuildBridge.cs`
- `FarmDecorationPanelZoneRules.cs` · `FarmDecorationPanelCandidateRules.cs`
- `FarmDecorationPanelToggleRules.cs` · `FarmDecorationPanelPlacementInputRules.cs`
- `FarmDecorationPanelInputBridge.cs` · `FarmDecorationPanelVisibilityRules.cs`
- `FarmDecorationPanelHouseInteriorScopeRules.cs` — ปิด panel ตอน **E เข้าบ้าน**

**Touch (เฉพาะจุด):** `InteractionHintSuppressRules` — ซ่อน hint ตอน panel เปิด

**Hotfix:** `ShouldClose` ไม่ negate `canUsePanel` · panel ไม่แว๊บปิด

**ไม่แตะ:** `UIManager.cs` (ใช้ input bridge ใหม่แทน)

---

## EditMode

- [x] `FarmEnhancementD2RulesTests` · `MainFarmPlayAreaRulesTests`
- [x] Run All **958/958** · PlayMode **44/44**

**Unity filter:** `FarmDecorationPanel` *(class ชื่อ `FarmDecorationPanel*Tests` — filter `FarmEnhancementD2RulesTests` อาจไม่ match ชื่อ fixture)*

---

## Manual checklist — ✅ ผ่าน (sign-off 2026-05-30)

- [x] **Main** → **Tab** → panel ค้างเปิด · อ่านรายการ decoration ได้
- [x] **Tab** อีกครั้ง → ปิด
- [x] ออก **Forest** → panel ปิดเอง
- [x] **E เข้าบ้าน** → panel ปิดเอง *(logic `IsInsideHouse` · waive re-test หลัง patch)*
- [x] EditMode **958/958** · PlayMode **44/44**

---

## 🛑 STOP §D-2

✅ **OFFICIAL CLOSE 2026-05-30** · EM **958/958** · PM **44/44**

**ถัดไป:** **§D-3** → [`FarmEnhancement_D3_VERIFY_Checkpoint.md`](FarmEnhancement_D3_VERIFY_Checkpoint.md)
