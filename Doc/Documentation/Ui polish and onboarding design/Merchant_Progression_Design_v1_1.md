# 📈 Merchant Progression — เลเวลพ่อค้า (Design)
### Version 1.1 | อัปเดต: 2026-05-23
> **Dev Plan:** [`Merchant_Progression_DevPlan_v1_1.md`](Merchant_Progression_DevPlan_v1_1.md)  
> **Hero (EXP ฮีโร่ · Skill · Dual Gate AM):** [`Hero_System_Design_v1_7.md`](../Hero_System_Design_/Hero_System_Design_v1_7.md)  
> **อาคาร/ร้าน:** [`Building_Catalog_Data_Spec_v1_0.md`](Building_Catalog_Data_Spec_v1_0.md) (v1.2)

---

## ขอบเขตระบบนี้ (เฉพาะ Merchant)

| ในระบบ Merchant | ไม่อยู่ในระบบ Merchant (ดู Hero v1.7) |
|-----------------|-------------------------------------|
| Merchant Level 1–10 | Hero Level 1–20 |
| Merchant EXP + แถบ HUD พ่อค้า | Hero EXP (ดันเจียน) |
| ปลดล็อกอาคาร `unlockLevel` (ขา Merchant) | `heroUnlockLevel` (ขา Hero) · Farming/Fishing Skill |
| (ทางเลือก) EXP ขายของ / นอน | Zincrae · BossHeart · Roster |

---

## ภาพรวม

| หัวข้อ | รายละเอียด |
|--------|------------|
| ชื่อแสดง | **Merchant Level** / เลเวลพ่อค้า |
| Runtime sync | `PlayerStats.Level` ← `MerchantProgressionSystem` (bridge) |
| เลเวลสูงสุด | **Lv.10** |
| ปลดล็อกอาคาร AM | **Dual Gate** — ต้องผ่านทั้ง Merchant Lv. และ Hero Lv. (HS12) |
| แถบ UI | Merchant EXP bar (มุมบนซ้าย) — Hero bar อยู่**ใต้** (Hero Design § HUD) |

---

## ตารางเลเวลพ่อค้า (EXP สะสม)

เป้าหมาย: Lv.10 ใน ~8–12 ชม. game (ปรับใน JSON หลัง playtest)

| Lv. | EXP สะสม | Δ EXP |
|-----|----------|-------|
| 1 | 0 | — |
| 2 | 80 | 80 |
| 3 | 200 | 120 |
| 4 | 380 | 180 |
| 5 | 620 | 240 |
| 6 | 920 | 300 |
| 7 | 1,280 | 360 |
| 8 | 1,700 | 420 |
| 9 | 2,200 | 500 |
| 10 | 2,800 | 600 |

> **ไม่ใช้** dungeon kill / farm เป็นแหล่ง Merchant EXP อีกต่อไป (ย้ายไป Hero / Skill ตามมิ้ว v1.6+)

---

## แหล่ง Merchant EXP (แผน — ไม่รวมดันเจียน/ฟาร์ม)

| แหล่ง | EXP | สถานะ |
|-------|-----|--------|
| ขายของ NPC | min(20, ยอดขาย/50) | MP4 optional |
| นอนจบวัน (Sleep) | 15 / วัน | MP4 optional |
| ซื้ออาคารครั้งแรก (ต่อ buildingId) | 25 | MP4 optional |
| วางอาคารบน pad ครั้งแรก | 10 | MP4 optional |
| เควสต์ / milestone พ่อค้า | TBD | หลัง playtest |

**Dungeon / Farm:** ดู [`Hero_System_Design_v1_7.md`](../Hero_System_Design_/Hero_System_Design_v1_7.md) — Monster → Hero EXP · Plant/Harvest → Farming Skill · Fishing → Fishing Skill

---

## ปลดล็อกอาคาร — Dual Gate (อ้างอิงมิ้ว)

ซื้อได้เมื่อ:

```
Merchant Level ≥ BuildingDB.unlockLevel
AND
Active Hero Level ≥ BuildingDB.heroUnlockLevel   ← ใหม่ HS12
```

ตาราง AM (จาก Hero Design v1.7 § ผูกเลเวลฮีโร่):

| อาคาร | Merchant Lv. | Hero Lv. |
|--------|-------------|----------|
| AM001 | 2 | 1 |
| AM004 | 3 | 1 |
| AM002 | 4 | 3 |
| AM003 | 5 | 5 |
| AM007 | 5 | 5 |
| AM008 | 6 | 7 |
| AM010 | 6 | 7 |
| AM005 | 7 | 9 |
| AM009 | 8 | 12 |
| AM006 | 10 | 15 |

รายละเอียด buff ต่ออาคาร: `Building_Catalog_Data_Spec` + `BuildingCityBuffData` (อาจ sync ข้อความกับ Hero Design ทีหลัง)

---

## ราคาซื้อ–ขายร้าน

ไม่เปลี่ยน — ดู [`Building_Catalog_Data_Spec_v1_0.md`](Building_Catalog_Data_Spec_v1_0.md) § 💰

---

## Data

`Assets/Resources/Data/MerchantProgressionData.json` — **เฉพาะ** `levelThresholds` + แหล่ง Merchant EXP (ไม่มี dungeonKillExp / farmExp)

---

## Build Order

```
MP0b  unlockLevel AM → 1 ชั่วคราว (จน Dual Gate พร้อม)
MP1   MerchantProgressionData.json + Rules + tests
MP2   MerchantProgressionSystem + Save + PlayerStats sync
MP3   MerchantExpBar HUD
MP4   แหล่ง Merchant EXP (optional — ไม่ dungeon/farm)
MP5   BuildingDB unlockLevel + heroUnlockLevel + Dual Gate test
      (heroUnlockLevel อาจทำคู่ Hero HS12)
```

---

## Changelog v1.1

- ตัด dungeon/farm EXP ออกจาก Merchant — อิง Hero v1.7
- เพิ่ม Dual Gate + ตาราง `heroUnlockLevel`
- ลิงก์ Hero System เป็นแหล่งความจริงสำหรับ combat/farm/fish progression

---

*v1.0 อยู่ด้านบน changelog — ตัวเลข Merchant Lv. และราคาร้านยังใช้ Building_Catalog*
