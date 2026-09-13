# 🏪 Phase 4 — Utility Shop & Popup System
> NPC MikChang · ร้านขายสิทธิ์สร้างอาคาร Utility · Tooltip + Panel Popup
> ใช้คู่กับ: `PHASE4_Utilities.md`
> อยู่ใน: Commercial Zone → Utility Quarter เท่านั้น

---

## Overview

ผู้เล่นต้อง **ซื้อสิทธิ์สร้างอาคาร Utility จาก MikChang ก่อน** จึงจะวางอาคารในแมพได้
ซื้อครั้งเดียว → ปลดล็อกถาวร → สร้างได้เลย (เหมือน Building ทั่วไปใน Phase เดิม)

```
ขั้นตอน:
  ① เดินไปที่ Utility Quarter ใน Commercial Zone
  ② คุยกับ NPC MikChang (กด [E])
  ③ ซื้อ Blueprint ที่ต้องการ
  ④ เดินไปจุดสร้างอาคาร → วางได้เลย
```

---

## 1. Scene Placement — Utility Quarter

```
Commercial Zone
  └── Utility Quarter  ← Phase 4 (ใหม่ทั้งหมด)
        ├── 🏪 ร้าน MikChang Utility Supply  ← NPC Shop (ใหม่)
        │     └── NPC: MikChang (ขาย Blueprint)
        ├── [จุดสร้าง] UT001 สถานีไฟฟ้า
        ├── [จุดสร้าง] UT002 ศูนย์จัดการขยะ
        ├── [จุดสร้าง] UT003 ระบบประปา
        └── [จุดสร้าง] UT004 ศูนย์ขนส่ง
```

> ร้าน MikChang และ Utility Buildings ทั้ง 4 อยู่ใน Utility Quarter เท่านั้น
> ไม่กระจายไปโซนอื่น

---

## 2. NPC: MikChang — ข้อมูลตัวละคร

| รายการ | รายละเอียด |
|--------|-----------|
| ชื่อ | MikChang |
| ตำแหน่งในโลก | ร้าน MikChang Utility Supply, Utility Quarter |
| บทบาท | ขาย Blueprint สร้างอาคาร Utility (§U-A และ §U-B) |
| กด [E] | เปิด Shop Panel |
| Script | `MikChangShop.cs` |

**บทพูดทักทาย (ตัวอย่าง):**
```
"อยากให้เมืองมีไฟ มีน้ำ มีรถ? มาถูกที่แล้ว!"
"Blueprint อยู่ที่นี่ครบ — ซื้อแล้วสร้างได้เลย"
```

---

## 3. รายการสินค้า — Blueprint ทั้ง 4

### 3.1 §U-A: ไฟฟ้า (UT001)

| รายการ | ราคาซื้อ | ปลดล็อกเมื่อ | หมายเหตุ |
|--------|---------|------------|---------|
| Blueprint: สถานีไฟฟ้า (Tier 1) | **3,000G** | เริ่มเกม | ซื้อครั้งเดียว → สร้าง UT001 Tier 1 ได้ |

> ค่า Upgrade Tier 2 / Tier 3 จ่ายที่ตัวอาคาร (กด [E] ที่ UT001) ไม่ได้จ่ายที่ร้าน

### 3.2 §U-A: สุขาภิบาล (UT002)

| รายการ | ราคาซื้อ | ปลดล็อกเมื่อ | หมายเหตุ |
|--------|---------|------------|---------|
| Blueprint: ศูนย์จัดการขยะ (Tier 1) | **2,000G** | เริ่มเกม | ซื้อครั้งเดียว → สร้าง UT002 Tier 1 ได้ |

### 3.3 §U-B: น้ำ (UT003)

| รายการ | ราคาซื้อ | ปลดล็อกเมื่อ | หมายเหตุ |
|--------|---------|------------|---------|
| Blueprint: ระบบประปา (Tier 1) | **2,500G** | §U-A ผ่าน (UT001 + UT002 สร้างแล้ว) | ซื้อได้หลัง §U-A เสร็จ |

### 3.4 §U-B: ขนส่ง (UT004)

| รายการ | ราคาซื้อ | ปลดล็อกเมื่อ | หมายเหตุ |
|--------|---------|------------|---------|
| Blueprint: ศูนย์ขนส่ง (Tier 1) | **2,800G** | §U-A ผ่าน (UT001 + UT002 สร้างแล้ว) | ซื้อได้หลัง §U-A เสร็จ |

---

## 4. ตารางราคารวม (Quick Reference)

| ID | อาคาร | ราคา Blueprint | Build Cost (Tier 1) | รวมลงทุนเริ่มต้น | Phase |
|----|-------|--------------|-------------------|----------------|-------|
| UT001 | สถานีไฟฟ้า | 3,000G | 3,000G | **6,000G** | §U-A |
| UT002 | ศูนย์จัดการขยะ | 2,000G | 2,000G | **4,000G** | §U-A |
| UT003 | ระบบประปา | 2,500G | 2,500G | **5,000G** | §U-B |
| UT004 | ศูนย์ขนส่ง | 2,800G | 2,800G | **5,600G** | §U-B |
| | **รวม §U-A** | 5,000G | 5,000G | **10,000G** | |
| | **รวมทั้งหมด** | 10,300G | 10,300G | **20,600G** | |

> Blueprint + Build Cost แยกกัน: Blueprint = ปลดล็อก, Build Cost = สร้างอาคารจริงในแมพ
> ค่า Upgrade (Tier 2/3) จ่ายที่ตัวอาคาร ดูรายละเอียดใน `PHASE4_Utilities.md`

---

## 5. Shop Panel UI — MikChang

```
┌──────────────────────────────────────────────────┐
│  🏪  MikChang Utility Supply                     │
│  ─────────────────────────────────────────────── │
│  "ซื้อ Blueprint แล้วสร้างได้เลย!"              │
│                                                  │
│  §U-A  (พร้อมซื้อ)                              │
│  ──────────────────────────────────────────────  │
│  ⚡ Blueprint: สถานีไฟฟ้า           3,000G  [ซื้อ] │
│  🗑️ Blueprint: ศูนย์จัดการขยะ       2,000G  [ซื้อ] │
│                                                  │
│  §U-B  (ต้องสร้าง §U-A ก่อน)                   │
│  ──────────────────────────────────────────────  │
│  💧 Blueprint: ระบบประปา            2,500G  [🔒] │
│  🚌 Blueprint: ศูนย์ขนส่ง           2,800G  [🔒] │
│                                                  │
│  💰 Gold ของคุณ: 8,500G                         │
│                                                  │
│  [ปิด]                                           │
└──────────────────────────────────────────────────┘
```

**States ของปุ่ม:**
| State | แสดง | เงื่อนไข |
|-------|------|---------|
| `[ซื้อ]` | ปุ่มปกติ | มี Gold พอ + ยังไม่ได้ซื้อ |
| `[🔒]` | ล็อก (tooltip: "ต้องสร้าง §U-A ก่อน") | §U-A ยังไม่เสร็จ |
| `[✅ ซื้อแล้ว]` | ปุ่ม disabled | ซื้อแล้ว |
| `[ไม่พอ]` | ปุ่ม disabled สีแดง | Gold ไม่พอ |

---

## 6. Popup System — 2 ระดับ

### 6.1 Tooltip (Hover)

แสดงเมื่อเอา cursor วางบนสินค้าใน Shop Panel หรือ hover บนอาคารในแมพ

```
┌─────────────────────────────────┐
│ ⚡ สถานีไฟฟ้า (UT001)           │
│ Tier 1 → Happiness baseline     │
│ Daily Cost: 50G/วัน             │
│ Blueprint: 3,000G               │
│                                 │
│ กด [E] เพื่อดูรายละเอียดเต็ม   │
└─────────────────────────────────┘
```

**Tooltip Spec:**
- ขนาด: เล็ก ~240px กว้าง
- แสดงทันทีเมื่อ hover (delay 0.3s)
- ปิดเมื่อเลื่อน cursor ออก
- ไม่บล็อก input ใดๆ

### 6.2 Info Panel (กด [E])

แสดงเมื่อกด `[E]` ที่สินค้าใน Shop หรือกด `[E]` ที่อาคารในแมพ (ก่อนสร้าง)

#### 6.2.1 Info Panel — ก่อนซื้อ (ที่ร้าน MikChang)

```
┌──────────────────────────────────────────┐
│  ⚡  สถานีไฟฟ้า (UT001)                 │
│  Blueprint — Tier 1 · §U-A              │
│  ══════════════════════════════════════  │
│                                          │
│  📋 คืออะไร?                            │
│  แหล่งพลังงานหลักของเมือง               │
│  ปลดล็อก Street Lamp และ Night Market   │
│                                          │
│  ✨ เมื่อสร้างแล้ว (Tier 1)            │
│  • Happiness: baseline (ไม่มี penalty)  │
│  • Street Lamp ทำงาน ✅                 │
│  • Night Market เปิดได้ ✅              │
│  • Daily Cost: 50G/วัน                  │
│                                          │
│  ⚠️ ถ้าไม่มีอาคารนี้                   │
│  • Street Lamp ดับทั้งเมือง             │
│  • Night Market ปิด                     │
│  • Happiness -10/วัน                    │
│                                          │
│  🔼 Upgrade ที่ตัวอาคาร                 │
│  Tier 2: +5 Happiness · 8,000G          │
│  Tier 3: +12 Happiness · 15,000G        │
│                                          │
│  💰 ราคา Blueprint: 3,000G              │
│  💰 ราคาสร้าง: 3,000G                  │
│  📦 รวมลงทุน: 6,000G                   │
│                                          │
│  [ซื้อ Blueprint 3,000G]  [ปิด]        │
└──────────────────────────────────────────┘
```

#### 6.2.2 Info Panel — อาคารที่สร้างแล้ว (กด [E] ที่อาคาร)

อาคาร Upgrade Panel จาก `PHASE4_Utilities.md` Section 1.2 — ใช้ตามที่ออกแบบไว้แล้ว ไม่ซ้ำซ้อน

---

## 7. ข้อมูล Info Panel แต่ละอาคาร

### UT001 — สถานีไฟฟ้า ⚡

| ฟิลด์ | เนื้อหา |
|-------|--------|
| คืออะไร | แหล่งพลังงานหลักของเมือง ปลดล็อก Street Lamp และ Night Market |
| Effect Tier 1 | Happiness baseline · Street Lamp ✅ · Night Market เปิดได้ |
| ถ้าไม่มี | ไฟดับทั้งเมือง · Night Market ปิด · -10 Happiness/วัน |
| Upgrade preview | T2: +5 Happiness · T3: +12 Hap + Night Market ×1.3 |
| Daily Cost T1 | 50G/วัน |
| ราคา Blueprint | 3,000G |
| ราคาสร้าง | 3,000G |

### UT002 — ศูนย์จัดการขยะ 🗑️

| ฟิลด์ | เนื้อหา |
|-------|--------|
| คืออะไร | ระบบจัดการสุขาภิบาลของเมือง ดึงดูดนักท่องเที่ยวและชาวเมือง |
| Effect Tier 1 | Happiness baseline · Tourism ×1.0 |
| ถ้าไม่มี | Pedestrian ×0.7 · Tourism ×0.8 · -8 Happiness/วัน |
| Upgrade preview | T2: +5 Hap + Tourism ×1.05 · T3: +12 Hap + Tourism ×1.15 |
| Daily Cost T1 | 35G/วัน |
| ราคา Blueprint | 2,000G |
| ราคาสร้าง | 2,000G |

### UT003 — ระบบประปา 💧

| ฟิลด์ | เนื้อหา |
|-------|--------|
| คืออะไร | ระบบน้ำสำหรับทั้งเมือง เพิ่มผลผลิต Farm และ Residential Revenue |
| Effect Tier 1 | Happiness baseline · Farm yield ×1.0 |
| ถ้าไม่มี | Farm yield ×0.8 · -6 Happiness/วัน |
| Upgrade preview | T2: +5 Hap + Farm ×1.1 · T3: +12 Hap + Farm ×1.2 + Legendary fish +2% |
| Daily Cost T1 | 40G/วัน |
| ราคา Blueprint | 2,500G |
| ราคาสร้าง | 2,500G |
| เงื่อนไขซื้อ | §U-A ผ่านแล้ว |

### UT004 — ศูนย์ขนส่ง 🚌

| ฟิลด์ | เนื้อหา |
|-------|--------|
| คืออะไร | ระบบขนส่งสาธารณะ เพิ่มนักท่องเที่ยวและรายได้ท่าเรือ |
| Effect Tier 1 | Happiness baseline · Tourism ×1.0 |
| ถ้าไม่มี | Tourism ×0.7 · Trade Harbor ×0.85 · -5 Happiness/วัน |
| Upgrade preview | T2: +5 Hap + Tourism ×1.2 · T3: +12 Hap + Tourism ×1.5 |
| Daily Cost T1 | 45G/วัน |
| ราคา Blueprint | 2,800G |
| ราคาสร้าง | 2,800G |
| เงื่อนไขซื้อ | §U-A ผ่านแล้ว |

---

## 8. Files ที่ต้องสร้าง (เพิ่มเติมจาก PHASE4_Utilities.md)

| ไฟล์ | หน้าที่ | แตะของเดิม? |
|------|--------|------------|
| `MikChangShop.cs` | NPC Shop logic: รายการสินค้า, ตรวจ Gold, ปลดล็อก Blueprint | ❌ ใหม่ |
| `MikChangShopPanel.cs` | UI Shop Panel: แสดงรายการ, states ปุ่ม, Gold display | ❌ ใหม่ |
| `UtilityBlueprintData.asset` | ScriptableObject: ราคา Blueprint, เงื่อนไขปลดล็อก | ❌ ใหม่ |
| `UtilityTooltip.cs` | Tooltip เล็กตอน hover — ชื่อ, Tier, Daily Cost, ราคา | ❌ ใหม่ |
| `UtilityInfoPanel.cs` | Panel เต็มตอนกด [E] — รายละเอียดครบ + ปุ่มซื้อ | ❌ ใหม่ |
| `UtilityPopupManager.cs` | จัดการการเปิด/ปิด Tooltip และ InfoPanel ไม่ให้ซ้อนกัน | ❌ ใหม่ |

### แตะของเดิมเฉพาะจุด

| ไฟล์เดิม | แตะตรงไหน |
|---------|----------|
| `LedgerSystem.cs` | ตรวจ Gold ก่อนซื้อ Blueprint (อ่านค่า + หักเงิน) |
| `BuildingPlacementSystem.cs` | ตรวจ `BlueprintUnlocked` ก่อนให้วางอาคาร Utility |

> ไฟล์ใน `PHASE4_Utilities.md` ไม่ถูกแตะเพิ่มจากส่วนนี้

---

## 9. Integration Checkpoints (เพิ่มเติม)

| # | Checkpoint | เงื่อนไข Pass |
|---|-----------|-------------|
| §S1 | เดินเข้า Utility Quarter → เห็นร้าน MikChang | ร้านอยู่ใน Commercial Zone เท่านั้น |
| §S2 | กด [E] ที่ MikChang → Shop Panel เปิด | แสดงสินค้าครบ 4 รายการ ถูกต้องตาม lock state |
| §S3 | §U-B ล็อกก่อน §U-A ผ่าน | ปุ่ม [🔒] แสดง tooltip "ต้องสร้าง §U-A ก่อน" |
| §S4 | ซื้อ Blueprint UT001 → Gold หัก 3,000G | LedgerSystem ถูกต้อง · ปุ่มเปลี่ยนเป็น [✅ ซื้อแล้ว] |
| §S5 | Hover สินค้าใน Shop → Tooltip แสดง | ข้อมูลถูกต้อง · ปิดเมื่อ cursor ออก |
| §S6 | กด [E] สินค้าใน Shop → InfoPanel เต็มเปิด | แสดง effect, penalty, upgrade preview, ราคาครบ |
| §S7 | ซื้อแล้ว → BuildingPlacementSystem ให้วางอาคารได้ | ไม่ได้ซื้อ → วางไม่ได้ · แสดง error |
| §S8 | Tooltip และ InfoPanel ไม่เปิดพร้อมกัน | UtilityPopupManager จัดการถูกต้อง |

---

## 10. Economy Check — ภาระรวมก่อนลงทุน §U-A

```
Gold ที่ต้องใช้ก่อนจะมีอาคาร Utility ครบ §U-A:
  Blueprint UT001:  3,000G
  Build UT001:      3,000G
  Blueprint UT002:  2,000G
  Build UT002:      2,000G
  ─────────────────────────
  รวม §U-A:        10,000G

Gold ที่ต้องใช้รวมทั้งหมด (§U-A + §U-B):
  รวมทั้งหมด:      20,600G

Daily Cost หลังสร้างครบ Tier 1 ทั้ง 4:
  UT001: 50G + UT002: 35G + UT003: 40G + UT004: 45G = 170G/วัน
```

> สอดคล้องกับ Economy Balance ใน `PHASE4_Utilities.md` Section 8
> Blueprint cost ถือเป็น one-time investment นอกเหนือจาก Build Cost ปกติ
