# Claude Code Prompt — รอบ 5 (หัวใจบอส + ผลสืบเนื่องรอบ 4)

อ่าน AGENTS.md และ `Doc/Dev/Fantasy_Merchant_Master_Plan_V9_rev75.md` (โดยเฉพาะ §26) ก่อนเริ่ม ทำต่อบน branch `feature/v9-targeted-fixes` (Draft PR #3) อัปเดตรายงานใน `Doc/Dev/V9_Targeted_Fixes_Report.md` เพิ่มหัวข้อ "รอบ 5"

## กฎคงเดิม
- ห้ามลบระบบ / ห้ามอ้างว่ารันจริงหรือ compile ผ่าน (ไม่มี Unity) / ห้ามประกาศ OFFICIAL CLOSE
- ห้ามแก้เทสต์เพื่อให้ผ่าน / ห้ามคืน `TemporarilyDisableNc = true`
- ไฟล์ล็อก (ต้องอนุมัติ): GameBootstrapper, SaveSystem, CsvDataLibrary, LedgerSystem, InventorySystem, MarketSystem, HeroRosterSystem, HeroGradeExchangeSystem, CityFinanceSystem, MarriageSystem, ProposeInteraction, WeddingShopNpc, MarriageWeddingRingInventoryBridge
- ตรวจ compile ด้วยการอ่านเอง และท้ายรายงานให้มีรายการ "เสี่ยง compile" เหมือนรอบ 4
- ทุก commit ลงท้ายด้วย Co-Authored-By และ Claude-Session ตามที่ระบุไว้

## Part A — ทำได้เลย (ไม่แตะไฟล์ล็อก)

**H1 รวม ID หัวใจเป็น `HEART_T1–3` (เจ้าของอนุมัติแล้ว)**
- ลงทะเบียน HEART_T1, HEART_T2, HEART_T3 ใน `ItemDB.json` (ชื่อ, sellPrice 0, stack 99) โดยดูรูปแบบจาก entry `BossHeart` เดิม
- Golden Scissors (`FoodCraftRecipes.json`), เมล็ด Magic Fruit (`CropData.csv`) และ `ZincraeBossHeartUseBridge` ต้องรับ HEART_T1–3 ตัวไหนก็ได้ ใช้ตัวต่ำสุดที่มีก่อน
- `BossHeart` เก่าในเซฟนับเป็น HEART_T1 ตอนอ่าน (helper ใหม่ในไฟล์ใหม่ที่ไม่ล็อก) ห้ามแก้ `InventorySystem` ห้าม migrate คลัง ห้ามหายหรือ clone
- ถ้าหา recipe ที่รองรับหลาย ID ไม่ได้โดยไม่แตะไฟล์ล็อก ให้รายงานตรงๆ ห้ามฝืน

**H2 บอสบุกใช้ตารางดรอป**
- `RaidBossEnemy`: เลิก `bossHeartDropChance = 0.4` ให้เรียก `BossHeartManager.TryRollAndGrant` ตาม `bossId` (10/8/6%, pity, รับประกันครั้งแรก)
- ตรวจว่า prefab/scene ของบอสบุกแต่ละตัวตั้ง bossId เป็นอะไร และรายงานผล

**H3 ทองบอสบุก 50/80/120**
- `BossHeartDropTable.csv`: รวมแถวซ้ำเป็น 1 แถวต่อบอส เพิ่มหัวคอลัมน์ `GoldReward` ค่า 50/80/120 (ตาม §8.2 และ `Fixed_Boss_Types.csv`)
- ตรวจ `BossHeartTableLoader` ว่าอ่านหัวคอลัมน์/คอลัมน์ที่ 4 ถูก และไม่มีโค้ดอื่นพึ่งแถวซ้ำ
- เทสต์ EditMode ใหม่ (ใน `Assets/Tests/Editor/*`): ตารางไม่มี bossId ซ้ำ, ทองตรง 50/80/120, HEART_T1–3 อยู่ใน ItemDB

**Magic Fruit (เจ้าของอนุมัติ):** คงราคา 200 ทอง ห้ามเปลี่ยนเป็น 500 ถ้าจำกัดปลูก ≤ 1 ต้นต่อวันทำได้โดยไม่แตะไฟล์ล็อก ให้ทำ ถ้าไม่ได้ ให้รายงานเป็นงานค้าง

**UI สุ่มเกรด:** `HeroManagementPanel` แสดงคำเตือนเมื่อฮีโร่เกรด ≥ A ก่อนสุ่มเกรดใหม่ (สุ่มลดเกรดได้ตามโค้ดเดิม) ไม่แก้ logic ของ `RerollHeroGrade`

## Part B — ไฟล์ล็อก: ทำเฉพาะเมื่อมีบรรทัดนี้ด้านล่างเท่านั้น

> `OWNER_APPROVED_LOCKED_HEART_EDITS: YES`

ถ้าไม่ใช่ YES ให้ข้าม Part B ทั้งหมด และเขียนในรายงานว่า "ข้าม Part B รอเจ้าของอนุมัติ"

ถ้า YES ให้แก้ด้วย diff เล็กที่สุด และระบุบรรทัดที่แก้ในรายงาน:
- **H4 `SaveSystem`:** เซฟ/โหลด `pityByBossId`, `firstHeartGranted` และสถานะบัฟ +30% (ฟิลด์ใหม่มี default ที่เซฟเก่าโหลดได้)
- **H5 `HeroRosterSystem`:** `RerollHeroGrade` รับ tier ของหัวใจและอ่านน้ำหนักจาก `Fixed_Hero_Grade_Rolls.csv` (T1 55/28/14/3, T2 30/35/25/10, T3 10/25/40/25) seed ส่งจากภายนอกได้เพื่อทดสอบ ห้ามแตะการ clamp ตัวอื่น
- **H6 `HeroGradeExchangeSystem`:** validate ก่อนหักหัวใจ (เกรด ≥ เป้า → ปฏิเสธ ไม่หัก) และคืนหัวใจถ้าการทำงานล้มกลางทาง
- เทสต์ใหม่: BH03, BH04, BH05 (seed คงที่ 10,000 ครั้ง ค่าเฉลี่ยในช่วง ±2%)

## Part C — ผลสืบเนื่องรอบ 4 (เจ้าของอนุมัติ Q17–Q20 แล้ว)

- **Q17 opex WT/UT:** WT002 opexPerDay = 400, WT003 = 1,000 (§9.4, ≤ 2% ของทุน/วัน) WT001 = 2% ของทุนใน `BuildingDB.json` (ปัดลง) ใช้เฉพาะเมื่อพบ consumer จริง ถ้าไม่พบให้คง 0 และบันทึกเป็น dead data ในรายงาน UT001–004 คง 0
- **Q18:** คง fallback ขายด้วย `npcBuyPrice` พร้อมเพดาน floor(npcBuyPrice × 0.95) ตามที่ทำไว้ เพิ่มเฉพาะกรณี floor ได้ 0 → ปฏิเสธการขายพร้อมข้อความชัดเจน (ห้ามแตะ MarketSystem ถ้าแก้ไม่ได้โดยไม่เพิ่ม diff นอกเหนือจากนี้ ให้รายงาน)
- **Q19 AM009:** รายได้รวมต่อวัน (incomePerDay 144 + โบนัส `Am009FamilyTourism`) ต้องไม่เกิน 144 × 1.25 = 180 ค่า 1.25 เป็น TARGET รอ simulation ก่อนแก้ให้รายงานค่าโบนัสปัจจุบันในโค้ด
- **Q20:** ขายอาคารคืนผ่าน hero bag ลง Ledger หมวด Refund (`BuildingSellBack`) แทน `NpcShopHeroBagSell` ยอดต้องยังอยู่ใน Ledger ไม่นับเป็นรายได้เชิงรุก ไม่ให้ Merchant EXP (ถ้าต้องแตะ LedgerSystem/WeddingShopNpc ที่ล็อก ให้รายงานแทน ห้ามแก้)

## สิ่งที่ต้องรายงานท้ายงาน
ทำแล้ว / ทำบางส่วน / ยังไม่ได้ทำ / ยังไม่ได้ตรวจ ไฟล์ล็อกที่แตะ (พร้อมบรรทัด) และ commit hash ของแต่ละ batch
