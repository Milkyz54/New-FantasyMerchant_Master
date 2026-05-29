# 🌾 Farm Enhancement Design
**Fantasy Merchant** | v1.3 | 2026-05-26
อ้างอิง: `GameData_FarmAndCraft.md` · `WeaponCraft_ByHero_v1_2.md` · `SeasonFarmCraft_Implementation_Checklist.md` · `UI_Polish_Implementation_Plan_v1_0.md`

## Changelog

**v1.3 — เพิ่มระบบอุปกรณ์ตกปลา (Fishing Equipment):**
- **[R-13]** §1.2 เพิ่มหมวด 🎣 เบ็ดตกปลา (Fishing Rod) — TL-FR01/02 ครบทั้ง Common และ Rare tier ตาม pattern Tool เดิม
- **[R-14]** §1.1 อัปเดต RMB Priority Rule — FishingRod = `ItemType.FarmTool` → RMB = equip เหมือน Tool ชนิดอื่น (FPF-2)
- **[R-15]** §1.4 เพิ่ม Animation Spec เบ็ดตกปลา
- **[R-16]** §2 เพิ่ม Fishing Flow — กด [F] ที่จุดตกปลา align กับ §8.1 UI_Polish (InteractionHintUI [F] "โยนเบ็ด" ที่มีอยู่แล้ว)
- **[R-17]** §5 เพิ่มไอเทมปลา FI-CM01 / FI-RA01 / FI-LE01 ใน ItemDB (FI-LE01 = ปลามังกร ที่ §13.11 UI_Polish อ้างอิงไว้แล้ว)
- **[R-18]** §6 เพิ่ม TL-FR01 ในร้าน NPC Shop
- **[R-19]** §7 เพิ่ม Pre-Flight FPF-7 และ Phase B-8 (Fishing Action)
- **[R-20]** §8 เพิ่ม dependency: FishingSpotInteractable → InteractionHintUI (P1-B) + ItemPickupPopup (P1-A)
- **[R-21]** §10 เพิ่ม `FishingAction.cs` · `FishingSpotInteractable.cs` ใน New Files Summary
- **[R-22]** §9 เพิ่ม Risk Notes: Legendary catch popup ต้อง align §13.11 UI_Polish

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
3. [ระบบตกปลา (Fishing System) 🆕](#3-ระบบตกปลา)
4. [ระบบฟาร์มสัตว์แบบ Active (Active Animal Farm)](#4-ระบบฟาร์มสัตว์แบบ-active)
5. [ระบบตกแต่งฟาร์ม (Farm Decoration)](#5-ระบบตกแต่งฟาร์ม)
6. [ไอเทมใหม่ทั้งหมด — ID Reference](#6-ไอเทมใหม่ทั้งหมด--id-reference)
7. [ร้านค้า NPC — สิ่งที่ต้องแก้ไข](#7-ร้านค้า-npc--สิ่งที่ต้องแก้ไข)
8. [Implementation Plan](#8-implementation-plan)
9. [Dependencies Map](#9-dependencies-map)
10. [Risk Notes](#10-risk-notes)
11. [New Files Summary](#11-new-files-summary)

---

## 1. ระบบอุปกรณ์การเกษตร

### 1.1 หลักการ

| กฎ | รายละเอียด |
|----|-----------| 
| **คลิกขวา (RMB) = สวมใส่/ถือ** | คลิกขวาที่ Tool ในกระเป๋า → ฮีโร่ถือ Tool นั้น (เปลี่ยนได้ทุกเวลา) |
| **คลิกซ้าย (LMB) = ใช้งาน (Farm Tools)** | คลิกซ้ายที่ Object ในโลก → ฮีโร่ทำ Action ตาม Tool ที่ถืออยู่ |
| **[F] = ใช้งาน (Fishing Rod)** | กด [F] ที่จุดตกปลา → โยนเบ็ด — align กับ §8.1 UI Polish `InteractionHintUI` |
| **[R-10] RMB Priority Rule** | `ItemType.FarmTool` (รวม FishingRod) → RMB = equip Tool (ไม่เปิด Detail Panel) · `ItemType.Equipment` → RMB = เปิด Detail Panel · `ItemType.Seed` → RMB = ถือเมล็ดปลูก · กฎนี้ต้อง define ใน `ItemDetailPanel.cs` ก่อน Phase A (FPF-2) |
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

#### 🎣 เบ็ดตกปลา (Fishing Rod) 🆕

| ID | ชื่อ | Tier | วิธีได้ | Durability | Action | ผลลัพธ์ | ราคาซื้อ NPC | ราคาขาย |
|----|------|------|---------|------------|--------|---------|-------------|---------|
| TL-FR01 | เบ็ดตกปลาธรรมดา | Common | ซื้อ NPC | 100/100 | [F] ที่จุดตกปลา | ได้ **ปลาธรรมดา** (FI-CM01) 1 ชิ้น | **80G** | 40G |
| TL-FR02 | เบ็ดตกปลาพิเศษ | Rare | คราฟ NPC | 200/200 | [F] ที่จุดตกปลา | ได้ FI-CM01 + โอกาส **30% ได้ปลาหายาก** (FI-RA01) + โอกาส **5% ได้ปลามังกร** (FI-LE01) | — | 350G |

> **วัตถุดิบ TL-FR02:** เหล็ก (MT004) ×2 · ไม้ (MT008) ×2 · เส้นใยพิเศษ (MT-FB01) ×1
>
> **💡 หมายเหตุ Interaction:**
> - เบ็ดตกปลาใช้ **[F]** (ไม่ใช่ LMB) เพราะ align กับ §8.1 UI Polish ที่ระบุ "จุดตกปลา → [F] โยนเบ็ด" ไว้แล้ว
> - `FishingSpotInteractable.cs` จะ register กับ `InteractionHintUI.cs` (P1-B) โดยตรง
> - กลไกตกปลาเป็น **wait-based** (ไม่มี mini-game): กด [F] → รอ 3–6 วินาที → ได้ปลาอัตโนมัติ
> - ⚠️ **Future Enhancement:** mini-game "กด [F] ทันเวลา" สามารถเพิ่มได้ใน Phase ถัดไปโดยไม่ต้อง refactor `FishingAction.cs` หลัก — ออกแบบ `FishingAction.OnFishBite()` เป็น virtual method ไว้เลย
>
> **Durability Rule (Fishing Rod):**
> - [F] สำเร็จ (ได้ปลา) = -1 Durability
> - [F] แล้วไม่มีปลา (จุดว่าง/ฤดูไม่ใช่ฤดูปลา) = **ไม่หัก** Durability (เพื่อ fair UX)
>
> **ฤดูกาลกับปลา:**
>
> | ฤดู | โอกาสได้ FI-CM01 | โอกาสได้ FI-RA01 (TL-FR02) | หมายเหตุ |
> |----|----------------|--------------------------|---------|
> | ฤดูฝน | 100% | 30% | ปลาชุมที่สุด |
> | ฤดูร้อน | 100% | 15% | ปลาน้อยลงครึ่งหนึ่ง |
> | ฤดูหนาว | 70% | 20% | บางจุดแข็งตัว ตกไม่ได้ |
> | ฤดูใบไม้ร่วง | 100% | 25% | ปกติ |
>
> **จุดตกปลา (FishingSpot) ในโลก:**
> - ริมทะเลสาบ (Lake Zone) — ทุกฤดู
> - ริมแม่น้ำในฟาร์ม (Farm Zone) — ต้องปลดล็อกด้วยการขุดคลองด้วย Shovel (Phase B ถัดไป — ยังไม่ implement ในนี้)
> - ⚠️ FishingSpot ฤดูหนาว: บางจุดแสดง hint "น้ำแข็งตัว — ไม่สามารถตกปลาได้" แทน "โยนเบ็ด"

---

### 1.3 Durability & ซ่อม

| เงื่อนไข | รายละเอียด |
|----------|-----------| 
| ลด Durability | ทุกครั้งที่ LMB Action สำเร็จ = -1 Durability (Farm Tools) · ทุกครั้งที่ [F] ได้ปลา = -1 Durability (Fishing Rod) |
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
| **เบ็ดตกปลา** 🆕 | **ฮีโร่ยืนหันหน้าสู่น้ำ → ยกแขนขว้างสาย (0.5 วินาที) → idle รอ (loop) → กระตุกดึงขึ้น (0.5 วินาที)** | **วงกลมน้ำกระเพื่อม → ปลากระโดดพร้อม sparkle (Rare/Legendary เพิ่ม particle พิเศษ)** |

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

## 3. ระบบตกปลา 🆕

### 3.1 Flow การตกปลา

```
[1] RMB ที่เบ็ดตกปลาในกระเป๋า
      → ฮีโร่ถือเบ็ด (Tool Slot = ItemType.FarmTool · subtype = FishingRod)

[2] เดินไปยัง FishingSpot (จุดตกปลา ริมทะเลสาบ/แม่น้ำ)
      → InteractionHintUI แสดง: [F] "โยนเบ็ด"   ← reuse P1-B UI Polish
      ← (ถ้าฤดูหนาว น้ำแข็งตัว → hint เปลี่ยนเป็น "น้ำแข็งตัว ตกปลาไม่ได้")

[3] กด [F]
      → Hero Animation: ยกแขนขว้างสาย → บ็อบเบอร์ตกน้ำ
      → รอ 3–6 วินาที (สุ่ม)
      → บ็อบเบอร์กระตุก → animation ดึงขึ้น

[4] ผลลัพธ์
      → ได้ปลาตาม Drop Table → ItemPickupPopup แสดง  ← reuse P1-A UI Polish
      → Durability -1
      → ถ้าได้ปลามังกร (FI-LE01) → Legendary Catch Popup (§13.11 UI Polish)
```

### 3.2 Drop Table

| เบ็ด | ฤดู | FI-CM01 | FI-RA01 | FI-LE01 |
|------|-----|---------|---------|---------|
| TL-FR01 | ทุกฤดู | 100% | 0% | 0% |
| TL-FR02 | ฤดูฝน | 70% | 30% | 5%* |
| TL-FR02 | ฤดูร้อน | 85% | 15% | 2%* |
| TL-FR02 | ฤดูหนาว | 80% | 20% | 3%* |
| TL-FR02 | ฤดูใบไม้ร่วง | 75% | 25% | 4%* |

> *ปลามังกร (FI-LE01) อยู่ใน pool แยก — โอกาส roll จาก drop ปกติอีกชั้น ไม่แทนที่ FI-CM01/FI-RA01
> ✅ ทุก drop → `ItemPickupPopup.cs` (P1-A) แสดงผล · ปลามังกร → `ItemPickupPopup` Legendary animation (Bounce in + Sparkle · 3 วินาที)

### 3.3 InteractionHintUI — Fishing Context

> อ้างอิง §8.1 UI Polish ที่มีรายการนี้อยู่แล้ว: "จุดตกปลา · [F] · โยนเบ็ด"
> `FishingSpotInteractable.cs` ต้อง implement `IInteractable` interface ให้ `InteractionHintUI.cs` อ่านค่าได้

```csharp
// FishingSpotInteractable.cs
public class FishingSpotInteractable : MonoBehaviour, IInteractable {
    public InteractKey interactKey => InteractKey.F;

    public string GetHintLabel() {
        if (isFrozen) return "น้ำแข็งตัว — ตกปลาไม่ได้";
        return "โยนเบ็ด";
    }

    public bool CanInteract() {
        // ต้องถือ FishingRod ถึงจะ interact ได้
        var tool = HeroInventory.GetEquippedTool();
        return tool?.itemType == ItemType.FarmTool
               && tool?.subType == FarmToolSubType.FishingRod
               && !isFrozen;
    }
}
```

> ⚠️ ถ้าเดินมาที่จุดตกปลาโดยไม่ได้ถือเบ็ด → hint แสดง "ต้องถือเบ็ดตกปลาก่อน" (เพิ่มใน `GetHintLabel()` เมื่อ `CanInteract() = false`)

### 3.4 Legendary Catch — UI Popup

> §13.11 UI Polish ออกแบบไว้แล้ว — `FishingAction.cs` เรียก event ที่ถูกต้อง:

```
เมื่อ roll ได้ FI-LE01:
  → ItemPickupPopup (Legendary tier: สีทอง + Bounce in + Sparkle 3 วินาที)
  → แสดง popup เพิ่มเติม:

┌──────────────────────────────────────────┐
│  🐉🌟 ปลามังกร! ปลา Legendary!!          │
│  ════════════════════════════════════    │
│  ปลามังกร — Legendary                   │
│  ราคา: 300G (หรือ 270G ขายที่ร้าน)      │
│                                          │
│  [เสียงพิเศษ + Sparkle animation]       │
│  [ยอดเยี่ยม!]                            │
└──────────────────────────────────────────┘
```

> 💡 Code hook: `FishingAction.OnCatchResult(ItemData fish)` → ถ้า fish.rarity == Legendary → `UIManager.ShowLegendaryCatchPopup(fish)`

---

## 4. ระบบฟาร์มสัตว์แบบ Active

### 4.1 Flow การเลี้ยงสัตว์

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

### 4.2 ระบบ Affection (ความสนิทสนม)

| ระดับ | Affection | ผลต่อผลผลิต | แสดงใน UI |
|-------|-----------|------------|----------|
| 1 ไม่รู้จัก | 0–10 | ปกติ | ♡♡♡ |
| 2 คุ้นเคย | 11–30 | +10% | ❤️♡♡ |
| 3 เพื่อนสนิท | 31–60 | +20% · double drop 5% | ❤️❤️♡ |
| 4 รักกัน | 61–100 | +30% · double drop 10% | ❤️❤️❤️ |

> ไม่ให้อาหาร 3 วันติดกัน → Affection -5/วัน · แสดงใน Animal Panel ด้วย

### 4.3 ชนิดอาหารและสัตว์

| สัตว์ | อาหาร (จาก GameData §2) | Context Menu |
|-------|------------------------|-------------|
| ผึ้ง (AN001) | ดอกไม้ | "ให้ผึ้ง" |
| ไก่ (AN002) | ฟางข้าว | "ให้ไก่" |
| วัว (AN-NEW01) | ฟางข้าว | "ให้วัว" |
| หมู (AN-NEW02) | ฟางข้าว | "ให้หมู" |

---

## 5. ระบบตกแต่งฟาร์ม

### 5.1 หลักการ

| กฎ | รายละเอียด |
|----|-----------| 
| **วิธีวาง** | กด [Tab] ใน Farm Zone → Farm Decoration Panel → เลือกไอเทม → LMB วางบนพื้น |
| **วิธีรื้อ** | ถือพลั่ว (TL-SH01/02) → LMB ที่ Decoration → รื้อ → ไอเทมคืนเข้ากระเป๋า |
| **ขนาดกริด** | Path/Light = 1×1 tile · Fence/Wall = 1×1 segment (ต่อเส้น) |
| **ไฟทางเดิน** | เปิดอัตโนมัติ 20:00 น. · ปิด 06:00 น. · `FarmLightController` subscribe `GameClock.OnHourChanged` |
| **แหล่งได้มา** | แบบที่ 1 ของทุกหมวด — ซื้อจาก Robin's Decoration Shop · แบบที่ 2–3 — คราฟเท่านั้น |

---

### 5.2 ไอเทมตกแต่ง — รายการทั้งหมด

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

## 6. ไอเทมใหม่ทั้งหมด — ID Reference

> เพิ่มใน `ItemDB.json` — ยังไม่มีใน GameData เดิม

| ID | ชื่อ | ประเภท | แหล่งที่มา | ราคาขาย | ใช้ทำ |
|----|------|-------|----------|---------|------|
| MT-ST01 | หิน | วัตถุดิบ | พลั่ว LMB ที่หินในโลก | 8G | กระเบื้อง, รั้วหิน, กำแพง |
| MT-GR01 | หญ้า | วัตถุดิบ | เคียวถาง | 3G | รั้วไม้ประดับ |
| MT-CL01 | ดินเหนียว | วัตถุดิบ | จอบขุดแปลง | 10G | กระเบื้อง, กำแพงอิฐ, กำแพงปูน |
| MT-WD02 | ไม้หายาก | วัตถุดิบ | ขวานพิเศษ (15% chance) | 120G | สำรองสำหรับ craft ระดับสูง |
| MT-FB01 | เส้นใยพิเศษ | วัตถุดิบ | เคียวพิเศษ (10% chance) | 80G | craft เสื้อผ้า · **TL-FR02** |
| **FI-CM01** 🆕 | **ปลาธรรมดา** | **ปลา** | **เบ็ดตกปลาทุกชนิด** | **15G** | **กินฟื้น HP 20 · คราฟ Grilled Fish** |
| **FI-RA01** 🆕 | **ปลาหายาก** | **ปลา (Rare)** | **TL-FR02 (30% chance)** | **80G** | **คราฟอาหารพิเศษ · ให้ NPC รับ Heart** |
| **FI-LE01** 🆕 | **ปลามังกร** | **ปลา (Legendary)** | **TL-FR02 (5% chance ฤดูฝน)** | **300G** | **ขายได้เท่านั้น (ดู §13.11 UI Polish)** |

> **หมายเหตุ FI-CM01 กินได้:** `ItemType.Consumable` subtype ด้วย (dual type: `Fish` | `Consumable`) — ถ้า RMB ที่ปลาในกระเป๋าโดยไม่ได้ถือเบ็ด → เปิด Confirm: "กิน ปลาธรรมดา? (+20 HP)" ✅ สอดคล้องกับ RMB Priority Rule ที่ `ItemType.FarmTool` มา first

---

## 7. ร้านค้า NPC — สิ่งที่ต้องแก้ไข

### 7.1 เพิ่มใน NPC Shop (Farm Supply / Robin)

| ไอเทม | ราคา NPC | หมายเหตุ |
|-------|---------|---------| 
| TL-WC01 บัวรดน้ำธรรมดา | 120G | |
| TL-SH01 พลั่วธรรมดา | 100G | |
| TL-AX01 ขวานธรรมดา | 110G | |
| TL-SK01 เคียวธรรมดา | 90G | |
| TL-HO01 จอบธรรมดา | 95G | |
| **TL-FR01 เบ็ดตกปลาธรรมดา** 🆕 | **80G** | **วางในหมวด "อุปกรณ์ตกปลา" แยกจากหมวด "Farm Tools"** |
| DC-SP01/WP01/SF01/WF01/BW01/CW01/LT01 | ตามตาราง §5.2 | แบบที่ 1 ทั้ง 7 หมวด |

### 7.2 ยกเลิกออกจาก NPC Shop

| ไอเทม | เหตุผล |
|-------|-------| 
| FarmPlot (แปลงผัก) | ต้องขุดด้วยจอบเท่านั้น |
| TL001 บัวรดน้ำอัตโนมัติ (ID เดิม) | deprecated → TL-WC02 (คราฟเท่านั้น) |

> **[R-7] NpcShopData.json note:** ไฟล์นี้ถูก touch ใน Phase A-4, B-7, B-8, D-4 — แนะนำทำใน **branch เดียวหรือ commit เดียว** ป้องกัน merge conflict

---

## 8. Implementation Plan

> **เริ่มได้ตั้งแต่ UI Polish Phase 3** (ควบคู่กันได้) — แต่ Pre-Flight Farm ต้องรอ UI Polish Phase 1 เสร็จก่อน

---

### Pre-Flight Farm — ทำก่อนเขียนโค้ดแรก

| # | งาน | ไฟล์ | เสร็จ? |
|---|-----|------|--------|
| FPF-1 | เพิ่ม `ItemType.FarmTool` และ `ItemType.Seed` ใน ItemType enum | `ItemType.cs` หรือ `ItemDB.cs` | [ ] |
| FPF-2 | กำหนด RMB priority rule ใน `ItemDetailPanel.cs` — FarmTool (รวม FishingRod) → equip · Seed → ถือปลูก · Equipment → Detail Panel **(R-10)** | `ItemDetailPanel.cs` | [ ] |
| FPF-3 | Mark `TL001` deprecated ใน `ItemDB.json` + ลบออกจาก `NpcShopData.json` | `ItemDB.json`, `NpcShopData.json` | [ ] |
| FPF-4 | ยืนยัน UI Polish **PF-5** (`GameSaveFile` fields) เสร็จแล้ว → จึงเพิ่ม `animalAffection[]` **(R-9)** | `GameSaveFile.cs` | [ ] |
| FPF-5 | ยืนยัน UI Polish **P1-A** (ItemPickupPopup) พร้อม — Tool drop feedback ใช้ได้ **(R-3)** | — | [ ] |
| FPF-6 | ยืนยัน UI Polish **P1-B** (InteractionHintUI) พร้อม — Farm tooltip + Fishing hint reuse ได้ **(R-3, R-20)** | — | [ ] |
| **FPF-7** 🆕 | **เพิ่ม `FarmToolSubType` enum (FishingRod, WateringCan, Shovel, Axe, Sickle, Hoe) ใน `ItemType.cs` — ให้ `FishingSpotInteractable.CanInteract()` ตรวจ subtype ได้** | `ItemType.cs` | [ ] |

### Gate ก่อนไป Phase A
```
[ ] FPF-1 ถึง FPF-4 ครบ (รวม FPF-7)
[ ] FPF-5 + FPF-6: ถ้ายังไม่พร้อม → ใช้ UIManager.ShowGlobalStatus เป็น fallback
[ ] รัน FarmLifecycleTests + FarmPlotPersistenceHardeningTests baseline ผ่าน
```

---

### Phase A — Tools Foundation (~3–4 วัน)

| Task | ไฟล์ใหม่ | Files to Touch | Checkpoint |
|------|----------|---------------|-----------|
| A-1 FarmToolSystem | `FarmToolSystem.cs` | `InventorySystem.cs` | EditMode: RMB FarmTool → equip · LMB → dispatch action |
| A-2 Tool Slot UI | `FarmToolSlot.cs` | `HeroActiveInventoryPanel.cs` | EditMode: Tool Slot แสดงแยกจาก Head/Body/Ring |
| A-3 Tool ใน ItemDB | — | `ItemDB.json` | Validate: TL-WC01/02, TL-SH01/02, TL-AX01/02, TL-SK01/02, TL-HO01/02, **TL-FR01/02, FI-CM01, FI-RA01, FI-LE01** ครบ |
| A-4 Tool ใน NPC Shop | — | `NpcShopData.json` *(touch 1/4)* | EditMode: NPC ขาย 5 Farm Tools + **1 Fishing Rod** Common ครบ |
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
| B-7 ยกเลิก FarmPlot จาก NPC | — | `NpcShopData.json` *(touch 2/4)* | ตรวจ: FarmPlot ไม่อยู่ใน NPC Shop |
| **B-8 Action: เบ็ดตกปลา** 🆕 | **`FishingAction.cs` · `FishingSpotInteractable.cs`** | **`NpcShopData.json` *(touch 3/4)* · `ItemDB.json` (verify FI-CM01/RA01/LE01)** | **EditMode: RMB เบ็ด → equip · [F] ที่ FishingSpot → wait 3–6s → Drop Table ถูก · `ItemPickupPopup` แสดง · ปลามังกร → Legendary popup · FishingSpot ฤดูหนาวแสดง hint "น้ำแข็งตัว"** |

**STOP — PlayMode: ครบทุก Tool ใน FarmZone + ตกปลาที่ Lake Zone · FarmLifecycleTests + FarmPlotPersistenceHardeningTests ผ่าน**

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
| D-4 Robin's Decoration Shop | — | `NpcShopData.json` *(touch 4/4)* | EditMode: Robin ขาย แบบที่ 1 ทั้ง 7 หมวด ครบ |
| D-5 FarmLightController | `FarmLightController.cs` | subscribe `GameClock.OnHourChanged` event **(R-6)** | EditMode: 20:00 → TurnOnAll · 06:00 → TurnOffAll |
| D-6 Decoration Save/Load | `FarmDecorationSaveBridge.cs` | `GameSaveFile.cs` (เพิ่ม `farmDecorations[]`) | EditMode: วาง → Save & Quit → Load → คงอยู่ |

> ⚠️ **[R-7] NpcShopData.json commit:** A-4, B-7, B-8, D-4 touch ไฟล์เดียวกัน — วางแผน commit รวมหรือ rebase ก่อน merge

**STOP — PlayMode: วาง + รื้อ + บันทึก/โหลด ครบ · FarmLightController ทำงานถูกเวลา**

---

### Phase D — Regression Gate (ก่อน close track)

```
[ ] FarmLifecycleTests ผ่าน (baseline เดิม 305/307)
[ ] FarmPlotPersistenceHardeningTests ผ่าน
[ ] AnimalFarmSystem tests ผ่าน
[ ] Decoration Save/Load: วาง → Save & Quit → Load → คงอยู่ (manual)
[ ] NpcShopData.json: Tool 5 ชิ้น + Fishing Rod 1 ชิ้น + Decoration 7 ชิ้น ปรากฏถูก · FarmPlot + TL001 ไม่มีแล้ว
[ ] Fishing: ตกปลาทุกฤดู → Drop Table ถูกต้อง · ฤดูหนาว FishingSpot แสดง hint ถูก (manual)
[ ] Legendary catch: ปลามังกร → Legendary popup แสดง · align §13.11 UI Polish (visual check)
[ ] ไม่มี TODO / FIXME ค้างในไฟล์ใหม่
```

---

### สรุป Timeline

| Phase | เนื้องาน | ประมาณเวลา |
|-------|----------|-----------| 
| Pre-Flight Farm | ItemType, RMB rule, TL001 deprecated, FarmToolSubType | ~0.5 วัน |
| Phase A | Tools Foundation (รวม Fishing Rod ใน ItemDB + NPC) | ~3–4 วัน |
| Phase B | Tool Actions + **Fishing Action** (B-8) | ~3–4 วัน |
| Phase C | Active Planting + Animals | ~2–3 วัน |
| Phase D | Farm Decoration | ~3–4 วัน |
| **รวม** | | **~12–16 วัน** |

---

## 9. Dependencies Map

```
UI Polish Phase 1 — P1-A (ItemPickupPopup)
  └─► Farm Phase B — Tool drop feedback (B-2, B-4, B-5, B-6)
  └─► Farm Phase B-8 — Fishing catch popup (FI-CM01, FI-RA01, FI-LE01)  ← [R-20]

UI Polish Phase 1 — P1-B (InteractionHintUI)
  └─► Farm Phase C — Planting hint (C-2)
  └─► Farm Phase B-8 — FishingSpot [F] hint "โยนเบ็ด"  ← [R-20]

UI Polish Pre-Flight PF-5 (GameSaveFile fields)
  └─► Farm Pre-Flight FPF-4 — animalAffection[] field

UI Polish Phase 3 — P3-A (ToastQueueManager)
  └─► Farm Phase B (optional) — Tool drop toast migrate เข้า queue (P4 priority)
      ถ้า implement ก่อน ToastQueue → ใช้ ShowGlobalStatus fallback แล้ว migrate ทีหลัง

Farm Phase D-1 (FarmDecorationSystem)
  └─► Farm Phase B-3 — Shovel รื้อ Decoration

GameClock.OnHourChanged (Environment/ — ไม่แตะ)
  └─► Farm Phase D-5 — FarmLightController subscribe event

UI Polish §13.11 (Legendary Catch Popup — ออกแบบไว้แล้ว)  ← [R-22]
  └─► Farm Phase B-8 — FishingAction.OnCatchResult() เรียก UIManager.ShowLegendaryCatchPopup()
```

---

## 10. Risk Notes

| ความเสี่ยง | รายละเอียด | วิธีป้องกัน |
|-----------|-----------|-----------| 
| **FarmSystem regression** | 305/307 tests stable — Touch ทุกครั้งต้องรัน baseline | STOP gate ทุก Phase |
| **FarmPlot save เก่า** | ผู้เล่นที่ซื้อ FarmPlot ไว้แล้วต้องยังใช้งานได้ | ทดสอบ Load save เก่าใน manual |
| **TL001 deprecated** | `GameData_FarmAndCraft.md §5` + `WeaponCraft_ByHero_v1_2.md` อ้างถึง TL001 | อัปเดตทั้งสอง doc ก่อน FPF-3 |
| **GameSaveFile merge conflict** | PF-5 (UI Polish) + FPF-4 (Farm) แตะไฟล์เดียวกัน | Farm ทำหลัง PF-5 เสมอ |
| **NpcShopData.json 4 touch** | A-4, B-7, B-8, D-4 อาจ conflict | วางแผน branch/commit รวม (R-7) |
| **RMB conflict** | ItemDetailPanel ใช้ RMB อยู่แล้ว | FPF-2 กำหนด priority rule ก่อน Phase A |
| **B-3 depend D-1** | Shovel รื้อ Decoration ต้องมี FarmDecorationSystem ก่อน | stub interface หรือสลับ D-1 ก่อน B-3 |
| **Animation Assets** | ยังไม่มี Art pack | placeholder sprite swap ไปก่อน |
| **GameClock frozen** | อยู่ใน Environment/ อาจ stable | subscribe event เท่านั้น ไม่ rewrite |
| **[R-22] Legendary Catch popup** 🆕 | `FishingAction` ต้องเรียก popup ให้ตรงกับ §13.11 UI Polish (Bounce in + Sparkle · 3s · สีทอง) — ถ้า UI Polish ยังไม่ implement `ShowLegendaryCatchPopup` → ใช้ `ItemPickupPopup` Legendary tier fallback ไปก่อน | ตรวจ UI Polish Wave 3 complete ก่อน B-8 |
| **[R-13] FishingRod เป็น FarmTool** 🆕 | ต้องระวัง `FarmToolSystem.cs` dispatch action ผิด — FishingRod ต้องไม่ dispatch LMB action (ใช้ [F] เท่านั้น) | เพิ่ม `if (subType == FishingRod) return;` ใน `OnLMBAction()` |
| **[R-13] FishingSpot ฤดูหนาว** 🆕 | hint "น้ำแข็งตัว" ต้อง subscribe `SeasonSystem.OnSeasonChanged` — ถ้า SeasonSystem frozen → ใช้ `GameClock.currentSeason` getter แทน | ตรวจ SeasonSystem API ก่อน B-8 |

---

## 11. New Files Summary (~19 ไฟล์)

### Scripts/Farm (12 ไฟล์)
`FarmToolSystem.cs` · `FarmToolSlot.cs` · `WateringCanAction.cs` · `ShovelAction.cs` · `AxeAction.cs` · `SickleAction.cs` · `HoeAction.cs` · `ActivePlantingSystem.cs` · `AnimalFeedAction.cs` · `AnimalAffectionSystem.cs` · **`FishingAction.cs`** 🆕 · **`FishingSpotInteractable.cs`** 🆕

### Scripts/Farm/Decoration (3 ไฟล์)
`FarmDecorationSystem.cs` · `FarmDecorationPanel.cs` · `FarmLightController.cs`

### Scripts/Bridges (3 ไฟล์)
`FarmToolDurabilityBridge.cs` · `AnimalAffectionProductionBridge.cs` · `FarmDecorationSaveBridge.cs`

> **[R-4]** `FarmTooltip.cs` ลบออก — reuse `InteractionHintUI.cs` (UI Polish P1-B) โดยตรง
> **[R-11]** `AnimalAffectionSaveBridge.cs` เพิ่มถ้า `SaveSystem.cs` frozen และต้องการ hook

### JSON (1 ไฟล์)
`FarmDecorationData.json` — ข้อมูล Decoration ทั้ง 21 ชิ้น + craft recipes

### Files to Touch (~16 ไฟล์)
`ItemDB.json` · `NpcShopData.json` · `GameSaveFile.cs` · `InventorySystem.cs` · `HeroActiveInventoryPanel.cs` · `ItemDetailPanel.cs` · `FarmSystem.cs` · `FarmTile.cs` · `FarmInteraction.cs` · `WateringCanSeasonalConsume.cs` · `AnimalFarmSystem.cs` · `AnimalBarnInteractPanel.cs` · `UIManager.cs` · `WorldInteractable.cs` · `InteractionHintUI.cs` · **`ItemType.cs`** 🆕 (เพิ่ม `FarmToolSubType` enum)

---

*Fantasy Merchant Farm Enhancement Design v1.3 | อ้างอิง GameData_FarmAndCraft.md · WeaponCraft_ByHero_v1_2.md · SeasonFarmCraft_Implementation_Checklist.md · UI_Polish_Implementation_Plan_v1_0.md*
