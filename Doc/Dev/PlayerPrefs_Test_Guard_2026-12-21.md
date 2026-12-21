# การป้องกันเซฟระหว่าง Unity Test Runner • 21 ธันวาคม 2026 (เวลาไทย)

สาขา `feature/v9-weather-synergy` ต่อจาก `1500bf4` เฉพาะ Unity Editor และเทส ไม่มีการเปลี่ยนคีย์เกม รูปแบบเซฟ หรือการย้ายข้อมูลในตัวเกม

## สิ่งที่แก้

- เดิม Mac อ่านรายชื่อคีย์ไม่ได้ จึงสำรองข้อมูลว่าง ตอนนี้ใช้ CoreFoundation ในโดเมน Unity Editor ส่วน Windows อ่านจาก Registry ของผู้ใช้และตัดส่วนท้ายแฮชของ Unity
- เก็บ string, int และ float แยกชนิด รวมถึงค่าว่าง ศูนย์ และ Unicode ยกเว้นชื่อที่ขึ้นต้นด้วย unity หรือ PT_ ตามเดิม
- เขียนไฟล์ชั่วคราว ตรวจโครงสร้างและโปรไฟล์ก่อนใช้ คืนคีย์ที่หายหรือถูกแก้ ลบคีย์ที่เทสเพิ่ม และอ่านกลับตรวจชนิดกับค่าก่อนลบสำเนา เมื่อเปิด Editor หลังรันค้าง ระบบจะลองคืนจากสำเนาที่ผ่านการตรวจ
- หากพบ `Library/PlayerSaveBeforeTests.json` รุ่นเก่าที่ไม่มีโปรไฟล์ ไฟล์เสีย หรือโปรไฟล์ต่างกัน ให้หยุดเทส ปิด Editor เก็บสำเนาไฟล์และข้อมูล PlayerPrefs ปัจจุบันแยกไว้ ตรวจว่าเป็นเซฟของเครื่องและโปรเจกต์นี้ก่อนย้ายไฟล์ค้างออกจาก Library อย่านำสำเนาว่างมาทับเซฟจริง ระบบไม่สามารถสร้างข้อมูลที่สูญหายก่อนหน้านี้ขึ้นใหม่

## การตรวจซ้ำ

ใช้ Unity 6000.3.12f1 บน macOS กับสำเนาโปรเจกต์แยก companyName เพื่อไม่ใช้ PlayerPrefs ของผู้เล่น

- EditMode ผ่าน 1,965/1,965 รวม PlayerPrefs 6 และ WeatherEconomy_ 100 กรณี เคส WhatTestsChangeAddOrDelete_IsPutBack ที่เคยล้มเหลวผ่านแล้ว
- PlayMode ผ่าน 70/70 รวมสองชุด 2,035 กรณี ไม่มีข้าม หลังปิด Unity เทียบข้อมูล QA ใน plist กับก่อน PlayMode ตรงทั้งชนิดและค่าครบ 3 คีย์ (ข้อความไทยพร้อม emoji, จำนวนเต็ม, ทศนิยม) ไม่มีไฟล์สำรองค้าง
- Windows ตรวจคอมไพล์โค้ดและเทสด้วย UNITY_EDITOR_WIN บน Mac ผ่าน มีคำเตือน CS1701 เรื่องเวอร์ชัน netstandard ของ Microsoft.Win32.Registry ยังไม่ได้รันบน Windows จริง

## ทำต่อบน Windows

ใช้สำเนาแยก companyName ตั้งค่า PlayerPrefs ตัวอย่างทั้งสามชนิดแล้ว Save ปิดและเปิด Editor รัน PlayerSaveKeptDuringTestsTests ทั้ง 6 กรณี ตามด้วย EditMode และ PlayMode ทั้งชุด เปิดใหม่ตรวจค่ากับชนิดเดิมและตรวจว่าไม่มีไฟล์สำรองค้าง ทดสอบปิดกลางคันเฉพาะสำเนาทดลองแล้วเปิดใหม่เพื่อตรวจการกู้คืนก่อนรับรองข้ามแพลตฟอร์ม งานบาลานซ์ใน [บันทึกส่งต่อ](Weather_Economy_Handoff_2026-12-21.md) ยังเปิดอยู่

## 21 ธันวาคม 2026 · 22:50 น. ไทย · รันจริงบน Windows (เครื่องบ้าน)

Windows 10 ภาษาไทย (ANSI code page 874) · Unity 6000.3.12f1 · สาขา `integration/home-mac-2026-12-21` · รันด้วย companyName QA ชั่วคราว แล้วคืนค่าเดิมก่อน commit

- `PreservesTypesUnicodeAndZero_AfterRepeatedRestore` ตกบน Windows: คืนได้ 2 จาก 3 คีย์ ทดลองเขียน `fm.probe.เงิน_🌿` แล้วอ่าน Registry พบว่า Unity เขียนชื่อคีย์เป็นไบต์ UTF-8 ผ่าน API แบบ ANSI ชื่อจึงกลายเป็น `fm.probe.เน€เธ..._h1559716972` และ `PlayerPrefs.HasKey` ไม่ตรงกับชื่อที่ Registry คืนมา คีย์ชื่อไทยจึงไม่ถูกสำรองและไม่ถูกคืน
- แก้ `Assets/Editor/PlayerSaveKeptDuringTests.cs` (เฉพาะ `UNITY_EDITOR_WIN`): แปลงชื่อกลับด้วย `WideCharToMultiByte(CP_ACP)` แล้วอ่านเป็น UTF-8 ใช้ชื่อนั้นเมื่อ `PlayerPrefs.HasKey` ยืนยัน ไม่เช่นนั้นใช้ชื่อเดิม
- หลังแก้ `PlayerSaveKeptDuringTestsTests` ผ่าน 6/6 และ EditMode ทั้งชุดผ่าน · เซฟจริงของ owner มี 27 คีย์ ชื่อภาษาอังกฤษทั้งหมด ตรวจก่อนและหลังทุกการรันตรงเดิม
- ยังไม่ได้ทดสอบปิด Editor กลางคันบน Windows ตามหัวข้อ "ทำต่อบน Windows"
