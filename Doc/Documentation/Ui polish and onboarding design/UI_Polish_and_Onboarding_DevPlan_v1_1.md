# 🗺️ Fantasy Merchant — Dev Plan: UI Polish + Onboarding
### ฉบับรวม | v1.3 | อัปเดต: 2026-05-20
> อ้างอิง: `UI_Polish_and_Onboarding_Design_v1.1.md` · `MASTER_Overview_UPDATED_Rev3.md`
> **ตาราง data อาคาร (แผน · ยังไม่ลง repo):** [`Building_Catalog_Data_Spec_v1_0.md`](Building_Catalog_Data_Spec_v1_0.md)
> กฎ: surgical edit only · ระบบใหม่ = ไฟล์ใหม่ · test ทีละ task · stop หลัง checkpoint

---

## 📋 ลำดับงานรวม (อัปเดต 2026-05-20)

```
1. Merchant Progression MP0b–MP5   ← ทำจบก่อน (DevPlan แยก)
2. UI Polish M1–M4 + Onboarding
3. BuildingCityBuffData P2 (buff AM007–010) — คู่หรือหลัง MP5
```

> Dev Plan ระบบเลเวล: [`Merchant_Progression_DevPlan_v1_1.md`](Merchant_Progression_DevPlan_v1_1.md) · Hero: [`Hero_System_DevPlan_v1_4.md`](../Hero_System_Design_/Hero_System_DevPlan_v1_4.md)

---

## 📋 Data pass อาคาร (แผน — บางส่วนลงแล้ว)

| ลำดับ | งาน | ไฟล์ | โค้ด? |
|-------|-----|------|------|
| P0 | เอกสารแผนสอดคล้อง | `Building_Catalog_Data_Spec_v1_0.md` + Design/DevPlan v1.3 | ✅ |
| P1 | เพิ่ม AM007–010 · แก้ `unlockLevel` AM001–06 · ราคาตามสเปก § 💰 | `BuildingDB.json` | ✅ data · **รอ runtime sign-off** → [`UI_Polish_P1_BuildingDB_Integration_Checkpoint.md`](UI_Polish_P1_BuildingDB_Integration_Checkpoint.md) |
| P2 | caps + perBuilding AM007–010 | `BuildingCityBuffData.json` | ไม่ (buff ยังไม่ทำงานจน P3) |
| P3 | รองรับ Tourism / Speed / Cooldown | `CityBuffManager` + catalog JSON types | ใช่ |
| P4 | Synergy 10 คู่ | `BuildingSynergyPairs.json` (ใหม่) + M3-T2 | ใช่ |

> ร้าน Building Shop: หลัง P1 รายการ AM007–010 โผล่อัตโนมัติถ้า `npcBuyPrice > 0` (ไม่ต้องแตะ `ItemDB`)  
> ราคาซื้อ–ขาย / ROI / stack: [`Building_Catalog_Data_Spec_v1_0.md`](Building_Catalog_Data_Spec_v1_0.md) § 💰

---

## 📋 กฎการแก้ไข (ห้ามละเมิดทุก task)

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

## 🏁 วิธีใช้ Checkpoint

```
1. สร้าง / แก้ไฟล์ตามที่ระบุ
2. รัน Game → ทดสอบ case ใน checklist
3. ผ่านทุก case → mark ✅ แล้วไปต่อ
4. ไม่ผ่าน → แก้เฉพาะจุด → กลับไปข้อ 2
5. ห้ามข้าม checkpoint ไปทำ task ถัดไป
```

---

## 🗓️ Build Order รวม

```
[ก่อน UI Polish ปลดล็อกอาคาร]  Merchant Progression MP0–MP5
  แผน: Merchant_Progression_Design_v1_1.md + Hero_System_Design_v1_7.md (Dual Gate)
  MP0b: BuildingDB unlockLevel ทุก AM = 1 ชั่วคราว
  MP5: คืน unlock สวนสนุก + checkpoint ปลดล็อก

[ก่อนเริ่ม M1]  Phase 4 §U4 → §U6 → §U7 ต้องปิดก่อน (ถ้ายังไม่ปิด)

Track A: UI Polish M1–M2      ┐
Track B: §OB1–OB2             ┘  ทำคู่กัน / ต่อกันทันที

Track C: UI Polish M3         ┐
Track D: §OB4–OB5             ┘  ทำคู่กัน

Track E: UI Polish M4         ← ทำก่อน §OB3!
         ↳ M4-T5 done → §OB3 (Phase Unlock hooks)
         ↳ M4 ครบ → §OB6 (Regression)

[หลังครบทั้งหมด] → Asset Pass → Early Access
```

> ⚠️ §OB3 ต้องรอ M4-T5 เสร็จก่อนเสมอ (ใช้ PhaseUnlockPopup.cs จาก M4-T5)

---

## 📦 Milestone Overview

| Milestone | ชื่อ | ระบบ | ความสำคัญ |
|-----------|------|------|-----------|
| **M1** | Core Feel | Item Pickup · Interaction Hints · Boss Victory · Buff Toast | 🔴 ทำก่อน |
| **M2** | City Clarity | Building Info Panel · City Buff Reminder · Production Popup | 🟡 |
| **§OB1–OB2** | Onboarding Act 1–2 | First Session Guide · UI Gate | 🟡 ทำคู่ M1–M2 |
| **M3** | Strategic Depth | Synergy · Buff Stack Cap Dialogue | 🟡 |
| **§OB4–OB5** | Onboarding Act 3 | Contextual Hints · Day-Gate Resolver | 🟡 ทำคู่ M3 |
| **M4** | Polish & QoL | Durability · Daily Summary · Misc | 🟠 |
| **§OB3** | Phase Unlock hooks | ต้องรอ M4-T5 (PhaseUnlockPopup.cs) | 🟠 ทำหลัง M4-T5 |
| **§OB6** | Regression | Full Onboarding Session Test | 🟠 ทำสุดท้าย |

---

---

# 🔴 Milestone 1 — Core Feel

> เป้าหมาย: ผู้เล่นรู้ว่าได้อะไร ทำอะไรได้ และรู้สึก rewarded

---

## M1-T1 — Item Pickup Popup

**ไฟล์ใหม่:** `ItemPickupPopup.cs`

**ไฟล์ที่ touch (hook เท่านั้น):**

| ไฟล์ | Hook point |
|------|-----------|
| `MonsterDropSystem.cs` | event callback หลัง drop item สำเร็จ |
| `FarmInteraction.cs` | event callback หลัง harvest สำเร็จ |

**Spec:** Floating popup ลอยขึ้นจากฮีโร่ · icon + ชื่อ + จำนวน + Rarity badge + ราคาขาย · animation ตาม Rarity · กรณีพิเศษ: กระเป๋าเต็ม / BossHeart / MagicFruit (ดูรายละเอียดใน Design Doc)

> 📌 **Toast Queue Policy (ใช้กับทุก popup/toast ในระบบ):**
> - Max **4 toast** บนจอพร้อมกัน (นับรวมทุกระบบ: Item / Buff / Durability / Synergy)
> - Toast ที่เกินจาก 4 ให้ **queue ไว้** แสดงต่อเมื่ออันบนสุดหายไปแล้ว
> - Priority: BossHeart > Legendary > Rare > อื่นๆ (ถ้า queue เต็ม ตัดอันล่างสุดออก)
> - ให้ implement `ToastQueueManager` เป็น singleton ใน `ItemPickupPopup.cs` หรือแยกเป็นไฟล์ใหม่ก็ได้
> - ทุก popup ใน M2–M4 ให้ผ่าน queue นี้ด้วย (ไม่ทำ queue ซ้อนกันเอง)

```
✅ Integration Checkpoint M1-T1
[ ] เก็บไอเทมปกติ → Popup ลอยขึ้นถูกต้อง
[ ] เก็บหลายชิ้นพร้อมกัน → Stack ซ้อนกัน ไม่ทับกัน
[ ] Legendary drop → Bounce in + Sparkle particle ครบ
[ ] BossHeart drop → Pulse แดง + เสียงพิเศษ
[ ] กระเป๋าเต็ม → dialog ถาม [เปิดกระเป๋า] [ทิ้งไว้]
[ ] Farm harvest → Popup ขึ้นเช่นกัน
[ ] ไฟล์อื่นที่ไม่เกี่ยว → ทำงานปกติ
```

---

## M1-T2 — Interaction Hints [E / F]

**ไฟล์ใหม่:** `InteractionHintUI.cs`

**ไฟล์ที่ touch:** ไม่มี — subscribe event จาก proximity detection ที่มีอยู่แล้ว

**Spec:** แสดง [E] / [F] + action label เหนือ object เมื่อฮีโร่เข้าใกล้ · Fade in/out ตามระยะ

> 📌 **Forward-compatibility:** ออกแบบ struct ให้มี `string contextLabel` field ตั้งแต่ต้น
> field นี้จะถูกเติมข้อความยาวขึ้น (เช่น "ไปทะเลสาบ — ตกปลา") ใน §OB4 ภายหลัง
> ตอน M1-T2 ให้ default เป็น string.Empty — ไม่ต้อง implement §OB4 logic ตอนนี้

```
✅ Integration Checkpoint M1-T2
[ ] เข้าใกล้ NPC → [E] "คุย" โชว์
[ ] เข้าใกล้ chest → [F] "เปิด" โชว์
[ ] ออกห่าง → Hint หาย
[ ] ไม่มี hint ค้างบนจอเมื่อไม่มี object ใกล้
[ ] contextLabel field มีอยู่ใน struct (แม้ยังไม่ใช้งาน)
[ ] ไม่กระทบ movement / interaction logic เดิม
```

---

## M1-T3 — Boss Victory Panel + Hero Dialogue

**ไฟล์ใหม่:** `BossVictoryPanel.cs`

**ไฟล์ที่ touch:**

| ไฟล์ | Hook point |
|------|-----------|
| `BossHeartManager.cs` | event หลัง boss ตาย → trigger `BossVictoryPanel` |

**Spec:** Victory screen · ชื่อบอส + drop summary + Hero dialogue สุ่มจาก pool · ปุ่ม [รับรางวัล]
Dialog pool → ดู Design Doc ส่วนที่ 3

```
✅ Integration Checkpoint M1-T3
[ ] บอสตาย → Victory Panel เปิด
[ ] แสดง drop summary ถูกต้อง
[ ] Hero dialogue ไม่ซ้ำกัน (สุ่มจาก pool)
[ ] กด [รับรางวัล] → Panel ปิด + Item drop
[ ] Boss fight logic เดิม ไม่กระทบ
[ ] กรณี boss ตายระหว่าง cutscene → handle ได้ไม่ crash
```

---

## M1-T4 — Buff Notification Toast

**ไฟล์ใหม่:** `BuffNotificationToast.cs`

**ไฟล์ที่ touch:**

| ไฟล์ | Hook point |
|------|-----------|
| `KappaBuffSystem.cs` | event Buff apply/expire |

**Spec:** Toast Apply / Expire / Stack Count ตามที่ออกแบบใน Design Doc

```
✅ Integration Checkpoint M1-T4
[ ] Buff apply → Toast "ใช้งาน" แสดง
[ ] Buff expire → Toast "หมดแล้ว" แสดง
[ ] Stack ×2+ → แสดง Stack Count
[ ] Toast หายเองหลัง 3 วินาที
[ ] Buff logic เดิม ไม่กระทบ
```

---

### 🏁 M1 Final Checkpoint

```
[ ] Full gameplay loop: เดิน → เก็บของ → สู้ → ขาย → นอน — ทุก popup ทำงาน
[ ] Console ไม่มี Error
[ ] M1 DONE ✅ → แจ้งก่อนเริ่ม M2
```

---

---

# 🟡 Milestone 2 — City Clarity

> เป้าหมาย: ผู้เล่นเข้าใจเมืองตัวเอง รู้ว่า Buff ใด Active

---

## M2-T1 — Building Info Panel

**ไฟล์ใหม่:** `BuildingInfoPanel.cs`

**ไฟล์ที่ touch:**

| ไฟล์ | Hook point |
|------|-----------|
| `BuildingDataCatalog` | เพิ่ม field `buildingDescription`, `buffDescription` สำหรับ AM007–AM010 · ตัวเลขจาก [`Building_Catalog_Data_Spec_v1_0.md`](Building_Catalog_Data_Spec_v1_0.md) |

**Spec:** Panel ด้านข้าง · Tab สถานะ / รายได้ / Synergy · Layout ดู Design Doc M2-T1  
**ราคา (AM):** ซื้อ / ขายคืน 50% / สุทธิต่อชม. / Lv. ปลดล็อก / จำนวนหลังสูงสุด — ตัวเลขจาก [`Building_Catalog_Data_Spec_v1_0.md`](Building_Catalog_Data_Spec_v1_0.md) § 💰

```
✅ Integration Checkpoint M2-T1
[ ] คลิก / กด E อาคาร → Panel เปิด
[ ] ข้อมูลสถานะ / รายได้ / Buff แสดงถูกต้อง
[ ] สวนสนุก: แสดงราคาซื้อ · ขายคืน · สุทธิ/ชม. · ปลดล็อก Lv. · cap หลัง (ตรงสเปก § 💰)
[ ] ปุ่ม [อัปเกรด] ทำงาน
[ ] ปุ่ม [ขายคืน] ทำงาน พร้อมยืนยัน
[ ] อาคารที่ MAX → ปุ่ม Upgrade ปิด
[ ] Building logic เดิม ไม่กระทบ
```

---

## M2-T2 — City Buff Reminder

**ไฟล์ใหม่:** `CityBuffReminderUI.cs`

**ไฟล์ที่ touch:** ไม่มี — subscribe event Enter City Zone

**Spec:** แสดงครั้งเดียวต่อ session เมื่อเข้าเมือง · รายการ Buff ที่ Active ทั้งหมด

```
✅ Integration Checkpoint M2-T2
[ ] เข้าเมือง → Reminder แสดงครั้งเดียว
[ ] Buff list ถูกต้อง
[ ] กด [ปิด] → หาย ไม่ขึ้นอีกจนกว่าจะออกแล้วกลับมา
[ ] ถ้าไม่มี Buff → ไม่แสดง (หรือ message "ยังไม่มี Buff Active")
```

---

## M2-T3 — Production Item Pickup Popup

**ไฟล์ใหม่:** `ProductionItemPickup.cs`

**ไฟล์ที่ touch:**

| ไฟล์ | Hook point |
|------|-----------|
| `CityBuildingSystem.cs` | hook Production complete event |

```
✅ Integration Checkpoint M2-T3
[ ] อาคาร PR ผลิตสำเร็จ → Popup แสดง
[ ] หลายอาคารพร้อมกัน → Stack
[ ] กด [เก็บ] → ไอเทมเข้ากระเป๋า
[ ] Production logic เดิม ไม่กระทบ
```

---

## M2-T4 — R&D Activate Popup

**ไฟล์ใหม่:** `RDActivatePopup.cs`

```
✅ Integration Checkpoint M2-T4
[ ] กด Activate R&D → Popup แสดงผล
[ ] ข้อมูล Buff / Effect ถูกต้อง
[ ] R&D logic เดิม ไม่กระทบ
```

---

### 🏁 M2 Final Checkpoint

```
[ ] ทดสอบ city session: สร้างอาคาร → เข้า city → ดู Buff Reminder → คลิก building → ดู Panel
[ ] Console ไม่มี Error
[ ] M2 DONE ✅ → เริ่ม §OB1–OB3 ได้เลย
```

---

---

# 🟡 Onboarding Track A — §OB1–OB3
### ทำคู่กับหรือหลัง M1–M2 ทันที

---

## §OB1 — First Session Guide

**ไฟล์ใหม่:** `FirstSessionGuide.cs`

**ไฟล์ที่ touch:**

| ไฟล์ | Hook point |
|------|-----------|
| `GameBootstrapper.cs` | เพิ่ม `FirstSessionGuide.Initialize()` if `PlayerPrefs` first time เท่านั้น |

**Spec:** State machine 3 state (FARM → SELL → SLEEP) · Arrow + 1 บรรทัด + [E/F] hint · ข้ามได้ [Esc] หรือ 10 วินาที

```
✅ Integration Checkpoint §OB1
[ ] เกมใหม่ → Guide state = FARM_INTRO · arrow ชี้ถูกต้อง
[ ] เก็บ item แรก → state เปลี่ยน · ข้อความขึ้น
[ ] ขาย item ครั้งแรก → state เปลี่ยน · Gold แสดง
[ ] นอนครั้งแรก → Guide จบ · ไม่มี arrow อีก
[ ] กด [Esc] ระหว่าง Guide → Skip ได้ · ไม่ crash
[ ] เกมที่ 2 (not first session) → Guide ไม่แสดง
[ ] Bootstrap / save / movement ทำงานปกติ
```

---

## §OB2 — Progressive UI Gatekeeper

**ไฟล์ใหม่:** `OnboardingUIGatekeeper.cs`

**ไฟล์ที่ touch:** UI prefab แต่ละชิ้น — เพิ่ม `OnboardingUIGatekeeper` component เท่านั้น

| UI Element | ซ่อนจนกว่า |
|-----------|-----------|
| Economy Dashboard `[L]` | อาคาร 3+ หลัง |
| Utility tab ใน City | Day 9 / MikChang trigger |
| Dungeon floor selector F2+ | Clear F1 boss |
| Synergy tab | สร้างอาคาร 2 หลังที่มี pair |
| Raid alert UI | City มีอาคาร 5+ หลัง |

```
✅ Integration Checkpoint §OB2
[ ] วันที่ 1: Dashboard [L] ซ่อน
[ ] มีอาคาร 3+: Dashboard [L] แสดง + Phase Unlock popup
[ ] Dungeon F2 selector ปิดจนกว่า F1 boss ตาย
[ ] Utility tab ซ่อนจนกว่า Day 9
[ ] ทุก UI ที่ถูกซ่อน → logic เบื้องหลังทำงานปกติ
[ ] Load save → UI gate state โหลดถูกต้อง
```

---

## §OB3 — Phase Unlock Popup Triggers

> ⚠️ **Build Order:** `PhaseUnlockPopup.cs` สร้างใน **M4-T5** เท่านั้น
> §OB3 ทำเฉพาะ event hook / trigger mapping — ไม่สร้างไฟล์ใหม่
> ต้องรอให้ **M4-T5 เสร็จก่อน** จึงจะ implement §OB3 ได้

**ใช้ไฟล์:** `PhaseUnlockPopup.cs` *(สร้างที่ M4-T5 — ห้ามสร้างซ้ำ)*

**ไฟล์ที่ touch (hook เท่านั้น):**

| ไฟล์ | Hook point |
|------|-----------|
| `LakeNavContext.cs` | `OnEnterLake` (first time) |
| `DungeonProgressManager.cs` | `OnFloorUnlocked(1)` |
| `OnboardingUIGatekeeper.cs` | `OnDashboardUnlocked` |
| `UtilitiesManager.cs` | `OnFirstUtilityUnlocked` |
| `NightMarketController.cs` | `OnFirstOpen` |

```
✅ Integration Checkpoint §OB3
⚠️ ทำได้เมื่อ M4-T5 (PhaseUnlockPopup.cs) เสร็จแล้วเท่านั้น
[ ] แต่ละ trigger → popup แสดงครั้งเดียว (ไม่ซ้ำ)
[ ] กด [ไปดู] → warp ไปโซนนั้นได้
[ ] กด [ทีหลัง] → ปิด
[ ] Load save → ไม่แสดง popup ที่เห็นแล้ว
[ ] M4-T5 logic เดิม ไม่กระทบ
```

---

---

# 🟡 Milestone 3 — Strategic Depth

> เป้าหมาย: Layer กลยุทธ์ — ผู้เล่นรู้สึกว่า layout มีความหมาย

---

## M3-T1 — Buff Stack Cap Dialogue

**ไฟล์ใหม่:** `BuffStackCapDialogue.cs`

**ไฟล์ที่ touch:**

| ไฟล์ | Hook point |
|------|-----------|
| `CityBuffManager.cs` *(หรือ bridge ใหม่)* | hook เมื่อจำนวนสำเนาอาคาร amusement ถึง cap ต่อ id |

**Spec:** Popup พิเศษ + Particle + Hero dialogue pool แต่ละอาคาร · dialog ดู Design Doc ส่วนที่ 3

> 📌 **Cap Value Source:** อ่าน cap / perCopy จาก **`BuildingCityBuffData.json`** (+ นับสำเนาจาก `BuildingSystem`) เท่านั้น — **ห้าม hardcode** ใน `BuffStackCapDialogue.cs`  
> *(ชื่อ `AmusementBuffSystem.cs` ใน archive v2.2 = แผนไฟล์ใหม่ทางเลือก — runtime ปัจจุบันใช้ `CityBuffManager`)*  
> ตาราง cap ครบ (รวม perCopy · unlockLevel · ราคา NPC): [`Building_Catalog_Data_Spec_v1_0.md`](Building_Catalog_Data_Spec_v1_0.md) § AM001–AM010  
> สรุป MAX สำหรับ checkpoint:
>
> | อาคาร | Cap (หลัง) | Buff MAX |
> |-------|-----------|---------|
> | AM001 ม้าหมุน | ×4 | Happiness +20 |
> | AM002 รถไฟเหาะ | ×2 | ATK +16% |
> | AM003 บ้านผีสิง | ×3 | Crit Rate +15% |
> | AM004 Ferris Wheel | ×2 | Stamina Regen +20 |
> | AM005 Water Park | ×1 | Triple Buff |
> | AM006 Theme Park | ×1 | ALL Stats +10% |
> | AM007 โรงละคร | ×2 | Tourism +30% |
> | AM008 สนามกีฬา | ×2 | DEF +20% |
> | AM009 สวนสัตว์ | ×2 | Happiness +20 *(cap รวมเมือง 40 — ดูสเปก)* |
> | AM010 อาเขต | ×2 | Speed +16%, CD −10% |

```
✅ Integration Checkpoint M3-T1
[ ] AM001 ×4 → Popup + Particle ชมพูทอง + Dialog อบอุ่น
[ ] AM002 ×2 → Popup + Particle แดงส้ม + Dialog ตื่นเต้น
[ ] AM003 ×3 → Popup + Particle ม่วงผี + Dialog ลึกลับ
[ ] AM004 ×2 → Popup + Particle ฟ้าทอง + Dialog โรแมนติก
[ ] AM005 ×1 → Popup + Particle น้ำทะเล + Triple Buff แสดง
[ ] AM006 ×1 → Popup + Firework ทั้งเมือง + ALL Stats แสดง
[ ] AM007 ×2 → Popup + Particle ม่วงทอง + Confetti
[ ] AM008 ×2 → Popup + Particle น้ำเงินเงิน + เสียงเชียร์
[ ] AM009 ×2 → Popup + Particle เขียวทอง + เสียงเด็ก
[ ] AM010 ×2 → Popup + Particle ฟ้าไซเบอร์ + 8-bit sound
[ ] Dialog ไม่ซ้ำกัน 2 ครั้งติดกัน
[ ] Buff Cap คำนวณถูกต้องตามตาราง
[ ] CityBuffManager / BuildingSystem เดิม ไม่กระทบ
```

---

## M3-T2 — Building Synergy System + Notification

**ไฟล์ใหม่:** `BuildingSynergySystem.cs`, `SynergyNotificationUI.cs`

**ไฟล์ที่ touch:**

| ไฟล์ | Hook point |
|------|-----------|
| `CityBuildingSystem.cs` | hook `OnBuildingPlaced` + `OnBuildingRemoved` |
| `BuildingDataCatalog` | เพิ่ม `synergyPairs[]` field |

**Synergy 10 คู่** (รายละเอียด + ชื่อไทย: [`Building_Catalog_Data_Spec_v1_0.md`](Building_Catalog_Data_Spec_v1_0.md) § Synergy):

| # | คู่ (ID) | Bonus |
|---|----------|-------|
| 1 | **RS001 / RS002 / RS003** + **SV003** | Residents ใช้จ่าย +20% |
| 2 | AM002 + SV002 | รายได้ +25% |
| 3 | AM001 + EC001 | Happiness +5 & Trade +10% |
| 4 | PR002 + WT002 | Carbon Offset −15 |
| 5 | PR003 + SE003 | Crystal +30% |
| 6 | AM005 + SV004 | Tourism ×2 |
| 7 | AM004 + SE001 | Stamina Regen +10 |
| 8 | EC003 + EC002 | Passive Income +20% |
| **9** | **AM003 + AM006** | **Crit +3% (ทะลุ Cap!)** |
| 10 | WT003 + AM004 | Happiness +3 & Carbon −10 |

> 📐 **ระยะ Synergy (ตรงกับสเปก + MASTER Rev3):** Manhattan distance ≤ **5 tiles** จาก **center tile → center tile** ของแต่ละอาคาร (ไม่ใช่ Euclidean · ไม่วัดจากขอบอาคาร)
> (เช่น อาคาร 3×3 → center = tile [1,1])

```
✅ Integration Checkpoint M3-T2
[ ] วาง 2 อาคาร Synergy ใกล้กัน → Toast + Glow + Particle เชื่อม
[ ] ขายอาคาร → Toast Deactivate + Glow หาย + Particle ขาด
[ ] อาคารพัง → Deactivate ถูกต้อง
[ ] อาคารห่างเกิน 5 tiles → ไม่ Synergy
[ ] Rare Synergy #9 → ทะลุ Cap ได้จริง
[ ] Dialog สุ่มถูกต้อง ไม่ซ้ำ
[ ] CityBuildingSystem เดิม ไม่กระทบ
```

---

## M3-T3 — Synergy Tab ใน Building Info Panel

**ไฟล์ที่ touch:** `BuildingInfoPanel.cs` — เพิ่ม Synergy Tab เท่านั้น

```
✅ Integration Checkpoint M3-T3
[ ] อาคารที่มี Synergy active → Tab แสดงข้อมูลถูกต้อง
[ ] อาคารที่ยังไม่มี Synergy → Tab แสดง hint วิธีปลดล็อก
[ ] อาคารที่ไม่มี Synergy pair → Tab ว่าง / ซ่อน
[ ] Tab อื่น ทำงานปกติ
```

---

## M3-T4 — Synergy Map Overlay

**ไฟล์ที่ touch:** City Map View UI — เพิ่ม Toggle เท่านั้น

```
✅ Integration Checkpoint M3-T4
[ ] Toggle ON → เส้นเชื่อม Active Synergy แสดง
[ ] Toggle OFF → เส้นทั้งหมดหาย
[ ] ใกล้แต่ไม่ถึง 5 tiles → เส้นประ
[ ] Map view เดิม ไม่กระทบ
```

---

### 🏁 M3 Final Checkpoint

```
[ ] City layout ที่มี synergy หลาย pair → Buff คำนวณถูกต้อง
[ ] Rare Synergy #9 ทะลุ Cap ได้จริง
[ ] ขาย / พัง / ซ่อม → Synergy state ถูกต้องตลอด
[ ] Map overlay แสดงครบ
[ ] Performance ไม่ drop ใน city ขนาดใหญ่
[ ] M3 DONE ✅ → แจ้งก่อนเริ่ม §OB4–OB5
```

---

---

# 🟡 Onboarding Track B — §OB4–OB5
### ทำคู่กับ / หลัง M3

---

## §OB4 — Contextual Hint Labels

**ไฟล์ที่ touch:** `InteractionHintUI.cs` — เพิ่ม `contextLabel` field เท่านั้น

```
✅ Integration Checkpoint §OB4
[ ] Gate ไป Lake → [E] "ไปทะเลสาบ — ตกปลา"
[ ] Gate ไป Dungeon → [E] "เข้า Dungeon — ต้องมีฮีโร่"
[ ] MikChang → [E] "ร้านระบบสาธารณูปโภค"
[ ] Interaction logic เดิม ไม่กระทบ
```

---

## §OB5 — Day-Gate Unlock Hooks

**ไฟล์ใหม่:** `OnboardingDayGateResolver.cs`

**ไฟล์ที่ touch:**

| ไฟล์ | Hook point |
|------|-----------|
| `DailyCycleSystem.cs` | เพิ่ม `OnboardingDayGateResolver.OnDayAdvanced(day)` hook เท่านั้น |

```
✅ Integration Checkpoint §OB5
[ ] Day 4 → City Pad slot 1 เปิด + Building Info Panel แสดงได้
[ ] Day 9 → Utility tab ปรากฏ + MikChang spawn
[ ] DailyCycleSystem logic เดิม ไม่กระทบ
[ ] Save & Load → Day gate state ไม่ reset
```

---

---

# 🟠 Milestone 4 — Polish & QoL

> เป้าหมาย: เสริมประสบการณ์ ป้องกัน confusion ใน edge case

---

## M4-T1 — Building Durability Warning

**ไฟล์ใหม่:** `BuildingDurabilityWarning.cs`

**ไฟล์ที่ touch:**

| ไฟล์ | Hook point |
|------|-----------|
| `CityBuildingSystem.cs` | hook เมื่อ Durability < threshold |

```
✅ Integration Checkpoint M4-T1
[ ] Durability < 30% → Warning icon บนอาคาร
[ ] Toast แจ้งชื่อ + ความทนทานที่เหลือ
[ ] Durability = 0 → อาคาร inactive + Synergy deactivate
[ ] Durability > 30% → Warning หาย
[ ] Logic เดิม ไม่กระทบ
```

---

## M4-T2 — Daily Summary Edge Cases

**ไฟล์ที่ touch:** Daily Summary ที่มีอยู่แล้ว — เพิ่ม edge case เท่านั้น ห้าม rewrite

```
✅ Integration Checkpoint M4-T2
[ ] วันที่ไม่มีรายได้ → message พิเศษ ไม่ crash
[ ] Blood Moon วันนั้น → highlight event
[ ] Synergy break วันนั้น → แจ้งใน summary
[ ] Summary ปกติ ยังทำงานได้เหมือนเดิม
```

---

## M4-T3 — NPC Relationship Milestone

**ไฟล์ใหม่:** `NPCRelationshipMilestone.cs`

**ไฟล์ที่ touch:**

| ไฟล์ | Hook point |
|------|-----------|
| `NPCRelationshipSystem.cs` | event เมื่อ heart milestone ถึง threshold |

```
✅ Integration Checkpoint M4-T3
[ ] Heart ถึง milestone → Popup + Dialog แสดงถูกต้อง
[ ] Marriage result → แสดงผลถูกต้อง
[ ] Relationship logic เดิม ไม่กระทบ
```

---

## M4-T4 — Animal Farm Produce Ready

**ไฟล์ใหม่:** `AnimalFarmProducePopup.cs`

**ไฟล์ที่ touch:**

| ไฟล์ | Hook point |
|------|-----------|
| `AnimalFarmSystem.cs` | event เมื่อสัตว์ผลิตครบรอบ |

```
✅ Integration Checkpoint M4-T4
[ ] สัตว์ผลิตครบรอบ → Popup แจ้ง
[ ] หลายตัวพร้อมกัน → Stack popup
[ ] Farm logic เดิม ไม่กระทบ
```

---

## M4-T5 — Phase Unlock Notification

**ไฟล์ใหม่:** `PhaseUnlockPopup.cs`

**ไฟล์ที่ touch:**

| ไฟล์ | Hook point |
|------|-----------|
| `GamePhaseManager.cs` | event เมื่อ Phase ใหม่ unlock |

```
✅ Integration Checkpoint M4-T5
[ ] Phase unlock → Popup แสดงสิ่งที่ปลดล็อกใหม่
[ ] Phase logic เดิม ไม่กระทบ
```

---

## M4-T6 — Eco City / Carbon Crisis Popup

**ไฟล์ใหม่:** `EcoCityPopup.cs`

**ไฟล์ที่ touch:** ไม่มี — subscribe event จาก Carbon system

```
✅ Integration Checkpoint M4-T6
[ ] Carbon สูงเกิน threshold → Crisis warning แสดง
[ ] Eco City unlock → Popup แสดง
[ ] Carbon system เดิม ไม่กระทบ
```

---

### 🏁 M4 Final Checkpoint

```
[ ] Full session: เก็บของ → สร้างเมือง → synergy → นอน → daily summary
[ ] ไม่มี NullReference / Error ใน Console ตลอด session
[ ] Performance ปกติตลอด
[ ] M4 DONE ✅ → เริ่ม §OB6 Regression
```

---

---

# 🟠 Onboarding Track C — §OB6 Full Regression
### ทำสุดท้าย หลัง M1–M4 ครบทั้งหมด

## §OB6 — Full Onboarding Regression

> 🛠️ **Debug Tool (Editor Only):** ก่อน regression ให้เพิ่ม shortcut `[Ctrl+Shift+D]` → input day number → skip ไปวันนั้นได้ทันที
> ทำใน `DailyCycleSystem.cs` เฉพาะ `#if UNITY_EDITOR` block — ไม่กระทบ build จริง
> ช่วยลดเวลา test จาก 24+ นาที/รอบ เหลือไม่กี่นาที

```
✅ Integration Checkpoint §OB6
[ ] Debug skip-to-day ทำงานใน Editor (Ctrl+Shift+D → input N → skip)
[ ] Debug skip ไม่มีผลใน build จริง (#if UNITY_EDITOR)
[ ] Full session Day 1–14: ทุก unlock trigger ถูกต้องตามลำดับ
[ ] ผู้เล่นไม่เห็น Dashboard / Dungeon F2+ / Utility ก่อนกำหนด
[ ] ระบบที่ซ่อน (save / economy / combat) ทำงานปกติ ไม่มี null ref
[ ] Phase 1–4 tests ยัง pass ทั้งหมด (ไม่มี regression)
[ ] Save & Load กลางวัน gate ใดก็ได้ → state ถูกต้อง
[ ] Console ไม่มี Error ตลอด session Day 1–14
[ ] §OB6 DONE ✅ → UI Polish + Onboarding OFFICIAL CLOSE ✅
```

---

---

## 📊 ไฟล์ใหม่ทั้งหมด (รวม UI Polish + Onboarding)

| ไฟล์ | Milestone / § | Task |
|------|-------------|------|
| `ItemPickupPopup.cs` | M1 | T1 |
| `InteractionHintUI.cs` | M1 | T2 |
| `BossVictoryPanel.cs` | M1 | T3 |
| `BuffNotificationToast.cs` | M1 | T4 |
| `BuildingInfoPanel.cs` | M2 | T1 |
| `CityBuffReminderUI.cs` | M2 | T2 |
| `ProductionItemPickup.cs` | M2 | T3 |
| `RDActivatePopup.cs` | M2 | T4 |
| `FirstSessionGuide.cs` | §OB1 | — |
| `OnboardingUIGatekeeper.cs` | §OB2 | — |
| `BuffStackCapDialogue.cs` | M3 | T1 |
| `BuildingSynergySystem.cs` | M3 | T2 |
| `SynergyNotificationUI.cs` | M3 | T2 |
| `OnboardingDayGateResolver.cs` | §OB5 | — |
| `BuildingDurabilityWarning.cs` | M4 | T1 |
| `NPCRelationshipMilestone.cs` | M4 | T3 |
| `AnimalFarmProducePopup.cs` | M4 | T4 |
| `PhaseUnlockPopup.cs` | M4 / §OB3 | T5 |
| `EcoCityPopup.cs` | M4 | T6 |

**รวม: 19 ไฟล์ใหม่**

---

## 📊 ไฟล์ที่ touch (hook เท่านั้น)

| ไฟล์เดิม | แตะเฉพาะ | Milestone / § |
|---------|---------|-------------|
| `MonsterDropSystem.cs` | event callback หลัง drop | M1-T1 |
| `FarmInteraction.cs` | event callback หลัง harvest | M1-T1 |
| `BossHeartManager.cs` | event หลัง boss ตาย | M1-T3 |
| `KappaBuffSystem.cs` | event Buff apply/expire | M1-T4 |
| `BuildingDataCatalog` | field AM007–010 + synergyPairs[] *(หรือ `BuildingSynergyPairs.json`)* | M2-T1, M3-T2 · ดู [`Building_Catalog_Data_Spec_v1_0.md`](Building_Catalog_Data_Spec_v1_0.md) |
| `CityBuildingSystem.cs` | OnBuildingPlaced + OnBuildingRemoved + Production + Durability | M2-T3, M3-T2, M4-T1 |
| `CityBuffManager.cs` / `BuildingSystem.cs` | hook สำเนาถึง cap (ผ่าน bridge ใหม่ได้) | M3-T1 |
| `BuildingInfoPanel.cs` | เพิ่ม Synergy Tab เท่านั้น | M3-T3 |
| `City Map View UI` | เพิ่ม Synergy Toggle เท่านั้น | M3-T4 |
| `NPCRelationshipSystem.cs` | event heart milestone | M4-T3 |
| `AnimalFarmSystem.cs` | event สัตว์ผลิตครบรอบ | M4-T4 |
| `GamePhaseManager.cs` | event Phase unlock | M4-T5 |
| `Daily Summary (existing)` | เพิ่ม edge case เท่านั้น | M4-T2 |
| `GameBootstrapper.cs` | `FirstSessionGuide.Initialize()` if first time | §OB1 |
| `InteractionHintUI.cs` | เพิ่ม `contextLabel` field | §OB4 |
| `DailyCycleSystem.cs` | `OnboardingDayGateResolver.OnDayAdvanced(day)` hook | §OB5 |
| UI prefabs (Dashboard btn, Utility tab, Dungeon selector) | เพิ่ม `OnboardingUIGatekeeper` component | §OB2 |

**รวม: 17 ไฟล์ที่ touch เฉพาะจุด**

---

## 🏆 OFFICIAL CLOSE

```
UI Polish + Onboarding OFFICIAL CLOSE

วันที่:              ___________
M1 Core Feel:        ___/___
M2 City Clarity:     ___/___
§OB1–OB3:            ___/___
M3 Strategic Depth:  ___/___
§OB4–OB5:            ___/___
M4 Polish & QoL:     ___/___
§OB6 Regression:     ___/___

Sign-off: มิ้ว
```

---

*Fantasy Merchant — UI Polish + Onboarding Dev Plan v1.1*
*อ้างอิง: UI_Polish_and_Onboarding_Design_v1.1.md · MASTER_Overview_UPDATED.md*
*กฎ: surgical edit only · new system = new file · stop หลัง checkpoint*
*อัปเดต: 2026-05-22 Rev1.1 — เพิ่ม Toast Queue Policy · Cap Value Source · Synergy Distance Rule · PhaseUnlockPopup Build Order · Debug Skip-to-Day 🎮*
