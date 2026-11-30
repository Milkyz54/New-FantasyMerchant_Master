# Fantasy Merchant — สถานะระบบ (เอกสารอ้างอิงหลัก)

> **อัปเดต: 2026-12-01** · branch `main` · commit `1892367`
> **EditMode 1569/1569 ✅ · PlayMode 50/50 ✅**
>
> **เอกสารนี้คือแหล่งอ้างอิงเดียวว่าโปรเจกต์มีระบบอะไร สถานะเป็นยังไง และอะไรเชื่อมกับอะไร**
> ถ้าเอกสารอื่นขัดกับไฟล์นี้ **ให้ยึดไฟล์นี้** แล้วไปแก้เอกสารนั้น

---

## วิธีอ่าน — และข้อจำกัดที่ต้องรู้ก่อน

| สัญลักษณ์ | ความหมาย |
|-----------|----------|
| ✅ | **owner เล่นทดสอบในเกมจริงแล้ว** + มีเทสอัตโนมัติครอบ — เชื่อได้สูงสุด |
| ☑ | มีเทสอัตโนมัติครอบ **แต่ owner ยังไม่ได้ยืนยันในเกมรอบนี้** |
| 🟡 | มีโค้ดและใช้งานได้ **แต่ไม่มีเทสที่ตั้งชื่อตรงกับระบบ** — ต้อง manual ก่อนปล่อย |
| 🔒 | DEFER / backlog — ตั้งใจยังไม่ทำในรอบ V9 |
| ❌ | **เอกสารเขียนไว้ว่ามี แต่ยังไม่มีในโค้ดจริง** |

**ข้อจำกัดที่ต้องรู้ 3 ข้อ**

1. ✅ ให้เฉพาะระบบที่ **owner ยืนยันด้วยการเล่นจริงในรอบ 2026-11-29/30** เท่านั้น
2. ระบบที่ปิดไปก่อนหน้านี้ **ไม่ได้ถูกเทสซ้ำในรอบนี้** — ยกสถานะมาจากบันทึกเดิม และทำเครื่องหมาย ☑ หรือ 🟡
3. 🟡 **ไม่ได้แปลว่าไม่มีเทส** แปลว่าไม่มี fixture ที่ชื่อตรงกับระบบ — เช่น `InventorySystem` ถูกครอบด้วย `InventoryGatewayAnywhereTests` · `MarriageSystem` ถูกครอบด้วยชุดเทสแต่งงาน

---

## ขนาดโปรเจกต์ (นับจริงวันนี้)

| | จำนวน |
|---|---|
| สคริปต์ `.cs` ใน `Assets/Scripts` | **1,411** |
| ไฟล์เทส | **407** (EditMode 1,569 เคส · PlayMode 50 เคส) |
| ซีน | **21** — `Main` `CityIndoor` `Dungeon` `ForestZone` `LakeZone` `Barn` + `ShopInterior_*` 15 ร้าน |
| ไฟล์ข้อมูลใน `Resources/Data` | **67** |
| คลาส `*System` | **62** |

**สคริปต์ต่อโดเมน:** UI 382 · Farm 210 · City 102 · Combat 100 · Map 99 · Utilities 75 · Economy 60 · NPC 55 · World 48 · Hero 43 · Core 40 · House 39 · Tools 30 · Equipment 26 · Fishing 24 · Environment 24 · Inventory 21 · Ambient 17 · Player 16

---

## สถาปัตยกรรม — ระบบเชื่อมกันยังไง

โปรเจกต์ใช้สำนวนเดียวกันทั้งโปรเจกต์ **4 ชนิดไฟล์**

| ชนิด | จำนวน | หน้าที่ |
|------|------|---------|
| `*Rules.cs` | **348** | ตรรกะล้วน ไม่มี Unity state — **เทสได้โดยไม่ต้องเปิดเกม** |
| `*Bridge.cs` | **487** | กาวเชื่อมระบบเข้าด้วยกัน ติดตั้งตัวเองด้วย `[RuntimeInitializeOnLoadMethod]` |
| `*Host.cs` | **25** | MonoBehaviour ที่ต้องมีชีพจร (Update / ข้ามซีน) |
| `*System.cs` | **62** | ระบบหลักที่ถือ state |

> **กฎที่ตามมาจากสำนวนนี้:** ระบบใหม่ = เขียน `Rules` (ตรรกะ + เทส) แล้วต่อด้วย `Bridge` — **ไม่แก้ `System` เดิม**

### 3 จุดที่ระบบทั้งหมดมาบรรจบกัน

**1 · `GameBootstrapper`** สร้างและผูกระบบแกนตอนเริ่มเกม

`ledger` · `inventory` · `market` · `priceVolatility` · `itemSink` · `cityFinance` · `city` · `passiveIncome` · `delinquencySystem` · `farmSystem` · `seasonSystem` · `weatherSystem` · `time` · `dailyCycle` · `dungeonSystem` · `bossHeart` · `bossRaid` · `heroRoster` · `heroGradeExchange` · `heroSpecializationBalance` · `fatigue` · `saveSystem` · `csvLib` · `zoneManager` · `tilemapLoader` · `playerStats` + Player · Camera/CameraFollow · DungeonGate · ZoneTrigger

> ⚠️ **ของที่ `GameBootstrapper` สร้างจะตายตอนเปลี่ยนซีน** ถ้าไม่ถูก re-parent โดย `BootstrapOrphanSystemParentFix` — เป็นต้นเหตุของบั๊กหลายตัวในอดีต (หัวใจบอส · การเกิดใหม่หลังตาย · ป้ายชื่อมอน)

**2 · `SaveSystem` + 22 `*SaveBridge`** = รายการระบบที่ข้อมูลอยู่รอดข้ามวัน

`EconomyV9` · `CityBuilding` · `UtilityPlacedBuilding` · `HeroInventory` · `HeroProgression` · `MerchantProgression` · `SkillProgression` · `EquipmentDurability` · `EquipmentUpgrade` · `WorldFarmTile` · `FarmDecoration` · `AnimalAffection` · `HouseDecoration` · `HouseTier` · `NPCRelationship` · `ZincraeFriendship` · `ZincraeNightMarketVisit` · `Weather` · `GameClock` · `PlayerPosition` · `Onboarding` · `OnboardingCharacterCreate`

> `SaveSystem.cs` เป็น **ไฟล์ล็อก** — เพิ่ม bridge ได้ ห้ามแก้ตัวระบบ

**3 · `InventoryGateway`** = ประตูเดียวเข้าออกคลังของ

เกมมี **3 คลัง** — `InventorySystem` (คลังหลัก ไม่จำกัดช่อง) · `HeroInventorySystem` (กระเป๋าฮีโร่ 20 ช่อง ที่กด `I` เปิด) · `HouseDecorationSystem.virtualInventory` (เฟอร์นิเจอร์ เซฟแยก)

---

## ไฟล์ที่ห้ามแก้โดยไม่ได้รับอนุญาต

ตาม `AGENTS.md` — `GameBootstrapper` · `SaveSystem` · `CsvDataLibrary` · `LedgerSystem` · `InventorySystem` · `MarketSystem` · `HeroRosterSystem` · `HeroGradeExchangeSystem` · `CityFinanceSystem`

**Stabilized (UI Polish OFFICIAL CLOSE 2026-06-23):** `MarriageSystem` · `ProposeInteraction` · `WeddingShopNpc` · `MarriageWeddingRingInventoryBridge`

---

# ระบบทั้งหมด แยกตามด้าน

## §1 · Core / Bootstrap / Save

| ระบบ | สถานะ | หมายเหตุ |
|------|-------|----------|
| `GameBootstrapper` + singleton แกน | ☑ | `BootstrapRuntimeSafetyTests` · `BootstrapStructureTests` |
| `BootstrapOrphanSystemParentFix` | ☑ | re-parent ระบบที่หลุดหลังเปลี่ยนซีน |
| `SaveSystem` + 22 save bridge | ☑ | `SaveSystemTests` + ชุดเทสเซฟรายระบบ |
| `CsvDataLibrary` | 🟡 | ไฟล์ล็อก |
| Tag-based collision (`Solid` `Trigger` `FloorDeco` `Bridge` `Hazard` `Interactable`) | ✅ | **TAG-1** · `RequiredTagsAreRegisteredTests` |

## §2 · Economy / ตลาด / ราคา

| ระบบ | สถานะ | หมายเหตุ |
|------|-------|----------|
| สมการราคาเดียว `MarketPriceRules` | ☑ | `base × ฤดู × ดีมานด์ × global × hero × ช่องทาง` |
| `MarketSystem` · `PriceVolatilitySystem` · `SeasonalPriceRules` | ☑ | มี fixture ตรงชื่อ |
| `LedgerSystem` · `CityFinanceSystem` · `ItemSinkSystem` | ☑ | ไฟล์ล็อกทั้งหมด |
| **ราคาพืช/สัตว์/ซอส ตามแผน §5.1 §5.2 §6.2** | ✅ | **PRICE-1** · `CropAnimalSauceBalanceV9Tests` |
| กฎ TRADE คราฟขายได้กำไร 1.15–1.50× | ✅ | **PRICE-1** — ก่อนแก้ TomatoSauce ขาดทุน 60% |
| ขายของได้ทุกร้านในโซนการค้า | ✅ | พฤติกรรมเดิมที่ถูกอยู่แล้ว ยืนยันซ้ำแล้ว |
| `PassiveIncomeSystem` · `MaintenanceSystem` · `DelinquencySystem` | 🟡 | มีโค้ด ไม่มี fixture ตรงชื่อ |
| **หนี้/กู้เงินอาแปะ** (กู้ → หนี้ → จ่ายคืน) | ✅ | **APE-1** |

## §3 · เวลา / ฤดูกาล / อากาศ

| ระบบ | สถานะ | หมายเหตุ |
|------|-------|----------|
| `TimeSystem` · `DayNightSystem` · `DailyCycleSystem` | 🟡 | |
| `SeasonSystem` · `WeatherSystem` | ☑ | |
| `NightEventSystem` · `TVNewsSystem` | 🟡 | |
| **รายงานประจำวัน + สรุป 30 วัน** | ✅ | **RPT-1** · `DailyItemsCollectedMeaningTests` |

## §4 · ฟาร์ม / พืช / สัตว์ / ตกปลา

| ระบบ | สถานะ | หมายเหตุ |
|------|-------|----------|
| `FarmSystem` · `ActivePlanting/Harvest/WateringSystem` | 🟡 | ครอบด้วยเทสชื่ออื่น (`ActiveSeedEquipRules` ฯลฯ) |
| `FarmToolSystem` | ☑ | |
| `FarmDecorationSystem` | 🟡 | |
| `AnimalFarmSystem` | 🟡 | |
| `AnimalAffectionSystem` | ☑ | |
| `FishingSystem` | ☑ | |
| ปลูกพืช 11 ชนิด + กฎฤดูกาล | ☑ | `SeasonalPlantingPlayModeTests` |
| เห็ดป่า · ป่าฤดูหนาว | ☑ | PlayMode |
| **ปลูกด้วยการเดินไปกด E ที่แปลง** | ✅ | ดีไซน์ที่ถูกต้อง — ยืนยันตอนถอด INV-6 |

## §5 · ดันเจี้ยน / การต่อสู้ / บอส

| ระบบ | สถานะ | หมายเหตุ |
|------|-------|----------|
| `DungeonSystem` **10 ชั้น** | ✅ | **P2 · P3** — owner ตัดสินใจเอาแค่ 10 ชั้น |
| **จำนวนมอนสเตอร์ 12 → 30 ตามชั้น** | ✅ | **P2** — `monster_count` ใน CSV คุมได้จริงเป็นครั้งแรก |
| **ตารางของดรอป 10 ชั้น** | ✅ | **P3** — 58 → 3,234 ทองต่อการเคลียร์ เพิ่มขึ้นตามชั้น |
| **ป้ายชื่อมอนสเตอร์บนหัว** | ✅ | **P3-B** — `Slime · MS001` ใช้ `HPBarUI` ที่มีอยู่แล้ว |
| **หัวใจบอส** (ดรอป · เข้ากระเป๋า · ขึ้นรายงาน) | ✅ | **P1** |
| **บทลงโทษเมื่อรันล้มเหลว** (ตาย/เลยเที่ยงคืน = เสียของครึ่ง) | ✅ | **CORE-1** |
| HP ไม่ฟื้นระหว่างชั้น | ✅ | **ดีไซน์ที่ตั้งใจ** — ต้องกินอาหารที่คราฟมา |
| บอสบุกเมือง · `CityDefenseSystem` | 🟡 | |
| เฟรมเรตตอนมอน 30 ตัว | ⚠️ | **owner ติดผ่านโดยยังไม่ได้วัดตัวเลข** |

## §6 · ฮีโร่

| ระบบ | สถานะ |
|------|-------|
| `HeroRosterSystem` · `HeroGradeExchangeSystem` | 🟡 (ไฟล์ล็อก) |
| `HeroProgressionSystem` · `HeroUnlockStateSystem` · `HeroSupportSystem` | 🟡 |
| `HeroSwapSystem` · `HeroSitRestSystem` · `SkillProgressionSystem` | ☑ |
| `HeroInventorySystem` (กระเป๋า 20 ช่อง) | ☑ |
| `FatigueSystem` | 🟡 |
| stamina ตีโดน 1 หน่วย (V9 C01) | ☑ |

## §7 · คลังของ — 3 คลัง + gateway

| ระบบ | สถานะ | หมายเหตุ |
|------|-------|----------|
| **`InventoryGateway`** (`CountTotal` · `TryRemoveAnywhere` · `TryTransfer`) | ✅ | **INV-4** |
| **ตารางเจ้าของของ 3 แกน** (หมวด · เก็บในสนาม · **ซื้อ**) | ✅ | **INV-5** |
| เก็บของในดัน/โลก/ชายหาด → กระเป๋าฮีโร่ | ✅ | |
| `HouseDecorationSystem.virtualInventory` | ☑ | คลังที่ 3 เซฟแยก |
| ย้าย caller ที่เหลือมาใช้ gateway (~110 ไฟล์) | 🔒 | **ตั้งใจยังไม่ทำ** — ดูบทเรียน INV-6 |

## §8 · NPC / ความสัมพันธ์ / แต่งงาน

| ระบบ | สถานะ | หมายเหตุ |
|------|-------|----------|
| `NPCRelationshipSystem` · `ZincraeFriendshipSystem` | ☑ | |
| `MarriageSystem` + ของขวัญรายวันจากคู่สมรส | 🔒 | **Stabilized** — ห้ามแก้ |
| `KappaSpawnSystem` · `KappaBuffSystem` · `HeartEventSystem` | 🟡 | |
| **รัศมีชน NPC ร้านค้ามาจากขนาดตัวจริง** | ✅ | **NPC-1** |
| กด E คุยกับ NPC ได้ · เดินผ่านประตูร้านได้ | ✅ | |

## §9 · เมือง / อาคาร / คราฟต์ / ร้านค้า

| ระบบ | สถานะ |
|------|-------|
| `CityBuildingSystem` · `BuildingSynergySystem` | ☑ |
| `BuildingSystem` · `BuildingPlacementSystem` | 🟡 |
| `CraftingSystem` · `FoodCraftRecipeSystem` | 🟡 |
| `EquipmentUpgradeSystem` · `DurabilityRepairSystem` | ☑ |
| `EquipmentSystem` | 🟡 |
| `NpcShopSystem` + ร้าน 15 ร้าน (ซีนแยก) | 🟡 |
| `MerchantProgressionSystem` | 🟡 |

## §10 · บ้าน / แต่งบ้าน

| ระบบ | สถานะ |
|------|-------|
| `HouseTierSystem` · `HouseDecorationSystem` · `WardrobeSystem` | ☑ |
| ตายแล้วตื่นบนเตียงในบ้าน | ✅ |

## §11 · การเดิน / การชน / การข้ามซีน

| ระบบ | สถานะ | หมายเหตุ |
|------|-------|----------|
| Tag-based collision (Phase NC) | ✅ | |
| กำแพงร้าน · เฟอร์นิเจอร์ในบ้าน · ประตูร้าน solid | ✅ | |
| ตำแหน่งยืนหลังวาร์ปกลับ Main | ✅ | |
| มอนไม่จมกำแพง ไม่เดินทะลุ | ✅ | ยืนยันตอน P2 |
| ขนาดภาพ NPC เทียบแผน §19 | ⚠️ | **ไม่ตรงเป้า** — ดูหัวข้อ "รู้แล้วแต่ยังไม่แก้" |

## §12 · UI / Onboarding

| ระบบ | สถานะ |
|------|-------|
| UI Polish P1–P6 | 🔒 **OFFICIAL CLOSE 2026-06-23** |
| `CoachMarkSystem` · Onboarding + CharacterCreate | 🟡 |
| กระเป๋า · แผงร้าน · รายงานรายวัน | ✅ |
| `DayUnlockCurveSystem` | ☑ |

---

# ปิดงานในรอบ 2026-11-29/30 — 12 รายการ

ทุกตัวผ่าน **เทสอัตโนมัติ + owner เล่นยืนยันในเกม**

| รหัส | เรื่อง | สิ่งที่เจอจริง |
|------|--------|----------------|
| **P1** | หัวใจบอส | manager ตายตอนเปลี่ยนซีน + ของเข้าคลังที่ผู้เล่นเปิดดูไม่ได้ |
| **INV-4/5** | gateway + ตารางเจ้าของ | `seed` `fishing_supply` `animal_feed` `wedding` **อยู่ได้ทั้ง 2 คลัง** และไม่มีโค้ดไหนรวมสองคลัง |
| **P2** | มอนสเตอร์ 12→30 | `monster_count` **ไม่เคยมีผลเลย** — ผัง ASCII เป็นคนกำหนดจำนวน |
| **P3** | ตารางของดรอป | **8 ใน 10 ชั้นไม่ดรอปอะไรเลย** · 10/17 แถวอ้างมอนที่ไม่เกิดในชั้นนั้น |
| **P3-B** | ป้ายชื่อมอน | ใช้ `HPBarUI` ที่มีอยู่แล้ว ไม่สร้าง UI ใหม่ |
| **TAG-1** | tag `Hazard` | ลงทะเบียน 3 ใน 4 ตัว → error 108 ตัวที่ชั้นลึก |
| **CORE-1** | รายได้ + บทลงโทษ | ย้ายรายได้จากเคลียร์ชั้น ไปอยู่ที่ของที่แบกกลับได้ |
| **RPT-1** | รายงานรายวัน | นับของเป็น **ค่ามากสุดจาก 7 แหล่ง ไม่ใช่ผลรวม** |
| **NPC-1** | รัศมีชน NPC | ภาพกว้าง 2.2 แต่ชนได้แค่ 0.7 → เดินทะลุตัว |
| **APE-1** | อาแปะกู้เงิน | แผงถูกสร้างจริง แต่แปะบน Canvas ที่ไม่ได้วาด |
| **PRICE-1** | ราคาพืช/สัตว์/ซอส | แผนตั้งเป้าไว้ แต่**ไม่เคยถูกใส่ลงข้อมูล** |
| **ย่อย** | `using` ซ้ำ · ลงทะเบียน tag `Interactable` | |

**รายละเอียดทุกตัวพร้อมเหตุผล:** [`World_Navigation_Collision_Integration_Checkpoints.md`](../Documentation/World_Navigation_Collision_Integration_Checkpoints.md)

## ถอดออก 2 อย่าง

| | เหตุผล |
|---|--------|
| **TOOL-1** ปุ่มลัดข้ามชั้นดัน | เครื่องมือชั่วคราว ใช้เทสชั้น 6–10 เสร็จแล้วลบตามที่ owner สั่ง |
| **INV-6** ย้าย caller ฟาร์ม | **แก้ปัญหาที่ไม่มีอยู่จริง** — ดีไซน์คือปลูกด้วยการกด E ที่แปลง ซึ่งทำงานถูกอยู่แล้ว · และการแก้ฟังก์ชันที่ใช้ร่วมกันไปเปิดช่องโหว่เหยื่อฟรีในระบบตกปลา |

> **บทเรียน INV-6 (กฎที่ใช้ต่อไป):** งานที่สั่งเกี่ยวกับระบบเดียว **ห้ามแก้ฟังก์ชันที่ใช้ร่วมกัน** ต่อให้ต้องแก้แยก 20 จุดก็ตาม เพราะรัศมีผลกระทบกินไปถึงระบบที่เทสผ่านแล้ว · ถ้ารัศมีจะไปถึงระบบที่ปิดแล้ว **ต้องแจ้งก่อนลงมือ**

---

# สิ่งที่ยังไม่มี / ยังไม่ทำ

## ❌ เอกสารเขียนไว้ แต่ไม่มีในโค้ด

| เรื่อง | สถานะจริง |
|--------|-----------|
| `SYSTEM_Dungeon.md §4.1` Drop Rate Bonus ตามช่วงชั้น | **ไม่มีในโค้ด** — `GetCombinedDropRateScale()` คืนเฉพาะกลางวัน/กลางคืน · **owner ตัดสินใจไม่ทำ** เพราะตาราง P3 ชดเชยอยู่แล้ว ถ้าทำจะคูณซ้อน |
| คอลัมน์ `Drop Gold` ใน `Fixed_Monster_Types.csv` | **ไม่มีใครอ่าน** — ฆ่ามอนไม่ได้ทอง ได้แต่ไอเทม |
| คอลัมน์ `sell_price` `seed_buy_price` ใน `CropData.csv` | **ไม่มีใครอ่าน** — `CropDefinition` ไม่มีฟิลด์ราคา · **ของจริงคือ `ItemDB.json`** · สองไฟล์นี้ขัดกันอยู่แล้วเรื่องราคาเมล็ด |
| `DungeonFloorLayoutSpawnBridge.RefreshMonsterSpawnGrid` | **ไม่มี caller** — ถ้าต่อสายเข้าไป บั๊กตัดจำนวนมอนของ P2 จะกลับมา |
| tag `Interactable` | ลงทะเบียนแล้ว แต่ยังไม่มีโค้ดไหนอ่าน tag นี้ |

## ⚠️ รู้แล้ว ตรวจแล้ว แต่ตั้งใจยังไม่แก้

| เรื่อง | รายละเอียด |
|--------|-----------|
| **ขนาดภาพ NPC ไม่ตรงแผน §19** | เป้า 1.25 × 1.0 · จริง: NPC ร้านในห้อง **2.2 × 2.2** · CityIndoor **2.5 × 2.0** · Zincrae 1.4 · Kappa 1.0 — **ไม่มีกลุ่มไหนตรงเป้า** · จะจัดตอนใส่ art จาก Asset Store (ดู `Asset_Import_SOP.md` ภาคผนวก A) |
| **PPU ยังเป็น 1 ไม่ใช่ 32** | `CraftingStationWorldMarkerRules` · `UtilityBuildingPlacementVisualRules` |
| `PriceVolatility.csv` ไม่ครบ | ไม่มีแถวของ Chili · BellPepper · Catnip · Milk · Pork · ซอสทุกตัว (19 แถวที่มีอยู่ถูกต้องแล้ว) |
| `Exit_Door` ล้ำแถบกำแพงใต้ | **ตรวจแล้วไม่แก้** — ครึ่งบนอยู่ในห้องและเดินถึงได้ ออกจากร้านได้ปกติ |
| TMP ไม่มี glyph U+1F504 | **หาต้นตอไม่เจอใน repo** — พบแต่ในไฟล์เอกสาร `.md` ไม่ใช่ในโค้ด |
| `HeroGlobalSleepinessBridge` | **ตรวจแล้วไม่ใช่บั๊ก** |
| แอปเปิ้ลให้ผล 1 ลูก = 11.2 ทอง/วัน | **ดีไซน์ที่ owner ยืนยัน** — แผน §5.1 เขียน yield 1→2 ไว้ แต่ของจริงคือเก็บได้ทีละลูก · เทสระบุดีไซน์ ไม่ใช่ตัวเลขในแผน |

## 🔒 DEFER ใน V9 (ตั้งใจยังไม่ทำ)

Hero City Defense effect · passive income base × multiplier · `saveRevision` + backup · อากาศมีผลต่อการเดิน (C07) · ขนาด NPC ตัวเลือก A/B (รอ art) · ขยายดันเป็น 20 ชั้น (**owner ตัดสินใจเอาแค่ 10 ชั้น**)

---

# งานใหญ่ตัวถัดไปตามแผน

**§16.3 Simulation 7/30/90 วัน** — จำลองผู้เล่น 8 แบบ วัดว่าเศรษฐกิจเข้าเกณฑ์

| ช่วง | เกณฑ์ |
|------|-------|
| วัน 1–7 | ไม่ต้องกู้เงิน · 200–500 ทอง/วัน |
| วัน 8–30 | 800–2,000 ทอง/วัน · ฟาร์ม/ดัน/เมืองไม่แซงกัน |
| วัน 31–90 | 2,000–6,000 ทอง/วัน · ไม่มี softlock |

> **ปลดล็อกแล้ว** — เงื่อนไขก่อนหน้าคือ P3 (ของดรอปในดัน) และ PRICE-1 (ราคา) ซึ่งเสร็จครบทั้งคู่ · ทองเริ่มต้นคง **15,000** ตามเดิมตามที่ owner ตัดสินใจ

---

# branch บน GitHub

| branch | สถานะ |
|--------|-------|
| `main` | ✅ งานล่าสุดทั้งหมด @ `1892367` — เครื่องกับ GitHub ตรงกัน |
| `feature/v9-targeted-fixes` | ตรงกับ `main` |
| `backup/core-loop-rebalance-2026-11-28` | **ยังไม่ได้ merge** — มีส่วนขยาย 20 ชั้น (owner ไม่เอา) · 4 commit ที่ไม่เกี่ยวกับชั้นถูกยกมาแล้วใน **CORE-1** |
| `wip/inv-6-farm-caller-migration` | เก็บงาน INV-6 ที่ถอดออก เผื่ออนาคต |
| `pr-1` · `feat/house-decoration-v1-release` | **อยู่ใน `main` ครบแล้ว** |

---

# เอกสารอื่น — อันไหนยังใช้ได้

| เอกสาร | สถานะ |
|--------|-------|
| [`World_Navigation_Collision_Integration_Checkpoints.md`](../Documentation/World_Navigation_Collision_Integration_Checkpoints.md) | ✅ **ล่าสุด** — เช็กพอยต์ทุกระบบที่ปิดในรอบนี้ พร้อมเหตุผลและหลักฐาน |
| [`V9_Targeted_Fixes_Report.md`](V9_Targeted_Fixes_Report.md) | ✅ **ล่าสุด** — บอร์ดงานที่เหลือ แยกตามว่าติดอะไรอยู่ |
| [`Asset_Import_SOP.md`](Asset_Import_SOP.md) | ✅ **ล่าสุด** — ภาคผนวก A เรื่องขนาด/PPU/pivot สำหรับตอนซื้อ art |
| `CoreLoop_C_Economy_Integration_Checkpoints.md` | ✅ ล่าสุด |
| [`Fantasy_Merchant_Master_Plan_V9_rev76.md`](Fantasy_Merchant_Master_Plan_V9_rev76.md) | 📘 **แผน ไม่ใช่สถานะ** — ตัวเลขในนั้นเป็นเป้า บางข้อยังไม่ได้ทำ และบางข้อ owner ตัดสินใจไม่ทำแล้ว (20 ชั้น · §4.1 drop bonus · yield แอปเปิ้ล) |
| `Project_Handoff_Report_2026-09-13.md` | ⚠️ **เก่า (ก.ย.)** — อ่านประกอบได้ แต่สถานะให้ยึดไฟล์นี้ |
| `Integration_Checkpoints.md` · `FarmEnhancement/*` · `UI_Polish*` | ⚠️ **เก่า (พ.ค.–มิ.ย.)** — เป็นบันทึกประวัติ ไม่ใช่สถานะปัจจุบัน |
| `Release_Readiness_Checklist.md` | 📋 เกณฑ์ก่อนปล่อย — ยังต้องติ๊กแยก ไฟล์นี้ไม่แทนที่ |

---

*อัปเดต 2026-12-01 · ทุกตัวเลขนับจาก repo จริงในวันนั้น · สถานะ ✅ ให้เฉพาะระบบที่ owner เล่นยืนยันแล้วเท่านั้น*
