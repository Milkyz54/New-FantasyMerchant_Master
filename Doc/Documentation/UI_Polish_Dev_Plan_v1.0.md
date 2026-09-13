# 🗺️ UI Polish — Development Plan
**Fantasy Merchant** | Dev Plan v1.0 | อ้างอิง: UI_Feedback_Polish_Design_v2.2

---

## 📌 Remark — หมายเหตุสำคัญก่อนเริ่มพัฒนา

> **เนื่องจากมีการเพิ่มฟังก์ชันและระบบใหม่หลายส่วนในโปรเจกต์นี้** ทั้ง Event พิเศษเมื่อ Buff Stack ถึง Cap, อาคารสวนสนุกใหม่ (AM007–AM010), ระบบ Synergy, และ Popup ของร้านค้า / ไอเทม / อาคารต่างๆ — **ให้อิงรายละเอียด Buff, Cap, Dialogue, และ Event ทั้งหมดตามเอกสารต้นฉบับเสมอ**

### 📂 เอกสารอ้างอิงหลัก
| เอกสาร | ใช้สำหรับ |
|---|---|
| `UI_Feedback_Polish_Design_v2.2.md` | Spec ครบทุกระบบ — Popup layout, Buff ค่าตัวเลข, Dialogue pool, Animation, Logic C# |
| `UI_Polish_Dev_Plan_v1.0.md` (ไฟล์นี้) | ลำดับการทำงาน, Integration Checkpoint, กฎการแก้ไข |

---

### 🎡 Buff Stack Cap — สรุป Event พิเศษทุกอาคาร

เมื่อ dev implement `BuffStackCapDialogue.cs` ให้ดูรายละเอียด Particle, Popup, และ Dialogue pool ต่อไปนี้เป็นหลัก:

| อาคาร | ID | Cap | Buff ที่ได้เมื่อถึง Cap | Particle | โทน Dialogue |
|---|---|---|---|---|---|
| 🎠 ม้าหมุน | AM001 | ×4 หลัง | 😊 Happiness +20 (MAX) | ชมพูทอง | อบอุ่น / เอ็นดู |
| 🎢 รถไฟเหาะ | AM002 | ×2 หลัง | ⚔️ ATK ฮีโร่ทุกคน +16% (MAX) | แดงส้ม | ตื่นเต้น / พร้อมรบ |
| 👻 บ้านผีสิง | AM003 | ×3 หลัง | 🎯 Crit Rate ฮีโร่ทุกคน +15% (MAX) | ม่วงผี | ลึกลับ / เสียดสี |
| 🎡 Ferris Wheel | AM004 | ×2 หลัง | 💫 Stamina Regen ทั้งเมือง +20 (MAX) | ฟ้าทอง | ผ่อนคลาย / โรแมนติก |
| 🌊 Water Park | AM005 | ×1 หลัง | ⚔️ATK+5% / 🛡️DEF+5% / 💫Stamina+15% (Triple Buff) | น้ำทะเล | ตื่นเต้น / ยิ่งใหญ่ |
| 🎪 Theme Park | AM006 | ×1 หลัง | 🌟 ALL Stats ทุกคน +10% (คำนวณหลังสุด) | Firework ทั้งเมือง | ซาบซึ้ง / สุดยอด |
| 🎭 โรงละครกลางแจ้ง | AM007 | ×2 หลัง | 🎭 Tourism +30% (MAX) | ม่วงทอง + Confetti | ภูมิใจ / หรูหรา |
| 🏟️ สนามกีฬาประลอง | AM008 | ×2 หลัง | 🛡️ DEF ฮีโร่ทุกคน +20% (MAX) | น้ำเงินเงิน + เสียงเชียร์ | มั่นใจ / แกร่ง |
| 🦁 สวนสัตว์ | AM009 | ×2 หลัง | 😊 Happiness +20 (MAX bonus stack) | เขียวทอง + เสียงเด็ก | อ่อนโยน / อบอุ่น |
| 🕹️ อาเขตเกม | AM010 | ×2 หลัง | ⚡ Speed +16% (MAX) + ⏱️ Cooldown −10% | ฟ้าไซเบอร์ + 8-bit | เท่ / ฮา |

> ⚠️ **Theme Park และ Water Park** สร้างได้ 1 หลัง → Cap เกิดทันทีที่สร้าง ไม่ใช่ตอน stack ครั้งที่ 2
> ⚠️ **Synergy #9** (บ้านผีสิง + Theme Park) เป็น Rare Synergy เดียวที่ทะลุ Cap ได้ → Crit Rate +15% + bonus +3% = **+18%**

---

### 🏙️ City Buff Cap รวม — ตารางอ้างอิงสำหรับ Dev

| Stat | Cap สูงสุดรวม | แหล่งที่มา |
|---|---|---|
| ATK | +25% | รถไฟเหาะ ×2 (+16%) + Water Park (+5%) → Theme Park +10% คำนวณหลังสุด |
| DEF | +25% | สนามกีฬา ×2 (+20%) + Water Park (+5%) → Theme Park +10% คำนวณหลังสุด |
| Crit Rate | +15% (+18% ถ้า Synergy #9) | บ้านผีสิง ×3 (+15%) + Rare Synergy +3% |
| Stamina Regen | +35 | Ferris Wheel ×2 (+20) + Water Park (+15%) |
| Happiness | +40 | ม้าหมุน ×4 (+20) + สวนสัตว์ ×2 (+20) |
| Speed | +16% | อาเขตเกม ×2 (+16%) — Speed Buff เดียวในเกม |
| Skill Cooldown | −10% | อาเขตเกม (ไม่ Stack) |
| Tourism | +30% | โรงละครกลางแจ้ง ×2 (+30%) |
| ALL Stats | +10% | Theme Park — คำนวณหลังสุดบน Stat ที่ Buff แล้ว |

> ตัวอย่างการคำนวณสุดท้าย: ATK ฐาน 100 → รถไฟเหาะ+16%=116 → Water Park+5%=121.8 → Theme Park+10% = **133.9**

---

### 🏪 อาคาร / ร้านค้า / ไอเทม — จุดที่ต้องอิง v2.2

เนื่องจากมีการเพิ่มอาคาร ร้านค้า และระบบ Event ใหม่ในไฟล์ v2.2 ให้ dev อิงรายละเอียดต่อไปนี้จากเอกสาร v2.2 โดยตรง:

**ไอเทม:**
- Item Rarity Color Code (Common→Legendary) — ดู Section 1.3
- Animation Timing (1.5s / 3s Legendary / 4s BossHeart) — ดู Section 1.4
- กรณีพิเศษ: BossHeart, MagicFruit, กระเป๋าเต็ม — ดู Section 1.5

**อาคารที่พักอาศัย / บริการ / เศรษฐกิจ / ฟื้นฟู:**
- RS001–RS003, EC001–EC003, SV001–SV004, SE001–SE003 — ดู Section 2.1–2.4
- ค่า OPEX, ราคาขายคืน, Upgrade chain ครบทุกอาคาร

**อาคารสวนสนุก (สำคัญ — มีอาคารใหม่ AM007–AM010):**
- AM001–AM006 (เดิม) — ดู Section 2.5 และ Section 11
- AM007 โรงละครกลางแจ้ง 🆕 ปลดล็อก Lv.5 Tourism +15%/หลัง — ดู Section 11 / AM007
- AM008 สนามกีฬาประลอง 🆕 ปลดล็อก Lv.6 DEF ฮีโร่ +10%/หลัง — ดู Section 11 / AM008
- AM009 สวนสัตว์ 🆕 ปลดล็อก Lv.8 Happiness +10/หลัง (Family Bonus) — ดู Section 11 / AM009
- AM010 อาเขตเกม 🆕 ปลดล็อก Lv.6 Speed +8% + Cooldown −10% — ดู Section 11 / AM010

**อาคารผลิต / R&D / Waste Management:**
- PR001–PR003, RD001–RD003, WT001–WT003 — ดู Section 2.6–2.8
- Popup เมื่อผลิตสำเร็จ / Activate R&D — ดู Section 12.1–12.2
- Eco City Unlock / Carbon Crisis Warning — ดู Section 12.3–12.4

**ร้านค้า / Transaction:**
- ซื้อ / ขาย / ชำระหนี้ / กระเป๋าเต็ม — ดู Section 6
- Locked Building Popup (อาคารที่ยังล็อก) — ดู Section 2.10

**Event พิเศษ:**
- Blood Moon / Kappa Night / Festival — ดู Section 7
- TV News / Kappa Night Hint — ดู Section 9 และ 13.9
- Stamina Low Warning — ดู Section 13.10
- Fishing Legendary Catch — ดู Section 13.11

---

### 🔗 Building Synergy — 10 คู่ที่ต้องรู้

| # | คู่ | Bonus | ชื่อ |
|---|---|---|---|
| 1 | 🏠 บ้าน (RS) + ☕ ร้านกาแฟ (SV003) | Residents จ่าย +20% | ย่านอยู่อาศัยอบอุ่น |
| 2 | 🎢 รถไฟเหาะ (AM002) + 🍽️ ร้านอาหาร (SV002) | รายได้ทั้งคู่ +25% | วันหยุดสมบูรณ์แบบ |
| 3 | 🎠 ม้าหมุน (AM001) + 🛒 ตลาด (EC001) | Happiness +5 & Trade +10% | ตลาดนัดสวนสนุก |
| 4 | 🏭 โรงถลุงเหล็ก (PR002) + 💧 โรงบำบัดน้ำเสีย (WT002) | Carbon Offset +−15 | อุตสาหกรรมสะอาด |
| 5 | 🔬 ห้องทดลอง (PR003) + 🏥 ศูนย์ฟื้นฟู (SE003) | Crystal ผลิตเร็ว +30% | วิทยาศาสตร์เพื่อสุขภาพ |
| 6 | 🌊 Water Park (AM005) + 🏨 โรงแรม (SV004) | Tourism ×2 | รีสอร์ทเมืองแฟนตาซี |
| 7 | 🎡 Ferris Wheel (AM004) + ♨️ อาบน้ำแร่ร้อน (SE001) | Stamina Regen +10 | ผ่อนคลายริมทะเลสาบ |
| 8 | 🏦 ธนาคาร (EC003) + 🏬 ศูนย์การค้า (EC002) | Passive Income +20% | ย่านการเงินกลางเมือง |
| **9** | **👻 บ้านผีสิง (AM003) + 🎪 Theme Park (AM006)** | **Crit +3% (ทะลุ Cap!)** | **⭐ สวนสนุกแห่งความกล้า** |
| 10 | 🌳 สวนป่าชดเชย (WT003) + 🎡 Ferris Wheel (AM004) | Happiness +3 & Carbon −10 | สวนสาธารณะกลางเมือง |

> Synergy Range: **5×5 tiles** นับจากขอบอาคาร — ดู Logic ครบใน Section 15.8 ของ v2.2

---

## 📋 กฎการแก้ไข (ห้ามละเมิด)

> ใช้กฎนี้ทุก task ทุก milestone โดยไม่มีข้อยกเว้น

| กฎ | รายละเอียด |
|---|---|
| ❌ ห้าม rewrite ทั้งไฟล์ | แก้เฉพาะจุดที่มีปัญหาเท่านั้น |
| ❌ ห้ามแตะไฟล์ที่ดีอยู่แล้ว | ถ้าต้องเชื่อม ให้แตะเฉพาะ hook point ที่ระบุไว้เท่านั้น |
| ❌ ห้ามแตะโครงสร้าง / logic ที่ stable | Preserve structure, preserve stable logic |
| ✅ ระบบใหม่ = ไฟล์ใหม่เสมอ | ไม่แก้ไฟล์ระบบเดิม เพิ่มไฟล์ใหม่แทน |
| ✅ Test ทีละระบบ | ห้าม merge หลายระบบพร้อมกันก่อน test |
| ✅ Verify runtime จริงทุกครั้ง | ดูใน Editor / Game ก่อน mark done |
| ✅ Stop หลัง checklist | ทำเสร็จแต่ละ task → หยุด → verify → ค่อยไปต่อ |

---

## 🏁 Integration Checkpoint — วิธีใช้

ทุก task มี **Integration Checkpoint** ตามท้าย ทำตามลำดับนี้เสมอ:

```
1. สร้าง / แก้ไฟล์ตามที่ระบุ
2. รัน Game → ทดสอบ case ใน checklist
3. ถ้าผ่านทุก case → mark ✅ แล้วไปต่อ
4. ถ้าไม่ผ่าน → แก้เฉพาะจุด → กลับไปข้อ 2
5. ห้ามข้าม checkpoint ไปทำ task ถัดไป
```

---

## 📦 Milestone Overview

| Milestone | ชื่อ | ระบบ | ความสำคัญ |
|---|---|---|---|
| **M1** | Core Feel | Item Pickup + Interaction Hints + Boss Victory + Buff Toast | 🔴 ทำก่อน — เกมรู้สึกมีชีวิต |
| **M2** | City Clarity | Building Info Panel (Generic) + City Buff Reminder + Production Popup | 🟡 ผู้เล่นเข้าใจเมืองตัวเอง |
| **M3** | Strategic Depth | Synergy System + Buff Stack Cap Dialogue + Synergy Map Overlay | 🟡 Layer กลยุทธ์ — cut ได้ถ้าเวลาไม่พอ |
| **M4** | Polish & QoL | Durability Warning + Daily Summary Edge Cases + Misc Feedback | 🟠 เสริม — ทำทีหลังได้ |

---

---

# 🔴 Milestone 1 — Core Feel

> เป้าหมาย: ผู้เล่นรู้ว่าได้อะไร ทำอะไรได้ และรู้สึก rewarded

---

## M1-T1 — Item Pickup Popup

### ไฟล์ที่สร้างใหม่
- `ItemPickupPopup.cs`

### ไฟล์ที่ต้อง touch (เฉพาะจุด)

| ไฟล์ | Hook point เท่านั้น |
|---|---|
| `MonsterDropSystem.cs` | เพิ่ม event callback หลัง drop item สำเร็จ |
| `FarmInteraction.cs` | เพิ่ม event callback หลัง harvest สำเร็จ |

### Spec สรุป
- Floating popup ลอยขึ้นจากตัวฮีโร่
- แสดง: icon + ชื่อ + จำนวน (+N) + Rarity badge + ราคาขาย
- Rarity color: Common=เทา / Uncommon=เขียว / Rare=น้ำเงิน / Epic=ม่วง / Legendary=ทอง
- Animation: Slide up + Fade out (1.5s ปกติ, 3s Legendary, 4s BossHeart)
- กรณีพิเศษ: กระเป๋าเต็ม / BossHeart / MagicFruit

### ✅ Integration Checkpoint M1-T1

```
[ ] เก็บไอเทมปกติ → Popup ลอยขึ้นถูกต้อง
[ ] เก็บหลายชิ้นพร้อมกัน → Stack ซ้อนกัน ไม่ทับกัน
[ ] Legendary drop → Bounce in + Sparkle particle ครบ
[ ] BossHeart drop → Pulse แดง + เสียงพิเศษ
[ ] กระเป๋าเต็ม → แสดง dialog ถาม [เปิดกระเป๋า] [ทิ้งไว้]
[ ] Farm harvest → Popup ขึ้นเช่นกัน (ไม่ใช่แค่ monster drop)
[ ] ไฟล์อื่นที่ไม่เกี่ยว → ทำงานปกติ ไม่กระทบ
```

---

## M1-T2 — Interaction Hints [E / F]

### ไฟล์ที่สร้างใหม่
- `InteractionHintUI.cs`

### ไฟล์ที่ต้อง touch (เฉพาะจุด)
- ไม่มี — ระบบนี้ subscribe event จาก proximity detection ที่มีอยู่แล้ว (อ่าน reference เท่านั้น)

### Spec สรุป
- แสดง [E] หรือ [F] เหนือ object เมื่อฮีโร่เข้าใกล้
- แสดงชื่อ action เล็กๆ ใต้ปุ่ม เช่น "คุย" / "เปิด" / "เก็บ"
- Fade in เมื่อเข้าใกล้, Fade out เมื่อออกห่าง

### ✅ Integration Checkpoint M1-T2

```
[ ] เข้าใกล้ NPC → [E] "คุย" โชว์
[ ] เข้าใกล้ chest → [F] "เปิด" โชว์
[ ] ออกห่าง → Hint หาย
[ ] ไม่มี hint ค้างบนจอเมื่อไม่มี object ใกล้
[ ] ไม่กระทบ movement / interaction logic เดิม
```

---

## M1-T3 — Boss Victory Panel + Hero Dialogue

### ไฟล์ที่สร้างใหม่
- `BossVictoryPanel.cs`

### ไฟล์ที่ต้อง touch (เฉพาะจุด)

| ไฟล์ | Hook point เท่านั้น |
|---|---|
| `BossHeartManager.cs` | เพิ่ม event หลัง boss ตาย → trigger `BossVictoryPanel` |

### Spec สรุป
- Victory screen หลังบอสตาย: ชื่อบอส + drop summary + Hero dialogue
- Hero dialogue สุ่มจาก pool ตามบอสที่ตาย
- ปุ่ม [รับรางวัล] ปิด panel และ unlock drop

### ✅ Integration Checkpoint M1-T3

```
[ ] บอสตาย → Victory Panel เปิด
[ ] แสดง drop summary ถูกต้อง
[ ] Hero dialogue แสดงและไม่ซ้ำกัน (สุ่มจาก pool)
[ ] กด [รับรางวัล] → Panel ปิด + Item ถูก drop
[ ] Boss fight logic เดิม ไม่กระทบ
[ ] กรณีบอสตายระหว่าง cutscene → handle ได้ไม่ crash
```

---

## M1-T4 — Buff / Status Effect Notification Toast

### ไฟล์ที่สร้างใหม่
- `BuffNotificationToast.cs`

### ไฟล์ที่ต้อง touch (เฉพาะจุด)

| ไฟล์ | Hook point เท่านั้น |
|---|---|
| `KappaBuffSystem.cs` | เพิ่ม event เมื่อ Buff apply / expire |

### Spec สรุป
- Toast เล็กๆ มุมจอ: icon + ชื่อ buff + duration
- สีต่างกันตาม buff type (บวก=เขียว, ลบ=แดง)
- Stack หลาย toast ได้ ไม่ทับกัน

### ✅ Integration Checkpoint M1-T4

```
[ ] Kappa Buff apply → Toast แสดงมุมจอ
[ ] Buff หมดเวลา → Toast "หมดแล้ว" แสดงต่างสี
[ ] หลาย buff พร้อมกัน → Stack ไม่ทับกัน
[ ] Toast หายเองเมื่อหมดเวลา
[ ] ไม่กระทบ Buff logic เดิมใน KappaBuffSystem
```

---

### 🏁 M1 — Final Integration Checkpoint

```
[ ] ทดสอบ session ปกติ: เก็บของ → hint → ฆ่าบอส → buff ครบ loop
[ ] ไม่มี NullReference หรือ Error ใน Console
[ ] Performance ไม่ drop เมื่อ popup หลายอันพร้อมกัน
[ ] ทุก popup ปิดได้ / หายได้ตามเวลา ไม่ค้างบนจอ
[ ] M1 DONE ✅ → แจ้งก่อนเริ่ม M2
```

---
---

# 🟡 Milestone 2 — City Clarity

> เป้าหมาย: ผู้เล่นเข้าใจเมืองตัวเอง รู้ว่าอาคารทำอะไร Buff ใดกำลัง active

---

## M2-T1 — Building Info Panel (Generic + Data-Driven)

### ไฟล์ที่สร้างใหม่
- `BuildingInfoPanel.cs`

### ไฟล์ที่ต้อง touch (เฉพาะจุด)

| ไฟล์ | Hook point เท่านั้น |
|---|---|
| `BuildingDataCatalog` | เพิ่ม field: `buildingDescription`, `buffDescription` สำหรับ AM007–AM010 เท่านั้น |

> ⚠️ **สำคัญ**: Panel ต้อง Generic อ่านข้อมูลจาก BuildingData ไม่ hardcode ทีละอาคาร
> ถ้า BuildingDataCatalog มี field ครบอยู่แล้ว → ไม่ต้องแตะเลย

### Spec สรุป
- คลิก / กด E ที่อาคาร → Info Panel เปิดด้านข้าง
- แสดง: สถานะ / ความทนทาน / Sentiment / Carbon / รายได้ / Effect / Upgrade / OPEX / ราคาขายคืน
- ปุ่ม [อัปเกรด] [ขายคืน 50%] [ปิด]
- Layout เดียวกันทุกอาคาร — ข้อมูลเปลี่ยนตาม BuildingData

### ✅ Integration Checkpoint M2-T1

```
[ ] คลิกอาคาร RS001 → Panel แสดงข้อมูลถูกต้อง
[ ] คลิกอาคาร EC002 → Panel แสดงข้อมูล EC ถูกต้อง
[ ] คลิกอาคาร AM010 → Panel แสดงข้อมูล AM ถูกต้อง (ใหม่)
[ ] กด [อัปเกรด] → Upgrade สำเร็จ / แสดง error ถ้าเงินไม่พอ
[ ] กด [ขายคืน 50%] → ยืนยัน → ขายสำเร็จ
[ ] กด [ปิด] → Panel ปิด ไม่ค้าง
[ ] อาคาร MAX → ปุ่ม [อัปเกรด] ซ่อนหรือ disable ถูกต้อง
[ ] ไม่กระทบ building placement / city logic เดิม
```

---

## M2-T2 — City Buff Reminder (Hero Enter City)

### ไฟล์ที่สร้างใหม่
- `CityBuffReminderUI.cs`

### ไฟล์ที่ต้อง touch (เฉพาะจุด)
- ไม่มี — subscribe event "hero enter city zone" ที่มีอยู่แล้ว

### Spec สรุป
- เมื่อฮีโร่เดินเข้าเมือง → แสดง list Buff ที่ Active อยู่ตอนนี้
- แสดงสั้นๆ 3-4 วินาที แล้วหาย
- ถ้าไม่มี Buff active → ไม่แสดงอะไร

### ✅ Integration Checkpoint M2-T2

```
[ ] เดินเข้าเมือง → Buff list แสดงถูกต้อง
[ ] ไม่มี buff active → ไม่มี popup ขึ้นมา
[ ] Buff list หายเองใน 3-4 วินาที
[ ] เดินออก-เข้าซ้ำ → ไม่ spam popup
[ ] ไม่กระทบ hero movement หรือ city zone detection เดิม
```

---

## M2-T3 — Production Item Pickup Popup

### ไฟล์ที่สร้างใหม่
- `ProductionItemPickup.cs`

### ไฟล์ที่ต้อง touch (เฉพาะจุด)

| ไฟล์ | Hook point เท่านั้น |
|---|---|
| `CityBuildingSystem.cs` | เพิ่ม hook เมื่อ Production Building ผลิตครบรอบ |

### Spec สรุป
- เมื่ออาคาร Production ผลิตสำเร็จ → Popup แจ้ง item ที่ผลิตได้
- คล้าย Item Pickup แต่ icon ต่าง (มี building icon นำหน้า)

### ✅ Integration Checkpoint M2-T3

```
[ ] อาคาร PR ผลิตครบรอบ → Popup แสดง item + จำนวน
[ ] หลายอาคารผลิตพร้อมกัน → Stack popup ได้
[ ] ไม่กระทบ production timer / output logic เดิม
[ ] Popup หายเองตามเวลา
```

---

## M2-T4 — R&D Activate Popup

### ไฟล์ที่สร้างใหม่
- `RDActivatePopup.cs`

### ไฟล์ที่ต้อง touch (เฉพาะจุด)
- ไม่มี — subscribe event จาก R&D system ที่มีอยู่แล้ว

### Spec สรุป
- กด Activate R&D → Popup ยืนยันสิ่งที่ unlock
- แสดง: ชื่อ R&D + effect ที่ได้ + ราคา

### ✅ Integration Checkpoint M2-T4

```
[ ] กด Activate → Popup ยืนยันแสดง
[ ] กด [ยืนยัน] → R&D activate + popup ปิด
[ ] กด [ยกเลิก] → ไม่มีอะไรเปลี่ยน
[ ] R&D logic เดิม ไม่กระทบ
```

---

### 🏁 M2 — Final Integration Checkpoint

```
[ ] คลิกอาคารทุกหมวด → Panel ถูกต้อง ไม่ crash
[ ] เดินเข้าเมือง → Buff reminder ทำงาน
[ ] อาคารผลิต → Popup ขึ้น
[ ] ไม่มี Error ใน Console
[ ] City system ทั้งหมด ทำงานปกติหลัง M2
[ ] M2 DONE ✅ → แจ้งก่อนเริ่ม M3
```

---
---

# 🟡 Milestone 3 — Strategic Depth

> เป้าหมาย: ให้ผู้เล่นวางเมืองแบบมีกลยุทธ์ และรู้สึก rewarded เมื่อ stack buff ถึง cap

---

## M3-T1 — Buff Stack Cap Dialogue

### ไฟล์ที่สร้างใหม่
- `BuffStackCapDialogue.cs`

### ไฟล์ที่ต้อง touch (เฉพาะจุด)

| ไฟล์ | Hook point เท่านั้น |
|---|---|
| `AmusementBuffSystem.cs` | เพิ่ม hook เมื่อ Stack Count == Cap |

### Spec สรุป
- เมื่อ Amusement Buff stack ถึง Cap → Hero dialogue พิเศษ
- แต่ละ buff type มี dialogue pool ต่างกัน
- แสดงครั้งเดียวต่อ Cap (ไม่ spam ทุกครั้งที่ stack)

### ✅ Integration Checkpoint M3-T1

```
[ ] Stack buff จนถึง Cap → Dialogue แสดง
[ ] Stack ซ้ำหลัง cap → ไม่แสดง dialogue ซ้ำ
[ ] Dialogue ต่างกันตาม buff type
[ ] Buff logic / cap calculation เดิม ไม่กระทบ
```

---

## M3-T2 — Building Synergy System (Core)

### ไฟล์ที่สร้างใหม่
- `BuildingSynergySystem.cs`
- `SynergyNotificationUI.cs`

### ไฟล์ที่ต้อง touch (เฉพาะจุด)

| ไฟล์ | Hook point เท่านั้น |
|---|---|
| `CityBuildingSystem.cs` | เพิ่ม hook ที่ `OnBuildingPlaced` และ `OnBuildingRemoved` |
| `BuildingDataCatalog` | เพิ่ม field `synergyPairs[]` (ถ้ายังไม่มี) |

> ⚠️ **ห้ามแตะ** ระบบ placement, pathfinding, city stat อื่นๆ

### Spec สรุป
- เมื่อสร้างอาคาร → scan radius 5 tiles → ตรวจ SynergyDatabase
- ถ้าเจอคู่ → ActivateSynergy: apply buff + notification + glow + particle
- เมื่อขายหรือพัง → DeactivateSynergy: remove buff + notification + fade glow
- รองรับ DeactivateReason: BuildingSold / BuildingBroken / BuildingMoved
- Synergy #9 (บ้านผีสิง + Theme Park) เป็น Rare Synergy ที่ทะลุ Cap ได้เพียงคู่เดียว

### ✅ Integration Checkpoint M3-T2

```
[ ] สร้างอาคารคู่ Synergy ใกล้กัน → Notification + Glow ขึ้น
[ ] Buff ถูก apply ใน CityBuffManager ถูกต้อง
[ ] ขายอาคาร → Synergy หาย / Glow fade out
[ ] อาคารพัง (Durability=0) → Synergy หาย + Hero dialogue
[ ] อาคารห่างเกิน 5 tiles → ไม่ trigger synergy
[ ] Synergy #9 → Crit Rate เกิน Cap ได้จริง (+18%)
[ ] Synergy ที่ยังไม่ active → ไม่มี buff หลุด
[ ] Placement / pathfinding เดิม ไม่กระทบเลย
```

---

## M3-T3 — Building Info Panel: Synergy Tab

### ไฟล์ที่ต้อง touch (เฉพาะจุด)
- `BuildingInfoPanel.cs` (M2-T1) — เพิ่ม Tab "Synergy" เท่านั้น ไม่แตะ tab อื่น

### Spec สรุป
- Tab ใหม่ [✨ Synergy] ใน Building Info Panel
- แสดง: Synergy ที่ Active + Synergy ที่ยังไม่ Active (พร้อม hint วิธีปลดล็อก)

### ✅ Integration Checkpoint M3-T3

```
[ ] อาคารที่มี Synergy active → Tab Synergy แสดงข้อมูลถูกต้อง
[ ] อาคารที่ยังไม่มี Synergy → Tab แสดง hint วิธีปลดล็อก
[ ] อาคารที่ไม่มี Synergy pair เลย → Tab ว่าง หรือซ่อน
[ ] Tab อื่น (สถานะ, รายได้) ทำงานปกติ ไม่กระทบ
```

---

## M3-T4 — Synergy Map Overlay

### ไฟล์ที่สร้างใหม่
- ไม่มี — ใช้ `BuildingSynergySystem.cs` data ที่มีอยู่

### ไฟล์ที่ต้อง touch (เฉพาะจุด)
- City Map View UI — เพิ่ม Toggle "แสดง Synergy" เท่านั้น

### Spec สรุป
- กด [M] → City View → Toggle [แสดง Synergy]
- เส้นทึบ = Active, เส้นประ = ใกล้แต่ไม่ถึง, ไม่มีเส้น = ไม่มี

### ✅ Integration Checkpoint M3-T4

```
[ ] Toggle ON → เส้นเชื่อม Active Synergy แสดง
[ ] Toggle OFF → เส้นทั้งหมดหาย
[ ] อาคารใกล้แต่ไม่ถึง 5 tiles → เส้นประ
[ ] Map view เดิม ไม่กระทบ
```

---

### 🏁 M3 — Final Integration Checkpoint

```
[ ] ทดสอบ city layout ที่มี synergy หลาย pair
[ ] Buff ทุก pair คำนวณถูกต้อง ไม่ซ้ำหรือหาย
[ ] Rare Synergy #9 ทะลุ Cap ได้จริง
[ ] ขาย / พัง / ซ่อม → Synergy state ถูกต้องตลอด
[ ] Map overlay แสดงครบ
[ ] Performance ไม่ drop ใน city ขนาดใหญ่
[ ] M3 DONE ✅ → แจ้งก่อนเริ่ม M4
```

---
---

# 🟠 Milestone 4 — Polish & QoL

> เป้าหมาย: เสริมประสบการณ์ ป้องกัน confusion สำหรับ edge case

---

## M4-T1 — Building Durability Warning

### ไฟล์ที่สร้างใหม่
- `BuildingDurabilityWarning.cs`

### ไฟล์ที่ต้อง touch (เฉพาะจุด)

| ไฟล์ | Hook point เท่านั้น |
|---|---|
| `CityBuildingSystem.cs` | เพิ่ม hook เมื่อ Durability ต่ำกว่า threshold |

### Spec สรุป
- Durability < 30% → Warning icon บนอาคาร + Toast แจ้ง
- Durability = 0 → อาคารหยุดทำงาน (logic เดิม) + แจ้ง Synergy หาย ถ้ามี

### ✅ Integration Checkpoint M4-T1

```
[ ] Durability < 30% → Warning icon ขึ้นบนอาคาร
[ ] Toast แจ้งชื่ออาคาร + ความทนทานที่เหลือ
[ ] Durability = 0 → อาคาร inactive + Synergy deactivate ถ้ามี
[ ] Durability > 30% → Warning หาย
[ ] Logic การลด durability เดิม ไม่กระทบ
```

---

## M4-T2 — Daily Summary Edge Cases

### ไฟล์ที่ต้อง touch (เฉพาะจุด)
- Daily Summary ที่มีอยู่แล้ว — เพิ่ม edge case เท่านั้น ห้าม rewrite

### Edge Cases ที่เพิ่ม
- วันที่ไม่มีรายได้เลย → แสดง message พิเศษ
- วันที่มี event พิเศษ (Blood Moon / Kappa) → highlight ใน summary
- วันที่ Synergy ถูก break → แจ้งใน summary ด้วย

### ✅ Integration Checkpoint M4-T2

```
[ ] วันที่ไม่มีรายได้ → Summary แสดง message ไม่ crash
[ ] Blood Moon วันนั้น → Summary highlight event
[ ] Synergy break วันนั้น → แจ้งใน summary
[ ] Summary ปกติ ยังทำงานได้เหมือนเดิม
```

---

## M4-T3 — NPC Relationship Milestone

### ไฟล์ที่สร้างใหม่
- `NPCRelationshipMilestone.cs`

### ไฟล์ที่ต้อง touch (เฉพาะจุด)

| ไฟล์ | Hook point เท่านั้น |
|---|---|
| `NPCRelationshipSystem.cs` | เพิ่ม event เมื่อ heart milestone ถึง threshold |

### ✅ Integration Checkpoint M4-T3

```
[ ] Heart ถึง milestone → Popup แสดง
[ ] Marriage result → แสดงผลถูกต้อง
[ ] Relationship logic เดิม ไม่กระทบ
```

---

## M4-T4 — Animal Farm Produce Ready

### ไฟล์ที่สร้างใหม่
- `AnimalFarmProducePopup.cs`

### ไฟล์ที่ต้อง touch (เฉพาะจุด)

| ไฟล์ | Hook point เท่านั้น |
|---|---|
| `AnimalFarmSystem.cs` | เพิ่ม event เมื่อสัตว์ผลิตของครบรอบ |

### ✅ Integration Checkpoint M4-T4

```
[ ] สัตว์ผลิตครบรอบ → Popup แจ้ง
[ ] หลายตัวพร้อมกัน → Stack popup
[ ] Farm logic เดิม ไม่กระทบ
```

---

## M4-T5 — Phase Unlock Notification

### ไฟล์ที่สร้างใหม่
- `PhaseUnlockPopup.cs`

### ไฟล์ที่ต้อง touch (เฉพาะจุด)

| ไฟล์ | Hook point เท่านั้น |
|---|---|
| `GamePhaseManager.cs` | เพิ่ม event เมื่อ Phase ใหม่ unlock |

### ✅ Integration Checkpoint M4-T5

```
[ ] Phase unlock → Popup แสดงสิ่งที่ปลดล็อกใหม่
[ ] Phase logic เดิม ไม่กระทบ
```

---

## M4-T6 — Eco City / Carbon Crisis Popup

### ไฟล์ที่สร้างใหม่
- `EcoCityPopup.cs`

### ไฟล์ที่ต้อง touch (เฉพาะจุด)
- ไม่มี — subscribe event จาก Carbon system ที่มีอยู่แล้ว

### ✅ Integration Checkpoint M4-T6

```
[ ] Carbon สูงเกิน threshold → Crisis warning แสดง
[ ] Eco City unlock → Popup แสดง
[ ] Carbon system เดิม ไม่กระทบ
```

---

### 🏁 M4 — Final Integration Checkpoint

```
[ ] ทดสอบ full session: เก็บของ → สร้างเมือง → synergy → นอน → daily summary
[ ] ไม่มี NullReference, Error ใน Console ตลอด session
[ ] Performance ปกติตลอด
[ ] M4 DONE ✅ → Project Complete
```

---
---

## 📊 ไฟล์ทั้งหมดที่ต้องสร้างใหม่

| ไฟล์ | Milestone | Task |
|---|---|---|
| `ItemPickupPopup.cs` | M1 | T1 |
| `InteractionHintUI.cs` | M1 | T2 |
| `BossVictoryPanel.cs` | M1 | T3 |
| `BuffNotificationToast.cs` | M1 | T4 |
| `BuildingInfoPanel.cs` | M2 | T1 |
| `CityBuffReminderUI.cs` | M2 | T2 |
| `ProductionItemPickup.cs` | M2 | T3 |
| `RDActivatePopup.cs` | M2 | T4 |
| `BuffStackCapDialogue.cs` | M3 | T1 |
| `BuildingSynergySystem.cs` | M3 | T2 |
| `SynergyNotificationUI.cs` | M3 | T2 |
| `BuildingDurabilityWarning.cs` | M4 | T1 |
| `NPCRelationshipMilestone.cs` | M4 | T3 |
| `AnimalFarmProducePopup.cs` | M4 | T4 |
| `PhaseUnlockPopup.cs` | M4 | T5 |
| `EcoCityPopup.cs` | M4 | T6 |

**รวม: 16 ไฟล์ใหม่**

---

## 📊 ไฟล์ที่ต้อง touch (เฉพาะ hook point)

| ไฟล์เดิม | แตะเฉพาะ | Milestone |
|---|---|---|
| `MonsterDropSystem.cs` | event callback หลัง drop | M1-T1 |
| `FarmInteraction.cs` | event callback หลัง harvest | M1-T1 |
| `BossHeartManager.cs` | event หลัง boss ตาย | M1-T3 |
| `KappaBuffSystem.cs` | event Buff apply/expire | M1-T4 |
| `BuildingDataCatalog` | field AM007–010 + synergyPairs[] | M2-T1, M3-T2 |
| `CityBuildingSystem.cs` | hook OnBuildingPlaced + OnBuildingRemoved + Production | M2-T3, M3-T2, M4-T1 |
| `AmusementBuffSystem.cs` | hook Stack Count == Cap | M3-T1 |
| `BuildingInfoPanel.cs` | เพิ่ม Synergy Tab เท่านั้น | M3-T3 |
| `City Map View UI` | เพิ่ม Synergy Toggle เท่านั้น | M3-T4 |
| `NPCRelationshipSystem.cs` | event heart milestone | M4-T3 |
| `AnimalFarmSystem.cs` | event สัตว์ผลิตครบรอบ | M4-T4 |
| `GamePhaseManager.cs` | event Phase unlock | M4-T5 |
| `Daily Summary (existing)` | เพิ่ม edge case เท่านั้น | M4-T2 |

**รวม: 13 ไฟล์ที่ touch เฉพาะจุด**

---

*Fantasy Merchant UI Polish Dev Plan v1.0 — เขียนด้วยความรัก 🎮*
*อ้างอิง: UI_Feedback_Polish_Design_v2.2 | กฎ: surgical edit only, new system = new file*
