# 🏚️ Phase — Dungeon Integration Checkpoints
> Branch: `pr-1` · เริ่ม: 2026-05-20 · ปิดเฟส: 2026-05-21 · **Phase 1 Lake §L1–§L10 OFFICIAL CLOSE** · **Phase Dungeon §Dg1–§Dg13 OFFICIAL CLOSE**
>
> Design: `Doc/Documentation/Lakezone and Dungeon/SYSTEM_Dungeon.md` · Overview: `MASTER_Overview.md`
>
> **§Dg1 OFFICIAL CLOSE (มิ้ว 2026-05-20):** `DungeonFloorMonsterLayoutRulesTests` **9/9** · EditMode **318/318** · PlayMode **44/44**
>
> **§Dg2 OFFICIAL CLOSE (มิ้ว 2026-05-21):** แมปเปิด · มอนกระจาย · วาร์ปย้ายทุกชั้น · น้ำตาล↑→โผล่น้ำเงินชั้นใหม่ · น้ำเงิน↓→น้ำเงินชั้นล่าง
>
> **§Dg3 OFFICIAL CLOSE (มิ้ว 2026-05-21):** เข้า Dungeon · spawn ตาม CSV · ออกกลับ Forest · Dg3.1–Dg3.5 ผ่าน · **342/342** · **44/44**
>
> **§Dg4 OFFICIAL CLOSE (มิ้ว 2026-05-21):** กลางคืน ATK · Blood Moon drop · กลางวัน baseline · Dg4.3 N/A (ไม่มี UI ในเกม) · **342/342** · **44/44**
>
> **§Dg5 CANCELLED (มิ้ว 2026-05-21):** ไม่มีโบนัสทองเคลียร์ชั้น · ดรอปจากมอนตามชนิด/ชั้น + สรุปรายวัน · `DungeonFloorClearRewardPolicy`
>
> **§Dg6 OFFICIAL CLOSE (มิ้ว 2026-05-21):** Exit · ชั้น 10 ออกอัตโนมัติ · กลับ Forest ตำแหน่งเดิม · Dg6.1–Dg6.3 ผ่าน
>
> **§Dg7 OFFICIAL CLOSE (มิ้ว 2026-05-21):** EditMode **344/344** · PlayMode **44/44** · smoke ผ่าน · Dg7.4b ผ่าน
>
> **§Dg8 OFFICIAL CLOSE (มิ้ว 2026-05-21):** FloorData_01–10 · ASCII layouts · hazard ชั้น 6 · manual Dg8.2–Dg8.6 ผ่าน
>
> **§Dg9 OFFICIAL CLOSE (มิ้ว 2026-05-21):** มอนชนกำแพง · HP 130 / Stamina 125 · manual Dg9.2–Dg9.4 ผ่าน
>
> **§Dg10 OFFICIAL CLOSE (มิ้ว 2026-05-21):** หลัง warp โผล่หน้า ^/v · manual Dg10.1–Dg10.4 ผ่าน
>
> **§Dg11 OFFICIAL CLOSE (มิ้ว 2026-05-21):** ชั้น 5+ เดินได้ · hub · manual Dg11.2–Dg11.4 ผ่าน
>
> **§Dg12 OFFICIAL CLOSE (มิ้ว 2026-05-21):** ทาง 2 ช่อง · spawn ไม่ติดห้องปิด · manual Dg12.2–Dg12.4 ผ่าน
>
> **§Dg13 OFFICIAL CLOSE (มิ้ว 2026-05-21):** ชั้น 4/6–10 เดินลื่น · ปิด grid snap · พื้น trap/hazard · manual Dg13.1–Dg13.8 ผ่าน
>
> **§Dg14 OFFICIAL CLOSE (มิ้ว 2026-05-24):** ดรอปตามชั้น · ล้างเมื่อขึ้น/ลงชั้น · EditMode **677** · PlayMode **44**
>
> ## Phase Dungeon — OFFICIAL CLOSE (มิ้ว 2026-05-21)
>
> **Post–P3 re-verify OFFICIAL CLOSE (มิ้ว 2026-05-22):** สีเทา F1 → Forest · สีน้ำตาล = ขึ้น — `POST_PHASE3_Parallel_Integration_Checkpoints.md` Track B
>
> **§Dg1–§Dg4 · §Dg6–§Dg7 · §Dg8–§Dg13** ปิดครบ · **§Dg5 CANCELLED** · **EditMode 391/391** · **PlayMode 44/44**

---

## กฎ

- แก้โค้ดเฉพาะจุดที่ checkpoint ล้ม — **ห้าม rewrite ทั้งไฟล์**
- **ห้ามแตะ frozen:** `GameBootstrapper`, `SaveSystem`, `LedgerSystem`, `InventorySystem`, `MarketSystem`, `HeroRosterSystem`
- ระบบใหม่ → **ไฟล์ใหม่** · `DungeonSystem` / `MonsterSpawner` แตะเฉพาะเมื่อ checkpoint ระบุ
- test ทีละระบบ → verify runtime → **STOP**

---

## สรุปความคืบหน้า

| § | ระบบ | EditMode | Manual | สถานะ |
|---|------|----------|--------|--------|
| §Dg1 | มอนสเตอร์ต่างกันทุกชั้น (CSV + rules) | [x] | [x] | **OFFICIAL CLOSE** (มิ้ว · **318/318** · **44/44**) |
| §Dg2 | บันได/warp ขึ้น-ลงชั้น · แมปเปิด · วาร์ปย้ายทุกชั้น | [x] | [x] | **OFFICIAL CLOSE** (มิ้ว · **340/340** · **44/44**) |
| §Dg3 | เข้า Dungeon scene + spawn จริง | [x] | [x] | **OFFICIAL CLOSE** (มิ้ว · **342/342** · **44/44**) |
| §Dg4 | Day/Night combat ในดันเจียน | [x] | [x] | **OFFICIAL CLOSE** (มิ้ว · Dg4.3 N/A) |
| §Dg5 | โบนัสทองเคลียร์ชั้น | — | — | **CANCELLED** (มิ้ว · กลัวเงินเฟ้อ · ดรอปมอนอย่างเดียว) |
| §Dg6 | ออกดันเจียน → กลับ Forest/Main | [x] | [x] | **OFFICIAL CLOSE** (มิ้ว · Dg6.1–Dg6.3) |
| §Dg7 | Regression | [x] | [x] | **OFFICIAL CLOSE** (มิ้ว · **391/391** · **44/44**) |
| §Dg8 | Floor layouts (FloorData + ASCII 1–10) | [x] | [x] | **OFFICIAL CLOSE** (มิ้ว · Dg8.2–Dg8.6) |
| §Dg9 | มอนชนกำแพง + Hero HP/Stamina | [x] | [x] | **OFFICIAL CLOSE** (มิ้ว · Dg9.2–Dg9.4) |
| §Dg10 | Warp spawn หน้า ^/v ทุกชั้น | [x] | [x] | **OFFICIAL CLOSE** (มิ้ว · Dg10.1–Dg10.4) |
| §Dg11 | Movement layout walk + safe spawn | [x] | [x] | **OFFICIAL CLOSE** (มิ้ว · ชั้น 5+) |
| §Dg12 | Connectivity 2-wide + room exits | [x] | [x] | **OFFICIAL CLOSE** (มิ้ว · Dg12.2–Dg12.4) |
| §Dg13 | เดินลื่นทุกชั้น · obstacle ชัด | [x] | [x] | **OFFICIAL CLOSE** (มิ้ว · ชั้น 4/6–10) |

---

## §Dg1 — Per-floor monster layout (Plan B)

**Scope:** แต่ละชั้นมีมอนสเตอร์ต่างกันตาม `SYSTEM_Dungeon.md` · ข้อมูลใน `Assets/Resources/Data/DungeonFloors.csv` · ไม่แก้ `DungeonSystem.cs`

**ไฟล์ใหม่:**
- `DungeonFloorMonsterLayoutRules.cs`
- `DungeonFloorMonsterLayoutRulesTests.cs`

**Fixture:** `DungeonFloorMonsterLayoutRulesTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| Dg1.1 | ชั้น 1 = MS001 Slime เท่านั้น | `Floor1_OnlySlime` | — |
| Dg1.2 | ชั้น 2 = Goblin + Slime | `Floor2_GoblinAndSlime` | — |
| Dg1.3 | ชั้น 3–8 ตามตาราง design (primary + secondary) | `Floor3_Through_Floor8_*` | — |
| Dg1.4 | ชั้น 9–10 Phantom (Plan A) | `Floor9_And_Floor10_*` | — |
| Dg1.5 | `DungeonFloors.csv` ตรงกับ rules ทุกชั้น | `CsvRows_MatchRules_AllFloors` | — |
| Dg1.6 | Play Dungeon — มอนต่างชั้นเมื่อขึ้นบันได | — | ชั้น 1→2→3 สังเกต prefab/สีมอน (หลัง §Dg2) |

**Unity filter:** `DungeonFloorMonsterLayoutRulesTests`

**STOP §Dg1 — OFFICIAL CLOSE (มิ้ว 2026-05-20):** **9/9** · **318/318** · **44/44**

---

## §Dg2 — Stairs ascend (in-dungeon floor warp)

**Scope:** เข้า Dungeon ที่ชั้น 1 · กวาดมอนหมด → บันได **E** ขึ้นชั้นถัดไป · ชั้น 10 กวาดหมดแล้วผู้เล่นออกเองที่ประตู (owner 2026-12-23 · เดิมออกอัตโนมัติ) · **ไม่**มี UI เลือกชั้นก่อนเข้า

**ไฟล์ใหม่:** `DungeonFloorAscendRules` · `DungeonFloorAscendAuthority` · `DungeonFloorStairsInteractable` · `DungeonFloorStairsBootstrap` · `DungeonFloorStairsLayoutRules` · tests

**แตะเฉพาะจุด:** `DungeonSystem` — `PrepareDungeonEntry` · `CompleteFloorClear` · `RefreshSpawnForCurrentFloor`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| Dg2.1 | ชั้นถัดไป = current+1 · ชั้น 10 = max | `DungeonFloorAscendRulesTests` | — |
| Dg2.2 | **E** บันไดได้โดยไม่ต้องกวาดมอนหมด (ชั้น 1–9) | `DungeonFloorAscendRulesTests` | ไปบันไดปลายทาง → **E** ทันที |
| Dg2.3 | **E** บันได → ชั้น 2 · มอนใหม่ · ทางซิกแซกต่างชั้น | `DungeonFloorPathLayoutRulesTests` | มอนต่างชั้น · ทางเดินต่าง |
| Dg2.4 | วนขึ้นจนชั้น 10 กวาดหมด → **E** ที่ประตูออก | — | กลับ Forest/Main |
| Dg2.5 | แมปเปิด · มอนกระจายทั่วแผนที่ | `DungeonArenaOpenLayoutRulesTests` | มอนไม่กองกลาง · เดินทั่วพื้นได้ |
| Dg2.6 | วาร์ปน้ำตาล/น้ำเงิน **คนละจุดทุกชั้น** (หาเอง) | `DungeonFloorWarpPlacementRulesTests` | ชั้น 2≠1 · ลงชั้น≠เดิม |
| Dg2.7 | Popup **Dungeon Floor X / 10** | — | มุมบนกลางจอ |
| Dg2.8 | ขึ้นชั้น (น้ำตาล) → โผล่**หน้าน้ำเงิน**ชั้นใหม่ · เดินหาน้ำตาลเอง | `DungeonFloorWarpPlayerPlacementBridgeTests` | น้ำตาล↑→น้ำเงิน · ลงชั้น→น้ำเงิน |
| Dg2.9 | แมปเปิด · มอนกระจาย | `DungeonArenaOpenLayoutRulesTests` | ไม่ซิกแซก |

**Unity filter:** `DungeonFloorAscendRulesTests` · `DungeonFloorWarpPlacementRulesTests` · `DungeonArenaOpenLayoutRulesTests`

**STOP §Dg2 — OFFICIAL CLOSE (มิ้ว 2026-05-21):** manual Dg2.2–Dg2.9 ผ่าน · EditMode **340/340** · PlayMode **44/44**

---

## บันทึกการรัน

| วันที่ | Branch | § | EditMode | Manual | ผู้ทดสอบ |
|--------|--------|---|----------|--------|----------|
| 2026-05-20 | `pr-1` | §Dg1 | **9/9** (318 total) | **44/44** | มิ้ว |
| 2026-05-20 | `pr-1` | §Dg2 | **6/6** (324 total) | — | agent |
| 2026-05-21 | `pr-1` | §Dg2 | **342/342** | **44/44** · Dg2.2–Dg2.9 | มิ้ว |
| 2026-05-21 | `pr-1` | §Dg3 | **342/342** | **44/44** · Dg3.1–Dg3.5 · Dg2.8 warp ใหม่ | มิ้ว |
| 2026-05-21 | `pr-1` | §Dg4 | **2/2** + **342/342** | Dg4.1–Dg4.2 · Dg4.4 · Dg4.3 N/A | มิ้ว |
| 2026-05-21 | `pr-1` | §Dg5 | — | **CANCELLED** — ไม่มีโบนัสเคลียร์ชั้น | มิ้ว |
| 2026-05-21 | `pr-1` | §Dg6 | — | Dg6.1–Dg6.3 ผ่าน | มิ้ว |
| 2026-05-21 | `pr-1` | §Dg7 | **344/344** | **44/44** · Dg7.1–Dg7.6 · Dg7.4b | มิ้ว |
| 2026-05-21 | `pr-1` | **Phase Dungeon** | **344/344** | **44/44** | มิ้ว |
| 2026-05-21 | `pr-1` | §Dg8 | layout **10/10** | Dg8.2–Dg8.6 ผ่าน | มิ้ว |
| 2026-05-21 | `pr-1` | §Dg9–§Dg12 | enemy wall + warp + walk + connectivity | manual ผ่าน | มิ้ว |
| 2026-05-21 | `pr-1` | §Dg13 | `DungeonFloorLayout` **28/28** | ชั้น 4/6–10 เดินลื่น · ผ่านทั้งหมด | มิ้ว |
| 2026-05-21 | `pr-1` | **Phase Dungeon (final)** | **391/391** | **44/44** · §Dg8–§Dg13 ปิด | มิ้ว |

---

## §Dg3 — Dungeon scene entry + live spawn

**Scope:** เข้า scene `Dungeon` จาก Forest/Main · มอน spawn ตาม CSV ชั้นปัจจุบัน · จำนวนมอนตรงแผน · ออกดันเจียนกลับจุดเดิม

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| Dg3.1 | `DungeonGate` E → โหลด Dungeon · เริ่ม Floor 1 | — | เข้าได้จาก Forest |
| Dg3.2 | มอนชั้น 1 ตรง CSV (Slime) | `DungeonFloorMonsterLayoutRulesTests` | เห็นมอนถูกชนิด |
| Dg3.3 | ขึ้นชั้น → มอนเปลี่ยนตามชั้น | `DungeonFloorMonsterLayoutRulesTests` | ชั้น 2 Goblin+Slime ฯลฯ |
| Dg3.4 | Console ไม่มี `spawn count mismatch` | — | grid จำนวน = CSV (แก้ reorder + planned count) |
| Dg3.5 | ออกดันเจียน → กลับ Forest ตำแหน่งเดิม | — | ปุ่ม Exit / ชั้น 10 |

**STOP §Dg3 — OFFICIAL CLOSE (มิ้ว 2026-05-21):** Dg3.1–Dg3.5 ผ่าน · spawn grid = CSV · EditMode **342/342** · PlayMode **44/44**

---

## §Dg4 — Day/Night combat ในดันเจียน (ถัดไป)

**Scope:** มอนดันเจียนได้รับ multiplier จาก `DayNightSystem` + `NightEventSystem` (Blood Moon) · แตะ `DungeonSystem` แล้ว (spawn ATK · drop rate) — **ไม่ rewrite**

**ไฟล์ที่มีแล้ว:** `DungeonDayNightCombatAuthority` · `DungeonDayNightCombatMultiplier` · `DungeonDayNightCombatMultiplierTests`

**อ้างอิง design:** `SYSTEM_Dungeon.md` §7 · กลางคืน ATK ×1.2 · เที่ยงคืน ×1.4 · Blood Moon drop ×1.5

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| Dg4.1 | กลางคืน (22:00+) ATK scale ≥ 1.2 | `GetCombinedAttackScale_AtMidnight_IncludesDayNight` | มอนดันเจียนตีแรงขึ้นตอนกลางคืน |
| Dg4.2 | Blood Moon drop ×1.5 | `GetCombinedDropRateScale_BloodMoon_IsBoosted` | Force/รอ Blood Moon · drop ดีขึ้น |
| Dg4.3 | UI night / Blood Moon ในดันเจียน | — | **N/A** (ยังไม่มีในเกม — ไม่บล็อกปิด §) |
| Dg4.4 | เข้า Dungeon กลางวัน — multiplier = 1.0 (baseline) | — | มอนไม่บัฟกลางวัน |

**Unity filter:** `DungeonDayNightCombatMultiplierTests`

**STOP §Dg4 — OFFICIAL CLOSE (มิ้ว 2026-05-21):** Dg4.1–Dg4.2 · Dg4.4 ผ่าน · Dg4.3 N/A · EditMode **2/2** · **342/342** · **44/44**

---

## §Dg5 — Floor clear bonus gold (ยกเลิก)

**การตัดสินใจ (มิ้ว 2026-05-21):** ไม่ทำโบนัสทองเมื่อเคลียร์ชั้นทั้งหมด — แต่ละชั้นมีมอนต่างชนิด + ดรอปต่างกันอยู่แล้ว · กลัวเงินเฟ้อ

**เศรษฐกิจดันเจียนที่ใช้จริง:**
- ฆ่ามอน → ดรอปไอเทมตามตาราง · กด **E** เก็บ
- สรุปผลรายวัน (ระบบเดิม) — ไม่เพิ่ม `DungeonClear` income

**โค้ด:** `DungeonFloorClearRewardPolicy` (`GrantsGoldOnFloorClear = false`) · `DungeonSystem` ข้าม `RecordIncome("DungeonClear", …)`

**คอลัมน์ `clear_reward_gold` ใน CSV** — เก็บไว้สำหรับอ้างอิง/อนาคต ไม่จ่าย runtime

| # | Checkpoint | สถานะ |
|---|------------|--------|
| Dg5.x | โบนัสเคลียร์ชั้น | **CANCELLED** |
| — | ดรอปมอนปกติ | อยู่แล้ว (§Dg3 · `TryGrantItemDropsForMonster`) |

**Unity filter:** `DungeonFloorClearRewardPolicyTests`

**STOP §Dg5 — CANCELLED (มิ้ว 2026-05-21)**

---

## §Dg6 — Exit dungeon → Forest/Main

**Scope:** ปุ่ม Exit · ชั้น 10 เคลียร์แล้วกด **E** ที่ประตู → โหลดกลับ Forest ตำแหน่งเดิม (`DungeonNavContext`)

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| Dg6.1 | ปุ่ม **Exit Dungeon** มุมขวาบน | — | กลับ Forest ทันที |
| Dg6.2 | ชั้น 10 เคลียร์มอนหมด → อยู่ต่อเพื่อเก็บของและเปิดหีบ แล้วออกเองที่ประตู (owner 2026-12-23 เปลี่ยนจากออกอัตโนมัติ) | `ClearingAFloor_OpensTheWayOn_OnTheLastFloorToo` · PlayMode `DungeonScene_FloorsSevenThroughTen` | ทับ Dg3.5 |
| Dg6.3 | ตำแหน่งกลับ = จุดก่อนเข้า | — | ไม่หลุดแมป |

**STOP §Dg6 — OFFICIAL CLOSE (มิ้ว 2026-05-21):** Dg6.1–Dg6.3 ผ่าน

---

## §Dg8 — Floor layouts (FloorData + ASCII grids)

**Scope:** `FloorData_01–10` · ผัง `DUNGEON_FloorLayouts.md` · ชั้น 9–10 เปิดใช้ผังแล้วตั้งแต่ 2026-12-23 (เดิมปิดเมื่อไม่มี `PLAN_A`)

**ไฟล์ใหม่:** `FloorData` · `DungeonFloorAsciiLayoutRules` · `DungeonFloorLayoutBootstrap` · `DungeonFloorLayoutRulesTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| Dg8.1 | FloorData_01–10 โหลดได้ | `FloorDataCatalog` test | asset ใน Resources |
| Dg8.2 | ชั้น 1 — P spawn · กำแพง · chest 1 | `DungeonFloorLayoutRulesTests` | **ผ่าน (มิ้ว)** |
| Dg8.3 | ชั้น 2–5 — ผังต่าง · SpawnZone · BossDoor | `DungeonFloorLayoutRulesTests` | **ผ่าน (มิ้ว)** |
| Dg8.4 | ชั้น 6 — Hazard ลด HP | hazard cell test | **ผ่าน (มิ้ว)** |
| Dg8.5 | ชั้น 7–8 — ห้องลับ · ต้นไม้ | layout tests | **ผ่าน (มิ้ว)** |
| Dg8.6 | ชั้น 9–10 PlanA disabled | `Floor9_And_10_PlanA_*` | **ผ่าน (มิ้ว)** |

**Unity filter:** `DungeonFloorLayoutRulesTests`

**STOP §Dg8 — OFFICIAL CLOSE (มิ้ว 2026-05-21):** EditMode 10/10 · manual Dg8.2–Dg8.6 ผ่าน

---

## §Dg9 — Enemy wall collision + Hero vitals

**Scope:** มอนเดินไม่ทะลุกำแพง/ต้นไม้/ประตูบอส(ล็อก) · HP/Stamina ฮีโร่สูงขึ้นเล็กน้อย

**ไฟล์ใหม่:** `DungeonEnemyWallCollisionRules` · `DungeonEnemyWallCollisionClamp` · `DungeonEnemySpawnPhysicsBridge` · `HeroVitalsBalanceRules` · `PlayerStatsVitalsBoostBridge`

**แตะเฉพาะจุด:** `MonsterSpawner.EnsureChaseAiForSpawnedEnemy` · `DungeonArenaLayoutBootstrap.EnsureBoundaryWalls` · `PlayerStats.ApplyBaseVitals`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| Dg9.1 | Overlap ตรวจ Ground wall | `DungeonEnemyWallCollisionRulesTests` | — |
| Dg9.2 | Spawn มอนได้ solid collider + clamp | — | มอนชนผนัง ไม่ทะลุ |
| Dg9.3 | ชั้น 8 ต้นไม้ — มอนอ้อมได้ | — | ไล่มอนรอบ `TreeObstacle` |
| Dg9.4 | HP 130 / Stamina 125 | `HeroVitalsBalanceRulesTests` | HUD แสดงค่าใหม่ |
| Dg9.5 | Regression ดันเจียน | `DungeonFloor*` filter | Play ผ่าน |

**Unity filter:** `DungeonEnemyWallCollisionRulesTests` · `HeroVitalsBalanceRulesTests`

**STOP §Dg9 — OFFICIAL CLOSE (มิ้ว 2026-05-21):** Dg9.2–Dg9.4 ผ่าน · มอนชนกำแพง · HP 130 / Stamina 125

---

## §Dg10 — Hero stand in front of warp after floor change

**Scope:** หลังขึ้น/ลงชั้น (E ที่วาร์ป) ฮีโร่อยู่**หน้าประตู**ตามผัง ASCII (^ / v) ทุกชั้น

**ไฟล์ใหม่:** `DungeonFloorLayoutWarpPlayerPlacementRules`

**แตะเฉพาะจุด:** `DungeonFloorAscendPlayerPlacementRules` · `DungeonFloorWarpPlayerPlacementBridge` · `DungeonArenaLayoutBootstrap.TeleportPlayerToSpawn`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| Dg10.1 | ขึ้นชั้น → stand ใกล้ ^ (escape) | `DungeonFloorLayoutWarpPlayerPlacementRulesTests` | ขึ้น 1→2→3 โผล่หน้าวาร์ปน้ำเงิน |
| Dg10.2 | ลงชั้น → stand ใกล้ v (stair) | layout placement tests | ลงชั้น โผล่หน้าวาร์ปน้ำตาล |
| Dg10.3 | เข้า Dungeon ชั้น 1 → หน้า ^ | — | ไม่หลุดมุม arena เก่า |
| Dg10.4 | ทุกชั้น 1–8 ตำแหน่งต่างกัน | `AscendStand_DiffersPerFloor` | วนชั้นไม่ซ้ำจุด |

**Unity filter:** `DungeonFloorLayoutWarpPlayerPlacementRulesTests` · `DungeonFloorWarpPlayerPlacementBridgeTests`

**STOP §Dg10 — OFFICIAL CLOSE (มิ้ว 2026-05-21):** Dg10.1–Dg10.4 ผ่าน

---

## §Dg11 — Floor 5+ movement stuck (layout walk + safe spawn)

**Scope:** แก้เดินไม่ได้หลังขึ้นชั้น (โดยเฉพาะชั้น 5) — ยกเลิก zigzag clamp · ใช้ ASCII walkable · spawn ไม่ทับกำแพง

**ไฟล์ใหม่:** `DungeonFloorLayoutWalkableRules` · `DungeonFloorLayoutMovementClamp` · `DungeonFloorLayoutMovementClampBridge` · `DungeonFloorLayoutPlayerSpawnSafetyBridge`

**แตะเฉพาะจุด:** `DungeonArenaLayoutBootstrap` · `DungeonFloorWarpPlayerPlacementBridge` · `DungeonFloorLayoutWarpPlayerPlacementRules`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| Dg11.1 | ชั้น 5 open tile walkable | `DungeonFloorLayoutWalkableRulesTests` | — |
| Dg11.2 | Spawn ไม่ติดมุม ^ | `Floor5_ClearestStand_*` | ขึ้นชั้น 5 **เดินได้** |
| Dg11.3 | เดินในห้องกลาง hub ได้ | — | WASD ทั่วพื้น `.` |
| Dg11.4 | ไม่ทะลุกำแพง `#` | — | ชนผนังเหมือนเดิม |

**Unity filter:** `DungeonFloorLayoutWalkableRulesTests`

**STOP §Dg11 — OFFICIAL CLOSE (มิ้ว 2026-05-21):** Dg11.2–Dg11.4 ผ่าน (ชั้น 5+)

---

## §Dg12 — Layout connectivity (2-wide paths + room exits)

**Scope:** แก้ช่อง 1 ช่องเดินไม่ได้ · ห้องปิดมอนออกมาตีไม่ได้ — ขยายทาง + เชื่อมห้อง spawn ทุกชั้น 1–10

**ไฟล์ใหม่:** `DungeonFloorLayoutGridConnectivityFixRules`

**แตะเฉพาะจุด:** `DungeonFloorAsciiLayoutRules.TryGetGrid` (ใช้ fixed grid cache)

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| Dg12.1 | ทุกชั้นหลัง fix = 1 component | `AllFloors_AfterFix_SingleConnectedComponent` | — |
| Dg12.2 | ไม่มี choke 1 ช่อง | `AllFloors_AfterFix_NoOneTileBottleneck` | เดินทางแคบได้ |
| Dg12.3 | spawn ไม่ติดห้องปิด | `AllFloors_AfterFix_SpawnRegionsReachMain` | มอนจากห้องซ้าย/ขวาออกมาตีได้ |
| Dg12.4 | ชั้น 5 hub | — | เดินเข้าห้อง T / กลางแมปได้ |

**Unity filter:** `DungeonFloorLayoutGridConnectivityFixRulesTests`

**STOP §Dg12 — OFFICIAL CLOSE (มิ้ว 2026-05-21):** Dg12.2–Dg12.4 ผ่าน

---

## §Dg13 — Floor 4 bounce + obstacle visibility (all floors)

**Scope:** แก้เด้งกลับชั้น 4/6–10 — **ปิด grid snap ระหว่างเดิน** (physics อย่างเดียว) · ลงพื้นใต้ trap/hazard/S · กำแพงเห็นชัด

**ไฟล์ใหม่:** `DungeonFloorLayoutWalkableToleranceRules` · `DungeonFloorLayoutObstacleVisualRules` · `DungeonFloorLayoutMovementClampPolicyRules` · `DungeonFloorLayoutPassableFloorPaintRules`

**แตะเฉพาะจุด:** `DungeonFloorLayoutMovementClampBridge` · `DungeonFloorLayoutWalkableRules` · `DungeonFloorLayoutBootstrap`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| Dg13.1 | ชั้น 4 trap `!` = walkable (ไม่เด้ง) | `Floor4_TrapTile_CanOccupy` | ชั้น 4 **เดินได้** ทั่วทางเปิด |
| Dg13.2 | ทางเปิด corridor ไม่ snap กลับ | `Floor4_OpenCorridor_CanOccupy` · `AllFloors_OpenFloorNearWall_DoesNotRequireSnap` | WASD ไม่เด้งบนพื้น `.` |
| Dg13.3 | กำแพง `#` / ต้น `T` ยังบล็อก | `Floor4_WallTile_CannotOccupy` | ชนผนัง/ต้นไม้ตาม logic |
| Dg13.4 | ทุกชั้น trap walkable | `AllFloors_TrapCells_AreWalkableInRules` | กับดักเห็นสีส้มชัด |
| Dg13.5 | กำแพงมืด / พื้นน้ำตาล contrast | — | แยกพื้นกับ `#` ชัด |
| Dg13.6 | ชั้น 1–10 พื้นว่างเดินได้ | — | วันชั้น ไม่ติด ghost wall |
| Dg13.7 | ชั้น 4/6/7/8/9/10 ไม่ snap กลางทาง | `RuntimePolicy_NeverSnapsOnProblemFloors` | เดินลื่น ไม่เด้งจุดเดิม |
| Dg13.8 | trap/hazard มีพื้นน้ำตาลใต้ | `DungeonFloorLayoutPassableFloorPaintRulesTests` | เห็นพื้นเดินชัด |

**Unity filter:** `DungeonFloorLayoutWalkableToleranceRulesTests` · `DungeonFloorLayoutWalkableRulesTests` · `DungeonFloorLayoutPassableFloorPaintRulesTests`

**EditMode (filter `DungeonFloorLayout`):** **28/28** passed (2026-05-21, snap off)

**STOP §Dg13 — OFFICIAL CLOSE (มิ้ว 2026-05-21):** Dg13.1–Dg13.8 ผ่าน · EditMode `DungeonFloorLayout` **28/28** · Run All **391/391** · **44/44**

---

## §Dg7 — Regression

**Scope:** ยืนยันดันเจียน + ระบบเดิมไม่พังหลัง §Dg1–§Dg13

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| Dg7.1 | Run All EditMode | — | **391/391** |
| Dg7.2 | Run All PlayMode | — | **44/44** |
| Dg7.3 | Dungeon test filter รวม | ดูด้านล่าง | — |
| Dg7.4 | Smoke Forest → Dungeon → Exit | — | ผ่าน |
| Dg7.4b | ขึ้นชั้นน้ำตาล → โผล่น้ำเงินชั้นใหม่ | `DungeonFloorWarpPlayerPlacementBridgeTests` | ผ่าน |
| Dg7.5 | Smoke Lake + Farm + Save | — | ผ่าน |
| Dg7.6 | ไม่มีโบนัสทองเคลียร์ชั้น (§Dg5) | `DungeonFloorClearRewardPolicyTests` | ผ่าน |

**Unity filter (dungeon):** `DungeonFloorMonsterLayoutRulesTests|DungeonFloorAscendRulesTests|DungeonFloorWarpRulesTests|DungeonFloorWarpPlacementRulesTests|DungeonFloorWarpPlayerPlacementBridgeTests|DungeonArenaOpenLayoutRulesTests|DungeonArenaLayoutRulesTests|DungeonDayNightCombatMultiplierTests|DungeonFloorClearRewardPolicyTests|DungeonSystemTests|DungeonFloorLayoutRulesTests|DungeonFloorLayoutGridConnectivityFixRulesTests|DungeonFloorLayoutWalkableToleranceRulesTests|DungeonEnemyWallCollisionRulesTests|HeroVitalsBalanceRulesTests`

**STOP §Dg7 — OFFICIAL CLOSE (มิ้ว 2026-05-21)**

---

## สรุปเฟส Dungeon (อ้างอิง)

| หัวข้อ | สถานะ |
|--------|--------|
| มอนต่างชั้น (CSV) | §Dg1 **CLOSE** |
| แมปเปิด · วาร์ป · ขึ้น/ลงชั้น | §Dg2 **CLOSE** |
| เข้า/ spawn / ออก | §Dg3 **CLOSE** |
| Day/Night combat | §Dg4 **CLOSE** |
| โบนัสทองเคลียร์ชั้น | **ยกเลิก** §Dg5 |
| ออกดันเจียน | §Dg6 **CLOSE** |
| Regression | §Dg7 **CLOSE** |
| Floor layouts 1–10 | §Dg8 **CLOSE** |
| มอนชนกำแพง · Hero vitals | §Dg9 **CLOSE** |
| Warp spawn หน้า ^/v | §Dg10 **CLOSE** |
| Movement / walkable | §Dg11 **CLOSE** |
| Connectivity 2-wide | §Dg12 **CLOSE** |
| เดินลื่น · obstacle ชัด | §Dg13 **CLOSE** |

**Phase Dungeon — OFFICIAL CLOSE (มิ้ว 2026-05-21):** EditMode **391/391** · PlayMode **44/44**

**ถัดไป:** Phase 3 + Post–P3 parallel **OFFICIAL CLOSE** — `PHASE3_Integration_Checkpoints.md` · `POST_PHASE3_Parallel_Integration_Checkpoints.md`

---

## §Dg14 — Floor-scoped item drops (hotfix 2026-05-24)

| Item | Status |
|------|--------|
| `DungeonItemPickupFloorChangeCleanupBridge` — destroy drops on floor warp | ✅ |
| Hook `DungeonFloorAscendAuthority` (entry / ascend / descend) | ✅ |
| `DungeonItemPickupFloorChangeCleanupBridgeTests` | ✅ |

### Manual (Play Mode)

- [x] ชั้น 1 ฆ่ามอน → เห็นดรอปเหลืองบนพื้น · **ยังไม่เก็บ**
- [x] ขึ้นชั้น 2 → ดรอปชั้น 1 **หาย** · ดรอปใหม่เป็นของชั้น 2 เท่านั้น
- [x] ลงกลับชั้น 1 → ดรอปชั้น 2 **หาย**

**✅ OFFICIAL CLOSE §Dg14** (2026-05-24) — EditMode **677** · PlayMode **44** · manual sign-off (miu).
