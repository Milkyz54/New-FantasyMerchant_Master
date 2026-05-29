# 🌙 Day/Night System Design
> ครอบคลุมทั้งโลก · นับเวลาในเกม · เชื่อมทุก Phase และ Dungeon System

---

## Overview

Day/Night System เป็น **world-level system** ที่ส่งผลต่อทุก Zone ในเกม
ทั้ง City, Forest, Lake Zone, และ Dungeon ทุกชั้น
มี in-game clock แสดงเวลา + วันที่ในโลก game

---

## 1. In-Game Time & Calendar

### 1.1 Time Scale

```
1 นาที real-time = 1 ชั่วโมง game
1 วัน game       = 24 ชั่วโมง game = 24 นาที real-time
1 สัปดาห์ game   = 7 วัน = 168 นาที real-time (~2.8 ชั่วโมง)
1 เดือน game     = 30 วัน
```

> ปรับได้ผ่าน `TimeScale` ใน Inspector (default: 60× real-time)

### 1.2 GameClock.cs

```csharp
public class GameClock : MonoBehaviour
{
    [Header("Time Settings")]
    public float timeScale = 60f;        // 60 = 1 นาที real → 1 ชั่วโมง game
    public int startHour = 6;            // เริ่มเกมเวลา 06:00

    // Properties
    public int Hour { get; private set; }
    public int Minute { get; private set; }
    public int Day { get; private set; }
    public int Month { get; private set; }
    public int Year { get; private set; }
    public string TimeString => $"{Hour:D2}:{Minute:D2}";
    public string DateString => $"Day {Day}, Month {Month}, Year {Year}";

    // Events
    public event Action<int> OnHourChanged;   // ทุกชั่วโมง
    public event Action<int> OnDayChanged;    // ทุกเที่ยงคืน
    public event Action OnNewWeek;
    public event Action OnNewMonth;
}
```

### 1.3 Time Periods (24 ชั่วโมง)

| ช่วงเวลา | ชั่วโมง | ชื่อ | ผลต่อโลก |
|---------|---------|------|---------|
| 🌅 Dawn | 05:00–07:00 | รุ่งเช้า | แสงเริ่มสว่าง, NPC เริ่มออก |
| ☀️ Morning | 07:00–12:00 | เช้า | Pedestrian เพิ่ม, Shop เปิด |
| 🌞 Noon | 12:00–14:00 | เที่ยง | Peak tourism, Max pedestrian |
| 🌤️ Afternoon | 14:00–18:00 | บ่าย | Commerce สูง |
| 🌆 Dusk | 18:00–20:00 | เย็น | แสงลดลง, NPC กลับบ้าน |
| 🌙 Night | 20:00–24:00 | กลางคืน | Street lamp เปิด, Night Market |
| 🌑 Midnight | 00:00–05:00 | ดึก | เงียบสุด, Dungeon แข็งกว่า |

---

## 2. World Coverage — ทุก Zone

### 2.1 ผลต่อแต่ละ Zone

| Zone | กลางวัน | กลางคืน/ดึก |
|------|---------|------------|
| 🏙️ City | ปกติ | Street lamp, Night Market, Pedestrian ×0.2 |
| 🌲 Forest | ปกติ | Monster spawn +30%, มืดกว่า |
| 🎣 Lake Zone | ปกติ | Legendary fish +5%, แสงจันทร์สะท้อนน้ำ |
| 🏚️ Dungeon | ไม่เปลี่ยน (มืดตลอด) | Monster stats +20% (กลางดึก 00–05) |
| 🌾 Farm | Farming ×1.0 | Farming ×0.6 |

### 2.2 Global Light Settings

```csharp
public class DayNightVisuals : MonoBehaviour
{
    public Light globalDirectionalLight;
    public Gradient sunColor;            // ไล่สีตลอด 24 ชั่วโมง
    public AnimationCurve sunIntensity;  // 0.0 (ดึก) → 1.0 (เที่ยง)

    // Per-zone ambient override
    public ZoneAmbientProfile[] zoneProfiles;
    // Dungeon มี profile แยก — มืดตลอด ไม่สนใจ global light
}

[Serializable]
public class ZoneAmbientProfile
{
    public string zoneId;
    public bool ignoreGlobalLight;      // true สำหรับ Dungeon
    public Color fixedAmbientColor;
    public float fixedAmbientIntensity;
}
```

---

## 3. DayNightSystem.cs (World-Level)

```csharp
public class DayNightSystem : MonoBehaviour
{
    [SerializeField] private GameClock clock;

    public bool IsNight    => clock.Hour >= 20 || clock.Hour < 5;
    public bool IsMidnight => clock.Hour >= 0  && clock.Hour < 5;
    public bool IsDawn     => clock.Hour >= 5  && clock.Hour < 7;
    public bool IsPeak     => clock.Hour >= 12 && clock.Hour < 14;

    public event Action<bool> OnDayNightChanged;

    public float GetMultiplier(DayNightMultiplierType type)
    {
        return type switch
        {
            DayNightMultiplierType.Farming     => IsNight    ? 0.60f : 1.00f,
            DayNightMultiplierType.Dungeon     => IsMidnight ? 1.40f : IsNight ? 1.20f : 1.00f,
            DayNightMultiplierType.CityPassive => IsNight    ? 0.80f : 1.00f,
            DayNightMultiplierType.Pedestrian  => IsNight    ? 0.20f : IsPeak  ? 1.50f : 1.00f,
            DayNightMultiplierType.Tourism     => IsNight    ? 0.00f : IsPeak  ? 1.30f : 1.00f,
            DayNightMultiplierType.ForestSpawn => IsNight    ? 1.30f : 1.00f,
            DayNightMultiplierType.Fishing     => 1.00f,
            _ => 1.00f
        };
    }
}

public enum DayNightMultiplierType
{
    Farming, Dungeon, CityPassive, Pedestrian,
    Tourism, ForestSpawn, Fishing
}
```

---

## 4. Night Market & Street Lamps

```csharp
// Street Lamps — เปิด 20:00, ปิด 07:00
clock.OnHourChanged += hour => {
    bool lampsOn = hour >= 20 || hour < 7;
    streetLampRoot.SetActive(lampsOn);
};

// Night Market — เปิด 21:00, ปิด 05:00
clock.OnHourChanged += hour => {
    bool marketOpen = hour >= 21 || hour < 5;
    nightMarketRoot.SetActive(marketOpen);
};
```

---

## 5. Random Night Events

โอกาส 10% ต่อคืน (roll ตอน 20:00):

| Event | ผล | Duration |
|-------|-----|---------|
| 👾 Monster Raid | Happiness -8, Dungeon reward ×1.5 | 1 คืน |
| 🎉 Night Festival | Visitor +50, Tourism ×2 | 1 คืน |
| 🌫️ Foggy Night | Fishing Legendary -3%, Visual fog | 1 คืน |
| 🌠 Meteor Shower | Tourism +30, Visual particles | 1 คืน |
| 🌑 Blood Moon | Dungeon all floors +30% stats, drop ×1.5 | 1 คืน |

---

## 6. Files

| ไฟล์ | หน้าที่ |
|------|--------|
| `GameClock.cs` | In-game time, calendar, events |
| `DayNightSystem.cs` | World multipliers, IsNight/IsMidnight |
| `DayNightVisuals.cs` | Global light, skybox, zone profiles |
| `NightMarketController.cs` | เปิด/ปิดตาม clock hour |
| `NightEventSystem.cs` | Random night events รวม Blood Moon |

### Tests
```csharp
[Test] void TestClockAdvancesCorrectly()
[Test] void TestDayNightTransitionAt20h()
[Test] void TestMidnightDungeonMultiplier()
[Test] void TestNightMarketOpenHours()
[Test] void TestBloodMoonEffect()
```
