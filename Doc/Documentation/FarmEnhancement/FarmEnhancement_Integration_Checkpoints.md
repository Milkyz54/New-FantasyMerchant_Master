# Farm Enhancement — Integration Checkpoints

> **แหล่งอ้างอิง (design):** [`FarmEnhancement_Design_v1_3.md`](FarmEnhancement_Design_v1_3.md) v1.3
> **ลำดับงานรวม:** [`WORK_Master_Order_After_Hero_v1_0.md`](../Ui%20polish%20and%20onboarding%20design/WORK_Master_Order_After_Hero_v1_0.md) § [5]
> **สถานะรวม:** [`Project_Systems_Status.md`](../../Dev/Project_Systems_Status.md)
> **อัปเดต progress:** 2026-05-29 · ✅ **[5b] Farm Enhancement OFFICIAL CLOSE** (§REG)
>
> ## 📋 กันสับสน / กันทำซ้ำ — อ่านก่อนเริ่ม gate ถัดไป
> **[`FarmEnhancement_Daily_Progress_Matrix.md`](FarmEnhancement_Daily_Progress_Matrix.md)** — แยก **29/05 ปิดแล้ว** vs **30/05 เพิ่ม** vs **§B ✅ PARTIAL CLOSE**
>
> ## ✅ [5a] FarmEquipment_Craft — OFFICIAL CLOSE (2026-05-30)
> ข้อมูล/สูตรครบ §FE-PF → §REG · EM **857/857** · PM **44/44** (มิ้ว)
>
> ## 📌 งานจริงที่ทำไปแล้ว
> ### 29/05 — โค้ดฟาร์มใหม่ + manual ปิด gate
> - **FT-2 Gather nodes ✅** — manual มิ้ว 29/05 · อ้าง [`Daily_Progress_Matrix`](FarmEnhancement_Daily_Progress_Matrix.md) § FT-2
> - **FT-VERIFY ✅** → [`FarmTools_FreeformTilling_VERIFY_Checkpoint.md`](FarmTools_FreeformTilling_VERIFY_Checkpoint.md)
> - **C-1 Active Planting ✅** → [`FarmActivePlanting_C1_VERIFY_Checkpoint.md`](FarmActivePlanting_C1_VERIFY_Checkpoint.md)
> - **C-2 Water/Harvest ✅** → [`FarmWorldTile_WaterHarvest_C2_VERIFY_Checkpoint.md`](FarmWorldTile_WaterHarvest_C2_VERIFY_Checkpoint.md)
> ### 30/05 — formalize + §B
> - **§FPF ✅** · **§A ✅** → [`FarmEnhancement_FPF_VERIFY_Checkpoint.md`](FarmEnhancement_FPF_VERIFY_Checkpoint.md) · [`FarmEnhancement_A_VERIFY_Checkpoint.md`](FarmEnhancement_A_VERIFY_Checkpoint.md)
> - **§B B-6 partial ✅** → [`FarmEnhancement_B_VERIFY_Checkpoint.md`](FarmEnhancement_B_VERIFY_Checkpoint.md) § STOP B-6

---

## กฎ (บังคับทุก §) — ยึดตามเงื่อนไขแก้ไขโค้ด

- ระบบใหม่ → **ไฟล์ใหม่** · **ห้าม rewrite ทั้งไฟล์**
- แก้ **เฉพาะจุดที่เป็นปัญหา** เท่านั้น · ห้ามแตะโครงสร้าง/โค้ดที่ดีอยู่แล้ว
- ไฟล์ frozen (`AGENTS.md` — `SaveSystem.cs`, `InventorySystem.cs`, `MarketSystem.cs` ฯลฯ) → **bridge ใหม่เท่านั้น** ยกเว้น owner approve
- **preserve structure · preserve stable logic**
- **test ทีละระบบ** → EditMode → PlayMode manual → **verify runtime จริง** → **STOP** ก่อน § ถัดไป
- **Baseline regression ต้องไม่แตก:** EditMode **1005/1005** · PlayMode **44/44** (2026-05-29 · [5b] OFFICIAL CLOSE)
- Regression ที่ต้องรันทุก Phase ที่ touch ฟาร์ม: `FarmLifecycleTests` · `FarmPlotPersistenceHardeningTests`

---

## สถานะภาพรวม

| § | รายการ | สถานะ |
|---|--------|--------|
| **FT-2** | Gather nodes (Tree/Rock/Grass/Clay · FT-2b respawn) | ✅ **OFFICIAL CLOSE 29/05** — manual มิ้ว · ดู Daily Matrix |
| **FT-VERIFY** | Free-form Tilling + FP001 ออกจากร้าน + toast + detail durability | ✅ **OFFICIAL CLOSE 29/05** — EM 801/801 · PM 44/44 · manual 5/5 |
| **C-1** | Active Planting — สวมเมล็ด → ปลูกบน free-form tile | ✅ **OFFICIAL CLOSE** — EM 807/807 · PM 44/44 · manual 8/8 + B-9 regression |
| **C-2** | Water + Harvest บน `WorldFarmTile` (equip WateringCan) | ✅ **OFFICIAL CLOSE** — EM 814/814 · PM 44/44 · manual มิ้ว |
| **WF-LOOP** | World Farm full loop (FT-VERIFY → C-1 → C-2) | ✅ **CLOSE** — ขุด→ปลูก→รด→เก็บ บน free-form tile |
| **FPF** | Pre-Flight (ItemType / RMB rule / TL001 deprecated / FarmToolSubType) | ✅ **OFFICIAL CLOSE** 2026-05-30 |
| **A** | Tools Foundation (system + slot + ItemDB + shop + durability) | ✅ **OFFICIAL CLOSE** 2026-05-30 — EM **882/882** · PM **44/44** |
| **B** | Tool Actions | ✅ **B-3 OFFICIAL CLOSE** · partial close อื่น ✅ 2026-05-30/31 |
| **C** | Active Planting + Animals (planting / feed / affection) | 🔄 **C-5/C-5b ✅ OFFICIAL CLOSE** · ถัดไป **§D** |
| **D** | Farm Decoration (place / panel / data / shop / light / save) | ✅ **D-1–D-6 OFFICIAL CLOSE** · B-3 + WFT save 2026-05-31 |
| **REG** | Regression Gate + OFFICIAL CLOSE | ✅ **OFFICIAL CLOSE 2026-05-29** |

> **Dependency เข้ม:** Farm Phase B/C เริ่มได้หลัง UI Polish **P1-A (ItemPickupPopup)** + **P1-B (InteractionHintUI)** พร้อม → ✅ ทั้งคู่ปิดแล้ว (2026-05-26) จึงเริ่ม Farm ได้
> **หมายเหตุ:** `GameSaveFile` field ใหม่ (`animalAffection[]`, `farmDecorations[]`) ทำหลัง UI Polish **PF-5** → ✅ PF-5 ปิดแล้ว

---

## §FPF — Pre-Flight (ก่อนเขียนโค้ดแรก · ~0.5 วัน)

| # | งาน | ไฟล์ | Code | Manual |
|---|-----|------|------|--------|
| FPF-1 | เพิ่ม `ItemType.FarmTool` + `ItemType.Seed` ใน enum | `ItemType.cs` (หรือ `ItemDB.cs`) | [x] FE-PF-4 | — |
| FPF-2 | RMB priority rule: `FarmTool`(รวม FishingRod)→equip · `Seed`→ถือปลูก · `Equipment`→Detail Panel | `HeroBagRmbPriorityRules.cs` · `HeroBagRmbPriorityBridge.cs` | [x] | [x] มิ้ว manual |
| FPF-3 | Mark `TL001` deprecated + ลบออกจาก shop | verify §FE-8 | [x] | — |
| FPF-4 | ยืนยัน PF-5 เสร็จ → เพิ่ม `animalAffection[]` field | `GameSaveFile.cs` (เพิ่ม field เท่านั้น) | [x] | — |
| FPF-5 | ยืนยัน P1-A (`ItemPickupPopup`) พร้อม | — | [x] (P1-A ปิด 05-26) | — |
| FPF-6 | ยืนยัน P1-B (`InteractionHintUI`) พร้อม | — | [x] (P1-B ปิด 05-26) | — |
| FPF-7 | เพิ่ม `FarmToolSubType` enum (FishingRod/WateringCan/Shovel/Axe/Sickle/Hoe) | `ItemType.cs` | [x] FE-PF-4 | — |

**Gate §FPF**
```
[x] FPF-1–4, FPF-7 ครบ (code)
[x] FarmEnhancementFpfValidationTests (5 tests)
[x] EditMode 863/863 — มิ้ว sign-off (2026-05-30)
[x] PlayMode 44/44 — มิ้ว sign-off (2026-05-30)
[x] Manual RMB equip — มิ้ว sign-off (2026-05-30)
```
**🛑 STOP §FPF** — ✅ ปิด 2026-05-30 · EM **863/863** · PM **44/44** · [`FarmEnhancement_FPF_VERIFY_Checkpoint.md`](FarmEnhancement_FPF_VERIFY_Checkpoint.md)

---

## §A — Tools Foundation (~3–4 วัน)

> **Audit 2026-05-30:** หลายอย่างทำไปแล้วนอกแผน §A (FT-VERIFY · C-1 · C-2 · [5a]) — ดู [`FarmEnhancement_A_VERIFY_Checkpoint.md`](FarmEnhancement_A_VERIFY_Checkpoint.md)

| # | Task | ไฟล์ใหม่ | Touch (เฉพาะจุด) | EditMode | Manual |
|---|------|----------|------------------|----------|--------|
| A-1 | FarmToolSystem (RMB equip · LMB dispatch) | `FarmToolSystem.cs` · `FarmToolSystemDispatchRules.cs` | RMB via `HeroBagRmbPriorityBridge` · dispatch via till/gather/water | [x] | [x] มิ้ว 2026-05-30 |
| A-2 | Tool Slot UI (แยกจาก Head/Body/Ring) | `FarmToolSlotBridge.cs` · `FarmToolSlotRules.cs` | `HeroActiveInventoryPanel.cs` | [x] | [x] มิ้ว 2026-05-30 |
| A-3 | Tool + ปลา ใน ItemDB | — | `ItemDB.json` | [x] verify [5a] | — |
| A-4 | Tool + Fishing Rod ใน NPC Shop *(touch 1/4)* | — | ItemDB shop tags [5a] | [x] verify [5a] | — |
| A-5 | Durability UI (แถบ · สีส้ม <30% · ใช้ไม่ได้ =0) | `FarmToolDurabilityBridge.cs` · `FarmToolDurabilityWearBridge.cs` | `FarmToolSlotBridge.cs`, `ItemDetailPanelUiRules.cs` | [x] | [x] มิ้ว 2026-05-30 |

**Gate §A:** ✅ **OFFICIAL CLOSE 2026-05-30** · EM **882/882** · PM **44/44** · [`FarmEnhancement_A_VERIFY_Checkpoint.md`](FarmEnhancement_A_VERIFY_Checkpoint.md)

**🛑 STOP §A** — ✅ OFFICIAL CLOSE 2026-05-30 · EM **882/882** · PM **44/44** · [`FarmEnhancement_A_VERIFY_Checkpoint.md`](FarmEnhancement_A_VERIFY_Checkpoint.md)

---

## §B — Tool Actions (~3–4 วัน)

> **Audit 2026-05-30:** ดู [`FarmEnhancement_B_VERIFY_Checkpoint.md`](FarmEnhancement_B_VERIFY_Checkpoint.md)
> ⚠️ B-3 (Shovel รื้อ Decoration) depend D-1 — **blocked**
> ⚠️ B-6 ใช้ **free-form till** (`WorldFarmTillController`) แทน grid — ยึด FT-VERIFY

| # | Task | ไฟล์ใหม่ | Touch (เฉพาะจุด) | EditMode | Manual |
|---|------|----------|------------------|----------|--------|
| B-1a | Rare WC02 · equip + 1×1 + Well (parity WC01) | `WateringCanToolRules.cs` | `FarmToolEquipRules` · `ActiveWateringRules` · `WellInteract` | [x] **888/888** | [x] **OFFICIAL 2026-05-30** |
| B-1b | 1×3 · ฤดูร้อนไม่หักคู่ · facade + wear | `WateringCanAction.cs` | `ActiveWateringSystem` · seasonal consume | [x] **892/892** | [x] **OFFICIAL 2026-05-30** |
| B-2 | พลั่วขุดหิน → popup (Common) | `ShovelAction.cs` *(defer B-2b)* | `FarmGatherNode` | [x] scoped | [x] **SCOPED OFFICIAL 2026-05-30** |
| B-3 | พลั่วรื้อ Decoration | (ใน `ShovelAction.cs`) | `FarmDecorationSystem.cs` | ⛔ blocked | — |
| B-4 | ขวานตัดไม้ → popup (Common) | `AxeAction.cs` *(defer B-4b)* | `FarmGatherNode` | [x] scoped | [x] **SCOPED OFFICIAL 2026-05-30** |
| B-5 | เคียวถางหญ้า → popup (Common) | `SickleAction.cs` *(defer B-5b)* | `FarmGatherNode` | [x] scoped | [x] **SCOPED OFFICIAL 2026-05-30** |
| B-6 | จอบ free-form till + Clay + popup | `HoeAction.cs` *(defer B-6b)* | `WorldFarmTillController` | [x] scoped | [x] **SCOPED OFFICIAL 2026-05-30** |
| B-7 | ยกเลิก FarmPlot จาก NPC | — | `BuildingDB.json` | [x] | [x] **OFFICIAL 2026-05-30** |
| B-8 | เบ็ด [F] · rod · durability · FI | `FishingAction.cs` | `FishingSpotLakeDriver` | [x] **900/900** | [x] **OFFICIAL 2026-05-30** |

**Gate §B:** ✅ **PARTIAL OFFICIAL CLOSE 2026-05-30** + **B-3 OFFICIAL CLOSE 2026-05-31** · EM **997/997** · PM **44/44**
**🛑 STOP §B** — ✅ PARTIAL OFFICIAL CLOSE · [`FarmEnhancement_B_VERIFY_Checkpoint.md`](FarmEnhancement_B_VERIFY_Checkpoint.md) § STOP §B

---

## §C — Active Planting & Animals (~2–3 วัน)

| # | Task | ไฟล์ใหม่ | Touch (เฉพาะจุด) | EditMode | Manual |
|---|------|----------|------------------|----------|--------|
| C-1 | Active Planting (RMB seed → E on tilled `WorldFarmTile` · Panel เดิมยังทำงาน) | `ActivePlantingSystem.cs`, `ActiveSeedStore.cs`, `ActiveSeedEquipBridge.cs`, `ActiveSeedEquipRules.cs` | `WorldFarmTile.cs`, `WorldFarmTileRules.cs`, `HeroActiveInventoryPanel.cs`, `EquipmentCharacterPanel*.cs`, `ActiveFarmToolEquipBridge.cs` | [x] | [x] ✅ [`FarmActivePlanting_C1_VERIFY_Checkpoint.md`](FarmActivePlanting_C1_VERIFY_Checkpoint.md) |
| C-2 | Planting hint ("ต้องขุดก่อน"/"มีพืชอยู่") | — (reuse) | `InteractionHintUI.cs` (P1-B) | [ ] | [ ] |
| C-3 | Animal Feed Active (RMB อาหาร → E คอก) | `AnimalFeedAction.cs` | `AnimalBarnInteractPanel.cs` · `LivestockPenWorldAnimalInteract.cs` | [x] C-3a | [x] **manual มิ้ว 2026-05-30** |
| C-3 UI | Animals tab picker + shop scroll UX | `FarmAnimalsTab*Bridge/Rules`, `NpcShopPanelScrollBridge` | `FarmPanel.cs` · `NpcShopPanel.cs` (1 line) | [x] **917/917** | [x] ✅ [`FarmEnhancement_C3Ui_VERIFY_Checkpoint.md`](FarmEnhancement_C3Ui_VERIFY_Checkpoint.md) |
| C-4 | Affection System (+save) | `AnimalAffectionSystem.cs`, `AnimalAffectionSaveBridge.cs`, `AnimalAffectionDayTickBridge.cs` | `AnimalFarmSystem.cs` · `GameSaveHeroEquipmentWireBridge` · polish bridges | [x] C-4 tests | [x] ✅ **OFFICIAL CLOSE 2026-05-30** → [`FarmEnhancement_C4_VERIFY_Checkpoint.md`](FarmEnhancement_C4_VERIFY_Checkpoint.md) |
| C-5 | Affection → Production (Lv2 +10% … Lv4 +30%+10% double) | `AnimalAffectionProductionRules.cs`, `AnimalAffectionProductionBridge.cs`, `WarehouseStoragePersistRules.cs` | `AnimalFarmSystem.cs` (TryCollectSlot · ApplySaveSnapshots) | [x] C-5 tests | [x] ✅ **OFFICIAL CLOSE 2026-05-30** → [`FarmEnhancement_C5_VERIFY_Checkpoint.md`](FarmEnhancement_C5_VERIFY_Checkpoint.md) |
| C-5b | Save & Quit → Play คืนตำแหน่งฮีโร (รวม Barn · farm tile spot) | `PlayerPositionPendingRestoreBridge.cs` (+ round 3) | `PlayerPositionGameSaveWireBridge`, `WorldFarmTileSaveBridge` (1 line) | [x] EM **1000/1000** | [x] ✅ **Re-verify OFFICIAL CLOSE 2026-05-29** → [`FarmEnhancement_C5b_PlayerPosition_VERIFY_Checkpoint.md`](FarmEnhancement_C5b_PlayerPosition_VERIFY_Checkpoint.md) |

**Gate §C:** `[x]` C-1/C-2 ✅ · `[x]` **C-3a + C-3 UI OFFICIAL CLOSE** · `[x]` **C-4 OFFICIAL CLOSE** · `[x]` **C-5 OFFICIAL CLOSE** · `[x]` **C-5b OFFICIAL CLOSE 2026-05-30** · C-3b context menu **defer**
**🛑 STOP §C-5b** — ✅ **OFFICIAL CLOSE 2026-05-30** + ✅ **Re-verify 2026-05-29** · EM **1000/1000** · PM **44/44** → [`FarmEnhancement_C5b_PlayerPosition_VERIFY_Checkpoint.md`](FarmEnhancement_C5b_PlayerPosition_VERIFY_Checkpoint.md)

---

## §D — Farm Decoration (~3–4 วัน)

| # | Task | ไฟล์ใหม่ | Touch (เฉพาะจุด) | EditMode | Manual |
|---|------|----------|------------------|----------|--------|
| D-1 | FarmDecorationSystem (วาง/รื้อ · grid) | `FarmDecorationSystem.cs` | `FarmSystem.cs` | [x] D-1 tests | [x] ✅ **OFFICIAL CLOSE 2026-05-30** → [`FarmEnhancement_D1_VERIFY_Checkpoint.md`](FarmEnhancement_D1_VERIFY_Checkpoint.md) |
| D-1b | Main = farm play area (Stardew-style · full-map FarmZone) | `MainFarmPlayAreaRules.cs` · `MainSceneFarmZoneBootstrap.cs` | `FarmDecorationPanelZoneRules.cs` | [x] | [x] ✅ → [`FarmEnhancement_MainFarmPlayArea_VERIFY_Checkpoint.md`](FarmEnhancement_MainFarmPlayArea_VERIFY_Checkpoint.md) |
| D-2 | FarmDecorationPanel ([Tab] บน Main outdoor) | `FarmDecorationPanel.cs` · `FarmDecorationPanelHouseInteriorScopeRules.cs` | — (input bridge) | [x] | [x] ✅ **OFFICIAL CLOSE 2026-05-30** → [`FarmEnhancement_D2_VERIFY_Checkpoint.md`](FarmEnhancement_D2_VERIFY_Checkpoint.md) |
| D-3 | Decoration ใน ItemDB (21 ชิ้น) | — | `ItemDB.json` (verify [5a]) | [x] | [x] ✅ verify-only → [`FarmEnhancement_D3_VERIFY_Checkpoint.md`](FarmEnhancement_D3_VERIFY_Checkpoint.md) |
| D-4 | Robin's Farm Decoration Shop | `FarmRobinDecorationShop*.cs` · owned-view bridges · `DecorationShopPanel` | `ConstructionShopNpc` · `DecorationShopPanel` | [x] EM **979/979** | [x] ✅ **OFFICIAL CLOSE 2026-05-31** → [`FarmEnhancement_D4_VERIFY_Checkpoint.md`](FarmEnhancement_D4_VERIFY_Checkpoint.md) |
| D-5 | FarmLightController (subscribe `GameClock.OnHourChanged` 20:00/06:00) | `FarmLightController.cs` · sync bridges | — (event เท่านั้น ไม่ rewrite GameClock) | [x] EM **987/987** | [x] ✅ **OFFICIAL CLOSE 2026-05-31** → [`FarmEnhancement_D5_VERIFY_Checkpoint.md`](FarmEnhancement_D5_VERIFY_Checkpoint.md) |
| D-6 | Decoration Save/Load | `FarmDecorationSaveBridge.cs` | `GameSaveFile.cs`(`farmDecorations[]`) | [x] EM **989/989** | [x] ✅ **OFFICIAL CLOSE 2026-05-31** → [`FarmEnhancement_D6_VERIFY_Checkpoint.md`](FarmEnhancement_D6_VERIFY_Checkpoint.md) |

**🛑 STOP §D-1** — ✅ **OFFICIAL CLOSE 2026-05-30** · EM **952/952** · PM **44/44** → [`FarmEnhancement_D1_VERIFY_Checkpoint.md`](FarmEnhancement_D1_VERIFY_Checkpoint.md)

**Gate §D:** `[x]` D-1 ✅ · `[x]` D-1b ✅ · `[x]` D-2 ✅ · `[x]` D-3 ✅ · `[x]` D-4 ✅ · `[x]` D-5 ✅ · `[x]` **D-6 ✅ OFFICIAL CLOSE 2026-05-31**

> ⚠️ `NpcShopData.json` ถูก touch A-4 / B-7 / B-8 / D-4 — วางแผน commit รวม กัน merge conflict

**Gate §D:** `[x]` decoration save/load · `[x]` ไฟ 20:00/06:00 · `[x]` B-3 รื้อ · `[x]` WorldFarmTile save

**🛑 STOP §D-6** — ✅ **OFFICIAL CLOSE 2026-05-31** · EM **989/989** · PM **44/44** → [`FarmEnhancement_D6_VERIFY_Checkpoint.md`](FarmEnhancement_D6_VERIFY_Checkpoint.md)

**✅ Gate §D complete** (decoration track)

---

## §B-3 + WorldFarmTile Save (post §D-6)

| # | Task | ไฟล์ใหม่ | Touch (เฉพาะจุด) | EditMode | Manual |
|---|------|----------|------------------|----------|--------|
| B-3 | Shovel LMB รื้อ decoration → Tab | `FarmShovelDecorationRemoveRules.cs` · `FarmShovelDecorationRemoveInputBridge.cs` | — (`TryRemoveAt` มีแล้ว) | [x] | [x] ✅ **OFFICIAL CLOSE 2026-05-31** → [`FarmEnhancement_B3_VERIFY_Checkpoint.md`](FarmEnhancement_B3_VERIFY_Checkpoint.md) |
| WFT-SAVE | WorldFarmTile save/load | `WorldFarmTileSaveBridge.cs` · `WorldFarmTileRestoreRuntimeBootstrap.cs` | `GameSaveFile` · `WorldFarmTile` snapshot API · wire bridge | [x] | [x] ✅ **OFFICIAL CLOSE 2026-05-31** → [`FarmTools_WorldFarmTileSave_VERIFY_Checkpoint.md`](FarmTools_WorldFarmTileSave_VERIFY_Checkpoint.md) |

**Gate post-D-6:** `[x]` B-3 · `[x]` WFT save · `[x]` C-5b re-verify · EM **1000/1000** · PM **44/44**

**🛑 STOP §B-3 + WFT-SAVE** — ✅ **OFFICIAL CLOSE 2026-05-31**

**ถัดไป:** **§REG** — [`FarmEnhancement_REG_VERIFY_Checkpoint.md`](FarmEnhancement_REG_VERIFY_Checkpoint.md)

---

## §REG — Regression Gate & OFFICIAL CLOSE

> **Checkpoint:** [`FarmEnhancement_REG_VERIFY_Checkpoint.md`](FarmEnhancement_REG_VERIFY_Checkpoint.md) · ✅ **OFFICIAL CLOSE 2026-05-29**

```
[x] EditMode **1005/1005** · PlayMode **44/44** (2026-05-29 · มิ้ว)
[x] `FarmEnhancementRegValidationTests` (5 tests)
[x] Farm lifecycle / plot persist / affection / decoration / WFT tests (Run All)
[x] Manual: decoration · WFT · hero position · B-3 · farm light · legacy save · winter fish hint EN
[x] NpcShop + 21 deco (automated REG tests)
```

**🛑 STOP §REG** — ✅ **OFFICIAL CLOSE 2026-05-29** · EM **1005/1005** · PM **44/44**

## 🏁 Farm Enhancement — OFFICIAL CLOSE

✅ **OFFICIAL CLOSE [5b]** 2026-05-29 · มิ้ว sign-off · §FPF–§D · §B-3 · WFT save · §C-5b re-verify · §REG

```
วันที่ปิด: 2026-05-29
EditMode: 1005/1005
PlayMode: 44/44
```

**ถัดไป (WORK):** Phase NC manual sign-off (เลื่อนท้าย) · **UI Polish P2 Onboarding**

---

*สร้าง 2026-05-29 · scaffold จาก Design v1.3 · ห้ามข้าม STOP ระหว่าง § · อัปเดต `[ ]` → `[x]` พร้อมหลักฐานเมื่อปิดแต่ละ §*
