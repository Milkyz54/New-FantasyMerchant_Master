# 🏚️ Dungeon System Design
> 10 ชั้น · Monster scaling · Day/Night effect · Drop Economy

---

## Overview

Dungeon เป็น Zone แยกพิเศษที่มืดตลอด (ไม่ขึ้นกับ Global Light)
มี 10 ชั้น ยิ่งลึก Monster แข็งขึ้น drop ดีขึ้น
กลางดึก (00:00–05:00) ทุกชั้นจะยากขึ้นอีกขั้น

---

## 1. Monster Type Scope

จาก Monster_Type.csv — แบ่งเป็น 2 แผน:

| Scope | Monster | หมายเหตุ |
|-------|---------|---------|
| **PlanB** (Core) | MS001 Slime, MS002 Goblin, MS003 Wolf, MS004 Skeleton, MS005 Orc, MS006 Elemental | ต้องมีทุก floor |
| **PlanA** (Expanded) | MS007 Phantom | เพิ่มเมื่อ scope ขยาย |

> Floor 1–8 ใช้ PlanB monsters ทั้งหมด
> Floor 9–10 เพิ่ม MS007 Phantom (PlanA) เมื่อพร้อม

---

## 2. Floor Design — 10 ชั้น

### 2.1 ตาราง Floor Overview

| Floor | ชื่อ | Monster หลัก | Monster รอง | Difficulty | Boss |
|-------|------|-------------|-----------|-----------|------|
| 1 | Slime Cave | MS001 Slime | — | ⭐ | Mini-Boss Slime King |
| 2 | Goblin Warren | MS002 Goblin | MS001 Slime | ⭐⭐ | Goblin Chief |
| 3 | Wolf Den | MS003 Wolf | MS002 Goblin | ⭐⭐ | Alpha Wolf |
| 4 | Crypt | MS004 Skeleton | MS003 Wolf | ⭐⭐⭐ | Skeleton Lord |
| 5 | Orcish Stronghold | MS005 Orc | MS004 Skeleton | ⭐⭐⭐ | Orc Warlord |
| 6 | Elemental Rift | MS006 Elemental | MS005 Orc | ⭐⭐⭐⭐ | Elder Elemental |
| 7 | Deep Crypt | MS004 Skeleton+ | MS006 Elemental | ⭐⭐⭐⭐ | Lich |
| 8 | Cursed Forest | MS003 Wolf+ | MS005 Orc+ | ⭐⭐⭐⭐⭐ | Cursed Alpha |
| 9 | Phantom Hall *(PlanA)* | MS007 Phantom | MS006 Elemental | ⭐⭐⭐⭐⭐ | Phantom Knight |
| 10 | Abyss *(PlanA)* | MS007 Phantom+ | All types | ⭐⭐⭐⭐⭐⭐ | **Final Boss** |

> `+` หมายถึง variant ที่แข็งกว่าปกติ (stat scaling ตาม floor)

### 2.1.1 จำนวนมอนสเตอร์ต่อชั้น (curve B — owner 2026-11-29)

**ชั้น 1 = 12 ตัว เพิ่มชั้นละ 2 ถึงชั้น 10 = 30 ตัว**

| Floor | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
|-------|---|---|---|---|---|---|---|---|---|----|
| รวม | 12 | 14 | 16 | 18 | 20 | 22 | 24 | 26 | 28 | 30 |
| หลัก | 12 | 9 | 11 | 12 | 13 | 15 | 16 | 17 | 19 | 12 |
| รอง | — | 5 | 5 | 6 | 7 | 7 | 8 | 9 | 9 | 3 ×6 |

สัดส่วนหลัก:รองยังเป็น 8:4 ตามที่ออกแบบไว้ — บรรทัดรองปัดเศษ บรรทัดหลักรับเศษที่เหลือ ชั้น 10 มอนย่อย 6 ชนิดเท่ากันชนิดละ 3 ที่เหลือเป็น Phantom

> **ก่อน P2-A คอลัมน์ `monster_count` ไม่มีผลเลย** — เกมสปอว์นตามจำนวนช่อง `S` ในผัง ASCII (4-15 ช่อง) แล้วตัดส่วนเกินทิ้ง ตอนนี้ผังบอก *ตรงไหน* CSV บอก *กี่ตัว* (`DungeonSpawnPointTopUpRules`)

แหล่งความจริง: `DungeonFloorMonsterLayoutRules.GetFloorMonsterCount()` ↔ `DungeonFloors.csv` ผูกกันด้วยเทส `CsvRows_MatchRules_AllFloors`

---

## 3. Monster Stat Scaling per Floor

Base stats จาก Monster_Type.csv — scale ตาม floor:

### 3.1 Scaling Formula

```csharp
public static class DungeonScaling
{
    // HP scale: +15% ต่อ floor จาก base
    public static int ScaleHP(int baseHP, int floor)
        => Mathf.RoundToInt(baseHP * Mathf.Pow(1.15f, floor - 1));

    // ATK scale: +12% ต่อ floor
    public static int ScaleATK(int baseATK, int floor)
        => Mathf.RoundToInt(baseATK * Mathf.Pow(1.12f, floor - 1));

    // Drop Gold scale: +10% ต่อ floor
    public static (int min, int max) ScaleGold(int baseMin, int baseMax, int floor)
    {
        float mult = Mathf.Pow(1.10f, floor - 1);
        return (Mathf.RoundToInt(baseMin * mult), Mathf.RoundToInt(baseMax * mult));
    }

    // Night (20:00–24:00): +20% stats
    // Midnight (00:00–05:00): +40% stats
    public static float GetNightMultiplier(DayNightSystem dayNight)
        => dayNight.IsMidnight ? 1.40f : dayNight.IsNight ? 1.20f : 1.00f;
}
```

### 3.2 Stat ตัวอย่าง MS001 Slime (base: HP 50, ATK 5)

| Floor | HP (Day) | ATK (Day) | HP (Night ×1.2) | HP (Midnight ×1.4) |
|-------|---------|----------|----------------|-------------------|
| 1 | 50 | 5 | 60 | 70 |
| 3 | 76 | 7 | 91 | 106 |
| 5 | 101 | 9 | 121 | 141 |
| 7 | 133 | 12 | 160 | 186 |
| 10 | 197 | 17 | 236 | 276 |

### 3.3 Stat ตัวอย่าง MS006 Elemental (base: HP 400, ATK 30) — Floor 6

| เวลา | HP | ATK | Drop Gold |
|------|----|-----|---------|
| กลางวัน | 897 | 60 | 90–135G |
| กลางคืน | 1077 | 72 | 108–162G |
| กลางดึก | 1256 | 84 | 126–189G |

---

## 4. Drop System per Floor

### 4.1 Drop Rate Bonus ตาม Floor — ❌ **ยกเลิก (2026-12-01)**

> **ไม่ทำ ไม่มีในโค้ด และจะไม่ทำ** — ตารางของดรอปรายชั้น (`DungeonItemDropTable.csv` · P3) เพิ่มรางวัลตามชั้นอยู่แล้ว (58 → 3,234 ทอง) ถ้าใส่โบนัสนี้อีกจะกลายเป็น**การคูณซ้อน** · `GetCombinedDropRateScale()` คืนเพียงตัวคูณกลางวัน/กลางคืน ตามคำตัดสินของ owner · ตารางด้านล่างเก็บไว้เป็นเจตนารมณ์เดิมเท่านั้น


| Floor Range | Drop Rate Bonus | Drop Value Multiplier |
|------------|----------------|----------------------|
| 1–3 | +0% | ×1.0 |
| 4–6 | +5% | ×1.3 |
| 7–8 | +10% | ×1.6 |
| 9–10 | +15% | ×2.0 |

### 4.2 Rare Item Unlock ตาม Floor

| Floor | Item ที่ Unlock | ความหมาย |
|-------|---------------|---------|
| 1–3 | WoodLog, Food, Fur | Common เท่านั้น |
| 4–5 | IronOre, Iron, Bone, Coal | เริ่ม craft ได้ |
| 6 | SilverOre, Crystal | ต้องถึง Floor 6 |
| 7–8 | BrassGear, SilverOre+ | Mid-late materials |
| 9–10 | BossHeart, MagicFruit | Endgame drops |

### 4.3 Boss Drop (แต่ละ Floor)

| Floor | Boss | Guaranteed Drop | Rare Drop |
|-------|------|----------------|---------|
| 1 | Slime King | WoodLog ×5 | Iron Ore ×1 (20%) |
| 2 | Goblin Chief | Iron ×2 | Silver Ore ×1 (15%) |
| 3 | Alpha Wolf | Animal Fur ×3 | Iron ×2 (25%) |
| 4 | Skeleton Lord | Iron ×3, Bone ×5 | Coal ×5 (30%) |
| 5 | Orc Warlord | Iron ×5, Gear ×2 | Silver Ore ×2 (20%) |
| 6 | Elder Elemental | Crystal ×2 | Silver Ore ×3 (25%) |
| 7 | Lich | Crystal ×1, Bone ×8 | BrassGear ×3 (20%) |
| 8 | Cursed Alpha | Gear ×4 | Crystal ×2 (15%) |
| 9 | Phantom Knight | BossHeart ×1 | Crystal ×3 (30%) |
| 10 | Final Boss | BossHeart ×2, MagicFruit ×1 | All materials ×2 |

#### ค่าที่ใช้ในเกม (24 ธ.ค. 2026 · ค่าทดลอง ปรับได้ที่ `Assets/Resources/Data/DungeonFloorBosses.csv`)

| ชั้น | บอส | HP | ATK | พักระหว่างตี (วินาที) | EXP | มูลค่าของดรอปเฉลี่ยก่อนโบนัส |
|---|---|---|---|---|---|---|
| 1 | Slime King | 60 | 6 | 3 | 12 | 34 |
| 2 | Goblin Chief | 110 | 11 | 4 | 20 | 47 |
| 3 | Alpha Wolf | 180 | 16 | 4.6 | 28 | 46 |
| 4 | Skeleton Lord | 280 | 21 | 5 | 38 | 132 |
| 5 | Orc Warlord | 700 | 27 | 5.4 | 50 | 238 |
| 6 | Elder Elemental | 1,000 | 33 | 5 | 62 | 274 |
| 7 | Lich | 1,300 | 36 | 4.4 | 70 | 236 |
| 8 | Cursed Alpha | 1,600 | 40 | 4 | 78 | 276 |
| 9 | Phantom Knight | 2,300 | 46 | 3.6 | 110 | 108 |
| 10 | Abyss Lord | 3,600 | 55 | 3.2 | 140 | 286 |

- ตารางออกแบบไม่มี HP, ATK และ EXP ของบอสประจำชั้น ตัวเลขข้างบนจึงเป็นค่าเริ่มต้นสำหรับทดสอบ เลือกจากตัวจำลอง 90 วันให้รายได้ใกล้เคียงก่อนมีบอส บอสตีหนักกว่ามอนสเตอร์ของชั้นเล็กน้อยแต่เว้นจังหวะนานกว่า
- ชั้น 10 ตารางออกแบบเขียนเพียง "Final Boss" ในเกมใช้ชื่อ **Abyss Lord** ตามชื่อชั้น Abyss และให้ของหายาก "All materials ×2" ชนิดละ 15%
- **BossHeart ไม่ได้ดรอปแน่นอน** ตามตารางข้างบน เกมยังใช้การสุ่ม 10/8/6% กับ pity ตาม Master Plan §8.2 ที่ระบุว่า "คงเดิม ไม่ปรับ"
- Bone คือไอเทม `MT009` และ Gear คือ `BrassGear`

#### ลำดับในชั้น

1. มอนสเตอร์ทั่วไปของชั้นล้มครบ บอสปรากฏในห้องของมันและประตูบอสเปิด
2. บอสรออยู่ในห้อง เมื่อฮีโร่เข้าใกล้ 5 หน่วยโดยไม่มีกำแพงคั่น ฉากเปิดตัวจะเล่นแล้วจึงเริ่มสู้ (`BossIntros.csv`)
3. ถ้าฮีโร่ออกห่างเกิน 9 หน่วยนาน 2 วินาที บอสกลับไปรอที่เดิม เข้าใกล้ครั้งต่อไปฉากเปิดตัวเล่นใหม่
4. บอสล้มแล้ว บันได ทางออก รางวัลเคลียร์ชั้นและหน้าชัยชนะจึงทำงาน

---

## 5. Floor Unlock System

```csharp
public class DungeonProgressManager : MonoBehaviour
{
    public int HighestFloorCleared { get; private set; }

    // ปลดล็อก Floor ถัดไปเมื่อ clear Boss
    public void OnBossDefeated(int floor)
    {
        if (floor > HighestFloorCleared)
        {
            HighestFloorCleared = floor;
            // Save progress
        }
    }

    public bool IsFloorUnlocked(int floor)
        => floor <= HighestFloorCleared + 1;

    // Floor 9–10 ต้องการ Phase เพิ่ม (PlanA)
    public bool IsPlanAFloor(int floor) => floor >= 9;
}
```

### Unlock Requirements

| Floor | ต้องการ | หมายเหตุ |
|-------|--------|---------|
| 1 | — | เริ่มต้นได้เลย |
| 2–8 | Clear boss floor ก่อนหน้า | ปกติ |
| 9 | Clear Floor 8 + Phase 3 active | PlanA scope |
| 10 | Clear Floor 9 + กรรไกรทอง crafted | Endgame gate |

---

## 6. Dungeon Scene Structure

```
DungeonScene
  ├── DungeonEntrance (trigger จาก City/Forest)
  ├── FloorSelector UI
  │     └── FloorButton × 10 (unlock/lock state)
  ├── Floor_01 to Floor_10
  │     ├── SpawnZones[]
  │     ├── BossRoom
  │     ├── TreasureChest (1 per floor, 2 on floor 10, daily reset · E · 2 picks from this floor's drop table)
  │     └── ExitPortal → FloorSelector or Surface
  └── DungeonAmbientLight (fixed dark — ignores global light)
```

---

## 7. Day/Night Integration

Dungeon มืดตลอด ไม่ขึ้นกับ Global Light แต่ยังได้รับผล Time-based:

```csharp
public class DungeonFloor : MonoBehaviour
{
    [SerializeField] private DayNightSystem dayNight;
    [SerializeField] private int floorNumber;

    private void SpawnMonster(MonsterData data)
    {
        float nightMult = DungeonScaling.GetNightMultiplier(dayNight);
        int hp  = Mathf.RoundToInt(DungeonScaling.ScaleHP(data.baseHP, floorNumber) * nightMult);
        int atk = Mathf.RoundToInt(DungeonScaling.ScaleATK(data.baseATK, floorNumber) * nightMult);
        // spawn monster with scaled stats
    }
}
```

**Visual indicator** — UI บอกผู้เล่นเมื่อเข้า Dungeon กลางดึก:
```
🌑 Blood Moon Night — All monsters +40% stats
⚠️ Entering at midnight. Prepare accordingly.
```

---

## 8. Economy Integration

### ต่อ Run (per dungeon run)

| Floor | Avg Gold/Run (Day) | Avg Gold/Run (Night) | Risk |
|-------|------------------|---------------------|------|
| 1–3 | ~50G | ~60G | Low |
| 4–6 | ~150G | ~180G | Medium |
| 7–8 | ~280G | ~336G | High |
| 9–10 | ~500G+ | ~700G+ | Very High |

จาก Balance CSV: Dungeon = +25/run avg (floor 1 reference)
Floor 10 Night = ~28× ค่าเฉลี่ย floor 1

### DungeonLootTaxTracker (12% tax ทุก drop ที่ขาย)

```
Drop Item → Inventory → ขายที่ Trade Harbor → Tax 12% → TaxSystem
```

---

## 9. Files ที่ต้องสร้าง

| ไฟล์ | หน้าที่ |
|------|--------|
| `DungeonScaling.cs` | Static class: HP/ATK/Gold scaling formula |
| `DungeonFloor.cs` | ข้อมูล + spawn logic ของแต่ละชั้น |
| `DungeonProgressManager.cs` | Unlock, save progress |
| `BossController.cs` | Boss AI, guaranteed drop |
| `FloorSelectorUI.cs` | UI เลือกชั้น (lock/unlock visual) |
| `DungeonAmbientProfile.cs` | Fixed dark lighting, ไม่ขึ้นกับ global |
| `FloorData_01.asset` ถึง `FloorData_10.asset` | ScriptableObject แต่ละชั้น |

### Tests

```csharp
// DungeonSystemTests.cs (EditMode)
[Test] void TestStatScalingFloor1()
[Test] void TestStatScalingFloor10()
[Test] void TestNightMultiplierApplied()
[Test] void TestMidnightMultiplierHigherThanNight()
[Test] void TestFloorUnlockSequential()
[Test] void TestPlanAFloorLockedUntilPhase3()
[Test] void TestBossDropGuaranteed()
[Test] void TestDropRateBonusByFloorRange()
```
