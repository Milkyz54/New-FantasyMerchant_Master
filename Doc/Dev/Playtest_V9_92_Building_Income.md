# วิธีเทส §9.2 — ตัวคูณรายได้อาคาร (ฉบับละเอียด เทสรอบเดียวจบ)

> เอกสารนี้เขียนหลังตรวจโค้ดจริงทั้งเส้นทาง 2026-12-04 · อ้างอิงหลัก: `Doc/Dev/Project_Systems_Status.md`
> สาขา: `feature/v9-building-income-multipliers`

---

## 0. อ่านก่อน — กับดัก 3 อันที่ทำให้เทสไม่ผ่านโดยไม่ได้ผิดที่สูตร

| # | กับดัก | ถ้าไม่รู้จะเห็นอะไร | ที่มา |
|---|---|---|---|
| 1 | **ต้องหาเงิน ≥ 150 ทองในวันนั้นก่อน** จาก `MarketSell` · `NpcShopSell` · `NpcShopHeroBagSell` · `DungeonClear` · `RaidClear` · `BossDrop` | วางอาคารแล้วนอนเลย → **ไม่ได้เงินสักบาท** | `ActivePlayDayTracker.ActiveDayIncomeThreshold = 150` · `DailySettlementCoordinator` จ่าย income เฉพาะเมื่อ `realPlayDay == true` |
| 2 | **sentiment เฉลี่ย < 20 = แบนด์ Riot → ตัดรายได้ทั้งหมด** | วาง RS001+RS002+RS003 ได้เฉลี่ย 14.3 → income = 0 | `BuildingRules.json` แบนด์ Riot มี `blockProduction: true` |
| 3 | **อาคารเสียหาย (`isDamaged`) ไม่จ่าย** | อาคารที่โดน raid เงียบไป | `PassiveIncomeSystem.TickBuildingDbDailyIncome` ข้าม `p.isDamaged` |

sentiment ที่ใช้คือ **ค่าเฉลี่ยของอาคารที่วางแล้วทุกหลัง** บวกโบนัส EcoCity **+5 ทุกหลัง** เมื่อ netCarbon ≤ 0
(`CityScoreManager.ComputeAverageSentimentScore`)

---

## 1. ดูตัวเลขที่ไหน

### กด `C` — City Dashboard
ไม่มีเงื่อนไขปลดล็อก กดได้ตั้งแต่วันแรก · `ESC` หรือ `X` ปิด

```
City Happiness: 57%
Net Carbon: -5 (Pollution bar: 0%)
Today P&L: +240 gold
Balance: 9800 gold
Day: 4
```

> ⚠️ **รีเฟรชตอนเปิดครั้งเดียว** — ต้องปิดแล้วเปิดใหม่ตัวเลขจึงอัปเดต

### กด `L` — Economy Dashboard
🔒 **ปลดล็อกวันที่ 3** (หรือ Phase 3 / Phase 2 + utilities §U-A ครบ) · ถ้ายังไม่ถึงจะขึ้นกล่องบอกว่าล็อก ไม่เงียบ

หัวข้อ `CITY ECONOMY DASHBOARD` ช่องที่ใช้ในการเทสนี้:

| ช่อง | ข้อความ | ใช้ดูอะไร |
|---|---|---|
| Income today | `Income today: 452G` | รายได้รวมวันนี้ |
| Balance | `Balance: 9800G` | **ตัวที่ใช้วัดจริง** (ดู §3) |
| Happiness (ไทล์) | `Happiness`<br>`57%` | ค่าที่คูณ income ตรง ๆ |
| Delinquency | `Delinquency: 3 day(s)` | จำนวนวันค้างหนี้ |
| Loan | `Loan: none` / หนี้·ค่างวด·ค้าง | สถานะกู้ |
| Daily P&L + sparkline | `Daily P&L: +271G` | แนวโน้มย้อนหลัง |

### ❌ สิ่งที่ไม่มีที่ไหนโชว์ (ต้องอ่าน Console หรือคำนวณเอง)
- **ตัวคูณทั้ง 4 ตัวไม่มีที่ไหนเป็นเลข** — เห็นได้แค่ผลที่รายได้
- **`BuildingIncome_SE003` รายอาคารไม่มีที่โชว์** — มีแต่ยอดรวม
- ช่อง "City buffs" คือ buff จากอาคาร Amusement (ATK/DEF/Tourism) **ไม่ใช่** tier multiplier ของ §9.2
- บรรทัดที่อ่านได้ใน Console: `[DailySettlement] day=N realPlayDay=True opex=N`
  → **`realPlayDay=True` คือตัวยืนยันว่ากับดัก #1 ผ่านแล้ว**

---

## 2. ชุดอาคารที่ใช้เทส — เลเวล 1 ทั้งหมด งบ 6,200 ทอง

เลือก **SE003 (Recovery, income 100/วัน)** เป็นตัววัด เพราะไม่ใช่หมวด Residential
→ water service ไม่แตะ → เหลือตัวแปรเดียวคือ happiness

**WT001 (Waste, 500 ทอง, sentiment 80, income 0)** ใช้ดึงค่าเฉลี่ยขึ้น และไม่โผล่ใน ledger

| ขั้น | วางเพิ่ม | ราคารวม | sentiment เฉลี่ย | แบนด์ | ตัวคูณ | SE003 ควรได้ |
|---|---|---|---|---|---|---|
| A | SE003 ×1 | 1,200 | 30 | Unhappy | ×0.9 | **90** |
| B | + WT001 ×1 | 1,700 | 57.5 | Neutral | ×1.0 | **100** |
| C | + WT001 ×9 | 6,200 | 80.0 | Happy | ×1.1 | **110** |

*(ขั้น C ไม่บังคับ — ขั้น A→B พิสูจน์ว่าสายต่อติดแล้ว)*

**opex ที่จะถูกหักทุกวัน**: SE003 = 40 · WT001 = 10/หลัง
→ ขั้น A หัก 40 · ขั้น B หัก 50 · ขั้น C หัก 140

**วิธีซื้อ/วาง**: ซื้อจาก **Roy** ที่ร้านอาคาร (`ShopInterior_Building`) → ของเข้ากระเป๋าฮีโร่
→ กด **`I`** → **คลิกขวา**ที่ช่องนั้น → เงาอาคารขึ้น → คลิกวาง · `ESC` ยกเลิก

> `gridW` / `gridH` ใน BuildingDB **ไม่ใช่ขนาดพื้นที่ที่ต้องเผื่อ** — โค้ดใช้เป็นแค่ขนาดรูป
> (`sizeHint = (gridW + gridH) × 0.12`) ไม่มีการจองช่องตามตาราง วางตรงไหนก็ได้

---

## 3. ขั้นตอนเทส

> # ✅ รอบ 5 (2026-12-04) — ของค้าง 3 ข้อเก็บครบ + เจอบั๊กวาร์ปที่ไม่เกี่ยวกับ §9.2
>
> | ข้อค้าง | ยืนยัน |
> |---|---|
> | แผง `C` อ่านนาฬิกาเดียวกับ HUD | HUD `Day: 10` · แผง `Day: 10` → นอนแล้วเป็น `Day: 11` ทั้งคู่ |
> | `CityFinanceSystem` รอดข้าม scene | `[CityFinance] day=10 overdue=0 loanDebt=0 installment=0 unpaidUpkeep=0` |
> | ของเดิมไม่พัง | Gold 454 − 64 = **390** เป๊ะ = หัก opex อย่างเดียว |
>
> `[BuildingIncome] skipped - not a real play day (under the 150 gold threshold)` ที่เห็นในรอบนี้
> **ไม่ใช่บั๊ก** — รอบนั้นขายได้ +123 ทอง (331→454) ไม่ถึง 150 คือ log ใหม่ทำงานถูก บอกเหตุเอง
>
> 🔴 **บั๊กที่ owner เจอในรอบนี้: วาร์ปกลับจากศูนย์การค้าแล้วเด้งเข้าห้องนอน**
> ไม่เกี่ยวกับ §9.2 เลย เป็นเรื่องอายุของ pending restore — ดู §9.2-WARP ใน integration checkpoints
>
> EditMode **1670/1670** ✅ · PlayMode **50/50** ✅ · รายละเอียดดู §9.2-FU

> # ✅ รอบ 4 (2026-12-04) — ผ่านครบ ปิดงาน §9.2
>
> ```
> [BuildingIncome] factors tier=1.00 happy=0.90 water=1.00 debt=1.00
> [BuildingIncome] SE003 base=100 x0.900 paid=90
> [DailySettlement] day=9 realPlayDay=True opex=64
> ```
> Gold 305 → 331 = **+26** (รายได้ +90 − opex 64) · แผง `L` กระทบยอดตรงทุกช่อง
> EditMode 1658/1658 ✅ · PlayMode 50/50 ✅ · รายละเอียดดู §9.2-DONE ใน integration checkpoints
>
> หัวข้อข้างล่างเก็บไว้เป็นบันทึกของรอบ 1-3 เท่านั้น

> ## 🔴 รอบ 3 (2026-12-04) — เจอต้นเหตุจริง แก้แล้ว
>
> ทุกขั้นผ่าน — SE003 วางติด · Happiness 20% · `realPlayDay=True` · แผง `L` อ่านครบ
> แต่ **ไม่มีบรรทัด `[BuildingIncome]` เลย** ทั้งที่เพิ่ง log ไปรอบก่อนหน้า
> → แสดงว่าโค้ดจ่ายเงิน **ไม่เคยถูกเรียก** ไม่ใช่คิดออกมาเป็น 0
>
> **ต้นเหตุ:** `BootstrapOrphanSystemParentFix` มีบัญชีรายชื่อระบบที่ต้องรอดข้าม scene
> และ **`PassiveIncomeSystem` กับ `CityBuildingSystem` ไม่อยู่ในนั้น**
>
> | สิ่งที่เกิด | ทำไม |
> |---|---|
> | เข้าร้าน Roy → `PassiveIncomeSystem` ถูกทำลาย | ประกอบเป็น GameObject ลอย ไม่มี DontDestroyOnLoad |
> | `GameBootstrapper` รอด แต่ถืออ้างอิงที่ตายแล้ว | DontDestroyOnLoad เฉพาะตัวมันเอง |
> | `passiveIncome != null` เป็น false | Unity ถือ component ที่ถูกทำลายว่าเท่ากับ null |
> | ขั้นจ่ายรายได้ถูกข้ามทั้งก้อน **โดยไม่ log** | `else` ว่างเปล่า → console หน้าตาเหมือนวันที่ไม่ได้เงินเป๊ะ |
> | `opex=64` หักได้ · `[DailySettlement]` ยังพิมพ์ | `BuildingSystem` กับ `DailyCycleSystem` อยู่ในบัญชี → รอด |
>
> สรุป: **รายได้อาคารไม่เคยจ่ายใน session จริงเลย** ตั้งแต่ก่อนมี §9.2 — ไม่ใช่เรื่องสูตรหรือบาลานส์
> (ไฟล์เดียวกันมีคอมเมนต์บันทึกไว้อยู่แล้วว่า `BossHeartManager` เคยตกหลุมเดียวกันนี้มาก่อน)
>
> **แก้แล้ว 3 จุด:** เพิ่มสองระบบเข้าบัญชี · ใส่ log เวลาข้ามขั้นจ่าย · เทสใหม่ 4 ตัวตรึงไว้
>
> รอบ 4 ต้องเห็นสองบรรทัดนี้ใน Console:
> ```
> [BuildingIncome] factors tier=1.00 happy=0.90 water=1.00 debt=1.00
> [BuildingIncome] SE003 base=100 x0.900 paid=90
> ```
> ถ้าเห็น `[BuildingIncome] skipped - ...` แทน → บรรทัดนั้นบอกเหตุเองเลย ไม่ต้องเดาอีก

> ## ✅ รอบ 2 (2026-12-04) — ผ่านถึงขั้น `realPlayDay=True` แล้ว
>
> วาง SE003 ติด · `City Happiness: 20%` (พ้น Riot) · `[DailySettlement] day=9 realPlayDay=True opex=64`
> · แผง `L` อ่านได้ครบทุกบรรทัด
>
> **เหลือข้อเดียว: ยืนยันว่า SE003 จ่าย 90 จริง** — เพิ่ม log แล้ว รอบหน้าจะเห็นบรรทัดนี้ใน Console:
> ```
> [BuildingIncome] factors tier=1.00 happy=0.90 water=1.00 debt=1.00
> [BuildingIncome] SE003 base=100 x0.900 paid=90
> ```
> ⚠️ **อย่าใช้ `Gold earned` บนแผง Day Conclusion วัด** — มันถ่าย snapshot ก่อน settlement จึงเป็น +0 เสมอ
> ⚠️ **อย่าใช้ `Income today` วัดหลังโหลดเซฟ** — ตอนโหลด เงินทั้งก้อนถูกบันทึกเป็นรายได้วันนี้ (SaveLoadSync)

> ## ⚠️ รอบ 1 (2026-12-04) ติดตรงไหน
>
> - ✅ `C` และ `L` เปิดได้จริงทั้งคู่
> - 🔧 แผง `L` เคยล้นจอจนอ่าน `Income today` ไม่ได้ **ซ่อมแล้ว** (CanvasScaler + ป้ายทับกัน)
> - 🔴 **เซฟที่ใช้เทสมี Happiness 11% = แบนด์ Riot ซึ่งตัดรายได้อาคารทั้งหมด**
>   เพราะมีอาคารที่นับ sentiment แค่คอกสัตว์ AF001 ตัวเดียว (6 + โบนัส EcoCity 5 = 11)
>   **ต้องวาง SE003 ให้ค่าเฉลี่ยพ้น 20 ก่อน ไม่งั้นได้ 0 ตลอดไม่ว่าทำอะไร**
>   วาง SE003 แล้วจะได้ (11 + 30) / 2 = **20.5%** → พ้น Riot พอดี
> - 🔴 `realPlayDay=False` ทั้ง day 11 และ day 14 → **ยังไม่เคยหาเงินครบ 150 จาก 6 แหล่งที่นับ**
>   `Production 11367G` ที่เห็นบนแผง **ไม่ใช่** เงินที่นับ ต้องมาจากขายตลาด/ขายให้ NPC/เคลียร์ดัน/ล่าบอสเท่านั้น

### เตรียม
1. เปิดเกม เล่นถึง **วันที่ 3** เป็นอย่างน้อย (ให้ `L` ปลดล็อก)
2. กด `C` จดเลข **Balance** และ **City Happiness** ไว้
3. เปิด Console ของ Unity ไว้ (ต้องอ่านบรรทัด `[DailySettlement]`)

### ขั้น A — Unhappy ×0.9
4. ซื้อและวาง **SE003 ×1**
5. กด `C` ปิดเปิดใหม่ → `City Happiness` ควรอ่านได้ **30%**
6. **ขายของให้ได้ ≥ 150 ทอง** (ตลาด หรือขายให้ NPC) ← กับดัก #1
7. จด Balance ให้แม่น แล้วนอน/ให้วันผ่าน
8. ตื่นมาอ่าน Console:
   - ต้องเห็น `[DailySettlement] day=N realPlayDay=True opex=40`
   - ถ้าเป็น `realPlayDay=False` → กลับไปทำข้อ 6 ให้ครบ
9. **ผลที่ต้องได้**: Balance เพิ่มขึ้น = `90 (income) − 40 (opex) = +50` (บวกกับเงินที่ขายของได้ในข้อ 6)

### ขั้น B — Neutral ×1.0
10. วาง **WT001 ×1** เพิ่ม
11. กด `C` ปิดเปิดใหม่ → `City Happiness` ควรเป็น **57%** และ `Net Carbon: -5`
12. ขายของให้ได้ ≥ 150 ทองอีกครั้ง
13. จด Balance → ให้วันผ่าน
14. **ผลที่ต้องได้**: SE003 จ่าย **100** (จาก 90) → Balance เพิ่ม `100 − 50 = +50`
    **ส่วนที่สำคัญคือ income ขยับจาก 90 → 100** = ตัวคูณ happiness ทำงาน ✅

### ขั้น C — Happy ×1.1 (ไม่บังคับ)
15. วาง **WT001 อีก 9 หลัง** (รวมเป็น 10)
16. `City Happiness` ควรเป็น **80%**
17. ขายของ ≥ 150 → ให้วันผ่าน
18. **ผลที่ต้องได้**: SE003 จ่าย **110**

### ขั้น D — ค้างหนี้ตัดรายได้
19. กู้เงินจาก **Ape (Loan Shark)** แล้วปล่อยให้ค้างค่างวด
20. กด `L` → `Delinquency: N day(s)` ต้องเดินขึ้นทุกวัน
21. **ผลที่ต้องได้**: income ลด 10% ต่อวันที่ค้าง
    - ค้าง 1 วัน → SE003 จ่าย 90% ของที่เคยได้
    - ค้าง 5 วัน → 50%
    - **ค้าง 10 วัน → 0 และไม่มีบรรทัดใน ledger เลย**

### ขั้น E — AM007 โรงละครกลางคืน
22. วาง **AM007** (900 ทอง, เลเวล 5) → ให้วันผ่านโดยมี `realPlayDay=True`
23. **ผลที่ต้องได้**: toast แจ้งรายได้กลางคืนยังขึ้นเหมือนเดิม และ AM007 ยังจ่ายตามเดิมคูณด้วยตัวคูณ
    (AM007 เป็นหมวด Amusement → water service ไม่แตะ)

---

## 4. ถ้าไม่เป็นไปตามนี้ ให้ดูตามลำดับ

| อาการ | เช็กอะไรก่อน |
|---|---|
| รายได้อาคาร = 0 ทั้งหมด | Console: `realPlayDay=` เป็น `True` หรือยัง (กับดัก #1) |
| รายได้ = 0 ทั้งที่ `realPlayDay=True` | `City Happiness` ต่ำกว่า 20% หรือไม่ → Riot ตัดรายได้ (กับดัก #2) |
| กด `L` ไม่ขึ้นอะไร | ถึงวันที่ 3 แล้วหรือยัง · มีกล่องบอกว่าล็อกขึ้นมาไหม · กำลังเปิดบทสนทนา/โหมดตกแต่งอยู่ไหม (hotkey ถูกกดทับ) |
| ตัวเลขบน `C` ไม่ขยับ | ปิดแล้วเปิดใหม่ — รีเฟรชตอนเปิดเท่านั้น |
| happiness ขยับแต่รายได้ไม่ขยับ | รายงานกลับมา — แปลว่าตัวคูณไม่ถึง ledger |
| อัปเกรดเมืองแล้วรายได้ไม่ขึ้น | ต้องปลดล็อกอาคารเมืองด้วย heart sink ก่อน (`CityBuildingSystem.UnlockedBuildingCount` ต้อง > 0) ถ้าเป็น 0 ตัวคูณ tier = 1 ตามสูตร ไม่ใช่บั๊ก |

---

## 5. สิ่งที่แก้ไปในสาขานี้ (บันทึกไว้ให้รู้ว่าเทสอะไร)

1. **`BuildingDbIncomeMultiplierRules.cs` (ใหม่)** — สูตร `incomePerDay × tier × happiness × service × delinquency` คูณครั้งเดียวต่อตัว มีเพดาน 4× กันค่า CSV พิมพ์ผิด ปัดเลขแบบ AwayFromZero
2. **`PassiveIncomeSystem.cs`** — เรียกตัวคูณทั้ง 4 เข้า `TickBuildingDbDailyIncome` (เดิมจ่ายเรตแบน) + **เพิ่ม fallback หา `CityBuildingSystem`**
   เพราะ `Main.unity` ไม่เคยต่อฟิลด์นี้ (`passiveIncome: {fileID: 0}`, `city: {fileID: 0}`) ทำให้ตัวคูณ tier และค้างหนี้ค้างที่ 1 มาตลอด และทาง CSV passive income ไม่จ่ายเลย
3. **เทสใหม่** `BuildingDbIncomeMultiplierV9Tests` (15) + `PassiveIncomeCityWiringV9Tests`
   ตัวหลังตั้งใจ **ไม่** inject ฟิลด์ด้วย reflection — เทสเดิมทุกตัว inject จึงไม่เคยเจอบั๊กนี้

### หมายเหตุที่ไม่ใช่บั๊กของ §9.2
- ป้าย `City buffs` / `Loan` / `Delinquency` บนแผง `L` วางซ้อนกันในโค้ด
  (`EconomyDashboardRuntimeUiBridge.BuildPanel`: ตำแหน่ง +108 / +118 / +90 สูง 56/32/32)
  ถ้าเห็นตัวอักษรทับกันตรงนั้น เป็นเรื่อง layout แยกกัน ไม่เกี่ยวกับงานนี้
