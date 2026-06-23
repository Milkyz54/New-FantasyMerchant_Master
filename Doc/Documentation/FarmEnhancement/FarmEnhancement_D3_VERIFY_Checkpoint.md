# Farm Enhancement — §D-3 ItemDB Decoration VERIFY Checkpoint

> **Parent:** [`FarmEnhancement_Integration_Checkpoints.md`](FarmEnhancement_Integration_Checkpoints.md)
> **Design:** [`FarmEnhancement_Design_v1_3.md`](FarmEnhancement_Design_v1_3.md) §5 · DC-SP/WP/SF/WF/BW/CW/LT 01–03 (21 ชิ้น)
> **Updated:** 2026-05-30 · ✅ **OFFICIAL CLOSE (verify-only)**

---

## Scope

§D-3 — ยืนยัน **21 farm decorations** ใน `ItemDB.json` (ทำครบแล้วใน **[5a] FarmEquipment_Craft**)

**ไม่ต้องเขียนโค้ดใหม่** — gate นี้ = regression verify เท่านั้น

---

## EditMode

- [x] `FarmEquipmentDecorationItemDbTests` — 21 ชิ้น · tier-1 buyable · tier 2/3 craft-only
- [x] Run All **958/958** · PlayMode **44/44**

**Unity filter:** `FarmEquipmentDecorationItemDbTests`

---

## Data checklist

- [x] `FarmDecoSp01`–`FarmDecoLt03` ครบ 21 แถวใน `ItemDB.json`
- [x] Tier-1 (`*01`) มี `npcShopId: RobinFarmDecorationShop` สำหรับ §D-4
- [x] Craft recipes FE-DC-* ใน `FarmEquipmentCraftRecipes.json`

---

## 🛑 STOP §D-3

✅ **OFFICIAL CLOSE 2026-05-30 (verify-only)**

**ถัดไป:** **§D-5 FarmLightController** → [`FarmEnhancement_D5_VERIFY_Checkpoint.md`](FarmEnhancement_D5_VERIFY_Checkpoint.md)
