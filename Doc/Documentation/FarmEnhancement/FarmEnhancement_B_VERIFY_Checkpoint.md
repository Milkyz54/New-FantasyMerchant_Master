# Farm Enhancement — §B VERIFY Checkpoint (Audit Gate)

> **ประเภท:** ✅ **§B PARTIAL OFFICIAL CLOSE** 2026-05-30 · branch `pr-1`
> **กันสับสน:** [`FarmEnhancement_Daily_Progress_Matrix.md`](FarmEnhancement_Daily_Progress_Matrix.md) — B-2/4/5/6 **runtime ผ่าน 29/05 แล้ว** · gate §B = sign-off อย่างเป็นทางการ
> **หลัง:** §A OFFICIAL CLOSE (2026-05-30 · EM **882/882** · PM **44/44**)
> **Design:** [`FarmEnhancement_Design_v1_3.md`](FarmEnhancement_Design_v1_3.md) Phase B
> **แผนรวม:** [`FarmEnhancement_Integration_Checkpoints.md`](FarmEnhancement_Integration_Checkpoints.md)

---

## Audit — สิ่งที่มีอยู่แล้ว (ไม่ rewrite)

| # | Task (design) | สถานะ audit | หลักฐานที่มี | ช่องว่าง vs design |
|---|---------------|-------------|--------------|-------------------|
| **B-6** | จอบ → free-form till + Clay + popup | ✅ **SCOPED OFFICIAL CLOSE** · manual ✅ | `WorldFarmTillController` · [`FarmTools_FreeformTilling_VERIFY_Checkpoint.md`](FarmTools_FreeformTilling_VERIFY_Checkpoint.md) | Common path ✅ · defer: `HoeAction` facade · Rare Hoe 3-cell · `Clay` vs MT-CL01 |
| **B-2** | พลั่ว → หิน + popup | ✅ **SCOPED OFFICIAL CLOSE** · manual ✅ | `FarmGatherNode` (Rock) · `StoneOre` | Common path ✅ · defer: `ShovelAction` · Rare 20% IronOre · `GatherStone`/MT-ST01 |
| **B-4** | ขวาน → ไม้ + popup | ✅ **SCOPED OFFICIAL CLOSE** · manual ✅ | `FarmGatherNode` (Tree) · `WoodLog` | Common path ✅ · defer: `AxeAction` · Rare 15% RareWood |
| **B-5** | เคียว → หญ้า + popup | ✅ **SCOPED OFFICIAL CLOSE** · manual ✅ | `FarmGatherNode` (Grass) · `WildGrass` | Common path ✅ · defer: `SickleAction` · Rare 10% SpecialFiber |
| **B-1a** | Rare WC02 equip + 1×1 + Well | ✅ **OFFICIAL CLOSE** 2026-05-30 | [`FarmEnhancement_B1a_VERIFY_Checkpoint.md`](FarmEnhancement_B1a_VERIFY_Checkpoint.md) | WC01 WF-LOOP ✅ · Rare parity ✅ · Shift+K dev grant |
| **B-1b** | บัว 1×3 · ฤดูร้อน WC02 | ✅ **OFFICIAL CLOSE** 2026-05-30 | [`FarmEnhancement_B1b_VERIFY_Checkpoint.md`](FarmEnhancement_B1b_VERIFY_Checkpoint.md) | 3-tile · summer · wear ✅ |
| **B-7** | ยกเลิก FarmPlot จาก NPC | ✅ **OFFICIAL CLOSE** 2026-05-30 | `BuildingDB.json` · `NpcShopPanel` filter · FE-9 tests | verify-only · **ไม่แตะ** `NpcShopData.json` (ใช้ BuildingDB) |
| **B-8** | เบ็ด [F] · rod · durability · FI | ✅ **OFFICIAL CLOSE** 2026-05-30 | [`FarmEnhancement_B8_VERIFY_Checkpoint.md`](FarmEnhancement_B8_VERIFY_Checkpoint.md) | B-8a+B-8b ✅ · EM **900/900** |
| **B-3** | พลั่วรื้อ Decoration | ✅ **OFFICIAL CLOSE** 2026-05-31 | `FarmShovelDecorationRemove*.cs` · `TryRemoveAt` | manual มิ้ว | [`FarmEnhancement_B3_VERIFY_Checkpoint.md`](FarmEnhancement_B3_VERIFY_Checkpoint.md) |

> **หมายเหตุสำคัญ (FT-VERIFY):** แผนเดิม B-6 = grid spawner — **ยกเลิก** แล้วใช้ `WorldFarmTillController` (free-form). ทุก gate B-6 ต่อไป = **verify partial + Rare hoe** ไม่ใช่ grid

---

## Cross-cutting (§A ที่ B ใช้แล้ว)

| ระบบ | สถานะ | ใช้โดย B |
|------|--------|----------|
| `FarmToolSystem` + dispatch | ✅ §A | till/gather/water equip gate |
| `FarmToolDurabilityWearBridge` | ✅ §A-5 | till + gather wear + UI refresh |
| `FarmHarvestItemPickupBridge` → `ItemPickupPopup` | ✅ P1-A | till clay · gather loot |
| `HeroBagRmbPriorityBridge` | ✅ §FPF | RMB equip tool/seed |
| `ErrorToastBridge` | ✅ FT-VERIFY | wrong tool / broken hints |

---

## ลำดับ gate แนะนำ (หลัง audit)

| ลำดับ | Gate | เหตุผล | ประเภท |
|-------|------|--------|--------|
| **1** | **B-7** | data ครบแล้ว · ไม่แตะโค้ด | verify sign-off |
| **2** | **B-6 partial** | FT-VERIFY manual ผ่าน · ปิด partial ก่อนขยาย Rare | verify + optional Rare ทีหลัง |
| **3** | **B-2 / B-4 / B-5 partial** | gather node ทำงาน · ปิด partial ก่อน Rare drop | verify manual FarmZone |
| **4** | **B-1a** | Rare WC02 equip + 1×1 + Well | ✅ **OFFICIAL CLOSE** 2026-05-30 |
| **5** | **B-1b** | WC02 1×3 + summer + facade + wear | ✅ **OFFICIAL CLOSE** 2026-05-30 |
| **6** | **B-8a** | Rod equip gate + wear + FishingAction | ✅ **OFFICIAL CLOSE** 2026-05-30 |
| **7** | **B-8b** | FI ids + winter hint EN | ✅ **OFFICIAL CLOSE** 2026-05-30 |

---

## ✅ Audit Checklist — STOP (ยังไม่ implement)

```
[x] อ่าน design v1.3 Phase B (B-1–B-8)
[x] ไล่ไฟล์ Farm/ + Fishing/ vs ตาราง design
[x] บันทึก partial vs blocked vs verify-only
[x] ยืนยัน B-6 ใช้ free-form (ไม่ grid) — FT-VERIFY
[x] ยืนยัน B-7 ทำแล้วที่ [5a] FE-9 + FT-VERIFY
[x] B-7 OFFICIAL VERIFY — data + tests (2026-05-30)
[x] B-6 partial §B OFFICIAL VERIFY — FT-VERIFY 29/05 + re-verify มิ้ว 2026-05-30 (หลัง §A wear)
[x] B-2/B-4/B-5 partial §B OFFICIAL VERIFY — FT-2 29/05 + re-verify มิ้ว 2026-05-30 (หลัง §A wear)
[x] B-1a/B-1b OFFICIAL CLOSE · B-8a/B-8b OFFICIAL CLOSE — 2026-05-30
[x] §B PARTIAL OFFICIAL CLOSE — อ้าง manual 29/05 + re-verify 30/05 · **ไม่ manual ซ้ำ**
```

---

## 🛑 STOP §B-AUDIT — 2026-05-30

```
§A OFFICIAL CLOSE: EM 882/882 · PM 44/44
Audit: B-7 verify · B-6/B-2/B-4/B-5 partial · B-1/B-8 partial · B-3 ✅ 2026-05-31
Code changes: NONE (audit gate only)
```

**ถัดไป:** **B-1 extend** หรือ **B-8** implement

---

## 🛑 STOP §B-7 — ✅ OFFICIAL VERIFY 2026-05-30

### Audit (ไม่แตะโค้ด)

| ตรวจ | หลักฐาน | ผล |
|------|---------|-----|
| FP001 ไม่ขาย | `BuildingDB.json` L716 `"npcBuyPrice": 0` | ✅ |
| Building Shop กรอง | `NpcShopPanel.cs` L174 `npcBuyPrice > 0` | ✅ FP001 ไม่เข้ารายการ |
| EditMode | `FarmEquipmentFe9NpcShopTests.Fe9_FarmPlot_NotBuyableFromBuildingShop` | ✅ |
| EditMode | `FarmEquipmentRegValidationTests.Reg_LegacyMineralsAndDeprecatedItems_Preserved` | ✅ |
| [5a] FE-9.4 | [`FarmEquipment_FE9_VERIFY_Checkpoint.md`](../FarmEquipment_Craf/FarmEquipment_FE9_VERIFY_Checkpoint.md) | ✅ |
| FT-VERIFY manual | [`FarmTools_FreeformTilling_VERIFY_Checkpoint.md`](FarmTools_FreeformTilling_VERIFY_Checkpoint.md) #1 | ✅ |

> **หมายเหตุ design vs runtime:** design v1.3 ระบุ touch `NpcShopData.json` — งานจริงใช้ **`BuildingDB.json` + filter ร้านเดิม** · `NpcShopData.json` **ไม่มี FP001** · ไม่ต้องแก้ไฟล์เพิ่ม

```
Code changes: NONE
EditMode: Fe9_FarmPlot_NotBuyableFromBuildingShop + Reg FP001 assert (within 882/882)
Manual: optional — เปิด Building Shop ยืนยันไม่มี Farm Plot (FT-VERIFY ผ่านแล้ว)
```

---

## หมายเหตุ FT-2 (29/05) + §B re-verify (30/05) — B-2 / B-4 / B-5

| §B | Runtime | Manual 29/05 | Re-verify 30/05 (หลัง §A) |
|----|---------|--------------|---------------------------|
| B-2 Rock + Shovel | `FarmGatherNode` + `StoneOre` | ✅ มิ้ว (chat backup) | ✅ มิ้ว |
| B-4 Tree + Axe | `FarmGatherNode` + `WoodLog` | ✅ มิ้ว | ✅ มิ้ว |
| B-5 Grass + Sickle | `FarmGatherNode` + `WildGrass` | ✅ มิ้ว | ✅ มิ้ว |

---

## 🛑 STOP §B-2/4/5 — ✅ partial OFFICIAL VERIFY 2026-05-30

### Manual re-verify (มิ้ว · หลัง §A-5 wear + durability bar)

```
[x] Main/Forest: เข้า node สีต่าง ๆ → [E] Chop / Mine / Cut
[x] RMB Shovel/Axe/Sickle → E เก็บ → popup + ของเข้ากระเป๋า
[x] ผิดเครื่องมือ → "Need a …"
[x] 3 ครั้ง → node หาย · durability bar ลด
```

```
Code changes: NONE
EditMode: FarmGatherRulesTests + FarmGatherDepletionStoreTests (within 882/882)
Manual: มิ้ว sign-off 2026-05-30 · อ้าง FT-2 29/05 + §A wear path
ช่องว่าง design คงไว้: ShovelAction/AxeAction/SickleAction facade · Rare drop · item id MT-ST01/MT008/MT-GR01
```

**🛑 STOP — ถัดไป:** **§B B-6 partial sign-off** (till + clay · FT-VERIFY 29/05)

---

## 🛑 STOP §B-6 — AUDIT + Manual re-verify (2026-05-30)

> **Gate ประเภท:** verify-only · **Code changes: NONE** (audit 30/05)
> **หลักฐานเดิม:** FT-VERIFY manual 29/05 · C-1 manual B-3 (ขุด) · §A manual RMB Hoe
> **ต้อง re-verify หลัง §A:** equip ผ่าน `FarmToolSystem` + `FarmToolDurabilityWearBridge` (เหมือน B-2/4/5)

### Audit — runtime path (ไม่แตะโค้ด)

| ตรวจ | หลักฐาน | ผล |
|------|---------|-----|
| Bootstrap Main | `WorldFarmRuntimeBootstrap.cs` → spawn `WorldFarmTillController` | ✅ |
| Equip gate | `FarmToolSystem.IsEquippedTool` + `ResolveEquippedGatherOutcome("Hoe")` | ✅ §A |
| Clay + popup | `FarmPlotHeroBagBridge.AddHarvest` → `FarmHarvestItemPickupBridge` | ✅ P1-A |
| Durability wear | `FarmToolDurabilityWearBridge.ApplyWear` + Hand bar refresh | ✅ §A-5 |
| Wrong tool / broken | `ErrorToastBridge.Show` (~2s) | ✅ FT-VERIFY |
| กันขุดซ้ำ | `tilledCells` + "Already tilled here" | ✅ |
| Priority | `TillCandidatePriority = -50` (gather/NPC ชนะ) | ✅ |
| EditMode | `WorldFarmTileRulesTests` · `FarmToolSystemTests` · `FarmToolDurabilityWearBridgeTests` | ✅ 882/882 |

### Manual re-verify — ✅ มิ้ว 2026-05-30 (หลัง §A)

```
[x] 1. Main · พื้นโล่ง: RMB Hoe → เห็น [E] Till
[x] 2. E ขุดครั้งแรก → ช่องน้ำตาล + ItemPickupPopup Clay +1 + durability bar ลด
[x] 3. E ช่องเดิมซ้ำ → "Already tilled here"
[x] 4. สวม Axe/Shovel → ไม่ Till บนพื้นโล่ง
```

---

## 🛑 STOP §B-6 — ✅ partial OFFICIAL VERIFY 2026-05-30

```
Code changes: NONE
EditMode: WorldFarmTileRulesTests + FarmToolSystemTests + wear bridge (within 882/882)
Manual: มิ้ว sign-off 2026-05-30 · อ้าง FT-VERIFY 29/05 + §A equip/wear path
ช่องว่าง design คงไว้: HoeAction facade · Rare Hoe 3-cell · item id MT-CL01 (runtime = Clay)
```

**🛑 STOP §B-8** — ✅ OFFICIAL CLOSE 2026-05-30 → [`FarmEnhancement_B8_VERIFY_Checkpoint.md`](FarmEnhancement_B8_VERIFY_Checkpoint.md)

---

## 🛑 STOP §B-1 — ✅ OFFICIAL CLOSE 2026-05-30

> B-1a: [`FarmEnhancement_B1a_VERIFY_Checkpoint.md`](FarmEnhancement_B1a_VERIFY_Checkpoint.md) · B-1b: [`FarmEnhancement_B1b_VERIFY_Checkpoint.md`](FarmEnhancement_B1b_VERIFY_Checkpoint.md)

```
EditMode: 892/892 · PlayMode: 44/44
Manual: มิ้ว sign-off 2026-05-30 (Rare 1×3 · WC01 · summer charge · wear · WF-LOOP)
```

---

## B-2 / B-4 / B-5 / B-6 — ปิดจบได้ไหม?

### ✅ ปิดจบแล้ว (scope ปัจจุบัน) — **SCOPED OFFICIAL CLOSE**

| ข้อ | สถานะ |
|-----|--------|
| Common tool + gather/till + popup + wear | ✅ runtime 29/05 |
| Re-verify หลัง §A (equip bar · wear) | ✅ มิ้ว 30/05 |
| EditMode (`FarmGatherRulesTests` · `WorldFarmTileRulesTests`) | ✅ 900/900 |
| **ต้อง manual ซ้ำไหม?** | **ไม่** — อ้าง FT-2 / FT-VERIFY + re-verify 30/05 |

> **SCOPED OFFICIAL CLOSE** = ปิด gate สำหรับ **เครื่องมือ Common + path ที่มีอยู่** (node gather · free-form till) — เทียบ B-7 verify-only หรือ B-1 ก่อนขยาย Rare

### ⏳ ยังไม่ปิด (design v1.3 เต็ม 100%) — ต้อง sub-gate ใหม่

| Gate | สิ่งที่ยังขาด | ไฟล์ใหม่ (แนะนำ) | Manual หลัง implement |
|------|--------------|------------------|----------------------|
| **B-2b** | Rare Shovel · 20% IronOre · id map `GatherStone` | `ShovelAction.cs` · `FarmGatherRareDropRules.cs` | ขุดหินด้วย RareShovel |
| **B-4b** | Rare Axe · 15% RareWood | `AxeAction.cs` · rules ใน gather bridge | ตัดไม้ Rare |
| **B-5b** | Rare Sickle · 10% SpecialFiber | `SickleAction.cs` · rules ใน gather bridge | ถางหญ้า Rare |
| **B-6b** | Rare Hoe · **3 ช่องแนวนอน** · Clay 2× | `HoeAction.cs` · `HoeAreaRules.cs` (แบบ WC 1×3) | RMB RareHoe → till 3 tile |

**หมายเหตุ:** facade (B-xa) ทำได้แบบ thin delegate ไป `FarmGatherNode` / `WorldFarmTillController` — **ไม่ rewrite** ระบบเดิม (ยึดแบบ `WateringCanAction` · `FishingAction`)

### สรุปคำตอบมิ้ว

```
[x] B-2/4/5/6 Common path — SCOPED OFFICIAL CLOSE (29/05 + 30/05) · ไม่ manual ซ้ำ
[ ] B-2b/4b/5b/6b Rare + facade — gate ถัดไป (optional · หลัง §C หรือคู่ขนาน)
```

---


> **กันสับสน:** §B partial sign-off = **ปิด gate เอกสาร** · **ไม่ใช่** manual ใหม่ — runtime 29/05 + re-verify 30/05 ครบแล้ว

### สรุป gate §B

| Gate | สถานะ | Manual หลักฐาน |
|------|--------|----------------|
| **B-1a / B-1b** | ✅ OFFICIAL CLOSE | มิ้ว 30/05 |
| **B-2 / B-4 / B-5** | 🟡 → ✅ **SCOPED OFFICIAL CLOSE** | **FT-2 29/05** + re-verify 30/05 |
| **B-6** | 🟡 → ✅ **SCOPED OFFICIAL CLOSE** | **FT-VERIFY 29/05** + re-verify 30/05 |
| **B-7** | ✅ OFFICIAL VERIFY | FT-VERIFY 29/05 + tests 30/05 |
| **B-8** | ✅ OFFICIAL CLOSE | มิ้ว 30/05 |
| **B-3** | ✅ OFFICIAL CLOSE 2026-05-31 | มิ้ว manual · EM 997/997 |

### ช่องว่างที่ defer → sub-gate B-2b/4b/5b/6b (ไม่ block §B partial close)

- Rare tool bonus + `*Action.cs` facade (thin delegate)
- item id alias design (`GatherStone`/MT-ST01 vs runtime `StoneOre`/`Clay`)
- ~~B-3 Shovel รื้อ Decoration~~ → ✅ 2026-05-31

### Regression ณ ปิด §B

```
EditMode: 900/900 · PlayMode: 44/44
Code changes รอบ partial close: NONE (doc sign-off only)
```

**🛑 STOP §B** — ✅ PARTIAL OFFICIAL CLOSE 2026-05-30 · **§C-3 ✅ OFFICIAL CLOSE** · **§C-4 ✅ OFFICIAL CLOSE** · ถัดไป **§C-5**
