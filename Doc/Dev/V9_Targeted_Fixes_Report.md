# V9 Targeted Fixes — Batch Report (branch `feature/v9-targeted-fixes`)

อ้างอิง Master Plan V9 บท 18–24 · **ยังไม่ได้รัน Unity** (EditMode/PlayMode ยังไม่ได้รัน ไม่มี Unity ใน environment) · ไม่ใช่ OFFICIAL CLOSE

| Batch | Rule | สถานะ | Commit |
| --- | --- | --- | --- |
| A | C01 Stamina | ✅ แก้ default ในโค้ดแล้ว · ⏸ scene override 20 ไฟล์ รออนุมัติ | `C01: attack stamina cost default 5 -> 1` |
| B | C08 ราคาวัตถุดิบ | ✅ 7/8 รายการ · ⏸ AnimalFur ไม่มีใน ItemDB | `C08: dungeon material sellPrice` |
| C | C03 ค่าซ่อม | ✅ เฉพาะ §21.3 (อาคารพังไม่หัก maintenance) · ⏸ สูตร 40% รออนุมัติ | `C03 (§21.3 partial)` |
| D | C02 อาแปะ | ⏸ ไม่ได้แก้ — ขัดกับเทสต์เดิม + ไฟล์ล็อก | — |
| E | C05/C06 Collision | ⏸ ไม่ได้แก้ — ขัดกับเทสต์เดิม + ต้องดู runtime log | — |
| F | C04 สเกล | 📋 รายงานเท่านั้น | — |
| G | C07 อากาศ | 📋 เสนอ diff เท่านั้น | — |

Rollback แต่ละ batch: `git revert <commit>`

---

## Batch A — C01 Stamina (§22)

**Trace:** การตีจริงในเกมวิ่งผ่าน `PlayerController.TryAttack` (fallback) เพราะ `PlayerCombat` (guid `49a19216…`) **ไม่มีอยู่ใน scene/prefab ใด และไม่มี `AddComponent<PlayerCombat>`** ทั้งสองเส้นทางหัก stamina เฉพาะเมื่อ `hitMonster == true` (ตีพลาด = 0) และเช็ก `HasStamina(cost)` ก่อนตี

| ไฟล์ | เดิม → ใหม่ |
| --- | --- |
| `Assets/Scripts/Player/PlayerController.cs` `attackStaminaCost` | 5 → 1 |
| `Assets/Scripts/Combat/Dungeon/PlayerCombat.cs` `attackStaminaCost` | 5 → 1 |
| `Assets/Tests/Editor/AttackStaminaCostV9Tests.cs` (ใหม่) | เช็ก default = 1 ทั้ง 2 component |

**⚠️ ยังไม่มีผลในเกมจนกว่าจะแก้ scene:** ค่า SerializeField `attackStaminaCost: 5` บน `PlayerController` (script guid `a5b7c93bad6881c4c8c0d06bea349714`) override อยู่ใน **20 scene** — AGENTS.md อนุญาตเฉพาะ "scene UI objects" จึงยังไม่แก้ รออนุมัติ:

`Main.unity:3925`, `CityIndoor.unity:308`, `ForestZone.unity:1965`, `LakeZone.unity:1965`, และ `ShopInterior_{ApeLoan,Brewery,Building,Cake,Construction,FishFarm,Fishing,Fortune,Livestock,Material,OrangeFarm,Pet,Pharmacy,Seed,Wedding}.unity:1965`

Diff ที่เสนอ (บรรทัดเดียวต่อไฟล์): `  attackStaminaCost: 5` → `  attackStaminaCost: 1`

**บาลานซ์ (§22.3, TARGET):** MaxStamina แนะนำ 125 → เดิม 25 ครั้งตีโดน/แถบ, ใหม่ 125 ครั้ง (×5) ตัวจำกัดดันเจี้ยนย้ายไปที่ HP/ความทนทานอุปกรณ์/ยา/เวลา ไม่ได้เปลี่ยนค่าเข้าดันเจี้ยนหรือ MaxStamina (ตามคำสั่ง) ถ้า playtest แล้ว stamina ไม่จำกัดเลย ให้เจ้าของเลือก (ก)/(ข)/(ค) ตาม §22.3

**ความเสี่ยง:** ต่ำ · ไม่มีเทสต์เดิมอ้างค่า 5

## Batch B — C08 ราคาวัตถุดิบดันเจี้ยน (§7.3)

**Trace:** ราคาขายอ่านจาก `ItemDbEntry.sellPrice` (`ItemDatabase.GetSuggestedSellPrice`, `NpcShopSellActions`, `NpcShopHeroBagSellBridge`) ไม่มีเทสต์เดิมตรึงราคาเหล่านี้

| ItemDB id | เดิม | ใหม่ |
| --- | --: | --: |
| WoodLog | 50 | 6 |
| MT009 (Bone) | 15 | 10 |
| Coal | 50 | 15 |
| IronOre | 50 | 20 |
| SilverOre | 50 | 45 |
| BrassGear | 50 | 60 |
| Crystal | 50 | 120 |
| AnimalFur | — (ไม่มี entry) | ไม่ได้แก้ |

ไม่ได้แตะ sellPrice ไอเทมอื่น · เพิ่ม `DungeonMaterialSellPriceV9Tests.cs`

**⚠️ พบ (รอตัดสิน):** `DungeonItemDropTable.csv` ดรอป id `Bone` และ `AnimalFur` แต่ ItemDB มีแค่ `MT009` (Bone) และไม่มี AnimalFur เลย → ของ 2 ชิ้นนี้ที่ดรอปจริง **ไม่มีราคาขายใน ItemDB** (lookup คืน 0) ทางเลือก: (1) เพิ่ม entry `Bone`/`AnimalFur` ใน ItemDB (เป็นการเพิ่ม data row) หรือ (2) เปลี่ยน drop id `Bone`→`MT009` (ของ `Bone` ที่อยู่ในเซฟเก่าจะยังเป็น id เดิม) — ไม่ได้ทำทั้งคู่

## Batch C — C03 ค่าซ่อม (§21.3–21.4)

**Trace:**
- มี **2 ระบบอาคารแยกกัน**:
  - `CityBuildingSystem` — id เก่า `AMUSEMENT_PARK` / `WATCH_TOWER` / `MARKET_HALL` ปลดล็อกด้วยหัวใจ (`Unlock` จาก `BuildingInfoPanel`) มีสถานะ damaged, ค่าซ่อมจาก `BuildingRepairCosts.csv` (`TryRepairDamagedBuilding` → Ledger `BuildingRepair`), maintenance จาก CSV (`CityFinanceSystem.TickDailyFinance` → `GetDailyMaintenanceCost`)
  - `BuildingSystem` — 38 รหัสใน `BuildingDB.json` ซื้อด้วยทอง (`NpcBuildingBuy`), อัปเกรด (`BuildingUpgrade`), opex รายชั่วโมง (`BuildingOpex_*`) — **ไม่มีสถานะ damaged เลย**
- `BuildingRepairCosts.csv` ถูกใช้จริงเฉพาะ `CityBuildingSystem` (UI: `BuildingInfoPanel`) · id ที่ไม่มีใน CSV → ซ่อมฟรี

**แก้แล้ว:** `CityBuildingSystem.GetDailyMaintenanceCost` ข้ามอาคารที่ damaged (รายได้ CSV ข้ามอยู่แล้ว) + `DamagedBuildingMaintenanceV9Tests.cs` · ผลข้างเคียง: เมื่ออาคารพัง maintenance ลด → ลดโอกาสที่ `delinquentDays` จะเพิ่มจากค่า maintenance ที่จ่ายไม่ไหว (ตรงกับเจตนา §21.3 "กันวงจรหนี้ลึก")

**ยังไม่ได้แก้ (ต้องตัดสิน):**
1. `cumulativeInvest` ไม่มีแหล่งข้อมูลสำหรับอาคารใน `CityBuildingSystem` (ปลดล็อกด้วยหัวใจ ไม่ได้จ่ายทอง; upgrade เป็น heart + `sinkValue`) → 40% = 0 · ส่วนอาคาร `BuildingDB` มีราคา (`npcBuyPrice` + ค่าอัปเกรด) แต่ไม่มีสถานะ damaged
2. เทสต์เดิมตรึงค่าซ่อมจาก CSV: `CityBuildingSystemTests.TryRepairDamagedBuilding_ConsumesConfiguredCosts_AndClearsDamage` (คาด 100) และ `TryGetRepairCost_ReturnsConfiguredRequirement_ForDamagedBuilding` (คาด 80) — เปลี่ยนสูตรตรง ๆ จะทำให้ล้ม (ห้ามแก้เทสต์)
3. ข้อเสนอที่ไม่ทำลายเทสต์: เพิ่มคอลัมน์ optional `RepairInvestPercent` ใน CSV (ไม่มีคอลัมน์ = ใช้ GoldCost เดิม) แล้วให้ `goldCost = max(GoldCost, floor(pct × cumulativeInvest))` — ต้องกำหนดก่อนว่า cumulativeInvest ของอาคารแต่ละแบบมาจากไหน

**⚠️ อาจเป็น P0 (Save ไม่ตรง, ของเดิม ไม่ได้เกิดจากการแก้รอบนี้):** state ของ `CityBuildingSystem` (`unlockedBuildingIds`, `buildingTiers`, `damagedBuildingIds`) **ไม่ถูกบันทึกใน `GameSaveFile`/`SaveSystem`** → โหลดเซฟแล้วอาคารที่โดนอาแปะจะกลับเป็นปกติ (และ unlock/tier หาย) ขัดกับ §21.6 ข้อ 4–5 การแก้ต้องแตะ `SaveSystem.cs` (🔒) — **หยุดรออนุมัติ**

## Batch D — C02 อาแปะ (§21.2)

**Trace — มี 2 เส้นทางทำลายอาคาร:**
1. `CityFinanceSystem.TickDailyFinance` (🔒): `delinquentDays > apeSabotageThresholdDays (5)` → `city.ApplyApeSabotage()` → `CommercialPadApeSabotageBridge.TryApply` สุ่ม **1** อาคาร + tier −1
2. `DelinquencyLoanNoticeBridge` / `DelinquencyLoanAlertChoiceBridge` → นับถอยหลัง 10 วิ → `LoanSharkApeCommercialPadSabotageBridge.RunDataAndWalkIn` เมื่อ `LoanDelinquencyStreakBridge.ConsecutiveInstallmentMissDays >= 3` (**วันที่ 3** ไม่ใช่วันที่ 4) วันละครั้ง สุ่ม **1** อาคาร + tier −1
- ผู้ถูกเลือกจำกัดแค่ id commercial pad (`AMUSEMENT_PARK`, `MARKET_HALL`) · `DelinquencySystem.Evaluate` คืนค่าว่างเสมอ · streak เป็น static ไม่ถูกเซฟ

**เทสต์เดิมที่ขัดกับกฎเจ้าของ (จึงไม่ได้แก้):**
- `LoanDelinquencyStreakBridgeTests.Refresh_IncrementsStreakWhenInstallmentNotPaid` — คาด `ShouldRunApeSabotage == true` ที่ streak 3 (กฎใหม่ = วันที่ 4)
- `CityBuildingApeSabotageScopeTests.ApplyApeSabotage_OnlyHitsCommercialPadBuilding` — คาด `WATCH_TOWER` ต้องไม่พัง (กฎใหม่ = ทุกอาคาร)
- `CommercialPadApeSabotageBridgeTests.CollectCandidateBuildingIds_IncludesOnlyCommercialPadIds` — คาดเฉพาะ commercial id

**Diff ที่เสนอ (ยังไม่ apply):**
```diff
// LoanDelinquencyActionRules.cs — คงค่าคงที่ 3 (เทสต์ SabotageThreshold_IsThreeDays ผ่าน) แต่เปลี่ยนความหมายเป็น "เกิน 3"
-                && LoanDelinquencyStreakBridge.ConsecutiveInstallmentMissDays >= SabotageThresholdDays;
+                && LoanDelinquencyStreakBridge.ConsecutiveInstallmentMissDays > SabotageThresholdDays;

// CityFinanceSystem.cs:38 (🔒)
-        [SerializeField] private int apeSabotageThresholdDays = 5;
+        [SerializeField] private int apeSabotageThresholdDays = 3;
```
+ เมธอดใหม่ `CityBuildingSystem.ApplyApeSabotageToAllOwned(int overdueDays)`: ทุก unlocked ที่ยังไม่ damaged → damaged (ไม่ลด tier); `overdueDays >= 7` → ลด tier −1 ของที่พังอยู่ วันละครั้ง (ต่ำสุด 1) แล้วให้ทั้ง 2 เส้นทางเรียกเมธอดนี้แทนการสุ่ม 1 หลัง
+ ถ้า "อาคารอสังหา" = 38 รหัส `BuildingDB` (§21.2) ต้องเพิ่มสถานะ damaged ให้ `BuildingSystem.PlacedBuilding` + ฟิลด์เซฟใน `PlacedBuildingSnapshot` (เป็นงานระดับ feature + แตะ save) — ต้องอนุมัติ
+ `apeSabotageThresholdDays` 5→3 บนเส้นทาง 1 ไม่ทำให้ `CityFinanceSystemTests.DelinquentMoreThanFiveDays_TriggersApeSabotage` ล้ม

## Batch E — Collision C05/C06 (§19–20)

**Trace:**
- `WorldMovementActorColliderBridge.EnsureOnType<NpcShopMerchantNpc>()` ใส่ `MovementBlockCollider` (circle r=0.3) ให้อยู่แล้ว แต่ audit เดิม (`World_Navigation_Collision_Integration_Checkpoints.md` บรรทัด 43) พบ `tag='Solid'` แต่ `block=<none>` → สาเหตุต้องดูจาก runtime log (เช่น ถูก `IsWarpWalkableObject` กันเพราะชื่อมี Gate/Portal/Warp หรือสร้างหลัง rescan) — ไม่สามารถยืนยันได้โดยไม่รัน Unity
- `WaterZone` (ForestZone) ไม่มี collider · `Placed_*` marker ใช้ `Texture2D.whiteTexture` 64 ppu (~0.06 unit) ถ้าใส่ solid ตอนนี้จะได้ floor 0.35 = กำแพงล่องหน (ตามเอกสาร NC เดิม)
- Collider ฐานอาคาร (§20.3): `WorldMovementObstacleColliderSizeRulesTests.ResolveSolidLocalSize_UnitSprite_HugsSprite` ตรึง `"House"` y = 0.9 × sprite → การเปลี่ยนเป็นฐาน 0.6 ทำให้เทสต์ล้ม **(ห้ามแก้เทสต์ → รายงาน)**

**ข้อเสนอ:** (1) เก็บ `NcBlockingDiagnostic` log ของ NpcShop merchant 1 รอบ แล้วแก้ที่สาเหตุ; (2) `WaterZone` ใส่ `EdgeCollider2D` เว้นเข้า 0.3 เว้นช่องสะพาน (`LakeBridgeWalkableRules`); (3) `Placed_*` ใช้ขนาดฐานจาก `gridW/gridH` ใน BuildingDB แทนขนาด sprite; (4) collider ฐานอาคารให้เป็นเมธอดใหม่ `ResolveBuildingBaseLocalSize` + offset ลง (ไม่แตะ `ResolveSolidLocalSize`) เมื่อเจ้าของยืนยันว่าเทสต์ "House hugs sprite" ปรับได้ · ไม่แตะ Rescan 0.5s · `TemporarilyDisableNc` ยังเป็น `false`

## Batch F — C04 สเกล (รายงานเท่านั้น)

| ไฟล์ | ค่า PPU |
| --- | --: |
| `Assets/Scripts/UI/CraftingStationWorldMarkerRules.cs:8` `PixelsPerUnit` | 1 |
| `Assets/Scripts/Utilities/UtilityBuildingPlacementVisualRules.cs:9` `SpritePixelsPerUnit` | 1 |
| `Assets/Scripts/City/CommercialPadPlacedBuildingVisualRules.cs:13` `SpritePixelsPerUnit` | 32 |
| `LoanSharkApeCommercialPadSabotageBridge.CreatePlaceholderSprite` | 64 (+ scale 3.5) |

Scale ฮาร์ดโค้ด: `BarnAnimalProductPickup.cs:55` 1.35 · `WinterForestDeerInteract.cs:95` 1.45 · `LakeNolandShopInteriorRules.cs:15` 1.35 · `SceneSetupTool.cs:71` House 1.5 · `LoanSharkApeCommercialPadSabotageBridge.cs:118` 3.5 · รวม `localScale = new Vector3(...)` ที่ไม่ใช่ 1 ใน runtime scripts 29 จุด · ไม่ได้เปลี่ยน

## Batch G — C07 อากาศ (เสนอ diff เท่านั้น)

`PlayerController.FixedUpdate` คูณความเร็วด้วย buff อยู่แล้ว เสนอเพิ่มตัวคูณเดียว (ไม่แตะ collision):
```diff
             Vector2 delta = moveInput * moveSpeed *
                 FoodBuffRuntimeBridge.GetSpeedMultiplier() *
                 BuildingCityBuffSpeedBridge.GetSpeedMultiplier() *
+                WeatherMovementSpeedRules.GetOutdoorSpeedMultiplier() *
                 Time.fixedDeltaTime;
```
+ ไฟล์ใหม่ `WeatherMovementSpeedRules` (static): อ่าน `WeatherSystem.CurrentWeather` ตารางตาม §20.6 (Drizzle/Rainy/SteadyRain 0.97, HeavyRain 0.92, Storm 0.85, Scorching 0.95, Freezing 0.90, อื่น 1.0) คืน 1.0 เมื่ออยู่ในอาคาร/ดันเจี้ยน · ตัวคูณ stamina กลางแจ้งไม่ใช้กับการตี
