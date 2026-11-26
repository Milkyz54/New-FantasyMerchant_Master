# Claude Code Prompt — รอบ 6 (World Scale + UI Polish + ปฏิทิน + ปิดช่องเดินทะลุ)

อ่าน AGENTS.md และ `Doc/Dev/Fantasy_Merchant_Master_Plan_V9_rev75.md` (โดยเฉพาะ §12, §14, §19, §20, §27) ก่อนเริ่ม ทำต่อบน branch `feature/v9-targeted-fixes` (Draft PR #3) รอบ 5 เสร็จและ push แล้ว (commit สุดท้าย `060292e`) อ่านหัวข้อ "รอบ 5" ในรายงานก่อน อัปเดต `Doc/Dev/V9_Targeted_Fixes_Report.md` เพิ่มหัวข้อ "รอบ 6"

## กฎคงเดิม
- ห้ามลบระบบ / ห้ามอ้างว่ารันหรือ compile ผ่าน (ไม่มี Unity) / ห้ามประกาศ OFFICIAL CLOSE
- ห้ามแก้เทสต์เพื่อให้ผ่าน / ห้ามคืน `TemporarilyDisableNc = true`
- ห้ามเปลี่ยน Boss Heart, Zincrae, Ape, เศรษฐกิจ, combat, hitbox, AI หรือ Save schema เพื่อ polish
- ห้าม rewrite UIManager ห้ามสร้างหน้าจอ/ระบบ animation/input ใหม่ ใช้ prefab/style เดิม
- ไฟล์ล็อก (ต้องอนุมัติ): GameBootstrapper, SaveSystem, CsvDataLibrary, LedgerSystem, InventorySystem, MarketSystem, HeroRosterSystem, HeroGradeExchangeSystem, CityFinanceSystem, MarriageSystem, ProposeInteraction, WeddingShopNpc, MarriageWeddingRingInventoryBridge
- ไม่ย้ายตำแหน่งอาคาร/ของที่เซฟไว้ ไม่ rescale โลกทั้งใบ รักษา `gridW/gridH` เดิมใน BuildingDB
- ทุก commit ลงท้ายด้วย Co-Authored-By และ Claude-Session ตามที่ระบุ ตรวจ compile ด้วยการอ่านเอง และท้ายรายงานมีรายการ "เสี่ยง compile"

## ขั้น 0 — อ่านอย่างเดียว (ทำก่อน แล้วรายงาน conflict ก่อนแก้)
1. บันทึก commit hash และเวอร์ชัน Unity จาก `ProjectSettings/ProjectVersion.txt`
2. ตรวจ consumer ของ `RD001–003` (grid 0×0) ใน BuildingDB: เป็นอาคารที่วางจริงหรือแค่งานวิจัย ถ้าไม่ใช่ ห้ามสร้าง footprint
3. ตรวจ PPU ในโค้ด: `CommercialPadPlacedBuildingVisualRules` = 32, `UtilityBuildingPlacementVisualRules` และ `CraftingStationWorldMarkerRules` = 1 ว่าตั้งใจหรือไม่ (ดูที่มาของสไปรต์ที่ใช้) **ห้ามเปลี่ยนจนมีหลักฐาน** แค่รายงาน
4. ตรวจ CanvasScaler ทุกจุด (1920×1080 ×37, 1280×720 ×1, 800×600 ×3) รายงานว่าจุดไหนไม่ใช่ 1920×1080 และเหตุผล ห้ามแก้ layout อัตโนมัติ
5. ยืนยันว่าฮีโร่ใน `HeroRosterData.json` มี 7 ตัว
6. (ผลสืบเนื่องรอบ 5) ตรวจว่า scene ที่มีบอสบุกมี `BossHeartManager` อยู่จริง ถ้าไม่มี หัวใจจะไม่ดรอป ให้รายงาน scene ที่ขาด (เพิ่มได้ถ้าไม่แตะไฟล์ล็อก)
7. (ผลสืบเนื่องรอบ 5) `DungeonItemDropTable.csv` แถว `3,HEART_T1,1,1,0.20,MS007` ให้โอกาสดรอปหัวใจ 20% จากมอนสเตอร์ธรรมดาชั้น 3 นอกตารางบอส 10/8/6% ให้คำนวณจำนวนหัวใจคาดหวังต่อรอบชั้น 3 (จำนวน MS007 ต่อชั้น × 0.20) แล้วรายงานเทียบกับตารางบอส ห้ามแก้ค่าจนกว่าเจ้าของตอบ Q23

## Part A — ทำได้เลย (ไม่แตะไฟล์ล็อก)

**A1 UI ตรงความจริง (§14.3)**
- หน้า/ป้ายอาคาร: แสดง "รายได้/วัน · ค่าใช้จ่าย/วัน · คืนทุน (วัน)" จาก `incomePerDay`/`opexPerDay` แทนหน่วยต่อชั่วโมง
- ราคาในรายการร้าน (ก่อนกดขาย) ต้องมาจาก quote เดียวกับตอน commit (ใช้ API quote ที่รอบ 4 สร้างไว้ ห้ามแก้ MarketSystem)
- หน้าเงินกู้: ยอดชำระรวม, งวด/วัน, coverage, วันค้างและผลที่จะเกิด (อ่านข้อมูลจาก API เดิม) ถ้าต้องแตะ CityFinanceSystem ให้รายงานแทน
- ถ้ามีหน้ามอบหมายฮีโร่ป้องกันเมืองที่ยังไม่เชื่อมผลจริง ให้แสดงข้อความ "ยังไม่มีผลต่อการบุก" ตาม §8.5

**A2 ปฏิทินที่ผู้เล่นเห็น (เจ้าของอนุมัติ)**
- HUD แสดง "ฤดู + วันที่ n/40 + สภาพอากาศ + เวลา" ตามเดิม **ไม่เพิ่มการแสดงเดือน/ปี** ห้ามลบ/แก้ `GameClock.Month/Year` (เซฟอ้างอิง)
- ตรวจว่าไม่มี UI อื่นที่แสดง `GameClock.DateString` หรือเดือน/ปีให้ผู้เล่นเห็น ถ้ามีให้รายงาน

**A3 ปิดช่องเดินทะลุ 3 จุด (§12.2, §20.4) ใช้ pattern Fix 7 (host + rules + rescan 0.5 วิ)**
- `NpcShop*Merchant`: เพิ่ม solid child รัศมี 0.35 (ไม่เปลี่ยน AI)
- `WaterZone`: collider ตามขอบน้ำ เว้นเข้า 0.3 และเว้นสะพาน (`LakeBridgeWalkableRules`)
- `Placed_*`: solid ตามฐานอาคาร (footprint จาก gridW/gridH ไม่ใช่ขอบ sprite) ทันทีที่วางและหลังโหลดเซฟ
- ห้ามแตะ combat hitbox ทุกชนิด

**A4 collider ฐานอาคาร (C05, §20.3)**
- ชนเฉพาะฐาน: กว้าง = ฐาน × 0.95, ลึก = 0.6 ของความสูง sprite ล่างสุด ไม่เกิน footprint จริง คง `SpriteFitRatio`, `MinSolidLocalSize`, `InteractReachWorld` เดิม
- ทำเป็นกฎใหม่ในไฟล์ใหม่ + hook จุดเดียว เหมือน Fix 5–7 ห้ามแก้ไฟล์กฎเดิมเกินความจำเป็น

**A5 เทสต์ใหม่ (EditMode ใน `Assets/Tests/Editor/*`)**
- กฎขนาด collider ฐานอาคาร, solid ของ NPC/น้ำ/Placed, ตัวเลข ROI ที่ UI คำนวณ, ราคาในรายการร้านเท่า quote

## Part B — ไฟล์ล็อก: ทำเฉพาะเมื่อมีบรรทัดนี้ = YES

> `OWNER_APPROVED_SECONDS_PER_HOUR: YES`

ถ้า YES: `GameBootstrapper.secondsPerHour` 30 → 50 (diff บรรทัดเดียว) ตรวจ consumer ของ 30 ที่ฮาร์ดโค้ดอยู่ที่อื่น และรายงานผลต่อ `DayNightSystem`/ฟาร์ม/บอสบุก (เวลาเป็นวินาทีจริง) ห้ามแก้เทสต์ที่ผูกกับ 30 ให้รายงานว่าเทสต์ใดต้องปรับและรอเจ้าของ ถ้าไม่ใช่ YES ข้ามและเขียนว่า "รออนุมัติ"


## Part C — ผลสืบเนื่องรอบ 5 (เจ้าของอนุมัติ Q21–Q23 แล้ว)

- **Q21:** ไม่แยก wave บอสบุกเป็น T1/T2/T3 ตอนนี้ คง BOSS_T1 (10%, ทอง 50) รอบ 2–3 ยังปิดตาม §8.1 จนเจ้าของอนุมัติ unlock ไม่ต้องทำอะไร
- **Q22:** ผู้ใช้ `HEART_T1` ที่ระบุ id ตรง (อาคารหัวใจใน `CityBuildingSystem`, specialization) ต้องรับ `BossHeart` เก่านับเป็น T1 ผ่าน `BossHeartItemRules` (ไม่ migrate คลัง ไม่ clone หัก 1 ชิ้นจาก id ที่ผู้เล่นมีจริง ใช้ตัวต่ำสุดก่อน) ห้ามแตะไฟล์ล็อกเพิ่มเกินที่รอบ 5 แตะไปแล้ว (HeroGradeExchangeSystem บรรทัดเดิม) ถ้าทำไม่ได้โดยไม่แตะเพิ่ม ให้รายงานแทน
- **Q23:** เป็น VERIFY ห้ามแก้ `DungeonItemDropTable.csv` ให้รายงานจำนวนหัวใจคาดหวังต่อรอบชั้น 3 (ขั้น 0 ข้อ 7) เทียบกับตารางบอส 10/8/6% แล้วรอเจ้าของตัดสินว่าจะลดหรือตัดแถว

## สิ่งที่ Claude Code ทำไม่ได้ (เจ้าของทำเองใน Unity — ห้ามอ้างว่าทำแล้ว)
วัด sprite จริง, ตั้ง importer/PPU, ภาพ before/after, manual NC-A.1–A.7, QA S01–S10 / U01–U07, รัน EditMode/PlayMode ให้เขียนรายการนี้ท้ายรายงานเป็น "รอเจ้าของ"

## สิ่งที่ต้องรายงานท้ายงาน
ทำแล้ว / ทำบางส่วน / ยังไม่ได้ทำ / ยังไม่ได้ตรวจ ผลของขั้น 0 (conflict), ไฟล์ล็อกที่แตะ (พร้อมบรรทัด), commit hash ของแต่ละ batch, และรายการเสี่ยง compile
