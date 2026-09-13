# 🏗️ Building Catalog — Data Spec (แผนเท่านั้น)
### Version 1.2 | อัปเดต: 2026-05-23
> **Single source of truth** สำหรับตาราง ID อาคาร · ร้าน · ราคา · **Dual Gate unlock**  
> **Hero / Skill / EXP ดันเจียน-ฟาร์ม-ตกปลา:** [`Hero_System_Design_v1_7.md`](../Hero_System_Design_/Hero_System_Design_v1_7.md)  
> **Merchant Level:** [`Merchant_Progression_Design_v1_1.md`](Merchant_Progression_Design_v1_1.md)  
> **ลำดางานรวม:** [`WORK_Master_Order_After_Hero_v1_0.md`](WORK_Master_Order_After_Hero_v1_0.md)

---

## สถานะ repo ณ วันที่จัดทำสเปก

| ไฟล์ runtime | สถานะ |
|-------------|--------|
| `Assets/Resources/Data/BuildingDB.json` | ✅ AM007–010 + ราคา · รอ **`unlockLevel` + `heroUnlockLevel`** (HS12/MP5) ตาม Hero v1.7 |
| `heroUnlockLevel` | **ยังไม่มีใน JSON** — รอ Hero HS12 |
| `Assets/Resources/Data/BuildingCityBuffData.json` | ✅ AM001–AM010 · caps P2 (happiness 40 · tourism 30 · speed 16 · CD 10) — `Building_P2_Integration_Checkpoints.md` |
| Synergy pairs | **10 คู่** ใน § Synergy ด้านล่าง · runtime `BuildingSynergyPairs.json` รอ Phase 4 (PF-1 ✅) |
| ร้าน Building Merchant | `NpcShopPanel` โชว์ทุกแถวที่ `npcBuyPrice > 0` (30 รายการ) · UT001–004 ไม่โผล่ (`npcBuyPrice: 0`) |

---

## ร้าน NPC — ช่องทางขาย (แผน)

| ช่องทาง | ข้อมูล | หมายเหตุ |
|---------|--------|----------|
| **Building Shop** (`NpcMerchantShopKind.BuildingShop`) | `BuildingDB.json` | ไม่ใช้ `ItemDB.npcShopId` · เงื่อนไขปัจจุบัน: `npcBuyPrice > 0` |
| เมล็ด / วัสดุ / ปศุสัตว์ / Noland | `ItemDB.json` + `npcShopId` | คนละร้าน |
| สาธารณูปโภค UT001–004 | MikChang + `UtilityBlueprintData` | **ห้าม** ใส่ Building Shop |

**แผนร้านอาคาร (ไม่บังคับใน data pass แรก):** คงพฤติกรรม “โชว์ทุกอาคารที่มีราคา” จนกว่ามิ้วจะขอ filter — ถ้าจะจำกัดภายหลัง ใช้ field `npcShopId: "BuildingShop"` (มีใน schema แล้ว แต่ UI ยังไม่กรอง)

---

## 💰 ออกแบบราคาซื้อ–ขาย สวนสนุก (AM001–AM010)

> ส่วนนี้เติมสิ่งที่แผนเดิมขาด: **กฎร้าน · เหตุผลราคา · ซื้อซ้ำเพื่อ cap · ROI · ข้อความใน UI**  
> ยังไม่ลงโค้ด — ใช้กับ P1 (`BuildingDB`) และ M2 Building Info / NpcShop แสดงผล

### กฎทั่วไป (ตรงกับ runtime ปัจจุบัน)

| กฎ | ค่า | หมายเหตุ |
|----|-----|----------|
| ราคาซื้อ | `npcBuyPrice` | จ่ายผ่าน `LedgerSystem` ตอน `BuildingSystem.TryBuyFromNpc` |
| ขายคืน | `sellBackPrice` = **50% ของราคาซื้อ** (ปัดเต็มทอง) | จาก inventory หรืออาคารที่วางแล้ว |
| ซื้อซ้ำ (stack) | **ราคาเต็มทุกหลัง** | ไม่มีส่วนลดหลังที่ 2 — สำคัญต่อ balance cap |
| ปลดล็อก | **Dual Gate:** Merchant Lv. ≥ `unlockLevel` **และ** Active Hero Lv. ≥ `heroUnlockLevel` | ดู Hero Design v1.7 · ไม่ซ่อนรายการในร้าน |
| OPEX | `opexGold` / `opexIntervalHours` (สวนสนุก = 1 ชม.) | หักเป็นรายจ่ายเมือง แยกจากรายได้ passive |
| รายได้ passive | `incomePerHour` | ไม่รวมมูลค่า buff (buff = city/hero layer) |

**สูตรช่วย balance (สำหรับมิ้วรีวิว):**

```
กำไรสุทธิ/ชม.  ≈ incomePerHour − opexGold        (เมื่อ opexIntervalHours = 1)
ชั่วโมงคืนทุน   ≈ npcBuyPrice ÷ กำไรสุทธิ/ชม.
ทุนถึง Cap      ≈ npcBuyPrice × จำนวนหลังสูงสุด (ก่อนขายคืน)
```

### บันไดราคา (Tier) — ทำไมเรียงแบบนี้

| Tier | Lv. | ID | แนวคิดราคา |
|------|-----|-----|------------|
| **T1 เข้าเกม** | 2 | AM001 | ถูกสุด (300G) — สอน stack ×4 · happiness |
| **T2 ขยาย** | 3–4 | AM004, AM002 | 600–800G — regen / ATK ก่อนบ้านผี |
| **T3 กลาง** | 5 | AM003, AM007 | 700–900G — crit + tourism (เทียบ SV/EC กลาง) |
| **T4 ขั้นสูง** | 6–7 | AM010, AM008, AM005 | 1,100–1,500G — speed/DEF ก่อน water park |
| **T5 ปลายเกม** | 8–10 | AM009, AM006 | 1,800–2,000G — ขนาดใหญ่ + buff สุดท้าย |

เทียบหมวดอื่นในร้านเดียวกัน: สวนสนุก **แพงกว่า EC/SV ชิ้นเล็ก** แต่ **ถูกกว่า RS002/RS003 มาก** — เน้นซื้อเพื่อ buff + รายได้ระดับกลาง ไม่ใช่ที่อยู่หรู

### ตารางราคา + เศรษฐกิจ (AM001–AM010)

| ID | ซื้อ (G) | ขายคืน (G) | สุทธิ/ชม. | คืนทุน ~(ชม.) | ทุนถึง Cap (G) | หลัง Cap |
|----|----------|------------|-----------|---------------|----------------|----------|
| AM001 | 300 | 150 | 72 | ~4.2 | **1,200** | ×4 |
| AM004 | 600 | 300 | 90 | ~6.7 | **1,200** | ×2 |
| AM002 | 800 | 400 | 135 | ~5.9 | **1,600** | ×2 |
| AM003 | 700 | 350 | 118 | ~5.9 | **2,100** | ×3 |
| AM007 | 900 | 450 | 102 | ~8.8 | **1,800** | ×2 |
| AM010 | 1,100 | 550 | 120 | ~9.2 | **2,200** | ×2 |
| AM005 | 1,200 | 600 | 225 | ~5.3 | **1,200** | ×1 |
| AM008 | 1,500 | 750 | 158 | ~9.5 | **3,000** | ×2 |
| AM009 | 1,800 | 900 | 190 | ~9.5 | **3,600** | ×2 |
| AM006 | 2,000 | 1,000 | 360 | ~5.6 | **2,000** | ×1 |

> AM007–010: คืนทุนช้ากว่าเล็กน้อยเพราะ buff (tourism/speed) **ไม่รวมใน incomePerHour** — ผู้เล่นจ่าย premium เพื่อ city buff ไม่ใช่แค่ passive gold

### ซื้อซ้ำเพื่อ Max Buff (ตัวอย่างให้มิ้วบาลานซ์)

| เป้าหมายผู้เล่น | ลงทุนซื้อ (G) | ขายคืนทั้งหมดได้ (G) | สูญเสียถ้าเลิก (G) |
|----------------|---------------|----------------------|-------------------|
| Happiness MAX (AM001×4) | 1,200 | 600 | 600 |
| ATK MAX (AM002×2) | 1,600 | 800 | 800 |
| Theme Park + Crit rare synergy | 2,000 + 2,100+ | ~50% | แผนทดลอง layout |

**หลักออกแบบ:** ถึง cap ต้อง **จ่ายหลายครั้งราคาเต็ม** — ไม่ให้ซื้อหลังเดียวจบเกม · ขายคืนได้ครึ่งหนึ่งลดความเสี่ยง

### ข้อความในร้าน / Building Info (M2 — แผน UI)

แต่ละแถวใน **Building Shop** และแท็บ `[รายได้]` ใน Building Info ควรแสดงอย่างน้อย:

```
ซื้อ: {npcBuyPrice} G
ขายคืน: {sellBackPrice} G (50%)
รายได้: +{incomePerHour} G/ชม.  |  OPEX: −{opexGold} G/ชม.
สุทธิ: ≈ {net}/ชม.  |  ปลดล็อก: Lv.{unlockLevel}
ซื้อซ้ำได้ — สูงสุด {capCopies} หลัง (Buff สูงสุด: {buffMax})
```

**กรณีเลเวลไม่ถึง (ร้าน):** ปุ่มซื้อเทา + ข้อความ `ต้องการ Lv.{unlockLevel}` (ไม่ลบรายการออกจากลิสต์)

**กรณีทองไม่พอ:** ใช้ข้อความ ledger เดิม + ไม่ต้อง hardcode ราคาใหม่

### ช่วงทองที่ควรมีโดยประมาณ (แนะนำ onboarding)

| Lv. | อาคารที่ปลด | ทองที่ควรมีสะสม (แนะนำ) | หมายเหตุ |
|-----|-------------|-------------------------|----------|
| 2 | AM001 | ≥ 500G | ซื้อ 1 หลัง + เผื่อ OPEX |
| 4 | AM002 | ≥ 2,000G | หรือ stack AM001 ก่อน |
| 5 | AM003, AM007 | ≥ 3,500G | เลือกสาย crit หรือ tourism |
| 7 | AM005 | ≥ 5,000G | ก่อน water park |
| 10 | AM006 | ≥ 8,000G | endgame สวนสนุก |

*(ตัวเลขแนะนำ — ปรับหลัง playtest จริง)*

### สิ่งที่ **ไม่** อยู่ใน data pass P1 (บันทึกไว้ก่อน)

| หัวข้อ | แผน |
|--------|-----|
| ส่วนลดร้าน / เทศกาล | Seasonal price rules แยก (ถ้ามี) — ไม่แตะ AM รอบแรก |
| ราคา Upgrade อาคาร | ใช้ `BuildingUpgradeTable.json` — สวนสนุกไม่มี upgrade chain |
| ราคา AM007 กลางคืน ×1.5 | คูณที่ **รายได้** ใน income bridge — ไม่เปลี่ยน `npcBuyPrice` |

---

## ปลดล็อกสวนสนุก — Dual Gate (อิง Hero v1.7)

```
ซื้อได้ ⟺ Merchant Level ≥ unlockLevel  AND  Active Hero Level ≥ heroUnlockLevel
```

| ID | ชื่อ (TH) | Grid | ราคา | ขายคืน | สุทธิ/ชม. | OPEX | **Merchant Lv.** | **Hero Lv.** | Cap | Buff (city data) |
|----|-----------|------|------|--------|----------|------|----------------|--------------|-----|------------------|
| AM001 | ม้าหมุน | 3×3 | 300 | 150 | 72 | 8 | 2 | 1 | ×4 | Happiness +20 |
| AM004 | Ferris Wheel | 3×3 | 600 | 300 | 90 | 10 | 3 | 1 | ×2 | Stamina +20 |
| AM002 | รถไฟเหาะ | 4×4 | 800 | 400 | 135 | 15 | 4 | 3 | ×2 | ATK +16% |
| AM003 | บ้านผีสิง | 3×3 | 700 | 350 | 118 | 12 | 5 | 5 | ×3 | Crit +15% |
| AM007 | โรงละคร | 4×4 | 900 | 450 | 102 | 18 | 5 | 5 | ×2 | ดู P2 buff |
| AM008 | สนามกีฬา | 5×5 | 1,500 | 750 | 158 | 22 | 6 | 7 | ×2 | DEF +20% |
| AM010 | อาเขตเกม | 4×4 | 1,100 | 550 | 120 | 20 | 6 | 7 | ×2 | ดู P2 buff |
| AM005 | Water Park | 5×5 | 1,200 | 600 | 225 | 25 | 7 | 9 | ×1 | Triple buff |
| AM009 | สวนสัตว์ | 6×6 | 1,800 | 900 | 190 | 30 | 8 | 12 | ×2 | Happiness +20 |
| AM006 | Theme Park | 6×6 | 2,000 | 1,000 | 360 | 40 | 10 | 15 | ×1 | ALL +10% |

> คอลัมน์ Buff ด้านล่าง = แผน `BuildingCityBuffData` — Hero Design อาจอธิบายบัฟ gameplay ต่างกัน (เช่น Move Speed) → **sync กับมิ้วก่อน P2**

---

## ตารางสวนสนุก — รายละเอียด buff (อ้างอิง data เดิม)

คอลัมน์ **Merchant / Hero Lv.** ดูตาราง Dual Gate ด้านบน  
คอลัมน์ **perCopy** = `BuildingCityBuffData.json` (อาจปรับหลัง sync กับ Hero)

| ID | Cap หลัง | Buff MAX | perCopy |
|----|----------|----------|---------|
| AM001 | ×4 | Happiness +20 | +5 Happy |
| AM002 | ×2 | ATK +16% | +8% ATK |
| AM003 | ×3 | Crit +15% | +5% Crit |
| AM004 | ×2 | Stamina Regen +20 | +10 flat |
| AM005 | ×1 | Triple | ATK/DEF/STA |
| AM006 | ×1 | ALL Stats +10% | allStats +10% |
| AM007 | ×2 | Tourism +30% | +15% Tourism |
| AM008 | ×2 | DEF +20% | +10% DEF |
| AM009 | ×2 | Happiness +20 | +10 Happy |
| AM010 | ×2 | Speed +16%, CD −10% | +8% Speed, −5% CD |

**รายละเอียดเสริม (UI / polish เท่านั้น — ไม่บังคับใน JSON รอบแรก):**

- **AM007:** รายได้กลางคืน (18:00–23:00) ×1.5 — implement ทีหลังใน building rules / income bridge  
- **AM009:** Family visitor ×1.3 — tourism/economy hook ทีหลัง  
- **AM010:** เปิด 24 ชม. · cooldown ลดสะสมถึง −10% ที่ 2 หลัง  

**Sentiment (แนะนำเมื่อเพิ่มแถว):** AM007=28 · AM008=26 · AM009=35 · AM010=24  

---

## ตารางอาคารอื่นใน Building Shop (สรุป ID)

| หมวด | ID | หมายเหตุ |
|------|-----|----------|
| Residential | RS001, RS002, RS003 | |
| Economic | EC001, EC002, EC003 | |
| Service | SV001–SV004 | |
| Recovery | SE001, SE002, SE003 | |
| Production | PR001, PR002, PR003 | |
| R&D | RD001, RD002, RD003 | ราคาสูง — ยังอยู่ในร้านตามกฎ `npcBuyPrice > 0` |
| Waste / Eco | WT001, WT002, WT003 | |
| Farm / Livestock | FP001, AF001 | มี `npcShopId: BuildingShop` ใน DB แล้ว (UI ยังไม่กรอง) |
| Utility blueprint | UT001–UT004 | **ไม่ขาย** ที่ Building Shop |

---

## `BuildingCityBuffData` — caps เป้าหมาย (หลัง data pass)

| Cap key | ค่าเดิมใน repo | **เป้าหมายสเปก** | เหตุผล |
|---------|---------------|------------------|--------|
| `atkPercent` | 25 | 25 | ไม่เปลี่ยน |
| `defPercent` | 20 | 20 | AM008 ×2 = 20 |
| `critPercent` | 15 | 15 | ไม่เปลี่ยน |
| `staminaRegenFlat` | 30 | 30 | ไม่เปลี่ยน |
| `happinessFlat` | **20** | **40** | AM001 (4×5) + AM009 (2×10) สามารถเต็มได้โดยไม่ชน cap เร็วเกิน |
| `allStatsPercent` | 10 | 10 | AM006 |
| `tourismPercent` *(ใหม่)* | — | **30** | AM007 ×2 |
| `speedPercent` *(ใหม่)* | — | **16** | AM010 ×2 |
| `cooldownReducePercent` *(ใหม่)* | — | **10** | AM010 ×2 (−5% ต่อหลัง) |

**แถว `perBuilding` ที่ต้องเพิ่ม (รอบ data + โค้ด):**

```json
{ "buildingId": "AM007", "tourismPercentPerCopy": 15 },
{ "buildingId": "AM008", "defPercentPerCopy": 10 },
{ "buildingId": "AM009", "happinessPerCopy": 10 },
{ "buildingId": "AM010", "speedPercentPerCopy": 8, "cooldownReducePercentPerCopy": 5 }
```

> ⚠️ Field ใหม่ต้องเพิ่มใน `AmusementBuffRowJson` + `CityBuffManager` ใน **รอบ implement โค้ด** — สเปกนี้บันทึกเป้าหมายไว้ก่อน

**MP5 / HS12:** เพิ่ม `heroUnlockLevel` + ค่า `unlockLevel` ตามตาราง Dual Gate (ตอนนี้ repo อาจยังไม่ตรง)

---

## Synergy 10 คู่ (เป้าหมาย M3-T2)

ระยะ: **Manhattan 5 tiles** · จุดอ้างอิง = **center tile** ของแต่ละอาคาร (DevPlan Rev3)

| # | อาคาร A | อาคาร B | โบนัส | ชื่อ Synergy |
|---|---------|---------|--------|--------------|
| 1 | **RS001 หรือ RS002 หรือ RS003** | **SV003** | Residents ใช้จ่าย +20% | ย่านอยู่อาศัยอบอุ่น |
| 2 | AM002 | SV002 | รายได้ทั้งคู่ +25% | วันหยุดสมบูรณ์แบบ |
| 3 | AM001 | EC001 | Happiness +5 & Trade +10% | ตลาดนัดสวนสนุก |
| 4 | PR002 | WT002 | Carbon Offset −15 | อุตสาหกรรมสะอาด |
| 5 | PR003 | SE003 | Crystal ผลิต +30% | วิทยาศาสตร์เพื่อสุขภาพ |
| 6 | AM005 | SV004 | Tourism Bonus ×2 | รีสอร์ทเมืองแฟนตาซี |
| 7 | AM004 | SE001 | Stamina Regen +10 (stack) | ผ่อนคลายริมทะเลสาบ |
| 8 | EC003 | EC002 | Passive Income เมือง +20% | ย่านการเงินกลางเมือง |
| 9 | AM003 | AM006 | Crit +3% **(ทะลุ cap ปกติ)** | สวนสนุกแห่งความกล้า |
| 10 | WT003 | AM004 | Happiness +3 & Carbon −10 | สวนสาธารณะกลางเมือง |

> DevPlan เดิมเขียน “RS + SV003” — ใช้สเปกนี้แทน: **any Residential RS00x + SV003**

**ที่เก็บข้อมูล (แผน):** `Assets/Resources/Data/BuildingSynergyPairs.json` (Phase 4 · P4-A) — PF-2 ยืนยัน Building ID ครบใน `BuildingDB.json`

---

## ลำดับงาน data (ยังไม่ทำ — คุยก่อนลงมือ)

```
Hero HS1–HS13     ระบบฮีโร่ (Hero_DevPlan v1.4)           ← ก่อนหรือหลัง Merchant ตามมิ้ว
Merchant MP0b–MP5 เลเวลพ่อค้า (ไม่มี dungeon/farm EXP)
HS12 + MP5        unlockLevel + heroUnlockLevel (Dual Gate)
P2   BuildingCityBuffData AM007–010          ✅ OFFICIAL CLOSE (2026-05-20)
P3   โค้ด buff AM001–006 (aggregate)       ✅ ร่วมกับ P2
P4   BuildingSynergyPairs + BuildingSynergySystem (M3-T2)   ← ถัดไป
UI Polish M1+     หลัง [0]–[3] จบ           ← ถัดไป
```

---

## ความสอดคล้องระหว่างไฟล์แผน (scope นี้)

| หัวข้อ | Design v1.2 | DevPlan v1.2 | MASTER Rev3 | สเปกนี้ |
|--------|-------------|--------------|-------------|---------|
| AM001–010 ตัวเลข | dialog cap ตรงตาราง | ลิงก์สเปก · P0–P4 | ลิงก์สเปก | แหล่งอ้างอิงหลัก |
| Synergy #1 | — | RS001–003 + SV003 | Manhattan ≤5 | ตาราง § Synergy |
| ระยะ Synergy | — | center Manhattan ≤5 | center Manhattan ≤5 | ตรงกัน |
| Cap buff | dialog AM007–010 | ลิงก์สเปก | BuildingCityBuffData | caps + perCopy |
| Stack-cap hook | — | CityBuffManager / BuildingSystem | BuildingCityBuffData | P3 ในลำดับงาน |
| ร้านอาคาร | — | P1 → npcBuyPrice>0 | — | § ร้าน NPC |
| Dual Gate AM | Hero v1.7 | HS12 | — | § Dual Gate |
| ราคาซื้อ–ขาย / ROI | M2 / ร้าน | M2-T1 | — | § 💰 |
| Hero/Farm/Fish EXP | Hero v1.7 | HS8/HS8b | — | ไม่ใช่ Merchant |

**รอ implement:** P4 Synergy pairs · AM007 night income ×1.5 · AM009 family visitor (ไม่บล็อก P2 close)

---

## ความสอดคล้องกับ Milestone UI Polish

| Milestone | ใช้สเปกนี้ตรงไหน |
|-----------|------------------|
| M2-T1 Building Info Panel | ชื่อ / รายได้ / OPEX / buff text จากตาราง AM + อาคารอื่น |
| M3-T1 Buff Stack Cap Dialogue | Cap หลัง + MAX ตามคอลัมน์ AM · dialog มีใน Design v1.1 §3 |
| M3-T2 Synergy | ตาราง 10 คู่ด้านบน |
| M3-T3 Synergy Tab | ชื่อ synergy + id คู่ |
| ร้าน NPC | หลัง P1 — AM007–010 โผล่ Building Shop อัตโนมัติ |

---

*Archive อ้างอิงรายละเอียด panel แต่ละอาคาร: `Doc/Documentation/UI_Feedback_Polish_Design_v2_2.md` §11, §15*
