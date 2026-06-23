# Farm Tools & Free-form Tilling — VERIFY Checkpoint

> **ประเภท:** บันทึก "งานที่ทำเสร็จแล้ว รอ verify" (ไม่ใช่แผนล่วงหน้า)
> **ที่มา:** งานพัฒนา **ครั้งสุดท้ายก่อนย้ายเครื่อง** (machine-migration snapshot) — ดึงจาก chat backup
> branch `backup/cursor-chat-2026-05-29` → transcript `b6b4f599…` ข้อความสุดท้าย (Integration Checkpoint)
> **สร้างบันทึกนี้:** 2026-05-29 (เครื่องใหม่) · เพื่อให้ "รันต่อจากเครื่องเดิมได้ โดยสเตปไม่มั่ว"
> **เกี่ยวข้องกับแผน:** [`FarmEnhancement_Integration_Checkpoints.md`](FarmEnhancement_Integration_Checkpoints.md)
> **Gather nodes (FT-2):** ทำและ manual ผ่าน **วันเดียวกัน 29/05** — ดู [`FarmEnhancement_Daily_Progress_Matrix.md`](FarmEnhancement_Daily_Progress_Matrix.md) § FT-2 (ไม่ซ้ำกับ checklist 5 ข้อด้านล่าง)
>
> ## ⚠️ หมายเหตุการเบี่ยงจากแผน (สำคัญ — กันสเตปมั่ว)
> แผนเดิม §B-6 = "จอบขุดพื้นแบบ **กริดสำเร็จรูป** (`WorldFarmTileSpawner`)"
> งานจริงรอบนี้ **เปลี่ยนเป็น "ขุดอิสระตรงไหนก็ได้"** → เพิ่ม `WorldFarmTillController.cs` + **ลบ** `WorldFarmTileSpawner.cs`
> ดังนั้นเวลาทำ §B/§C ของแผนต่อ ให้ยึดโมเดล **free-form tilling** นี้ (ไม่ใช่ grid)

---

## 🔍 Re-audit 2026-05-29 (เย็น — ยืนยันระบบเดิมไม่พัง)

> รันเช็กซ้ำแบบละเอียดบนเครื่องใหม่ (Unity 6000.3.12f1 · branch `pr-1`) · **ไม่แก้โค้ด**

### โปรเจกสมบูรณ์บนเครื่องใหม่

| ตรวจ | ผล |
|------|-----|
| Unity 6000.3.12f1 ติดตั้งตรงเวอร์ชัน | ✅ |
| `WorldFarmTillController.cs` + `.meta` | ✅ (Unity gen meta ตอน import) |
| `WorldFarmTileSpawner.cs` ถูกลบ | ✅ |
| FP001 `npcBuyPrice: 0` ใน BuildingDB | ✅ |
| EditMode full run | **801/801 Passed · 0 fail · 0 skip** |

### Regression ระบบเดิม (ยืนยันจาก TestResults.xml)

| Fixture | ผล |
|---------|-----|
| `SaveSystemTests` | Passed |
| `MarketSystemTests` | Passed |
| `HeroSystemsTests` | Passed |
| `FarmLifecycleTests` | Passed |
| `FarmPlotPersistenceHardeningTests` | Passed |
| `MainSceneWiringTests` | Passed |
| `BootstrapStructureTests` | Passed |
| `DelinquencySystemTests` | Passed |
| `BossRaidManagerTests` | Passed |
| `SeasonSystemTests` | Passed |
| `MultiSceneZoneIntegrationTests` | Passed |
| `HouseTierSystemTests` | Passed |

**สรุป:** ระบบเก่าที่แข็งแรงแล้ว **ไม่ได้รับผลกระทบ** จาก farm tools รอบนี้ (EditMode regression ผ่านครบ)

---

## สิ่งที่ทำเสร็จไปแล้วรอบนี้ (4 ระบบ) — ยืนยันว่าไฟล์มาครบในเครื่องใหม่

| # | ระบบ | การเปลี่ยนแปลง | ไฟล์ (ยืนยันมีจริงในเครื่องนี้) |
|---|------|----------------|----------------------------------|
| 1 | เอา Farm Plot ออกจากร้าน | ตั้ง `FP001.npcBuyPrice = 0` → Building Shop กรอง `> 0` อยู่แล้ว จึงไม่โชว์ (ไม่แตะโค้ดร้าน/placement) | `Assets/Resources/Data/BuildingDB.json` (L716 `"npcBuyPrice": 0` ✅) |
| 2 | ขุดดิน "ตรงไหนก็ได้" | สวมจอบ → กด E บนพื้นโล่ง → เกิดแปลง (Tilled) + ได้ดินเหนียว 1 + จอบสึก · candidate priority -50 (ของจริงชนะเสมอ) · กันขุดทับ solid collider + กันขุดซ้ำช่องเดิม | **ใหม่:** `Assets/Scripts/Farm/WorldFarmTillController.cs` ✅ · **ลบ:** `WorldFarmTileSpawner.cs` ✅ · `WorldFarmTile.cs` เกิดเป็น Tilled ทันที |
| 3 | ข้อความผิดเครื่องมือ → Hint 2 วิ | ข้อความขุด ("Need a Hoe…", "Equip a Hoe first", "Hoe is broken", "Tilled soil…") เปลี่ยนเป็น toast หายเอง ~2 วิ | `Assets/Scripts/UI/ErrorToastBridge.cs` ✅ |
| 4 | โชว์ค่าความทนทานใน item detail | คลิกซ้าย item ประเภท weapon/armor/**tool** → เพิ่มบรรทัด `Durability: X/max` | `Assets/Scripts/UI/ItemDetailPanelDisplayResolver.cs` (L79–84, `HasDurability` รวม "tool" ✅) |

> **กฎที่ยึด:** ระบบใหม่แยกไฟล์ · แก้เฉพาะจุด · ไม่แตะของเดิมที่ดีอยู่แล้ว · preserve structure/stable logic

---

## ✅ Verify Checklist (รอผลจริง) — **test ทีละข้อ**

### ส่วน A — Automated (EditMode) — ✅ รันแล้ว ผ่านหมด (2026-05-29, เครื่องใหม่)
> รัน headless: Unity `6000.3.12f1` `-runTests -testPlatform EditMode` → **"Test run completed. Exiting with code 0 (Ok)"**
> ผลรวม: **total 801 · passed 801 · failed 0 · skipped 0 · duration 15.7s** (สูงกว่า baseline 771)
> ผล: `…/LocalLow/MilkyzStudio/FantasyMerchant/TestResults.xml`

```
[x] WorldFarmTileRulesTests        Passed  (gate ขุด + ค่าคงที่ Hoe/Clay/yield/durability)
[x] FarmToolEquipRulesTests        Passed  (กติกาสวม/ถอดเครื่องมือ)
[x] FarmToolItemDbTests            Passed  (เครื่องมือใน ItemDB ถูกต้อง)
[x] FarmGatherRulesTests           Passed  (NoTool / WrongTool / ToolBroken outcome)
[x] EquipmentDurabilityRulesTests  Passed  (max durability / wear)
[x] FarmPlotHeroBagBridgeTests     Passed  (เพิ่มของเข้ากระเป๋า)
[x] FarmLifecycleTests             Passed  (regression — ฟาร์มเดิมไม่พัง)
[x] FarmPlotPersistenceHardeningTests Passed (regression — save ฟาร์มเดิมไม่พัง)
[x] EditMode รวม 801/801 ≥ baseline 771  ✅
```

### ส่วน B — Manual (PlayMode ใน Unity Editor) — ✅ มิ้ว sign-off (2026-05-29)
> PlayMode regression ใน Test Runner: **44/44 Passed** (2026-05-29 · Unity 6000.3.12f1)

```
[x] 1. ร้าน: เปิด Building Shop → ไม่มี Farm Plot
       (Carbon Offset / Carousel / Ferris Wheel / Game Arcade ยังอยู่ครบ)
[x] 2. ขุดตรงไหนก็ได้: สวมจอบ (คลิกขวาจอบในกระเป๋า) → เดินที่โล่งใน Main → กด E
       → เกิดช่องน้ำตาล + ได้ดินเหนียว +1 + จอบสึก
[x] 2b. กด E ที่ช่องเดิมซ้ำ → ขึ้น "Already tilled here" (toast หายใน ~2 วิ)
[x] 3. กันผิดเครื่องมือ: สวมขวาน/เคียว → เดินที่โล่งกด E → ไม่ขึ้น "Till"
       (เฉพาะจอบถึงโชว์); ถ้าจอบหมดทน → "Hoe is broken — repair it" (~2 วิ)
[x] 4. Durability: คลิกซ้าย ขวาน/จอบ/ดาบ → เห็นบรรทัด "Durability: x/max"
[x] 5. กระเป๋า: ซื้อขวาน 1 = ได้ 1 อัน · สวมแล้วหายจากกระเป๋า · ถอดแล้วกลับมา
```

> **เลิกแล้ว:** ไม่มี "ช่องดินสีเขียวอมเหลือง" โผล่ล่วงหน้าอีก — ช่องน้ำตาลเกิดตอนกด E ขุดเท่านั้น

---

## ⚠️ ความเสี่ยงตอนย้ายเครื่อง (ต้องเช็คก่อนถือว่าผ่าน)

```
[x] WorldFarmTillController.cs.meta — Unity gen ให้แล้วตอน import (guid 4e56bc801ad412048b8c15495cf7ff69)
    → controller ถูก spawn ด้วยโค้ด bootstrap (ไม่ผูก GUID ในซีน) จึงไม่กระทบ ✅
    หมายเหตุ: ไฟล์ .meta นี้ยัง untracked ใน git — ค่อย commit รวมรอบถัดไป (ไม่ใช่เอกสาร จึงไม่แตะตอนนี้)
[x] โปรเจกคอมไพล์ผ่านบนเครื่องใหม่ (Unity 6000.3.12f1) — ยืนยันจาก EditMode run code 0 + 801/801 ✅
```

---

## 🛑 STOP Gate (รอบนี้)

```
[x] ส่วน A (EditMode) ผ่านครบ 801/801 ≥ baseline ✅ (2026-05-29)
[x] ส่วน B (Manual 1–5) ผ่านครบ — มิ้ว sign-off ✅ (2026-05-29)
[x] ความเสี่ยงย้ายเครื่อง 2 ข้อ เคลียร์ ✅
```

**ถัดไปหลังปิด gate นี้:** ~~เฟส 2 ปลูกเมล็ด~~ → ✅ ปิดแล้ว — ดู [`FarmActivePlanting_C1_VERIFY_Checkpoint.md`](FarmActivePlanting_C1_VERIFY_Checkpoint.md)

```
วันที่ปิด: 2026-05-29
EditMode: 801/801
PlayMode: 44/44
Manual 1–5: 5/5   (sign-off: มิ้ว)
```

> **§B B-6 (30/05):** ✅ partial OFFICIAL VERIFY — ดู [`FarmEnhancement_B_VERIFY_Checkpoint.md`](FarmEnhancement_B_VERIFY_Checkpoint.md) § STOP B-6

## 🏁 FT-VERIFY — OFFICIAL CLOSE (2026-05-29)

**Gate ปิดแล้ว** — tool equip + free-form tilling + durability display + FP001 ออกจากร้าน · regression ไม่แตก

**🛑 STOP — ถัดไป:** [5a] `FarmEquipment_Craft` §FE-PF · ดู [`FarmWorldTile_WaterHarvest_C2_VERIFY_Checkpoint.md`](FarmActivePlanting_C1_VERIFY_Checkpoint.md) + C-2 ✅

---

*สร้าง 2026-05-29 · ปิด gate 2026-05-29 · เอกสารล้วน · ห้ามข้าม STOP ระหว่าง §*
