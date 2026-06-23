# Farm Enhancement — §C-5b Save & Quit Player Position VERIFY Checkpoint

> **Parent:** [`FarmEnhancement_Integration_Checkpoints.md`](FarmEnhancement_Integration_Checkpoints.md) · [`FarmEnhancement_C5_VERIFY_Checkpoint.md`](FarmEnhancement_C5_VERIFY_Checkpoint.md)
> **Updated:** 2026-05-29 · ✅ **Re-verify OFFICIAL CLOSE (farm tile spot)**

---

## Scope

Save & Quit จากจุดใดก็ตาม → Play อีกครั้ง → **ฮีโร (Hino) อยู่ตำแหน่งเดิม + scene เดิม**

**ช่องว่างเดิม:** ระบบ `PlayerPositionSaveBridge` รองรับ Main / Forest / Lake / CityIndoor แล้ว แต่ **Barn interior** ไม่เก็บ `BarnNavContext` (pen guid + จุดกลับ Main) → โหลดแล้วเด้งกลับ Main

**ไฟล์ใหม่:**
- `PlayerPositionBarnNavPersistBridge.cs` — เก็บ pen guid + main return ใน PlayerPrefs
- `PlayerPositionBarnLateApplyBridge.cs` — re-apply ตำแหน่งใน Barn หลายเฟรม
- `PlayerPositionQuitPersistBridge.cs` — wrapper capture/restore

**Touch (เฉพาะจุด):**
- `PauseMenuSetup` · `SleepMainSaveInvoker` · `ZoneWarpSpawnLateApplyBridge` → `CaptureForSaveQuit()`
- `PlayerPositionRestoreBridge` → `ApplySavedPositionRestore()`

---

## EditMode

- [x] `PlayerPositionBarnNavPersistBridgeTests` — serialize · restore nav · clear เมื่อไม่ใช่ Barn
- [x] Run All regression **942/942** (+3 tests)
- [x] Re-verify round 3: `PlayerPositionSaveBridgeTests` (+1) · EM **1000/1000** (2026-05-29)

**Unity filter:** `PlayerPositionBarnNavPersistBridgeTests|PlayerPositionSaveBridgeTests`

---

## Manual checklist — ✅ ผ่านครบ (มิ้ว sign-off 2026-05-30)

- [x] **Main:** ยืนห่างจาก spawn → ESC Save & Quit → Play → ฮีโรอยู่จุดเดิม
- [x] **Barn interior:** เข้า pen → ยืนจุดใดก็ได้ → Save & Quit → Play → ยังอยู่ใน Barn + pen ถูก + ตำแหน่งเดิม
- [x] **Forest / Lake / CityIndoor:** Save & Quit → Play → ตำแหน่งเดิม (regression)
- [x] **House interior:** Save & Quit → Play → ยังอยู่ในบ้าน (regression)
- [x] §C-5 polish regression (feed toast · ready pen · storage)

**Regression:** EditMode **942/942** · PlayMode **44/44**

---

## 🛑 STOP §C-5b

✅ **OFFICIAL CLOSE 2026-05-30** · EM **942/942** · PM **44/44**  
✅ **Re-verify OFFICIAL CLOSE 2026-05-29** · EM **1000/1000** · PM **44/44** · manual farm tile + house interior (มิ้ว sign-off)

**Re-verify 2026-05-29 (มิ้ว):** Save & Quit ที่จุดขุดดิน Main → Load → ฮีโร่ไม่คืนตำแหน่ง → **แก้แล้วผ่าน**

**Fix (round 3):**
- `PlayerPositionPendingRestoreBridge.cs` (ใหม่) — apply ทันทีเมื่อ Main + player พร้อม; re-apply หลัง `WorldFarmTileSaveBridge.TryApplyPendingToMainScene`
- `PlayerPositionMainLateApplyBridge` — ไม่หยุด restore เร็วเมื่อระยะ &lt; 0.05f; **90** เฟรม @ order 1200
- `PlayerPositionPostSaveLoadRestoreBridge` — delay **45** เฟรม + `TryApplyNow` ก่อน late-apply

**Regression (round 3):** `PlayerPositionSaveBridgeTests` (+1 pending apply test)

**Fix (round 3b — EditMode):** ไม่เรียก `DontDestroyOnLoad` เมื่อ `!Application.isPlaying` · `GameSaveWireBridge.ApplyFromSaveFile` skip ใน EditMode · `WorldFarmTileSaveBridge` ไม่เรียก position restore ใน EditMode

**Fix (round 3c — test isolation):** `RaidCombatPlayerStatsAuthorityTests` ล้าง `Player` tag ค้างจาก `Main.unity` (หลัง `PlayerPositionSaveBridgeTests`) ก่อน assert

### Manual re-check — ✅ ผ่าน (มิ้ว sign-off 2026-05-29)

- [x] Main farm tile: ขุดดิน → ยืนจุดนั้น → Save & Quit → Play → ฮีโร่อยู่จุดเดิม
- [x] Regression house interior (procedural house resume)
- [x] Regression Main spawn / Barn (§C-5b เดิม · 2026-05-30)

**ถัดไป:** **§REG** Farm Enhancement → [`FarmEnhancement_REG_VERIFY_Checkpoint.md`](FarmEnhancement_REG_VERIFY_Checkpoint.md)
