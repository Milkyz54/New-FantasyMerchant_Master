# เอกสารโปรเจกต์ — เริ่มที่นี่

โฟลเดอร์นี้มีเอกสารกว่า **150 ไฟล์** ส่วนใหญ่เป็น**บันทึกประวัติ** ไม่ใช่สถานะปัจจุบัน
หน้านี้บอกว่าควรอ่านไฟล์ไหน และเมื่อเอกสารขัดกันให้เชื่อไฟล์ไหน

---

## อ่านไฟล์เดียวก่อน

### 📍 [`Dev/Project_Systems_Status.md`](Dev/Project_Systems_Status.md)

**แหล่งอ้างอิงเดียวว่าโปรเจกต์มีระบบอะไร สถานะเป็นยังไง เหลืออะไร และอะไรเชื่อมกับอะไร**

ถ้าจะอ่านแค่ไฟล์เดียว อ่านไฟล์นี้

---

## ลำดับความน่าเชื่อถือ — เมื่อเอกสารขัดกัน

| ลำดับ | แหล่ง | หมายเหตุ |
|---|---|---|
| **1** | **โค้ดจริง + เทสที่ผ่าน** | ความจริงสูงสุดเสมอ · ถ้าเอกสารขัดกับโค้ด **เอกสารผิด** |
| **2** | คำตัดสินของ owner ในรอบล่าสุด | บันทึกไว้ใน `Project_Systems_Status.md` และไฟล์เช็กพอยต์ |
| **3** | [`Dev/Project_Systems_Status.md`](Dev/Project_Systems_Status.md) | สถานะปัจจุบัน |
| **4** | ไฟล์เช็กพอยต์ (ดูข้างล่าง) | เหตุผลและหลักฐานของแต่ละงาน |
| **5** | Master Plan | **เป็นเป้า ไม่ใช่สถานะ** — ดูคำเตือนข้างล่าง |
| **6** | ทุกอย่างที่เหลือ | ประวัติ |

---

## ⚠️ Master Plan คือ "แผน" ไม่ใช่ "สถานะ"

[`Dev/Fantasy_Merchant_Master_Plan_V9_rev76.md`](Dev/Fantasy_Merchant_Master_Plan_V9_rev76.md)

เป็นเอกสารออกแบบ ตัวเลขในนั้นคือ**เป้าหมาย** บางหัวข้อยังไม่ได้ทำ และ**บางหัวข้อ owner ตัดสินใจไม่ทำแล้ว**

| หัวข้อที่ยกเลิก | |
|---|---|
| **§8.5 Hero City Defense** | ดีไซน์ multi-hero ที่เลิกไปแล้ว — เกมเล่นฮีโร่ทีละตัว ดู **C11** |
| ขยายดันเจี้ยนเป็น 20 ชั้น | owner เอาแค่ 10 ชั้น |
| §4.1 drop bonus | |
| yield แอปเปิ้ล 1→2 | ของจริงคือเก็บทีละลูก owner ยืนยันแล้ว |

> **เคสจริง (2026-12-04):** มีคนอ่าน §8.5 แล้วเขียนโค้ดไปทั้งชุด ก่อนจะรู้ว่า owner ยกเลิกดีไซน์นั้นไปแล้ว
> ตอนนี้ทุกหัวข้อที่ยกเลิก**มีป้ายกำกับที่ตัวมันเอง**แล้ว — แต่ให้เช็กที่ `Project_Systems_Status.md` ก่อนลงมือทุกครั้ง

---

## เอกสารเช็กพอยต์ — เหตุผลและหลักฐานของแต่ละงาน

| ไฟล์ | เนื้อหา |
|---|---|
| [`Documentation/World_Navigation_Collision_Integration_Checkpoints.md`](Documentation/World_Navigation_Collision_Integration_Checkpoints.md) | ✅ **ล่าสุด** — ทุกงานที่ปิดในรอบนี้ พร้อมหลักฐานและสิ่งที่ตัดสินใจไม่ทำ |
| [`Dev/V9_Targeted_Fixes_Report.md`](Dev/V9_Targeted_Fixes_Report.md) | ✅ **ล่าสุด** — บอร์ดงาน batch A–J |
| `Dev/CoreLoop_C_Economy_Integration_Checkpoints.md` | ✅ ล่าสุด — เศรษฐกิจ |

## คู่มือใช้งาน

| ไฟล์ | |
|---|---|
| [`Dev/Unity_Quickstart_For_Mew_Illustrated.md`](Dev/Unity_Quickstart_For_Mew_Illustrated.md) | เปิดโปรเจกต์ครั้งแรก |
| [`Dev/Unity_PlayMode_Smoke_5min.md`](Dev/Unity_PlayMode_Smoke_5min.md) | เทสมือ 5 นาที |
| [`Dev/Asset_Import_SOP.md`](Dev/Asset_Import_SOP.md) | ตอนซื้อ art มาใส่ (ภาคผนวก A = ขนาด/PPU/pivot) |
| [`Dev/Release_Readiness_Checklist.md`](Dev/Release_Readiness_Checklist.md) | เกณฑ์ก่อนปล่อยเกม |

---

## 🗄️ เอกสารประวัติ — อ่านได้ แต่อย่ายึดเป็นสถานะ

ที่เหลือใน `Dev/` · `Documentation/` · `Design/` ส่วนใหญ่เป็นบันทึกของรอบงานที่จบไปแล้ว
(`Integration_Checkpoints.md` · `FarmEnhancement/*` · `UI_Polish*` · `Project_Handoff_Report_2026-09-13.md` ฯลฯ)

**ไม่ลบทิ้ง** เพราะเก็บ*เหตุผล*ว่าทำไมถึงตัดสินใจแบบนั้น ซึ่งโค้ดไม่ได้บอก —
แต่ถ้าขัดกับ `Project_Systems_Status.md` เมื่อไหร่ **ยึดไฟล์นั้น**
