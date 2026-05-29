# 🏙️ Phase 2 — Ambient City Population Integration Checkpoints
> Branch: `pr-1` · เริ่ม: 2026-05-21 · **OFFICIAL CLOSE:** 2026-05-21 (§Ac1–§Ac4)
>
> Design: `Doc/Documentation/Lakezone and Dungeon/PHASE2_AmbientCityPopulation.md` · Overview: `MASTER_Overview.md`
>
> **Scene เป้าหมาย:** `CityIndoor` (commercial zone) — Main = warp เข้าเท่านั้น
>
> **EditMode (Ambient):** **16/16** · **PlayMode regression:** 44/44 (โปรเจกต์)

---

## กฎ

- แก้โค้ดเฉพาะจุดที่ checkpoint ล้ม — **ห้าม rewrite ทั้งไฟล์**
- **ห้ามแตะ frozen:** `GameBootstrapper`, `SaveSystem`, `LedgerSystem`, `InventorySystem`, `MarketSystem`, `HeroRosterSystem`
- ระบบใหม่ → **ไฟล์ใหม่** · hook CityIndoor ผ่าน bootstrap ใหม่เท่านั้น
- test ทีละระบบ → verify runtime → **STOP**

---

## สรุปความคืบหน้า

| § | ระบบ | EditMode | Manual | สถานะ |
|---|------|----------|--------|--------|
| §Ac1 | Day/Night pedestrian density | [x] | [x] | **OFFICIAL CLOSE** |
| §Ac2 | Sidewalk / shop-lane layout | [x] | [x] | **OFFICIAL CLOSE** |
| §Ac3 | Spawn + wander ใน CityIndoor | [x] | [x] | **OFFICIAL CLOSE** (2026-05-21 user) |
| §Ac4 | Respawn ตามเวลา + walk in/out | [x] | [x] | **OFFICIAL CLOSE** (user 2026-05-21) |
| §Ac5 | District data (optional / defer) | — | — | **DEFER** → Phase 3+ |
| §Ac6 | Regression Lake + Dungeon + City | [x] | [x] | **PASS** 44/44 PlayMode · ไม่บังคับซ้ำ |

---

## §Ac1 — Pedestrian Day/Night multiplier ✅ CLOSED

**Scope:** ใช้ `DayNightMultiplierType.Pedestrian` ที่มีใน `DayNightSystem` แล้ว · กลางคืน ×0.2 · peak ×1.5

**ไฟล์:** `PedestrianDayNightAuthority` · `PedestrianDayNightMultiplier` · `PedestrianDayNightMultiplierTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| Ac1.1 | กลางวัน scale = 1.0 | `ScalePedestrianCount_AtDay_KeepsBase` | ✅ |
| Ac1.2 | กลางคืน scale = 0.2 | `ScalePedestrianCount_AtNight_ReducesCount` | ✅ |
| Ac1.3 | Peak (12:00–14:00) scale = 1.5 | `ScalePedestrianCount_AtPeak_IncreasesCount` | ✅ |

**Unity filter:** `PedestrianDayNightMultiplierTests`

---

## §Ac2 — Shop-lane sidewalk layout ✅ CLOSED

**ไฟล์:** `CityIndoorSidewalkPathLayoutRules` · tests

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| Ac2.1 | Patrol bounds = shop lane (ซ้าย) | `GetShopLaneWorldBounds_*` | ✅ |
| Ac2.2 | Waypoints อยู่ใน shop lane ไม่ใช่ building pad | `Waypoints_InsideShopLane` | ✅ |

---

## §Ac3 — Pedestrian spawn + wander ✅ CLOSED

**ไฟล์:** `PedestrianPopulationRules` (base **12**) · `PedestrianSpawner` · `CityIndoorPedestrianBootstrap` · `AmbientPopulationRulesTests`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| Ac3.1 | Base count 12 · scaled ตาม Ac1 | `ScalePedestrianCount_*` · `BasePedestrianCount` | ✅ user |
| Ac3.2 | เข้า CityIndoor เห็นคนเดิน shop lane · ขนาดเท่า Player | — | ✅ user |
| Ac3.3 | ไม่ spawn บน building pad (ขวา) | — | ✅ user |

**หมายเหตุ:** `ApplyVisual` ชดเชย `ShopLane` parent scale 34×20 → world size 1×1

---

## §Ac4 — Respawn ตาม day/night / peak ✅ CLOSED

**ไฟล์:** `PedestrianDayNightRespawnRules` · `PedestrianDayNightRespawnBridge` · `PedestrianPopulationTransitionCoordinator` · `PedestrianWalkInTransition` · `PedestrianWalkAwayTransition` · `PedestrianTransitionLayoutRules`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| Ac4.1 | เปลี่ยนช่วงเวลาแล้ว target count ต่างกัน | `TargetCount_*` · `PedestrianTransitionLayoutRulesTests` | ✅ |
| Ac4.2a | **17:00** เริ่มเดินออกซ้าย | `PedestrianEveningDepartRulesTests` | ✅ user |
| Ac4.2b | **18:00–19:00** คนลดต่อเนื่อง | — | ✅ user |
| Ac4.2c | **≥ 21:30** ไม่มีคนใน lane | `AtHour21_30_TargetIsZero` | ✅ user |
| Ac4.3 | Peak คนเพิ่ม | — | ✅ user |
| Ac4.4 | หลัง wake · **ทยอยเดินเข้าซ้าย** | — | ✅ user |
| Ac4.5 | Save & Quit | — | ✅ user |
| Ac4.6 | ไม่มี `RaidAlertUI` MissingReference | — | ✅ user |

**STOP §Ac4 — OFFICIAL CLOSE**

---

## Phase 2 — OFFICIAL CLOSE ✅

**Scope ปิด:** §Ac1–§Ac4 (CityIndoor pedestrians · day/night · walk in/out · curfew 21:30)  
**เลื่อน:** §Ac5 District · §Ac6 ทำซ้ำเมื่อก่อน release  
**ถัดไป:** Phase 3 + Post–P3 parallel **OFFICIAL CLOSE** — `PHASE3_Integration_Checkpoints.md` · `POST_PHASE3_Parallel_Integration_Checkpoints.md` · Phase 4 Utilities

---

## บันทึกการรัน

| วันที่ | Branch | § | EditMode | Manual | ผู้ทดสอบ |
|--------|--------|---|----------|--------|----------|
| 2026-05-21 | `pr-1` | §Ac1–Ac3 | **6/6** → **9/9** | Ac3 ✅ user | user + agent |
| 2026-05-21 | `pr-1` | §Ac4 | **16/16** | Ac4.2a–c · 21:30 ✅ user | user + agent |
| 2026-05-21 | `pr-1` | **Phase 2 CLOSE** | 16/16 · 44/44 PM | §Ac1–Ac4 ✅ | user |
