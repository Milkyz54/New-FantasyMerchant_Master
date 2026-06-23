# 🗺️ ลำดับงานรวม (อิง Hero System มิ้ว v1.7)
### อัปเดต: 2026-05-30 (daily matrix · กันทำซ้ำ)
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
[4] UI Polish + OB + Dialog  P1-A✅·P1-B✅·P1-C✅→[NC⏸เลื่อนท้ายสุด]→P2–P6  🔄 — `UI_Polish_Onboarding_Dialog_Design_v3_2/`
[5a] FarmEquipment_Craft  Recipes v1.0  🔄 **บางส่วน** — Common tools + gather materials ใน ItemDB · Rare/Fishing/Deco/สูตร ยัง `[ ]` — `FarmEquipment_Craf/`
[5b] Farm Enhancement     Design v1.3   🔄 **29/05 WF-LOOP+FT-2 ✅** · **30/05 §A+B-7 ✅** — `FarmEnhancement/`
```

> **Daily matrix (กันสับสน):** `FarmEnhancement/FarmEnhancement_Daily_Progress_Matrix.md`

> **[0][1][2][3] จบแล้ว** — **[4] P1-A/B/C ✅** (2026-05-26)  
> Checkpoint: `UI_Polish_Integration_Checkpoints.md` · EM **835/835** · PM **44/44** (2026-05-30 · มิ้ว)
>
> **🆕 ตัดสินใจ 2026-05-29 (มิ้ว):**
> - **Phase NC (World Collision)** — โค้ดลงครบแล้ว แต่ **เลื่อน manual + sign-off ไปท้ายสุด**
> - **โฟกัส [5] Farm** — ลำดับ: [5a] data ก่อน (บางส่วนลงแล้ว) → [5b] ระบบ (กำลังทำ)
>   - [5a] checkpoints: `FarmEquipment_Craf/FarmEquipment_Craft_Integration_Checkpoints.md`
>   - [5b] checkpoints: `FarmEnhancement/FarmEnhancement_Integration_Checkpoints.md`
>   - **VERIFY ล่าสุด:** `FarmEnhancement/FarmWorldTile_WaterHarvest_C2_VERIFY_Checkpoint.md` ✅
>
> ### 🛑 ถัดไป (หลัง WF-LOOP ปิด 2026-05-29)
>
> | ลำดับ | งาน | สถานะ |
> |-------|-----|--------|
> | 1 | ~~FT-2 Gather nodes~~ | ✅ ปิดแล้ว (2026-05-29 · manual มิ้ว) |
> | 1b | ~~FT-VERIFY~~ | ✅ ปิดแล้ว (2026-05-29) |
> | 2 | ~~C-1 Active Planting~~ | ✅ ปิดแล้ว |
> | 3 | ~~C-2 Water/Harvest บน `WorldFarmTile`~~ | ✅ **ปิดแล้ว** (2026-05-29) |
> | 4 | ~~[5a] FarmEquipment_Craft — §FE-PF + §FE-1~~ | ✅ **ปิดแล้ว** (2026-05-30) |
> | 5 | ~~[5a] FarmEquipment_Craft — §FE-2 ปลา~~ | ✅ **ปิดแล้ว** (2026-05-30) |
> | 6 | ~~[5a] FarmEquipment_Craft — §FE-3 Farm Tools~~ | ✅ **ปิดแล้ว** (2026-05-30) |
> | 7 | ~~[5a] FarmEquipment_Craft — §FE-4 เบ็ดตกปลา~~ | ✅ **ปิดแล้ว** (2026-05-30) |
> | 8 | ~~[5a] FarmEquipment_Craft — §FE-5 Decoration~~ | ✅ **ปิดแล้ว** (2026-05-30) |
> | 9 | ~~[5a] FarmEquipment_Craft — §FE-6 สูตรคราฟ~~ | ✅ **ปิดแล้ว** (2026-05-30) |
> | 10 | ~~[5a] FarmEquipment_Craft — §FE-7 ปลา→อาหาร~~ | ✅ **ปิดแล้ว** (2026-05-30) |
> | 11 | ~~[5a] FarmEquipment_Craft — §FE-8 Deprecated TL001~~ | ✅ **ปิดแล้ว** (2026-05-30) |
> | 12 | ~~[5a] FarmEquipment_Craft — §FE-9 NPC Shop~~ | ✅ **ปิดแล้ว** (2026-05-30) |
> | 13 | ~~[5a] FarmEquipment_Craft — §REG~~ | ✅ **OFFICIAL CLOSE [5a]** (2026-05-30) |
> | 14 | ~~FarmEnhancement §FPF~~ | ✅ **ปิดแล้ว** (2026-05-30) |
> | 15 | **FarmEnhancement §A — A-1** | ✅ **ปิดแล้ว** (2026-05-30) |
> | 16 | **FarmEnhancement §A — A-2 Tool Slot** | ✅ **OFFICIAL CLOSE** (2026-05-30) |
> | 17 | **FarmEnhancement §A — A-5 Durability UI** | ✅ **OFFICIAL CLOSE** (2026-05-30) |
> | 18 | **FarmEnhancement §A — OFFICIAL CLOSE** | ✅ **ปิดแล้ว** (2026-05-30 · EM 882 · PM 44) |
> | 19 | **FarmEnhancement §B — Tool Actions audit** | ✅ **audit 2026-05-30** |
> | 20 | **FarmEnhancement §B — B-7 FarmPlot shop** | ✅ **OFFICIAL VERIFY** (2026-05-30) |
> | 21 | ~~FarmEnhancement §B — B-2/4/5 gather~~ | ✅ **partial OFFICIAL VERIFY** (2026-05-30 · มิ้ว) |
> | 22 | ~~FarmEnhancement §B — B-6 partial (till)~~ | ✅ **partial OFFICIAL VERIFY** (2026-05-30 · มิ้ว) |
> | 23 | ~~FarmEnhancement §B — B-8a~~ | ✅ **OFFICIAL CLOSE** (2026-05-30 · มิ้ว manual) |
> | 24 | ~~FarmEnhancement §B — B-8b~~ | ✅ **OFFICIAL CLOSE** (2026-05-30 · มิ้ว manual) |
> | 25 | ~~FarmEnhancement §B partial~~ | ✅ **PARTIAL OFFICIAL CLOSE** (2026-05-30 · อ้าง 29/05 manual) |
> | 26 | ~~FarmEnhancement §C-3a Feed Active~~ | ✅ **OFFICIAL CLOSE** (2026-05-30 · EM 917 · PM 44) |
> | 27 | ~~FarmEnhancement §C-3 UI~~ (Animals picker + shop scroll) | ✅ **OFFICIAL CLOSE** (2026-05-30 · มิ้ว manual) |
> | 28 | ~~FarmEnhancement §C-4~~ Affection | ✅ **OFFICIAL CLOSE** (2026-05-30 · EM 929 · PM 44) |
> | 29 | ~~FarmEnhancement §C-5~~ Affection → Production | ✅ **OFFICIAL CLOSE** (2026-05-30 · EM 936 · PM 44) |
> | 29b | ~~FarmEnhancement §C-5b~~ Save & Quit position (Barn + farm tile) | ✅ **OFFICIAL CLOSE** (2026-05-30) + **Re-verify** (2026-05-29 · EM 1000 · PM 44) |
> | 30 | ~~FarmEnhancement §D~~ Farm Decoration | ✅ **OFFICIAL CLOSE** (2026-05-31 · D-1–D-6) |
> | 31 | ~~FarmEnhancement §B-3~~ Shovel รื้อ decoration | ✅ **OFFICIAL CLOSE** (2026-05-31) |
> | 32 | ~~WorldFarmTile save/load~~ | ✅ **OFFICIAL CLOSE** (2026-05-31) |
> | 33 | ~~FarmEnhancement §REG~~ | ✅ **OFFICIAL CLOSE** (2026-05-29 · EM 1005 · PM 44 · มิ้ว manual) |
> | 34 | **[5b] Farm Enhancement รวม** | ✅ **OFFICIAL CLOSE** (2026-05-29) |
> | 6 | NC manual sign-off | ⏸ เลื่อนท้ายสุด |
> | 7 | **UI Polish P2 Onboarding** | ✅ slice 1 · 🔄 **P2-A-ENTRY** (Title + Hero create) |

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
