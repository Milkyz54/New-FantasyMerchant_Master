# Unity Ready Checklist

## 1. Bootstrap Scene
- วาง `GameBootstrapper` ใน scene เริ่มต้นเพียง 1 ตัว
- อย่าวาง singleton ซ้ำเอง เช่น `Inventory`, `GameTimeManager`, `DynamicMarket`, `SaveManager`
- `LoginManager` จะถูก bootstrap อัตโนมัติ ไม่ต้องวางแยกเอง
- กด Play แล้วเช็ก Console ต้องเห็น `[GameBootstrapper] ✅ ระบบทั้งหมดพร้อม!`

## 2. Data / CSV
- ถ้าใช้ Unity Resources ให้วาง CSV ใน `Assets/Resources/Data/`
- ถ้ายังไม่ย้ายเข้า `Assets` ระบบ fallback จากโฟลเดอร์ `Data/` root ได้
- เปิด Play แล้วต้องไม่มี error ประเภท `[CSVLoader] ไม่พบ ...`

## 3. Core Runtime
- Login:
  - ถ้ายังไม่มี profile ระบบต้องสร้าง local profile เริ่มต้นให้อัตโนมัติ
  - save file ต้องแยกตาม profile เช่น `gamesave_player.json`
- New Game:
  - มี starter heroes
  - มี default buildings
  - มี default farm plots
  - มี default gathering nodes
  - มี starter warehouse items รวม `UT001`
- Load Game:
  - เข้า profile เดิมอัตโนมัติ
  - เวลาในเกมไม่รีเซ็ตกลับ `startTimeOfDay`
  - weather ไม่ถูกสุ่มใหม่ทับค่าจากเซฟ
  - active events, market context, warning state กลับมาครบ

## 4. UI Inspector Bindings
- `EconomyDashboardUI`
  - bind `totalInText`, `totalOutText`, `netProfitText`, `avgIncomeText`
  - bind `passiveIncomeSlice`, `marketSlice`, `dungeonSlice`
  - bind `seasonText`, `weatherText`, `environmentText`, `activeEventText`, `strategyHintText`
  - ถ้าใช้ bar chart ให้จำนวน `pnlBars` และ `pnlLabels` เท่ากัน
- `PriceTickerUI`
  - bind `tickerText`
  - แนะนำให้ bind `marketContextText`
  - ถ้าไม่ใช้ `includeAllMarketItems` ให้ใส่ `trackedResourceIDs`
- `WarningUIController`
  - bind `alertPrefab`
  - bind `alertContainer`
  - prefab ควรมี `TextMeshProUGUI` และ `Image`
- `NotificationUIController`
  - bind `notificationPrefab`
  - bind `notificationContainer`
- `BuildingHealthBar`
  - bind `trackedBuilding`
  - bind อย่างน้อยหนึ่งใน `healthSlider`, `fillImage`, `durabilityText`

## 5. Priority Playtest
### Priority 1: Must Pass Before Anything Else
- Boot:
  - กด Play แล้วไม่มี compile error
  - ต้องเห็น `[GameBootstrapper] ✅ ระบบทั้งหมดพร้อม!`
- CSV:
  - ต้องไม่มี `[CSVLoader] ไม่พบ ...`
  - ถ้ามี warning แบบ `[CSVLoader][file:row]` ให้เปิดไฟล์นั้นแก้ก่อนทดสอบต่อ
- New Game:
  - มี local profile
  - มี starter heroes / buildings / plots / nodes / items
- Save/Load:
  - save แล้ว load กลับได้
  - เวลา, weather, active events, heroes, inventory ต้องตรง

### Priority 2: High Risk Runtime Flows
- Economy:
  - ผ่าน 1 วันในเกมแล้ว `passive income`, `upkeep`, `ledger` ต้องอัปเดต
  - ถ้าทองไม่พอจ่าย `upkeep` ต้องเกิด warning ค้างค่าบำรุงเมือง
  - วันถัดไปต้องเห็นผลของหนี้ค้าง: รายได้ลด, อาคารสึกเร็วขึ้น, ป้องกันเมืองอ่อนลง
  - save/load แล้ว `upkeep debt` และจำนวนวันที่ค้างต้องไม่หาย
- Invasion:
  - trigger `10:00 / 15:00 / 20:00`
  - ถ้าไม่มี defender ที่มีชีวิต ระบบต้องไม่ `NullReference`
  - ชนะแล้วต้องได้หัวใจบอส `BH001/BH002/BH003`
- Hero Grade Roll:
  - ใช้หัวใจบอส recruit/re-roll แล้วเกรดต้องเปลี่ยนจริง
  - save/load แล้ว grade ต้องไม่หาย

### Priority 3: Content Systems
- Farm:
  - ปลูก -> รดน้ำ `UT001` -> เช็กเวลาที่เหลือ -> เก็บเกี่ยว -> ของเข้าคลัง
- Craft:
  - คราฟ `UT001/UT002/UT003`
  - คราฟ `EQ001/EQ002/EQ003`
- Equipment:
  - equip -> stat เปลี่ยน -> ลงดัน -> durability ลด -> upgrade -> save/load

## 6. Console Watchlist
- ถ้าเจอ `...ยังไม่ได้ assign`:
  - ไป bind field ใน Inspector ตามชื่อที่ Console บอก
- ถ้าเจอ `WarningSystem ไม่พร้อม` หรือ `NotificationSystem ไม่พร้อม`:
  - เช็กว่า scene เริ่มต้นใช้ `GameBootstrapper`
- ถ้าเจอ `CSVLoader ไม่พบ ...`:
  - เช็ก path ของ CSV
- ถ้า dashboard/ticker ไม่ขึ้น:
  - เช็ก TMP references
  - เช็กว่า `EconomicLedger` และ `DynamicMarket` ถูก bootstrap แล้ว

## 7. Recommended First Run Order
1. กด Play ใน Bootstrap Scene
2. เปิด Console แล้วล้าง log
3. ทดสอบ New Game 1 รอบ
4. ทดสอบ Save/Load 1 รอบ
5. ทดสอบ Day End
6. ทดสอบ Invasion + Boss Heart + Hero Grade Roll
7. ทดสอบ Farm + Craft + Equip
8. จด error/warning ที่เหลือแล้วเก็บทีละรายการ

## 8. Steam-Ready Build Gate (Windows + macOS)
- ตั้งค่า `Project Settings > Player` ให้ไม่ใช้ค่า template:
  - `Company Name` ต้องไม่ใช่ `DefaultCompany`
  - `Application Identifier` ต้องไม่ใช่ `com.DefaultCompany.2D-URP`
- ตรวจ build gate ใน Unity menu:
  - `FantasyMerchant/Build/Validate Build Gate`
- สร้าง build ผ่านเมนู:
  - `FantasyMerchant/Build/Windows (Steam Ready)`
  - `FantasyMerchant/Build/macOS (Steam Ready)`
- หลัง build ให้รัน smoke test:
  - เข้าหน้า Main Menu
  - New Game/Continue ได้
  - Save/Load ได้
  - Day progression และ dungeon/farm/crafting action ทำงาน

## 9. Asset Store Ready Gate (No Code Restructure Needed)
- รัน `FantasyMerchant/Project Setup/Prepare Project For Asset Store` อย่างน้อยหนึ่งครั้ง
- รัน `FantasyMerchant/Project Setup/Auto Organize Incoming Asset Store Pack` หลัง import แต่ละแพ็ก
- ตรวจว่ามีไฟล์ `Assets/Resources/Config/GamePresentationProfile.asset`
- เปิดไฟล์ profile และใช้ Asset Mapping Wizard ใน Inspector เพื่อตั้ง mapping ด้วย dropdown
- ถ้ายังไม่ลง art pack ครบ ให้รันต่อได้ใน placeholder mode
- ก่อนเดโม/เทสต์ ให้กด `FantasyMerchant/Project Setup/Validate Ready To Play`
