# 👾 Monster Economy Integration
> เชื่อม MonsterDropData กับ Economy Balance · Day/Night effect · Dashboard tracking

---

## Overview

Monster Drop เป็น Production source สำคัญใน Economy Balance
ปรับให้เชื่อมกับ Balance Table CSV, Dashboard (Phase 3), และ Day/Night System

---

## 1. Monster Drop → Economy Balance

จาก CSV: Dungeon = +25/run (Day), +30/run (Night), -10 (fail)

### 1.1 Drop Value per Monster (Gold equivalent)

| Monster | ID | Avg Drop Value | Risk | Night Bonus |
|---------|-----|---------------|------|-------------|
| Slime | MS001 | ~24G | Low | ไม่เปลี่ยน |
| Goblin | MS002 | ~36G | Low-Med | ไม่เปลี่ยน |
| Wolf | MS003 | ~26G | Medium | ไม่เปลี่ยน |
| Skeleton | MS004 | ~82G | Medium | Spawn rate +20% |
| Orc | MS005 | ~138G | Medium-High | Spawn rate +20% |
| Elemental | MS006 | ~134G | High | Crystal drop +5% |
| Phantom (Boss) | MS007 | ~180G + BossHeart | Very High | BossHeart rate +5% |

> Night bonus: Monster ตัวที่แข็งแกร่งขึ้นกลางคืน → reward สูงขึ้น (ตาม DayNightMultiplier.Dungeon = 1.2×)

### 1.2 Sell Price Reference (sync กับ ItemDB.json)

| Item | System Name | Sell Price | Craftable? |
|------|------------|-----------|-----------|
| แร่เหล็กดิบ | IronOre | 50G | ✅ ดาบเหล็กกล้า, กรรไกรทอง |
| เหล็ก | Iron | 50G | ✅ ดาบ, บัวรดน้ำ |
| แร่เงิน | SilverOre | 80G | ✅ โล่, กรรไกรทอง |
| ถ่านหิน | Coal | 30G | ❌ ขายอย่างเดียว |
| ผลึกคริสตัล | Crystal | 120G | ✅ โล่, กรรไกรทอง |
| เฟืองทองแดง | BrassGear | 70G | ✅ บัวรดน้ำ |
| ไม้ | WoodLog | 30G | ✅ ดาบเหล็กกล้า |
| หนังสัตว์ | AnimalFur | 40G | ❌ ขายอย่างเดียว |
| กระดูก | Bone | 25G | ❌ ขายอย่างเดียว |
| BossHeart | BossHeart | ❌ ขายไม่ได้ | ✅ กรรไกรทอง, ปลูก MagicFruit |

---

## 2. DungeonLootTaxTracker.cs (ใหม่)

เก็บ Tax จาก Dungeon/Monster loot — เชื่อมกับ TaxSystem (Phase 3):

```csharp
public class DungeonLootTaxTracker : MonoBehaviour
{
    public float LootTaxRate = 0.12f;       // 12% default
    public float DailyLootTaxRevenue { get; private set; }

    // เรียกจาก MonsterDropSystem เมื่อ item drop
    public void OnItemDropped(string itemId, int quantity, float unitPrice)
    {
        float value = unitPrice * quantity;
        float tax = value * LootTaxRate;
        DailyLootTaxRevenue += tax;

        // ส่งไป TaxSystem (Phase 3)
        taxSystem.RegisterTax(TaxSource.DungeonLoot, tax);
    }
}
```

---

## 3. Crafting → Economy Sink

จาก CSV: Craft = Gold Sink (ไม่มี Gold Gain, Net = -Gold)

### 3.1 Craft Cost Breakdown

| สิ่งที่คราฟ | วัตถุดิบ | Total Material Value | Craft Value (เพิ่ม) |
|------------|---------|--------------------|--------------------|
| ดาบเหล็กกล้า (W-01) | IronOre×2 + WoodLog×1 | 130G | +50G (ขายได้ 180G) |
| บัวรดน้ำอัตโนมัติ (T-01) | Iron×1 + BrassGear×2 | 190G | +80G (ขายได้ 270G) |
| โล่สะท้อนเวทย์ (W-02) | SilverOre×5 + Crystal×1 | 520G | +180G (ขายได้ 700G) |
| กรรไกรทอง | BossHeart×1 + IronOre×2 + SilverOre×3 + Crystal×1 | 460G | Priceless (tool ไม่ขาย) |

> Craft = Gold Sink ตาม CSV — ใช้วัตถุดิบที่ Drop จาก Monster มาแปลงเป็น item มูลค่าสูงขึ้น

---

## 4. Economy Flow Diagram

```
Monster Kill
  ├── Gold Drop (Direct) → LedgerSystem
  └── Item Drop
        ├── ขายที่ Trade Harbor (Commercial District)
        │     └── → ConsumptionTracker + DungeonLootTaxTracker
        └── ใช้ Craft
              ├── Crafted Item → ขาย → Gold (Sink then Gain)
              └── BossHeart → กรรไกรทอง / MagicFruit (ไม่ใช่ Gold path)

Fishing (Phase 1)
  └── Fish/หอย/ปลาดาว → ขาย Noland / Trade Harbor
        └── → ConsumptionTracker
```

---

## 5. ItemDB.json — Items ใหม่ที่ต้อง Sync

รวม fish items (Phase 1) + monster items ที่ยังไม่มีใน ItemDB:

```json
[
  { "item_id": "fish_red",     "name": "ปลาแดง",    "category": "fish",    "rarity": "common",    "basePrice": 10,  "sellPrice": 9  },
  { "item_id": "fish_carp",    "name": "ปลาคาร์ป",  "category": "fish",    "rarity": "common",    "basePrice": 15,  "sellPrice": 13 },
  { "item_id": "fish_gold",    "name": "ปลาทอง",    "category": "fish",    "rarity": "rare",      "basePrice": 50,  "sellPrice": 45 },
  { "item_id": "fish_marlin",  "name": "ปลากระโทง", "category": "fish",    "rarity": "rare",      "basePrice": 70,  "sellPrice": 63 },
  { "item_id": "fish_dragon",  "name": "ปลามังกร",  "category": "fish",    "rarity": "legendary", "basePrice": 300, "sellPrice": 270 },
  { "item_id": "fish_sword",   "name": "ปลาดาบ",    "category": "fish",    "rarity": "legendary", "basePrice": 250, "sellPrice": 225 },
  { "item_id": "shell",        "name": "หอยทะเล",   "category": "material","rarity": "common",    "basePrice": 15,  "sellPrice": 13 },
  { "item_id": "starfish",     "name": "ปลาดาว",    "category": "material","rarity": "rare",      "basePrice": 100, "sellPrice": 90 }
]
```

> Items มอนสเตอร์ (IronOre, Iron, SilverOre ฯลฯ) ใช้ชื่อ System Name ตาม MonsterDropData.md

---

## 6. PriceVolatility.json — อัปเดต

| Item | Volatility | หมายเหตุ |
|------|-----------|---------|
| fish_common | 0.05 | เสถียร |
| fish_rare | 0.10 | ผันผวนกลาง |
| fish_legendary | 0.20 | ผันผวนสูง — หายาก |
| Crystal | 0.25 | ผันผวนสูงสุด |
| BossHeart | N/A | ขายไม่ได้ |
| IronOre / Iron | 0.08 | เสถียรปานกลาง |
| SilverOre | 0.12 | — |

---

## 7. Files ที่ต้องสร้าง/แก้ไข

| ไฟล์ | Action |
|------|--------|
| `DungeonLootTaxTracker.cs` | สร้างใหม่ |
| `ItemDB.json` | เพิ่ม fish + review monster items |
| `PriceVolatility.json` | เพิ่ม fish, review ของเดิม |
| `MonsterDropSystem.cs` | เพิ่ม callback ไป DungeonLootTaxTracker |

### Tests

```csharp
// MonsterEconomyTests.cs (EditMode)
[Test] void TestDropValueCalculation()
[Test] void TestLootTaxDeduction()
[Test] void TestCraftSinkValue()
[Test] void TestNightDropRateBonus()
[Test] void TestBossHeartNotSellable()
```
