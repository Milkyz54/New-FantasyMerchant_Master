# UI Polish — §P2-A slice 2 CoachMark VERIFY

> **Parent:** [`UI_Polish_P2A_ENTRY_Scope_Checkpoint.md`](UI_Polish_P2A_ENTRY_Scope_Checkpoint.md) (✅ CLOSED)  
> **สถานะ:** ✅ **OFFICIAL CLOSE** (2026-06-03) — EditMode **1042** · PlayMode **44** · manual ครบ + auto-dismiss มิ้ว

---

## ไฟล์ใหม่

| ไฟล์ | บทบาท |
|------|--------|
| `OnboardingCoachMarkCopyRules.cs` | EN copy 10 steps |
| `OnboardingCoachMarkStepRules.cs` | dismiss vs gameplay triggers |
| `OnboardingCoachMarkFlowRules.cs` | gate หลัง ENTRY |
| `CoachMarkTargetResolveRules.cs` | spotlight targets |
| `HighlightOverlay.cs` | dim + tooltip + ring |
| `CoachMarkSystem.cs` | step runner |
| `CoachMarkRuntimeBridge.cs` | schedule หลัง load / Welcome / ENTRY |
| `CoachMarkAdvanceBridge.cs` | advance จาก E / plant / dungeon |
| `CoachMarkSceneListenBridge.cs` | dungeon scene load |
| `OnboardingCoachMarkFlowRulesTests.cs` | EditMode 3 tests |

**Touch (surgical):** `OnboardingSaveBridge` (coach step ids) · `InteractionManager` (notify E) · `FarmPlotWorldInteract` (notify planted) · `OnboardingEntryRuntimeBridge` · `WelcomeModal` · `OnboardingGameSaveWireBridge` · `InteractionHintSuppressRules`

---

## Coach steps (10)

| Step | เนื้อหา | Trigger |
|------|--------|---------|
| 1 | แนะนำฟาร์ม + ไป Trade Zone | เข้า **CityIndoor** / City zone |
| 2 | Seed Shop + Materials Shop | เปิด `NpcShopPanel` |
| 3 | สวมเครื่องมือ [I] + RMB | equip **FarmTool** (RMB) |
| 4 | ขุดดิน — Hoe + [E] | สวม Hoe |
| 5 | เลือกเมล็ด — RMB ใน bag | `ActiveSeedStore` |
| 6 | ปลูก — [E] ที่แปลง | [E] `WorldFarmTile` / `FarmPlotWorldInteract` |
| 7 | รอเติบโต | Got it |
| 8 | ดันเจี้ยน | `DungeonEntrance` zone หรือเข้า `Dungeon` |
| 9 | ขายของ NPC | Got it |
| 10 | หนี้อาแปะ | Got it |

Persistence: `coach_step_1` … `coach_step_10` + `coach_mark_complete`

**Fix (UI):** dim overlay `raycastTarget = false` → กด Sleep/Close ได้ระหว่าง CoachMark

**Fix (EditMode):** `SleepEditModeTestIsolationRules` + `SleepSequence` ไม่ผูก summary กับ `CoachMarkHighlightCanvas` → `SleepSaveOrderingTests` ไม่ timeout

**Fix (runtime step 4–6):** ขุดดิน → advance Step 4 · ปลูก (save step 4–6 catch-up) → advance Step 7 · resync `activeStep` กับ save

**Crop detail:** LMB → `FarmCropDetailPopupController` (popup กลางจอ + Close)

**Fix auto-dismiss (2026-06-03):** `CoachMarkTradeZoneAdvanceRules` · `CoachMarkDismissStepAdvanceRules` · `CoachMarkDismissStepAdvanceBridge` · `CoachMarkMapZoneEnterAdvanceBridge` · `NotifyFarmToolEquipped` · step 8 @ `DungeonEntrance`

### 2026-12-25 · กล่องหายเองและปุ่ม Skip (คำสั่ง owner หลังลองเล่น)

- กล่องแต่ละข้ออยู่ 5 วินาที ข้อความยาวอยู่ได้ถึง 8 วินาที (`CoachMarkHintRules.Seconds`) นับด้วยเวลาในเกม หยุดเกมแล้วเวลาไม่เดิน
- กล่องหาย **ไม่ได้** แปลว่าผ่านข้อนั้น ข้อยังรอการกระทำตามตารางด้านบน ยกเว้นข้อ 10 ซึ่งจบเมื่ออ่าน
- `Skip tutorial` ปิดกล่องทั้งหมดและจำไว้ในเซฟด้วย `coach_hints_off` ลำดับข้อเดินต่อเบื้องหลัง เพราะร้านวันแรกเปิดได้ด้วยข้อ 2 (`ProgressiveUIGatekeeperOnboardingBypassRules`)
- กล่องวาดใหม่ด้วยชุด `PixelUi` สูงพอดีข้อความ
- เทส: `CoachMarkHintRulesTests` · `CoachMarkHintPlayModeTests`

---

## Manual

- [x] **OB-T03:** ปลูก → CoachMark ข้าม Step 7 (มิ้ว 2026-06-03 · รูป #3 ถึง Step 8 dungeon)
- [x] **OB-T14:** Save หลัง Step 2 → Load resume Step 3
- [x] Sleep/Close ระหว่าง CoachMark
- [x] **Crop detail popup:** LMB → `FarmCropDetailPopupController`
- [x] **Commerce→Farm:** แปลงคงอยู่ — [`UI_Polish_WorldFarmTile_ZonePersist_VERIFY_Checkpoint.md`](UI_Polish_WorldFarmTile_ZonePersist_VERIFY_Checkpoint.md)
- [x] **Auto-dismiss:** step 1 CityIndoor · step 2 เปิดร้าน · step 3 RMB Hoe · step 8 ประตู dungeon (มิ้ว 2026-06-03)

## EditMode

- [x] CoachMark + dismiss + trade-zone tests
- [x] **1042/1042** · PlayMode **44/44** (มิ้ว 2026-06-03)

## 🎉 STOP §P2-A slice 2 — OFFICIAL CLOSE

**ถัดไป:** [`UI_Polish_P2B_Gatekeeper_Scope_Checkpoint.md`](UI_Polish_P2B_Gatekeeper_Scope_Checkpoint.md)
