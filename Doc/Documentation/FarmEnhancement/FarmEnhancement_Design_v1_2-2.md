# 🌾 Farm Enhancement Design
**Fantasy Merchant** | v1.2 | 2026-05-26
อ้างอิง: `GameData_FarmAndCraft.md` · `WeaponCraft_ByHero_v1_2.md` · `SeasonFarmCraft_Implementation_Checklist.md` · `UI_Polish_Implementation_Plan_v1_0.md`

## Changelog

**v1.2 — Full cross-check กับ UI_Polish_Implementation_Plan_v1_0 (pass สุดท้าย):**
- **[R-1]** header/footer version ตรงกัน · section §7 ใช้คำว่า "Phase" ทั้งหมด (ไม่ใช่ "Wave")
- **[R-2]** เพิ่ม Pre-Flight Farm checklist (FPF-1–6) ก่อน Phase A — align กับ pattern Impl Plan
- **[R-3]** ระบุ dependency ชัดว่า Farm Phase A เริ่มได้หลัง UI Polish **Phase 1** เสร็จ (ต้องมี ItemPickupPopup + InteractionHintUI ก่อน)
- **[R-4]** `FarmTooltip.cs` ลบออกจาก New Files Summary — reuse `InteractionHintUI.cs` โดยตรง
- **[R-5]** Phase B-3 (Shovel รื้อถอน) เพิ่ม note ชัดว่า depend on D-1 (FarmDecorationSystem) — ต้องทำ D-1 ก่อน หรือ stub interface ไว้
- **[R-6]** D-5 `FarmLightController` Files to Touch แก้จาก `GameClock.cs` → subscribe event เท่านั้น (ไม่ rewrite)
- **[R-7]** `NpcShopData.json` ถูก touch 3 จุด (A-4, B-7, D-4) — รวม note ให้วางแผน commit เดียว
- **[R-8]** เพิ่ม Dependencies Map (Farm ↔ UI Polish) และ Regression gate ท้าย Phase D
- **[R-9]** `GameSaveFile.cs` field `animalAffection[]` ต้องทำหลัง UI Polish PF-5 เสมอ (merge conflict risk)
- **[R-10]** RMB priority rule เพิ่มใน §1.1 และ Pre-Flight FPF-2 ให้ชัด: `FarmTool` → equip · `Equipment/Seed` → Detail Panel
- **[R-11]** Phase C-4 แก้ตาราง: `FarmDecorationSaveBridge.cs` ย้ายมาอยู่ในตาราง Phase D อย่างถูกต้อง (เดิมหลุดออกจากตาราง)
- **[R-12]** footer อัปเดต version เป็น v1.2

**v1.1:** FIX-1–7 (cross-check รอบแรก)
**v1.0:** ร่างแรก

---

## ❓ ทำก่อน UI Polish หรือทีหลัง?

> **คำตอบ: ทำทีหลัง UI Polish ค่ะ — แต่ออกแบบ spec ได้เลยตอนนี้**

| เหตุผล | รายละเอียด |
|--------|-----------|
| **ไม่ block UI Polish** | Farm Enhancement ไม่ได้ depend on toast queue / synergy — ทำขนานกันได้ |
| **ระบบฟาร์มเดิม stable มาก** | Phase 1–8 ผ่านครบ · 305/307 EditMode tests ผ่าน · รื้อตอนนี้เสี่ยง regression |
| **Tools = ระบบใหม่ทั้งหมด** | ไฟล์ใหม่ล้วน ไม่กระทบ UI Polish |
| **ลำดับที่แนะนำ** | UI Polish Pre-Flight → Phase 1 → Phase NC → Phase 2 → **เริ่ม Farm Enhancement ควบคู่ Phase 3** |

> ⚠️ **[R-3] Hard dependency:** Farm Phase A เริ่มได้ก็ต่อเมื่อ UI Polish **Phase 1 (P1-A + P1-B)** เสร็จแล้ว
> เพราะ Tool drop feedback ต้องใช้ `ItemPickupPopup.cs` (P1-A) และ Farm tooltip ต้องใช้ `InteractionHintUI.cs` (P1-B)
> ถ้ายังไม่เสร็จ → ใช้ `UIManager.ShowGlobalStatus` เป็น fallback ไปก่อน แล้ว migrate ใน Phase B

---

## สารบัญ

1. [ระบบอุปกรณ์การเกษตร (Farm Tool System)](#1-ระบบอุปกรณ์การเกษตร)
2. [ระบบปลูกพืชแบบ Active (Active Planting)](#2-ระบบปลูกพืชแบบ-active)
3. [ระบบฟาร์มสัตว์แบบ Active (Active Animal Farm)](#3-ระบบฟาร์มสัตว์แบบ-active)
4. [ระบบตกแต่งฟาร์ม (Farm Decoration)](#4-ระบบตกแต่งฟาร์ม)
5. [ไอเทมใหม่ทั้งหมด — ID Reference](#5-ไอเทมใหม่ทั้งหมด--id-reference)
6. [ร้านค้า NPC — สิ่งที่ต้องแก้ไข](#6-ร้านค้า-npc--สิ่งที่ต้องแก้ไข)
7. [Implementation Plan](#7-implementation-plan)
8. [Dependencies Map](#8-dependencies-map)
9. [Risk Notes](#9-risk-notes)
10. [New Files Summary](#10-new-files-summary)

---

## 1. ระบบอุปกรณ์การเกษตร

### 1.1 หลักการ

| กฎ | รายละเอียด |
|----|-----------|
| **คลิกขวา (RMB) = สวมใส่/ถือ** | คลิกขวาที่ Tool ในกระเป๋า → ฮีโร่ถือ Tool นั้น (เปลี่ยนได้ทุกเวลา) |
| **คลิกซ้าย (LMB) = ใช้งาน** | คลิกซ้ายที่ Object ในโลก → ฮีโร่ทำ Action ตาม Tool ที่ถืออยู่ |
| **[R-10] RMB Priority Rule** | `ItemType.FarmTool` → RMB = equip Tool (ไม่เปิด Detail Panel) · `ItemType.Equipment` → RMB = เปิด Detail Panel · `ItemType.Seed` → RMB = ถือเมล็ดปลูก · กฎนี้ต้อง define ใน `ItemDetailPanel.cs` ก่อน Phase A (FPF-2) |
| **Durability** | ทุก Tool เสื่อมสภาพต่อการใช้งาน · ซ่อมที่ NPC คราฟด้วย Gold |
| **Animation** | เปลี่ยน Sprite ฮีโร่ตาม Tool + Action ที่กำลังทำ (ท่าทางแยกต่างหาก) |
| **Tool Slot** | ช่อง "มือ" พิเศษใน `HeroActiveInventoryPanel` — แยกจาก Equipment Slot เดิม (Head/Body/Ring) |
| **Asset Store** | แนะนำ "2D Top-Down RPG Character Farming Animation" หรือ "Stardew-style farm animation pack" — ตรวจ License Commercial ก่อน |

---

### 1.2 ตาราง Tool ทั้งหมด

#### 🪣 บัวรดน้ำ (Watering Can)

| ID | ชื่อ | Tier | วิธีได้ | Durability | ขนาดพื้นที่รด | พิเศษ | ราคาซื้อ NPC | ราคาขาย |
|----|------|------|---------|------------|--------------|-------|-------------|---------|
| TL-WC01 | บัวรดน้ำธรรมดา | Common | ซื้อ NPC | 100/100 | 1×1 ช่อง | — | **120G** | 60G |
| TL-WC02 | บัวรดน้ำพิเศษ | Rare | คราฟ NPC | 200/200 | **1×3 ช่อง** (แนวนอนหรือแนวตั้ง) | ฤดูร้อน: ไม่หักชาร์จคู่ | — | 480G |

> **วัตถุดิบ TL-WC02:** เหล็ก (MT004) ×2 · เฟืองทองแดง (MT007) ×3 · ผลึกคริสตัล (MT006) ×1
> ⚠️ `TL001 บัวรดน้ำอัตโนมัติ` (ID เดิมใน GameData §5) → deprecated เป็น TL-WC02 · ยกเลิก "อัตโนมัติ" ต้องถือและคลิกเอง

---

#### ⛏️ พลั่วขุดดิน (Shovel)

| ID | ชื่อ | Tier | วิธีได้ | Durability | Action | ผลลัพธ์ | ราคาซื้อ NPC | ราคาขาย |
|----|------|------|---------|------------|--------|---------|-------------|---------|
| TL-SH01 | พลั่วธรรมดา | Common | ซื้อ NPC | 100/100 | LMB ที่หิน | ได้ **หิน** (MT-ST01) เข้ากระเป๋า | **100G** | 50G |
| TL-SH02 | พลั่วพิเศษ | Rare | คราฟ NPC | 200/200 | เหมือนกัน | ได้หิน 2× + โอกาส 20% ได้ **แร่เหล็กดิบ** (MT001) | — | 420G |

> **Action เพิ่มเติม (ทั้ง TL-SH01 และ TL-SH02):**
> - LMB ที่ **Decoration (กระเบื้อง/รั้ว/กำแพง)** → รื้อถอน → ได้ไอเทมนั้นคืน 1 ชิ้น ⚠️ ต้องมี `FarmDecorationSystem` (Phase D-1) ก่อน
> - LMB ที่ **FarmPlot ที่ขุดแล้ว** → เกลี่ยพื้น → แปลงกลับเป็นพื้นปกติ (ปลูกไม่ได้อีก)

> **วัตถุดิบ TL-SH02:** เหล็ก (MT004) ×3 · ถ่านหิน (MT005) ×1 · แร่เหล็กดิบ (MT001) ×2

---

#### 🪓 ขวาน (Axe)

| ID | ชื่อ | Tier | วิธีได้ | Durability | Action | ผลลัพธ์ | ราคาซื้อ NPC | ราคาขาย |
|----|------|------|---------|------------|--------|---------|-------------|---------|
| TL-AX01 | ขวานธรรมดา | Common | ซื้อ NPC | 100/100 | LMB ที่ต้นไม้ | ได้ **ไม้** (MT008) 1–2 ชิ้น | **110G** | 55G |
| TL-AX02 | ขวานพิเศษ | Rare | คราฟ NPC | 200/200 | เหมือนกัน | ได้ไม้ 2–4 ชิ้น + โอกาส 15% ได้ **ไม้หายาก** (MT-WD02) | — | 400G |

> **วัตถุดิบ TL-AX02:** เหล็ก (MT004) ×2 · ไม้ (MT008) ×2 · แร่เหล็กดิบ (MT001) ×1

---

#### 🌾 เคียว (Sickle)

| ID | ชื่อ | Tier | วิธีได้ | Durability | Action | ผลลัพธ์ | ราคาซื้อ NPC | ราคาขาย |
|----|------|------|---------|------------|--------|---------|-------------|---------|
| TL-SK01 | เคียวธรรมดา | Common | ซื้อ NPC | 100/100 | LMB ที่หญ้า/พุ่มไม้ | ได้ **หญ้า** (MT-GR01) 1–2 ชิ้น | **90G** | 45G |
| TL-SK02 | เคียวพิเศษ | Rare | คราฟ NPC | 200/200 | เหมือนกัน | ได้หญ้า 2–4 ชิ้น + โอกาส 10% ได้ **เส้นใยพิเศษ** (MT-FB01) | — | 360G |

> **วัตถุดิบ TL-SK02:** เหล็ก (MT004) ×2 · แร่เงิน (MT003) ×1 · ไม้ (MT008) ×1

---

#### 🪚 จอบ (Hoe)

| ID | ชื่อ | Tier | วิธีได้ | Durability | Action | ผลลัพธ์ | ราคาซื้อ NPC | ราคาขาย |
|----|------|------|---------|------------|--------|---------|-------------|---------|
| TL-HO01 | จอบธรรมดา | Common | ซื้อ NPC | 100/100 | LMB ที่พื้นปกติ | พื้นกลายเป็น **FarmPlot** + ได้ **ดินเหนียว** (MT-CL01) 1 ชิ้น | **95G** | 47G |
| TL-HO02 | จอบพิเศษ | Rare | คราฟ NPC | 200/200 | เหมือนกัน | ได้ดินเหนียว 2 ชิ้น + ขุดได้ **3 ช่องต่อการสวิง** (แนวนอน) | — | 380G |

> **วัตถุดิบ TL-HO02:** เหล็ก (MT004) ×3 · ถ่านหิน (MT005) ×2 · แร่เงิน (MT003) ×1
> ⚠️ **FarmPlot** ที่เคยซื้อจาก NPC Shop → **ยกเลิกออกจากร้าน** ต้องขุดด้วยจอบเท่านั้น

---

### 1.3 Durability & ซ่อม

| เงื่อนไข | รายละเอียด |
|----------|-----------|
| ลด Durability | ทุกครั้งที่ LMB Action สำเร็จ = -1 Durability |
| Durability = 0 | Tool ใช้งานไม่ได้ ต้องซ่อมก่อน · แสดง tooltip เตือน |
| ซ่อมที่ไหน | NPC คราฟ เท่านั้น |
| ราคาซ่อม | Common = **20G** · Rare = **60G** (Tool ไม่มีระบบ Upgrade — ราคาคงที่) |
| แสดง UI | แถบ Durability ใต้ Tool icon ใน `HeroActiveInventoryPanel` + เตือนสีส้มเมื่อ < 30% |

---

### 1.4 Animation Spec

| Tool | Animation ที่ต้องการ | Particle Effect |
|------|---------------------|----------------|
| บัวรดน้ำ | ฮีโร่ยกแขนเทน้ำ (1–2 วินาที) | ฝอยน้ำออกจาก Tool |
| พลั่ว | ฮีโร่ตีพลั่วลงพื้น/วัตถุ | ฝุ่น/เศษหิน |
| ขวาน | ฮีโร่แกว่งขวาน | เศษไม้ปลิว |
| เคียว | ฮีโร่กวาดเคียวข้าง | หญ้าปลิว |
| จอบ | ฮีโร่จิ้มจอบลงพื้น | ดิน |

> 💡 **หากยังไม่มี Asset:** ใช้ placeholder sprite swap (เปลี่ยนสีฮีโร่ขณะ action) ไปก่อน → แทนที่ด้วย animation จริงเมื่อได้ Art

---

## 2. ระบบปลูกพืชแบบ Active

### 2.1 Flow การปลูก

```
เดิม:  กด E ที่ FarmPlot → Farm Panel → เลือกเมล็ด → ปลูกทั้งแปลง (ยังคงไว้เป็น shortcut)

ใหม่:  ขุดพื้นด้วยจอบ [LMB] → FarmPlot สร้าง
        → RMB ที่เมล็ดในกระเป๋า → ฮีโร่ถือเมล็ด (Tool Slot = Seed)
        → LMB ที่ FarmPlot ทีละช่อง → ปลูก
```

### 2.2 รายละเอียด Input

| Input | Context | ผล |
|-------|---------|-----|
| RMB ที่เมล็ดใน Inventory | มีเมล็ดในกระเป๋า | ฮีโร่ถือเมล็ด (Tool Slot = `ItemType.Seed`) |
| LMB ที่ FarmPlot (ขุดแล้ว ว่าง) | กำลังถือเมล็ด | ปลูก 1 เมล็ด · กระเป๋าลด 1 ชิ้น |
| LMB ที่ FarmPlot (ยังไม่ขุด) | กำลังถือเมล็ด | `InteractionHintUI`: "ต้องขุดดินด้วยจอบก่อน" |
| LMB ที่ FarmPlot (ขุดแล้ว มีพืชอยู่) | กำลังถือเมล็ด | `InteractionHintUI`: "มีพืชอยู่แล้ว" |
| LMB ที่ FarmPlot | ไม่ได้ถือเมล็ด | เปิด Farm Panel ปกติ (behavior เดิม — ไม่เปลี่ยน) |

### 2.3 ความสมดุล

| Mode | วิธี | เหมาะกับ |
|------|------|----------|
| **Active** | RMB เมล็ด → LMB ทีละช่อง | ชอบ immersive / control แปลงเอง |
| **Panel (เดิม)** | กด E → Farm Panel | ปลูกเร็ว จำนวนมาก |

---

## 3. ระบบฟาร์มสัตว์แบบ Active

### 3.1 Flow การเลี้ยงสัตว์

```
เดิม:  กด E ที่คอก → Animal Panel → ใส่อาหาร (ยังคงไว้เป็น fallback)

ใหม่:
  [1] RMB ที่อาหารสัตว์ในกระเป๋า
        → Context Menu: เลือกสัตว์เป้าหมาย (ถ้าอาหารใช้ได้กับหลายสัตว์ เช่น ฟางข้าว)
        → ฮีโร่ถือภาชนะอาหาร

  [2] เดินเข้าใกล้คอก → กด [E]
        → ฮีโร่ยื่นอาหาร · สัตว์ก้มหัวกิน
        → อาหาร -1 · ค่าความอิ่มเพิ่ม

  [3] กด [E] อีกครั้ง (ขณะสัตว์ยังอยู่ใกล้)
        → ฮีโร่ลูบหัวสัตว์ · ♥ ลอยขึ้น
        → Affection +1
```

### 3.2 ระบบ Affection (ความสนิทสนม)

| ระดับ | Affection | ผลต่อผลผลิต | แสดงใน UI |
|-------|-----------|------------|----------|
| 1 ไม่รู้จัก | 0–10 | ปกติ | ♡♡♡ |
| 2 คุ้นเคย | 11–30 | +10% | ❤️♡♡ |
| 3 เพื่อนสนิท | 31–60 | +20% · double drop 5% | ❤️❤️♡ |
| 4 รักกัน | 61–100 | +30% · double drop 10% | ❤️❤️❤️ |

> ไม่ให้อาหาร 3 วันติดกัน → Affection -5/วัน · แสดงใน Animal Panel ด้วย

### 3.3 ชนิดอาหารและสัตว์

| สัตว์ | อาหาร (จาก GameData §2) | Context Menu |
|-------|------------------------|-------------|
| ผึ้ง (AN001) | ดอกไม้ | "ให้ผึ้ง" |
| ไก่ (AN002) | ฟางข้าว | "ให้ไก่" |
| วัว (AN-NEW01) | ฟางข้าว | "ให้วัว" |
| หมู (AN-NEW02) | ฟางข้าว | "ให้หมู" |

---

## 4. ระบบตกแต่งฟาร์ม

### 4.1 หลักการ

| กฎ | รายละเอียด |
|----|-----------|
| **วิธีวาง** | กด [Tab] ใน Farm Zone → Farm Decoration Panel → เลือกไอเทม → LMB วางบนพื้น |
| **วิธีรื้อ** | ถือพลั่ว (TL-SH01/02) → LMB ที่ Decoration → รื้อ → ไอเทมคืนเข้ากระเป๋า |
| **ขนาดกริด** | Path/Light = 1×1 tile · Fence/Wall = 1×1 segment (ต่อเส้น) |
| **ไฟทางเดิน** | เปิดอัตโนมัติ 20:00 น. · ปิด 06:00 น. · `FarmLightController` subscribe `GameClock.OnHourChanged` |
| **แหล่งได้มา** | แบบที่ 1 ของทุกหมวด — ซื้อจาก Robin's Decoration Shop · แบบที่ 2–3 — คราฟเท่านั้น |

---

### 4.2 ไอเทมตกแต่ง — รายการทั้งหมด

#### 🪨 กระเบื้องทางเดินหิน (Stone Path)

| ID | ชื่อ | รูปแบบ | ขนาด | ราคา NPC | ราคาขาย | วัตถุดิบคราฟ |
|----|------|-------|------|---------|---------|------------|
| DC-SP01 | กระเบื้องหินเรียบ | แบบที่ 1 | 1×1 | **25G** | 12G | หิน (MT-ST01) ×2 |
| DC-SP02 | กระเบื้องหินกระดาน | แบบที่ 2 | 1×1 | คราฟเท่านั้น | 15G | หิน ×2 · ดินเหนียว (MT-CL01) ×1 |
| DC-SP03 | กระเบื้องหินโมเสก | แบบที่ 3 | 1×1 | คราฟเท่านั้น | 20G | หิน ×3 · ผลึกคริสตัล (MT006) ×1 |

#### 🪵 ทางเดินไม้ (Wooden Path)

| ID | ชื่อ | รูปแบบ | ขนาด | ราคา NPC | ราคาขาย | วัตถุดิบคราฟ |
|----|------|-------|------|---------|---------|------------|
| DC-WP01 | ทางเดินไม้เรียบ | แบบที่ 1 | 1×1 | **20G** | 10G | ไม้ (MT008) ×2 |
| DC-WP02 | ทางเดินไม้ปาร์เกต์ | แบบที่ 2 | 1×1 | คราฟเท่านั้น | 14G | ไม้ ×3 |
| DC-WP03 | ทางเดินไม้ระแนง | แบบที่ 3 | 1×1 | คราฟเท่านั้น | 17G | ไม้ ×2 · เฟืองทองแดง (MT007) ×1 |

#### 🧱 รั้วหิน (Stone Fence)

| ID | ชื่อ | รูปแบบ | ขนาด | ราคา NPC | ราคาขาย | วัตถุดิบคราฟ |
|----|------|-------|------|---------|---------|------------|
| DC-SF01 | รั้วหินธรรมดา | แบบที่ 1 | 1 segment | **35G** | 17G | หิน ×3 |
| DC-SF02 | รั้วหินก้อนใหญ่ | แบบที่ 2 | 1 segment | คราฟเท่านั้น | 22G | หิน ×4 |
| DC-SF03 | รั้วหินแกะสลัก | แบบที่ 3 | 1 segment | คราฟเท่านั้น | 30G | หิน ×3 · ผลึกคริสตัล ×1 |

#### 🌿 รั้วไม้ (Wooden Fence)

| ID | ชื่อ | รูปแบบ | ขนาด | ราคา NPC | ราคาขาย | วัตถุดิบคราฟ |
|----|------|-------|------|---------|---------|------------|
| DC-WF01 | รั้วไม้ตรง | แบบที่ 1 | 1 segment | **22G** | 11G | ไม้ ×2 |
| DC-WF02 | รั้วไม้ไขว้ | แบบที่ 2 | 1 segment | คราฟเท่านั้น | 15G | ไม้ ×3 |
| DC-WF03 | รั้วไม้ประดับ | แบบที่ 3 | 1 segment | คราฟเท่านั้น | 21G | ไม้ ×2 · หญ้า (MT-GR01) ×3 |

#### 🏗️ กำแพงอิฐ (Brick Wall)

| ID | ชื่อ | รูปแบบ | ขนาด | ราคา NPC | ราคาขาย | วัตถุดิบคราฟ |
|----|------|-------|------|---------|---------|------------|
| DC-BW01 | กำแพงอิฐแดง | แบบที่ 1 | 1 segment | **50G** | 25G | ดินเหนียว (MT-CL01) ×3 |
| DC-BW02 | กำแพงอิฐเหลือง | แบบที่ 2 | 1 segment | คราฟเท่านั้น | 30G | ดินเหนียว ×3 · หิน ×1 |
| DC-BW03 | กำแพงอิฐสลัก | แบบที่ 3 | 1 segment | คราฟเท่านั้น | 40G | ดินเหนียว ×4 · ถ่านหิน (MT005) ×1 |

#### 🪨 กำแพงปูน (Concrete Wall)

| ID | ชื่อ | รูปแบบ | ขนาด | ราคา NPC | ราคาขาย | วัตถุดิบคราฟ |
|----|------|-------|------|---------|---------|------------|
| DC-CW01 | กำแพงปูนเรียบ | แบบที่ 1 | 1 segment | **55G** | 27G | หิน ×2 · ดินเหนียว ×2 |
| DC-CW02 | กำแพงปูนนูน | แบบที่ 2 | 1 segment | คราฟเท่านั้น | 35G | หิน ×3 · ดินเหนียว ×2 |
| DC-CW03 | กำแพงปูนสไตล์ญี่ปุ่น | แบบที่ 3 | 1 segment | คราฟเท่านั้น | 47G | หิน ×4 · ถ่านหิน ×1 · แร่เงิน (MT003) ×1 |

#### 🔦 ไฟทางเดิน (Path Light)

| ID | ชื่อ | รูปแบบ | ขนาด | ราคา NPC | ราคาขาย | วัตถุดิบคราฟ | หมายเหตุ |
|----|------|-------|------|---------|---------|------------|---------|
| DC-LT01 | ไฟทรงกลม | แบบที่ 1 | 1×1 | **80G** | 40G | เฟืองทองแดง (MT007) ×2 · ผลึกคริสตัล (MT006) ×1 | อัตโนมัติ 20:00–06:00 |
| DC-LT02 | ไฟทรงโคม | แบบที่ 2 | 1×1 | คราฟเท่านั้น | 50G | เฟืองทองแดง ×2 · แร่เงิน ×1 · ผลึกคริสตัล ×1 | อัตโนมัติ 20:00–06:00 |
| DC-LT03 | ไฟทรงดาว | แบบที่ 3 | 1×1 | คราฟเท่านั้น | 70G | เฟืองทองแดง ×3 · ผลึกคริสตัล ×2 · แร่เงิน ×1 | อัตโนมัติ 20:00–06:00 · Glow effect |

> **[R-6] ระบบไฟ:** `FarmLightController.cs` subscribe `GameClock.OnHourChanged` event เท่านั้น — ไม่ rewrite `GameClock.cs` (frozen/stable ใน Environment/)

---

## 5. ไอเทมใหม่ทั้งหมด — ID Reference

> เพิ่มใน `ItemDB.json` — ยังไม่มีใน GameData เดิม

| ID | ชื่อ | ประเภท | แหล่งที่มา | ราคาขาย | ใช้ทำ |
|----|------|-------|----------|---------|------|
| MT-ST01 | หิน | วัตถุดิบ | พลั่ว LMB ที่หินในโลก | 8G | กระเบื้อง, รั้วหิน, กำแพง |
| MT-GR01 | หญ้า | วัตถุดิบ | เคียวถาง | 3G | รั้วไม้ประดับ |
| MT-CL01 | ดินเหนียว | วัตถุดิบ | จอบขุดแปลง | 10G | กระเบื้อง, กำแพงอิฐ, กำแพงปูน |
| MT-WD02 | ไม้หายาก | วัตถุดิบ | ขวานพิเศษ (15% chance) | 120G | สำรองสำหรับ craft ระดับสูง |
| MT-FB01 | เส้นใยพิเศษ | วัตถุดิบ | เคียวพิเศษ (10% chance) | 80G | สำรองสำหรับ craft เสื้อผ้า |

---

## 6. ร้านค้า NPC — สิ่งที่ต้องแก้ไข

### 6.1 เพิ่มใน NPC Shop (Farm Supply / Robin)

| ไอเทม | ราคา NPC | หมายเหตุ |
|-------|---------|---------|
| TL-WC01 บัวรดน้ำธรรมดา | 120G | |
| TL-SH01 พลั่วธรรมดา | 100G | |
| TL-AX01 ขวานธรรมดา | 110G | |
| TL-SK01 เคียวธรรมดา | 90G | |
| TL-HO01 จอบธรรมดา | 95G | |
| DC-SP01/WP01/SF01/WF01/BW01/CW01/LT01 | ตามตาราง §4.2 | แบบที่ 1 ทั้ง 7 หมวด |

### 6.2 ยกเลิกออกจาก NPC Shop

| ไอเทม | เหตุผล |
|-------|-------|
| FarmPlot (แปลงผัก) | ต้องขุดด้วยจอบเท่านั้น |
| TL001 บัวรดน้ำอัตโนมัติ (ID เดิม) | deprecated → TL-WC02 (คราฟเท่านั้น) |

> **[R-7] NpcShopData.json note:** ไฟล์นี้ถูก touch ใน Phase A-4, B-7, D-4 — แนะนำทำใน **branch เดียวหรือ commit เดียว** ป้องกัน merge conflict

---

## 7. Implementation Plan

> **เริ่มได้ตั้งแต่ UI Polish Phase 3** (ควบคู่กันได้) — แต่ Pre-Flight Farm ต้องรอ UI Polish Phase 1 เสร็จก่อน

---

### Pre-Flight Farm — ทำก่อนเขียนโค้ดแรก

| # | งาน | ไฟล์ | เสร็จ? |
|---|-----|------|--------|
| FPF-1 | เพิ่ม `ItemType.FarmTool` และ `ItemType.Seed` ใน ItemType enum | `ItemType.cs` หรือ `ItemDB.cs` | [ ] |
| FPF-2 | กำหนด RMB priority rule ใน `ItemDetailPanel.cs` — FarmTool → equip · Seed → ถือปลูก · Equipment → Detail Panel **(R-10)** | `ItemDetailPanel.cs` | [ ] |
| FPF-3 | Mark `TL001` deprecated ใน `ItemDB.json` + ลบออกจาก `NpcShopData.json` | `ItemDB.json`, `NpcShopData.json` | [ ] |
| FPF-4 | ยืนยัน UI Polish **PF-5** (`GameSaveFile` fields) เสร็จแล้ว → จึงเพิ่ม `animalAffection[]` **(R-9)** | `GameSaveFile.cs` | [ ] |
| FPF-5 | ยืนยัน UI Polish **P1-A** (ItemPickupPopup) พร้อม — Tool drop feedback ใช้ได้ **(R-3)** | — | [ ] |
| FPF-6 | ยืนยัน UI Polish **P1-B** (InteractionHintUI) พร้อม — Farm tooltip reuse ได้ **(R-3)** | — | [ ] |

### Gate ก่อนไป Phase A
```
[ ] FPF-1 ถึง FPF-4 ครบ
[ ] FPF-5 + FPF-6: ถ้ายังไม่พร้อม → ใช้ UIManager.ShowGlobalStatus เป็น fallback
[ ] รัน FarmLifecycleTests + FarmPlotPersistenceHardeningTests baseline ผ่าน
```

---

### Phase A — Tools Foundation (~3–4 วัน)

| Task | ไฟล์ใหม่ | Files to Touch | Checkpoint |
|------|----------|---------------|-----------|
| A-1 FarmToolSystem | `FarmToolSystem.cs` | `InventorySystem.cs` | EditMode: RMB FarmTool → equip · LMB → dispatch action |
| A-2 Tool Slot UI | `FarmToolSlot.cs` | `HeroActiveInventoryPanel.cs` | EditMode: Tool Slot แสดงแยกจาก Head/Body/Ring |
| A-3 Tool ใน ItemDB | — | `ItemDB.json` | Validate: TL-WC01/02, TL-SH01/02, TL-AX01/02, TL-SK01/02, TL-HO01/02 ครบ |
| A-4 Tool ใน NPC Shop | — | `NpcShopData.json` *(touch 1/3)* | EditMode: NPC ขาย 5 Tool Common ครบ |
| A-5 Durability UI | `FarmToolDurabilityBridge.cs` | `HeroActiveInventoryPanel.cs`, `ItemDetailPanel.cs` | EditMode: แถบ Durability ถูก · สีส้มเมื่อ < 30% · ใช้ไม่ได้เมื่อ = 0 |

**STOP — รัน EditMode Phase A ผ่าน · FarmLifecycleTests ไม่ regression ก่อนไป Phase B**

---

### Phase B — Tool Actions (~3–4 วัน)

> ⚠️ B-3 (Shovel รื้อ Decoration) ต้องรอ Phase D-1 (`FarmDecorationSystem`) — **[R-5]** implement stub interface ไว้ก่อน หรือสลับลำดับ D-1 → B-3

| Task | ไฟล์ใหม่ | Files to Touch | Checkpoint |
|------|----------|---------------|-----------|
| B-1 Action: บัวรดน้ำ | `WateringCanAction.cs` | `FarmTile.cs`, `WateringCanSeasonalConsume.cs` | EditMode: รด 1×1 (WC01) · 1×3 (WC02) · ฤดูร้อนไม่หักคู่ |
| B-2 Action: พลั่ว (ขุดหิน) | `ShovelAction.cs` | `WorldInteractable.cs` (หิน) | EditMode: LMB หิน → MT-ST01 + `ItemPickupPopup` |
| B-3 Action: พลั่ว (รื้อ Decoration) | (ใน `ShovelAction.cs`) | `FarmDecorationSystem.cs` *(ต้องมี D-1 ก่อน)* | EditMode: รื้อ DC → ได้ไอเทมคืน · Save slot ลบ Decoration |
| B-4 Action: ขวาน | `AxeAction.cs` | `TreeInteractable.cs` | EditMode: LMB ต้นไม้ → MT008 + `ItemPickupPopup` |
| B-5 Action: เคียว | `SickleAction.cs` | `GrassInteractable.cs` | EditMode: LMB หญ้า → MT-GR01 + `ItemPickupPopup` |
| B-6 Action: จอบ | `HoeAction.cs` | `FarmSystem.cs`, `FarmTile.cs` | EditMode: LMB พื้น → FarmPlot สร้าง · MT-CL01 + `ItemPickupPopup` |
| B-7 ยกเลิก FarmPlot จาก NPC | — | `NpcShopData.json` *(touch 2/3)* | ตรวจ: FarmPlot ไม่อยู่ใน NPC Shop |

**STOP — PlayMode: ครบทุก Tool ใน FarmZone · FarmLifecycleTests + FarmPlotPersistenceHardeningTests ผ่าน**

---

### Phase C — Active Planting & Animals (~2–3 วัน)

| Task | ไฟล์ใหม่ | Files to Touch | Checkpoint |
|------|----------|---------------|-----------|
| C-1 Active Planting | `ActivePlantingSystem.cs` | `FarmSystem.cs`, `FarmInteraction.cs` | EditMode: RMB Seed → LMB FarmPlot → ปลูก 1 ช่อง · Farm Panel เดิมยังทำงาน |
| C-2 Planting Hint | — | `InteractionHintUI.cs` (reuse P1-B) **(R-4)** | EditMode: hint "ต้องขุดก่อน" / "มีพืชอยู่" ถูก case |
| C-3 Animal Feed Active | `AnimalFeedAction.cs` | `AnimalBarnInteractPanel.cs`, `AnimalFarmSystem.cs` | EditMode: RMB อาหาร → Context Menu → E คอก → อาหาร -1 · ความอิ่มเพิ่ม |
| C-4 Affection System | `AnimalAffectionSystem.cs` | `AnimalFarmSystem.cs`, `GameSaveFile.cs` (`animalAffection[]`) | EditMode: E ลูบหัว → Affection +1 · Save/Load คงเดิม · Bridge via `AnimalAffectionSaveBridge.cs` (ถ้า SaveSystem frozen) |
| C-5 Affection → Production | `AnimalAffectionProductionBridge.cs` | `AnimalFarmSystem.cs` | EditMode: Lv.2 → +10% · Lv.3 → +20% + 5% double · Lv.4 → +30% + 10% double |

**STOP — PlayMode: ให้อาหาร + ลูบหัว ครบ flow · ผลผลิต Affection ถูก · Animal tests ไม่ regression**

---

### Phase D — Farm Decoration (~3–4 วัน)

| Task | ไฟล์ใหม่ | Files to Touch | Checkpoint |
|------|----------|---------------|-----------|
| D-1 FarmDecorationSystem | `FarmDecorationSystem.cs` | `FarmSystem.cs` | EditMode: วาง / รื้อ Decoration · tile grid ถูก |
| D-2 FarmDecorationPanel | `FarmDecorationPanel.cs` | `UIManager.cs` ([Tab] in FarmZone) | EditMode: กด Tab ใน FarmZone → Panel เปิด · กด Tab อีก → ปิด |
| D-3 Decoration ใน ItemDB | — | `ItemDB.json` | Validate: DC-SP01–03 · DC-WP01–03 · DC-SF01–03 · DC-WF01–03 · DC-BW01–03 · DC-CW01–03 · DC-LT01–03 ครบ (21 ชิ้น) |
| D-4 Robin's Decoration Shop | — | `NpcShopData.json` *(touch 3/3)* | EditMode: Robin ขาย แบบที่ 1 ทั้ง 7 หมวด ครบ |
| D-5 FarmLightController | `FarmLightController.cs` | subscribe `GameClock.OnHourChanged` event **(R-6)** | EditMode: 20:00 → TurnOnAll · 06:00 → TurnOffAll |
| D-6 Decoration Save/Load | `FarmDecorationSaveBridge.cs` | `GameSaveFile.cs` (เพิ่ม `farmDecorations[]`) | EditMode: วาง → Save & Quit → Load → คงอยู่ |

> ⚠️ **[R-7] NpcShopData.json commit:** A-4, B-7, D-4 touch ไฟล์เดียวกัน — วางแผน commit รวมหรือ rebase ก่อน merge

**STOP — PlayMode: วาง + รื้อ + บันทึก/โหลด ครบ · FarmLightController ทำงานถูกเวลา**

---

### Phase D — Regression Gate (ก่อน close track)

```
[ ] FarmLifecycleTests ผ่าน (baseline เดิม 305/307)
[ ] FarmPlotPersistenceHardeningTests ผ่าน
[ ] AnimalFarmSystem tests ผ่าน
[ ] Decoration Save/Load: วาง → Save & Quit → Load → คงอยู่ (manual)
[ ] NpcShopData.json: Tool 5 ชิ้น + Decoration 7 ชิ้น ปรากฏถูก · FarmPlot + TL001 ไม่มีแล้ว
[ ] ไม่มี TODO / FIXME ค้างในไฟล์ใหม่
```

---

### สรุป Timeline

| Phase | เนื้องาน | ประมาณเวลา |
|-------|----------|-----------|
| Pre-Flight Farm | ItemType, RMB rule, TL001 deprecated | ~0.5 วัน |
| Phase A | Tools Foundation | ~3–4 วัน |
| Phase B | Tool Actions | ~3–4 วัน |
| Phase C | Active Planting + Animals | ~2–3 วัน |
| Phase D | Farm Decoration | ~3–4 วัน |
| **รวม** | | **~12–16 วัน** |

---

## 8. Dependencies Map

```
UI Polish Phase 1 — P1-A (ItemPickupPopup)
  └─► Farm Phase B — Tool drop feedback (B-2, B-4, B-5, B-6)

UI Polish Phase 1 — P1-B (InteractionHintUI)
  └─► Farm Phase C — Planting hint (C-2)

UI Polish Pre-Flight PF-5 (GameSaveFile fields)
  └─► Farm Pre-Flight FPF-4 — animalAffection[] field

UI Polish Phase 3 — P3-A (ToastQueueManager)
  └─► Farm Phase B (optional) — Tool drop toast migrate เข้า queue (P4 priority)
      ถ้า implement ก่อน ToastQueue → ใช้ ShowGlobalStatus fallback แล้ว migrate ทีหลัง

Farm Phase D-1 (FarmDecorationSystem)
  └─► Farm Phase B-3 — Shovel รื้อ Decoration

GameClock.OnHourChanged (Environment/ — ไม่แตะ)
  └─► Farm Phase D-5 — FarmLightController subscribe event
```

---

## 9. Risk Notes

| ความเสี่ยง | รายละเอียด | วิธีป้องกัน |
|-----------|-----------|-----------|
| **FarmSystem regression** | 305/307 tests stable — Touch ทุกครั้งต้องรัน baseline | STOP gate ทุก Phase |
| **FarmPlot save เก่า** | ผู้เล่นที่ซื้อ FarmPlot ไว้แล้วต้องยังใช้งานได้ | ทดสอบ Load save เก่าใน manual |
| **TL001 deprecated** | `GameData_FarmAndCraft.md §5` + `WeaponCraft_ByHero_v1_2.md` อ้างถึง TL001 | อัปเดตทั้งสอง doc ก่อน FPF-3 |
| **GameSaveFile merge conflict** | PF-5 (UI Polish) + FPF-4 (Farm) แตะไฟล์เดียวกัน | Farm ทำหลัง PF-5 เสมอ |
| **NpcShopData.json 3 touch** | A-4, B-7, D-4 อาจ conflict | วางแผน branch/commit รวม (R-7) |
| **RMB conflict** | ItemDetailPanel ใช้ RMB อยู่แล้ว | FPF-2 กำหนด priority rule ก่อน Phase A |
| **B-3 depend D-1** | Shovel รื้อ Decoration ต้องมี FarmDecorationSystem ก่อน | stub interface หรือสลับ D-1 ก่อน B-3 |
| **Animation Assets** | ยังไม่มี Art pack | placeholder sprite swap ไปก่อน |
| **GameClock frozen** | อยู่ใน Environment/ อาจ stable | subscribe event เท่านั้น ไม่ rewrite |

---

## 10. New Files Summary (~17 ไฟล์)

### Scripts/Farm (10 ไฟล์)
`FarmToolSystem.cs` · `FarmToolSlot.cs` · `WateringCanAction.cs` · `ShovelAction.cs` · `AxeAction.cs` · `SickleAction.cs` · `HoeAction.cs` · `ActivePlantingSystem.cs` · `AnimalFeedAction.cs` · `AnimalAffectionSystem.cs`

### Scripts/Farm/Decoration (3 ไฟล์)
`FarmDecorationSystem.cs` · `FarmDecorationPanel.cs` · `FarmLightController.cs`

### Scripts/Bridges (3 ไฟล์)
`FarmToolDurabilityBridge.cs` · `AnimalAffectionProductionBridge.cs` · `FarmDecorationSaveBridge.cs`

> **[R-4]** `FarmTooltip.cs` ลบออก — reuse `InteractionHintUI.cs` (UI Polish P1-B) โดยตรง
> **[R-11]** `AnimalAffectionSaveBridge.cs` เพิ่มถ้า `SaveSystem.cs` frozen และต้องการ hook

### JSON (1 ไฟล์)
`FarmDecorationData.json` — ข้อมูล Decoration ทั้ง 21 ชิ้น + craft recipes

### Files to Touch (~15 ไฟล์)
`ItemDB.json` · `NpcShopData.json` · `GameSaveFile.cs` · `InventorySystem.cs` · `HeroActiveInventoryPanel.cs` · `ItemDetailPanel.cs` · `FarmSystem.cs` · `FarmTile.cs` · `FarmInteraction.cs` · `WateringCanSeasonalConsume.cs` · `AnimalFarmSystem.cs` · `AnimalBarnInteractPanel.cs` · `UIManager.cs` · `WorldInteractable.cs` · `InteractionHintUI.cs`

---

*Fantasy Merchant Farm Enhancement Design v1.2 | อ้างอิง GameData_FarmAndCraft.md · WeaponCraft_ByHero_v1_2.md · SeasonFarmCraft_Implementation_Checklist.md · UI_Polish_Implementation_Plan_v1_0.md*
