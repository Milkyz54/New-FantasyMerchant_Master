# UI Polish + Onboarding + Dialog — Integration Checkpoints

> **แหล่งอ้างอิง:** [`UI_Polish_Onboarding_Dialog_Design_v3_2.md`](UI_Polish_Onboarding_Dialog_Design_v3_2.md) v3.2  
> **แผน implement:** [`UI_Polish_Implementation_Plan_v1_0.md`](UI_Polish_Implementation_Plan_v1_0.md)  
> **Repo map (Path A):** [`Implementation_Plan_v1_0_Repo_Map.md`](Implementation_Plan_v1_0_Repo_Map.md)  
> **ลำดางานรวม:** [`WORK_Master_Order_After_Hero_v1_0.md`](../Ui%20polish%20and%20onboarding%20design/WORK_Master_Order_After_Hero_v1_0.md) § [4]  
> **📊 Dashboard:** [`UI_Polish_Integration_Dashboard.md`](UI_Polish_Integration_Dashboard.md)  
> **🔄 Handoff (สลับบัญชี Cursor):** [`UI_Polish_Cursor_Account_Handoff.md`](UI_Polish_Cursor_Account_Handoff.md)

---

## กฎ (บังคับทุก §)

- ระบบใหม่ → **ไฟล์ใหม่** · **ห้าม rewrite** ทั้งไฟล์  
- ไฟล์ frozen (`AGENTS.md`) → bridge ใหม่เท่านั้น ยกเว้น approve  
- EditMode → (ถ้ามี) PlayMode manual → **STOP** ก่อน § ถัดไป  
- Baseline regression: EditMode **1005+** (หลัง Farm [5b]) · PlayMode **44**

---

## สถานะภาพรวม

| § | รายการ | สถานะ |
|---|--------|--------|
| **PF** | Pre-Flight (spec + scaffold) | ✅ **OFFICIAL CLOSE** (730/44 มิ้ว) |
| **P1-A** | Item Pickup Popup + trash hero bag | ✅ **OFFICIAL CLOSE** (738/44 มิ้ว) |
| **P1-B** | Interaction Hints [E]/[F] + vitals overlap fix | ✅ **OFFICIAL CLOSE** (771/44 มิ้ว 2026-05-26) |
| **P1-C** | Error UX (modal / toast / inline) | ✅ **OFFICIAL CLOSE** (771/44 มิ้ว 2026-05-26) |
| **P1** | Core UX รวม A+B+C | ✅ **OFFICIAL CLOSE** |
| **P2** | Onboarding OB1–OB5 | ✅ **P2-A–D CLOSED** (OB-T14/gate ถ้ามี) |
| **P3** | Toast queue · boss · buff cap · TMP · NS social | ✅ **OFFICIAL CLOSE** (1074/44 มิ้ว 2026-06-03) |
| **P4** | Building Synergy | ✅ **OFFICIAL CLOSE** (P4-A–D · มิ้ว **ปิดจากรูป manual เดิม** 2026-06-03) |
| **P5** | Dialog pool · bridges · events | ✅ **OFFICIAL CLOSE** (P5-A–F · 1142/44) |
| **P6** | Regression + OFFICIAL CLOSE | ✅ **OFFICIAL CLOSE** (1142/44 batch · 2026-06-23) |
| **NC** | World Navigation & Collision | 🔄 code ✅ · manual ค้าง · **⏸ เลื่อนท้ายสุด** (มิ้ว 2026-05-29) |
| **[4] รวม** | UI Polish + Onboarding | 🎉 **P1–P6 ✅ OFFICIAL CLOSE** (2026-06-23) · NC ⏸ |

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

> **Audit (กันทำซ้ำ):** [`UI_Polish_P2_Onboarding_AUDIT_Checkpoint.md`](UI_Polish_P2_Onboarding_AUDIT_Checkpoint.md)  
> **อย่าทำซ้ำ:** P1-A pickup · P1-B hints (**OB-T07/T08 ปิดแล้ว**) · P1-C error UX

### P2-A — §OB1 First Session

**Slice 1 ✅ OFFICIAL CLOSE (2026-05-29):** save + welcome + hint block  
**ไฟล์:** `OnboardingSaveBridge` · `WelcomeModal` · `OnboardingWelcomeUiBlockRules` · `OnboardingLegacyTutorialSuppressBridge` · tests  
**Manual:** OB-T01/T02 ✅ — [`UI_Polish_P2A_OB1_VERIFY_Checkpoint.md`](UI_Polish_P2A_OB1_VERIFY_Checkpoint.md)

**P2-A-ENTRY ✅ OFFICIAL CLOSE (2026-06-03):** Title (`New Game` / `Play The Old One`) → Hero → **Character create** → Main · black backdrop  
**ไฟล์ใหม่:** `OnboardingEntryFlowRules` · `OnboardingEntrySaveSlotBridge` · `OnboardingTitleScreenModal` · `OnboardingHeroCreateModal` · `OnboardingCharacterCreateModal` · `OnboardingCharacterCreateSaveBridge` · `OnboardingCharacterHairColorPlayerOverlayBridge` · `OnboardingEntryWorldBackdropRules` · `OnboardingEntryWorldBackdropBridge` · `OnboardingEntryRuntimeBridge` · tests (7)  
**Touch:** `OnboardingSaveBridge` · `GameSaveFile` · `OnboardingGameSaveWireBridge` · `OnboardingWelcomeUiBlockRules` · `PauseMenuSetup` · `FarmDecorationPanelInputBridge`  
**Checkpoint:** [`UI_Polish_P2A_ENTRY_Scope_Checkpoint.md`](UI_Polish_P2A_ENTRY_Scope_Checkpoint.md)

| # | Test | Manual |
|---|------|--------|
| OB-T01 | Welcome (slice 1) · ไม่ซ้อน hint | [x] มิ้ว 2026-05-29 |
| OB-T02 | Save/Load ไม่ขึ้น Welcome ซ้ำ | [x] มิ้ว 2026-05-29 |
| ENTRY-1 | New game → Title → Hero → **Character** → Main | [x] มิ้ว 2026-06-03 |
| ENTRY-2 | Existing profile → Title options | [x] มิ้ว 2026-06-03 |
| ENTRY-3 | `Play The Old One` → load old save | [x] มิ้ว 2026-06-03 |
| ENTRY-4 | Character create · Hair/Hair Color · Tab/hotkey block | [x] มิ้ว 2026-06-03 |
| OB-T03 | Coach step แปลงฟาร์ม | [x] มิ้ว 2026-06-03 |
| OB-T14 | Load กลาง step 3 → resume | [x] มิ้ว 2026-06-03 |

**P2-A slice 2 ✅ OFFICIAL CLOSE (2026-06-03):** CoachMark 10 steps · crop popup · zone persist · **auto-dismiss มิ้ว**  
**Checkpoint:** [`UI_Polish_P2A_CoachMark_VERIFY_Checkpoint.md`](UI_Polish_P2A_CoachMark_VERIFY_Checkpoint.md) · [`UI_Polish_WorldFarmTile_ZonePersist_VERIFY_Checkpoint.md`](UI_Polish_WorldFarmTile_ZonePersist_VERIFY_Checkpoint.md)

**EditMode:** **1042/1042** · **PlayMode:** **44/44** (มิ้ว 2026-06-03)

**🎉 STOP §P2-A OFFICIAL CLOSE** (slice 1 + ENTRY + CoachMark + farm UX)

**ถัดไป §P2-B:** [`UI_Polish_P2B_Gatekeeper_Scope_Checkpoint.md`](UI_Polish_P2B_Gatekeeper_Scope_Checkpoint.md)

---

### P2-B — §OB2 Gatekeeper ✅ OFFICIAL CLOSE (2026-06-03)

**ไฟล์ใหม่:** `ProgressiveUIGatekeeperRules.cs` · `ProgressiveUIGatekeeper.cs` · `LockedPanelModal.cs` · `ProgressiveUIGatekeeperRegisterBridge.cs` · `ProgressiveUIGatekeeperPanelOpenBridge.cs` · `ProgressiveUIGatekeeperRulesTests.cs` (3)  
**Touch (surgical):** `UiGateCondition.cs` · `UIManager.RegisterGate` · `EconomyDashboardToggleBridge` · `HeroActiveSwapPanel` · `RelationshipPanel` · `NpcShopPanel.Open` · `HouseWardrobePanel.Open`  
**Checkpoint:** [`UI_Polish_P2B_Gatekeeper_Scope_Checkpoint.md`](UI_Polish_P2B_Gatekeeper_Scope_Checkpoint.md)

| Panel key (runtime) | Unlock |
|---------------------|--------|
| `HeroActiveInventoryPanel` ([I]) | วัน 1 — **ไม่ gate** |
| `NpcShopPanel` | วัน 2 |
| `EconomyDashboard` ([L]) | วัน 3 (`EconomyDashboardProgressiveDayGateBridge`) |
| `HeroActiveSwapPanel` ([J]) | วัน 3 หรือ hero Lv.2 |
| `RelationshipPanel` ([R]) | วัน 5 |
| `HouseWardrobePanel` | วัน 7 |
| City building place | **Phase 2 only** (ไม่ gate ซ้ำ) |

| # | Test | EditMode | Manual |
|---|------|----------|--------|
| Rules | day / hero-swap OR | [x] 3 tests | — |
| OB-T04 | [L] วัน 1 locked | [x] | [x] มิ้ว |
| OB-T05 | [L] วัน 3 เปิด | [x] | [x] มิ้ว |
| OB-T11 | [J] hero Lv.2 | [x] | [x] มิ้ว |
| Extra NPC / [I] | day curve + coach step 2 | [x] | [x] มิ้ว |
| Regression | Run All | [x] **1045/1045** · PlayMode **44/44** | — |

**🎉 STOP §P2-B OFFICIAL CLOSE**

---

### P2-C — §OB3 Phase Unlock Popup ✅ OFFICIAL CLOSE (2026-06-03)

**ไฟล์ใหม่:** `PhaseUnlockPopupCopyRules.cs` · `PhaseUnlockPopup.cs` · `PhaseUnlockPopupListenBridge.cs` · tests  
**MikChang fix:** [`UI_Polish_MikChangShop_HeroBag_VERIFY_Checkpoint.md`](UI_Polish_MikChangShop_HeroBag_VERIFY_Checkpoint.md) ✅

| # | Test | Manual |
|---|------|--------|
| OB-T06 | Phase 1→2 (วาง UT001+UT002) | [x] มิ้ว |
| OB-T15 | Force Phase 3 popup | [x] มิ้ว |

**Checkpoint:** [`UI_Polish_P2C_PhasePopup_Scope_Checkpoint.md`](UI_Polish_P2C_PhasePopup_Scope_Checkpoint.md)

**🎉 STOP §P2-C OFFICIAL CLOSE**

---

### P2-D — §OB5 Day Curve + JSON ✅ OFFICIAL CLOSE (2026-06-03)

**Checkpoint:** [`UI_Polish_P2D_DayCurve_Scope_Checkpoint.md`](UI_Polish_P2D_DayCurve_Scope_Checkpoint.md)

**Fix รูป 5:** Phase popup ไม่ทับ title — `PhaseUnlockPopupShowRules` + New Game reset

| # | Test | Manual |
|---|------|--------|
| OB-T09 | Phase 2 modal (แทน toast วัน 10) | [x] มิ้ว |
| OB-T10 | Load วัน 8 · Hero swap | [x] มิ้ว |
| OB-T13 | New game / Welcome | [x] มิ้ว |

**EditMode:** **1055/1055** · PlayMode **44/44**

**🎉 STOP §P2-D OFFICIAL CLOSE**

**Gate Phase 2**

- [ ] OB-T01–T15 ผ่าน (ยกเว้นที่ต้อง P1/P3)  
- [ ] EditMode baseline ผ่าน  

**🛑 STOP §P2**

---

## §P3 — Game Feel (~2–3 วัน)

### P3-A — ToastQueueManager ✅ OFFICIAL CLOSE (2026-06-03)

**Checkpoint:** [`UI_Polish_P3A_ToastQueue_Scope_Checkpoint.md`](UI_Polish_P3A_ToastQueue_Scope_Checkpoint.md)

| # | Checkpoint | Manual |
|---|------------|--------|
| P3-A.1–4 | EditMode 4 tests + ToastQueue | [x] |
| Error toast | gold / bag full | [x] มิ้ว |
| Craft kit | Shift+C/F/W + Debug menu | [x] มิ้ว |
| Craft toast + scroll | H panel overlay + list scroll | [x] มิ้ว |

**EditMode:** **1060/1060** · PlayMode **44/44**

**🎉 STOP §P3-A OFFICIAL CLOSE**

---

### P3-B — Boss Victory Panel ✅ OFFICIAL CLOSE (2026-06-03)

**Checkpoint:** [`UI_Polish_P3B_BossVictory_Scope_Checkpoint.md`](UI_Polish_P3B_BossVictory_Scope_Checkpoint.md)

| # | Checkpoint | Manual |
|---|------------|--------|
| Victory panel | floor clear + hero line | [x] มิ้ว |
| Continue | panel ปิด · ขึ้นบันไดได้ | [x] มิ้ว |

**EditMode:** **1082/1082** · PlayMode **44/44**

**🎉 STOP §P3-B OFFICIAL CLOSE**

---

### P3-C — Buff Stack Cap Dialogue ✅ OFFICIAL CLOSE (2026-06-06)

**Checkpoint:** [`UI_Polish_P3C_BuffStackCap_Scope_Checkpoint.md`](UI_Polish_P3C_BuffStackCap_Scope_Checkpoint.md)

| # | Checkpoint | Manual |
|---|------------|--------|
| P3-C.1–2 | rules + dialogue + notify bridge | [x] |
| P3-C.3 | AM001×4 · AM003×3 · Carousel×4 dialogue | [x] มิ้ว |
| P3-C.4 | stack &lt; cap → ไม่ขึ้น | [x] มิ้ว |
| Gate | เก็บ building → [I] · Hint [E] ทุกโซน · Season HUD | [x] มิ้ว |

**EditMode:** **1068/1068** · PlayMode **44/44**

**🎉 STOP §P3-C OFFICIAL CLOSE**

---

### P3-D — DialoguePanel TMP ✅ OFFICIAL CLOSE (2026-06-03)

**Checkpoint:** [`UI_Polish_P3D_DialoguePanelTMP_Scope_Checkpoint.md`](UI_Polish_P3D_DialoguePanelTMP_Scope_Checkpoint.md)

| # | Checkpoint | Manual |
|---|------------|--------|
| P3-D.1–3 | TMP + LiberationSans SDF + DialogueSystemTests | [x] มิ้ว |
| Talk / Heart Event / ESC·Continue·X | font + layout + close | [x] มิ้ว |

**EditMode:** **1074/1074** · PlayMode **44/44**

**🎉 STOP §P3-D OFFICIAL CLOSE**

---

### P3-NS — NPC Social + Gift + Relationship Scroll ✅ OFFICIAL CLOSE (2026-06-03)

**Checkpoint:** [`UI_Polish_NPCSocialPause_RelationshipScroll_Scope_Checkpoint.md`](UI_Polish_NPCSocialPause_RelationshipScroll_Scope_Checkpoint.md)

| # | Checkpoint | Manual |
|---|------------|--------|
| NS-1 | NPC pause T/F | [x] มิ้ว |
| NS-2 | Relationship scroll | [x] มิ้ว |
| NS-3 | Gift → hero bag −1 | [x] มิ้ว |
| NS-4 | Thank you! toast 3s | [x] มิ้ว |

**🎉 STOP §P3-NS OFFICIAL CLOSE**

---

**Gate §P3**

- [x] P3-A–D + NS ครบ
- [x] EditMode **1079/1079** · PlayMode **44/44** (มิ้ว re-verify 2026-06-03)

**🎉 STOP §P3 OFFICIAL CLOSE** — ถัดไป **§P4-A** (`SynergyPairs.json`)

---

## §P4 — Building Synergy (~3–4 วัน)

> **Gate §P4 OFFICIAL CLOSE** — มิ้ว sign-off **จากรูป PlayMode manual เดิม** (2026-06-03) · ไม่ re-verify รอบเพิ่ม · Regression **1095+ EM · 44 PM**

### P4-A — `SynergyPairs.json` ✅ OFFICIAL CLOSE (2026-06-03)

**Checkpoint:** [`UI_Polish_P4A_SynergyPairs_Scope_Checkpoint.md`](UI_Polish_P4A_SynergyPairs_Scope_Checkpoint.md)

| # | Checkpoint | EditMode |
|---|------------|----------|
| P4-A.1–4 | JSON 10 คู่ · ID validate · SY009 rare | [x] 5 tests |

**🎉 STOP §P4-A OFFICIAL CLOSE** — ถัดไป **§P4-B**

---

### P4-B — `BuildingSynergySystem.cs` ✅ OFFICIAL CLOSE (2026-06-03)

**Checkpoint:** [`UI_Polish_P4B_BuildingSynergySystem_Scope_Checkpoint.md`](UI_Polish_P4B_BuildingSynergySystem_Scope_Checkpoint.md)

| # | Checkpoint | Manual |
|---|------------|--------|
| P4-B.1–6 | range · sold · SY009 · placement | [x] มิ้ว |

**EditMode:** **1087/1087** · PlayMode **44/44**

**🎉 STOP §P4-B OFFICIAL CLOSE**

---

### P4-C — Synergy Notification UI ✅ OFFICIAL CLOSE (2026-06-03)

**Checkpoint:** [`UI_Polish_P4C_SynergyNotification_Scope_Checkpoint.md`](UI_Polish_P4C_SynergyNotification_Scope_Checkpoint.md)

| # | Checkpoint | Manual |
|---|------------|--------|
| P4-C.1–4 | RS001+SV003 · bonus popup · glow · SY009 | [x] มิ้ว re-verify |

**EditMode:** **1095/1095** · PlayMode **44/44** · bonus popup กลางจอ **3s**

**🎉 STOP §P4-C OFFICIAL CLOSE**

---

### P4-D — BuildingInfoPanel Synergy Tab ✅ OFFICIAL CLOSE (2026-06-03)

**Checkpoint:** [`UI_Polish_P4D_BuildingInfoPanelSynergyTab_Scope_Checkpoint.md`](UI_Polish_P4D_BuildingInfoPanelSynergyTab_Scope_Checkpoint.md)

| # | Checkpoint | Manual |
|---|------------|--------|
| P4-D.1–4 | panel English · AM003 hint · toast English | [x] มิ้ว |

**🎉 STOP §P4-D OFFICIAL CLOSE**

---

**Gate Phase 4**

- [x] P4-A–D ครบ (มิ้ว 2026-06-03)

**🎉 STOP §P4 OFFICIAL CLOSE** — §P5-A ✅ (2026-06-03) · ถัดไป **§P5-B** (`HeroSpeechBubble.cs`)

---

## §P5 — Dialog + Bridges (~3–4 วัน)

| § | รายการ | สถานะ |
|---|--------|--------|
| P5-A | `DialogueData.json` + `HeroSpeechPool.json` + `SystemDialogData.json` | ✅ **OFFICIAL CLOSE** (มิ้ว **1105 EM · 44 PM** 2026-06-03) |
| P5-B | `HeroSpeechBubble.cs` | ✅ **OFFICIAL CLOSE** (มิ้ว manual 2026-06-03) |
| P5-C | AM007 night income → `PassiveIncomeSystem` bridge + toast | ✅ **OFFICIAL CLOSE** (มิ้ว **1114 EM · 44 PM** 2026-06-03) |
| P5-D | AM009 → tourism/summary bridge | ✅ **OFFICIAL CLOSE** (มิ้ว **1120 EM · 44 PM** 2026-06-03) |
| P5-E | `WorldEventNotification.cs` | ✅ **OFFICIAL CLOSE** (มิ้ว **1129 EM · 44 PM** 2026-06-03) |
| P5-F | `NPCRelationshipMilestone.cs` | ✅ **OFFICIAL CLOSE** (มิ้ว manual F.1/F.2a/F.2b ผ่าน · 2026-06-18) |

**🎉 STOP §P5-C OFFICIAL CLOSE** (มิ้ว 1114/44 · 2026-06-03)

### P5-C — AM007 Night Income Bridge ✅ OFFICIAL CLOSE

**Checkpoint:** [`UI_Polish_P5C_AM007NightIncome_Scope_Checkpoint.md`](UI_Polish_P5C_AM007NightIncome_Scope_Checkpoint.md)

### P5-D — AM009 Family Visitor Bridge ✅ OFFICIAL CLOSE

**Checkpoint:** [`UI_Polish_P5D_AM009FamilyVisitor_Scope_Checkpoint.md`](UI_Polish_P5D_AM009FamilyVisitor_Scope_Checkpoint.md)

**🎉 STOP §P5-D OFFICIAL CLOSE** (มิ้ว 1120/44 · Day 13 `Family Tourism Bonus: +120G` · 2026-06-03)

### P5-E — World Event Notifications ✅ OFFICIAL CLOSE

**Checkpoint:** [`UI_Polish_P5E_WorldEventNotification_Scope_Checkpoint.md`](UI_Polish_P5E_WorldEventNotification_Scope_Checkpoint.md)

**🎉 STOP §P5-E OFFICIAL CLOSE** (มิ้ว 1129/44 · Blood Moon · Festival · Kappa · Carbon 275 · 2026-06-03)

### P5-F — NPC Relationship Milestone ✅ OFFICIAL CLOSE

**Checkpoint:** [`UI_Polish_P5F_NPCRelationshipMilestone_Scope_Checkpoint.md`](UI_Polish_P5F_NPCRelationshipMilestone_Scope_Checkpoint.md)

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| P5-F.1 | Heart up → milestone toast | [x] | [x] |
| P5-F.2 | Marriage accept / reject toast | [x] | [x] |

**🎉 STOP §P5-F OFFICIAL CLOSE** (มิ้ว F.1 `Relationship improved!` · F.2a `said yes!` · F.2b `Too soon...` · 2026-06-18)

---

## 🐞 Bug fixes (post-P5-F runtime)

| Fix | Checkpoint | สถานะ |
|-----|-----------|-------|
| F8 TestItemGranter → Hero Bag | [`Fix_F8_TestItemGranter_HeroBag_Checkpoint.md`](Fix_F8_TestItemGranter_HeroBag_Checkpoint.md) | ✅ CLOSED (1135 EM · manual ผ่าน) |
| Wedding Shop → Hero Bag + Open-shop hint | [`Fix_WeddingShop_HeroBag_Hint_Checkpoint.md`](Fix_WeddingShop_HeroBag_Hint_Checkpoint.md) | ✅ EditMode 1142/1142 · ✅ manual ผ่าน |
| Propose prompt proximity + NPC wander pause | [`Fix_ProposeInteraction_Proximity_WanderPause_Checkpoint.md`](Fix_ProposeInteraction_Proximity_WanderPause_Checkpoint.md) | ✅ CLOSED — EditMode **1142/1142** · manual ผ่านครบ (2026-06-23) |

---

## §P6 — Regression & OFFICIAL CLOSE ✅ (2026-06-23)

### P6-A — OB-T01–T15 + E-T01–T06

- [x] OB-T / E-T verify ครบระหว่าง §P1–§P5 (ดูตาราง P1–P5 ด้านบน) · ไม่มี regress

### P6-B — Baseline (batch mode ของจริง 2026-06-23)

- [x] EditMode **1142/1142** · 0 fail · `result=Passed` (`TestResults-P6-FullEditMode.xml`)
- [x] PlayMode **44/44** · 0 fail · `result=Passed` (`TestResults-P6-PlayMode.xml`)

### P6-C — เอกสาร + AGENTS

- [x] ตารางนี้ติ๊ก OFFICIAL CLOSE
- [x] `AGENTS.md` — เพิ่ม frozen list (Marriage/Propose/WeddingShop/RingBridge) ใต้ "Stabilized — UI Polish track OFFICIAL CLOSE"

---

## 🏁 UI Polish + Onboarding — 🎉 OFFICIAL CLOSE

```
วันที่ปิด: 2026-06-23
EditMode: 1142/1142
PlayMode: 44/44
```

**ปิดครบ:** PF · P1 · P2 · P3 · P4 · P5(A–F) · 🐞 post-P5-F bug fixes (F8 / Wedding Shop / Propose) · P6

**ถัดไป (MVP+):** Design §12–13 · `ProductionItemPickup` · controller/mobile hints

---

*อัปเดต: 2026-05-24 · Path A · §P1-A OFFICIAL CLOSE · ห้ามข้าม STOP ระหว่าง §*
