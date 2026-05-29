# 🗺️ ลำดับงานรวม (อิง Hero System มิ้ว v1.7)
### อัปเดต: 2026-05-26
> **แหล่งอ้างอิงหลัก (มิ้ว):**  
> - [`Hero_System_Design_v1_7.md`](../Hero_System_Design_/Hero_System_Design_v1_7.md)  
> - [`Hero_System_DevPlan_v1_4.md`](../Hero_System_Design_/Hero_System_DevPlan_v1_4.md)  
> **เอกสารอาคาร/ร้าน:** [`Building_Catalog_Data_Spec_v1_0.md`](Building_Catalog_Data_Spec_v1_0.md)

---

## สรุปการตัดสินใจ (sync กับมิ้ว)

| หัวข้อ | กฎ |
|--------|-----|
| **Hero EXP** | ฆ่ามอนสเตอร์เท่านั้น · Lv.1–20 · ต่อตัวฮีโร่ |
| **Farming / Fishing EXP** | **Skill แยก** — ไม่ใช่ Merchant EXP · ไม่ใช่ Hero EXP |
| **Merchant Level** | เลเวลพ่อค้า · ปลดล็อกอาคาร (ระบบแยก) · Lv.1–10 |
| **ปลดล็อก AM** | **Dual Gate:** `Merchant Level ≥ unlockLevel` **และ** `Active Hero Level ≥ heroUnlockLevel` |
| **UI Polish** | หลัง Hero DevPlan S1–S9 (+ HS12) และ Merchant MP จบ |

---

## ลำดางาน (ทำทีละระบบ)

```
[0] Phase 4 Utilities   §U1–§U7      ✅ OFFICIAL CLOSE (2026-05-22) — ก่อน Hero · `PHASE4_Integration_Checkpoints_FINAL.md`
[1] Hero System          HS1 → HS13   ✅ OFFICIAL CLOSE (2026-05-24)
[2] Merchant Progression MP1 → MP5    ✅ OFFICIAL CLOSE (2026-05-24) — `Merchant_Progression_Integration_Checkpoints.md`
[3] Building data P2     buff JSON    ✅ OFFICIAL CLOSE (2026-05-20) — `Building_P2_Integration_Checkpoints.md`
[4] UI Polish + OB + Dialog  P1-A✅·P1-B✅·P1-C✅→NC→P2–P6  🔄 — `UI_Polish_Onboarding_Dialog_Design_v3_2/`
```

> **[0][1][2][3] จบแล้ว** — **[4] P1-A/B/C ✅** (2026-05-26) → **NC** → **P2…P6**  
> Checkpoint: `UI_Polish_Integration_Checkpoints.md` · EM **771** · PM **44**

---

## สิ่งที่ยกเลิกจากแผนเก่า (อย่าทำซ้ำ)

| แผนเก่า (เราเคยเขียน) | แทนที่ด้วย |
|----------------------|-----------|
| `MerchantExpDungeonKillBridge` | `HeroExpDungeonKillBridge` (HS8) |
| `MerchantExpFarmActionBridge` | `FarmingSkillExpBridge` + `FishingSkillExpBridge` (HS8b) |
| Merchant EXP จากฟาร์ม | **ลบออกจาก Merchant** |
| ปลดล็อก AM เฉพาะ Merchant Lv. | **Dual Gate** + `heroUnlockLevel` ใน BuildingDB (HS12) |
| รอ Hero design | **เริ่ม Hero DevPlan ได้** |

---

## ไฟล์เอกสาร — ใช้ไฟล์ไหน

| ใช้ | ไม่ใช้เป็นแหล่งหลัก |
|-----|---------------------|
| `Hero_System_Design_v1_7.md` | archive v2.2 สำหรับ EXP ฟาร์ม → Hero |
| `Hero_System_DevPlan_v1_4.md` | |
| `Merchant_Progression_Design_v1_1.md` | `Merchant_Progression_Design_v1_0.md` (ยกเลิก) |
| `Merchant_Progression_DevPlan_v1_1.md` | `Merchant_Progression_DevPlan_v1_0.md` (redirect) |
| `Building_Catalog_Data_Spec_v1_0.md` (v1.2) | |
| **[4] UI:** `UI_Polish_Onboarding_Dialog_Design_v3_2/` — Design v3.2 · `UI_Polish_Implementation_Plan_v1_0.md` · `UI_Polish_Integration_Checkpoints.md` · `Implementation_Plan_v1_0_Repo_Map.md` | `UI_Polish_and_Onboarding_Design_v1_1.md` (archive) |
| `WORK_Master_Order_After_Hero_v1_0.md` (ไฟล์นี้) | `PAUSED_Work_Resume_After_Hero_System.md` |

---

## P1 BuildingDB — สถานะ

| รายการ | สถานะ |
|--------|--------|
| AM007–010 ใน JSON | ✅ ลงแล้ว |
| `unlockLevel` Merchant | ✅ MP5 + §HS12 Dual Gate |
| `heroUnlockLevel` | ✅ §HS12 — ตารางใน Building_Catalog § Dual Gate |
| P1 เทสร้าน+ราคา | มิ้วทำได้ (ข้าม § B จน Dual Gate พร้อม) |

---

## เช็คลิสต์ก่อนเริ่มโค้ด Hero (HS1)

- [ ] อ่าน `Hero_System_Design_v1_7.md` + DevPlan v1.4 ครบ
- [ ] Sign-off ตารางท้าย Design (มิ้ว)
- [ ] ยืนยัน **MP5 จบ** หมายถึง Merchant Level ทำงาน — หรือทำ Hero ก่อนแล้ว Merchant ตาม DevPlan Hero (หลัง MP5) — **ลำดับใน Hero DevPlan: Merchant MP ก่อน Hero HS** ตามมิ้ว

> ⚠️ **ลำดับใน Hero DevPlan มิ้ว:** `เริ่มหลัง Merchant Progression MP5 จบ` — ทีมต้องทำ **Merchant MP ก่อน Hero code** หรือขอมิ้วยกเลิก dependency

---

## คำถามเปิด (ถ้ามิ้วอยากสลับลำดับ)

Hero DevPlan บรรทัดแรก: *เริ่มหลัง MP5 จบ*  
ทางเลือก:

| ทาง | ลำดับ |
|-----|--------|
| A (ตามมิ้ว) | Merchant MP ก่อน → Hero HS |
| B (ที่คุยก่อนหน้า) | Hero HS ก่อน → Merchant MP ทีหลัง |

> แนะนำถามมิ้ว 1 ข้อ — ถ้า B ให้แก้บรรทัดแรก Hero DevPlan (มิ้วไฟล์) หรือบันทึก exception ในไฟล์นี้

---

*แทนที่ `PAUSED_Work_Resume_After_Hero_System.md` (2026-05-20)*
