# Claude Code Prompt — รอบ 7 (ซิงก์นาฬิกา + ตัวเลขเงินกู้ที่ผู้เล่นเห็น)

อ่าน AGENTS.md, `Doc/Dev/Fantasy_Merchant_Master_Plan_V9_rev75.md` (§2, §10, §14.3, §27) และหัวข้อ "รอบ 6" ใน `Doc/Dev/V9_Targeted_Fixes_Report.md` ก่อนเริ่ม ทำต่อบน branch `feature/v9-targeted-fixes` (Draft PR #3) อัปเดตรายงานเพิ่มหัวข้อ "รอบ 7"

## กฎคงเดิม
- ห้ามลบระบบ / ห้ามอ้างว่ารันหรือ compile ผ่าน (ไม่มี Unity) / ห้ามประกาศ OFFICIAL CLOSE
- ห้ามแก้เทสต์เพื่อให้ผ่าน / ห้ามคืน `TemporarilyDisableNc = true`
- ห้ามเปลี่ยน Boss Heart, Zincrae, Ape, เศรษฐกิจ, combat หรือ Save schema ห้ามลบ `GameClock.Month/Year`
- ไฟล์ล็อก (ต้องอนุมัติ): GameBootstrapper, SaveSystem, CsvDataLibrary, LedgerSystem, InventorySystem, MarketSystem, HeroRosterSystem, HeroGradeExchangeSystem, CityFinanceSystem, MarriageSystem, ProposeInteraction, WeddingShopNpc, MarriageWeddingRingInventoryBridge
- ทุก commit ลงท้ายด้วย Co-Authored-By และ Claude-Session ตามที่ระบุ ตรวจ compile ด้วยการอ่านเอง และท้ายรายงานมีรายการ "เสี่ยง compile"

## เจ้าของอนุมัติแล้ว (Q24–Q27)

**Q27:** คง `secondsPerHour: 50` ใน `Main.unity:578` (ไม่ต้องทำอะไร)

**Q25:** ป้าย UI คงภาษาอังกฤษไปก่อน ไม่ต้องเพิ่ม font/สลับเป็นไทย (เจ้าของสร้าง TMP Font Asset ไทยเองใน Unity) ห้ามใส่ข้อความไทยใน UI จนกว่าจะมี font

### Q24 — ซิงก์ `GameClock` กับ `TimeSystem` (ไม่แตะไฟล์ล็อก)
- เป้าหมาย: ทั้งสองนาฬิกาเดิน 50 วินาทีจริงต่อ 1 ชั่วโมงเกม (วัน = 1,200 วินาที = 20 นาที)
- ตั้ง `GameClock.timeScale` จาก 60 เป็น **72** (60 นาทีเกม ÷ 50 วินาที × 60) แก้ที่ค่า default ใน `GameClock.cs` และยืนยันว่าไม่มี scene/prefab override (ค้น `timeScale:` ใน `.unity`/`.prefab`; ถ้ามี ให้แก้ทุกที่และรายงาน)
- ให้มีจุดเดียวที่บอกความสัมพันธ์ (เช่นค่าคงที่/เมธอดใน `GameClock` หรือกฎใหม่) ว่า `timeScale = 3600 / secondsPerHour` เพื่อไม่ให้เลขสองตัวหลุดกันอีก ห้ามแก้ `GameBootstrapper` เพิ่ม
- ก่อนแก้ ให้ grep ทุกจุดที่สมมติ 60 วิ/ชม. หรือ 24 นาที/วัน แล้วรายงาน: `FarmCropDetailMinutesRules` (นาทีจริงถึงเก็บเกี่ยว), `FarmLightController`, `NightMarketController`, `NightEventSystem`, `DayNightSystem`/`DayNightVisuals`, `Am007NightIncomeHourTickDedupRules`, `Am009FamilyVisitorDailyBridge`, `EditorPlayClockTestGrant`
- ถ้ามีเทสต์ที่ผูกกับ 60/1,440 วินาที **ห้ามแก้เทสต์** ให้รายงานชื่อเทสต์และเหตุผลรอเจ้าของ
- เพิ่มเทสต์ใหม่ (EditMode ใน `Assets/Tests/Editor/*`): `timeScale × secondsPerHour = 3600` และ 24 ชั่วโมงเกมของ `GameClock` ใช้ 1,200 วินาทีจริง

### Q26 — API อ่านแผนกู้ (เจ้าของอนุมัติแตะ `CityFinanceSystem` แบบ additive เท่านั้น)
> `OWNER_APPROVED_CITYFINANCE_READONLY_API: YES`

- ใน `CityFinanceSystem` เพิ่มเมธอดอ่านอย่างเดียว (เช่น `TryGetLoanPlanTerms(planId, out terms)`) ที่คืนเงินต้น ดอกเบี้ย ระยะ ค่าปรับ และจำนวนงวด/ยอดชำระรวมจากสูตรจริงของไฟล์นั้น **ห้ามเปลี่ยนสูตร ห้ามเปลี่ยนพฤติกรรมเดิม ห้ามแก้เมธอดที่มีอยู่** ระบุบรรทัดที่เพิ่มในรายงาน
- `LoanInfoDisplayRules` และ UI เงินกู้ใช้เมธอดใหม่แทน reflection และสูตรที่ลอกมา ลบ reflection ออก
- แก้บั๊ก `LoanSharkLoanPlanReadBridge.TryGetPrincipal` ที่ได้ 10,000 เสมอ (ค้นฟิลด์ด้วย `NonPublic` อย่างเดียวทั้งที่เป็น public) ให้อ่านค่าจากแผนจริง (800/3,000/6,000 ตาม `LoanPlans.csv`) ตรวจว่าไม่มีโค้ดอื่นพึ่งค่า 10,000 โดยบังเอิญ
- เทสต์ใหม่: ตัวเลขที่ UI แสดงตรงกับ `CityFinanceSystem` สำหรับ STARTER/GROWTH/BIG และเทสต์ที่ล้มเมื่อฟิลด์/สูตรเปลี่ยน
- ถ้าทำไม่ได้โดยไม่แก้พฤติกรรมเดิม ให้หยุดและรายงาน

## สิ่งที่ Claude Code ทำไม่ได้ (เจ้าของทำเองใน Unity — ห้ามอ้างว่าทำแล้ว)
compile รอบ 1–7, รัน EditMode/PlayMode, สร้าง TMP Font Asset ไทย, วัด sprite/PPU, ภาพ before/after, manual NC-A.1–A.7, QA S01–S10 / U01–U07 ให้เขียนเป็น "รอเจ้าของ" ท้ายรายงาน

## สิ่งที่ต้องรายงานท้ายงาน
ทำแล้ว / ทำบางส่วน / ยังไม่ได้ทำ / ยังไม่ได้ตรวจ ผล grep ของ Q24 (จุดที่สมมติ 60), ไฟล์ล็อกที่แตะ (พร้อมบรรทัด), commit hash ของแต่ละ batch และรายการเสี่ยง compile
