# UI Polish + Onboarding + Dialog — Integration Checkpoints

> **แหล่งอ้างอิง:** [`UI_Polish_Onboarding_Dialog_Design_v3_2.md`](UI_Polish_Onboarding_Dialog_Design_v3_2.md) v3.2  
> **แผน implement:** [`UI_Polish_Implementation_Plan_v1_0.md`](UI_Polish_Implementation_Plan_v1_0.md)  
> **Repo map (Path A):** [`Implementation_Plan_v1_0_Repo_Map.md`](Implementation_Plan_v1_0_Repo_Map.md)  
> **ลำดางานรวม:** [`WORK_Master_Order_After_Hero_v1_0.md`](../Ui%20polish%20and%20onboarding%20design/WORK_Master_Order_After_Hero_v1_0.md) § [4]

---

## กฎ (บังคับทุก §)

- ระบบใหม่ → **ไฟล์ใหม่** · **ห้าม rewrite** ทั้งไฟล์  
- ไฟล์ frozen (`AGENTS.md`) → bridge ใหม่เท่านั้น ยกเว้น approve  
- EditMode → (ถ้ามี) PlayMode manual → **STOP** ก่อน § ถัดไป  
- Baseline regression: EditMode **771** · PlayMode **44** (มิ้ว 2026-05-26)

---

## สถานะภาพรวม

| § | รายการ | สถานะ |
|---|--------|--------|
| **PF** | Pre-Flight (spec + scaffold) | ✅ **OFFICIAL CLOSE** (730/44 มิ้ว) |
| **P1-A** | Item Pickup Popup + trash hero bag | ✅ **OFFICIAL CLOSE** (738/44 มิ้ว) |
| **P1-B** | Interaction Hints [E]/[F] + vitals overlap fix | ✅ **OFFICIAL CLOSE** (771/44 มิ้ว 2026-05-26) |
| **P1-C** | Error UX (modal / toast / inline) | ✅ **OFFICIAL CLOSE** (771/44 มิ้ว 2026-05-26) |
| **P1** | Core UX รวม A+B+C | ✅ **OFFICIAL CLOSE** |
| **P2** | Onboarding OB1–OB5 | ⏳ |
| **P3** | Toast queue · boss · buff cap · TMP | ⏳ |
| **P4** | Building Synergy | ⏳ |
| **P5** | Dialog pool · bridges · events | ⏳ |
| **P6** | Regression + OFFICIAL CLOSE | ⏳ |
| **[4] รวม** | UI Polish + Onboarding | 🔄 **P1 ✅** · ถัดไป **Phase NC** → P2 |

**Scope รอบ 1:** ไม่รวม Design §12–13 + `ProductionItemPickup` (ดู Repo Map)

---

## Pre-Flight — ก่อนโค้ดแรก (~0.5 วัน)

> ไม่มี feature UI ใหม่ — sync spec + scaffold เท่านั้น

| # | รายการ | สถานะ |
|---|--------|--------|
| PF-1 | `Building_Catalog_Data_Spec_v1_0.md` — Synergy **10 คู่** (ไม่ใช่ ≤5) | [x] |
| PF-2 | `BuildingDB.json` — ID ครบ synergy table | [x] `BuildingSynergyBuildingIdValidationTests` |
| PF-3 | `EquipmentPanel.cs` — `[Obsolete]` + disabled ทุก scene | [x] Obsolete · ไม่มี reference ใน `.unity` scenes |
| PF-4 | `GameHUD.cs` — `[Obsolete]` + `disableLegacyHudRoot` เดิม | [x] Obsolete · ไม่มี reference ใน `.unity` scenes |
| PF-5 | `GameSaveFile.cs` — onboarding fields | [x] |
| PF-6 | `UIManager.RegisterGate` + `UiGateCondition.cs` | [x] skeleton |

**Gate Pre-Flight**

- [x] PF-1–PF-6 ครบ (code)
- [x] EditMode **730/730** · PlayMode **44/44** (มิ้ว)

**🎉 STOP Pre-Flight OFFICIAL CLOSE** — **§P1-A/B/C ✅** · ถัดไป **Phase NC** → P2

---

## §P1 — Core UX Feedback (~2–3 วัน)

### P1-A — Item Pickup Popup ✅ OFFICIAL CLOSE (2026-05-24)

**ไฟล์ใหม่**

| ไฟล์ | บทบาท |
|------|--------|
| `ItemPickupPopup.cs` | UI ลอย + stack |
| `ItemPickupPopupUiRules.cs` | rarity / BossHeart / bag full |
| `ItemPickupPopupLayoutRules.cs` | layout |
| `ItemPickupNotifyBridge.cs` | API เรียกจาก gameplay |
| `FarmHarvestItemPickupBridge.cs` | harvest → hero bag + popup |
| `TrashPanelHeroBagBridge.cs` | ถังขยะ → hero bag (I) |
| `ItemPickupPopupUiRulesTests.cs` | 6 tests |
| `TrashPanelHeroBagBridgeTests.cs` | 2 tests |

**Touch (surgical):** `DungeonItemPickup.cs` · `FarmPlotHeroBagBridge.cs` · `FarmPlotWorldInteract.cs` · `FarmSystem.cs` · `TrashPanel.cs` (ไม่ใช่ `DungeonSystem` / `FarmInteraction` โดยตรง)

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| P1-A.1 | Rarity colors ถูกต้อง | [x] | ✅ มิ้ว |
| P1-A.2 | BossHeart แยกจาก normal | [x] | ✅ มิ้ว |
| P1-A.3 | กระเป๋าเต็ม → warning branch | [x] | ✅ มิ้ว |
| P1-A.4 | หลายชิ้นพร้อมกัน → stack ไม่ทับ | [x] | ✅ ดันเจียน/ฟาร์ม |
| P1-A.fix | ถังขยะ Main ทิ้งจาก hero bag (I) | [x] | ✅ มิ้ว |

**Gate §P1-A**

- [x] P1-A.1–A.4 + fix ครบ
- [x] EditMode **738/738** · PlayMode **44/44** (มิ้ว)

**🎉 STOP §P1-A OFFICIAL CLOSE** — ถัดไป **§P1-B** (Interaction Hints)

---

### P1-B — Interaction Hints [E]/[F] ✅ OFFICIAL CLOSE (2026-05-26)

**ไฟล์ใหม่ (หลัก):** `InteractionHintUI.cs` · `InteractionHintRegistry.cs` · `InteractionHintUiRules.cs` · `InteractionHintLabelRules.cs` · `InteractionHintNpcNameRules.cs` · `InteractionHintCraftingStationBridge.cs` · `InteractionHintCraftingStationProximityRules.cs` · `InteractionHintGiftNpcBridge.cs` · `InteractionHintGiftNpcBridgeScopeRules.cs` · `InteractionHintGiftNpcProximityRules.cs` · `IInteractionHintNpcTitleProvider.cs` · `InteractionHintSuppressRules.cs` · `InteractionHintLayoutRules.cs` · `InputKeyLabelBridge.cs` · `DungeonGateSceneRules.cs` · `DungeonGateSceneSuppressBridge.cs` · `RaidCombatRuntimeHudVisibilityRules.cs` · `PlayerVitalsHudPresenceRules.cs` · `ShopInteriorServiceNpcPlacementRules.cs` · `ShopInteriorServiceNpcPlacementBridge.cs` · `ShopInteriorLegacyFloatingPromptSuppressRules.cs` · `ShopInteriorLegacyFloatingPromptSuppressBridge.cs` · tests

**Touch (surgical):** `InteractionManager.cs` · `TrashPanel.cs` · `FishingSpot.cs` · `DungeonGate.cs` · `MapZoneManager.cs` · `ShopInteriorDoor.cs` · `NpcShopMerchantNpc.cs` · `PlayerVitalsGlobalHudRules.cs` · `PlayerVitalsGlobalHudBridge.cs` · `RaidCombatPlayerHudBridge.cs` · `WildMushroomPersistenceHardeningTests.cs` (SetUp ลบ `DailyCycleSystem` leak — test isolation)

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| P1-B.1 | Hint ใหญ่ + ชื่อ NPC (ร้าน/บ้านไม่ spawn NPC ตามแผน) | [x] | ✅ มิ้ว |
| P1-B.1b | Forge Master `[H] Craft gear` | [x] | ✅ Main |
| P1-B.2 | Hint ซ่อนเมื่อ panel เปิด | [x] | ✅ มิ้ว |
| P1-B.3 | Key label PC [E]/[F] | [x] | ✅ Lake |
| P1-B.4 | OB-T07 / OB-T08 | [x] | ✅ มิ้ว |
| P1-B.5 | ห้ามเข้า Dungeon นอก ForestZone | [x] | ✅ มิ้ว |
| P1-B.6 | HP/STA ไม่ซ้อน (Dungeon / City siege) · โซนอื่นโชว์ตามปกติ | [x] | ✅ มิ้ว |
| P1-B.7 | Pharmacy/Cake `[F] Give gift` · Wedding/Construction hint กล่อง · ซ่อน label เหลือง legacy ในร้าน | [x] | ✅ มิ้ว |
| P1-B.8 | WildMushroom / Sleep แยกจาก P1-B — regression ไม่ปน (EM 781) | [x] | ✅ มิ้ว |

**Gate §P1-B**

- [x] P1-B.1–B.8 + manual ครบ
- [x] EditMode **781/781** · PlayMode **44/44** (มิ้ว 2026-05-26)

**🎉 STOP §P1-B OFFICIAL CLOSE** — ถัดไป **§P1-C** (Error UX)

---

### P1-C — Error UX ✅ OFFICIAL CLOSE (2026-05-26)

**ไฟล์ใหม่:** `ErrorModalController.cs`, `ErrorToastBridge.cs`, `ErrorModalRules.cs`, `ErrorToastRules.cs`, `ErrorInlineFeedbackRules.cs`, `ErrorModalData.cs`, `SaveSystemErrorNotifyBridge.cs`, `SaveSystemSavePayloadParseRules.cs`, `SaveLoadStartupErrorBridge.cs`, `DungeonItemPickupHeroBagBridge.cs`, `CraftingStationWorldMarkerBridge.cs`, `CraftingStationWorldMarkerRules.cs`, `P1CManualTestGrantBridge.cs`, `ErrorUxManualTestEditorMenu.cs`, `ErrorUxP1CTests.cs`, `DungeonItemPickupHeroBagBridgeTests.cs`  
**Touch (จุดเล็ก):** `UIManager.cs`, `PauseMenuSetup.cs`, `SleepMainSaveInvoker.cs`, `NpcShopPanel.cs`, `NpcCraftUnifiedPanelContentBridge.cs`, `NpcCraftUpgradePanel.cs`, `CraftStationResultToastNotifyBridge.cs`, `FarmSystem.cs`, `DungeonItemPickup.cs` — **ไม่แตะ SaveSystem / GameBootstrapper**

| # | Checkpoint | E-T / test | Manual |
|---|------------|------------|--------|
| P1-C.1 | Save fail → modal + retry (EN) | E-T01 [x] | [x] มิ้ว — Save Failed / Retry / Cancel |
| P1-C.2 | Load fail → modal 2 ปุ่ม (EN) | E-T02 [x] | [x] มิ้ว — Load Failed / Retry / Start New |
| P1-C.3 | Gold ไม่พอ → soft toast (EN) | E-T03 [x] | [x] มิ้ว |
| P1-C.4 | Buy disabled + inline (EN) | E-T04 [x] | [x] มิ้ว |
| P1-C.5 | Bag full → soft toast (EN) | E-T05 [x] | [x] มิ้ว — shop/craft + dungeon block |
| P1-C.6 | Stamina 0 → soft toast (EN) | E-T06 [x] | [x] มิ้ว |

**Copy (EN):** `ErrorModalRules` · `ErrorToastRules` · `ErrorInlineFeedbackRules`

**Debug (Editor):** `FantasyMerchant → Debug → P1-C` — save/load test · Grants (gold / bag / food / stamina)

**Gate §P1-C**

- [x] P1-C.1–C.6 manual + E-T01–E-T06 ครบ (มิ้ว 2026-05-26)
- [x] Dungeon bag full → เก็บไม่ได้ + toast (`DungeonItemPickupHeroBagBridge`)
- [x] EditMode **771/771** · PlayMode **44/44**

**🎉 STOP §P1-C OFFICIAL CLOSE** — ถัดไป **Phase NC**

**Gate Phase 1 (P1-A + P1-B + P1-C)**

- [x] P1-A/B/C ครบ
- [x] EditMode **771/771** · PlayMode **44/44** (มิ้ว 2026-05-26)

**🎉 STOP §P1 OFFICIAL CLOSE** — ถัดไป **Phase NC** (อย่าเริ่ม P2 ก่อน NC sign-off)

---

## §P2 — Onboarding Core (~3–4 วัน)

### P2-A — §OB1 First Session

**ไฟล์ใหม่:** `WelcomeModal.cs`, `CoachMarkSystem.cs`, `HighlightOverlay.cs`, `OnboardingSaveBridge.cs`  
**Touch:** `TutorialOverlay.cs` (wire หรือ disable — surgical)

| # | Test | Manual |
|---|------|--------|
| OB-T01 | Welcome ครั้งแรก | [ ] |
| OB-T02 | ครั้งที่ 2 ไม่ขึ้น | [ ] |
| OB-T03 | Coach step แปลงฟาร์ม | [ ] |
| OB-T14 | Load กลาง step 3 → resume | [ ] |

**🛑 STOP §P2-A**

---

### P2-B — §OB2 Gatekeeper

**ไฟล์ใหม่:** `ProgressiveUIGatekeeper.cs`, `LockedPanelModal.cs`  
**Touch:** `UIManager.cs` — implement `RegisterGate` (FIX-1: Phase → GamePhaseManager · Day/Progress → Gatekeeper)

| Panel key (runtime) | Unlock |
|---------------------|--------|
| `HeroActiveInventoryPanel` | วัน 1 |
| `NpcShopPanel` | วัน 2 |
| `EconomyDashboard` | วัน 3 |
| `HeroActiveSwapPanel` | วัน 3 หรือ hero Lv.2 |
| `RelationshipPanel` | วัน 5 |
| `HouseWardrobePanel` | วัน 7 |
| City building place | **Phase 2 only** (ไม่ gate ซ้ำ) |

| # | Test | Manual |
|---|------|--------|
| OB-T04 | [L] วัน 1 locked | [ ] |
| OB-T05 | [L] วัน 3 เปิด | [ ] |
| OB-T11 | Phase gate ไม่ผ่าน Gatekeeper | [ ] |
| OB-T12 | Day gate ไม่ถูก Phase override | [ ] |

**🛑 STOP §P2-B**

---

### P2-C — §OB3 Phase Unlock Popup

**ไฟล์ใหม่:** `PhaseUnlockPopup.cs`  
**Touch:** `GamePhaseManager.cs` — event surgical 1 จุด

| # | Test | Manual |
|---|------|--------|
| OB-T06 | Phase 1→2 popup | [ ] |
| OB-T15 | ForcePhase3 + gatekeeper sync | [ ] |

**🛑 STOP §P2-C**

---

### P2-D — §OB5 Day Curve + JSON

**ไฟล์ใหม่:** `DayUnlockCurveSystem.cs`, `OnboardingEventBus.cs`, `OnboardingData.json`

| # | Test | Manual |
|---|------|--------|
| OB-T09 | วัน 10 = แนะนำ Phase 2 · building ยังตาม Phase gate | [ ] |
| OB-T10 | Load วัน 8 · unlock คงอยู่ | [ ] |
| OB-T13 | ลบ profile → isFirstSession จาก GameSaveFile | [ ] |

**Gate Phase 2**

- [ ] OB-T01–T15 ผ่าน (ยกเว้นที่ต้อง P1/P3)  
- [ ] EditMode baseline ผ่าน  

**🛑 STOP §P2**

---

## §P3 — Game Feel (~2–3 วัน)

### P3-A — ToastQueueManager

**ไฟล์ใหม่:** `ToastQueueManager.cs`  
**Migrate:** `HeroLevelUpToastBridge`, `CraftStationResultToastBridge`, `HeroSelectLockedHintPopupBridge`, `UtilityBottomLeftNoticePanel`, `ErrorToastBridge`

| # | Checkpoint | EditMode |
|---|------------|----------|
| P3-A.1 | P0 ตัด P3 | [ ] |
| P3-A.2 | P3 คิวหลัง P1 | [ ] |
| P3-A.3 | 5 toast ไม่ทับ | [ ] |
| P3-A.4 | migrate ไม่พัง | [ ] |

**🛑 STOP §P3-A**

---

### P3-B — Boss Victory Panel

**ไฟล์ใหม่:** `BossVictoryPanel.cs`  
**Touch:** `BossHeartManager.cs` (surgical)

- [ ] PlayMode: boss ตาย → panel + dialog pool  
- [ ] ปิด panel → gameplay ปกติ  

**🛑 STOP §P3-B**

---

### P3-C — Buff Stack Cap Dialogue

**ไฟล์ใหม่:** `BuffStackCapDialogue.cs`  
**Touch:** bridge ใหม่จาก `BuildingCityBuffAggregateRules` / placement (ไม่ใช่ AmusementBuffSystem)

- [ ] AM001 cap dialogue  
- [ ] AM003 cap dialogue  
- [ ] stack &lt; cap → ไม่ขึ้น  

**🛑 STOP §P3-C**

---

### P3-D — DialoguePanel TMP

**Touch:** `DialoguePanel.cs` — Text → TMP surgical

- [ ] Font ตรง panel อื่น  
- [ ] `DialogueSystemTests` ผ่าน  

**Gate Phase 3**

- [ ] P3-A–D ครบ  
- [ ] PlayMode **44** ผ่าน  

**🛑 STOP §P3**

---

## §P4 — Building Synergy (~3–4 วัน)

### P4-A — `SynergyPairs.json`

- [ ] JSON parse ผ่าน  
- [ ] ทุก ID ตรง BuildingDB  
- [ ] SY009 rare flag  

**🛑 STOP §P4-A**

---

### P4-B — `BuildingSynergySystem.cs`

**Touch:** `BuildingSystem` via `BuildingSynergyPlacementBridge.cs` (ใหม่) — ไม่ใช่ CityBuildingSystem

- [ ] Activate ระยะ ≤5 tiles  
- [ ] ไม่ activate ไกล  
- [ ] ขาย/พัง → deactivate  
- [ ] SY009 ทะลุ cap ตามสเปก  
- [ ] 10 คู่ค่า bonus ถูก  

**🛑 STOP §P4-B**

---

### P4-C — `SynergyNotificationUI.cs`

- [ ] PlayMode: วางคู่ → notification + glow  
- [ ] ขาย → deactivate UI  
- [ ] Rare synergy note  

**🛑 STOP §P4-C**

---

### P4-D — `BuildingInfoPanel` extend

- [ ] Tab Synergy active/inactive  
- [ ] ไม่ break building buff / P2 tests  

**Gate Phase 4**

- [ ] P4-A–D ครบ  

**🛑 STOP §P4**

---

## §P5 — Dialog + Bridges (~3–4 วัน)

| § | รายการ | สถานะ |
|---|--------|--------|
| P5-A | `DialogueData.json` + `HeroSpeechPool.json` + `SystemDialogData.json` | [ ] |
| P5-B | `HeroSpeechBubble.cs` | [ ] |
| P5-C | AM007 night income → `PassiveIncomeSystem` bridge + toast | [ ] |
| P5-D | AM009 → tourism/summary bridge | [ ] |
| P5-E | `WorldEventNotification.cs` | [ ] |
| P5-F | `NPCRelationshipMilestone.cs` | [ ] |

**🛑 STOP §P5**

---

## §P6 — Regression & OFFICIAL CLOSE (~1–2 วัน)

### P6-A — OB-T01–T15 + E-T01–T06

รันครบตาม Plan Phase 6 tables

### P6-B — Baseline

- [ ] EditMode **729+** (หลังเพิ่ม test ใหม่)  
- [ ] PlayMode **44**  

### P6-C — เอกสาร + AGENTS

- [ ] ตารางนี้ติ๊ก OFFICIAL CLOSE  
- [ ] `AGENTS.md` — frozen list ไฟล์ใหม่ที่ stable (หลังมิ้ว sign-off)

---

## 🏁 UI Polish + Onboarding — OFFICIAL CLOSE

**รอ:** P6 ครบ + manual sign-off (miu)

```
วันที่ปิด: ___________
EditMode: ___/___
PlayMode: 44/44
```

**ถัดไป (MVP+):** Design §12–13 · `ProductionItemPickup` · controller/mobile hints

---

*อัปเดต: 2026-05-24 · Path A · §P1-A OFFICIAL CLOSE · ห้ามข้าม STOP ระหว่าง §*
