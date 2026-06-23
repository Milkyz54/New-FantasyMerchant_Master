# Farm Equipment — §FE-6 VERIFY Checkpoint

> **ประเภท:** บันทึก gate §FE-6 (สูตรคราฟ Rare tools · fishing rod · decoration tier 2–3 · Golden Scissors verify)
> **สร้าง:** 2026-05-30 · branch `pr-1`

---

## สิ่งที่ทำ

| § | กลุ่ม | จำนวน | ไฟล์ |
|---|------|-------|------|
| FE-6.1 | Rare Tools (WC02/SH02/AX02/SK02/HO02) | 5 | `FarmEquipmentCraftRecipes.json` |
| FE-6.2 | TL-FR02 Rare Fishing Rod | 1 | เหมือนกัน |
| FE-6.3 | Decoration tier 2–3 (14 ชิ้น) | 14 | เหมือนกัน |
| FE-6.4 | Golden Scissors | verify only | `FoodCraftRecipes.json` `CRAFT_GoldenScissors` (ไม่ duplicate) |
| FE-6.5 | NPC Craft Gear tab wiring | runtime | bridges ใหม่ + touch `NpcCraftWorkstationPanel` / `DetailBridge` |

**ไฟล์ใหม่**

- `Assets/Resources/Data/FarmEquipmentCraftRecipes.json` (20 recipes · prefix `FE-`)
- `FarmEquipmentCraftRecipeCatalog.cs`
- `NpcCraftFarmEquipmentRecipeRules.cs`
- `NpcCraftFarmEquipmentCraftBridge.cs`
- `NpcCraftWorkstationFarmEquipmentListBridge.cs`
- `NpcCraftWorkstationFarmEquipmentDetailBridge.cs`
- `FarmEquipmentCraftRecipeCatalogTests.cs` (5 tests)

**touch (เฉพาะจุด)**

- `NpcCraftWorkstationPanel.cs` — append farm rows · Gear detail fallback
- `NpcCraftWorkstationDetailBridge.cs` — `ShowFarmEquipmentCraftRecipe`

### Out of scope

- Decoration tier 1 craft (ซื้อ+คราฟ) → **§FE-9** shop
- Rare tool gameplay effects → **FarmEnhancement**
- TL001 deprecated → **§FE-8**

---

## ✅ Verify Checklist

```
[x] FarmEquipmentCraftRecipeCatalogTests  Passed (5/5)
[x] EditMode Test Runner 840/840 Passed — มิ้ว sign-off (2026-05-30 · capture)
[x] PlayMode Test Runner 44/44 Passed — มิ้ว sign-off (2026-05-30 · capture)
```

---

## 🛑 STOP — ถัดไป **§FE-7** (FD-HP01 ใช้ CatchFishCommon)

```
วันที่ปิด: 2026-05-30
EditMode: 840/840   (sign-off: มิ้ว · Test Runner capture)
PlayMode: 44/44     (sign-off: มิ้ว · Test Runner capture)
```

## 🏁 §FE-6 — OFFICIAL CLOSE (2026-05-30)
