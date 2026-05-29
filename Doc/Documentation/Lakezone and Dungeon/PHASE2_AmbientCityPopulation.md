# 🏙️ Phase 2 — Ambient City Population
> NPC เดินใน **CityIndoor** commercial zone · ผูก `DayNightSystem` · ไม่แตะ Main farm hub  
> **OFFICIAL CLOSE:** 2026-05-21 (§Ac1–§Ac4)

## เป้าหมาย

- คนเดิน (pedestrian) ใน **shop lane ซ้าย** ของ commercial zone
- กลางวัน density ปกติ · กลางคืน ×0.2 · peak 12:00–14:00 ×1.5
- ใช้ `ShopNpcWander` สำหรับการเดิน (bounds = shop lane)
- **ไม่** spawn บน building pad ขวา

## Scene

| Scene | บทบาท |
|-------|--------|
| **CityIndoor** | Commercial zone, pedestrians, shops |
| **Main** | Commerce hub warp → CityIndoor เท่านั้น |

## ไฟล์ (Phase 2)

| ไฟล์ | หน้าที่ |
|------|--------|
| `PedestrianDayNightAuthority.cs` | Resolve clock / multiplier |
| `PedestrianDayNightMultiplier.cs` | Scale spawn count |
| `PedestrianPopulationRules.cs` | Base count, root name |
| `CityIndoorSidewalkPathLayoutRules.cs` | Shop-lane bounds + waypoints |
| `PedestrianSpawner.cs` | Runtime spawn ใน CityIndoor |
| `CityIndoorPedestrianBootstrap.cs` | Scene hook (เข้า scene) |
| `PedestrianDayNightRespawnRules.cs` | §Ac4 target count / refresh gate |
| `PedestrianDayNightRespawnBridge.cs` | §Ac4 hour + day/night + wake sync |
| `PedestrianEveningDepartRules.cs` | 17:00–19:00 depart · **21:30 → 0 คน** |
| `PedestrianGradualPopulationFlush.cs` | ไล่ target ทีละคนตามเวลาจริง |
| `PedestrianWalkInTransition` / `PedestrianWalkAwayTransition` | เดินเข้า / กลับบ้าน |
| `PedestrianGameTimeAuthority.cs` | อ่าน `GameClock` (HUD) |
| `*Tests.cs` | EditMode **16/16** |

**§Ac3:** base 12 · ขนาดเท่า Player  
**§Ac4:** 17→19 walk ออก · 19→21:30 ลดถึง 0 · wake walk เข้า

## ยกเลิก / เลื่อน

| รายการ | เหตุผล |
|--------|--------|
| `DistrictManager` / หลาย district | §Ac5 defer — shop lane ก่อน |
| `VisitorTracker` hook | Phase 3 |
| Pedestrians บน Main | cleanup ซ่อน city legacy |

## Integration

`PHASE2_Integration_Checkpoints.md`
