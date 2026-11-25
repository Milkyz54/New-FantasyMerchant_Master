# V9 Targeted Fixes — Batch Report (branch `feature/v9-targeted-fixes`, Draft PR #3)

อ้างอิง Master Plan V9.1 rev 22 (บท 18–24) + คำตัดสินเจ้าของรอบ 2
**ยังไม่ได้ compile และยังไม่ได้รันเทสต์ใด ๆ** (ไม่มี Unity ใน environment) · ไม่ใช่ OFFICIAL CLOSE · ห้าม merge

## สรุปสถานะ

| Batch | Rule | สถานะ | Commit |
| --- | --- | --- | --- |
| A | C01 stamina | ✅ (รอบ 1 default 5→1 · รอบ 2 เป็นค่าคงที่ในโค้ด ไม่แตะ scene) | `0221447`, `17a8816` |
| B | C08 ราคาวัตถุดิบ | ✅ 7 ราคา + Bone→MT009 + AnimalFur | `ba5fb12`, `d7d3af5` |
| H | P0 Save | ✅ เซฟสถานะพัง/tier ทั้ง 2 ระบบอาคาร | `e2141ff`, `6d3c925` |
| D | C02 อาแปะ | ✅ ยกเว้น `apeSabotageThresholdDays` 5→3 (⏸ ติดเทสต์เดิม ดูคำถาม Q1) | `7f33d4a` |
| C | C03 ค่าซ่อม | ✅ maintenance (รอบ 1) + สูตร 40% สำหรับอาคาร BuildingDB (รอบ 2) | `1e3fa56`, `2ffbb41` |
| E | C05/C06 collision | 📋 รายงานสาเหตุจาก static trace (ยังไม่ได้ดู runtime log จริง) · ไม่ได้แก้ | — |
| F | C04 สเกล | ⏸ รออนุมัติ (รายงานรอบ 1 ด้านล่าง) | — |
| G | C07 อากาศ | ⏸ รออนุมัติ (diff เสนอด้านล่าง) | — |

Rollback: `git revert <commit>` ทีละ batch (ย้อนจากล่าสุด: C2 → D → B2 → A2 → H)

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

## D — C02 อาแปะ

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

## C2 — ค่าซ่อม 40% (เฉพาะอาคาร BuildingDB)

- `cumulativeInvestGold` = `npcBuyPrice` ตอนวาง + `goldCost` ทุกครั้งที่อัปเกรด (ไม่รวมหัวใจ) · ลด tier จากอาแปะ → หักค่าอัปเกรดแถวนั้นออก · เซฟเก่า (0) → ใช้ `npcBuyPrice` ของ id ปัจจุบัน (สมมติฐาน ดู Q4)
- `repairCost = floor(0.40 × cumulativeInvest)` (`BuildingSystem.RepairInvestRatio` = 0.40 TARGET) · `TryRepairPlaced` จ่ายผ่าน Ledger `BuildingRepair` ทีละหลัง ไม่มีดอกเบี้ย · ซ่อมซ้ำ = no-op (ไม่หักซ้ำ, รวมหลังโหลดเซฟ)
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

## คำถามถึงเจ้าของ

1. **Q1 (บล็อก D):** `CityFinanceSystemTests.DelinquentMoreThanFiveDays_TriggersApeSabotage` (ไม่อยู่ใน 3 เทสต์ที่อนุมัติ) เช็ก `Assert.Greater(finance.DelinquentDays, 5)` หลัง 6 tick · ถ้า threshold = 3 อาคารจะพังที่ tick 4 → maintenance ของหลังที่พัง = 0 (กฎ §21.3) → `DelinquentDays` ลดเหลือ 2 → เทสต์ล้ม · อนุมัติให้ (ก) เปลี่ยน `apeSabotageThresholdDays` 5→3 **และ** แก้ค่าคาดหวังบรรทัดนั้นเป็น `Assert.AreEqual(2, finance.DelinquentDays)` ไหม (เทสต์ยังเช็ก `IsBuildingDamaged("AMUSEMENT_PARK")` เหมือนเดิม)
2. **Q2:** ตัวนับ "ค้างชำระ" ใช้ `CityFinanceSystem.DelinquentDays` (เพิ่มเมื่อจ่าย installment **หรือ** maintenance ไม่ได้ → อาจ +2/วัน; ลด 1 เมื่อจ่ายครบวันนั้น) แต่ป้ายเตือน/อาแปะเดินเข้าใช้ `LoanDelinquencyStreakBridge` (นับวันที่ไม่จ่ายเองด้วยมือ แม้ระบบหักอัตโนมัติสำเร็จ; เป็น static ไม่ถูกเซฟ) — ต้องการให้ยึดตัวไหนเป็นตัวเดียว
3. **Q3:** 38 รหัสรวม FP001 (แปลงฟาร์ม), AF001 (คอก), UT*/WT* — §21.2 เดิมบอกไม่รวมฟาร์ม/คอก/บ้าน · ตอนนี้ทำตามคำตัดสินข้อ 4 (รวมทั้ง 38) ต้องการตัดกลุ่มไหนออกไหม และต้องการปุ่มซ่อมสำหรับกลุ่มนอก commercial pad ไหม
4. **Q4:** เซฟเก่าไม่รู้ประวัติลงทุน → ใช้ `npcBuyPrice` ของ id ปัจจุบัน (เช่น RS002 = 15,000) แทนการรวม chain (RS001 5,000 + อัปเกรด 12,000 = 17,000) — โอเคไหม
5. **Q5:** อาคารหัวใจ (CityBuildingSystem) ถูกอาแปะทำพังด้วย (ใช้ค่าซ่อม CSV เดิม) — ถูกต้องไหม
6. **Q6:** อนุมัติ F / G หรือยัง และอนุญาตแก้ `ResolveSolidLocalSize_UnitSprite_HugsSprite` เมื่อเริ่ม C05 ไหม
