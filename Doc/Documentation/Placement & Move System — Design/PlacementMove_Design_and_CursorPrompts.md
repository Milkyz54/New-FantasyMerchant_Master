# Placement & Move System — Design Document + Cursor Prompts
**Fantasy Merchant & Dungeon Tycoon** | Version 1.3
> อ้างอิง: `BuildingData.md` · `HouseDecoration_Design.md` · `World_Navigation_Collision_Integration_Checkpoints.md`
> อัปเดต v1.2: แก้ไข 6 จุด — duplicate `SetCleared`, `---` ซ้ำ, ลำดับ Prompt ผิด, Farm Zone ขัดแย้ง, Prompt 2 ขาด Regression, Tile state diagram ขาด path
> อัปเดต v1.3: เพิ่ม WorldFarmTile (แปลงปลูก) section + แก้ Farm Zone row ให้สะท้อน free-form tilling ที่ CLOSE แล้ว

---

## Overview

ผู้เล่นสามารถ **เก็บ → ย้าย → วางใหม่** อาคาร คอก และเฟอร์นิเจอร์ภายในบ้านได้อย่างอิสระ
เฉพาะโซนที่ **ผู้เล่นสร้างเอง** เท่านั้น — วัตถุธรรมชาติและโซนที่ game สร้างให้ **ห้ามย้ายโดยเด็ดขาด**

---

## Zone Permission Table

| Zone | ย้ายได้? | ประเภทวัตถุที่ย้ายได้ | หมายเหตุ |
|------|---------|----------------------|---------|
| **City Hub / Commercial Zone** | ✅ YES | อาคารทุกประเภทใน `BuildingData.md` (RS, EC, SV, SE, AM, PR, WT) | ย้ายได้ทุกหลัง |
| **House Zone (Interior)** | ✅ YES | เฟอร์นิเจอร์ทุกชิ้นใน `HouseDecoration_Design.md` | Drag & drop ภายในบ้านเท่านั้น |
| **Farm Zone** | ✅ / ⚠️ | อาคารที่ผู้เล่นวางเอง (Craft Station ฯลฯ) | ✅ ย้ายได้ผ่าน PlacementMove · ❌ `WorldFarmTile` (แปลงปลูก) ขุด/รื้อผ่านเครื่องมือโดยตรง **ไม่ผ่าน PlacementMove** — ดู section ด้านล่าง |
| **Animal Farm Zone** | ✅ YES | คอกสัตว์ที่ผู้เล่นซื้อและวางเอง (AN001/AN002/AN-NEW01/AN-NEW02) | ❌ ห้ามย้ายสัตว์โดยตรง — ย้ายเฉพาะคอก |
| **Forest Zone** | ❌ NO | — | ต้นไม้ · หิน · วัตถุธรรมชาติทั้งหมด — immoveable (ตัด/ขุดได้ แต่ย้ายด้วย PlacementMove ไม่ได้) |
| **Sea / Lake Zone** | ❌ NO | — | วัตถุทุกชนิดในโซนนี้ — immoveable |
| **Dungeon Zone** | ❌ NO | — | ไม่มีการย้ายอาคารในดันเจี้ยน |

> **หมายเหตุ Farm Zone:** มีวัตถุ 2 ประเภทที่ต่างกันในโซนนี้
> - **อาคารที่ผู้เล่นวางเอง** (Craft Station ฯลฯ) → ย้ายได้ผ่าน PlacementMove ✅
> - **`WorldFarmTile` (แปลงปลูก)** → ผู้เล่นขุดเองได้ รื้อเองได้ผ่าน `WorldFarmTillController` โดยตรง ไม่ผ่าน PlacementMove ❌ — ✅ **OFFICIAL CLOSE 2026-05-29**

---

## WorldFarmTile — แปลงปลูก (Free-form Tilling)

> ✅ **OFFICIAL CLOSE 2026-05-29** · อ้างอิง: `FarmTools_FreeformTilling_VERIFY_Checkpoint.md` · `FarmWorldTile_WaterHarvest_C2_VERIFY_Checkpoint.md` · `FarmTools_WorldFarmTileSave_VERIFY_Checkpoint.md`

### สรุประบบ (ที่สร้างเสร็จแล้ว)

ผู้เล่น **ขุดแปลงปลูกเองได้ตรงไหนก็ได้** บน Main scene — ไม่ใช่ grid สำเร็จรูป

| ขั้นตอน | วิธี | ระบบที่ใช้ |
|---------|------|-----------|
| **ขุดดิน** | สวมจอบ (Hoe) → กด E บนพื้นโล่ง | `WorldFarmTillController.cs` |
| **ปลูก** | สวม Seed → กด E บน Tilled tile | `ActivePlantingSystem.cs` |
| **รดน้ำ** | สวม WateringCan → กด E บน Seeded/Growing | `ActiveWateringSystem.cs` |
| **เก็บเกี่ยว** | กด E บน Ready tile | `ActiveHarvestSystem.cs` |
| **รื้อแปลง** | สวมจอบ → กด E บน Tilled tile ที่ว่าง | `WorldFarmTillController.cs` |

### กฎสำคัญ (LOCKED — ห้ามแก้ไข)

| กฎ | รายละเอียด |
|----|-----------|
| ขุดอิสระ | ขุดได้ตรงไหนก็ได้บน Main — ไม่จำกัด grid |
| ขุดซ้ำช่องเดิม | ❌ ไม่ได้ — แสดง toast "Already tilled here" |
| ผิดเครื่องมือ | ❌ toast "Equip a Hoe first" / "Hoe is broken — repair it" |
| กันขุดทับ | ❌ ไม่ขุดทับ solid collider หรือ Natural Object |
| Tile state | ขุดแล้ว → `Occupied` ใน `WorldTileStateTracker` (Natural Object ไม่ Respawn) |
| Save/Load | แปลงคงอยู่หลัง Save & Quit → Load — `worldFarmTiles[]` ใน `GameSaveFile` |

### Tile States ของ WorldFarmTile

```
[Empty Ground]
  │
  ├─ กด E + Hoe ──────────────────→ [Tilled]
  │                                     │
  │                          สวม Seed + กด E
  │                                     │
  │                                     ▼
  │                                 [Seeded]
  │                                     │
  │                         สวม WateringCan + กด E
  │                                     │
  │                                     ▼
  │                                 [Growing]
  │                                     │
  │                             Advance Day
  │                                     │
  │                                     ▼
  │                                  [Ready]
  │                                     │
  │                              กด E เก็บเกี่ยว
  │                                     │
  │                                     ▼
  └─────────────────────────────── [Tilled]  ← วนซ้ำ หรือรื้อด้วย Hoe
```

### ความสัมพันธ์กับ PlacementMove System

| เรื่อง | WorldFarmTile | PlacementMove |
|--------|--------------|---------------|
| ระบบที่จัดการ | `WorldFarmTillController` | `PlacementMoveSystem` |
| วิธีสร้าง | กด E + Hoe | ซื้อ / สร้างอาคาร |
| วิธีรื้อ | กด E + Hoe บน Tilled ว่าง | [Move] หรือ [Sell] จาก Context Menu |
| บันทึก Tile State | ✅ แจ้ง `WorldTileStateTracker.SetOccupied()` | ✅ แจ้ง `SetOccupied()` / `SetClearedOnRemove()` |
| ย้ายด้วย PlacementMove | ❌ ไม่ได้ | ✅ ได้ (เฉพาะอาคาร) |

### ไฟล์ที่ CLOSE แล้ว — ห้ามแก้ไข logic

| ไฟล์ | CLOSE วันที่ | หมายเหตุ |
|------|-------------|---------|
| `WorldFarmTillController.cs` | 2026-05-29 | เพิ่มได้แค่ +1 line: `SetOccupied()` (Prompt 4) |
| `ActiveWateringSystem.cs` | 2026-05-29 | ห้ามแตะ |
| `ActiveHarvestSystem.cs` | 2026-05-29 | ห้ามแตะ |
| `WorldFarmTileSaveBridge.cs` | 2026-05-31 | เพิ่มได้แค่ extension point สำหรับ `clearedTiles[]` (Prompt 4) |
| `WorldFarmTileRestoreRuntimeBootstrap.cs` | 2026-05-31 | ห้ามแตะ |

## Natural Object Suppression (วัตถุธรรมชาติ — ไม่ Respawn ถ้าพื้นที่ถูกใช้งาน)

> อ้างอิงระบบ: `WorldFarmTillController.cs` (free-form tilling · OFFICIAL CLOSE 2026-05-29)
> กฎนี้ **เสริมกัน** กับ Zone Permission Table ด้านบน — ทำงานคนละชั้น

### วัตถุธรรมชาติที่ผู้เล่นเคลียร์ได้

| ประเภท | ตัวอย่าง | เครื่องมือที่ใช้ |
|--------|---------|----------------|
| ต้นไม้ | Oak, Pine, Fruit Tree | ขวาน (Axe) |
| หิน / โขดหิน | Rock, Boulder | จอบหิน / Pickaxe |
| ขอนไม้ | Log, Stump | ขวาน (Axe) |
| หญ้า / พุ่มไม้ | Tall Grass, Bush | เคียว (Scythe) / จอบ |

### กฎ Suppression (LOCKED)

```
เมื่อผู้เล่นเคลียร์ Natural Object ออกจาก Tile X,Y:
  → Tile X,Y บันทึกเป็น "Cleared"

เมื่อผู้เล่นวางสิ่งปลูกสร้าง / ทำแปลงปลูก (WorldFarmTile) บน Tile X,Y:
  → Tile X,Y บันทึกเป็น "Occupied"

Natural Object Spawner ต้องตรวจสอบก่อน Spawn ทุกครั้ง:
  IF tile.state == "Cleared" OR "Occupied" → ห้าม Spawn วัตถุธรรมชาติบน Tile นี้
  IF tile.state == "Empty" (ไม่มีบันทึก) → Spawn ได้ตามปกติ
```

### Tile State Diagram

```
[Empty] ──── ผู้เล่นตัด/ขุด Natural Object ────→ [Cleared]
  │                                                    │
  │                                    ผู้เล่นวางอาคาร/แปลงปลูก
  │                                                    │
  │                                                    ▼
  └── ผู้เล่นวางอาคารบน Tile ว่าง (ไม่มี obj) ──→ [Occupied]
                                                        │
                                            ผู้เล่นรื้อ/ย้ายอาคารออก
                                            หรือเก็บเกี่ยวและไม่ปลูกใหม่
                                                        │
                                                        ▼
                                                    [Cleared]  ← ยังไม่ Spawn คืน

❌ [Cleared] → [Empty] : ไม่มีเด็ดขาด — Cleared เป็นสถานะถาวร
```

> **หมายเหตุ:** เมื่อผู้เล่นรื้อ/ย้ายอาคารออก → Tile กลับเป็น `Cleared` (ไม่ใช่ `Empty`)
> Natural Object จะ **ไม่ Respawn** บน Tile ที่เคยถูกเคลียร์ไปแล้ว — ตลอดไป

### ข้อยกเว้น

| กรณี | พฤติกรรม |
|------|---------|
| ผู้เล่นยังไม่เคยเคลียร์ Tile นั้น (Empty) | Respawn ได้ตามปกติ (seasonal / random spawn) |
| Tile อยู่ใน ForestZone / SeaZone (protected) | Respawn ได้ตามปกติ — ผู้เล่นเคลียร์ไม่ได้อยู่แล้ว |
| Admin / Event spawn (boss event, festival) | ระบบ event override ได้ — ไม่ผ่าน Natural Spawner |

### ไฟล์ที่เกี่ยวข้อง

| ไฟล์ | หน้าที่ |
|------|---------|
| `NaturalObjectSpawner.cs` | ตรวจ tile state ก่อน spawn ทุกครั้ง |
| `WorldTileStateTracker.cs` (ใหม่) | บันทึก state: Empty / Cleared / Occupied ต่อ Tile |
| `WorldFarmTileSaveBridge.cs` | มีอยู่แล้ว (CLOSE 2026-05-31) — เพิ่ม extension point เท่านั้น |
| `GameSaveFile.cs` | เพิ่ม `clearedTiles[]` field (tile positions ที่ถูกเคลียร์) |

### ความสัมพันธ์กับระบบ Farm (OFFICIAL CLOSE แล้ว)

> ระบบ Farm ที่ปิดแล้ว **ไม่ต้องแตะ logic เดิม** — เชื่อมผ่าน `WorldTileStateTracker` เท่านั้น

| ระบบ | สถานะ | การเชื่อมต่อ |
|------|--------|------------|
| `WorldFarmTillController.cs` | ✅ CLOSE 2026-05-29 | เมื่อขุดดิน → แจ้ง `WorldTileStateTracker.SetOccupied(tile)` (+1 line) |
| `WorldFarmTileSaveBridge.cs` | ✅ CLOSE 2026-05-31 | `clearedTiles[]` save ผ่าน extension point เท่านั้น |
| `PlacementMoveSystem.cs` | ใหม่ | เมื่อวางอาคาร → `SetOccupied` · เมื่อรื้อ → `SetCleared` |

---

## Move Mechanic (กลไกการย้าย)

### วงจรหลัก
```
กด E ที่อาคาร/วัตถุในโซน Moveable
  → Context Menu แสดง: [Move] [Sell 50%] [Info]
  → เลือก [Move]
    → อาคารหายออกจาก Grid (Deactivate)
    → อาคาร (as Item) เข้า InventorySystem — ฟรี ไม่มีค่าธรรมเนียม
    → PlacementMode เริ่มทันที — Ghost Sprite แสดง
      → เลือก Tile ว่าง → [Confirm] → วางลง
      → หรือ [Cancel / ESC] → อาคารอยู่ใน Inventory ต่อไป (ไม่หาย)
```

### Ghost Sprite Feedback
| สถานะ Tile | สี Ghost |
|-----------|---------|
| ว่าง + Zone ถูกต้อง | 🟢 เขียวโปร่งแสง (#88FF88, alpha 0.5) |
| Tile ถูกครอบครอง | 🔴 แดงโปร่งแสง (#FF4444, alpha 0.5) |
| ผิด Zone Type | 🔴 แดง + ไอคอน ❌ |

### ข้อห้ามเพิ่มเติม
| สถานการณ์ | พฤติกรรม |
|-----------|---------|
| BossRaid Active (`RaidState.Active`) | PlacementMove disabled ทั้งหมด — แสดง tooltip "ไม่สามารถย้ายระหว่าง Raid" |
| ย้ายอาคารข้าม Zone Type | Validate: `building.zoneType` ต้องตรงกับ `targetZone.zoneType` |
| อาคารระหว่าง Production / Cooldown | ย้ายได้ แต่ `PauseProduction()` ก่อน pickup · `ResumeProduction()` เมื่อวางใหม่ |
| House Furniture ใน City Zone | ❌ วางนอกบ้านไม่ได้ — itemType = Furniture บังคับ HouseZone เท่านั้น |
| วางบน Bridge / Solid collision tile | ❌ ไม่ได้ — ghost แดง (อ้างอิง §NC-D) |

---

## Animal Pen Sizes (กำหนดใหม่)

> อ้างอิง Grid Unit = 1 Tile (เดียวกับ `BuildingData.md`) — บ้านไม้ 4x4 / ตลาด 3x3

| AnimalID | สัตว์ | ขนาดคอก | เหตุผล |
|----------|-------|---------|--------|
| AN001 | ผึ้ง (Bee) | **2x2** | ตัวเล็ก ผลผลิตน้อย รอบสั้น |
| AN002 | ไก่ (Chicken) | **3x3** | กลาง — เทียบเท่าตลาด/โรงเตี๊ยม |
| AN-NEW01 | วัว (Cow) | **4x4** | ตัวใหญ่ รอบ 1 วัน — เทียบเท่าบ้านไม้ |
| AN-NEW02 | หมู (Pig) | **4x4** | ตัวใหญ่ รอบ 1 วัน — เทียบเท่าบ้านไม้ |

---

## House Decoration — Move Rules

> อ้างอิง: `HouseDecoration_Design.md` (ระบบนี้ออกแบบรองรับการย้ายอยู่แล้ว — ดู Controls)

| Action | กลไก | สถานะ |
|--------|------|--------|
| Click placed item | Select → แสดงตัวเลือก Move / Remove | ✅ ตาม Design |
| Move → Click floor | วางที่ตำแหน่งใหม่ภายในบ้าน | ✅ ตาม Design |
| Remove → Inventory | คืนเข้า InventorySystem | ✅ ตาม Design |
| ย้ายออกนอกบ้าน | ❌ ไม่ได้ — Furniture ติด HouseZone เท่านั้น | ต้องใส่ validate ใน Prompt 3 |

**หมายเหตุ:** `HouseDecorationSystem.cs` ยังไม่ได้สร้าง — สร้างแยกตาม `HouseDecoration_Design.md` ก่อน แล้วค่อย integrate ด้วย Prompt 3

---

## Files — สิ่งที่ต้องสร้างใหม่ทั้งหมด

| ไฟล์ | Prompt | หน้าที่ |
|------|--------|---------|
| `AnimalPenData.csv` | P1 | Data: animal_id · pen_size_x · pen_size_y |
| `PlacementMoveSystem.cs` | P2 | Core: pickup / place / cancel · zone validate · raid lock |
| `ZoneMovePermission.cs` | P2 | Config: อ่านจาก `ZoneMoveRules.csv` |
| `BuildingContextMenuUI.cs` | P2 | Popup: [Move] [Sell 50%] [Info] |
| `PlacementGhostUI.cs` | P2 | Ghost sprite + tile color feedback |
| `ZoneMoveRules.csv` | P2 | Data: zone_type · is_move_allowed · reason |
| `PlacementMoveSystemTests.cs` | P2 | NUnit EditMode tests |
| `WorldTileStateTracker.cs` | P4 | บันทึก state: Empty/Cleared/Occupied ต่อ Tile |
| `NaturalObjectSpawnRules.cs` | P4 | gate ก่อน spawn วัตถุธรรมชาติ |
| `NaturalObjectClearBridge.cs` | P4 | เรียก SetCleared เมื่อผู้เล่นตัด/ขุดวัตถุออก |
| `WorldTileStateTrackerTests.cs` | P4 | NUnit EditMode tests |
| `FurnitureContextMenuUI.cs` | P3 | Popup: [Move] [Remove] สำหรับเฟอร์นิเจอร์ภายในบ้าน |

## Files — สิ่งที่ต้องแตะ (Surgical เท่านั้น)

| ไฟล์ | Prompt | การเปลี่ยนแปลง |
|------|--------|----------------|
| `AnimalFarmSystem.cs` | P1 | เพิ่ม `GetPenSize()` + tile check จาก `AnimalPenData.csv` |
| `CityBuildingSystem.cs` | P2 | เพิ่ม `SellBuilding()` public method (ถ้ายังไม่มี) |
| `InventorySystem.cs` | P2 | ตรวจว่า `AddItem(buildingAsItem)` รองรับ Building type |
| `GameSaveFile.cs` | P2+P4 | P2: เพิ่ม `placedBuildings[]` · P4: เพิ่ม `clearedTiles[]` |
| `WorldFarmTillController.cs` | P4 | **+1 บรรทัดเท่านั้น**: `WorldTileStateTracker.Instance.SetOccupied(tilePosition)` |
| `WorldFarmTileSaveBridge.cs` | P4 | เพิ่มที่ extension point เท่านั้น — save/restore `clearedTiles[]` |
| `HouseDecorationSystem.cs` | P3 | เพิ่ม click handler → `FurnitureContextMenuUI` + TryPickup/TryPlace validate |
| `PlacementMoveSystem.cs` | P3 | +1 validate: Furniture itemType → HouseZone เท่านั้น |

---

## ความสัมพันธ์กับ §NC (World Navigation & Collision)

> อ้างอิง: `World_Navigation_Collision_Integration_Checkpoints.md`
> PlacementMoveSystem **ไม่แตะ** code ชุด NC ใดๆ ทั้งสิ้น แต่ต้องออกแบบให้ **รู้จัก Zone bounds** ที่ NC-A กำหนดไว้แล้ว

| NC Section | ที่เกี่ยวข้อง | วิธีใช้ |
|-----------|-------------|--------|
| §NC-A `WorldMovementBlockingRules` | ขอบเขต open world | PlacementGhostUI อย่าวาง Ghost บน Solid tile |
| §NC-TAG `ZoneType` | ประเภทโซน | `ZoneManager.GetZoneAt(tile)` → ตรวจ `IsMoveAllowed` |
| §NC-D Lake/Bridge | สะพาน | ไม่อนุญาตวางอาคารบนสะพาน — ghost แดงทันที |

---

# 📋 Cursor Prompts

> **วิธีใช้:** ส่งทีละ Prompt ตามลำดับด้านล่าง — รอ Gate Checklist ผ่านใน Unity Console ก่อนส่ง Prompt ถัดไป

## ลำดับการทำงาน

```
PROMPT 1 — Animal Pen Size Data
  ↓ Gate Checklist ผ่าน
PROMPT 2 — Placement & Move System (Core)
  ↓ Gate Checklist ผ่าน
PROMPT 4 — Natural Object Suppression
  ↓ Gate Checklist ผ่าน
PROMPT 3 — House Decoration Move Integration
  ⚠️ ทำหลัง HouseDecorationSystem.cs สร้างเสร็จแล้วเท่านั้น
```

---

## PROMPT 1 — Animal Pen Size Data

```
## Context
Game: Fantasy Merchant & Dungeon Tycoon (Unity 6000.3.12f1, 2D Top-Down)
Grid: 1 unit = 1 Tile (same as FarmTile and BuildingData)
Reference sizes: Market EC001 = 3x3, Wooden House RS001 = 4x4

## Task — DATA DEFINITION ONLY
Add pen size data for Animal Farm. Do NOT create gameplay logic yet.

## Animal Pen Sizes

| animal_id | animal_name | pen_size_x | pen_size_y |
|-----------|-------------|------------|------------|
| AN001     | ผึ้ง        | 2          | 2          |
| AN002     | ไก่         | 3          | 3          |
| AN-NEW01  | วัว         | 4          | 4          |
| AN-NEW02  | หมู         | 4          | 4          |

## What to create / update

1. Create `Assets/Resources/Data/AnimalPenData.csv`
   Columns: animal_id, animal_name, pen_size_x, pen_size_y
   Rows: per table above

2. In `AnimalFarmSystem.cs` (or equivalent):
   - Add method: `GetPenSize(string animalId) → Vector2Int`
   - Read from `AnimalPenData.csv` — NOT hardcoded
   - When placing a pen: check that pen_size_x × pen_size_y tiles are FREE
   - Reuse existing tile-check logic from `CityBuildingSystem` — do NOT duplicate

3. If `AnimalFarmZone` has no bounds defined:
   - Add `zoneBounds: Vector2Int` as SerializeField in zone config
   - Leave value blank for designer to set in Inspector
   - Do NOT hardcode zone dimensions

## Constraints (MANDATORY)
- No hardcoded values — all sizes from AnimalPenData.csv
- No FindObjectOfType
- NUnit EditMode test: verify each animal's pen fits within a 10x10 test zone

## Gate Checklist
☐ AnimalPenData.csv created with 4 rows
☐ AN001 ผึ้ง → penSize 2x2
☐ AN002 ไก่ → penSize 3x3
☐ AN-NEW01 วัว → penSize 4x4
☐ AN-NEW02 หมู → penSize 4x4
☐ GetPenSize() reads from CSV — no hardcode
☐ Tile availability check uses pen_size_x × pen_size_y
☐ NUnit test passes
☐ Regression: EditMode ≥ previous baseline · PlayMode 44/44

STOP after Gate Checklist. Do NOT proceed without confirmation.
Do NOT touch: LedgerSystem, DungeonSystem, HeroRosterManager, MarketSystem, FishingSystem
Do NOT touch README.md, AGENTS.md
```

---

## PROMPT 2 — Placement & Move System (Core)

```
## Context
Game: Fantasy Merchant & Dungeon Tycoon (Unity 6000.3.12f1, 2D Top-Down)
Existing systems: CityBuildingSystem, InventorySystem, ZoneManager, BossRaidManager
Grid: 1 Tile = 1 unit — building sizes in BuildingData / AnimalPenData.csv (Prompt 1 complete)
§NC World Navigation code is COMPLETE — do NOT touch WorldMovementBlockingRules or any NC files
WorldFarmTile (แปลงปลูก) is NOT managed by PlacementMoveSystem — it belongs to WorldFarmTillController

## Feature: PlacementMoveSystem
ผู้เล่นสามารถเก็บอาคาร/คอก/วัตถุที่ตัวเองสร้างเข้ากระเป๋า แล้ววางใหม่ได้ฟรี

## Zone Permission Rules (LOCKED — read from CSV only)

| zone_type   | is_move_allowed | reason                                        |
|-------------|-----------------|-----------------------------------------------|
| CityHub     | true            | Player-built zone                             |
| HouseZone   | true            | Interior only — Furniture                     |
| FarmZone    | true            | Player-built structures only (NOT WorldFarmTile) |
| AnimalFarm  | true            | Player-built pens only                        |
| ForestZone  | false           | Natural world — immoveable                    |
| SeaZone     | false           | Natural world — immoveable                    |
| LakeZone    | false           | Natural world — immoveable                    |
| DungeonZone | false           | Dungeon objects — immoveable                  |

## Move Flow

1. Player presses E on a placed building/object in a Moveable Zone
2. BuildingContextMenuUI shows: [Move] [Sell 50%] [Info]
3. Player selects [Move]:
   a. Building deactivates from grid (tiles freed)
   b. Building enters InventorySystem as item — FREE, no cost
   c. PlacementMode begins immediately — ghost sprite appears
4. Player selects a valid tile → presses Confirm → building placed
5. OR player presses Cancel / ESC → building stays in Inventory safely

## What to create

### 1. `Assets/Scripts/Building/PlacementMoveSystem.cs`
- Singleton + DontDestroyOnLoad
- `TryPickup(BuildingObject b)`:
  - Check zone IsMoveAllowed via ZoneMovePermission
  - Check BossRaidManager.State != RaidState.Active
  - If building has production: call `b.PauseProduction()`
  - Deactivate from grid → AddItem to InventorySystem
- `TryPlace(Vector2Int tile)`:
  - Validate: target zone type == building.zoneType
  - Validate: tiles are free (reuse CityBuildingSystem tile check)
  - Validate: not on Bridge or Solid collision tile (§NC-D)
  - Place building → call `b.ResumeProduction()`
  - Remove item from InventorySystem
- `CancelMove()`:
  - Building stays in Inventory — no side effects
- Properties: `bool IsInMoveMode`, `BuildingObject HeldBuilding`
- When BossRaid Active: `IsMoveable = false` — show tooltip "ไม่สามารถย้ายระหว่าง Raid"

### 2. `Assets/Scripts/Building/ZoneMovePermission.cs`
- Reads `ZoneMoveRules.csv` on Awake
- `bool IsMoveAllowed(ZoneType zone)` — returns value from CSV
- No hardcoded zone names or boolean values

### 3. `Assets/Resources/Data/ZoneMoveRules.csv`
Columns: zone_type, is_move_allowed, reason
Rows: per Zone Permission table above (8 rows)

### 4. `Assets/Scripts/UI/BuildingContextMenuUI.cs`
- Popup shown when player presses E on placed building in Moveable Zone
- Buttons: [Move] [Sell 50%] [Info]
- [Move] → calls `PlacementMoveSystem.TryPickup()`
- [Sell 50%] → calls existing `CityBuildingSystem.SellBuilding()` — do NOT duplicate sell logic
- [Info] → shows building stats panel

### 5. `Assets/Scripts/UI/PlacementGhostUI.cs`
- Shows semi-transparent ghost of building while in PlacementMode
- Green tint (#88FF88, alpha 0.5) = valid tile + correct zone
- Red tint (#FF4444, alpha 0.5) = invalid tile OR wrong zone type OR Bridge/Solid tile
- Reuse existing grid highlight if available — do NOT rebuild grid system
- Ghost must respect building's pen_size_x × pen_size_y footprint

### 6. `Assets/Tests/PlacementMoveSystemTests.cs` (NUnit EditMode)
Tests required:
☐ TryPickup in CityHub → success, building in Inventory
☐ TryPickup in ForestZone → fail, building stays in world
☐ TryPickup in LakeZone → fail
☐ TryPickup during RaidState.Active → fail
☐ TryPlace on valid tile correct zone → building placed, removed from Inventory
☐ TryPlace on occupied tile → fail, stays in Inventory
☐ TryPlace wrong zone type → fail
☐ TryPlace on Bridge/Solid tile → fail
☐ CancelMove → building in Inventory, no side effects
☐ ZoneMoveRules read from CSV (no hardcoded zone values in any script)
☐ PauseProduction() called on pickup
☐ ResumeProduction() called on place

## Constraints (MANDATORY)
- No hardcoded zone names, sizes, or move permissions
- All zone rules from ZoneMoveRules.csv only
- No FindObjectOfType
- No logic duplication: sell logic stays in CityBuildingSystem, tile check stays in its validator
- UI scripts call systems only — no business logic in UI
- WorldFarmTile is NOT a BuildingObject — do NOT add PlacementMove interaction to it
- Do NOT rewrite or touch: PlayerController, WorldMovementBlockingRules, any §NC files
- Do NOT touch: LedgerSystem, DungeonSystem, HeroRosterManager, FishingSystem, DayNightSystem
- Do NOT touch README.md, AGENTS.md

## Gate Checklist
☐ TryPickup works in CityHub, HouseZone, FarmZone, AnimalFarm
☐ TryPickup blocked in ForestZone, SeaZone, LakeZone, DungeonZone
☐ TryPickup blocked during BossRaid Active
☐ Building enters InventorySystem on pickup (free — no cost)
☐ PlacementGhostUI shows green/red tile feedback + red on Bridge/Solid
☐ TryPlace validates zone type matches building's zoneType
☐ Cancel keeps building in Inventory safely
☐ PauseProduction / ResumeProduction called correctly
☐ ZoneMoveRules loaded from CSV only
☐ All NUnit tests pass (EditMode)
☐ Regression: EditMode ≥ previous baseline · PlayMode 44/44

STOP after Gate Checklist. Wait for Unity Console result before proceeding.
Do NOT touch README.md, AGENTS.md
```

---

## PROMPT 4 — Natural Object Suppression (ไม่ Respawn บน Tile ที่ถูกใช้งาน)

> ส่ง Prompt นี้หลัง Prompt 2 (PlacementMoveSystem) ผ่านแล้วเท่านั้น
> `WorldFarmTillController.cs` และ `WorldFarmTileSaveBridge.cs` ต้อง CLOSE ก่อน (ปิดแล้ว 2026-05-29/31)

```
## Context
Game: Fantasy Merchant & Dungeon Tycoon (Unity 6000.3.12f1, 2D Top-Down)
WorldFarmTillController.cs — OFFICIAL CLOSE 2026-05-29 — do NOT modify logic
WorldFarmTileSaveBridge.cs — OFFICIAL CLOSE 2026-05-31 — do NOT modify logic
PlacementMoveSystem.cs — COMPLETE (Prompt 2 passed)
Free-form tilling model: WorldFarmTile spawned by WorldFarmTillController (not grid-based)

## Feature: Natural Object Suppression
วัตถุธรรมชาติ (ต้นไม้ / หิน / ขอนไม้ / หญ้า) จะไม่ Respawn อัตโนมัติ
บน Tile ที่ผู้เล่นเคยเคลียร์หรือวางสิ่งปลูกสร้างไว้แล้ว

## Tile State Model (LOCKED)

| state    | ความหมาย                                       |
|----------|-------------------------------------------------|
| Empty    | ไม่มีบันทึก — Natural Object Spawn ได้ตามปกติ  |
| Cleared  | ผู้เล่นเคยเคลียร์ — ห้าม Spawn (ถาวร)          |
| Occupied | มีอาคาร/แปลงปลูกอยู่ — ห้าม Spawn              |

State transitions (ONLY these are valid):
- Empty → Cleared: ผู้เล่นตัด/ขุด Natural Object ออก
- Empty → Occupied: ผู้เล่นวางอาคารบน Tile ว่าง (ยังไม่เคยเคลียร์)
- Cleared → Occupied: ผู้เล่นวางอาคารหรือ WorldFarmTill บน tile ที่เคลียร์แล้ว
- Occupied → Cleared: ผู้เล่นรื้อ/ย้ายอาคารออก หรือเก็บเกี่ยวและไม่ปลูกใหม่
- Cleared → Empty: ❌ ไม่มีเด็ดขาด — Cleared เป็นสถานะถาวร
- Occupied → Empty: ❌ ไม่มี — ผ่าน Cleared เสมอ

## What to create

### 1. `Assets/Scripts/World/WorldTileStateTracker.cs`
- Singleton + DontDestroyOnLoad
- `Dictionary<Vector2Int, TileState> tileStates`
  (TileState enum: Empty, Cleared, Occupied)
- `void SetCleared(Vector2Int tile)` — เรียกเมื่อผู้เล่นเคลียร์ Natural Object
- `void SetOccupied(Vector2Int tile)` — เรียกเมื่อวางอาคาร/แปลงปลูก
- `void SetClearedOnRemove(Vector2Int tile)` — เรียกเมื่อรื้อ/ย้ายอาคารออก (ผลลัพธ์ = Cleared ไม่ใช่ Empty)
- `TileState GetState(Vector2Int tile)` — key ไม่มีใน dict = Empty
- `bool CanNaturalSpawn(Vector2Int tile)` → true เฉพาะ state == Empty
- No hardcoded tile positions

### 2. `Assets/Scripts/World/NaturalObjectSpawnRules.cs`
- `bool IsSpawnAllowed(Vector2Int tile)`
  → calls `WorldTileStateTracker.Instance.CanNaturalSpawn(tile)`
- เรียกโดย NaturalObjectSpawner ก่อน spawn ทุกครั้ง
- ถ้า NaturalObjectSpawner ยังไม่มี: สร้าง stub ที่เรียก rule นี้

### 3. Save integration (surgical — add fields only)
In `GameSaveFile.cs`:
- Add `clearedTiles: Vector2Int[]` — positions ของทุก Cleared tile
- Do NOT modify any existing save fields

Wire through existing `WorldFarmTileSaveBridge.cs`:
- On save: read `WorldTileStateTracker.tileStates` → filter Cleared/Occupied → write `clearedTiles[]`
- On load: restore `WorldTileStateTracker` from `clearedTiles[]`
- Do NOT rewrite WorldFarmTileSaveBridge — ADD ONLY at designated extension points

### 4. Wire to existing systems (surgical — 1 call each)

In `WorldFarmTillController.cs` — ADD 1 LINE ONLY after till created:
  `WorldTileStateTracker.Instance.SetOccupied(tilePosition);`

In `PlacementMoveSystem.cs` — ADD 2 LINES:
  TryPlace success: `WorldTileStateTracker.Instance.SetOccupied(tile);`
  TryPickup success (building removed from grid): `WorldTileStateTracker.Instance.SetClearedOnRemove(tile);`

For natural object clearing (Axe/Scythe/Pickaxe):
- Find the script that destroys natural objects on interact
- ADD 1 LINE after object destroyed: `WorldTileStateTracker.Instance.SetCleared(tilePosition);`
- If no such script exists: create `NaturalObjectClearBridge.cs` as standalone bridge

### 5. `Assets/Tests/WorldTileStateTrackerTests.cs` (NUnit EditMode)
☐ New tile → GetState = Empty → CanNaturalSpawn = true
☐ SetCleared → state = Cleared → CanNaturalSpawn = false
☐ SetOccupied → state = Occupied → CanNaturalSpawn = false
☐ SetClearedOnRemove after Occupied → state = Cleared (not Empty) → CanNaturalSpawn = false
☐ Cleared → SetCleared again → still Cleared (idempotent)
☐ Cleared tile never returns to Empty under any call
☐ Save round-trip: clearedTiles[] serialized and restored correctly
☐ NaturalObjectSpawnRules.IsSpawnAllowed = false for Cleared and Occupied
☐ NaturalObjectSpawnRules.IsSpawnAllowed = true for Empty

## Constraints (MANDATORY)
- Do NOT modify WorldFarmTillController.cs beyond the 1-line addition
- Do NOT modify WorldFarmTileSaveBridge.cs beyond extension points
- Do NOT rewrite NaturalObjectSpawner if it exists — only add the gate check call
- No hardcoded tile positions or zone names
- No FindObjectOfType
- Cleared state is permanent — no timer, no auto-reset, no override
- ForestZone / SeaZone / LakeZone: natural objects in these zones are NOT tracked
  (Zone Permission prevents player interaction entirely)

## Gate Checklist
☐ WorldTileStateTracker created — Singleton, correct state transitions
☐ Empty tile → CanNaturalSpawn = true
☐ Cleared tile → CanNaturalSpawn = false (permanent)
☐ Occupied tile → CanNaturalSpawn = false
☐ Occupied → SetClearedOnRemove → Cleared (not Empty)
☐ NaturalObjectSpawnRules.IsSpawnAllowed gates all natural spawns
☐ WorldFarmTillController.cs: SetOccupied added (1 line only — logic unchanged)
☐ PlacementMoveSystem.cs: SetOccupied on TryPlace + SetClearedOnRemove on TryPickup
☐ Natural object clearing calls SetCleared (1 line or via NaturalObjectClearBridge)
☐ clearedTiles[] saved and restored correctly
☐ All NUnit tests pass (EditMode)
☐ Regression: EditMode ≥ previous baseline · PlayMode 44/44

STOP after Gate Checklist. Wait for Unity Console result before proceeding.
Do NOT touch: WorldFarmTillController logic, WorldFarmTileSaveBridge logic,
              any §NC files, LedgerSystem, DungeonSystem, HeroRosterManager
Do NOT touch README.md, AGENTS.md
```

---

## PROMPT 3 — House Decoration Move Integration

> ⚠️ ส่ง Prompt นี้หลังจากทั้ง 3 เงื่อนไขนี้ครบ:
> 1. `HouseDecorationSystem.cs` สร้างเสร็จแล้ว (จาก `HouseDecoration_Design.md`)
> 2. Prompt 2 (PlacementMoveSystem) ผ่านแล้ว
> 3. Prompt 4 (Natural Object Suppression) ผ่านแล้ว

```
## Context
Game: Fantasy Merchant & Dungeon Tycoon (Unity 6000.3.12f1, 2D Top-Down)
PlacementMoveSystem.cs — COMPLETE (Prompt 2 passed)
WorldTileStateTracker.cs — COMPLETE (Prompt 4 passed)
HouseDecorationSystem.cs — COMPLETE (from HouseDecoration_Design.md)
HouseZone: Interior furniture placement only — furniture CANNOT leave HouseZone

## Task
Integrate House Furniture move/remove with PlacementMoveSystem.

## Rules (LOCKED)
- Furniture itemType = "Furniture" — zoneType = HouseZone only
- Furniture in HouseZone: can be MOVED (within house) or REMOVED (back to Inventory)
- Furniture CANNOT be placed outside HouseZone — validate on TryPlace
- Remove → returns item to InventorySystem (free, no cost)
- House Furniture does NOT interact with WorldTileStateTracker
  (furniture is interior — not a Natural Object zone)

## What to update

### `HouseDecorationSystem.cs` (surgical)
- On click placed furniture → show FurnitureContextMenuUI: [Move] [Remove]
- [Move] → call `PlacementMoveSystem.TryPickup(furnitureObject)`
  → furniture enters Inventory, PlacementMode begins
  → TryPlace validates: targetZone.zoneType == HouseZone
- [Remove] → call `PlacementMoveSystem.TryPickup()` then immediately `CancelMove()`
  → furniture goes directly to Inventory (no PlacementMode shown)

### `PlacementMoveSystem.cs` (surgical — add 1 validation only)
- In TryPlace: if `item.itemType == "Furniture"` AND `targetZone.zoneType != HouseZone` → block
- No other changes to PlacementMoveSystem

### `Assets/Scripts/UI/FurnitureContextMenuUI.cs` (new)
- Popup on click placed furniture in HouseZone
- Buttons: [Move] [Remove]
- [Move] → PlacementMoveSystem.TryPickup()
- [Remove] → return to Inventory directly (TryPickup + CancelMove)

## Gate Checklist
☐ Click placed furniture → FurnitureContextMenuUI shows [Move] [Remove]
☐ [Move] → furniture enters Inventory → PlacementMode starts
☐ PlacementMode ghost shows correctly within HouseZone only
☐ TryPlace outside HouseZone → blocked (red ghost + tooltip)
☐ [Remove] → furniture goes to Inventory, removed from world immediately
☐ Save/Load: furniture position saved after move (houseFurniture[] in GameSaveFile)
☐ No hardcoded zone names
☐ Regression: EditMode ≥ previous baseline · PlayMode 44/44

STOP after Gate Checklist. Wait for Unity Console result.
Do NOT touch: PlacementMoveSystem core logic, WorldTileStateTracker, ZoneMoveRules.csv, any §NC files
Do NOT touch README.md, AGENTS.md
```

---

## สิ่งที่ไม่ต้องทำ (Already Handled)

| ระบบ | เหตุผล |
|------|---------|
| House Decoration Controls (Q/E rotate, click-to-place) | ออกแบบไว้แล้วใน `HouseDecoration_Design.md` |
| Sell Building 50% | มีใน `CityBuildingSystem` แล้ว — PlacementMove เรียกใช้เท่านั้น |
| Grid tile check | มีใน `CityBuildingSystem` แล้ว — ไม่ต้อง duplicate |
| Save/Load furniture | กำหนดไว้ใน `HouseDecoration_Design.md` (`houseFurniture[]`) |
| §NC Collision | code ครบแล้ว — ห้ามแตะ |
| WorldFarmTile loop (till/water/harvest) | OFFICIAL CLOSE 2026-05-29 — ไม่แตะ logic เดิม |
| WorldFarmTile Save/Load | OFFICIAL CLOSE 2026-05-31 — เพิ่ม extension point เท่านั้น |

---

*สร้าง: 2026-06-02 | v1.2 อัปเดต: 2026-06-03 | v1.3 อัปเดต: 2026-06-03*
*v1.3 แก้ไข: Farm Zone row · หมายเหตุ Farm Zone · เพิ่ม WorldFarmTile section (free-form tilling, Tile States, ตารางไฟล์ CLOSE)*
*อ้างอิง: BuildingData v1 · HouseDecoration_Design v1.0 · World_Navigation_Collision §NC · FarmTools_FreeformTilling_VERIFY · FarmWorldTile_WaterHarvest_C2_VERIFY · FarmTools_WorldFarmTileSave_VERIFY*
