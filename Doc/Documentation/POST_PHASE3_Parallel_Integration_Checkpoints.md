# Post–Phase 3 — Parallel Integration Tracks (Lake · Dungeon · Release)
> หลัง **Phase 3 OFFICIAL CLOSE** (2026-05-22)
>
> **Post–P3 PARALLEL OFFICIAL CLOSE (มิ้ว 2026-05-22):** Track **A** · **B** · **C** ครบ · EditMode **426/426** · PlayMode **44/44**
>
> **กฎ:** surgical only · ระบบใหม่ → ไฟล์ใหม่ · test ทีละ track → manual → **STOP**

---

## สรุป

| Track | งานรอบนี้ | สถานะ |
|-------|-----------|--------|
| **A — Lake Zone** | Re-verify §L1–§L10 หลัง P3 | **OFFICIAL CLOSE** (มิ้ว 2026-05-22) |
| **B — Dungeon** | Re-verify §Dg + ทางลงชั้น 1 สีเทา | **OFFICIAL CLOSE** (มิ้ว 2026-05-22) |
| **C — Release** | Regression 426+44 + gates | **OFFICIAL CLOSE** (มิ้ว 2026-05-22) |

---

## Progress summary

| Track | § | EditMode | Manual | Status |
|-------|---|----------|--------|--------|
| A | Lake re-verify | [x] | [x] | **OFFICIAL CLOSE** (มิ้ว 2026-05-22) |
| B | Dungeon re-verify | [x] | [x] | **OFFICIAL CLOSE** (มิ้ว · สีเทา F1 → Forest) |
| C | Release gates §1–8 | [x] | [x] | **OFFICIAL CLOSE** (มิ้ว · **426+44** จากรูป) |

---

## Track A — Lake Zone (re-verify)

**อ้างอิง:** `PHASE1_Integration_Checkpoints.md` · `PHASE1_LakeZone.md`

**Unity filter:** `LakeZone|Fishing|Noland|LakeFishing`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| A-R0.1 | Run filter EditMode | **49/49** pass | — · **[x] 2026-05-22** `Logs/track-a-editmode.xml` |
| A-R0.2 | Forest → Lake warp | `LakeZoneNavigationTests` **2/2** | E ที่ gate → **LakeZone** · **[x] มิ้ว** |
| A-R0.3 | Fishing F + Space | `FishingMiniGameUITests` **6/6** | ตกปลาได้ · item ใน `[I]` · **[x] มิ้ว** |
| A-R0.4 | Noland shop | `NolandShopTests` **2/2** | ซื้อเบ็ด · ทองลด · **[x] มิ้ว** |
| A-R0.5 | Night legendary bonus | `FishingDayNightTests` **3/3** | กลางคืน · L10.6 · **[x] มิ้ว** |
| A-R0.6 | Save position Lake | `LakeZoneBuildSettingsTests` **1/1** | Save & Quit ใน Lake → โหลดเดิม · **[x] มิ้ว** |

**Optional polish (ไม่บล็อกปิด track):** font warning `CooldownText` · fish-food / bridge-cast ถ้าเพิ่มใน branch → §A-NEW แยกไฟล์ใหม่

**STOP Track A — OFFICIAL CLOSE (มิ้ว 2026-05-22)**

---

## Track B — Dungeon (re-verify)

**อ้างอิง:** `PHASE_Dungeon_Integration_Checkpoints.md` · `SYSTEM_Dungeon.md`

**Unity filter:** `DungeonFloor|DungeonArena|DungeonDayNight|DungeonGate`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| B-R0.1 | Run filter EditMode | **65/65** pass | — · **[x] 2026-05-22** `Logs/track-b-editmode.xml` |
| B-D1 | ชั้น 1 จุด**สีเทา** → E | `DungeonFloorExitPortalInteractRulesTests` **2/2** | ออก **Forest** · **[x] มิ้ว** |
| B-D2 | ชั้น 2 ทางลง → E | `DungeonFloorWarpRulesTests` | ลงชั้น 1 · **[x] มิ้ว** |
| B-D3 | ทางขึ้น**สีน้ำตาล** ชั้น 1 | — | ขึ้นชั้น 2 · **[x] มิ้ว** |
| B-R0.3 | Stairs up/down | `DungeonFloorAscendRulesTests` | บันได E ขึ้น/ลง · **[x] มิ้ว** |
| B-R0.4 | Exit to Forest | — | ตำแหน่งเดิม · **[x] มิ้ว** |
| B-R0.5 | Night combat mult | `DungeonDayNightCombatMultiplierTests` **2/2** | · **[x] มิ้ว** |
| B-R0.6 | Floor 10 warp facing | layout tests in filter | · **[x] มิ้ว** |

**Bugfix (2026-05-22):** สี**เทา** = ทางลง/ออก ชั้น 1 (`DungeonFloorGrayExitPortalVisualRules` · `DungeonFloorEscapeExitInteractable` · `DungeonFloorExitPortalInteractBootstrap`) · สี**น้ำตาล** = ขึ้นชั้น (ไม่แตะ)

**STOP Track B — OFFICIAL CLOSE (มิ้ว 2026-05-22)**

---

## Track C — Release / Steam-ready

**อ้างอิง:** `Doc/Dev/Release_Readiness_Checklist.md`

| # | Checkpoint | Auto | Manual |
|---|------------|------|--------|
| C-R0 | Regression baseline | **426/426** + **44/44** | — · **[x] มิ้ว 2026-05-22** |
| C-R1 | Validate Main Bootstrap References | CLI exit 0 | · **[x] มิ้ว** |
| C-R2 | No duplicate singletons | รวมใน Run All | · **[x] มิ้ว** |
| C-R3 | TimeSystem / raid schedule | รวมใน Run All | · **[x] มิ้ว** |
| C-R4 | MonsterSpawner + dungeon | รวมใน Run All | · **[x] มิ้ว** |
| C-R5 | HUD gold/time live | รวมใน Run All | · **[x] มิ้ว** |
| C-R6 | Validate Build Gate | CLI passed | · **[x] มิ้ว** |
| C-R7 | macOS build | §11 2026-05-20 | · **[x] มิ้ว** |
| C-R8 | Player build smoke | §11 2026-05-20 | · **[x] มิ้ว** |

**§11 Steam-ready:** ปิดแล้ว (2026-05-20)

**STOP Track C — OFFICIAL CLOSE (มิ้ว 2026-05-22)**

---

## Phase 4 — Utilities — **OFFICIAL CLOSE** (2026-05-22)

`PHASE4_Utilities.md` · `PHASE4_Integration_Checkpoints.md` — §U1–§U7 ✅ · EditMode **514/514** · PlayMode **44/44** · evidence `Logs/u7-*.xml`

## Release hygiene — **กำลังทำ** (2026-05-22)

`RELEASE_Integration_Checkpoints.md` — R-A/B/D ✅ · R-C รอมิ้ว smoke บน `Builds/macOS/FantasyMerchant.app`

---

## Evidence log

| วันที่ | Track | ผล | หมายเหตุ |
|--------|-------|-----|----------|
| 2026-05-22 | P3.4 | 424+44 | `Logs/p34-editmode-results.xml` · `Logs/p34-playmode-results.xml` |
| 2026-05-22 | A | 49/49 EditMode | `Logs/track-a-editmode.xml` |
| 2026-05-22 | B | 65/65 EditMode | `Logs/track-b-editmode.xml` |
| 2026-05-22 | C | gate+bootstrap CLI | `Logs/track-c-validate-gate.log` · `Logs/track-c-bootstrap-validate.log` |
| 2026-05-22 | B | Gray exit F1 | `DungeonFloorGrayExitPortalVisualRules` · `DungeonFloorEscapeExitInteractable` |
| 2026-05-22 | C | 426+44 manual | Test Runner รูปมิ้ว |
| 2026-05-22 | **ALL** | A+B+C close | มิ้ว manual ครบ |
| 2026-05-22 | **Phase 4 §U7** | 514+44 · U7-1..5 filtered | `Logs/u7-editmode-all.xml` · `Logs/u7-playmode-all.xml` · `Logs/u7-1-fishing.xml` … `u7-5-utilities.xml` |

---

**STOP Post–P3 Parallel — OFFICIAL CLOSE (มิ้ว 2026-05-22)**  
**STOP Phase 4 Utilities — OFFICIAL CLOSE (2026-05-22)**
