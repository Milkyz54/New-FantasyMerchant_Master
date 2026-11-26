# V9 Targeted Fixes — Batch Report (branch `feature/v9-targeted-fixes`, Draft PR #3)

อ้างอิง Master Plan V9.1 rev 22 → **rev 63** (บท 18–25) + คำตัดสินเจ้าของ (ล่าสุด: Prompt รอบ 2 / Q1–Q6) · rev 63 ยังไม่อยู่ใน repo — อ่านจากไฟล์แนบ
**ยังไม่ได้ compile และยังไม่ได้รันเทสต์ใด ๆ** (ไม่มี Unity ใน environment) · ไม่ใช่ OFFICIAL CLOSE · ห้าม merge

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
| G | C07 อากาศ | ⏸ รออนุมัติ (diff เสนอด้านล่าง) | — |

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
