# Unity Quickstart For Mew

คู่มือนี้ทำไว้ให้เริ่มใช้ Unity กับโปรเจกต์นี้ได้ทันที โดยไม่ต้องมีพื้นฐานมาก่อน

## เป้าหมาย

- เปิดโปรเจกต์ได้
- เข้า `Main.unity` ได้
- กดรันเกมได้
- เช็กระบบหลักว่าไม่พัง

---

## 1) เปิดโปรเจกต์ครั้งแรก

1. เปิด `Unity Hub`
2. กด `Open`
3. เลือกโฟลเดอร์โปรเจกต์: `C:\FantasyMerchant`
4. รอ Unity โหลดและ compile ให้เสร็จ (ครั้งแรกอาจใช้เวลา)

ถ้าเสร็จแล้วจะเห็นหน้าต่างหลักของ Unity

---

## 2) เปิดฉากหลักให้ถูก

1. ดูแถบ `Project` ด้านล่าง
2. เข้าโฟลเดอร์ `Assets/Scenes`
3. ดับเบิลคลิก `Main.unity`

> ถ้าตอนบนของ Unity แสดงชื่อ scene เป็น `Main` แปลว่าถูกต้อง

---

## 3) สร้าง object ระบบให้อัตโนมัติ (สำคัญ)

จากเมนูบนสุด:

1. `Tools/FantasyMerchant/Setup/Rebuild Main Scene Objects`
2. รอจน Console ไม่มี error แดง

ขั้นตอนนี้จะช่วย bind ระบบอัตโนมัติให้ครบ เช่น bootstrap, hero panel, buttons

---

## 4) ตรวจ wiring อัตโนมัติ

จากเมนูบนสุด:

1. `Tools/FantasyMerchant/Validate/Validate Main Bootstrap References`

คาดหวังผล: ขึ้นข้อความ PASS ใน Console

---

## 5) ทดลองรันเกม

1. กดปุ่ม `Play` (ปุ่มสามเหลี่ยมด้านบนกลาง)
2. ดู UI hero panel ทางขวาบน
3. ลองกรอก:
   - Hero ID: `HERO_FALLBACK`
   - Heart ID: `HEART_T1`
4. กดปุ่ม specialization (เช่น `Use Heart: Trader`)

คาดหวังผล:
- ไม่มี error สีแดงใน Console
- ปุ่มจะ disabled ถ้าใส่ ID ผิด format
- status text เปลี่ยนตามการกระทำ

---

## 6) เช็กแบบ 5 นาที ก่อนส่งงาน/ปล่อย build

ใช้ไฟล์นี้:

- `Doc/Dev/Unity_PlayMode_Smoke_5min.md`

ทำครบทุกข้อแล้วไม่มี error = พร้อมขั้นต่อไป

---

## หน้าต่างที่ต้องรู้ (พอใช้งานได้เลย)

- `Hierarchy` = รายชื่อ object ใน scene
- `Inspector` = รายละเอียด object ที่เลือก
- `Project` = ไฟล์ทั้งหมดของโปรเจกต์
- `Console` = error/warning/log

ถ้าเกิดปัญหา ให้เปิด `Console` ก่อนเสมอ

---

## ถ้าเจอปัญหา ให้ส่งข้อมูลนี้มา

1. ข้อความ error สีแดงใน Console (copy ทั้งบรรทัด)
2. ทำขั้นตอนไหนอยู่ตอนเกิด error
3. แคปหน้าจอ 1 รูป

แล้วจะแก้ให้ทีละขั้นจนรันผ่าน
