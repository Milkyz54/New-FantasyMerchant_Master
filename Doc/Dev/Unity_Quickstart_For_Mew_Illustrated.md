# Unity Quickstart For Mew (Illustrated)

ไฟล์นี้เป็นเวอร์ชันมีรูปของคู่มือเริ่มต้น Unity เพื่อหาเจอง่ายและทำตามได้ทีละขั้น

> ถ้าต้องการเพิ่มรูปเอง ให้เก็บรูปไว้ที่ `Doc/Dev/Images/` แล้วแทนที่ path รูปในไฟล์นี้ได้ทันที

---

## Step 1) เปิดโปรเจกต์จาก Unity Hub

1. เปิด `Unity Hub`
2. กด `Open`
3. เลือกโฟลเดอร์ `C:\FantasyMerchant`

![Step 1 Placeholder - Unity Hub Open Project](Images/unity_step1_open_project.png)

---

## Step 2) เปิดฉาก `Main.unity`

1. ที่แถบ `Project` เข้า `Assets/Scenes`
2. ดับเบิลคลิก `Main.unity`

![Step 2 Placeholder - Open Main Scene](Images/unity_step2_open_main_scene.png)

---

## Step 3) รัน setup และ validate

1. `Tools/FantasyMerchant/Setup/Rebuild Main Scene Objects`
2. `Tools/FantasyMerchant/Validate/Validate Main Bootstrap References`
3. กด `Play`

![Step 3 Placeholder - Setup Validate Play](Images/unity_step3_setup_validate_play.png)

---

## Step 4) ลอง Hero Panel

1. กรอก `Hero ID = HERO_FALLBACK`
2. กรอก `Heart ID = HEART_T1`
3. กดปุ่ม specialization ใดก็ได้

คาดหวังผล:

- ไม่มี error สีแดงใน Console
- ถ้า ID ผิด format ปุ่ม specialization จะ disabled อัตโนมัติ
- status text เปลี่ยนตาม action

---

## Step 5) Smoke Test 5 นาที

ทำต่อจากไฟล์นี้:

- `Doc/Dev/Unity_PlayMode_Smoke_5min.md`

---

## แนะนำการเก็บไฟล์รูป (เพื่อไม่หลงหา)

สร้างโฟลเดอร์:

- `Doc/Dev/Images/`

และใช้ชื่อไฟล์ตามนี้:

- `unity_step1_open_project.png`
- `unity_step2_open_main_scene.png`
- `unity_step3_setup_validate_play.png`

ด้วยโครงนี้ มิ้วสามารถแทนรูปได้เองทีหลังโดยไม่ต้องแก้เนื้อหาคู่มือ
