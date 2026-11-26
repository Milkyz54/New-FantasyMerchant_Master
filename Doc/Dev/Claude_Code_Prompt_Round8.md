# Claude Code Prompt — รอบ 8 (โทษตาย + บอสบุก; เงินกู้รอเจ้าของ)

อ่าน AGENTS.md, `Doc/Dev/Fantasy_Merchant_Master_Plan_V9_rev76.md` (§7.5, §8.1–8.3, §28) และหัวข้อ "รอบ 7" ใน `Doc/Dev/V9_Targeted_Fixes_Report.md` ก่อนเริ่ม รอบ 7 push ครบแล้ว (`4e73fcb`) และรอบ 8 นี้เป็น **รอบสุดท้ายที่เพิ่มโค้ด** ก่อนเจ้าของ compile/เทสต์ใน Unity ทำบน branch `feature/v9-targeted-fixes` (Draft PR #3) เพิ่มหัวข้อ "รอบ 8" ในรายงาน

## กฎคงเดิม
- ห้ามลบระบบ / ห้ามอ้างว่ารันหรือ compile ผ่าน (ไม่มี Unity) / ห้ามประกาศ OFFICIAL CLOSE
- ห้ามแก้เทสต์เพื่อให้ผ่าน / ห้ามคืน `TemporarilyDisableNc = true`
- ห้ามเปลี่ยน Boss Heart, Zincrae, Ape, combat, hitbox, AI หรือ Save schema
- ไฟล์ล็อก (ต้องอนุมัติ): GameBootstrapper, SaveSystem, CsvDataLibrary, LedgerSystem, InventorySystem, MarketSystem, HeroRosterSystem, HeroGradeExchangeSystem, CityFinanceSystem, MarriageSystem, ProposeInteraction, WeddingShopNpc, MarriageWeddingRingInventoryBridge — **รอบนี้อนุมัติไฟล์ล็อกเพิ่มเพียงข้อเดียวคือ Q28 (Part D)** ไฟล์ล็อกอื่นถ้างานต้องแตะ ให้หยุดข้อนั้นและรายงาน
- ทุก commit ลงท้ายด้วย Co-Authored-By และ Claude-Session ตามที่ระบุ ตรวจ compile ด้วยการอ่านเอง และท้ายรายงานมีรายการ "เสี่ยง compile"

## ขั้น 0 — อ่านอย่างเดียว (รายงานก่อนแก้)
1. หา consumer ของ `DeathPenaltyHandler` (`goldPenaltyPercent`, `goldPenaltyCap` เป็น SerializeField) และค่าที่ scene/prefab override (ค้น `goldPenaltyPercent:` ใน `.unity`/`.prefab`)
2. หา property/ค่า `progressionStep` ที่ปลดล็อกเงินกู้ (ปัจจุบันเกี่ยวกับ `enableLoanSharkInStep9`) และวิธีอ่านค่านั้น
3. หาวิธีรู้ว่าบอสบุกรอบนี้ "มีอาคารถูกทำลาย" หรือไม่ (`CityDefenseSystem`/`BossRaidManager`/ตัวนับความเสียหายอาคาร) ถ้าไม่มี ให้รายงาน ห้ามเดา
4. ตรวจว่านาฬิกาเดินหรือ pause ระหว่างรอบบุก และ `BossRaidManager` ใช้ `Time.deltaTime` หรือเวลาเกม (§17.1 ข้อ 12)

## Part A — โทษตาย (§7.5) เจ้าของอนุมัติ
- เปลี่ยนเป็น **10% ของทองที่ถือ ปัดลง ไม่ติดลบ ไม่คิดซ้ำต่อเหตุการณ์**
- เพดาน **50 ก่อนปลดล็อกเงินกู้** และ **200 หลังปลดล็อก** (ผูกกับ progressionStep จากขั้น 0 ข้อ 2) ไม่ใช้วันที่ตายตัว
- แก้ค่า default ใน `DeathPenaltyHandler` และค่า Serialized ใน scene/prefab ที่ override (ถ้ามี) ห้ามแก้เฉพาะโค้ดแล้วปล่อย scene เป็น 5%
- ตัวอย่างเทสต์: ถือ 1,500 → 150 · ถือ 5,000 หลังปลดล็อก → 200 (cap) · ถือ 5,000 ก่อนปลดล็อก → 50 · ถือ 40 → 4 · ถือ 0 → 0
- เทสต์ใหม่ใน `Assets/Tests/Editor/*` ห้ามแก้เทสต์เดิมที่ผูกกับ 5%/50 ให้รายงานชื่อเทสต์และรอเจ้าของ

## Part B — บอสบุกรอบ 1 (§8.1–8.3) เจ้าของอนุมัติ
- `BossEventTable.csv`: `wave_001` เปลี่ยน `raid_hour` เป็น **10** (เดิม 22), `gold_reward` เป็น **20** (โบนัส RaidClear), warning คง 10 วินาที ไม่เพิ่มแถวรอบ 2–3 (ยังปิดตาม §8.1)
- `RaidClear` จ่าย **เฉพาะเมื่อบอสตายและไม่มีอาคารถูกทำลาย**; ถ้ามีอาคารพัง = 0 ทอง `BossDrop` (50) ยังจ่ายตามเดิมทางเดียว ถ้าขั้น 0 ข้อ 3 ไม่พบตัวนับที่เชื่อถือได้ ให้หยุดข้อนี้ รายงาน และคงพฤติกรรมเดิม (ห้ามเดา)
- `RaidActiveDurationSeconds` 1,200 → **120** วินาที (TARGET อยู่ในช่วง 100–150 รอเจ้าของวัด time-to-kill ใน Unity) ถ้ากลไกนับด้วยเวลาที่นาฬิกาเดินแทน `Time.deltaTime` ให้รายงานก่อน
- ตรวจ `BossEventTable` loader ว่ารับ 10 กับ reward 20 ได้ และไม่มีโค้ดอื่นพึ่ง 22:00 (ชนกับเตือนนอน 23:00/23:50 ตาม §2)
- เทสต์ใหม่: รอบ 1 ได้รวม ≤ 70 ทอง (50 + 20) เมื่อไม่มีอาคารพัง, = 50 เมื่อมีอาคารพัง, ไม่จ่าย `RaidClear` 100 เดิม, จ่ายทางเดียวต่อรอบ

## Part C — เงินกู้: คงเงินต้น/ดอกเบี้ย/ค่าปรับเดิม ยืด `term_days` เท่านั้น (เจ้าของอนุมัติทิศทางแล้ว)
> `LOAN_PLAN_DECISION: KEEP_PRINCIPAL_AND_RATES_EXTEND_TERM_20_30_45`

แก้ `Assets/Resources/Data/LoanPlans.csv` เฉพาะคอลัมน์ `term_days` (ไม่ใช่ไฟล์ล็อก):
| plan_id | principal | interest_rate | term_days | miss_penalty_rate |
|---|---|---|---|---|
| STARTER_LOAN | 10000 (คงเดิม) | 0.10 (คงเดิม) | 7 → **20** | 0.10 (คงเดิม) |
| GROWTH_LOAN | 50000 (คงเดิม) | 0.15 (คงเดิม) | 10 → **30** | 0.12 (คงเดิม) |
| BIG_LOAN | 200000 (คงเดิม) | 0.20 (คงเดิม) | 14 → **45** | 0.15 (คงเดิม) |

ผลคำนวณที่คาด (ดอกเบี้ยแบบ flat, ceil): งวดรายวัน STARTER ≈ 550, GROWTH ≈ 1,917, BIG ≈ 5,334 (เดิม 1,572 / 5,750 / 17,143)

ก่อนแก้ ตรวจและรายงาน (ห้ามแก้เทสต์ ห้ามแก้ `CityFinanceSystem`):
1. เทสต์/โค้ดที่ผูกกับ term 7/10/14 (เช่น `CityFinanceLoanTermsApiV9Tests`) ถ้ามีที่ล้มเพราะค่าใหม่ ให้รายงานชื่อเทสต์ ห้ามแก้เอง
2. เกณฑ์ผิดนัดที่เรียกอาแปะ (`DelinquencySystem` ฯลฯ) ผูกกับจำนวนวันที่ค้าง ไม่ใช่ term หรือไม่ และ term ยาวขึ้นทำให้เกณฑ์เพี้ยนหรือไม่
3. fallback ใน `CityFinanceSystem` (principal 200/500) ไม่แตะ รายงานอย่างเดียวว่าเป็น dead path หรือไม่
4. ระบุอัตราส่วนงวดต่อรายได้ใน §10.2 ของแผน (surplus coverage) ของสามแผนใหม่ ว่าเทียบกับรายได้ช่วงที่ปลดล็อกแล้วเป็นอย่างไร (รายงานตัวเลขเท่านั้น)

## Part D — คำถามค้างจากรอบ 7 (ช่องคำตอบ — ว่าง = ห้ามทำ)
> `Q28_LOAN_ROUNDING_FIX: YES` + `OWNER_APPROVED_CITYFINANCE_ROUNDING: YES` (เจ้าของตอบ YES) — สูตรกู้ใน `CityFinanceSystem` (ไฟล์ล็อก) ปัดแบบ float ทำให้ BIG ได้ 240,001 แทน 240,000
> ขอบเขต: แก้เฉพาะการคำนวณ `totalRepayment` (และบรรทัดที่ซ้ำสูตรเดียวกันใน `TryGetLoanPlanTerms`/ตอนยืมจริง) ให้ปัดโดยไม่เพี้ยนจาก float เช่น คำนวณด้วย decimal หรือจำนวนเต็ม แล้ว ceil ตามพฤติกรรมเดิม ห้ามแตะส่วนอื่นของไฟล์ ห้ามเปลี่ยนเงินต้น ดอกเบี้ย หรือ term รายงานเลขบรรทัดที่แตะ เพิ่มเทสต์ใหม่: STARTER 10,000 × 1.10 = 11,000 / GROWTH 57,500 / BIG 240,000 พอดี และงวดรายวันตรงกับ `ceil(total ÷ term)`
> `Q29_CLOCK_HOUR_SYNC: YES` (เจ้าของตอบ YES) — ผูกชั่วโมงของ `GameClock` กับ `TimeSystem` ให้ HUD ตรงกับเวลาที่บอสบุก 10:00 และขึ้นวันใหม่ **`TimeSystem` เป็นต้นทางเวลา** `GameClock` ตามหลัง
> ขั้นแรกอ่านอย่างเดียวและรายงานว่าสองนาฬิกาเลื่อนห่างกันได้ที่จุดไหน (pause, นอน, เริ่มวัน, ข้ามวัน) แล้วแก้เฉพาะไฟล์ไม่ล็อก (`GameClock`, `TimeSystem` ไม่อยู่ในรายการล็อก) ห้ามแตะ `GameBootstrapper`; ถ้าต้องแตะไฟล์ล็อกให้หยุดและรายงาน เพิ่มเทสต์ใหม่ที่ยืนยันว่าชั่วโมงตรงกันหลังนอนและข้ามวัน ห้ามแก้เทสต์เดิม

รอบนี้อนุมัติไฟล์ล็อกเพิ่ม 1 ไฟล์: `CityFinanceSystem.cs` เฉพาะการปัดเศษเงินกู้ (Q28) ส่วนบรรทัด 'ไม่ได้อนุมัติไฟล์ล็อกเพิ่ม' ด้านบนให้ถือว่ามีข้อยกเว้นนี้ข้อเดียว

## หมายเหตุจากรอบ 7 ที่ต้องรู้
- `CityFinanceSystem` อยู่ที่ `Assets/Scripts/Economy/` มี `TryGetLoanPlanTerms` แล้ว (รอบ 7) เงินกู้หลังเปลี่ยน term จะคำนวณผ่าน API นี้
- เทสต์ที่ pin ตัวเลขกู้ถูกทำให้ข้ามเมื่อ CSV term ไม่ตรง (`4e73fcb`) ให้รายงานว่าตอนนี้เทสต์ตัวนี้ข้ามหรือต้องปรับ และ **ห้ามแก้เทสต์เพื่อให้ผ่าน** ให้เสนอตัวเลขใหม่ในรายงานแล้วรอเจ้าของ
- `GameClock.timeScale` = 72 (ผูกกับ `secondsPerHour` = 50) ห้ามแตะ

## สิ่งที่ Claude Code ทำไม่ได้ (เจ้าของทำเองใน Unity — ห้ามอ้างว่าทำแล้ว)
compile รอบ 1–8, รัน EditMode/PlayMode, วัด time-to-kill ของบอส (ว่า 120 วินาทีพอไหม), manual NC และ QA S/U

## สิ่งที่ต้องรายงานท้ายงาน
ทำแล้ว / ทำบางส่วน / ยังไม่ได้ทำ / ยังไม่ได้ตรวจ ผลขั้น 0, ไฟล์ล็อกที่แตะ (ควรเป็น `CityFinanceSystem.cs` ไฟล์เดียว), commit hash ของแต่ละ batch และรายการเสี่ยง compile
