# 🎨 Fantasy Merchant — UI Polish & Onboarding Design
### ฉบับรวม | Version 1.3 | อัปเดต: 2026-05-20
> รวม: UI_Feedback_Polish_Design_v2.2 + ONBOARDING_Design_and_Plan + **Dialog ครบทุก System**
> อ้างอิง: `MASTER_Overview_UPDATED_Rev3.md` · Build Order ① → ⑧
> **ตาราง ID / ราคา / buff / synergy (แผน data):** [`Building_Catalog_Data_Spec_v1_0.md`](Building_Catalog_Data_Spec_v1_0.md) — ยังไม่ลง runtime

---

## 📑 สารบัญ

**ส่วนที่ 0 — Data อาคาร (แผน · ไม่ใช่โค้ด)**
- [Building Catalog Data Spec](Building_Catalog_Data_Spec_v1_0.md) — AM001–AM010 · ร้าน · Synergy · caps · **ราคาซื้อ–ขาย / ROI**

**ส่วนที่ 1 — UI Polish (M1–M4)**
- [M1: Core Feel](#m1-core-feel) — Item Pickup · Interaction Hints · Boss Victory · Buff Toast
- [M2: City Clarity](#m2-city-clarity) — Building Info · City Buff Reminder · Production Popup
- [M3: Strategic Depth](#m3-strategic-depth) — Synergy · Buff Stack Cap Dialogue
- [M4: Polish & QoL](#m4-polish--qol) — Durability · Daily Summary · Misc

**ส่วนที่ 2 — Onboarding (§OB1–OB6)**
- [Philosophy](#onboarding-philosophy) — 3 หลักการ
- [Day Unlock Curve](#day-unlock-curve-วันที่-114) — Act 1–4
- [§OB1: First Session Guide](#ob1--first-session-guide)
- [§OB2: UI Gate System](#ob2--progressive-ui-gatekeeper)
- [§OB3: Phase Unlock Popup](#ob3--phase-unlock-popup-triggers)
- [§OB4: Contextual Hints](#ob4--contextual-hint-labels)
- [§OB5: Day-Gate Resolver](#ob5--day-gate-unlock-hooks)
- [§OB6: Full Regression](#ob6--full-onboarding-regression)

**ส่วนที่ 3 — Dialog Master Pool**
- [Boss Victory Dialogs](#boss-victory-dialog-pool)
- [Buff Stack Cap Dialogs](#buff-stack-cap-dialog-pool-ทุกอาคาร)
- [Synergy Dialogs](#synergy-dialog-pool)
- [Onboarding Guide Texts](#onboarding-guide-text--ข้อความ-ui)
- [Phase Unlock Messages](#phase-unlock-popup-messages)
- [Daily Summary Edge Case Messages](#daily-summary-edge-case-messages)
- [NPC Relationship Milestones](#npc-relationship-milestone-dialogs)
- [Misc Popup Messages](#misc-popup-messages)

---

# ส่วนที่ 1 — UI Polish

## M1: Core Feel

> เป้าหมาย: ผู้เล่นรู้ว่าได้อะไร ทำอะไรได้ และรู้สึก rewarded ตั้งแต่นาทีแรก

---

### M1-T1 — Item Pickup Popup

**Layout:**
```
┌──────────────────────┐
│  🗡️  ดาบเหล็กกล้า   │
│     +1  (Common)     │
│     ขาย: 50G         │
└──────────────────────┘
```

**Rarity Colors:**

| Rarity | สีข้อความ | สีขอบ | Duration |
|--------|----------|-------|---------|
| Common | ⬜ เทา | เทา | 1.5s |
| Uncommon | 🟩 เขียว | เขียว | 1.5s |
| Rare | 🟦 น้ำเงิน | น้ำเงิน | 1.5s |
| Epic | 🟪 ม่วง | ม่วง | 1.5s |
| Legendary | 🟨 ทอง | ทอง (มีประกาย) | 3s + Bounce |
| BossHeart | ❤️ แดง | แดง Pulse | 4s + Sound |

**กรณีพิเศษ — กระเป๋าเต็ม:**
```
┌──────────────────────────┐
│  ⚠️ กระเป๋าเต็มแน่ะ!    │
│  ดาบเหล็กกล้า หล่นพื้น  │
│  [เปิดกระเป๋า] [ทิ้งไว้] │
└──────────────────────────┘
```

**กรณีพิเศษ — BossHeart:**
```
┌──────────────────────────────┐
│  💗 หัวใจบอส!               │
│  ใช้ปลูก MagicFruit          │
│  หรือคราฟ กรรไกรทอง         │
│  [ดูสูตร]                   │
└──────────────────────────────┘
```

**กรณีพิเศษ — MagicFruit:**
```
┌──────────────────────────────┐
│  🌟 ผลไม้เวทมนตร์!          │
│  ผลหายากมาก — ราคา 200G     │
└──────────────────────────────┘
```

**Toast Queue Policy (ใช้กับทุก popup/toast ในเกม):**

| กฎ | รายละเอียด |
|----|-----------|
| Max บนจอ | 4 toast พร้อมกัน (นับรวมทุกระบบ) |
| เกิน 4 | queue ไว้ แสดงต่อเมื่ออันบนสุดหายไป |
| Priority | BossHeart > Legendary > Rare > อื่นๆ |
| Queue เต็ม | ตัดอัน Priority ต่ำสุดออก |

---

### M1-T2 — Interaction Hints [E / F]

แสดง hint เมื่อฮีโร่เข้าใกล้ object ทุกชนิด — **ไม่มีข้อความยาว มีแค่ปุ่ม + action 1 คำ**

| Object | ปุ่ม | Label |
|--------|------|-------|
| NPC ทั่วไป | [E] | "คุย" |
| ร้านค้า | [E] | "ซื้อขาย" |
| Chest / ไอเทมพื้น | [F] | "เก็บ" |
| ต้นไม้ / ผัก | [F] | "เก็บเกี่ยว" |
| เตียงนอน | [E] | "นอนหลับ" |
| Gate ไป Lake | [E] | "ไปทะเลสาบ — ตกปลา" |
| Gate ไป Dungeon | [E] | "เข้า Dungeon — ต้องมีฮีโร่" |
| MikChang | [E] | "ร้านระบบสาธารณูปโภค" |
| Utility Building | [E] | "อัปเกรดระบบ" |
| Economy Dashboard | [L] | "ดูภาพรวมเศรษฐกิจเมือง" |
| Fishing Spot | [F] | "ตกปลา" |
| อาคารเมือง | [E] | "ดูข้อมูล" |

---

### M1-T3 — Boss Victory Panel + Hero Dialogue

**Layout:**
```
╔══════════════════════════════════════╗
║  ⚔️  ชนะแล้ว!                       ║
║  [ชื่อบอส] พ่ายแพ้                  ║
║  ══════════════════════════════════  ║
║                                      ║
║  🎁 ของที่ได้รับ:                    ║
║  • [ไอเทม 1] ×N                     ║
║  • [ไอเทม 2] ×N                     ║
║  • Gold: +XXX G                      ║
║                                      ║
║  💬 "[Dialog ฮีโร่สุ่มจาก pool]"   ║
║                                      ║
║         [รับรางวัล ✓]               ║
╚══════════════════════════════════════╝
```

→ Dialog pool ดูได้ที่ [ส่วนที่ 3 — Boss Victory Dialog Pool](#boss-victory-dialog-pool)

---

### M1-T4 — Buff Notification Toast

**Toast Apply:**
```
╔══════════════════════════╗
║  ✨ [ชื่อ Buff] ใช้งาน!  ║
║  ATK +16% · 24 ชม.       ║
╚══════════════════════════╝
```

**Toast Expire:**
```
╔══════════════════════════╗
║  ⏰ [ชื่อ Buff] หมดแล้ว  ║
╚══════════════════════════╝
```

**Stack Count:**
```
╔══════════════════════════╗
║  📊 ATK Buff ×2          ║
║  ตอนนี้: +32%            ║
╚══════════════════════════╝
```

---

## M2: City Clarity

> เป้าหมาย: ผู้เล่นเข้าใจเมืองของตัวเอง รู้ว่า Buff ใด Active อยู่  
> ข้อมูลอาคารใน panel (ราคา · OPEX · buff): [`Building_Catalog_Data_Spec_v1_0.md`](Building_Catalog_Data_Spec_v1_0.md)  
> **ราคาซื้อ–ขาย · ROI · ซื้อซ้ำเพื่อ cap · ข้อความร้าน:** สเปก § **💰 ออกแบบราคาซื้อ–ขาย สวนสนุก**

---

### M2-T1 — Building Info Panel (Generic)

```
┌──────────────────────────────────────────┐
│  [ไอคอน]  ชื่ออาคาร  (ID: XXXXX)        │
│  หมวด: [ชื่อหมวด]  |  พื้นที่: NxN      │
│  ══════════════════════════════════════  │
│                                          │
│  📊 สถานะอาคาร                           │
│  • สถานะ: เปิดทำการ / หยุดซ่อม          │
│  • ความทนทาน: ████████░░  80/100        │
│  • Sentiment: ★★★★☆  (20)              │
│  • Carbon: [ต่ำ/กลาง/สูง]              │
│                                          │
│  💰 รายได้ / ผลผลิต                      │
│  • [รายละเอียดตามหมวด]                  │
│                                          │
│  ✨ Effect / City Buff                   │
│  • [รายละเอียดตามหมวด]                  │
│                                          │
│  🔼 Upgrade                              │
│  • [ราคา Upgrade ถัดไป หรือ MAX]        │
│                                          │
│  OPEX: X Gold/ชม.   ขายคืน: X,XXX G    │
│  [อัปเกรด]  [ขายคืน 50%]  [ปิด]        │
└──────────────────────────────────────────┘
```

**ราคา / ร้าน (สวนสนุก AM001–AM010):** แสดง `ซื้อ` · `ขายคืน (50%)` · `สุทธิ/ชม.` · `ปลดล็อก Lv.` · `ซื้อซ้ำได้สูงสุด N หลัง` ตาม [`Building_Catalog_Data_Spec_v1_0.md`](Building_Catalog_Data_Spec_v1_0.md) § 💰

**Tab ใน Panel:**
- `[สถานะ]` `[รายได้]` `[✨ Synergy]` *(Synergy tab auto-show เมื่อมี pair)*

---

### M2-T2 — City Buff Reminder

แสดงเมื่อฮีโร่เข้าโซนเมือง — **ครั้งเดียวต่อ session**:

```
┌────────────────────────────────┐
│  🏙️ Buff ที่ Active ตอนนี้:   │
│  • ATK +16% (รถไฟเหาะ ×2)    │
│  • Happiness +10 (ม้าหมุน ×1) │
│  [ดู Dashboard]  [ปิด]         │
└────────────────────────────────┘
```

---

### M2-T3 — Production Item Pickup Popup

```
┌─────────────────────────────┐
│  🏭 [ชื่ออาคาร] ผลิตสำเร็จ! │
│  📦 [ชื่อไอเทม] ×N          │
│  [เก็บ]  [ดูสต็อก]          │
└─────────────────────────────┘
```

---

### M2-T4 — R&D Activate Popup

```
┌────────────────────────────────┐
│  🔬 [ชื่อ R&D] เปิดใช้งานแล้ว! │
│  ผลลัพธ์: [ชื่อ Buff/Effect]   │
│  ใช้งานได้: ถาวร / X ชั่วโมง  │
│  [รับทราบ]                     │
└────────────────────────────────┘
```

---

## M3: Strategic Depth

> เป้าหมาย: เพิ่ม layer กลยุทธ์ — ผู้เล่นรู้สึกว่าการวาง layout มีความหมาย

> 📌 **ตารางอาคาร + Synergy + cap เป้าหมาย:** ดู [`Building_Catalog_Data_Spec_v1_0.md`](Building_Catalog_Data_Spec_v1_0.md)  
> Dialog pool AM001–AM010 ด้านล่างสอดคล้อง cap ในสเปก (AM007–010 ยังไม่มีใน `BuildingDB.json` จนกว่า data pass P1)

---

### M3-T1 — Buff Stack Cap Dialogue

เมื่อ Stack ถึง Cap → แสดง Popup พิเศษ + Hero Dialogue

**Layout:**
```
╔══════════════════════════════════════════╗
║  🎉 [ชื่ออาคาร] ถึง Cap แล้ว!           ║
║  [Particle effect ตามอาคาร]              ║
║  ══════════════════════════════════════  ║
║  ✨ MAX Buff ปลดล็อก:                    ║
║  [ชื่อ Buff] [ค่า MAX] (Permanent)      ║
║                                          ║
║  💬 "[Dialog ฮีโร่สุ่มจาก pool]"       ║
║  [ยอดเยี่ยม!]                           ║
╚══════════════════════════════════════════╝
```

→ Dialog pool ดูได้ที่ [ส่วนที่ 3 — Buff Stack Cap Dialog Pool](#buff-stack-cap-dialog-pool-ทุกอาคาร)

---

### M3-T2 — Building Synergy System + Notification

**Synergy Activate Toast:**
```
╔══════════════════════════════════════╗
║  ✨ Synergy ปลดล็อก!                ║
║  "[ชื่อ Synergy]"                   ║
║  [อาคาร A] ↔ [อาคาร B]             ║
║  โบนัส: [รายละเอียด Buff]           ║
╚══════════════════════════════════════╝
```

**Synergy Deactivate Toast:**
```
╔══════════════════════════════════════╗
║  💔 Synergy หาย!                    ║
║  "[ชื่อ Synergy]" ปิดการทำงาน       ║
║  เหตุผล: [ขายอาคาร / อาคารพัง]     ║
╚══════════════════════════════════════╝
```

→ Dialog pool ดูได้ที่ [ส่วนที่ 3 — Synergy Dialog Pool](#synergy-dialog-pool)

---

### M3-T3 — Synergy Tab ใน Building Info Panel

```
│  ✨ Synergy ที่ Active:              │
│  • "วันหยุดสมบูรณ์แบบ" 🎉           │
│    ↔ ร้านอาหาร (ระยะ: 3 tiles)      │
│    รายได้รวม +25%                    │
│                                      │
│  🔍 Synergy ที่ยังไม่ Active:       │
│  • "สวนสนุกแห่งความกล้า"            │
│    ต้องการ: Theme Park (AM006)       │
│    [ดูวิธีปลดล็อก]                  │
```

---

### M3-T4 — Synergy Map Overlay

```
🗺️ City Map — Synergy View  [✅ แสดง Synergy]

[🎢]════════[🍽️]  ✨ วันหยุดสมบูรณ์แบบ +25%
[🏠]════════[☕]   ✨ ย่านอยู่อาศัยอบอุ่น +20%
[🏭]  ···  [💧]  ⚠️ ใกล้แต่ไม่ถึงระยะ

เส้นทึบ = Synergy Active ✨
เส้นประ = ใกล้แต่ยังไม่ถึง 5 tiles ⚠️
```

---

## M4: Polish & QoL

> เป้าหมาย: เสริมประสบการณ์ ป้องกัน confusion ใน edge case

---

### M4-T1 — Building Durability Warning

**Icon บนอาคาร** เมื่อ < 30%:
```
⚠️ [บนอาคาร]
```

**Toast:**
```
╔══════════════════════════════╗
║  ⚠️ [ชื่ออาคาร] ใกล้พัง!   ║
║  ความทนทาน: 22/100          ║
║  ซ่อมก่อน Synergy หาย       ║
║  [ซ่อมเลย]  [ทีหลัง]        ║
╚══════════════════════════════╝
```

**เมื่อพัง (Durability = 0):**
```
╔══════════════════════════════╗
║  💥 [ชื่ออาคาร] หยุดทำงาน! ║
║  Synergy หาย: [ชื่อ Synergy] ║
║  [ซ่อมตอนนี้]               ║
╚══════════════════════════════╝
```

---

### M4-T2 — Daily Summary Edge Cases

**วันที่ไม่มีรายได้:**
```
เฮ้ วันนี้ไม่ได้ตังค์เลยนะ... 🥲
ไม่เป็นไร พรุ่งนี้สู้ใหม่!
```

**วันที่มี Blood Moon:**
```
🌕 คืน Blood Moon ผ่านไปแล้ว
มอนสเตอร์แกร่งขึ้น 50% — แต่ drop ดีขึ้นด้วย!
```

**วันที่ Synergy Break:**
```
⚠️ Synergy หายไปวันนี้:
• "[ชื่อ Synergy]" — [เหตุผล]
💡 ซ่อมอาคารหรือสร้างใหม่เพื่อคืน Synergy
```

---

### M4-T3 — NPC Relationship Milestone

→ Dialog pool ดูได้ที่ [ส่วนที่ 3 — NPC Relationship Milestone Dialogs](#npc-relationship-milestone-dialogs)

---

### M4-T4 — Animal Farm Produce Ready

```
╔══════════════════════════════╗
║  🐄 [ชื่อสัตว์] ผลิตแล้ว!  ║
║  🥛 นม ×3 รอเก็บอยู่นะ     ║
║  [เก็บเลย]  [ทีหลัง]        ║
╚══════════════════════════════╝
```

**หลายตัวพร้อมกัน:**
```
╔══════════════════════════════╗
║  🐄🐑🐔 สัตว์หลายตัวผลิตแล้ว║
║  รอเก็บ 3 รายการ             ║
║  [ดูฟาร์ม]                   ║
╚══════════════════════════════╝
```

---

### M4-T5 — Phase Unlock Notification

→ Messages ดูได้ที่ [ส่วนที่ 3 — Phase Unlock Popup Messages](#phase-unlock-popup-messages)

---

### M4-T6 — Eco City / Carbon Crisis Popup

**Carbon Crisis Warning:**
```
╔══════════════════════════════════╗
║  ☁️ วิกฤต Carbon!               ║
║  Carbon เกิน 80 — เมืองสกปรก   ║
║  Happiness ลดลง · Tourism หาย  ║
║  💡 สร้าง WT002/WT003 ด่วน!     ║
║  [ดู Eco Map]  [ทีหลัง]         ║
╚══════════════════════════════════╝
```

**Eco City Unlock:**
```
╔══════════════════════════════════╗
║  🌿 Eco City ปลดล็อก!           ║
║  Carbon ต่ำกว่า 20 ติดต่อ 3 วัน ║
║  โบนัส: Tourism +20% ถาวร        ║
║  [ยอดเยี่ยม!]                   ║
╚══════════════════════════════════╝
```

---

# ส่วนที่ 2 — Onboarding

## Onboarding Philosophy

```
1. "รู้สึกได้ก่อน เข้าใจทีหลัง"
   → ให้ผู้เล่น earn gold ก่อนที่จะรู้ว่า economy ทำงานยังไง

2. "Discovery > Tutorial"
   → ผู้เล่นค้นพบเองดีกว่าถูกบอก
   → ใช้ InteractionHintUI [E/F] แทน popup อธิบาย

3. "One new thing per day"
   → แต่ละวัน in-game เปิดระบบใหม่แค่ 1 อย่าง
   → ระบบเก่าต้องรู้สึก comfortable ก่อนเพิ่มใหม่
```

> **หลักการ:** Onboarding ไม่ใช่ Tutorial popup — มันคือ **การออกแบบ unlock curve** ที่ค่อยๆ เปิดระบบทีละชั้น ให้ผู้เล่นรู้สึกว่าตัวเองฉลาด ไม่ใช่รู้สึกว่าถูกสอน

---

## Day Unlock Curve (วันที่ 1–14)

> 1 วัน game = 24 นาที real (TimeScale 60×)
> ตัวเลขวันเป็น soft gate — trigger จาก **action** ไม่ใช่ timer

### 🌱 Act 1 — "รู้จักโลก" (Day 1–3)

| วัน | ระบบที่เปิด | Trigger | ซ่อนอะไรไว้ก่อน |
|-----|-----------|---------|----------------|
| 1 | Farm + Sleep + Save | เริ่มเกม | ทุกอย่างอื่น |
| 1 | Forest (เก็บไม้/หิน) | ออกจากบ้านครั้งแรก | Dungeon, City, Lake |
| 2 | ร้านค้าแรก (1 ร้าน) | ขาย item ครั้งแรก | อีก 13 ร้าน |
| 3 | Hero slot 1 | นอนหลับวันที่ 2 | Roster swap, grade |

**UI ที่ active:** `InteractionHintUI [E/F]` เท่านั้น
**ซ่อน:** Economy Dashboard `[L]` · Dungeon · Lake · Utility · City Pad

### 🏙️ Act 2 — "สร้างฐาน" (Day 4–7)

| วัน | ระบบที่เปิด | Trigger |
|-----|-----------|---------|
| 4 | City Pad (1 slot แรก) + Building Info Panel | หลังได้ gold 500G แรก |
| 4 | Item Pickup Popup | drop item ครั้งแรกในเมือง |
| 5 | Lake + Fishing | ค้นพบ gate ไป Lake |
| 5 | Noland Shop | ตกปลาได้ครั้งแรก |
| 6 | Dungeon F1 เท่านั้น | สร้างอาคารแรกในเมือง |
| 7 | Daily Summary (เต็ม) | นอนครบ 7 วัน |

**UI ที่ unlock:** Item Pickup Popup · Building Info Panel (basic) · Boss Victory Panel

### 📊 Act 3 — "เข้าใจเศรษฐกิจ" (Day 8–14)

| วัน | ระบบที่เปิด | Trigger |
|-----|-----------|---------|
| 8 | Economy Dashboard `[L]` | มีอาคาร 3+ หลัง |
| 9 | Utility UT001 (ไฟฟ้า) T1 | MikChang ปรากฏตัว |
| 10 | Buff Notification Toast | Buff แรก apply |
| 11 | Dungeon F2–F3 | Clear F1 boss |
| 12 | Utility UT002 (สุขาภิบาล) | สร้าง UT001 แล้ว |
| 14 | Night Market | UT001 T1 active + กลางคืน |

**UI ที่ unlock:** Buff Toast · City Buff Reminder · Phase Unlock Popup

### ⚔️ Act 4 — "ผู้เล่นเป็นใหญ่" (Day 15+)

ระบบที่เหลือทั้งหมดเปิดตาม progression ปกติ:
Utility UT003/UT004 · Building Synergy · Dungeon F4–F10 · Loan · Raids · Buff Stack Cap · Seasonal Events

---

## §OB1 — First Session Guide

**ไฟล์ใหม่:** `FirstSessionGuide.cs`
**Hook:** `GameBootstrapper.cs` → `FirstSessionGuide.Initialize()` if first time เท่านั้น

```
State: FARM_INTRO
  → [E] hint ที่ต้นไม้/ผักแรก
  → เก็บได้ → "✓ เก็บไอเทมได้แล้ว!" เล็กๆ มุมจอ
  → → SELL_INTRO

State: SELL_INTRO
  → Arrow indicator ชี้ไปร้านค้าที่ใกล้ที่สุด
  → ขายได้ครั้งแรก → "✓ ขายได้! Gold +[N]G"
  → → SLEEP_INTRO

State: SLEEP_INTRO
  → Arrow indicator ชี้ไปเตียง
  → นอน → Guide จบ Act 1
  → → DONE
```

**กฎ:** ไม่มีข้อความยาว · ข้ามได้เสมอ (กด [Esc] หรือรอ 10 วินาที)

→ ข้อความ Guide แต่ละ state ดูได้ที่ [ส่วนที่ 3 — Onboarding Guide Text](#onboarding-guide-text--ข้อความ-ui)

---

## §OB2 — Progressive UI Gatekeeper

**ไฟล์ใหม่:** `OnboardingUIGatekeeper.cs`
**วิธี:** เพิ่ม component นี้ที่ UI prefab แต่ละชิ้น — `SetActive` / `interactable` เท่านั้น ไม่แตะ logic

| UI Element | ซ่อนไว้จนกว่า |
|-----------|-------------|
| Economy Dashboard `[L]` button | มีอาคาร 3+ หลัง |
| Utility tab ใน City | MikChang ปรากฏตัว (Day 9) |
| Dungeon floor selector F2+ | Clear F1 boss |
| Synergy tab ใน Building Info | สร้างอาคาร 2 หลังที่มี pair |
| Raid alert UI | City มีอาคาร 5+ หลัง |

---

## §OB3 — Phase Unlock Popup Triggers

**ใช้ไฟล์:** `PhaseUnlockPopup.cs` จาก M4-T5

```
┌──────────────────────────────┐
│  🆕 ปลดล็อกแล้ว: ทะเลสาบ    │
│  ตกปลา · ขาย · อัปเกรด      │
│  [ไปดู]  [ทีหลัง]            │
└──────────────────────────────┘
```

**Triggers:**

| Event | Source | Message |
|-------|--------|---------|
| ครั้งแรกไป Lake | `LakeNavContext.OnEnterLake` | "ปลดล็อกแล้ว: ทะเลสาบ — ตกปลา" |
| Dungeon F1 เปิด | `DungeonProgressManager.OnFloorUnlocked(1)` | "ปลดล็อกแล้ว: Dungeon Floor 1" |
| Dashboard เปิด | `OnboardingUIGatekeeper.OnDashboardUnlocked` | "ปลดล็อกแล้ว: แผงเศรษฐกิจ [กด L]" |
| MikChang ปรากฏ | `UtilitiesManager.OnFirstUtilityUnlocked` | "ปลดล็อกแล้ว: ระบบสาธารณูปโภค" |
| Night Market | `NightMarketController.OnFirstOpen` | "ปลดล็อกแล้ว: ตลาดกลางคืน 21:00–05:00" |

→ ข้อความเต็ม ดูได้ที่ [ส่วนที่ 3 — Phase Unlock Popup Messages](#phase-unlock-popup-messages)

---

## §OB4 — Contextual Hint Labels

**แตะเฉพาะ:** `InteractionHintUI.cs` — เพิ่ม `contextLabel` field

ดู label ทั้งหมดได้ที่ตารางใน [M1-T2](#m1-t2--interaction-hints-e--f)

---

## §OB5 — Day-Gate Unlock Hooks

**ไฟล์ใหม่:** `OnboardingDayGateResolver.cs`
**Hook:** `DailyCycleSystem.cs` → `OnboardingDayGateResolver.OnDayAdvanced(day)` เท่านั้น

| Day | Action |
|-----|--------|
| 4 | City Pad slot 1 เปิด + Building Info Panel แสดง |
| 9 | Utility tab ปรากฏ + MikChang spawn |
| 14 | Night Market เปิดได้ (ถ้า condition ครบ) |

---

## §OB6 — Full Onboarding Regression

Full session Day 1–14: ทุก unlock trigger ถูกต้องตามลำดับ · ผู้เล่นไม่เห็น Dashboard / F2+ / Utility ก่อนกำหนด · Console ไม่มี Error ตลอด session

---

# ส่วนที่ 3 — Dialog Master Pool

> ทุก dialog เขียนให้ **สนุก เฮฮา ฮา** — Hero รู้สึกมีบุคลิก ไม่ใช่แค่ตัวแทนผู้เล่น
> Dialog ทุกอัน **สุ่ม** จาก pool — ห้ามขึ้นซ้ำกัน 2 ครั้งติดกัน

---

## Boss Victory Dialog Pool

### ทั่วไป (ใช้กับบอสทุกตัว — สุ่ม 1 จาก 5)

```
1. "เสร็จแล้ว! ถัดไปใครมาก็ไม่กลัว! 💪"
2. "ฮ่าๆ มันท่าจะไม่ได้ฝึกมาดีพอนะเนี่ย"
3. "โอ๋... บอสน่าสงสารจัง ไว้คราวหน้ามาแก้แค้นได้นะ (ถ้ามีคราวหน้า)"
4. "เลือดเปื้อนหมดเลย แต่ก็คุ้ม!"
5. "สรุปคือ... เราชนะ ใช่มั้ย? ดีมาก กลับบ้านกินข้าวได้แล้ว"
```

### บอส Floor 1 — Slime King (สุ่ม 1 จาก 4)

```
1. "เอาชนะสไลม์ได้แล้ว... นี่มันระดับ beginner หรือยังไงวะ"
2. "ชนะสไลม์ฉลองได้มั้ยนะ? ฉลองได้ สไลม์มันก็บอสนะ!"
3. "ทำไมสไลม์มันถึงใหญ่ขนาดนั้น ใครให้กินปุ๋ย?"
4. "เหนื่อยแป๊บนึงนะ... สไลม์มันเหนียวมากกกก"
```

### บอส Floor 3 — Goblin Chief (สุ่ม 1 จาก 4)

```
1. "หัวหน้าโกบลินตายแล้ว ลูกน้องมันจะเกษียณกันหมดเลยมั้ยนะ"
2. "โกบลินหัวใหญ่ขนาดนี้ แต่ฉลาดน้อยจริงๆ"
3. "สงสารหัวหน้าโกบลิน... ไม่ได้เลือกเกิดหรอก"
4. "เอาหมวกมันมาใส่เลยดีกว่า ดูน่ากลัวดี!"
```

### บอส Floor 5 — Orc Warchief (สุ่ม 1 จาก 4)

```
1. "ออร์กตัวใหญ่แบบนั้นก็ยังสู้ไม่ได้เลย ขำมาก"
2. "กลิ่นมันแรงมากนะ ชนะแล้วก็ยังหาย ไปอาบน้ำก่อนดีกว่า"
3. "Warchief หรอ? วันนี้ก็แค่ Warlost"
4. "แข็งแกร่งดีนะ แต่ก็ไม่พอหรอก ฮา!"
```

### บอส Floor 7 — Elemental Lord (สุ่ม 1 จาก 4)

```
1. "ไฟ น้ำ ดิน ลม... เอาชนะหมดเลย ฉันเก่งจริงๆ นะเนี่ย"
2. "Elemental Lord ตายไปแล้ว โลกจะสมดุลมั้ยนะ?"
3. "นึกว่าจะยากกว่านี้ หน้าตาน่ากลัวแต่ฮาจริงๆ"
4. "เอ้อ... ไฟมันร้อนมาก คราวหน้าเอาน้ำแข็งมาด้วย"
```

### บอส Floor 9 — Phantom Guardian (สุ่ม 1 จาก 4) — PlanA

```
1. "ผีสิ... ฉันชนะผีได้ด้วย เขียนใส่ CV ได้เลยมั้ย?"
2. "Guardian ของ Dungeon ชั้น 9 ตายไปแล้ว ใครจะมาเฝ้าแทนนะ"
3. "ผีร้องเสียงน่ากลัวมาก แต่สู้จริงๆ ก็แค่นี้เอง"
4. "ฉันไม่เชื่อผี แต่ตอนนี้... ฉันเพิ่งฆ่าผีไปนะ ขอประมวลผลแป๊บนึง"
```

### บอส Floor 10 — Dungeon Final Boss (สุ่ม 1 จาก 5) — PlanA

```
1. "ชั้น 10!! ทำได้แล้ว! ใครจะเชื่อว่าเราทำได้!! 🎉🎉🎉"
2. "Dungeon สุดท้ายของ Fantasy Merchant ผ่านแล้ว ปาร์ตี้ได้เลย!"
3. "10 ชั้น... หนักมาก แต่สนุกที่สุดในชีวิต ขอบคุณ Dungeon นะ"
4. "ตอนนี้รู้สึกยังไง? รู้สึกว่า... ต้องไปสร้างเมืองต่อแล้วล่ะ ฮา"
5. "บอสสุดท้ายแพ้แล้ว เกมนี้จบจริงๆ หรือเปล่า? (ไม่จบหรอก ยังมีเมืองรอสร้างอยู่)"
```

---

## Buff Stack Cap Dialog Pool (ทุกอาคาร)

> แสดงเมื่อ Stack ถึง Cap — ต้องรู้สึก **EPIC + ฮา**

### 🎠 AM001 ม้าหมุน — Cap ×4 หลัง | Happiness +20 MAX
*โทน: อบอุ่น / เอ็นดู | Particle: ชมพูทอง*

```
1. "ม้าหมุนสี่ตัว!! ใครจะมาสวนสนุกเราทีหลังร้องไห้เพราะ Happiness ล้น ฮาๆ"
2. "เด็กๆ ทั้งเมืองร้องว่า 'ม้าหมุนอีก!!' — และ MAX Happiness ก็มาแล้ว 🎠✨"
3. "สี่หลัง สี่ความสุข สี่เท่า... ฉันก็แฮปปี้ด้วยนะ"
4. "ม้าหมุนตัวที่ 4 วน... ความสุขเมืองเราวนตามไปด้วย MAX!"
5. "Happiness +20 MAX! ทุกคนในเมืองยิ้มตลอดเวลา ฉันต้องยิ้มตามบ้างมั้ยนะ"
```

### 🎢 AM002 รถไฟเหาะ — Cap ×2 หลัง | ATK +16% MAX
*โทน: ตื่นเต้น / พร้อมรบ | Particle: แดงส้ม*

```
1. "รถไฟเหาะสองลำ!! ฮีโร่เราได้ฝึกก่อนไปรบทุกเช้าเลย ATK +16% MAX 💪🔥"
2. "ความเร็วของรถไฟเหาะกลายมาเป็น ATK!! ศัตรูระวังตัวด้วยนะ!"
3. "สองลำ สองครั้ง สองเท่าของความดุร้าย — ใครจะสู้กับฮีโร่เราได้!?"
4. "เสียงรถไฟเหาะ 'วู้ว!' กลายมาเป็นเสียงฮีโร่ฟาดศัตรู ✨"
5. "ATK MAX แล้ว! ตอนนี้ Dungeon ชั้นไหนก็ไปได้ 😤"
```

### 👻 AM003 บ้านผีสิง — Cap ×3 หลัง | Crit Rate +15% MAX
*โทน: ลึกลับ / เสียดสี | Particle: ม่วงผี*

```
1. "สามหลัง... ผีในเมืองเรามากพอแล้ว Crit Rate +15% MAX 👻✨"
2. "เพื่อนบ้านร้องขอย้ายบ้านเพราะผีเยอะเกินไป แต่ฮีโร่เรา Crit ทุกครั้งเลยนะ"
3. "ผีหัวเราะ ฮีโร่หัวเราะ ศัตรูร้องไห้ — Crit MAX!"
4. "บ้านผีสิงสามหลัง... ประชากรผีมากกว่าประชากรจริงแล้วมั้ยนะ 👻👻👻"
5. "ลึกลับ ลึกลับ ลึกลับ... และก็ CRITICAL HIT ทุกที! ฮา"
```

### 🎡 AM004 Ferris Wheel — Cap ×2 หลัง | Stamina Regen +20 MAX
*โทน: ผ่อนคลาย / โรแมนติก | Particle: ฟ้าทอง*

```
1. "วงล้อสองวง หมุนช้าๆ ใต้แสงพระจันทร์... Stamina Regen +20 MAX 🎡💫"
2. "ขึ้น Ferris Wheel สองลำ แล้วลงมาพักได้ตลอดเวลา เหนื่อยก็ฟื้นเร็ว!"
3. "โรแมนติกมาก สองล้อ สองหัวใจ Stamina ล้น ✨"
4. "เมืองเราสวยมากตอนกลางคืน มองจาก Ferris Wheel สองอัน Stamina ฟื้นคืนทุกวิ"
5. "MAX Stamina Regen! ฮีโร่เราไม่รู้จักเหนื่อยอีกต่อไปแล้ว 💪"
```

### 🌊 AM005 Water Park — Cap ×1 หลัง | ATK+5% DEF+5% Stamina+15% Triple Buff
*โทน: ตื่นเต้น / ยิ่งใหญ่ | Particle: น้ำทะเล*

```
1. "WATER PARK สร้างแล้ว!! Triple Buff: ATK DEF Stamina ขึ้นพร้อมกัน!! 🌊💥"
2. "น้ำเย็นๆ วันสนุกๆ และ Buff สามอย่างพร้อมกัน นี่คือสวรรค์ของนักสู้!"
3. "เมืองเราตอนนี้มีสระว่ายน้ำยักษ์แล้ว ฮีโร่ไปว่ายน้ำ แล้วออกมาแข็งแกร่งกว่าเดิม 🏊"
4. "Triple Buff!! ไม่มีใครหยุดเราได้แล้ว! น้ำในเมืองมีพลัง!!"
5. "ATK+5% DEF+5% Stamina+15%... นับว่าสระว่ายน้ำนี้คุ้มค่าที่สุดในประวัติศาสตร์ 😤"
```

### 🎪 AM006 Theme Park — Cap ×1 หลัง | ALL Stats +10% MAX
*โทน: ซาบซึ้ง / สุดยอด | Particle: Firework ทั้งเมือง*

```
1. "THEME PARK !! 🎆🎇 ALL STATS +10% MAX!! เมืองเรากลายเป็นตำนานแล้ว!!!"
2. "สวนสนุกสุดยอดสร้างแล้ว! ทุก Stat ขึ้น +10%... ฉันแทบไม่เชื่อตัวเอง 🎪✨"
3. "Firework ทั้งเมือง!! ทุกคนออกมาฉลอง! ALL STATS MAX — นี่คือจุดสูงสุด!"
4. "Theme Park = ความฝันของทุกคน และวันนี้ความฝันนั้นเป็นจริงแล้ว 🎢🎡🎠"
5. "เมืองเรามี Theme Park แล้ว!! ใครจะไม่อยากอยู่ที่นี่บ้าง?! +10% ทุกอย่าง!!"
```

### 🎭 AM007 โรงละครกลางแจ้ง — Cap ×2 หลัง | Tourism +30% MAX
*โทน: ภูมิใจ / หรูหรา | Particle: ม่วงทอง + Confetti*

```
1. "โรงละครสองแห่ง!! นักท่องเที่ยวแห่กันมาดูการแสดง Tourism +30% MAX 🎭✨"
2. "ม่านปิด ม่านเปิด... และ Tourism ของเมืองเราก็เปิดรับนักท่องเที่ยวเต็มที่แล้ว!"
3. "เสียงปรบมือดังก้องทั้งเมือง โรงละครสองแห่ง พิสูจน์แล้วว่าเราเป็นเมืองวัฒนธรรม"
4. "Culture ของเมืองเราระดับ 5 ดาว Tourism MAX! ใครๆ ก็อยากมาเที่ยว 🎭🌟"
5. "การแสดงสองเวที สองคืน... Tourism ล้น กระเป๋าตัง เต็ม!"
```

### 🏟️ AM008 สนามกีฬาประลอง — Cap ×2 หลัง | DEF +20% MAX
*โทน: มั่นใจ / แกร่ง | Particle: น้ำเงินเงิน + เสียงเชียร์*

```
1. "สนามกีฬาสองสนาม!! ฮีโร่เราฝึกจนเกราะหนาเป็นพิเศษ DEF +20% MAX 🛡️💪"
2. "เสียงเชียร์จากสนามดังก้อง... และศัตรูก็โจมตีไม่ทะลุแล้ว!"
3. "DEF MAX แล้ว! ตอนนี้โจมตีฉันได้เลย ฉันจะยืนเฉยๆ (ลองดูก็ได้)"
4. "สองสนาม สองดีกรีของความแข็งแกร่ง ฮีโร่เราเป็นกำแพงที่มีชีวิต!"
5. "นักกีฬาของเมืองฝึกหนัก ฮีโร่ก็แข็งขึ้นตาม — สนามกีฬาคุ้มค่ามาก 🏟️"
```

### 🦁 AM009 สวนสัตว์ — Cap ×2 หลัง | Happiness +20 MAX
*โทน: อ่อนโยน / อบอุ่น | Particle: เขียวทอง + เสียงเด็ก*

```
1. "สวนสัตว์สองแห่ง!! เสียงเด็กๆ ร้องกรี๊ดดัง Happiness +20 MAX 🦁🐘"
2. "สิงโต ช้าง ยีราฟ... สองสวน ความสุขสองเท่า ทั้งเมืองยิ้มกว้างมาก!"
3. "เด็กๆ ชอบสัตว์ ผู้ใหญ่ก็ชอบ Happiness MAX ใครก็มีความสุขในเมืองนี้ 🦁💕"
4. "สวนสัตว์ทำให้คนรู้สึกเชื่อมโยงกับธรรมชาติ... และก็ทำให้ Happiness ล้น 🌿"
5. "Animal lover alert!! สองสวนสัตว์ = MAX Happiness ทั้งเมืองมีความสุขพร้อมกัน!"
```

### 🕹️ AM010 อาเขตเกม — Cap ×2 หลัง | Speed +16% Cooldown −10% MAX
*โทน: เท่ / ฮา | Particle: ฟ้าไซเบอร์ + 8-bit sound*

```
1. "อาเขตสองแห่ง!! Speed +16% Cooldown -10% MAX — ตอนนี้ฮีโร่เราเร็วแบบ pixel art!! 🕹️⚡"
2. "8-bit music เปิดเต็มที่!! เร็วขึ้น สกิลเย็นเร็วขึ้น เล่นเกมเร็วขึ้น ทุกอย่างเร็ว!!"
3. "Insert Coin... MAX Speed Unlocked! ศัตรูยังตามฮีโร่เราไม่ทัน ฮ่าๆ"
4. "อาเขตสองแห่ง ฮีโร่เราเล่นเกมจนเร็วกว่าปกติ 16% นี่มันไม่ยุติธรรมเลยนะ 😎"
5. "HIGH SCORE! Speed MAX Cooldown MAX — ฮีโร่เราโกงเกมโดยใช้อาเขตจริงๆ 🕹️✨"
```

---

## Synergy Dialog Pool

> แสดงเมื่อ Synergy Activate/Deactivate — ฮีโร่ speech bubble

### Synergy Activate (สุ่ม 1 จาก 5)

```
1. "เฮ้! สองอาคารนี้เข้ากันดีมากเลย ใครจะรู้ว่า layout มีผลขนาดนี้!"
2. "Synergy! อาคารสองหลังนี้ชอบกันแล้ว โบนัสมาด้วย 💕"
3. "ว้าว! วางไว้ใกล้กัน แล้วมันทำงานร่วมกัน ฉลาดมากเลยนะเมืองเรา"
4. "ยินดีด้วย! สองอาคารนี้พร้อมทำงานคู่กันแล้ว ✨"
5. "เมืองเราดีขึ้นเรื่อยๆ นะ! Synergy ปลดล็อกแล้ว!"
```

### Synergy Deactivate — อาคารถูกขาย (สุ่ม 1 จาก 4)

```
1. "เฮ้... ขายอาคารไปแล้ว Synergy หายด้วย เสียดายนะ 😔"
2. "คู่หูแยกทางกันแล้ว Synergy ปิด แต่เงินได้คืนก็ดีนะ"
3. "Synergy หายไปแล้ว... ถ้าอยากได้คืนก็สร้างใหม่ได้นะ!"
4. "โอ้ขายแล้วหรอ? Synergy หายไปด้วยเลย ไม่เป็นไร ยังสร้างได้ใหม่"
```

### Synergy Deactivate — อาคารพัง (สุ่ม 1 จาก 4)

```
1. "อาคารพังแล้ว Synergy หายไปด้วย ซ่อมเร็วๆ นะ!"
2. "ซ่อมอาคารก่อนนะ Synergy รอคืนมาอยู่ 🔨"
3. "โอ๊ย อาคารพัง! Synergy หาย ซ่อมแล้วมันจะกลับมาเอง"
4. "ดูแลอาคารด้วยนะ พังแล้ว Synergy ก็หายตามด้วย 😅"
```

### Synergy พิเศษ — #9 บ้านผีสิง + Theme Park (Rare Synergy)

```
1. "สวนสนุกแห่งความกล้า!! บ้านผีสิง + Theme Park = Crit +18% ทะลุ Cap!!! 🎪👻🔥"
2. "RARE SYNERGY!!! นี่คือ Synergy ที่หายากที่สุดในเกม ทำได้ยังไง ฉันทึ่งมาก!!"
3. "ผี + สวนสนุก = ความกล้า MAX!! Crit Rate ทะลุ Cap แล้ว นี่คือสุดยอด!!"
4. "บ้านผีสิงกับ Theme Park... ใครคิดว่ามันจะ Synergy กัน?! +3% ทะลุ Cap เลย!"
```

---

## Onboarding Guide Text & ข้อความ UI

### First Session Guide — State Texts

**FARM_INTRO:**
```
Arrow ชี้ → ต้นไม้/ผัก
ข้อความ (1 บรรทัด): "กด [F] เพื่อเก็บ"
```

**หลังเก็บครั้งแรก:**
```
✓ เก็บไอเทมได้แล้ว!
```

**SELL_INTRO:**
```
Arrow ชี้ → ร้านค้าที่ใกล้ที่สุด
ข้อความ: "กด [E] ที่ร้านค้าเพื่อขาย"
```

**หลังขายครั้งแรก:**
```
✓ ขายได้! +[N]G 💰
```

**SLEEP_INTRO:**
```
Arrow ชี้ → เตียงนอน
ข้อความ: "กด [E] ที่เตียงเพื่อจบวัน"
```

**หลังนอนครั้งแรก:**
```
✓ วันใหม่เริ่มแล้ว! สำรวจได้เลย 🌅
```

---

### ข้อความ Unlock ตามวัน (แสดงที่มุมจอ เล็กๆ ไม่รบกวน)

| Day | ข้อความ |
|-----|---------|
| Day 4 (500G แรก) | "💡 เมืองปลดล็อกแล้ว — ไปสร้างเลยมั้ย?" |
| Day 5 (พบ Lake Gate) | "💡 ทะเลสาบอยู่ใกล้ๆ [E] เพื่อไปดู" |
| Day 6 (สร้างอาคารแรก) | "💡 Dungeon เปิดแล้ว! ไปลองดูนะ" |
| Day 8 (3+ อาคาร) | "💡 Economy Dashboard พร้อมแล้ว [กด L]" |
| Day 9 (MikChang) | "💡 มีคนแปลกหน้าในเมือง ไปคุยดู [E]" |
| Day 14 (Night) | "💡 ตลาดกลางคืนเปิดแล้ว! 21:00–05:00" |

---

## Phase Unlock Popup Messages

```
┌──────────────────────────────────────┐
│  🆕 [ชื่อระบบ]                      │
│  [1-2 บรรทัด อธิบายว่าทำอะไรได้]    │
│  [ไปดู]  [ทีหลัง]                   │
└──────────────────────────────────────┘
```

| Trigger | Title | Body | Emoji |
|---------|-------|------|-------|
| Lake unlock | ปลดล็อกแล้ว: ทะเลสาบ | ตกปลา · ขาย · อัปเกรด Rod ที่ร้าน Noland | 🎣 |
| Dungeon F1 | ปลดล็อกแล้ว: Dungeon Floor 1 | พาฮีโร่เข้าไป สู้บอส รับ drop พิเศษ | ⚔️ |
| Dungeon F4 | ปลดล็อกแล้ว: Dungeon F4–F6 | มอนสเตอร์แรงขึ้น Drop ดีขึ้น ระวังด้วย! | 💀 |
| Dashboard | ปลดล็อกแล้ว: แผงเศรษฐกิจ | กด [L] ดูภาพรวม Income · Happiness · Tourism | 📊 |
| Utility UT001 | ปลดล็อกแล้ว: ระบบไฟฟ้า | คุย MikChang ที่เมือง · เพิ่ม Productivity ทุกอาคาร | ⚡ |
| Night Market | ปลดล็อกแล้ว: ตลาดกลางคืน | เปิด 21:00–05:00 · สินค้าหายาก · ราคาพิเศษ | 🌙 |
| Utility UT002 | ปลดล็อกแล้ว: ระบบสุขาภิบาล | ลด Carbon · เพิ่ม Happiness · ป้องกัน Carbon Crisis | 💧 |
| Synergy First | 💡 Synergy พบครั้งแรก! | อาคารที่วางใกล้กันอาจ Synergy ได้ ลอง Map View [M] | ✨ |
| Dungeon F9 | ปลดล็อกแล้ว: Dungeon F9–F10 (PlanA) | Phantom Monster · กรรไกรทองจำเป็น | 👻 |

---

## Daily Summary Edge Case Messages

### วันที่ไม่มีรายได้เลย

```
💸 Income วันนี้: 0G

เฮ้ วันนี้ไม่ได้ตังค์เลยนะ... 🥲
พักผ่อนก็ดีนะ! พรุ่งนี้สู้ใหม่ได้เลย 💪
```

### วันที่ขาดทุน (OPEX > Income)

```
📉 วันนี้ขาดทุน: -[N]G

ขาดทุนนิดหน่อย ไม่เป็นไร ตรวจ OPEX อาคารด้วยนะ
บางทีลดอาคารที่ไม่ Productive ก็ช่วยได้ 💡
```

### วันที่มี Blood Moon

```
🌕 Blood Moon ผ่านไปแล้ว
มอนสเตอร์แข็งขึ้น ×1.5 — แต่ Drop ดีขึ้นด้วย!
ถ้าสู้ไม่ได้ รอวันปกติก็ได้นะ
```

### วันที่มี Kappa Night

```
🌊 Kappa Night ผ่านไปแล้ว
Kappa Buff มีผล — ตรวจสอบ Status Effect ด้วยนะ
```

### วันที่ Synergy Break

```
⚠️ Synergy หายไปวันนี้:
• "[ชื่อ Synergy]" — [อาคารพัง / ถูกขาย]

💡 ซ่อมอาคารหรือสร้างใหม่เพื่อคืน Synergy
โบนัสที่หายไป: [รายละเอียด]
```

### วันที่ Legendary Drop

```
🌟 วันนี้ได้ของ Legendary!!
[ชื่อไอเทม] มูลค่า [N]G — เก็บไว้หรือขายก็ได้นะ
วันดีมาก ✨
```

### วันที่ Clear Boss ครั้งแรก

```
⚔️ บอสตายครั้งแรก!
[ชื่อบอส] · Floor [N] · Drop: [รายการ]
เมืองเราปลอดภัยขึ้นอีกนิด 💪
```

---

## NPC Relationship Milestone Dialogs

### 💛 Milestone 1 (Heart 2/10) — เริ่มรู้จัก

**NPC → ฮีโร่:**
```
[ชื่อ NPC]: "เออ ขอบคุณที่แวะมาบ่อยๆ นะ ยินดีต้อนรับเสมอ!"
```

### 💚 Milestone 2 (Heart 4/10) — เริ่มสนิท

```
[NPC]: "รู้สึกว่าเราสนิทกันขึ้นเรื่อยๆ เลยนะ มาหาบ่อยๆ ด้วยนะ!"
[ฮีโร่]: "แน่นอน ร้านนายดีที่สุดในเมืองเลย"
```

### 💙 Milestone 3 (Heart 6/10) — เพื่อนแท้

```
[NPC]: "เราเป็นเพื่อนกันแล้วนะ ถ้าต้องการอะไร บอกได้เลย!"
[ฮีโร่]: "ขอบคุณ ฉันก็นึกถึงเสมอเลย"
```

### 💜 Milestone 4 (Heart 8/10) — สนิทมากพิเศษ

```
[NPC]: "ฮีโร่... ฉันรู้สึกพิเศษทุกครั้งที่เธอแวะมา ขอบคุณมากนะ"
[ฮีโร่]: "นายก็พิเศษสำหรับฉันเหมือนกัน"
```

### ❤️ Milestone 5 (Heart 10/10) — MAX Relationship

```
[NPC]: "Heart เต็มแล้ว!! ฉัน... รู้สึกดีมากเลยนะ ขอบคุณจริงๆ!"
[ฮีโร่]: "เราจะเป็นเพื่อนกันตลอดไปนะ"
[ระบบ]: 🎉 Unlock: [ชื่อ NPC] Gift + Special Discount ถาวร
```

### 💍 Marriage Result (ถ้า NPC เป็น marriageable)

```
[NPC]: "ฉัน... ตอบรับนะ ขอบคุณที่เลือกฉัน 💍"
[ฮีโร่]: "ยินดีที่ได้รู้จักและรักนาย"
[ระบบ]: 🎉 แต่งงานสำเร็จ! Bonus: [รายละเอียด]
```

---

## Misc Popup Messages

### Transaction Feedback

**ซื้อสำเร็จ:**
```
✅ ซื้อแล้ว! [ชื่อไอเทม] ×N · -[N]G
```

**ขายสำเร็จ:**
```
💰 ขายแล้ว! +[N]G
```

**ไม่มีเงินพอ:**
```
💸 Gold ไม่พอ! ต้องการ [N]G · มีอยู่ [N]G
```

**ชำระหนี้:**
```
✅ ชำระหนี้แล้ว -[N]G · หนี้คงเหลือ: [N]G (หรือ "หมดหนี้แล้ว! 🎉")
```

---

### Fishing — Legendary Catch

```
╔═══════════════════════════════════╗
║  🌟 LEGENDARY CATCH!!             ║
║  [ชื่อปลา] — ปลาหายากมากที่สุด!  ║
║  ราคา: [N]G                       ║
║                                   ║
║  "[Dialog ฮีโร่]"                ║
╚═══════════════════════════════════╝
```

**Dialog pool — Legendary Catch:**
```
1. "ว้าว! ปลาหายากมาก! ตกปลาดีที่สุดในชีวิต!! 🎣🌟"
2. "ปลาตัวนี้... มันใหญ่มาก ใครจะเชื่อถ้าฉันเอาไปเล่า"
3. "LEGENDARY FISH!! ขายได้ราคาดีมาก หรือเก็บไว้อวดก็ได้ ฮา"
4. "เฮ้! ปลาหายากมากเลยนะ สายตกปลาของฉันเก่งจริงๆ"
```

---

### Stamina Low Warning

```
⚠️ Stamina ต่ำมาก! [N]/100
นอนหลับหรือกินอาหารก่อนนะ
ความสามารถลดลงถ้า Stamina หมด
```

---

### World Event Notifications

**Blood Moon Coming:**
```
🌕 Blood Moon คืนนี้!
20:00 → มอนสเตอร์แข็งขึ้น ×1.5
เตรียมตัวให้ดี หรือหลีกเลี่ยง Dungeon ก็ได้
```

**Kappa Night:**
```
🌊 Kappa Night คืนนี้!
Kappa ออกล่าแถวทะเลสาบ
Fishing Legendary chance +10% · ระวังถ้าอยู่กลางน้ำ
```

**Festival Day:**
```
🎉 วันเทศกาล!
ร้านค้าลด 20% · Happiness Bonus ทั้งวัน
สนุกสนานกันได้เลย!
```

---

*Fantasy Merchant — UI Polish & Onboarding Design v1.1*
*รวม: UI_Feedback_Polish_Design_v2.2 · ONBOARDING_Design_and_Plan · Dialog Master Pool*
*อัปเดต: 2026-05-22 Rev1.1 — เพิ่ม Toast Queue Policy | เขียนด้วยความรัก 🎮*
