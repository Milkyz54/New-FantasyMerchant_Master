# Fantasy Merchant — สถานะระบบ (เอกสารอ้างอิงหลัก)

> # อ่านไฟล์นี้ก่อนเสมอ
>
> **ถ้าเอกสารอื่นขัดกับไฟล์นี้ → ยึดไฟล์นี้เสมอ** แล้วไปแก้เอกสารนั้น
>
> โดยเฉพาะ **`Fantasy_Merchant_Master_Plan_V9_rev76.md` เป็น แผน ไม่ใช่ สถานะ** — หลายหัวข้อในนั้น owner ตัดสินไม่ทำแล้ว ดูตาราง "เอกสารอื่น" ข้างล่างก่อนลงมือทุกครั้ง
>
> *(เคยมีเคสจริง — 2026-12-04 ผมอ่านแผน §8.5 แล้วเขียนโค้ดไปทั้งชุด ก่อนจะรู้ว่า owner ยกเลิกดีไซน์นั้นไปแล้ว — ดู C11)*

> # ⛔ Feature freeze — ไม่เพิ่มระบบแล้ว (owner, 2026-12-04)
>
> > *เราจะไม่เพิ่มระบบแล้วนะ เพราะตอนนี้มันเยอะ เราจะปรับบาลานซ์เกมอย่างเดียวให้ระบบทุกระบบเชื่อมกันเท่านั้น*
>
> | งานแบบไหน | ทำได้ไหม |
> |---|---|
> | ปรับค่า · แถว CSV · สูตร | ✅ |
> | เชื่อระบบที่มีอยู่แล้วเข้าด้วยกัน | ✅ |
> | ซ่อมบั๊กของระบบที่มีอยู่ | ✅ |
> | **ระบบใหม่ / กลไกใหม่ / หน้าจอใหม่** | ⛔ **ถาม owner ก่อนทุกครั้ง** |
>
> ถ้าการปรับบาลานซ์ดูเหมือนจะต้องมีระบบใหม่ **ให้บอกและถามก่อน อย่าสร้างแล้วค่อยอธิบายทีหลัง** · กฎเดียวกันอยู่ใน `AGENTS.md` แล้ว

> **อัปเดต: 2026-12-04** · `main` = `5b603e6` — **§9.2 + followups + riot-band merge + push แล้ว ผ่านเทสในเกมครบ**
> **EditMode 1684/1684 ✅ · PlayMode 50/50 ✅**
>
> สาขา **`feature/v9-synergy-sy007-stamina`** (`be1498d` + `92dad17`) — ✅ **owner เทสในเกมผ่านแล้ว (รอบ 9, 2026-12-04)** · **ยังไม่ merge — รอ owner สั่ง**
> ต่อสาย **SY007 StaminaRegenFlat**: `AM004` + `SE001` ห่าง ≤ 5 ช่อง → +10 สตามินา/ชม. เข้า cap เดิม 30
> หลักฐานในเกม: `[SynergyStamina] +20 stamina this hour (buildings + synergy 10, cap 30)` · แถบสตามินา 80 → 100 — ดู **§15.2-SY-DONE**
> ⛔ **SY009 CritRate ไม่ทำ** — ต้องสร้างกลไกคริติคอลใหม่ทั้งชุด (ไม่มีที่ไหนอ่านค่า crit เลยสักจุด) ติด feature freeze รอ owner ตัดสิน
> 🔎 ฝากไว้ดูตอน §16.3: แผง Economy Dashboard ขึ้น `Income today` เท่ากับ**ยอดเงินตั้งต้นของวัน** ไม่ใช่รายได้จริง
>
> สาขา **`feature/v9-92-followups`** — ✅ **merge เข้า `main` แล้ว** (`d6b1e52`, owner เทสผ่านรอบ 5-6, 2026-12-04)
> เก็บของค้าง 3 ข้อจาก §9.2-DONE ครบ (แผง `C` อ่านนาฬิกาเดียวกับ HUD · `CityFinanceSystem`/`DelinquencySystem` รอดข้าม scene · ขั้นการเงินรายงานเลขตัวเอง) — ดู **§9.2-FU**
>
> 🔴 **บั๊กที่ owner เจอในรอบ 5 — แก้แล้ว:** วาร์ปกลับจากศูนย์การค้าแล้วเด้งเข้าห้องนอน
> `PlayerPositionPendingRestoreBridge.TryApplyNowIfSceneReady()` ไม่เคยเคลียร์ pending หลังใช้งาน
> ธงจึงค้างทั้ง session และ `WorldFarmTileSaveBridge` เรียกซ้ำทุกครั้งที่กลับเข้า `Main` — **ไม่ใช่บั๊กใหม่ ไม่เกี่ยวกับ §9.2** (ไฟล์ในสายนี้แก้ล่าสุดที่ `ee3092f`/`30e8a58`) — ดู **§9.2-WARP**
>
> สาขา **`feature/v9-building-income-multipliers`** — ✅ merge เข้า `main` แล้ว (รอบ 4, 2026-12-04)
>
> สาขา **`feature/v9-92-riot-band`** — ✅ **merge เข้า `main` แล้ว** (`5b603e6`, owner เทสผ่านรอบ 7, 2026-12-04)
> พิสูจน์ในเกม: เมือง 4 หลัง คะแนน 18.75 → จ่าย ×0.90 ได้ **+40 ทอง** · โค้ดเดิมจะได้ **−76** (ต่างกัน 116 ทอง/วัน)
> แบนด์ Riot `0-19` → `0-9` (และ Unhappy `20-49` → `10-49` ให้ต่อกัน ไม่งั้น 10-19 กลายเป็นช่องว่างที่ได้ ×1.0)
> + คำเตือน Riot บนแถว Alerts ของแผง `L` — ดู **§9.2-BAL2**
> ⚠️ **ยังเหลือช่อง:** เมืองที่มีแต่สาธารณูปโภค (sentiment 0 ทั้ง 4 หลัง) ยังติด Riot อยู่ ต้องแก้ *วิธีคิดคะแนน* ไม่ใช่ตำแหน่งแบนด์ — รวมไปกับ §16.3
> วิธีเทสละเอียด: **`Doc/Dev/Playtest_V9_92_Building_Income.md`** · ผลเทส: §9.2-DONE
>
> **§9.2 เจอบั๊กซ้อน 2 ชั้น:**
> 1. `PassiveIncomeSystem.cityBuildingSystem` ไม่เคยถูกต่อใน `Main.unity` — ซ่อมด้วย fallback lookup (§9.2-WIRE)
> 2. **ต้นเหตุจริง:** `PassiveIncomeSystem` กับ `CityBuildingSystem` ถูกทำลายทุกครั้งที่เปลี่ยน scene
>    (ไม่อยู่ในบัญชี `BootstrapOrphanSystemParentFix`) → ขั้นจ่ายรายได้ถูกข้ามเงียบ ๆ — **รายได้อาคารไม่เคยจ่ายใน session จริงเลย** (§9.2-LIFE)
>
> เทสเดิม 1,643 ตัวจับข้อ 1 ไม่ได้เพราะทุกตัว inject ฟิลด์ด้วย reflection ก่อน
> และจับข้อ 2 ไม่ได้เพราะเทสไม่เคยเปลี่ยน scene — ดู §9.2-WIRE / §9.2-LIFE / §9.2-DONE ใน
> `Doc/Documentation/World_Navigation_Collision_Integration_Checkpoints.md`
>
> รอบล่าสุดปิด **NC-DIAG-1 · PERF-1 · C06-PEN-1 · TOOL-1 (กลับมา owner เลือกเก็บไว้)** — เฟรมเรตมอน 30 ตัววัดแล้วจริง แย่สุด **32.4 FPS** (ผ่านเกณฑ์ ≥ 30 แต่เหลือเส้นแค่ 2.4 FPS)
>
> และปิด **C11 Hero City Defense — owner ตัดสินไม่ทำ** เพราะเกมเล่นฮีโร่ทีละตัว และฮีโร่คือตัวละครที่เล่น
>
> **เอกสารนี้คือแหล่งอ้างอิงเดียวว่าโปรเจกต์มีระบบอะไร สถานะเป็นยังไง และอะไรเชื่อมกับอะไร**
> ถ้าเอกสารอื่นขัดกับไฟล์นี้ **ให้ยึดไฟล์นี้** แล้วไปแก้เอกสารนั้น

---

## วิธีอ่าน — และข้อจำกัดที่ต้องรู้ก่อน

| สัญลักษณ์ | ความหมาย |
|-----------|----------|
| ✅ | **ผ่านแล้ว** — มีเทสครอบ + owner ยืนยัน · ช่อง "ยืนยันรอบ" บอกว่ายืนยันเมื่อไร |
| 🟡 | มีโค้ดใช้งานได้ **แต่ไม่มีเทสที่ตั้งชื่อตรงกับระบบ** — ควร manual ก่อนปล่อย |
| 🔒 | DEFER / backlog — ตั้งใจยังไม่ทำในรอบ V9 |
| ❌ | **ยกเลิก — ไม่ทำแล้ว** (ปิดหัวข้อแล้ว ไม่ค้าง) |

**ข้อจำกัดที่ต้องรู้ 3 ข้อ**

1. ✅ คือ **"ผ่านแล้ว"** ไม่ใช่ "ผ่านรอบนี้" — ระบบที่ OFFICIAL CLOSE ไปแล้วตั้งแต่ พ.ค./มิ.ย. ก็คือ ✅ เท่ากัน · ช่อง **ยืนยันรอบ** บอกว่าครั้งสุดท้ายที่ยืนยันคือรอบไหน
2. รอบ 2026-11 **ไม่ได้เทสระบบเก่าซ้ำทีละระบบ** — สิ่งที่ยืนยันว่าระบบเก่ายังดีอยู่คือ **EditMode 1578/1578 + PlayMode 50/50** ที่รันทั้งชุดทุกครั้ง
3. 🟡 **ไม่ได้แปลว่าไม่มีเทส** แปลว่าไม่มี fixture ที่ชื่อตรงกับระบบ — เช่น `InventorySystem` ถูกครอบด้วย `InventoryGatewayAnywhereTests` · `MarriageSystem` ถูกครอบด้วยชุดเทสแต่งงาน

---

## ขนาดโปรเจกต์ (นับจริงวันนี้)

| | จำนวน |
|---|---|
| สคริปต์ `.cs` ใน `Assets/Scripts` | **1,411** |
| ไฟล์เทส | **408** (EditMode 1,578 เคส · PlayMode 50 เคส) |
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
| `GameBootstrapper` + singleton แกน | ✅ | `BootstrapRuntimeSafetyTests` · `BootstrapStructureTests` · ยืนยัน พ.ค.–ก.ย.|
| `BootstrapOrphanSystemParentFix` | ✅ | re-parent ระบบที่หลุดหลังเปลี่ยนซีน · ยืนยัน พ.ค.–ก.ย.|
| `SaveSystem` + 22 save bridge | ✅ | `SaveSystemTests` + ชุดเทสเซฟรายระบบ · ยืนยัน พ.ค.–ก.ย.|
| `CsvDataLibrary` | 🟡 | ไฟล์ล็อก |
| Tag-based collision (`Solid` `Trigger` `FloorDeco` `Bridge` `Hazard` `Interactable`) | ✅ | **TAG-1** · `RequiredTagsAreRegisteredTests` |

## §2 · Economy / ตลาด / ราคา

| ระบบ | สถานะ | หมายเหตุ |
|------|-------|----------|
| สมการราคาเดียว `MarketPriceRules` | ✅ | `base × ฤดู × ดีมานด์ × global × hero × ช่องทาง` · ยืนยัน พ.ค.–ก.ย.|
| `MarketSystem` · `PriceVolatilitySystem` · `SeasonalPriceRules` | ✅ | มี fixture ตรงชื่อ · ยืนยัน พ.ค.–ก.ย.|
| `LedgerSystem` · `CityFinanceSystem` · `ItemSinkSystem` | ✅ | ไฟล์ล็อกทั้งหมด · ยืนยัน พ.ค.–ก.ย.|
| **ราคาพืช/สัตว์/ซอส ตามแผน §5.1 §5.2 §6.2** | ✅ | **PRICE-1** · `CropAnimalSauceBalanceV9Tests` |
| กฎ TRADE คราฟขายได้กำไร 1.15–1.50× | ✅ | **PRICE-1** — ก่อนแก้ TomatoSauce ขาดทุน 60% |
| ขายของได้ทุกร้านในโซนการค้า | ✅ | พฤติกรรมเดิมที่ถูกอยู่แล้ว ยืนยันซ้ำแล้ว |
| `PassiveIncomeSystem` · `MaintenanceSystem` · `DelinquencySystem` | 🟡 | มีโค้ด ไม่มี fixture ตรงชื่อ |
| **หนี้/กู้เงินอาแปะ** (กู้ → หนี้ → จ่ายคืน) | ✅ | **APE-1** |

## §3 · เวลา / ฤดูกาล / อากาศ

| ระบบ | สถานะ | หมายเหตุ |
|------|-------|----------|
| `TimeSystem` · `DayNightSystem` · `DailyCycleSystem` | 🟡 | |
| `SeasonSystem` · `WeatherSystem` | ✅ | ยืนยัน พ.ค.–ก.ย. · **ฤดูเป็นผลของวันล้วน ๆ บังคับไม่ได้**: วัน 1–40 Summer · 41–80 Rainy · 81–120 Winter · อยากดูฤดูอื่นใช้ `FantasyMerchant → Debug → SEASON-1 Season (preview)` (พรีวิวเฉย ๆ ไม่ขยับวัน ไม่เขียนเซฟ) |
| `NightEventSystem` · `TVNewsSystem` | 🟡 | |
| **รายงานประจำวัน + สรุป 30 วัน** | ✅ | **RPT-1** · `DailyItemsCollectedMeaningTests` |
| **อากาศมีผลต่อการเดิน + stamina กลางแจ้ง (§20.6)** | ✅ | **C07** · owner ยืนยัน log ครบ 5 เคส 2026-12-03 (Main กลางแจ้ง x0.85 · ในบ้าน · CityIndoor · Dungeon · ForestZone) · `WeatherOutdoorEffectV9Tests` (9) · บังคับอากาศได้ที่ `FantasyMerchant → Debug → C07 Weather` |
| **ป้ายอากาศบน HUD** | ✅ | **WEATHER-HUD-1** 2026-12-03 — `Storm` กับ `Rainy` ขาดใน switch จึงขึ้น "-- Unknown" · ย้ายมา `WeatherHudLabelRules` · `WeatherHudLabelV9Tests` (4) ครอบทุกค่าใน enum |

## §4 · ฟาร์ม / พืช / สัตว์ / ตกปลา

| ระบบ | สถานะ | หมายเหตุ |
|------|-------|----------|
| `FarmSystem` · `ActivePlanting/Harvest/WateringSystem` | 🟡 | ครอบด้วยเทสชื่ออื่น (`ActiveSeedEquipRules` ฯลฯ) |
| `FarmToolSystem` | ✅ | ยืนยัน พ.ค.–ก.ย. |
| `FarmDecorationSystem` | 🟡 | |
| `AnimalFarmSystem` | 🟡 | |
| `AnimalAffectionSystem` | ✅ | ยืนยัน พ.ค.–ก.ย. |
| `FishingSystem` | ✅ | ยืนยัน พ.ค.–ก.ย. |
| ปลูกพืช 11 ชนิด + กฎฤดูกาล | ✅ | `SeasonalPlantingPlayModeTests` · ยืนยัน พ.ค.–ก.ย.|
| เห็ดป่า · ป่าฤดูหนาว | ✅ | PlayMode · ยืนยัน พ.ค.–ก.ย.|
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
| `HeroSwapSystem` · `HeroSitRestSystem` · `SkillProgressionSystem` | ✅ · ยืนยัน พ.ค.–ก.ย. |
| `HeroInventorySystem` (กระเป๋า 20 ช่อง) | ✅ · ยืนยัน พ.ค.–ก.ย. |
| `FatigueSystem` | 🟡 |
| stamina ตีโดน 1 หน่วย (V9 C01) | ✅ · ยืนยัน พ.ค.–ก.ย. |

## §7 · คลังของ — 3 คลัง + gateway

| ระบบ | สถานะ | หมายเหตุ |
|------|-------|----------|
| **`InventoryGateway`** (`CountTotal` · `TryRemoveAnywhere` · `TryTransfer`) | ✅ | **INV-4** |
| **ตารางเจ้าของของ 3 แกน** (หมวด · เก็บในสนาม · **ซื้อ**) | ✅ | **INV-5** |
| เก็บของในดัน/โลก/ชายหาด → กระเป๋าฮีโร่ | ✅ | |
| `HouseDecorationSystem.virtualInventory` | ✅ | คลังที่ 3 เซฟแยก · ยืนยัน พ.ค.–ก.ย.|
| ย้าย caller ที่เหลือมาใช้ gateway (~110 ไฟล์) | 🔒 | **ตั้งใจยังไม่ทำ** — ดูบทเรียน INV-6 |

## §8 · NPC / ความสัมพันธ์ / แต่งงาน

| ระบบ | สถานะ | หมายเหตุ |
|------|-------|----------|
| `NPCRelationshipSystem` · `ZincraeFriendshipSystem` | ✅ | ยืนยัน พ.ค.–ก.ย. |
| `MarriageSystem` + ของขวัญรายวันจากคู่สมรส | 🔒 | **Stabilized** — ห้ามแก้ |
| `KappaSpawnSystem` · `KappaBuffSystem` · `HeartEventSystem` | 🟡 | |
| **รัศมีชน NPC ร้านค้ามาจากขนาดตัวจริง** | ✅ | **NPC-1** |
| กด E คุยกับ NPC ได้ · เดินผ่านประตูร้านได้ | ✅ | |

## §9 · เมือง / อาคาร / คราฟต์ / ร้านค้า

| ระบบ | สถานะ |
|------|-------|
| `CityBuildingSystem` · `BuildingSynergySystem` | ✅ · ยืนยัน พ.ค.–ก.ย. |
| `BuildingSystem` · `BuildingPlacementSystem` | 🟡 |
| `CraftingSystem` · `FoodCraftRecipeSystem` | 🟡 |
| `EquipmentUpgradeSystem` · `DurabilityRepairSystem` | ✅ · ยืนยัน พ.ค.–ก.ย. |
| `EquipmentSystem` | 🟡 |
| `NpcShopSystem` + ร้าน 15 ร้าน (ซีนแยก) | 🟡 |
| `MerchantProgressionSystem` | 🟡 |

## §10 · บ้าน / แต่งบ้าน

| ระบบ | สถานะ |
|------|-------|
| `HouseTierSystem` · `HouseDecorationSystem` · `WardrobeSystem` | ✅ · ยืนยัน พ.ค.–ก.ย. |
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
| `DayUnlockCurveSystem` | ✅ · ยืนยัน พ.ค.–ก.ย. |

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

# งานที่เหลือ และเรื่องที่ปิดไปแล้ว

## ❌ ปิดหัวข้อแล้ว — ยกเลิก ไม่ทำ (2026-12-01)

4 เรื่องที่เอกสารเขียนไว้แต่โค้ดไม่มี **ปิดจบแล้ว ไม่ค้างอยู่ในรายการงานอีก**

| เรื่อง | ตัดสินว่า | ทำอะไรลงไป |
|--------|-----------|-------------|
| `SYSTEM_Dungeon.md §4.1` Drop Rate Bonus ตามช่วงชั้น | **ยกเลิก** — ตาราง P3 เพิ่มรางวัลตามชั้นอยู่แล้ว ถ้าใส่อีกจะคูณซ้อน | ติดป้าย ❌ **ยกเลิก (2026-12-01)** ไว้ที่หัวข้อ §4.1 ในเอกสารนั้นแล้ว |
| คอลัมน์ `Drop Gold` ใน `Fixed_Monster_Types.csv` | **ยกเลิก** — ดีไซน์คือมอนดรอปไอเทม ไม่ดรอปทอง · CORE-1 ย้ายรายได้ไปที่ของที่แบกกลับแล้ว | **คงคอลัมน์ไว้ ไม่ลบ** — parser ของป้ายชื่อมอนอ่านทีละคอลัมน์ ไม่ข้ามบรรทัด `#` ถ้าใส่คอมเมนต์จะกลายเป็นแถวขยะ · บันทึกไว้ที่เอกสารนี้แทน |
| คอลัมน์ `sell_price` `seed_buy_price` ใน `CropData.csv` | **ยกเลิก** — `CropCatalog.Parse` อ่านแค่ `cols[0..4]` + season · ราคาจริงอยู่ที่ `ItemDB.json` | **ใส่บรรทัด `#` เตือนไว้ในไฟล์ CSV แล้ว** ว่า 2 คอลัมน์นี้เป็นเอกสาร แก้แล้วเกมไม่เปลี่ยน (parser ข้ามบรรทัด `#` อยู่แล้ว ปลอดภัย) |
| `DungeonFloorLayoutSpawnBridge.RefreshMonsterSpawnGrid` | **ลบ** — เป็นสำเนาเก่าของโค้ดก่อน P2 · ถ้ามีใครเรียก บั๊กมอน 5–6 ตัวกลับมาทันที | **ลบไฟล์ทิ้งแล้ว** — ไม่มี caller ไม่มีเทสอ้างถึง · เส้นทางจริงคือ `DungeonArenaLayoutBootstrap:106–135` ที่มี top-up ของ P2 |

> เหตุผลที่ลบไฟล์เดียวแต่ไม่ลบคอลัมน์ CSV: ไฟล์นั้นเป็น**กับดักที่ทำงานได้** (เรียกแล้วพัง) ส่วนคอลัมน์ที่ไม่มีใครอ่านเป็นแค่**ข้อมูลเฉย ๆ** ลบแล้วเสี่ยงกระทบ parser มากกว่าปล่อยไว้

## ⚠️ รู้แล้ว ตรวจแล้ว แต่ตั้งใจยังไม่แก้

| เรื่อง | รายละเอียด |
|--------|-----------|
| **ขนาดภาพ NPC ไม่ตรงแผน §19** | เป้า 1.25 × 1.0 · จริง: NPC ร้านในห้อง **2.2 × 2.2** · CityIndoor **2.5 × 2.0** · Zincrae 1.4 · Kappa 1.0 — **ไม่มีกลุ่มไหนตรงเป้า** · จะจัดตอนใส่ art จาก Asset Store (ดู `Asset_Import_SOP.md` ภาคผนวก A) |
| **PPU ยังเป็น 1 ไม่ใช่ 32** | `CraftingStationWorldMarkerRules` · `UtilityBuildingPlacementVisualRules` |
| `Exit_Door` ล้ำแถบกำแพงใต้ | **ตรวจแล้วไม่แก้** — ครึ่งบนอยู่ในห้องและเดินถึงได้ ออกจากร้านได้ปกติ |
| TMP ไม่มี glyph U+1F504 | **หาต้นตอไม่เจอใน repo** — พบแต่ในไฟล์เอกสาร `.md` ไม่ใช่ในโค้ด |
| `HeroGlobalSleepinessBridge` | **ตรวจแล้วไม่ใช่บั๊ก** |
| แอปเปิ้ลให้ผล 1 ลูก = 11.2 ทอง/วัน | **ดีไซน์ที่ owner ยืนยัน** — แผน §5.1 เขียน yield 1→2 ไว้ แต่ของจริงคือเก็บได้ทีละลูก · เทสระบุดีไซน์ ไม่ใช่ตัวเลขในแผน |
| `PriceVolatility.csv` ไม่มีแถวของ Chili · BellPepper · Catnip · Milk · Pork · ซอส | **ไม่ใช่บั๊ก — PRICE-1 ปิดจบถูกแล้ว** · `PriceVolatilitySystem` มี `defaultMultiplier = 1f` ของที่ไม่มีแถวได้ **×1.0 คือราคาคงที่ ไม่แกว่ง** · ตัวคูณฤดูกาลยังทำงานปกติทุกชิ้น · การเพิ่มแถวคือ **เลือกให้ของนั้นแกว่ง** ไม่ใช่การซ่อม — ถ้าอยากให้ซอสราคาแกว่ง บอกได้ เป็นงานใส่แถว CSV อย่างเดียว |

## 🔒 ค้างอยู่ — แต่ไม่ใช่เพราะพัง

เหลือ **1 ข้อ** — ระบบฐานผ่านเทสแล้ว

> ✅ **passive income §9.2 — ต่อสาย + owner เทสในเกมผ่าน + merge เข้า `main` แล้ว (2026-12-04)** งานแรกภายใต้ feature freeze · รายละเอียดดู **§9.2 / §9.2-WIRE / §9.2-LIFE / §9.2-DONE** ใน `World_Navigation_Collision_Integration_Checkpoints.md` · สถานะเต็มของระบบนี้ดูหัวข้อ **💰 Passive Income** ข้างล่าง · ที่ค้างคือ "ส่วนต่อยอด" ที่ยังไม่เคยสร้าง หรือรอ owner อนุมัติ — ไม่ใช่ของเสีย

| เรื่อง | ฐานที่ผ่านแล้ว | ที่ค้างคืออะไรจริง ๆ |
|--------|----------------|----------------------|
| ~~**Hero City Defense effect**~~ **ยกเลิก 2026-12-04** | `CityDefenseSystem` ✅ ค่าป้องกันมาจาก **tier อาคารเมือง** อย่างเดียว — ถูกแล้ว | **ไม่ใช่งานค้าง แต่เป็นงานที่ owner ตัดสินไม่ทำ** — เกมเล่นฮีโร่ทีละตัว และฮีโร่นั้น**คือตัวละครที่เล่น** → "ฮีโร่ปกป้องเมือง" แปลว่า**ผู้เล่นไปตีบอสเอง** ไม่มีตัวเลขลดอัตโนมัติ · รายละเอียดที่ **C11** ใน `World_Navigation_Collision_Integration_Checkpoints.md` · ธง `assignedToCityDefense` ติดป้าย **RETIRED** ไว้ในโค้ดแล้ว พร้อมเทส `RetiredCityDefenseFlagV9Tests` กันการต่อกลับ |
| **save backup** · ~~`saveRevision`~~ | `SaveSystem` ✅ รวม tamper path · `SaveSystemTests` | **แก้บันทึกที่เขียนเกินจริง (2026-12-04)** — เดิมเขียนว่า "ไม่มีในโค้ดเลย" **ไม่จริง** · ของจริงมี `SaveVersion = 2` + ลายเซ็นกันแก้ไฟล์ + ทางถอยสำหรับเซฟ v1 (`SaveSystem.cs:424`) · **ที่ขาดจริงคือสำเนาสำรอง** — ถ้าเซฟเสียระหว่างเขียน ไม่มีสำเนาให้กู้ · ⛔ **เป็นระบบใหม่ ติด feature freeze** และ `SaveSystem.cs` เป็นไฟล์ล็อก → **owner ตัดสินพักไว้ก่อน ไปทำตอนใกล้ปล่อยเกม** |

**แปลว่า:** ไม่มีข้อไหนเป็นงานซ่อม · 2 ข้อแรกเป็น "ต่อสายที่ยังไม่ได้ต่อ" · `saveRevision` ยังไม่เคยเขียน · **C07 ผ่านแล้ว 2026-12-03**

ที่เหลือ DEFER ตามเดิม: ขนาด NPC ตัวเลือก A/B (รอ art) · ขยายดันเป็น 20 ชั้น (**owner ตัดสินใจเอาแค่ 10 ชั้น**)


# งานใหญ่ตัวถัดไปตามแผน

**§16.3 Simulation 7/30/90 วัน** — จำลองผู้เล่น 8 แบบ วัดว่าเศรษฐกิจเข้าเกณฑ์

| ช่วง | เกณฑ์ |
|------|-------|
| วัน 1–7 | ไม่ต้องกู้เงิน · 200–500 ทอง/วัน |
| วัน 8–30 | 800–2,000 ทอง/วัน · ฟาร์ม/ดัน/เมืองไม่แซงกัน |
| วัน 31–90 | 2,000–6,000 ทอง/วัน · ไม่มี softlock |

> **ปลดล็อกแล้ว** — เงื่อนไขก่อนหน้าคือ P3 (ของดรอปในดัน) และ PRICE-1 (ราคา) ซึ่งเสร็จครบทั้งคู่ · ทองเริ่มต้นคง **15,000** ตามเดิมตามที่ owner ตัดสินใจ

> ✅ **งานนี้เข้ากับ feature freeze พอดี** — เป็นการ**วัดและปรับบาลานซ์ล้วน** ไม่มีระบบใหม่

---

# branch บน GitHub

| branch | สถานะ |
|--------|-------|
| `main` | ✅ งานล่าสุดทั้งหมด @ `e2a7e1c` — เครื่องกับ GitHub ตรงกัน |
| `feature/v9-measure-collision-perf` | ตรงกับ `main` (merge แล้ว 2026-12-04) |
| `feature/v9-targeted-fixes` | ตรงกับ `main` |
| `backup/core-loop-rebalance-2026-11-28` | **ยังไม่ได้ merge** — มีส่วนขยาย 20 ชั้น (owner ไม่เอา) · 4 commit ที่ไม่เกี่ยวกับชั้นถูกยกมาแล้วใน **CORE-1** |
| `wip/inv-6-farm-caller-migration` | เก็บงาน INV-6 ที่ถอดออก เผื่ออนาคต |
| `pr-1` · `feat/house-decoration-v1-release` | **อยู่ใน `main` ครบแล้ว** |

---

## 💰 Passive Income (รายได้อาคารเมือง) — อยู่ตรงไหนในแผน

> **คำถาม owner 2026-12-04: "Passive income จะไม่มีในแผนไหม"** — ตรวจแผนทั้งไฟล์แล้ว **มีครับ และเป็นแกนหลัก ไม่ใช่หัวข้อที่ถูกยกเลิก**

| ที่ในแผน `Fantasy_Merchant_Master_Plan_V9_rev76.md` | เขียนว่าอะไร |
|---|---|
| §3.2 ตารางจำแนกแหล่งรายได้ | `PassiveIncome` = **Operating revenue** จ่ายรายวันครั้งเดียว |
| **บทที่ 9 ทั้งบท** "เมือง อาคาร รายได้ ค่าบำรุง สาธารณูปโภค" | §9.1 ปัญหาหน่วย · §9.2 กฎหน่วยใหม่ (`incomePerDay × tierMult × happinessMult × serviceFactor × delinquencyFactor`) · §9.3 ตารางรายได้/วัน ครบ 38 อาคาร |
| **บทที่ 25** (กฎล่าสุดของ owner เอง) | *"ระบบ Passive Income **ยังต้องรักษา (ห้ามลบ)**"* → จ่ายเฉพาะ **วันที่เล่นจริง** (รายได้ active ≥ 150 ทอง) · AFK ได้ 0 แต่ยังโดนหัก opex |
| §23 / §24 ตัววัด | **passive share** ต้องอยู่ 10–20% (D1–7) → 20–35% (D8–30) → 35–50% (D31–90) |

### ⚠️ สองจุดที่ต้องอ่านให้ครบ ไม่งั้นเข้าใจผิด

1. **บทที่ 25 เขียนชัดว่า "แทนที่ §9 ส่วนรายได้อาคารและ §24.2"** — §9 ไม่ได้ถูกยกเลิก แต่**เงื่อนไขการจ่าย**ถูก §25 ทับ (ตัวเลขรายได้/opex ใน §9 ยังใช้อยู่ทั้งหมด)
2. **แถบความสุขใน §9.2 ของแผนล้าสมัยแล้ว** — แผนเขียน `Unhappy 20–49 · Riot 0–19` แต่ของจริงใน `main` คือ **`Unhappy 10–49` · `Riot 0–9`** (ติดป้าย ⚠️ ไว้ในแผนแล้ว) · เหตุผลและหลักฐานที่ §9.2-BAL2 / §9.2-BAL2-DONE

### สถานะโค้ดจริง (ตรวจ 2026-12-04)

| ส่วน | ไฟล์ | สถานะ |
|---|---|---|
| จ่ายรายได้รายวัน | `DailySettlementCoordinator.cs` | ✅ owner เทสในเกมผ่าน (รอบ 7 — เมือง 4 หลัง +40 ทอง/วัน) |
| กฎ "วันที่เล่นจริง" (§25 / C13) | `ActivePlayDayTracker.cs` | ✅ เกณฑ์ **150** เป็น const ในโค้ด (**owner ตัดสิน Q9** — `Fixed_Economy_Balance.csv` ไม่มีโค้ดไหนอ่าน) · ไม่นับ `PassiveIncome` / `LoanDisbursement` / ขายคืน |
| ตัวคูณความสุข | `CityScoreManager.cs` + `BuildingRules.json` | ✅ แถบใหม่ 0-9 / 10-49 / 50-79 / 80-100 ต่อกันครบ มีเทสกันช่องว่าง |
| ระบบรอดข้าม scene | `BootstrapOrphanSystemParentFix.cs` | ✅ `PassiveIncomeSystem` + `CityBuildingSystem` ถูกเพิ่มเข้าบัญชีแล้ว (§9.2-LIFE) |
| โบนัส synergy | `BuildingSynergyStaminaRegenBridge.cs` | ✅ SY007 เท่านั้น · อีก 7 คู่ยังไม่มีใครอ่าน — ดู §15.2-SY-DONE |

🔎 **ฝากไว้ดูตอน §16.3:** แผง Economy Dashboard ขึ้น `Income today` เท่ากับ**ยอดเงินตั้งต้นของวัน** ไม่ใช่รายได้จริง (เห็นในรอบ 7: Balance 354 / Income today 1254 / Expense 900) — ยังไม่ได้ตรวจ ไม่ใช่เรื่อง synergy

---

# เอกสารอื่น — อันไหนยังใช้ได้

สารบัญเอกสารทั้งหมด (150+ ไฟล์) อยู่ที่ **[`Doc/README.md`](../README.md)**

| เอกสาร | สถานะ |
|--------|-------|
| [`World_Navigation_Collision_Integration_Checkpoints.md`](../Documentation/World_Navigation_Collision_Integration_Checkpoints.md) | ✅ **ล่าสุด** — เช็กพอยต์ทุกระบบที่ปิดในรอบนี้ พร้อมเหตุผลและหลักฐาน |
| [`V9_Targeted_Fixes_Report.md`](V9_Targeted_Fixes_Report.md) | ✅ **ล่าสุด** — บอร์ดงานที่เหลือ แยกตามว่าติดอะไรอยู่ |
| [`Asset_Import_SOP.md`](Asset_Import_SOP.md) | ✅ **ล่าสุด** — ภาคผนวก A เรื่องขนาด/PPU/pivot สำหรับตอนซื้อ art |
| `CoreLoop_C_Economy_Integration_Checkpoints.md` | ✅ ล่าสุด |
| [`Fantasy_Merchant_Master_Plan_V9_rev76.md`](Fantasy_Merchant_Master_Plan_V9_rev76.md) | 📘 **แผน ไม่ใช่สถานะ — ห้ามใช้แทนไฟล์นี้** · ตัวเลขในนั้นเป็นเป้า บางข้อยังไม่ได้ทำ และบางข้อ owner **ตัดสินไม่ทำแล้ว**:<br>• 20 ชั้น (เอาแค่ 10)<br>• §4.1 drop bonus<br>• yield แอปเปิ้ล<br>• **§8.5 Hero City Defense — เป็นดีไซน์ multi-hero ที่เลิกไปแล้ว อ่านแล้วอย่าทำตาม (C11)**<br>• **§9.2 แถบความสุข `Riot 0–19` ล้าสมัย** — ของจริงคือ `Riot 0–9` / `Unhappy 10–49` (ติดป้ายไว้ในแผนแล้ว)<br>✅ **ส่วนที่ยังใช้ได้เต็ม ๆ:** บทที่ 9 ตัวเลขรายได้/opex 38 อาคาร · **บทที่ 25** กฎ "จ่ายเฉพาะวันที่เล่นจริง" (owner ยืนยันเอง ห้ามลบ Passive Income) |
| `Project_Handoff_Report_2026-09-13.md` | ⚠️ **เก่า (ก.ย.)** — อ่านประกอบได้ แต่สถานะให้ยึดไฟล์นี้ |
| `Integration_Checkpoints.md` · `FarmEnhancement/*` · `UI_Polish*` | ⚠️ **เก่า (พ.ค.–มิ.ย.)** — เป็นบันทึกประวัติ ไม่ใช่สถานะปัจจุบัน |
| `Release_Readiness_Checklist.md` | 📋 เกณฑ์ก่อนปล่อย — ยังต้องติ๊กแยก ไฟล์นี้ไม่แทนที่ |

---

*อัปเดต 2026-12-04 · ทุกตัวเลขนับจาก repo จริงในวันนั้น · สถานะ ✅ ให้เฉพาะระบบที่ owner เล่นยืนยันแล้วเท่านั้น*
