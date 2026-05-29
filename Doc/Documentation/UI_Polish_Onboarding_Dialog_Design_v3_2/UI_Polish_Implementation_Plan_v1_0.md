# 🗓️ UI Polish & Onboarding — Implementation Plan
**Fantasy Merchant** | v1.0 | อ้างอิง: Design Doc v3.2 + Audit Report (2026-05-20)

> **Path A (miu):** ใช้แผนนี้ + [`Implementation_Plan_v1_0_Repo_Map.md`](Implementation_Plan_v1_0_Repo_Map.md) (แมปชื่อไฟล์ repo)  
> **Checkpoints:** [`UI_Polish_Integration_Checkpoints.md`](UI_Polish_Integration_Checkpoints.md) — STOP หลังแต่ละ §  
> **Scope รอบ 1:** ไม่รวม Design §12–13 · `ProductionItemPickup` (หลัง Phase 4)

---

## ภาพรวม

```
scope:  ~35 ไฟล์ใหม่ · ~20 ไฟล์ touch · 3 JSON ใหม่ · 15 test cases (OB-T)
เวลา:   ~14–19 วัน (ขึ้นกับ scope ต่อวัน)
กฎ:     STOP หลังแต่ละ checkpoint — ไม่ข้าม Phase
ref:    UI_Polish_Onboarding_Dialog_Design_v3_2.md §22
```

### Phase overview

```
PRE-FLIGHT ✅ → Phase 1 → Phase NC → Phase 2 → Phase 3 → Phase 4 → Phase 5 → CLOSE
  ~0.5 วัน      ~2–3 วัน   ~2–3 วัน  ~3–4 วัน  ~2–3 วัน  ~3–4 วัน  ~3–4 วัน  ~1–2 วัน
  spec sync     core UX    collision  onboard   game feel synergy   dialog     regression
```

> **§NC (World Navigation / Collision)** — ใส่ **หลัง Phase 1 · ก่อน Phase 2** (แนะนำ) · รายละเอียดด้านล่าง § Phase NC

### ทำไมถึงแบ่งแบบนี้

| หลักการ | เหตุผล |
|---------|--------|
| Core feedback ก่อน | ผู้เล่นต้องรู้ว่าได้อะไร / กดอะไร — ก่อนสอนวิธีเล่น |
| Onboarding ก่อน game feel | OB2 Gatekeeper depend on UIManager skeleton (PF-6) ที่ต้องพร้อมก่อน Wave ต่อๆ ไป |
| Toast Queue ก่อน Synergy | Synergy notification ต้องใช้ ToastQueueManager — ถ้า migrate toast ทีหลัง ต้องแก้ 2 รอบ |
| Synergy ก่อน Dialog/NPC | Hero Speech Bubble (W5-2) แสดงใน Synergy deactivation — ต้องมี Synergy ก่อน |
| Regression สุดท้าย | รัน OB-T01–T15 + Error UX regression ครบ 1 รอบหลังทุก system อยู่ |
| **§NC หลัง P1 · ก่อน P2** | Coach mark สอน “เดินไปแปลง/ดันเจียน” — ถ้ายังทะลุกำแพง onboarding จะดูพังก่อนเริ่ม OB |

### ทำไม §NC อยู่ Phase ไหน? (สรุปให้มิ้ว)

| ตัวเลือก | ข้อดี | ข้อเสีย |
|----------|--------|--------|
| **✅ หลัง Phase 1 · ก่อน Phase 2** (แนะนำ) | P1 ให้ feedback/hint ครบก่อน · OB/coach ไม่เทสบน movement พัง · STOP แยกชัด | ช้ากว่าเริ่ม NC ทันที ~2–3 วัน |
| ก่อน Phase 1 | เดินถูกตั้งแต่ต้น | ชนกับ pickup/hint ใน P1 · regression ใหญ่ต่อ phase |
| หลัง Phase 2 (onboarding) | OB ทำก่อนได้ | มิ้วเดินทะลุตอน coach mark · แก้ทีหลังเสียเวลา |
| คู่ขนาน Phase 4 Synergy | ไม่บล็อก UI core | วางอาคาร synergy ทับ movement ยังไม่นิ่ง |
| Phase 6 เท่านั้น | — | **ไม่แนะนำ** — สายเกินไป |

**รูป 730/44:** ผ่าน **baseline regression** · **ไม่ใช่** sign-off §NC (ยังไม่มี test collision open-world)

---

## ✅ Pre-Flight (ทำก่อนเขียนโค้ดแรก — ~0.5 วัน)

> **ไม่มี code ใหม่ในขั้นนี้** — เป็นการ sync spec และเตรียม scaffold เท่านั้น

### Checklist

- [ ] **PF-1** อัปเดต `Building_Catalog_Data_Spec_v1_0.md` — ระบุ Synergy 10 คู่แทน "≤5"
- [ ] **PF-2** ตรวจ `BuildingDB.json` — ยืนยันว่ามี ID ครบทุก building ที่ใช้ใน Synergy table (RS001–RS003, SV002–SV004, AM001–AM010, EC001–EC003, PR002–PR003, SE003, WT002–WT003)
- [ ] **PF-3** `EquipmentPanel.cs` — เพิ่ม `[Obsolete("Superseded by EquipmentCharacterPanel")]` + confirm disabled ทุก scene
- [ ] **PF-4** `GameHUD.cs` — เพิ่ม `[Obsolete("Superseded by split vitals + RuntimeEconomyHudStrip")]` + confirm disabled ทุก scene
- [ ] **PF-5** `GameSaveFile.cs` — เพิ่ม fields:
  ```csharp
  public bool isFirstSession = true;
  public string[] completedOnboardingSteps = new string[0];
  public string[] unlockedPanels = new string[0];
  ```
- [ ] **PF-6** `UIManager.cs` — เพิ่ม skeleton `RegisterGate(string panelKey, GateCondition condition)` (method body ว่างไว้ก่อน — Phase 2 จะ implement)

### Gate ก่อนไป Phase 1

```
[ ] PF-1 ถึง PF-6 ครบทุกข้อ
[ ] BuildingDB.json ไม่มี ID ขาด
[ ] รัน existing EditMode suite ผ่าน (baseline ไม่แตก)
```

---

## Phase 1 — Core UX Feedback (~2–3 วัน)

> **เป้าหมาย:** ผู้เล่นรู้ว่า "ได้อะไร" และ "กดอะไรได้" — และรู้เมื่อสิ่งผิดพลาด

### ทำไม Phase 1 ก่อน

ทั้ง Item Pickup, Interaction Hints, และ Error UX เป็น **baseline feedback layer** ที่ทุก system ด้านบนใช้ร่วมกัน ถ้ายังไม่มีจะ implement Onboarding หรือ Synergy ไปก็ไม่มี visual response ที่ถูกต้อง

---

### P1-A — Item Pickup Popup ✅ OFFICIAL CLOSE (2026-05-24)

**ไฟล์ใหม่:** `ItemPickupPopup.cs` · `ItemPickupPopupUiRules.cs` · `ItemPickupPopupLayoutRules.cs` · `ItemPickupNotifyBridge.cs` · `FarmHarvestItemPickupBridge.cs` · `TrashPanelHeroBagBridge.cs` · tests 8 cases

**Files to Touch (จริง):**
- `DungeonItemPickup.cs` — collect → `ItemPickupNotifyBridge`
- `FarmPlotHeroBagBridge.cs` · `FarmPlotWorldInteract.cs` · `FarmSystem.cs` — harvest popup / bag full
- `TrashPanel.cs` — hero bag (I) สำหรับถังขยะ Main

**Spec:** Design Doc §1

**Checkpoint P1-A:** ✅ มิ้ว manual + EditMode **738/738** · PlayMode **44/44**

---

### P1-B — Interaction Hints [E]/[F]

**ไฟล์ใหม่:** `Assets/Scripts/UI/InteractionHintUI.cs`

**Files to Touch:**
- `InteractionManager.cs` — เพิ่ม proximity detection → `InteractionHintUI.Show(key, label, worldPos)`

**Spec:** Design Doc §8 + §OB4

**Behaviour:**
- แสดง [E] หรือ [F] badge เหนือ object เมื่อผู้เล่นอยู่ในระยะ interact
- ซ่อนทันทีเมื่อ panel อื่นเปิดอยู่
- Multi-platform: PC = [E]/[F], Controller = [A]/[X], Mobile = tap icon
- wire กับ `InputKeyLabelBridge` (ใหม่) — รอบ 1: PC `[E]`/`[F]` เท่านั้น

**Checkpoint P1-B:** ✅ มิ้ว manual + EditMode **771/771** · PlayMode **44/44** (2026-05-26)

- [x] EditMode: hint แสดงเมื่อ proximity < threshold
- [x] EditMode: hint ซ่อนเมื่อ panel เปิดอยู่
- [x] EditMode: key label เปลี่ยนตาม platform (PC / Controller)
- [x] PlayMode: เดินเข้าใกล้ NPC → hint ขึ้น → เปิด dialogue → hint หาย

---

### P1-C — Error UX System ✅ OFFICIAL CLOSE (2026-05-26)

**ไฟล์ใหม่:**
- `Assets/Scripts/UI/ErrorModalController.cs` — blocking modal + retry
- `Assets/Scripts/UI/ErrorToastBridge.cs` — soft error → ToastQueueManager (preview; queue implement Wave 3)

**Files to Touch:**
- `UIManager.cs` — เพิ่ม `ShowError(ErrorData error)` แทน `ShowGlobalStatus` สำหรับ error path
- `SaveSystemErrorNotifyBridge.cs` (ใหม่) — ไม่ rewrite `SaveSystem.cs` (frozen) ยกเว้นมิ้ว approve hook 1 จุด
- `NpcShopPanel.cs` — inline blocked feedback ใต้ปุ่ม Buy
- `NpcCraftUnifiedPanel.cs` — inline blocked feedback ใต้ปุ่ม Craft
- `NpcCraftUpgradePanel.cs` — inline blocked feedback ใต้ปุ่ม Upgrade

**Spec:** Design Doc §21

**Behaviour 3 ระดับ:**
1. **Blocking Modal** (save fail, load fail, scene error) — ต้องกดปิด + retry button
2. **Soft Toast P3** (gold ไม่พอ, กระเป๋าเต็ม, stamina=0) — หายเองใน 2 วินาที
3. **Inline Blocked** (ปุ่ม disabled + ข้อความใต้ปุ่ม) — shop/craft/upgrade

> หมายเหตุ: `ErrorToastBridge` ตอนนี้ call `UIManager.ShowGlobalStatus` ไปก่อน — Phase 3 จะ migrate เข้า `ToastQueueManager` จริง

**Checkpoint P1-C:**
- [x] EditMode: Save fail → ErrorModal แสดง + retry callback ทำงาน (`ErrorUxP1CTests` E-T01)
- [x] EditMode: Load fail → ErrorModal แสดง + [ลองใหม่] / [เริ่มใหม่] สองปุ่ม (E-T02 + parse rules)
- [x] EditMode: Gold ไม่พอ → Soft Toast (E-T03)
- [x] EditMode: ปุ่ม Buy disabled + ข้อความ "Gold ไม่พอ (ขาด 130G)" ใต้ปุ่ม (E-T04)
- [x] EditMode: กระเป๋าเต็ม → Soft Toast (E-T05)
- [x] EditMode: Stamina = 0 → Soft Toast (E-T06)
- [x] Manual/runtime sign-off 6/6 + dungeon bag block — มิ้ว 2026-05-26

### Gate ก่อนไป Phase NC

```
[x] Checkpoint P1-A ครบ (4/4 + trash fix) — 2026-05-24
[x] Checkpoint P1-B ครบ (4/4 + sign-off vitals/shop interior)
[x] Checkpoint P1-C ครบ (6/6 + dungeon bag block) — มิ้ว 2026-05-26
[x] existing EditMode suite ยังผ่าน (**771/771** · PM **44/44** มิ้ว 2026-05-26)
```

**🎉 STOP §P1 OFFICIAL CLOSE** (2026-05-26) — ถัดไป **Phase NC** (อย่าเริ่ม P2 ก่อน NC)

---

## Phase NC — World Navigation & Collision (~2–3 วัน)

> **Checkpoint แยก:** [`World_Navigation_Collision_Integration_Checkpoints.md`](../../World_Navigation_Collision_Integration_Checkpoints.md)  
> **ความต้องการ:** ฮีโร่ · NPC · มอนสเตอร์ ห้ามทะลุกันและสิ่งกีดขวาง · เดินบนสะพานได้ · ห้ามทะลุสะพานลงน้ำ/ทะเล

### ทำไมอยู่ตรงนี้

1. **Phase 1 จบแล้ว** — มี Interaction Hint [E]/[F] ผู้เล่นเดินไปจุด interact ได้สมเหตุสมผล  
2. **ก่อน Phase 2** — §OB1 Coach mark สอนเดินไปฟาร์ม/ดันเจียน — movement ต้องนิ่งก่อน  
3. **แยก track** — ไม่ปน toast/synergy · STOP ตาม §NC ไม่ปน OB-T

### ลำดางานย่อยใน Phase NC

| ลำดับ | § | เนื้องาน | ประมาณ |
|-------|---|----------|--------|
| 1 | NC-PF | Audit layer/collider ต่อ scene | 0.5 วัน |
| 2 | NC-A | ฮีโร่ open world (Main/Forest/City/Lake) | 1 วัน |
| 3 | NC-D | สะพาน vs น้ำ (Lake) — คู่กับ NC-A | 0.5 วัน |
| 4 | NC-B | มอนสเตอร์ (reuse dungeon rules ในดันเจียน) | 0.5–1 วัน |
| 5 | NC-C | NPC wander (CityIndoor) | 0.5 วัน |
| 6 | NC-E | Regression + sign-off §NC | 0.5 วัน |

**ทางเลือกเร่ง:** ทำ **NC-A + NC-D** ก่อน OB1 · ค่อย NC-B/C หลัง P2

### ไฟล์ใหม่ (แผน — ไม่แตะระบบเดิมทั้งก้อน)

| ไฟล์ | บทบาท |
|------|--------|
| `WorldMovementBlockingRules.cs` | กฎ overlap / ก่อนเลื่อนตำแหน่ง |
| `PlayerMovementBlockingBridge.cs` | hook `PlayerController` (1 จุด) |
| `EnemyMovementBlockingBridge.cs` | hook `EnemyChaseAI` (1 จุด) |
| `NpcMovementBlockingBridge.cs` | hook `ShopNpcWander` (1 จุด) |
| `LakeBridgeWalkableRules.cs` | ขอบสะพาน / ห้ามลงน้ำ |

**Touch (surgical):** `PlayerController` · `EnemyChaseAI` · `ShopNpcWander` — **ไม่ rewrite**  
**Dungeon:** คง `DungeonEnemyWallCollisionClamp` เดิม — NC-B แค่เติมโซนนอกดันเจียน

### Gate ก่อนไป Phase 2

```
[ ] NC-PF ถึง NC-E ครบ (หรือ NC-A + NC-D อย่างน้อย ก่อน OB1 coach)
[ ] Manual: สะพาน + น้ำ + ชนอาคาร ผ่าน
[ ] EditMode 730+ · PlayMode 44 ไม่แตก
```

**🛑 STOP Phase NC** — แล้วเริ่ม Phase 2 (Onboarding)

---

## Phase 2 — Onboarding Core (~3–4 วัน)

> **เป้าหมาย:** ผู้เล่นใหม่มีทิศทางตั้งแต่วันที่ 1 และ panel ปลดล็อกตามลำดับที่เหมาะสม

### ทำไม Phase 2 ก่อน game feel

`ProgressiveUIGatekeeper` depend on `UIManager.RegisterGate` skeleton (PF-6) และ `GameSaveFile` fields (PF-5) ซึ่งเตรียมไว้แล้วใน Pre-Flight — Phase 2 เติม implementation จริงลงไป

---

### P2-A — §OB1 First Session Guide

**ไฟล์ใหม่:**
- `Assets/Scripts/UI/WelcomeModal.cs`
- `Assets/Scripts/UI/CoachMarkSystem.cs`
- `Assets/Scripts/UI/HighlightOverlay.cs`

**Files to Touch:**
- `TutorialOverlay.cs` — wire ให้เรียก `CoachMarkSystem` แทน coroutine เดิม (หรือ disable TutorialOverlay แล้วใช้ CoachMarkSystem แทนทั้งหมด)

**Spec:** Design Doc §OB1

**Flow:**
```
isFirstSession = true
  → WelcomeModal (1 ครั้งตลอดเกม)
  → CoachMarkSystem Step 1–6 (ฟาร์ม → ดันเจี้ยน → ขายของ → หนี้อาแปะ)
  → isFirstSession = false → save ลง GameSaveFile
```

**Coach Mark Steps:**

| Step | Highlight Target | Trigger ถัดไป |
|------|-----------------|--------------|
| 1 | แปลงฟาร์ม | ผู้เล่นกด [E] ที่แปลง |
| 2 | เมล็ดในกระเป๋า | เลือกเมล็ด |
| 3 | แปลงที่ปลูกแล้ว | dismiss (3 วันรอ) |
| 4 | ประตูดันเจี้ยน | ผู้เล่นเข้าดันเจี้ยน |
| 5 | NPC ตลาด | dismiss |
| 6 | HUD หนี้อาแปะ | dismiss |

**Checkpoint P2-A:**
- [ ] OB-T01: start เกมใหม่ → WelcomeModal ขึ้น
- [ ] OB-T02: start เกมครั้งที่ 2 → WelcomeModal ไม่ขึ้น
- [ ] OB-T03: กด [E] แปลงฟาร์ม → Step 1 advance
- [ ] OB-T14: ออกกลางคัน Step 3 → Load Save → resume ที่ Step 3

---

### P2-B — §OB2 Progressive UI Gatekeeper

**ไฟล์ใหม่:**
- `Assets/Scripts/UI/ProgressiveUIGatekeeper.cs`
- `Assets/Scripts/UI/LockedPanelModal.cs`

**Files to Touch:**
- `UIManager.cs` — implement `RegisterGate()` dispatch logic (skeleton จาก PF-6)

**Spec:** Design Doc §OB2 + FIX-1

**⚠️ Integration Rule (FIX-1):**
```
RegisterGate(panel, PhaseCondition)   → dispatch → GamePhaseManager  (เดิม)
RegisterGate(panel, DayCondition)     → dispatch → ProgressiveUIGatekeeper  (ใหม่)
RegisterGate(panel, ProgressCondition)→ dispatch → ProgressiveUIGatekeeper  (ใหม่)
```
Gatekeeper จัดการเฉพาะ day/progress — ไม่แตะ Phase logic เดิม

**Panel Unlock Table:**

| Panel | Unlock condition | Gate type |
|-------|-----------------|-----------|
| FarmPanel [E] | วันที่ 1 (default) | — ไม่ต้อง gate |
| InventoryPanel [I] | วันที่ 1 | — ไม่ต้อง gate |
| NpcShopPanel | วันที่ 2 | DayCondition |
| EconomyDashboard [L] | วันที่ 3 | DayCondition |
| HeroActiveSwapPanel [J] | วันที่ 3 หรือ Lv.2 | ProgressCondition |
| Building placement (commercial) | Phase 2 | PhaseCondition (เดิม — `GamePhaseManager`) |
| RelationshipPanel [R] | วันที่ 5 | DayCondition |
| HouseWardrobePanel | วันที่ 7 | DayCondition |

**Checkpoint P2-B:**
- [ ] OB-T04: กด [L] วันที่ 1 → LockedPanelModal "เหลืออีก 2 วัน"
- [ ] OB-T05: กด [L] วันที่ 3 → Dashboard เปิดปกติ
- [ ] OB-T11: Panel ที่ Phase gate → log แสดง GamePhaseManager handle (ไม่ใช่ Gatekeeper)
- [ ] OB-T12: Day gate ไม่ถูก override เมื่อ Phase เปลี่ยน

---

### P2-C — §OB3 Phase Unlock Popup

**ไฟล์ใหม่:** `Assets/Scripts/UI/PhaseUnlockPopup.cs`

**Files to Touch:**
- `GamePhaseManager.cs` — เพิ่ม event → `PhaseUnlockPopup.Show(phase, featureList)`

**Spec:** Design Doc §OB3

**Checkpoint P2-C:**
- [ ] OB-T06: Phase 1 → 2 → PhaseUnlockPopup แสดง feature list
- [ ] OB-T15: ForcePhase3 dev context menu → Popup ขึ้น + Gatekeeper ปลดล็อก

---

### P2-D — §OB5 Day Unlock Curve

**ไฟล์ใหม่:**
- `Assets/Scripts/UI/DayUnlockCurveSystem.cs`
- `Assets/Scripts/UI/OnboardingEventBus.cs`
- `Assets/Resources/Data/OnboardingData.json`

**Spec:** Design Doc §OB5

**`OnboardingData.json` structure:**
```json
{
  "dayUnlocks": [
    { "day": 2, "panelKey": "NpcShopPanel", "conditionType": "Day" },
    { "day": 3, "panelKey": "EconomyDashboard", "conditionType": "Day" },
    { "day": 3, "panelKey": "HeroSwapPanel", "conditionType": "Progress", "progressKey": "heroCount>=2" },
    { "day": 5, "panelKey": "RelationshipPanel", "conditionType": "Progress", "progressKey": "npcTalkCount>=3" },
    { "day": 7, "panelKey": "WardrobePanel", "conditionType": "Progress", "progressKey": "hasClothingInBag" }
  ],
  "coachMarkSteps": [ ... ],
  "welcomeModalContent": { ... }
}
```

**Checkpoint P2-D:**
- [ ] OB-T09: วันที่ 10 — แนะนำ Phase 2 · สร้างเมืองยังตาม `GamePhaseManager` Phase 2 (ไม่ day-gate ซ้ำ)
- [ ] OB-T10: Load Save วันที่ 8 → HeroSwapPanel ปลดล็อกแล้ว ไม่ reset
- [ ] OB-T13: ลบ profile → สร้างใหม่ → isFirstSession=true (จาก GameSaveFile ไม่ใช่ PlayerPrefs)

### Gate ก่อนไป Phase 3

```
[ ] OB-T01–T15 ครบทุก test case ผ่าน
[ ] ตรวจ Gatekeeper ไม่ชน Phase gate (OB-T11, T12 ผ่าน)
[ ] existing EditMode suite ยังผ่าน
```

---

## Phase 3 — Game Feel (~2–3 วัน)

> **เป้าหมาย:** feedback loop รู้สึก responsive และมีชีวิตชีวา

### ทำไม Phase 3 อยู่หลัง Onboarding

`ToastQueueManager` (P3-A) เป็น dependency ของ Synergy notification (Phase 4) — ต้อง migrate toast ทั้งหมดก่อนเพื่อไม่ต้องแก้ 2 รอบ

---

### P3-A — Unified Toast Queue

**ไฟล์ใหม่:** `Assets/Scripts/UI/ToastQueueManager.cs`

**Files to Touch (migrate):**
- `HeroLevelUpToastBridge.cs` → ใช้ `ToastQueueManager.Enqueue(P2)`
- `CraftStationResultToastBridge.cs` → ใช้ `ToastQueueManager.Enqueue(P3)`
- `HeroSelectLockedHintPopupBridge.cs` → ใช้ `ToastQueueManager.Enqueue(P3)`
- `UtilityBottomLeftNoticePanel.cs` → ใช้ `ToastQueueManager.Enqueue(P4)`
- `ErrorToastBridge.cs` (Phase 1) → migrate จาก ShowGlobalStatus → `ToastQueueManager.Enqueue(P3)`

**Priority Rules:**

| Priority | Toast Type | Duration | Rule |
|----------|-----------|---------|------|
| P0 Critical | Death / Delinquency Sabotage | Modal | ตัด toast ปัจจุบันทันที |
| P1 High | Boss Raid / Phase Unlock | 5s | เข้าหน้าคิว |
| P2 Medium | Legendary Drop / Stack Cap / Synergy | 3s + particle | เข้าคิวตาม priority |
| P3 Normal | Item Pickup / Buff / Craft OK | 1.5s | เข้าคิว |
| P4 Low | Buff Expire / Building Produce | 1.2s | เข้าคิว |

**Checkpoint P3-A:**
- [ ] EditMode: P0 ตัด P3 ที่กำลังแสดง → P0 ขึ้นทันที
- [ ] EditMode: P3 มาขณะ P1 เล่น → เข้าคิว ไม่ตัดกัน
- [ ] EditMode: 5 toast พร้อมกัน → เล่นตาม priority ไม่ทับกัน
- [ ] EditMode: ไฟล์ toast เดิมทุกตัว → ยังทำงานหลัง migrate

---

### P3-B — Boss Victory Panel + Hero Dialog

**ไฟล์ใหม่:** `Assets/Scripts/UI/BossVictoryPanel.cs`

**Files to Touch:**
- `BossHeartManager.cs` — เพิ่ม event → `BossVictoryPanel.Show(bossID, drops)` + hero dialog

**Spec:** Design Doc §3

**Checkpoint P3-B:**
- [ ] PlayMode: boss ตาย → victory panel แสดง → hero dialog สุ่มใน pool
- [ ] PlayMode: กด [ปิด] → กลับสู่ gameplay ปกติ

---

### P3-C — Buff Stack Cap Dialogue

**ไฟล์ใหม่:** `Assets/Scripts/UI/BuffStackCapDialogue.cs`

**Files to Touch:**
- `BuildingCityBuffAggregateRules` / bridge ใหม่ — hook เมื่อ stack == cap → `BuffStackCapDialogue.Show(buildingID)` (ไม่มี `AmusementBuffSystem`)

**Spec:** Design Doc §14

**Checkpoint P3-C:**
- [ ] EditMode: AM001 ม้าหมุน stack = 4 (cap) → Dialogue ขึ้น
- [ ] EditMode: AM003 บ้านผีสิง stack = 3 (cap) → Dialogue ขึ้น
- [ ] EditMode: stack < cap → ไม่มี dialogue

---

### P3-D — DialoguePanel TMP Migration

**Files to Touch:**
- `DialoguePanel.cs` — เปลี่ยน `Text` component → `TextMeshProUGUI`

**Checkpoint P3-D:**
- [ ] Visual: dialog แสดง font ตรงกับ panel อื่น (TMP)
- [ ] EditMode: dialogue test suite ยังผ่านหลัง migrate
- [ ] ตรวจ portrait / landscape layout ไม่แตก

### Gate ก่อนไป Phase 4

```
[ ] Checkpoint P3-A ครบ (4/4)
[ ] Checkpoint P3-B ครบ (2/2)
[ ] Checkpoint P3-C ครบ (3/3)
[ ] Checkpoint P3-D ครบ (3/3)
[ ] existing PlayMode suite (combat, seasons, raid) ยังผ่าน
```

---

## Phase 4 — Building Synergy (~3–4 วัน)

> **เป้าหมาย:** city layout เชิงกลยุทธ์มีรางวัล — ผู้เล่นอยากวางอาคารให้ synergy

### ทำไม Phase 4 ต้องรอหลัง Phase 3

`SynergyNotificationUI` ส่ง toast ผ่าน `ToastQueueManager` (P2 priority) — ต้องมี queue ก่อน

---

### P4-A — SynergyPairs.json

**ไฟล์ใหม่:** `Assets/Resources/Data/SynergyPairs.json`

**Spec:** Design Doc §15.2 (10 คู่)

**⚠️ ต้องผ่าน PF-1 และ PF-2 ก่อน** — validate ทุก Building ID

**JSON structure:**
```json
{
  "synergyPairs": [
    {
      "synergyID": "SY001",
      "synergyName": "ย่านอยู่อาศัยอบอุ่น",
      "buildingAIDs": ["RS001","RS002","RS003"],
      "buildingBID": "SV003",
      "bonusType": "ResidentSpending",
      "bonusValue": 0.20,
      "isRareSynergy": false
    },
    ...
    {
      "synergyID": "SY009",
      "synergyName": "สวนสนุกแห่งความกล้า",
      "buildingAID": "AM003",
      "buildingBID": "AM006",
      "bonusType": "CritRate",
      "bonusValue": 0.03,
      "isRareSynergy": true
    }
  ]
}
```

**Checkpoint P4-A:**
- [ ] JSON valid (no parse error)
- [ ] ทุก building ID ตรงกับ BuildingDB.json (script validation)
- [ ] Synergy #9 (AM003 + AM006) มี `isRareSynergy: true`

---

### P4-B — BuildingSynergySystem

**ไฟล์ใหม่:** `Assets/Scripts/City/BuildingSynergySystem.cs`

**Files to Touch:** (Repo Map — ใช้ `BuildingSystem` ไม่ใช่ `CityBuildingSystem`)
- `BuildingSynergyPlacementBridge.cs` (ใหม่) — subscribe `BuildingSystem.PlacementsChanged` / remove → `BuildingSynergySystem`

**Spec:** Design Doc §15.1 + §15.8

**Checkpoint P4-B:**
- [ ] EditMode: วาง SV003 ข้าง RS001 ในระยะ 5 tiles → SY001 activate
- [ ] EditMode: วาง SV003 ระยะ > 5 tiles → ไม่ activate
- [ ] EditMode: activate แล้ว ขาย RS001 → deactivate + reason = BuildingSold
- [ ] EditMode: activate แล้ว RS001 Durability=0 → deactivate + reason = BuildingBroken
- [ ] EditMode: Synergy #9 AM003 + AM006 → CritRate เกิน Cap ได้ (+3% bonus)
- [ ] EditMode: activate 10 คู่ทุกคู่ → bonus value ถูกต้อง

---

### P4-C — Synergy Notification UI

**ไฟล์ใหม่:** `Assets/Scripts/UI/SynergyNotificationUI.cs`

**Spec:** Design Doc §15.3 + §15.4 + §15.5

**Checkpoint P4-C:**
- [ ] PlayMode: วาง 2 อาคาร synergy pair → notification ลอยขึ้น → building glow
- [ ] PlayMode: ขายอาคาร → deactivation notification + glow fade out
- [ ] PlayMode: Rare Synergy #9 → notification แสดง "เกิน Cap" note พิเศษ

---

### P4-D — BuildingInfoPanel Synergy Tab

**Files to Touch:**
- `BuildingInfoPanel.cs` — extend Partial → Full M2 spec:
  - เพิ่ม field `buildingDescription`, `buffDescription`
  - เพิ่ม `synergyPairs[]` ใน data model
  - เพิ่ม Tab "✨ Synergy" (แสดง active + inactive suggestion)
  - เพิ่ม Upgrade Preview §2.11

**Spec:** Design Doc §2.0 + §15.6

**Checkpoint P4-D:**
- [ ] EditMode: click อาคารที่มี Synergy active → Synergy tab แสดง active pair + distance
- [ ] EditMode: click อาคารที่ไม่มี Synergy → Synergy tab แสดง "ยังไม่ active" + hint คู่ที่เป็นไปได้
- [ ] EditMode: BuildingInfoPanel extend ไม่ break existing city buff tests

### Gate ก่อนไป Phase 5

```
[ ] Checkpoint P4-A ครบ (3/3)
[ ] Checkpoint P4-B ครบ (6/6)
[ ] Checkpoint P4-C ครบ (3/3)
[ ] Checkpoint P4-D ครบ (3/3)
[ ] PlayMode: building placement + synergy flow ผ่าน
```

---

## Phase 5 — Dialog Pool + NPC + AM007/009 Bridge (~3–4 วัน)

> **เป้าหมาย:** บทสนทนา NPC ครบ, hero speech bubble พร้อม, income bridge เห็นในเกม

---

### P5-A — Dialog Pool → DialogueData.json

**Files to Touch:**
- `Assets/Resources/Data/DialogueData.json` — เพิ่ม entries จาก Design Doc §19.1–19.4:
  - §19.1 NPC Dialogue Pool (อาแปะ, Kappa, Zincrae, Robin, Noland)
  - §19.2 Hero Speech Bubble Pool
  - §19.3 Heart Event + Marriage Dialog
  - §19.4 System Dialog (Confirm / Info strings ทั้งหมด)

**ไฟล์ JSON ใหม่:**
- `Assets/Resources/Data/HeroSpeechPool.json`
- `Assets/Resources/Data/SystemDialogData.json`

**Checkpoint P5-A:**
- [ ] EditMode: NPC อาแปะ — dialog anti-repeat (ไม่ซ้ำ 3 ครั้งติดกัน)
- [ ] EditMode: marriage dialog pool มี entries ครบ
- [ ] EditMode: ไม่มี NPC ที่ return null dialog

---

### P5-B — Hero Speech Bubble

**ไฟล์ใหม่:** `Assets/Scripts/UI/HeroSpeechBubble.cs`

**Spec:** Design Doc §19.2

**Trigger:**
- Synergy deactivation → hero comment สุ่มจาก pool (Design Doc §15.5.3)
- Synergy activate → hero reaction (ถ้ามีใน pool)
- ทั่วไป: เดิน / สู้ / ไปฟาร์ม

**Checkpoint P5-B:**
- [ ] PlayMode: Synergy deactivate → hero speech bubble แสดง 2.5 วินาที
- [ ] EditMode: pool สุ่ม → ไม่ซ้ำกัน 3 ครั้งติดกัน

---

### P5-C — AM007 Night Income Bridge

**Files to Touch:**
- `PassiveIncomeSystem.cs` — เพิ่ม multiplier hook: เวลา 18:00–23:00 + มี AM007 active → income ×1.5
- `TransactionFeedback.cs` — เพิ่ม `ShowNightBonus(buildingID, multiplier)` toast P4

**Spec:** Design Doc §AM007 FIX-5

**Checkpoint P5-C:**
- [ ] EditMode: เวลากลางคืน + AM007 active → passive income = base × 1.5
- [ ] EditMode: เวลากลางวัน + AM007 active → income ปกติ (ไม่ apply multiplier)
- [ ] PlayMode: กลางคืน → toast "🎭 โรงละครรายได้คืนนี้ ×1.5" แสดง P4

---

### P5-D — AM009 Family Visitor Bridge

**Files to Touch:**
- Bridge ใหม่จาก city buff / tourism totals (ไม่มี `TourismSystem.cs`) — AM009 ×1.3
- `DailySummaryPanel.cs` — เพิ่ม bonus line "Family Tourism Bonus: +XXG" ถ้า AM009 active

**Spec:** Design Doc §AM009 FIX-5

**Checkpoint P5-D:**
- [ ] EditMode: AM009 active → daily visitor spending = base × 1.3
- [ ] EditMode: ไม่มี AM009 → ไม่มี multiplier (ไม่มี side effect)
- [ ] PlayMode: Daily Summary → แสดง Family Tourism Bonus line

---

### P5-E — World Event Notifications

**ไฟล์ใหม่:** `Assets/Scripts/UI/WorldEventNotification.cs`

**Files to Touch:**
- `DailyCycleSystem.cs` — hook event → `WorldEventNotification.Show(eventType)`

**Spec:** Design Doc §7

**Events:** Blood Moon, Kappa Appearance, Festival, Carbon Crisis

**Checkpoint P5-E:**
- [ ] EditMode: Blood Moon trigger → notification แสดงถูกประเภท
- [ ] EditMode: Carbon Crisis trigger → notification + warning icon

---

### P5-F — NPC Relationship Milestone

**ไฟล์ใหม่:** `Assets/Scripts/UI/NPCRelationshipMilestone.cs`

**Files to Touch:**
- `NPCRelationshipSystem.cs` — event → `NPCRelationshipMilestone.Show(npc, heartLevel)`

**Spec:** Design Doc §13

**Checkpoint P5-F:**
- [ ] PlayMode: heart level ขึ้น → milestone popup แสดง
- [ ] PlayMode: marriage result → special milestone panel

### Gate ก่อนไป Phase 6

```
[ ] Checkpoint P5-A ครบ (3/3)
[ ] Checkpoint P5-B ครบ (2/2)
[ ] Checkpoint P5-C ครบ (3/3)
[ ] Checkpoint P5-D ครบ (3/3)
[ ] Checkpoint P5-E ครบ (2/2)
[ ] Checkpoint P5-F ครบ (2/2)
[ ] existing PlayMode suite ยังผ่าน
```

---

## Phase 6 — Regression & Close (~1–2 วัน)

> **เป้าหมาย:** ระบบทั้งหมดทำงานร่วมกันได้ ไม่มี regression — ปิด track

---

### P6-A — §OB6 Onboarding Regression Suite (Full Run)

รัน OB-T01–T15 ทั้งหมดใน EditMode + PlayMode

| Test | Scenario | Pass? |
|------|----------|-------|
| OB-T01 | isFirstSession=true → WelcomeModal | [ ] |
| OB-T02 | isFirstSession=false → ไม่แสดง | [ ] |
| OB-T03 | กด [E] แปลงฟาร์ม → Coach Step advance | [ ] |
| OB-T04 | [L] วันที่ 1 → Locked "เหลือ 2 วัน" | [ ] |
| OB-T05 | [L] วันที่ 3 → Dashboard เปิด | [ ] |
| OB-T06 | Phase 1→2 → PhaseUnlockPopup | [ ] |
| OB-T07 | ใกล้ NPC → InteractionHint [E] | [ ] |
| OB-T08 | Panel เปิดอยู่ + ใกล้ Object → hint ไม่แสดง | [ ] |
| OB-T09 | วันที่ 10 → แนะนำ Phase 2 · building ตาม Phase gate | [ ] |
| OB-T10 | Load Save วันที่ 8 → unlock คงอยู่ | [ ] |
| OB-T11 | Phase gate → log = GamePhaseManager (ไม่ใช่ Gatekeeper) | [ ] |
| OB-T12 | Day gate ไม่ถูก Phase override | [ ] |
| OB-T13 | ลบ profile → isFirstSession จาก GameSaveFile | [ ] |
| OB-T14 | ออกกลาง Coach Step 3 → Load → resume | [ ] |
| OB-T15 | ForcePhase3 → Gatekeeper ปลดล็อกทันที | [ ] |

---

### P6-B — Error UX Regression

| Test | Scenario | Pass? |
|------|----------|-------|
| E-T01 | Save fail → ErrorModal + retry | [ ] |
| E-T02 | Load fail → ErrorModal + [ลองใหม่]/[เริ่มใหม่] | [ ] |
| E-T03 | Gold ไม่พอ → Soft Toast P3 (ไม่ใช่ Modal) | [ ] |
| E-T04 | ปุ่ม Buy disabled + inline text | [ ] |
| E-T05 | กระเป๋าเต็ม → Soft Toast | [ ] |
| E-T06 | Stamina=0 → Soft Toast | [ ] |

---

### P6-C — Integration Checkpoint Document

อัปเดต: `Doc/Documentation/UI_Polish_Onboarding_Dialog_Design_v3_2/UI_Polish_Integration_Checkpoints.md`

- ติ๊ก OFFICIAL CLOSE หลัง P6 + sign-off miu
- บันทึก EditMode/PlayMode ณ วันปิด

---

### P6-D — AGENTS.md Update

**Files to Touch:**
- `AGENTS.md` — เพิ่มไฟล์ที่ stable แล้วเป็น frozen:
  - `ItemPickupPopup.cs`
  - `InteractionHintUI.cs`
  - `ErrorModalController.cs`
  - `ToastQueueManager.cs`
  - `BuildingSynergySystem.cs`
  - `ProgressiveUIGatekeeper.cs`
  - `WelcomeModal.cs` / `CoachMarkSystem.cs`
  - `SynergyPairs.json`
  - `OnboardingData.json`

### Gate Close

```
[ ] OB-T01–T15 ทุก test ผ่าน
[ ] E-T01–T06 ทุก test ผ่าน
[ ] EditMode suite (729 tests baseline) ยังผ่าน
[ ] PlayMode suite (44 tests baseline) ยังผ่าน
[ ] UI_Polish_Integration_Checkpoints.md สร้างแล้ว
[ ] AGENTS.md อัปเดตแล้ว
[ ] ไม่มี TODO / FIXME ค้างใน files ที่สร้างใหม่
```

---

## สรุป Timeline

| Phase | เนื้องาน | Tasks | ประมาณเวลา |
|-------|----------|-------|-----------|
| Pre-Flight | Spec sync + scaffold | PF-1–6 | ~0.5 วัน · ✅ |
| Phase 1 | Item Pickup + Hints + Error UX | P1-A, B, C | ~2–3 วัน |
| **Phase NC** | **World collision / สะพาน** | **NC-PF…E** | **~2–3 วัน** |
| Phase 2 | Onboarding OB1–OB5 | P2-A, B, C, D | ~3–4 วัน |
| Phase 3 | Toast Queue + Boss + Buff + TMP | P3-A, B, C, D | ~2–3 วัน |
| Phase 4 | Building Synergy | P4-A, B, C, D | ~3–4 วัน |
| Phase 5 | Dialog + Bridges + NPC | P5-A–F | ~3–4 วัน |
| Phase 6 | Regression + Close | P6-A–D | ~1–2 วัน |
| **รวม [4]+NC** | | **~30 tasks · ~40 files** | **~17–23 วัน** |

---

## Dependencies Map

```
PF-5 (GameSaveFile fields)
  └─► Phase 2 — OB2 Gatekeeper, OB5 Day Curve

PF-6 (UIManager RegisterGate skeleton)
  └─► Phase 2 — P2-B Gatekeeper implementation

Phase 1 — ErrorToastBridge (preview)
  └─► Phase 3 — P3-A migrate เข้า ToastQueueManager จริง

Phase 1 — P1-B Interaction Hints
  └─► Phase NC — ผู้เล่นเดินไปจุด [E] ได้จริง

Phase NC — Hero + Bridge (NC-A, NC-D)
  └─► Phase 2 — §OB1 Coach mark (เดินไปฟาร์ม/ดันเจียน)

Phase NC — NC-C NPC
  └─► Phase 2 / CityIndoor play สะดวกขึ้น

Phase 3 — ToastQueueManager
  └─► Phase 4 — SynergyNotificationUI ใช้ queue
  └─► Phase 5 — AM007/AM009 toast ใช้ queue

Phase 4 — BuildingSynergySystem
  └─► Phase 5 — HeroSpeechBubble trigger จาก synergy deactivation

Phase 1–5 ทั้งหมด
  └─► Phase 6 — Regression + Close
```

---

## New Files Summary (~35 ไฟล์)

### Scripts/UI (20 ไฟล์)
`ItemPickupPopup.cs` · `InteractionHintUI.cs` · `ErrorModalController.cs` · `ErrorToastBridge.cs` · `WelcomeModal.cs` · `CoachMarkSystem.cs` · `HighlightOverlay.cs` · `ProgressiveUIGatekeeper.cs` · `LockedPanelModal.cs` · `PhaseUnlockPopup.cs` · `DayUnlockCurveSystem.cs` · `OnboardingEventBus.cs` · `ToastQueueManager.cs` · `BossVictoryPanel.cs` · `BuffStackCapDialogue.cs` · `HeroSpeechBubble.cs` · `WorldEventNotification.cs` · `NPCRelationshipMilestone.cs` · `SynergyNotificationUI.cs` · `ProductionItemPickup.cs`

### Scripts/City (1 ไฟล์)
`BuildingSynergySystem.cs`

### JSON (3 ไฟล์)
`SynergyPairs.json` · `OnboardingData.json` · `HeroSpeechPool.json` · `SystemDialogData.json`

### Files to Touch (~20 ไฟล์)
`GameSaveFile.cs` · `UIManager.cs` · `SaveSystem.cs` · `GamePhaseManager.cs` · `InteractionManager.cs` · `TutorialOverlay.cs` · `DialoguePanel.cs` · `MonsterDropSystem.cs` · `FarmInteraction.cs` · `BossHeartManager.cs` · `CityBuildingSystem.cs` · `AmusementBuffSystem.cs` · `PassiveIncomeSystem.cs` · `TourismSystem.cs` · `DailySummaryPanel.cs` · `DailyCycleSystem.cs` · `NPCRelationshipSystem.cs` · `NpcShopPanel.cs` · `NpcCraftUnifiedPanel.cs` · `NpcCraftUpgradePanel.cs` · `BuildingInfoPanel.cs` · `EquipmentPanel.cs` · `GameHUD.cs` · `DialogueData.json`

---

*Fantasy Merchant — UI Polish Implementation Plan v1.0 | อ้างอิง Design Doc v3.2 + Project Audit 2026-05-20*
