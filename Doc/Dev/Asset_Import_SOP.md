# Fantasy Merchant Asset Store Import SOP

Purpose: import third-party assets safely without destabilizing core gameplay/runtime systems.

## Scope

- Applies to all Asset Store packages (art, audio, VFX, tools, scripts, editor extensions).
- Applies to all branches that may later be merged into `main`.

## Non-Negotiable Rules

- Never import directly into core runtime folders.
- Never overwrite project core scripts with vendor scripts.
- Treat every asset import as a change request that requires validation.
- Keep package source files isolated from production-ready assets.

## Required Folder Policy

- Incoming raw package content: `Assets/Art/AssetStore/_Incoming`
- Curated production assets: `Assets/Art/Production/*`
- Runtime-facing configuration/profile: `Assets/Resources/Config/*`

If a package includes scripts/editor tools, keep them in a clearly isolated vendor path and do not mix with project core systems.

## Import Workflow

1. Create a dedicated branch:
   - `feature/asset-import-<short-name>`
2. Import package into `_Incoming` first.
3. Remove demo scenes, sample code, and unused assets immediately.
4. Resolve naming/path collisions before wiring any runtime reference.
5. Move only approved assets into `Assets/Art/Production/*`.
6. Keep gameplay logic integration behind adapters/wrappers in project-owned code.
7. Run validation + tests + smoke checks before merge.

## Script Safety Rules (If Package Contains Code)

- Do not modify protected core systems to fit package code.
- Prefer adapter pattern:
  - project calls adapter
  - adapter calls vendor API
- Keep vendor namespaces explicit to avoid symbol clashes.
- Reject packages that require hard replacement of bootstrap/save/economy core flows.

## Scene and Prefab Wiring Rules

- Never wire vendor objects straight into critical bootstrap references without validation.
- Re-run scene setup tooling after import:
  - `Tools/FantasyMerchant/Setup/Rebuild Main Scene Objects`
- Re-run bootstrap validator:
  - `Tools/FantasyMerchant/Validate/Validate Main Bootstrap References`

## Required Verification After Import

Run all checks below before merge:

1. Lint/diagnostics: no new errors in changed files.
2. Duplicate scan:
   - duplicate `.cs` filenames
   - duplicate class names
3. Editor tests pass for affected systems.
4. Main scene wiring tests pass.
5. Manual smoke pass:
   - `Main -> Dungeon -> Main`
   - core HUD/UI interactions
   - no runtime exceptions in Console
6. Docs updated if behavior/workflow changed.

## Risk Classification

- Low risk:
  - textures, sprites, icons, SFX, VFX-only assets with no scripts
- Medium risk:
  - animation controllers, materials/shaders, prefab-heavy UI kits
- High risk:
  - packages with runtime scripts, save/economy hooks, scene management, or input framework overrides

High-risk imports must be integrated in smaller commits and reviewed with extra care.

## Rollback Strategy

- Keep imports in isolated commits so rollback is one commit revert.
- Do not combine asset import and gameplay feature refactor in the same commit.
- If regression appears, revert import commit first, then re-apply curated subset.

## PR Checklist for Asset Imports

- [ ] Package imported to `_Incoming` first
- [ ] Unused/demo assets removed
- [ ] No core system overwrite
- [ ] No duplicate script/class conflicts
- [ ] Scene wiring validator passed
- [ ] Relevant editor tests passed
- [ ] Manual smoke passed
- [ ] Docs updated (if needed)

## ภาคผนวก A — ขนาด PPU และ pivot (เพิ่ม 2026-11-29)

> SOP ด้านบนครอบคลุมความปลอดภัยของการ import ครบแล้ว ภาคผนวกนี้เติมเฉพาะเรื่อง**ขนาดภาพ** ซึ่งเป็นจุดที่ทำให้ art ที่ import ถูกต้องทุกอย่างยังออกมาผิดขนาดได้

### A.1 โลกของเกมวัดเป็น unit ไม่ใช่ pixel

แผน §19.1 กำหนด **1 unit = 1 ช่อง = 32 px · PPU 32**

แต่ค่าที่ระบบ gameplay ใช้จริง **เป็น unit ทั้งหมด** — รัศมีชน 0.35/0.4 · ทางเดินกว้าง ≥ 2.0 · ขนาดช่องในดัน · ขอบเขตห้อง

**ผลที่ตามมา: ซื้อ asset ที่มีขนาดกี่ pixel ต่อช่องก็ได้** (16 / 32 / 48 / 64) ขอแค่

1. ตั้ง **PPU ให้ตรงกับจำนวน pixel ต่อช่องของ pack นั้น**
2. **pack เดียวกันใช้ขนาดเดียวกันทั้งชุด**

แล้วค่า gameplay ทุกค่าที่ทำไว้แล้วยังใช้ได้เหมือนเดิม **ไม่ต้องแก้สักค่า**

ไม่จำเป็นต้องตามหา pack ที่เป็น 32 px พอดี

### A.2 ขนาดเป้าหมายต่อกลุ่ม (จากแผน §19.2)

หน่วยเป็น unit · สูง × กว้าง · ตัวเลข px คือค่าเทียบเท่าเมื่อใช้ PPU 32

| กลุ่ม | เป้า (unit) | เทียบเท่า px ที่ PPU 32 | รัศมี collider |
|-------|-------------|--------------------------|----------------|
| ผู้เล่น | 1.25 × 1.0 | 40 × 32 | 0.4 |
| NPC ผู้ใหญ่ / NPC ร้านค้า | 1.25 × 1.0 | 40 × 32 | 0.35 |
| อาแปะ | 1.35 × 1.1 | 43 × 35 | 0.4 |
| ฮีโร่ NPC ทั้ง 7 | 1.25 × 1.0 | 40 × 32 | 0.35 |
| ไก่ / แกะ / หมู / วัว | 0.5 / 0.9 / 0.9 / 1.4 | 16 / 29 / 29 / 45 | ไม่ solid |
| กวาง (ฤดูหนาว) | 1.45 | 46 | 0.5 |
| Slime → Phantom | 0.8 → 1.5 | 26 → 48 | 0.30 → 0.40 |
| บอสบุกเมือง | 2.5 – 3.2 | 80 – 102 | 0.9 – 1.2 |

> pack ตัวละครส่วนใหญ่เป็น 32×32 ซึ่งจะได้ตัวสูง 1.0 unit — เตี้ยกว่าแผน 0.25 unit **ไม่ผิด แต่ให้รู้ตัวว่าเลือกอะไร**

### A.3 สี่เรื่องที่ทำให้ art ที่ถูกต้องออกมาผิด

#### ① pivot ต้องอยู่ที่เท้า

แผน §19.1 เรียงลำดับการบังกันด้วยแกน Y ของ**จุดเท้า** asset store ส่วนใหญ่มาเป็น `pivot = Center`

**ไม่เปลี่ยนเป็น Bottom → ตัวละครบังกันผิด เดินหลังอาคารแล้วไม่ถูกบัง**

#### ② ต้องลบ localScale ของ placeholder ก่อน

โค้ดปัจจุบันขยายสี่เหลี่ยมสี placeholder ด้วย transform scale ซึ่ง**ขัดกับแผน §19.1 ที่กำหนดว่า scale ปกติ = 1**

| ไฟล์ | scale ปัจจุบัน |
|------|----------------|
| `Map/ShopInteriorNpcSpawner.cs:124` | 2.2 × 2.2 |
| `Map/CityIndoorRelationshipNpcBootstrap.cs:103` | 2.5 × 2.5 |
| `NPC/ZincraeNpcVisualFactory.cs:30` | 1.4 × 1.4 |
| `Map/CityIndoorShopDoorBootstrap.cs:152` | 2.2 × 1.8 |

**ใส่ art จริงโดยไม่ลบค่าพวกนี้ = ทุกอย่างใหญ่เกิน 2.2–2.5 เท่า**

#### ③ บาง collider คำนวณจากขนาดภาพ — เปลี่ยนภาพ = เปลี่ยนการชน

| ไฟล์ | เอาขนาดจาก |
|------|-------------|
| `Map/CityIndoorShopDoorSolidHost.cs:78` | `sr.sprite.bounds.size` |
| `World/WorldMovementBuildingBaseColliderBridge.cs:44` | `sr.sprite.bounds` |
| `Farm/LivestockPenHeroFootprintRules.cs:21` | `sr.bounds.size` |
| `UI/CraftingStationWorldMarkerRules.cs:26` | `renderer.bounds.size.x` |

**สลับ art แล้วการชนเปลี่ยนตามโดยไม่มีใครแตะโค้ด** → ต้องเทสการเดินชนใหม่ทุกครั้งหลังสลับ

#### ④ Import settings ของ pixel art

`Filter Mode = Point (no filter)` · `Compression = None` · `Max Size` ไม่ต่ำกว่าขนาดจริง

พลาดข้อนี้ = ภาพเบลอทั้งเกม

### A.4 PPU ที่ยังไม่ตรงแผน (ตรวจ 2026-11-29)

| ค่า | เป้า | ปัจจุบัน |
|-----|------|----------|
| `City/CommercialPadPlacedBuildingVisualRules.SpritePixelsPerUnit` | 32 | **32** ✅ |
| `UI/CraftingStationWorldMarkerRules.PixelsPerUnit` | 32 | **1** ❌ |
| `Utilities/UtilityBuildingPlacementVisualRules.SpritePixelsPerUnit` | 32 | **1** ❌ |

สองตัวหลังยังเป็น 1 ตามที่แผนเคยตั้ง VERIFY ไว้ — **ต้องตัดสินใจตอนใส่ art ว่า sprite ชุดนั้นเตรียมมาสำหรับ PPU เท่าไร**

### A.5 ลำดับที่แนะนำ

ทำ **ทีละกลุ่ม** ไม่ใช่ทีเดียวทั้งเกม (สอดคล้องกับกฎ 1 import = 1 commit ด้านบน)

1. **NPC ร้านค้า** ก่อน — เพี้ยนที่สุด (2.2 × 2.2 เทียบเป้า 1.25 × 1.0) และมีอาการเดินทะลุอยู่แล้ว ถ้ากลุ่มนี้ผ่าน แปลว่าท่าถูก
2. NPC กลุ่มอื่น · มอนสเตอร์ · สัตว์ ด้วยท่าเดียวกัน
3. อาคารและฉาก
4. **ผู้เล่นไว้ท้ายสุด** — collider ผูกกับระบบเดินและการชนทั้งเกม

### A.6 เช็กลิสต์หลังสลับ art (เพิ่มจากเช็กลิสต์หลักด้านบน)

- [ ] PPU ตรงกับจำนวน px ต่อช่องของ pack
- [ ] pivot = Bottom (ไม่ใช่ Center)
- [ ] ลบ `localScale` ของ placeholder ที่กลุ่มนั้นแล้ว
- [ ] Filter Mode = Point · Compression = None
- [ ] **เดินชนใหม่ทั้งหมดในฉากที่สลับ** (เพราะ collider บางตัวมาจากขนาดภาพ)
- [ ] ตัวละครยังถูกอาคารบังถูกต้องเมื่อเดินผ่านด้านหลัง
- [ ] ขนาดเทียบกันสมเหตุผล — NPC ไม่ใหญ่กว่าผู้เล่นผิดสัดส่วน

---

## Notes for Future Automation

- Consider a pre-merge script that blocks PRs when:
  - duplicate class names detected
  - import touches protected core files unexpectedly
  - validation checklist fields are missing
