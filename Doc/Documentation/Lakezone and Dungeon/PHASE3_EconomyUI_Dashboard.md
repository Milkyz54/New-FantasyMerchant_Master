# 📊 Phase 3 — Economy UI Dashboard Design
> อัปเดต: เปิดด้วย [L] / City Hall NPC · เพิ่ม Day/Night integration · sync กับ EconomyDashboard.cs เดิม

---

## Overview

Economy Dashboard แสดงสถานะเศรษฐกิจของเมืองแบบ real-time
รวบรวมข้อมูลจากระบบที่มีอยู่ทั้งหมดมาแสดงในหน้าต่างเดียว
**เปิดด้วยปุ่ม [L] หรือผ่าน City Hall NPC**

> ระบบนี้ต่อยอดจาก `EconomyDashboard.cs` ที่มีอยู่แล้ว
> (`LedgerSystem`, `DailyCycleSystem`, `CityFinanceSystem`, `GamePhaseManager`)

---

## 1. Dashboard Layout

```
┌──────────────────────────────────────────────────┐
│  📊 CITY ECONOMY DASHBOARD     🌙 Night  [L / X] │
├──────────────┬───────────────────────────────────┤
│  OVERVIEW    │                                   │
│  ──────────  │     📈 Revenue Trend (7 days)     │
│  💰 Balance  │                                   │
│  📥 Income   │   ▁▃▅▇▆▅▇  (sparkline chart)     │
│  📤 Expense  │                                   │
│  P&L today   │   (จาก DailyPnL ใน .cs เดิม)     │
├──────────────┴───────────────────────────────────┤
│  METRICS (6 tiles)                               │
│  ┌──────┐ ┌──────┐ ┌──────┐                     │
│  │Cons. │ │Prod. │ │Happy │                     │
│  │  🛒  │ │  🏭  │ │  😊  │                     │
│  │ 840  │ │ 1200 │ │  72% │                     │
│  └──────┘ └──────┘ └──────┘                     │
│  ┌──────┐ ┌──────┐ ┌──────┐                     │
│  │Taxes │ │Maint.│ │Tour. │                     │
│  │  💸  │ │  🔧  │ │  ✈️  │                     │
│  │ 320G │ │ 180G │ │ 95 v │                     │
│  └──────┘ └──────┘ └──────┘                     │
├──────────────────────────────────────────────────┤
│  LOAN STATUS (จาก CityFinanceSystem เดิม)        │
│  Loan: active, debt 500G, daily 50G              │
│  Delinquency: 0 day(s)            [Clear History]│
├──────────────────────────────────────────────────┤
│  ALERTS                                          │
│  ⚠️ Maintenance cost สูงกว่าปกติ 20%             │
│  ✅ Tourism กำลังเติบโต +12% จากสัปดาห์ที่แล้ว  │
└──────────────────────────────────────────────────┘
```

---

## 2. Integration กับ EconomyDashboard.cs เดิม

ของเดิมที่ใช้ได้เลย (ไม่ต้องเขียนใหม่):

| Component เดิม | ใช้ทำอะไร |
|---------------|---------|
| `LedgerSystem ledger` | Gold balance, Daily P&L |
| `DailyCycleSystem dailyCycle` | `OnDayAdvanced` event → refresh dashboard |
| `CityFinanceSystem cityFinance` | Loan status, delinquency days |
| `GamePhaseManager.OnPhaseChanged` | Dashboard active เมื่อ Phase >= Phase3 |
| `statusHistory` + `PushHistory()` | Log รายวันย้อนหลัง |
| `clearStatusButton` | Clear history UI |

สิ่งที่ต้อง **เพิ่มเข้าไปใน EconomyDashboard.cs**:

```csharp
// เพิ่ม key binding [L]
private void Update()
{
    if (Input.GetKeyDown(KeyCode.L))
        ToggleDashboard();
}

// เพิ่ม Day/Night indicator
[SerializeField] private TextMeshProUGUI timeOfDayText;
[SerializeField] private DayNightSystem dayNight;

private void RefreshTimeIndicator()
{
    if (dayNight == null || timeOfDayText == null) return;
    timeOfDayText.text = dayNight.IsNight ? "🌙 Night" : "☀️ Day";
}

// เรียกใน HandleDayAdvanced และ OnEnable
```

---

## 3. Day/Night System Integration

### 3.1 DayNightSystem.cs (ใหม่)

```csharp
public class DayNightSystem : MonoBehaviour
{
    [Header("Cycle Settings")]
    public float dayLengthSeconds = 300f;   // 5 นาที real = 1 วัน game
    public float nightStartNormalized = 0.75f; // 75% ของวัน = เริ่มกลางคืน

    public bool IsNight => normalizedTime >= nightStartNormalized;
    public float NormalizedTime => normalizedTime;

    public event Action<bool> OnDayNightChanged; // true = กลางคืน

    // ผลต่อ Economy
    public float GetEconomyMultiplier()
    {
        // กลางวัน = รายได้ปกติ, กลางคืน = ลด 40%
        return IsNight ? 0.6f : 1.0f;
    }
}
```

### 3.2 ผลต่อ Economy Balance (จาก CSV)

| ระบบ | กลางวัน | กลางคืน | หมายเหตุ |
|------|---------|---------|---------|
| Farming | +15/min | +9/min (×0.6) | พืชโตช้าลง |
| Dungeon | +25/run | +30/run (×1.2) | Monster stronger = reward สูงขึ้น |
| City Passive | Stable | -20% | คนเดินน้อย (Phase 2) |
| Craft | -Gold | -Gold | ไม่เปลี่ยน |
| Fishing (Phase 1) | Normal | Legendary rate +5% | ปลาหายากออกมากกลางคืน |

### 3.3 Visual ตาม Day/Night

```
กลางวัน:  Skybox สว่าง, Ambient light ขาวอมเหลือง
กลางคืน:  Skybox มืด, Ambient light น้ำเงินเข้ม, เปิด street lamp
```

---

## 4. Metrics รายละเอียด (อัปเดต)

### 4.1 Consumption — เชื่อมกับ Balance Table

จาก CSV: Craft = Gold Sink, City = Upkeep

```csharp
public class ConsumptionTracker
{
    public float DailyConsumptionGold;
    public float CraftingSinkGold;      // จาก Craft row ใน balance table
    public float CityUpkeepGold;        // จาก City row ใน balance table
    public int TransactionCount;
    public Dictionary<string, int> TopItems;
}
```

### 4.2 Production — เชื่อมกับ Balance Table + Monster Drops

จาก CSV: Farming +15/min, Dungeon +25/run

| Source | Gold/Day (est.) | Risk | Day/Night |
|--------|----------------|------|-----------|
| Farming | ~900G (60 min) | Low | กลางวัน +15, กลางคืน +9 |
| Dungeon | ~250G (10 runs) | Medium | กลางคืน +30/run |
| Fishing (Phase 1) | ~200G | Low | Legendary bonus กลางคืน |
| Selling Drops | ขึ้นกับ rarity | Low–High | ไม่เปลี่ยน |

**Monster Drop → Production value:**

| Monster | Drop value (avg/kill) | Frequency |
|---------|----------------------|-----------|
| MS001 Slime | ~24G (WoodLog×0.8) | High |
| MS002 Goblin | ~36G | High |
| MS003 Wolf | ~26G (AnimalFur×0.65) | Medium |
| MS004 Skeleton | ~82G (หลายชนิด) | Medium |
| MS005 Orc | ~138G | Low |
| MS006 Elemental | ~134G (Crystal dominant) | Low |
| MS007 Phantom | ~180G + BossHeart | Very Low |

### 4.3 Happiness

**ปัจจัย Day/Night เพิ่มเติม:**

| ปัจจัย | ผลต่อ Happiness |
|--------|----------------|
| Street lamp ทำงาน (กลางคืน) | +3 |
| Dungeon clear กลางคืน | +2 (ความปลอดภัย) |
| Monster รุกราน City กลางคืน (random event) | -8 |

### 4.4 Taxes

| Tax Source | Rate Default | Day/Night Effect |
|-----------|-------------|-----------------|
| Shop Sales | 10% | กลางคืน traffic น้อย → revenue ลด |
| Fishing Income | 8% | กลางคืน Legendary catch → revenue สูงขึ้น |
| Dungeon Loot | 12% (ใหม่) | กลางคืน reward สูง → tax สูงตาม |
| Tourism Fee | 5% | กลางวันเท่านั้น |

> **เพิ่มใหม่:** Dungeon Loot Tax — เชื่อมกับ MonsterDropData

### 4.5 Maintenance

ของเดิม + เพิ่ม:

| รายการ | Daily Cost | หมายเหตุ |
|--------|-----------|---------|
| Street Lamp | 5G/lamp | เฉพาะกลางคืน |
| Bridge (Phase 1 Lake) | 10G/day | ถ้า LakeZone active |
| Dungeon Gate | 15G/day | ถ้า Dungeon unlocked |

### 4.6 Tourism

**Day/Night effect:**

- กลางวัน: Tourist NPC เดิน (Phase 2)
- กลางคืน: Tourist หยุด → DailyVisitors ลด 70%
- กลางคืน festival event (random): Visitors +50 ชั่วคราว

### 4.7 Visitors

เชื่อมกับ Phase 2 PedestrianSystem — กลางคืน Pedestrian density × 0.2

---

## 5. Commercial District — ขยาย

> มิ้วระบุว่าโซนการค้าต้องกว้างใหญ่มาก

### 5.1 Sub-Districts ภายใน Commercial Zone

```
Commercial District (ใหญ่)
  ├── Market Row        — ร้านค้าทั่วไป, NPC ขายของ
  ├── Craft Quarter     — Workshop, Blacksmith, Tailor
  ├── Trade Harbor      — รับซื้อ Monster Drop, Fish (Phase 1)
  ├── Inn & Tavern Row  — Tourism anchor, เพิ่ม Visitor stay time
  └── Night Market      — เปิดเฉพาะกลางคืน, ขาย rare items
```

### 5.2 Night Market (ใหม่ — ขยายจาก Day/Night)

| ร้าน | สินค้า | เปิดเมื่อ |
|------|--------|---------|
| Shadow Merchant | Rare drops ราคาพิเศษ | กลางคืนเท่านั้น |
| Potion Stall | HP/MP Potion | กลางคืนเท่านั้น |
| Black Market | BossHeart exchange | หลัง Phase3 unlock |

### 5.3 Economy impact ของ Commercial District ขนาดใหญ่

| ขนาด District | Consumption Multiplier | Tax Revenue | Maintenance |
|--------------|----------------------|-------------|-------------|
| Small (default) | 1.0× | 100% | 50G/day |
| Medium | 1.4× | 130% | 80G/day |
| Large (มิ้วต้องการ) | 2.0× | 180% | 130G/day |

---

## 6. Balance Table อัปเดต (จาก CSV + ส่วนเพิ่ม)

| System | Gold Gain | Gold Sink | Net Effect | Risk | Day/Night |
|--------|----------|-----------|-----------|------|-----------|
| Farming | +15/min | 0 | +15 | Low | กลางวัน full, กลางคืน ×0.6 |
| Dungeon | +25/run | -10 (fail) | +15 | Medium | กลางคืน +30/run |
| City | +Passive | Upkeep | Stable | Low | กลางคืน -20% |
| Craft | 0 | -Gold | Sink | Low | ไม่เปลี่ยน |
| Fishing (เพิ่ม) | +10–300/catch | -5 bait | ~+20 avg | Low | กลางคืน Legendary +5% |
| Monster Drop (เพิ่ม) | +24–180/kill | 0 | Positive | Medium–High | กลางคืน stronger mob |
| Tourism (เพิ่ม) | +Visitor fee | 0 | Positive | Low | กลางวันเท่านั้น |
| Night Market (เพิ่ม) | +Rare sale | 0 | High variance | Medium | กลางคืนเท่านั้น |

---

## 7. Files อัปเดต

### แก้ไขของเดิม

| ไฟล์ | การเปลี่ยนแปลง |
|------|--------------|
| `EconomyDashboard.cs` | เพิ่ม [L] keybind, Day/Night indicator, `DayNightSystem` ref |

### สร้างใหม่

| ไฟล์ | หน้าที่ |
|------|--------|
| `DayNightSystem.cs` | Cycle timer, IsNight property, economy multiplier |
| `DayNightVisuals.cs` | Skybox, ambient light, street lamp toggle |
| `NightMarketController.cs` | เปิด/ปิดร้านค้ากลางคืน |
| `DungeonLootTaxTracker.cs` | Tax จาก monster drop (ใหม่) |
| `CommercialDistrictConfig.cs` | ScriptableObject ขนาด/multiplier ของ Commercial zone |

### Tests เพิ่มเติม

```csharp
// DayNightTests.cs (EditMode)
[Test] void TestDayNightCycleTransition()
[Test] void TestEconomyMultiplierByTime()
[Test] void TestNightMarketActivation()
[Test] void TestFishingLegendaryBonusAtNight()
[Test] void TestPedestrianDensityReductionAtNight()
```
