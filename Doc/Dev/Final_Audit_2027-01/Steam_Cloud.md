# ความพร้อมสำหรับ Steam Cloud และการสำรองข้อมูล

1 มกราคม 2027 · ตรวจจากโค้ดจริง คู่มือ Unity 6000.3 และคู่มือ Steamworks · **ยังไม่ได้เพิ่ม Steam SDK และยังไม่ได้แก้ค่าใน Steamworks**

## สรุป

**ยังไม่พร้อม** เกมเก็บทุกอย่างใน PlayerPrefs ไม่มีไฟล์เซฟเลย Steam Auto-Cloud ทำงานกับไฟล์ในโฟลเดอร์ จึงยังไม่มีอะไรให้ซิงก์ ต้องมีไฟล์เซฟก่อน ซึ่งต้องแตะ `SaveSystem.cs` ที่ล็อกไว้ เจ้าของเคยตัดสินให้เลื่อนเรื่องไฟล์สำรองไปทำตอนใกล้วางขาย

## เซฟอยู่ที่ไหน

| ที่ | ตำแหน่ง | มีอะไร |
|---|---|---|
| Windows ตัวเกมจริง | Registry `HKEY_CURRENT_USER\Software\MilkyzStudio\FantasyMerchant` | ทุกอย่าง |
| macOS ตัวเกมจริง | `~/Library/Preferences/com.milkyzstudio.fantasymerchant.plist` | ทุกอย่าง |
| Windows ใน Unity Editor | Registry `HKEY_CURRENT_USER\Software\Unity\UnityEditor\MilkyzStudio\FantasyMerchant` | เซฟที่เจ้าของใช้เทส |
| macOS ใน Unity Editor | `~/Library/Preferences/com.MilkyzStudio.FantasyMerchant.plist` | เซฟที่ใช้เทส |
| `persistentDataPath` | ไม่มีโค้ดใช้ | ว่าง |
| ไฟล์ข้างตัวเกม | `NcDiagnostic.txt` เขียนเฉพาะใน Editor | ไม่ใช่เซฟ |

## อะไรต้องไปกับผู้เล่น อะไรอยู่กับเครื่อง

| กลุ่ม | ชื่อในเครื่อง | ควรซิงก์ |
|---|---|---|
| เซฟหลัก | `FantasyMerchant.SaveFile` | ใช่ |
| สำเนาเซฟหลัก | `FantasyMerchant.SaveFile.OldSlot`, `.ActiveSlot` | ใช่ ไปพร้อมเซฟหลัก |
| ข้อมูลข้างเซฟและสำเนาของมัน | ตาม [แผนที่ข้อมูล](Save_Audit.md) และ `FantasyMerchant.SaveFile.Profile.v1` | ใช่ ไปพร้อมเซฟหลักเท่านั้น |
| งานค้างของเกมใหม่ | `FantasyMerchant.PendingNewProfile.v1` | ใช่ ไปพร้อมเซฟหลัก |
| ภาษา | `FantasyMerchant_Language_v1` | ไม่จำเป็น |
| เสียง แผนที่เล็ก ระยะกล้อง ปุ่มลัด | `FantasyMerchant_Sound_v1`, `FantasyMerchant_MiniMap_v1`, `FantasyMerchant_CameraZoom_v1`, `FantasyMerchant.Shortcuts.v1` | ไม่ เป็นของเครื่อง |
| ไบต์ที่เสียและเก็บไว้ | ลงท้ายด้วย `.Unreadable` | ไม่ |

## ความเสี่ยงวันนี้

| เรื่อง | เกิดอะไรขึ้น |
|---|---|
| ถอนเกมแล้วลงใหม่เครื่องเดิม | เซฟยังอยู่ เพราะ Registry และ plist ไม่ถูกลบตามตัวเกม |
| ล้าง Windows หรือย้ายเครื่อง | เซฟหายทั้งหมด ผู้เล่นหาไฟล์มาสำรองเองไม่ได้ |
| ย้าย Windows ไป Mac | ไม่มีทางย้ายเอง ตัวข้อมูลเองเป็นข้อความ JSON ชุดเดียวกัน อ่านได้ทั้งสองระบบ |
| เซฟหลักกับสำเนาอยู่ที่เดียวกัน | Registry หรือ plist เสียทั้งก้อน สำเนาก็หายไปด้วย |
| ซิงก์คนละรุ่น | เซฟมีเลขรุ่น แต่เกมรุ่นเก่าไม่ได้ปฏิเสธเซฟที่มาจากรุ่นใหม่กว่า ของที่รุ่นเก่าไม่รู้จักอาจหายตอนเซฟทับ |

## สิ่งที่ต้องทำถ้าจะเปิด Steam Cloud

1. เขียนเซฟหลัก ข้อมูลข้างเซฟ และตราประทับ ลงไฟล์เดียวใน `persistentDataPath` โดยเขียนไฟล์ชั่วคราวก่อนแล้วค่อยสลับชื่อ และเก็บไฟล์ก่อนหน้าไว้หนึ่งไฟล์
2. เปิดเกมครั้งแรกหลังอัปเดต คัดจาก PlayerPrefs ไปเป็นไฟล์ และเก็บของเดิมไว้ทางถอย
3. ปฏิเสธเซฟที่มาจากรุ่นใหม่กว่า พร้อมบอกผู้เล่นให้อัปเดตเกม
4. ตั้ง Auto-Cloud หนึ่งรากใน Steamworks แล้วแมปเป็นคนละโฟลเดอร์บน Windows กับ Mac
5. ทดสอบสองเครื่องสลับกัน ออฟไลน์แล้วกลับมาออนไลน์ และไฟล์ชนกัน

ขั้นที่ 1–3 แตะ `SaveSystem.cs` ที่ล็อกไว้ และเป็นของใหม่ ส่วนขั้นที่ 4–5 ต้องใช้บัญชี Steamworks ของเจ้าของ

แผน §11.5 เขียนว่า "ห้าม cloud save" ถ้าจะเปิดต้องให้เจ้าของเปลี่ยนการตัดสินใจข้อนี้ด้วย

**สถานะ** 🔒 รอเจ้าของอนุมัติ

แหล่งอ้างอิง [Unity PlayerPrefs](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/PlayerPrefs.html) · [Steam Cloud](https://partner.steamgames.com/doc/features/cloud)
