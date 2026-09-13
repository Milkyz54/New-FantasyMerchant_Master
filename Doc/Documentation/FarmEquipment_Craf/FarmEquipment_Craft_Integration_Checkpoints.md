# Farm Equipment & Craft — Integration Checkpoints

> **แหล่งอ้างอิง (data/recipe spec):** [`FarmEquipment_CraftRecipes_v1_0.md`](FarmEquipment_CraftRecipes_v1_0.md) v1.0
> **ระบบที่ consume ต่อ:** [`FarmEnhancement_Integration_Checkpoints.md`](../FarmEnhancement/FarmEnhancement_Integration_Checkpoints.md)
> **ลำดับงานรวม:** [`WORK_Master_Order_After_Hero_v1_0.md`](../Ui%20polish%20and%20onboarding%20design/WORK_Master_Order_After_Hero_v1_0.md) § [5a]
> **อัปเดต progress:** 2026-05-30 (**[5a] OFFICIAL CLOSE** · §REG ✅ · ถัดไป FarmEnhancement §FPF)

---

## ✅ [5a] OFFICIAL CLOSE (2026-05-30)

> ชั้นข้อมูล/สูตรครบ §FE-PF → §REG · EM **857/857** · PM **44/44** (มิ้ว)
> [5b] FarmEnhancement consume ข้อมูลนี้ — เริ่ม **§FPF** ได้

| รายการ | สถานะ | หลักฐาน |
|--------|--------|---------|
| Common tools (Shovel/Axe/Sickle/Hoe) ใน ItemDB + MaterialShop | ✅ | `FarmToolItemDbTests` Passed |
| Gather materials (WildGrass/Clay/RareWood/SpecialFiber) | ✅ | `FarmToolItemDbTests` Passed |
| FP001 ออกจาก Building Shop (`npcBuyPrice:0`) | ✅ data + manual | `BuildingDB.json` — FT-VERIFY 2026-05-29 |
| Rare tools · Fishing rod · Decoration · สูตรคราฟ · TL001 deprecated | ✅ | §FE-6–9 ครบ · §REG ✅ |

---

## 🧭 ลำดับ (สำคัญ)

```
[5a] FarmEquipment_Craft  ← ไฟล์นี้: ลง "ข้อมูล/สูตร" ก่อน (ItemDB · shop · recipe · ค่าซ่อม · deprecated)
        └─► [5b] FarmEnhancement  ← ระบบ (FarmToolSystem, Actions, Fishing, Decoration) consume ข้อมูลนี้
```

> ปิด §FE-PF → §REG ของไฟล์นี้ให้ครบ **ก่อน** เริ่ม §FPF ของ FarmEnhancement

---

## กฎ (บังคับทุก §) — ยึดเงื่อนไขแก้ไขโค้ด

- เป็นงาน **ข้อมูล (JSON)** เป็นหลัก — แก้ **เฉพาะจุดที่เพิ่ม/แก้ entry** · **ห้าม rewrite ทั้งไฟล์**
- ระบบ/ไฟล์ใหม่ (เช่น `FarmDecorationData.json`) → **สร้างไฟล์ใหม่** ไม่ยัดลงไฟล์ระบบเดิม
- ไฟล์ frozen (`AGENTS.md`) ไม่แตะ · `ItemDB.json` = data (แก้ได้เฉพาะ entry ใหม่ ไม่แตะของเดิมที่ดีอยู่แล้ว)
- **preserve structure · preserve stable logic** — entry เดิมทั้งหมดต้องคงเดิม
- **verify runtime จริง** (โหลด JSON เข้าเกมไม่ error) · **STOP** หลังแต่ละ §
- Baseline regression ต้องไม่แตก: EditMode **857/857** · PlayMode **44/44**

---

## สถานะภาพรวม

| § | รายการ | สถานะ |
|---|--------|--------|
| **FE-PF** | Pre-Flight — locate data files + ItemType/FarmToolSubType | ✅ **OFFICIAL CLOSE** 2026-05-30 |
| **FE-1** | วัตถุดิบใหม่ใน ItemDB (MT-ST01/GR01/CL01/WD02/FB01) | ✅ **OFFICIAL CLOSE** 2026-05-30 |
| **FE-2** | ปลา FI-CM01/RA01/LE01 ใน ItemDB | ✅ **OFFICIAL CLOSE** 2026-05-30 |
| **FE-3** | Farm Tools (5 ชนิด × 2 tier) + durability/repair | ✅ **OFFICIAL CLOSE** 2026-05-30 |
| **FE-4** | เบ็ดตกปลา TL-FR01/02 | ✅ **OFFICIAL CLOSE** 2026-05-30 |
| **FE-5** | Decoration 21 ชิ้น (DC-*) ใน ItemDB | ✅ **OFFICIAL CLOSE** 2026-05-30 |
| **FE-6** | สูตรคราฟ (Rare tools · fishing rod · decoration 2–3 · กรรไกรทอง) | ✅ **OFFICIAL CLOSE** 2026-05-30 |
| **FE-7** | ปลา→อาหาร: FD-HP01 ใช้ FI-CM01 แทน "เนื้อปลา" | ✅ **OFFICIAL CLOSE** 2026-05-30 |
| **FE-8** | Deprecated TL001 (ลบ shop · mark · migrate) | ✅ **OFFICIAL CLOSE** 2026-05-30 |
| **FE-9** | NPC Shop entries (Common tools + fishing rod + decoration tier 1) | ✅ **OFFICIAL CLOSE** 2026-05-30 |
| **REG** | Validation + OFFICIAL CLOSE | ✅ **OFFICIAL CLOSE** 2026-05-30 |

---

## §FE-PF — Pre-Flight (locate + confirm)

| # | งาน | ไฟล์ | สถานะ |
|---|-----|------|--------|
| FE-PF-1 | ยืนยัน path: `Assets/Resources/Data/ItemDB.json` (มีอยู่ ✅) | `ItemDB.json` | [x] |
| FE-PF-2 | Shop list อยู่ใน `NPCData.json` (ไม่มี `NpcShopData.json` แยก — ใช้ `NPCData.json` + runtime shop bridges) | `NPCData.json` | [x] locate |
| FE-PF-3 | สูตรคราฟ: มี `FoodCraftRecipes.json` · `WeaponCraftByHeroData.json` · **ยังไม่มี** Tool/Deco recipe JSON → สร้างใหม่ตอน §FE-6 | (locate) | [x] locate |
| FE-PF-4 | `ItemType.FarmTool/Seed` + `FarmToolSubType` enum (ใช้ร่วมกับ FarmEnhancement FPF-1/7 — ทำที่เดียว) | `ItemType.cs` · `ItemTypeRules.cs` | [x] 2026-05-30 |

**🛑 STOP §FE-PF** — ✅ ปิด 2026-05-30 · หลักฐาน: [`FarmEquipment_FE-PF_FE1_VERIFY_Checkpoint.md`](FarmEquipment_FE-PF_FE1_VERIFY_Checkpoint.md)

---

## §FE-1 — วัตถุดิบใหม่ใน ItemDB

| # | Item | ตรวจ | สถานะ |
|---|------|------|--------|
| FE-1.1 | MT-ST01 หิน (8G) · MT-GR01 หญ้า (3G) · MT-CL01 ดินเหนียว (10G) | entry ครบ · ราคาตรง spec §1.2 | [x] `GatherStone`/WildGrass/Clay |
| FE-1.2 | MT-WD02 ไม้หายาก (120G) · MT-FB01 เส้นใยพิเศษ (80G) | entry ครบ · Tier Rare | [x] RareWood/SpecialFiber |
| FE-1.3 | ยืนยัน MT001–MT008 เดิมยังอยู่ครบ (ไม่แตะ) | entry เดิมไม่เปลี่ยน | [x] `FarmEquipmentMaterialItemDbTests` |

**🛑 STOP §FE-1** — ✅ ปิด 2026-05-30 · EditMode **819/819**

---

## §FE-2 — ปลา

| # | Item | ตรวจ | สถานะ |
|---|------|------|--------|
| FE-2.1 | FI-CM01 ปลาธรรมดา (15G · กิน +20 HP · dual type Fish/Consumable) | [x] `CatchFishCommon` · `FarmCatchFishItemRules` |
| FE-2.2 | FI-RA01 ปลาหายาก (80G · Rare) | [x] `CatchFishRare` |
| FE-2.3 | FI-LE01 ปลามังกร (300G · Legendary · ขายเท่านั้น) | [x] `CatchFishLegendary` |

**🛑 STOP §FE-2** — ✅ ปิด 2026-05-30 · EM **824/824** · PM **44/44** (มิ้ว) · [`FarmEquipment_FE2_VERIFY_Checkpoint.md`](FarmEquipment_FE2_VERIFY_Checkpoint.md)

---

## §FE-3 — Farm Tools ใน ItemDB

| # | Tool | ตรวจ | สถานะ |
|---|------|------|--------|
| FE-3.1 | บัวรดน้ำ TL-WC01 (Common) · TL-WC02 (Rare) | durability 100/200 · ราคา/ซ่อมตรง §8 | [x] WateringCan + RareWateringCan |
| FE-3.2 | พลั่ว TL-SH01/02 | [x] Shovel + RareShovel |
| FE-3.3 | ขวาน TL-AX01/02 | [x] Axe + RareAxe |
| FE-3.4 | เคียว TL-SK01/02 | [x] Sickle + RareSickle |
| FE-3.5 | จอบ TL-HO01/02 | [x] Hoe + RareHoe |
| FE-3.6 | field `maxDurability` + `repairCost` + `itemType=FarmTool` + `subType` ครบทุก Tool | [x] `FarmEquipmentFarmToolItemDbTests` |

**🛑 STOP §FE-3** — ✅ ปิด 2026-05-30 · EM **828/828** · PM **44/44** (มิ้ว) · [`FarmEquipment_FE3_VERIFY_Checkpoint.md`](FarmEquipment_FE3_VERIFY_Checkpoint.md)

---

## §FE-4 — เบ็ดตกปลา

| # | Tool | ตรวจ | สถานะ |
|---|------|------|--------|
| FE-4.1 | TL-FR01 (Common · ซื้อ NPC 80G · ไม่มีสูตรคราฟ) | [x] `FishingRod` · shop tag §FE-9 |
| FE-4.2 | TL-FR02 (Rare · subType=FishingRod) | [x] `RareFishingRod` |

**🛑 STOP §FE-4** — ✅ ปิด 2026-05-30 · EM **832/832** · PM **44/44** (มิ้ว) · [`FarmEquipment_FE4_VERIFY_Checkpoint.md`](FarmEquipment_FE4_VERIFY_Checkpoint.md)

---

## §FE-5 — Decoration (21 ชิ้น)

| # | หมวด | IDs | สถานะ |
|---|------|-----|--------|
| FE-5.1 | Stone Path | DC-SP01–03 | [x] FarmDecoSp01–03 |
| FE-5.2 | Wooden Path | DC-WP01–03 | [x] FarmDecoWp01–03 |
| FE-5.3 | Stone/Wooden Fence | DC-SF01–03 · DC-WF01–03 | [x] |
| FE-5.4 | Brick/Concrete Wall | DC-BW01–03 · DC-CW01–03 | [x] |
| FE-5.5 | Path Light | DC-LT01–03 | [x] data only · runtime light §D-3 |

**🛑 STOP §FE-5** — ✅ ปิด 2026-05-30 · EM **835/835** · PM **44/44** (มิ้ว) · [`FarmEquipment_FE5_VERIFY_Checkpoint.md`](FarmEquipment_FE5_VERIFY_Checkpoint.md)

---

## §FE-6 — สูตรคราฟ

| # | กลุ่ม | ตรวจ | สถานะ |
|---|------|------|--------|
| FE-6.1 | Rare Tools (WC02/SH02/AX02/SK02/HO02) — วัตถุดิบตรง §2 | [x] `FE-TL-*02` ×5 |
| FE-6.2 | TL-FR02 — เหล็ก×2 · ไม้×2 · เส้นใยพิเศษ(MT-FB01)×1 | [x] `FE-TL-FR02` |
| FE-6.3 | Decoration แบบที่ 2–3 (คราฟเท่านั้น) ตรง §4 | [x] `FE-DC-*` ×14 |
| FE-6.4 | กรรไกรทอง (BossHeart×1 + แร่) — คงตาม GameData §1 | [x] verify `CRAFT_GoldenScissors` |
| FE-6.5 | recipe โหลดเข้าระบบคราฟ NPC ได้จริง (runtime) | [x] Gear tab bridges |

**🛑 STOP §FE-6** — ✅ ปิด 2026-05-30 · EM **840/840** · PM **44/44** (มิ้ว) · [`FarmEquipment_FE6_VERIFY_Checkpoint.md`](FarmEquipment_FE6_VERIFY_Checkpoint.md)

---

## §FE-7 — ปลา → อาหาร

| # | งาน | ตรวจ | สถานะ |
|---|-----|------|--------|
| FE-7.1 | FD-HP01 ปลาย่าง: เปลี่ยน "เนื้อปลา" → FI-CM01 ×1 + เกลือ ×1 (+30 HP) | [x] `CatchFishCommon` · mirror `FC-HP01` |

**🛑 STOP §FE-7** — ✅ ปิด 2026-05-30 · EM **843/843** · PM **44/44** (มิ้ว) · [`FarmEquipment_FE7_VERIFY_Checkpoint.md`](FarmEquipment_FE7_VERIFY_Checkpoint.md)

---

## §FE-8 — Deprecated TL001

| # | งาน | ตรวจ | สถานะ |
|---|-----|------|--------|
| FE-8.1 | TL001 mark `[Deprecated]` ใน ItemDB (ไม่ลบ entry — กัน save เก่าพัง) | [x] `[Deprecated]` ใน name |
| FE-8.2 | ลบ TL001 ออกจากร้าน NPC | [x] ไม่มี npcShopId · test |
| FE-8.3 | สูตรคราฟ TL001 เดิม → ยกเลิก | [x] ลบ `T01_AutoWater` |
| FE-8.4 | Migration: ผู้เล่นที่มี TL001 → map เป็น TL-WC01 | [x] save + runtime bridge |

**🛑 STOP §FE-8** — ✅ ปิด 2026-05-30 · EM **848/848** · PM **44/44** (มิ้ว) · [`FarmEquipment_FE8_VERIFY_Checkpoint.md`](FarmEquipment_FE8_VERIFY_Checkpoint.md)

---

## §FE-9 — NPC Shop entries

| # | งาน | ตรวจ | สถานะ |
|---|-----|------|--------|
| FE-9.1 | Common Tools 5 ชิ้น (WC01/SH01/AX01/SK01/HO01) ราคาตรง §7.1 | [x] MaterialShop tags |
| FE-9.2 | เบ็ดตกปลา TL-FR01 (80G · หมวด "อุปกรณ์ตกปลา") | [x] `NolandShop` tag |
| FE-9.3 | Decoration แบบที่ 1 ทั้ง 7 หมวด (Robin's Decoration Shop) | [x] `RobinFarmDecorationShop` tag |
| FE-9.4 | FarmPlot **ไม่อยู่** ในร้านแล้ว (ขุดด้วยจอบเท่านั้น) | [x] FP001 npcBuyPrice=0 |

**🛑 STOP §FE-9** — ✅ ปิด 2026-05-30 · EM **853/853** · PM **44/44** (มิ้ว) · [`FarmEquipment_FE9_VERIFY_Checkpoint.md`](FarmEquipment_FE9_VERIFY_Checkpoint.md)

---

## §REG — Validation & OFFICIAL CLOSE

```
[x] JSON catalogs load (FarmEquipmentCraftRecipes + FoodCraftRecipes)
[x] recipe refs valid · FD-HP01 → CatchFishCommon · T01_AutoWater removed
[x] legacy MT001–MT008 + deprecated TL001 entry preserved · FP001 not buyable
[x] FarmEquipmentRegValidationTests (4 tests)
[x] EditMode Test Runner 857/857 — มิ้ว sign-off (2026-05-30 · capture)
[x] PlayMode Test Runner 44/44 — มิ้ว sign-off (2026-05-30 · capture)
[x] TL001 migration bridge (§FE-8 tests)
```

**🛑 STOP §REG** — ✅ ปิด 2026-05-30 · EM **857/857** · PM **44/44** (มิ้ว) · [`FarmEquipment_REG_VERIFY_Checkpoint.md`](FarmEquipment_REG_VERIFY_Checkpoint.md)

---

## 🏁 [5a] Farm Equipment & Craft — OFFICIAL CLOSE (2026-05-30)

**ถัดไป:** FarmEnhancement **§FPF** — [`FarmEnhancement_Integration_Checkpoints.md`](../FarmEnhancement/FarmEnhancement_Integration_Checkpoints.md)

---

*สร้าง 2026-05-29 · scaffold จาก FarmEquipment_CraftRecipes_v1_0 · ชั้นข้อมูลก่อนระบบ · ห้ามข้าม STOP · อัปเดต `[ ]` → `[x]` พร้อมหลักฐาน*
