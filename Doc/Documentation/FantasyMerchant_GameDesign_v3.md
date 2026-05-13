# Fantasy Merchant — Game Design Document
**Version:** 3.0 | **Updated:** May 2026

---

## 🎮 Overview
Fantasy Merchant เป็นเกม RPG-Simulation ที่ผู้เล่นรับบทเป็นพ่อค้าแฟนตาซี
ต้องบริหารฟาร์ม ลงดันเจี้ยน คราฟอาวุธ และพัฒนาเมืองให้เจริญรุ่งเรือง

---

## 📊 ความคืบหน้าโปรเจกต์

```
Core Systems     ████████████ 100%
Combat           █████████░░░  80%
Economy          █████████░░░  80%
Farm (พืช)       █████████░░░  80%
City/Building    █████████░░░  80%
NPC              ██████░░░░░░  55%
UI/UX            ███████░░░░░  65%
Crafting อาหาร   ███░░░░░░░░░  25%
Crafting อาวุธ   ██░░░░░░░░░░  15%
Animal Farm      ██░░░░░░░░░░  20%
Shop NPC         ███░░░░░░░░░  30%
Fishing          ░░░░░░░░░░░░   0%
Tutorial         ░░░░░░░░░░░░   5%

โดยรวม ~68%
```

---

## ✅ ระบบที่เสร็จแล้ว (พร้อมใช้งาน)

### Core
| ระบบ | หมายเหตุ |
|---|---|
| GameBootstrapper | ศูนย์กลาง init ทุกระบบ |
| TimeSystem / DailyCycle / Season / Weather | วงจรวัน-ฤดู-อากาศ |
| GamePhaseManager | Phase 1-3 ล็อกฟีเจอร์ |
| SaveSystem / GameSaveFile | มี Editor tests |
| CsvDataLibrary | โหลดตารางทั้งหมด |
| InteractionManager | จัดคิว E key |
| DelinquencySystem | นับวันค้างชำระ |

### Economy
| ระบบ | หมายเหตุ |
|---|---|
| LedgerSystem | ทอง/รายรับรายจ่าย |
| InventorySystem | กระเป๋าไอเทม |
| MarketSystem + PriceVolatility | มี tests |
| CityFinanceSystem + PassiveIncome | เงินเมือง |
| ItemSinkSystem | ลบไอเทม |
| ItemDatabase (ItemDB.json) | นิยามไอเทมทั้งหมด |

### Player
| ระบบ | หมายเหตุ |
|---|---|
| PlayerController | WASD movement |
| PlayerStats | HP/Stamina/events |
| PlayerCombat | โจมตี Space |
| CameraFollow2D | กล้องตาม |
| Hero Swap Cooldown | 10 นาที |

### Farm
| ระบบ | หมายเหตุ |
|---|---|
| FarmSystem + FarmTile | มี lifecycle tests |
| FarmInteraction + FarmPanel | กด E เปิดหน้าฟาร์ม |
| CropData.csv | พืช 11 ชนิด |

### City
| ระบบ | หมายเหตุ |
|---|---|
| CityBuildingSystem | มี tests |
| BuildingDataCatalog (JSON) | อาคาร + buff + upgrade |

### Combat
| ระบบ | หมายเหตุ |
|---|---|
| DungeonSystem | ชั้น/drop/clear reward |
| SimpleEnemy + EnemyChaseAI | มอนสเตอร์ไล่ตี |
| MonsterSpawner | spawn runtime |
| BossHeartManager | มี tests |
| HPBarUI + HitFlash | แถบเลือดบนหัวมอน |

### UI
| ระบบ | หมายเหตุ |
|---|---|
| SleepPanel + DailySummaryPanel | สรุปรายวัน |
| ApeWarningPanel | แจ้งเตือนหนี้ |
| StaminaHUD + PlayerHpHUD | แถบ HUD |
| PauseMenuSetup | Save & Quit |
| RaidAlertUI | แจ้งเตือนบอส |

### NPC
| ระบบ | หมายเหตุ |
|---|---|
| LoanSharkApeNpc | กู้เงิน + delinquency |
| KappaNpc + KappaSpawnSystem | ให้แตงกวา → buff |

---

## ⚠️ ระบบที่ทำบางส่วน (ต้องเติม)

| ระบบ | ปัญหา | Priority |
|---|---|---|
| **UIManager** | ❌ ไม่อยู่ใน scene → ฟีเจอร์ที่ใช้ UIManager.Instance เสี่ยงพัง | 🔴 Critical |
| BossRaid + RaidBoss | ต้อง wire phase + scene ให้ครบ | 🟡 Medium |
| AnimalFarmSystem | มีโครงแล้ว แต่ยังไม่ครบ flow | 🟡 Medium |
| NpcShopSystem + NpcShopPanel | มี UI แต่ต้อง wire NPC ใน scene | 🟡 Medium |
| FoodCraftRecipeSystem | มีสูตรหลักแต่ขาดบางสูตร | 🟡 Medium |
| CraftingSystem (อาวุธ) | คนละชุดกับอาหาร ต้องตรวจ | 🟡 Medium |
| HeroRosterSystem + UI | มี tests แต่ HeroManagementPanel ไม่ wire | 🟠 Low |
| DungeonSystem (prefab) | ต้องสร้าง Enemy Prefab จริง | 🟠 Low |
| KappaNpc (placeholder) | Placeholder เยอะเกิน ต้องจัดระเบียบ | 🟠 Low |
| TilemapLoader | Stub เท่านั้น รอ Art | 🔵 Later |

---

## 🔴 จุดเสี่ยงที่ต้องแก้ก่อน

```
1. UIManager ไม่อยู่ใน Main.unity scene
   → ฟีเจอร์ที่ต้องใช้ UIManager.Instance จะพังทั้งหมด

2. Fixed_*.csv ไม่ได้โหลดในเกม
   → ข้อมูลเหล่านี้ไม่มีผลต่อ gameplay

3. สูตรอาหารใน FoodCraftRecipes.json อาจไม่ครบ
   → ต้องตรวจกับ Design Document
```

---

## 🌱 Farm System — พืชทั้งหมด

| ID | ชื่อ | เมล็ด | เติบโต | Yield | ขาย | หมายเหตุ |
|---|---|---|---|---|---|---|
| Grass | หญ้าน้ำค้าง | GrassSeed | 2 วัน | x3 | 15G | |
| Cucumber | แตงกวา | CucumberSeed | 3 วัน | x2 | 40G | ให้ Kappa 🥒 |
| Tomato | มะเขือเทศ | TomatoSeed | 3 วัน | x3 | 50G | Crafting |
| RedBean | ถั่วแดง | RedBeanSeed | 1 วัน | x4 | 20G | เร็วสุด |
| Catnip | หญ้าแมว | CatnipSeed | 2 วัน | x3 | 15G | |
| Grape | องุ่น | GrapeSeed | 2 วัน | x2 | 60G | ราคาดี |
| Chili | พริก | ChiliSeed | 3 วัน | x3 | 12G | Crafting |
| BellPepper | พริกหยวก | BellPepperSeed | 4 วัน | x2 | 20G | Crafting |
| Lettuce | ผักสลัด | LettuceSeed | 6 วัน | x2 | 25G | Salad |
| Apple | แอปเปิ้ล | AppleSeed | 8 วัน | x1 | 35G | Premium |
| MagicFruit | ผลไม้เวทมนตร์ | **BossHeart** | 3 วัน | x1 | 200G | ⭐ Special |

> 💡 เมล็ดซื้อจาก NPC ร้านเมล็ดพันธุ์ (ยกเว้น MagicFruit)
> 🪣 **บัวรดน้ำอัตโนมัติ** — คราฟจาก เหล็ก x1 + ทองแดง x2 → รดน้ำทุกแปลงอัตโนมัติตอนกลางคืน

---

## 🐾 Animal Farm System (TODO)

| สัตว์ | ซื้อจาก | อาหาร | ผลผลิต | รอบเก็บ | ขาย |
|---|---|---|---|---|---|
| ไก่ | NPC ตลาด | ฟางข้าว | ไข่ไก่ | 1 วัน | 30G |
| วัว | NPC ตลาด | ฟางข้าว | นม | 1 วัน | 30G |
| หมู | NPC ตลาด | ฟางข้าว | เนื้อหมู | 1 วัน | 40G |
| ผึ้ง | NPC ตลาด | ดอกไม้ | น้ำผึ้ง | 2 วัน | 50G |
| ปลาแซลมอน | ตกปลา | - | เนื้อปลา | - | 90G |

**Flow:** ซื้อสัตว์จาก NPC → สร้างคอก → ใส่อาหารทุกวัน → เก็บผลผลิต

---

## 🍳 Crafting — อาหาร (TODO)

### เพิ่ม HP ❤️
| ชื่อ | วัตถุดิบ | ขาย | Effect |
|---|---|---|---|
| ปลาย่าง | เนื้อปลา + เกลือ | 90G | +30 HP |
| ไก่ย่าง | เนื้อไก่ + เกลือ | 90G | +40 HP |
| หมูย่าง | เนื้อหมู + เกลือ | 90G | +50 HP |

### เพิ่ม Stamina ⚡
| ชื่อ | วัตถุดิบ | ขาย | Effect |
|---|---|---|---|
| สลัดไก่ย่าง | แตงกวา+ถั่ว+มะเขือเทศ+องุ่น+ไก่ย่าง+ผักสลัด | 160G | +30 Stamina |
| สลัดปลาย่าง | แตงกวา+ถั่ว+มะเขือเทศ+องุ่น+ปลาย่าง+ผักสลัด | 160G | +25 Stamina |

### ทั่วไป
| ชื่อ | วัตถุดิบ | ขาย |
|---|---|---|
| ไข่เจียว | ไข่ไก่ + นม | 50G |
| ออมเล็ต | ไข่ไก่ + นม + เกลือ | 40G |
| ไก่ผัดซอส | เนื้อไก่+มะเขือเทศ+แตงกวา+ถั่ว+พริก+พริกหยวก | 50G |
| หมูผัดพริก | เนื้อหมู+มะเขือเทศ+แตงกวา+พริก+พริกหยวก | 80G |
| สลัดผัก | แตงกวา+ถั่ว+มะเขือเทศ+องุ่น+ผักสลัด+แอปเปิ้ล | 60G |
| ซอสมะเขือเทศ | มะเขือเทศ | 100G |
| ซอสพริก | พริก | 100G |
| น้ำส้มสายชู | แอปเปิ้ล | 150G |

> 💡 เกลือซื้อจาก NPC | กินแล้ว HP/Stamina เพิ่มทันที

---

## ⚔️ Crafting — อาวุธและอุปกรณ์ (TODO)

| ID | ชื่อ | วัตถุดิบ | Stats | Durability | ราคาขาย | Rarity |
|---|---|---|---|---|---|---|
| W-01 | ดาบเหล็กกล้า | เหล็ก x2 + ไม้ x1 | +15 ATK | 150 ครั้ง | 450G | Common |
| W-02 | โล่สะท้อนเวทย์ | แร่เงิน x5 + คริสตัล x1 | +50 DEF | 300 ครั้ง | 2,500G | Epic |
| T-01 | บัวรดน้ำอัตโนมัติ | เหล็ก x1 + ทองแดง x2 | รดน้ำอัตโนมัติ | 500 ครั้ง | 800G | Rare |

---

## 🌟 Buff System

| Buff | Effect | Duration | วัตถุดิบ |
|---|---|---|---|
| Attack Boost | +10% ATK | 10 นาที | Food |
| Speed Boost | +15% Speed | 5 นาที | Fruit |
| Defense Boost | +10% DEF | 10 นาที | Wood |
| Kappa Buff | +50% ATK | 3 นาที | แตงกวา 🥒 |

---

## ⛏️ วัตถุดิบจากดันเจี้ยน

| ID | ชื่อ | ใช้คราฟ |
|---|---|---|
| MT001-002 | แร่เหล็ก/เหล็ก | ดาบ, บัวรดน้ำ |
| MT003 | แร่เงิน | โล่สะท้อนเวทย์ |
| MT004 | ถ่านหิน | - |
| MT005 | ผลึกคริสตัล | โล่สะท้อนเวทย์ |
| MT006 | เฟืองทองแดง | บัวรดน้ำ |
| MT007 | ไม้ | ดาบ |

---

## 🛒 NPC ร้านค้า (TODO)

| ร้าน | สินค้า |
|---|---|
| ร้านเมล็ดพันธุ์ | เมล็ดพืชทุกชนิด (5-10G) |
| ร้านปศุสัตว์ | ไก่ วัว หมู ผึ้ง |
| ร้านวัตถุดิบ | เกลือ ฟางข้าว ดอกไม้ |
| อาแปะ ✅ | สินเชื่อ 🦍 |

---

## 📋 TODO ลำดับถัดไป (แนะนำ)

### 🔴 ด่วน — แก้ก่อน
- [ ] **UIManager** ใส่ใน Main.unity scene
- [ ] ตรวจ FoodCraftRecipes.json ให้ครบตาม Design

### 🟡 ถัดไป
- [ ] CropData.csv ครบ (11 ชนิด)
- [ ] NPC ร้านค้า (เมล็ด/เกลือ/ฟาง)
- [ ] Crafting อาหาร + กินได้ + buff
- [ ] Animal Farm ครบ flow
- [ ] Crafting อาวุธ

### 🔵 ทีหลัง
- [ ] ระบบตกปลา
- [ ] A7 Tutorial
- [ ] Code Health Check + Cleanup
- [ ] Art Assets (Tilemap, Animation)
- [ ] Story/Dialog/Lore

---

## 📁 ไฟล์ข้อมูลหลัก (Resources/Data)

### JSON (โหลดในเกม)
- ItemDB.json — นิยามไอเทมทั้งหมด
- FoodCraftRecipes.json — สูตรอาหาร
- BuildingDB.json + Rules + Buffs + Upgrade

### CSV (โหลดในเกม)
- CropData.csv, StaminaCost.csv
- BossEventTable.csv, BossHeartDropTable.csv
- DungeonItemDropTable.csv, DungeonFloors.csv, DungeonFloorScaling.csv
- PriceVolatility.csv, LoanPlans.csv
- HeroSpecialization.csv, HeroData.csv
- KappaData.csv, HouseData.csv, ApeWarningMessages.csv
- CraftingRecipes.csv

### ❌ ไม่ได้ใช้ใน runtime
- Fixed_*.csv ทั้งหมด (เป็นแค่ reference/backup)

---

*Fantasy Merchant — สร้างด้วยความรัก 🎮*
