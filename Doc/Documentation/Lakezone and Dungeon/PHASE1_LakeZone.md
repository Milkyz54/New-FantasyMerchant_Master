# 🎣 Phase 1 — Lake Zone System Design
> อัปเดต: เพิ่ม Day/Night effect · sync กับ Balance Table CSV
> **Integration:** `PHASE1_Integration_Checkpoints.md` — **§L1–§L10 OFFICIAL CLOSE (มิ้ว 2026-05-20)** · L10.1–**L10.6** ครบ (รวม night fishing) · EditMode **309/309** · PlayMode **44/44** · **Phase 1 จบ**

---

## Overview

Lake Zone เป็น Scene ใหม่ที่เปิดให้ผู้เล่นมีกิจกรรมตกปลา ซื้อขายวัสดุ และสะสม item ประเภทใหม่
เชื่อมต่อกับระบบ Inventory, Economy และ NPC Shop ที่มีอยู่เดิม

---

## 1. Scene & Navigation

| รายการ | รายละเอียด |
|--------|-----------|
| Scene ชื่อ | `LakeZone` |
| เข้าผ่าน | `ForestZone` → Trigger Zone (walk-in) |
| Path หลัก | สะพานไม้ข้ามไปยังจุดตกปลา |
| Spawn Points | ริมทะเลสาบ 3 จุด (Common / Rare / Legendary zone) |

### Scene Structure
```
ForestZone
  └── [TriggerZone] → LakeZone (auto-load)
        ├── Bridge Path
        ├── FishingSpot_Common
        ├── FishingSpot_Rare
        ├── FishingSpot_Legendary
        └── NolandShop (NPC)
```

---

## 2. Fishing System

### 2.1 Flow การตกปลา

```
Player เข้า FishingSpot
  → กด [F] โยนเบ็ด
  → Wait 1–3 วินาที (random)
  → แสดง TimingBar UI
  → Indicator วิ่ง left↔right
  → กด [Space] ตอน Indicator อยู่ใน GreenZone
  → ✅ Hit → Roll rarity → เพิ่ม Item ใน Inventory
  → ❌ Miss → แสดง "ปลาหนี" → รอ cooldown → ลองใหม่
```

### 2.2 Timing Bar Mechanic

| Rarity | ความกว้าง Green Zone | ความเร็ว Indicator |
|--------|---------------------|-------------------|
| Common | 35% ของ bar | ปกติ |
| Rare | 20% ของ bar | เร็วขึ้น |
| Legendary | 10% ของ bar | เร็วมาก |

- GreenZone randomize ตำแหน่งทุกครั้ง
- ถ้าพลาด 3 ครั้งติด → แสดง hint เล็กๆ

### 2.3 Day/Night Effect (เชื่อมกับ DayNightSystem)

```csharp
public class FishingSystem : MonoBehaviour
{
    [SerializeField] private DayNightSystem dayNight;

    private float GetLegendaryRateBonus()
        => dayNight != null && dayNight.IsNight ? 0.05f : 0f;
        // กลางคืน +5% Legendary rate
}
```

| เวลา | Legendary Rate | หมายเหตุ |
|------|---------------|---------|
| กลางวัน | ปกติ (1.5%) | — |
| กลางคืน | +5% bonus → ~6.5% | ปลาหายากออกมากกลางคืน |

### 2.4 Random Event

โอกาส 15% ที่จะได้ item พิเศษแทนปลา:

| Item | โอกาส | ราคาพิเศษ |
|------|--------|-----------|
| 🐚 หอยทะเล | 10% | 1.5× ราคาปลา Common |
| ⭐ ปลาดาว | 5% | 2× ราคาปลา Rare |

---

## 3. ปลาและ Rarity System

### 3.1 ตาราง Fish Items + Economy Balance

จาก CSV: Fishing = +10–300G/catch, -5G bait, Net avg ~+20G, Risk Low

| Rarity | ชื่อปลา | ราคาขาย (G) | Drop Rate | Drop Rate (กลางคืน) |
|--------|---------|-------------|-----------|-------------------|
| Common | ปลาแดง | 10 | 55% | 50% |
| Common | ปลาคาร์ป | 15 | 25% | 23% |
| Rare | ปลาทอง | 50 | 12% | 11% |
| Rare | ปลากระโทง | 70 | 6% | 5.5% |
| Legendary | ปลามังกร | 300 | 1.5% | 6.5% ✨ |
| Legendary | ปลาดาบ | 250 | 0.5% | 4% ✨ |

### 3.2 ItemDB.json — โครงสร้าง Item ใหม่

```json
{
  "item_id": "fish_dragon",
  "name": "ปลามังกร",
  "category": "fish",
  "rarity": "legendary",
  "basePrice": 300,
  "sellPrice": 270,
  "stackable": true,
  "maxStack": 99,
  "sprite": "fish_dragon_icon",
  "priceVolatility": 0.15
}
```

---

## 4. Noland NPC Shop

### 4.1 สินค้าที่ Noland ขาย

| Item | ราคาซื้อ | หมายเหตุ |
|------|---------|---------|
| เบ็ดธรรมดา | 30G | ใช้ได้ไม่จำกัด |
| เบ็ดเงิน | 120G | เพิ่ม Rare rate +5% |
| เบ็ดทอง | 350G | เพิ่ม Legendary rate +3% |
| อาหารปลา (Common) | 5G | ลด wait time |
| อาหารปลา (Special) | 25G | เพิ่มโอกาส Random Event |

### 4.2 Integration กับ NpcShopSystem เดิม

- **`NolandShopData.cs`** — `NolandShopLine[] Stock` (5 `itemId` + ราคาอ้างอิง) ไม่มี base class `NpcShopData` ในโปรเจกต์
- **`ItemDB.json`** — แต่ละ `Noland*` มี `npcBuyPrice` ให้ `ItemDatabase.GetNpcBuyPrice` / `NpcShopSystem.TryPurchaseItem` ใช้ได้โดยไม่แก้ core

---

## 5. Files ที่ต้องสร้าง

| ไฟล์ | หน้าที่ |
|------|--------|
| `FishingSystem.cs` | Core logic + DayNightSystem ref |
| `FishingMiniGameUI.cs` | Timing bar, green zone, indicator |
| `FishingSpot.cs` | Trigger collider, rarity zone |
| `NolandShopData.cs` | Shop data ใช้กับ NpcShopSystem เดิม |
| `ItemDB.json` | เพิ่ม fish items ทั้งหมด |
| `PriceVolatility.json` | เพิ่ม fish volatility |
| `LakeZone.unity` | Scene ใหม่ |

### Tests

```csharp
// FishingSystemTests.cs (EditMode)
[Test] void TestRarityRollDistribution()
[Test] void TestNightLegendaryBonus()
[Test] void TestTimingBarHit_Common()
[Test] void TestTimingBarMiss()
[Test] void TestRandomEventTrigger()
[Test] void TestInventoryIntegration()
// NolandShopTests.cs — L7.1 stock count, L7.2 ItemDB npcBuyPrice sync
```
