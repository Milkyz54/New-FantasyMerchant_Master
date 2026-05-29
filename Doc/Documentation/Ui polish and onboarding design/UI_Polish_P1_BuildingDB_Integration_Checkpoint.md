# Integration Checkpoint — UI Polish Data Pass P1 (BuildingDB)
### อัปเดต: 2026-05-20
> อ้างอิง: [`Building_Catalog_Data_Spec_v1_0.md`](Building_Catalog_Data_Spec_v1_0.md) · **ไฟล์ที่แตะ:** `Assets/Resources/Data/BuildingDB.json` เท่านั้น  
> **ยังไม่ทำ:** P2 `BuildingCityBuffData` · P3–P5 โค้ด/UI

---

## สรุปงาน P1 (ทำแล้วใน repo)

| รายการ | สถานะ |
|--------|--------|
| เพิ่ม AM007, AM008, AM009, AM010 | ✅ |
| ราคา / ขายคืน / OPEX / income ตามสเปก § 💰 | ✅ |
| `unlockLevel` + `heroUnlockLevel` | ⏸️ **รอ MP5 + Hero HS12** (Dual Gate) — ชั่วคราว `unlockLevel: 1` ทุก AM |
| แตะโค้ด C# | ❌ ไม่แตะ |

---

## ✅ Integration Checkpoint P1 — Building Shop + ข้อมูลอาคาร

**เตรียม:** เปิดเกม · มีทองพอ · Building Merchant (Building Shop) ใน CityIndoor

### A — ร้าน Building Shop (รายการ)

- [ ] เปิดร้าน → เห็น **AM007–AM010** ในลิสต์ (เรียงชื่อไทย/อังกฤษตามเดิม)
- [ ] AM001 แสดงราคา 300G · AM006 2,000G · AM009 1,800G (สุ่มเช็ค 2–3 รายการ)
- [ ] UT001–UT004 **ไม่** โผล่ในร้านนี้

### B — ปลดล็อก (Merchant Level) — **เลื่อนไป MP5**

> รอ [`Hero_System_Design_v1_7.md`](../Hero_System_Design_/Hero_System_Design_v1_7.md) + [`Merchant_Progression_Design_v1_1.md`](Merchant_Progression_Design_v1_1.md) · **ข้าม B ในรอบ P1**

- [ ] _(MP5)_ ทดปลดล็อกตามตารางสวนสนุก + แถบ EXP

### C — ราคาซื้อ–ขาย

- [ ] ซื้อ AM007 900G → ทองลดตรง · ได้ token/id AM007 ใน inventory
- [ ] ขายคืนจาก inventory (ถ้ามี UI) → ได้ **450G** (50%)
- [ ] ซื้อ AM001 หลังที่ 2 → จ่าย **300G อีกครั้ง** (ไม่ลดราคา)

### D — Regression สั้น

- [ ] อาคารเดิม (EC001, RS001) ซื้อได้ตามเดิม
- [ ] Console ไม่มี Error จาก `BuildingDataCatalog` / โหลด JSON
- [ ] (ถ้ารัน EditMode) tests ที่เกี่ยว `BuildingDataCatalog.EnsureLoaded()` ยังผ่าน

---

## หลัง mark ✅ P1

```
STOP — อย่าเริ่ม P2 จนกว่ามิ้ว sign-off P1
ถัดไป: P2 BuildingCityBuffData (AM007–010 rows + happinessFlat 40)
```

---

## Sign-off

| | |
|--|--|
| วันที่ทดสอบ | __________ |
| ผู้ทดสอบ | มิ้ว |
| P1 OFFICIAL | ☐ |
