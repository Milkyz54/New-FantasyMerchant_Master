# Building Data P2 — Integration Checkpoints

> อ้างอิง: [`Building_Catalog_Data_Spec_v1_0.md`](Building_Catalog_Data_Spec_v1_0.md) § P2  
> ลำดางาน: [`WORK_Master_Order_After_Hero_v1_0.md`](WORK_Master_Order_After_Hero_v1_0.md) [3]

---

## สถานะภาพรวม

| § | รายการ | สถานะ |
|---|--------|--------|
| **P2-A** | `BuildingCityBuffData.json` AM007–010 + caps | ✅ code |
| **P2-B** | Aggregate + runtime store + apply bridge | ✅ code |
| **P2-C** | Hooks: tourism / speed / cooldown / sentiment | ✅ code |
| **P2-D** | EditMode tests | ✅ aggregate 6/6 · detail 3/3 |
| **P2-E** | Item detail — city buff text | ✅ manual มิ้ว |
| **P2-F** | Q panel + Dashboard (L) active buffs | ✅ manual มิ้ว |
| **P2-G** | Item detail layout (ซ้าย · ใหญ่ขึ้น) | ✅ manual มิ้ว |
| **P2** | Manual Play Mode | ✅ **OFFICIAL CLOSE** (2026-05-20) |

---

## §P2-A — Data

**ไฟล์:** `Assets/Resources/Data/BuildingCityBuffData.json`

| รายการ | ค่า |
|--------|-----|
| `happinessFlat` cap | **40** |
| `tourismPercent` cap | **30** |
| `speedPercent` cap | **16** |
| `cooldownReducePercent` cap | **10** |
| AM007 | `tourismPercentPerCopy: 15` |
| AM008 | `defPercentPerCopy: 10` |
| AM009 | `happinessPerCopy: 10` |
| AM010 | `speedPercentPerCopy: 8`, `cooldownReducePercentPerCopy: 5` |

**Surgical:** `BuildingDataCatalog.cs` — fields ใน `BuffCapsJson` + `AmusementBuffRowJson`

---

## §P2-B — โค้ดใหม่ (ไม่ rewrite ระบบเดิม)

| ไฟล์ | บทบาท |
|------|--------|
| `BuildingCityBuffTotals.cs` | struct ผลรวมหลัง cap |
| `BuildingCityBuffAggregateRules.cs` | รวม copy × perCopy + clamp |
| `BuildingCityBuffP2RuntimeStore.cs` | cache สำหรับ bridges |
| `BuildingCityBuffApplyBridge.cs` | เรียกจาก `CityBuffManager` |
| `BuildingCityBuffTourismBridge.cs` | AM007 → dashboard tourism |
| `BuildingCityBuffSpeedBridge.cs` | AM010 → move speed |
| `BuildingCityBuffCooldownBridge.cs` | AM010 → hero swap CD |
| `BuildingCityBuffSentimentBridge.cs` | happiness flat → sentiment |
| `BuildingCityBuffDetailRules.cs` | ข้อความบัฟสำหรับ Item Detail |
| `ItemDetailPanelBuildingBuffBridge.cs` | แสดงใน popup รายละเอียดอาคาร |

**Surgical 1 บรรทัด/ไฟล์:**
- `CityBuffManager.ApplyBuffsToPlayer` → `BuildingCityBuffApplyBridge`
- `EconomyDashboardUtilityTourismBridge` × building tourism
- `PlayerController` × `BuildingCityBuffSpeedBridge`
- `HeroSwapSystem.ResolveSwapCooldownSeconds` × cooldown reduce
- `CityScoreManager.ComputeAverageSentimentScore` + happiness bonus
- `ItemDetailPanelUiRules.FormatBody` → `ItemDetailPanelBuildingBuffBridge`

**ยังไม่ทำ (สเปก UI / รอบหลัง):**
- AM007 รายได้กลางคืน ×1.5
- AM009 Family visitor ×1.3
- Synergy pairs (M3 / P4)

---

## §P2-D — EditMode

- [x] `BuildingCityBuffP2AggregateRulesTests` 6/6
- [x] `BuildingCityBuffDetailRulesTests` 3/3
- [x] `BuildingCityBuffActiveDisplayRulesTests` 2/2

---

## §P2-G — Item Detail layout

- หน้าต่าง **ชิดซ้าย** · ขนาด **480×520** · ตัวหนังสือ wrap (ไม่ล้นขอบ)

---

## §P2-F — Q Panel + Dashboard (L)

| ที่ | แสดง |
|-----|--------|
| **Q** | บล็อกทอง **★ City buffs (amusement placed)** — ATK/DEF/Crit/ALL · Move speed · Swap CD |
| **L** | บรรทัด **City buffs (active)** — Sentiment · Tourism scale · combat + hero bonuses |

---

## §P2-E — Item Detail (ชื่อไอเทม · ไม่ใช่รหัส) — ✅ มิ้ว

เปิดรายละเอียด: กระเป๋า **I** คลิกซ้าย / คลิกขวาที่ร้าน · ต้องเห็น **City buff (per placed copy)** + **City buff caps**

| ชื่อในเกม (ไทย) | ต้องเห็นในช่องรายละเอียด (ตัวอย่าง) |
|----------------|-------------------------------------|
| **ม้าหมุน** | Happiness +5 ต่อหลัง · cap Happiness +40 |
| **รถไฟเหาะ** | ATK +8% ต่อหลัง · cap ATK +25% |
| **บ้านผีสิง** | Crit +5% ต่อหลัง · cap Crit +15% |
| **Ferris Wheel** | Stamina regen +10/hour ต่อหลัง |
| **Water Park** | ATK +5% · DEF +5% · Stamina +15% ต่อหลัง |
| **Theme Park** | ALL stats +10% (1 placed) |
| **โรงละครกลางแจ้ง** | Tourism +15% ต่อหลัง · cap Tourism +30% |
| **สนามกีฬาประลอง** | DEF +10% ต่อหลัง · cap DEF +20% |
| **สวนสัตว์** | Happiness +10 ต่อหลัง |
| **อาเขตเกม** | Move speed +8% · Hero swap cooldown -5% ต่อหลัง |

---

## Manual (Play Mode) — เทสทีเดียว

### A — Item Detail — ✅ มิ้ว

- [x] ม้าหมุน · อาเขตเกม · รถไฟเหาะ · บ้านผีสิง · Ferris Wheel · Water Park · Theme Park · สวนสัตว์
- [x] Detail ชิดซ้าย · ข้อความไม่ล้น (§P2-G)

### B — วางอาคาร + Save — ✅ มิ้ว

- [x] Save & Quit → Play ใหม่ → buff ยังอยู่
- [x] วาง **โรงละครกลางแจ้ง** ×2 → **L** → Tourism สูงขึ้น + บล็อก City buffs
- [x] วาง **อาเขตเกม** ×2 → เดินเร็วขึ้น · CD สั้นลง
- [x] วาง **รถไฟเหาะ** ×2 → combat ATK สูงขึ้น
- [x] วาง **สนามกีฬาประลอง** ×2 → DEF สูงขึ้น

### C — Q Panel (กด Q) — ✅ มิ้ว

- [x] ยังไม่วาง → ไม่มีบล็อกทอง
- [x] หลังวาง **ม้าหมุน** / **รถไฟเหาะ** → **★ City buffs** สีทอง

### D — Regression — ✅ มิ้ว

- [x] EditMode **729/729** · PlayMode **44/44**

---

## 🏁 Building Data P2 — OFFICIAL CLOSE (2026-05-20)

**Manual sign-off:** miu — Item Detail (ซ้าย) · Q ★ City buffs · Dashboard (L) · วาง×2 · Save&Quit persist  
**EditMode:** **729** · **PlayMode:** **44** · filter `BuildingCityBuff` **11/11**

**🎉 STOP §P2 OFFICIAL CLOSE** → ถัดไป **[4] UI Polish M1+** (`WORK_Master_Order_After_Hero_v1_0.md`)

**ยังไม่ทำ (รอบหลัง — ไม่บล็อก P2):**
- AM007 รายได้กลางคืน ×1.5 · AM009 Family visitor ×1.3
- P4 Synergy (`BuildingSynergyPairs.json`) — M3-T2
