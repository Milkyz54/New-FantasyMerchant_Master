# 🗺️ Hero System — Dev Plan
### Version 1.4 | อ้างอิง: `Hero_System_Design_v1_7.md`
> **เริ่มหลัง:** Merchant Progression MP5 จบ + Design sign-off ครบ  
> **ประมาณเวลาทั้งหมด:** ~27–38 วัน dev (ประมาณการเบื้องต้น · ปรับตาม velocity)

**Changelog v1.4:**
- **[แก้]** อ้างอิง Design เป็น `Hero_System_Design_v1_7.md`
- **[ใหม่]** HS4 — อัปเดต Food Item spec ให้ตรงกับ `GameData_FarmAndCraft.md` (FD001–FD008 ไม่มี recovery · FD-HP01–03 เพิ่ม HP · FD-ST01–02 เพิ่ม Stamina)
- **[แก้]** Dependencies — อัปเดต Food Item IDs ให้ตรงกับ GameData จริง- **[ใหม่]** HS11 — เพิ่ม `ZincraeNotePropController` + spec การ spawn Note Prop
- **[แก้]** HS2 — Gacha weight test เพิ่ม case Warrior+Archer แยกตัว ~25% แต่ละตัว
- **[แก้]** Dependencies — เพิ่ม ZincraeNoteProp asset · อัปเดต Food Item IDs ให้ตรงกับ GameData จริง
- **[แก้]** FishingSystem fallback plan — ระบุแผนสำรองถ้า FishingSystem ยังไม่มี
- **[แก้]** ประมาณวัน Sprint 4b — ระบุให้ชัดเจนในตารางภาพรวม

**Changelog v1.3:**
- **[ใหม่]** Sprint 4b — **SkillProgressionSystem** (Farming Skill + Fishing Skill · Lv.1–20)
- **[ใหม่]** HS8b — FarmingSkillExpBridge + FishingSkillExpBridge (แยกจาก HeroEXP)
- **[ใหม่]** HS6b — **HeroDetailPanel** (ปุ่ม [📋] · Level bar · Skill bars สีต่างๆ)
- **[แก้]** HS1 — เพิ่ม `SkillProgressionData.json` ในรายการ Data JSON
- **[แก้]** HS8 — Dungeon Bridge เท่านั้น (ตัด Farm bridge ออก → ไป HS8b)
- **[แก้]** HeroProgressionData.json — ลบ farmExp fields (ย้ายไป SkillProgressionData)
- **[แก้]** ลบ `HeroExpFarmActionBridge.cs` — แทนด้วย `FarmingSkillExpBridge.cs`
- **[แก้]** อัปเดต Integration Test Matrix เพิ่ม Skill + HeroDetailPanel
- **[แก้]** Dependencies — เพิ่ม FishingSystem item IDs

---

## ภาพรวม Sprint

| Sprint | ขอบเขต | ประมาณวัน |
|--------|--------|-----------|
| **S1** | Foundation: Data + Roster + Hero EXP | 3–4 วัน |
| **S2** | Swap + Stamina Recovery | 2–3 วัน |
| **S3** | Inventory + Wardrobe | 3–4 วัน |
| **S4** | HUD + Hero EXP Bridge (Dungeon) | 2–3 วัน |
| **S4b** | **Skill System** (Farming + Fishing · Lv.1–20) + HeroDetailPanel | 3–4 วัน |
| **S5** | Equipment Upgrade | 2 วัน |
| **S5b** | Durability Repair | 1–2 วัน |
| **S6** | Zincrae Friendship + Dialog | 3–4 วัน |
| **S7** | Zincrae Spawn + BossHeart Gacha + Note Prop | 2–3 วัน |
| **S8** | Building Unlock Gate + Hero Select UI | 2–3 วัน |
| **S9** | Polish + Integration Tests | 2 วัน |

---

## Sprint 1 — Foundation: Data JSON + Roster + Hero EXP

**เป้าหมาย:** ระบบ core พร้อม · Merchant เป็น Active Hero · สุ่มฮีโร่ได้ (logic เท่านั้น)

### HS1 — สร้าง Data JSON (วันที่ 1)

**ไฟล์ที่ต้องสร้าง:**

```
Assets/Resources/Data/
├── HeroProgressionData.json
├── HeroRosterData.json
├── SkillProgressionData.json        ← ใหม่ v1.3
├── ZincraeSpawnData.json
├── ZincraeFriendshipData.json
├── DurabilityRepairData.json
└── EquipmentUpgradeData.json
```

**Checklist:**
- [ ] `HeroProgressionData.json` — levelThresholds 20 ค่า · dungeonKillExp · maxStaminaBase: 100 · maxStaminaPerLevel: 5 · sitRestConfig · swapCooldown
  - ⚠️ **ไม่มี** farmPlantExpByGrowDays / farmHarvestExpByGrowDays / cropOverrides (อยู่ใน SkillProgressionData แล้ว)
- [ ] `HeroRosterData.json` — heroes 7 ตัว · gacha_weight: Warrior=25, Archer=25, Mage=15, Paladin=15, Assassin=15, DK=5 · รวม = 100 ✓
- [ ] `SkillProgressionData.json` — farming (levelThresholds 20 ค่า · plantExp · harvestExp · cropOverrides · milestoneBonuses) · fishing (levelThresholds · catchExpByFishType · milestoneBonuses)
- [ ] `ZincraeSpawnData.json` — spawnChance: 0.3 · bossHeartDropChance: 0.3 · bossHeartDropAmount: 1
- [ ] `ZincraeFriendshipData.json` — maxHearts: 10 · mushroomHearts table · friendshipTiers
- [ ] `DurabilityRepairData.json` — repairTiers 5 ระดับ
- [ ] `EquipmentUpgradeData.json` — maxTier: 5 · Gold cost 5 ระดับ
- [ ] ตรวจ JSON valid ทุกไฟล์ (ใช้ JSON linter)
- [ ] Unit Test อ่านทุกไฟล์ → parse ไม่ throw

---

### HS2 — HeroRosterSystem + HeroProgressionSystem (วันที่ 2–3)

**ไฟล์ใหม่:**
- `Assets/Scripts/Hero/HeroRosterSystem.cs`
- `Assets/Scripts/Hero/HeroProgressionSystem.cs`
- `Assets/Tests/EditMode/HeroProgressionRulesTests.cs`

**HeroRosterSystem — Responsibilities:**
- โหลด `HeroRosterData.json` ตอน init
- state: `activeHeroId`, `unlockedHeroIds[]`, `lockedHeroIds[]`
- Method: `SetActiveHero(id)`, `IsUnlocked(id)`, `UnlockHero(id)`
- Gacha: `RollBossHeart()` → สุ่มจาก locked heroes ตาม gacha_weight (Common 50 / Rare 30 / Epic 15 / Legendary 5)
- Event: `OnHeroUnlocked(heroId)`, `OnActiveHeroChanged(heroId)`

**HeroProgressionSystem — Responsibilities:**
- EXP ต่อ Hero ID แยกกัน `Dictionary<string, int> heroExp`
- Method: `AddExp(heroId, amount)`, `GetLevel(heroId)`, `GetExpToNextLevel(heroId)`
- คำนวณ Level จาก `levelThresholds[]` · Clamp level ที่ 20
- `GetMaxStamina(heroId)` → `maxStaminaBase + (GetLevel(heroId) - 1) × maxStaminaPerLevel`
- Event: `OnHeroLevelUp(heroId, newLevel)`

**EditMode Tests:**
- [ ] EXP 0 → Lv.1 · EXP 149 → Lv.1 · EXP 150 → Lv.2
- [ ] EXP 36499 → Lv.19 · EXP 36500 → Lv.20 · EXP 99999 → Lv.20 (clamp)
- [ ] Lv.1 MaxStamina = 100 · Lv.5 = 120 · Lv.20 = 195
- [ ] `RollBossHeart()` เมื่อล็อกครบ → return null
- [ ] gacha weight: simulate 10,000 rolls · Common ~50% ± 5% · Warrior ~25% ± 5% · Archer ~25% ± 5% (แยกตัว ไม่ใช่รวม grade) · Rare ~30% ± 5% · Epic ~15% ± 5% · Legendary ~5% ± 3%
- [ ] ปลูก/เก็บผัก → Hero EXP ไม่เพิ่ม (ตรวจผ่าน mock)

**Checklist:**
- [ ] Merchant = active + unlocked ตั้งแต่ต้น
- [ ] HR001–HR006 = locked ตั้งแต่ต้น
- [ ] RollBossHeart() ไม่คืน hero ที่ unlocked แล้ว
- [ ] EXP test ผ่านทุก case
- [ ] MaxStamina per level ถูกต้อง

---

## Sprint 2 — Hero Swap + Stamina Recovery

### HS3 — HeroSwapSystem + Cooldown Save (วันที่ 5–6)

**ไฟล์ใหม่:**
- `Assets/Scripts/Hero/HeroSwapSystem.cs`
- `Assets/Scripts/Hero/HeroSwapCooldownBridge.cs`

**HeroSwapSystem — Logic:**
```
TrySwap(targetHeroId):
  1. ตรวจ IsInCombat() → reject "ไม่สามารถสลับระหว่างต่อสู้"
  2. ตรวจ IsInDungeon() → reject "ออกจากดันเจียนก่อน"
  3. ตรวจ CooldownRemaining() > 0 → reject "สลับได้ใน MM:SS"
  4. ตรวจ IsUnlocked(targetHeroId) → reject ถ้า locked
  5. RosterSystem.SetActiveHero(targetHeroId)
  6. CooldownBridge.StartCooldown(600 วินาที)
  7. Fire OnSwapSuccess event
```

**HeroSwapCooldownBridge:**
- บันทึก `swapCooldownEndTimestamp` (Unix time) ใน PlayerPrefs
- โหลดตอน boot → คำนวณ remaining เทียบ `DateTime.Now`

**Checklist:**
- [ ] Swap ใน combat/dungeon → blocked
- [ ] Swap สำเร็จ → cooldown 10 นาทีเริ่ม · ปุ่ม disabled + timer MM:SS
- [ ] Quit แล้ว reopen → cooldown persist · timer ถูกต้อง
- [ ] Cooldown หมดแล้ว → โหลดมา = 0 ทันที

---

### HS4 — HeroSitRestSystem + Food Recovery Hook (วันที่ 7)

**ไฟล์ใหม่:**
- `Assets/Scripts/Hero/HeroSitRestSystem.cs`

**Logic:**
- กด Z → ตรวจ `!IsInCombat() && !IsEnemyAggro()`
- Tick +15 Stamina ทุก 5 วินาที · `OnDamageTaken` → interrupt

**Economy Hook:**
- การพัก/โรงเตี๊ยมที่เสีย Gold → `LedgerSystem.RecordExpense(amount, "hero_recovery", "rest")`

**Food Item HP & Stamina Recovery — Spec:**

อาหารทั่วไป (ไม่มีค่า HP/Stamina — ไม่ต้องตรวจ recovery logic):

| Item ID | ชื่ออาหาร | วัตถุดิบ | ราคาขาย |
|---------|-----------|----------|---------|
| FD001 | ไข่เจียว | ไข่ไก่, นม | 50 |
| FD002 | ออมเล็ต | ไข่ไก่, นม, เกลือ* | 40 |
| FD003 | ไก่ผัดซอส | เนื้อไก่, มะเขือเทศ, แตงกวา, ถั่วแดง, พริก, พริกหยวก | 50 |
| FD004 | หมูผัดพริก | เนื้อหมู, มะเขือเทศ, แตงกวา, พริก, พริกหยวก | 80 |
| FD005 | สลัดผัก | แตงกวา, ถั่ว, มะเขือเทศ, องุ่น, ผักสลัด, แอปเปิ้ล | 60 |
| FD006 | ซอสมะเขือเทศ | มะเขือเทศ | 100 |
| FD007 | ซอสพริก | พริก | 100 |
| FD008 | น้ำส้มสายชู | แอปเปิ้ล | 150 |

อาหารเพิ่ม HP (field `hpRestore` ใน `ItemDB.json`):

| Item ID | ชื่ออาหาร | วัตถุดิบ | HP ที่เพิ่ม | ราคาขาย |
|---------|-----------|----------|------------|---------|
| FD-HP01 | ปลาย่าง | เนื้อปลา, เกลือ* | +30 HP | 90 |
| FD-HP02 | ไก่ย่าง | เนื้อไก่, เกลือ* | +40 HP | 90 |
| FD-HP03 | หมูย่าง | เนื้อหมู, เกลือ* | +50 HP | 90 |

อาหารเพิ่ม Stamina (field `staminaRestore` ใน `ItemDB.json`):

| Item ID | ชื่ออาหาร | วัตถุดิบ | Stamina ที่เพิ่ม | ราคาขาย |
|---------|-----------|----------|----------------|---------|
| FD-ST01 | สลัดไก่ย่าง | แตงกวา, ถั่ว, มะเขือเทศ, องุ่น, ไก่ย่าง (FD-HP02), ผักสลัด | +30 Stamina | 160 |
| FD-ST02 | สลัดปลาย่าง | แตงกวา, ถั่ว, มะเขือเทศ, องุ่น, ปลาย่าง (FD-HP01), ผักสลัด | +25 Stamina | 160 |

> *เกลือ — ซื้อ NPC เท่านั้น · FD-ST01/ST02 ใช้ **อาหารที่คราฟแล้ว** เป็นวัตถุดิบ ไม่ใช่เนื้อดิบ  
> HP และ Stamina ไม่เกิน Max — ส่วนเกินหายไป · อ่านค่าจาก `ItemDB.json` ไม่ hardcode

**Checklist:**
- [ ] กด Z นอก combat → sit animation · +15 Stamina / 5 วิ
- [ ] โดนโจมตีระหว่างนั่ง → interrupt ทันที
- [ ] มีศัตรู agro → กด Z แล้วไม่ทำงาน
- [ ] MaxStamina Lv.1 = 100 · Lv.20 = 195 (ตรวจจาก HeroProgressionSystem)
- [ ] กิน FD-HP01 (ปลาย่าง) → +30 HP · ไม่เกิน MaxHP
- [ ] กิน FD-HP02 (ไก่ย่าง) → +40 HP · ไม่เกิน MaxHP
- [ ] กิน FD-HP03 (หมูย่าง) → +50 HP · ไม่เกิน MaxHP
- [ ] กิน FD-ST01 (สลัดไก่ย่าง) → +30 Stamina · ไม่เกิน MaxStamina
- [ ] กิน FD-ST02 (สลัดปลาย่าง) → +25 Stamina · ไม่เกิน MaxStamina
- [ ] กิน food ขณะ HP/Stamina เต็ม → ค่าไม่เปลี่ยน · item หมด
- [ ] FD001–FD008 ไม่มี `hpRestore` / `staminaRestore` → double-click ใช้ได้แต่ไม่มี recovery effect
- [ ] `ItemDB.json` มี `hpRestore` ครบ FD-HP01–03 และ `staminaRestore` ครบ FD-ST01–02
- [ ] double-click food ใน Inventory → ใช้ทันที

---

## Sprint 3 — Inventory + Wardrobe

### HS5 — HeroInventorySystem + WardrobeSystem (วันที่ 8–9)

**ไฟล์ใหม่:**
- `Assets/Scripts/Inventory/HeroInventorySystem.cs`
- `Assets/Scripts/Inventory/WardrobeSystem.cs`

**HeroInventorySystem:**
- `Dictionary<string, List<ItemSlot>> heroInventories` — key = heroId · 20 ช่องต่อตัว

**WardrobeSystem:**
- `List<ItemSlot>` 50 ช่อง · แชร์ทุกฮีโร่ · รับเฉพาะ Equipment

**Checklist:**
- [ ] Inventory แต่ละ Hero แยกกันสมบูรณ์
- [ ] Wardrobe reject consumable / material
- [ ] Quit & โหลด → items คงอยู่

---

### HS6 — Inventory UI Panel (วันที่ 10–11)

**ไฟล์ใหม่:**
- `Assets/Scripts/UI/InventoryPanel.cs`
- `Assets/Scripts/UI/ItemDetailPanel.cs`

**UI Behavior:**

| Action | ผล |
|--------|-----|
| กด I | Toggle Inventory Panel |
| Double-click Equipment | สวมใส่ทันที |
| Double-click Consumable | ใช้ทันที |
| Right-click Item | เปิด ItemDetailPanel |
| คลิก [เปิดตู้เสื้อผ้า] | Wardrobe Panel |
| **คลิก [📋 ดูรายละเอียดตัวละคร]** | เปิด HeroDetailPanel |

**Checklist:**
- [ ] กด I → เปิด/ปิด ไม่ lag
- [ ] Double-click equip → stat update ทันที
- [ ] Right-click → ItemDetailPanel ข้อมูลครบ
- [ ] ปุ่ม [📋] มองเห็น · คลิกได้

---

### HS6b — HeroDetailPanel (วันที่ 11b) ← **ใหม่ v1.3**

**ไฟล์ใหม่:**
- `Assets/Scripts/UI/HeroDetailPanel.cs`

**Layout:**
```
┌────────────────────────────────────────────────┐
│  📋 รายละเอียดตัวละคร                          │
│  [Hero Name] — Lv.X  ([Role] · [Grade])        │
├────────────────────────────────────────────────┤
│  ⚔️  เลเวลฮีโร่       Lv. X / 20              │
│  ████████░░░░░░░░░░░░  N%     [สีทอง/ส้ม]      │
│  EXP: X,XXX / X,XXX  (จากตีมอนสเตอร์)         │
│  ──────────────────────────────────────────    │
│  🌾  สกิลทำฟาร์ม      Lv. X / 20              │
│  ████░░░░░░░░░░░░░░░░  N%     [สีเขียว]        │
│  EXP: XXX / X,XXX                             │
│  ──────────────────────────────────────────    │
│  🎣  สกิลตกปลา        Lv. X / 20              │
│  ██░░░░░░░░░░░░░░░░░░  N%     [สีฟ้า]          │
│  EXP: XX / XXX                                │
└────────────────────────────────────────────────┘
```

**HeroDetailPanel — Responsibilities:**
- Subscribe `OnHeroLevelUp`, `OnSkillLevelUp`, `OnExpChanged` events → refresh bar ทันที
- คำนวณ `fillPct = currentExp / expToNextLevel × 100`
- MAX Level: แสดง "MAX" · bar เต็ม + สีสว่างขึ้น (ทอง → ขาวทอง / เขียว → เขียวสว่าง / ฟ้า → ฟ้าสว่าง)
- ปิดด้วย ESC หรือคลิก [📋] ซ้ำ

**Touch:**
- `InventoryPanel.cs` → เพิ่ม callback เมื่อกด [📋] → toggle `HeroDetailPanel`

**Checklist:**
- [ ] กด [📋] → HeroDetailPanel เปิด
- [ ] Hero Level bar สีทอง/ส้ม · % ถูกต้อง
- [ ] Farming Skill bar สีเขียว · % ถูกต้อง
- [ ] Fishing Skill bar สีฟ้า · % ถูกต้อง
- [ ] MAX Level → "MAX" · bar เปลี่ยนสีสว่าง · ไม่แสดง EXP count
- [ ] EXP เพิ่มระหว่าง panel เปิด → bar อัปเดต real-time
- [ ] สลับ Active Hero → panel แสดงข้อมูล hero ใหม่ทันที
- [ ] ปิดด้วย ESC ได้

---

## Sprint 4 — HUD + Hero EXP Bridge (Dungeon)

### HS7 — HeroExpBar HUD + LevelUp Toast (วันที่ 12)

**ไฟล์ใหม่:**
- `Assets/Scripts/UI/HeroExpBar.cs`
- `Assets/Scripts/UI/HeroLevelUpToastBridge.cs`

**HUD Layout:**
```
[มุมบนซ้าย]
[Merchant EXP bar — existing]
[Hero Portrait] Lv.5  ████░░░░ 38%
```

**Toast:**
- Hero Level Up: "[ชื่อฮีโร่] Level Up! Lv.N" — 2 วินาที fade out
- Farming Skill: "🌾 Farming Skill Lv.N" — 2 วินาที fade out
- Fishing Skill: "🎣 Fishing Skill Lv.N" — 2 วินาที fade out
- Lv.20 → "MAX" แทนแถบ · ไม่มี toast

**Checklist:**
- [ ] สลับ Active Hero → portrait + bar อัปเดตทันที
- [ ] Hero Level up → toast ปรากฏ 2 วิ
- [ ] MAX level → "MAX" · ไม่มีตัวเลข %

---

### HS8 — Hero EXP Bridge: Dungeon เท่านั้น (วันที่ 13)

**ไฟล์ใหม่:**
- `Assets/Scripts/Hero/HeroExpDungeonKillBridge.cs`

**Dungeon Bridge:**
- Hook: `MonsterKillEvent(monsterId)` → lookup `dungeonKillExp[monsterId]`
- Night bonus: ×1.1 ถ้า `TimeSystem.IsNight()`
- Floor clear bonus: +25 + (floorNumber × 5)
- Call: `HeroProgressionSystem.AddExp(activeHeroId, amount)`

> ❌ **ไม่มี** HeroExpFarmActionBridge — Farm → Farming Skill เท่านั้น (ดู HS8b)

**Checklist:**
- [ ] ฆ่า Slime → +4 Hero EXP · Phantom → +35 Hero EXP
- [ ] กลางคืน → ×1.1
- [ ] เคลียร์ floor 3 → +40 Hero EXP
- [ ] ปลูก/เก็บผัก → Hero EXP ไม่เพิ่ม ✓
- [ ] EXP ไป Standby Hero ❌

---

## Sprint 4b — Skill System ← **ใหม่ v1.3**

**เป้าหมาย:** Farming Skill + Fishing Skill พร้อมใช้งาน · HeroDetailPanel แสดงข้อมูลถูกต้อง

### HS8b — SkillProgressionSystem + Skill EXP Bridges (วันที่ 14–15)

**ไฟล์ใหม่:**
- `Assets/Scripts/Hero/SkillProgressionSystem.cs`
- `Assets/Scripts/Hero/FarmingSkillExpBridge.cs`
- `Assets/Scripts/Hero/FishingSkillExpBridge.cs`

**SkillProgressionSystem — Responsibilities:**
- โหลด `SkillProgressionData.json` ตอน init
- เก็บ Skill EXP แยกต่อ Hero ID และต่อ Skill:
  ```csharp
  Dictionary<string, Dictionary<string, int>> skillExp;
  // skillExp["HR001"]["farming"] = 450
  // skillExp["HR001"]["fishing"] = 80
  ```
- Method: `AddSkillExp(heroId, skillName, amount)`
- Method: `GetSkillLevel(heroId, skillName)`, `GetSkillExpToNext(heroId, skillName)`
- คำนวณ Level จาก `skills[skillName].levelThresholds[]`
- Clamp level ที่ 20 · Milestone bonus trigger เมื่อถึง Lv.5/10/15/20
- Event: `OnSkillLevelUp(heroId, skillName, newLevel)`

**FarmingSkillExpBridge:**
- Hook: `FarmPlotPlanted(heroId, growDays)` → `farmingData.plantExpByGrowDays[growDays]`
- Hook: `FarmPlotHarvested(heroId, cropId, growDays)` → `harvestExpByGrowDays[growDays]`
- Override check: ถ้า cropId มีใน `cropOverrides` → ใช้ค่า override
- ตรวจ Milestone Lv.15: ถ้า Farming Skill ≥ Lv.15 → ×1.15
- Call: `SkillProgressionSystem.AddSkillExp(activeHeroId, "farming", amount)`

**FishingSkillExpBridge:**
- Hook: `FishCaught(heroId, fishType)` → `fishingData.catchExpByFishType[fishType]`
- ตรวจ Milestone Lv.15: ถ้า Fishing Skill ≥ Lv.15 → ×1.15
- Call: `SkillProgressionSystem.AddSkillExp(activeHeroId, "fishing", amount)`

**Touch surgical:**
- `FarmPlotWorldInteract.cs` → เปลี่ยน call จาก Hero EXP → `FarmingSkillExpBridge`
- `FishingSystem.cs` → hook `FishingSkillExpBridge` (ถ้า fishing system มีอยู่แล้ว)

**EditMode Tests — SkillProgressionSystem:**
- [ ] Farming EXP 0 → Lv.1 · EXP 99 → Lv.1 · EXP 100 → Lv.2
- [ ] Farming EXP 22,499 → Lv.19 · EXP 22,500 → Lv.20 · EXP 99,999 → Lv.20 (clamp)
- [ ] Fishing EXP 0 → Lv.1 · EXP 119 → Lv.1 · EXP 120 → Lv.2
- [ ] Fishing EXP 25,000 → Lv.20 (clamp)
- [ ] Farming Skill Lv.15 → AddSkillExp multiplied ×1.15
- [ ] Skill EXP ไป Standby Hero ❌

**Checklist:**
- [ ] ปลูกพืช 1 วัน → +3 Farming Skill EXP (ไม่เพิ่ม Hero EXP)
- [ ] เก็บเกี่ยว MagicFruit → +40 Farming Skill EXP
- [ ] Farming Skill EXP ≥ 100 → Lv.2 toast "🌾 Farming Skill Lv.2"
- [ ] ตกปลา Common Fish → +5 Fishing Skill EXP
- [ ] Fishing Skill EXP ≥ 120 → Lv.2 toast "🎣 Fishing Skill Lv.2"
- [ ] Farming Skill Lv.5 → double_crop_chance +5% active
- [ ] Farming Skill Lv.10 → grow time -10% active
- [ ] Farming Skill Lv.20 → Golden Harvest ×2 active
- [ ] Fishing Skill Lv.5 → rare_fish_chance +5%
- [ ] Fishing Skill Lv.10 → fishing_time_reduction -15%
- [ ] Fishing Skill Lv.20 → special_fish_chance +10%
- [ ] HeroDetailPanel แสดง Farming + Fishing bar อัปเดต real-time
- [ ] Quit & โหลดใหม่ → Skill EXP ทั้งหมดคงอยู่

---

## Sprint 5 — Equipment Upgrade

### HS9 — EquipmentUpgradeSystem + UI (วันที่ 16–17)

**ไฟล์ใหม่:**
- `Assets/Scripts/Equipment/EquipmentUpgradeSystem.cs`
- `Assets/Scripts/UI/NpcCraftUpgradePanel.cs`

**Upgrade Logic:**
```
TryUpgrade(itemId, heroId):
  1. ดึง current tier · ตรวจ tier < 5
  2. ตรวจ Gold ≥ upgradeCostGold[tier]
  3. LedgerSystem.RecordExpense(cost, "equipment_upgrade", itemId)
  4. หัก Gold · tier++ · อัป ATK/DEF stat · rename "ItemName +N"
  5. Fire OnItemUpgraded event
```

**Checklist:**
- [ ] วางอาวุธ → stat preview before/after ถูกต้อง
- [ ] ยืนยัน → Gold หัก · tier +1 · ชื่อ "+N" อัปเดต
- [ ] Tier 5 → ปุ่มกด disabled "อัปเกรดสูงสุดแล้ว"
- [ ] stat ใน combat เปลี่ยนตาม tier จริง
- [ ] Tier ติดกับ item (ย้ายไป Wardrobe แล้วยังอยู่ +N)

---

## Sprint 5b — Durability Repair

### HS9b — DurabilityRepairSystem + NpcCraftRepairPanel (วันที่ 17b)

**ไฟล์ใหม่:**
- `Assets/Scripts/Equipment/DurabilityRepairSystem.cs`
- `Assets/Scripts/UI/NpcCraftRepairPanel.cs`

**Repair Logic:**
```
TryRepair(itemId, heroId):
  1. ตรวจ itemType ∈ allowedItemTypes → reject ถ้าไม่ใช่
  2. damagePct = (maxDurability - currentDurability) / maxDurability × 100
  3. ตรวจ damagePct == 0 → reject "ไม่ต้องซ่อมแซม"
  4. ดึง repairTier จาก DurabilityRepairData
  5. ตรวจ Gold + IronOre + StoneOre → highlight ขาดถ้าไม่พอ
  6. LedgerSystem.RecordExpense (Gold · IronOre · StoneOre แยก call)
  7. หัก materials · currentDurability = maxDurability
  8. Fire OnItemRepaired event
```

**Checklist:**
- [ ] วางอาวุธ/เกราะ → durability bar + ค่าใช้จ่ายถูกต้อง
- [ ] Durability = max → ปุ่ม disabled "ไม่ต้องซ่อมแซม"
- [ ] วัสดุไม่พอ → ปุ่ม disabled · highlight แดง
- [ ] กด [กู้คืน] → หัก Gold + Ore · Durability = max
- [ ] Tier (+N) ไม่เปลี่ยนหลัง repair
- [ ] ทดสอบทุก damage tier (1–25%, 26–50%, 51–75%, 76–99%, 100%)

---

## Sprint 6 — Zincrae Friendship + Dialog

### HS10 — ZincraeFriendshipSystem + ZincraeDialogController (วันที่ 18–20)

**ไฟล์ใหม่:**
- `Assets/Scripts/NPC/ZincraeFriendshipSystem.cs`
- `Assets/Scripts/NPC/ZincraeDialogController.cs`

**ZincraeFriendshipSystem — Logic:**
```
GiveMushroomGift(mushroomItemId):
  1. ตรวจ hasGiftedThisVisit → reject "ฝากของไปแล้วคืนนี้"
  2. lookup hearts = mushroomHearts[mushroomItemId]
  3. ถ้า hearts == 0 → reject dialog
  4. currentHearts = min(currentHearts + hearts, 10)
  5. hasGiftedThisVisit = true
  6. RemoveItemFromInventory(mushroomItemId, 1)
  7. ถ้า currentHearts == 10 && !zincraeFriendshipFull:
       zincraeFriendshipFull = true
       Fire OnFriendshipMaxed (trigger cutscene)
  8. Save friendship data

OnVisitEnd():
  hasGiftedThisVisit = false
```

**ZincraeDialogController — States:**

| State | เงื่อนไข |
|-------|----------|
| STRANGER | hearts == 0 · ครั้งแรก |
| ACQUAINTANCE | hearts 1–3 |
| FRIEND | hearts 4–6 |
| CLOSE_FRIEND | hearts 7–9 |
| TRUSTED | hearts == 10 |
| GIFT_COMMON / GIFT_GLOWING / GIFT_GOLDEN | หลังรับเห็ดแต่ละชนิด |
| GIFT_REJECTED_POISON / GIFT_REJECTED_NONMUSH | ปฏิเสธ |
| BOSSHEART_REFUSED | BossHeart ก่อน ❤️ เต็ม |
| BOSSHEART_ACCEPTED | BossHeart หลัง ❤️ เต็ม |
| BOSSHEART_ALL_UNLOCKED | ปลดล็อกครบ |
| TRUSTED_DAILY | ทักทายคืนถัดไปหลัง 10 ❤️ |
| FRIENDSHIP_MAXED_CUTSCENE | trigger ครั้งเดียวตอน 10 ❤️ |

**Checklist:**
- [ ] ยื่น Common Mushroom → ❤️ +1 · Golden → ❤️ +5 · บันทึก
- [ ] ยื่น Poisonous Mushroom → ปฏิเสธ · ❤️ ไม่เปลี่ยน
- [ ] ยื่นซ้ำในคืนเดิม → blocked
- [ ] ❤️ จาก 8 + Golden (+5) → clamp ที่ 10
- [ ] Friendship 10 → trigger cutscene ครั้งเดียว
- [ ] Quit & reload → hearts + flag persist

---

## Sprint 7 — Zincrae Spawn + BossHeart Gacha + Note Prop

### HS11 — ZincraeNpcController + ZincraeNotePropController + Night Market Hook (วันที่ 21–22)

**ไฟล์ใหม่:**
- `Assets/Scripts/NPC/ZincraeNpcController.cs`
- `Assets/Scripts/NPC/ZincraeNotePropController.cs`

**Spawn Logic:**
```
OnNightMarketStart():
  roll = Random.value (0.0 – 1.0)
  if roll < 0.3:
    spawnZincrae() → random 1 จาก spawnPoints[] (tag "NightMarketZone" ≥ 5 จุด)
  else:
    if ZincraeFriendshipSystem.currentHearts >= 1:
      ZincraeNotePropController.Spawn()  // วาง note prop แทน

OnNightMarketEnd():
  despawnZincrae()
  ZincraeNotePropController.Despawn()
  ZincraeFriendshipSystem.OnVisitEnd()
```

**ZincraeNotePropController — Logic:**
```
Spawn():
  สุ่ม 1 spawn point จาก tag "NightMarketZone" (เหมือน Zincrae)
  Instantiate ZincraeNoteProp prefab
  ผู้เล่น interact → ShowDialog("คืนนี้ไม่ว่าง ไว้เจอกันใหม่ — Z")

Despawn():
  Destroy ZincraeNoteProp instance
```

> Note Prop แสดงก็ต่อเมื่อ Friendship ≥ 1 เท่านั้น — ถ้า Friendship = 0 ไม่ spawn  
> ไม่กระทบ gameplay · ไม่เพิ่ม ❤️

**BossHeart Drop (Boss Event):**
```
OnBossEventEnd():
  roll = Random.value
  if roll < 0.3:
    DropItem("BossHeart", 1, playerInventory)
```

**BossHeart Interaction (ที่ Zincrae):**
```
TryUseBossHeart():
  1. ตรวจ player มี BossHeart ใน inventory
  2. ตรวจ zincraeFriendshipFull == true → false: dialog BOSSHEART_REFUSED
  3. ตรวจ locked heroes > 0 → 0: dialog BOSSHEART_ALL_UNLOCKED
  4. เอา BossHeart ออก · RosterSystem.RollBossHeart() · gacha animation
  5. RosterSystem.UnlockHero(heroId) · dialog BOSSHEART_ACCEPTED
```

**Checklist:**
- [ ] Night Market เริ่ม → 30% chance Zincrae spawn
- [ ] Night Market เริ่ม + Zincrae ไม่ spawn + Friendship ≥ 1 → Note Prop spawn ที่จุดสุ่ม
- [ ] Night Market เริ่ม + Zincrae ไม่ spawn + Friendship = 0 → ไม่มีอะไร spawn
- [ ] Interact Note Prop → dialog "คืนนี้ไม่ว่าง ไว้เจอกันใหม่ — Z" · ❤️ ไม่เปลี่ยน
- [ ] Night Market จบ → Zincrae และ Note Prop หายไปทั้งคู่
- [ ] Boss Event จบ → 30% ดรอป BossHeart 1 ชิ้น (ตรวจ simulate 1,000 ครั้ง)
- [ ] BossHeart + ❤️ < 10 → ปฏิเสธ · BossHeart ไม่หาย
- [ ] BossHeart + ❤️ = 10 → gacha animation → unlock persist
- [ ] ปลดล็อกครบ → BossHeart ไม่หาย

---

## Sprint 8 — Building Unlock Gate + Hero Select UI

### HS12 — Building Dual Gate (วันที่ 23–24)

**ไฟล์ใหม่:**
- `Assets/Scripts/Hero/HeroBuildingUnlockBridge.cs`

**Touch:**
- `BuildingDB.json` → เพิ่ม `"heroUnlockLevel": N` ทุก AM building
- `BuildingSystem.TryBuyFromNpc()` → +1 บรรทัด: `if (!HeroBuildingUnlockBridge.HeroLevelMet(buildingId)) return Fail("Hero level ต่ำไป")`

**Checklist:**
- [ ] AM001 (Hero Lv.1) → ซื้อได้ถ้า Active Hero ≥ Lv.1
- [ ] AM006 (Hero Lv.15) → ซื้อไม่ได้ที่ Lv.14 · ได้ที่ Lv.15
- [ ] Merchant Lv. ผ่าน แต่ Hero Lv. ไม่ผ่าน → ซื้อไม่ได้ (Dual Gate)

---

### HS13 — Hero Select Panel UI (วันที่ 24–25)

**ไฟล์ใหม่:**
- `Assets/Scripts/UI/HeroSelectPanel.cs`

**UI:**
- แสดงฮีโร่ **ทุก 7 ตัวเสมอ** (ไม่ซ่อน)
- Unlocked: Portrait · ชื่อ · Level · "▶ Active" ถ้ากำลังเล่น
- Locked: silhouette · ชื่อ · **[Unlock]** · 🔒
- คลิก Locked → popup: *"ต้องสุ่มปลดล็อกที่ Zincrae ด้วย BossHeart (ต้องตีสนิทก่อน)"*
- Cooldown timer MM:SS บน header

**Checklist:**
- [ ] ทุกตัวแสดง (7 ตัว) · ไม่มีตัวไหนหาย
- [ ] Active Hero มีป้าย ▶
- [ ] Locked Hero มี 🔒 + popup message
- [ ] Cooldown → ปุ่มเลือก hero disabled

---

## Sprint 9 — Polish + Integration Tests

### วันที่ 26–27

**Integration Test Matrix:**

| Scenario | Pass Criteria |
|----------|---------------|
| กิน FD-HP01 (ปลาย่าง) → +30 HP · ไม่เกิน MaxHP | ✅ |
| กิน FD-HP02 (ไก่ย่าง) → +40 HP · ไม่เกิน MaxHP | ✅ |
| กิน FD-HP03 (หมูย่าง) → +50 HP · ไม่เกิน MaxHP | ✅ |
| กิน FD-ST01 (สลัดไก่ย่าง) → +30 Stamina · ไม่เกิน MaxStamina | ✅ |
| กิน FD-ST02 (สลัดปลาย่าง) → +25 Stamina · ไม่เกิน MaxStamina | ✅ |
| Night Market + Zincrae ไม่ spawn + Friendship ≥ 1 → Note Prop ปรากฏ | ✅ |
| Interact Note Prop → dialog ถูกต้อง · ❤️ ไม่เปลี่ยน | ✅ |
| New game → Merchant active, all locked | ✅ |
| Kill 5 Slimes → +20 Hero EXP Merchant | ✅ |
| Hero EXP ≥ 150 → Lv.2 toast ปรากฏ | ✅ |
| ปลูกผัก 1 วัน → +3 Farming Skill EXP · Hero EXP ไม่เปลี่ยน | ✅ |
| เก็บเกี่ยว MagicFruit → +40 Farming Skill EXP | ✅ |
| Farming Skill EXP ≥ 100 → Lv.2 toast "🌾 Farming Skill Lv.2" | ✅ |
| ตกปลา Common Fish → +5 Fishing Skill EXP | ✅ |
| Fishing Skill EXP ≥ 120 → Lv.2 toast "🎣 Fishing Skill Lv.2" | ✅ |
| Farming Skill Lv.20 → Golden Harvest active | ✅ |
| Fishing Skill Lv.10 → fishing time -15% | ✅ |
| Hero Lv.1 MaxStamina = 100 · Lv.5 = 120 · Lv.20 = 195 | ✅ |
| กด [📋] → HeroDetailPanel เปิด · bar 3 สี ถูกต้อง | ✅ |
| EXP เพิ่มขณะ panel เปิด → bar อัปเดต real-time | ✅ |
| Swap Warrior (unlocked) → cooldown 10 นาที | ✅ |
| Quit mid-cooldown → reload: timer ต่อเนื่อง | ✅ |
| Boss Event → 30% ดรอป BossHeart 1 ชิ้น | ✅ ±5% (simulate 1,000 events) |
| ยื่นเห็ด → hearts เพิ่ม · save persist | ✅ |
| Hearts 10 → cutscene → BossHeart ใช้ได้ | ✅ |
| Night Market spawn 100 คืน → ~30 คืนที่มี Zincrae | ✅ ±10% |
| Gacha: simulate 1,000 rolls → Common ~50% · Rare ~30% · Epic ~15% · Legendary ~5% | ✅ ±5% |
| Warrior ~25% ± 5% ของ roll ทั้งหมด · Archer ~25% ± 5% (แยกตัว ไม่ใช่รวม grade) | ✅ ±5% |
| Upgrade +4→+5 → stat เปลี่ยน · tier 5 ปุ่ม disabled | ✅ |
| Repair อาวุธ (Durability 45/100) → Gold 100 + Iron Ore 3 + Stone Ore 3 → Durability = 100 | ✅ |
| Upgrade +1 → LedgerSystem.RecordExpense("equipment_upgrade") ถูก call | ✅ |
| AM006 ซื้อ Lv.14 → fail · Lv.15 → success | ✅ |
| Dashboard แสดง Gold sink ครบ category | ✅ |

**Polish Tasks:**
- [ ] Sound FX: Hero level up, Skill level up, swap, gift mushroom, gacha reveal
- [ ] Particle: level up burst, Skill level up sparkle, BossHeart open effect
- [ ] Smooth animation: EXP bar fill (Hero + Farming + Fishing), heart fill
- [ ] Tutorial: tooltip เมื่อได้ BossHeart ครั้งแรก → "หา Zincrae ที่ Night Market แล้วตีสนิทก่อน"
- [ ] Onboarding: เจอ Zincrae ครั้งแรก → "เธอชอบเห็ด ลองเอาเห็ดมาให้ดู"
- [ ] Tutorial: tooltip เมื่อ Farming Skill Lv.1 → "ปลูกผักบ่อยๆ เพื่อพัฒนาสกิลทำฟาร์ม"

---

## ไฟล์ทั้งหมดที่ต้องสร้าง (รวม)

### Data JSON (8 ไฟล์)
```
Assets/Resources/Data/
├── HeroProgressionData.json          (schemaVersion 3 — ไม่มี farmExp)
├── HeroRosterData.json               (gacha_weight อัปเดต)
├── SkillProgressionData.json         ← ใหม่ v1.3
├── ZincraeSpawnData.json             (เพิ่ม bossHeartDropChance + bossHeartDropAmount)
├── ZincraeFriendshipData.json
├── DurabilityRepairData.json
├── EquipmentUpgradeData.json
└── (BuildingDB.json — touch surgical เท่านั้น)
```

### Scripts ใหม่ (26 ไฟล์)
```
Assets/Scripts/
├── Hero/
│   ├── HeroRosterSystem.cs
│   ├── HeroProgressionSystem.cs
│   ├── HeroSwapSystem.cs
│   ├── HeroSwapCooldownBridge.cs
│   ├── HeroExpDungeonKillBridge.cs
│   ├── SkillProgressionSystem.cs      ← ใหม่ v1.3
│   ├── FarmingSkillExpBridge.cs       ← ใหม่ v1.3 (แทน HeroExpFarmActionBridge)
│   ├── FishingSkillExpBridge.cs       ← ใหม่ v1.3
│   ├── HeroSitRestSystem.cs
│   └── HeroBuildingUnlockBridge.cs
├── Inventory/
│   ├── HeroInventorySystem.cs
│   └── WardrobeSystem.cs
├── Equipment/
│   ├── EquipmentUpgradeSystem.cs
│   └── DurabilityRepairSystem.cs
├── NPC/
│   ├── ZincraeNpcController.cs
│   ├── ZincraeNotePropController.cs   ← ใหม่ v1.4
│   ├── ZincraeFriendshipSystem.cs
│   └── ZincraeDialogController.cs
└── UI/
    ├── HeroExpBar.cs
    ├── HeroLevelUpToastBridge.cs
    ├── HeroSelectPanel.cs
    ├── InventoryPanel.cs
    ├── ItemDetailPanel.cs
    ├── HeroDetailPanel.cs             ← ใหม่ v1.3
    ├── NpcCraftUpgradePanel.cs
    └── NpcCraftRepairPanel.cs
```

### Tests (1 ไฟล์)
```
Assets/Tests/EditMode/
└── HeroProgressionRulesTests.cs      (ครอบคลุม Hero EXP + Skill EXP + MaxStamina)
```

### Touch Surgical (6 ไฟล์)
```
Assets/Resources/Data/BuildingDB.json           — เพิ่ม heroUnlockLevel
Assets/Scripts/Building/BuildingSystem.cs       — +1 บรรทัด hero gate check
Assets/Scripts/Farm/FarmPlotWorldInteract.cs    — เปลี่ยน call → FarmingSkillExpBridge
Assets/Scripts/Fishing/FishingSystem.cs         — hook FishingSkillExpBridge
Assets/Scripts/UI/NpcCraftPanel.cs              — เพิ่มปุ่ม [กู้คืนความทนทาน] + แท็บ "อัปเกรด"
Assets/Scripts/NightMarket/NightMarketSystem.cs — hook spawn/despawn Zincrae
```

### ห้ามแตะ
```
SaveSystem.cs · GameBootstrapper.cs · LedgerSystem.cs
```

---

## Risk & Mitigation

| ความเสี่ยง | โอกาส | แนวทางรับมือ |
|-----------|-------|-------------|
| Skill EXP save ไม่ persist ข้ามเซสชัน | กลาง | Test save/load ก่อน Sprint 4b เสมอ |
| Farming/Fishing bridge hook เข้า system เก่าพัง | กลาง | Test bridge แยก ก่อน connect production |
| BossHeart drop 30% ทำผู้เล่นรอนานเกินไป | กลาง | Monitor feedback · ปรับ drop rate ใน ZincraeSpawnData.json |
| Friendship save ไม่ persist | กลาง | Test save/load ก่อน Sprint 7 |
| Gacha weight ไม่สมดุล | กลาง | Mock 10,000 rolls ใน EditMode test |
| FishingSystem ไม่มี event hook | กลาง | ตรวจ fishing system ก่อน Sprint 4b · สร้าง mock hook ถ้าจำเป็น |
| Zincrae spawn 30% ทำผู้เล่นรอนาน | สูง | เพิ่ม flavor hint / note prop + monitor feedback |
| MushroomItem ไม่มีใน existing item DB | กลาง | สร้าง mushroom items ก่อน HS10 |

---

## Dependencies ก่อน Start

- [ ] **MP5 จบ** · Merchant Progression ไม่มี open bugs
- [ ] **Design sign-off** `Hero_System_Design_v1_6.md` ทุกข้อ ✅
- [ ] **Item IDs ยืนยัน (Food):** FD001–FD008, FD-HP01–03, FD-ST01–02 มีใน `ItemDB.json` พร้อม field `hpRestore` (FD-HP series) และ `staminaRestore` (FD-ST series) (หรือสร้างก่อน HS4)
- [ ] **ZincraeNoteProp prefab** สร้าง asset ก่อน HS11 (sprite + interact trigger)
- [ ] **Item IDs ยืนยัน (Mushroom):** CommonMushroom, ForestMushroom, GlowingMushroom, GoldenMushroom, PoisonousMushroom มีใน ItemDB (หรือสร้างก่อน HS10)
- [ ] **Item IDs ยืนยัน (Repair):** IronOre, StoneOre มีใน ItemDB
- [ ] **Item IDs ยืนยัน (Fishing):** CommonFish, UncommonFish, RareFish, SpecialFish, LegendaryFish มีใน ItemDB (หรือสร้างก่อน HS8b)
- [ ] **FarmPlotWorldInteract.cs** มี hook point ที่สามารถเปลี่ยน call ได้ (ตรวจก่อน Sprint 4b)
- [ ] **FishingSystem.cs** มีอยู่แล้วและมี event hook สำหรับ FishCaught (ตรวจก่อน Sprint 4b)
  - ⚠️ **แผนสำรอง:** ถ้า FishingSystem ยังไม่มี → Sprint 4b ให้ทำ `FishingSkillExpBridge.cs` เป็น stub พร้อม mock hook ก่อน · defer การ connect จริงไปที่ Sprint 7 หลัง FishingSystem พร้อม · อย่าบล็อก Skill EXP ระบบอื่น
- [ ] **LedgerSystem** มี public method `RecordExpense(amount, category, sourceId)` พร้อมใช้
- [ ] **NightMarketSystem.cs** มี event hook OnNightMarketStart / OnNightMarketEnd
- [ ] **TimeSystem** มี `IsNight()` method
- [ ] **BossEventSystem.cs** มี event hook OnBossEventEnd (ใช้ drop BossHeart)

---

*Dev Plan นี้อ้างอิง `Hero_System_Design_v1_7.md` — ถ้า Design เปลี่ยน ให้อัป DevPlan ด้วย*
