# V9 Targeted Fixes — Batch Report

> **อัปเดท 2026-12-04:** งานทุก batch ที่ปิดอยู่ใน `main` @ `e2a7e1c` แล้ว · EditMode 1624/1624 · PlayMode 50/50 · **บรรทัด "ยังไม่ได้ compile / ห้าม merge" เดิมหมดอายุแล้ว**
> สถานะระบบปัจจุบันให้ยึด [`Project_Systems_Status.md`](Project_Systems_Status.md) · ไฟล์นี้เหลือเป็นบันทึกรายละเอียด batch A–J

อ้างอิง Master Plan V9.1 rev 22 → **rev 63** (บท 18–25) + คำตัดสินเจ้าของ (ล่าสุด: Prompt รอบ 2 / Q1–Q6) · rev 63 ยังไม่อยู่ใน repo — อ่านจากไฟล์แนบ

## สรุปสถานะ

| Batch | Rule | สถานะ | Commit |
| --- | --- | --- | --- |
| A | C01 stamina | ✅ (รอบ 1 default 5→1 · รอบ 2 เป็นค่าคงที่ในโค้ด ไม่แตะ scene) | `0221447`, `17a8816` |
| B | C08 ราคาวัตถุดิบ | ✅ 7 ราคา + Bone→MT009 + AnimalFur | `ba5fb12`, `d7d3af5` |
| H | P0 Save | ✅ เซฟสถานะพัง/tier ทั้ง 2 ระบบอาคาร | `e2141ff`, `6d3c925` |
| D → **D2** | C02 อาแปะ | ✅ **1 หลัง/วัน สุ่ม ไม่ลด tier** (D2 แทน D เดิม) + threshold 5→3 (Q1) | `7f33d4a` → `b7467ca`, `ef66682` |
| C → **C3** | C03 ค่าซ่อม | ✅ maintenance + `floor(0.40 × (ราคาสร้าง + ค่าอัปเกรดสะสม))` สำหรับอาคาร BuildingDB | `1e3fa56`, `2ffbb41`, `802713d` |
| I | C13 รายได้เฉพาะวันเล่นจริง | ✅ รอบ 3: I2 + I1 (ดูหัวข้อ "รอบ 3") | `ca1229d`, `19e43dd` |
| Q2 | ตัวนับวันค้างเดียว | ✅ รอบ 3 | `72ab6ac` |
| J | ตลาด/EXP/replay/AM007 | ✅ รอบ 3: J1, J2 · ◐ J3 (guard + เซฟ + overload ใน MarketSystem; UI ยังไม่ใช้ id) | `4514cf6`, `2aa9128`, `17af86f` |
| E | C05/C06 collision | 📋 รายงานสาเหตุจาก static trace (ยังไม่ได้ดู runtime log จริง) · ไม่ได้แก้ | — |
| F | C04 สเกล | ⏸ รออนุมัติ (รายงานรอบ 1 ด้านล่าง) | — |
| G | C07 อากาศ | ✅ **ปิดแล้ว 2026-12-03** — owner เทสในเกมผ่าน 5 กรณี · ครึ่ง B ย้ายมาเส้นที่ใช้จริงใน FARM-STAM-1 | `c10df1d` |

Rollback: `git revert <commit>` ทีละ batch (ย้อนจากล่าสุด: C3 → Q1 → D2 → C2 → D → B2 → A2 → H)

---

## H — [P0] Save สถานะอาคารพัง + tier

**Trace:** ก่อนแก้ `CityBuildingSystem` (`unlockedBuildingIds`, `buildingTiers`, `damagedBuildingIds`) ไม่ถูกเซฟเลย และอาคาร `BuildingDB` (`BuildingSystem.PlacedBuilding`) ไม่มีสถานะพัง

| ไฟล์ | เปลี่ยน |
| --- | --- |
| `Core/GameSaveFile.cs` | `PlacedBuildingSnapshot.isDamaged` (default false), `.cumulativeInvestGold` (default 0); ใหม่ `CityBuildingStateSnapshot`; `GameSaveFile.hasCityBuildingState` (false), `cityBuildingStates`, `apeSabotageLastDayIndex` (-1) |
| `Core/SaveSystem.cs` 🔒 (อนุมัติ) | +1 บรรทัด capture, +1 บรรทัด apply → `CityBuildingSaveBridge` |
| `Core/CityBuildingSaveBridge.cs` (ใหม่) | เขียน/อ่าน state ของ CityBuildingSystem + day guard |
| `City/CityBuildingSystem.cs` | `CaptureStateForSave` / `RestoreStateFromSave` — ไม่แตะ ledger/inventory (ไม่จ่าย sink/ค่าซ่อม/ประกาศ phase ซ้ำ) |
| `City/BuildingSystem.cs` | `isDamaged`/`cumulativeInvestGold` บน `PlacedBuilding` + copy ตอน capture/restore; `IsPlacedDamaged`, `SetPlacedDamaged`, `CountDamagedForBuildingId` |

**เซฟเก่า:** ฟิลด์ใหม่ทุกตัวมี default · `hasCityBuildingState=false` → ไม่ทับ state เมือง · **ไม่ต้อง migration** (`saveDataVersion` และ signature format ไม่เปลี่ยน)
**เทสต์ใหม่:** `BuildingDamageSaveV9Tests` — เซฟ→โหลด damaged/tier ตรงเดิม, โหลดซ้ำ idempotent, ทองไม่เปลี่ยน/หัวใจไม่หาย, JSON round-trip, legacy JSON โหลดได้
**หมายเหตุ:** commit `e2141ff` เคยมี `LoanApeSabotageDayGuard` (static) — ถูกย้ายเป็น field ของ `CityBuildingSystem` ใน D เพราะ static จะค้างข้ามเทสต์

## A2 — C01 stamina เป็นค่าคงที่

**Trace (ตรงกับ §22.1 rev 22):** เส้นทางตีจริงคือ `PlayerController.TryAttack`; `PlayerCombat` ไม่อยู่ใน scene/prefab ใด
- ลบ `[SerializeField] attackStaminaCost` ออกจาก `PlayerController` และ `PlayerCombat` → ใช้ `PlayerAttackStaminaRules` (ใหม่): `StaminaCostPerConnectedHit = 1`, `ResolveCost(hit) = hit ? 1 : 0`, ต้องมี ≥1 จึงตีได้
- ค่า `attackStaminaCost: 5` ที่ค้างใน 20 scene ไม่มีผลแล้ว (Unity ข้าม field ที่ไม่มีในคลาส) · **ไม่ได้แตะไฟล์ scene**
- เทสต์: EditMode `AttackStaminaCostV9Tests` (เขียนใหม่ทับไฟล์ของ branch นี้เอง — เดิมเช็ก field ซึ่งถูกลบแล้ว), PlayMode `AttackStaminaCostV9PlayModeTests` (ตีโดน 1 ครั้ง −1 พอดี / ตีพลาด 0 ผ่าน `PlayerController.TryAttack` จริง)

## B2 — Bone / AnimalFur

**Drop table ที่อ้าง id ซึ่งไม่มีใน ItemDB (ก่อนแก้):**

| ไฟล์ | id ที่ไม่มี | ถูกอ่านโดยโค้ด? |
| --- | --- | --- |
| `DungeonItemDropTable.csv` | `Bone` (MS004), `AnimalFur` (MS003) | ✅ `DungeonSystem` → **แก้แล้ว** |
| `BossHeartDropTable.csv` | `HEART_T1/2/3` | ✅ แต่เป็นไอเท็มหัวใจที่ inventory จัดการเอง ไม่ใช่ราคาขาย ItemDB — ไม่แตะ |
| `Fixed_Monster_Types.csv` / `Fixed_Boss_Types.csv` / `Fixed_Boss_Event_Table.csv` | `RS002–RS006`, `RP009`, `RP010`, `IS_005` | ❌ ไม่มีโค้ดอ่าน (legacy) — ไม่แตะ |

- `MT009` = Bone ตัวเดียวกัน (`nameEn: "Bone"`, category material) → drop `Bone` → `MT009` (ไม่สร้างไอเท็มซ้ำ)
- เพิ่ม `AnimalFur` (`nameTh ขนสัตว์`, category material, sellPrice 12) ตามรูปแบบ entry ของ MT009 (ไม่มี docId — ไม่ได้ตั้งเอง)
- เทสต์: ทุก ItemId ใน `DungeonItemDropTable` ต้องมีใน ItemDB, ไม่มี id `Bone` ซ้ำ, AnimalFur = 12

## D — C02 อาแปะ (⚠️ SUPERSEDED โดย D2 ในหัวข้อ "รอบ 2" — กฎ "ทุกหลังพร้อมกัน / ลด tier ตั้งแต่วันที่ 7" ถูกยกเลิกแล้ว)

- `LoanApeSabotageExecutor` (ใหม่) = **เส้นทางเดียว** ที่แก้ข้อมูลอาคาร: overdue > 3 → อาคาร BuildingDB ที่วางแล้วทุกหลัง + อาคาร CityBuildingSystem ทุกหลังเป็น damaged พร้อมกัน ไม่ลด tier · หลังที่พังอยู่แล้วไม่ถูกหักซ้ำ · overdue ≥ 7 → tier −1 เฉพาะหลังที่พังก่อนวันนี้ (ต่ำสุด tier 1; อาคาร BuildingDB ลดโดยย้อนแถว `BuildingUpgradeTable` toId→fromId) · กันรันซ้ำวันเดียวกันด้วย `CityBuildingSystem.LastApeSabotageDayIndex` (เซฟแล้ว)
- `CityFinanceSystem` 🔒 (อนุมัติ): day tick เรียก executor แทน `city.ApplyApeSabotage()` สุ่ม 1 หลัง
- `LoanSharkApeCommercialPadSabotageBridge`: เดินเข้าเป็น **ภาพอย่างเดียว** (ตัด `TryApply` ที่เคยทำลายข้อมูลซ้ำอีกทาง)
- `LoanDelinquencyActionRules.ShouldRunApeSabotage`: `>=` → `>` (ค่าคงที่ 3 เท่าเดิม)
- `CityBuildingSystem.ApplyApeSabotage*`: ไม่ลด tier ครั้งแรกอีกต่อไป
- เทสต์ใหม่ `LoanApeSabotageV9Tests`: overdue 3 ไม่พัง, overdue 4 พังครบ 1/5/20 หลังไม่ลด tier, รวมอาคารหัวใจ, วันเดียวกันรันซ้ำไม่มีผล, พังแล้วไม่หักซ้ำ, ≥7 ลด tier เฉพาะหลังเก่า, overdue 0 = ไม่มีเหตุการณ์
- ⚠️ **ยังไม่ได้เปลี่ยน `apeSabotageThresholdDays` 5→3** — ดู Q1 · ผลตอนนี้ในเกม: ทางข้อมูลจะเริ่มทำงานเมื่อ `DelinquentDays > 5` (วันที่ 6) ส่วนป้ายเตือน/ภาพอาแปะเดินเข้า (streak) เริ่มวันที่ 4

### เทสต์เดิมที่แก้ค่าคาดหวัง (ตามที่เจ้าของอนุมัติ — แก้เฉพาะค่า ไม่ลบ/ไม่หย่อน)

| เทสต์ | เดิม | ใหม่ | เหตุผล |
| --- | --- | --- | --- |
| `LoanDelinquencyStreakBridgeTests.Refresh_IncrementsStreakWhenInstallmentNotPaid` | streak 3 → `ShouldRunApeSabotage` IsTrue | IsFalse | กติกาใหม่ "เกิน 3 วัน" = วันที่ 4 |
| `CityBuildingApeSabotageScopeTests.ApplyApeSabotage_OnlyHitsCommercialPadBuilding` | `WATCH_TOWER` IsFalse (ไม่พัง) | IsTrue | กติกาใหม่ อาแปะทำทุกหลังพร้อมกัน (ชื่อเทสต์ยังเป็นชื่อเดิม เพราะอนุญาตแก้แค่ค่า) |
| `CommercialPadApeSabotageBridgeTests` | — | ไม่ได้แก้ | helper เดิมยังทำงานเหมือนเดิม ไม่ขัดกติกาใหม่ |
| `WorldMovementObstacleColliderSizeRulesTests.ResolveSolidLocalSize_UnitSprite_HugsSprite` | — | ไม่ได้แก้ | Batch E ยังไม่ให้แก้ |

## C2 — ค่าซ่อม 40% (เฉพาะอาคาร BuildingDB) — สูตรที่ถูก: `floor(0.40 × (ราคาสร้าง + ค่าอัปเกรดสะสม))` (ดู C3)

- `cumulativeInvestGold` = `npcBuyPrice` ตอนวาง + `goldCost` ทุกครั้งที่อัปเกรด (ไม่รวมหัวใจ) · ลด tier จากอาแปะ → หักค่าอัปเกรดแถวนั้นออก · เซฟเก่า (0) → ใช้ `npcBuyPrice` ของ id ปัจจุบัน (สมมติฐาน ดู Q4)
- `repairCost = floor(0.40 × cumulativeInvest)` โดย `cumulativeInvest = ราคาสร้าง + ค่าอัปเกรดสะสม` (วงเล็บครอบผลรวม; C3 เปลี่ยนเป็น `BuildingSystem.RepairInvestPercent = 40` คิดเป็นจำนวนเต็ม) · `TryRepairPlaced` จ่ายผ่าน Ledger `BuildingRepair` ทีละหลัง ไม่มีดอกเบี้ย · ซ่อมซ้ำ = no-op (ไม่หักซ้ำ, รวมหลังโหลดเซฟ)
- ระหว่างพัง: ไม่หัก opex รายชั่วโมง (`HandleHourChanged`), รายได้ AM007 (กลางคืน) / AM009 (ครอบครัว) ไม่นับหลังที่พัง
- UI: ใช้ปุ่มเดิมใน `CommercialPadPlacedBuildingPanel` — ถ้าพังจะแสดง `Repair (xG)` แทน Upgrade (ไม่เพิ่ม prefab/scene wiring)
- `CityBuildingSystem` (อาคารหัวใจ) ยังใช้ `BuildingRepairCosts.csv` เดิม → เทสต์เดิม 100/80 ไม่ถูกแตะ
- เทสต์ใหม่ `BuildingRepairCostV9Tests`: 10,000→4,000, 3,000→1,200, 50,000→20,000, floor, รวมค่าอัปเกรด, เงินไม่พอซ่อมไม่ได้, ซ่อมทีละหลัง, legacy fallback, พังไม่เสีย opex

## E — Collision: ทำไม solid ของ NPC ร้านค้า "ไม่ทำงาน" (static trace, **ยังไม่ได้ดู runtime log จริง**)

ใน repo ไม่มี log runtime ที่ commit ไว้ (`NcDiagnostic.txt` ถูก gitignore) จึงไล่จากโค้ดเท่านั้น:

1. ชื่อที่ audit เจอ (`NpcShopSeedMerchant`, `…Livestock…`, `…Material…`, `…Building…`) มีอยู่**เฉพาะใน `Main.unity`** และถูก `MainSceneContentCleanup` (AfterSceneLoad) ปิดด้วย `SetActive(false)` (ร้านจริงย้ายไป CityIndoor = `ShopArea_*` และ ShopInterior spawn)
2. `WorldMovementTagColliderBootstrap.ApplyAllTagsInActiveScene` ไล่ทุก Transform **รวม inactive** (`GetComponentsInChildren(true)`) → `IsSolidObject` คืน true เพราะเป็น actor root → ได้ `tag='Solid'`
3. แต่ `WorldMovementActorColliderBridge.EnsureOnType<T>()` ใช้ `FindObjectsByType<T>(FindObjectsSortMode.None)` ซึ่ง**ไม่รวม inactive** → ไม่สร้าง child `MovementBlockCollider`
4. `NcBlockingDiagnostic.DumpVisibleObstacleCoverage` ใช้ `FindObjectsInactive.Include` → พิมพ์ merchant ที่ซ่อนอยู่ด้วย → `block=<none>`

**สมมติฐานหลัก:** `tag='Solid' block=<none>` ของ `NpcShop*Merchant` เป็น **false positive ของ diagnostic** (วัตถุถูกปิดอยู่ ผู้เล่นชนไม่ได้อยู่แล้ว) ไม่ใช่ช่องโหว่ที่ผู้เล่นเดินทะลุได้จริง
**ที่ต้องยืนยันด้วย log จริง:** (ก) ใน dump เพิ่ม/ดูค่า `activeInHierarchy` ของบรรทัด `NpcShop*Merchant`; (ข) รัน dump ใน CityIndoor ใกล้ `ShopArea_Seed` และใน ShopInterior ใกล้ NPC ที่ spawn — ต้องเห็น `block=(…)` ไม่ใช่ `<none>`; (ค) ถ้า ShopInterior/CityIndoor ยังเป็น `<none>` สาเหตุที่สองที่ต้องดูคือ timing: rescan เป็นระยะ (`WorldMovementPlacedContentWatchHost`) ทำงานเฉพาะ Main และเฉพาะตอนจำนวนคอกเปลี่ยน
ไม่ได้แก้โค้ด collision · `TemporarilyDisableNc` ยังเป็น `false` · Rescan 0.5s ไม่ได้แตะ

## F — สเกล (รออนุมัติ, รายงานรอบ 1)

PPU: `CraftingStationWorldMarkerRules.PixelsPerUnit` 1 · `UtilityBuildingPlacementVisualRules.SpritePixelsPerUnit` 1 · `CommercialPadPlacedBuildingVisualRules.SpritePixelsPerUnit` 32 · Ape placeholder 64 (+scale 3.5) · scale ฮาร์ดโค้ด: `BarnAnimalProductPickup` 1.35, `WinterForestDeerInteract` 1.45, `LakeNolandShopInteriorRules` 1.35, `SceneSetupTool` House 1.5, `LoanSharkApeCommercialPadSabotageBridge` 3.5 (runtime ทั้งหมด 29 จุดที่ไม่ใช่ 1)

## G — อากาศ (รออนุมัติ)

เสนอเพิ่มตัวคูณเดียวใน `PlayerController.FixedUpdate`: `* WeatherMovementSpeedRules.GetOutdoorSpeedMultiplier()` (ไฟล์ใหม่อ่าน `WeatherSystem.CurrentWeather` ตาม §20.6; ในอาคาร/ดันเจี้ยน = 1.0) ไม่แตะ collision

---

## ข้อจำกัดที่ทราบ / ความเสี่ยง

- **ยังไม่ compile / ยังไม่รันเทสต์** — ต้องรัน EditMode + PlayMode เต็มชุดก่อนพิจารณา
- Batch D แก้ 7 ไฟล์โค้ด (+ลบ 1) และ C2 แก้ 4 ไฟล์โค้ด + 1 เทสต์ (เกินเกณฑ์ ~5 ไฟล์ใน D เพราะต้องรวมสองเส้นทางพร้อมกัน ไม่งั้นจะ push ระบบที่ integrate ไม่ครบ)
- อาคารที่พังยังให้บัฟ/synergy/คะแนนเมืองตามปกติ (§21.3 พูดถึงรายได้/opex เท่านั้น)
- อาคาร BuildingDB นอก commercial pad (FP001, AF001, UT*, WT*) ถูกทำให้พังตามกติกา 38 รหัส แต่**ยังไม่มีปุ่มซ่อม**ใน UI ของมัน (ซ่อมได้ผ่าน `BuildingSystem.TryRepairPlaced` เท่านั้น)
- เซฟเก่าที่มี `Bone` อยู่ในกระเป๋า (ดรอปก่อนแก้) ยังเป็น id `Bone` (ไม่มีราคา) — ไม่ได้ทำ migration เพราะต้องแตะ `InventorySystem` 🔒

## คำถามถึงเจ้าของ (รอบก่อน — ตอบแล้วใน Prompt รอบ 2: Q1 อนุมัติ, Q2 ทำเป็นแผน, Q3 ไม่ตี FP001/AF001, Q4 ยอมรับ, Q5 ใช่, Q6 F/G ยังไม่อนุมัติ)

1. **Q1 (บล็อก D):** `CityFinanceSystemTests.DelinquentMoreThanFiveDays_TriggersApeSabotage` (ไม่อยู่ใน 3 เทสต์ที่อนุมัติ) เช็ก `Assert.Greater(finance.DelinquentDays, 5)` หลัง 6 tick · ถ้า threshold = 3 อาคารจะพังที่ tick 4 → maintenance ของหลังที่พัง = 0 (กฎ §21.3) → `DelinquentDays` ลดเหลือ 2 → เทสต์ล้ม · อนุมัติให้ (ก) เปลี่ยน `apeSabotageThresholdDays` 5→3 **และ** แก้ค่าคาดหวังบรรทัดนั้นเป็น `Assert.AreEqual(2, finance.DelinquentDays)` ไหม (เทสต์ยังเช็ก `IsBuildingDamaged("AMUSEMENT_PARK")` เหมือนเดิม)
2. **Q2:** ตัวนับ "ค้างชำระ" ใช้ `CityFinanceSystem.DelinquentDays` (เพิ่มเมื่อจ่าย installment **หรือ** maintenance ไม่ได้ → อาจ +2/วัน; ลด 1 เมื่อจ่ายครบวันนั้น) แต่ป้ายเตือน/อาแปะเดินเข้าใช้ `LoanDelinquencyStreakBridge` (นับวันที่ไม่จ่ายเองด้วยมือ แม้ระบบหักอัตโนมัติสำเร็จ; เป็น static ไม่ถูกเซฟ) — ต้องการให้ยึดตัวไหนเป็นตัวเดียว
3. **Q3:** 38 รหัสรวม FP001 (แปลงฟาร์ม), AF001 (คอก), UT*/WT* — §21.2 เดิมบอกไม่รวมฟาร์ม/คอก/บ้าน · ตอนนี้ทำตามคำตัดสินข้อ 4 (รวมทั้ง 38) ต้องการตัดกลุ่มไหนออกไหม และต้องการปุ่มซ่อมสำหรับกลุ่มนอก commercial pad ไหม
4. **Q4:** เซฟเก่าไม่รู้ประวัติลงทุน → ใช้ `npcBuyPrice` ของ id ปัจจุบัน (เช่น RS002 = 15,000) แทนการรวม chain (RS001 5,000 + อัปเกรด 12,000 = 17,000) — โอเคไหม
5. **Q5:** อาคารหัวใจ (CityBuildingSystem) ถูกอาแปะทำพังด้วย (ใช้ค่าซ่อม CSV เดิม) — ถูกต้องไหม
6. **Q6:** อนุมัติ F / G หรือยัง และอนุญาตแก้ `ResolveSolidLocalSize_UnitSprite_HugsSprite` เมื่อเริ่ม C05 ไหม

---

# รอบ 2 (Master Plan rev 63 · Prompt รอบ 2)

**ยังไม่ compile และยังไม่รันเทสต์** — environment นี้ไม่มี Unity และไม่มี C# compiler (`dotnet`/`mcs`/`csc` ไม่พบ)

> หมายเหตุความต่างของคำสั่ง: รอบก่อนคำตัดสินเจ้าของระบุ "อาคารทุกหลังพังพร้อมกัน" และ "ลด tier เฉพาะ ≥ 7 วัน" ซึ่ง Batch D ทำตามนั้น · rev 63 §21.2 + Prompt รอบ 2 เปลี่ยนเป็น 1 หลัง/วัน ไม่ลด tier → D2 ยึดกติกาล่าสุดนี้

## D2 — อาแปะ 1 หลังต่อวัน (แทน D) · commit `b7467ca`

| ก่อน (D) | หลัง (D2) |
| --- | --- |
| overdue > 3 → ทุกหลังพังพร้อมกัน | overdue > 3 → **สุ่ม 1 หลัง/วัน** จากอาคารที่ยังไม่พัง |
| ≥ 7 → tier −1 ต่อวัน | **ไม่มีการลด tier เลย** (ลบ `DowngradeDamagedPlacedOneTier`, `DropTierForDamagedBuildings`) |
| เป้าหมาย 38 รหัส | อาคาร BuildingDB ที่มี `incomePerHour > 0` หรือ `opexGold > 0` **ยกเว้น FP001/AF001** (Q3) + อาคารหัวใจทุกหลัง (Q5) → `LoanApeSabotageTargetRules` |

- ผล logic เกิดตอน day tick ใน `CityFinanceSystem.TickDailyFinance` → `LoanApeSabotageExecutor.ExecuteForCurrentDay` (เส้นทางเดียว) · ภาพอาแปะเดินเข้า = visual เท่านั้น (คงจาก D)
- กันรันซ้ำวันเดียวกัน: `CityBuildingSystem.LastApeSabotageDayIndex` (เซฟแล้วจาก H/D — คงไว้)
- พังครบทุกหลังแล้ว → ไม่มีเหตุเพิ่ม (ยังนับว่ารันวันนั้นแล้ว)
- `CityBuildingSystem.ApplyApeSabotage()` กลับเป็นโค้ดเดิมบน main (เรียก `CommercialPadApeSabotageBridge.TryApply`) — ไม่ใช่เส้นทางรายวันแล้ว · `ApplyApeSabotageToBuildingId` ไม่ลด tier และคืนค่าว่างถ้าพังอยู่แล้ว
- VERIFY: RD001–RD003 ไม่มี income/opex ใน BuildingDB → ไม่ถูกตีตามกฎ Q3 (ดู Q8) · UT001–UT004 ก็เช่นกัน

**เทสต์:** `LoanApeSabotageV9Tests` เขียนใหม่ (เทสต์ใหม่ของ branch นี้ ไม่ใช่เทสต์เดิม): overdue 3 ไม่พัง · overdue 4 พัง 1 หลังพอดี ไม่ลด tier (1/5/20 หลัง) · วันถัดไปพังรวมเพิ่มทีละ 1 ไม่ซ้ำหลังเดิม และหยุดเมื่อพังครบ (1/5/20 หลัง) · รันซ้ำวันเดียวกันไม่มีผลแม้ซ่อมแล้ว · อาคารหัวใจถูกตีได้ไม่ลด tier · FP001/AF001 ไม่ถูกตี · ชำระครบ (overdue 0) ไม่มีเหตุการณ์ · RNG ฉีดได้ (`System.Random` seed) จึงไม่ flaky

## Q1 — `apeSabotageThresholdDays` 5 → 3 · commit `ef66682`

- `CityFinanceSystem.cs` 🔒: แก้ **บรรทัดเดียว** (`= 5` → `= 3`, ใช้กับเงื่อนไข `delinquentDays > apeSabotageThresholdDays` ที่มีอยู่แล้ว)

## C3 — ตรวจสูตรค่าซ่อม · commit `802713d`

- โค้ด C2 **ถูกอยู่แล้ว**: `ComputeRepairCost(ResolveCumulativeInvestGold(p))` โดย invest = ราคาสร้าง + ค่าอัปเกรดสะสม → คูณ 0.40 ทั้งก้อน; ที่ผิดคือถ้อยคำในรายงานรอบก่อน (แก้แล้วด้านบน)
- เปลี่ยนเป็นคิดจำนวนเต็ม `invest × 40 / 100` (เดิม `Mathf.FloorToInt(0.40f × invest)`) กันปัดเศษ float ที่ค่าใหญ่
- เทสต์ใหม่: `floor(0.40 × (900 + 600)) = 600` (ถ้าจัดวงเล็บผิดจะได้ 960) · วาง SV001 + อัปเกรด → ใช้ผลรวม · 200,000 → 80,000 · 1 → 0 · 3 → 1
- อาคารหัวใจยังใช้ `BuildingRepairCosts.csv` (เทสต์ 100/80 เดิมไม่แตะ)

## เทสต์ที่แก้/เพิ่มในรอบนี้

| เทสต์ | ประเภท | สิ่งที่ทำ | เหตุผล |
| --- | --- | --- | --- |
| `CityFinanceSystemTests.DelinquentMoreThanFiveDays_TriggersApeSabotage` → **`DelinquentMoreThanThreeDays_TriggersApeSabotage`** | เทสต์เดิม (อนุมัติ Q1) | เปลี่ยนชื่อ · 3 tick → `DelinquentDays == 3` และยังไม่พัง · tick ที่ 4 → `DelinquentDays == 4` และ `AMUSEMENT_PARK` พัง · ลบ `BuildingSystem` ค้างจากเทสต์อื่นก่อนเริ่ม (executor หา BuildingSystem แบบ global) | กติกาใหม่ "> 3" ทำให้ assertion เดิม `DelinquentDays > 5` เป็นไปไม่ได้ (อาคารพังวันที่ 4 → ไม่มี maintenance → วันค้างลด); เทสต์ใหม่เข้มกว่าเดิม (เช็กทั้งขอบ 3 และ 4) |
| `CityBuildingApeSabotageScopeTests` | เทสต์เดิม | **คืนกลับเป็นเวอร์ชัน main ทุกตัวอักษร** | รอบก่อนแก้ค่าให้ `WATCH_TOWER` พัง (กฎ "ทุกหลัง") · D2 ยกเลิกกฎนั้น และ `ApplyApeSabotage()` กลับเป็นโค้ดเดิม |
| `LoanDelinquencyStreakBridgeTests` | เทสต์เดิม (ยอมรับแล้ว) | คงการแก้รอบก่อน (streak 3 → ไม่ตี) | ยังตรงกับ "> 3" |
| `LoanApeSabotageV9Tests` | เทสต์ใหม่ | เขียนใหม่ตาม D2 | — |
| `BuildingRepairCostV9Tests` | เทสต์ใหม่ | +2 เทสต์ + 4 เคส | C3 |
| `WorldMovementObstacleColliderSizeRulesTests` | เทสต์เดิม | ไม่แตะ | Q6 |

## Batch I — รายได้เฉพาะวันเล่นจริง (§25) · **แผนเท่านั้น ไม่ได้แก้โค้ด**

**Trace (CHECKED ในโค้ด):**
- `PassiveIncome` จ่ายที่ `Assets/Scripts/City/PassiveIncomeSystem.cs:51` (`ledger.RecordIncome("PassiveIncome", income)` ใน `TickIncome()`) · ถูกเรียกจาก `Assets/Scripts/Core/GameBootstrapper.cs:366-368` (`HandleDayAdvancedIncomeTick`) ที่ subscribe `DailyCycleSystem.OnDayAdvanced` ใน `WireDailyIncomeTrigger()` (`:355-364`, เรียกที่ `:157`)
- ยอดรายได้มาจาก `CityBuildingSystem.GetPassiveIncomePerDayFromCsv` (BuildingBuffs CSV ของอาคารหัวใจ) ผ่าน `CityPassiveIncomeUtilityWaterBridge` + `Am007NightPassiveIncomeBridge` · อาคาร BuildingDB **ยังไม่มีรายได้รายวัน** (`incomePerHour` อ่านเฉพาะ AM007 แบบรายชั่วโมงใน `Am007NightPassiveIncomeHourTickBridge`; `incomePerDay`/C10 ยังไม่มีในโค้ด)
- รายได้อื่นที่จ่ายนอกจุดชำระบัญชี: `Am007NightTheatre` (hourly, `Am007NightPassiveIncomeHourTickBridge.cs:148`), `Am009FamilyTourism` (`Am009FamilyVisitorDailyBridge.cs:48`)
- opex: `BuildingSystem.HandleHourChanged` หัก `BuildingOpex_*` **ทุกชั่วโมงเกม** (ไม่ใช่วันละครั้งตาม §3.3 #5); maintenance อาคารหัวใจ + ค่างวด + วันค้าง + Ape อยู่ใน `CityFinanceSystem.TickDailyFinance`
- **ลำดับตอนเปลี่ยนวันตอนนี้:** `CityFinanceSystem.Initialize` subscribe ก่อน (`GameBootstrapper.cs:151`) แล้ว passive income ทีหลัง (`:157`) → **maintenance/ค่างวด/วันค้าง/Ape เกิดก่อนรับรายได้** ซึ่งกลับลำดับ LP8
- threshold: `Assets/Resources/Data/Fixed_Economy_Balance.csv` มีอยู่ แต่เป็นตารางบรรยาย (`SystemID,System,Gold Gain,Gold Sink,Net Effect,Risk`) และ**ไม่มีโค้ดอ่านไฟล์นี้เลย** → VERIFY (Q9)

**ทำไมทำในรอบนี้ไม่ได้โดยไม่แตะไฟล์ล็อก:** การนับ "รายได้ active ≥ 150" ต้องรู้หมวดของทุก `RecordIncome` · `MarketSell` ถูกบันทึกใน `MarketSystem` 🔒 และ Ledger ไม่มี event ตามหมวด → ต้องเพิ่ม event ใน `LedgerSystem` 🔒 · การเรียงลำดับ LP8 ต้องแก้ `GameBootstrapper` 🔒 และ `CityFinanceSystem` 🔒 · ถ้าทำแค่ส่วนที่ไม่ล็อกจะได้ระบบที่ไม่ครบ (ขัด AGENTS.md "Do not push partially integrated systems")

**Diff แผน (ยังไม่ apply):**
```diff
// LedgerSystem.cs 🔒 — event ตามหมวด (อ่านอย่างเดียว ไม่เปลี่ยนยอด)
+        public static event Action<string, int> OnIncomeRecorded;
         public void RecordIncome(string source, int amount)
         {
             ... (โค้ดเดิม)
+            OnIncomeRecorded?.Invoke(source, amount);
         }
```
```csharp
// ใหม่ City/ActivePlayDayTracker.cs (ไม่ล็อก)
public static class ActivePlayDayTracker {
    static readonly HashSet<string> Active = { "MarketSell","NpcShopSell","DungeonClear","RaidClear","BossDrop" };
    public static int ActiveIncomeToday { get; private set; }          // เซฟผ่าน CityBuildingSaveBridge (ไม่ต้องแตะ SaveSystem อีก)
    public static void Handle(string source, int amount) { if (Active.Contains(source) && amount > 0) ActiveIncomeToday += amount; }
    public static bool IsActivePlayDay(int threshold) => ActiveIncomeToday >= threshold;   // threshold จาก CSV (Q9)
    public static void ResetForNewDay() => ActiveIncomeToday = 0;      // หลังชำระบัญชีเสร็จเท่านั้น
}
```
```diff
// PassiveIncomeSystem.TickIncome (ไม่ล็อก) — จ่ายเฉพาะวันเล่นจริง
+            if (!ActivePlayDayTracker.IsActivePlayDay(EconomyBalanceRules.ActivePlayDayThreshold)) { return; }
             ledger.RecordIncome("PassiveIncome", income);
```
```diff
// GameBootstrapper.cs 🔒 — ชำระบัญชีจุดเดียวตามลำดับ LP8
-            cityFinance?.Initialize(ledger, city, dailyCycle);      // (ไม่ให้ finance subscribe เอง)
-            WireDailyIncomeTrigger();
+            DailySettlementCoordinator.Wire(dailyCycle, passiveIncome, buildingSystem, cityFinance);
// DailySettlementCoordinator.OnDayAdvanced(day):
//   (1) bool active = ActivePlayDayTracker.IsActivePlayDay(threshold)
//   (2) if (active) passiveIncome.TickIncome()   // อาคาร Damaged ไม่นับอยู่แล้ว
//   (3) buildingSystem.ChargeDailyOpex(day)       // ย้าย opex จากรายชั่วโมงเป็นรายวัน (§3.3 #5) txId slot:OPEX:{guid}:{day}
//   (4)+(5)+(6) cityFinance.TickDailyFinance()    // ค่างวด → วันค้าง → Ape (ลำดับภายในเดิม)
//   (7) ActivePlayDayTracker.ResetForNewDay()
// CityFinanceSystem.cs 🔒: Initialize ไม่ subscribe OnDayAdvanced เอง (หรือมี flag ปิด) — กันชำระซ้ำ
```
**เทสต์ LP8 ที่จะเพิ่ม (หลังอนุมัติ):** ได้ 149 → ไม่จ่าย / 150 → จ่าย · ได้จาก PassiveIncome/LoanDisbursement/refund ไม่นับ · ลำดับ 1→7 ตรงตามด้านบน (บันทึก call order) · เงินพอจ่ายครบ → วันค้างไม่เพิ่ม · เงินไม่พอจ่ายค่างวด → วันค้าง +1 ทองไม่ติดลบ · วัน AFK 3 วัน → ไม่มีรายได้ แต่ opex หักครบ 3 ครั้ง · จ่ายค้างครบ → วันค้างรีเซ็ต · โหลดเซฟกลางวันแล้วเปลี่ยนวัน → ชำระครั้งเดียว (`ApplyLoadedTotalDaysElapsed` ไม่ยิง `OnDayAdvanced` — CHECKED)

## Batch J — ตลาด / EXP / กัน replay / AM007 · **แผน diff เท่านั้น**

**Trace (CHECKED):** `MarketSystem.GetSellPrice` = `base × (csvMult × season)` (ผ่าน `PriceVolatilitySystem`) → clamp ±10% **ทุกวัน** (ไม่จำกัดวัน 1–7) → × hero · ก่อน Phase 3 คืน base · ปัด `RoundToInt` (ไม่ใช่ floor) · **ไม่มีระบบ Q/demand, global market, event, channel ในโค้ดเลย** · season (`SeasonSystem.GetMarketMultiplier`) = Summer 1.05 / Rainy 1.00 / Winter 1.15 (อยู่ในช่วง 0.90–1.20 อยู่แล้ว) · EXP: `MerchantExpRules.SaleExpCap = 20` ต่อธุรกรรม

1. **สมการราคา** (`MarketSystem` 🔒 + ใหม่ `MarketPriceRules` ไม่ล็อก):
```diff
-            float volatilePrice = b * priceVolatility.GetMultiplier(itemId);
-            if (softIntroVolatilityEnabled) { volatilePrice = Mathf.Clamp(volatilePrice, b*0.9f, b*1.1f); }
-            float heroMultiplier = ...;
-            return Mathf.Max(0f, volatilePrice * heroMultiplier);
+            return MarketPriceRules.QuoteUnit(
+                b, csvMult, seasonMult, eventMult, dayIndex,      // clamp(csv×season×event, 0.90–1.10) เฉพาะ dayIndex 1–7
+                demand, globalMarket, heroMult, channelMult);     // floor ครั้งเดียวท้ายสุด, ขั้นต่ำ 1 ถ้า base > 0
```
2. **demand ต่อชิ้น:** ใหม่ `MarketDemandState` (ต่อ item ต่อตลาด, เซฟได้): ราคาก้อน `n` ชิ้น = Σᵢ floor(unit(Q+i−1)) · หลังขาย Q += n · ตอนเปลี่ยนวัน Q ← Q × 0.70 · demand = clamp(1 + (20 − Q) × 0.015, 0.70, 1.30)
3. **EXP:** `MerchantExpRules` เปลี่ยนเป็นรายวัน `min(floor(dailySales / 50), 150)` (ต้องเก็บยอดขายสะสมวัน + EXP ที่ให้ไปแล้ววันนี้) · ⚠️ ขัดเทสต์เดิม `MerchantExpRulesTests.GetExpFromSaleGold_CapsAt20` (ไม่ได้รับอนุมัติให้แก้) → Q10
4. **กัน replay** (`LedgerSystem` 🔒 + `SaveSystem` 🔒): `TryCommit(owner, transactionId{dayIndex, sequence}, payload)` → (1) ถ้า `transactionId == lastResult.id` คืน `lastResult` (ไม่ commit ซ้ำ) → (2) ปฏิเสธถ้า `sequence ≤ lastAcceptedSequence[owner]` หรือ `dayIndex < today − 3` → (3) commit แล้วเก็บ `lastAcceptedSequence[owner]` + `lastResult[owner]` ลง `GameSaveFile` (ฟิลด์ใหม่มี default; เซฟเก่า = high-water 0)
5. **เพดานฤดู:** ค่า season ปัจจุบันอยู่ใน 0.90–1.20 แล้ว (ไม่ต้องแก้ค่า) · แก้แค่ให้ soft-intro ±10% ใช้เฉพาะวัน 1–7 (ข้อ 1)
6. **AM007 = 81/วัน:** **ไม่ได้แก้ data** เพราะ `BuildingDB.json` ไม่มีคอลัมน์รายวัน และ `incomePerHour` ถูกอ่านโดย hourly bridge (120 × 1.5 × 6 ชม. = 1,080/วัน) → ถ้าเปลี่ยน `incomePerHour` เป็น 81 จะได้ 729/วัน ไม่ใช่ 81 · ต้องปิด `Am007NightPassiveIncomeHourTickBridge` + เพิ่มจ่ายรายวันในจุดชำระบัญชี (ผูกกับ Batch I) · เทสต์เดิมที่ผูกค่า 80/81: **ไม่พบ** (`Am007NightPassiveIncomeRulesTests` ใช้ค่าที่ฉีดเอง 200/250) · ⚠️ เอกสาร rev 63 ขัดกันเอง: §9 = 81 แต่ §16 T6 = "รายได้ 80" → Q11
7. **พบเพิ่ม (ความเสี่ยงไอเท็มหาย, ต่ำ):** `MarketSystem.SellItem` เรียก `inventory.RemoveItem` **ก่อน** เช็ก `totalValue > int.MaxValue` → ถ้ายอดเกิน int ไอเท็มหายแต่ไม่ได้เงิน (เกิดยากมาก ต้องขายมูลค่า > 2.1 พันล้าน) · แผน: ย้ายการคำนวณราคา/overflow ไปก่อน `RemoveItem`

## Q2 — ตัวนับวันค้างเดียว · **แผนเท่านั้น**

- ตอนนี้: Ape (ข้อมูล) ใช้ `CityFinanceSystem.DelinquentDays` (เซฟแล้ว) · ป้ายเตือน/ภาพเดินเข้าใช้ `LoanDelinquencyStreakBridge.ConsecutiveInstallmentMissDays` (static ไม่เซฟ; นับวันที่ไม่จ่ายด้วยมือ แม้ระบบหักอัตโนมัติสำเร็จ)
- แผน (ไม่ล็อก): `LoanDelinquencyStreakBridge.ConsecutiveInstallmentMissDays => finance.DelinquentDays` (ลบตัวนับแยก + `RefreshAfterFinanceDayTick` เหลือแค่ log) และ `LoanDelinquencyActionRules.GetDisplayOverdueDays` คืน `finance.DelinquentDays`
- ⚠️ ไม่ได้ทำ เพราะ `LoanDelinquencyStreakBridgeTests.Refresh_IncrementsStreakWhenInstallmentNotPaid` ตรึงพฤติกรรม streak (1, 2, รีเซ็ต 0 เมื่อจ่ายมือ, 1, 2, 3) ขณะที่ `DelinquentDays` ในเทสต์นั้นเป็น 0 (ระบบหักค่างวดจากเงินกู้ได้) → ต้องอนุมัติแก้เทสต์นี้ (Q7) · ไม่ต้องแตะไฟล์ล็อก

## Batch E — ข้ามรอบนี้

ไม่มี runtime log ใน repo / environment (ไม่มี Unity) · สมมติฐานเดิมยังเป็น VERIFY

## สิ่งที่ยังเป็น VERIFY

- ทั้งหมดยังไม่ compile / ไม่รันเทสต์ (EditMode + PlayMode)
- RD001–RD003, UT001–UT004 ไม่มี income/opex → ไม่ถูกอาแปะตีตาม Q3
- ปุ่มซ่อมสำหรับอาคารนอก commercial pad (Q3: เป็นแผน ไม่ทำรอบนี้) — ซ่อมได้ผ่าน `BuildingSystem.TryRepairPlaced` เท่านั้น
- `Fixed_Economy_Balance.csv` ไม่มีโค้ดอ่าน และ schema ไม่ใช่ key/value
- Batch E (collision) สมมติฐาน false positive ของ diagnostic

## คำถามใหม่

7. **Q7:** อนุมัติแก้ `LoanDelinquencyStreakBridgeTests.Refresh_IncrementsStreakWhenInstallmentNotPaid` ให้ตรงกับตัวนับเดียว (`DelinquentDays`) ไหม — จำเป็นสำหรับ Q2
8. **Q8:** RD001–RD003 (ลงทุน 10,000–100,000 ไม่มี income/opex) ควรถูกอาแปะตีไหม (ตามกฎ Q3 ตอนนี้ = ไม่)
9. **Q9:** threshold 150 จะเก็บที่ไหน: เพิ่มแถว/คอลัมน์ใน `Fixed_Economy_Balance.csv` (ต้องเปลี่ยน schema + เขียน parser ใหม่) หรือไฟล์ CSV key/value ใหม่ · และ `NpcShopHeroBagSell` (§3.2 = Operating revenue) นับเป็นรายได้ active ด้วยไหม (Prompt ไม่ได้ระบุ)
10. **Q10:** อนุมัติแก้ `MerchantExpRulesTests.GetExpFromSaleGold_CapsAt20` เมื่อเปลี่ยนเป็นเพดานรายวัน 150 ไหม
11. **Q11:** AM007 รายได้รายวัน 81 (§9) หรือ 80 (§16 T6) และยืนยันว่าให้ปิด hourly bridge ไหม
12. **Q12:** อนุมัติ Batch I/J (ไฟล์ล็อก: `LedgerSystem`, `GameBootstrapper`, `CityFinanceSystem`, `MarketSystem`, `SaveSystem`) ตาม diff ด้านบนไหม

---

# รอบ 3 (Master Plan rev 66 → rev 70 · Prompt รอบ 3 / Q7–Q12)

**ยังไม่ compile และยังไม่รันเทสต์** — environment นี้ไม่มี Unity และไม่มี C# compiler ทุกอย่างด้านล่างตรวจด้วยการอ่านโค้ดเท่านั้น

แหล่งอ้างอิง: เจ้าของ push `Doc/Dev/Fantasy_Merchant_Master_Plan_V9_rev66.md` แล้วตามด้วย **rev 70** (`2982894`, แก้ T6 = 81, Ape > 3 ใน §10.3, เกณฑ์ 150 เป็นค่าคงที่ในโค้ด, แถว EXP) ระหว่างที่ทำงาน → merge เข้า branch (`0ef8411`, `6e0a6b7`) และยึด rev 70 · ทั้ง 4 จุดที่ rev 70 แก้ตรงกับที่ทำในรอบนี้

## Batch ที่ทำ

| Batch | สิ่งที่ทำ | Commit |
| --- | --- | --- |
| **I2** | `ActivePlayDayTracker`: วันเล่นจริง = รายได้เชิงรุกสะสม ≥ `ActiveDayIncomeThreshold = 150` (ค่าคงที่ในโค้ด, Q9) จาก `MarketSell`, `NpcShopSell`, `NpcShopHeroBagSell` (Q9), `DungeonClear`, `RaidClear`, `BossDrop` · ไม่นับ Passive/Am007/Am009/เงินกู้/refund/ขายคืน/SaveLoadSync · ใช้ชื่อหมวด Ledger เดิม | `ca1229d` |
| **I1** | `DailySettlementCoordinator` = จุดชำระบัญชีเดียวบน `OnDayAdvanced`: (1) วันเล่นจริง? → (2) รายได้อาคาร (เฉพาะวันเล่นจริง; อาคารพังไม่นับ) → (3) opex (หักเสมอ ยกเว้นพัง) → (4)(5)(6) `CityFinanceSystem.TickDailyFinance` (CSV maintenance → ค่างวด → วันค้าง → Ape) → (7) รีเซ็ตยอดรายวัน · รันครั้งเดียวต่อ day index, ตัวกันรันซ้ำ + ยอดเชิงรุกถูกเซฟ · opex ย้ายจากรายชั่วโมงเป็นรายวัน (`BuildingSystem.ChargeDailyOpex`; hourly ถูกปิด → ไม่มีการหักเงินช่วง 06:00) · AM009 จ่ายเฉพาะวันเล่นจริง · จ่ายหนี้ครบและไม่มีค่าบำรุงค้าง → วันค้างรีเซ็ตเป็น 0 | `19e43dd` |
| **Q2/Q7** | `CityFinanceSystem.DelinquentDays` เป็นตัวนับเดียว · `LoanDelinquencyStreakBridge` ไม่เก็บ streak เอง (อ่านจาก finance) · `LoanDelinquencyActionRules` เตือน/ตี/แสดงผลใช้ตัวเดียวกัน · public API เดิมคงไว้ | `72ab6ac` |
| **J1** | AM007 = **81/วัน** ต่อหลังที่ไม่พัง (54 × 1.5, Q11) จ่ายใน settlement ขั้น 2 · ปิดตัวจ่ายรายชั่วโมง (`Am007DailyIncomeRules.HourlyPayoutEnabled = false`, โค้ดยังอยู่) · ตัด ×1.5 ซ้ำใน CSV daily tick · **ไม่ได้แก้** `incomePerHour` (120) ใน BuildingDB | `4514cf6` |
| **J2** | สมการราคา §4.1 (`MarketPriceRules`), ระบบ Q/demand (`MarketDemandState`: ราคาทีละชิ้น Q+i−1, floor ทีละชิ้น, Q × 0.70 ต่อวัน, เซฟพร้อมวันล่าสุด; เซฟเก่า = Q 0), soft-intro ±10% เฉพาะวัน 1–7, EXP ขาย `min(floor(ยอดขายสะสมวัน ÷ 50), 150)` ต่อวัน (ยกเลิก 20/ธุรกรรม), **แก้บั๊ก** `SellItem` ตรวจ overflow ก่อน `RemoveItem`, EXP คิดจากทองที่จ่ายจริง | `2aa9128` |
| **J3** | `TransactionReplayGuard`: `transactionId = dayIndex + sequence` (+1 ต่อ owner) · เซฟ `lastAcceptedSequence` + `lastResult` ต่อ owner ถาวร · ลำดับตรวจ: id เดิม = คืนผลเดิม → sequence ≤ high-water หรือเก่ากว่า 3 วัน = ปฏิเสธ · `MarketSystem.SellItem(..., TransactionId, out goldPaid)` (overload ใหม่) · **◐ UI ยังเรียก `SellItem` แบบเดิม** (Q13) | `17af86f` |

## ไฟล์ล็อกที่แก้ (Q12) — บรรทัด + เหตุผล

| ไฟล์ 🔒 | บรรทัด (หลังแก้) | เปลี่ยน | เหตุผล |
| --- | --- | --- | --- |
| `Economy/LedgerSystem.cs` | 68 (+1) | `ActivePlayDayTracker.NotifyIncome(source, amount);` ใน `RecordIncome` | I2: นับรายได้เชิงรุกตามหมวดเดิม ไม่เปลี่ยนยอด/ลำดับ |
| `Core/GameBootstrapper.cs` | 364 (+1), 367, 369 | `DailySettlementCoordinator.Register(this);` ใน `WireDailyIncomeTrigger` · handler รับ `dayIndex` และเรียก `Settle(...)` แทน `passiveIncome?.TickIncome()` | I1: จุดชำระบัญชีเดียวตามลำดับ LP8 |
| `Economy/CityFinanceSystem.cs` | 162–166 (+5) | ใน `TryRepayOutstandingDebt`: ถ้าหนี้หมดและไม่มี `unpaidMaintenanceDebt` → `delinquentDays = 0` | LP8 "จ่ายค้างครบ → วันค้างรีเซ็ต" (เดิม −1 ต่อครั้ง) |
| `Economy/CityFinanceSystem.cs` | 257–261 (+5) | `HandleDayAdvanced`: `if (DailySettlementCoordinator.IsActive) return;` | I1: กัน finance tick ซ้ำ/ผิดลำดับ (ไม่มี coordinator เช่นในเทสต์เดิม = ทำงานแบบเดิม) |
| `Economy/MarketSystem.cs` | 32–60, 65–123 | `SellItem`: quote + เช็ก overflow ก่อน `RemoveItem`, บันทึก Q, `LastCommittedSaleGold` · `QuoteSellTotal`, `ResolveQuoteFactors` (ใหม่) · `GetSellPrice` ใช้สมการเดียวกัน · overload `SellItem(..., TransactionId, out int)` + `ReplayOwner` | J2 + J3 + บั๊กไอเท็มหาย |
| `Core/SaveSystem.cs` | 138 (+1), 192 (+1) | `EconomyV9SaveBridge.PopulateCaptureFields(file)` / `ApplyFromSaveFile(file)` | I1/J2/J3: เซฟ guard, ยอดรายวัน, Q, EXP วัน, replay |

ไม่ได้แตะ: `InventorySystem`, `CsvDataLibrary`, `HeroRosterSystem`, `HeroGradeExchangeSystem`, `Marriage*` (ตรวจด้วย `git diff` แล้วว่าไม่มีการเปลี่ยน)

**เซฟ:** ฟิลด์ใหม่ใน `GameSaveFile` ทั้งหมดมีค่า default (`hasEconomyV9State=false`, `settlementLastDayIndex=-1`, `marketDemandLastDecayDay=-1`, array = null) → เซฟเก่าโหลดได้ ไม่ต้อง migrate · `saveDataVersion`/signature ไม่เปลี่ยน

**ไฟล์เกิน ~5 ต่อ batch:** I1 (8 ไฟล์โค้ด) และ J2 (10 ไฟล์โค้ด) — ลำดับชำระบัญชี/สมการราคาต้องแก้ตัวเรียก + เซฟ + UI ที่ส่ง EXP พร้อมกัน ไม่งั้นจะเป็นระบบที่ integrate ไม่ครบ

## เทสต์ที่แก้ / เพิ่ม

| เทสต์ | ประเภท | เหตุผล |
| --- | --- | --- |
| `LoanDelinquencyStreakBridgeTests.Refresh_IncrementsStreakWhenInstallmentNotPaid` | เทสต์เดิม (อนุมัติ Q7) | ตัวนับเดียว: ดูดทองออกให้ค่างวดจ่ายไม่ได้จริง (เดิม streak นับแม้ระบบหักสำเร็จ) · ยืนยัน streak == `DelinquentDays` · จ่ายบางส่วน → −1 (แทน "รีเซ็ตเป็น 0" ของ streak เดิม) · overdue 3 ไม่ตี / 4 ตี (เข้มขึ้น: เพิ่มเช็กวันที่ 4) |
| `MerchantExpRulesTests.GetExpFromSaleGold_CapsAt20` → `GetExpFromSaleGold_CapsAtDaily150` | เทสต์เดิม (อนุมัติ Q10) | 50,000 ทอง → 150 (เดิม 20) ตามเพดานรายวัน · 0 → 0 และ 50 → 1 คงเดิม |
| `BuildingRepairCostV9Tests.DamagedBuilding_IsNotChargedOpex` | เทสต์ของ branch นี้เอง | opex ย้ายเป็นรายวัน → เรียก `ChargeDailyOpex` แทน `HandleHourChanged` |
| `ActivePlayDayTrackerV9Tests` | ใหม่ | 149 ไม่ใช่ / 150 ใช่, passive/refund/เงินกู้/SaveLoadSync ไม่นับ, ขายแบ่งหลายครั้งรวม 150 ใช่, ทุกหมวดเชิงรุกนับ |
| `DailySettlementLp8V9Tests` | ใหม่ | LP8: ลำดับ 7 ขั้น, เงินพอ, เงินไม่พอค่างวด (วันค้าง +1, ทอง ≥ 0), AFK (ไม่มีรายได้แต่หัก opex), จ่ายครบรีเซ็ต, โหลดเซฟกลางวันไม่หักซ้ำ, เซฟเก่า default, finance ไม่ tick เองเมื่อ coordinator ทำงาน |
| `Am007DailyIncomeV9Tests` | ใหม่ | 81 = 54×1.5, hourly ปิด, จ่ายต่อหลังที่ไม่พัง, จ่ายเฉพาะวันเล่นจริงและวันละครั้ง |
| `MarketPricingV9Tests` | ใหม่ | demand Q=20 → 1.00, clamp 0.70/1.30, ตาราง §4.4, soft-intro วัน 7/8, ฤดูอยู่ใน 0.90–1.20, ขายก้อน 20 = ขาย 20 ครั้ง, overflow ไม่ทำไอเท็มหาย, Q × 0.70 วันละครั้ง, Q เซฟ/เซฟเก่า = 0, EXP 149/150/151 และสะสมรายวัน |
| `TransactionReplayGuardV9Tests` | ใหม่ | retry ได้ผลเดิม, sequence ต่ำกว่าถูกปฏิเสธ, replay id เก่าหลัง lastResult เปลี่ยนแล้วถูกปฏิเสธ, เก่ากว่า 3 วันถูกปฏิเสธ, เซฟ/เซฟเก่า, ขายซ้ำด้วย id เดิมไม่จ่ายซ้ำ/ไม่ลบของซ้ำ |
| `MarketSystemTests.SellItem_RejectsOverflowingTransaction` | เทสต์เดิม | ไม่แตะ (ยังผ่านตามตรรกะ: ปฏิเสธก่อนลบของ) |
| `WorldMovementObstacleColliderSizeRulesTests` | เทสต์เดิม | ไม่แตะ (Q6) |

## VERIFY ที่ค้าง

- ทั้งหมดยังไม่ compile / ไม่รันเทสต์
- **opex รายวัน** = `ceil(opexGold × 24 / opexIntervalHours)` (เท่ากับยอด 24 ชม. ของ hourly เดิม) — ยังไม่ใช่ `opexPerDay` ตาม §9.3/C10 (เช่น AM007 ได้ 432/วัน แต่ตารางเป้าหมาย = 32) · เดิมหัก hourly เฉพาะชั่วโมงที่นาฬิกาเดินจริง ตอนนี้หักเต็ม 24 ชม. ทุกวัน → ผู้เล่นที่นอนเร็วจะเสีย opex มากขึ้น (Q14)
- opex ที่จ่ายไม่ไหวยังหายเงียบเหมือนเดิม (`TryRecordExpense` คืน false) — §3.4 #6 ให้บันทึกเป็นหนี้ (Q15)
- event (ขั้น 4) และ global market (ขั้น 7) = 1.0 เพราะยังไม่มีระบบในโค้ด · channel ของ `MarketSystem` = 1.00 ทุกทาง (ร้าน NPC ที่เรียกผ่าน `MarketSystem` ยังไม่ใช้ 0.95) · fallback `NpcShopSellActions.TrySellViaInventoryAndLedger` / `NpcShopHeroBagSellBridge` ยังจ่ายราคาฐานไม่ผ่าน demand (C09 QuoteSell/CommitSell อยู่นอกขอบเขต)
- ตัวคูณฮีโร่ในตลาดตอนนี้ใช้ทุก Phase (เดิมเฉพาะ Phase 3+) ตามสมการ §4.1
- ข้อความ UI "Sold … for {unitPrice} each" ยังแสดงราคาฐาน ไม่ใช่ราคาที่จ่ายจริง
- AM009 ยังจ่ายก่อน `AdvanceDay` (ก่อนนอน) ไม่ได้อยู่ในจุดชำระบัญชีเดียว แต่ถูก gate ด้วยวันเล่นจริงแล้ว
- รายได้จาก settlement เกิดหลัง `SleepSequence` เก็บ `TodaySummary` → ไปโผล่ในสรุปของวันถัดไป (พฤติกรรมเดิมของ PassiveIncome)
- `DelinquencySystem.IsSevere` ยังเป็น `≥ 3` (rev 70 ให้ใช้เกณฑ์เดียวกับอาแปะ) แต่ไม่มีโค้ดอ่าน `IsSevere` เลย — ไม่ได้แก้
- Batch E (collision) ข้าม · F/G ไม่ทำ (ไม่อนุมัติ)

## คำถามใหม่

13. **Q13:** ให้ UI (`UIManager.TrySellInventoryItem`, `NpcShopSellActions`) สร้าง `TransactionId` ต่อคำสั่งผู้เล่นแล้วเรียก overload ใหม่ไหม (ต้องมีจุดที่เก็บ id ไว้ retry เช่นปุ่มกดซ้ำ/ค้างกลางธุรกรรม) · และ owner อื่นที่ควรใช้ guard (ซื้อของ, ซ่อม, เงินกู้)?
14. **Q14:** opex รายวันควรคิดแบบไหนระหว่างรอ C10: (ก) 24 ชม. เต็มตามที่ทำ, (ข) เฉพาะชั่วโมงตื่น 06–24 (18 ชม.), (ค) เพิ่ม `opexPerDay` ตาม §9.3 เลย
15. **Q15:** opex ที่จ่ายไม่ไหว ให้บันทึกเข้า `unpaidMaintenanceDebt` (และนับวันค้าง) ไหม — ต้องแตะ `CityFinanceSystem` เพิ่ม
16. **Q16:** ร้าน NPC ที่ขายผ่าน `MarketSystem` ควรใช้ channel 0.95 ไหม (ต้องเพิ่มพารามิเตอร์ channel ใน `SellItem`)

---

# รอบ 4 (rev 70 · Prompt รอบ 4 / Q13–Q16)

**ยังไม่ compile และยังไม่รันเทสต์** — ไม่มี Unity และไม่มี C# compiler ใน environment นี้ ตรวจ compile ด้วยการอ่านเท่านั้น (ดูรายการ "เสี่ยง compile")

## Batch ที่ทำ

| Batch | สิ่งที่ทำ | Commit |
| --- | --- | --- |
| **K1** (C10, Q14) | `BuildingDB.json` เพิ่ม `incomePerDay`/`opexPerDay` ตาราง §9.3 ครบ 23 รหัส (SV001–004, EC001–003, SE001–003, AM001–010, RS001–003) + §9.4: PR001–003 = 0/6, 0/10, 0/20 · AF001 = 0/24 (VERIFY ชั่วโมงทำงาน) · RD001–003 = 0/0 · **ไม่แตะ** WT001–003, UT001–004, FP001 · คง `incomePerHour`/`opexGold`/`opexIntervalHours` ไว้ (โค้ดรายวันไม่อ่านแล้ว) · `ChargeDailyOpex` อ่าน `opexPerDay` (ลบ helper ×24 ของ branch นี้) · `TickBuildingDbDailyIncome` จ่าย `incomePerDay` ต่อหลังที่ไม่พัง (AM007 = 81 → `Am007NightTheatre`, หลังอื่น → `BuildingIncome_{id}`) · **D05:** `BuildingMaintenanceCosts.csv` มีแค่ AMUSEMENT_PARK / WATCH_TOWER / MARKET_HALL (อาคารหัวใจ) ไม่ซ้ำรหัส BuildingDB → instance เดียวจ่ายแหล่งเดียว | `74ea2c1` |
| **K2** (Q15) | opex ที่จ่ายไม่ไหว → `CityFinanceSystem.RecordUnpaidOpexDebt` (เข้า `unpaidMaintenanceDebt`) · ขั้นใหม่ `DebtPaydown` หลังตรวจวันเล่นจริง **ก่อนรับรายได้** (`TryPayUnpaidMaintenanceDebt` จ่ายทั้งก้อนหรือไม่จ่าย, E01) · ทองไม่ติดลบ · เซฟใช้ฟิลด์เดิม `loanUnpaidMaintenanceDebt` (เซฟ/โหลดอยู่แล้ว ไม่แตะ `SaveSystem`) · โหลดกลางวันไม่หักซ้ำ (guard I1) | `4200eee` |
| **K3** (Q13) | `SellCommandIdCache`: คำสั่งขายเดียวกันซ้ำภายใน 0.35 วิ (TARGET) ใช้ id เดิม → double-click ได้ผลเดิม ไม่ขายซ้ำ · `MarketSystem.SellItem(itemId, amount, unitPrice)` เดิม → `[Obsolete]` (ยังทำงาน) · overload ใหม่ `out wasRetry` (ไม่ให้ EXP ซ้ำตอน retry) · ต่อครบ 3 ทาง: `UIManager.TrySellInventoryItem`, `NpcShopSellActions` (ทาง MarketSystem + ทาง fallback), `NpcShopHeroBagSellBridge` (ผ่าน `GuardedSaleRules` เพราะลบของจาก hero bag ไม่ใช่ `InventorySystem`) · ข้อความหลังขาย = ทองที่เข้า Ledger จริง (`SellResultMessageRules`) | `cbc2a82` |
| **K4** (Q16) | `MarketSellChannel`: ตลาด 1.00 / ร้าน NPC 0.95 / ร้านแต่งงาน 1.00 · ร้าน NPC + hero bag ใช้ 0.95 และลง Ledger `NpcShopSell` · **แก้ช่องโหว่ arbitrage (§4.3)** ด้วยเพดาน `floor(npcBuyPrice × 0.95)` ต่อชิ้น (ไม่แก้ราคาใน data) | `8fd137b` |

## ⚠️ พบช่องโหว่เงินงอก (แก้แล้วใน K4)

- 17 ไอเท็มที่ซื้อจากร้านได้แต่ `sellPrice = 0` (GrassSeed, CatnipSeed, RedBeanSeed, CucumberSeed, TomatoSeed, GrapeSeed, ChiliSeed, BellPepperSeed, LettuceSeed, AppleSeed, FlowerFeed, StrawFeed, Salt, AN001, AN002, AN-NEW01, AN-NEW02) — `NpcShopSellActions.GetDisplaySellUnitPrice` / `NpcShopHeroBagSellBridge.GetDisplaySellUnitPrice` ใช้ `npcBuyPrice` แทน
- หลัง J2 (demand สูงสุด ×1.30) ราคาขายกลับ > ราคาซื้อ เช่น TomatoSeed ซื้อ 9 ขาย floor(9 × 1.30 × 0.95) = 11 → ซื้อ-ขายวนได้กำไรไม่จำกัด · ช่องนี้**เกิดจากงาน J2/K3 ของ branch นี้** (ก่อนหน้านั้นขายเท่าราคาซื้อพอดี ยกเว้น Trader ×1.25 ใน Phase 3 ซึ่งก็กำไรได้อยู่แล้ว)
- ตรวจด้วยสคริปต์ทุกไอเท็มที่ `npcBuyPrice > 0` (35 ชิ้น): ตัวคูณสูงสุดตามเอกสาร (demand 1.30 × global 1.80 × season 1.20 × event 1.50 × Trader 1.25) = 31 ชิ้นขายได้เกินราคาซื้อ · ตัวคูณสูงสุดที่โค้ดมีจริงตอนนี้ (1.30 × 1.15 × 1.25) = 17 ชิ้น · **หลังใส่เพดาน: 0 ชิ้น** (เทสต์ `ShopBoughtItem_NeverSellsAboveBuyPrice_AtMaxMultipliers`)
- ไม่มีไอเท็มที่ `sellPrice > npcBuyPrice × 0.95`
- fallback "ใช้ `npcBuyPrice` เมื่อ `sellPrice ≤ 0`" ยังอยู่ (§4.1 ขั้น 1 บอกว่าควรขายไม่ได้) → Q18

## ไฟล์ล็อกที่แก้รอบนี้ — บรรทัด + เหตุผล

| ไฟล์ 🔒 | บรรทัด (หลังแก้) | เปลี่ยน | เหตุผล |
| --- | --- | --- | --- |
| `Economy/CityFinanceSystem.cs` | 171–199 (+29) | `RecordUnpaidOpexDebt(int)`, `TryPayUnpaidMaintenanceDebt()` (เมธอดใหม่ ไม่เปลี่ยนเมธอดเดิม) | K2 |
| `Economy/MarketSystem.cs` | 25–31 | `[Obsolete]` บน `SellItem` 3 พารามิเตอร์ → เรียก `SellItemCore` | K3 |
| `Economy/MarketSystem.cs` | 32–56 | `SellItemCore(..., channel)` (เนื้อเดิม + quote ตาม channel + Ledger source ตาม channel) | K3/K4 |
| `Economy/MarketSystem.cs` | 67–86, 93, 103 | overload `out wasRetry` และ overload มี `MarketSellChannel` · ส่ง `wasRetry = true` ตอนคืนผลเดิม | K3/K4 |
| `Economy/MarketSystem.cs` | 113, 118–123, 133–134, 154 | `QuoteSellTotal(..., channel)` + ส่ง channel multiplier และเพดาน §4.3 · แก้ cref ใน XML doc | K4 + arbitrage |

ไม่ได้แตะรอบนี้: `LedgerSystem`, `GameBootstrapper`, `SaveSystem`, `InventorySystem`, `CsvDataLibrary`, `HeroRosterSystem`, `HeroGradeExchangeSystem`, `Marriage*` (ตรวจด้วย `git diff` แล้ว) · ไฟล์ร้านแต่งงาน `WeddingShopNpc` (Marriage stabilized) ไม่ได้ต่อ channel — ยังจ่ายตามเดิม

## เทสต์ที่แก้ / เพิ่ม

| เทสต์ | ประเภท | เหตุผล |
| --- | --- | --- |
| `BuildingDailyIncomeOpexV9Tests` | ใหม่ (K1) | ค่าจาก §9.3/§9.4 ใน DB · EC001 1 วัน = +30 / −12 · AM007 = +81 / −32 · ไม่ใช่วันเล่นจริง = 0 รายได้ แต่ −opex · พังไม่ได้ไม่เสีย · AM007 DB = ค่าคงที่ 81 |
| `OpexDebtV9Tests` | ใหม่ (K2) | ทองไม่พอ → หนี้ 12 · วันถัดไปหักหนี้ก่อนรายได้ · เงินไม่พอทั้งก้อน = ไม่หักครึ่ง · เซฟ/โหลดหนี้ยังอยู่และไม่หักซ้ำ |
| `SellCommandTransactionV9Tests` | ใหม่ (K3) | id เดิมในหน้าต่าง / ใหม่นอกหน้าต่าง · double-click ขายครั้งเดียว · retry ได้ผลเดิม · ข้อความ = ยอด Ledger · guarded sale ลบของครั้งเดียว · overflow ไม่ลบของ |
| `MarketChannelV9Tests` | ใหม่ (K4) | ตลาด 100 / NPC 95 / แต่งงาน 100 ที่ base 100 Q 20 · ขาย NPC ลง `NpcShopSell` และนับเป็นรายได้เชิงรุก · ไม่มีกำไรซื้อ-ขายที่ตัวคูณสูงสุด · เพดานผ่าน `MarketSystem` |
| `DailySettlementLp8V9Tests` | ของ branch นี้ | ลำดับเพิ่มขั้น `DebtPaydown` · opex ใช้ `opexPerDay` (SV001 = 6) · เคสเงินไม่พอเช็กหนี้ 6 · เคสจ่ายครบเรียก `TryPayUnpaidMaintenanceDebt` ก่อน |
| `Am007DailyIncomeV9Tests` | ของ branch นี้ | opex AM007 = 32 (แทน ×24) |
| `MarketPricingV9Tests` | ของ branch นี้ | ย้ายไปเรียก overload ใหม่ (ไม่ใช่ `[Obsolete]`) |
| `MarketSystemTests`, `WorldMovementObstacleColliderSizeRulesTests` | เทสต์เดิม | ไม่แตะ |

## เสี่ยง compile (ตรวจด้วยการอ่าน — ยังไม่ได้ compile จริง)

- `MarketSystemTests.SellItem_RejectsOverflowingTransaction` เรียก `SellItem` 3 พารามิเตอร์ที่เป็น `[Obsolete]` → **warning CS0618** (ไม่ใช่ error; ไม่พบ `-warnaserror`/`csc.rsp` ใน repo) · ไม่ได้แก้เพราะเป็นเทสต์เดิม
- overload `MarketSystem.SellItem` มี 4 แบบ (3, 5, 6 และ 7 พารามิเตอร์) แยกกันด้วยจำนวนพารามิเตอร์ ไม่น่าคลุมเครือ · ตัวเรียกทุกตัวใช้ `out` ครบ
- `MarketPriceRules` (Economy) เรียก `ItemDatabase` (Economy) — namespace เดียวกัน · `DailySettlementCoordinator` (City) อ่าน `CityFinanceSystem.UnpaidMaintenanceDebt` (มี public อยู่แล้ว)
- `NpcShopSellActions` / `NpcShopHeroBagSellBridge` ใช้ lambda `Func<bool>` (มี `using System;` แล้วทั้งสองไฟล์)
- `out goldPaid` ส่งต่อ out parameter ของเมธอดเอง (C# อนุญาต)
- ทุกไฟล์อยู่ใน asmdef เดิม (`FantasyMerchant.Runtime` / `FantasyMerchant.Tests.Editor`) ไม่มี asmdef ใหม่ · ตรวจชื่อคลาส/ไฟล์ซ้ำแล้ว ไม่พบ
- JSON `BuildingDB.json` parse ได้ (ตรวจด้วย Python) · ฟิลด์ใหม่ใน `BuildingEntryJson` ชื่อตรงกับคีย์

## VERIFY ที่ค้าง

- ยังไม่ compile / ไม่รันเทสต์
- AF001 opexPerDay 24 (= 4 × 6 ชม.ทำงาน) — ชั่วโมงทำงานจริงยังไม่ยืนยัน
- **WT001–003, UT001–004, FP001 ไม่มีคอลัมน์รายวัน → opex รายวัน = 0** (เดิม hourly หัก WT001 500/24 ชม., WT002 20,000, WT003 50,000 — §9.4 ระบุว่าเป็นข้อมูลผิดสเกล) → Q17
- ตัวคูณรายได้ §9.2 (tier/happiness/service/delinquency) ยังไม่ใช้กับ `incomePerDay` (คูณ 1)
- AM009 ได้ทั้ง `incomePerDay` 144 และโบนัสครอบครัว (`Am009FamilyTourism`) — อาจซ้อนกัน → Q19
- หน้าต่าง double-click 0.35 วิ (TARGET) · กดขายของชิ้นเดิมซ้ำเร็วกว่านี้โดยตั้งใจจะถูกนับเป็นคำสั่งเดียว
- ขายอาคารผ่าน hero bag (`sellBackPrice`) ยังลง Ledger เป็น `NpcShopHeroBagSell` → นับเป็นรายได้เชิงรุก ทั้งที่ §3.2 จัดเป็น Refund → Q20
- เพดาน §4.3 ถ้า `npcBuyPrice = 1` จะได้ floor(0.95) = 0 → ขายได้ 0 ทอง (ตอนนี้ไม่มีไอเท็มแบบนี้)
- ราคาในรายการร้าน (ก่อนกดขาย) ยังแสดงราคาฐาน ส่วนข้อความหลังขายแสดงยอดจริงแล้ว
- E / F / G ยังไม่ทำ

## คำถามใหม่

17. **Q17:** WT001–003 (บำบัดน้ำเสีย/ป่าคาร์บอน) และ UT001–004 จะให้ opexPerDay เท่าไร — §9.4 เสนอ ≤ 2% ของทุน/วัน (WT002 400, WT003 1,000) ถ้ามี consumer · ตอนนี้ = 0
18. **Q18:** ให้ยกเลิก fallback "ขายด้วย `npcBuyPrice` เมื่อ `sellPrice ≤ 0`" ตาม §4.1 ขั้น 1 ไหม (เมล็ด/อาหารสัตว์/เกลือ/สัตว์จะขายคืนร้านไม่ได้) หรือคงไว้พร้อมเพดาน 0.95 ตามที่ทำ
19. **Q19:** AM009 ควรได้ทั้ง `incomePerDay` และโบนัสครอบครัว หรือโบนัสแทนส่วนหนึ่งของรายได้
20. **Q20:** การขายอาคารคืน (sell-back) ผ่าน hero bag ควรลง Ledger หมวด Refund (`BuildingSellBack`) แทน `NpcShopHeroBagSell` ไหม (มีผลกับการนับวันเล่นจริง)

---

# รอบ 5 (rev 73 §26 Boss Heart · Prompt รอบ 5 · Q17–Q20)

**ยังไม่ compile และยังไม่รันเทสต์** — ไม่มี Unity และไม่มี C# compiler ตรวจด้วยการอ่านเท่านั้น

แหล่งอ้างอิง: เจ้าของ push `Fantasy_Merchant_Master_Plan_V9_rev72.md` (§26) แล้ว rev 73 + `Doc/Dev/Claude_Code_Prompt_Round5.md` ระหว่างรอบ → merge เข้า branch · **Part B:** prompt มีบรรทัด `OWNER_APPROVED_LOCKED_HEART_EDITS: YES` และ rev 73 §26.4 บันทึกว่า "เจ้าของอนุมัติข้อ 4 แล้ว (ตอบ YES)" → ทำ Part B

## Batch ที่ทำ

| Batch | สิ่งที่ทำ | Commit |
| --- | --- | --- |
| **H1** | `ItemDB.json` เพิ่ม `HEART_T1/T2/T3` (รูปแบบเดียวกับ `BossHeart`, sellPrice 0) · `BossHeartItemRules` (ไฟล์ใหม่): map tier, legacy `BossHeart` อ่านเป็น T1, ใช้ตัวต่ำสุดก่อน (BossHeart → T1 → T2 → T3), หักทั้งหมดหรือไม่หักเลย + rollback · ไม่ migrate คลัง ไม่ clone · Golden Scissors (`FoodCraftRecipeSystem`), Magic Fruit (alias ใน `CropCatalog` + `FarmPlotHeroBagBridge.TryRemoveSeed` ใช้ tier ต่ำสุด), Zincrae (`ZincraeBossHeartInventoryBridge`) รับ tier ไหนก็ได้ · ดรอปดันเจี้ยนชั้น 3 `BossHeart` → `HEART_T1` · **Magic Fruit ≤ 1 ต้น/วัน** (ราคาคง 200): นับที่ `FarmingSkillExpBridge.NotifyPlanted` + `FarmSystem.PlantCrop`, บังคับใน `SeasonalCropPlantingRules`, เซฟผ่าน `EconomyV9SaveBridge` | `ee4650f` |
| **H3** | `BossHeartDropTable.csv` เหลือ 1 แถว/บอส + หัวคอลัมน์ `GoldReward` = 50/80/120 (เดิม 6 แถว แถวซ้ำมีคอลัมน์ 4 = 150/250/400 ทับแถวแรก) · ผู้อ่านไฟล์: `BossHeartTableLoader` (คอลัมน์ 4 → goldReward), `RaidBossEnemy.ResolveGoldFromCsv` (`cols[3]`), `CsvDataLibrary` (แค่ resolve asset) — ไม่มีใครพึ่งแถวซ้ำ | `bc5f5ab` |
| **H2** | `RaidBossEnemy.HandleBossDrops` เรียก `BossHeartManager.TryRollAndGrant(bossId)` (10/8/6%, pity, รับประกันครั้งแรก) แทนสุ่ม 40% และไม่แจก `BossHeart` แล้ว · field `bossHeartDropChance` คงไว้ (tooltip: ignored) | `a846bf7` |
| **UI** | `HeroManagementPanel.RerollGrade`: ฮีโร่เกรด ≥ A → ขึ้นคำเตือน และต้องกด Reroll ซ้ำ (ฮีโร่+หัวใจเดิม) ภายใน 5 วิ จึงสุ่ม · logic `RerollHeroGrade` ไม่เปลี่ยน (ลดเกรดได้) | `fcabfa1` |
| **H4** 🔒 | `BossHeartManager`: `CaptureState`/`RestoreState` (pity ต่อบอส, `firstHeartGranted`, % บัฟที่ให้ไปแล้ว) · บัฟ +30% ใส่กลับแบบ idempotent (PlayerStats **ตั้ง** ค่าตัวคูณ ไม่บวก) → ไม่ได้ซ้ำ · `GameSaveFile` ฟิลด์ใหม่มี default (`hasBossHeartState=false` → เซฟเก่าไม่แตะ manager) · **ไม่ต้องแก้ `SaveSystem`** เพราะผ่าน `EconomyV9SaveBridge` ที่ SaveSystem เรียกอยู่แล้ว (รอบ 3) | `60318f0` |
| **H5** 🔒 | `HeroRosterSystem.RerollHeroGrade(heroId, seed, heartTier)` (overload ใหม่) อ่านน้ำหนักจาก `Fixed_Hero_Grade_Rolls.csv` ผ่าน `HeroGradeRollTable` (ไฟล์ใหม่; BH001/2/3 = T1/T2/T3; fallback ค่าสเปก) · seed ยังมาจากภายนอก · `RerollHeroGrade(heroId, seed)` เดิม = tier 1 | `78af552` |
| **H6** 🔒 | `HeroGradeExchangeSystem`: ตรวจก่อนหัก (เกรด ≥ เป้า → ปฏิเสธ ไม่หักหัวใจ) · อัปเกรด/สุ่ม/specialization ล้ม → คืนหัวใจ · ส่ง tier ของหัวใจให้ reroll | `466b047` |
| **Q17** | WT001/002/003 `opexPerDay` = 10 / 400 / 1,000 (WT001 = floor(2% × 500)) **เพราะพบ consumer จริง:** Building Shop (`NpcShopPanel`) ขายทุกอาคารที่ `npcBuyPrice > 0` → ซื้อ/วางได้ → `ChargeDailyOpex` หัก opexPerDay, `CityScoreManager` อ่าน carbonOffset · UT001–004 คง 0 | `ba57beb` |
| **Q18** | คง fallback `npcBuyPrice` + เพดาน 0.95 · เพดานได้ 0 → ปฏิเสธพร้อมข้อความ (`SellResultMessageRules.FormatZeroValue`) ใน `UIManager`, `NpcShopSellActions`, `NpcShopHeroBagSellBridge` และ `GuardedSaleRules` ไม่ commit quote 0 · **ไม่แตะ `MarketSystem`** (ตอนนี้ไม่มีไอเท็มที่ `npcBuyPrice = 1`) | `ae3803d` |
| **Q19** | โบนัส AM009 ถูกจำกัดให้ incomePerDay + โบนัส ≤ 144 × 1.25 = 180 ต่อหลังที่ไม่พัง (โบนัสสูงสุด 36/หลัง) · **ค่าเดิมในโค้ด:** bonus = round(base × 1.3) − base, base = clamp(40 + happiness/2, 0, 200) × tourism (≥ 1) × 5 ทอง → ≈ 60–135+ ทอง/วัน จ่ายครั้งเดียวไม่ขึ้นกับจำนวนหลัง → รวมกับ 144 ได้ ≈ 204–279 | `e84ec4c` |
| **Q20** | ขายอาคารคืนผ่าน hero bag → Ledger `BuildingSellBack` (Refund: ยังอยู่ใน Ledger, ไม่นับวันเล่นจริง, ไม่ได้ Merchant EXP) · ไอเท็มอื่นยัง `NpcShopHeroBagSell` · ไม่แตะ `LedgerSystem`/`WeddingShopNpc` | `060292e` |

## ไฟล์ล็อกที่แก้รอบนี้ — บรรทัด + เหตุผล

| ไฟล์ 🔒 | บรรทัด (หลังแก้) | เปลี่ยน | เหตุผล |
| --- | --- | --- | --- |
| `Hero/HeroRosterSystem.cs` | 156–172 | `RerollHeroGrade(heroId, seed)` เรียก overload tier 1 · overload ใหม่ `(heroId, seed, heartTier)` ใช้ `HeroGradeRollTable.Pick` แทน switch 45/30/20/5 · การผสม seed (`seed + level × 7919`) และ `System.Random` เดิม · ไม่แตะ clamp/ฟังก์ชันอื่น | H5 |
| `Hero/HeroGradeExchangeSystem.cs` | 27–33, 39–45 | `ExchangeBossHeartForGrade`: `TryGetHeroGrade` ≥ เป้า → `return false` ก่อน `RemoveItem`; `UpgradeHeroGrade` ล้ม → `AddItem` คืน | H6 |
| `Hero/HeroGradeExchangeSystem.cs` | 62–69 | `RerollHeroGradeWithHeart`: tier จาก `BossHeartItemRules.ResolveTier` → `RerollHeroGrade(..., tier)`; ล้ม → คืนหัวใจ | H5/H6 |
| `Hero/HeroGradeExchangeSystem.cs` | 89–95 | `ApplyHeartSpecialization`: ล้ม → คืนหัวใจ | H6 |

ไม่ได้แตะรอบนี้: `SaveSystem` (H4 ผ่าน bridge เดิม), `GameBootstrapper`, `CsvDataLibrary`, `LedgerSystem`, `InventorySystem`, `MarketSystem`, `CityFinanceSystem`, `MarriageSystem`, `ProposeInteraction`, `WeddingShopNpc`, `MarriageWeddingRingInventoryBridge` (ตรวจด้วย `git diff` แล้ว)

## ผลตรวจ prefab/scene บอสบุก (H2)

- มีบอสบุก prefab เดียว: `Assets/Resources/Prefabs/RaidBoss.prefab` → `bossId: BOSS_T1`, `bossDropItemId: BossHeart`, **ไม่มี override `bossHeartDropChance`** (ใช้ค่าในโค้ด 0.4 — ซึ่งตอนนี้ไม่ถูกใช้แล้ว)
- ไม่พบ `RaidBossEnemy` ใน scene ใด (มีแค่ `SceneSetupTool` ที่ `AddComponent` ตอน setup)
- `BossRaidManager` อ่าน wave จาก `BossEventTable` แต่ prefab ที่ spawn มี `bossId` = BOSS_T1 เสมอ → **ทุก wave ใช้แถว T1 (10%, HEART_T1, 50 ทอง)** → VERIFY / Q21
- `BossHeartManager` ต้องอยู่ใน scene ที่มีบอสบุก (หาด้วย `FindFirstObjectByType`) ถ้าไม่พบ = ไม่ดรอปหัวใจ (log warning) → VERIFY

## เทสต์ที่แก้ / เพิ่ม

| เทสต์ | ประเภท | ครอบคลุม |
| --- | --- | --- |
| `BossHeartUnifiedIdV9Tests` | ใหม่ | BH01 HEART_T1–3 ใน ItemDB · legacy = T1 · ลำดับต่ำสุดก่อน + all-or-nothing · Golden Scissors รับทุก tier (และ legacy) หักชิ้นเดียว ใช้ต่ำสุดก่อน · Magic Fruit รับทุก tier · ≤ 1 ต้น/วัน · ดรอปชั้น 3 = HEART_T1 |
| `BossRaidHeartTableV9Tests` | ใหม่ | BH02 ตารางไม่มี bossId ซ้ำ, 50/80/120, อัตรา 0.10/0.08/0.06, หัวใจอยู่ใน ItemDB · loader อ่าน GoldReward · บอสบุกไม่ใช้ 40% (ตาราง 0 → ไม่ได้แม้ legacy 1.0) · ตาราง 1.0 → ได้ HEART จากตาราง |
| `BossHeartPartBV9Tests` | ใหม่ | BH05 น้ำหนักตาม CSV · 10,000 ครั้ง seed คงที่ ±2% ทุก tier · reroll seed เดิมได้ผลเดิม · BH04 เกรด ≥ เป้า → ไม่หักหัวใจ (4 เคส) · ต่ำกว่าเป้า → หัก 1 อัปเกรด · BH03 pity/first/บัฟ +30% เซฟ→โหลดไม่หาย ไม่ได้ซ้ำ · เซฟเก่าไม่แตะ manager |
| `HeroGradeRerollWarningV9Tests` | ใหม่ | เตือนตั้งแต่เกรด A · กดซ้ำในหน้าต่างเท่านั้นที่ยืนยัน |
| `Round5PartCV9Tests` | ใหม่ | Q18 quote 0 ถูกปฏิเสธไม่ลบของ · Q19 cap 36/หลัง · Q20 อาคาร → BuildingSellBack ไม่ใช่รายได้เชิงรุก |
| `BuildingDailyIncomeOpexV9Tests` | ของ branch นี้ | เพิ่มเคส WT001–003 = 10/400/1,000, UT001 = 0 |
| เทสต์เดิม | — | ไม่แตะ (`HeroSystemsTests`, `BossHeartSystemTests`, `ZincraeBossHeartUseBridgeTests`, `MarketSystemTests`, collider tests) |

## เสี่ยง compile (ตรวจด้วยการอ่าน)

- ไฟล์ใหม่ทุกไฟล์อยู่ใน asmdef เดิม (`FantasyMerchant.Runtime`) — namespace ข้ามกัน (Economy → Inventory, Farm → Inventory, Hero → Farm/Inventory, Core → Combat.BossHeart) อยู่ใน assembly เดียวกัน อ้างแบบ fully-qualified
- `HeroGradeRollTable` ใช้ switch expression (C# 8) — โปรเจกต์มี switch expression อยู่แล้ว (`HeroRosterSystem` เดิม)
- `out file.bossHeartPityBossIds` ฯลฯ ส่ง field ของ object เป็น `out` (ถูกต้องใน C#)
- `BossRaidHeartTableV9Tests` ใช้ named tuple ใน `Dictionary` (C# 7+)
- `RaidBossEnemy` อ้าง `FantasyMerchant.Combat.BossHeart.*` แบบเต็มใน namespace `FantasyMerchant.Combat.BossRaid` (ไม่ชนชื่อ)
- field ที่ไม่ใช้แล้วแต่ยังถูกอ่านใน log (`bossHeartDropChance`, `bossDropItemId`) → ไม่มี CS0414
- ไม่มีชื่อคลาส/ไฟล์ซ้ำ (ตรวจแล้ว)

## VERIFY / ทำบางส่วน / งานค้าง

- ยังไม่ compile / ไม่รันเทสต์
- **stack 99:** schema `ItemDB` ไม่มีคอลัมน์ stack และ inventory ไม่มีเพดาน stack สำหรับไอเท็มทั่วไป (stack ตาม id ไม่จำกัด) → ไม่ได้ใส่ค่า
- legacy `BossHeart` = T1 ใช้แล้วใน Golden Scissors / Magic Fruit / Zincrae / `BossHeartItemRules.TryConsumeTier` แต่ **ผู้ใช้ `HEART_T1` แบบระบุ id เดิม (อัปเกรด/ซ่อม/ปลดล็อกอาคารหัวใจใน `CityBuildingSystem`, specialization)** ยังเรียก `inventory.RemoveItem("HEART_T1")` ตรง → BossHeart เก่าจ่ายแทนไม่ได้ (Q22)
- Magic Fruit: ปลูกจาก hero bag ใช้ tier ต่ำสุด; legacy FarmTile path (`FarmPanel`/`FarmInteraction` → `FarmSystem.PlantCrop`) ใช้ `CropData` แบบ ScriptableObject ไม่ได้หักหัวใจตรงนี้ (VERIFY ว่า path นี้ยังใช้ในเกม)
- ทุก wave บอสบุกใช้ BOSS_T1 (prefab เดียว) (Q21)
- `RerollHeroGrade(heroId, seed)` 2 พารามิเตอร์ตอนนี้ใช้น้ำหนัก T1 (55/28/14/3) แทน 45/30/20/5 เดิม
- BH09–BH11 (Zincrae หักจากคลังที่ถูกต้องครั้งเดียว / โหลดแล้วไม่เปลี่ยน) — ยังไม่มีเทสต์เฉพาะ (เทสต์ Zincrae เดิมยังใช้ `BossHeart`)
- ค่า 1.25 (Q19) และหน้าต่างยืนยัน 5 วิ (UI) เป็น TARGET
- `CountPlacedAm009()` คืน 0 นอก Play mode → cap ทดสอบได้แค่ที่ rule (pure)
- E / F / G ยังไม่ทำ

## คำถามใหม่

21. **Q21:** บอสบุกทุก wave ใช้ prefab เดียว `bossId = BOSS_T1` — ให้ map wave → BOSS_T1/T2/T3 (เช่นตาม `BossEventTable` BS001–BS003) ไหม (แตะ `BossRaidManager` ที่ไม่ล็อก)
22. **Q22:** ให้ผู้ใช้ `HEART_T1` แบบระบุ id (อาคารหัวใจใน `CityBuildingSystem`, specialization) รับ `BossHeart` เก่าเป็น T1 ด้วยไหม (ใช้ `BossHeartItemRules.TryConsumeTier`)
23. **Q23:** ดรอปดันเจี้ยนชั้น 3 (MS007) เปลี่ยน `BossHeart` → `HEART_T1` ตามการรวม ID — tier นี้ถูกต้องไหม

---

# รอบ 6 (rev 75 · Prompt รอบ 6 · A1–A5 · Part B secondsPerHour · Q21–Q23)

**ยังไม่ compile และยังไม่รันเทสต์** — ไม่มี Unity และไม่มี C# compiler ตรวจด้วยการอ่านเท่านั้น · ไม่ใช่ OFFICIAL CLOSE

Part B: prompt มี `OWNER_APPROVED_SECONDS_PER_HOUR: YES` + commit เจ้าของ `1adbe6f` "secondsPerHour approved" → ทำ

## ขั้น 0 (อ่านอย่างเดียว) — ผล

| # | หัวข้อ | ผล |
| --- | --- | --- |
| 1 | commit / Unity | HEAD ก่อนรอบ = `1adbe6f` · Unity `6000.3.12f1` (`ProjectSettings/ProjectVersion.txt`) |
| 2 | RD001–003 | grid 0×0, npcBuyPrice 10k/25k/100k · **ไม่มีโค้ดอ่าน id/ผล** · ขายใน Building Shop (ทุกอาคาร npcBuyPrice > 0) และวางได้ใน CityIndoor → ถือเป็น research/ไม่มีพื้นที่: **ไม่ให้ footprint solid** (`TryResolvePlacedFootprintWorld` คืน false) |
| 3 | PPU (รายงานเท่านั้น) | `CraftingStationWorldMarkerRules` = 1, `UtilityBuildingPlacementVisualRules` = 1 (texture 1×1 runtime → 1 sprite = 1 unit ตั้งใจ) · `CommercialPadPlacedBuildingVisualRules` = 32 (วงกลม runtime) · marker ของ `BuildingSystem` = whiteTexture PPU 64 / AF001–FP001 1×1 PPU 1 · PNG ใน repo มีแค่ `_Enemy1x1White.png` (PPU 32) + TMP EmojiOne · **ไม่ได้แก้** |
| 4 | CanvasScaler (ไม่แก้) | โค้ด: 37 × 1920×1080, 1 × 1280×720 (`NPC/GiftInteraction.cs:278`), 3 × 800×600 (`Farm/BarnInteriorController.cs:79`, `Farm/Decoration/FarmDecorationPanelBuildBridge.cs:19`, `Farm/AnimalBarnInteractPanel.cs:108`) · `Main.unity` มี scene canvas 800×600 อีก 2 อัน |
| 5 | ฮีโร่ | `HeroRosterData.json` 7 ตัว (HR000–HR006) |
| 6 | BossHeartManager ในฉากบุก | **ไม่อยู่ใน scene/prefab ใด** · `GameBootstrapper.EnsureComponent` สร้างตอน runtime โดย ref loader/calculator = null → `TryRollAndGrant` คืน false เสมอ = **ไม่มีหัวใจดรอปเลย** → แก้ใน `BossHeartManager` (ไม่ล็อก): `EnsureDropDependencies()` เติม `BossHeartTableLoader`/`BossHeartDropCalculator` บน GameObject ตัวเอง (`12b34a6`, `d4d9dfe` — เช็ก `== null` ตรง ไม่ใช้ `??`) · `BossRaidManager` อยู่ใน `Main.unity` |
| 7 | MS007 ชั้น 3 (Q23 VERIFY) | ดูหัวข้อ Q23 ด้านล่าง — ไม่แก้ CSV |

## Batch ที่ทำ

| Batch | สิ่งที่ทำ | Commit |
| --- | --- | --- |
| **ขั้น 0 #6** | `BossHeartManager.Initialize` → `EnsureDropDependencies()` + เทสต์ `BossHeartManagerFallbackV9Tests` | `12b34a6`, `d4d9dfe` |
| **A3/A4** | `WorldMovementCoverageSolidRules` (ไฟล์ใหม่): NPC 0.35 world, น้ำ inset 0.3, ฐานอาคาร = กว้าง × 0.95 / ลึก 0.6 ของความสูง sprite ชิดล่าง ไม่เกิน footprint (กว้าง ≤ gridW × 0.95, ลึก ≤ gridH) · `WorldMovementCoverageSolidHost` (pattern Fix 7: RuntimeInitializeOnLoad + DontDestroyOnLoad + rescan 0.5 วิ): `NpcShop*Merchant` (child solid circle, trigger เดิมไม่แตะ) + `WaterZone` (child box inset — **ข้ามถ้าสะพานทับ** ตรวจ 9×9 จุดด้วย `LakeBridgeWalkableRules.IsOnBridgeAtWorld`) · `WorldMovementPlacedFootprintSolidBridge`: `Placed_*` ได้ solid จาก gridW/gridH ทันทีที่ spawn marker (path เดียวกับโหลดเซฟ `RestorePlacementsFromSave → SpawnPlacementWorldMarker`) · ยกเว้น FP001 / AF001 / 0×0 · `WorldMovementBuildingBaseColliderBridge`: hook เดียวหลัง `ResolveColliderSize` ใน `WorldMovementObstacleColliderRules` (root + child) · ค่า `SpriteFitRatio`/`MinSolidLocalSize`/`InteractReachWorld` ไม่เปลี่ยน · ไม่แตะ hitbox combat · ไม่ย้ายอาคาร · ไม่ rescale | `ad31cb4` |
| **A1** | หน้าอาคาร (`CommercialPadPlacedBuildingPanelBodyBridge` + `ItemDetailPanelDisplayResolver`): "Income/day · Opex/day · Payback (days)" จาก `incomePerDay`/`opexPerDay` (บรรทัด upkeep รายชั่วโมงเดิมเลิกแสดง) · payback = ceil(npcBuyPrice ÷ (income − opex)), net ≤ 0 → "no payback" · **ราคาในรายการขาย** (`NpcShopPanel` sell rows) = `NpcShopHeroBagSellBridge.QuoteSellOne` ซึ่งเป็นฟังก์ชันเดียวกับที่การขายจริง commit (NpcShop 0.95, Q ต่อชิ้น, เพดาน buy-back) — ไม่แตะ `MarketSystem` · **หน้ากู้**: ข้อเสนอแสดง total repay, G/วัน, ค่าปรับเมื่อพลาด, ผล Ape > 3 วัน · dashboard แสดงหนี้, G/วัน, เงินพอจ่ายกี่วัน, วันค้าง — อ่านผ่าน API อ่านอย่างเดียว + `LoanSharkLoanPlanReadBridge.TryGetPlanTerms` (reflection) — **ไม่แตะ `CityFinanceSystem`** · **ป้องกันเมือง**: `GetCityDefenseHeroes()` ไม่มี consumer เลย → แสดง "no effect on raids yet" ใน `HeroManagementPanel` + `HeroSwapPanel` | `d0a9307` |
| **A2** | ตรวจแล้ว **ไม่ต้องแก้**: `SeasonWeatherHUD` (เมือง) แสดง Season / `Day n/40` / Weather / กลางวัน-กลางคืน / เวลา · ดันเจี้ยนแสดงโซน + กลางวันกลางคืน + เวลา · **ไม่มี UI ใดใช้ `GameClock.DateString` หรือ Month/Year** (ใช้แค่ใน `GameClockSleepBridge`, `HeroGlobalSleepinessBridge` key, `GameClockSaveBridge`) · ไม่ลบ Month/Year · หมายเหตุ: `GameHUD.timeText` "Day {abs} HH:00" (ไม่อยู่ใน `Main.unity`) และ `CityDashboardPanel` "Day: {abs}" เป็นวันสะสม ไม่ใช่เดือน/ปี | — |
| **Part B** 🔒 | `GameBootstrapper.secondsPerHour` 30 → 50 | `593ed29` |
| **Q22** | `BossHeartItemRules.CountTier/TryConsumeTier` รับ `IInventorySystem` · `CityBuildingSystem` Unlock / UpgradeBuildingTier / ค่าหัวใจซ่อม → `TryConsumeTier` (legacy BossHeart จ่ายก่อนสำหรับ HEART_T1, all-or-nothing, T2/T3 เหมือนเดิม) · specialization/เกรด/reroll: `HeroHeartSpendIdRules` (UI) ส่ง id `BossHeart` เมื่อเลือก HEART_T1 และยังมี legacy → **ไม่แตะ `HeroGradeExchangeSystem`** | `3ba8ef3` |

## ไฟล์ล็อกที่แก้รอบนี้ — บรรทัด + เหตุผล

| ไฟล์ 🔒 | บรรทัด | เปลี่ยน | เหตุผล |
| --- | --- | --- | --- |
| `Core/GameBootstrapper.cs` | 76 | `secondsPerHour = 30f` → `50f` | Part B (อนุมัติ) |
| `Scenes/Main.unity` (ไม่อยู่ในรายการล็อก แต่แจ้ง) | 578 | `secondsPerHour: 30` → `50` | scene serialize ค่า 30 ไว้ ถ้าไม่แก้บรรทัดนี้ค่าในโค้ดจะไม่มีผลใน Main เลย — **ถ้าเจ้าของต้องการ diff บรรทัดเดียวจริง ๆ ให้ revert บรรทัดนี้ (แล้วจะยังเป็น 30)** |

ไม่ได้แตะ: `SaveSystem`, `CsvDataLibrary`, `LedgerSystem`, `InventorySystem`, `MarketSystem`, `HeroRosterSystem`, `HeroGradeExchangeSystem`, `CityFinanceSystem`, `MarriageSystem`, `ProposeInteraction`, `WeddingShopNpc`, `MarriageWeddingRingInventoryBridge` (ตรวจด้วย `git diff 1adbe6f..HEAD --stat`)

## Part B — ผลของ 30 → 50

มี **นาฬิกา 2 ตัว** ในเกม:

| นาฬิกา | ความเร็ว | ใครใช้ | ผลจาก 50 |
| --- | --- | --- | --- |
| `TimeSystem` (เดินโดย `GameBootstrapper.Update`, `unscaledDeltaTime`) | 30 → **50 วิจริง/ชม.** · 1 วัน = 12 → **20 นาที** | **วันใหม่ (`DailyCycleSystem.AdvanceDay` เมื่อชั่วโมงวนรอบ)** → settlement รายวัน, ฟาร์ม (`FarmSystem`, `FarmPlotWorldInteract`, `FarmGatherNode`, …ผ่าน `OnDayAdvanced`), ฤดู/อากาศ · รายชั่วโมง: `BossRaidManager` (wave ตาม `raidHour`), `KappaSpawnSystem` (เที่ยงคืน), `StaminaDepletionHandler` (เที่ยงคืน → วาร์ป/นอน), `CityBuffManager` (stamina regen/ชม.), `BuildingSystem` hourly opex (ปิดอยู่เพราะ `OpexSettledDaily`), `Am007NightPassiveIncomeHourTickBridge`, `PedestrianDayNightRespawnBridge` | ทุกอย่างช้าลง ×5/3 ตามเวลาจริง: พืชโตช้าลงต่อนาทีจริง, ช่วงระหว่างบอสบุกยาวขึ้น, stamina regen ต่อนาทีจริงลดลง 40% |
| `GameClock` (`timeScale` 60 = 60 วิ/ชม., 24 นาที/วัน) | **ไม่เปลี่ยน** | `DayNightSystem` / `DayNightVisuals`, `NightMarketController`, `NightEventSystem`, `FarmLightController`, `HeroGlobalSleepinessBridge`, `UtilityNightMarketNoticeBridge`, HUD เวลา (`TimeString`), รายละเอียดนาทีของพืช (`FarmCropDetailMinutesRules`) | ไม่มีผล — **สองนาฬิกาไม่ sync กันอยู่แล้ว** (ก่อน: 12 vs 24 นาที/วัน · หลัง: 20 vs 24) → VERIFY / Q24 |

- บอสบุก: `RaidActiveDurationSeconds = 1200` วิจริง (`Time.deltaTime`) ไม่เปลี่ยน · ตอนนี้ = 24 ชม. `TimeSystem` พอดี (เดิม = 40 ชม.)
- ไม่พบค่า 30 hardcode ที่อ้าง `secondsPerHour` (grep `secondsPerHour|SecondsPerHour|720` ใน Scripts)
- **เทสต์ที่ผูกกับ 30: ไม่พบ** (`720` ใน `BuildingDailyIncomeOpexV9Tests` = opex ของ RS003 ไม่เกี่ยว) → ไม่มีเทสต์ต้องแก้

## Q21–Q23

- **Q21:** คง BOSS_T1 — ไม่ทำอะไร
- **Q22:** ทำแล้ว (ดู batch)
- **Q23 (VERIFY เท่านั้น ไม่แก้ CSV):** แถว `3,HEART_T1,…,MS007` — `DungeonSystem` จับคู่ทั้ง **ชั้น AND ชนิดมอนสเตอร์** และชั้น 3 spawn แค่ MS003/MS002 → แถวนี้ไม่เคยตรง = **คาดหวัง 0 หัวใจ/รอบ** · ถ้าจับคู่แค่ MS007: ชั้น 9 (8 × 0.2 = 1.6) + ชั้น 10 (6 × 0.2 = 1.2) = **2.8/รอบ** · ตารางบอส: 1 roll ต่อชั้นที่เคลียร์ ได้ BOSS_T{min(floor,3)} 10/8/6% ≈ **0.66 หัวใจ/10 ชั้น** ก่อน pity · แถวอื่นของ drop table ก็ไม่ตรงกับ `DungeonFloors` (มีมาก่อน)

## เทสต์ที่เพิ่ม (ไม่ได้แก้เทสต์เดิม)

| เทสต์ | ครอบคลุม |
| --- | --- |
| `BossHeartManagerFallbackV9Tests` | manager ที่สร้างแบบ ref = null ยัง roll/grant หัวใจได้ |
| `WorldCoverageSolidV9Tests` | ฐานอาคาร (2×4 → 1.9×2.4, offset −0.8) · cap footprint + ค่าต่ำสุด · ค่าคงที่เดิมไม่เปลี่ยน · House ได้ฐาน / Well คงกล่องเต็ม · Placed footprint 4×4 → 3.8×2.4 · RD 0×0 / FP001 / AF001 ไม่ได้ · marker RS001 scale 2 → child box = world ÷ scale · NPC circle 0.35 world (trigger เดิมคงอยู่) · WaterZone inset 0.3 |
| `UiDailyEconomicsQuoteV9Tests` | ROI ใช้ฟิลด์รายวัน (ไม่โชว์รายชั่วโมง) · payback ceil · no payback · AM007 จริง · ราคารายการขาย = quote (fallback ไม่มี MarketSystem) · ตาม Q หลังขาย · อาคาร = sellBackPrice · ตัวเลขกู้ STARTER (11,000 / 1,572 ต่อวัน / ปรับ 158 / พอจ่าย 3 วัน) · ข้อความป้องกันเมือง |
| `CityHeartLegacyT1V9Tests` | ปลดล็อกด้วย legacy อย่างเดียวได้ · ใช้ legacy ก่อน T1 · T2 ไม่รับ legacy (ไม่หักเมื่อล้ม) · `HeroHeartSpendIdRules` map เฉพาะเมื่อมี legacy |

เทสต์ collider เดิม (`WorldMovementObstacleColliderSizeRulesTests`) ไม่แตะ

## เสี่ยง compile (ตรวจด้วยการอ่าน)

- ไฟล์ใหม่ทั้งหมดอยู่ใน `FantasyMerchant.Runtime` / `FantasyMerchant.Tests.Editor` · ไม่มีชื่อคลาส/ไฟล์ซ้ำ (ตรวจด้วย grep `class X\b`)
- `WorldMovementCoverageSolidHost` เปลี่ยนเป็น `public` เพราะไม่มี `InternalsVisibleTo` (เทสต์ต้องเรียก)
- `BossHeartItemRules.CountTier/TryConsumeTier` เปลี่ยนพารามิเตอร์ `InventorySystem` → `IInventorySystem` — caller เดิมส่ง `InventorySystem` ยัง bind ได้ (implicit conversion); ไม่มีการใช้เป็น method group
- `CityBuildingSystem` อ้าง `FantasyMerchant.Inventory.BossHeartItemRules` แบบเต็ม (ไม่มีคลาสชื่อ `Inventory` ใน namespace `FantasyMerchant` ที่จะชน — ตรวจแล้ว)
- `LoanSharkLoanPlanReadBridge.TryGetPlanTerms` ใช้ `is not` + pattern `is int p` (C# 9 — ไฟล์เดิมใช้ `is not` อยู่แล้ว)
- `LoanSharkApeBorrowOfferPanel` เพิ่ม `using FantasyMerchant.Economy;` · `Object` = `UnityEngine.Object` (ไม่มี `using System;` ในไฟล์)
- `EconomyDashboard` ใช้ field `ledger` (LedgerSystem) ซึ่งอาจ null ตอน refresh → เช็กแล้ว
- เทสต์ `WorldCoverageSolidV9Tests` ใช้ `Sprite.Create` + `NpcShopMerchantNpc` ที่มี `[RequireComponent(typeof(Collider2D))]` — เพิ่ม BoxCollider2D ก่อน AddComponent แล้ว · `Awake` ของ NpcShopMerchantNpc รันใน EditMode? (MonoBehaviour ไม่มี `[ExecuteAlways]` → ไม่รัน)
- `HeroManagementPanel` comment `/* */` แทรกก่อน `;` (ถูก syntax)

## VERIFY / ทำบางส่วน / งานค้าง

- ยังไม่ compile / ไม่รันเทสต์ / ไม่ได้ดูในเกม
- **ฐานอาคาร** สมมุติว่า pivot sprite อยู่กลาง/ล่างตาม `sprite.bounds` — ถ้า pivot ไม่ปกติ ฐานอาจเลื่อน (ต้องดูภาพ)
- **Placed_* footprint** สมมุติว่าตำแหน่ง marker = กลาง footprint · อาจบังคลิก/ทางเดินบน pad (§19.1 ทางเดิน ≥ 2.0) → ต้องทดสอบมือ
- **WaterZone** ที่มีสะพานทับ → ไม่ใส่ collider (ใช้การบล็อกตำแหน่งเดิม `LakeBridgeWalkableRules.BlocksHeroMovement` ใน Forest) · WaterZone ใน ShopInterior หลายฉากได้ collider เต็มกรอบ inset 0.3
- `NpcShop*Merchant` เดิมได้วงกลม 0.3 local จาก `WorldMovementActorColliderBridge.EnsureOnType` (เฉพาะช่วง bootstrap) — host ใหม่ปรับเป็น 0.35 world และครอบคลุมตัวที่เกิดทีหลัง
- ป้าย UI เป็นภาษาอังกฤษ เพราะ TMP font ที่ใช้ (`LiberationSans SDF`) ไม่มีอักษรไทย — ข้อความไทยตาม prompt จะเป็นกล่องสี่เหลี่ยม (Q25)
- สูตรกู้ใน `LoanInfoDisplayRules` **ลอก** จาก `CityFinanceSystem.TryTakeLoan/TickDailyFinance` (ล็อก) — ถ้าสูตรต้นทางเปลี่ยน ตัวเลขแสดงจะเพี้ยน
- **พบ bug เดิม (ไม่แก้):** `LoanSharkLoanPlanReadBridge.TryGetPrincipal` หา field ด้วย `NonPublic` อย่างเดียว แต่ `LoanPlan.planId/principal` เป็น public → คืน fallback 10,000 เสมอ (บังเอิญตรงกับ CSV STARTER) — method ใหม่ใช้ Public|NonPublic
- `NpcShopSellActions.GetDisplaySellUnitPrice` ไม่มี UI ใดใช้แสดง (path ขายของ merchant shop) → ไม่ได้แก้
- ป้องกันเมืองยังไม่เชื่อมกับการบุก (แค่แสดงข้อความ)
- Q22: legacy `BossHeart` ใน reroll ให้ tier 1 (เท่ากับ T1) · `RaidBossEnemy.bossDropItemId` ยังเป็น `"BossHeart"` (field ไม่ถูกใช้แจกแล้วตั้งแต่ H2)
- BossHeartManager GameObject อยู่ข้าม scene ไหม (DontDestroyOnLoad ของ bootstrapper) → VERIFY ในเกม
- E / F / G (collision รอบเก่า) — A3/A4 รอบนี้ครอบคลุมส่วน walk-through 3 จุด + ฐานอาคาร ส่วนที่เหลือของ E/F/G ยังไม่ทำ

## รอเจ้าของ (ทำใน Unity)

1. รัน EditMode + PlayMode ทั้งชุด (โดยเฉพาะ 4 ไฟล์เทสต์ใหม่ + `MainSceneWiringTests`, `WorldMovementObstacleColliderSizeRulesTests`, `CityBuildingSystemTests`, `BossHeartUnifiedIdV9Tests`)
2. วัดขนาด sprite อาคารจริง + ตรวจ importer/PPU
3. ภาพ before/after: ฐานอาคาร (เดินหลังหลังคาได้), NPC ร้าน, ขอบน้ำ/สะพาน, Placed_* บน pad
4. Manual NC-A.1–A.7
5. QA S01–S10 / U01–U07
6. ตรวจความรู้สึกวันละ 20 นาที (TimeSystem) เทียบ GameClock 24 นาที

## คำถามใหม่

24. **Q24:** `TimeSystem` (วัน/settlement/ฟาร์ม/บุก) กับ `GameClock` (กลางวันกลางคืน/ตลาดกลางคืน/HUD เวลา) เดินคนละความเร็ว (20 vs 24 นาที/วันหลังแก้) — ให้ sync กันไหม เช่นตั้ง `GameClock.timeScale` = 72 (50 วิ/ชม.) หรือให้ GameClock ตาม TimeSystem
25. **Q25:** ป้ายภาษาไทย ("รายได้/วัน", "ยังไม่มีผลต่อการบุก") ต้องมี TMP font ไทย — จะเพิ่ม font asset/fallback ไหม หรือใช้อังกฤษต่อ
26. **Q26:** อนุญาตให้ `CityFinanceSystem` เพิ่ม API อ่านเงื่อนไขแผนกู้ (แทน reflection + สูตรลอก) ไหม
27. **Q27:** `Main.unity:578` — ยืนยันให้คง 50 ใน scene (ไม่งั้นค่าในโค้ดไม่มีผล)

---

# รอบ 7 (Prompt รอบ 7 · Q24 ซิงก์นาฬิกา · Q26 API อ่านแผนกู้ · Q25/Q27 รับทราบ)

**ยังไม่ compile และยังไม่รันเทสต์** — ไม่มี Unity ตรวจด้วยการอ่านเท่านั้น · ไม่ใช่ OFFICIAL CLOSE

- **Q27:** คง `secondsPerHour: 50` ใน `Main.unity:578` — ไม่ได้ทำอะไรเพิ่ม
- **Q25:** ป้าย UI คงภาษาอังกฤษ — รอบนี้ไม่ได้เพิ่มข้อความไทยใน UI
- ระหว่างรอบเจ้าของ push `Claude_Code_Prompt_Round8.md` (+ แก้ Part C: คงเงินต้น/ดอกเบี้ย ขยายระยะ 20/30/45) → merge เข้า branch แล้ว (`c738a0a`, `c7b4d45`) · **ไม่ได้ทำรอบ 8** · ข้อขัดแย้ง 800/3,000/6,000 ด้านล่างจึงถือว่าเจ้าของตัดสินแล้วในรอบ 8 (คง 10,000/50,000/200,000)

## Batch ที่ทำ

| Batch | สิ่งที่ทำ | Commit |
| --- | --- | --- |
| **Q26** 🔒 | `CityFinanceSystem` เพิ่ม `struct LoanPlanTerms` + `TryGetLoanPlanTerms(planId, out terms)` (เงินต้น ดอกเบี้ย ระยะ ค่าปรับ ยอดชำระรวม งวด/วัน ค่าปรับต่องวด) ใช้สูตรเดียวกับ `TryTakeLoan` · `LoanSharkLoanPlanReadBridge` **ลบ reflection** → `TryGetPrincipal` คืนเงินต้นจริงของแผน (bug เดิม: ค้นแค่ `NonPublic` → ได้ fallback 10,000 เสมอ) · `LoanInfoDisplayRules` **ลบสูตรที่ลอกมา** → `FormatOffer(LoanPlanTerms)` · หน้าข้อเสนอหา finance ด้วย `LoanSharkFinanceCanonicalResolveBridge` (ตัวเดียวกับตอนกดยืม) | `07a1042` |
| **Q24** | `GameClock`: `SyncedSecondsPerHour = 50`, `ResolveTimeScale(s) = 3600 / s`, `DefaultTimeScale = 72`, `RealSecondsPerGameDay = 1200` · ค่า default `timeScale` 60 → `DefaultTimeScale` (72) · fallback 60 ใน `FarmCropDetailMinutesRules` / `FarmTileCropDetailQueryRules` → `GameClock.DefaultTimeScale` · **ไม่แตะ `GameBootstrapper`** (เทสต์ใหม่ล็อกให้ค่าใน source + `Main.unity` เท่ากับ `SyncedSecondsPerHour`) · ไม่ลบ Month/Year | `45755be` |
| Merge | owner doc รอบ 8 | `c738a0a` |
| Doc | รายงานรอบ 7 | (commit นี้) |

## ไฟล์ล็อกที่แตะรอบนี้

| ไฟล์ 🔒 | บรรทัด (หลังแก้) | เปลี่ยน |
| --- | --- | --- |
| `Economy/CityFinanceSystem.cs` | 55–108 (เพิ่มอย่างเดียว ระหว่าง `IsActionBlocked` กับ field ถัดไป) | `LoanPlanTerms` + `TryGetLoanPlanTerms` · เรียก `FindPlan` (private เดิม) แบบอ่านอย่างเดียว · **ไม่ lazy-load** แผน (ถ้ายังไม่ `Initialize` → คืน false) เพื่อไม่ให้พฤติกรรม `TryTakeLoan` เปลี่ยน · ไม่แก้เมธอด/สูตร/fallback เดิม |

ไม่แตะ: `GameBootstrapper` และไฟล์ล็อกอื่นทั้งหมด

## Q24 — ผล grep (จุดที่สมมติ 60 วิ/ชม. หรือ 24 นาที/วัน)

| ไฟล์ | ผล |
| --- | --- |
| `Environment/GameClock.cs` | `timeScale = 60` + doc "1 real minute = 1 game hour" → **แก้** เป็น 72 / ค่าคงที่ใหม่ · ไม่มี scene/prefab override (`grep timeScale:` ใน `.unity`/`.prefab`/`.asset` = 0; GameClock ถูก `AddComponent` ตอน runtime ใน `GameClockRuntimeHost`) |
| `Farm/FarmCropDetailMinutesRules.cs` | `DefaultTimeScale = 60` (fallback เมื่อ scale ≤ 0) → **แก้** เป็น `GameClock.DefaultTimeScale` · สูตร `24×60 ÷ scale` = นาทีจริง/วันเกม ใช้ scale จริงของนาฬิกาอยู่แล้ว → หลังแก้แสดง 20 นาที/วัน (ตรงกับวันใหม่ของ TimeSystem) |
| `Farm/FarmTileCropDetailQueryRules.cs` | fallback `60f` เมื่อไม่มี GameClock → **แก้** |
| `Farm/Decoration/FarmLightController.cs` | อ่าน `Hour` ของ GameClock เท่านั้น ไม่สมมติความเร็ว |
| `Environment/NightMarketController.cs` | อ่านชั่วโมง ไม่สมมติความเร็ว |
| `Environment/NightEventSystem.cs` | ตาม `OnHourChanged` ไม่สมมติความเร็ว |
| `Environment/DayNightSystem.cs` / `DayNightVisuals.cs` | ใช้ hour/minute ของเกม (`Hour*60+Minute`, `/24f`) = เวลาเกม ไม่ใช่วินาทีจริง |
| `City/Am007NightIncomeHourTickDedupRules.cs` | กันจ่ายซ้ำเมื่อ GameClock + TimeSystem ยิงชั่วโมงเดียวกัน — ตาม key (hour, day) ไม่สมมติความเร็ว · หลังซิงก์ความเร็ว สองนาฬิกายังคนละ phase ได้ (ดู VERIFY) |
| `City/Am009FamilyVisitorDailyBridge.cs` | fallback วันจาก `GameClock.Day` เมื่อไม่มี DailyCycle — ไม่สมมติความเร็ว |
| `Tools/EditorPlayClockTestGrant.cs` | `AdvanceMinutes(steps * 60)` = นาทีเกม ไม่ขึ้นกับ scale |
| อื่น ๆ | `ItemDatabase` 1440 = นาทีเกม/วัน · `HeroRosterSystem.GetRemainingSwitchCooldownSeconds` = วัน × 86,400 (วินาทีจริงตามปฏิทินจริง? ไม่สัมพันธ์กับนาฬิกาเกม — VERIFY มีมาก่อน) · `BossRaidManager.warningSeconds = 60` = วินาทีจริงของคำเตือน ไม่เกี่ยว |

**เทสต์ที่ผูกกับ 60/1,440 วินาที:** ไม่พบ — `FarmCropDetailMinutesRulesTests` ส่ง `timeScale = 60f` เข้า pure function ตรง ๆ (ไม่พึ่งค่า default) จึงไม่กระทบ · เทสต์ GameClock อื่น (`DayNightTests`, `GameClockSleepBridgeTests`, …) ใช้ `AdvanceMinutes`/`SetTime` ไม่พึ่งความเร็ว

## Q26 — ข้อขัดแย้งที่ต้องแจ้ง

- **prompt บอก "800/3,000/6,000 ตาม `LoanPlans.csv`" แต่ไฟล์จริงคือ 10,000 / 50,000 / 200,000** (rev75 §10 บรรทัด 732 เป็นแค่ข้อเสนอให้เปลี่ยน) · prompt รอบ 8 ระบุ `LOAN_PLAN_DECISION` ว่าง = ห้ามแก้ CSV → **ไม่ได้แก้ CSV** · `TryGetPrincipal` ตอนนี้คืนค่าจริงจาก CSV (= 10,000 / 50,000 / 200,000) · เทสต์เทียบกับ CSV + `TryTakeLoan` ไม่ hardcode 800
- ผู้ใช้ `TryGetPrincipal`: `LoanSharkApeInteractFlowBridge` (ข้อความ "Borrow X Gold now?") และ log ใน `LoanSharkApeBorrowChoiceBridge` เท่านั้น — ไม่มีโค้ดใดพึ่งค่า 10,000 · ผลเปลี่ยนเดียว: ถ้าโหลด CSV ไม่ได้ (fallback ของ CityFinance = STARTER 200) ข้อความจะแสดง 200 ตามจริงแทน 10,000
- **ปัดเศษ float ในสูตรเดิม:** `Mathf.CeilToInt(principal * (1f + rate))` คิดแบบ float32 → BIG 200,000 × 1.2 = **240,001** (ไม่ใช่ 240,000) · ถ้า CSV เปลี่ยนเป็น BIG 6,000 ตามข้อเสนอ จะได้ **7,201** (แผนเขียน 7,200), งวด 515 · STARTER 800 → 880 / 126 / ปรับ 13 · GROWTH 3,000 → 3,450 / 345 / ปรับ 42 · เป็นพฤติกรรมเดิมของไฟล์ล็อก ไม่ได้แก้ (Q28) · API ใหม่คืนค่าเดียวกับที่ยืมจริง (เทสต์ `Terms_EqualWhatBorrowingBooks`)

## เทสต์

| เทสต์ | ประเภท | ครอบคลุม |
| --- | --- | --- |
| `CityFinanceLoanTermsApiV9Tests` | ใหม่ | STARTER/GROWTH/BIG: แถว CSV = API · API = สิ่งที่ `TryTakeLoan` บันทึก (เงินที่ได้, หนี้รวม, งวด/วัน) · pin STARTER 11,000/1,572/158 และ GROWTH 57,500/5,750/690 (Assume CSV ยังเป็น 10,000@7 / 50,000@10 — ถ้ารอบ 8 เปลี่ยนระยะเป็น 20/30/45 เทสต์ pin จะถูกข้าม ไม่ล้ม) · แผนไม่รู้จัก → false · `TryGetPrincipal` = ค่าจริง ไม่ใช่ fallback · ข้อความข้อเสนอใช้ตัวเลข API · ฟิลด์ `LoanPlan` ยังอยู่ (ล้มถ้าเปลี่ยนชื่อ) |
| `GameClockTimeSystemSyncV9Tests` | ใหม่ | `timeScale × secondsPerHour = 3600` · นาฬิกาใหม่ = 72 · ค่าใน `GameBootstrapper.cs` และ `Main.unity` = 50 · 24 ชม.เกม = 1,200 วิจริง (จำลอง step เดียวกับ `Update` dt = 1 วิ, คลาดได้ ≤ 1 นาทีเกมจาก float) |
| `UiDailyEconomicsQuoteV9Tests` (ของรอบ 6, ยังไม่เคยรัน) | **แก้** | `Loan_Numbers_MirrorCityFinanceFormula` → `Loan_ActiveLine_CoverageAndOverdue`: เมธอดสูตรที่ลอกมา (`ResolveTotalRepay/Installment/MissPenalty`) **ถูกลบตามคำสั่ง Q26** เทสต์นี้จึงเรียกไม่ได้ ตัวเลขแผนย้ายไปตรวจกับ `CityFinanceSystem` ใน `CityFinanceLoanTermsApiV9Tests` — ไม่ได้แก้เพื่อให้ผ่าน |

## เสี่ยง compile (ตรวจด้วยการอ่าน)

- `GameClock`: `const float DefaultTimeScale = (MinutesPerHour * 60f) / SyncedSecondsPerHour;` — const จาก const int × float literal ÷ const float = constant expression ถูกต้อง · ใช้ก่อนประกาศได้ (const) · field initializer ใช้ const ได้
- `FarmCropDetailMinutesRules` อ้าง `Environment.GameClock.DefaultTimeScale` ใน namespace `FantasyMerchant.Farm` — resolve เป็น `FantasyMerchant.Environment` (ไฟล์ไม่มี `using System;` ที่จะชนกับ `System.Environment`)
- `CityFinanceSystem.LoanPlanTerms` เป็น public nested struct ใน class public · ใช้ `FindPlan` (private, คืน `LoanPlan` private) ภายในคลาสเดียวกัน — ไม่รั่ว type private ออก signature public
- `LoanSharkLoanPlanReadBridge` ลบ `using System.Reflection;` แล้ว ไม่มีโค้ดที่เหลือใช้
- `LoanInfoDisplayRules` เพิ่ม `using FantasyMerchant.Economy;` สำหรับ `CityFinanceSystem.LoanPlanTerms`
- ไม่มีโค้ดอื่นเรียก `ResolveTotalRepay/ResolveInstallment/ResolveMissPenalty` หรือ `FormatOffer(int, float, int, float)` / `TryGetPlanTerms` แบบ 6 พารามิเตอร์ (grep แล้ว)
- เทสต์ `GameClockTimeSystemSyncV9Tests` อ่านไฟล์ด้วย path สัมพัทธ์ (`Assets/...`) — ถูกเมื่อ working dir = root ของโปรเจกต์ (ปกติของ Unity Test Runner)
- ไม่มีชื่อคลาส/ไฟล์ซ้ำ

## VERIFY / ทำบางส่วน

- ยังไม่ compile / ไม่รันเทสต์
- ซิงก์ **ความเร็ว** แล้ว แต่ **phase** ของสองนาฬิกายังไม่ผูกกัน (GameClock เริ่ม 06:00 จาก `startHour`, TimeSystem มีชั่วโมงของตัวเอง; นอน → GameClock `SetTime(6,0)` ส่วน TimeSystem/DailyCycle เดินคนละทาง) → ชั่วโมงที่ HUD แสดงอาจไม่ตรงกับชั่วโมงที่บุก/วันใหม่เกิด (Q29)
- `secondsPerHour` ยังมี 2 ที่ (`GameBootstrapper` ล็อก + `GameClock.SyncedSecondsPerHour`) — กันหลุดด้วยเทสต์ ไม่ใช่ด้วยโค้ด เพราะห้ามแก้ `GameBootstrapper` เพิ่ม
- ช่วงกลางวัน/กลางคืน (`DayNightSystem`) ตอนนี้ 20 นาทีจริง/วัน (เดิม 24) — ตลาดกลางคืน/Zincrae/AM007 กลางคืนสั้นลงตามสัดส่วนเวลาจริง
- ค่าปรับที่แสดง = ค่าปรับของงวดเต็ม (งวดสุดท้ายที่หนี้น้อยกว่างวด ค่าปรับจริงจะน้อยกว่า: `min(installment, debt) × rate`)

## รอเจ้าของ (ทำใน Unity)

1. compile รอบ 1–7 และรัน EditMode + PlayMode ทั้งชุด
2. สร้าง TMP Font Asset ไทย (Q25) — ก่อนนั้นห้ามใส่ข้อความไทยใน UI
3. วัด sprite/PPU · ภาพ before/after
4. Manual NC-A.1–A.7 · QA S01–S10 / U01–U07
5. ตัดสิน `LOAN_PLAN_DECISION` (CSV 10,000 → 800 หรือไม่)

## คำถามใหม่

28. **Q28:** สูตรกู้ใน `CityFinanceSystem` ปัดแบบ float32 → BIG ได้ 240,001 (และ 7,201 ถ้าใช้ 6,000) — ให้แก้เป็นคิดด้วย integer/decimal ไหม (แตะสูตรในไฟล์ล็อก)
29. **Q29:** ให้ผูก phase ของ GameClock กับ TimeSystem ด้วยไหม (เช่น GameClock อ่านชั่วโมงจาก TimeSystem) หรือพอแค่ความเร็วเท่ากัน

---

# รอบ 8 (rev 76 · Prompt รอบ 8 · โทษตาย §7.5 · บอสบุก §8.1–8.3 · เงินกู้ term · Q28/Q29) — รอบสุดท้ายที่เพิ่มโค้ด

**ยังไม่ compile และยังไม่รันเทสต์** — ไม่มี Unity ตรวจด้วยการอ่านเท่านั้น · ไม่ใช่ OFFICIAL CLOSE

## ขั้น 0 (อ่านอย่างเดียว)

| # | หัวข้อ | ผล |
| --- | --- | --- |
| 1 | `DeathPenaltyHandler` | สร้างตอน runtime (`RuntimeInitializeOnLoadMethod` → `EnsureRuntime`) — **ไม่อยู่ใน scene/prefab ใด** (`grep goldPenaltyPercent:` = 0) → ไม่มีค่า Serialized ที่ override · consumer: `PlayerStats` → `NotifyHpDepleted` · `DeathPenaltyPanel` แสดงยอด · เทสต์เดิม `DeathPenaltyPlayModeTests.CalculatePenalty_UsesPercentAndCap` ส่ง 0.05/50 เข้าไปตรง ๆ (ผลยังเท่าเดิมหลังเปลี่ยนเป็น floor: 2,000→50, 200→10, 0→0) · `DeathFlow_*` ใช้ทอง 200 → หัก 20 ยัง `Less` ผ่านตามตรรกะ |
| 2 | ปลดล็อกเงินกู้ | **ไม่มี property `progressionStep`** · เงื่อนไขจริงอยู่ใน `GameBootstrapper.ApplyProgressionLocks`: `GamePhaseManager.Current >= Phase3 && enableLoanSharkInStep9` (Main.unity = 1) → ใช้ `GamePhaseManager.Current >= Phase3` (static, อ่านได้) · หมายเหตุ: bridge ของ Ape (`LoanSharkLoanRequestBridge`, `LoanSharkFinanceEnsureBridge`, `LoanSharkShopInteriorManager`, `LoanSharkInteriorLoanInputBridge`) เรียก `SetLoansEnabled(true)` เองตอนคุยกับ Ape (มีมาก่อน) |
| 3 | "มีอาคารถูกทำลาย" ในรอบบุก | **มีตัวบอกที่เชื่อถือได้:** ทุกการทำลายผ่าน `CityBuildingSystem.ApplyRaidDamage(..., out structureDestroyed)` (ทั้งทาง `CityDefenseSystem.DamageBuilding` และ fallback) → `RaidBossEnemy.OnCityStructureDestroyed` → `BossRaidManager.OnCityStructureRuined` · **พฤติกรรมเดิม:** อาคารพัง 1 หลัง = จบการบุกทันที (Failed → บอสถูก Destroy โดยไม่ `Defeat`) → **ไม่ได้ BossDrop 50 ด้วย** (รวม 0 ไม่ใช่ 50) — ดู Q30 |
| 4 | นาฬิการะหว่างบุก | นาฬิกา **ไม่ pause** ระหว่างบุก · `BossRaidManager` นับด้วย `Time.deltaTime` (วินาทีจริง หยุดเมื่อ `Time.timeScale = 0`) ไม่ใช่เวลาเกม · TimeSystem เดินด้วย `unscaledDeltaTime` (เดินต่อแม้ pause) |

## Batch ที่ทำ

| Batch | สิ่งที่ทำ | Commit |
| --- | --- | --- |
| **Q29** | `GameClock` ตาม `TimeSystem`: ระหว่างผูก นาทีเดินได้ถึง :59 เท่านั้น ชั่วโมงเปลี่ยนเมื่อ TimeSystem tick (เดินหน้า 1 นาที → event ปกติ) · ช่องว่างใหญ่ (pause) เดินหน้าทีละนาทีจน event ครบครั้งเดียว · นาฬิกานำหน้าต้นทาง > 12 ชม. → snap เงียบ · `TimeSystem.SetHourSilently` (ไม่ยิง event ไม่แตะวัน) · `GameClockTimeSystemFollowHost` (Fix 7) ผูกเมื่อ TimeSystem initialize แล้ว และ **seed ชั่วโมงของ TimeSystem จาก GameClock ครั้งเดียว** (เวลาที่เซฟไว้ตอนโหลด; TimeSystem ไม่ได้ถูกเซฟ) · ตื่นนอน: TimeSystem → 06:00 ด้วย · ไม่แตะ `GameBootstrapper` · timeScale ยัง 72 | `10e94bd` |
| **A** | โทษตาย 10% ของทองที่ถือ **ปัดลง** ไม่ติดลบ ≤ เพดาน · เพดาน 50 ก่อนปลดล็อกกู้ / 200 หลังปลดล็อก (Phase 3) · ยอดคงที่ตั้งแต่ HP = 0 (ที่แสดงบนแผง) และหัก **ครั้งเดียว** ตอนยืนยัน (เดิมคำนวณใหม่ตอนยืนยัน) · เดิม round + ขั้นต่ำ 1 → ตอนนี้ floor (ทอง 9 → 0) | `520c8c5` |
| **B** | `BossEventTable.csv` wave_001: 22 → **10**, 100 → **20** (warning 10 คงเดิม ไม่มีแถว 2–3) · `Main.unity` `raidWaves` + `SceneSetupTool` ปรับตาม (scene ถูกล้างและโหลดจาก CSV ทุกครั้งใน `Initialize` อยู่แล้ว) · `RaidActiveDurationSeconds` 1,200 → **120** (`Time.deltaTime`) · RaidClear ผ่าน `BossRaidRewardRules`: 0 ถ้ามีอาคารถูกทำลายในรอบนี้, จ่ายครั้งเดียวต่อรอบ · loader fallback 100 → 20 · คำเตือน "เหลือ 5 นาที" แสดงเฉพาะรอบที่ยาวกว่า 300 วิ (ไม่งั้นขึ้นทันทีที่เริ่ม) · BossDrop 50 ไม่เปลี่ยน · ไม่มีโค้ดอื่นพึ่ง 22:00 (`grep`) | `a4cf459` |
| **C** | `LoanPlans.csv` เฉพาะ `term_days` 7/10/14 → **20/30/45** | `20acce6` |
| **D Q28** 🔒 | `CityFinanceSystem` บรรทัด `totalRepayment` 2 จุด (ยืมจริง + `TryGetLoanPlanTerms`) → `(int)Math.Ceiling(principal × (1m + (decimal)interest))` · BIG 240,001 → **240,000** · ค่าอื่นของ loader/เทสต์เดิม (100/150/300/500 × 0/0.05/0.1) ให้ผลเท่าเดิม (ตรวจด้วย float32 vs decimal) | `bfca4b1` |

## ไฟล์ล็อกที่แตะรอบนี้

| ไฟล์ 🔒 | บรรทัด (หลังแก้) | เปลี่ยน |
| --- | --- | --- |
| `Economy/CityFinanceSystem.cs` | 90–91 (`TryGetLoanPlanTerms`), 172–173 (`TryTakeLoan`) | บรรทัด `totalRepayment` float → decimal + comment · ไม่แตะส่วนอื่น |

ไฟล์ล็อกอื่นไม่ได้แตะ (`git diff 4e73fcb..HEAD --stat`) — ไม่มีข้อไหนต้องหยุดเพราะไฟล์ล็อก

## Part C — ตรวจก่อนแก้

1. **เทสต์ผูก term 7/10/14:** `CityFinanceLoanTermsApiV9Tests.Starter_And_Growth_PinnedNumbers` → `Assume` (term 7/10) ไม่ผ่าน → **ถูกข้าม (Inconclusive) ไม่ล้ม** · ไม่ได้แก้ · ตัวเลขใหม่ที่เสนอให้เจ้าของ pin: STARTER 11,000 / 550 / ปรับ 55 · GROWTH 57,500 / 1,917 / 231 · BIG 240,000 / 5,334 / 801 (ใส่ไว้แล้วในเทสต์ใหม่ `CityFinanceLoanRoundingV9Tests.RoundEight_Terms_Installments` — ส่วนเทสต์เก่าให้เจ้าของตัดสินว่าจะ pin ใหม่หรือลบ) · เทสต์อื่น (`CityFinanceSystemTests`, `LoanRepayBorrowCooldownBridgeTests`, `LoanSharkLoanRequestBridgeTests`, `DailySettlementLp8V9Tests`) ใส่ CSV ของตัวเอง ไม่กระทบ · `LoanDelinquencyStreakBridgeTests` ใช้ STARTER จริงแต่ดูดทองออกหมด → ไม่ขึ้นกับงวด
2. **เกณฑ์อาแปะ:** `DelinquentDays` (นับวันพลาด) > 3 และ `DelinquencySystem` block/severe = 3 — **ผูกกับวันค้าง ไม่ใช่ term** · term ยาวขึ้น = มีวันที่ต้องจ่ายมากขึ้น (เสี่ยงพลาดได้นานขึ้น) แต่งวดเล็กลง 2.9–3.2 เท่า · หนี้ปิดเมื่อ `outstandingDebt == 0` หรือ `remainingDays == 0` (นับเฉพาะวันที่จ่าย) ไม่เพี้ยน
3. **fallback 200/500:** ใช้เมื่อโหลด `Resources/Data/LoanPlans` ไม่ได้หรือไม่มีแถว · `Main.unity` ไม่ได้ assign `loanPlansCsv` และไฟล์มีอยู่ → **dead path ในเกมปกติ** (ไม่แตะ; ขัดกับ §10.2 "ห้าม fallback 200 แบบเงียบ")
4. **coverage (§10.2, surplus ÷ งวด, เกณฑ์ ≥ 1.5)** เทียบงบ §9.7 (ทองรวมต่อวัน — surplus จริงต่ำกว่านี้):

| แผน | งวด/วัน | surplus ที่ต้องมีให้ coverage 1.5 | เทียบงบ |
| --- | --: | --: | --- |
| STARTER | 550 | 825 | D8–30 (800–2,000) ต้นช่วงยังไม่ถึง · ปลายช่วง coverage ≈ 3.6 |
| GROWTH | 1,917 | 2,876 | D31–90 (2,000–6,000) ต้นช่วง coverage ≈ 1.04 · ปลายช่วง ≈ 3.1 |
| BIG | 5,334 | 8,001 | **เกินงบสูงสุด D31–90 (6,000 → coverage ≈ 1.12)** |

## เทสต์ใหม่ (ไม่ได้แก้เทสต์เดิม)

| เทสต์ | ครอบคลุม |
| --- | --- |
| `GameClockFollowsTimeSystemV9Tests` | seed จากนาฬิกาที่เซฟ · รอ TimeSystem initialize · ไม่ข้ามชั่วโมงเอง (หยุด :59) · 10:00 ตรงกัน + event 1 ครั้ง/tick · ข้ามวัน (23→0) ทั้งคู่ +1 วัน · ตื่นนอนทั้งคู่ 06:00 แล้วเดินตรงกัน · นาฬิกานำหน้า snap ไม่ยิงวัน · `SetHourSilently` ไม่ยิง event |
| `DeathPenaltyV9Tests` | 1,500→150 · 5,000 หลังปลดล็อก→200 · 5,000 ก่อน→50 · 40→4 · 0→0 · ติดลบ→0 · 9→0 · 499→49 · Phase 3 = ปลดล็อก · ไม่เกินทองที่มี |
| `BossRaidRoundOneV9Tests` | CSV 1 แถว 10:00 / 20 / 10 วิ · 120 วิ · 50 + 20 = 70 ≤ 70 · มีอาคารพัง → 50 (rule) · ปิดรอบได้ 20 ไม่ใช่ 100 และจ่ายครั้งเดียว · มีอาคารพัง → RaidClear 0 |
| `CityFinanceLoanRoundingV9Tests` | 11,000 / 57,500 / 240,000 พอดี · งวด = ceil(total ÷ term) · ยืมจริงบันทึกยอดเดียวกัน · term ใหม่ → 550 / 1,917 / 5,334 |

## เสี่ยง compile (ตรวจด้วยการอ่าน)

- `GameClock` เพิ่ม `using FantasyMerchant.Core;` (TimeSystem) — namespace `FantasyMerchant.Environment` ใช้ `Core` ได้ (GameClockSleepBridge ทำอยู่แล้ว) · ไฟล์มี `using System;` อยู่ก่อน ไม่มีชนชื่อ `TimeSystem`
- `GameClock.OnDestroy` ใหม่ (ไม่มีของเดิม) · `SyncToSourceHour(int)` ตรง signature `Action<int>` ของ `TimeSystem.OnHourChanged`
- `GameClockTimeSystemFollowHost` เรียก `FindFirstObjectByType<T>` จาก static method ของ MonoBehaviour (สืบทอด static ของ `Object`)
- `DeathPenaltyHandler`: `const` ใช้เป็นค่าเริ่ม field `[Range]` ได้ · `System.Math.Floor` (ไฟล์มี `using System;` — `Math` ไม่ชน `Mathf`) · เพิ่ม `using FantasyMerchant.Core;` สำหรับ `GamePhaseManager`/`GamePhase`
- `BossRaidManager.RaidActiveDurationSeconds` เปลี่ยน `private const` → `public const` · `BossRaidRewardRules` namespace เดียวกัน
- `CityFinanceSystem`: `principal * (1m + (decimal)float)` — int × decimal = decimal, `System.Math.Ceiling(decimal)` คืน decimal → cast `(int)` · float→decimal explicit cast ถูกต้อง (ปัด 7 หลัก: 0.1f → 0.1m)
- เทสต์ใช้ reflection อ่าน field private (`raidWaves`, `activeWave`, `buildingDestroyedThisRaid`, `raidClearPaidThisRaid`) — ชื่อตรงกับโค้ด
- ไม่มีชื่อคลาส/ไฟล์ซ้ำ

## VERIFY / ทำบางส่วน

- ยังไม่ compile / ไม่รันเทสต์
- **Q30 (สำคัญ):** prompt ต้องการ "มีอาคารพัง = 50 ทอง (BossDrop ยังจ่าย)" แต่ในโค้ดเดิม อาคารพังหลังแรก = การบุกจบทันทีและบอสหายไปโดยไม่ตาย → ได้ **0** ทอง · การทำให้บุกต่อหลังอาคารพังเป็นการเปลี่ยน combat/AI (ห้าม) → ไม่ได้แก้ · ตอนนี้ RaidClear guard ถูกต้องตาม rule แต่ในเกมจริงกรณี "บอสตาย + มีอาคารพัง" ยังเกิดไม่ได้
- **โทษตาย:** ยอดคงที่ ณ ตอนตาย — ถ้ามีรายได้/รายจ่ายระหว่างแผงเปิด (เช่น settlement) จะหัก `min(ยอดที่แสดง, ทองตอนนั้น)`
- **Q29:** seed TimeSystem จาก GameClock ตอนผูก → หลังโหลดเซฟ เวลาบุก/วันใหม่จะเดินจากเวลาที่เซฟ (เดิม TimeSystem เริ่ม 06:00 ทุกครั้งที่โหลด) · ตื่นนอนตั้ง TimeSystem 06:00 → **ป้องกันวันซ้ำ** (เดิม: นอนตอน 22:00 → DailyCycle +1 จากการนอน แล้ว TimeSystem ยังเดินจาก 22 → ข้ามเที่ยงคืนอีก 2 ชม.ต่อมา → `AdvanceDay` อีกครั้ง) — เปลี่ยนจังหวะวันในเกม ต้องทดสอบใน Unity · เฉพาะทางนอน `SleepSequence.OnWakeFadeToClearComplete` เท่านั้นที่ผ่าน `ApplyWakeClockReset` (ทาง `SleepPanel`/`PlayerStats` ที่เรียก `AdvanceDay` ตรง ๆ VERIFY ว่าจบที่ SleepSequence ด้วยไหม)
- `EditorPlayClockTestGrant` (เครื่องมือ) เลื่อน GameClock อย่างเดียว → ขณะผูก tick ถัดไปจะ snap กลับตาม TimeSystem
- PlayMode tests ที่ขับ GameClock ด้วย `Update` และมี TimeSystem ในฉาก จะถูกผูกโดย host (หยุดที่ :59 จน TimeSystem tick) → VERIFY ตอนรัน PlayMode
- 120 วิเป็น TARGET (100–150) — รอเจ้าของวัด time-to-kill

## รอเจ้าของ (ทำใน Unity)

1. compile รอบ 1–8 · รัน EditMode + PlayMode ทั้งชุด
2. วัด time-to-kill ของบอส (120 วิพอไหม)
3. ตัดสินเทสต์ pin เก่า `Starter_And_Growth_PinnedNumbers` (ตอนนี้ถูกข้าม)
4. Manual NC-A.1–A.7 · QA S01–S10 / U01–U07 · TMP font ไทย · sprite/PPU · before/after

## คำถามใหม่

30. **Q30:** อาคารพังระหว่างบุก → ปัจจุบันบุกจบทันที (0 ทอง) — ต้องการให้บุกต่อจนบอสตาย/หมดเวลาเพื่อให้ได้ BossDrop 50 ไหม (เปลี่ยนพฤติกรรมการบุก)
31. **Q31:** BIG coverage < 1.5 แม้ที่งบสูงสุด — ยอมรับหรือปรับ term/principal
32. **Q32:** fallback แผนกู้ 200/500 ขัด §10.2 ("ห้าม fallback เงียบ") — ให้เปลี่ยนเป็นปิดการกู้ + ข้อความไหม (แตะไฟล์ล็อก)

---

# รอบ 9 (Prompt รอบ 9 · Q30 บอสอยู่ครบเวลา · ค่าคาดหวังเทสต์เงินกู้) — รอบสุดท้ายก่อนเจ้าของเข้า Unity

**ยังไม่ compile และยังไม่รันเทสต์** — ไม่มี Unity ตรวจด้วยการอ่านเท่านั้น · ไม่ใช่ OFFICIAL CLOSE · อ่าน `Owner_Decisions_Round8_Q30-Q32.md` แล้ว

## ขั้น 0 (อ่านอย่างเดียว)

1. **จุดที่จบการบุกเมื่ออาคารพัง:** `BossRaidManager.OnCityStructureRuined` (เดิม: หยุด countdown → `Failed` → `CleanupActiveBoss(destroy)` → `Idle` → ปิด alert) — ผูกกับ `RaidBossEnemy.OnCityStructureDestroyed` ใน `RaidCoroutine`, `CompleteDeferredSpawn`, `TryCommerceRespawnIfMissing` · **ผู้พึ่งพฤติกรรมนี้:** ข้อความ UI "City ruined … raid failed." (ในเมธอดเดียวกัน) · เทสต์ `RaidBossSiegePlayModeTests.RuinEvent_SetsRaidToFailed` (คาดว่า State = Idle หลังอาคารพัง) · **ไม่มี** UI/อาแปะ/ระบบอื่นอ่าน `RaidState.Failed` (grep: ใช้เฉพาะ Active/Warning ใน `BossRaidCommerceSpawnRetryBridge`, `RaidCombatPlayerHudBridge`, `PlayerVitalsBossRaidVisibilityRules`, `SaveSystem`)
2. **ถ้าบุกต่อ ทำลายได้กี่หลัง:** `RaidBossEnemy.ResolveNearestTarget` เลือกอาคารที่ใกล้บอสที่สุด **ไม่กรองอาคารที่พังแล้ว** และบอสหยุดยืนที่เป้าเมื่อถึงระยะ (`cityReachDistance`) ไม่มี knockback → บอสตีอาคารหลังเดิม (durability 0) ซ้ำทุก 2.25 วิ ไม่เปลี่ยนเป้า → **อาคารพังต่างหลังได้สูงสุด 1 หลังต่อรอบ** (ตัวจำกัดเกิดจาก AI เดิมโดยบังเอิญ ไม่ใช่กลไกจำกัดที่ตั้งใจ) · การพังซ้ำ: `damagedBuildingIds` เป็น `HashSet` (ไม่ซ้ำ) และ event มีผู้ฟังเดียว (`BossRaidManager`) → **ไม่ต้องเพิ่มกลไกจำกัดใหม่ → ทำ Part A ได้** · ถ้าในอนาคตบอสถูกผลัก/เปลี่ยนเป้า จำนวนอาจเพิ่ม (VERIFY)

## Batch ที่ทำ

| Batch | สิ่งที่ทำ | Commit |
| --- | --- | --- |
| **A Q30** | `OnCityStructureRuined` เหลือแค่ตั้ง `buildingDestroyedThisRaid` + ข้อความครั้งแรก ("no raid-clear bonus. Defeat the boss before time runs out!") — **ไม่จบการบุก** ไม่ทำลายบอส · ทางจบเหลือ 2: **บอสตาย** (`Defeat` → BossDrop 50 + `TryRollAndGrant` → `OnRaidCleared` → RaidClear 20 เฉพาะไม่มีอาคารพัง) หรือ **หมด 120 วิ** (`TickRaidCountdown` → `AbortRaidStateForPersistence`: ไม่จ่าย ไม่มีหัวใจ — เดิมอยู่แล้ว) · ไม่แตะ AI/hitbox | `cee12ec` |
| **B** | `CityFinanceLoanTermsApiV9Tests.Starter_And_Growth_PinnedNumbers`: ค่าคาดหวังใหม่ STARTER 11,000/550/55 · GROWTH 57,500/1,917/231 · **BIG 240,000/5,334/801 (เพิ่ม)** — ตรวจกับสูตรจริงก่อนแก้ (total = decimal แล้ว ceil; งวด = `CeilToInt(total / (float)term)`; ค่าปรับ = `CeilToInt(งวด × rate)` float32 → 55.0 / 230.04 / 800.10 → 55 / 231 / 801) ตรงทุกตัว · `Assume` (ข้ามได้) → `Assert` แถว CSV (เข้มขึ้น ไม่ข้ามเงียบ) · ไม่ลบเทสต์ ไม่หย่อนเกณฑ์ | `f59577b` |
| Doc | รายงานรอบ 9 | (commit นี้) |

Part C (Q31 ยอมรับ BIG coverage, Q32 คง fallback) — ไม่ได้ทำอะไรตามคำสั่ง

## ไฟล์ล็อกที่แตะรอบนี้

**0 ไฟล์** (`git diff 1e5d45d..HEAD --stat`) — `BossRaidManager` และเทสต์ไม่อยู่ในรายการล็อก

## เทสต์

| เทสต์ | ประเภท | ครอบคลุม |
| --- | --- | --- |
| `RaidFullDurationV9PlayModeTests` (PlayMode — ต้องมี `Destroy` จริงของบอส) | ใหม่ | อาคารพังแล้วการบุกยัง Active (ตีซ้ำก็ยัง Active) → บอสตาย = **50** ไม่มี RaidClear · บอสตายไม่มีอาคารพัง = **70** · หมดเวลา (มีอาคารพังด้วย) = **0** ไม่มี event ตาย (ไม่มี BossDrop/หัวใจ) บอสถูกลบ · จ่ายครั้งเดียวต่อรอบ (ForceClear/หมดเวลาหลังจบ ไม่จ่ายเพิ่ม) |
| `CityFinanceLoanTermsApiV9Tests.Starter_And_Growth_PinnedNumbers` | แก้ค่าคาดหวัง (อนุมัติ) | ดู Part B |
| **`RaidBossSiegePlayModeTests.RuinEvent_SetsRaidToFailed`** | **ขัดกับกฎใหม่ — ไม่ได้แก้** | คาดว่า `State == Idle` หลังอาคารพัง → ตอนนี้จะเป็น `Active` → **จะล้ม** รอเจ้าของตัดสิน (เสนอ: เปลี่ยนเป็นคาดว่า Active + `buildingDestroyedThisRaid == true`) |
| เทสต์รอบ 8 `BossRaidRoundOneV9Tests` | ไม่ขัด | ตั้ง flag ตรง ๆ แล้ว `ForceClearActiveRaid` — ผลเท่าเดิม |

## เสี่ยง compile (ตรวจด้วยการอ่าน)

- `OnCityStructureRuined` ยังเป็น `private void (GameObject)` ตรง `Action<GameObject>` · `building != null ? building.name : …` (เลี่ยง `?.` กับ UnityEngine.Object)
- `StopRaidCountdownFields`, `CleanupActiveBoss` ยังถูกใช้ที่อื่น (ไม่เกิด warning unused)
- PlayMode test อยู่ใน asmdef `FantasyMerchant.Tests.PlayMode` (อ้าง `FantasyMerchant.Runtime`) · ใช้ reflection ชื่อ `raidWaves`, `activeWave`, `activeBoss`, `buildingDestroyedThisRaid`, `raidClearPaidThisRaid`, `OnBossDefeated`, `OnCityStructureRuined`, `TrySiegeCityBuilding`, `defaultRaidDurabilityMax`, `cityBuildingSystem`, `buildingId`, `targetBuildings` — ตรงกับโค้ดปัจจุบัน · `CityBuildingSystem.Initialize(ILedgerSystem)` มี overload นี้
- `Assert.IsTrue(boss == null)` ใช้ Unity `==` (destroyed = null หลัง 1 frame)
- ไม่มีชื่อคลาส/ไฟล์ซ้ำ

## VERIFY

- ยังไม่ compile / ไม่รันเทสต์
- ตัวจำกัด "1 หลังต่อรอบ" มาจาก AI เดิม (ไม่เปลี่ยนเป้าหลังอาคารพัง) — ถ้าเจ้าของอยากให้บอสเดินไปตีหลังถัดไปจะเป็นงาน AI (ห้ามรอบนี้)
- ระหว่างเวลาที่เหลือ บอสยังยืนตีอาคารที่พังแล้วและโจมตีผู้เล่นได้ (`TryAttackPlayer` เฉพาะตอนเดิน — VERIFY ใน Unity ว่าผู้เล่นเข้าไปตีบอสได้สะดวก)
- PlayMode test ใช้ `BossHeartDropTable.csv` แถว BOSS_T1 (gold 50) และไม่มี `BossHeartManager` ในฉากทดสอบ (log warning "BossHeartManager not found" — ไม่ใช่ error)

## รอเจ้าของ (ทำใน Unity)

1. compile รอบ 1–9 · รัน EditMode + PlayMode ทั้งชุด
2. ตัดสิน `RaidBossSiegePlayModeTests.RuinEvent_SetsRaidToFailed` (ขัดกับ Q30)
3. วัดเวลาฆ่าบอส (120 วิพอไหม)
4. Manual NC-A.1–A.7 · QA S01–S10 / U01–U07 · TMP font ไทย · sprite/PPU · before/after · ยืนยันว่า `LoanPlans.csv` โหลดตอน runtime (Q32)

---

# รอบ 10–11 (กำแพงห้องร้าน · 5 เรื่องจากการเล่นจริง) — 2026-11-28/29

สาขา `feature/v9-targeted-fixes` · push ครบแล้ว · **ไฟล์ล็อกที่แตะ: 0**

## สถานะรวม — ใช้ติ๊กหลังมิ้วเทส

| # | เรื่อง | commit | automated | มิ้วเทสแล้ว |
|---|--------|--------|-----------|-------------|
| A | กระเป๋า — ของเก็บในโลกเข้ากระเป๋าฮีโร่ | `6c51c01` | ✅ | ✅ **ผ่าน** (รูปที่ 6) |
| B | ร้านขายอุปกรณ์ตกปลา เข้าได้ | `4bd13f8` + `46ac7d2` | ✅ | ✅ **ผ่าน** |
| C | ห้องร้าน — NPC ในร้านเดินทะลุไม่ได้ | `4bd13f8` | ✅ | ✅ **ผ่าน** (รอบ 12) |
| D | ห้องร้าน — กำแพงเป็นของจริง | `f2a62cd` | ✅ | ✅ **ผ่าน** (รอบ 12) |
| E | โซนการค้า — play area ถูกต้อง | `46ac7d2` | ✅ | ✅ **ผ่าน** (รอบ 11) |
| F | โซนการค้า — เดินชนร้าน/บ้าน NPC ได้ ทะลุไม่ได้ | `8245991` | ✅ | ✅ **ผ่าน** (รอบ 11) |
| G | ในบ้าน — เตียง/ตู้/ของตกแต่ง เดินทะลุไม่ได้ | `9ce8c86` | ✅ | ✅ **ผ่าน** (รอบ 11) |
| H | ตายแล้วตื่นในบ้าน บนเตียง | `1698505` → `fbb7642` → `2c1b188` | ✅ | ✅ **ผ่าน** (รอบ 13) |
| I | กลับจากโซน → ยืนหน้าประตูวาร์ปบน Main | `cd426c2` → `fbb7642` | ✅ | ✅ **ผ่าน** (รอบ 12) |

### รอบ 11 — ทำไม H กับ I ไม่ผ่าน (แก้ใน `fbb7642`)

ทั้งคู่จบที่ **`(18.28, -1.95)` เป๊ะเดียวกัน** ทั้งที่เส้นทางโค้ดคนละตัว → ตัวที่สามเขียนทับ

`Core/PlayerPositionMainLateApplyBridge` (คืนตำแหน่งที่เซฟ) = order **1200** / **90 เฟรม**
ตัวของเรา = order **1101** / **45 เฟรม** → รันทีหลังในเฟรมเดียวกัน และอยู่ยาวกว่าเท่าตัว

`CancelPendingApply()` มีอยู่แล้ว แต่เรียกครั้งเดียวไม่พอ เพราะ `PlayerPositionPendingRestoreBridge` ติดอาวุธใหม่ทีหลังเมื่อ Main + player พร้อม

แก้: ยกเลิก**ทุกเฟรม**ตลอดหน้าต่าง · เลิกออกจากลูปเร็วตอน `distance < 0.05` (เหตุที่ยอมแพ้ตั้งแต่เฟรมแรก) · ดึงกลับเฉพาะตอนถูกเทเลพอร์ต (เกณฑ์ 2.0 หน่วย เทียบกับเดิน ~0.07/เฟรม) เพื่อไม่สู้กับปุ่มเดินผู้เล่น · `DeathRespawnHouseBedBridge` สั่ง hold เดียวกันที่ตำแหน่งเตียง

**ไม่แตะระบบเซฟ** ใช้ API ยกเลิกที่มีอยู่แล้ว · EditMode 1453/1453 · PlayMode 50/50

**automated = EditMode 1452/1452 · PlayMode 50/50** — ย้ำว่าเทสต์เขียวไม่เท่ากับเกมถูกต้อง ข้อ C–I ยังต้องให้เจ้าของเล่นเอง

## ต้นเหตุร่วมที่เจอรอบนี้: ppu 64 บน `Texture2D.whiteTexture`

`Texture2D.whiteTexture` เป็น **4×4 px** การใส่ ppu `64f` ทำให้ sprite = 4/64 = **0.0625 หน่วย** ขณะที่ทุกจุดเขียน `localScale` แบบคิดว่า sprite = 1 หน่วย ผลคือของถูกวาดเล็กกว่าที่ตั้งใจ ~16 เท่า และที่ร้ายกว่าคือ **collider ที่ auto-size จาก sprite ก็เล็กตาม**

| จุด | ของที่พัง | ก่อน | หลัง |
|-----|-----------|------|------|
| `ShopInteriorNpcSpawner` | NPC / พื้นห้อง / ประตูออก | 0.14 · 0.76×0.48 · 0.16×0.08 | 2.2 · 12.1×7.7 · 2.5×1.2 |
| `CityIndoorShopDoorBootstrap` | ประตูร้าน | 0.14×0.11 | 2.2×1.8 |
| `ShopInteriorBoundaryVisuals` | **collider กำแพงห้อง** | 0.75×0.03 | 12×0.5 |
| `CityIndoorCommercialZoneVisualBootstrap` | **play area ทั้งโซนการค้า** | 4.5×1.375 | 72×22 |

สองแถวล่างคือเหตุที่ "เดินทะลุได้ทุกอย่าง": เมื่อ play area เล็กกว่าที่ผู้เล่นยืนจริง `WorldMovementBlockingRules` อ่านว่าช่องต้นทาง blocked → เข้า branch `WorldMovementStuckEscapeRules.AllowMoveWhileStuck` → **อนุญาตทุกการเคลื่อนที่** คือปิด blocking ทั้งโซน

แก้ด้วยไฟล์ใหม่ `UnitWhiteSpriteRules` (ppu จากความกว้าง texture) ทุกจุด

## ไฟล์ใหม่รอบนี้

| ไฟล์ | หน้าที่ |
|------|---------|
| `World/UnitWhiteSpriteRules.cs` | ppu ที่ทำให้ sprite = 1 หน่วย |
| `World/ShopInteriorPlayAreaRules.cs` | play area ห้องร้านจากห้องจริง ไม่ใช่จาก PlayerSpawn |
| `World/ShopInteriorWallLayoutRules.cs` | กำแพง 4 ด้าน ปิดมุมครบ อยู่นอกห้อง |
| `Inventory/WorldItemPickupHeroBagBridge.cs` | ของเก็บในโลก → กระเป๋าฮีโร่ |
| `Player/DeathRespawnHouseBedBridge.cs` | ตาย → ตื่นบนเตียงในบ้าน |
| `House/HouseInteriorFurnitureSolidRules/Host.cs` | เตียง/ตู้/ของตกแต่ง มี solid แต่ [E] ยังติด |
| `Map/CityIndoorShopDoorSolidRules/Host.cs` | ร้านบน CityIndoor ชนได้ ทะลุไม่ได้ [E] เข้าได้ |
| `Map/ZoneReturnAnchorRules.cs` + `ZoneWarpReturnLateApplyBridge.cs` | ขากลับ Main ยืนหน้าประตูวาร์ป |

เทสต์ใหม่ 26 ตัว ใน `Assets/Tests/Editor/` (ShopInteriorPlayArea 6 · ShopInteriorWallLayout 7 · HouseInteriorFurnitureSolid 4 · CityIndoorShopDoorSolid 5 · ZoneReturnAnchor 5)

## เทสต์เดิมที่ถูกแก้ และเหตุผล

`DeathPenaltyPlayModeTests.Confirm_AppliesPenalty_RestoresHp_AndWarpsHome` — เดิมล็อกว่าผู้เล่นต้องไปโผล่ที่ `HouseSpawn` object บน Main

เจ้าของเปลี่ยนความต้องการ 2026-11-29 ("ตายแล้วแต่มาเกิดตรงนี้ จริงๆ ต้องในบ้าน หรือบนเตียง") จึงปรับความคาดหมายเป็น "อยู่ในบ้าน · บนเตียง · ไม่อยู่หน้าบ้านแล้ว"

**แก้เพราะความต้องการเปลี่ยน ไม่ใช่เพื่อให้โค้ดที่ล้มผ่าน** — ก่อนได้รับอนุมัติ ผมถอดการต่อสายออกเพื่อให้ชุดเทสต์เขียว แทนที่จะแก้เทสต์

## ข้อสังเกตที่รายงานไว้ ไม่ได้แก้

1. `Exit_Door` trigger (y −4.1…−2.9) ซ้อนแถบกำแพงใต้ (y −4.0…−3.5) บางส่วน — ส่วนที่ผู้เล่นเดินถึง (−3.0…−2.9) โล่ง และ portal เป็น `OnTriggerEnter2D` จึงยังกดออกได้ ล็อกไว้ด้วย `ExitStaysReachable`
2. solid ของ NPC ร้าน = รัศมี 0.35 คงเดิมตาม §20.4 แต่ภาพกว้าง 2.2 → เห็นตัวละครซ้อนขอบ NPC ได้ ~0.25 ก่อนตัน (เจ้าของตัดสินแล้วว่าไม่ขยาย)
3. `HeroGlobalSleepinessBridge` เขียนทับ `CityNavContext` ด้วยตำแหน่งประตูบ้าน ตอนลำดับ "ง่วงจัดถูกส่งกลับบ้าน" — ไม่กระทบวาร์ปปกติ แต่ถ้าเจอกลับบ้านผิดจังหวะ ให้สงสัยจุดนี้

## ค้างจากรอบ 10 ยังไม่ทำ

- **สเตป 3**: รายงานขนาดภาพ NPC เทียบแผน §19 (เป้า NPC/ผู้เล่น **1.25 × 1.0**, PPU 32, `Transform scale = 1`) ปัจจุบัน NPC ร้าน **2.2 × 2.2** คือกว้างเกินเป้า ~2.2 เท่าและผิดสัดส่วน (จัตุรัสแทนสูงกว่ากว้าง) ยังไม่ได้วัดผู้เล่นกับประตูเทียบ และยังไม่ได้เสนอ 3 ตัวเลือก
- ตั้ง PPU = 32 ที่ import setting (งานใน Unity ไม่ใช่โค้ด)

---

*อัปเดต: 2026-11-29 — รอมิ้วเทส C–I*

### รอบ 12 — ทำไม H ยังไม่ผ่าน (แก้ใน `2c1b188`)

เหลือข้อเดียว และเป็น**ความผิดพลาดที่ผมใส่เข้าไปเองใน `6654b7e`**

`Map/SceneDeferredInvoke.NextFrame` สร้าง GameObject เปล่า **ไม่มี `DontDestroyOnLoad`** ตัวมันเกิดในซีนปัจจุบัน (ดันเจี้ยน) → `LoadScene("Main")` ทำลายซีนนั้นตอนจบเฟรม **ก่อน** coroutine จะ resume → **callback ไม่เคยถูกเรียก**

ผมใช้มันหน่วงเฟรมเพื่อแก้ปัญหาค้นผิดซีน ผลคือการวางตำแหน่งตอนตายไม่ได้รันเลยเมื่อมีการโหลดซีน = ทุกครั้งที่ตายในดันเจี้ยน

`SceneDeferredInvoke` เองไม่ได้พัง ผู้เรียกรายอื่นใช้ภายในซีนเดียวกันซึ่งถูกต้อง → **ไม่แตะไฟล์นั้น**

แก้: ไฟล์ใหม่ `Player/DeathRespawnHouseBedRetryHost.cs` เป็น host แบบ `DontDestroyOnLoad` รอดข้าม scene load และ**ลองซ้ำ 90 เฟรม** ไม่ใช่ครั้งเดียว (เฟรมแรกของซีนใหม่ `PlayerStats` / `HouseInteriorManager` ยังไม่พร้อม) ถ้าครบแล้วห้องยังไม่ขึ้น → ถอยไปจุดหน้าบ้านเดิม

**ข้อจำกัดที่ต้องรู้:** `DeathPenaltyPlayModeTests` ตั้ง `BlockSceneLoadForTests = true` คือจงใจไม่โหลดซีน บั๊กนี้จึงอยู่นอกสายตาชุดเทสต์มาตลอด เทสต์ใหม่ 4 ตัวครอบได้แค่สัญญา pending state — พฤติกรรมข้าม scene load ต้องให้เจ้าของเล่นเท่านั้น

EditMode 1457/1457 · PlayMode 50/50

---

# แผนรอบถัดไป — 3 รูในคอร์ลูป (ยืนยันจากรีโป 2026-11-29)

งาน collision/navigation ของรอบ 10–13 **ปิดครบ 9/9 มิ้วเทสผ่านหมดแล้ว** ถัดจากนี้ควรกลับไปที่คอร์ลูป "ลงดัน → เก็บของ → แบกกลับมาขาย" ซึ่งตรวจแล้วพบว่ายังขาด 3 ชิ้นที่ทำให้ลูปไม่ครบ

## P1 · Boss Heart ไม่เคยดรอปเลย

`Combat/BossHeart/BossHeartManager.cs` **ไม่มี `[RuntimeInitializeOnLoadMethod]`** ต่างจาก host ตัวอื่นในโปรเจกต์ จึงไม่เคยถูกสร้างในฉาก

หลักฐานจาก console ของมิ้วเอง (เห็นซ้ำทุกรอบ):
```
[RaidBoss] BossHeartManager not found — no heart roll (legacy flat chance is not used).
[RaidBoss] Loot: boss=BOSS_T1 heart=False, gold=50 (... item 'BossHeart' ignored)
```

**ผลกระทบ:** เกรดฮีโร่ C/B/A/S มาจาก Boss Heart (BH001/BH002/BH003) ตามแผน → ระบบเกรดฮีโร่ทั้งระบบยังไม่เคยทำงานจริง

**ขนาดงาน:** เล็ก — เพิ่ม self-install host ตามรูปแบบที่โปรเจกต์ใช้อยู่ (ไฟล์ใหม่ ไม่แก้ `BossHeartManager`)

## P2 · มอนสเตอร์เกิดแค่ 5–6 ตัว ทั้งที่ตั้งใจไว้ 30

`Combat/Dungeon/MonsterSpawner.cs:137` — `int n = Mathf.Min(positions.Length, queue.Count);`

console ของมิ้ว:
```
MonsterSpawner spawn count mismatch (positions:5 vs pooled:12). Spawning first 5 only.
MonsterSpawner spawn count mismatch (positions:6 vs pooled:12). Spawning first 6 only.
```

pool เตรียมไว้ 12 ตัว แต่ **ASCII layout มีจุดเกิด (`S`) แค่ 5–6 จุด** → เกิดได้เท่าจำนวนจุด เจ้าของเคยสั่งไว้ว่าอยากได้ ~30 ตัวต่อชั้น

**ขนาดงาน:** กลาง — ต้องเพิ่มจุด `S` ในผังชั้น และ/หรือเพิ่มกฎกระจายจุดเกิดรอบจุดที่มี

## P3 · ของดรอปมีแค่ชั้น 1–3 จาก 20 ชั้น

`Assets/Resources/Data/DungeonItemDropTable.csv` มี floor = **1, 2, 3 เท่านั้น** ขณะที่ `DungeonFloors.csv` มี 24 แถว

**ผลกระทบ:** ชั้น 4–20 ไม่ดรอปอะไรเลย → คอร์ลูป "แบกของกลับมาขาย" ตายตั้งแต่ชั้น 4 และทำให้ simulation เศรษฐกิจ 7/30/90 วัน (§16.3) ให้ผลที่เชื่อไม่ได้

**ขนาดงาน:** กลาง — เป็นงาน CSV tuning ตามกฎ "ของดรอปยากกว่าแพงกว่าของหาง่าย 3–5 เท่า" ที่เจ้าของวางไว้ ต้องให้เจ้าของเคาะราคา

## ลำดับที่แนะนำ

```
P1 (Boss Heart) → P2 (จำนวนมอน) → P3 (ตารางดรอป) → §16.3 simulation
```

P1 เล็กและปลดล็อกระบบเกรดฮีโร่ทันที · P2 ทำให้ชั้นรู้สึกเป็นดันเจี้ยนจริง · P3 ต้องทำก่อน simulation ไม่งั้นตัวเลขเชื่อไม่ได้

## งานอื่นที่ยังค้าง (ไม่บล็อกคอร์ลูป)

| เรื่อง | สถานะ |
|--------|--------|
| รายงานขนาดภาพ NPC เทียบแผน §19 (เป้า 1.25 × 1.0 · ตอนนี้ 2.2 × 2.2) | รอบ 10 สเตป 3 ยังไม่ทำ |
| ตั้ง PPU = 32 ที่ import setting | งานใน Unity ไม่ใช่โค้ด |
| ราคาที่เจ้าของยังไม่เคาะ (พืช/ซอส/นม/หมู · ทองเริ่มต้น 15,000→5,000) | รอเจ้าของ |
| Hero City Defense effect · passive income base × multiplier · `saveRevision` + backup · อากาศมีผลต่อการเดิน (C07) | DEFER ใน V9 |
| `Exit_Door` trigger ซ้อนกำแพงใต้บางส่วน · solid NPC 0.35 เล็กกว่าภาพ 2.2 · `HeroGlobalSleepinessBridge` เขียนทับ `CityNavContext` | รายงานไว้ ไม่ได้แก้ |
| TMP font ไม่มี glyph U+1F504 (warning ใน console) | cosmetic |
| merge PR #3 เข้า main | รอเจ้าของ |

---

# สถานะปัจจุบัน (2026-11-29 รอบล่าสุด)

> หัวข้อ P1-P3 ด้านบนคือ**บันทึกตอนวิเคราะห์ครั้งแรก** เก็บไว้เป็นประวัติ ตารางข้างล่างนี้คือสถานะจริงวันนี้

## ผ่านแล้ว — ทั้ง automated และเทสในเกมจริง

| งาน | ทำอะไร | ยืนยันในเกม |
|-----|---------|--------------|
| **P1** Boss Heart | หัวใจบอสดรอปจริง เห็นในกระเป๋า เข้ารายงานประจำวัน | ✅ |
| **INV-4/5** กระเป๋า | gateway `CountTotal` / `TryRemoveAnywhere` · ownership ครบ 3 แกน (หมวด · เก็บในสนาม · ซื้อ) | ✅ |
| **P2-A** จำนวนมอน | `monster_count` ใน CSV มีผลจริงครั้งแรก — เดิมผัง ASCII เป็นคนกำหนด | ✅ ชั้น 1 ได้ 12 ตัว |
| **P2-B** เส้นโค้ง B | ชั้น 1 = 12 เพิ่มชั้นละ 2 ถึงชั้น 10 = 30 | ✅ |
| **P3** ตารางดรอป | เติมครบ 10 ชั้น มูลค่าต่อเคลียร์ขึ้นเป็นขั้น 58 → 3,234 | ✅ ชั้น 3 และชั้น 10 |
| **P3-B** ป้ายชื่อมอน | `Slime · MS001` เหนือหัว (ใช้ `HPBarUI` เดิม ไม่สร้าง UI ใหม่) | ✅ |
| **TAG-1** tag `Hazard` | ลงทะเบียนใน TagManager — error 108 → 0 | ✅ |

**Gate ล่าสุด: EditMode 1527/1527 · PlayMode 50/50 · ไฟล์ล็อก/stabilized ที่แตะ 0**

### แก้ไขความเข้าใจผิดในบันทึกเดิมด้านบน

| เดิมเขียนว่า | ความจริง |
|--------------|----------|
| "ของดรอปมีแค่ชั้น 1-3 จาก 20 ชั้น" | โค้ดที่อยู่บน main มี **10 ชั้น** (`DungeonFloorAscendRules.MaxFloor = 10`) — เลข 20 มาจาก branch `backup/core-loop-rebalance-2026-11-28` ที่ยังไม่ได้ merge (ดูหัวข้อข้างล่าง) · ส่วนที่รายงานไว้เบากว่าความจริงคือ แถวชั้น 3 ทั้งหมด**ยิงไม่ออก** เพราะอ้างมอนที่ไม่เกิดในชั้นนั้น → **ชั้น 3-10 ไม่ดรอปอะไรเลย** |
| P2 "ต้องเพิ่มจุด `S` ในผัง" | ไม่ต้องแตะผังเลย — `DungeonArenaLayoutBootstrap:98` อ่านค่าจาก CSV แล้ว**ทิ้ง** แก้ที่ branch นั้นจุดเดียว แล้วเติมจุดเกิดจากพื้นเดินได้ของผังเอง |

### TOOL-1 — ลบแล้ว

ปุ่มลัดข้ามชั้นดัน (`Shift + .` / `,` / `/`) สร้างไว้ชั่วคราวเพื่อเทสชั้นลึก **ลบออกแล้วตามที่ owner สั่ง** ทั้ง 2 ไฟล์ ไม่มี reference ค้าง

---

# งานที่ยังเหลือ

## กลุ่ม A — ต่อเนื่องจากงานที่เพิ่งทำ

| เรื่อง | รายละเอียด |
|--------|-------------|
| ~~`clear_reward_gold`~~ | ✅ **ปิดแล้ว** — ลดสิบเท่า (10 +5/ชั้น) พร้อมกับย้ายรายได้ไปที่ของที่แบกกลับ ดูหัวข้อ branch ข้างล่าง |
| `SYSTEM_Dungeon.md §4.1` | Drop Rate Bonus ตามช่วงชั้น (+0/+5/+10/+15%) และ Drop Value Multiplier (×1.0-×2.0) **ยังไม่มีอยู่จริงในโค้ด** — `GetCombinedDropRateScale()` คืนเฉพาะ day/night · ตารางดรอปชดเชยด้วยเรตรายชั้นแทน ถ้าจะทำต้องคิดใหม่ทั้งคู่ไม่ให้คูณซ้อน |
| ย้าย caller กระเป๋า (~110 ไฟล์) | กลุ่มที่คุ้มสุดคือ **จุดที่ผู้เล่นถูกบอกว่า "ไม่มีของ"** — ปลูกพืช คราฟต์ ขาย ให้ใช้ `CountTotal` / `TryRemoveAnywhere` แทนการถามคลังเดียว |

## กลุ่ม B — ค้างมาก่อนหน้า

| เรื่อง | สถานะ |
|--------|--------|
| รายงานขนาดภาพ NPC เทียบแผน §19 (เป้า 1.25 × 1.0 · ตอนนี้ 2.2 × 2.2) | รอบ 10 สเตป 3 ยังไม่ทำ |
| ตั้ง PPU = 32 ที่ import setting | งานใน Unity ไม่ใช่โค้ด |
| ~~`SceneSetupTool.cs:74` tag `Interactable` ไม่มีใน TagManager~~ | ✅ **ปิดแล้ว** — ลงทะเบียน tag + เทสคลุม |
| ~~`SleepPanel` มี `using` ซ้ำ (CS0105)~~ | ✅ **ปิดแล้ว** |
| ~~`SleepPanel:462` นับ `itemsCollected` ผิดวิธี~~ | ✅ **ปิดแล้ว** — ดู RPT-1 |
| `Exit_Door` trigger ซ้อนกำแพงใต้บางส่วน | ❌ **ตรวจแล้วไม่แก้** — ดูข้างล่าง |
| `HeroGlobalSleepinessBridge` เขียนทับ `CityNavContext` | ❌ **ไม่ใช่บั๊ก** — ดูข้างล่าง |
| solid NPC ร้าน 0.35 เล็กกว่าภาพ 2.2 | รอ owner เลือกทาง A/B/C เรื่องสเกล NPC |
| TMP font ไม่มี glyph U+1F504 | ❌ **หาต้นตอไม่เจอ** — ดูข้างล่าง |

### รายการที่ตรวจแล้วตัดสินใจไม่แก้ (2026-11-29)

ทั้งสามข้อนี้เป็นบันทึกเก่าของผมเอง พอตรวจจริงแล้ว**ไม่ผ่านการตรวจสอบ**

| เรื่อง | ที่ตรวจพบ |
|--------|-----------|
| `Exit_Door` ซ้อนกำแพง | ผนังใต้อยู่ **นอกห้อง** (`y` จาก `-h.y-t` ถึง `-h.y`) ส่วนล่างของ trigger ล้ำเข้าไปในแถบผนังจริง **แต่ครึ่งบนอยู่ในห้องและเดินถึงได้** ซึ่งคือเหตุผลที่ออกจากร้านได้ปกติมาตลอด · การขยับตำแหน่งในระบบที่เทสผ่านแล้วมีความเสี่ยงมากกว่าประโยชน์ |
| `HeroGlobalSleepinessBridge` | `HeroGlobalSleepinessBridge:120` เรียก `CityNavContext.SetEntering(MainHouseDoorWorld)` ก่อนโหลด Main — **นี่คือวิธีพาผู้เล่นกลับบ้านตอนหมดแรงหลับ ไม่ใช่การเขียนทับโดยบังเอิญ** ทำงานถูกต้องตามเจตนา |
| TMP glyph U+1F504 | สแกนทั้ง repo แบบ byte-level แล้ว — อักขระนี้**มีแต่ในไฟล์เอกสาร `.md` ไม่มีในโค้ด ซีน prefab หรือ CSV เลย** จึงหาต้นตอไม่ได้และแก้อย่างรับผิดชอบไม่ได้ · เป็น warning ความสวยงามล้วน |

## กลุ่ม C — รอ owner ตัดสินใจ

| เรื่อง |
|--------|
| ราคาที่ยังไม่เคาะ (พืช/ซอส/นม/หมู · ทองเริ่มต้น 15,000 → 5,000) |
| Hero City Defense effect · passive income base × multiplier · `saveRevision` + backup · อากาศมีผลต่อการเดิน (C07) — DEFER ใน V9 |

### ⚠ branch `backup/core-loop-rebalance-2026-11-28` — ยังไม่ได้เข้า main และ**ทับกับงานรอบนี้**

main ถูก fast-forward ไปที่งานรอบนี้แล้ว (2026-11-29) แต่ branch นี้มี **11 commit · 110 ไฟล์ · +5,691 บรรทัด** ที่ยังไม่ได้เข้า และบางตัว**ชนกับสิ่งที่เพิ่งทำโดยตรง**

| commit | ชนกับอะไร |
|--------|------------|
| `adcfa8e` Extend the dungeon from 10 to 20 floors | **ตารางดรอป P3 ครอบแค่ 10 ชั้น** · เส้นโค้ง P2-B จบที่ชั้น 10 = 30 ตัว |
| `15fb40d` Give every dungeon floor a boss that gates the stairs | เปลี่ยนเงื่อนไขขึ้นบันได ซึ่ง P2-A/TOOL-1 อาศัยอยู่ |
| `f6e22eb` Make dungeon haul the income, not the floor clear reward | ตรงกับข้อค้าง `clear_reward_gold` ในกลุ่ม A — อาจไม่ต้องแก้แยก |
| `dcb1300` Make a failed run cost half the dungeon haul | ระบบลงโทษตอนตาย |
| `313ba70` Lower attack stamina cost from 5 to 1 | สมดุลการต่อสู้ |

`origin/pr-1` และ `origin/feat/house-decoration-v1-release` **อยู่ใน main ครบแล้ว** (0 commit ค้าง) เหลือ branch นี้ branch เดียวที่มีงานจริงค้างอยู่

#### ✅ owner ตัดสินใจแล้ว (2026-11-29): **เอาแค่ 10 ชั้นพอ**

**ไม่ merge `adcfa8e` Extend the dungeon from 10 to 20 floors** — `DungeonFloorAscendRules.MaxFloor = 10` คือตัวเลขที่ใช้จริง และตารางดรอป/เส้นโค้งจำนวนมอนที่ทำไว้ก็ครอบ 10 ชั้นพอดีอยู่แล้ว **ไม่มีงานค้างจากข้อนี้**

> ถ้าวันหน้าเปลี่ยนใจ ต้องทำ 3 อย่าง: ขยายตารางดรอปเป็นชั้น 11-20 · ต่อเส้นโค้งจำนวนมอนเกินชั้น 10 · ตรวจบอสประจำชั้นกับ `DungeonFloorAscendAuthority`
> เทส `EveryMonsterThatSpawns_CanDropSomething` จะแดงทันทีถ้าลืม — ไม่หลุดเงียบเหมือนรอบก่อน

#### ยังไม่ได้ถาม — 4 commit ที่เหลือใน branch นั้น ไม่เกี่ยวกับจำนวนชั้น

| commit | เรื่อง |
|--------|--------|
| `f6e22eb` Make dungeon haul the income, not the floor clear reward | **ตรงกับข้อค้าง `clear_reward_gold` ในกลุ่ม A** |
| `dcb1300` Make a failed run cost half the dungeon haul | บทลงโทษตอนตาย |
| `1dbde07` Cover the haul penalty rules with tests | เทสของข้อบน |
| `313ba70` Lower attack stamina cost from 5 to 1 per landed hit | สมดุลการต่อสู้ |

#### ✅ owner สั่งเอาทั้ง 4 (2026-11-29) — ผลจริงคือ 1 ตัวมีอยู่แล้ว · 2 ตัวยกมาตรง · 1 ตัวยกมาไม่ได้ ต้องเลือกเฉพาะส่วน

| commit | ผล |
|--------|-----|
| `313ba70` stamina 5 → 1 | ❌ **ข้าม — main มีอยู่แล้วและทำไว้ดีกว่า** `PlayerAttackStaminaRules.StaminaCostPerConnectedHit = 1f` เป็น const ในโค้ด (V9 C01) ไม่ใช่ serialized field ที่ต้องแก้ 20 ซีน และคิด 0 เมื่อโจมตีพลาด ซึ่งเวอร์ชันของ branch ไม่มี · cherry-pick แล้วชนที่ `PlayerCombat.cs` จึง abort |
| `dcb1300` failed run เสียครึ่งของที่แบก | ✅ cherry-pick สะอาด |
| `1dbde07` เทสของข้อบน | ✅ cherry-pick สะอาด |
| `f6e22eb` รายได้ย้ายไปที่ของที่แบกกลับ | ⚠️ **ยกทั้ง commit ไม่ได้** — ดูข้างล่าง |

#### `f6e22eb` ยกมาได้เฉพาะส่วน เพราะขน 20 ชั้นกับ ItemDB ที่ชนกับ main มาด้วย

| ส่วน | ทำอย่างไร |
|------|-----------|
| `CommerceZoneUniversalSellRules.cs` + เทส | ✅ ยกมา **แต่ไม่ใช่เพื่อการขาย** — ดูหัวข้อถัดไป ตอนนี้มันทำหน้าที่บอกว่าหมวดไหนคือ "ของที่แบกออกมาจากดัน" ให้ระบบลงโทษตอนตายใช้ |
| `NpcShopSellActions.cs` | ❌ **คืนค่าเดิมแล้ว** — ดูหัวข้อถัดไป |
| `PriceVolatility.csv` (4 แถว → 19) | ✅ ยกมา **แก้ `Bone` → `MT009`** เพราะ main ใช้ MT009 และเทส `B2_Bone_IsSingleItem_MT009` ห้ามมีไอเทม `Bone` ซ้ำ · แถวเดิมมี `Turnip` ซึ่งไม่มีอยู่จริงในเกม |
| `clear_reward_gold` ลดสิบเท่า | ✅ ทำเอง — แก้ทั้ง `GetClearRewardGold()` และ CSV พร้อมกัน (เทส `CsvRows_MatchRules_AllFloors` ผูกสองอันไว้) **ชั้น 1 = 10 · ชั้น 10 = 55** จากเดิม 100/550 |
| `DungeonFloors.csv` · `DungeonItemDropTable.csv` | ❌ **ไม่เอา** — เป็นเวอร์ชัน 20 ชั้น จะล้างงาน P2-B/P3 ทิ้งทั้งหมด |
| `ItemDB.json` | ❌ **ไม่เอา** — **ลบ `HEART_T1/T2/T3` ออก** (หัวใจบอยพัง) · เพิ่ม `Bone` เป็นไอเทมซ้ำที่เทสห้ามไว้ · เปลี่ยนราคา 6 รายการซึ่งจะล้มเทส `DungeonMaterialSellPriceV9Tests` และทำให้โมเดลมูลค่าของ P3 ใช้ไม่ได้ |
| `DungeonFloorMonsterLayoutRules.cs` | ❌ ไม่เอา — เป็นส่วนของ 20 ชั้น |

**เป้าหมาย "ของยากแพงกว่าของง่าย 5 เท่า" ที่ ItemDB ของ branch ตั้งใจไว้ main ทำได้แรงกว่าอยู่แล้ว** — WoodLog 6 ถึง Crystal 120 คือ 20 เท่า และตาราง P3 ก็ทำให้ชั้นลึกจ่ายมากกว่าอยู่แล้ว

#### ❗ ผมเข้าใจผิดเรื่องการขาย — owner เทสแล้วจึงรู้ (2026-11-29)

ผมเขียนไว้ว่า "แร่/วัสดุขายไม่ได้เลยสักร้าน" และยก hook เข้า `NpcShopSellActions.MatchesMerchantCatalog` **ซึ่งเป็นการแก้ที่ไม่มีผลอะไรเลย**

owner เทสแล้วพบว่า **ทุกอย่างขายได้ทุกร้านอยู่แล้ว** ตามไปดูโค้ดจึงเจอว่า:

| ของจริง | |
|---------|---|
| `NpcShopHeroBagSellBridge.CollectSellRows()` | คือตัวสร้างรายการขายจริง — อ่านกระเป๋าฮีโร่ กรองด้วยราคาอย่างเดียว **ไม่ดูชนิดร้านเลย** |
| `NpcShopSellActions.IsSellEligible` / `MatchesMerchantCatalog` | **ไม่มีใครเรียกทั้งคู่** เป็น dead code และยังอ่าน `InventorySystem` คลังเก่าอยู่ด้วย |

**พฤติกรรมที่ owner ต้องการ (เมล็ด/อาวุธ/ปศุสัตว์/แร่ ขายได้ทุกร้าน) ถูกต้องอยู่แล้วก่อนผมแตะ** คำอธิบายใน commit ของ branch นั้นจริงกับโค้ดของ branch เอง ไม่จริงกับ main

**คืนค่า `NpcShopSellActions.cs` กลับเป็นของเดิมแล้ว** ไม่ควรแก้ไฟล์ที่ไม่ได้มีปัญหา และ hook นั้นก็ไม่ได้ทำอะไรอยู่ดี

`CommerceZoneUniversalSellRules` ยังอยู่เพราะ `DungeonHaulPenaltyRules` ใช้มันตัดสินว่าหมวดไหนหายตอนตาย — แก้คอมเมนต์ให้ตรงกับหน้าที่จริงแล้ว

#### ผลต่อรายได้

รายได้ต่อการเคลียร์ชั้นลดจาก 100-550 เหลือ 10-55 **แต่ของที่แบกกลับขายได้จริงแล้ว** (ชั้น 10 มูลค่าดรอปราว 3,234) จึงเป็นการย้ายที่มาของเงิน ไม่ใช่การตัดเงิน — และทำให้การตายมีอะไรให้เสียจริง ๆ

---

*อัปเดต: 2026-11-29 — P1 · INV-4/5 · P2 · P3 · P3-B · TAG-1 ปิดครบ · TOOL-1 ลบแล้ว · **main = 88385a7 แล้ว** · EditMode 1527/1527 · PlayMode 50/50*
