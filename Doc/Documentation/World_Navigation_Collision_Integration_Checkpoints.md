# World Navigation & Collision — Integration Checkpoints

> **ความต้องการ (มิ้ว):** ฮีโร่ · NPC · มอนสเตอร์ **ห้ามเดินทะลุ** กัน · สิ่งกีดขวาง (วัตถุ · อาคาร · ร้าน · กำแพง · ต้นไม้ · หิน · น้ำ · ทะเล · บึง · ขอนไม้ · ผนัง · ก้อนอิฐ ฯลฯ)  
> **สะพาน:** เดินบนสะพานได้ · **ห้ามทะลุสะพานลงน้ำ/ทะเล**  
> **ไม่ใช่** scope ของ UI Polish [4] — ทำเป็น track แยก **§NC**

---

## สถานะปัจจุบันใน repo (audit 2026-05-26)

| Layer / tag | ใช้กับ §NC |
|-------------|-----------|
| **Ground** (layer 6) | กำแพงดันเจียน · ต้นไม้ grid — `DungeonFloorLayoutPhysics` |
| **Default** (0) | ผนัง interior (`ShopInteriorBoundaryVisuals`) · collider อาคาร bootstrap |
| **Water** (4) | ยังไม่ block การเดินเอง — §NC-D ใช้ `LakeBridgeWalkableRules` (rect ใต้ ForestRoot) |
| **Player** tag | ฮีโร่ |
| **Solid** · **Trigger** · **FloorDeco** · **Bridge** (Unity Tags) | §NC tag-based blocking + interact walkable |
| **Trigger** colliders | warp · ประตู · FishingSpot — `IsTrigger=true` |

| Scene | Collider ที่มี | §NC แก้ |
|-------|----------------|--------|
| **Main** | zone triggers · พื้น bootstrap | NC-A rules + Physics2D |
| **ForestZone** | ForestTrail · WaterZone · Lake gate | NC-A + WaterZone rect |
| **CityIndoor** | InteriorBoundary walls | NC-A + NC-C |
| **LakeZone** | SeaZone · สะพาน runtime | NC-A + NC-D |
| **Dungeon** | Ground layer walls | **ไม่แตะ** — clamp เดิม |

## สถานะก่อน NC (audit 2026-05-24)

| โซน / ตัว | มี collision ชัดเจน? | หมายเหตุ |
|-----------|------------------------|----------|
| **Dungeon** | ✅ บางส่วน | `DungeonEnemyWallCollisionClamp` + `DungeonFloorLayoutMovementClamp` (กำแพง/ต้นไม้ grid) |
| **ฮีโร่ (Main/Forest/City/Lake)** | ⚠️ พึ่ง Physics2D | `PlayerController` → `Rigidbody2D.MovePosition` — ขึ้นกับ collider ใน scene |
| **มอนสเตอร์นอกดันเจียน** | ⚠️ ไม่ครบ | `EnemyChaseAI` → `MovePosition` ไม่มี clamp แบบ dungeon |
| **NPC คนเดิน (CityIndoor)** | ❌ ไม่มี | `ShopNpcWander` → `transform.position` ใน bounds เท่านั้น |
| **Lake สะพาน** | ⚠️ เฉพาะ gameplay ตกปลา | `LakeFishFoodUseRules` / `LakeFishingBridgeCastRules` — **ไม่ใช่** block การเดิน |

### รูป 730 EditMode + 44 PlayMode ถือว่าผ่านข้อนี้ไหม?

**ยังไม่ถือว่าผ่าน §NC** — regression รวมยืนยันว่า **ระบบเดิมไม่แตก** แต่:

- `ZoneNavContextTests` (3) = เก็บตำแหน่ง warp ระหว่าง scene **ไม่ใช่** collision
- `DungeonEnemyWallCollisionRulesTests` = เฉพาะดันเจียน
- **ไม่มี** test ชื่อ collision/open-world/bridge/water block

**สรุป:** รูป = ✅ **Pre-Flight / baseline regression** ของ UI Polish [4] · ❌ **ไม่ใช่ sign-off §NC**

---

## กฎ implement

- ไฟล์ใหม่: `WorldMovementBlockingRules.cs`, `*MovementBlockingBridge.cs` ต่อ zone/actor
- แตะ `PlayerController` / `EnemyChaseAI` / `ShopNpcWander` เฉพาะ 1 จุด (เรียก bridge) — **ห้าม rewrite**
- ไม่แตะ frozen (`AGENTS.md`)
- EditMode rules tests → PlayMode manual ต่อโซน → **STOP**

---

## §NC-PF — Audit (~0.5 วัน)

| # | รายการ | สถานะ |
|---|--------|--------|
| NC-PF-1 | ตาราง layer/tag กีดขวางต่อ scene (Main · Forest · CityIndoor · Lake · Dungeon) | [x] 2026-05-26 |
| NC-PF-2 | รายการ collider ที่มีอยู่แล้วใน scene (tilemap / building / water) | [x] 2026-05-26 |
| NC-PF-3 | ยืนยัน baseline EditMode **771** · PlayMode **44** ก่อนแตะ NC | [x] มิ้ว 2026-05-26 |

**🛑 STOP §NC-PF** — code NC-A/B/C/D เข้า repo · รอ manual + EM regression มิ้ว

---

## §NC-A — ฮีโร่ (open world)

**ไฟล์ใหม่ (แผน):**
- `WorldMovementBlockingRules.cs` — raycast / overlap ก่อนเลื่อนตำแหน่ง
- `PlayerMovementBlockingBridge.cs` — hook จาก `PlayerController.FixedUpdate` (1 จุด)

| # | Manual | สถานะ |
|---|--------|--------|
| NC-A.1 | Main — ชนต้นไม้/กำแพง ไม่ทะลุ | [ ] |
| NC-A.2 | Forest — ชนขอบแมป ไม่ทะลุ | [ ] |
| NC-A.3 | CityIndoor — ชนอาคาร/ร้าน ไม่ทะลุ | [ ] |
| NC-A.4 | Lake — ยืนบนสะพานได้ · ขอบสะพานไม่หลุดลงน้ำ | [ ] |
| NC-A.5 | ชน NPC/มอนสเตอร์อื่น ไม่ทะลุซ้อน | [ ] |

**EditMode:** `WorldMovementBlockingRulesTests` · `LakeBridgeWalkableRulesTests` (overlap + สะพาน)

| Code | สถานะ |
|------|--------|
| `WorldMovementBlockingRules.cs` | [x] |
| `WorldMovementPlayAreaBoundsRules.cs` + perimeter/obstacle bootstrap | [x] |
| Fix v2: `Physics2D.SyncTransforms` + CircleCast + interior/house/shop bounds | [x] 2026-05-26 |
| Fix v3: Main 320×200 · AF001 pen fence · NPC solid colliders · warp walkable | [x] 2026-05-26 |
| Fix v4: actor root resolve · all-layer overlap · kinematic player · Fixed clamp | [x] 2026-05-26 |
| `PlayerMovementBlockingBridge.cs` + hook `PlayerController` | [x] |
| Manual NC-A.1–A.5 | [ ] มิ้ว re-test หลัง fix |

**🛑 STOP §NC-A** — รัน manual โซน open world ก่อน NC-B

---

## §NC-B — มอนสเตอร์

**ไฟล์ใหม่:** `EnemyMovementBlockingBridge.cs`  
**Touch (surgical):** `EnemyChaseAI` ก่อน `MovePosition` · reuse rules จาก §NC-A หรือ dungeon rules ใน dungeon scene

| # | Manual | สถานะ |
|---|--------|--------|
| NC-B.1 | Forest/Main มอนสเตอร์ไม่ทะลุกำแพง/ต้นไม้ | [ ] |
| NC-B.2 | มอนสเตอร์ไม่ทะลุฮีโร่ (หรือ push แยก) | [ ] |
| NC-B.3 | Dungeon ยังใช้ clamp เดิม — regression ผ่าน | [ ] |

| Code | สถานะ |
|------|--------|
| `EnemyMovementBlockingBridge.cs` + hook `EnemyChaseAI` (3 จุด) | [x] |
| Manual NC-B.1–B.3 | [ ] มิ้ว |

**🛑 STOP §NC-B**

---

## §NC-C — NPC (CityIndoor + โซนอื่นถ้ามี)

**ไฟล์ใหม่:** `NpcMovementBlockingBridge.cs`  
**Touch (surgical):** `ShopNpcWander.Update` ก่อนตั้ง `transform.position`

| # | Manual | สถานะ |
|---|--------|--------|
| NC-C.1 | คนเดิน CityIndoor ไม่ทะลุร้าน/อาคาร | [ ] |
| NC-C.2 | ไม่ทะลุฮีโร่ | [ ] |

| Code | สถานะ |
|------|--------|
| `NpcMovementBlockingBridge.cs` + hook `ShopNpcWander` | [x] |
| Manual NC-C.1–C.2 | [ ] มิ้ว |

**🛑 STOP §NC-C**

---

## §NC-D — สะพาน vs น้ำ (Lake)

**ไฟล์ใหม่:** `LakeBridgeWalkableRules.cs` (ขยายแนว `LakeFishFoodUseRules`)  
**Touch:** bridge movement validation — ไม่ rewrite `LakeZone` scene ทั้งก้อน

| # | Manual | สถานะ |
|---|--------|--------|
| NC-D.1 | เดินบน plank สะพานได้ครบ | [ ] |
| NC-D.2 | กดเดินทะลุขอบสะพาน → ไม่ลงน้ำ (ติดขอบ/ snap back) | [ ] |
| NC-D.3 | น้ำ/ทะเล/บึง — ห้ามเดินเข้า (ยกเว้นจุดที่ออกแบบไว้) | [ ] |

| Code | สถานะ |
|------|--------|
| `LakeBridgeWalkableRules.cs` | [x] |
| Manual NC-D.1–D.3 | [ ] มิ้ว |

**🛑 STOP §NC-D**

---

## §NC-TAG — Tag-based collision (scalable)

| STEP | รายการ | Code | Manual |
|------|--------|------|--------|
| 1 | Tags: Solid · Trigger · FloorDeco · Bridge | `ProjectSettings/TagManager.asset` | [x] |
| 2 | Collider ชิด Sprite (Solid) | — | [ ] Scene View มิ้ว |
| 3 | NPC + Monster → Solid | `WorldMovementTagApplyRules` + actor bridge | [ ] |
| 4 | อาคาร + สิ่งแวดล้อม → Solid | obstacle/perimeter bootstrap + tag pass | [ ] |
| 5 | ประตู/warp/dungeon/fish → Trigger | warp rules + `ApplyColliderPolicy` | [ ] |
| 6 | FloorDeco — ไม่ block | `IsFloorDeco` name/heuristic | [ ] |
| 7 | Bridge floor + BridgeRailing_* Solid | `LakeBridgeWalkableRules` + railing names | [ ] |
| 8 | Regression gate | `WorldMovementTagBlockingRulesTests` | [ ] EM ≥771 · PM 44 |

**ไฟล์ใหม่ (tag track):**
- `WorldMovementTagDefinitions.cs`
- `WorldMovementTagBlockingRules.cs` — `OverlapsSolid` / `SegmentHitsSolid`
- `WorldMovementTagApplyRules.cs` — assign จาก component ไม่ hardcode ชื่อ object
- `WorldMovementTagColliderBootstrap.cs` — หลัง collider bootstrap
- `WorldMovementPlayerPhysicsTagRules.cs` — Dynamic + Continuous + interpolate
- `WorldMovementPlayerColliderShapeBridge.cs` — CircleCollider2D บนฮีโร่

**Wire-up (surgical):**
- `WorldMovementBlockingRules.WouldBlockPosition` → tag `Solid` only
- `WorldMovementColliderBootstrap` → tag pass + player circle + physics
- `WorldMovementActorColliderBridge` → tag NPC/monster Solid

**🛑 STOP ทุก STEP** — Play Mode verify ก่อนถัดไป

---

## §NC-E — Regression & OFFICIAL CLOSE

| # | รายการ | สถานะ |
|---|--------|--------|
| NC-E.1 | EditMode ชุด `WorldMovement*` + baseline **730+** | [ ] |
| NC-E.2 | PlayMode **44** ไม่แตก | [ ] |
| NC-E.3 | Manual NC-A.1–D.3 ครบ | [ ] |

**🏁 §NC OFFICIAL CLOSE** — รอ sign-off miu

---

## ตำแหน่งในแผนรวม (มิ้ว — 2026-05-24)

**แนะนำ:** ใส่ใน [`UI_Polish_Implementation_Plan_v1_0.md`](UI_Polish_Onboarding_Dialog_Design_v3_2/UI_Polish_Implementation_Plan_v1_0.md) เป็น **Phase NC** — **หลัง Phase 1 · ก่อน Phase 2**

```
PF ✅ → P1 (pickup/hint/error) → NC (collision) → P2 (onboarding) → P3…P6
```

| ถ้าข้าม NC ไปก่อน P2 | ความเสี่ยง |
|---------------------|------------|
| Coach mark สอนเดิน | ยังทะลุกำแพง/น้ำ ระหว่าง OB |

**ทางเลือกเร่ง:** ทำ **NC-A + NC-D** (ฮีโร่+สะพาน) ก่อน OB1 · ค่อย NC-B/C หลัง P2

---

## ลำดับเทียบ UI Polish [4]

```
[4] UI Polish
    PF ✅ → P1 → NC → P2 → P3 → P4 → P5 → P6
```

Checkpoint แยก: ไฟล์นี้ · แผนรวม: `UI_Polish_Implementation_Plan_v1_0.md` § Phase NC

---

*อัปเดต: 2026-05-26 — Tag-based blocking wired; manual STEPS 2–7 + NC-E รอมิ้ว Play Mode*
