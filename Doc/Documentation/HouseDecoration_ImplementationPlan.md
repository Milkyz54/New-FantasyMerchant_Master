# House Decoration System — Implementation Plan
**Fantasy Merchant** | Version 1.1

> **ความคืบหน้าโปรเจกต์ทั้ง repo:** สแนปช็อตระบบ (รวมบ้าน + Robin ในบริบทใหญ่) — [`Doc/Dev/Project_Systems_Status.md`](../Dev/Project_Systems_Status.md) · อัปเดตวันที่/รายการในไฟล์นั้นเมื่อปิด checkpoint หรือรอบ release

---

## นโยบายการแก้ไข (Edit Policy)

เงื่อนไขนี้ใช้กับทุก Phase ของแผนนี้

| กฎ | รายละเอียด |
|---|---|
| **ไฟล์เดิมที่เสถียร** | ห้าม rewrite ทั้งไฟล์ · ห้ามแตะไฟล์ที่ไม่เกี่ยวข้อง |
| **ไฟล์เดิมที่เกี่ยวข้อง** | แตะได้ **เฉพาะจุด** ที่จำเป็นเท่านั้น (surgical patch) — preserve structure และ stable logic |
| **ระบบใหม่** | สร้าง **ไฟล์ใหม่** เป็นหลัก — ไม่ขยาย scope ไปแก้ระบบเดิมโดยไม่จำเป็น |
| **ทดสอบ** | test ทีละระบบ · หลังแต่ละ Phase รัน All Tests ที่มีอยู่ + tests ของระบบนี้ |
| **ตรวจในเกม** | verify runtime จริงตาม Integration Checkpoints |
| **จบงานต่อรอบ** | **stop หลัง checklist** ของ Phase นั้น — รอ confirm ก่อนเริ่ม Phase ถัดไป |

**Whitelist ห้ามแตะ (ยกเว้นมีเหตุผลชัดในแผนและได้รับอนุมัติแยก):**  
`GameSaveFile.cs`, `SaveSystem.cs`, `InventorySystem.cs`, `DailyCycleSystem.cs`, `ItemDB.json` — ใช้ **Bridge + PlayerPrefs** แทนการบันทึกใน save หลัก

**ไฟล์เดิมที่อนุญาตให้แตะแบบจุด (Phase 1B+):**  
`HouseInteraction.cs`, `SleepPanel.cs` — เฉพาะเมื่อ implement Phase 1B และต้องมี regression checklist

**Key / UI ที่อาจต้อง patch จุด (เลี่ยงถ้าทำได้):**  
`EquipmentPanel.cs`, `RelationshipPanel.cs` — ถ้า gate Q/R ฝั่ง `DecorationModeController` อย่างเดียวไม่พอ อนุญาต **early-return เฉพาะบรรทัด** เมื่อ decoration mode active — ไม่ rewrite panel ทั้งไฟล์

---

## สิ่งที่ตัดออกเพื่อความปลอดภัย

| Feature | เหตุผลที่ตัด |
|---|---|
| Lamp Auto 18:00/06:00 | DailyCycleSystem ไม่มี hour event → ทำไม่ได้โดยไม่แตะระบบเดิม |
| Robin Shop Hours | เหตุผลเดียวกัน → Robin เปิดตลอด |
| Wardrobe + Outfit System | ระบบ outfit ยังไม่มีในเกม → DLC ทีหลัง |
| 150+ furniture items ทีเดียว | ทำ core categories ก่อน ขยายทีหลัง (ดูหมายเหตุ JSON ด้านล่าง) |
| GameSaveFile.cs / SaveSystem.cs | ไม่ฝังใน save หลัก → ใช้ Bridge Pattern |
| ItemDB.json furniture entries | ไม่ฝังใน ItemDB → Virtual Inventory แยก |

**หมายเหตุ `HouseFurnitureData.json`:** ไฟล์ใน repo อาจมีรายการครบ — Phase 1A อาจ **filter แสดงเฉพาะ category ที่เปิดใช้** (core) โดยไม่ลบข้อมูลใน JSON ทั้งก้อน จนกว่าจะตัดสินใจลดข้อมูลจริงในรอบหลัง

---

## Key Assignments (ไม่ชนของเดิม)

| Key | Action | หมายเหตุ |
|---|---|---|
| **Y** | เปิด/ปิด Decoration Mode | ว่างอยู่ ไม่ชนใคร |
| **Q** | Rotate Left (decoration mode only) | gate ด้วย `isDecorationMode` — ไม่ส่งต่อไป EquipmentPanel |
| **R** | Rotate Right (decoration mode only) | gate ด้วย `isDecorationMode` — **RelationshipPanel ใช้ R อยู่แล้ว** ต้องไม่รับ R ขณะ decoration mode |
| **E** | Interact (เตียง / TV / Wardrobe / Robin shop) | pattern เดิมของเกม |
| **ESC** | ออก Decoration Mode / ปิด Panel | ลำดับ priority ตาม panel ที่เปิดอยู่ |

---

## Phase Overview

```
Phase 1A — Robin Shop + Buy + Virtual Inventory + SaveBridge (inventory only)
     ↓
Phase 1B — House Interior Scene + Sleep ที่เตียง (แตะ HouseInteraction / SleepPanel แบบจุด)
     ↓
Phase 1C — Decoration Mode + Placement + Rotate + ขยาย Bridge (placements)
     ↓
Phase 1D — TV News + Lamp (Sleep trigger) — fill skeleton เป็นหลัก
     ↓
Phase 1E — Verification & regression (ไม่สร้าง bridge ใหม่ — ทดสอบวงจร save ครบ)
```

---

## Bridge Pattern — แหล่งความจริงเดียว (แก้ขัดแย้งเดิม)

มี **ไฟล์เดียว:** `HouseDecorationSaveBridge.cs`  
สร้างครั้งเดียวใน **Phase 1A** — Phase ถัดไป **ขยาย payload / subscribe เพิ่ม** ในไฟล์เดียวกัน ไม่สร้าง bridge ซ้ำ

| PlayerPrefs key (แนะนำให้ใช้คงที่) | `FantasyMerchant.HouseDecorationSave.v1` |
|---|---|
| รูปแบบข้อมูล (แนวคิด) | JSON เดียว เช่น `{ "schemaVersion": 1, "virtualInventory": { "BED_01": 2, ... }, "placements": [ ... ] }` |
| Phase 1A | บันทึก/โหลด **`virtualInventory` เท่านั้น** · `placements` เป็น array ว่างหรือ omit |
| Phase 1C | **ขยาย** bridge ให้ serialize/deserialize **`placements`** + subscribe `OnPlacementsChanged` (หรือ event เดียวกันจาก `HouseDecorationSystem`) |
| Phase 1E | **ไม่สร้างไฟล์ใหม่** — รัน checklist: ซื้อ + วาง + ลบ + Quit/Play · ยืนยันทั้ง inventory และ placements |

ตัวอย่างโค้ดในเอกสาร (อ้างอิงเท่านั้น):

```csharp
// ไม่แตะ GameSaveFile.cs หรือ SaveSystem.cs
PlayerPrefs.SetString("FantasyMerchant.HouseDecorationSave.v1", json);
PlayerPrefs.Save();
```

---

## Phase 1A — Robin Shop + Buy + Virtual Inventory + Bridge (inventory)

**เป้าหมาย:** ผู้เล่นซื้อเฟอร์นิเจอร์จาก Robin ได้ · ของเข้า Virtual Inventory · **persist หลัง Quit/Play** ผ่าน bridge

### ไฟล์ใหม่ (C# / Tests)

| ไฟล์ | หน้าที่ |
|---|---|
| `ConstructionShopNpc.cs` | Robin NPC in-world (pattern เดียวกับ WeddingShopNpc) |
| `HouseDecorationSaveBridge.cs` | **สร้างครั้งเดียวที่นี่** — load/save virtual inventory ผ่าน PlayerPrefs |
| `HouseDecorationSystemTests.cs` | unit tests (รวม save/load inventory ถ้าทดสอบได้ใน Edit Mode) |

### Fill skeleton (แตะเฉพาะ method body — ไม่ rewrite ไฟล์)

| ไฟล์ | หน้าที่ |
|---|---|
| `HouseDecorationSystem.cs` | JSON load + virtual inventory + events (เช่น `OnInventoryChanged`) |
| `DecorationShopPanel.cs` | Shop UI (tabs / list / Buy) — ยังไม่ต้องมีปุ่ม Decorate House |

### ข้อมูล (มีอยู่แล้ว)

| ไฟล์ | หมายเหตุ |
|---|---|
| `HouseFurnitureData.json` | ตรวจ path `Resources` + โครงสอดคล้อง `FurnitureDefinitionRoot` |

### ไม่แตะ

- `GameSaveFile.cs`, `SaveSystem.cs`, `InventorySystem.cs`, `ItemDB.json`  
- `LedgerSystem.cs` → เรียกผ่าน public API เท่านั้น (เช่น `TryRecordExpense`)

### Integration Checkpoints (1A)

1. Robin ใน scene → กด E → Shop panel ขึ้น  
2. กด Buy → gold ลด → ของเข้า Virtual Inventory  
3. Stop Play → Play ใหม่ → **Virtual Inventory ค่าเดิม** (bridge restore)  
4. Run All Tests — ไม่ทำให้ชุดเดิมพัง + tests ใหม่ของระบบนี้ผ่าน  

**Stop:** หลัง checklist 1A ครบ — รอ confirm ก่อน 1B

### Tests (ชื่อแนะนำ)

- `HouseDecorationSystem_LoadsFurnitureData`  
- `HouseDecorationSystem_BuyItem_DeductsGold` / `_AddsToVirtualInventory`  
- `HouseDecorationSystem_CannotBuyWithInsufficientGold`  
- `HouseDecorationSystem_VirtualInventory_SavesAndLoads` (หรือทดสอบผ่าน bridge + core)  
- `HouseDecorationSystem_GetFurnitureDefinition_ByCategory` (หรือ lookup by id)

---

## Phase 1B — House Interior Scene + Sleep ที่เตียง

**เป้าหมาย:** เข้า interior → นอนที่เตียง → ตื่นที่เตียง → ออกกลับ Main

### ไฟล์ใหม่

| ไฟล์ | หน้าที่ |
|---|---|
| `HouseInterior.unity` | Scene ภายในบ้าน |
| `HouseInteriorManager.cs` | Scene transition เข้า/ออก · sync player ตามโปรเจกต์ |
| `BedInteraction.cs` | เดินใกล้เตียง → E → เปิด SleepPanel (ผ่าน InteractionManager ถ้าเป็น pattern เดียวกับบ้าน) |
| `HouseSpawnPoint.cs` | จุด spawn หลังตื่น / ออกประตู |

### แตะไฟล์เดิม — **เฉพาะจุด** (surgical)

| ไฟล์ | หลักการแก้ |
|---|---|
| `HouseInteraction.cs` | เพิ่ม branch เล็ก: E ที่บ้าน → เรียกเข้า interior (หรือ delegate ไป `HouseInteriorManager`) แทน/ก่อน SleepPanel — **ไม่ลบ** logic เดิมทั้งก้อนโดยไม่ตั้งใจ |
| `SleepPanel.cs` | จุดเดียวหรือ callback: หลัง wake อ่านตำแหน่ง spawn จาก service/state ที่ตั้งโดยเตียง — **ไม่ rewrite** UI sleep |

### ความเสี่ยง / สิ่งที่ต้อง verify

- Scene load ไม่ทำให้ singleton / player หาย  
- Regression: flow เดิมที่ประตูบ้าน (ถ้ายังต้องมี) ยังสมเหตุสมผล  
- Save หลักไม่พัง — ข้อมูลบ้านยังอยู่ใน PlayerPrefs bridge ตาม 1A

### Integration Checkpoints (1B)

1. E ที่บ้าน → เข้า `HouseInterior`  
2. E ที่เตียง → SleepPanel  
3. Sleep → ตื่นที่จุดเตียง  
4. ออกจากบ้าน → กลับ Main scene ถูกต้อง  
5. All Tests + runtime ตามด้านบน  

**Stop:** หลัง checklist 1B ครบ

---

## Phase 1C — Decoration Mode + Placement + Rotate + Bridge (placements)

**เป้าหมาย:** วางเฟอร์นิเจอร์ใน interior ได้ · **ขยาย** `HouseDecorationSaveBridge` ให้บันทึก placements ด้วย (ไฟล์ bridge เดิม ไม่สร้างใหม่)

### ไฟล์ใหม่

| ไฟล์ | หน้าที่ |
|---|---|
| `DecorationModeController.cs` | Y เปิด/ปิด mode · expose `IsActive` ให้ gate input |
| `PlacementCursor.cs` | ghost ตามเมาส์ · Q/R หมุน (เฉพาะตอน mode active) |
| `FurniturePlacementObject.cs` | component บนชิ้นที่วางแล้ว (เลือก / ลบ) |
| `DecorationInventoryPanel.cs` | รายการ virtual inventory ขณะ decorate |

### ขยาย (ไม่ใช่สร้างใหม่)

| ไฟล์ | หน้าที่ |
|---|---|
| `HouseDecorationSaveBridge.cs` | เพิ่ม serialize `placements` + restore ตอน boot · subscribe event จาก `HouseDecorationSystem` |
| `HouseDecorationSystem.cs` | fill `TryPlaceAt`, `RotatePending`, `TryRemovePlaced`, ฯลฯ ตาม skeleton |
| `DecorationShopPanel.cs` | เพิ่มปุ่ม **[Decorate House]** (จุดเดียวหรือก้อนเล็ก UI) |

### Key Gates

```csharp
// Q / R — decoration mode เท่านั้น + ต้องบล็อก RelationshipPanel (R) และ Equipment (Q) ขณะ active
if (DecorationModeController.IsActive)
{
    // Q = rotate left, R = rotate right
    return; // ไม่ส่งต่อไป panel อื่น
}
```

### Integration Checkpoints (1C)

1. Y → mode on + grid  
2. เลือก item จาก inventory panel → ghost  
3. Q/R → หมุน  
4. คลิกพื้น → วาง · ไม่ทับกันตามกฎในระบบ  
5. Delete → คืน virtual inventory  
6. Quit/Play → **placements + inventory** ตรงกับที่บันทึก  

**Stop:** หลัง checklist 1C ครบ

---

## Phase 1D — TV News + Lamp

**เป้าหมาย:** TV ข่าวรายวัน · Lamp ตาม Sleep compromise

### ไฟล์ใหม่

| ไฟล์ | หน้าที่ |
|---|---|
| `TVNewsPanel.cs` | popup ข่าว |
| `TVInteraction.cs` | ติดบน TV ที่วาง → E → เปิด panel |

### Fill skeleton (ไม่ใช่สร้างไฟล์ใหม่ — มีในโปรเจกต์แล้ว)

| ไฟล์ | หน้าที่ |
|---|---|
| `TVNewsSystem.cs` | เนื้อหาข่าว + วัน refresh |
| `LampAutoController.cs` | ON เมื่อ Sleep / OFF เมื่อตื่น (compromise) |

### Lamp Compromise

```
Design:  เปิด 18:00 / ปิด 06:00
จริง:    เปิดตอนกด Sleep / ปิดตอนตื่นเช้า
เหตุผล: DailyCycleSystem ไม่มี hour event
```

### Integration Checkpoints (1D)

1. วาง TV → E → ข่าว 3 บรรทัด  
2. วาง lamp → Sleep → เปิด · ตื่น → ปิด (ตาม compromise)  

**Stop:** หลัง checklist 1D ครบ

---

## Phase 1E — Verification & regression (ไม่สร้าง Bridge ใหม่)

**เป้าหมาย:** ยืนยันวงจร save ครบทั้ง **inventory + placements** · ไม่เพิ่มไฟล์ bridge

### งานใน Phase นี้

- รัน checklist end-to-end: ซื้อ → เข้าบ้าน → วาง → ลบ → ออกเกม → เข้าใหม่  
- เพิ่ม/รัน tests ถ้ายังขาด (regression)  
- เอกสาร release note สั้น ๆ ถ้าต้องการ

### Integration Checkpoints (1E)

1. สถานะหลัง Quit/Play ตรงกับที่ออกแบบใน bridge JSON  
2. ไม่มี key ซ้ำหรือ overwrite จากระบบอื่น  

**Stop:** หลัง checklist 1E ครบ — ปิดงาน House Decoration v1 ตาม scope นี้

---

## Post-v1 — Phase 2A–2E (ล็อกสโคป + บ้าน 3 tier)

**ข้อตกลง (สรุป):** เก็บ `HouseFurnitureData.json` เต็ม catalog ไม่ลดจำนวน · Robin (Construction) เป็น NPC ปกติ **ไม่ผูก** `DailyCycleSystem` / ชั่วโมงเปิดร้าน · ขยายพื้นที่บ้าน **3 ระดับ (tier 1–3)** แยก persistence / layout / migration

### Integration Checkpoints (2A)

1. เอกสาร Post-v1 นี้สอดคล้องกับสโคปล่าสุด  
2. Play mode smoke: เข้า Robin (Construction) แล้วกด E เปิดร้านได้โดยไม่พึ่งเวลาในเกม  

**Stop:** หลัง checklist 2A ครบ

### Phase 2B — House tier persistence (key แยกจาก decoration)

- ไฟล์ใหม่: `HouseTierSystem.cs`, `HouseTierSaveBridge.cs`, `HouseTierSystemTests.cs`  
- PlayerPrefs key แยกจาก `HouseDecorationSaveBridge` — ไม่รวม JSON เดียวกัน  

**Stop:** round-trip tier 1→3 + ไม่ทับ key decoration

### Phase 2C — Layout ต่อ tier + hook `HouseInteriorManager`

- ข้อมูล: `Resources/Data/HouseInteriorLayoutData.json`  
- โค้ดใหม่: `HouseLayoutResolver.cs` (อ่าน layout; tier 1 ต้องเทียบเท่า procedural v1)  
- แก้เฉพาะจุด: `HouseInteriorManager.BuildRuntimeInterior` ใช้ค่าจาก resolver  

**Stop:** เข้าบ้าน tier 1 เหมือนเดิม; สลับ tier (debug) rebuild ได้

### Phase 2D — อัปเกรดบ้าน (ทองผ่าน `LedgerSystem` public API เท่านั้น)

- ไฟล์ใหม่: `HouseUpgradeCosts.json`, `HouseUpgradeCostTable.cs`, `HouseUpgradeService.cs` — ปุ่มอัปเกรดใน `DecorationShopPanel` (Robin)  

**Stop:** จ่ายตาม config → tier +1; ปฏิเสธเมื่อเงินไม่พอหรือ tier สูงสุด

### Phase 2E — Migration พิกัดหลังเปลี่ยน tier

- ไฟล์ใหม่: `HousePlacementTierMigration.cs` — ของที่อยู่นอก bounds ที่กำหนดใน layout → คืน virtual inventory ผ่าน API ที่มีของ `HouseDecorationSystem`  
- เทสต์ regression + E2E manual checklist  

**Stop:** หลัง checklist 2E ครบ

### Integration — Robin แถบหมวดหมู่ (หลัง Phase 2)

โค้ดอ้างอิง: `DecorationShopPanel.cs` — แถบหมวดอยู่ในกรอบ Panel (`ScrollRect` แนวนอน + `Mask` + `HorizontalLayoutGroup` + ชื่อหมวดอ่านง่ายจากคีย์ข้อมูล) · **ไม่กระทบ** persistence บ้าน / tier / migration / save key

**Manual checklist (Play):**

1. เปิดร้าน Robin → แถบหมวดไม่ล้นออกนอกกรอบ Panel  
2. หมวดเยอะ → เลื่อนแนวนอนในแถบได้ (ลาก / trackpad)  
3. กดหมวด → รายการสินค้าเปลี่ยนตามเดิม  
4. ซื้อของ / ทอง / Hero home ยังทำงานเหมือนเดิม  
5. EditMode tests ผ่านครบ  

**Stop:** หลัง checklist ครบ — บันทึกความคืบหน้าโปรเจกต์รวมได้ที่ [`Project_Systems_Status.md`](../Dev/Project_Systems_Status.md) § บ้าน / Robin

---

## สรุปทุกไฟล์ที่จะสร้าง / แตะ / ขยาย

### ไฟล์ใหม่ (ตาม Phase)

| Phase | ไฟล์ใหม่ |
|---|---|
| 1A | `ConstructionShopNpc.cs`, `HouseDecorationSaveBridge.cs`, `HouseDecorationSystemTests.cs` |
| 1B | `HouseInterior.unity`, `HouseInteriorManager.cs`, `BedInteraction.cs`, `HouseSpawnPoint.cs` |
| 1C | `DecorationModeController.cs`, `PlacementCursor.cs`, `FurniturePlacementObject.cs`, `DecorationInventoryPanel.cs` |
| 1D | `TVNewsPanel.cs`, `TVInteraction.cs` |
| 1E | *(ไม่มีไฟล์ใหม่บังคับ)* |
| 2A | *(เอกสาร + smoke; คอมเมนต์ Robin ถ้าจำเป็น)* |
| 2B | `HouseTierSystem.cs`, `HouseTierSaveBridge.cs`, `HouseTierSystemTests.cs` |
| 2C | `HouseInteriorLayoutData.json`, `HouseLayoutResolver.cs` |
| 2D | `HouseUpgradeCosts.json`, `HouseUpgradeCostTable.cs`, `HouseUpgradeService.cs` |
| 2E | `HousePlacementTierMigration.cs` |

### Fill skeleton

| ไฟล์ | Phase |
|---|---|
| `HouseDecorationSystem.cs` | 1A, 1C |
| `DecorationShopPanel.cs` | 1A, 1C, 2D |
| `TVNewsSystem.cs` | 1D |
| `LampAutoController.cs` | 1D |

### แตะไฟล์เดิมแบบจุด (เมื่อถึง Phase)

| ไฟล์ | Phase | หมายเหตุ |
|---|---|---|
| `HouseInteraction.cs` | 1B | เฉพาะ branch เข้า interior |
| `HouseInteriorManager.cs` | 2C | layout จาก `HouseLayoutResolver` + `RebuildRuntimeInteriorWhenInsideHouse` |
| `SleepPanel.cs` | 1B | spawn หลัง wake |
| `EquipmentPanel.cs` / `RelationshipPanel.cs` | 1C เท่าที่จำเป็น | early-return ขณะ decoration mode — **เลี่ยงถ้า gate รวมศูนย์ได้** |

### ไม่แตะ (คง whitelist)

- `GameSaveFile.cs`, `SaveSystem.cs`, `InventorySystem.cs`, `DailyCycleSystem.cs`, `ItemDB.json`, `PlayerController.cs` — เว้นแต่จะมี Phase แยกที่อนุมัติเป็นกรณีพิเศษ

---

## DLC Scope (ทำทีหลัง)

- Wardrobe + Outfit System  
- Lamp real-time (18:00/06:00) — ต้องมี hour event ใน DailyCycleSystem หรือ bridge แยก  
- Robin shop hours (Post-v1 เลือก **ไม่ใช้** — Robin เปิดได้ตลอด; รายการนี้คงไว้ถ้าจะทำโหมดอื่นทีหลัง)  
- 150+ furniture items ครบทุกชิ้นใน UI (catalog ปัจจุบันเก็บเต็มใน JSON — UI อาจเพิ่ม filter/pagination ทีหลัง)  
- Furniture crafting  
- ~~House upgrade (ขยายพื้นที่)~~ → **ย้ายไป Post-v1 Phase 2B–2E** ด้านบน

---

## ลำดับความเสี่ยง

| Phase | ความเสี่ยง | เหตุผล |
|---|---|---|
| 1A | 🟢 ต่ำ | ไฟล์เดิมแทบไม่แตะ + bridge เริ่มจาก inventory เท่านั้น |
| 1B | 🟡 ปานกลาง | Scene transition + แตะ `HouseInteraction` / `SleepPanel` แบบจุด |
| 1C | 🟡 ปานกลาง | Placement + key gate Q/R + ขยาย bridge |
| 1D | 🟢 ต่ำ | fill skeleton + panel/interaction ใหม่ |
| 1E | 🟢 ต่ำ | regression / ไม่สร้าง bridge ซ้ำ |
