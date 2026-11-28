# FANTASY MERCHANT & Dungeon Tycoon
## Master Game Design + Cursor Implementation Plan
### v7.0 FINAL — รวมทุกอย่าง · 2026-04-27

> **"Smart but Fun" · "Movement = Immersion"**

| | |
|---|---|
| **Unity** | 6000.3.12f1 · 2D Top-Down · Stardew-Style · Real-Time Combat |
| **Version** | v7.0 FINAL — v6.0 + Swap Cooldown 10 min + Daily Grade S/A/B/F + Ape Safety Rule confirmed |
| **Last Updated (design)** | 2026-04-27 |
| **Last Updated (progress sync)** | **2026-05-29** — ดูบล็อก 📌 ด้านล่าง |
| **สถานะ (design doc)** | Core Loop ✅ · Step 0–10 ✅ · Phase A prompts ยังเป็นแผนเดิม |
| **สถานะ (implementation จริง)** | **→ ดู [`Project_Systems_Status.md`](../Dev/Project_Systems_Status.md) + [`WORK_Master_Order_After_Hero_v1_0.md`](Ui%20polish%20and%20onboarding%20design/WORK_Master_Order_After_Hero_v1_0.md)** |

---

## 📌 สถานะปัจจุบัน (sync **2026-11-28** · branch `pr-1` · HEAD `1dbde07`)

> เอกสาร v7 นี้ = **Game Design Bible + Prompt แรก** (2026-04) · โปรเจกต์เดินไปไกลกว่า Part 3/4 มากแล้ว
> ใช้บล็อกนี้เป็น **ความจริงล่าสุด** — Part 3/4 ด้านล่างเก็บไว้เป็นบันทึกประวัติ **อย่าอ่านเป็นสถานะปัจจุบัน**

### ตัวเลขจริงในโปรเจกต์ (นับจากโค้ด 2026-11-28)

| รายการ | ค่า |
|--------|-----|
| **EditMode** | **1,243 / 1,243 Passed** (0 failed) |
| **PlayMode** | **44 / 44 Passed** |
| Compile error | 0 |
| สคริปต์ runtime | 1,379 ไฟล์ |
| ไฟล์เทส | EditMode 358 · PlayMode 7 |
| Scenes | 21 |
| ข้อมูลเกม | CSV 40 (20 ไฟล์ `Fixed_*` **ไม่ถูกโหลดตอนรัน**) · JSON 30 |
| ดันเจี้ยน | **20 ชั้น** · ผัง ASCII ครบ 20 |
| Unity | 6000.3.12f1 |

### ลำดับงานหลัก (Post-Hero) — แก้ให้ตรงความจริงแล้ว

| # | ชุดงาน | สถานะจริง |
|---|--------|-----------|
| [0] | Phase 4 Utilities §U1–U7 | ✅ OFFICIAL CLOSE (2026-05-22) |
| [1] | Hero System HS1–HS13 | ✅ OFFICIAL CLOSE (2026-05-24) |
| [2] | Merchant Progression MP1–MP5 | ✅ OFFICIAL CLOSE (2026-05-24) |
| [3] | Building data P2 (buff JSON) | ✅ OFFICIAL CLOSE (2026-05-20) |
| [4] | UI Polish P1-A/B/C | ✅ OFFICIAL CLOSE (2026-05-26) |
| [4] | UI Polish **P2–P6** | ✅ **OFFICIAL CLOSE (2026-06-23)** — *v7 เดิมเขียนว่า "ยังไม่เริ่ม" ซึ่งไม่ตรงแล้ว* |
| [4] | Phase NC (World Collision) | 🔄 **โค้ดถึง Fix 12** · ⏳ **manual ค้าง 17 ข้อ** |
| [5a] | FarmEquipment_Craft | ✅ **OFFICIAL CLOSE (2026-05-30)** — *v7 เดิมเขียนว่า "บางส่วน"* |
| [5b] | Farm Enhancement | ✅ **OFFICIAL CLOSE (2026-05-29→31)** — *v7 เดิมเขียนว่า "WF-LOOP"* |
| [6] | Lake Zone §L1–L10 · Dungeon §Dg1–Dg13 | ✅ OFFICIAL CLOSE (2026-05-21) |
| [7] | FoodCraft Buff §FC-A · WeaponCraft §WC-A | ✅ OFFICIAL CLOSE (2026-05-24 / 05-20) |
| **[8]** | **Shop Front / Commerce Lane** | ✅ **OFFICIAL CLOSE (2026-09-13)** 🆕 ไม่มีใน v7 เดิม |
| **[9]** | **Core Loop Rebalance** | 🔄 **โค้ด+เทสครบ · ⏳ manual ค้างทั้งชุด** 🆕 ไม่มีใน v7 เดิม |

### 🆕 [9] Core Loop Rebalance (2026-10-23 → 11-28)

เกิดจาก audit พบว่าระบบ ~20 ชุด **ไม่ได้คุยกัน** — ดันเจี้ยนไม่มีความเสี่ยง/ขีดจำกัด และจ่าย gold มากจนฟาร์ม·คราฟ·เมืองไม่จำเป็น
**เอกสารแกน:** [`CoreLoop_Rebalance_v1.md`](../Design/CoreLoop_Rebalance_v1.md)

| ขั้น | สิ่งที่ทำ | commit | automated |
|------|-----------|--------|-----------|
| — | ตีโดนมอน −5 → **−1 stamina** (ผ่าน balance bridge เพราะค่าฝังใน 21 scene) | `313ba70` | ✅ |
| 3a | **ดันเจี้ยน 10 → 20 ชั้น** · ผังใหม่ 10 ชั้น · มอน **30 ตัว/ชั้น** · scaling ถึง HP ×14.3 | `adcfa8e` | ✅ |
| 3b | **บอสประจำทุกชั้น** — เคลียร์มอน → บอสเกิดไล่ตี → ล้มบอสบันไดจึงเปิด | `15fb40d` | ✅ |
| 3c | **เศรษฐกิจ** — ราคาตามความหายาก · ลด gold เคลียร์ชั้น 10 เท่า · ขายวัตถุดิบได้ทุกร้าน | `f6e22eb` | ✅ |
| 3d | **โทษ** — ตาย / กลับไม่ทันเที่ยงคืน = เสียของครึ่งหนึ่ง | `dcb1300` `1dbde07` | ✅ |

**ผลที่ตั้งใจ:** รายได้ย้ายจาก "gold ตอนเคลียร์ชั้น" ไปอยู่ที่ "ของที่แบกกลับมาขาย" → การตัดสินใจ *ลงอีกชั้น หรือกลับไปขาย* จึงมีน้ำหนัก

### ⏳ ค้างอยู่ตอนนี้ (เรียงตามความสำคัญ)

| # | เรื่อง | รายละเอียด |
|---|--------|------------|
| 1 | **Manual verify ค้าง 2 track** | Core Loop (3a–3d) ยังไม่มีใครเล่นจริงเลย · Phase NC เหลือ 17 ข้อ |
| 2 | **กราฟิก** | ทั้งเกมยังเป็นสี่เหลี่ยมสีล้วน — **ตัวบล็อกใหญ่สุดของการปล่อยเดโม** |
| 3 | ระบบนอกแกนที่ตั้งใจพักไว้ | มลภาวะ/carbon · สุขาภิบาล · แต่งงาน · แต่งบ้าน (ไม่ลบ แค่ไม่โชว์ในเดโม) |
| 4 | ยังไม่มีในโค้ด | เงินเฟ้อ · ขั้นภาษี · Steam Cloud · Localization · จ้าง NPC ทำงานแทน · ระบบขุดแร่ |
| 5 | Save เข้ารหัส | เป็น **SHA256 signature (กันแก้ไข)** ไม่ใช่การเข้ารหัสจริง |

### Phase A (v7 Part 4) vs ความจริงใน repo

| Feature v7 | ใน repo ตอนนี้ |
|------------|----------------|
| A1 HP Bar | ✅ มี (`HPBarUI`) |
| A2 Sleep + Save | ✅ มี (`SleepPanel`, `HouseInteraction`) |
| A3 Daily Summary | 🟡 มี panel — logic เต็ม (grade/debt) ยังไม่ครบ spec v7 |
| A4 Quit Game | ✅ มี (`PauseMenuSetup` — Save & Quit) |
| A5 Crafting | ✅ มีหลายระบบ (FoodCraft, WeaponCraft, FarmEquipment) |
| A6 Kappa | ✅ OFFICIAL CLOSE |
| A7 Contextual Tutorial | ✅ มาพร้อม UI Polish P2 Onboarding (CLOSE 2026-06-23) |

> บันทึกรายละเอียดของแต่ละ track อยู่ในไฟล์ checkpoint ของตัวเอง (`Doc/Documentation/*_Integration_Checkpoints.md`)
> ไฟล์ก่อนอัปเดตรอบนี้: `FantasyMerchant_MasterPlan_v7.backup.md`

---


## สารบัญ (v7.0)

| ส่วน | เนื้อหา | สถานะ |
|---|---|---|
| **Part 0** | Smart but Fun Philosophy — ปรัชญา + Phase Overview + ★ Moments | ✅ |
| **Part 1** | Game Design Bible — Movement, World Layout, NPC, Combat, Game Feel | ✅ |
| **Part 2** | Implementation Plan Step 0–10 — รวม Lone Wolf (Step 5) + Loan Shark (Step 9) | ✅ เสร็จแล้ว |
| **Part 3** | สถานะระบบทั้งหมด — พร้อม / ยังไม่มี / รอ Asset + **🆕 Checklist ก่อน Cursor** | ✅ |
| **Part 4** | Phase A Features — **🆕 Lone Wolf Spec · 🆕 Loan Shark Spec** · A1–A7 Prompt พร้อมใช้ · A3 มี Economy Sync + Grade S/A/B/F | ⏳ ทำตอนเย็น |
| **Part 5** | DLC List — ตกปลา, ร้านลับ, NPC Dialog, Dungeon ใหม่ | 🔒 ทำทีหลัง |
| **Part 6** | Cursor Prompt Templates — Master Context + Fix + Add · CSV Catalog ครบ (16 ไฟล์) | ✅ |
| **Part 7** | Phase Trigger Layer — Trigger ครบทุก Phase + Global Triggers | ✅ |
| **Part 8** | UX Pain Points — 4 จุดที่งง + Feature A7 Contextual Tutorial | ⏳ ทำหลัง A6 |

---

# PART 0 — Smart but Fun: ปรัชญาการออกแบบ

> **ปรัชญา: Smart but Fun**
> *เกมต้องรู้สึก 'โกง' ก่อน แล้วค่อยรู้สึก 'ยาก'*
> *ผู้เล่นต้องหลงรักก่อนที่จะได้รับ pain จริงๆ*

## หลักการ 3 ข้อ

- **Feel Good First:** ผู้เล่นต้องรู้สึก powerful ก่อนที่จะเจอ challenge จริง
- **Pain ต้องสนุก:** ความยากมาจากการตัดสินใจพลาด ไม่ใช่ระบบซับซ้อนตั้งแต่แรก
- **Layer by Layer:** แต่ละ Phase เพิ่ม depth โดยไม่ทำลาย core loop เดิม

## Phase Overview

| Phase | ธีม | Focus | Trigger |
|---|---|---|---|
| **Phase 1** | ง่าย & สนุก | Farm → Dungeon → Sell → Build | เริ่มเกม |
| **Phase 2** | ลึกขึ้น ยังคุมได้ | Hero Class/Spec + City | Clear Dungeon floor 1 |
| **Phase 3** | ระบบหนัก unlock ครบ | Raid + Volatility + Loan Shark | Unlock City 3 หลัง |

## ★ Moment จำ — 3 โมเมนต์

| Phase | ★ Moment |
|---|---|
| **Phase 1** | Boss Heart ครั้งแรก — stat +30% ทันที — Guaranteed drop |
| **Phase 2** | สลับ Class แล้ว playstyle เปลี่ยนทันที |
| **Phase 3** | เกือบพังแต่รอด — Raid + เงินตึง + loan ค้าง แต่รอดได้ถ้าวางแผนดี |

## Global Rules (ห้ามทำลาย)

1. No hardcoded values — CSV or SerializeField only
2. NUnit test ทุก system
3. Singleton + DontDestroyOnLoad ทุก Manager
4. Inject via Initialize() — never FindObjectOfType
5. CSV = source of truth
6. Phase gate ทุกระบบหนัก via GamePhaseManager.Current

---

# PART 1 — Game Design Bible

## Movement Rules

- **เดิน = อารมณ์ + เหตุการณ์สำคัญ** (ลงดัน, Raid, คุย NPC สำคัญ)
- **Panel = ทำซ้ำ** (ฟาร์ม, ขาย, Craft)
- **repeat >3 = shortcut** — ถ้าทำซ้ำมากกว่า 3 ครั้ง ต้องมี Panel/Menu
- **1 การเดิน = 1 การตัดสินใจใหญ่**

## World Layout

| โซน | สัญลักษณ์ | Interaction |
|---|---|---|
| Farm Zone | 🏡 | กด E → Farm Panel |
| City Hub | 🏙️ | NPC กระจุก ไม่เดินไกล |
| House | 🏠 | กด E → Sleep Panel → เซฟ + ข้ามวัน |
| Dungeon Gate | ⚔️ | กด E → LoadScene Dungeon |
| Raid Zone | 🚨 | Phase 3 — Alert + countdown |
| Fishing Zone | 🎣 | DLC — ริมน้ำ กด E ตกปลา |

## NPC Tier

| Tier | NPC | วิธี Interact |
|---|---|---|
| **A — ต้องเดินหา** | Loan Shark Ape | เดิน + กด E |
| **A — ต้องเดินหา** | กัปปะแห่งสายฝน 🥒 | เดิน + กด E (DLC) |
| **B — ไม่ต้องเดิน** | Merchant, Craft Station, Market | Panel / Hotkey |

## Combat Flow

| Phase | Enemy HP | Reward |
|---|---|---|
| Phase 1 | 30% | Gold + Item |
| Phase 2 | 70% | Gold + BossHeart + Item |
| Phase 3 | 100% | Gold + BossHeart + Item + Volatility bonus |

## Game Feel — ทุก Action ต้องมี Feedback

| Effect | Trigger |
|---|---|
| Hit Flash | ตี enemy → sprite กระพริบขาว 0.1s |
| HP Bar ลด | โดนตี → แถบแดงหดลงบนหัว enemy |
| Screen Shake | Boss spawn / โดนตี |
| Money Popup | ขายของ → +X Gold ลอยขึ้น |
| Daily Summary | นอนหลับ → popup สรุปวัน |
| Phase Unlock | Phase advance → full-screen announcement |

---

# PART 2 — Implementation Plan (เสร็จแล้ว ✅)

| Step | ระบบ | สถานะ |
|---|---|---|
| Step 0 | Game Overview & Design | ✅ |
| Step 1 | Project Setup + Folder Structure | ✅ |
| Step 2 | Player Movement (WASD + Rigidbody2D) | ✅ |
| Step 3 | Map Zones + Farm Panel | ✅ |
| Step 4 | Core Loop (Farm→Dungeon→Market) | ✅ |
| Step 5 | Hero Class & Specialization — **Lone Wolf System** (Active Hero เดี่ยว + Swap Cooldown 10 นาที + Boss Heart Reroll) | ✅ |
| Step 6 | City Building Phase 2 | ✅ |
| Step 7 | UI System Phase-Aware | ✅ |
| Step 8 | Boss Raid Soft Intro | ✅ |
| Step 9 | Market Volatility + Loan Shark — **Overdue Counter, Sabotage Trigger (3 วัน), Pre-event Warning** | ✅ |
| Step 10 | Survive & Thrive — Final Integration | ✅ |

---

# PART 3 — สถานะระบบทั้งหมด

> ⚠️ **Historical snapshot (2026-04-27)** — สถานะจริงล่าสุดดูบล็อก 📌 ด้้านบน + [`Project_Systems_Status.md`](../Dev/Project_Systems_Status.md)

## ✅ พร้อมแล้ว

| ระบบ | รายละเอียด |
|---|---|
| 🚶 Player Movement | WASD เดินได้ 4 ทิศ |
| 🗺️ Zone System | FarmZone, CityZone, DungeonGateZone |
| 🌱 Farm System | ปลูก → โต → เก็บเกี่ยว ทั้งแปลงในคลิกเดียว |
| ⚔️ Dungeon System | ลงดัน ตีศัตรู HP scaling ตาม Phase |
| 💰 Market System | Phase 1 ราคาคงที่ / Phase 3 ผันผวน |
| 📦 Inventory System | AddItem, RemoveItem, GetQuantity |
| 📒 Ledger System | RecordIncome, RecordExpense, GetBalance |
| 🦸 Hero System | **Lone Wolf — Active Hero เดี่ยว** (ไม่มีทีม) สลับ Class/Spec ได้ · Swap Cooldown **10 นาที** · HUD แสดง Countdown |
| 😴 Fatigue System | Hero เหนื่อย/พัก swap cooldown ยึดตาม **10 นาที** real-time |
| 💎 Boss Heart | Guaranteed drop ครั้งแรก stat +30% · **ใช้ Reroll Grade ของ Active Hero ได้** |
| 🏙️ City Building | Unlock/Upgrade/Repair อาคาร |
| 💰 Passive Income | หยุดเมื่อ Building เสียหาย |
| 🚨 Boss Raid | Warning 60s → บอสบุก → ซ่อมอาคาร |
| 📈 Market Volatility | Phase 3 ผันผวนตาม CSV + ฤดูกาล |
| 🦍 Loan Shark NPC | กู้เงิน/ดอกเบี้ย/หนี้เสีย Phase 3 · **Safe ถ้าไม่กู้** · Overdue Counter แจ้งเตือนทุกวัน · ค้าง 3 วัน → Sabotage |
| 🌦️ Day/Night Cycle | DailyCycleSystem + SeasonSystem |
| 💾 Save System | บันทึกเกมได้ |
| 🎓 Tutorial | สอนทีละขั้น Phase 1 |
| 📊 Economy Dashboard | P&L รายวัน Phase 3 |
| 🔄 Phase Gate | Phase 1→2→3 unlock ตามเงื่อนไข |

## ⚠️ มีโครงแล้ว แต่ยังไม่สมบูรณ์

| ระบบ | ที่ขาด |
|---|---|
| 💬 NPC Dialog | มี NPC แต่ยังไม่มี Dialog UI |
| 🎨 Sprite/Art | ยังเป็น placeholder สี่เหลี่ยมสีอยู่ |
| 🎵 Sound/Music | ยังไม่มีเสียงอะไรเลย |

## 🆕 Checklist เพิ่มเติม — ต้องตรวจก่อน Cursor

| ระบบ | Checklist | สถานะ |
|---|---|---|
| 🦸 Hero Swap Cooldown | ☐ Swap ได้ครั้งเดียว ต้องรอ **10 นาที** ก่อน Swap ครั้งถัดไป | ❌ |
| 🦸 Hero Swap Cooldown | ☐ HUD แสดงสัญลักษณ์ Cooldown + ตัวเลขนับถอยหลัง (MM:SS) | ❌ |
| 🦸 Hero Swap Cooldown | ☐ ปุ่ม Swap เปลี่ยนเป็น **สีเทา** และ Disabled ระหว่าง Cooldown | ❌ |
| 💎 Boss Heart Reroll | ☐ Boss Heart ใช้ Reroll Grade ของ Active Hero ได้ | ❌ |
| 🦍 Overdue Warning | ☐ หน้าสรุปรายวันแสดงยอดหนี้คงเหลือเมื่อมีการกู้ | ❌ |
| 🦍 Overdue Warning | ☐ แสดงจำนวนวันที่ค้างชำระพร้อมข้อความเตือนจากอาแปะ | ❌ |
| 🦍 Overdue Warning | ☐ แจ้งเตือน "ล่วงหน้า" ก่อนอาแปะทุบตึก (Pre-event Warning) | ❌ |
| 🦍 Sabotage Trigger | ☐ ค้างชำระครบ 3 วัน → อาแปะ Sabotage ทันที | ❌ |
| 📋 Daily Summary Grade | ☐ เกรด S/A/B/F แสดงตามกำไรสุทธิจริง อ่านเกณฑ์จาก DailyGrade.csv | ❌ |
| 📋 Daily Summary Grade | ☐ สีเกรดตรงตาม color_hex ใน CSV (S=ทอง, A=เขียว, B=ขาว, F=แดง) | ❌ |
| 🦍 Safe Condition | ☐ ไม่กู้เงิน / ไม่มีหนี้ค้าง → อาแปะไม่ทุบตึกเด็ดขาด | ❌ |

## ❌ ยังไม่มี — ทำตอนเย็น (Phase A)

| ระบบ | Priority |
|---|---|
| ❤️ HP Bar UI บน Enemy/Boss | 🔴 ก่อน |
| 🏠 บ้านพักนอน + เซฟอัตโนมัติ | 🔴 ก่อน |
| 📋 สรุปผลรายวัน | 🔴 ก่อน |
| 🚪 ปุ่มออกเกม + เซฟก่อนออก | 🔴 ก่อน |
| 🔨 แปรรูปวัตถุดิบ | 🟡 ถัดไป |
| 🥒 กัปปะแห่งสายฝน | 🟡 ถัดไป |
| 🌊 Tilemap จริง | 🔴 รอ Art Asset |
| 🏃 Animation ตัวละคร | 🔴 รอ Art Asset |

---

# PART 4 — Phase A Features (ทำตอนเย็น)

> ทำทีละ Feature — ส่ง Prompt ใน Cursor → ดู Console → ผ่านแล้วค่อยไปอันต่อไป

---

## 🦸 Lone Wolf Hero System — Design Spec (ใช้กับ Step 5 + Phase 2)

> **หลักการ:** ผู้เล่นมี Active Hero เพียง 1 ตัวเท่านั้น — ไม่มีทีม ไม่มี Roster ช่วย
> แต่สามารถสลับ Class/Spec ได้อิสระ โดยมีเงื่อนไข Cooldown

### Lone Wolf Rules

| กฎ | รายละเอียด |
|---|---|
| **Active Hero** | มีได้ 1 ตัวเท่านั้น — ไม่มี Roster/Team ช่วย |
| **Swap Class/Spec** | สลับได้ที่ HeroManagementPanel · ต้องกด Confirm |
| **Swap Cooldown** | หลังสลับแต่ละครั้ง → ต้องรอ **10 นาที (600 วินาที)** ก่อนสลับได้อีก |
| **HUD Cooldown** | ระหว่าง Cooldown: แสดงไอคอน 🔄 + ตัวเลขนับถอยหลัง MM:SS บน HUD — ชัดเจนและมองเห็นได้ตลอดเวลา |
| **Swap Button** | ปุ่ม Swap เปลี่ยนเป็น **สีเทา (Disabled)** อัตโนมัติระหว่าง Cooldown · Enable (สีปกติ) กลับมาเมื่อหมดเวลา |
| **Boss Heart Reroll** | ใช้ Boss Heart **Reroll Grade** ของ Active Hero ได้ (สุ่มเกรดใหม่) |

### Cursor Prompt — Hero Swap Cooldown UI:
```
Update HeroManagementPanel to support Lone Wolf Swap Cooldown:

In HeroManagementPanel.cs / HeroSwapSystem.cs:
- Remove multi-hero roster logic — only 1 ActiveHero slot
- On SwapClass() called:
  1. Apply new Class/Spec from HeroSpecialization.csv
  2. Start cooldown timer: swapCooldownSeconds = 600 (from HeroData.csv)
  3. Disable Swap button immediately
  4. Show cooldown UI on HUD (HeroSwapCooldownHUD)

Create Assets/Scripts/UI/HeroSwapCooldownHUD.cs:
- World-space or screen-space HUD element (always visible when cooldown active)
- Shows: 🔄 icon + MM:SS countdown (e.g. "09:45") — ชัดเจน มองเห็นได้ตลอดเวลา
- Hides automatically when cooldown reaches 0
- Swap button color: gray (#888888) during cooldown → normal color when ready
- Re-enables Swap button on cooldown complete

Update HeroData.csv:
- Add column: swap_cooldown_seconds (default: 600)

Update BossHeartManager.cs:
- Boss Heart can be used to Reroll Grade of current ActiveHero
- RerollHeroGrade(): consume 1 BossHeart → randomize hero grade from BossHeartDropTable.csv
- Show reroll result popup

Gate Checklist:
☑ or ☐ Only 1 ActiveHero slot — no team roster
☑ or ☐ SwapClass triggers 600s cooldown (10 minutes)
☑ or ☐ Swap button disabled during cooldown
☑ or ☐ HUD shows 🔄 icon + countdown MM:SS
☑ or ☐ HUD hides when cooldown ends, button re-enables
☑ or ☐ Boss Heart can Reroll Grade of ActiveHero
☑ or ☐ swap_cooldown_seconds read from HeroData.csv — no hardcode

Do NOT touch README.md, AGENTS.md, existing .csv except adding swap_cooldown_seconds column
No hardcoded values
No FindObjectOfType
STOP after Gate Checklist. Wait for Unity Console result.
```

---

## 🦍 Loan Shark & Sabotage System — Design Spec (ใช้กับ Step 9 + Phase 3)

> **หลักการ:** อาแปะจะไม่ยุ่งกับผู้เล่นที่ไม่กู้เงิน — แต่ถ้ากู้และไม่จ่าย ต้องรับผลกรรม

### Loan & Sabotage Rules

| เงื่อนไข | พฤติกรรมอาแปะ |
|---|---|
| **ไม่มีการกู้เงิน** | อาแปะสงบ ไม่ยุ่ง ไม่มีการ Sabotage เด็ดขาด |
| **กู้แล้ว — ชำระตามกำหนด** | อาแปะไม่ทำอะไร |
| **ค้างชำระ 1–2 วัน** | แสดงข้อความเตือนใน DailySummaryPanel ทุกวัน |
| **ค้างชำระครบ 3 วัน** | แสดง ApeWarningPanel ล่วงหน้าก่อน → จากนั้น Sabotage |
| **ชำระหนี้ได้ก่อน Sabotage** | อาแปะยกเลิก Sabotage ทันที |

### Overdue Counter Logic

```
DelinquencySystem.cs:
- OverdueDays: int — เพิ่มขึ้น 1 ทุกวันที่ไม่ชำระ
- Reset to 0 เมื่อชำระครบ
- HasActiveLoan: bool — true เมื่อมีหนี้ค้าง
- SabotageThreshold: 3 วัน (อ่านจาก LoanPlans.csv)

DailyCycleSystem.OnDayAdvanced:
  IF HasActiveLoan AND ไม่ชำระวันนี้:
    OverdueDays++
  IF OverdueDays >= 3:
    Trigger ApeWarningPanel (Pre-event)
    → ให้ผู้เล่น 1 โอกาสชำระ
    → ถ้าไม่ชำระ → CityDefenseSystem.DamageBuilding()
```

### Cursor Prompt — Overdue Counter + Pre-event Warning:
```
Update DelinquencySystem and DailySummaryPanel for Overdue tracking:

In DelinquencySystem.cs:
- Add OverdueDays: int property (serialized in SaveSystem)
- Add HasActiveLoan: bool property
- Each day: if HasActiveLoan && payment missed → OverdueDays++
- On repayment: OverdueDays = 0, HasActiveLoan = false
- Safe condition: if HasActiveLoan == false → SabotageBlocked = true (override all)

Create Assets/Scripts/UI/ApeWarningPanel.cs:
- Triggered by DailySummaryPanel when OverdueDays >= 3
- Shows BEFORE normal daily summary
- Display: "🚨 อาแปะกำลังจะมาทุบตึก!" + overdue days + debt amount
- [ชำระหนี้] → open LoanRepayPanel
- [รับทราบ] → close, proceed to DailySummaryPanel, trigger Sabotage

Update ApeWarningMessages.csv (new file):
- Columns: overdue_days, message_th
  - 0: "" (no message — no loan)
  - 1: "อย่าลืมจ่ายหนี้นะ... อาแปะรอได้อีกนิดนึง 🦍"
  - 2: "เฮ้! จะจ่ายเมื่อไหร่? อาแปะเริ่มหงุดหงิดแล้ว 😤"
  - 3: "⚠️ เวลาหมดแล้ว!! อาแปะกำลังจะมา!!"

Gate Checklist:
☑ or ☐ OverdueDays เพิ่มทุกวันที่ไม่ชำระ
☑ or ☐ HasActiveLoan == false → Sabotage ไม่เกิดเด็ดขาด
☑ or ☐ DailySummaryPanel แสดง Debt section เฉพาะเมื่อ HasActiveLoan == true
☑ or ☐ ข้อความเตือนอาแปะ escalate ตาม OverdueDays (จาก CSV)
☑ or ☐ ApeWarningPanel โชว์ก่อน DailySummary เมื่อ OverdueDays >= 3
☑ or ☐ ชำระหนี้ใน ApeWarningPanel → Sabotage ยกเลิก
☑ or ☐ รับทราบ → Sabotage เกิดขึ้น

Do NOT touch README.md, AGENTS.md, existing .csv
No hardcoded values
No FindObjectOfType
STOP after Gate Checklist. Wait for Unity Console result.
```

---

## Feature A1 — ❤️ HP Bar UI บน Enemy/Boss

**Prompt สำหรับ Cursor:**
```
Add HP Bar UI above enemies and boss:

Create Assets/Scripts/UI/HPBarUI.cs:
- World space canvas floating above enemy
- Red bar that shrinks proportionally when HP decreases
- Smooth lerp animation when HP changes
- Disappears when enemy HP = 0 (OnDefeated)
- Works for both SimpleEnemy and RaidBossEnemy

Add Hit Flash effect:
- When IHittable.TakeHit() is called
- SpriteRenderer flashes white for 0.1 seconds
- Add to SimpleEnemy.cs and RaidBossEnemy.cs

Gate Checklist:
☑ or ☐ HP bar visible above every enemy
☑ or ☐ HP bar shrinks smoothly when hit
☑ or ☐ HP bar disappears on death
☑ or ☐ Enemy flashes white when hit

Do NOT touch README.md, AGENTS.md, any .csv
No hardcoded values — SerializeField only
No FindObjectOfType
```

---

## Feature A2 — 🏠 บ้านพักนอน + เซฟอัตโนมัติ

**Prompt สำหรับ Cursor:**
```
Add House / Sleep system:

Create Assets/Scripts/Map/HouseInteraction.cs:
- Player presses E near house → opens SleepPanel
- House is a Tier A NPC (must walk to it)

Create Assets/Scripts/UI/SleepPanel.cs:
- Button "นอนหลับ" → trigger sleep sequence:
  1. Fade to black
  2. DailyCycleSystem.AdvanceDay()
  3. Restore HP and Stamina to full
  4. Show DailySummaryPanel (Feature A3)
  5. Auto-save via SaveSystem
  6. Fade back in

Create Assets/Resources/Data/HouseData.csv:
- hp_restore_percent, stamina_restore_percent

Add House placeholder to Main scene:
- Blue square near Farm Zone

Gate Checklist:
☑ or ☐ Player walks to house → E opens SleepPanel
☑ or ☐ Sleep → day advances
☑ or ☐ HP + Stamina restored to full
☑ or ☐ Auto-save triggers on sleep

Do NOT touch README.md, AGENTS.md, existing .csv
No hardcoded values — CSV only
No FindObjectOfType
```

---

## Feature A3 — 📋 สรุปผลรายวัน (พร้อม Economy Sync + Debt Tracking)

**Prompt สำหรับ Cursor:**
```
Add Daily Summary panel shown after sleeping:

Create Assets/Scripts/UI/DailySummaryPanel.cs:
- Shows after sleep sequence completes
- Pull data from existing systems:
  - LedgerSystem: income today, expenses today (maintenance + loan interest), net profit
  - InventorySystem: items collected today (new items since day start)
  - DungeonSystem: dungeon clears today, enemies defeated
  - DelinquencySystem: outstanding debt amount, overdue days count

--- ECONOMY SYNC SECTION ---
Display format:
  📅 วันที่ X สิ้นสุดแล้ว
  ═══════════════════════════
  💰 รายรับทั้งหมด:    +X Gold
  💸 รายจ่าย:
       🔧 ค่าบำรุงรักษา: -X Gold
       💳 ดอกเบี้ยเงินกู้: -X Gold  (แสดงเฉพาะเมื่อมีหนี้)
  📊 กำไรสุทธิ:        ±X Gold     (สีเขียว=บวก, สีแดง=ลบ)
  ═══════════════════════════
  🏆 ผลงานวันนี้:      [GRADE]     (S / A / B / F — ดูตาราง DailyGrade.csv)
  ═══════════════════════════
  📦 ของที่ได้: Item A x2, Item B x1
  ⚔️ ลงดันเจี้ยน: X ครั้ง

--- PERFORMANCE GRADE SECTION ---
Grade logic (อ่านเกณฑ์จาก DailyGrade.csv — no hardcode):
  S: กำไรสุทธิ >= grade_s_threshold   → แสดงสีทอง   ✨ "ยอดเยี่ยม! พ่อค้าชั้นยอด!"
  A: กำไรสุทธิ >= grade_a_threshold   → แสดงสีเขียว  "ดีมาก! วันนี้ทำได้ดี"
  B: กำไรสุทธิ >= grade_b_threshold   → แสดงสีขาว    "พอใช้ได้ ยังมีพื้นที่พัฒนา"
  F: กำไรสุทธิ < grade_b_threshold    → แสดงสีแดง   💀 "ขาดทุน! ต้องปรับกลยุทธ์ด่วน"

Create Assets/Resources/Data/DailyGrade.csv:
- Columns: grade, min_profit, label_th, color_hex
  S, 500, ยอดเยี่ยม! พ่อค้าชั้นยอด!, #FFD700
  A, 200, ดีมาก! วันนี้ทำได้ดี, #00CC66
  B, 0,   พอใช้ได้ ยังมีพื้นที่พัฒนา, #FFFFFF
  F, -999, ขาดทุน! ต้องปรับกลยุทธ์ด่วน, #FF4444

--- DEBT TRACKING SECTION (แสดงเฉพาะเมื่อมีหนี้) ---
  ═══════════════════════════
  🦍 สถานะหนี้อาแปะ:
       💰 ยอดหนี้คงเหลือ: X Gold
       📅 ค้างชำระ: X วัน
       ⚠️ ข้อความเตือน: [dynamic message from ApeWarningMessages.csv]
  ═══════════════════════════
  [Overdue warning escalation logic:]
    - 0 วัน: ไม่แสดง Debt section (ไม่มีหนี้)
    - 1–2 วัน: "อย่าลืมจ่ายหนี้นะ... อาแปะรอได้อีกนิดนึง 🦍"
    - 3 วัน: "⚠️ เวลาหมดแล้ว! อาแปะกำลังจะมา!! ชำระหนี้ด่วน!"
  ═══════════════════════════

[ปิด] button → close panel

--- PRE-EVENT SABOTAGE WARNING (วันที่ 3) ---
If DelinquencySystem.OverdueDays >= 3:
  BEFORE showing normal summary: pop up ApeWarningPanel FIRST
  ApeWarningPanel shows:
    🚨 "อาแปะกำลังจะมาทุบตึกในวันนี้!"
    "ชำระหนี้ด่วน — หรือเตรียมรับผลกรรม"
    [ชำระหนี้] button → open LoanRepayPanel
    [รับทราบ] button → close warning, show normal summary

Safe Condition:
- If DelinquencySystem.HasActiveLoan == false: hide Debt section entirely
- ApeNPC will NEVER sabotage unless OverdueDays >= 3

Reset daily tracking at start of each new day

Create Assets/Resources/Data/ApeWarningMessages.csv:
- Columns: overdue_days, message_th
- At least 4 rows (day 0 = no loan, day 1, day 2, day 3+)

Gate Checklist:
☑ or ☐ Summary shows after every sleep
☑ or ☐ รายรับ/รายจ่าย (ค่าบำรุงรักษา + ดอกเบี้ย) ดึงจาก LedgerSystem จริง
☑ or ☐ กำไรสุทธิแสดงสีเขียว (บวก) / สีแดง (ลบ)
☑ or ☐ เกรด S/A/B/F แสดงถูกต้องตามกำไรสุทธิจริง (อ่านเกณฑ์จาก DailyGrade.csv)
☑ or ☐ สีของเกรดตรงตาม color_hex ใน DailyGrade.csv
☑ or ☐ Debt section ซ่อนเมื่อไม่มีหนี้ (Safe Condition)
☑ or ☐ Overdue Counter แสดงจำนวนวันค้างชำระ
☑ or ☐ ข้อความเตือนอาแปะ escalate ตาม overdue_days จาก CSV
☑ or ☐ วันที่ 3 ค้าง → ApeWarningPanel โชว์ล่วงหน้า BEFORE summary
☑ or ☐ Items collected listed correctly
☑ or ☐ Close button works

Do NOT touch README.md, AGENTS.md, any existing .csv (ADD new ApeWarningMessages.csv + DailyGrade.csv only)
No hardcoded values
No FindObjectOfType
```

---

## Feature A4 — 🚪 ปุ่มออกเกม + เซฟก่อนออก

**Prompt สำหรับ Cursor:**
```
Add Quit Game button with auto-save:

Add to GameHUD.cs or create QuitGameButton.cs:
- Pause/Menu button (ESC key or button in corner)
- Opens small PauseMenu panel with:
  - "บันทึกและออกเกม" button → SaveSystem.Save() → Application.Quit()
  - "เล่นต่อ" button → close menu, resume game
- Show saving indicator "กำลังบันทึก..." before quit

Gate Checklist:
☑ or ☐ ESC opens pause menu
☑ or ☐ "บันทึกและออกเกม" saves then quits
☑ or ☐ "เล่นต่อ" resumes correctly

Do NOT touch README.md, AGENTS.md, any .csv
No hardcoded values
No FindObjectOfType
```

---

## Feature A5 — 🔨 แปรรูปวัตถุดิบ

**Prompt สำหรับ Cursor:**
```
Add Crafting / Processing system:

Create Assets/Scripts/Economy/CraftingSystem.cs:
- Player presses E at Crafting Station in City Zone → opens CraftPanel
- Read recipes from CraftingRecipes.csv
- Recipe format: input_item, input_qty, output_item, output_qty, craft_time_days
- Example: Vegetable x3 → Vegetable Soup x1 (sell price 3x higher)

Create Assets/Scripts/UI/CraftPanel.cs:
- Show available recipes
- Show required ingredients (highlight if insufficient)
- "Craft" button → consume inputs → produce output after craft_time_days
- Progress shown on panel

Create Assets/Resources/Data/CraftingRecipes.csv:
- At least 5 recipes using farm produce
- Processed items sell for 2-3x raw material price

Add Crafting Station placeholder to City Zone (orange square)

Gate Checklist:
☑ or ☐ Crafting Station E → CraftPanel opens
☑ or ☐ Recipes load from CSV
☑ or ☐ Insufficient ingredients → button disabled
☑ or ☐ Crafting consumes input → produces output
☑ or ☐ Processed items sell for higher price in MarketSystem

Do NOT touch README.md, AGENTS.md, existing .csv
No hardcoded values — CSV only
No FindObjectOfType
```

---

## Feature A6 — 🥒 กัปปะแห่งสายฝน (DLC ชิ้นแรก)

**Prompt สำหรับ Cursor:**
```
Add Kappa NPC — Rain Spirit DLC:

Create Assets/Scripts/NPC/KappaSpawnSystem.cs:
- Check every night at 00:00:
  - WeatherSystem.CurrentWeather == HeavyRain
  - DailyCycleSystem.CurrentHour >= 0 && <= 1
  - Random.value <= kappa_spawn_chance (from KappaData.csv)
- If all 3 conditions met → spawn KappaNpc near water

Create Assets/Scripts/NPC/KappaNpc.cs:
- Tier A NPC — player must walk to it
- Player presses E → dialog:
  "สวัสดี... ข้าต้องการแตงกว่า... 🥒"
- Check InventorySystem for Cucumber:
  - Has Cucumber → remove 1 → apply ATK buff → Kappa disappears happily
  - No Cucumber → "ไม่มีแตงกวาเหรอ... เสียใจจัง" → Kappa disappears sadly

Create Assets/Scripts/Combat/KappaBuffSystem.cs:
- ATK multiplier: buff_multiplier from CSV (default 1.5 = +50%)
- Duration: buff_duration_seconds from CSV (default 180 = 3 minutes)
- Show buff timer UI countdown
- ATK returns to normal when timer expires

Create Assets/Resources/Data/KappaData.csv:
- spawn_chance: 0.3
- buff_duration_seconds: 180
- buff_multiplier: 1.5
- required_item: Cucumber
- spawn_hour_start: 0
- spawn_hour_end: 1

Add Cucumber to DungeonItemDropTable.csv and FarmSystem as growable crop

Gate Checklist:
☑ or ☐ Kappa only spawns when: heavy rain + midnight + random pass
☑ or ☐ Give cucumber → ATK buff applies for 3 minutes
☑ or ☐ Buff timer visible on HUD
☑ or ☐ No cucumber → Kappa sad dialog → disappears
☑ or ☐ All values from KappaData.csv — no hardcode

Do NOT touch README.md, AGENTS.md, existing .csv (only ADD new CSV)
No FindObjectOfType
```

---

# PART 5 — DLC List (เอาไว้ทำทีหลัง)

> ระบบเหล่านี้ตัดออกจาก Scope หลักทั้งหมด — ทำหลังจาก Core + Phase A เสร็จสมบูรณ์แล้วค่ะ

| DLC | รายละเอียด |
|---|---|
| 🎣 ตกปลา | FishingZone + Mini-game กดปุ่มตอนถูกเวลา |
| 🏪 ร้านค้าลับเที่ยงคืน | สุ่มมาช่วง 00:00–04:00 |
| 💬 NPC Dialog เต็มรูปแบบ | Quest system + story |
| ⚔️ Dungeon Floor ใหม่ | Floor 2+ ความยากเพิ่ม |
| 🗺️ แผนที่ขยาย | โซนใหม่นอกเมือง |
| 🎵 Sound & Music | BGM + SFX ทุก action |

---

# PART 6 — Cursor Prompt Templates

## Template 0 — Master Context (ใช้ทุกครั้งที่เปิด Cursor ใหม่)

```
=== FANTASY MERCHANT v5 — MASTER CONTEXT ===

Project: Fantasy Merchant & Dungeon Tycoon
Engine: Unity 6000.3.12f1, 2D Top-down, Stardew-style
Location: C:\FantasyMerchant

CURRENT STATUS:
- Step 1-10 COMPLETE — Core Loop working
- Player can move (WASD), zones work, farm/dungeon/market/economy all coded
- Phase A features in progress (HP Bar, House, Summary, Quit, Craft, Kappa)

Safe files (NEVER delete or modify):
- README.md, AGENTS.md
- Any *.csv in Assets/Resources/Data/
- Any *.pdf in project

Design Philosophy:
- Smart but Fun: Phase 1=easy, Phase 2=depth, Phase 3=hard
- Movement = Immersion: walk for important things, panel for repetitive
- Every action needs visual feedback
- No hardcoded values — CSV or SerializeField only
- No FindObjectOfType — inject via Initialize() or SerializeField

Phase Rules:
- Phase 1: NO Raid, NO Volatility, NO Loan. Enemy HP=30%, prices fixed
- Phase 2: Hero/BossHeart/City tier2. Enemy HP=70%
- Phase 3: ALL systems. Enemy HP=100%, prices volatile

Existing Systems (DO NOT recreate, just use):
- GamePhaseManager, GameBootstrapper, CsvDataLibrary, SaveSystem
- PlayerController, PlayerStats, PlayerAnimator
- FarmSystem, FarmPanel, FarmTile
- DungeonSystem, SimpleEnemy, BossHeartManager
- MarketSystem, LedgerSystem, InventorySystem
- HeroRosterManager, FatigueSystem, HeroData
- CityBuildingSystem, PassiveIncomeSystem
- BossRaidManager, RaidBossEnemy, CityDefenseSystem
- PriceVolatilitySystem, LoanSharkApeNpc, DelinquencySystem
- UIManager, GameHUD, TutorialOverlay, EconomyDashboard
- DailyCycleSystem, WeatherSystem, SeasonSystem
```

---

## Template Fix — แก้ Error

```
Unity Console error:
[วาง error ที่นี่]

Fix this error only.
Do NOT touch README.md, AGENTS.md, any *.csv
Do NOT break existing Phase gate logic
Do NOT hardcode values
Run existing tests after fix.
```

---

## Template Add — เพิ่ม Feature

```
=== ADD FEATURE ===

Feature: [ชื่อ]
Uses existing systems: [ระบุระบบที่ใช้]

[วาง Prompt จาก Part 4]

Rules:
- No hardcoded values
- No FindObjectOfType  
- Do NOT touch README.md, AGENTS.md, existing .csv
```

---

## CSV Catalog สมบูรณ์

| ไฟล์ | Phase | หมายเหตุ |
|---|---|---|
| `StaminaCost.csv` | 1–3 | Farm stamina |
| `DungeonItemDropTable.csv` | 1–3 | Per-floor drops |
| `BossHeartDropTable.csv` | 2–3 | Pity + grade |
| `HeroSpecialization.csv` | 2–3 | Berserker/Guardian/Trader |
| `BuildingBuffs.csv` | 1–3 | Passive income per tier |
| `BuildingUpgradeCosts.csv` | 1–3 | Heart + Gold per upgrade |
| `BuildingMaintenanceCosts.csv` | 2–3 | Daily drain |
| `BuildingRepairCosts.csv` | 3 | After raid |
| `BossEventTable.csv` | 3 | Raid schedule |
| `PriceVolatility.csv` | 3 | Market volatility |
| `LoanPlans.csv` | 3 | Loan terms |
| `HouseData.csv` | 1–3 | 🆕 Sleep restore values |
| `CraftingRecipes.csv` | 1–3 | 🆕 แปรรูปสูตร |
| `KappaData.csv` | 1–3 | 🆕 กัปปะ spawn + buff |
| `ApeWarningMessages.csv` | 3 | 🆕 ข้อความเตือนอาแปะ per overdue_days |
| `DailyGrade.csv` | 1–3 | 🆕 เกณฑ์เกรด S/A/B/F + label + color_hex |

---

## แผน Phase B — ต้องมี Art Asset ก่อน

```
ซื้อ Asset Store แนะนำ:
- "Tiny RPG" (ฟรี) — ตัวละคร + Tileset
- "Top Down RPG Pack" ($15-30) — ครบทุกอย่าง

หลังได้ Art แล้ว → วาป Prompt นี้:

I just imported [ชื่อ Asset] into Unity.
Asset folder: Assets/[ชื่อโฟลเดอร์]

Please:
1. Replace Player placeholder (green square) with new sprite + animator
2. Set up Tilemap in Main scene with the new tileset
3. Replace FarmZone/CityZone/DungeonGate placeholders with proper sprites
4. Wire animations: idle, walk up/down/left/right
5. Add CameraFollow smooth lerp

Do NOT touch README.md, AGENTS.md, any .csv
```

---

*Fantasy Merchant & Dungeon Tycoon · Master Plan v7.0 FINAL · 2026-04-27*

*ประวัติ: v4.1 → v5.0 Phase A + กัปปะ 🥒 → v6.0 Lone Wolf Hero + Loan Overdue + Economy Sync → v7.0 Swap Cooldown 10 min + Grade S/A/B/F + Ape Safety Rule + A3/A5 Detail Expansion*

> *ความสุขของผู้เล่นมาก่อนความสมบูรณ์ของระบบ* 🎮

---

# PART 7 — Phase Trigger Layer

> Developer-readable trigger definitions only.
> This layer defines WHEN systems activate — not HOW they work.
> Do NOT duplicate logic here. UI and systems own their own logic.

---

## Phase 1 — Core Loop (Step 1–4)

### Trigger: Game Start
- **Condition:** GameBootstrapper.Awake() completes
- **Result:** GamePhaseManager.Current = Phase1 · TutorialOverlay activates · MarketSystem uses fixed prices · Enemy HP multiplier = 0.3

### Trigger: First Harvest
- **Condition:** FarmSystem.HarvestedCount > 0
- **Result:** Tutorial step advances · InventorySystem receives first item · TutorialOverlay shows "ขายของที่ Market"

### Trigger: First Dungeon Entry
- **Condition:** DungeonGate.LoadScene() called
- **Result:** Scene loads Dungeon.unity · DungeonSystem initializes · Enemy HP = PlayerStats.Attack × 0.3 multiplier

### Trigger: First Dungeon Clear → Unlock Hero
- **Condition:** DungeonSystem.ClearCount == 1
- **Result:** GamePhaseManager.TryAdvance(Phase2) · HeroManagementPanel unlocks via UIManager.UnlockPanel() · BossHeart pity tracking begins

### Trigger: First Boss Heart (★ Moment #1)
- **Condition:** BossHeartManager detects firstDrop == true
- **Result:** Guaranteed drop · PlayerStats.ApplyBossHeartPowerBoostPercent(30) · Particle burst VFX · Special popup · firstDrop flag = false

---

## Phase 2 — Depth Systems (Step 5–7)

### Trigger: Enter Phase 2
- **Condition:** GamePhaseManager.Current == Phase2 (set by Phase 1 dungeon clear)
- **Result:** HeroManagementPanel visible · BuildingInfoPanel visible · TutorialOverlay deactivates · Enemy HP multiplier = 0.7 · BossHeart pity tracking active

### Trigger: First Hero Unlock Expansion
- **Condition:** HeroRosterManager assigns first hero to dungeon/city
- **Result:** **Lone Wolf Mode active** — FatigueSystem begins tracking stamina · **HeroSwapCooldown = 600 seconds (10 minutes)** · HUD แสดง Cooldown icon + countdown เมื่อ Swap · ปุ่ม Swap Disabled (สีเทา) ระหว่าง Cooldown

### Trigger: First Specialization Choice (★ Moment #2)
- **Condition:** Player selects Berserker / Guardian / Trader in HeroManagementPanel
- **Result:** HeroSpecialization.csv stat multipliers apply · Immediate stat display update · Playstyle shift visible

### Trigger: Resource Pressure Begins (Soft Pain)
- **Condition:** BuildingMaintenanceCosts.csv starts draining Gold each day (Phase 2+)
- **Result:** LedgerSystem.RecordExpense() called daily · No blocking — pressure only

### Trigger: City Unlock (Step 6)
- **Condition:** CityBuildingSystem.UnlockedBuildingCount >= 1
- **Result:** PassiveIncomeSystem begins ticking · BuildingInfoPanel shows upgrade options · ItemSinkSystem.RecordSink() on Heart consumption

### Trigger: Phase 3 Gate — 3 Buildings Unlocked
- **Condition:** CityBuildingSystem.UnlockedBuildingCount >= 3 && Current == Phase2
- **Result:** GamePhaseManager.TryAdvance(Phase3) · UIManager.ShowAnnouncement("เมืองเติบโตแล้ว! ระวัง... บอสกำลังจะบุก") · RaidAlertUI activates · EconomyDashboard activates

### Trigger: Boss Difficulty Increase (Step 7)
- **Condition:** GamePhaseManager.Current >= Phase2
- **Result:** Enemy HP multiplier = 0.7 · BossHeart drop uses pity table from BossHeartDropTable.csv

---

## Phase 3 — Advanced Systems (Step 8–10)

### Trigger: Enter Phase 3
- **Condition:** GamePhaseManager.Current == Phase3
- **Result:** BossRaidManager.ActivateRaidSchedule() · PriceVolatilitySystem activates · LoanSharkApeNpc activates · DelinquencySystem activates · Enemy HP multiplier = 1.0 · All panels unlocked

### Trigger: Raid Warning
- **Condition:** BossEventTable.csv schedule matches DailyCycleSystem.CurrentTime (10:00 / 15:00 / 20:00)
- **Result:** BossRaidManager.State = RaidState.Warning · RaidAlertUI.ShowWarning(60s) · Red screen flash · Countdown banner visible

### Trigger: Raid Active
- **Condition:** Warning countdown expires (warningSeconds elapsed)
- **Result:** BossRaidManager.State = RaidState.Active · RaidBossEnemy spawned at spawnPoint · Boss moves toward buildings

### Trigger: Raid Outcome — Win
- **Condition:** RaidBossEnemy.OnDefeated fires
- **Result:** BossRaidManager.State = RaidState.Cleared · RaidAlertUI shows Victory · Reward distributed

### Trigger: Raid Outcome — Lose
- **Condition:** RaidBossEnemy.OnCityReached fires
- **Result:** CityDefenseSystem.DamageBuilding() · PassiveIncomeSystem stops for damaged building · Repair required via BuildingRepairCosts.csv

### Trigger: Economy Unlock
- **Condition:** GamePhaseManager.Current == Phase3
- **Result:** PriceVolatilitySystem.GetMultiplier() applied in MarketSystem.GetSellPrice() · Season multiplier from DailyCycleSystem active · EconomyDashboard shows live P&L

### Trigger: First Loan
- **Condition:** Player walks to LoanSharkApeNpc + presses E + selects loan from LoanPlans.csv
- **Result:** LedgerSystem.RecordIncome(loanAmount) · CityFinanceSystem begins daily interest deduction · DelinquencySystem starts tracking · **OverdueCounter resets to 0** · DailySummaryPanel จะเริ่มแสดง Debt section ทุกวัน

### Trigger: Negative Balance Penalty
- **Condition:** LedgerSystem.IsBalanceNegativeOrBlocked == true
- **Result:** HeroRosterManager blocks hero assignment to dungeon/defense · Player must restore balance to unblock

### Trigger: Delinquency → Sabotage
- **Condition:** DelinquencySystem.OverdueDays >= 3 (ค้างชำระครบ 3 วัน)
- **Pre-event Warning (MANDATORY):** ก่อน Sabotage จะเกิด ระบบต้องแสดง ApeWarningPanel เสมอ — ผู้เล่นได้รับโอกาสชำระหนี้ก่อน
- **Result:** CityDefenseSystem.DamageBuilding() triggers · PassiveIncome stops · Recovery path: repay → hero unblock → repair → resume
- **Safe Condition:** หาก DelinquencySystem.HasActiveLoan == false อาแปะ **จะไม่ Sabotage เด็ดขาด** — ไม่ว่ากรณีใดก็ตาม

---

## Global Triggers

### Trigger: Save
- **Condition:** SleepPanel confirms sleep OR QuitGameButton pressed
- **Result:** SaveSystem.Save() called · All system states serialized

### Trigger: Market Sell
- **Condition:** Player confirms sell in MarketSystem panel
- **Result:** InventorySystem.RemoveItem() · LedgerSystem.RecordIncome() · Phase 1–2: fixed price · Phase 3: price × PriceVolatilitySystem.GetMultiplier() × SeasonMultiplier

### Trigger: Item Sink
- **Condition:** BossHeart consumed for building upgrade
- **Result:** ItemSinkSystem.RecordSink(source, value) · CityBuildingSystem processes upgrade · CheckPhase3Unlock() called

### Trigger: Economy Snapshot — Day Start
- **Condition:** DailyCycleSystem.OnDayAdvanced fires
- **Result:** LedgerSystem resets daily tracking · BuildingMaintenanceCosts.csv deducted · PassiveIncomeSystem ticks income for undamaged buildings · DelinquencySystem evaluates loan status

### Trigger: Economy Snapshot — Day End (Sleep)
- **Condition:** HouseInteraction triggers SleepPanel.ConfirmSleep()
- **Result:** DailySummaryPanel shows daily P&L (รายรับ / ค่าบำรุงรักษา / ดอกเบี้ย / กำไรสุทธิ) + items collected + dungeon clears + **ยอดหนี้คงเหลือ + Overdue Days** (เฉพาะเมื่อมีหนี้) · หาก OverdueDays >= 3 แสดง ApeWarningPanel ก่อน · SaveSystem.Save() · DailyCycleSystem.AdvanceDay() · HP + Stamina restored

---

## Constraints (MANDATORY — DO NOT VIOLATE)

- **Do NOT modify Economy systems** — LedgerSystem, MarketSystem, PriceVolatilitySystem own their own logic
- **Do NOT modify Combat systems** — DungeonSystem, BossRaidManager, SimpleEnemy own their own logic
- **Do NOT modify Hero systems** — HeroRosterManager, FatigueSystem, HeroData own their own logic
- **This layer ONLY defines trigger conditions and results** — no logic lives here
- **UI only calls systems** — no business logic duplication in UI scripts
- **All trigger conditions use existing public APIs** — no new methods added for trigger layer only
- **CSV remains source of truth** — triggers read CSV values, never hardcode thresholds

---

# PART 8 — UX Pain Points & Contextual Tutorial Plan

> 4 จุดที่ผู้เล่นจะงงแน่นอน — และวิธีอุดรอยรั่วแต่ละจุดค่ะ

## 4 Pain Points

| # | จุดที่งง | เหตุผล | ความเสี่ยง |
|---|---|---|---|
| 1 | ขายของยังไง | ไม่รู้ว่า Market อยู่ที่ไหน | 🔴 สูง |
| 2 | Build Hero ทำงานยังไง | Class + Fatigue + Assign + Cooldown ซับซ้อน | 🔴 สูง |
| 3 | เงินควรใช้กับอะไร | มีหลายทางเลือก ไม่รู้ priority | 🟡 กลาง |
| 4 | Raid ต้องรับมือยังไง | มา sudden ไม่รู้ต้องทำอะไร | 🔴 สูงมาก |

---

## วิธีแก้ — Contextual Tutorial (popup สั้นๆ ถูกเวลา)

> ไม่ใช่ Tutorial ยาวตั้งแต่แรก — แต่เป็น popup ตรงจังหวะ ไม่ซ้ำ ไม่รบกวนค่ะ

| จังหวะ | Popup ที่แสดง | Dismiss เมื่อ |
|---|---|---|
| Harvest ครั้งแรก | "ไปขายของที่ City Zone กด E ค่ะ 💰" | ขายของได้ครั้งแรก |
| Phase 2 unlock | "เลือก Class ให้ Hero แล้ว Assign ให้ลงดัน 🦸" | Hero assigned แล้ว |
| Gold >= 500 ครั้งแรก | "มีเงินพอ Upgrade อาคารแล้ว! ลองดูที่ City Zone 🏙️" | Unlock อาคารแรก |
| Raid Warning ครั้งแรก | "⚠️ บอสจะมา! วิ่งไป City Zone แล้วกด Space สู้!" | Player เข้า City Zone |

---

## Feature A7 — Contextual Tutorial System

> ทำหลังจาก A1–A6 เสร็จแล้วค่ะ

**Prompt สำหรับ Cursor:**
```
Add Contextual Tutorial System — fix 4 UX pain points:

Create Assets/Scripts/UI/ContextualTutorialSystem.cs:
- Singleton + DontDestroyOnLoad
- Each tip shows ONCE only — save shown state via SaveSystem
- Never show 2 tips at same time
- Tips are non-blocking — player can dismiss anytime
- All tip content from ContextualTips.csv only

Tip 1 — How to Sell:
- Trigger: FarmSystem.HarvestedCount == 1 (first harvest ever)
- Show: Arrow pointing to City Zone + popup
  "ไปขายของที่ City Zone! เดินไปแล้วกด E ค่ะ 💰"
- Dismiss: when LedgerSystem.TotalIncome > 0

Tip 2 — How Hero Works:
- Trigger: GamePhaseManager.Current == Phase2 (first time only)
- Show: Highlight HeroManagementPanel + popup
  "เลือก Class ให้ Hero แล้ว Assign ให้ลงดัน — stat จะโตทันที! 🦸"
- Dismiss: when HeroRosterManager has assigned hero

Tip 3 — How to Spend Gold:
- Trigger: LedgerSystem.GetBalance() >= 500 (first time only)
- Show: Arrow pointing to City Zone building + popup
  "มีเงินพอแล้ว! Upgrade อาคารที่ City Zone เพื่อรับ Passive Income 🏙️"
- Dismiss: when CityBuildingSystem.UnlockedBuildingCount >= 1

Tip 4 — How to Handle Raid:
- Trigger: BossRaidManager.State == RaidState.Warning (first time ever)
- Show: Big red popup + arrow to City Zone
  "⚠️ บอสกำลังจะมา! วิ่งไปที่ City Zone แล้วกด Space เพื่อสู้!"
- Dismiss: when player enters City Zone during raid

Create Assets/Resources/Data/ContextualTips.csv:
- Columns: tip_id, trigger_event, message_th, dismiss_condition

Gate Checklist:
☑ or ☐ Tip 1 shows after first harvest — dismissed after first sale
☑ or ☐ Tip 2 shows on Phase 2 unlock — dismissed after hero assigned
☑ or ☐ Tip 3 shows when gold >= 500 — dismissed after building unlocked
☑ or ☐ Tip 4 shows on first raid warning — dismissed when player reaches City
☑ or ☐ No tip repeats after dismissed
☑ or ☐ All tip content from ContextualTips.csv only

Do NOT touch README.md, AGENTS.md, existing .csv
No hardcoded values
No FindObjectOfType
STOP after Gate Checklist. Wait for Unity Console result.
```

---

## สรุป Feature ทั้งหมดที่ต้องทำ (อัปเดต 2026-05-29)

> ⚠️ ตาราง Phase A ด้านบน (Part 4) = prompt เดิม · ตารางนี้ = **สถานะจริงใน repo**

| Feature | ระบบ | สถานะใน repo |
|---|---|---|
| A1 | ❤️ HP Bar UI บน Enemy/Boss | ✅ `HPBarUI` |
| A2 | 🏠 บ้านพักนอน + เซฟอัตโนมัติ | ✅ `SleepPanel` + `HouseInteraction` |
| A3 | 📋 สรุปผลรายวัน | 🟡 panel มี · grade/debt logic ยังไม่ครบ spec v7 |
| A4 | 🚪 ปุ่มออกเกม + เซฟก่อนออก | 🟡 ตรวจแยก |
| A5 | 🔨 แปรรูปวัตถุดิบ | ✅ FoodCraft / WeaponCraft ฯลฯ |
| A6 | 🥒 กัปปะแห่งสายฝน | ✅ OFFICIAL CLOSE |
| A7 | 🎓 Contextual Tutorial | ⏳ รอ UI Polish P2 |
| **Post-v7 [5b]** | 🌾 Farm Tools + Free-form Tilling + C-1 Planting | ✅ **C-1 OFFICIAL CLOSE** (2026-05-29) · ถัดไป water/harvest |

### 🆕 รายละเอียดเพิ่มเติม Feature A3 — สรุปผลรายวัน (v7.0)

| ระบบย่อย | รายละเอียด | สถานะ |
|---|---|---|
| A3-1 | 💰 Economy Sync — รายรับ / ค่าบำรุงรักษา / ดอกเบี้ยเงินกู้ / กำไรสุทธิ (ดึงจาก LedgerSystem) | ⏳ |
| A3-2 | 🏆 Performance Grade S/A/B/F — เกรดตามกำไรสุทธิ · เกณฑ์จาก DailyGrade.csv · สีต่างกันแต่ละเกรด | ⏳ |
| A3-3 | 🦍 Debt Tracking — ยอดหนี้คงเหลือ + Overdue Counter · ซ่อนเมื่อไม่มีหนี้ · ข้อความเตือนจาก ApeWarningMessages.csv | ⏳ |
| A3-4 | 🚨 Pre-event Ape Warning — ApeWarningPanel โชว์ก่อน Summary เมื่อค้างชำระ 3 วัน | ⏳ |

### 🆕 รายละเอียดเพิ่มเติม Feature A5 — แปรรูปวัตถุดิบ (v7.0)

| ระบบย่อย | รายละเอียด | สถานะ |
|---|---|---|
| A5-1 | 🔨 Crafting Station — กด E ที่ City Zone → CraftPanel · สูตรจาก CraftingRecipes.csv | ⏳ |
| A5-2 | 📋 Recipe Display — แสดงวัตถุดิบที่ต้องการ · Highlight สีแดงถ้าของไม่พอ · Craft button disabled | ⏳ |
| A5-3 | ⏳ Craft Time — ใช้เวลา craft_time_days · Progress แสดงบน panel | ⏳ |
| A5-4 | 💰 Price Boost — ของแปรรูปขายได้ 2–3× ราคาวัตถุดิบดิบ · ราคาจาก CraftingRecipes.csv | ⏳ |
