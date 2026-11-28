# Claude Code Prompt — รอบ 10 (ห้องร้านค้า: กำแพงจริง + push งานค้าง) — รันในเครื่องที่มี Unity

อ่าน AGENTS.md, `Doc/Dev/Fantasy_Merchant_Master_Plan_V9_rev76.md` (§16.4, §20.4, §27) และ `Doc/Dev/V9_Targeted_Fixes_Report.md` ก่อนเริ่ม ทำบน branch `feature/v9-targeted-fixes` (Draft PR #3) เพิ่มหัวข้อ "รอบ 10" ในรายงาน ทำทีละสเตป แยก commit

## กฎคงเดิม
- ห้ามลบระบบ / ห้ามอ้างว่าเกมถูกต้องจากเทสต์เขียวอย่างเดียว (บอกผลเทสต์ได้ แต่ NC/QA ต้องให้เจ้าของเล่นเอง) / ห้ามประกาศ OFFICIAL CLOSE
- ห้ามแก้เทสต์เพื่อให้ผ่าน / ห้ามคืน `TemporarilyDisableNc = true`
- ไฟล์ล็อก (ต้องอนุมัติ): GameBootstrapper, SaveSystem, CsvDataLibrary, LedgerSystem, InventorySystem, MarketSystem, HeroRosterSystem, HeroGradeExchangeSystem, CityFinanceSystem, MarriageSystem, ProposeInteraction, WeddingShopNpc, MarriageWeddingRingInventoryBridge — **รอบนี้ไม่อนุมัติไฟล์ล็อกใด** ถ้าต้องแตะ ให้หยุดและรายงาน
- ทุก commit ลงท้ายด้วย Co-Authored-By และ Claude-Session ตามที่ระบุ

## สเตป 0 — push งานค้าง
commit `4bd13f8` (ShopInteriorPlayAreaRules, UnitWhiteSpriteRules, ppu fix, 6 เทสต์ใหม่) ไม่อยู่บน `origin/feature/v9-targeted-fixes` ให้ `git fetch` แล้วตรวจว่าอยู่ branch ไหน ถ้าอยู่ branch อื่นให้ merge/cherry-pick เข้า `feature/v9-targeted-fixes` ด้วยวิธีที่ไม่ force-push ห้ามเขียนประวัติทับ แล้ว push รายงาน hash ที่ได้และผลเทสต์ EditMode/PlayMode หลังรวม

## สเตป 1 — กำแพงห้องร้านเป็นของจริง (เจ้าของตัดสินแล้ว: แก้เป็นสเตปแยก)
ปัญหา: `ShopInteriorBoundaryVisuals.CreateWhiteSprite()` ยังใช้ ppu 64 บน texture 4×4 และ `BoxCollider2D` auto-size จาก sprite ทำให้ collider กำแพงเหลือราว 0.75 × 0.03 แทน 12 × 0.5 ห้องจึงแทบไม่มีกำแพงจริง
งาน:
1. ใช้ `UnitWhiteSpriteRules` (ppu จากขนาด texture) เหมือนที่ใช้ใน `ShopInteriorNpcSpawner` และ `CityIndoorShopDoorBootstrap`
2. ตั้งขนาด `BoxCollider2D` ของกำแพงให้ตรงกับขนาดที่ตั้งใจ (อ้างจากขนาดห้องใน `ShopInteriorPlayAreaRules`/`ShopInteriorNpcSpawner` อย่าฮาร์ดโค้ดเลขใหม่) ปิดครบทั้ง 4 ด้าน และเว้นช่องประตูออกให้ผู้เล่นออกได้
3. ตรวจว่ากำแพงที่ใหญ่ขึ้นไม่ทับ spawn ผู้เล่น, ประตูออก, พ่อค้า, PatrolZone ถ้าทับ ให้หยุดและรายงาน
4. เทสต์ใหม่ (ห้ามแก้เทสต์เดิม): collider กำแพงครอบเส้นรอบห้องครบ, จุดนอกห้องเข้าไม่ได้, ประตูออกยังเดินผ่านได้, ขนาด collider ตรงกับ bounds ที่ `ShopInteriorPlayAreaRules` คำนวณ

## สเตป 2 — ค่าที่ห้ามเปลี่ยน
- รัศมี solid ของพ่อค้า/NPC ร้านค้า = **0.35** คงเดิม (§20.4, `WorldCoverageSolidV9Tests`) เจ้าของตัดสินแล้วว่าไม่ขยาย
- ห้ามแตะ AI/ระบบอื่น

## สเตป 3 — ขนาดภาพ NPC (รายงานอย่างเดียว ห้ามแก้)
หลังแก้ ppu NPC ในร้านกว้าง 2.2 × 2.2 ขณะที่แผน §27 ตั้งเป้า NPC 1.25 × 1.0 รายงานขนาดจริงของ NPC ร้าน, ผู้เล่น, และประตูร้านที่วัดได้ และเสนอสเกลที่ทำให้ภาพ NPC ใกล้เป้าแผน (ไม่เกิน 3 ตัวเลือก พร้อมผลต่อสัดส่วนกับ solid 0.35) ให้เจ้าของเลือกในรอบถัดไป

## ทดสอบและรายงาน
รัน EditMode และ PlayMode ทั้งชุด รายงานจำนวนผ่าน/ล้ม ชื่อเทสต์ที่ล้ม (ถ้ามี) สาเหตุ และ commit hash ของแต่ละสเตป ไฟล์ล็อกที่แตะ (ควรเป็น 0)

## สิ่งที่ต้องให้เจ้าของเล่นเองหลังรอบนี้ (ห้ามอ้างว่าทำแล้ว)
เข้า `ShopInterior_Fishing` เช็ก 5 ข้อ: NPC/พื้นขนาดปกติ · เดินชนพ่อค้าแล้วตัน · กด [E] ติดพ่อค้าเปิดร้านได้ · ออกประตูได้ · เดินออกนอกห้องไม่ได้ (ข้อ 5 ผ่านได้เมื่อสเตป 1 เสร็จ) และห้องร้านอื่นนอกจาก Fishing
