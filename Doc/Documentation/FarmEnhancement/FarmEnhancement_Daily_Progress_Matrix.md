# Farm Enhancement — Daily Progress Matrix (กันสับสน / กันทำซ้ำ)

> **สร้าง:** 2026-05-30 · branch `pr-1`
> **จุดประสงค์:** แยกชัดว่า **29/05 ทำอะไรปิดแล้ว** vs **30/05 ทำอะไรเพิ่ม** — ไม่ต้อง implement/verify ซ้ำ
> **แหล่งอ้างอิง:** chat backup `backup/cursor-chat-2026-05-29` · checkpoint docs ในโฟลเดอร์นี้
> **แผนรวม:** [`FarmEnhancement_Integration_Checkpoints.md`](FarmEnhancement_Integration_Checkpoints.md)

---

## อ่านเร็ว — อย่าทำซ้ำ

| ถ้าคิดว่า… | ความจริง |
|-----------|----------|
| "ยังไม่ได้ทำ gather nodes" | ✅ **FT-2 29/05 + §B B-2/4/5 SCOPED OFFICIAL 30/05** — ไม่ implement ซ้ำ |
| "ยังไม่ได้ขุดดิน free-form" | ✅ **FT-VERIFY 29/05 + §B B-6 SCOPED OFFICIAL 30/05** |
| "ยังไม่ได้ทำ gather nodes" | ✅ **FT-2 29/05 + §B B-2/4/5 SCOPED OFFICIAL 30/05** |
| "ยังไม่ได้ขุดดิน free-form" | ✅ **FT-VERIFY 29/05 + §B B-6 SCOPED OFFICIAL 30/05** |
| "B-2/4/5/6 ยัง partial" | ✅ **SCOPED OFFICIAL CLOSE** (Common) · Rare = B-2b/4b/5b/6b ถัดไป |
| "ยังไม่ได้ปลูก/รดน้ำ" | ✅ **C-1 + C-2 OFFICIAL CLOSE 29/05** |
| "ยังไม่ได้ equip tool / durability bar" | ✅ **§FPF + §A OFFICIAL CLOSE 30/05** — ต่างจาก FT-VERIFY (detail panel เท่านั้น 29/05) |
| "B-7 ยังไม่ verify" | ✅ **OFFICIAL VERIFY 30/05** — ไม่ต้องแก้ BuildingDB อีก |
| "§B partial ยังไม่ปิด" | ✅ **PARTIAL OFFICIAL CLOSE 30/05** — manual 29/05 + re-verify 30/05 ครบ · **ไม่ต้องทำซ้ำ** |
| "§C-3 Animals / UI ยังไม่ปิด" | ✅ **C-3a + C-3 UI OFFICIAL CLOSE 30/05** · C-3b context menu = defer |

---

## 📅 29 พ.ค. 2026 — งานที่ทำ + ปิด gate แล้ว

> รอบ **machine migration** · โค้ดหลักฟาร์มใหม่ · manual sign-off มิ้วในวันเดียวกัน

| Gate / ชื่อ | ทำอะไร | EditMode | Manual | เอกสาร |
|-------------|--------|----------|--------|--------|
| **FT-2** | Gather nodes (Tree/Rock/Grass/Clay) · spawn runtime · E เก็บ · 3 ครั้งหาย · respawn ตามวัน | `FarmGatherRulesTests` ✅ | ✅ มิ้ว 29/05 — ซื้อเครื่องมือ → E → ของเข้ากระเป๋า · 3 ครั้ง node หาย | *(chat L14423–14425 · ไม่มีไฟล์ checkpoint แยก — อ้าง matrix นี้)* |
| **FT-VERIFY** | FP001 ออกจากร้าน · **free-form till** (`WorldFarmTillController`) · toast ผิดเครื่องมือ · durability ใน item detail | **801/801** | ✅ 5/5 มิ้ว | [`FarmTools_FreeformTilling_VERIFY_Checkpoint.md`](FarmTools_FreeformTilling_VERIFY_Checkpoint.md) |
| **C-1** | RMB seed · ปลูกบน `WorldFarmTile` (Tilled) | **807/807** | ✅ 8/8 + B-9 proxy | [`FarmActivePlanting_C1_VERIFY_Checkpoint.md`](FarmActivePlanting_C1_VERIFY_Checkpoint.md) |
| **C-2** | Equip WateringCan · รดน้ำ · เก็บเกี่ยวบน free-form tile | **814/814** | ✅ มิ้ว | [`FarmWorldTile_WaterHarvest_C2_VERIFY_Checkpoint.md`](FarmWorldTile_WaterHarvest_C2_VERIFY_Checkpoint.md) |
| **WF-LOOP** | ขุด → ปลูก → รด → เก็บ (loop ครบ) | (รวมใน C-1/C-2) | ✅ | Integration Checkpoints § overview |

### ไฟล์โค้ดหลักที่เกิด 29/05 (ไม่ต้องสร้างใหม่)

| ระบบ | ไฟล์ |
|------|------|
| Gather | `FarmGatherRules.cs` · `FarmGatherNode.cs` · `FarmGatherRuntimeBootstrap.cs` · `FarmGatherRuntimeSpawner.cs` · `FarmGatherDepletionStore.cs` |
| Till | `WorldFarmTillController.cs` · `WorldFarmTile.cs` · `WorldFarmTileRules.cs` |
| Plant / Water | `ActivePlantingSystem.cs` · `ActiveSeed*.cs` · `ActiveWateringSystem.cs` · bridges ที่เกี่ยว |
| Tool equip (รุ่นแรก) | `ActiveFarmToolEquipBridge.cs` · `FarmToolEquipRules.cs` |

> ⚠️ **ยกเลิกแล้ว:** `WorldFarmTileSpawner.cs` (grid) — แทนด้วย free-form till ตาม FT-VERIFY

---

## 📅 30 พ.ค. 2026 — งานที่ทำเพิ่ม (ไม่ซ้ำกับ 29/05)

| Gate / ชื่อ | ทำอะไร | ไม่ใช่การทำซ้ำของ… |
|-------------|--------|-------------------|
| **[5a] FarmEquipment_Craft** | §FE-PF → §REG · ItemDB/shop/recipes data | FT-2 gather **logic** (data layer แยก) |
| **§FPF** | `ItemType.FarmTool/Seed` · RMB priority bridge · `animalAffection[]` field · `FarmToolSubType` | FT-VERIFY equip แบบเก่า — ** formalize กติกา RMB** |
| **§A A-1** | `FarmToolSystem` + dispatch (LMB till/gather/water gate) | FT-2/FT-VERIFY interaction — **รวมศูนย์ dispatch** |
| **§A A-2** | Hand slot บน bag [I] · layout · click unequip | Q panel tool slot 29/05 — **UI ชั้นใหม่บน [I]** |
| **§A A-5** | Durability bar สี · wear bridge · detail broken warning | FT-VERIFY durability **บรรทัดเดียวใน detail** — **bar + refresh หลัง wear** |
| **§B audit** | แผนที่ B-1–B-8 vs โค้ดจริง · ไม่ implement | — |
| **§B B-2/4/5 partial** | OFFICIAL VERIFY gather หลัง §A (0 code) | FT-2 29/05 |
| **§B B-6 partial** | OFFICIAL VERIFY till หลัง §A (0 code) | FT-VERIFY 29/05 |
| **§B B-7** | OFFICIAL VERIFY FP001 ไม่ขาย (data + tests · 0 code) | FT-VERIFY manual #1 |
| **§B B-1 / B-8** | OFFICIAL CLOSE watering + fishing | implement ใหม่ 30/05 |
| **§C-3a** | Feed Active · pen cap 4 · E/Barn feed · pen visual | ไม่ซ้ำ FT-2 gather |
| **§C-3 UI** | Animals tab picker · shop scroll UX | ไม่ซ้ำ C-3a feed logic |
| **§C-4** | Affection · hearts · unfed decay · save bridge · Stardew summary | ไม่ซ้ำ C-3 feed |

**Regression 30/05:** EditMode **882/882** → **900/900** (หลัง §B-8) → **917/917** (หลัง §C-3 UI) → **929/929** (หลัง §C-4) → **936/936** (หลัง §C-5) → **942/942** (หลัง §C-5b) → **952/952** (หลัง §D-1) → **958/958** (หลัง §D-2 + Main farm area) · PlayMode **44/44**

### 30/05 (ต่อ) — §B gather re-verify

| Gate | Manual มิ้ว |
|------|-------------|
| **§B B-2/4/5** | Main/Forest node [E] · RMB tool → gather + popup · wrong tool · 3× deplete + durability bar |

---

## แผนที่: งาน 29/05 → ชื่อใน Design v1.3 §B

| Design §B | งาน runtime 29/05 | Gate 29/05 | §B formal (30/05 audit) |
|-----------|-------------------|------------|-------------------------|
| B-6 till + Clay | `WorldFarmTillController` | ✅ FT-VERIFY manual | ✅ **SCOPED OFFICIAL 30/05** |
| B-2 Shovel / Rock | `FarmGatherNode` Rock | ✅ FT-2 manual | ✅ **SCOPED OFFICIAL 30/05** |
| B-4 Axe / Tree | `FarmGatherNode` Tree | ✅ FT-2 manual | ✅ **SCOPED OFFICIAL 30/05** |
| B-5 Sickle / Grass | `FarmGatherNode` Grass | ✅ FT-2 manual | ✅ **SCOPED OFFICIAL 30/05** |
| B-7 ไม่ขาย FP001 | `BuildingDB` npcBuyPrice:0 | ✅ FT-VERIFY manual | ✅ **OFFICIAL VERIFY 30/05** |
| B-1a Rare WC02 1×1 | WC01 1×1 ใน C-2 | ✅ manual มิ้ว | ✅ **OFFICIAL CLOSE 30/05** |
| B-1b WC02 1×3 + summer | ✅ manual มิ้ว | ✅ manual มิ้ว | ✅ **OFFICIAL CLOSE 30/05** |
| B-8 Fishing | B-8a+B-8b | — | ✅ **OFFICIAL CLOSE** 2026-05-30 |
| **§C-3a** Feed Active + pen cap | bridges/rules | EM **917/917** | ✅ **OFFICIAL CLOSE** 2026-05-30 |
| **§C-3 UI** Animals picker + shop scroll | `FarmAnimalsTab*` · `NpcShopPanelScrollBridge` | EM **917/917** | ✅ **OFFICIAL CLOSE** 2026-05-30 |
| **§C-4** Affection · hearts · decay · save | `AnimalAffection*` · polish bridges | EM **929/929** | ✅ **OFFICIAL CLOSE** 2026-05-30 |
| **§C-5** Affection → Production · warehouse persist | `AnimalAffectionProduction*` · `WarehouseStoragePersistRules` | EM **936/936** | ✅ **OFFICIAL CLOSE** 2026-05-30 |
| **§C-5b** Save & Quit → Play คืนตำแหน่งฮีโร (Barn + farm tile) | `PlayerPositionPendingRestoreBridge` (+ barn bridges) | EM **1000/1000** | ✅ **OFFICIAL CLOSE** 2026-05-30 · **Re-verify** 2026-05-29 |
| **§B รวม** | partial close | 29/05 runtime + 30/05 formal | ✅ **PARTIAL OFFICIAL CLOSE** 2026-05-30 |
| **§D-1** FarmDecorationSystem grid place/remove | `FarmDecorationSystem` · bridges | EM **952/952** | ✅ **OFFICIAL CLOSE** 2026-05-30 |
| **§D-1b** Main = farm play area (Stardew-style) | `MainFarmPlayAreaRules` · `MainSceneFarmZoneBootstrap` | EM **958/958** | ✅ **OFFICIAL CLOSE** 2026-05-30 |
| **§D-2** FarmDecorationPanel Tab + house close | `FarmDecorationPanel*` · `FarmDecorationPanelHouseInteriorScopeRules` | EM **958/958** | ✅ **OFFICIAL CLOSE** 2026-05-30 |
| **§D-3** ItemDB 21 decorations | verify [5a] | EM **958/958** | ✅ **OFFICIAL CLOSE verify-only** 2026-05-30 |
| **§D-5** FarmLightController | GameClock-only · 20:00/06:00 | EM **987/987** | ✅ **OFFICIAL CLOSE** 2026-05-31 |
| B-3 Shovel deco | LMB รื้อ → Tab | EM **997/997** | ✅ **OFFICIAL CLOSE** 2026-05-31 |
| WorldFarmTile save | `worldFarmTiles[]` | EM **997/997** | ✅ **OFFICIAL CLOSE** 2026-05-31 |
| **§REG** Farm Enhancement regression | `FarmEnhancementRegValidationTests` + manual | EM **1005/1005** · PM **44/44** | ✅ **OFFICIAL CLOSE [5b]** 2026-05-29 |

### ช่องว่างที่ **defer** → sub-gate B-2b/4b/5b/6b

- Rare tool bonus · `*Action.cs` facade (thin delegate)
- ~~B-3 Shovel รื้อ Decoration~~ → ✅ 2026-05-31

---

## 🛑 ถัดไป (ไม่ทำซ้ำ 29/05)

| ลำดับ | Gate | ประเภท | หมายเหตุ |
|-------|------|--------|----------|
| 1 | ~~**§REG** Farm Enhancement~~ | ✅ OFFICIAL CLOSE 2026-05-29 | [`FarmEnhancement_REG_VERIFY_Checkpoint.md`](FarmEnhancement_REG_VERIFY_Checkpoint.md) |
| 2 | **UI Polish P2 Onboarding** | ถัดไป WORK #7 | [`WORK_Master_Order_After_Hero_v1_0.md`](../Ui%20polish%20and%20onboarding%20design/WORK_Master_Order_After_Hero_v1_0.md) |
| 2 | **C-3b context menu** (shared straw) | defer | |
| 3 | **ตำแหน่งฮีโรหลัง Load (farm tile)** | fix ✅ · manual รอ | [`FarmEnhancement_C5b_PlayerPosition_VERIFY_Checkpoint.md`](FarmEnhancement_C5b_PlayerPosition_VERIFY_Checkpoint.md) |

---

## หลักฐาน FT-2 manual (29/05)

จาก chat backup (มิ้ว sign-off):

```
ไปซื้อเครื่องมือที่ MaterialShop → กลับมากด E
→ ได้วัตถุดิบเข้ากระเป๋า + เก็บ 3 ครั้ง node หาย ผ่านค่ะ
```

EditMode: `FarmGatherRulesTests` + `FarmGatherDepletionStoreTests` — รวมใน baseline **882/882** (30/05)

### Re-verify §B B-2/4/5 (30/05 · มิ้ว · หลัง §A wear)

```
[x] Main/Forest: node สีต่าง ๆ → [E] Chop / Mine / Cut
[x] RMB Shovel/Axe/Sickle → E → popup + ของเข้ากระเป๋า
[x] ผิดเครื่องมือ → "Need a …"
[x] 3 ครั้ง → node หาย · durability bar ลด
```

### Re-verify §B B-6 (30/05 · มิ้ว · หลัง §A wear)

```
[x] RMB Hoe → พื้นโล่ง → [E] Till
[x] E ครั้งแรก → ช่องน้ำตาล + ItemPickupPopup Clay +1 + durability bar ลด
[x] E ช่องเดิม → "Already tilled here"
[x] สวม Axe/Shovel → ไม่ Till บนพื้นโล่ง
```

*อัปเดตเมื่อปิด §C-3 UI OFFICIAL CLOSE 2026-05-30 · ห้ามลบประวัติ 29/05*
