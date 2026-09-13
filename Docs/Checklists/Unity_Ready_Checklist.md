# Unity Ready Checklist

## 1. Bootstrap Scene
- วาง `GameBootstrapper` ใน scene เริ่มต้นเพียง 1 ตัว
- scene เริ่มต้นต้องเป็น `Assets/Scenes/Main.unity`
- กด `Tools/FantasyMerchant/Setup/Rebuild Main Scene Objects` ก่อนทดสอบทุกครั้งหลังเปลี่ยนโครง
- กด Play แล้วต้องไม่มี `NullReferenceException` จาก bootstrap

## 2. Data / CSV
- CSV runtime ต้องอยู่ใน `Assets/Resources/Data/` เท่านั้น
- ไฟล์ขั้นต่ำที่ต้องมี:
  - `StaminaCost.csv`
  - `BossEventTable.csv`
  - `BossHeartDropTable.csv`
  - `PriceVolatility.csv`
- เปิด Play แล้วต้องไม่มี error โหลด CSV จากระบบใหม่ (`StaminaCostTable`, `BossRaidManager`, `BossHeartTableLoader`, `PriceVolatilitySystem`)

## 3. Core Runtime
- `GameBootstrapper` ต้อง initialize ระบบหลักได้แม้ Inspector bind ไม่ครบ (runtime fallback)
- `TimeSystem` ต้องขยับชั่วโมงได้ และ trigger raid hour events ได้
- `MapZoneManager` ต้องเปลี่ยนโซนและ fire event เข้า/ออกโซน
- `DungeonGate` ต้องเข้า `Dungeon.unity` ได้เมื่ออยู่ใน `DungeonEntrance`

## 4. UI Inspector Bindings
- `UIManager`
  - ต้องมี object เดียวใน scene และ `DontDestroyOnLoad`
  - `ShowPanel/HidePanel/TogglePanel` ทำงานกับ panel ที่ register ไว้
- `GameHUD`
  - bind `ledger`, `fatigue`, `time` แล้วค่าแสดงผลต้องอัปเดตแบบ realtime
- `RaidAlertUI`
  - ต้องแสดง warning และ victory ได้เมื่อ raid lifecycle เปลี่ยน state

## 5. Priority Playtest
### Priority 1: Must Pass Before Anything Else
- Boot:
  - กด Play แล้วไม่มี compile error
  - `Tools/FantasyMerchant/Validate/Validate Main Bootstrap References` ต้อง PASS
- CSV:
  - ระบบที่ใช้ CSV ต้องไม่ throw exception ตอน initialize
- Scene:
  - `Main.unity` และ `Dungeon.unity` ต้องอยู่ใน Build Settings และ enabled

### Priority 2: High Risk Runtime Flows
- Economy:
  - `LedgerSystem`, `MarketSystem`, `PriceVolatilitySystem`, `ItemSinkSystem` ทำงานร่วมกัน
- Boss Raid:
  - trigger จาก `BossEventTable.csv` เท่านั้น
  - warning -> active -> cleared/fail ไม่พังแม้ prefab ยังไม่ bind
- Boss Heart:
  - drop จาก table + calculator + pity flow
  - unlock building ด้วย heart ผ่าน `CityBuildingSystem`

### Priority 3: Content Systems
- Farm:
  - ปลูก -> รดน้ำ -> AdvanceDay -> Ready -> เก็บเกี่ยว -> เข้า Inventory
- Dungeon:
  - โจมตีศัตรูได้
  - ศัตรูหมดแล้ว reward แล้วกลับ `Main`

## 6. Console Watchlist
- ถ้าเจอ `...ยังไม่ได้ assign`:
  - รัน `Rebuild Main Scene Objects` และ `Validate Main Bootstrap References` ซ้ำ
- ถ้าเจอ raid ไม่ spawn:
  - เช็ก `BossEventTable.csv` format และเวลาใน `TimeSystem`
- ถ้า UI ไม่ขึ้น:
  - เช็ก panel list ใน `UIManager`

## 7. Recommended First Run Order
1. เปิด `Main.unity`
2. เปิด Console แล้วล้าง log
3. กด `Setup All (Recommended)`
4. กด `Rebuild Main Scene Objects`
5. กด `Validate Main Bootstrap References`
6. ทดสอบ Farm + Dungeon + Raid + Boss Heart + Economy
8. จด error/warning ที่เหลือแล้วเก็บทีละรายการ

## 8. Steam-Ready Build Gate (Windows + macOS)
- ตั้งค่า `Project Settings > Player` ให้ไม่ใช้ค่า template:
  - `Company Name` ต้องไม่ใช่ `DefaultCompany`
  - `Application Identifier` ต้องไม่ใช่ `com.DefaultCompany.2D-URP`
- ตรวจ build gate ใน Unity menu:
  - `FantasyMerchant/Build/Validate Build Gate`
- **บน macOS:** ถ้าจะ build **Windows** ต้องติดตั้ง module **Windows Build Support** ใน Unity Hub (Installs → เวอร์ชัน Editor → Add modules) — ไม่งั้นจะขึ้น `build target was unsupported`
- สร้าง build ผ่านเมนู:
  - `FantasyMerchant/Build/Windows (Steam Ready)`
  - `FantasyMerchant/Build/macOS (Steam Ready)`
- Build settings ต้องมี `Main.unity` และ `Dungeon.unity` enabled
- **หมายเหตุ (pr-1):** สคริปต์ setup ใน `Assets/Scripts/Tools/Editor/` อยู่ใน assembly **`FantasyMerchant.Tools.Editor`** (Editor เท่านั้น) — อย่าใส่โค้ด `UnityEditor` ใต้ `FantasyMerchant.Runtime.asmdef` โดยตรง

## 9. Asset Store Ready Gate (No Code Restructure Needed)
- รัน `FantasyMerchant/Project Setup/Prepare Project For Asset Store` อย่างน้อยหนึ่งครั้ง
- รัน `FantasyMerchant/Project Setup/Auto Organize Incoming Asset Store Pack` หลัง import แต่ละแพ็ก
- ตรวจว่ามีไฟล์ `Assets/Resources/Config/GamePresentationProfile.asset`
- เปิดไฟล์ profile และใช้ Asset Mapping Wizard ใน Inspector เพื่อตั้ง mapping ด้วย dropdown
- ถ้ายังไม่ลง art pack ครบ ให้รันต่อได้ใน placeholder mode
- ก่อนเดโม/เทสต์ ให้กด `FantasyMerchant/Project Setup/Validate Ready To Play`
