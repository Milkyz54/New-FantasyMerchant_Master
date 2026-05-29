# ⚔️ Hero System — ตัวละครฮีโร่ + EXP + การสลับตัว (Design)
### Version 1.7 | อัปเดต: 2026-05-23
> **อ้างอิงระบบพ่อค้า:** [`Merchant_Progression_Design_v1_1.md`](../Ui%20polish%20and%20onboarding%20design/Merchant_Progression_Design_v1_1.md)  
> **Dev Plan ระบบนี้:** `Hero_System_DevPlan_v1_4.md`  
> **ทำหลัง Merchant Progression MP5 จบแล้ว**

**Changelog v1.7:**
- **[ใหม่]** ตาราง **Food Item HP & Stamina Recovery** — ใช้ ID และค่าจาก `GameData_FarmAndCraft.md` ครบทุก item (FD001–FD008, FD-HP01–03, FD-ST01–02)
- **[แก้]** ตาราง Gacha Weight — เพิ่มคอลัมน์ "จำนวนตัว" ชัดเจน ไม่คลุมเครือ
- **[แก้]** Sign-off table — เพิ่ม instruction การใช้งาน
- **[ใหม่]** Zincrae Note Prop — spec พื้นที่แสดงผลเมื่อ Zincrae ไม่มา

**Changelog v1.6:**
- **[ใหม่]** ระบบ **Skill** แยกต่างหาก — Farming Skill (Lv.1–20) · Fishing Skill (Lv.1–20)
- **[ใหม่]** **เลเวลฮีโร่เพิ่มจากตีมอนสเตอร์เท่านั้น** — ตัดฟาร์มออกจาก Hero EXP
- **[ใหม่]** ปลูก/เก็บผัก → EXP **Farming Skill** (ไม่ใช่ Hero EXP อีกต่อไป)
- **[ใหม่]** ตกปลา → EXP **Fishing Skill** (Lv.1–20)
- **[ใหม่]** **Max Stamina per Level** — เริ่ม 100 · เพิ่ม +5 ต่อ Lv (Lv.20 = 195)
- **[ใหม่]** **HeroDetailPanel** — ปุ่ม [📋 ดูรายละเอียดตัวละคร] ใน Inventory Panel · แสดง Level + Skill bars สี
- **[แก้]** BossHeart drop rate: **30% ต่อ Event** · ดรอป **1 ชิ้น** (สุ่มดรอป)
- **[แก้]** Gacha weight JSON: Warrior = **25** · Archer = **25** · Mage = **15** · Paladin = **15**
- **[ลบ]** Farm EXP → Hero EXP (ย้ายไป Farming Skill ทั้งหมด)
- **[ลบ]** ข้อมูล EXP ฟาร์มซ้ำใน HeroProgressionData.json

**Changelog v1.5:**
- **[ใหม่]** section **Economy & Dashboard Integration** — Gold sink table · resource sink · LedgerSystem hook pattern · Dashboard auto-receive

**Changelog v1.4:**
- **[ใหม่]** ระบบ **Durability Repair** — กู้คืนความทนทานอาวุธ/อุปกรณ์ที่ NPC คราฟ
- **[ใหม่]** ปุ่ม **[กู้คืนความทนทาน]** ใน NpcCraftPanel — ใช้ Gold + Iron Ore + Stone Ore
- **[ใหม่]** Night Market Zone spec — พื้นที่สีม่วงกว้าง · Zincrae สุ่ม spawn point ใน zone
- **[แก้]** ลบ section BossHeart/Zincrae ซ้ำ (ชุดเก่า v40–60% ที่ไม่มีเงื่อนไข Friendship)

**Changelog v1.3:**
- **[ใหม่]** ระบบ **Zincrae Friendship** — ต้องตีสนิทจนหัวใจเต็ม (10 ❤️) ก่อนจึงใช้ BossHeart ได้
- **[ใหม่]** Zincrae spawn chance: **30% ต่อคืน Night Market**

**Changelog v1.2:**
- Swap Cooldown ยืนยัน **10 นาที real-time**
- BossHeart ดรอปจาก **Event บอสบุกเมืองเท่านั้น**
- NPC พิเศษ **Zincrae** — ปรากฏเฉพาะช่วง Night Market
- ตาราง EXP ใหม่ — เลเวลสูงสุด **20**

---

## ภาพรวมระบบ (สรุป)

| หัวข้อ | รายละเอียด |
|--------|------------|
| ผู้เล่นเล่นกี่ตัว | **1 ตัว** ในเวลาเดียวกัน |
| สลับฮีโร่ได้ไหม | ✅ ได้ — คูลดาวน์ **10 นาที real-time** หลังสลับแต่ละครั้ง |
| ฮีโร่ต่อสู้พร้อมกัน | ❌ ไม่มี |
| ฮีโร่เริ่มต้น | **Merchant (พ่อค้า)** — ฟรี ตัวเดียว |
| ปลดล็อกฮีโร่ตัวอื่น | สุ่มด้วย **BossHeart** ที่ **NPC Zincrae** เท่านั้น |
| เงื่อนไขก่อนใช้ BossHeart | ต้องตีสนิท Zincrae จนหัวใจเต็ม **10 ❤️** ก่อน |
| วิธีเพิ่ม Friendship | ยื่น **เห็ด** ให้ Zincrae — เพิ่ม ❤️ ตามชนิดเห็ด |
| BossHeart ได้มาจาก | **Event บอสบุกเมือง** เท่านั้น · drop rate **30%** · **1 ชิ้น/ครั้ง** |
| Hero EXP มาจาก | **ฆ่ามอนสเตอร์เท่านั้น** |
| Farming Skill EXP มาจาก | ปลูก / เก็บเกี่ยวผัก |
| Fishing Skill EXP มาจาก | ตกปลา |
| Max Stamina | **100 ที่ Lv.1** · เพิ่ม **+5 ต่อ Level** (Lv.20 = 195) |
| เลเวลสูงสุด (ทุกประเภท) | **Lv.20** (Hero · Farming Skill · Fishing Skill) |
| เลเวลฮีโร่ vs เลเวลพ่อค้า | แยกกันสมบูรณ์ |

---

## คำนิยาม

| คำ | ความหมาย |
|----|----------|
| **Active Hero** | ฮีโร่ที่ผู้เล่นกำลังควบคุมอยู่ |
| **Standby Hero** | ฮีโร่ที่ปลดล็อกแล้วแต่ไม่ได้เล่น — ฟื้น Stamina ช้าลง |
| **Locked Hero** | ฮีโร่ที่ยังไม่ได้สุ่มปลดล็อก — แสดงใน Panel พร้อมป้าย [Unlock] |
| **BossHeart** | ดรอปจาก Event บอสบุกเมือง (30% · 1 ชิ้น) — ใช้สุ่มรับฮีโร่ที่ Zincrae |
| **Zincrae** | NPC พิเศษ — ปรากฏช่วง Night Market · ไม่มาทุกวัน · สุ่ม 30% ต่อคืน |
| **Zincrae Friendship** | ค่าความสัมพันธ์กับ Zincrae — 0–10 ❤️ · เต็ม 10 ❤️ จึงใช้ BossHeart ได้ |
| **Hero EXP** | EXP สะสมของฮีโร่แต่ละตัว (ไม่แชร์กัน) — ได้จากฆ่ามอนสเตอร์เท่านั้น |
| **Farming Skill EXP** | EXP ของสกิลทำฟาร์ม — ได้จากปลูก/เก็บเกี่ยวผัก (แยกจาก Hero EXP) |
| **Fishing Skill EXP** | EXP ของสกิลตกปลา — ได้จากตกปลา (แยกจาก Hero EXP) |
| **Swap Cooldown** | 10 นาที real-time หลังสลับแต่ละครั้ง |
| **Merchant Level** | เลเวลพ่อค้า — ใช้ปลดล็อกอาคาร (ระบบแยก) |
| **Hero Inventory** | กระเป๋าของฮีโร่แต่ละตัว (ไม่แชร์ข้ามตัว) |
| **Wardrobe** | ตู้เสื้อผ้าในบ้าน — คลังรวม Equipment ของทุกฮีโร่ |

---

## รายชื่อฮีโร่ทั้งหมด (7 ตัว)

| # | Hero ID | ชื่อ | Role | Grade | วิธีปลดล็อก |
|---|---------|------|------|-------|------------|
| 0 | HR000 | Merchant (พ่อค้า) | Support/Utility | Common | **เริ่มต้น ฟรี** |
| 1 | HR001 | Warrior | Tank | Common | สุ่มที่ Zincrae ด้วย BossHeart |
| 2 | HR002 | Archer | DPS | Common | สุ่มที่ Zincrae ด้วย BossHeart |
| 3 | HR003 | Mage | Burst | Rare | สุ่มที่ Zincrae ด้วย BossHeart |
| 4 | HR004 | Paladin | Tank/Support | Rare | สุ่มที่ Zincrae ด้วย BossHeart |
| 5 | HR005 | Assassin | DPS | Epic | สุ่มที่ Zincrae ด้วย BossHeart |
| 6 | HR006 | Dragon Knight | Hybrid | Legendary | สุ่มที่ Zincrae ด้วย BossHeart |

---

## สถิติฐานฮีโร่

| Hero ID | ชื่อ | Base HP | Base ATK | Skill | ATK Scaling | หมายเหตุ |
|---------|------|---------|----------|-------|-------------|----------|
| HR000 | Merchant | 90 | 8 | ลด cost ร้าน 5% | +8%/lv | starter · utility |
| HR001 | Warrior | 120 | 10 | ลดดาเมจ 10% | +10%/lv | ดันลึก เสถียร |
| HR002 | Archer | 80 | 15 | โจมตีเร็ว | +12%/lv | ฟาร์มไว |
| HR003 | Mage | 70 | 25 | ดาเมจเวทแรง | +15%/lv | resource เยอะ |
| HR004 | Paladin | 140 | 12 | Heal 5% | +10%/lv | เหมาะ boss |
| HR005 | Assassin | 90 | 30 | Crit 25% | +18%/lv | เสี่ยงสูง |
| HR006 | Dragon Knight | 180 | 35 | Burn + Lifesteal | +20%/lv | เลทเกม |

**สูตร ATK ตามเลเวล:** `ATK(lv) = BaseATK × (1 + Scaling × (lv - 1))`

---

## ตารางเลเวลฮีโร่ (EXP สะสม) — Lv.1–20

> ⚔️ **Hero EXP มาจากการฆ่ามอนสเตอร์เท่านั้น** — ฟาร์มและตกปลาไม่นับ Hero EXP

เป้าหมาย: Lv.20 ใช้เวลา **30–50 ชม. game**

| Lv. | EXP สะสม | Δ EXP | หมายเหตุ |
|-----|----------|-------|----------|
| 1 | 0 | — | เริ่มต้น |
| 2 | 150 | 150 | |
| 3 | 350 | 200 | |
| 4 | 650 | 300 | |
| 5 | 1,050 | 400 | milestone แรก |
| 6 | 1,550 | 500 | |
| 7 | 2,200 | 650 | |
| 8 | 3,000 | 800 | |
| 9 | 4,000 | 1,000 | |
| 10 | 5,200 | 1,200 | milestone กลาง |
| 11 | 6,700 | 1,500 | |
| 12 | 8,500 | 1,800 | |
| 13 | 10,600 | 2,100 | |
| 14 | 13,000 | 2,400 | |
| 15 | 15,800 | 2,800 | milestone สูง |
| 16 | 19,000 | 3,200 | |
| 17 | 22,600 | 3,600 | |
| 18 | 26,700 | 4,100 | |
| 19 | 31,300 | 4,600 | |
| 20 | 36,500 | 5,200 | MAX LEVEL |

**ประมาณการ EXP Hero ต่อวัน game (จากดันเจียนอย่างเดียว):**

| กิจกรรม | EXP/วัน (ประมาณ) |
|---------|----------------|
| ดันเจียน F1–3 เต็ม floor | ~300–500 |
| โบนัสกลางคืน ×1.1 | +30–50 |
| รวมสม่ำเสมอ | ~330–550/วัน |

> Lv.20 ต้องสะสม 36,500 EXP ≈ 70–110 วัน game (ถ้าเล่นทุกวัน)  
> ปรับได้ใน `HeroProgressionData.json`

---

## แหล่ง EXP ฮีโร่ (ตีมอนสเตอร์เท่านั้น)

### ดันเจียน (Active Hero เท่านั้น)

| Monster ID | ชื่อ | EXP / kill |
|------------|------|------------|
| MS001 | Slime | 4 |
| MS002 | Goblin | 6 |
| MS003 | Wolf | 9 |
| MS004 | Skeleton | 12 |
| MS005 | Orc | 16 |
| MS006 | Elemental | 20 |
| MS007 | Phantom | 35 |

| โบนัส | EXP |
|-------|-----|
| เคลียร์ floor | +25 + (floor × 5) |
| กลางคืน | ×1.1 ต่อ kill |

> ❌ การปลูก/เก็บเกี่ยวผัก และตกปลา **ไม่ให้ Hero EXP** — ดู **ระบบ Skill** ด้านล่าง

---

## ระบบ Skill (สกิลอาชีพ)

Hero แต่ละตัวมีสกิลอาชีพ **แยกจากเลเวลฮีโร่** — พัฒนาได้โดยทำกิจกรรมที่เกี่ยวข้อง

| สกิล | แหล่ง EXP | เลเวลสูงสุด | ไม่นับรวมกับ |
|------|----------|------------|-------------|
| 🌾 **Farming Skill** | ปลูก / เก็บเกี่ยวผัก | Lv.20 | Hero EXP |
| 🎣 **Fishing Skill** | ตกปลา | Lv.20 | Hero EXP |

> Skill EXP ผูกกับ Active Hero — Standby Hero ไม่ได้ Skill EXP

---

### 🌾 Farming Skill

#### ตารางเลเวล Farming Skill (EXP สะสม) — Lv.1–20

| Lv. | EXP สะสม | Δ EXP | หมายเหตุ |
|-----|----------|-------|----------|
| 1 | 0 | — | เริ่มต้น |
| 2 | 100 | 100 | |
| 3 | 250 | 150 | |
| 4 | 450 | 200 | |
| 5 | 700 | 250 | **milestone** — โอกาสผลผลิตพิเศษ +5% |
| 6 | 1,000 | 300 | |
| 7 | 1,400 | 400 | |
| 8 | 1,900 | 500 | |
| 9 | 2,500 | 600 | |
| 10 | 3,200 | 700 | **milestone** — เวลาเติบโตพืชทุกชนิด -10% |
| 11 | 4,100 | 900 | |
| 12 | 5,100 | 1,000 | |
| 13 | 6,300 | 1,200 | |
| 14 | 7,700 | 1,400 | |
| 15 | 9,400 | 1,700 | **milestone** — Farming Skill EXP +15% |
| 16 | 11,400 | 2,000 | |
| 17 | 13,700 | 2,300 | |
| 18 | 16,300 | 2,600 | |
| 19 | 19,200 | 2,900 | |
| 20 | 22,500 | 3,300 | **MAX** — Golden Harvest (เก็บผักได้ 2 เท่า) |

#### แหล่ง Farming Skill EXP

| Action | กลุ่มพืช | Farming Skill EXP |
|--------|----------|-------------------|
| ปลูก | เร็ว (1 วัน) | 3 |
| ปลูก | กลาง (2 วัน) | 5 |
| ปลูก | ช้า (3–4 วัน) | 7 |
| ปลูก | ช้ามาก (6–8 วัน) | 10 |
| เก็บเกี่ยว | เร็ว | 8 |
| เก็บเกี่ยว | กลาง | 14 |
| เก็บเกี่ยว | ช้า | 20 |
| เก็บเกี่ยว | ช้ามาก | 28 |
| เก็บเกี่ยว | MagicFruit | 40 |

**ประมาณการ Farming Skill EXP ต่อวัน (6 แปลง สม่ำเสมอ):** ~132 EXP/วัน  
> Farming Skill Lv.20 ต้องสะสม 22,500 EXP ≈ 170 วัน game (ถ้าฟาร์มทุกวัน)

#### Farming Skill Milestone Bonus

| Lv | Bonus |
|----|-------|
| 5 | โอกาสเก็บผลผลิตพิเศษ (double crop) +5% |
| 10 | เวลาเติบโตของพืชทุกชนิด -10% |
| 15 | Farming Skill EXP ที่ได้รับ +15% |
| 20 | **Golden Harvest** — ปริมาณผักที่เก็บได้ ×2 (passive ถาวร) |

---

### 🎣 Fishing Skill

#### ตารางเลเวล Fishing Skill (EXP สะสม) — Lv.1–20

| Lv. | EXP สะสม | Δ EXP | หมายเหตุ |
|-----|----------|-------|----------|
| 1 | 0 | — | เริ่มต้น |
| 2 | 120 | 120 | |
| 3 | 280 | 160 | |
| 4 | 500 | 220 | |
| 5 | 800 | 300 | **milestone** — โอกาสจับปลาหายาก +5% |
| 6 | 1,150 | 350 | |
| 7 | 1,600 | 450 | |
| 8 | 2,150 | 550 | |
| 9 | 2,800 | 650 | |
| 10 | 3,600 | 800 | **milestone** — เวลาตกปลา -15% |
| 11 | 4,600 | 1,000 | |
| 12 | 5,800 | 1,200 | |
| 13 | 7,200 | 1,400 | |
| 14 | 8,800 | 1,600 | |
| 15 | 10,700 | 1,900 | **milestone** — Fishing Skill EXP +15% |
| 16 | 12,900 | 2,200 | |
| 17 | 15,400 | 2,500 | |
| 18 | 18,200 | 2,800 | |
| 19 | 21,400 | 3,200 | |
| 20 | 25,000 | 3,600 | **MAX** — โอกาสจับปลา Special/Legendary +10% |

#### แหล่ง Fishing Skill EXP

| ชนิดปลา | Fishing Skill EXP/ตัว |
|---------|----------------------|
| Common Fish | 5 |
| Uncommon Fish | 10 |
| Rare Fish | 20 |
| Special Fish | 35 |
| Legendary Fish | 60 |

**ประมาณการ Fishing Skill EXP ต่อวัน:** ~100–200 EXP/วัน (ขึ้นกับชนิดปลา)  
> Fishing Skill Lv.20 ต้องสะสม 25,000 EXP ≈ 125–250 วัน game

#### Fishing Skill Milestone Bonus

| Lv | Bonus |
|----|-------|
| 5 | โอกาสจับปลา Uncommon/Rare +5% |
| 10 | เวลาตกปลา (mini-game timer) -15% |
| 15 | Fishing Skill EXP ที่ได้รับ +15% |
| 20 | โอกาสจับปลา Special/Legendary +10% (passive ถาวร) |

---

## BossHeart และ NPC Zincrae

### BossHeart

| รายละเอียด | ค่า |
|------------|-----|
| ที่มา | **Event บอสบุกเมืองเท่านั้น** |
| Drop Rate | **30% ต่อ Event** (สุ่มดรอป — ไม่ดรอปทุกครั้ง) |
| จำนวนที่ดรอป | **1 ชิ้น ต่อครั้ง** |
| ใช้ที่ไหน | **NPC Zincrae** (ไม่ใช้ที่อื่น) |
| เงื่อนไขใช้ได้ | **Zincrae Friendship = 10 ❤️** (เต็ม) เท่านั้น |
| ผล | สุ่มรับฮีโร่ที่ยังไม่ปลดล็อก 1 ตัว |
| ถ้าปลดครบแล้ว | แจ้ง "ได้ฮีโร่ครบทุกตัวแล้ว" · BossHeart ไม่หาย |

### NPC Zincrae

| รายละเอียด | ค่า |
|------------|-----|
| ชื่อ | **Zincrae** |
| ปรากฏเมื่อ | ช่วง **Night Market** เท่านั้น |
| ความถี่ | **ไม่มาทุกวัน** — สุ่ม **30%** ต่อคืน Night Market |
| หายไปเมื่อ | Night Market จบ / เช้าขึ้น |
| หน้าที่ | รับเห็ด → เพิ่ม Friendship · รับ BossHeart (เมื่อ ❤️ เต็ม) → สุ่มฮีโร่ + gacha reveal |
| ตำแหน่ง | บริเวณ Night Market zone (สุ่ม spawn point ใน zone) |

### Night Market Zone — Spec

| รายละเอียด | ค่า |
|------------|-----|
| แสดงผล | พื้นที่สีม่วงบนแผนที่ |
| ขนาดโซน | **กว้าง** — มี spawn points หลายจุดกระจายทั่วพื้นที่ |
| Spawn Points | กำหนดด้วย tag `"NightMarketZone"` · ไม่น้อยกว่า **5 จุด** |
| Zincrae Spawn | สุ่มเลือก 1 จุดจาก tag `"NightMarketZone"` ทุกคืนที่ roll ผ่าน (30%) |

---

### ระบบ Zincrae Friendship

#### กลไกหลัก

- Friendship ใช้ระบบ **หัวใจ (❤️)** 0–10 ดวง (global ต่อ save file · ไม่รีเซตข้ามวัน)
- **เพิ่ม ❤️** ได้โดยยื่นเห็ดให้ Zincrae ในคืนที่เธอ spawn เท่านั้น
- ยื่นเห็ดได้ **1 ครั้งต่อการพบกัน 1 ครั้ง**
- เมื่อ ❤️ = 10 → ปลด flag `zincraeFriendshipFull = true` → ใช้ BossHeart ได้ตลอดไป (ไม่รีเซต)

#### ตารางเห็ดและ Friendship ที่ได้รับ

| เห็ด | ❤️ ที่ได้ | หมายเหตุ |
|------|----------|----------|
| Common Mushroom | +1 | เห็ดธรรมดาทั่วไป |
| Forest Mushroom | +2 | เห็ดจากป่า |
| Glowing Mushroom | +3 | เห็ดหายากกลางคืน |
| Golden Mushroom | +5 | เห็ดหายากมาก · เพิ่มเยอะสุด |
| Poisonous Mushroom | 0 (ปฏิเสธ) | Zincrae รู้จักเห็ดพิษ — ไม่รับ |

> เห็ดที่ไม่ใช่เห็ด (ผัก ผลไม้ อาหารอื่น) → Zincrae ปฏิเสธ · ให้ dialog พิเศษ  
> Friendship ไม่ลดลงไม่ว่ากรณีใด (one-way progression)

#### เส้นทาง Friendship

| ❤️ | สถานะ | หมายเหตุ |
|----|-------|----------|
| 0 | แปลกหน้า | ยังไม่รู้จักกัน |
| 1–3 | รู้จักหน้า | Zincrae เริ่มจำหน้าได้ |
| 4–6 | เพื่อน | Zincrae พูดคุยเปิดใจมากขึ้น |
| 7–9 | เพื่อนสนิท | Zincrae เริ่มใบ้เรื่อง BossHeart |
| 10 | ไว้วางใจเต็มที่ | **ใช้ BossHeart ได้แล้ว** |

---

### Gacha Weight (สุ่มที่ Zincrae)

| Grade | น้ำหนัก (รวม Grade) | จำนวนตัว | น้ำหนักต่อตัว | ฮีโร่ |
|-------|---------------------|----------|---------------|-------|
| Common | 50 | 2 | 25 ต่อตัว | Warrior, Archer |
| Rare | 30 | 2 | 15 ต่อตัว | Mage, Paladin |
| Epic | 15 | 1 | 15 (ตัวเดียว) | Assassin |
| Legendary | 5 | 1 | 5 (ตัวเดียว) | Dragon Knight |

> รวมน้ำหนักทั้งหมด (HR001–HR006) = 25+25+15+15+15+5 = **100** ✓  
> Common:Rare:Epic:Legendary = 50:30:15:5 ✓  
> ถ้า grade ใดปลดล็อกครบแล้ว → น้ำหนักกระจายไป grade ที่เหลือตามสัดส่วน  
> ปรับได้ใน `HeroRosterData.json` field `gacha_weight`

---

### Zincrae Dialog (ฉบับเต็ม)

#### 🌙 ทักทายแรก (Friendship = 0, ยังไม่เคยคุย)

> *"...ใครกัน? ฉันไม่ค่อยชอบให้คนแปลกหน้ามาตรงนี้นะ"*  
> *"แต่ถ้าแกไม่ได้มาก่อกวน... ก็อยู่ได้"*

#### 🌙 ทักทายทั่วไป (Friendship 0 · ครั้งต่อๆ ไปก่อนยื่นเห็ด)

> *"คืนนี้อากาศดี... ฉันมักจะมาตรงนี้เพื่อฟังเสียงตลาด"*

#### 🍄 เมื่อยื่นเห็ดให้ครั้งแรก (Friendship 0 → 1)

> *"เห็ด...? แกเอามาให้ฉันเหรอ"*  
> *(หยุดคิด)*  
> *"...ก็ได้ ขอบใจนะ ฉันชอบเห็ดอยู่แล้ว"*  
> **[❤️ +1]**

#### 🍄 ยื่นเห็ดธรรมดา (Common/Forest Mushroom · Friendship ใดก็ได้)

> *"อ้อ เห็ดอีกแล้ว ขอบใจ ฉันไม่เคยเบื่อเห็ดหรอก"*  
> **[❤️ +1 หรือ +2 ตามชนิด]**

#### 🍄 ยื่น Glowing Mushroom

> *"โอ้ เห็ดเรืองแสง...! หาได้ยากมากเลยนะ"*  
> *"แกต้องออกหาตอนกลางคืนเพื่อฉันเหรอ"*  
> *(เงียบครู่หนึ่ง · ยิ้มเล็กน้อย)*  
> *"...ขอบใจจริงๆ"*  
> **[❤️ +3]**

#### 🍄 ยื่น Golden Mushroom

> *(ตาโต)*  
> *"นี่... Golden Mushroom จริงๆ เหรอ?!"*  
> *"ฉันหาเห็ดพวกนี้มาหลายปีแล้ว แกหาได้ที่ไหน"*  
> *"ไม่ต้องตอบก็ได้ แต่... ฉันจะไม่ลืมนี่เลย"*  
> **[❤️ +5]**

#### 🍄 ยื่น Poisonous Mushroom

> *(เลิกคิ้ว)*  
> *"...แกรู้ไหมว่านี่มันพิษ"*  
> *"ฉันรู้จักเห็ดนะ ขอบใจที่แกไม่ได้แกล้ง แต่เก็บไว้เองดีกว่า"*  
> **[ไม่รับ · ❤️ ไม่เปลี่ยน]**

#### 🥕 ยื่นของที่ไม่ใช่เห็ด

> *"อืม... ฉันซาบซึ้งนะ แต่ฉันไม่ค่อยกินอะไรอื่นนอกจากเห็ด"*  
> *"ถ้าแกอยากให้ฉันดีใจ... ลองหาเห็ดมาดีกว่า"*  
> **[ไม่รับ · ❤️ ไม่เปลี่ยน]**

#### 💬 บทสนทนาตาม Friendship Tier

**Friendship 1–3 (รู้จักหน้า)**
> *"แกมาอีกแล้ว ฉันเริ่มจำหน้าแกได้แล้วนะ"*  
> *"ตลาดกลางคืนมีเสน่ห์ดีไม่ใช่ไหม... ฉันชอบที่มันพลุกพล่านแต่ไม่มีใครสนใจฉัน"*

**Friendship 4–6 (เพื่อน)**
> *"โอ้ แกมาหาฉันอีกแล้ว ดีใจนะที่ยังจำว่าฉันอยู่ตรงนี้"*  
> *"จริงๆ แล้วฉันไม่ค่อยไว้ใจคนง่ายๆ หรอกนะ แต่แก... ก็ไม่เลว"*

**Friendship 7–9 (เพื่อนสนิท)**
> *"แกสังเกตไหม ฉันไม่ได้มาทุกคืนนะ บางคืนฉันก็แค่... ไม่อยากเจอใคร"*  
> *"แต่พอแกมาหา ฉันก็รู้สึกว่ามันโอเคนะที่จะอยู่ที่นี่"*  
> *(pause)*  
> *"...ฉันได้ยินมาว่า หัวใจบอสมีพลังพิเศษ แต่มันต้องการคนที่เชื่อใจถึงจะเปิดออกได้"*  
> *"แกยังไม่ถึงขั้นนั้นนะ แต่... ใกล้แล้ว"*

**Friendship 10 — ครั้งแรกที่ถึง 10 ❤️ (cutscene สั้น)**
> *(Zincrae หันมามองผู้เล่นนาน)*  
> *"แกรู้ไหม... ฉันไม่เคยให้ใครเข้าใกล้ขนาดนี้มาก่อน"*  
> *"เห็ดที่แกเอามาให้ทุกคืน มันไม่ใช่แค่อาหารสำหรับฉัน"*  
> *"มันเหมือนกับแกบอกว่า 'ฉันเห็นเธออยู่นะ' ทุกครั้งที่เจอกัน"*  
> *(เงียบ)*  
> *"ถ้าแกมีหัวใจบอส... เอามาให้ฉันดูได้เลย"*  
> *"ฉันจะช่วยแกอ่านมันออก"*  
> **[🔓 ปลด BossHeart ได้แล้ว]**

---

#### 🫀 เมื่อยื่น BossHeart (Friendship = 10)

> *(จับ BossHeart ไว้ในมือ · หลับตา)*  
> *"...มันยังเต้นอยู่เลย สิ่งมีชีวิตแปลกๆ"*  
> *"เดี๋ยวนะ... ฉันได้ยินเสียงอะไรบางอย่าง"*  
> **[gacha reveal animation เริ่ม]**  
> *"ออกมาได้แล้ว — [ชื่อฮีโร่]! ยินดีต้อนรับเข้าสู่ทีมของแก"*

#### 🫀 ยื่น BossHeart เมื่อ Friendship < 10

> *"...แกเอาอะไรมา"*  
> *(มองแล้ววางคืน)*  
> *"หัวใจบอสเหรอ ฉันรู้ว่ามันคืออะไร"*  
> *"แต่สิ่งนี้ต้องการความไว้วางใจ ฉันยังไม่รู้จักแกดีพอ"*  
> *"มาหาฉันอีก แล้วก็... ถ้ามีเห็ดก็เอามาด้วยนะ"*  
> **[BossHeart ไม่หาย · ❤️ ไม่เปลี่ยน]**

#### 🫀 ปลดล็อกฮีโร่ครบแล้ว (6/6)

> *"ดูเหมือนคุณรวบรวมทุกคนครบแล้ว..."*  
> *"เก็บหัวใจดวงนี้ไว้ก่อนก็ได้ มันยังมีอุณหภูมิอยู่นะ"*  
> **[BossHeart ไม่หาย]**

#### 🌙 ทักทาย Friendship 10 (หลังปลดล็อกแล้ว · คืนถัดไป)

> *"แกมาอีกแล้ว ฉันดีใจทุกครั้งที่เห็นแก รู้ไหม"*  
> *"มีเห็ดมาให้ฉันบ้างไหมคืนนี้?"*

#### 🌙 Zincrae ไม่มา (Flavor Text — optional)

> *(กระดาษโน้ตเล็กๆ ติดอยู่ที่จุด spawn)*  
> *"คืนนี้ไม่ว่าง ไว้เจอกันใหม่ — Z"*

#### 📝 Zincrae Note Prop — Spec

เมื่อ Night Market เริ่มแต่ Zincrae **ไม่ได้ roll ผ่าน** (70% ของคืน) ให้ spawn **Note Prop** แทนที่จุดเดิม

| รายละเอียด | ค่า |
|------------|-----|
| Object name | `ZincraeNoteProp` |
| Spawn point | สุ่ม 1 จุดจาก tag `"NightMarketZone"` (เหมือน Zincrae spawn) |
| เงื่อนไข spawn | Night Market เริ่ม **AND** Zincrae roll ไม่ผ่าน (roll ≥ 0.3) |
| Despawn | Night Market จบ (พร้อมกับ Zincrae) |
| Interact | ผู้เล่นกด interact → แสดง dialog note บน UI |
| Dialog | *"คืนนี้ไม่ว่าง ไว้เจอกันใหม่ — Z"* |
| Visual | กระดาษโน้ตพับ · sprite แยกจาก Zincrae · ไม่มี portrait |
| เงื่อนไขแสดง | แสดงก็ต่อเมื่อ **Friendship ≥ 1** (เคยเจอกันแล้ว) — ถ้า Friendship = 0 ไม่ spawn Note Prop |

> Note Prop เป็น optional flavor — ไม่กระทบ gameplay · ไม่เพิ่ม ❤️ · แค่บอกผู้เล่นว่า Zincrae รู้จักพวกเขาแล้ว

---

## ระบบ Stamina & Recovery

### Max Stamina per Level

Stamina pool สูงสุดของ Hero แต่ละตัวเริ่มที่ **100 ที่ Lv.1** และเพิ่มขึ้นตาม Level

**สูตร:** `MaxStamina(lv) = 100 + (lv - 1) × 5`

| Lv. | Max Stamina | Lv. | Max Stamina |
|-----|-------------|-----|-------------|
| 1 | 100 | 11 | 150 |
| 2 | 105 | 12 | 155 |
| 3 | 110 | 13 | 160 |
| 4 | 115 | 14 | 165 |
| 5 | 120 | 15 | 170 |
| 6 | 125 | 16 | 175 |
| 7 | 130 | 17 | 180 |
| 8 | 135 | 18 | 185 |
| 9 | 140 | 19 | 190 |
| 10 | 145 | 20 | **195** |

> ทุก Hero ใช้สูตรเดียวกัน — Max Stamina ไม่ต่างกันตาม Hero type

### Fatigue Levels

Fatigue ผูกกับ **Active Hero** — สลับตัวแล้ว fatigue ของตัวเก่า **คงอยู่**

| ระดับ | Stamina Regen | Combat Efficiency | Trigger |
|-------|---------------|-------------------|---------| 
| Fresh | 0 | 100% | เริ่ม / พักเต็ม |
| Tired | -10% | 95% | Fatigue > 100 |
| Exhausted | -25% | 85% | Fatigue > 150 |
| Burnout | -50% | 70% | Stamina = 0 |
| Collapse | -80% | 50% | ฝืนเล่นต่อ |

### Recovery Methods

#### ในดันเจียน (ระหว่างเล่น)

| วิธี | Stamina ฟื้น | เงื่อนไข |
|------|-------------|----------|
| **กินอาหาร** | ขึ้นกับ item (ดูตารางด้านล่าง) | มีใน Hero Inventory |
| **กด Z — นั่งพัก** | +15 Stamina / 5 วินาที | หยุดนิ่ง · ถูกโจมตีขัดจังหวะ |

> **กด Z นั่งพัก:** แสดง animation นั่งพัก · ถ้าโดนโจมตีระหว่างพัก = ขัดจังหวะทันที · ใช้ได้เฉพาะนอก combat

#### ตาราง Food Item → HP & Stamina Recovery

Food item ทุกชิ้นใช้ได้ทั้งในดันเจียนและนอกดันเจียน · ใช้ทันทีเมื่อ double-click ใน Inventory

**อาหารทั่วไป (ไม่มีค่า HP / Stamina)**

| Item ID | ชื่ออาหาร | วัตถุดิบ | ราคาขาย | หมายเหตุ |
|---------|-----------|----------|---------|----------|
| FD001 | ไข่เจียว | ไข่ไก่, นม | 50 | — |
| FD002 | ออมเล็ต | ไข่ไก่, นม, เกลือ* | 40 | — |
| FD003 | ไก่ผัดซอส | เนื้อไก่, มะเขือเทศ, แตงกวา, ถั่วแดง, พริก, พริกหยวก | 50 | — |
| FD004 | หมูผัดพริก | เนื้อหมู, มะเขือเทศ, แตงกวา, พริก, พริกหยวก | 80 | — |
| FD005 | สลัดผัก | แตงกวา, ถั่ว, มะเขือเทศ, องุ่น, ผักสลัด, แอปเปิ้ล | 60 | — |
| FD006 | ซอสมะเขือเทศ | มะเขือเทศ | 100 | — |
| FD007 | ซอสพริก | พริก | 100 | — |
| FD008 | น้ำส้มสายชู | แอปเปิ้ล | 150 | — |

**อาหารเพิ่ม HP**

| Item ID | ชื่ออาหาร | วัตถุดิบ | HP ที่เพิ่ม | ราคาขาย |
|---------|-----------|----------|------------|---------|
| FD-HP01 | ปลาย่าง | เนื้อปลา, เกลือ* | +30 HP | 90 |
| FD-HP02 | ไก่ย่าง | เนื้อไก่, เกลือ* | +40 HP | 90 |
| FD-HP03 | หมูย่าง | เนื้อหมู, เกลือ* | +50 HP | 90 |

**อาหารเพิ่ม Stamina**

| Item ID | ชื่ออาหาร | วัตถุดิบ | Stamina ที่เพิ่ม | ราคาขาย |
|---------|-----------|----------|----------------|---------|
| FD-ST01 | สลัดไก่ย่าง | แตงกวา, ถั่ว, มะเขือเทศ, องุ่น, **ไก่ย่าง** (FD-HP02), ผักสลัด | +30 Stamina | 160 |
| FD-ST02 | สลัดปลาย่าง | แตงกวา, ถั่ว, มะเขือเทศ, องุ่น, **ปลาย่าง** (FD-HP01), ผักสลัด | +25 Stamina | 160 |

> *เกลือ — ซื้อจาก NPC เท่านั้น · ❌ คราฟไม่ได้  
> วัตถุดิบของ FD-ST01/ST02 คือ **อาหารที่คราฟแล้ว** (ไก่ย่าง/ปลาย่าง) ไม่ใช่เนื้อดิบ

**กฎการใช้ Food:**
- ใช้ได้ 1 ชิ้นต่อครั้ง · ไม่มี cooldown ระหว่าง item ต่างชนิด
- HP และ Stamina ไม่เกิน Max — ส่วนเกินหายไป ไม่สะสม
- Stamina cap ที่ MaxStamina ของ hero ณ level นั้น (สูงสุด 195 ที่ Lv.20)
- ข้อมูล item อยู่ใน `ItemDB.json` field `hpRestore` และ `staminaRestore`

#### นอกดันเจียน

| วิธี | Gold | เวลา |
|------|------|------|
| พัก / โรงเตี๊ยม | 10 | 2 นาที |
| อาบน้ำแร่ (SE001) | 25 | 3 นาที |
| โรงเตี๊ยม + อาหาร | 50 | 5 นาที |
| Forced Rest (Collapse) | ฟรี | 5 นาที |

> กลยุทธ์: swap ฮีโร่ที่ Fatigue สูง → ใช้ตัวที่ Fresh → ประหยัด Gold

---

## ระบบสลับฮีโร่ (Hero Swap)

### กฎหลัก

| กฎ | รายละเอียด |
|----|------------|
| คูลดาวน์ | **10 นาที real-time** หลังสลับทุกครั้ง |
| สลับได้เมื่อ | นอกดันเจียน + ไม่ได้อยู่ใน combat |
| ระหว่างคูลดาวน์ | ปุ่มสลับ disabled + timer MM:SS |
| Stamina เมื่อสลับ | ของตัวใหม่เริ่มด้วยค่าของตัวนั้น (ไม่รีเซต) |
| EXP | แยกต่อตัว ไม่แชร์ |
| บัฟ AM | global — ใช้ได้กับทุกฮีโร่ |

### Swap Flow

```
กด [สลับฮีโร่]
    │
    ├─ ใน Combat? → ❌ "ไม่สามารถสลับระหว่างต่อสู้"
    ├─ ใน Dungeon? → ❌ "ออกจากดันเจียนก่อน"
    ├─ Cooldown เหลือ? → ❌ "สลับได้ใน MM:SS"
    └─ ✅ เปิด Hero Select Panel
            ├─ เลือกฮีโร่ที่ปลดล็อก → ยืนยัน → สลับ + เริ่ม cooldown 10 นาที
            └─ คลิก Locked Hero → popup "ต้องสุ่มปลดล็อกที่ Zincrae ด้วย BossHeart"
```

### Hero Select Panel (UI)

แสดงฮีโร่ **ทุกตัว 7 ตัวเสมอ** ไม่ซ่อน:

```
┌──────────────────────────────────────────────┐
│  สลับฮีโร่              Cooldown: 08:43 🕐   │
├──────────────────────────────────────────────┤
│  ┌────────┐  ┌────────┐  ┌────────┐          │
│  │Merchant│  │Warrior │  │ Archer │          │
│  │  Lv.5  │  │  Lv.3  │  │[Unlock]│          │
│  │▶ Active │  │        │  │   🔒   │          │
│  └────────┘  └────────┘  └────────┘          │
│                                              │
│  ┌────────┐  ┌────────┐  ┌────────┐          │
│  │  Mage  │  │Paladin │  │Assassin│          │
│  │[Unlock]│  │[Unlock]│  │[Unlock]│          │
│  │   🔒   │  │   🔒   │  │   🔒   │          │
│  └────────┘  └────────┘  └────────┘          │
│                                              │
│  ┌────────┐                                  │
│  │Dragon  │                                  │
│  │Knight  │                                  │
│  │[Unlock]│                                  │
│  │   🔒   │                                  │
│  └────────┘                                  │
│                                              │
│  💡 ใช้ BossHeart กับ Zincrae เพื่อปลดล็อก  │
└──────────────────────────────────────────────┘
```

---

## ระบบกระเป๋าและคลัง

### โครงสร้าง

```
Hero Inventory (แยกต่อตัว · ไม่แชร์)
├─ HR000 Merchant Bag   20 ช่อง — วัตถุดิบ, consumable, ไอเทมทั่วไป
├─ HR001 Warrior Bag    20 ช่อง
└─ ...

Wardrobe / ตู้เสื้อผ้า (คลังรวม · แชร์ทุกฮีโร่)
└─ 50 ช่อง — เก็บเฉพาะ Equipment (อาวุธ · ชุด/เกราะ · เครื่องประดับ)
   interact ที่ตู้เสื้อผ้าในบ้าน
```

### Inventory UI (กด I)

```
┌────────────────────────────────────────┐
│ [Portrait] Merchant  Lv.5   HP ██████  │
├─────────────┬──────────────────────────┤
│ Equipment   │  Bag (20 ช่อง)           │
│ Slots       │ [ ][ ][ ][ ][ ]          │
│ [Head  ] ○  │ [ ][ ][ ][ ][ ]          │
│ [Body  ] ○  │ [ ][ ][ ][ ][ ]          │
│ [Weapon] ○  │ [ ][ ][ ][ ][ ]          │
│ [Ring  ] ○  │                          │
│             │ [เปิดตู้เสื้อผ้า 🚪]     │
│[📋 ดูรายละเอียดตัวละคร]               │
└─────────────┴──────────────────────────┘
```

| Action | ผล |
|--------|-----|
| กด **I** | เปิด/ปิด Inventory Panel |
| **Double-click** Equipment | สวมใส่ทันที |
| **Double-click** consumable | ใช้ทันที |
| **Right-click** ไอเทม | เปิด Item Detail Panel |
| [เปิดตู้เสื้อผ้า] | Wardrobe Panel ด้านข้าง |
| **[📋 ดูรายละเอียดตัวละคร]** | เปิด HeroDetailPanel |

### HeroDetailPanel (ปุ่ม [📋 ดูรายละเอียดตัวละคร])

แสดง Level ของฮีโร่และ Skill ทุกตัว พร้อมแถบ EXP สีต่างกันต่อประเภท

```
┌────────────────────────────────────────────────┐
│  📋 รายละเอียดตัวละคร                          │
│  Warrior — Lv.8  (Tank · Common)              │
├────────────────────────────────────────────────┤
│  ⚔️  เลเวลฮีโร่       Lv. 8 / 20             │
│  ████████████░░░░░░░░  62%    [สีทอง/ส้ม]     │
│  EXP: 3,750 / 4,000 (จากตีมอนสเตอร์)         │
│  ──────────────────────────────────────────   │
│  🌾  สกิลทำฟาร์ม      Lv. 3 / 20             │
│  █████░░░░░░░░░░░░░░░  18%    [สีเขียว]       │
│  EXP: 180 / 250                               │
│  ──────────────────────────────────────────   │
│  🎣  สกิลตกปลา        Lv. 1 / 20             │
│  ██░░░░░░░░░░░░░░░░░░   6%    [สีฟ้า/เขียว]  │
│  EXP: 7 / 120                                 │
└────────────────────────────────────────────────┘
```

**กฎ HeroDetailPanel:**

| กฎ | รายละเอียด |
|----|------------|
| สีแถบ Hero Level | ทอง / ส้ม |
| สีแถบ Farming Skill | เขียว |
| สีแถบ Fishing Skill | ฟ้า/เขียวน้ำทะเล |
| MAX Level | แสดง "MAX" แทนตัวเลข % · แถบเต็ม + เปลี่ยนสีสว่าง |
| อัปเดตอัตโนมัติ | ค่าใน panel เปลี่ยนทันทีเมื่อ EXP เพิ่ม |
| ปิด Panel | กด I อีกครั้ง หรือกด ESC |

### Item Detail Panel (Right-click)

```
┌──────────────────────────┐
│  🗡 Iron Sword  +2        │
│  ──────────────────────  │
│  ATK  +18                │
│  Crit +5%                │
│  Durability  80/100      │
│  ──────────────────────  │
│  Grade: Common           │
│  Type: Sword             │
│  ──────────────────────  │
│  "ดาบเหล็กธรรมดา         │
│   เหมาะกับมือใหม่"       │
│  ──────────────────────  │
│  [สวมใส่]  [อัปเกรด]     │
│  [วางในตู้เสื้อผ้า]      │
└──────────────────────────┘
```

---

## ระบบกู้คืนความทนทาน (Durability Repair)

ทำที่ **NPC คราฟอุปกรณ์** → ปุ่ม **[กู้คืนความทนทาน]** ใน Panel เดียวกับคราฟ  
ใช้ได้กับ **อาวุธ** และ **อุปกรณ์สวมใส่** เท่านั้น  
วัสดุที่ใช้: **Gold + Iron Ore + Stone Ore**

### สูตรค่าใช้จ่าย Repair

| ความเสียหาย (%) | Gold | Iron Ore | Stone Ore | หมายเหตุ |
|-----------------|------|----------|-----------|----------|
| 1–25% | 30 | 1 | 1 | เสียหายน้อย |
| 26–50% | 60 | 2 | 2 | เสียหายปานกลาง |
| 51–75% | 100 | 3 | 3 | เสียหายมาก |
| 76–99% | 150 | 5 | 5 | เกือบพัง |
| 100% (พัง) | 200 | 8 | 8 | พังสมบูรณ์ |

> ความเสียหาย (%) = `(maxDurability - currentDurability) / maxDurability × 100`  
> Repair คืน Durability เป็น **100% (maxDurability) เสมอ** — ไม่มี partial repair

### UI Repair Panel

```
┌──────────────────────────────────────────────┐
│  🔧 กู้คืนความทนทาน                           │
├──────────────────────────────────────────────┤
│  [วางไอเทมที่นี่]                              │
│                                              │
│  Iron Sword +2                               │
│  Durability: 45 / 100  ░░░░████████  45%     │
│  ─────────────────────────────────────────   │
│  ค่าใช้จ่าย (เสียหาย 55%):                   │
│    💰 Gold       100                          │
│    ⛏ Iron Ore    3                           │
│    🪨 Stone Ore  3                           │
│  ─────────────────────────────────────────   │
│  [✅ กู้คืน]   [❌ ยกเลิก]                   │
└──────────────────────────────────────────────┘
```

### กฎของระบบ Repair

| กฎ | รายละเอียด |
|----|------------|
| เลือกได้ทีละ 1 ชิ้น | วางไอเทมทีละชิ้น |
| ไอเทม Durability = max | ปุ่ม [กู้คืน] disabled · "ไม่ต้องซ่อมแซม" |
| วัสดุไม่พอ | ปุ่ม [กู้คืน] disabled · ไฮไลต์รายการที่ขาด |
| Repair สำเร็จ | Durability กลับเป็น max · หัก Gold + Ore จาก Inventory |
| ไม่มี fail rate | Repair สำเร็จทุกครั้งถ้าวัสดุพอ |
| Tier ไม่เปลี่ยน | Repair ไม่กระทบ tier อัปเกรด (+N) ของไอเทม |

---

## ระบบอัปเกรดอาวุธและอุปกรณ์

ทำที่ **NPC คราฟอุปกรณ์** → แท็บ **"อัปเกรด"**  
ใช้ **Gold เท่านั้น** · max **+5** · ไม่มี fail rate

| Tier | ค่า Gold | ATK +% | DEF +% |
|------|----------|--------|--------|
| +0 → +1 | 50 | +15% | +10% |
| +1 → +2 | 100 | +15% | +10% |
| +2 → +3 | 200 | +20% | +15% |
| +3 → +4 | 400 | +20% | +15% |
| +4 → +5 | 800 | +25% | +20% |

**รวม +0→+5:** 1,550 Gold · tier ติดกับ item ข้ามฮีโร่ได้

---

## ผูกเลเวลฮีโร่ → ปลดล็อกอาคาร AM (Dual Gate)

ปลดล็อกเมื่อ: `Merchant Level ≥ unlockLevel` **AND** `Active Hero Level ≥ heroUnlockLevel`

| อาคาร | Merchant Lv. | Hero Lv. | บัฟที่ได้ |
|--------|-------------|----------|----------|
| AM001 | 2 | 1 | บัฟพื้นฐาน |
| AM004 | 3 | 1 | บัฟพื้นฐาน |
| AM002 | 4 | 3 | ATK +5% |
| AM003 | 5 | 5 | HP Regen |
| AM007 | 5 | 5 | Move Speed +10% |
| AM008 | 6 | 7 | Stamina Drain -15% |
| AM010 | 6 | 7 | Gold Drop +10% |
| AM005 | 7 | 9 | EXP Gain +10% |
| AM009 | 8 | 12 | Crit Rate +8% |
| AM006 | 10 | 15 | All Stats +15% |

บัฟ AM ทั้งหมด = **global** ใช้กับ Active Hero ทุกตัว

---

## แถบ EXP ฮีโร่ (HUD)

| องค์ประกอบ | แผน |
|------------|-----|
| ตำแหน่ง | ใต้ Merchant EXP bar มุมบนซ้าย |
| แสดง | Portrait Active Hero + `Lv.N` + fill bar % ไป Lv.{n+1} |
| เลเวลอัป | Toast: "[ชื่อฮีโร่] Level Up! Lv.N" |
| MAX LEVEL | แสดง "MAX" แทนแถบ · ไม่มี toast |
| เปลี่ยน active | bar snapshot อัปเดตทันที |

> Skill Level Up (Farming/Fishing) แสดง toast แยก: "🌾 Farming Skill Lv.N" / "🎣 Fishing Skill Lv.N"

---

## Data (ไฟล์)

`Assets/Resources/Data/HeroProgressionData.json`

```json
{
  "schemaVersion": 3,
  "maxLevel": 20,
  "levelThresholds": [
    0, 150, 350, 650, 1050, 1550, 2200, 3000, 4000, 5200,
    6700, 8500, 10600, 13000, 15800, 19000, 22600, 26700, 31300, 36500
  ],
  "dungeonKillExp": {
    "MS001": 4, "MS002": 6, "MS003": 9,
    "MS004": 12, "MS005": 16, "MS006": 20, "MS007": 35
  },
  "maxStaminaBase": 100,
  "maxStaminaPerLevel": 5,
  "swapCooldownSeconds": 600,
  "sitRestStaminaPerTick": 15,
  "sitRestTickIntervalSeconds": 5
}
```

> ⚠️ v1.6: ลบ `farmPlantExpByGrowDays`, `farmHarvestExpByGrowDays`, `cropOverrides` ออกจากไฟล์นี้แล้ว — ย้ายไป `SkillProgressionData.json`

`Assets/Resources/Data/SkillProgressionData.json` **(ใหม่)**

```json
{
  "schemaVersion": 1,
  "skills": {
    "farming": {
      "maxLevel": 20,
      "levelThresholds": [
        0, 100, 250, 450, 700, 1000, 1400, 1900, 2500, 3200,
        4100, 5100, 6300, 7700, 9400, 11400, 13700, 16300, 19200, 22500
      ],
      "plantExpByGrowDays": { "1": 3, "2": 5, "3": 7, "4": 7, "6": 10, "8": 10 },
      "harvestExpByGrowDays": { "1": 8, "2": 14, "3": 20, "4": 20, "6": 28, "8": 28 },
      "cropOverrides": { "MagicFruit": { "plant": 0, "harvest": 40 } },
      "milestoneBonuses": [
        { "level": 5,  "type": "double_crop_chance", "value": 0.05 },
        { "level": 10, "type": "grow_time_reduction", "value": 0.10 },
        { "level": 15, "type": "exp_multiplier",     "value": 1.15 },
        { "level": 20, "type": "golden_harvest",     "value": 2.0  }
      ]
    },
    "fishing": {
      "maxLevel": 20,
      "levelThresholds": [
        0, 120, 280, 500, 800, 1150, 1600, 2150, 2800, 3600,
        4600, 5800, 7200, 8800, 10700, 12900, 15400, 18200, 21400, 25000
      ],
      "catchExpByFishType": {
        "CommonFish": 5, "UncommonFish": 10, "RareFish": 20,
        "SpecialFish": 35, "LegendaryFish": 60
      },
      "milestoneBonuses": [
        { "level": 5,  "type": "rare_fish_chance",       "value": 0.05 },
        { "level": 10, "type": "fishing_time_reduction",  "value": 0.15 },
        { "level": 15, "type": "exp_multiplier",          "value": 1.15 },
        { "level": 20, "type": "special_fish_chance",     "value": 0.10 }
      ]
    }
  }
}
```

`Assets/Resources/Data/HeroRosterData.json`

```json
{
  "heroes": [
    { "id": "HR000", "name": "Merchant",      "grade": "Common",    "baseHP": 90,  "baseATK": 8,  "atkScaling": 0.08, "unlockType": "free",      "gacha_weight": 0  },
    { "id": "HR001", "name": "Warrior",       "grade": "Common",    "baseHP": 120, "baseATK": 10, "atkScaling": 0.10, "unlockType": "bossheart",  "gacha_weight": 25 },
    { "id": "HR002", "name": "Archer",        "grade": "Common",    "baseHP": 80,  "baseATK": 15, "atkScaling": 0.12, "unlockType": "bossheart",  "gacha_weight": 25 },
    { "id": "HR003", "name": "Mage",          "grade": "Rare",      "baseHP": 70,  "baseATK": 25, "atkScaling": 0.15, "unlockType": "bossheart",  "gacha_weight": 15 },
    { "id": "HR004", "name": "Paladin",       "grade": "Rare",      "baseHP": 140, "baseATK": 12, "atkScaling": 0.10, "unlockType": "bossheart",  "gacha_weight": 15 },
    { "id": "HR005", "name": "Assassin",      "grade": "Epic",      "baseHP": 90,  "baseATK": 30, "atkScaling": 0.18, "unlockType": "bossheart",  "gacha_weight": 15 },
    { "id": "HR006", "name": "Dragon Knight", "grade": "Legendary", "baseHP": 180, "baseATK": 35, "atkScaling": 0.20, "unlockType": "bossheart",  "gacha_weight": 5  }
  ]
}
```

> ✅ Gacha weight รวม (HR001–HR006) = 25+25+15+15+15+5 = **100** ✓  
> Common:Rare:Epic:Legendary = 50:30:15:5 ✓

`Assets/Resources/Data/ZincraeSpawnData.json`

```json
{
  "spawnChancePerNightMarket": 0.3,
  "bossHeartDropChance": 0.3,
  "bossHeartDropAmount": 1,
  "activeOnlyDuring": "NightMarket",
  "spawnPointTag": "NightMarketZone",
  "randomizeSpawnPoint": true
}
```

`Assets/Resources/Data/ZincraeFriendshipData.json`

```json
{
  "maxHearts": 10,
  "giftsPerVisit": 1,
  "mushroomHearts": {
    "CommonMushroom": 1, "ForestMushroom": 2,
    "GlowingMushroom": 3, "GoldenMushroom": 5,
    "PoisonousMushroom": 0
  },
  "friendshipThresholdBossHeart": 10,
  "friendshipTiers": [
    { "min": 0,  "max": 0,  "label": "Stranger"    },
    { "min": 1,  "max": 3,  "label": "Acquaintance" },
    { "min": 4,  "max": 6,  "label": "Friend"       },
    { "min": 7,  "max": 9,  "label": "Close Friend" },
    { "min": 10, "max": 10, "label": "Trusted"      }
  ]
}
```

`Assets/Resources/Data/DurabilityRepairData.json`

```json
{
  "schemaVersion": 1,
  "repairTiers": [
    { "damageMinPct": 1,   "damageMaxPct": 25,  "gold": 30,  "ironOre": 1, "stoneOre": 1 },
    { "damageMinPct": 26,  "damageMaxPct": 50,  "gold": 60,  "ironOre": 2, "stoneOre": 2 },
    { "damageMinPct": 51,  "damageMaxPct": 75,  "gold": 100, "ironOre": 3, "stoneOre": 3 },
    { "damageMinPct": 76,  "damageMaxPct": 99,  "gold": 150, "ironOre": 5, "stoneOre": 5 },
    { "damageMinPct": 100, "damageMaxPct": 100, "gold": 200, "ironOre": 8, "stoneOre": 8 }
  ],
  "allowedItemTypes": ["weapon", "armor", "accessory"],
  "repairMaterials": ["Gold", "IronOre", "StoneOre"]
}
```

`Assets/Resources/Data/EquipmentUpgradeData.json`

```json
{
  "schemaVersion": 1,
  "maxTier": 5,
  "upgradeCostGold": [50, 100, 200, 400, 800],
  "atkMultPerTier":  [0.15, 0.15, 0.20, 0.20, 0.25],
  "defMultPerTier":  [0.10, 0.10, 0.15, 0.15, 0.20]
}
```

---

## โค้ด (แผน — ไฟล์ใหม่เท่านั้น)

| ไฟล์ใหม่ | หน้าที่ |
|----------|---------| 
| `HeroRosterSystem.cs` | roster, active hero, unlock state, BossHeart gacha |
| `HeroProgressionSystem.cs` | EXP/Level ต่อตัว Lv.1–20, events |
| `HeroSwapSystem.cs` | logic สลับ, cooldown 10 นาที, validate |
| `HeroSwapCooldownBridge.cs` | save/load cooldown timestamp |
| `HeroExpDungeonKillBridge.cs` | +Hero EXP จาก dungeon kill เท่านั้น |
| `SkillProgressionSystem.cs` | **(ใหม่)** จัดการ Farming Skill + Fishing Skill EXP/Level ต่อตัว |
| `FarmingSkillExpBridge.cs` | **(ใหม่)** +Farming Skill EXP จาก farm actions |
| `FishingSkillExpBridge.cs` | **(ใหม่)** +Fishing Skill EXP จาก fishing actions |
| `HeroSitRestSystem.cs` | กด Z นั่งพัก ฟื้น stamina · interrupt on damage |
| `HeroExpBar.cs` | HUD bar + portrait |
| `HeroLevelUpToastBridge.cs` | level up toast (Hero + Skill) |
| `HeroSelectPanel.cs` | UI panel ทุกตัว + [Unlock] label |
| `HeroInventorySystem.cs` | กระเป๋าต่อตัว (20 ช่อง) |
| `WardrobeSystem.cs` | คลังรวม Equipment (50 ช่อง) |
| `InventoryPanel.cs` | UI กด I · double-click · right-click |
| `ItemDetailPanel.cs` | right-click popup รายละเอียด |
| `HeroDetailPanel.cs` | **(ใหม่)** ปุ่ม [📋 ดูรายละเอียดตัวละคร] — แสดง Level + Skill bars |
| `EquipmentUpgradeSystem.cs` | logic tier 0–5 |
| `NpcCraftUpgradePanel.cs` | แท็บอัปเกรดใน NPC คราฟ |
| `DurabilityRepairSystem.cs` | logic คำนวณ repair cost · หัก material · คืน durability |
| `NpcCraftRepairPanel.cs` | ปุ่ม/UI กู้คืนความทนทานใน NPC คราฟ Panel |
| `ZincraeNpcController.cs` | spawn/despawn ตาม Night Market · 30% · gacha UI · friendship gate |
| `ZincraeFriendshipSystem.cs` | จัดการ friendship hearts · gift per visit · save/load |
| `ZincraeDialogController.cs` | เลือก dialog ตาม friendship tier + state |
| `HeroBuildingUnlockBridge.cs` | dual gate hero level check |
| `HeroProgressionRulesTests.cs` | EditMode tests |

**Touch surgical:**
- `BuildingDB.json` — เพิ่ม field `heroUnlockLevel`
- `BuildingSystem.TryBuyFromNpc` — เช็ค hero level gate (1 บรรทัด)
- `FarmPlotWorldInteract.cs` — เปลี่ยน call จาก HeroEXP → FarmingSkillExpBridge
- `FishingSystem.cs` — hook FishingSkillExpBridge (ถ้า fishing system มีอยู่แล้ว)
- `NpcCraftPanel.cs` — เพิ่มปุ่ม [กู้คืนความทนทาน] + แท็บ "อัปเกรด"
- `NightMarketSystem.cs` — hook spawn/despawn Zincrae

**ห้ามแตะ:** `SaveSystem` · `GameBootstrapper` · `LedgerSystem`

---

## Build Order (หลัง MP5 จบ)

```
HS0   เอกสารนี้ + sign-off
HS1   Data JSON ทั้ง 8 ไฟล์ (เพิ่ม SkillProgressionData.json)
HS2   HeroRosterSystem + HeroProgressionSystem (Lv.1–20) + tests
HS3   HeroSwapSystem + cooldown 10 นาที + save/load
HS4   HeroSitRestSystem (กด Z) + food recovery hook
HS5   HeroInventorySystem + WardrobeSystem + save/load
HS6   InventoryPanel UI (I · double-click · right-click · ItemDetailPanel)
HS6b  HeroDetailPanel (ปุ่ม [📋] · Level bar · Farming bar · Fishing bar)
HS7   HeroExpBar HUD + LevelUp Toast (Hero + Skill)
HS8   EXP Bridge: Dungeon Kill → Hero EXP เท่านั้น
HS8b  Skill EXP Bridge: FarmingSkillExpBridge + FishingSkillExpBridge
      + SkillProgressionSystem (Lv.1–20 · milestone bonuses)
HS9   EquipmentUpgradeSystem + NpcCraftUpgradePanel
HS9b  DurabilityRepairSystem + NpcCraftRepairPanel
HS10  ZincraeFriendshipSystem + ZincraeDialogController
HS11  ZincraeNpcController + Night Market hook (30% spawn · friendship gate)
HS12  BuildingDB heroUnlockLevel + HeroBuildingUnlockBridge
HS13  HeroSelectPanel UI (ทุกตัว + [Unlock])
      ↓
UI Polish + Onboarding
```

---

## Integration Checkpoints

### HS2 — Roster + Hero EXP
```
[ ] เริ่มเกม → Merchant Active · HR001–HR006 แสดง Locked
[ ] EditMode: 0 EXP → Lv.1 · 150 → Lv.2 · 36500 → Lv.20 · 99999 → Lv.20 (clamp)
[ ] ปลูก/เก็บผัก → Hero EXP ไม่เพิ่ม (ไป Farming Skill เท่านั้น)
[ ] ตกปลา → Hero EXP ไม่เพิ่ม (ไป Fishing Skill เท่านั้น)
```

### HS6b — HeroDetailPanel
```
[ ] กดปุ่ม [📋 ดูรายละเอียดตัวละคร] → เปิด panel
[ ] แสดง Hero Level + bar ทอง + % EXP ถูกต้อง
[ ] แสดง Farming Skill Level + bar เขียว + % EXP ถูกต้อง
[ ] แสดง Fishing Skill Level + bar ฟ้า + % EXP ถูกต้อง
[ ] MAX level → แสดง "MAX" + bar เปลี่ยนสีสว่าง
[ ] EXP เพิ่มระหว่างเปิด panel → bar อัปเดต real-time
```

### HS8b — Skill EXP
```
[ ] ปลูกพืช 1 วัน → +3 Farming Skill EXP (ไม่เพิ่ม Hero EXP)
[ ] เก็บเกี่ยว MagicFruit → +40 Farming Skill EXP
[ ] Farming Skill EXP ≥ 100 → Lv.2 toast "🌾 Farming Skill Lv.2"
[ ] ตกปลา Common Fish → +5 Fishing Skill EXP
[ ] Fishing Skill EXP ≥ 120 → Lv.2 toast "🎣 Fishing Skill Lv.2"
[ ] Farming Skill Lv.5 → milestone bonus เปิด (double crop chance)
[ ] Farming Skill Lv.10 → grow time -10%
[ ] Farming Skill Lv.20 → Golden Harvest active
[ ] Fishing Skill Lv.10 → fishing time -15%
[ ] Skill EXP ไป Standby Hero ❌
```

### HS3 — Swap
```
[ ] สลับ → cooldown 10 นาทีเริ่ม · ปุ่ม disabled + timer
[ ] Quit & โหลดใหม่ → cooldown timestamp คงอยู่
[ ] สลับใน dungeon/combat → blocked
[ ] คลิก Locked Hero → popup Zincrae
```

### HS4 — Stamina Recovery
```
[ ] Hero Lv.1 → MaxStamina = 100
[ ] Hero Lv.5 → MaxStamina = 120
[ ] Hero Lv.20 → MaxStamina = 195
[ ] กด Z นอก combat → นั่งพัก · stamina +15 ทุก 5 วิ
[ ] โดนโจมตีระหว่างพัก → interrupt ทันที
[ ] กิน food item → stamina ฟื้นตาม item value
```

### HS9b — Durability Repair
```
[ ] วางอาวุธ/เกราะ → แสดง durability bar + ค่าใช้จ่ายถูกต้อง
[ ] Durability = max → ปุ่ม [กู้คืน] disabled
[ ] วัสดุไม่พอ → ปุ่ม disabled · ไฮไลต์รายการขาด
[ ] กด [กู้คืน] → หัก Gold + Ore · Durability กลับ max
[ ] Tier (+N) ไม่เปลี่ยนหลัง repair
```

### HS10 — Zincrae Friendship
```
[ ] ยื่น Common Mushroom → ❤️ +1 · บันทึก
[ ] ยื่น Golden Mushroom → ❤️ +5 · บันทึก
[ ] ยื่น Poisonous Mushroom → ปฏิเสธ · ❤️ ไม่เปลี่ยน
[ ] ยื่นซ้ำในคืนเดิม → blocked
[ ] Friendship = 10 → trigger cutscene · set flag zincraeFriendshipFull
[ ] Quit & โหลดใหม่ → Friendship Hearts คงอยู่
```

### HS11 — Zincrae Spawn & BossHeart
```
[ ] Night Market เริ่ม → 30% chance Zincrae spawn
[ ] Night Market จบ → Zincrae หายไป
[ ] Boss Event → 30% drop BossHeart · ดรอป 1 ชิ้น
[ ] ใช้ BossHeart ที่ Friendship < 10 → ปฏิเสธ · BossHeart ไม่หาย
[ ] ใช้ BossHeart ที่ Friendship = 10 → gacha reveal → รับฮีโร่
```

---

## Economy & Dashboard Integration

### Gold Sink จาก Hero System

| ที่มาของรายจ่าย | จำนวน Gold | หมวด LedgerSystem | ระบบที่ call |
|----------------|------------|-------------------|--------------| 
| Stamina Recovery | 10–50 | `hero_recovery` | HeroSitRestSystem |
| Equipment Upgrade +1 → +5 | 50–800 | `equipment_upgrade` | EquipmentUpgradeSystem |
| Durability Repair (5 tier) | 30–200 | `equipment_repair` | DurabilityRepairSystem |

### Resource Sink (Non-Gold)

| ที่มาของรายจ่าย | วัสดุ | จำนวน | หมวด LedgerSystem |
|----------------|-------|--------|-------------------|
| Durability Repair | Iron Ore | 1–8 | `equipment_repair` |
| Durability Repair | Stone Ore | 1–8 | `equipment_repair` |

### วิธี Hook LedgerSystem (Surgical)

```csharp
// pattern เดียวสำหรับทุก transaction:
LedgerSystem.RecordExpense(amount, category, itemId);
// ตัวอย่าง:
LedgerSystem.RecordExpense(100, "equipment_repair", "IronSword+2");
LedgerSystem.RecordExpense(3,   "equipment_repair", "IronOre");
```

> **กฎเหล็ก:** ไม่แตะ LedgerSystem.cs โดยตรง — ใช้ผ่าน public method ที่มีอยู่แล้ว

---

## ความสัมพันธ์ระบบอื่น

| ระบบ | ความสัมพันธ์ |
|------|-------------|
| **Merchant Progression** | EXP ของฮีโร่แยก · บัฟ AM global |
| **Fatigue** | ผูก Active Hero · swap ช่วยหมุน stamina |
| **Building System** | Dual gate: Merchant Lv. + Hero Lv. |
| **Dungeon** | Hero EXP → Active Hero เท่านั้น (monster kill) |
| **Farm** | Farming Skill EXP → Active Hero เท่านั้น (ไม่ใช่ Hero EXP) |
| **Fishing** | Fishing Skill EXP → Active Hero เท่านั้น (ไม่ใช่ Hero EXP) |
| **Night Market** | Zincrae spawn/despawn ตาม Night Market |
| **Boss Event (บุกเมือง)** | BossHeart drop source เดียว · 30% · 1 ชิ้น |
| **Crafting NPC** | เพิ่มปุ่มกู้คืนความทนทาน + แท็บอัปเกรด |
| **Wardrobe** | object ในบ้าน · interact เปิด panel |
| **LedgerSystem** | ทุก Gold/Resource transaction ผ่าน LedgerSystem |
| **Dashboard** | รับ data อัตโนมัติผ่าน LedgerSystem |
| **Save System** | bridge PlayerPrefs — ไม่ rewrite SaveSystem |

---

## Sign-off แผน (มิ้ว)

> **วิธีใช้:** อ่านแต่ละข้อแล้วเปลี่ยน ☐ เป็น ✅ เมื่อยืนยันแล้ว · ถ้ามีข้อที่ต้องแก้ให้ใส่ ❌ พร้อม comment ด้านหลัง  
> **เริ่ม Dev ได้เมื่อ:** ทุกข้อเป็น ✅ ครบ → ส่งต่อทีม Dev เพื่อเริ่ม HS1

| ข้อ | โอเค? |
|-----|-------|
| Merchant เป็นฮีโร่เริ่มต้นฟรีตัวเดียว | ☐ |
| Hero Level เพิ่มจากตีมอนสเตอร์เท่านั้น | ☐ |
| Farming Skill (Lv.1–20) EXP จากปลูก/เก็บผัก | ☐ |
| Fishing Skill (Lv.1–20) EXP จากตกปลา | ☐ |
| Max Stamina = 100 ที่ Lv.1 · +5/Lv · Lv.20 = 195 | ☐ |
| BossHeart ดรอปเฉพาะ Event บอสบุกเมือง · 30% · 1 ชิ้น | ☐ |
| Zincrae spawn เฉพาะ Night Market · สุ่ม 30% ต่อคืน | ☐ |
| ต้องตีสนิท Zincrae จนหัวใจเต็ม 10 ❤️ ก่อนใช้ BossHeart | ☐ |
| Gacha weight Warrior=25 · Archer=25 · Mage=15 · Paladin=15 · Assassin=15 · DK=5 | ☐ |
| HeroDetailPanel — ปุ่ม [📋] · Hero Level bar ทอง · Farming bar เขียว · Fishing bar ฟ้า | ☐ |
| เพิ่ม ❤️ ด้วยการยื่นเห็ด (1 ครั้ง/การพบ) | ☐ |
| Dialog Zincrae ครบทุก state ตาม Friendship Tier | ☐ |
| Hero Select Panel แสดงทุกตัว + [Unlock] บน locked | ☐ |
| กด Z นั่งพัก + กินอาหาร ฟื้น Stamina ในดันเจียน | ☐ |
| ตาราง EXP Hero Lv.1–20 (สะสม 36,500) | ☐ |
| ตาราง EXP Farming Skill Lv.1–20 (สะสม 22,500) | ☐ |
| ตาราง EXP Fishing Skill Lv.1–20 (สะสม 25,000) | ☐ |
| Farming Skill milestone: Lv.5/10/15/20 bonus | ☐ |
| Fishing Skill milestone: Lv.5/10/15/20 bonus | ☐ |
| กระเป๋าแยกต่อฮีโร่ · ตู้เสื้อผ้า = คลังรวม Equipment | ☐ |
| กด I · double-click · right-click Inventory UI | ☐ |
| อัปเกรดที่ NPC คราฟ ใช้ Gold max +5 | ☐ |
| กู้คืนความทนทานที่ NPC คราฟ ใช้ Gold + Iron Ore + Stone Ore | ☐ |
| Dual gate AM: Merchant Lv. + Hero Lv. | ☐ |
| Swap cooldown 10 นาที real-time | ☐ |
| Build หลัง MP5 จบ | ☐ |

---

*ถัดไปเมื่อ sign-off: เริ่ม HS1 ตาม `Hero_System_DevPlan_v1_3.md`*
