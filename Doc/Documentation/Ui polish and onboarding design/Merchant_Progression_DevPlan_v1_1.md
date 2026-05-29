# 🗺️ Dev Plan — Merchant Progression (เลเวลพ่อค้า)
### Version 1.1 | อัปเดต: 2026-05-23
> **อิงมิ้ว:** [`Hero_System_Design_v1_7.md`](../Hero_System_Design_/Hero_System_Design_v1_7.md) · [`Hero_System_DevPlan_v1_4.md`](../Hero_System_Design_/Hero_System_DevPlan_v1_4.md)  
> Design: [`Merchant_Progression_Design_v1_1.md`](Merchant_Progression_Design_v1_1.md)  
> อาคาร/ร้าน: [`Building_Catalog_Data_Spec_v1_0.md`](Building_Catalog_Data_Spec_v1_0.md) (v1.2)  
> ลำดางานรวม: [`WORK_Master_Order_After_Hero_v1_0.md`](WORK_Master_Order_After_Hero_v1_0.md)

---

## ขอบเขตระบบ

| ใน scope | นอก scope (Hero / อื่น) |
|----------|-------------------------|
| Merchant EXP + Level 1–10 | Hero EXP (HS8) · Farming/Fishing Skill (HS8b) |
| แถบ Merchant EXP HUD | Hero EXP bar (Hero HS5) |
| Save/Load Merchant progression | ~~`MerchantExpDungeonKillBridge`~~ · ~~`MerchantExpFarmActionBridge`~~ |
| Sync `PlayerStats.Level` | Dual Gate เช็ค Hero Lv. → **Hero HS12** + `BuildingSystem` |
| MP5: `unlockLevel` ใน BuildingDB | `heroUnlockLevel` → **Hero HS12** (ไม่ใช่ MP5 เดี่ยว) |

---

## กฎการแก้ไข

| กฎ | รายละเอียด |
|---|---|
| ❌ ห้าม rewrite frozen cores | `SaveSystem`, `GameBootstrapper`, `LedgerSystem`, … — `AGENTS.md` |
| ✅ ระบบใหม่ = ไฟล์ใหม่ | `MerchantProgression*.cs` |
| ✅ Save = bridge | `MerchantProgressionSaveBridge` (แบบ `GameClockSaveBridge`) |
| ✅ Stop หลัง checkpoint | ไม่ข้าม MP |

---

## Build Order

```
MP0   Design v1.1 + DevPlan v1.1 (เอกสาร)              ✅
MP0b  BuildingDB: ทุก AM unlockLevel=1 (ชั่วคราว)      ← data only
MP1   MerchantProgressionData.json + Rules + tests
MP2   MerchantProgressionSystem + save + PlayerStats sync
MP3   Merchant EXP bar HUD
MP4   Merchant EXP แหล่งอื่น (optional — ไม่มี dungeon/farm)
MP5   BuildingDB unlockLevel ตาม Dual Gate (Merchant ขาเดียว)
───── STOP Merchant OFFICIAL CLOSE ─────
Hero HS12          heroUnlockLevel + Dual Gate ใน BuildingSystem
UI Polish M1+      หลัง Hero + Merchant ตาม WORK_Master_Order
```

> **ลำดับกับ Hero:** Hero DevPlan มิ้วระบุ *หลัง MP5* — ดู [`WORK_Master_Order_After_Hero_v1_0.md`](WORK_Master_Order_After_Hero_v1_0.md) § คำถามเปิด (ทาง A/B)

---

# MP0b — BuildingDB ชั่วคราว

**ไฟล์:** `Assets/Resources/Data/BuildingDB.json`  
**งาน:** ทุก `AM*` → `"unlockLevel": 1` (ยังไม่ใส่ `heroUnlockLevel` จน HS12)

```
✅ Checkpoint MP0b
[ ] AM001–AM010 unlockLevel = 1
[ ] ไม่แตะ RS, EC, …
```

---

# MP1 — Data + Rules

## ไฟล์ใหม่

| ไฟล์ | หน้าที่ |
|------|---------|
| `MerchantProgressionData.json` | thresholds Lv.1–10 · แหล่ง EXP optional (ขาย/นอน/วางอาคาร) |
| `MerchantProgressionDataCatalog.cs` | โหลด JSON |
| `MerchantProgressionRules.cs` | level จาก totalExp, clamp, % ถัดไป |

**ห้ามมี** dungeonExp / farmExp ใน JSON — ย้ายไป Hero/Skill data

## EditMode tests

`MerchantProgressionRulesTests.cs`

```
✅ Checkpoint MP1
[ ] totalExp 0 → Lv.1 · 80 → Lv.2 · 2800 → Lv.10 (clamp)
[ ] EditMode ผ่าน
```

---

# MP2 — Core + Save

| ไฟล์ใหม่ | หน้าที่ |
|----------|---------|
| `MerchantProgressionSystem.cs` | totalExp, OnExpChanged, OnLevelUp |
| `MerchantProgressionRuntimeBootstrap.cs` | host |
| `MerchantProgressionSaveBridge.cs` | PlayerPrefs |
| `MerchantProgressionPlayerLevelBridge.cs` | → `PlayerStats.ApplyMerchantLevel` |

**Touch surgical:** `PlayerStats.cs` — method `ApplyMerchantLevel` เท่านั้น

```
✅ Checkpoint MP2
[ ] Play: Lv.1, save/load คงค่า
[ ] debug AddExp → PlayerStats.Level sync
```

---

# MP3 — Merchant EXP HUD

| ไฟล์ใหม่ | หน้าที่ |
|----------|---------|
| `MerchantExpBar.cs` | Lv.N + fill bar |
| `MerchantLevelUpNoticeBridge.cs` | OnLevelUp → log/toast |

> Hero bar อยู่**ใต้** Merchant bar — ทำใน Hero HS5 ไม่ใช่ MP3

```
✅ Checkpoint MP3
[ ] แถบ Merchant อัปเดตตาม exp
```

---

# MP4 — Merchant EXP (optional)

**ไม่มี MP4a/4b dungeon/farm** — ใช้ Hero HS8 / HS8b แทน

| ทางเลือก | Bridge |
|----------|--------|
| ขายของ | `MerchantExpSaleBridge` (optional) |
| นอน | `MerchantExpSleepBridge` (optional) |
| วางอาคารครั้งแรก | `MerchantExpBuildingPlaceBridge` (optional) |

```
✅ Checkpoint MP4 — OFFICIAL CLOSE (2026-05-24)
[x] แหล่ง optional เพิ่ม Merchant EXP ได้ (sell/sleep/buy/place)
[x] Hero level / Skill ไม่เปลี่ยนจาก dungeon/farm
[x] manual + persist — `Merchant_Progression_Integration_Checkpoints.md`
```

---

# MP5 — Merchant ขา Dual Gate

**ไฟล์:** `BuildingDB.json` — ตั้ง `unlockLevel` ตาม Building Catalog § Dual Gate  
**ไม่ใส่** `heroUnlockLevel` ใน MP5 (รอ Hero HS12)

**โค้ด:** `BuildingSystem.TryBuyFromNpc` — เช็ค Merchant Lv. ผ่าน `PlayerStats` / `MerchantProgressionSystem`  
**Hero Lv.:** รอ HS12 — จนกว่านั้น P1 เทส § B ยังข้ามได้

```
✅ Checkpoint MP5
[ ] unlockLevel AM ตรงตาราง Merchant ใน Catalog
[ ] ซื้อ AM ต้องผ่าน Merchant Lv. (Hero ขายัง bypass หรือ default 1 จน HS12)
[ ] Regression ราคา/รายการร้าน P1
```

---

# 🏁 Merchant Progression OFFICIAL CLOSE (2026-05-24)

```
MP0b unlock=1          ✅
MP1–MP3                ✅ (MP3 = Character Details bar)
MP4 optional           ✅
MP5 unlockLevel        ✅ (ร่วม §HS12)
→ Hero HS1–HS13        ✅ (ก่อนหน้า)
→ Building P2 ✅ (2026-05-20) · ถัดไป: UI Polish M1+ — `WORK_Master_Order_After_Hero_v1_0.md`
```

---

## ไฟล์ใหม่ (ประมาณ)

| # | ไฟล์ |
|---|------|
| 1–7 | `MerchantProgression*.cs` + `MerchantProgressionData.json` |
| 8–9 | `MerchantExpBar.cs`, `MerchantLevelUpNoticeBridge.cs` |
| 10+ | MP4 optional bridges เท่านั้น |

**ยกเลิกจาก v1.0:** `MerchantExpDungeonKillBridge`, `MerchantExpFarmActionBridge`

---

*แทนที่ `Merchant_Progression_DevPlan_v1_0.md` (มี MP4 dungeon/farm — ยกเลิก)*
