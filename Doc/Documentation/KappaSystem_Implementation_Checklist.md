# Kappa System (A6) — Implementation checklist

อ้างอิง: [`FantasyMerchant_MasterPlan_v7.md`](FantasyMerchant_MasterPlan_v7.md) Feature A6 · [`FantasyMerchant_GameDesign_v3.md`](FantasyMerchant_GameDesign_v3.md)

**โค้ดหลัก:** `KappaSpawnSystem.cs`, `KappaNpc.cs`, `KappaBuffSystem.cs`, `KappaSpawnSceneGate.cs`, `Resources/Data/KappaData.csv`  
**Scene:** `ForestZone` — `KappaNpcPlaceholder` + `WaterZone`

**วิธีใช้:** ติ๊ก `[x]` เมื่อฟีเจอร์ครบตามแถวและเทส/Play ตามคอลัมน์ผ่านแล้ว

**อัปเดตล่าสุดในไฟล์นี้:** **100% production-safe (scoped A6)** — Kappa **19/19**, Manual Play **5/5** — 2026-05-17 · **โปรเจกต์รวม EditMode (2026-05-18 baseline):** **305/307** passed (2 skipped) — ดู `Doc/Dev/Project_Systems_Status.md`

_Last reviewed: 2026-05-16 (audit doc sync)_

---

## Legend

| สัญลักษณ์ | ความหมาย |
|-----------|-----------|
| `[ ]` | ยังไม่เสร็จ / ยังไม่ติ๊ก |
| `[x]` | เสร็จและผ่านเกณฑ์ที่ระบุ |
| N/A | ขอบเขตยกเลิก / ไม่ทำใน baseline |

---

## สรุปความคืบหน้า

| มิติ | โดยประมาณ |
|------|------------|
| โค้ดตามดีไซน์ (ให้แตงกวา → buff) | **100%** |
| EditMode regression | **100%** (Kappa scope) — Kappa suites **19/19**; โปรเจกต์รวม **305/307** (2 skipped, 2026-05-18 baseline) |
| Runtime verified (ForestZone + HeavyRain) | **100%** — Manual Play 5/5 (2026-05-17) |
| Production-ready | **alpha-ready** ✅ |

---

## Spawn condition

- [x] อากาศ = **`WeatherType.HeavyRain` เท่านั้น** (`KappaSpawnSceneGate`) — ไม่ใช่ `IsRaining` / Drizzle ทั่วไป
- [x] เวลา = ~~เที่ยงคืน~~ → **20:00 ถึงเที่ยงคืน** (owner 2026-12-20 · `KappaData.csv` → `spawn_hour`) เพราะเที่ยงคืนเกมพาฮีโร่กลับไปนอน — ดู **§SMALL-LEFTOVERS**
- [x] สุ่มโอกาสจาก CSV (`KappaData.csv` → `kappa_spawn_chance` = 0.3)
- [x] ครบทั้ง 3 เงื่อนไขถึงเรียก `SpawnKappa()` (รอ 1 frame หลัง hour change เพื่อให้ weather อัปเดต)
- [x] สุ่มได้ทุกฉาก แล้วรอใน **ForestZone** ข้าง **WaterZone** จนกว่าจะคุยหรือถึงเที่ยงคืน (2026-12-20)
- [x] EditMode: `KappaSpawnSystemTests` — HeavyRain gate, Sunny/Rainy บล็อก, roll fail ไม่โผล่

---

## Behavior

- [x] ใช้ `KappaNpcPlaceholder` (มีใน `ForestZone.unity`; สร้าง runtime ได้ถ้าหาย)
- [x] ตำแหน่ง spawn = **WaterZone + offset** (cache จาก placeholder)
- [x] ผู้เล่นเดินใกล้ → กด **E** (หรือ F) / `InteractionManager`
- [x] **ให้** Cucumber 1 ชิ้นให้กัปปะ (`InventorySystem.RemoveItem`) — ไม่ใช่รับจากกัปปะ
- [x] มีแตงกวา → `KappaBuffSystem.ApplyKappaAtkBuff()` → dialog ขอบคุณ
- [x] ไม่มีแตงกวา → dialog ผิดหวัง → หายเหมือนกัน
- [x] ATK buff **×1.5 (+50%)** นาน **180 วินาที** จาก CSV
- [x] Buff timer HUD (`KappaBuffTimerText` บน Canvas)
- [x] หลังคุย → `SetActive(false)` (despawn)
- [x] Spawn ลองได้ **วันละครั้ง** (เช็กที่ 20:00); ไม่ซ้อนถ้า placeholder ยัง active
- [x] EditMode: E flow → ให้แตงกวา → buff ×1.5 → despawn (`KappaNpcInteractionTests` — ขับ `InteractRoutine` โดยตรง)
- [x] PlayMode: E → ให้แตงกวา → buff → despawn (ForestZone — Manual Play 2026-05-17)

---

## Integration

- [x] `PlayerStats.SetTemporaryAttackMultiplier` / `ResetTemporaryAttackMultiplier`
- [x] `KappaBuffSystem` auto-host (`RuntimeInitializeOnLoadMethod`)
- [x] `KappaSpawnSystem` auto-host + `DontDestroyOnLoad`
- [x] ค่าทั้งหมดจาก `KappaData.csv` (spawn chance, multiplier, duration)
- [x] Debug: `[ContextMenu] Force Spawn Kappa` / `WeatherFungusDebugHotkey` HeavyRain (ฤดูฝน)
- [ ] Save: ไม่เก็บสถานะกัปปะข้าม session (spawn ใหม่ตามกฎทุกคืน — by design)

---

## Tests

| Suite | จำนวน | ครอบคลุม |
|-------|--------|-----------|
| `KappaSpawnSystemTests` | 11 | HeavyRain only, Forest gate, force spawn, duplicate placeholder, midnight roll pass/fail, no double spawn, non-HeavyRain block |
| `KappaBuffSystemTests` | 3 | Apply buff ×1.5, countdown end clears multiplier (EditMode simulates `RunBuffCountdown` end — `Time.deltaTime` = 0) |
| `KappaNpcInteractionTests` | 5 | มี/ไม่มี Cucumber, ลบ item, despawn, ATK buff ผ่าน `KappaBuffSystem.Instance` |

**รวม Kappa EditMode:** **19/19 passed** · **assembly EditMode:** **233/233** (2026-05-17)

---

## Integration checkpoints (สรุป — A6 เสร็จ)

| ชั้น | ผล | หมายเหตุ |
|------|-----|----------|
| EditMode automated | ✅ **19/19** | Spawn + Buff + Interaction |
| Manual Play | ✅ **5/5** | ForestZone runtime, Console ไม่มี error แดง |
| Production | ✅ **alpha-ready** | ไม่แตะ frozen core |

---

## Integration checkpoints (EditMode — automated)

| # | ระบบ | ตรวจ | สถานะ |
|---|------|------|--------|
| 1 | Spawn | `KappaSpawnSystemTests` — gate + roll + no duplicate | ✅ 11/11 |
| 2 | Buff | `KappaBuffSystemTests` — multiplier + clear หลัง countdown | ✅ 3/3 |
| 3 | Interaction | `KappaNpcInteractionTests` — cucumber / no cucumber / despawn | ✅ 5/5 |

---

## Integration checkpoints (Play — manual)

| # | ตรวจ | สถานะ | บันทึก Console (2026-05-17) |
|---|------|--------|---------------------------|
| 1 | โหลด **ForestZone** + **HeavyRain** → กัปปะโผล่ | ✅ | `Kappa spawned at (1.10, 0.00, 0.00)` |
| 2 | กด **E** ใกล้กัปปะ | ✅ | `E pressed near Kappa` |
| 3 | มี Cucumber → dialog | ✅ | `Greetings... I seek a cucumber` |
| 4 | ได้รับ blessing / buff | ✅ | `Ah, a cucumber! You have my blessing` |
| 5 | Kappa despawn | ✅ | object หายจาก Game view; ไม่มี error แดง (font warning เท่านั้น) |

---

## ข้อยกเว้น / หมายเหตุ

- ไม่มี `KappaNpcController.cs` — logic อยู่ที่ `KappaNpc` + `KappaSpawnSystem`
- ระบบกัปปะผูก **HeavyRain** กับ Phase 2/5 (fungus / kappa) — ไม่รื้อ `WeatherSystem` เดิมโดยไม่จำเป็น
- Cucumber ปลูก/ดรอป — ดู Farm + dungeon tables แยก (นอก checklist นี้)

---

## Release smoke (A6)

- [x] EditMode: assembly **233/233**; Kappa suites **19/19**
- [x] Play: ForestZone + spawn + E + Cucumber + blessing + despawn (**5/5**, 2026-05-17)
