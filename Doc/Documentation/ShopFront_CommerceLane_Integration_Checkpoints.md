# Shop Front (Commerce Lane) — Integration Checkpoints

> **ระบบ:** ร้านค้าบนเลนศูนย์การค้า (CityIndoor) ต้อง **เห็นเป็นตัวอาคาร · ชนแล้วตัน · กด `[E]` เข้าได้**
> **วันที่:** 2026-09-13 · **สถานะ:** โค้ด + automated ผ่าน · ⏳ รอ manual verify
> **Track แม่:** [`World_Navigation_Collision_Integration_Checkpoints.md`](World_Navigation_Collision_Integration_Checkpoints.md)

---

## SF-1 — หลักฐานตั้งต้น (จาก `NcDiagnostic.txt` ของมิ้ว 2026-09-13)

```
Door_Seed        c=(-30.00,  3.00)  vis=(0.14, 0.11)  tag='Trigger'  block=<none>  add=False
Door_Livestock   c=(-24.00,  3.00)  vis=(0.14, 0.11)  tag='Trigger'  block=<none>  add=False
Door_Pharmacy    c=(-30.00, -2.00)  vis=(0.14, 0.11)  tag='Trigger'  block=<none>  add=False
Door_Brewery     c=(-30.00, -7.00)  vis=(0.14, 0.11)  tag='Trigger'  block=<none>  add=False
Pedestrian_07    c=(-26.66,  2.54)  vis=(1.00, 1.00)  tag='Solid'    block=(0.60, 0.60)   ← ตัวเทียบที่ทำงานปกติ
```

| # | ข้อสรุปจากล็อก | สถานะ |
|---|----------------|--------|
| SF-1.1 | ร้านค้าในเลน = object `Door_*` เท่านั้น · **ไม่มีตัวอาคารอยู่ในฉากเลย** | [x] |
| SF-1.2 | `vis=(0.14, 0.11)` → มองแทบไม่เห็น (ตรงกับที่มิ้วบอกว่า "จุดร้านยังเล็ก") | [x] |
| SF-1.3 | `block=<none>` → ไม่มีอะไรให้ชน = เดินทะลุร้านได้ทุกร้าน | [x] |
| SF-1.4 | `ShopArea_*` ที่ `block=(0.00, 0.00)` **ไม่ใช่ต้นเหตุ** — ถูก `HideLegacyStreetShops` ปิดใช้งานโดยตั้งใจ (ร้านแบบเก่าถูกแทนด้วยประตูแล้ว) | [x] |

## SF-2 — Root cause

**ที่มาของ `vis=(0.14, 0.11)`** — `CityIndoorShopDoorBootstrap.EnsureDoor`:
`localScale = (2.2, 1.8)` แต่ sprite สร้างจาก `Texture2D.whiteTexture` (4×4 px) โดย**ตรึง ppu ไว้ที่ 64**
→ sprite = 4/64 = **0.0625 local** → world = 0.0625 × 2.2 = **0.1375 × 0.1125** ✓ ตรงล็อกเป๊ะ

**ที่มาของ `block=<none>`** — ประตูมีแต่ `BoxCollider2D` ที่ `isTrigger = true` (2 × 1.6 local) ไม่มี solid

**ข้อจำกัดที่บังคับรูปแบบการแก้:** ใส่ solid ลงบนตัวประตูตรงๆ **ไม่ได้** เพราะ
`WorldMovementTagColliderBootstrap.ReinforceWarpGateObject` จะลบ child ชื่อ `MovementBlockCollider`
ออกจาก object ที่เป็น warp-walkable **ทุกรอบ tag pass** (ประตูเข้าเกณฑ์นั้น)
→ ตัวอาคารต้องเป็น **object แยก** และ**ห้ามเป็นลูกของประตู** (เพราะ `IsIgnoredCollider` ไล่เช็ก ancestor ด้วย)

## SF-3 — สิ่งที่ทำ

**ไฟล์ใหม่ (ระบบใหม่ = ไฟล์ใหม่)**

| ไฟล์ | หน้าที่ |
|------|---------|
| `Assets/Scripts/World/ShopFrontBuildingRules.cs` | pure logic — ตำแหน่ง/ขนาดตัวอาคาร + guard ว่ายังกด `[E]` ได้ |
| `Assets/Scripts/World/ShopFrontBuildingHost.cs` | สร้าง `ShopFront_<DoorName>` ให้ทุกประตู · rescan 1s · เฉพาะ scene CityIndoor |
| `Assets/Tests/Editor/ShopFrontBuildingRulesTests.cs` | 6 เคส |

**แก้ไฟล์เดิม — จุดเดียว ไม่ rewrite**

| ไฟล์ | จุดที่แก้ |
|------|-----------|
| `Assets/Scripts/Map/CityIndoorShopDoorBootstrap.cs` | ppu ของ sprite ประตู `64f` → `tex.width` (บรรทัดเดียว) ให้ประตูเต็ม scale 2.2 × 1.8 ที่ตั้งใจไว้แต่แรก |

**ไม่แตะ:** `ShopInteriorDoor` · `WorldMovementWarpWalkableRules` · `WorldMovementTagColliderBootstrap` ·
`ShopInteriorRegistry` · `CityIndoorCommercialZoneLayoutRules` · ระบบ warp/interact ทั้งหมด

**การออกแบบ — รอบที่ 2 (หลัง feedback ของมิ้ว 2026-09-13)**

> **รอบแรกออกแบบผิด:** แยก "ตัวอาคาร" (ก้อนสีน้ำตาลหลังประตู) ออกจาก "ประตู" (จุดสีฟ้า) → ได้ผลว่า
> น้ำตาลชนได้แต่กด `[E]` ไม่ได้ · ฟ้ากด `[E]` ได้แต่เดินทะลุ — ไม่ใช่สิ่งที่ต้องการ
> **ที่ถูกคือ: จุดสีฟ้าจุดเดียว ต้องชนได้ + กด `[E]` ได้**

- solid วาง **ทับตัวประตูพอดี** (ไม่ offset) และขนาด = **0.9 × ขนาดที่ประตูวาดจริง** (`SpriteRenderer.bounds`)
  → ชนตรงกับภาพที่เห็น ไม่มีทางกลายเป็นกำแพงล่องหน
- **ไม่มี sprite ของตัวเอง** — จุดสีฟ้าของประตูคือภาพ (ก้อนน้ำตาลถูกเอาออก)
- ยังต้องเป็น object แยก ไม่ใช่ลูกของประตู เพราะ tag pass ลบ `MovementBlockCollider` บน hierarchy ของ warp ทิ้งทุกรอบ
- trigger ของประตู (4.4 × 2.88 world) **ใหญ่กว่า** solid (1.98 × 1.62) มาก → ฮีโร่ที่ถูกหยุดยังอยู่ในวง trigger → `[E]` ทำงาน (เทส `KeepsDoorReachable` คุมไว้ พร้อมเคส reject กรณี solid ใหญ่เกิน trigger)
- ตั้งชื่อ `ShopFront_*` โดยเจตนา — ถ้ามีคำว่า Gate/Portal/Warp/ExitDoor/EntryDoor จะโดน tag pass ลบ solid ทิ้ง (มีเทสคุม)

## SF-4 — Automated

| รายการ | ผล |
|--------|-----|
| SF-4.1 EditMode ทั้งชุด | [x] **1217/1217** (0 failed · 2026-09-13 batch · หลังดีไซน์รอบ 2) |
| SF-4.2 PlayMode 44 ไม่แตก | [x] **44/44** (0 failed) |
| SF-4.3 เทสใหม่ `ShopFrontBuildingRulesTests` 7 เคส | [x] เขียว (1210 → 1217) |
| SF-4.4 compile error | [x] 0 |

## SF-5 — Manual verify (⏳ รอมิ้ว)

| # | รายการ | สถานะ |
|---|--------|--------|
| SF-5.1 | เข้า CityIndoor → เห็นร้านเป็น**จุดสีฟ้าขนาดชัดเจน** (ไม่ใช่จุดจิ๋ว) | [x] มิ้ว 2026-09-13 |
| SF-5.2 | **ไม่มีก้อนสีน้ำตาล**ลอยอยู่หลังประตูอีกแล้ว | [x] มิ้ว 2026-09-13 |
| SF-5.3 | เดินชนจุดสีฟ้า → **ตัน เดินทะลุไม่ได้** ทุกร้าน | [x] มิ้ว 2026-09-13 |
| SF-5.4 | ยืนติดจุดสีฟ้าแล้วกด `[E]` → **เข้าร้านได้** ทุกร้าน | [x] มิ้ว 2026-09-13 |
| SF-5.5 | ออกจากร้าน → ไม่มีกำแพงล่องหนขวางทางกลับ | [x] (ครอบใน 5.4) |
| SF-5.6 | กด **F6** ในเลนร้าน → `ShopFront_*` ขึ้น `tag='Solid'` · `block=` ไม่ใช่ `<none>` | [x] ยืนยันจากล็อก `near: [ShopFront_Door_Construction tag='Solid' solid=True d=1.16]` |

## 🏁 §SF OFFICIAL CLOSE — 2026-09-13

automated เขียว (EM 1217 · PM 44) + manual ผ่านครบโดยมิ้ว · ระบบร้านค้าบนเลนศูนย์การค้าปิดงาน

**งานต่อเนื่องที่แตกจากระบบนี้:** NPC ตัวประกอบ (`Pedestrian_*`) ต้องไม่เดินทะลุสิ่งปลูกสร้างเช่นกัน
→ ดู [`AmbientNpcBlocking_Integration_Checkpoints.md`](AmbientNpcBlocking_Integration_Checkpoints.md)

---

## คิวระบบที่เหลือ (ยังไม่เริ่ม — ทำทีละระบบตามที่ตกลง)

| ลำดับ | ระบบ | อ้างอิงรูปของมิ้ว |
|-------|------|-------------------|
| 2 | เฟอร์นิเจอร์ในบ้านต้องชนได้ทุกชิ้น | รูป 7-8 |
| 3 | ออกจากวาร์ปต้องยืนหน้าวาร์ปนั้น | รูป 5-6 |
| 4 | ขนาดบ่อน้ำ/ถังขยะใหญ่เกินไป | รูป 9-10 |
| 5 | ดันเจี้ยน — ต้นไม้/หิน/จุดเหลืองยังทะลุ | รูป 11-12 |
| 6 | เลย์เอาต์: ร้านอยู่หลังวาร์ป เดินเข้าไม่ได้ / ย้ายวาร์ปไปมุมแมป | รูป 13-14 |
