# Fantasy Merchant — รายงานโปรเจกต์เพื่อส่งต่องาน (Handoff Report)

| หัวข้อ | ค่า |
|--------|-----|
| วันที่ออกรายงาน | **2026-09-13** |
| Repo | `C:\New-FantasyMerchant_Master` (git, 103 commits) |
| Branch | **`pr-1`** · HEAD = `ee3092f` *"Close UI Polish + Onboarding track (P1-P6)…"* |
| Unity | **6000.3.12f1** (Unity 6) |
| ภาษา / โครงสร้าง | C# · namespace root `FantasyMerchant.*` · **1,355** ไฟล์ `.cs` ใน `Assets/Scripts` |
| Scenes | **21** ไฟล์ใน `Assets/Scenes` และอยู่ใน Build Settings ครบ 21 |
| ข้อมูลเกม | `Assets/Resources/Data` — CSV **40** ไฟล์ · JSON **30** ไฟล์ |
| เทสอัตโนมัติ | EditMode **1,169** เมธอด (345 ไฟล์) · PlayMode **45** เมธอด (7 ไฟล์) — ดู §8 |
| สถานะ working tree | ⚠️ **มีงานค้างยังไม่ commit** (Phase NC — ดู §5) |

> **สรุป 3 บรรทัดสำหรับผู้รับงาน**
> 1. เกมมี gameplay loop ครบแล้ว (farm → build/city → economy → hero/combat → NPC social) และ track ใหญ่ปิดไปแล้ว 7 track
> 2. งานที่ค้างอยู่ **กลางทาง** มีแค่ชุดเดียวคือ **Phase NC (World Collision)** — โค้ดลงครบ Fix 1–7 แต่ยังไม่ commit และเหลือ manual verify + coverage
> 3. สิ่งที่ควรทำก่อนอย่างอื่น: verify NC-A.7 → commit Phase NC → แล้วค่อยเดินหน้า Release checklist

---

## 1. ภาพรวมโปรเจกต์

**ตัวเกม:** Fantasy Merchant — เกม 2D top-down ผสม merchant / farming / city-building / light RPG
ลูปหลัก: ทำฟาร์ม → ขายของ/ตลาด → สร้าง-อัปเกรดอาคารเมือง → จ้าง/พัฒนา hero → ลงดันเจียน/รับมือ raid → สานสัมพันธ์ NPC (ของขวัญ/หัวใจ/แต่งงาน) → นอน = จบวัน + เซฟ

**ความคืบหน้า (ประมาณการสื่อสารภายใน — จาก `Doc/Dev/Project_Systems_Status.md`)**

| มิติ | % | อธิบาย |
|------|---|--------|
| ฟีเจอร์หลักในโค้ด + regression | **~88%** | ระบบหลักมีเทสครอบ ระดับ 1,169 EditMode cases |
| รวม baseline (ของใน repo + regression) | **~60–68%** | เหลือ polish, combat play, unified save story |
| พร้อมปล่อย (ship-ready) | **~30%** | `Release_Readiness_Checklist.md` §1–8, §10–11 ยังไม่ติ๊ก |
| Master Plan v7 (art / DLC / Phase A) | **~45%** | asset และ DLC ยังมีช่องว่าง |

**Track ที่ปิดแล้ว (OFFICIAL CLOSE)**

| Track | ปิดเมื่อ | หลักฐาน |
|-------|---------|---------|
| Phase 4 Utilities (§U1–U7) | 2026-05-22 | `PHASE4_Integration_Checkpoints_FINAL.md` |
| Hero System (HS1–HS13) | 2026-05-24 | `HERO_System_Integration_Checkpoints.md` |
| Merchant Progression (MP1–MP5) | 2026-05-24 | `Merchant_Progression_Integration_Checkpoints.md` |
| Building data P2 (buff JSON) | 2026-05-20 | `Building_P2_Integration_Checkpoints.md` |
| Farm Enhancement (ระบบฟาร์มใหม่) | 2026-05-29 | `FarmEnhancement_Integration_Checkpoints.md` · EM 1005 · PM 44 |
| FarmEquipment_Craft | 2026-05-30 | `FarmEquipment_Craft_Integration_Checkpoints.md` |
| UI Polish + Onboarding P1–P6 | 2026-06-23 | `UI_Polish_Integration_Checkpoints.md` · EM 1142 · PM 44 |
| Dungeon floor layouts 1–10 | 2026-05-21 | `PHASE_Dungeon_Integration_Checkpoints.md` · 391/391 |

**Track ที่กำลังทำ:** Phase NC (World Navigation & Collision) → **§5**

---

## 2. Quick start — วันแรกของผู้รับงาน

1. เปิดโปรเจกต์ด้วย Unity **6000.3.12f1** เท่านั้น (เวอร์ชันอื่นจะ re-import ทั้ง Library)
2. เปิด scene `Assets/Scenes/Main.unity` → กด Play → ควรได้ฮีโร่เดินได้, HUD HP/Stamina, เวลาเดิน
3. รันเทส: `Window → General → Test Runner` → tab **EditMode** → Run All (คาด **1169/1169**) แล้ว tab **PlayMode** → Run All (คาด **44/44**)
4. อ่านเอกสาร 3 ไฟล์นี้ตามลำดับ:
   - รายงานนี้ (ภาพรวม + งานค้าง)
   - `Doc/Dev/Project_Systems_Status.md` (สถานะระบบทีละตัว + สัญลักษณ์ ✅🟡⏳🔒)
   - `Doc/Documentation/World_Navigation_Collision_Integration_Checkpoints.md` (งานที่ค้างกลางทาง)
5. อ่าน `AGENTS.md` ที่ root — **กฎห้ามแก้ไฟล์ที่ owner ล็อกไว้** (§10)
6. ใช้ dev hotkeys ช่วยเทสในเกม (§9) เช่น `Shift+G` เงิน, `F8` ของคราฟต์, `Shift+N` กลางคืน

---

## 3. โครงสร้าง repo

```
Assets/
  Scripts/          1,355 .cs — โค้ดเกมทั้งหมด (แบ่งตาม domain, ดู §7)
  Tests/Editor/     345 .cs — EditMode tests
  Tests/PlayMode/   7 .cs   — PlayMode tests
  Scenes/           21 .unity
  Resources/Data/   40 CSV + 30 JSON — ข้อมูล/บาลานซ์ทั้งหมด
  Editor/           SteamReadyBuildPipeline.cs (build gate)
Doc/
  Dev/              สถานะโปรเจกต์ · checklist ปล่อยเกม · SOP
  Documentation/    เอกสารออกแบบ + integration checkpoints แยกตาม track
ProjectSettings/    EditorBuildSettings.asset (21 scenes), ProjectVersion.txt
AGENTS.md           กฎการแก้โค้ดในโปรเจกต์นี้
```

**Assembly definitions**

| asmdef | อ้างอิง |
|--------|---------|
| `FantasyMerchant.Runtime` | โค้ดเกมหลัก |
| `Assets/Scripts/Tools/Editor/FantasyMerchant.Tools.Editor.asmdef` | Runtime + TMP + UI |
| `Assets/Tests/Editor/FantasyMerchant.Tests.Editor.asmdef` | Runtime + Tools.Editor + TMP + InputSystem |
| `Assets/Tests/PlayMode/FantasyMerchant.Tests.PlayMode.asmdef` | Runtime |

`.gitignore` ตัด `Library/`, `Temp/`, `Logs/`, `*.log`, `[Tt]est[Rr]esults*.xml` → ผลเทส/ล็อกเป็นไฟล์ชั่วคราว ไม่ต้อง commit

---

## 4. สถานะ git ณ วันส่งต่อ (สำคัญ)

branch `pr-1` — **working tree ไม่สะอาด** มีงาน Phase NC ค้างอยู่ 28 รายการ:

**แก้ไข (modified)**
- `Assets/Scripts/World/WorldMovementBlockingRules.cs`
- `Assets/Scripts/World/WorldMovementBlockingScenePolicyRules.cs`
- `Assets/Scripts/World/WorldMovementObstacleColliderRules.cs`
- `Assets/Scripts/World/WorldMovementPlayerColliderShapeBridge.cs`
- `Assets/Scripts/World/WorldMovementPlayerFixedClampBridge.cs`
- `Assets/Scripts/World/WorldMovementPlayerLateClampBridge.cs`
- `Assets/Scripts/World/WorldMovementTagApplyRules.cs`
- `Assets/Tests/PlayMode/DeathPenaltyPlayModeTests.cs` (เพิ่ม test isolation flag)
- `Doc/Dev/Project_Systems_Status.md` · `Doc/Documentation/World_Navigation_Collision_Integration_Checkpoints.md`

**ไฟล์ใหม่ (untracked)**
- `Assets/Scripts/World/WorldMovementStuckEscapeRules.cs`
- `Assets/Scripts/World/WorldMovementObstacleColliderSizeRules.cs`
- `Assets/Scripts/World/WorldMovementPlayerBodyColliderHostRules.cs`
- `Assets/Scripts/World/WorldMovementGatherNodeObstacleRules.cs`
- `Assets/Scripts/World/WorldMovementGatherNodeSolidHost.cs`
- `Assets/Scripts/Tools/NcBlockingDiagnostic.cs` (editor-only diagnostic)
- เทสใหม่ 5 ไฟล์: `WorldMovementPlayerTagProtectionTests.cs` · `WorldMovementStuckEscapeRulesTests.cs` · `WorldMovementObstacleColliderSizeRulesTests.cs` · `WorldMovementPlayerBodyColliderHostRulesTests.cs` · `WorldMovementGatherNodeObstacleRulesTests.cs`

> ⚠️ **ไฟล์ `.meta` ของ `WorldMovementGatherNodeObstacleRules.cs`, `WorldMovementGatherNodeSolidHost.cs`, `WorldMovementGatherNodeObstacleRulesTests.cs` จะถูกสร้างตอนเปิด Unity ครั้งถัดไป — ต้อง commit `.meta` ไปด้วยทุกครั้ง**

**สิ่งที่แนะนำให้ทำทันที:** verify NC-A.7 (§5.4) → commit ทั้งชุดเป็น 1 commit ชื่อประมาณ *"Phase NC: open-world collision blocking (Fix 1–7) + editor diagnostic"*

---

## 5. 🔴 งานค้างกลางทาง — Phase NC (World Navigation & Collision)

**เป้าหมาย track:** ฮีโร่ / มอนสเตอร์ / NPC ต้องชนสิ่งกีดขวางในโลก open world (ไม่ใช่ dungeon ที่มี clamp ของตัวเอง) — เอกสารหลัก `Doc/Documentation/World_Navigation_Collision_Integration_Checkpoints.md`

### 5.1 สถาปัตยกรรมของระบบ (41 ไฟล์ใน `Assets/Scripts/World`)

```
PlayerController.FixedUpdate
  └─ PlayerMovementBlockingBridge.ResolvePosition
       └─ WorldMovementBlockingRules.ResolveMovement      ← กันทะลุ: ลอง to → slideX → slideY
            ├─ WorldMovementPlayAreaBoundsRules            ← ขอบแมป (Main 320×200)
            ├─ LakeBridgeWalkableRules                     ← น้ำ/สะพาน (§NC-D)
            ├─ WorldMovementTagBlockingRules.OverlapsSolid ← ชน collider ที่ tag = "Solid" (ข้าม trigger)
            └─ WorldMovementStuckEscapeRules               ← ติดในเนื้ออาคาร = ปล่อยให้เดินออก
  + WorldMovementPlayerFixedClampBridge / LateClampBridge  ← safety net ดึงกลับตำแหน่งปลอดภัย

bootstrap (AfterSceneLoad + 4 เฟรมโดย WorldMovementColliderSceneHost)
  WorldMovementColliderBootstrap.ApplyForActiveScene
    ├─ EnsurePerimeter                       ← กำแพงขอบแมป
    ├─ EnsureObstacleColliders               ← ใส่ solid ให้อาคาร (whitelist ใน ObstacleColliderRules)
    │    └─ WorldMovementObstacleColliderSizeRules  ← ขนาด solid ชิด sprite (ratio 0.9, floor 0.35)
    ├─ WorldMovementActorColliderBridge      ← solid ให้ NPC/มอนสเตอร์ (r=0.3)
    ├─ WorldMovementTagColliderBootstrap     ← ไล่ใส่ tag Solid / Trigger / FloorDeco / Bridge
    └─ EnsurePlayerMovementBridges           ← ติด bridge 4 ตัวบนฮีโร่
WorldMovementGatherNodeSolidHost (host แยก, rescan 0.5s)  ← solid ให้ต้นไม้/หิน + sync ตอนหมดยอด
```

**สวิตช์ควบคุมทั้งระบบ:** `WorldMovementBlockingScenePolicyRules`
- `TemporarilyDisableNc` — ปัจจุบัน **`false`** (ระบบเปิด) · ถ้าตั้ง `true` = ปิด NC ทั้งหมดจุดเดียว
- `SuppressForTests` — ใช้ใน PlayMode test เพื่อกัน NC ไปยุ่งกับ synthetic scene (ตั้งใน `DeathPenaltyPlayModeTests` SetUp/TearDown)

### 5.2 ประวัติการแก้ (Fix 1–7) — เก็บไว้เพื่อไม่ให้ผู้รับงานเดินซ้ำทางเดิม

| # | อาการที่รายงาน | Root cause จริง | วิธีแก้ | เทส |
|---|----------------|-----------------|---------|-----|
| 1 | เดินทะลุทุกอย่าง | `TemporarilyDisableNc = true` (พักระบบไว้ตอนทำ UI Polish) | พลิก const เป็น `false` | — |
| 2 | PlayMode แดง 1 เคส | NC bootstrap ไปสร้าง collider/clamp ใน synthetic test scene | เพิ่ม flag `SuppressForTests` | ใช้ใน `DeathPenaltyPlayModeTests` |
| 3 | ยังทะลุหมด | ระบบ tag **เขียนทับ tag ของ Player เป็น "Solid"** → `FindGameObjectWithTag("Player")` = null → bridge ไม่ติดบนฮีโร่ | guard ใน `WorldMovementTagApplyRules.ResolveTag`: ถ้ามี `PlayerController` → คืน `string.Empty` | `WorldMovementPlayerTagProtectionTests` (3) |
| 4 | กด WASD แล้วฮีโร่ไม่ขยับเลย | clamp เขียน `body.position` ทับ `MovePosition` ทุกสเต็ป และ `lastSafePosition` เองก็ถูกบล็อก → ตรึงถาวร | ไฟล์ใหม่ `WorldMovementStuckEscapeRules` (`AllowMoveWhileStuck`, `ShouldPinToSafePosition`) + hook 3 จุด | `WorldMovementStuckEscapeRulesTests` (5) |
| 5 | เดินได้แล้ว แต่ยังทะลุอาคาร | `MaxBuildingColliderSize = 0.6` cap ขนาด solid ของทุกอาคาร (บ้าน sprite 1×1 scale 1.5 → block แค่ 0.9 จาก 1.5) | ไฟล์ใหม่ `WorldMovementObstacleColliderSizeRules` — solid ชิด sprite (ratio 0.9, ไม่มี cap, floor 0.35) + ขยาย interact trigger ตาม · ยกเว้น `FarmZone*` ให้คงคอร์เล็ก 0.6 (พื้นฟาร์มต้องเดินทับได้) | `WorldMovementObstacleColliderSizeRulesTests` (6) |
| 6 | **กด `[E]` เข้าวาร์ปไม่ได้** (regression จาก Fix 3) | ทุกระบบ interact กรอง `other.CompareTag("Player")` แต่ Fix 3 ทำให้ bridge ติดจริงครั้งแรก → `PlayerColliderShapeBridge` ย้าย collider ไป child `MovementBodyCircle` ที่ **ไม่มี tag** → trigger ยิงแต่เช็ก tag ไม่ผ่าน → ไม่มี interaction candidate | ไฟล์ใหม่ `WorldMovementPlayerBodyColliderHostRules` — วาง `CircleCollider2D r=0.4` **บน root ที่ถือ tag Player** · ปิด box เดิม · ปิด collider บน child เก่า | `WorldMovementPlayerBodyColliderHostRulesTests` (6) |
| 7 | ยังเดินทะลุ **ต้นไม้/หิน** | ของที่ทะลุคือ `GatherNode_*` (`FarmGatherNode`) ซึ่งมีแต่ sprite + **CircleCollider2D trigger r=0.7** สำหรับ interact — `OverlapsSolid` ข้าม trigger ทั้งหมด และ object ไม่อยู่ใน whitelist | ไฟล์ใหม่ 2 ไฟล์ (ไม่แก้ไฟล์เดิม): `WorldMovementGatherNodeObstacleRules` (Tree/Rock บล็อก · GrassBush/ClayDeposit เดินทับได้ · ratio 0.75 เพื่อให้ solid อยู่ในวง trigger) + `WorldMovementGatherNodeSolidHost` (rescan 0.5s สร้าง solid + ปิด solid เมื่อ node หมดยอด กันกำแพงล่องหน) | `WorldMovementGatherNodeObstacleRulesTests` (7) |

**ผล verify ที่ผ่านแล้ว:** Fix 1–6 ยืนยัน runtime แล้ว (เดินได้, `[E]` วาร์ปได้) · EditMode **1162/1162** · PlayMode **44/44** (2026-08-26)

### 5.3 ยังค้างอยู่

| รายการ | สถานะ |
|--------|-------|
| EditMode re-run หลัง Fix 7 | ⏳ คาด **1169/1169** |
| Manual **NC-A.7** — ชนต้นไม้/หินตัน · `[E]` chop/mine ยังได้ · ฟันหมดแล้วเดินผ่าน (ไม่มีกำแพงล่องหน) · หญ้า/ดินเหนียวยังเดินทับได้ | ⏳ |
| Manual NC-A.1–A.5 (อาคาร/ขอบแมป/interior/สะพาน/ชน NPC) · NC-B (มอนสเตอร์) · NC-C (NPC) · NC-D (สะพาน vs น้ำ) | ⏳ |
| commit งาน Phase NC | ⏳ |

**Coverage audit ที่เจอแล้วแต่ยังไม่แก้ (รอเจ้าของโปรเจกต์สั่ง)**

| # | สิ่งที่พบ | ผลกระทบ |
|---|-----------|----------|
| 1 | `NpcShop*Merchant` มี `tag='Solid'` แต่ไม่มี solid collider จริง (`block=<none>`) | NC-A.5 "ชน NPC ไม่ทะลุ" อาจไม่ผ่าน |
| 2 | `WaterZone` (0, 1.5) ไม่มี collider เลย | เดินบนน้ำได้ |
| 3 | `Placed_*` (world marker ของอาคารที่วางเอง) sprite เล็กมาก (`Texture2D.whiteTexture` @64ppu ≈ 0.06 unit) | ถ้าใส่ solid ตอนนี้จะได้ floor 0.35 = **กำแพงล่องหน**ใหญ่กว่าภาพหลายเท่า — ต้องแก้ขนาด marker ก่อน |

### 5.4 วิธี verify Phase NC (ทำซ้ำได้)

1. เปิด `Main.unity` → Play
2. เครื่องมือ: `Assets/Scripts/Tools/NcBlockingDiagnostic.cs` (editor-only) — auto dump เต็ม ~2.5 วิหลังโหลด, sample สั้นทุก 1 วิเวลาฮีโร่ขยับ, กด **F6** สั่ง dump เพิ่ม
   *(F9 ชนกับ gold grant · F10 ถูก editor/OS ดัก — ใช้ F6)*
3. อ่านผลได้ 2 ทาง: Unity Console (`[NC] …`) หรือไฟล์ **`NcDiagnostic.txt`** ที่ root โปรเจกต์ (console ตัดบรรทัดยาว)
4. บรรทัดสำคัญ:
   - `sample pos=… blocked=… | area=… lake=… solid=… | near: …` — เหตุผลที่บล็อก/ไม่บล็อกของตำแหน่งปัจจุบัน
   - `VISIBLE within 18u of hero: …` — ไล่ sprite ทุกตัวรอบฮีโร่: `vis=` ขนาดที่เห็น เทียบ `block=` ขนาด solid จริง · บรรทัดที่ `block=<none>` = **เดินทะลุได้**
5. เจอของที่ `block=<none>` แล้วอยากให้บล็อก → เพิ่มระบบใหม่เป็นไฟล์ใหม่ (แพทเทิร์นเดียวกับ Fix 7) **ห้าม** ใส่ solid ให้ของที่ sprite เล็กกว่าขนาด floor เพราะจะกลายเป็นกำแพงล่องหน

---

## 6. สถาปัตยกรรม runtime (สิ่งที่ต้องเข้าใจก่อนแก้อะไร)

### 6.1 Bootstrap
`Assets/Scripts/Core/GameBootstrapper.cs` (🔒 owner-protected) เป็น hub เดียว: สร้าง/ผูก singleton ทั้งหมดตามลำดับ → CSV → ledger/inventory → time/daily/season/weather → map/tilemap/farm/fatigue → hero → boss/dungeon/city/finance → passive income → market → `SaveSystem.Initialize(...)` แล้ว subscribe `sceneLoaded` เพื่อ `EnsureRuntimeSceneSetup()` (spawn player, camera, zones ของ Main)
- `Update()` เดินเวลา: ทุก `secondsPerHour` (ค่า default 30 วินาทีจริง) = 1 ชั่วโมงในเกม; ชั่วโมง wrap → `DailyCycleSystem.AdvanceDay()`
- โหลดเซฟใน `Start()` **ไม่ใช่** `Awake()` (ต้องรอ building resync — ถ้าโหลดก่อนจะลบ marker อาคาร)
- นอกจากนี้มี bridge หลายสิบตัวที่ bootstrap ตัวเองด้วย `[RuntimeInitializeOnLoadMethod(AfterSceneLoad)]` (เช่น `InteractionManager`, `MainZoneWarpBootstrap`, UI panel บางตัว) — **ของหลายอย่างในฉากถูกสร้าง runtime ไม่ได้อยู่ใน scene asset**

### 6.2 Save / Load
`Assets/Scripts/Core/SaveSystem.cs` (🔒) — เก็บใน **PlayerPrefs** key `FantasyMerchant.SaveFile`
รูปแบบ: `SavePayload { version: 2, dataJson, signature = SHA256(salt + dataJson) }` ครอบ `GameSaveFile` (JsonUtility) · รองรับ legacy v1 ที่ไม่มี signature

**แพทเทิร์นสำคัญ — SaveBridge:** ระบบใหม่ **ไม่แก้** `SaveSystem` แต่ทำ static bridge ของตัวเอง (`Capture…` / `Apply…`) แล้วให้ `GameSaveHeroEquipmentWireBridge` ฝัง JSON ลง `GameSaveFile` หรือเก็บ PlayerPrefs key แยก ตัวอย่าง: `HeroInventorySaveBridge`, `EquipmentUpgradeSaveBridge`, `WorldFarmTileSaveBridge`, `FarmDecorationSaveBridge`, `NPCRelationshipSaveBridge`, `UtilityPlacedBuildingSaveBridge`, `HouseDecorationSaveBridge`, `GameClockSaveBridge`, `PlayerPositionSaveBridge`, `WeatherSaveBridge`, `MerchantProgressionSaveBridge`

**จุดที่เซฟ:** นอน (`SleepMainSaveInvoker` — flush bridge ทั้งหมดก่อน `SaveGame()`) และ Pause → Quit (`PauseMenuSetup`) · ครอบ error ด้วย `SaveSystemErrorNotifyBridge`

⚠️ **ความเสี่ยงที่ต้องรู้:** state กระจายหลาย store (main save + PlayerPrefs แยกของ relationship / merchant EXP / utilities / house / clock) → ถ้าเพิ่ม save path ใหม่ต้องเข้าคิวใน invoker เดิม ไม่งั้น desync

### 6.3 ข้อมูลแบบ data-driven
`Assets/Scripts/Core/CsvDataLibrary.cs` (🔒) โหลด `Resources.Load<TextAsset>("Data/…")` + `LoadAll("Data")` โดย **ข้าม** ไฟล์ prefix `Fixed_*` (ไฟล์ออกแบบสำรอง ไม่ใช่ schema runtime)
- ไม่มี CSV parser กลาง — แต่ละระบบ split เอง (`CropCatalog`, `CityBuildingSystem`, `DungeonSystem`, `PriceVolatilitySystem`)
- JSON ใช้ `JsonUtility.FromJson<T>` กับ DTO (`ItemDB.json` → `ItemDatabase`, `HeroRosterData.json`, `NPCData.json`, `OnboardingData.json` ฯลฯ)
- **แก้บาลานซ์ให้แก้ CSV/JSON ก่อน hardcode** (กฎใน `AGENTS.md`)

### 6.4 Scene & การเดินทาง
21 scenes: `Main`, `CityIndoor`, `ForestZone`, `LakeZone`, `Barn`, `Dungeon` + `ShopInterior_×15`
- API กลาง: `Assets/Scripts/Map/ZoneSceneTeleport.cs` — `LoadSceneWithSpawn` / `LoadSceneWithReturn`
- ตำแหน่ง spawn: `ZoneWarpSpawnPositionResolver` + late-apply bridge หลายตัว (ผู้เล่นยังไม่พร้อมตอน `sceneLoaded`)
- ตำแหน่งกลับ: `CityNavContext` / `ForestNavContext` / `LakeNavContext` / `ShopNavContext` / `BarnNavContext`
- เจ้าของทางเชื่อม: `CommerceHubWarp`, `ForestZoneWarp`, `CityExitPortal`, `ForestExitPortal`, `ShopInteriorDoor`, `LivestockBarnEntrance`, `DungeonGate`, `LakeNolandShopEntryDoor` ฯลฯ
- `MapZoneManager` + `ZoneTrigger` = โซนใน Main (Farm/City/DungeonEntrance) **ไม่ใช่** การโหลด scene

### 6.5 Interaction (สำคัญมากเวลาทำฟีเจอร์ world)
`Assets/Scripts/Core/InteractionManager.cs` — singleton auto-create
- component เรียก `RegisterCandidate(owner, point, canInteract, onInteract, priority, hintKey, hintLabel)` ใน `OnTriggerEnter2D` และ `UnregisterCandidate` ใน `OnTriggerExit2D`/`OnDisable`
- กด `E` → `PickClosest()`: **priority สูงชนะก่อน** เสมอ, เท่ากันจึงดูระยะ
- hint UI: `InteractionHintRegistry` → `InteractionHintUI` (แสดง `[E] Label`)
- ⚠️ implement `IInteractable` อย่างเดียว **ไม่พอ** — ต้อง `RegisterCandidate` ด้วย
- ⚠️ ทุกตัวกรองผู้เล่นด้วย `other.CompareTag("Player")` → collider ของฮีโร่ต้องอยู่บน object ที่มี tag (ที่มาของ NC Fix 6)

### 6.6 UI
`Assets/Scripts/UI` — **378 ไฟล์** (ใหญ่สุดในโปรเจกต์) `UIManager` ถือ dictionary ของ panel ตามชื่อ GameObject + `ShowPanel/HidePanel/TogglePanel` + toast/modal error
- แพทเทิร์นหลักคือ `*Bridge.cs` (ต่อ gameplay กับ UI, bootstrap ตัวเองตอน scene load) และ `*Rules.cs` (logic บริสุทธิ์ที่เทสได้)
- การ gate UI: `GamePhaseManager.OnPhaseChanged` + `ProgressiveUIGatekeeper` (ปลดตามวัน/เงื่อนไข) + onboarding coach marks
- การ wire UI ใน scene ทำผ่าน editor tool ไม่ใช่มือ: `SceneSetupTool`, `ZoneSceneSetupTool`, `ShopInteriorSetupTool`, `PrototypeImplementationTool`

### 6.7 เวลา
3 นาฬิกาไม่ sync กันอัตโนมัติ — ต้องรู้ว่าจะใช้ตัวไหน:

| ตัว | ไฟล์ | ใช้ทำอะไร |
|-----|------|-----------|
| `TimeSystem` | `Core/TimeSystem.cs` | ชั่วโมง 0–23 + `CurrentDay` (bootstrap เดินให้) |
| `DailyCycleSystem` | `Environment/DailyCycleSystem.cs` | **แหล่งความจริงของ "วัน" ใน gameplay** + `OnDayAdvanced` |
| `GameClock` | `Environment/GameClock.cs` | ปฏิทินละเอียด (นาที/เดือน/ปี) สำหรับ UI/ambient, save แยก |

ผู้ subscribe `OnDayAdvanced` ที่สำคัญ: passive income, `FarmSystem`/`WorldFarmTile` (การเติบโต), `AnimalFarmSystem`, wild mushroom / winter forest spawn, `CityFinanceSystem` + `DelinquencySystem` (สินเชื่อ), merchant EXP milestone, marriage daily gift, `UtilitiesManager`, economy dashboard, day-unlock curve
⚠️ ตอนโหลดเซฟใช้ `ApplyLoadedTotalDaysElapsed()` ซึ่ง **ไม่** ยิง `OnDayAdvanced` (กัน double-tick)

---

## 7. Inventory ระบบ gameplay

### 7.1 จำนวนไฟล์ตาม domain

| โฟลเดอร์ | .cs | โฟลเดอร์ | .cs |
|-----------|-----|-----------|-----|
| `UI` | 378 | `NPC` | 54 |
| `Farm` (รวม Decoration 53, Robin 4) | 209 | `Economy` | 48 |
| `City` | 98 | `Hero` | 42 |
| `Map` | 95 | `World` | 41 |
| `Combat` (Dungeon 66, BossRaid 20, BossHeart 5) | 92 | `Core` | 38 |
| `Utilities` | 75 | `House` | 37 |
| `Tools` (Editor 8) | 30 | `Equipment` | 26 |
| `Environment` | 23 | `Fishing` | 24 |
| `Ambient` | 17 | `Inventory` | 15 |
| `Player` | 13 | `Items` / `Systems` | 0 (ว่าง) |

### 7.2 สรุปรายระบบ + ที่เก็บข้อมูล

| Domain | ไฟล์หลัก | เก็บข้อมูลที่ไหน |
|--------|----------|------------------|
| **Economy** | `LedgerSystem` 🔒 · `InventorySystem` 🔒 · `MarketSystem` 🔒 · `CityFinanceSystem` 🔒 · `PriceVolatilitySystem` · `NpcShopSystem` · `CraftingSystem` | gold + `inventoryItems` + loan fields ใน main save · merchant EXP แยก key |
| **Hero** | `HeroRosterSystem` 🔒 · `HeroGradeExchangeSystem` 🔒 · `HeroProgressionSystem` · `HeroSwapSystem` · `FatigueSystem` · `HeroSitRestSystem` | roster snapshots ใน main save · progression/cooldown แยก bridge |
| **City / Building** | `CityBuildingSystem` (tier/maintenance/buff/raid durability) · `BuildingSystem` (world marker/placement) · `BuildingSynergySystem` · `PassiveIncomeSystem` · `CityBuffManager` | `placedBuildings` + `farmPlots` ใน main save |
| **Farm** | `WorldFarmTile` + `WorldFarmTillController` · `ActivePlantingSystem` / `ActiveWateringSystem` / `ActiveHarvestSystem` · `FarmGatherNode` · `AnimalFarmSystem` · `Decoration/FarmDecorationSystem` | main save + `WorldFarmTileSaveBridge` · `FarmDecorationSaveBridge` · `AnimalAffectionSaveBridge` |
| **NPC / Social** | `NPCRelationshipSystem` · `MarriageSystem` 🔒 · `ProposeInteraction` 🔒 · `WeddingShopNpc` 🔒 · `GiftInteraction` · `HeartEventSystem` · `KappaSpawnSystem` · `ZincraeFriendshipSystem` | **PlayerPrefs แยกทั้งหมด** (relationship / heart events / Zincrae) ไม่อยู่ใน main save |
| **Combat / Dungeon** | `Combat/Dungeon/DungeonSystem` · `MonsterSpawner` · `PlayerCombat` · `BossRaid/BossRaidManager` · `CityDefenseSystem` · `BossHeart/BossHeartManager` | raid flag บันทึกแต่ **abort on load** (ไม่ resume กลาง raid) |
| **House** | `HouseInteriorManager` (procedural, offset Y=420 — ยังไม่มี scene แยก) · `HouseDecorationSystem` · `HouseTierSystem` · `BedInteraction` · `TVNewsSystem` | decoration/tier แยก key · flag "อยู่ในบ้าน" ใน main save |
| **Fishing** | `FishingSystem` · `FishingSpot` · `FishingMiniGameUI` · `NolandLakeMerchantNpc` | ไม่มี state เฉพาะ (ปลาเข้ากระเป๋า hero) |
| **Utilities** | `UtilitiesManager` · `BuildingPlacementSystem` · `ElectricityService` / `WaterService` / `SanitationService` · `MikChangShop` | `UtilityPlacedBuildingSaveBridge` (key แยก) |
| **World (NC)** | ดู §5 | ไม่ persist — bootstrap ใหม่ทุกครั้งตาม scene |
| **Map** | `ZoneSceneTeleport` · `MapZoneManager` · warp/portal/door ทั้งหมด | scene + position ใน main save |
| **Environment** | `DailyCycleSystem` · `SeasonSystem` · `WeatherSystem` · `DayNightSystem` · `NightMarketController` | weather + วันใน main save · clock แยก |
| **Player** | `PlayerController` · `PlayerStats` · `DeathPenaltyHandler` · `StaminaDepletionHandler` | vitals ข้าม scene แบบ session |
| **Inventory / Equipment** | `HeroInventorySystem` (กระเป๋าฮีโร่ = เส้นทางหลัก) · `WardrobeSystem` · `EquipmentUpgradeSystem` · durability store | ฝัง JSON ใน main save + PlayerPrefs |
| **Ambient** | `PedestrianSpawner` + population/day-night rules | ไม่ persist |

🔒 = ห้ามแก้โดยไม่ได้รับอนุมัติจากเจ้าของโปรเจกต์ (ดู §10)

---

## 8. เทสอัตโนมัติ & วิธีรัน

### 8.1 ตัวเลขที่วัดได้จริง (2026-09-13)

| ชุด | ไฟล์ | `[Test]` | `[UnityTest]` | รวมเมธอด |
|-----|------|----------|---------------|-----------|
| `Assets/Tests/Editor` | 345 | 1,165 | 4 | **1,169** |
| `Assets/Tests/PlayMode` | 7 | 1 | 44 | **45** |

- ไม่มี `[TestCase]` / `[TestCaseSource]` / `[Values]` เลย → จำนวน attribute = จำนวนเคสจริง
- เอกสารเดิมอ้าง EditMode **1162** (ก่อน Fix 7) → ตอนนี้ควรได้ **1169** พอดี
- PlayMode: เอกสารอ้าง **44** = จำนวน `[UnityTest]` · มี `[Test]` sync อีก 1 ตัวใน `DeathPenaltyPlayModeTests` (ถ้า runner ขึ้น 45 ไม่ใช่เรื่องผิด)

### 8.2 convention ของเทส (ทำตามนี้เวลาเพิ่มฟีเจอร์)

| แบบ | จำนวน | ลักษณะ |
|-----|-------|--------|
| `*RulesTests.cs` | 157 ไฟล์ | เทส static class `*Rules` แบบ pure — ไม่มี scene ไม่มี MonoBehaviour (เร็ว, เสถียร) |
| `*BridgeTests.cs` | 61 ไฟล์ | เทส save/UI/runtime bridge (round-trip) |
| `*SystemTests.cs` | 26 ไฟล์ | สร้าง GameObject harness + `[SetUp]`/`[TearDown]` |
| PlayMode `*PlayModeTests.cs` | 7 ไฟล์ | `[UnityTest]` + `IEnumerator` สำหรับ flow ที่ต้องมีเฟรมจริง |

**แนวปฏิบัติที่ทีมนี้ใช้มาตลอด:** แยก logic ออกเป็น `static class …Rules` ที่ไม่มี Unity dependency → เทสใน EditMode ได้ 100% แล้วให้ MonoBehaviour/bridge เป็นแค่ตัวเรียก (ดู Fix 4–7 ใน §5.2 เป็นตัวอย่าง)

### 8.3 วิธีรัน

**GUI (แนะนำสำหรับ verify ปกติ):** `Window → General → Test Runner` → EditMode / PlayMode → Run All

**Batch mode (ต้องปิด Unity ก่อน เพราะ project lock):**

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.12f1\Editor\Unity.exe" `
  -batchmode -nographics `
  -projectPath "C:\New-FantasyMerchant_Master" `
  -runTests -testPlatform EditMode `
  -testResults "C:\New-FantasyMerchant_Master\TestResults-EditMode.xml" `
  -logFile "C:\New-FantasyMerchant_Master\UnityTest-EditMode.log"
```

เปลี่ยน `-testPlatform PlayMode` สำหรับ PlayMode · กรองด้วย `-testFilter "ClassA|ClassB"`

**ข้อควรระวังที่บันทึกไว้แล้ว**
- ❌ **ห้ามใส่ `-quit` คู่กับ `-runTests`** บน Unity 6 — editor จะออกก่อนเขียน `TestResults*.xml` (Unity ออกเองเมื่อเทสจบ)
- คำสั่งจะ return เร็วกว่าที่เทสจบจริง → ให้เช็ก process + การมีอยู่ของไฟล์ XML
- ผลเทส/ล็อกถูก gitignore → ไม่ต้อง commit และลบได้ตลอด
- ไม่มีสคริปต์ `.bat`/`.ps1` สำหรับรันเทสใน repo (คำสั่งอยู่ในเอกสารเท่านั้น)

**Build gate:** `Assets/Editor/SteamReadyBuildPipeline.cs` → เมนู `FantasyMerchant/Build/Validate Build Gate` หรือ `-executeMethod FantasyMerchant.Editor.SteamReadyBuildPipeline.ValidateBuildGate`

---

## 9. Dev hotkeys & editor tools (ช่วยเทสเร็วขึ้นมาก)

### 9.1 Hotkey ใน Play Mode (editor เท่านั้น — `Assets/Scripts/Tools`)

| Key | ผล | ไฟล์ |
|-----|----|------|
| `Shift+G` / `F9` | เพิ่มทอง | `EditorPlayGoldGrant` / `RuntimeTestGoldHotkey` |
| `F8` | ของคราฟต์ลงกระเป๋าฮีโร่ `[I]` | `TestItemGranter` |
| `Shift+P` | +80 merchant EXP · `Shift+9` reset shop level | `EditorPlayMerchantExpGrant` / `…Reset` |
| `Shift+L` | +1 level ฮีโร่ที่ใช้งาน | `EditorPlayHeroLevelGrant` |
| `Shift+D` | สึกอุปกรณ์เพื่อเทสซ่อม | `EditorPlayEquipmentWearGrant` |
| `Shift+W` | วัตถุดิบคราฟต์อาวุธ | `EditorPlayWeaponCraftGrant` |
| `Shift+M` | เห็ด · `Shift+N` กลางคืน · `Shift+8` night festival | `EditorPlayZincraeMushroomGrant` / `EditorPlayClockTestGrant` / `EditorPlayNightEventTestGrant` |
| `F6` | dump diagnostic ของ Phase NC | `NcBlockingDiagnostic` |
| `Z` | นั่งพัก (ฟีเจอร์จริงในเกม ไม่ใช่ debug) | `HeroSitRestSystem` |

### 9.2 Editor menu tools (`Assets/Scripts/Tools/Editor`)

| เมนู / ไฟล์ | หน้าที่ | แก้ scene? |
|-------------|---------|-----------|
| `FantasyMerchant/Setup Main Scene` — `SceneSetupTool` | wire Main.unity (player, zones, canvas, panel, HUD) | ✅ |
| `FantasyMerchant/Zone Scenes/*` — `ZoneSceneSetupTool` | สร้าง/wire ForestZone, CityIndoor, warp gate | ✅ |
| `FantasyMerchant/Shop Interiors/*` — `ShopInteriorSetupTool` | สร้าง scene ร้านค้า + ใส่ build settings | ✅ |
| `Tools/FantasyMerchant/Setup/*` — `PrototypeImplementationTool` | สร้าง hierarchy `Systems/GameBootstrapper` + assign reference ครบ | ✅ |
| `FantasyMerchant/Create Basic Enemy Prefabs` — `BasicEnemyPrefabFactory` | prefab ศัตรู MS001–MS007 | ✅ (asset) |
| `Tools/FantasyMerchant/Validate/…` — `BootstrapReferenceValidator` | ตรวจ reference ของ bootstrap (read-only) | ❌ |
| `FantasyMerchant/Debug/P1-C/*` — `ErrorUxManualTestEditorMenu` | ทำ save พัง/ลบ save, grant ต่าง ๆ | ❌ (แก้ save) |

⚠️ `MainSceneWiringTests` ผูกกับ `PrototypeImplementationTool` / `SceneSetupTool` → **ถ้าเพิ่ม UI ใน scene ต้องอัปเดต tool ด้วย** ไม่งั้นเทสแดง (เป็นกฎใน `AGENTS.md`)

---

## 10. กฎการแก้โค้ดในโปรเจกต์นี้ (`AGENTS.md`)

### ห้ามแก้โดยไม่ได้รับอนุมัติจากเจ้าของ (frozen)
`Core/GameBootstrapper.cs` · `Core/SaveSystem.cs` · `Core/CsvDataLibrary.cs` · `Economy/LedgerSystem.cs` · `Economy/InventorySystem.cs` · `Economy/MarketSystem.cs` · `Economy/CityFinanceSystem.cs` · `Hero/HeroRosterSystem.cs` · `Hero/HeroGradeExchangeSystem.cs`

### Stabilized — UI Polish track (verified runtime 2026-06-23)
`NPC/MarriageSystem.cs` · `NPC/ProposeInteraction.cs` · `NPC/WeddingShopNpc.cs` · `Inventory/MarriageWeddingRingInventoryBridge.cs`
(flow แต่งงาน/ขอแต่งงาน/ซื้อของเข้ากระเป๋าฮีโร่ ผ่าน EM 1142 + PM 44 + manual แล้ว — แก้เฉพาะเมื่อ owner อนุมัติ)

### แก้ได้ปกติ
UI layout/text/prefab hookup · art/audio/VFX · CSV tuning (ห้ามพัง parser contract) · editor utilities + `Doc/*` · เทสใหม่ใน `Assets/Tests/Editor/*`

### เช็กหลังแก้ทุกครั้ง
1. lint ไฟล์ที่แก้ 2. เช็กชื่อไฟล์/คลาส C# ซ้ำ 3. `Main.unity` ต้องตรงกับ setup tool/tests 4. sync เอกสารเมื่อพฤติกรรมเปลี่ยน 5. ห้าม push ระบบที่ integrate ไม่เสร็จ

### แนวทางที่ใช้จริงตลอด track ล่าสุด (ควรทำต่อ)
- ระบบใหม่ = **ไฟล์ใหม่** ไม่แก้ไฟล์ระบบเดิม (แยก `…Rules` = pure logic + `…Bridge`/`…Host` = ตัวต่อ Unity)
- แก้เฉพาะจุดที่เป็นปัญหา · ห้าม rewrite ทั้งไฟล์ · preserve structure/stable logic
- ทุกระบบที่ปิดงานต้องมี **integration checkpoint** ในเอกสาร + manual verify runtime + regression ผ่าน

---

## 11. ความเสี่ยง / หนี้เทคนิค (เรียงตามความสำคัญ)

| # | ประเด็น | ผลกระทบ | ไฟล์/จุดอ้างอิง |
|---|---------|----------|------------------|
| 1 | **งาน Phase NC ยังไม่ commit** | เสี่ยงหายถ้าเปลี่ยนเครื่อง/สลับ branch | §4, §5 |
| 2 | **Save state กระจายหลาย store** (main save + PlayerPrefs แยกของ relationship/merchant/utilities/house/clock) | Save & Quit อาจ desync · ทำ save slot หลายช่องยาก | `SleepMainSaveInvoker`, bridge ทั้งหมดใน §6.2 |
| 3 | **Inventory 2 ระบบ** — `Economy/InventorySystem` (legacy, อยู่ใน save) vs `Inventory/HeroInventorySystem` (กระเป๋าฮีโร่, ใช้จริงใน gameplay) | สับสนเวลาเพิ่มของ/ร้านใหม่ — ต้องเลือก path ให้ถูก (เคยเป็นบั๊ก "ซื้อของแล้วของไม่เข้ากระเป๋า") | `MarriageWeddingRingInventoryBridge`, `FarmPlotHeroBagBridge` |
| 4 | **Coverage ของ collision ยังไม่ครบ** | NPC/น้ำ/marker อาคารยังเดินทะลุ | §5.3 |
| 5 | Hero `assignedToCityDefense` เป็น **UI/Data only** — ไม่ลด siege damage จริง | ผู้เล่นเข้าใจผิดว่ามีผล | `HeroRosterSystem`, `CityDefenseSystem` |
| 6 | บ้านเป็น **procedural interior** (offset Y=420) ไม่มี scene แยก | ขยายฟีเจอร์ในบ้านลำบาก | `HouseInteriorManager` |
| 7 | Raid ที่เซฟกลางศึกถูก **ยกเลิกตอนโหลด** (Option B ตั้งใจ) | ผู้เล่นเสีย raid ถ้าเซฟกลางทาง | `SaveSystem`, `BossRaidManager` |
| 8 | Placeholder art หลายจุด (Kappa, Zincrae, ไอคอนร้าน, title background) | ยังไม่พร้อมปล่อยขาย | `KappaNpcSpawnVisualRules`, `ZincraeNpcVisualFactory`, `ShopPlaceholderSprites`, `OnboardingTitleScreenModal` |
| 9 | Test-only flag/stub ที่ต้องปิดก่อน ship | `allowDropsOutsideDungeonForTesting`, monster fallback, `CreateRuntimeStub()` | `DungeonSystem`, `MonsterSpawner`, `DungeonFloorDataCatalog` · ดู `Doc/TestOnlyRegistry.md` |
| 10 | comment ล้าสมัยบางจุด (เช่น `NPCRelationshipSystem` บอกว่าเป็น stub แต่ implement ครบแล้ว) | อ่านโค้ดเข้าใจผิด | `NPC/NPCRelationshipSystem.cs` |
| 11 | โฟลเดอร์ว่าง `Assets/Scripts/Items`, `Assets/Scripts/Systems` | โครงที่ไม่ได้ใช้ | — |

---

## 12. แผนที่แนะนำสำหรับผู้รับงาน (ลำดับ)

1. **ปิด Phase NC** — รัน EditMode ให้ได้ 1169, manual NC-A.7, แล้ว commit (ประเมิน: 1 วัน)
2. **ปิด coverage ที่เหลือของ NC** ตาม §5.3 — เริ่มจาก NPC (ข้อ 1) เพราะอยู่ใน checklist NC-A.5 อยู่แล้ว, แล้ว `WaterZone`, แล้วค่อยตัดสินใจเรื่อง `Placed_*` marker (ต้องแก้ขนาด sprite ก่อน) (2–3 วัน)
3. **manual NC-B / NC-C / NC-D** (มอนสเตอร์ / NPC / สะพาน-น้ำ) แล้วปิด track + อัปเดต `Project_Systems_Status.md` (1–2 วัน)
4. **เดินหน้า `Release_Readiness_Checklist.md`** §1–8, §10–11 — ส่วนใหญ่เป็น manual play smoke: shop interior 15 ร้าน, raid flow ใน play, player build smoke (R-C)
5. **งานหนี้เทคนิคที่คุ้มทำก่อนปล่อย:** รวม save story ให้เป็นเรื่องเดียว (§11 ข้อ 2) และตัดสินใจเรื่อง inventory 2 ระบบ (§11 ข้อ 3)
6. **Art/asset pass + ปิด test-only flag** ตาม `Doc/TestOnlyRegistry.md` ก่อน build ขาย

---

## 13. สารบัญเอกสาร (ไฟล์ที่ต้องอ่าน แยกตามเรื่อง)

| เรื่อง | ไฟล์ |
|--------|------|
| **สถานะระบบทั้งโปรเจกต์** | `Doc/Dev/Project_Systems_Status.md` |
| **เกณฑ์ก่อนปล่อยเกม** | `Doc/Dev/Release_Readiness_Checklist.md` |
| **checkpoint รวมทุกระบบ** | `Doc/Dev/Integration_Checkpoints.md` (103 KB — ใหญ่สุด) |
| **งานค้าง Phase NC** | `Doc/Documentation/World_Navigation_Collision_Integration_Checkpoints.md` |
| ออกแบบเกมภาพรวม | `Doc/Documentation/FantasyMerchant_MasterPlan_v7.md` · `FantasyMerchant_GameDesign_v3.md` · `Doc/Design/GameDesign_Overview.md` |
| UI / onboarding | `Doc/Documentation/UI_Polish_Onboarding_Dialog_Design_v3_2/` (รวม integration checkpoints + fix checkpoints) · `UI_Feedback_Polish_Design_v2_2.md` |
| ฟาร์ม | `Doc/Documentation/FarmEnhancement/` (design v1.1–v1.3 + VERIFY checkpoint ทีละข้อ + `FarmEnhancement_Daily_Progress_Matrix.md`) |
| อุปกรณ์ฟาร์ม / คราฟต์ | `Doc/Documentation/FarmEquipment_Craf/` · `FoodCraft_BuffSystem_v1_0/` · `WeaponCraft_ByHero_v1_2/` |
| Hero | `Doc/Documentation/Hero_System_Design_/` |
| ดันเจียน / lake / day-night | `Doc/Documentation/PHASE_Dungeon_Integration_Checkpoints.md` · `DUNGEON_FloorLayouts.md` · `Lakezone and Dungeon/` |
| เมือง / อาคาร / utilities | `Doc/Documentation/BuildingData.md` · `PHASE4_Utilities.md` · `PHASE4_UtilityShop.md` · `Ui polish and onboarding design/Building_Catalog_Data_Spec_v1_0.md` |
| NPC / บทสนทนา / ความสัมพันธ์ | `Doc/Documentation/NPCDialogue_Design.md` · `NPCRelationship_Design.md` · `KappaSystem_Implementation_Checklist.md` |
| บ้าน / แต่งบ้าน | `Doc/Documentation/HouseDecoration_Design.md` · `HouseDecoration_ImplementationPlan.md` |
| ข้อมูล/บาลานซ์ | `Doc/Documentation/GameData_FarmAndCraft.md` · `MonsterDropData.md` |
| scene / zone layout | `Doc/Dev/MultiSceneZoneLayout.md` |
| import asset | `Doc/Dev/Asset_Import_SOP.md` |
| smoke test 5 นาที | `Doc/Dev/Unity_PlayMode_Smoke_5min.md` |
| flag ที่ใช้เทสเท่านั้น | `Doc/TestOnlyRegistry.md` |

---

## 14. Handoff checklist — สิ่งที่ควรส่งมอบ/ยืนยันกับเจ้าของโปรเจกต์

- [ ] commit งาน Phase NC (พร้อมไฟล์ `.meta`) และ push branch `pr-1`
- [ ] ยืนยันผล EditMode **1169/1169** + PlayMode **44/44** พร้อมสกรีนช็อต Test Runner
- [ ] manual NC-A.7 ผ่าน (ต้นไม้/หินตัน · `[E]` ยังใช้ได้ · ไม่มีกำแพงล่องหน)
- [ ] ตัดสินใจ coverage 3 ข้อใน §5.3 (NPC / WaterZone / `Placed_*`)
- [ ] ส่งต่อสิทธิ์: repo remote, Unity license, Steam build credential (ถ้ามี)
- [ ] ยืนยันว่าไฟล์ frozen ใน §10 ยังห้ามแก้เหมือนเดิม หรือปลดล็อกเป็นรายไฟล์
- [ ] ตกลงเรื่อง roadmap §12 ว่าจะไป release หรือไปหนี้เทคนิคก่อน

---

*รายงานนี้สร้างจากการอ่านโค้ด/เอกสาร/git จริงในวันที่ 2026-09-13 — ตัวเลขที่วัดได้เองระบุไว้ใน §8.1 หากต่างจากเอกสารเก่า ให้ถือรายงานนี้เป็นค่าล่าสุด*
