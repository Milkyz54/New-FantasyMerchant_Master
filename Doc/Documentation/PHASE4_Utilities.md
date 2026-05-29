# ⚡ Phase 4 — Utilities System Design
> Gold Sink รายวัน · ตัวเลข Dashboard มีที่มา · โต้ตอบผ่านอาคารในแมพ
> Dependencies: CityScoreManager, MaintenanceSystem, EconomyDashboard, DayNightSystem

---

## Overview & เป้าหมาย

Phase 4 ไม่ใช่มินิเกม — แต่เป็น **โครงสร้างพื้นฐานของเมืองที่ต้องลงทุนและบำรุงรักษา**

```
เป้าหมายหลัก:
  ① Gold Sink รายวัน — ค่าบำรุงอาคาร Utility ออกจาก Ledger ทุกวัน
  ② Dashboard มีที่มา — Maintenance cost ใน Phase 3 มาจาก Phase 4 จริง
  ③ Happiness มีที่มา — CityScoreManager รับ bonus/penalty จาก Utility level
  ④ ผู้เล่นตัดสินใจ — Upgrade เมื่อไหร่? ลงทุนเท่าไหร่? คุ้มไหม?
```

**สิ่งที่ไม่มีใน Phase 4:**
- ❌ Mini-game จัดการไฟ/น้ำ
- ❌ Power Grid / Pressure System ซับซ้อน
- ❌ Disease Outbreak / Carbon Crisis
- ❌ Fast Travel

---

## Build Order

```
§U-A  ไฟฟ้า (ElectricityService) + สุขาภิบาล (SanitationService)
        → 2 อาคารแรกใน Commercial Zone
        → เชื่อม DayNightSystem + CityScoreManager

§U-B  น้ำ (WaterService) + ขนส่ง (TransportService)
        → เพิ่มหลัง §U-A ผ่าน
        → เชื่อม FishingSystem + TourismTracker
```

---

## 1. Utility Building — โครงสร้างหลัก

ทุกบริการเป็น **อาคารที่สร้างได้ในแมพ** ของ Commercial Zone
ผู้เล่นกด `[E]` ที่อาคาร → เปิด Upgrade Panel

### 1.1 Tier System (ทุกบริการใช้แบบเดียวกัน)

| Tier | ชื่อ | ผลต่อ Happiness | Daily Cost | Upgrade Cost | Unlock |
|------|------|----------------|-----------|-------------|--------|
| 0 | ไม่มี | penalty ใหญ่ | 0G | — | — |
| 1 | Basic | +0 (baseline) | ดูตาราง | ราคาสร้าง | เริ่มเกม |
| 2 | Advanced | +5 Happiness | ×1.8 | ดูตาราง | Phase 2 |
| 3 | Industrial | +12 Happiness | ×3.2 | ดูตาราง | Phase 3 |

> Tier 0 (ไม่มีอาคาร) = penalty — ผู้เล่นต้องสร้างก่อนเสมอ

### 1.2 Building Info Panel (กด [E])

```
┌──────────────────────────────────────────┐
│  ⚡  สถานีไฟฟ้า  (UT001)                 │
│  Tier 2 — Advanced                       │
│  ══════════════════════════════════════  │
│                                          │
│  ✨ Effect ปัจจุบัน                      │
│  • Happiness +5                          │
│  • Street Lamp ทำงาน 20:00–07:00        │
│  • Night Market เปิดได้                  │
│                                          │
│  💰 ค่าบำรุงรายวัน:  90G/วัน            │
│                                          │
│  🔼 Upgrade → Tier 3 (Industrial)       │
│  • Happiness +12 (จาก +5)               │
│  • Night Market Revenue ×1.3            │
│  • ค่าบำรุง: 160G/วัน                   │
│  • ค่า Upgrade: 15,000G                 │
│  • เงื่อนไข: Phase 3 active ✅           │
│                                          │
│  [🔼 Upgrade 15,000G]  [ปิด]            │
└──────────────────────────────────────────┘
```

---

## 2. Electricity Service ⚡ (§U-A)

### 2.1 อาคาร: สถานีไฟฟ้า (UT001)

| Tier | ชื่อ | Happiness | Daily Cost | Build/Upgrade Cost |
|------|------|-----------|-----------|-------------------|
| 1 | สถานีไฟฟ้าเล็ก | +0 | 50G/วัน | 3,000G |
| 2 | สถานีไฟฟ้า | +5 | 90G/วัน | 8,000G |
| 3 | โรงไฟฟ้า | +12 | 160G/วัน | 15,000G + Crystal×2 |

### 2.2 ผลต่อระบบอื่น

| ระบบ | Tier 1 | Tier 2 | Tier 3 |
|------|--------|--------|--------|
| Street Lamp | ทำงาน ✅ | ทำงาน ✅ | ทำงาน ✅ |
| Night Market Revenue | ×1.0 | ×1.0 | ×1.3 |
| Dungeon — Night Warning | แสดง ⚠️ | แสดง ⚠️ | — (ไฟสว่างกว่า) |
| Dashboard: Maintenance | +50G/วัน | +90G/วัน | +160G/วัน |
| CityScoreManager | baseline | +5 Happiness | +12 Happiness |

### 2.3 ถ้าไม่มีอาคาร (Tier 0)

```
Street Lamp ดับทั้งเมือง
Night Market ปิด
Happiness -10/วัน (CityScoreManager)
Dashboard Alert: ⚠️ "เมืองไม่มีไฟฟ้า"
```

---

## 3. Sanitation Service 🗑️ (§U-A)

### 3.1 อาคาร: ศูนย์จัดการขยะ (UT002)

| Tier | ชื่อ | Happiness | Daily Cost | Build/Upgrade Cost |
|------|------|-----------|-----------|-------------------|
| 1 | ถังขยะรวม | +0 | 35G/วัน | 2,000G |
| 2 | ศูนย์กำจัดขยะ | +5 | 65G/วัน | 6,000G |
| 3 | โรงรีไซเคิล | +12 | 120G/วัน | 12,000G + IronOre×3 |

### 3.2 ผลต่อระบบอื่น

| ระบบ | Tier 1 | Tier 2 | Tier 3 |
|------|--------|--------|--------|
| Pedestrian density | ×1.0 | ×1.0 | ×1.1 |
| Tourism | ×1.0 | ×1.05 | ×1.15 |
| CityScoreManager | baseline | +5 Happiness | +12 Happiness |
| Dashboard: Maintenance | +35G/วัน | +65G/วัน | +120G/วัน |

### 3.3 ถ้าไม่มีอาคาร (Tier 0)

```
Pedestrian density ×0.7
Tourism ×0.8
Happiness -8/วัน
Dashboard Alert: ⚠️ "เมืองสกปรก"
```

---

## 4. Water Service 💧 (§U-B)

### 4.1 อาคาร: ระบบประปา (UT003)

| Tier | ชื่อ | Happiness | Daily Cost | Build/Upgrade Cost |
|------|------|-----------|-----------|-------------------|
| 1 | บ่อน้ำ | +0 | 40G/วัน | 2,500G |
| 2 | ระบบประปา | +5 | 75G/วัน | 7,000G |
| 3 | โรงกรองน้ำ | +12 | 140G/วัน | 14,000G + SilverOre×2 |

### 4.2 ผลต่อระบบอื่น

| ระบบ | Tier 1 | Tier 2 | Tier 3 |
|------|--------|--------|--------|
| Farm yield | ×1.0 | ×1.1 | ×1.2 |
| LakeZone (Fishing) | ×1.0 | ×1.0 | Legendary rate +2% |
| Residential Revenue | ×1.0 | ×1.05 | ×1.1 |
| CityScoreManager | baseline | +5 Happiness | +12 Happiness |
| Dashboard: Maintenance | +40G/วัน | +75G/วัน | +140G/วัน |

### 4.3 ถ้าไม่มีอาคาร (Tier 0)

```
Farm yield ×0.8
Happiness -6/วัน
Dashboard Alert: ⚠️ "เมืองขาดน้ำ"
```

---

## 5. Transport Service 🚌 (§U-B)

### 5.1 อาคาร: ศูนย์ขนส่ง (UT004)

| Tier | ชื่อ | Happiness | Daily Cost | Build/Upgrade Cost |
|------|------|-----------|-----------|-------------------|
| 1 | ป้ายรถเกวียน | +0 | 45G/วัน | 2,800G |
| 2 | ศาลารถม้า | +5 | 85G/วัน | 7,500G |
| 3 | สถานีขนส่ง | +12 | 150G/วัน | 16,000G + BrassGear×4 |

### 5.2 ผลต่อระบบอื่น

| ระบบ | Tier 1 | Tier 2 | Tier 3 |
|------|--------|--------|--------|
| TourismTracker | ×1.0 | ×1.2 | ×1.5 |
| Pedestrian respawn speed | ปกติ | +20% | +40% |
| Trade Harbor Revenue | ×1.0 | ×1.1 | ×1.2 |
| CityScoreManager | baseline | +5 Happiness | +12 Happiness |
| Dashboard: Maintenance | +45G/วัน | +85G/วัน | +150G/วัน |

### 5.3 ถ้าไม่มีอาคาร (Tier 0)

```
Tourism ×0.7
Trade Harbor Revenue ×0.85
Happiness -5/วัน
Dashboard Alert: ⚠️ "ระบบขนส่งไม่มี"
```

---

## 6. ค่าบำรุงรวม (Maintenance Integration)

ค่าบำรุงทุกอาคาร Utility หักออกจาก `LedgerSystem` ทุกวัน
แสดงใน `EconomyDashboard` หมวด **Maintenance**:

```
Dashboard — Maintenance Breakdown
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
⚡ สถานีไฟฟ้า (T2)      90G/วัน
🗑️ ศูนย์จัดการขยะ (T2)  65G/วัน
💧 ระบบประปา (T2)       75G/วัน
🚌 ศาลารถม้า (T2)       85G/วัน
─────────────────────────────────
Utility รวม:           315G/วัน
อาคารอื่น (เดิม):       140G/วัน
─────────────────────────────────
Maintenance รวม:       455G/วัน
```

> `MaintenanceSystem.cs` เดิมรับ hook จาก `UtilitiesManager`
> ไม่ต้องเขียนใหม่ — แค่ register utility buildings เข้าไป

---

## 7. Happiness Integration (CityScoreManager)

ทุก Utility ส่งค่าเข้า `CityScoreManager` โดยตรง:

```csharp
// UtilitiesManager.cs
private void OnDayAdvanced()
{
    int happinessBonus = 0;

    happinessBonus += electricityService.GetHappinessContribution();
    happinessBonus += sanitationService.GetHappinessContribution();
    happinessBonus += waterService.GetHappinessContribution();
    happinessBonus += transportService.GetHappinessContribution();

    cityScoreManager.SetUtilityHappiness(happinessBonus);
    // CityScoreManager รับค่าใหม่ทุกวัน — ไม่ stack
}
```

**ตัวอย่าง Happiness ที่เป็นไปได้:**

| สถานการณ์ | Happiness จาก Utility |
|-----------|----------------------|
| ทุกอย่าง Tier 0 (ไม่มีเลย) | -29/วัน |
| ทุกอย่าง Tier 1 | 0 (baseline) |
| ทุกอย่าง Tier 2 | +20 |
| ทุกอย่าง Tier 3 | +48 |
| ไฟฟ้า T3 + ที่เหลือ T1 | +12 |

---

## 8. Economy Balance

### 8.1 Gold Sink ต่อวัน (ทุกอาคาร Tier 2)

```
รายรับเฉลี่ยต่อวัน (Phase 3 baseline): ~1,200G
Utility cost Tier 2 ทั้ง 4:             315G/วัน (~26%)
อาคารอื่น (maintenance เดิม):           140G/วัน
─────────────────────────────────────────────────
Net หลังหัก:                            ~745G/วัน
```

> 26% ของรายรับ — ไม่หนักเกินไป แต่รู้สึกว่า "ต้องบริหาร"

### 8.2 Upgrade Decision Point

```
Tier 1 → Tier 2:
  เสีย: ค่า Upgrade + ค่าบำรุงเพิ่ม ~40G/วัน
  ได้:  Happiness +5 → Revenue เพิ่มจาก Happiness bonus
  คืนทุน: ~8–12 วัน (ขึ้นกับ City size)

Tier 2 → Tier 3:
  เสีย: ค่า Upgrade สูง + วัตถุดิบ (ต้องฆ่า Boss)
  ได้:  Happiness +12 + ผล Multiplier พิเศษ
  คืนทุน: ~20–30 วัน
  → ผู้เล่นทำเพื่อ endgame / Happiness cap เท่านั้น
```

---

## 9. Dashboard Integration

ใน `EconomyDashboard` (Phase 3) — เพิ่ม Utility data:

| Metric | ที่มา |
|--------|------|
| Maintenance cost | UtilitiesManager → MaintenanceSystem |
| Happiness score | UtilitiesManager → CityScoreManager |
| Tourism multiplier | TransportService.CurrentMultiplier |
| Night Market status | ElectricityService.Tier >= 1 |

**Alert ใน Dashboard:**
```
⚠️ สถานีไฟฟ้า ยังเป็น Tier 1 — Night Market Revenue ไม่ได้ bonus
💡 Upgrade เป็น Tier 3 → +30% Night Market Revenue
```

---

## 10. Scene Placement

อาคาร Utility ทั้ง 4 อยู่ใน **Commercial Zone**:

```
Commercial Zone
  ├── Market Row
  ├── Craft Quarter
  ├── Trade Harbor
  ├── Inn & Tavern Row
  ├── Night Market
  └── Utility Quarter  ← ใหม่ Phase 4
        ├── UT001 สถานีไฟฟ้า
        ├── UT002 ศูนย์จัดการขยะ
        ├── UT003 ระบบประปา
        └── UT004 ศูนย์ขนส่ง
```

ผู้เล่นเดินไปที่ Utility Quarter → กด `[E]` → เปิด Upgrade Panel

---

## 11. Files ที่ต้องสร้าง

| ไฟล์ | หน้าที่ | แตะของเดิม? |
|------|--------|------------|
| `UtilitiesManager.cs` | Core: register 4 services, hook วันใหม่ | ❌ ใหม่ |
| `ElectricityService.cs` | Tier, Happiness, Night Market multiplier | ❌ ใหม่ |
| `SanitationService.cs` | Tier, Happiness, Tourism/Pedestrian | ❌ ใหม่ |
| `WaterService.cs` | Tier, Happiness, Farm/Lake bonus | ❌ ใหม่ |
| `TransportService.cs` | Tier, Happiness, Tourism multiplier | ❌ ใหม่ |
| `UtilityServiceConfig.asset` | ScriptableObject: Tier data ทุกบริการ | ❌ ใหม่ |
| `UtilityServicePanel.cs` | UI กด [E] — แสดง tier + upgrade | ❌ ใหม่ |
| `UtilitiesSystemTests.cs` | Unit tests | ❌ ใหม่ |

### แตะของเดิมเฉพาะจุด

| ไฟล์เดิม | แตะตรงไหน |
|---------|----------|
| `MaintenanceSystem.cs` | เพิ่ม RegisterUtilityBuilding() hook เท่านั้น |
| `CityScoreManager.cs` | เพิ่ม SetUtilityHappiness(int) method เท่านั้น |
| `EconomyDashboard.cs` | เพิ่ม utility cost line ใน Maintenance breakdown |
| `NightMarketController.cs` | เช็ก ElectricityService.Tier ก่อนเปิด |

---

## 12. Integration Checkpoints

| # | Checkpoint | เงื่อนไข Pass |
|---|-----------|-------------|
| §U1 | สร้างอาคาร UT001 ในแมพ · กด E เปิด Panel | Panel แสดง Tier + ค่าบำรุงถูกต้อง |
| §U2 | Upgrade T1→T2 · หักเงินถูก | LedgerSystem -8,000G · Tier เปลี่ยน |
| §U3 | Daily cost หักทุกวัน | MaintenanceSystem ได้ค่าจาก UtilitiesManager |
| §U4 | Happiness จาก Tier 2 ทั้ง 4 = +20 | CityScoreManager.UtilityHappiness == 20 |
| §U5 | ไม่มี Electricity → Night Market ปิด | NightMarketController.CanOpen == false |
| §U6 | Transport T2 → TourismTracker ×1.2 | multiplier ถูกต้อง · ไม่กระทบระบบอื่น |
| §U7 | Water T3 → Farm yield +20% | FarmSystem ได้ multiplier · test runtime |
| §U8 | Dashboard แสดง Utility breakdown | Maintenance section มี 4 บรรทัด Utility |
| §U9 | §U-B (Water+Transport) ผ่านหลัง §U-A | Build Order ถูกต้อง · ไม่ข้าม Phase |
| §U10 | ทุกไฟล์ใหม่ ไม่กระทบไฟล์เดิมที่ดีอยู่แล้ว | EditMode tests pass · ไม่มี regression |
