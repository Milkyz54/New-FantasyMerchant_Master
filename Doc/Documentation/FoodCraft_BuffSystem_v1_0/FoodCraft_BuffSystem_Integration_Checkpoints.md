# Food Craft & Buff System — Integration Checkpoints

**Design:** `FoodCraft_BuffSystem_v1_0.md` (v1.0 · 40 recipes)  
**NPC:** เดียวกับ Weapon Craft — `H` → `NpcCraftWorkstationPanel` แท็บ **Food**  
**Output:** อาหารที่คราฟ → **hero bag (I) เท่านั้น**  
**Toast:** `CraftStationResultToastBridge` (~3s success/failure) — ใช้ร่วมกับ Gear/Refine/Repair

---

## §FC-A — Data (recipes + ItemDB)

| Item | Status |
|------|--------|
| `FoodCraftRecipes.json` schema v1 (`id`, `outputItemId`, `inputs`) | ✅ legacy subset |
| `FoodCraftRecipesBuff_v1.json` — 40 สูตร FC-* | ✅ |
| `FoodCraftBuffRecipeCatalog` + `FoodCraftRecipeLookupBridge` | ✅ |
| `ItemDB.json` rows สำหรับ FC outputs + SalmonMeat / MT009 / Water | ✅ |
| `EditorPlayFoodCraftGrant` — **Shift+F** → hero bag (I) | ✅ |
| `FoodCraftBuffEffectLines.json` — UI effect copy per FC recipe | ✅ |
| `FoodCraftBuffEffectCatalog` + `NpcCraftFoodCraftEffectUxBridge` | ✅ |
| `FoodCraftBuffEffectData.json` (runtime buff duration) | ✅ |
| `FoodBuffRuntimeBridge` + `HeroFoodHeroBagEatBridge` | ✅ |
| `NpcCraftWorkstationFoodDetailLayoutBridge` — materials then Effect (EN) | ✅ |
| `EquipmentCharacterPanelFoodBuffStatusBridge` — Q panel status | ✅ |
| EditMode: `FoodCraftBuffRecipeCatalogTests` | ✅ |
| `NpcCraftWorkstationFoodTabLayoutRules` — panel 760×720 · detail 400px · hint ตามเนื้อหา | ✅ |
| Q panel — durability / Press Q ลง (§FC layout v2) | ✅ |
| `ItemDetailPanelFoodEffectBridge` — คลิกดูอาหาร → แสดง Effect/บัฟ | ✅ |
| `NpcCraftWorkstationFoodDetailFooterBridge` — hint+Craft ฟิกบน panel เหนือ Close | ✅ |
| `EquipmentCharacterPanelFoodBuffSectionBridge` — บัฟแยกเหนือ durability | ✅ |

### Manual

- [x] H → Food tab แสดงสูตร FC-* + legacy FD
- [x] วัตถุดิบในรายการตรงสูตร · ของกลาง (เช่น GardenSalad) คราฟก่อนได้

**✅ OFFICIAL CLOSE §FC-A** (2026-05-24) — manual sign-off (miu).

---

## §FC-B — NPC craft → hero bag (I) + toast

| Item | Status |
|------|--------|
| `NpcCraftFoodCraftRecipeRules` — FD* / FC* = food | ✅ |
| `NpcCraftFoodCraftHeroBagDeliverBridge` — ไม่ fallback merchant | ✅ |
| `NpcCraftUnifiedPanelCraftBridge` → hero-bag-only สำหรับ food | ✅ |
| `NpcCraftWorkstationPanel` Food tab + `CraftStationResultToast` | ✅ (existing) |
| EditMode: `NpcCraftFoodCraftRecipeRulesTests` | ✅ |
| EditMode: `NpcCraftFoodCraftHeroBagDeliverBridgeTests` | ✅ |

### Manual (Play Mode)

- [x] H ที่ CraftingStation (City) → แท็บ Food
- [x] Shift+F · คราฟ (เช่น ซุปนม / FC-HP02) → **hero bag (I)** · toast
- [x] รายละเอียดสูตรแสดง **Effect** ใต้ Materials (EN) เช่น `Buff DEF +15% · 10 min`
- [x] ปุ่ม Close ไม่ทับรายการสูตร (panel ใหญ่ขึ้น)
- [x] hero bag เต็ม → Craft ล้มเหลว · toast แดง
- [x] Gear tab ยังคราฟอาวุธตาม §WC

**✅ OFFICIAL CLOSE §FC-B** (2026-05-24) — manual sign-off (miu).

---

## §FC-C — Eat + instant restore (HP / Stamina)

| Item | Status |
|------|--------|
| Double-click eat · hero bag (I) · `HeroFoodHeroBagEatBridge` | ✅ |
| `HeroFoodRecoveryRules` / ItemDB `hpBonus` / `staminaBonus` | ✅ |
| `ItemDetailPanelFoodEffectBridge` — คลิกดูอาหาร → Effect/บัฟ | ✅ |
| EditMode: `FoodBuffRuntimeBridgeTests` · `ItemDetailPanelFoodEffectBridgeTests` | ✅ |

### Manual

- [x] Double-click อาหารใน hero bag (I) → กิน · toast
- [x] กิน FC-HP* → HP ฟื้นทันที
- [x] กิน FC-ST* → Stamina ฟื้นทันที

**✅ OFFICIAL CLOSE §FC-C** (2026-05-24) — manual sign-off (miu).

---

## §FC-D — Timed buffs (ATK / DEF / Speed / Crit / Combo)

| Item | Status |
|------|--------|
| `FoodBuffRuntimeBridge` + stack rules (same stat refresh duration) | ✅ |
| Combat: ATK / DEF / Speed via `PlayerStats` + `PlayerController` | ✅ |
| Q panel: `EquipmentCharacterPanelFoodBuffSectionBridge` + stats | ✅ |
| Cross-buff stack (ATK + DEF + …) | ✅ |
| Craft footer ฟิกเหนือ Close · แท็บ Gear/Refine/Repair ไม่โชว์ footer อาหาร | ✅ |

### Manual

- [x] กิน Milk Soup / Chicken Stir-Fry → บัฟมีผลใน combat
- [x] Q panel แสดง food buffs (บรรทัดเขียว) ขณะบัฟอยู่
- [x] กินซ้ำประเภทเดียว → duration รีเซ็ต ไม่ stack %
- [x] กินคนละประเภท → stack พร้อมกัน
- [x] กรอบล่าง Craft (hint + ปุ่ม) ฟิกเหนือ Close · ไม่เลื่อนตามสูตร

**✅ OFFICIAL CLOSE §FC-D** (2026-05-24) — manual sign-off (miu).

---

## Delivery summary

| Phase | Status |
|-------|--------|
| §FC-A Data | ✅ OFFICIAL CLOSE 2026-05-24 |
| §FC-B Craft → hero bag + toast + effect UI | ✅ OFFICIAL CLOSE 2026-05-24 |
| §FC-C Instant restore + item detail Effect | ✅ OFFICIAL CLOSE 2026-05-24 |
| §FC-D Timed buffs + Q panel + craft footer | ✅ OFFICIAL CLOSE 2026-05-24 |

**✅ OFFICIAL CLOSE §FC (Food Craft & Buff v1.0)** — 2026-05-24 · manual sign-off (miu) · EditMode **693** · PlayMode **44**.

*Last updated: 2026-05-24 — §FC-A–D all closed.*
