# 🌾 Farm Enhancement Design
**Fantasy Merchant** | v1.2 | 2026-05-25
อ้างอิง: `GameData_FarmAndCraft.md` · `WeaponCraft_ByHero_v1_2.md` · `SeasonFarmCraft_Implementation_Checklist.md` · `UI_Polish_Implementation_Plan_v1_0.md`

## Changelog

**v1.2 — Cross-check รอบ 2 (ตรวจ conflict ระดับไฟล์ + spec ขาด):**
- **[FIX-8]** `FarmInteraction.cs` ชนกับ UI Polish P1-A — เพิ่ม coordination note + ลำดับ touch
- **[FIX-9]** `UIManager.cs` ชนกับ UI Polish Phase 2–5 — เพิ่ม coordination note ใน Phase D
- **[FIX-10]** เพิ่ม Task B-8: ระบบซ่อม Tool ที่ NPC ที่ขาดหายไปใน Phase B
- **[FIX-11]** เพิ่ม Task C-0: เพิ่ม `AN-NEW01` (วัว) + `AN-NEW02` (หมู) ใน AnimalDB ก่อน Phase C
- **[FIX-12]** `WateringCanSeasonalConsume.cs` — ระบุชัดว่าเป็น **ไฟล์ใหม่** เพิ่มใน New Files Summary
- **[FIX-13]** เพิ่ม Checkpoint C-2 ที่ขาดไป: FarmTooltip ↔ InteractionHintUI integration test
- **[FIX-14]** §7 header แก้ "Wave 2" → ใช้ "Phase 2" ให้สอดคล้องกับ Impl Plan terminology
- **[FIX-15]** `NpcShopData.json` / `NpcShopPanel.cs` coordination note กับ UI Polish P1-C
- **[FIX-16]** แก้ Footer version "v1.0" → "v1.1" (ที่ผิดตั้งแต่ v1.1)

**v1.1 — Cross-check กับ UI_Polish_Implementation_Plan_v1_0:**
- **[FIX-1]** ลำดับ timing อ้างอิง Phase NC ให้ตรงกับ Impl Plan
- **[FIX-2]** GameClock hook — subscribe event เท่านั้น ไม่ rewrite · ยืนยัน DungeonSystem แทน MonsterDropSystem (ไม่มีใน repo)
- **[FIX-3]** เพิ่ม note dependency: `ItemPickupPopup` (UI Polish P1-A) ต้องพร้อมก่อน Tool drop feedback
- **[FIX-4]** SaveSystem frozen — Bridge pattern เท่านั้น (เหมือน `SaveSystemErrorNotifyBridge`)
- **[FIX-5]** `FarmTooltip` ควร reuse `InteractionHintUI` (UI Polish P1-B) แทนสร้างใหม่
- **[FIX-6]** `GameSaveFile` field ต้องทำหลัง PF-5 ป้องกัน merge conflict
- **[FIX-7]** RMB priority rule: `FarmTool` → ถือ Tool · `Equipment` → เปิด Detail Panel

---

## ❓ ทำก่อน UI Polish หรือทีหลัง?

> **คำตอบ: ทำทีหลัง UI Polish ค่ะ — แต่ออกแบบ spec ได้เลยตอนนี้**

| เหตุผล | รายละเอียด |
|--------|-----------|
| **ไม่ block UI Polish** | Farm Enhancement ไม่ได้ depend on toast queue / onboarding / synergy — ทำขนานกันได้ |
| **ระบบฟาร์มเดิม stable มาก** | Phase 1–8 ผ่านครบ · 305/307 EditMode tests ผ่าน · รื้อตอนนี้เสี่ยง regression |
| **Tools = ระบบใหม่ทั้งหมด** | `FarmToolSystem`, `FarmToolEquipSlot`, `FarmDecorationSystem` — ไฟล์ใหม่ล้วน ไม่กระทบ UI Polish wave |
| **ลำดับที่แนะนำ** | UI Polish Pre-Flight → Phase 1 → **Phase NC** → Phase 2 → **เริ่ม Farm Enhancement ควบคู่ Phase 3** เป็นต้นไป |

> ⚠️ **[FIX-14]** คำว่า "Wave" ไม่มีใน UI Polish Impl Plan — ใช้ "Phase" ตลอดเพื่อไม่สับสน (เช่น "ควบคู่ Phase 3" แทน "Wave 3")

---

## สารบัญ

1. [ระบบอุปกรณ์การเกษตร (Farm Tool System)](#1-ระบบอุปกรณ์การเกษตร)
2. [ระบบปลูกพืชแบบ Active (Active Planting)](#2-ระบบปลูกพืชแบบ-active)
3. [ระบบฟาร์มสัตว์แบบ Active (Active Animal Farm)](#3-ระบบฟาร์มสัตว์แบบ-active)
4. [ระบบตกแต่งฟาร์ม (Farm Decoration)](#4-ระบบตกแต่งฟาร์ม)
5. [ไอเทมใหม่ทั้งหมด — ID Reference](#5-ไอเทมใหม่ทั้งหมด--id-reference)
6. [ร้านค้า NPC — สิ่งที่ต้องแก้ไข](#6-ร้านค้า-npc--สิ่งที่ต้องแก้ไข)
7. [Implementation Plan](#7-implementation-plan)

---

## 1. ระบบอุปกรณ์การเกษตร

### 1.1 หลักการ

| กฎ | รายละเอียด |
|----|-----------|
| **คลิกขวา (RMB) = สวมใส่/ถือ** | คลิกขวาที่ Tool ในกระเป๋า → ฮีโร่ถือ Tool นั้น (เปลี่ยนได้ทุกเวลา) |
| **คลิกซ้าย (LMB) = ใช้งาน** | คลิกซ้ายที่ Object ในโลก → ฮีโร่ทำ Action ตาม Tool ที่ถืออยู่ |
| **Durability** | ทุก Tool เสื่อมสภาพต่อการใช้งาน · ซ่อมที่ NPC คราฟด้วย Gold |
| **Animation** | เปลี่ยน Sprite ฮีโร่ตาม Tool + Action ที่กำลังทำ (ท่าทางแยกต่างหาก) |
| **Tool Slot** | ช่อง "มือ" พิเศษใน `HeroActiveInventoryPanel` — แยกจาก Equipment Slot เดิม (Head/Body/Ring) |
| **Asset Store** | แนะนำหา 2D Top-Down Farm Animation Pack ที่มี watering/hoeing/axe/scythe animation — ใช้ร่วมกับ sprite swapping |

---

### 1.2 ตาราง Tool ทั้งหมด

#### 🪣 บัวรดน้ำ (Watering Can)

| ID | ชื่อ | Tier | วิธีได้ | Durability | ขนาดพื้นที่รด | พิเศษ | ราคาซื้อ NPC | ราคาขาย |
|----|------|------|---------|------------|--------------|-------|-------------|---------|
| TL-WC01 | บัวรดน้ำธรรมดา | Common | ซื้อ NPC | 100/100 | 1×1 ช่อง | — | **120G** | 60G |
| TL-WC02 | บัวรดน้ำพิเศษ | Rare | คราฟ NPC | 200/200 | **1×3 ช่อง** (แนวนอนหรือแนวตั้ง) | ฤดูร้อน: ไม่หักชาร์จคู่ | — | 480G |

> **วัตถุดิบ TL-WC02:** เหล็ก (MT004) ×2 · เฟืองทองแดง (MT007) ×3 · ผลึกคริสตัล (MT006) ×1
> ⚠️ `TL001 บัวรดน้ำอัตโนมัติ` (ID เดิมใน GameData) — ปรับเป็น TL-WC02 (บัวรดน้ำพิเศษ) แทน · ยกเลิก "อัตโนมัติ" — ต้องถือและคลิกเอง

---

#### ⛏️ พลั่วขุดดิน (Shovel)

| ID | ชื่อ | Tier | วิธีได้ | Durability | Action | ผลลัพธ์ | ราคาซื้อ NPC | ราคาขาย |
|----|------|------|---------|------------|--------|---------|-------------|---------|
| TL-SH01 | พลั่วธรรมดา | Common | ซื้อ NPC | 100/100 | คลิกซ้ายที่หิน | ได้ **หิน** (MT-ST01) เข้ากระเป๋า | **100G** | 50G |
| TL-SH02 | พลั่วพิเศษ | Rare | คราฟ NPC | 200/200 | เหมือนกัน | ได้หิน 2× + โอกาส 20% ได้ **แร่เหล็กดิบ** | — | 420G |

> **Action เพิ่มเติม (ทั้ง TL-SH01 และ TL-SH02):**
> - คลิกซ้ายที่ **กระเบื้องทางเดิน** → รื้อถอน → ได้ไอเทมกระเบื้องนั้นคืน 1 ชิ้น
> - คลิกซ้ายที่ **รั้วไม้ / รั้วหิน / กำแพง** → รื้อถอน → ได้ไอเทมนั้นคืน 1 ชิ้น
> - คลิกซ้ายที่ **แปลงพืชที่ขุดแล้ว (FarmPlot)** → เกลี่ยพื้น → แปลงกลับเป็นพื้นปกติ (ไม่ใช่สำหรับปลูกอีก)

> **วัตถุดิบ TL-SH02:** เหล็ก (MT004) ×3 · ถ่านหิน (MT005) ×1 · แร่เหล็กดิบ (MT001) ×2

---

#### 🪓 ขวาน (Axe)

| ID | ชื่อ | Tier | วิธีได้ | Durability | Action | ผลลัพธ์ | ราคาซื้อ NPC | ราคาขาย |
|----|------|------|---------|------------|--------|---------|-------------|---------|
| TL-AX01 | ขวานธรรมดา | Common | ซื้อ NPC | 100/100 | คลิกซ้ายที่ต้นไม้ | ได้ **ไม้** (MT008) 1–2 ชิ้น | **110G** | 55G |
| TL-AX02 | ขวานพิเศษ | Rare | คราฟ NPC | 200/200 | เหมือนกัน | ได้ไม้ 2–4 ชิ้น + โอกาส 15% ได้ **ไม้หายาก** (MT-WD02) | — | 400G |

> **วัตถุดิบ TL-AX02:** เหล็ก (MT004) ×2 · ไม้ (MT008) ×2 · แร่เหล็กดิบ (MT001) ×1

---

#### 🌾 เคียว (Sickle)

| ID | ชื่อ | Tier | วิธีได้ | Durability | Action | ผลลัพธ์ | ราคาซื้อ NPC | ราคาขาย |
|----|------|------|---------|------------|--------|---------|-------------|---------|
| TL-SK01 | เคียวธรรมดา | Common | ซื้อ NPC | 100/100 | คลิกซ้ายที่หญ้า/พุ่มไม้ | ได้ **หญ้า** (MT-GR01) 1–2 ชิ้น | **90G** | 45G |
| TL-SK02 | เคียวพิเศษ | Rare | คราฟ NPC | 200/200 | เหมือนกัน | ได้หญ้า 2–4 ชิ้น + โอกาส 10% ได้ **เส้นใยพิเศษ** (MT-FB01) | — | 360G |

> **วัตถุดิบ TL-SK02:** เหล็ก (MT004) ×2 · แร่เงิน (MT003) ×1 · ไม้ (MT008) ×1

---

#### 🪚 จอบ (Hoe)

| ID | ชื่อ | Tier | วิธีได้ | Durability | Action | ผลลัพธ์ | ราคาซื้อ NPC | ราคาขาย |
|----|------|------|---------|------------|--------|---------|-------------|---------|
| TL-HO01 | จอบธรรมดา | Common | ซื้อ NPC | 100/100 | คลิกซ้ายที่พื้นปกติ | พื้นกลายเป็น **FarmPlot** + ได้ **ดินเหนียว** (MT-CL01) 1 ชิ้น | **95G** | 47G |
| TL-HO02 | จอบพิเศษ | Rare | คราฟ NPC | 200/200 | เหมือนกัน | ได้ดินเหนียว 2 ชิ้น + ขุดได้ **3 ช่องต่อการสวิง** (แนวนอน) | — | 380G |

> **วัตถุดิบ TL-HO02:** เหล็ก (MT004) ×3 · ถ่านหิน (MT005) ×2 · แร่เงิน (MT003) ×1
> ⚠️ **เปลี่ยนแปลง:** "FarmPlot" ที่เคยซื้อจาก NPC Shop ให้ **ยกเลิกออกจากร้าน** — ต้องขุดด้วยจอบเท่านั้น

---

### 1.3 Durability & ซ่อม

| เงื่อนไข | รายละเอียด |
|----------|-----------|
| ลด Durability | ทุกครั้งที่ใช้งาน (คลิกซ้าย Action สำเร็จ) = -1 Durability |
| Tool พิเศษ (Rare) | ลด -1 เช่นกัน แต่ Durability ตั้งต้นสูงกว่า |
| Durability = 0 | Tool ใช้งานไม่ได้ ต้องซ่อมก่อน |
| ซ่อมที่ไหน | NPC คราฟ เท่านั้น |
| ราคาซ่อม | Common = **20G** · Rare = **60G** (คงที่ ไม่ขึ้นกับ Upgrade Level เพราะ Tool ไม่มีระบบ Upgrade) |
| แสดง UI | แถบ Durability ใต้ Tool icon ใน Inventory + เตือนสีส้มเมื่อ < 30% |

---

### 1.4 Animation Spec

| Tool | Animation ที่ต้องการ | หมายเหตุ |
|------|---------------------|----------|
| บัวรดน้ำ | ฮีโร่ยกแขนเทน้ำ (1–2 วินาที) | ฝอยน้ำ particle ออกจาก Tool |
| พลั่ว | ฮีโร่ตีพลั่วลงพื้น/วัตถุ | Particle ฝุ่น/เศษหิน |
| ขวาน | ฮีโร่แกว่งขวาน | Particle เศษไม้ |
| เคียว | ฮีโร่กวาดเคียวข้าง | Particle หญ้าปลิว |
| จอบ | ฮีโร่จิ้มจอบลงพื้น | Particle ดิน |

> 💡 **Asset Store แนะนำ:** ค้นหา "2D Top-Down RPG Character Farming Animation" หรือ "Stardew-style farm animation pack" — ตรวจสอบว่ามี idle+walk+tool_use animation ครบ และ License อนุญาต Commercial

---

## 2. ระบบปลูกพืชแบบ Active

### 2.1 Flow การปลูก (ใหม่)

```
เดิม:  กด E ที่ FarmPlot → Farm Panel → เลือกเมล็ด → ปลูกทั้งแปลง

ใหม่:  ขุดพื้นด้วยจอบ [LMB] → FarmPlot สร้าง
        → คลิกขวา [RMB] ที่เมล็ดในกระเป๋า → ฮีโร่ถือเมล็ดนั้น
        → คลิกซ้าย [LMB] ที่ FarmPlot → ปลูกทีละช่อง
```

### 2.2 รายละเอียด Input

| Input | Context | ผล |
|-------|---------|-----|
| RMB ที่เมล็ดใน Inventory | มีเมล็ดในกระเป๋า | ฮีโร่ถือเมล็ด (แสดง Tool Slot = Seed) |
| LMB ที่ FarmPlot (ขุดแล้ว) | กำลังถือเมล็ด | ปลูกเมล็ด 1 เมล็ด ลดจากกระเป๋า 1 ชิ้น |
| LMB ที่ FarmPlot (ยังไม่ขุด) | กำลังถือเมล็ด | แสดง tooltip: "ต้องขุดดินด้วยจอบก่อน" |
| LMB ที่ FarmPlot (ขุดแล้ว มีพืชอยู่แล้ว) | กำลังถือเมล็ด | แสดง tooltip: "มีพืชอยู่แล้ว" |
| LMB ที่ FarmPlot | ไม่ได้ถือเมล็ด | เปิด Farm Panel ปกติ (behavior เดิม) |

### 2.3 ความสมดุล (Balance Note)

> ระบบ Active Planting อาจทำให้ปลูกช้าลง (ทีละช่อง vs ทั้งแปลง)
> แนะนำให้คงระบบเดิม (Farm Panel → ปลูกทั้งแปลง) ไว้ด้วยในฐานะ "ทางลัด"
> — ผู้เล่นเลือกได้ว่าจะปลูก Active หรือปลูกผ่าน Panel

| Mode | วิธี | เหมาะกับ |
|------|------|----------|
| **Active** | RMB เมล็ด → LMB แต่ละช่อง | เล่น immersive ชอบ control |
| **Panel** | กด E ที่ FarmPlot → Farm Panel | เล่นเร็ว ปลูกจำนวนมาก |

---

## 3. ระบบฟาร์มสัตว์แบบ Active

### 3.1 Flow การเลี้ยงสัตว์ (ใหม่)

```
เดิม:  กด E ที่คอก → Animal Panel → ใส่อาหาร

ใหม่:  [ขั้นตอน 1] คลิกขวา [RMB] ที่อาหารสัตว์ในกระเป๋า
             → เลือก "สัตว์ที่จะให้อาหาร" (Dropdown เล็กๆ ถ้ามีสัตว์หลายชนิด)
             → ฮีโร่ถือภาชนะอาหาร

       [ขั้นตอน 2] เดินเข้าใกล้คอก → กด [E]
             → ฮีโร่ยื่นอาหารให้สัตว์
             → Animation: ฮีโร่ยื่นมือ + สัตว์ก้มหัวกิน
             → อาหารลดจากกระเป๋า 1 ชิ้น
             → ค่า "ความอิ่ม" สัตว์เพิ่ม

       [ขั้นตอน 3] กด [E] อีกครั้งทันที (ขณะสัตว์ยังอยู่ใกล้)
             → ฮีโร่ลูบหัวสัตว์
             → Animation: ฮีโร่ก้มลูบหัว + สัตว์แสดง ♥ ลอยขึ้น
             → ค่า "ความสนิทสนม" (Affection) เพิ่ม +1
```

### 3.2 ระบบ Affection (ความสนิทสนม)

| ระดับ | Affection | ผลต่อผลผลิต | แสดงใน UI |
|-------|-----------|------------|----------|
| 1 ไม่รู้จัก | 0–10 | ผลผลิตปกติ | ❤️ (ว่าง) |
| 2 คุ้นเคย | 11–30 | ผลผลิต +10% | ❤️ |
| 3 เพื่อนสนิท | 31–60 | ผลผลิต +20% · โอกาส double drop 5% | ❤️❤️ |
| 4 รักกัน | 61–100 | ผลผลิต +30% · โอกาส double drop 10% | ❤️❤️❤️ |

> ลดลงถ้าไม่ให้อาหาร 3 วันติดกัน: Affection -5/วัน

### 3.3 ชนิดอาหารและสัตว์

> อิงจาก `GameData_FarmAndCraft.md` §2 — ไม่เปลี่ยนแปลงไอเทม เพียงเพิ่ม interaction

| สัตว์ | อาหารที่ใช้ | RMB Context Menu แสดง |
|-------|-----------|----------------------|
| ผึ้ง (AN001) | ดอกไม้ | "ให้ผึ้ง" |
| ไก่ (AN002) | ฟางข้าว | "ให้ไก่" |
| วัว (AN-NEW01) | ฟางข้าว | "ให้วัว" |
| หมู (AN-NEW02) | ฟางข้าว | "ให้หมู" |

> ถ้าฟางข้าวในกระเป๋าใช้ได้กับหลายสัตว์ → Context Menu มีตัวเลือกให้เลือกสัตว์เป้าหมาย

---

## 4. ระบบตกแต่งฟาร์ม

### 4.1 หลักการ

| กฎ | รายละเอียด |
|----|-----------|
| **วิธีวาง** | เปิด Farm Decoration Panel (กด Tab ขณะอยู่ใน Farm Zone) → เลือกไอเทม → คลิกซ้ายที่พื้นเพื่อวาง |
| **วิธีรื้อ** | ถือพลั่ว (TL-SH01/02) → คลิกซ้ายที่ Decoration → รื้อ → ไอเทมคืนเข้ากระเป๋า |
| **ขนาดกริด** | ทุกชิ้น = 1×1 tile ยกเว้นกำแพงซึ่งวางแบบ "ต่อเส้น" (1 ช่อง = 1 segment) |
| **ไฟทางเดิน** | เปิดอัตโนมัติ 20:00 น. · ปิดอัตโนมัติ 06:00 น. · ใช้ `GameClock` hook |
| **แหล่งได้มา** | ทุกชิ้นซื้อได้จาก NPC (Robin's Decoration Shop) หรือคราฟจากวัตถุดิบ |

---

### 4.2 ไอเทมตกแต่ง — รายการทั้งหมด

#### 🪨 กระเบื้องทางเดินหิน (Stone Path)

| ID | ชื่อ | รูปแบบ | ขนาด | ราคาซื้อ NPC | ราคาขาย | วัตถุดิบคราฟ |
|----|------|-------|------|-------------|---------|------------|
| DC-SP01 | กระเบื้องหินเรียบ | แบบที่ 1 | 1×1 | **25G** | 12G | หิน (MT-ST01) ×2 |
| DC-SP02 | กระเบื้องหินกระดาน | แบบที่ 2 | 1×1 | **30G** | 15G | หิน (MT-ST01) ×2 · ดินเหนียว (MT-CL01) ×1 |
| DC-SP03 | กระเบื้องหินโมเสก | แบบที่ 3 | 1×1 | **40G** | 20G | หิน (MT-ST01) ×3 · ผลึกคริสตัล (MT006) ×1 |

---

#### 🪵 ทางเดินไม้ (Wooden Path)

| ID | ชื่อ | รูปแบบ | ขนาด | ราคาซื้อ NPC | ราคาขาย | วัตถุดิบคราฟ |
|----|------|-------|------|-------------|---------|------------|
| DC-WP01 | ทางเดินไม้เรียบ | แบบที่ 1 | 1×1 | **20G** | 10G | ไม้ (MT008) ×2 |
| DC-WP02 | ทางเดินไม้ปาร์เกต์ | แบบที่ 2 | 1×1 | **28G** | 14G | ไม้ (MT008) ×3 |
| DC-WP03 | ทางเดินไม้ระแนง | แบบที่ 3 | 1×1 | **35G** | 17G | ไม้ (MT008) ×2 · เฟืองทองแดง (MT007) ×1 |

---

#### 🧱 รั้วหิน (Stone Fence)

| ID | ชื่อ | รูปแบบ | ขนาด | ราคาซื้อ NPC | ราคาขาย | วัตถุดิบคราฟ |
|----|------|-------|------|-------------|---------|------------|
| DC-SF01 | รั้วหินธรรมดา | แบบที่ 1 | 1×1 segment | **35G** | 17G | หิน (MT-ST01) ×3 |
| DC-SF02 | รั้วหินก้อนใหญ่ | แบบที่ 2 | 1×1 segment | **45G** | 22G | หิน (MT-ST01) ×4 |
| DC-SF03 | รั้วหินแกะสลัก | แบบที่ 3 | 1×1 segment | **60G** | 30G | หิน (MT-ST01) ×3 · ผลึกคริสตัล (MT006) ×1 |

---

#### 🌿 รั้วไม้ (Wooden Fence)

| ID | ชื่อ | รูปแบบ | ขนาด | ราคาซื้อ NPC | ราคาขาย | วัตถุดิบคราฟ |
|----|------|-------|------|-------------|---------|------------|
| DC-WF01 | รั้วไม้ตรง | แบบที่ 1 | 1×1 segment | **22G** | 11G | ไม้ (MT008) ×2 |
| DC-WF02 | รั้วไม้ไขว้ | แบบที่ 2 | 1×1 segment | **30G** | 15G | ไม้ (MT008) ×3 |
| DC-WF03 | รั้วไม้ประดับ | แบบที่ 3 | 1×1 segment | **42G** | 21G | ไม้ (MT008) ×2 · หญ้า (MT-GR01) ×3 |

---

#### 🏗️ กำแพงอิฐ (Brick Wall)

| ID | ชื่อ | รูปแบบ | ขนาด | ราคาซื้อ NPC | ราคาขาย | วัตถุดิบคราฟ |
|----|------|-------|------|-------------|---------|------------|
| DC-BW01 | กำแพงอิฐแดง | แบบที่ 1 | 1×1 segment | **50G** | 25G | ดินเหนียว (MT-CL01) ×3 |
| DC-BW02 | กำแพงอิฐเหลือง | แบบที่ 2 | 1×1 segment | **60G** | 30G | ดินเหนียว (MT-CL01) ×3 · หิน (MT-ST01) ×1 |
| DC-BW03 | กำแพงอิฐสลัก | แบบที่ 3 | 1×1 segment | **80G** | 40G | ดินเหนียว (MT-CL01) ×4 · ถ่านหิน (MT005) ×1 |

---

#### 🪨 กำแพงปูน (Concrete Wall)

| ID | ชื่อ | รูปแบบ | ขนาด | ราคาซื้อ NPC | ราคาขาย | วัตถุดิบคราฟ |
|----|------|-------|------|-------------|---------|------------|
| DC-CW01 | กำแพงปูนเรียบ | แบบที่ 1 | 1×1 segment | **55G** | 27G | หิน (MT-ST01) ×2 · ดินเหนียว (MT-CL01) ×2 |
| DC-CW02 | กำแพงปูนนูน | แบบที่ 2 | 1×1 segment | **70G** | 35G | หิน (MT-ST01) ×3 · ดินเหนียว (MT-CL01) ×2 |
| DC-CW03 | กำแพงปูนสไตล์ญี่ปุ่น | แบบที่ 3 | 1×1 segment | **95G** | 47G | หิน (MT-ST01) ×4 · ถ่านหิน (MT005) ×1 · แร่เงิน (MT003) ×1 |

---

#### 🔦 ไฟทางเดิน (Path Light)

| ID | ชื่อ | รูปแบบ | ขนาด | ราคาซื้อ NPC | ราคาขาย | วัตถุดิบคราฟ | หมายเหตุ |
|----|------|-------|------|-------------|---------|------------|---------|
| DC-LT01 | ไฟทรงกลม | แบบที่ 1 | 1×1 | **80G** | 40G | เฟืองทองแดง (MT007) ×2 · ผลึกคริสตัล (MT006) ×1 | เปิด 20:00 / ปิด 06:00 |
| DC-LT02 | ไฟทรงโคม | แบบที่ 2 | 1×1 | **100G** | 50G | เฟืองทองแดง (MT007) ×2 · แร่เงิน (MT003) ×1 · ผลึกคริสตัล (MT006) ×1 | เปิด 20:00 / ปิด 06:00 |
| DC-LT03 | ไฟทรงดาว | แบบที่ 3 | 1×1 | **140G** | 70G | เฟืองทองแดง (MT007) ×3 · ผลึกคริสตัล (MT006) ×2 · แร่เงิน (MT003) ×1 | เปิด 20:00 / ปิด 06:00 · Glow effect |

> **ระบบไฟอัตโนมัติ:** hook ที่ `GameClock.OnHourChanged` → ถ้า hour == 20 → `FarmLightController.TurnOnAll()` · ถ้า hour == 6 → `TurnOffAll()`

> ⚠️ **[FIX-2] GameClock hook:** `GameClock.cs` อยู่ใน `Environment/` และถูกใช้โดย `DailyCycleSystem` อยู่แล้ว — `FarmLightController` ต้อง subscribe `OnHourChanged` event เท่านั้น ไม่ rewrite GameClock

---

## 5. ไอเทมใหม่ทั้งหมด — ID Reference

> ไอเทมวัตถุดิบใหม่ที่ต้องเพิ่มใน `ItemDB.json` (ยังไม่มีใน GameData เดิม)

| ID | ชื่อ | ประเภท | แหล่งที่มา | ราคาขาย | ใช้ทำ |
|----|------|-------|----------|---------|------|
| MT-ST01 | หิน | วัตถุดิบ | พลั่วขุดหินในโลก | **8G** | กระเบื้อง, รั้วหิน, กำแพง |
| MT-GR01 | หญ้า | วัตถุดิบ | เคียวถาง | **3G** | รั้วไม้ประดับ, ฟางข้าว (craft) |
| MT-CL01 | ดินเหนียว | วัตถุดิบ | จอบขุดแปลง | **10G** | กระเบื้อง, กำแพงอิฐ, กำแพงปูน |
| MT-WD02 | ไม้หายาก | วัตถุดิบ | ขวานพิเศษ (โอกาส 15%) | **120G** | (สำหรับ craft ระดับสูงในอนาคต) |
| MT-FB01 | เส้นใยพิเศษ | วัตถุดิบ | เคียวพิเศษ (โอกาส 10%) | **80G** | (สำหรับ craft เสื้อผ้าในอนาคต) |

---

## 6. ร้านค้า NPC — สิ่งที่ต้องแก้ไข

### 6.1 เพิ่มใน NPC Shop

> เพิ่ม Tool หมวด Common เข้าร้าน NPC (Farm Supply Shop หรือ Robin's Shop)

| ไอเทม | ราคา NPC |
|-------|---------|
| บัวรดน้ำธรรมดา (TL-WC01) | 120G |
| พลั่วธรรมดา (TL-SH01) | 100G |
| ขวานธรรมดา (TL-AX01) | 110G |
| เคียวธรรมดา (TL-SK01) | 90G |
| จอบธรรมดา (TL-HO01) | 95G |

### 6.2 ยกเลิกออกจาก NPC Shop

| ไอเทม | เหตุผล |
|-------|-------|
| FarmPlot (แปลงผัก) | ต้องขุดด้วยจอบเท่านั้นตามระบบใหม่ |
| TL001 บัวรดน้ำอัตโนมัติ (ID เดิม) | ปรับเป็น TL-WC02 คราฟเท่านั้น |

### 6.3 เพิ่มใน Robin's Decoration Shop

> Decoration ทุกชิ้น (DC-SP, DC-WP, DC-SF, DC-WF, DC-BW, DC-CW, DC-LT) — แบบที่ 1 ของแต่ละประเภทซื้อได้จาก NPC · แบบที่ 2–3 ต้องคราฟ

---

## 7. Implementation Plan

> **ทำหลัง UI Polish Phase 2 เสร็จ** หรือควบคู่กับ Phase 3 เป็นต้นไป  
> ⚠️ **[FIX-14]** ใช้คำว่า "Phase" (ตาม UI Polish Impl Plan) ไม่ใช่ "Wave" เพื่อไม่สับสน

### Phase A — Tools Foundation (~3–4 วัน)

> ⚠️ **[FIX-3] Dependency:** `ItemPickupPopup.cs` ต้องพร้อมก่อน (UI Polish **Phase 1 P1-A**) เพราะ Tool Action ทุกตัวที่ได้ไอเทมเข้ากระเป๋าควร trigger `ItemPickupPopup.Show(item, qty, rarity)` — ถ้ายังไม่มี popup ให้ใช้ `UIManager.ShowGlobalStatus` ไปก่อน แล้วเปลี่ยนใน Phase B

> ⚠️ **[FIX-8] `FarmInteraction.cs` conflict:** UI Polish P1-A แตะ `FarmInteraction.cs` เพื่อ hook `harvest callback → ItemPickupPopup.Show(...)` ด้วย — Farm Enhancement Phase B (B-6 HoeAction) และ Phase C (C-1 ActivePlantingSystem) ก็ touch ไฟล์เดียวกัน  
> **กฎ:** ทำ UI Polish P1-A ให้เสร็จก่อน แล้ว Farm phase B/C ค่อย touch `FarmInteraction.cs` ต่อ — ห้าม touch พร้อมกันเพื่อป้องกัน merge conflict  
> **แนะนำ:** สร้าง `FarmInteractionBridge.cs` แยกสำหรับ Farm Enhancement events แทนการ edit `FarmInteraction.cs` ตรงๆ

> ⚠️ **[FIX-15] `NpcShopData.json` / `NpcShopSystem.cs` conflict:** UI Polish P1-C touch `NpcShopPanel.cs` (inline blocked feedback) · Farm Phase A-4 และ D-4 touch `NpcShopData.json` + `NpcShopSystem.cs` — เป็นคนละไฟล์แต่อยู่ใน NPC Shop subsystem เดียวกัน  
> **กฎ:** coordinate commit เพื่อไม่ให้ NPC Shop panel state พัง — ทำ UI Polish P1-C ก่อน แล้ว Farm A-4/D-4 ค่อย merge

| Task | ไฟล์ใหม่ | Files to Touch | Checkpoint |
|------|----------|---------------|-----------|
| A-1 FarmToolSystem.cs | `FarmToolSystem.cs` | `InventorySystem.cs` | EditMode: RMB → equip, LMB → action |
| A-2 Tool Slot ใน Hero Inventory | `FarmToolSlot.cs` | `HeroActiveInventoryPanel.cs` | EditMode: Tool Slot แยกจาก Equipment Slot |
| A-3 เพิ่ม Tool ใน ItemDB | `ItemDB.json` | — | Validate: TL-WC01/02, TL-SH01/02, TL-AX01/02, TL-SK01/02, TL-HO01/02 ครบ |
| A-4 เพิ่ม Tool ใน NpcShopSystem | `NpcShopData.json` | `NpcShopSystem.cs` | EditMode: NPC ขาย 5 Tool Common ครบ |
| A-5 Durability UI | `FarmToolDurabilityBridge.cs` | `ItemDetailPanel.cs` | EditMode: แถบ Durability แสดงถูก, เตือนสีส้ม < 30% |

**STOP — รัน EditMode ทั้ง Phase A ผ่านก่อนไป Phase B**

---

### Phase B — Tool Actions (~3–4 วัน)

| Task | ไฟล์ใหม่ | Files to Touch | Checkpoint |
|------|----------|---------------|-----------|
| B-1 Action: บัวรดน้ำ | `WateringCanAction.cs`, **`WateringCanSeasonalConsume.cs`** *(ใหม่)* | `FarmTile.cs` | EditMode: รด 1×1 (TL-WC01), 1×3 (TL-WC02) ถูกต้อง |
| B-2 Action: พลั่ว (ขุดหิน) | `ShovelAction.cs` | `WorldInteractable.cs` (หิน) | EditMode: ขุดหิน → MT-ST01 เข้ากระเป๋า |
| B-3 Action: พลั่ว (รื้อถอน) | (ใน ShovelAction.cs) | `FarmDecorationSystem.cs` (Phase D) | EditMode: รื้อ Decoration → ได้ไอเทมคืน |
| B-4 Action: ขวาน | `AxeAction.cs` | `TreeInteractable.cs` | EditMode: ตัดไม้ → MT008 เข้ากระเป๋า |
| B-5 Action: เคียว | `SickleAction.cs` | `GrassInteractable.cs` | EditMode: ถางหญ้า → MT-GR01 เข้ากระเป๋า |
| B-6 Action: จอบ | `HoeAction.cs` | `FarmSystem.cs`, `FarmTile.cs` | EditMode: ขุดพื้น → FarmPlot สร้าง + MT-CL01 ลงกระเป๋า |
| B-7 ยกเลิก FarmPlot จาก NPC | — | `NpcShopData.json` | ตรวจ: FarmPlot ไม่อยู่ใน NPC Shop อีกต่อไป |
| B-8 ระบบซ่อม Tool ที่ NPC | `FarmToolRepairBridge.cs` | `NpcCraftUnifiedPanel.cs` | EditMode: Tool Durability 0 → ปุ่มซ่อมขึ้น ราคาถูกต้อง (Common 20G / Rare 60G) · หลังซ่อม Durability = max |

> ⚠️ **[FIX-10]** ระบบซ่อม Tool ถูกระบุใน §1.3 ว่า "ซ่อมที่ NPC คราฟ" แต่ไม่มี Task ใน Phase ไหนเลย — เพิ่ม B-8 ไว้ตรงนี้ · `NpcCraftUnifiedPanel.cs` อยู่ใน UI Polish P1-C แล้ว (inline blocked feedback) — ต้อง coordinate ไม่ให้ touch พร้อมกัน

> ⚠️ **[FIX-2 cont.] DungeonSystem vs MonsterDropSystem:** Impl Plan ระบุว่าไม่มี `MonsterDropSystem.cs` ใน repo — drop callback อยู่ใน `DungeonSystem.cs` โดยตรง Tool Action ที่ได้ไอเทมควร hook เข้า `DungeonSystem` เช่นเดียวกัน

> ⚠️ **[FIX-12] `WateringCanSeasonalConsume.cs`:** ระบุใน B-1 ว่าเป็น **ไฟล์ใหม่** (ไม่มีใน repo เดิม) — จัดการ logic ฤดูกาล TL-WC02 "ฤดูร้อน: ไม่หักชาร์จคู่" แยกจาก `WateringCanAction.cs` เพื่อ single-responsibility · เพิ่มใน New Files Summary แล้ว

**STOP — PlayMode: ทำงานครบทุก Tool ใน FarmZone · รัน FarmLifecycleTests + FarmPlotPersistenceHardeningTests ผ่าน**

---

### Phase C — Active Planting & Animals (~2–3 วัน)

> ⚠️ **[FIX-5] Dependency:** `FarmTooltip.cs` (C-2) ควร reuse `InteractionHintUI.cs` จาก UI Polish **Phase 1 P1-B** แทนสร้าง tooltip ใหม่ — ถ้า `InteractionHintUI` ยังไม่พร้อม ให้ใช้ `UIManager.ShowGlobalStatus` ไปก่อนแล้วแทนใน Phase D

> ⚠️ **[FIX-11] `AN-NEW01`/`AN-NEW02` ยังไม่มีใน DB:** §3.3 อ้างถึง `AN-NEW01` (วัว) + `AN-NEW02` (หมู) แต่ไม่มี Task เพิ่มใน AnimalDB/ItemDB — เพิ่ม Task C-0 ก่อน C-3

| Task | ไฟล์ใหม่ | Files to Touch | Checkpoint |
|------|----------|---------------|-----------|
| **C-0 เพิ่มสัตว์ใหม่ใน DB** | — | `AnimalDB.json`, `ItemDB.json` | Validate: `AN-NEW01` (วัว) + `AN-NEW02` (หมู) ครบ · อาหาร = ฟางข้าว ถูก · ไม่ duplicate AN001/AN002 |
| C-1 Active Planting | `ActivePlantingSystem.cs` | `FarmSystem.cs`, `FarmInteraction.cs` | EditMode: RMB เมล็ด → LMB FarmPlot → ปลูก 1 ช่อง |
| C-2 Planting Tooltip | `FarmTooltip.cs` | `InteractionHintUI.cs` (UI Polish) | EditMode: hint แสดงถูกต้องแต่ละ case · **[FIX-13]** เพิ่ม: hint ซ่อนเมื่อ panel เปิดอยู่ (mirror OB-T08) · hint แสดงเมื่อ proximity < threshold (mirror OB-T07) |
| C-3 Animal Feed Active | `AnimalFeedAction.cs` | `AnimalBarnInteractPanel.cs`, `AnimalFarmSystem.cs` | EditMode: RMB อาหาร → E คอก → อาหารลด + ความอิ่มเพิ่ม |
| C-4 Affection System | `AnimalAffectionSystem.cs` | `AnimalFarmSystem.cs`, `GameSaveFile.cs` | EditMode: E ลูบหัว → Affection +1 · Save/Load affection คงเดิม |

> ⚠️ **[FIX-4] SaveSystem frozen:** `GameSaveFile.cs` เพิ่ม field `animalAffection[]` ได้ — แต่ถ้าต้องเพิ่ม Save hook ใน `SaveSystem.cs` (frozen) ต้องทำผ่าน Bridge pattern เหมือน `SaveSystemErrorNotifyBridge.cs` ใน UI Polish P1-C
| C-5 Affection → Production | `AnimalAffectionProductionBridge.cs` | `AnimalFarmSystem.cs` | EditMode: Affection Lv.2 → ผลผลิต +10% |

**STOP — PlayMode: ให้อาหาร + ลูบหัว ครบ flow · ผลผลิตสอดคล้องกับ Affection**

---

### Phase D — Farm Decoration (~3–4 วัน)

> ⚠️ **[FIX-9] `UIManager.cs` conflict:** Phase D-2 (`FarmDecorationPanel`) touch `UIManager.cs` เพื่อเพิ่ม Tab key handler ใน FarmZone — UI Polish Phase 2–5 ทั้งหมดก็ touch `UIManager.cs` อย่างหนัก (RegisterGate, ShowError, etc.)  
> **กฎ:** ทำ UI Polish Phase 5 ให้เสร็จและ stable ก่อน แล้ว Farm Phase D ค่อย merge `UIManager.cs` — ถ้าต้องการทำพร้อมกันให้สร้าง `FarmZoneUIBridge.cs` แยก แล้วค่อย integrate เข้า UIManager ใน PR เดียวกับ Phase D close

| Task | ไฟล์ใหม่ | Files to Touch | Checkpoint |
|------|----------|---------------|-----------|
| D-1 FarmDecorationSystem.cs | `FarmDecorationSystem.cs` | `FarmSystem.cs` | EditMode: วาง / รื้อ Decoration |
| D-2 FarmDecorationPanel.cs | `FarmDecorationPanel.cs` | `UIManager.cs` (Tab key in FarmZone) | EditMode: เปิด Panel ใน FarmZone → แสดงรายการ |
| D-3 เพิ่ม Decoration ใน ItemDB | `ItemDB.json` | — | Validate: DC-SP01–03, DC-WP01–03, DC-SF01–03, DC-WF01–03, DC-BW01–03, DC-CW01–03, DC-LT01–03 ครบ (21 ชิ้น) |
| D-4 เพิ่มใน Robin's Shop | `NpcShopData.json` | `NpcShopSystem.cs` | EditMode: Robin ขาย Decoration แบบที่ 1 ทั้ง 7 หมวด |
| D-5 FarmLightController.cs | `FarmLightController.cs` | `GameClock.cs` | EditMode: เวลา 20:00 → ไฟเปิด · 06:00 → ไฟปิด |
| D-6 Decoration Save/Load | — | `GameSaveFile.cs`, `FarmDecorationSaveBridge.cs` | EditMode: วางตกแต่ง → Save & Quit → Load → คงอยู่ |

**STOP — PlayMode: วางทุกประเภท + รื้อ + บันทึก/โหลด ครบ**

---

### สรุป Timeline (Farm Enhancement เท่านั้น)

| Phase | เนื้องาน | ประมาณเวลา |
|-------|----------|-----------|
| Phase A | Tools Foundation (+ [FIX-10] Repair Task) | ~3–4 วัน |
| Phase B | Tool Actions (+ B-8 ระบบซ่อม) | ~3–4 วัน |
| Phase C | Active Planting + Animals (+ C-0 AnimalDB) | ~2–3 วัน |
| Phase D | Farm Decoration (+ FIX-9 UIManager guard) | ~3–4 วัน |
| **รวม** | | **~11–15 วัน** |

---

## New Files Summary (~21 ไฟล์)

### Scripts/Farm (11 ไฟล์)
`FarmToolSystem.cs` · `FarmToolSlot.cs` · `WateringCanAction.cs` · **`WateringCanSeasonalConsume.cs`** *(ใหม่ — [FIX-12])* · `ShovelAction.cs` · `AxeAction.cs` · `SickleAction.cs` · `HoeAction.cs` · `ActivePlantingSystem.cs` · `AnimalFeedAction.cs` · `AnimalAffectionSystem.cs`

### Scripts/Farm/Decoration (3 ไฟล์)
`FarmDecorationSystem.cs` · `FarmDecorationPanel.cs` · `FarmLightController.cs`

### Scripts/UI (2 ไฟล์)
`FarmToolDurabilityBridge.cs` · `FarmTooltip.cs`

### Scripts/Bridges (4 ไฟล์)
`AnimalAffectionProductionBridge.cs` · `FarmDecorationSaveBridge.cs` · **`FarmToolRepairBridge.cs`** *(ใหม่ — [FIX-10])* · **`FarmInteractionBridge.cs`** *(แนะนำ — [FIX-8], optional แต่ลด conflict)*

### JSON (1 ไฟล์)
`FarmDecorationData.json` — ข้อมูล Decoration ทั้ง 21 ชิ้น

---

## ⚠️ ข้อควรระวัง (Risk Notes)

| ความเสี่ยง | รายละเอียด |
|-----------|-----------|
| **FarmSystem regression** | ระบบฟาร์มเดิม stable มาก (305/307 tests) — ทุก Touch ต้องรัน `FarmLifecycleTests` + `FarmPlotPersistenceHardeningTests` ก่อนไป Phase ถัดไป |
| **ยกเลิก FarmPlot จาก NPC** | ต้องทดสอบว่าผู้เล่นที่มี Save เก่า (ที่ซื้อ FarmPlot ไว้แล้ว) ยังใช้งาน FarmPlot เดิมได้ปกติ |
| **TL001 ID เปลี่ยน** | `TL001 บัวรดน้ำอัตโนมัติ` ที่อยู่ใน `GameData_FarmAndCraft.md` §5 ต้องอัปเดต ID → `TL-WC02` และอัปเดต Weapon craft doc ที่อ้างถึง |
| **Animation Assets** | ถ้ายังไม่มี Asset Store pack — ใช้ placeholder sprite swap ก่อน แล้วแทนที่ตอนได้ Art จริง |
| **[FIX-6] GameSaveFile field ชนกับ PF-5** | UI Polish Pre-Flight (PF-5) เพิ่ม fields `isFirstSession`, `completedOnboardingSteps[]`, `unlockedPanels[]` แล้ว — Farm Enhancement เพิ่ม `animalAffection[]` ต้องทำใน commit เดียวกับหรือหลัง PF-5 ไม่งั้น merge conflict |
| **[FIX-7] RMB ชนกับ Equipment ปัจจุบัน** | `ItemDetailPanel.cs` ใช้ RMB อยู่แล้ว — Farm Tool RMB = ถือ Tool · Equipment RMB = เปิด Detail Panel ต้อง define priority rule ชัดเจน: ถ้าไอเทมเป็น `ItemType.FarmTool` → ถือ Tool · ถ้าเป็น `ItemType.Equipment` → เปิด Detail Panel |
| **[FIX-8] `FarmInteraction.cs` ชนกับ UI Polish P1-A** | UI Polish P1-A touch ก่อน · Farm B-6/C-1 touch ทีหลัง · อย่า touch พร้อมกัน — แนะนำ `FarmInteractionBridge.cs` แยก |
| **[FIX-9] `UIManager.cs` ชนกับ UI Polish Phase 2–5** | Farm Phase D-2 touch `UIManager.cs` — รอ UI Polish Phase 5 stable ก่อน หรือใช้ `FarmZoneUIBridge.cs` แยกไปก่อน |
| **[FIX-10] ระบบซ่อม Tool ไม่มี Task** | เพิ่ม B-8 แล้ว — `NpcCraftUnifiedPanel.cs` อยู่ใน UI Polish P1-C ด้วย ต้อง coordinate commit |
| **[FIX-11] `AN-NEW01`/`AN-NEW02` ไม่มีใน DB** | เพิ่ม C-0 แล้ว — ต้อง validate ก่อน Phase C-3 ไม่งั้น Animal feed จะ reference ไม่เจอ |
| **[FIX-15] `NpcShopData.json` coordination** | Farm A-4/D-4 + UI Polish P1-C ต่างก็ touch NPC Shop subsystem — ทำ UI Polish P1-C ก่อน merge |

---

*Fantasy Merchant Farm Enhancement Design v1.2 | อ้างอิง GameData_FarmAndCraft.md · WeaponCraft_ByHero_v1_2.md · SeasonFarmCraft_Implementation_Checklist.md*
