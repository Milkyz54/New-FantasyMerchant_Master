# World Navigation & Collision — Integration Checkpoints

## 2026-12-28 · §IC-1228

| ระบบ | หลักฐานตรวจซ้ำ |
| --- | --- |
| พื้นที่และระดับอาคาร | BuildingRoomTests ตรวจคู่โบนัสและขนาดจริง · BuildingRoomPlayModeTests ตรวจที่วางและอัปเกรด · BuildingWorksPlayModeTests ตรวจป้ายระดับ |
| ฝน หมอก น้ำท่วม | WorldLookPlayModeTests ตรวจการเปลี่ยนแหล่งอากาศและเข้าบ้าน · StormReducesOnlyTodaysBuildingPayout ตรวจรายได้และวันสรุป |
| เศรษฐกิจ | WeatherEconomySeasonalSettlement ตรวจพื้นที่ การปิดบัญชีซ้ำและเป้าหมาย 120 วัน |
| ซื้อขายและคราฟต์ | ShopGoodsPlayModeTests · FailedCraftKeepsBothStores ตรวจคืนของและลองใหม่ · CraftCannotWrapAnExistingStackInEitherStore ตรวจจำนวนสูงสุด |
| ตู้เสื้อผ้า | WardrobePagePlayModeTests ตรวจฝากและถอน |
| เซฟ | NewGameProfileResetV9Tests ตรวจเริ่มใหม่และข้อมูลเสีย · BrokenMainRestoresLastCommittedGold ตรวจเซฟและกู้ใน Main |

> **21 ธ.ค. 2026 · feature/v9-synergy** ดู [กฎทั้ง 10 คู่และวิธีทดสอบต่อ](../Dev/Synergy_V9_Handoff.md) สำหรับสาขานี้ 75966b0 ผ่าน Synergy 39/39 และ PlayMode 70/70 · EditMode 1851/1852 ติดเคส PlayerPrefs บน Mac ที่ล้มเหลวบน main เดิมด้วย ข้อมูล SY007 และ Crit ด้านล่างเป็นประวัติก่อนปรับ SY005 เป็นรายได้ห้องทดลอง และ SY009 เป็น ATK

> ❗ **สรุปสถานะระบบรวม ให้ยึด** [`Doc/Dev/Project_Systems_Status.md`](../Dev/Project_Systems_Status.md) **(อัปเดท 2026-12-01)** — ไฟล์นี้คือ**เช็กพอยต์รายระบบพร้อมหลักฐาน**ของงานที่ปิดในรอบ 2026-11 (ยังใช้อ้างอิงได้)

> **สถานะ 2026-06-24:** โค้ด NC-A/B/C/D ลงครบ · **เปิดระบบแล้ว** (re-run Phase NC) · EditMode **1142/1142** หลังเปิด · manual Play Mode รอ verify
>
> **🔧 Root cause "เดินทะลุหมดทุกโซน" (2026-06-24):** `WorldMovementBlockingScenePolicyRules.TemporarilyDisableNc` ถูกตั้ง `= true` (พักระบบไว้ตอนทำ P1–P6 กัน collision ครึ่งๆ มากวน) → `ShouldApplyOpenWorldBlocking()` คืน false เสมอ → bootstrap ไม่สร้าง perimeter/collider/player-clamp เลย สวิตช์นี้ gate ทั้งระบบจุดเดียว (blocking rules · player fixed/late clamp · rigidbody policy · collider bootstrap · enemy/npc bridge)
>
> **🔧 Fix 1 (surgical · พลิก const ตัวเดียวตามที่คอมเมนต์สั่ง):** `TemporarilyDisableNc = true → false` · ไม่ rewrite · ไม่แตะไฟล์อื่น
>
> **🔧 Fix 2 (test isolation):** เปิด NC แล้ว PlayMode `DeathPenaltyPlayModeTests.Confirm_AppliesPenalty_RestoresHp_AndWarpsHome` แดง — bootstrap NC ไปสร้าง collider/clamp ทับ player ใน synthetic test scene ดึงตำแหน่งหลุดจากจุด warp (ไม่ใช่บั๊ก gameplay จริง — บ้านใน Main เดินได้) แก้ด้วย flag `WorldMovementBlockingScenePolicyRules.SuppressForTests` (ตามแพทเทิร์น `BlockSceneLoadForTests`/`SuppressRestoreForTests` เดิม) ตั้งใน SetUp/TearDown ของ test เท่านั้น
>
> **🔧 Fix 3 — "ยังเดินทะลุหมดหลังเปิด NC" (root cause จาก runtime diagnostic F10, 2026-06-24):** ระบบ tag ของ NC (`WorldMovementTagApplyRules.ResolveTag` → `IsSolidObject` → `IsActorRoot`) **เขียนทับ tag ของ Player จาก `"Player"` → `"Solid"`** เพราะ player นับเป็น actor root. ผลลูกโซ่: (1) `IsActorRoot(player)` พึ่ง `CompareTag("Player")` → พอ tag กลายเป็น Solid ก็คืน false → player หลุดจากการเป็น actor; (2) `GameObject.FindGameObjectWithTag("Player")` คืน null → `WorldMovementColliderBootstrap.AttachPlayerLateClamp` ไม่ติด movement bridge บน player ตัวจริง (ColliderShape/RbPolicy/Fixed+LateClamp = ไม่ติด) → rb ยังเป็น Dynamic + clamp safety-net ตาย. ตรวจด้วย runtime diagnostic (F10) log: `PC[0] 'Player' tag='Solid' ... bridges Shape=False RbPolicy=False FixedClamp=False LateClamp=False`.
>
> **🔧 Fix 3 (surgical · จุดเดียว):** ใส่ guard ต้น `WorldMovementTagApplyRules.ResolveTag()` — ถ้า object มี `PlayerController` ให้คืน `string.Empty` (ไม่แตะ tag) → player คง `"Player"` เสมอ. actor-blocking ของ NPC/monster ไม่เปลี่ยน (ใช้ `IsActorRoot` ไม่ใช่ tag). ไฟล์ใหม่ diagnostic-only: `Assets/Scripts/Tools/NcBlockingDiagnostic.cs` (F10, editor-only). ไม่ rewrite ไฟล์ใด · ไม่แตะ logic เสถียรอื่น.
>
> **🧪 Test (Fix 3):** `Assets/Tests/Editor/WorldMovementPlayerTagProtectionTests.cs` — ResolveTag(player)=empty · player คง tag "Player" หลัง apply · Wall_ ยังได้ Solid (ยืนยัน scope แคบ)
>
> **🔧 Fix 4 — "กด WASD แล้วฮีโร่ไม่ขยับเลย" (deadlock ที่โผล่หลัง Fix 3 ทำให้ clamp ทำงานจริงครั้งแรก):** เมื่อ bridge ติดได้แล้ว `WorldMovementPlayerFixedClampBridge` (order 200 · รันหลัง `PlayerController.FixedUpdate`) เขียน `body.position = lastSafePosition` ทุกสเต็ปที่ตำแหน่งปัจจุบันถูกบล็อก — การเขียน position ตรงๆ **ยกเลิก `MovePosition` ที่ค้างอยู่ในเฟรมนั้น** และถ้า `lastSafePosition` เองก็ถูกบล็อก (เช่น เซฟไว้ตอน NC ปิด ฮีโร่ยืนคาบ collider อาคาร → `Awake` จำตำแหน่งที่บล็อกเป็น safe cell) ฮีโร่จะถูกตรึงถาวร · ซ้ำร้าย `ResolveMovement` คืน `from` เมื่อ to/slideX/slideY ถูกบล็อกหมด (อยู่ใน geometry = ทุกทิศบล็อก) → ออกไม่ได้เลย = WASD ไม่ทำอะไร
>
> **🔧 Fix 4 (ระบบใหม่ = ไฟล์ใหม่ + hook จุดเล็ก 3 จุด):** `Assets/Scripts/World/WorldMovementStuckEscapeRules.cs` (pure predicates 2 ตัว: `AllowMoveWhileStuck` · `ShouldPinToSafePosition`) · hook: (1) `WorldMovementBlockingRules.ResolveMovement` — ก่อน `return from` ถ้า origin ถูกบล็อกอยู่แล้วให้ปล่อยเดินออก (ไม่แตะ happy path/slide เดิม · query เพิ่มเฉพาะกรณีบล็อกหมด) · (2)+(3) `WorldMovementPlayerFixedClampBridge` / `WorldMovementPlayerLateClampBridge` — pin กลับ safe cell เฉพาะเมื่อ safe cell นั้นว่างจริง ถ้าบล็อกทั้งคู่ให้ปล่อย clamp
>
> **🧪 Test (Fix 4):** `Assets/Tests/Editor/WorldMovementStuckEscapeRulesTests.cs` (5 เคส) — origin บล็อก→เดินออกได้ · origin ว่าง→ยัง block ปกติ (ไม่ walk-through) · pin เมื่อ safe cell ว่าง (safety net เดิมคงอยู่) · ทั้งคู่บล็อก→ปล่อย clamp
>
> **🔧 Fix 5 — "เดินได้แล้ว แต่ทะลุสิ่งกีดขวางหมด" (§NC-TAG STEP 2 · ยืนยันด้วย log จริง):** diagnostic ตัดสาเหตุออกหมดแล้ว — `WouldBlockPosition(here)=False` · `outsidePlayArea=False` · `lake=False` · `overlapsSolid=False` · `near: <no non-trigger>` · bridge ติดครบ (`Shape/RbPolicy/FixedClamp/LateClamp=True`) · `tag='Player'` (Fix 3 อยู่) · `GATE CanMove=True` ⇒ **ไม่ใช่ escape rule / ไม่ใช่ play area / ไม่ใช่ gate** แต่คือ **ขนาด collider ของอาคารเล็กเกินจนไม่โดน**: `WorldMovementObstacleColliderRules.MaxBuildingColliderSize = 0.6f` cap ขนาด solid ของทุกอาคารไว้ 0.6 local (`House` sprite 1×1 scale 1.5 → block แค่ 0.9 world เทียบภาพ 1.5) → ฮีโร่ (r=0.4) เดินผ่านขอบนอกของทุกอาคารได้ · log ยืนยัน `Solid(nonTrigger)=16` มีจริงแต่กระจุกเล็ก + perimeter อยู่ไกลที่ ±160/±100
>
> **🔧 Fix 5 (ระบบใหม่ = ไฟล์ใหม่ + hook 2 จุด):** `Assets/Scripts/World/WorldMovementObstacleColliderSizeRules.cs` — ขนาด solid ชิด sprite (`SpriteFitRatio 0.9` · ไม่มี cap บน · floor 0.35) + `ResolveMinInteractTriggerLocalSize` ให้ interact trigger โตตาม solid (`InteractReachWorld 0.65` = รัศมีฮีโร่ + margin · ไม่ต่ำกว่าเดิม 2.0) · **ยกเว้น `FarmZone*` คงคอร์เล็ก 0.6 เดิม** เพื่อไม่ให้พื้นฟาร์มกลายเป็นกำแพง (ขุด/ปลูก/รด/เก็บ ต้องเดินทับได้) · hook: `WorldMovementObstacleColliderRules.ResolveColliderSize` (delegate) + `EnsureMinInteractTriggerOnRoot` (min size) · ลบ const ที่ตายแล้ว 3 ตัว · ไม่ rewrite · ไม่แตะ whitelist/โครงสร้างอื่น
>
> **🧪 Test (Fix 5):** `Assets/Tests/Editor/WorldMovementObstacleColliderSizeRulesTests.cs` (6 เคส) — sprite 1×1→0.9 · sprite ใหญ่ไม่ถูก cap · sprite จิ๋วได้ floor · `FarmZone_Sprite` คงคอร์ 0.6 · trigger เลย solid + ไม่ต่ำกว่า 2.0 · trigger ชดเชย scale
>
> **🔧 Fix 6 — "กด E เข้าวาร์ปไม่ได้" (regression จาก Fix 3 · root cause ชัด 100%):** ทุกระบบ interact ในเกมกรอง trigger ด้วย `other.CompareTag("Player")` (`ForestZoneWarp` · `CommerceHubWarp` · `DungeonGate` · `ShopInteriorDoor` · `HouseInteraction` · `FishingSpot` · pickup ทั้งหมด — ~20 ไฟล์) แต่ `WorldMovementPlayerColliderShapeBridge` ย้าย collider จริงของฮีโร่ไปไว้บน **child `MovementBodyCircle` ที่ไม่มี tag** แล้วปิด BoxCollider2D บน root → collider ที่วิ่งเข้า trigger คือ child (tag `Untagged`) → เช็ก tag ไม่ผ่าน → ไม่มีการ `RegisterCandidate` → กด E/F ไม่เกิดอะไร (ก่อน Fix 3 bridge นี้ไม่เคยติดเพราะ tag Player ถูกเขียนทับ จึงยังใช้ box บน root ที่มี tag → ตอนนั้น interact ปกติ)
>
> **🔧 Fix 6 (ระบบใหม่ = ไฟล์ใหม่ + hook จุดเดียว):** `Assets/Scripts/World/WorldMovementPlayerBodyColliderHostRules.cs` — body collider ต้องอยู่บน **object เดียวกับที่ถือ tag "Player"**: `EnsureBodyColliderOnRoot` ใส่ `CircleCollider2D r=0.4` (รูปทรงกลม กันมุมกล่องติดขอบ — เจตนาเดิมของ bridge) **บน root** · ปิด BoxCollider2D เดิม · ปิด collider บน child `MovementBodyCircle` เก่าถ้ามี (กัน double-block) · `IsInteractionVisibleHost` = predicate สำหรับ test · hook: `WorldMovementPlayerColliderShapeBridge.ConfigureColliderShape` เรียก rules (เอา logic สร้าง child ออก) · ไม่แตะไฟล์ interact ทั้ง ~20 ไฟล์ · radius/พฤติกรรม block เท่าเดิม (`ResolveBodyRadius` ยังได้ 0.4)
>
> **🧪 Test (Fix 6):** `Assets/Tests/Editor/WorldMovementPlayerBodyColliderHostRulesTests.cs` (6 เคส) — collider อยู่บน root ที่มี tag · box ถูกปิด · เรียกซ้ำไม่ได้ collider ซ้อน · child เก่าถูกปิด · `IsInteractionVisibleHost` false เมื่ออยู่บน child / true เมื่ออยู่บน root
>
> **🔍 เครื่องมือ verify runtime:** `Assets/Scripts/Tools/NcBlockingDiagnostic.cs` (editor-only) — auto dump เต็มที่ ~2.5s หลังโหลด + sample สั้นทุก 1s เวลาฮีโร่ขยับ · **F6** สั่ง dump เพิ่ม (F9 ชนกับ `EditorPlayGoldGrant` · F10 ถูก editor/OS ดัก) · **ใหม่ใน Fix 6:** section `VISIBLE within 18u` ไล่ชื่อ sprite ทุกตัวรอบฮีโร่พร้อม `vis=` (ขนาดที่เห็น) vs `block=` (ขนาด solid จริง) และ `add=` (`ShouldAddSolidCollider`) → บรรทัดที่ `block=<none>` คือของที่เดินทะลุได้ ใช้ปิด coverage ที่เหลือแบบตรงจุด · **ใหม่ใน Fix 7:** dump เต็มถูกเขียนลงไฟล์ `NcDiagnostic.txt` ที่ root โปรเจกต์ด้วย (console ตัดบรรทัดยาว อ่านไม่ครบ)
>
> **🔧 Fix 7 — "ยังเดินทะลุต้นไม้/หิน" (root cause จาก log จริง + ไฟล์ scene · ยืนยันได้ 100%):** ของที่ฮีโร่เดินทะลุคือ **`GatherNode_*` (`FarmGatherNode`)** ไม่ใช่อาคาร — log ระหว่างเดินขึ้น `[UI Prompt] Press E to chop (needs Axe)` / `to mine (needs Shovel)` / `to cut (needs Sickle)` ทุกครั้งที่เดิน**ทับ** node · ตรงกับสีในจอ: Tree เขียวเข้ม scale (0.9,1.4) · Rock เทา (0.9,0.8) · GrassBush เขียวสด (0.85,0.6) · ClayDeposit น้ำตาล (0.85,0.7) จาก `FarmGatherRuntimeSpawner.ColorFor/ScaleFor` (12 ตัวต่อ scene) · สาเหตุ: `FarmGatherNode.EnsureCollider` สร้างแต่ **CircleCollider2D trigger r=0.7** (ใช้ interact) → `OverlapsSolid` ข้าม trigger ทั้งหมด + object ไม่เข้า whitelist ของ `ShouldAddSolidCollider` → ไม่มี solid ให้ชนเลย
>
> **🔧 Fix 7 (ระบบใหม่ = ไฟล์ใหม่ 2 ไฟล์ · ไม่แก้ไฟล์ระบบเดิมแม้จุดเดียว):** `Assets/Scripts/World/WorldMovementGatherNodeObstacleRules.cs` (pure rules: `ShouldBlockKind` = Tree/Rock บล็อก · GrassBush/ClayDeposit เดินทับได้ตามลูปฟาร์ม · `SolidFitRatio 0.75` เล็กกว่า ratio ของอาคาร (0.9) เพราะ trigger ของ node ตรึงที่ 0.7 local ไม่ถูกขยาย — solid ต้องอยู่ในวง trigger ไม่งั้น block ก่อน `OnTriggerEnter2D` แล้วกด [E] ไม่ติด · `KeepsInteractReachable` เป็น guard ของเงื่อนไขนี้ · `ShouldSolidBlock` ปิด solid ตาม sprite/trigger ที่ถูกซ่อนเวลา node หมดยอด) + `Assets/Scripts/World/WorldMovementGatherNodeSolidHost.cs` (host เดี่ยว `RuntimeInitializeOnLoadMethod` · rescan 0.5s สร้าง child `MovementBlockCollider` tag Solid ให้ node ที่ต้องบล็อก แล้ว sync `enabled` ตามความมองเห็น — **ตัดปัญหากำแพงล่องหนหลังฟันต้นไม้** · rescan เพราะ node ถูก spawn หลัง scene load 2 เฟรม และ respawn ข้ามวัน ซึ่ง bootstrap หน้าต่าง 4 เฟรมครอบไม่ถึง) · gate ด้วย `ShouldApplyOpenWorldBlocking()` ทั้ง install และ update (test isolation เดิมยังใช้ได้)
>
> **🧪 Test (Fix 7):** `Assets/Tests/Editor/WorldMovementGatherNodeObstacleRulesTests.cs` (7 เคส) — Tree/Rock บล็อก · Grass/Clay เดินทับได้ · sprite 1×1→0.75 · sprite จิ๋วได้ floor 0.3 · ขนาดที่ resolve ยังอยู่ในวง trigger · solid ใหญ่เกินถูก reject · node หมดยอด/sprite ซ่อน → หยุดบล็อก
>
> **📋 Coverage audit ที่เหลือ (เจอจากรอบนี้ · ยังไม่แตะ รอมิ้วสั่ง):** (1) `NpcShop*Merchant` มี `tag='Solid'` แต่ `block=<none>` — actor solid child หายไป กระทบ NC-A.5 (ชน NPC ไม่ทะลุ) · (2) `WaterZone` (0,1.5) ไม่มี collider เลย → เดินบนน้ำได้ · (3) `Placed_*` marker ของอาคารที่วางเอง sprite เล็กมาก ถ้าใส่ solid จะเป็นกำแพงล่องหน ต้องแก้ขนาด marker ก่อน
>
> **⏳ Coverage ที่รู้แล้วว่ายังขาด (รอ log ยืนยันก่อนแก้):** object ที่มีแต่ SpriteRenderer และไม่อยู่ใน whitelist จะถูก `IsFloorDeco` จับเป็น FloorDeco = เดินทะลุ เช่น `Placed_*` (world marker ของอาคารที่วางเอง จาก `BuildingSystem.SpawnPlacementWorldMarker`) — **ยังไม่ใส่ solid** เพราะ sprite ของ marker กลุ่มนี้เล็กมาก (`Texture2D.whiteTexture` 64 ppu ≈ 0.06 unit) ถ้าใส่ตอนนี้จะได้ floor 0.35 local = กำแพงล่องหนใหญ่กว่าภาพหลายเท่า · ต้องดู `VISIBLE` log ก่อนว่าอันที่ชนจริงคือตัวไหน แล้วค่อยกำหนดขนาดให้ตรงภาพ
>
> **✅ Regression:** EditMode **1162/1162** · PlayMode **44/44** (หลัง Fix 6 · มิ้ว 2026-08-26) · **NC-A.6 `[E]` warp ผ่านแล้ว** (Fix 6 ยืนยัน runtime) · ⏳ Fix 7 รอ re-run (คาด EditMode **1169**) + manual ชนต้นไม้/หิน

---

## สถานะปัจจุบันใน repo (audit 2026-05-26)

| Layer / tag | ใช้กับ §NC |
|-------------|-----------|
| **Ground** (layer 6) | กำแพงดันเจียน · ต้นไม้ grid — `DungeonFloorLayoutPhysics` |
| **Default** (0) | ผนัง interior (`ShopInteriorBoundaryVisuals`) · collider อาคาร bootstrap |
| **Water** (4) | ยังไม่ block การเดินเอง — §NC-D ใช้ `LakeBridgeWalkableRules` (rect ใต้ ForestRoot) |
| **Player** tag | ฮีโร่ |
| **Solid** · **Trigger** · **FloorDeco** · **Bridge** (Unity Tags) | §NC tag-based blocking + interact walkable |
| **Trigger** colliders | warp · ประตู · FishingSpot — `IsTrigger=true` |

| Scene | Collider ที่มี | §NC แก้ |
|-------|----------------|--------|
| **Main** | zone triggers · พื้น bootstrap | NC-A rules + Physics2D |
| **ForestZone** | ForestTrail · WaterZone · Lake gate | NC-A + WaterZone rect |
| **CityIndoor** | InteriorBoundary walls | NC-A + NC-C |
| **LakeZone** | SeaZone · สะพาน runtime | NC-A + NC-D |
| **Dungeon** | Ground layer walls | **ไม่แตะ** — clamp เดิม |

## สถานะก่อน NC (audit 2026-05-24)

| โซน / ตัว | มี collision ชัดเจน? | หมายเหตุ |
|-----------|------------------------|----------|
| **Dungeon** | ✅ บางส่วน | `DungeonEnemyWallCollisionClamp` + `DungeonFloorLayoutMovementClamp` (กำแพง/ต้นไม้ grid) |
| **ฮีโร่ (Main/Forest/City/Lake)** | ⚠️ พึ่ง Physics2D | `PlayerController` → `Rigidbody2D.MovePosition` — ขึ้นกับ collider ใน scene |
| **มอนสเตอร์นอกดันเจียน** | ⚠️ ไม่ครบ | `EnemyChaseAI` → `MovePosition` ไม่มี clamp แบบ dungeon |
| **NPC คนเดิน (CityIndoor)** | ❌ ไม่มี | `ShopNpcWander` → `transform.position` ใน bounds เท่านั้น |
| **Lake สะพาน** | ⚠️ เฉพาะ gameplay ตกปลา | `LakeFishFoodUseRules` / `LakeFishingBridgeCastRules` — **ไม่ใช่** block การเดิน |

### รูป 730 EditMode + 44 PlayMode ถือว่าผ่านข้อนี้ไหม?

**ยังไม่ถือว่าผ่าน §NC** — regression รวมยืนยันว่า **ระบบเดิมไม่แตก** แต่:

- `ZoneNavContextTests` (3) = เก็บตำแหน่ง warp ระหว่าง scene **ไม่ใช่** collision
- `DungeonEnemyWallCollisionRulesTests` = เฉพาะดันเจียน
- **ไม่มี** test ชื่อ collision/open-world/bridge/water block

**สรุป:** รูป = ✅ **Pre-Flight / baseline regression** ของ UI Polish [4] · ❌ **ไม่ใช่ sign-off §NC**

---

## กฎ implement

- ไฟล์ใหม่: `WorldMovementBlockingRules.cs`, `*MovementBlockingBridge.cs` ต่อ zone/actor
- แตะ `PlayerController` / `EnemyChaseAI` / `ShopNpcWander` เฉพาะ 1 จุด (เรียก bridge) — **ห้าม rewrite**
- ไม่แตะ frozen (`AGENTS.md`)
- EditMode rules tests → PlayMode manual ต่อโซน → **STOP**

---

## §NC-PF — Audit (~0.5 วัน)

| # | รายการ | สถานะ |
|---|--------|--------|
| NC-PF-1 | ตาราง layer/tag กีดขวางต่อ scene (Main · Forest · CityIndoor · Lake · Dungeon) | [x] 2026-05-26 |
| NC-PF-2 | รายการ collider ที่มีอยู่แล้วใน scene (tilemap / building / water) | [x] 2026-05-26 |
| NC-PF-3 | ยืนยัน baseline EditMode **771** · PlayMode **44** ก่อนแตะ NC | [x] มิ้ว 2026-05-26 |

**🛑 STOP §NC-PF** — code NC-A/B/C/D เข้า repo · รอ manual + EM regression มิ้ว

---

## §NC-A — ฮีโร่ (open world)

**ไฟล์ใหม่ (แผน):**
- `WorldMovementBlockingRules.cs` — raycast / overlap ก่อนเลื่อนตำแหน่ง
- `PlayerMovementBlockingBridge.cs` — hook จาก `PlayerController.FixedUpdate` (1 จุด)

| # | Manual | สถานะ |
|---|--------|--------|
| NC-A.1 | Main — ชนต้นไม้/กำแพง ไม่ทะลุ | [ ] |
| NC-A.2 | Forest — ชนขอบแมป ไม่ทะลุ | [ ] |
| NC-A.3 | CityIndoor — ชนอาคาร/ร้าน ไม่ทะลุ | [ ] |
| NC-A.4 | Lake — ยืนบนสะพานได้ · ขอบสะพานไม่หลุดลงน้ำ | [ ] |
| NC-A.5 | ชน NPC/มอนสเตอร์อื่น ไม่ทะลุซ้อน | [ ] |
| NC-A.6 | **interact ไม่พัง** — `[E]` เข้าวาร์ป (Forest/Commerce/Dungeon gate) · `[F]`/`[E]` ร้าน-บ้าน-บ่อน้ำ ยังทำงาน (regression Fix 6) | [x] มิ้ว 2026-08-26 |
| NC-A.7 | ชนต้นไม้ (`GatherNode_Tree`) / หิน (`GatherNode_Rock`) ไม่ทะลุ · ยังกด [E] chop/mine ได้ · ฟันจนหมดแล้วเดินผ่านได้ (ไม่มีกำแพงล่องหน) · หญ้า/ดินเหนียวยังเดินทับได้ (Fix 7) | [ ] |

**EditMode:** `WorldMovementBlockingRulesTests` · `LakeBridgeWalkableRulesTests` (overlap + สะพาน)

| Code | สถานะ |
|------|--------|
| `WorldMovementBlockingRules.cs` | [x] |
| `WorldMovementPlayAreaBoundsRules.cs` + perimeter/obstacle bootstrap | [x] |
| Fix v2: `Physics2D.SyncTransforms` + CircleCast + interior/house/shop bounds | [x] 2026-05-26 |
| Fix v3: Main 320×200 · AF001 pen fence · NPC solid colliders · warp walkable | [x] 2026-05-26 |
| Fix v4: actor root resolve · all-layer overlap · kinematic player · Fixed clamp | [x] 2026-05-26 |
| `PlayerMovementBlockingBridge.cs` + hook `PlayerController` | [x] |
| Fix 6: body collider บน root ที่มี tag Player (`WorldMovementPlayerBodyColliderHostRules`) | [x] 2026-08-26 |
| Fix 7: solid ให้ gather node tree/rock (`WorldMovementGatherNodeObstacleRules` + `...SolidHost`) | [x] 2026-08-26 |
| Manual NC-A.1–A.7 | [ ] มิ้ว re-test หลัง Fix 7 |

**🛑 STOP §NC-A** — รัน manual โซน open world ก่อน NC-B

---

## §NC-B — มอนสเตอร์

**ไฟล์ใหม่:** `EnemyMovementBlockingBridge.cs`  
**Touch (surgical):** `EnemyChaseAI` ก่อน `MovePosition` · reuse rules จาก §NC-A หรือ dungeon rules ใน dungeon scene

| # | Manual | สถานะ |
|---|--------|--------|
| NC-B.1 | Forest/Main มอนสเตอร์ไม่ทะลุกำแพง/ต้นไม้ | [ ] |
| NC-B.2 | มอนสเตอร์ไม่ทะลุฮีโร่ (หรือ push แยก) | [ ] |
| NC-B.3 | Dungeon ยังใช้ clamp เดิม — regression ผ่าน | [ ] |

| Code | สถานะ |
|------|--------|
| `EnemyMovementBlockingBridge.cs` + hook `EnemyChaseAI` (3 จุด) | [x] |
| Manual NC-B.1–B.3 | [ ] มิ้ว |

**🛑 STOP §NC-B**

---

## §NC-C — NPC (CityIndoor + โซนอื่นถ้ามี)

**ไฟล์ใหม่:** `NpcMovementBlockingBridge.cs`  
**Touch (surgical):** `ShopNpcWander.Update` ก่อนตั้ง `transform.position`

| # | Manual | สถานะ |
|---|--------|--------|
| NC-C.1 | คนเดิน CityIndoor ไม่ทะลุร้าน/อาคาร | [ ] |
| NC-C.2 | ไม่ทะลุฮีโร่ | [ ] |

| Code | สถานะ |
|------|--------|
| `NpcMovementBlockingBridge.cs` + hook `ShopNpcWander` | [x] |
| Manual NC-C.1–C.2 | [ ] มิ้ว |

**🛑 STOP §NC-C**

---

## §NC-D — สะพาน vs น้ำ (Lake)

**ไฟล์ใหม่:** `LakeBridgeWalkableRules.cs` (ขยายแนว `LakeFishFoodUseRules`)  
**Touch:** bridge movement validation — ไม่ rewrite `LakeZone` scene ทั้งก้อน

| # | Manual | สถานะ |
|---|--------|--------|
| NC-D.1 | เดินบน plank สะพานได้ครบ | [ ] |
| NC-D.2 | กดเดินทะลุขอบสะพาน → ไม่ลงน้ำ (ติดขอบ/ snap back) | [ ] |
| NC-D.3 | น้ำ/ทะเล/บึง — ห้ามเดินเข้า (ยกเว้นจุดที่ออกแบบไว้) | [ ] |

| Code | สถานะ |
|------|--------|
| `LakeBridgeWalkableRules.cs` | [x] |
| Manual NC-D.1–D.3 | [ ] มิ้ว |

**🛑 STOP §NC-D**

---

## §NC-TAG — Tag-based collision (scalable)

| STEP | รายการ | Code | Manual |
|------|--------|------|--------|
| 1 | Tags: Solid · Trigger · FloorDeco · Bridge | `ProjectSettings/TagManager.asset` | [x] |
| 2 | Collider ชิด Sprite (Solid) | — | [ ] Scene View มิ้ว |
| 3 | NPC + Monster → Solid | `WorldMovementTagApplyRules` + actor bridge | [ ] |
| 4 | อาคาร + สิ่งแวดล้อม → Solid | obstacle/perimeter bootstrap + tag pass | [ ] |
| 5 | ประตู/warp/dungeon/fish → Trigger | warp rules + `ApplyColliderPolicy` | [ ] |
| 6 | FloorDeco — ไม่ block | `IsFloorDeco` name/heuristic | [ ] |
| 7 | Bridge floor + BridgeRailing_* Solid | `LakeBridgeWalkableRules` + railing names | [ ] |
| 8 | Regression gate | `WorldMovementTagBlockingRulesTests` | [ ] EM ≥771 · PM 44 |

**ไฟล์ใหม่ (tag track):**
- `WorldMovementTagDefinitions.cs`
- `WorldMovementTagBlockingRules.cs` — `OverlapsSolid` / `SegmentHitsSolid`
- `WorldMovementTagApplyRules.cs` — assign จาก component ไม่ hardcode ชื่อ object
- `WorldMovementTagColliderBootstrap.cs` — หลัง collider bootstrap
- `WorldMovementPlayerPhysicsTagRules.cs` — Dynamic + Continuous + interpolate
- `WorldMovementPlayerColliderShapeBridge.cs` — CircleCollider2D บนฮีโร่

**Wire-up (surgical):**
- `WorldMovementBlockingRules.WouldBlockPosition` → tag `Solid` only
- `WorldMovementColliderBootstrap` → tag pass + player circle + physics
- `WorldMovementActorColliderBridge` → tag NPC/monster Solid

**🛑 STOP ทุก STEP** — Play Mode verify ก่อนถัดไป

---

## §NC-E — Regression & OFFICIAL CLOSE

| # | รายการ | สถานะ |
|---|--------|--------|
| NC-E.1 | EditMode ชุด `WorldMovement*` + baseline **730+** | [ ] |
| NC-E.2 | PlayMode **44** ไม่แตก | [ ] |
| NC-E.3 | Manual NC-A.1–D.3 ครบ | [ ] |

**🏁 §NC OFFICIAL CLOSE** — รอ sign-off miu

---

## ตำแหน่งในแผนรวม (มิ้ว — 2026-05-24)

**แนะนำ:** ใส่ใน [`UI_Polish_Implementation_Plan_v1_0.md`](UI_Polish_Onboarding_Dialog_Design_v3_2/UI_Polish_Implementation_Plan_v1_0.md) เป็น **Phase NC** — **หลัง Phase 1 · ก่อน Phase 2**

```
PF ✅ → P1 (pickup/hint/error) → NC (collision) → P2 (onboarding) → P3…P6
```

| ถ้าข้าม NC ไปก่อน P2 | ความเสี่ยง |
|---------------------|------------|
| Coach mark สอนเดิน | ยังทะลุกำแพง/น้ำ ระหว่าง OB |

**ทางเลือกเร่ง:** ทำ **NC-A + NC-D** (ฮีโร่+สะพาน) ก่อน OB1 · ค่อย NC-B/C หลัง P2

---

## ลำดับเทียบ UI Polish [4]

```
[4] UI Polish
    PF ✅ → P1 → NC → P2 → P3 → P4 → P5 → P6
```

Checkpoint แยก: ไฟล์นี้ · แผนรวม: `UI_Polish_Implementation_Plan_v1_0.md` § Phase NC

---

*อัปเดต: 2026-05-26 — Tag-based blocking wired; manual STEPS 2–7 + NC-E รอมิ้ว Play Mode*

---

## NC-S · ร้านค้า/NPC ในร้าน: เดินทะลุไม่ได้ + สเกลถูกต้อง (2026-11-28, สาขา `feature/v9-targeted-fixes`)

**อาการที่มิ้วเจอ:** ใน `ShopInterior_*` เดินทะลุ NPC ร้านค้า (`mawinie_npc`) ได้ และจุดร้าน/NPC เป็นจุดเล็กจิ๋ว

### ต้นเหตุ (ยืนยันจากโค้ด ไม่ใช่เดา)

| # | ไฟล์ | ปัญหา |
|---|------|-------|
| 1 | `World/WorldMovementPlayAreaBoundsRules.cs:45` | play area ของร้านคิดจาก `ShopInteriorDef.PlayerSpawn` **(0, −2.5)** แต่ห้องจริง (floor / walls / `PatrolZone`) สร้างรอบ `ShopInteriorRoot` ที่ **(0, 0)** → กล่องเลื่อนต่ำไป 2.5 หน่วย ทำให้แถบ y > +0.5 (ที่พ่อค้ายืนอยู่ที่ y = 0.5) ถูกอ่านว่า **อยู่นอก play area** |
| 2 | `Map/ShopInteriorNpcSpawner.cs`, `Map/CityIndoorShopDoorBootstrap.cs` | `Sprite.Create(..., 64f)` บน `Texture2D.whiteTexture` ที่เป็น **4×4 px** → sprite = 4/64 = **0.0625 หน่วย** ทั้งที่ทุก `localScale` เขียนไว้แบบคิดว่า sprite = 1 หน่วย → NPC/ประตูที่ตั้งใจให้กว้าง 2.2 วาดออกมา **0.14** |

**ลูกโซ่ของข้อ 1 คือเหตุที่เดินทะลุ:** `WorldMovementBlockingRules.ResolveMovement` เห็นช่องต้นทางเป็น blocked → เข้า branch `WorldMovementStuckEscapeRules.AllowMoveWhileStuck` → `return to` คือ **อนุญาตทุกการเคลื่อนที่** → blocking ปิดทั้งก้อนในครึ่งบนของทุกห้องร้าน รวมถึง solid circle รัศมี 0.35 ของพ่อค้า

### การแก้ (ไฟล์ใหม่ + แก้จุดเดียวในไฟล์เดิม)

| ไฟล์ | สถานะ | สาระ |
|------|-------|------|
| `World/ShopInteriorPlayAreaRules.cs` | **ใหม่** | คิด bounds จากห้องจริง — ใช้ `PatrolZone` collider ที่ shell กำหนดขนาดไว้แล้วเป็นหลัก, fallback เป็น root/origin + `PatrolHalfExtents` |
| `World/UnitWhiteSpriteRules.cs` | **ใหม่** | `ResolveUnitPixelsPerUnit` / `CreateUnitSprite` — ppu จากความกว้าง texture ให้ sprite = 1 หน่วยพอดี |
| `World/WorldMovementPlayAreaBoundsRules.cs` | แก้ 4 → 3 บรรทัด | delegate ไป `ShopInteriorPlayAreaRules.BuildBoundsForInterior` |
| `Map/ShopInteriorNpcSpawner.cs` | แก้ 3 จุด + 1 using | ppu → `UnitWhiteSpriteRules` (NPC / InteriorFloor / Exit_Door) |
| `Map/CityIndoorShopDoorBootstrap.cs` | แก้ 1 จุด + 1 using | ppu → `UnitWhiteSpriteRules` (ประตูร้านบน CityIndoor) |
| `Tests/Editor/ShopInteriorPlayAreaRulesTests.cs` | **ใหม่** | 6 เทส รวม regression test ที่ล็อกไว้ว่า bounds แบบ spawn-centred คือตัวที่รายงานจุดพ่อค้าว่าอยู่นอกพื้นที่ |

**ไม่แตะ collider ใด ๆ:** collider ทุกตัวใน `ShopInteriorNpcSpawner` กำหนด `size` เองหมด (NPC trigger 1.8×1.8 · PatrolZone 11×7 · Exit_Door 2×1) และประตูบน CityIndoor ก็ 2×1.6 → การแก้ ppu เป็นงานภาพล้วน
**ไม่แตะไฟล์ frozen** ตาม `AGENTS.md` และ **ไม่แก้เทสเดิมให้ผ่าน** ตาม V9 §16.4 (`WorldCoverageSolidV9Tests` ยังล็อกรัศมี solid ไว้ที่ 0.35 เดิม)

### ขนาดหลังแก้ (world units)

| วัตถุ | ก่อน | หลัง |
|-------|------|------|
| ประตูร้าน CityIndoor | 0.14 × 0.11 | **2.2 × 1.8** |
| NPC ในร้าน | 0.14 × 0.14 | **2.2 × 2.2** |
| พื้นห้อง `InteriorFloor` | 0.76 × 0.48 | **12.1 × 7.7** (คลุมห้อง 11 × 7) |
| `Exit_Door` | 0.16 × 0.08 | **2.5 × 1.2** |

### Gate

- EditMode **1431/1431** ✅ (1425 เดิม + 6 ใหม่) — 2026-11-28 03:07Z
- PlayMode **50/50** ✅ — 2026-11-28 03:08Z
- Manual (รอมิ้ว): เข้า `ShopInterior_Fishing` → (ก) เห็น NPC/พื้น/ประตูขนาดปกติ (ข) เดินชนพ่อค้า → ตัน (ค) กด `[E]` ติดพ่อค้า → เปิดร้านได้ (ง) เดินออกประตู `Exit_Door` ได้ (จ) เดินไม่ออกนอกห้อง

### ค้างไว้ (ยังไม่แก้ รอมิ้วตัดสิน)

1. **solid ของพ่อค้าเล็กกว่าภาพ** — `WorldMovementCoverageSolidRules.ShopNpcSolidWorldRadius = 0.35` แต่ภาพกว้าง 2.2 → จะเห็นตัวละครซ้อนขอบ NPC ได้ ~0.25 ก่อนตัน ขยายต้องแก้ค่าที่ `WorldCoverageSolidV9Tests:122` ล็อกไว้ → ต้องขออนุมัติ owner
2. **กำแพงห้อง `ShopInteriorBoundaryVisuals`** — `CreateWhiteSprite()` ยังใช้ ppu 64 และ `CreateWall` ปล่อย `BoxCollider2D` auto-size จาก sprite → collider กำแพงเหลือราว 0.75 × 0.03 เท่านั้น แก้แล้วกำแพงจะกลายเป็นของจริง (12 × 0.5) ซึ่งเป็นการเปลี่ยนพฤติกรรม จึงแยกเป็นสเตปถัดไป

---

*อัปเดต: 2026-11-28 — NC-S ปิด automated gate แล้ว · รอ manual ของมิ้ว*

---

## NC-T · ผลเทสรอบ 11 + ต้นเหตุที่ทำให้ 2 ข้อยังไม่ผ่าน (2026-11-29)

### ผลเทสจากมิ้ว

| เรื่อง | ผล |
|--------|-----|
| โซนการค้า — เดินทะลุร้าน NPC / บ้าน NPC ไม่ได้ | ✅ **ผ่าน** |
| ในบ้าน — เดินทะลุเตียง/เฟอร์นิเจอร์ไม่ได้ | ✅ **ผ่าน** |
| กลับจากโซนการค้า → ยืนหน้าวาร์ปบน Main | ❌ ไม่ผ่าน |
| ตายแล้วตื่นในบ้าน/บนเตียง | ❌ ไม่ผ่าน |

### เบาะแสที่ชี้ตัวได้ทันที

ทั้งสองข้อที่ไม่ผ่าน ผู้เล่นไปจบที่ **`(18.28, -1.95)` ตำแหน่งเดียวกันเป๊ะ** ทั้งที่เส้นทางโค้ดคนละตัวกันสิ้นเชิง → ไม่ใช่บั๊กของสองระบบ แต่มีตัวที่สามเขียนทับทั้งคู่

### ต้นเหตุ

`Core/PlayerPositionMainLateApplyBridge` คือตัวคืนตำแหน่งที่เซฟไว้ตอน Main โหลด

| | execution order | หน้าต่าง |
|---|---|---|
| `PlayerPositionMainLateApplyBridge` | **1200** | **90 เฟรม** |
| `ZoneWarpSpawnLateApplyBridge` (ขาเข้า) | 1100 | 45 เฟรม |
| `ZoneWarpReturnLateApplyBridge` (ขากลับ) | 1101 | 45 เฟรม |

มันรัน**ทีหลัง**ในเฟรมเดียวกัน และอยู่**ยาวกว่าเท่าตัว** → เขียนทับตำแหน่งที่เราตั้งใจวางทุกเฟรม

`CancelPendingApply()` มีอยู่แล้วและ `HouseInteriorPlayerPositionBridge` ก็เรียกอยู่ **แต่เรียกครั้งเดียวไม่พอ** เพราะ `PlayerPositionPendingRestoreBridge.TryApplyNowIfSceneReady` ติดอาวุธใหม่ได้ทีหลัง เมื่อ Main + player พร้อม ซึ่งเกิดหลังจุดที่เรายกเลิกไปแล้ว

### การแก้ (แก้เฉพาะไฟล์ใหม่ของรอบนี้ ไม่แตะระบบเซฟ)

1. `ZoneWarpReturnLateApplyBridge.LateUpdate` เรียก `CancelPendingApply()` **ทุกเฟรม** ตลอด 45 เฟรม → ยกเลิกที่ order 1101 ก่อนที่ 1200 จะทำงาน และถ้าโดนติดอาวุธใหม่ก็ยกเลิกซ้ำเฟรมถัดไป
2. เลิกออกจากลูปเร็วตอน `distance < 0.05` (ซึ่งเดิมทำให้หยุดตั้งแต่เฟรมแรก แล้วแพ้ตัวที่มาทีหลัง) เปลี่ยนเป็นวิ่งครบหน้าต่าง
3. ดึงกลับเฉพาะเมื่อ **ถูกเทเลพอร์ต** ไม่ใช่เมื่อผู้เล่นเดิน — `ZoneReturnAnchorRules.ShouldSnapBack` ใช้เกณฑ์ 2.0 หน่วย (เดินที่ speed 4 ได้ ~0.07/เฟรม) เพื่อไม่ให้ไปสู้กับปุ่มเดินของผู้เล่น
4. `DeathRespawnHouseBedBridge` สั่ง hold เดียวกันด้วยตำแหน่งเตียง หลัง `SnapPlayerToWorld`

**ไม่แตะ** `PlayerPositionMainLateApplyBridge`, `PlayerPositionPendingRestoreBridge` หรือระบบเซฟใด ๆ — ใช้ API ยกเลิกที่มีอยู่แล้วเท่านั้น

### Gate

- EditMode **1453/1453** ✅ · PlayMode **50/50** ✅ · ไฟล์ล็อกที่แตะ **0**
- Manual (รอมิ้ว): (ก) ออกจากโซนการค้า → ยืนหน้า `CommerceHubGate` ที่ (6, −2) และ**ไม่โดนดูดกลับเข้าโซน** (ข) ออกจากโซนป่า → ยืนหน้า `ForestZoneGate` ที่ (−8, 0) (ค) ตาย → ตื่นบนเตียงในบ้าน (ง) หลังวาร์ป/เกิดใหม่ เดินได้ทันทีไม่มีอาการถูกดึงกลับ

---

*อัปเดต: 2026-11-29 — NC-T ปิด automated gate · รอ manual ของมิ้ว*

---

## NC-U · ตายแล้วเกิดที่เตียง — รอบ 3 ของข้อนี้ (2026-11-29)

### ผลเทสรอบก่อน

| เรื่อง | ผล |
|--------|-----|
| ออกจากโซนป่า / โซนการค้า → ยืนหน้าวาร์ป | ✅ **ผ่าน** |
| ห้องร้าน — NPC และกำแพง เดินทะลุไม่ได้ | ✅ **ผ่าน** |
| ตายในดันเจี้ยน → เกิดที่บ้าน | ❌ ยังไม่ผ่าน |

### ต้นเหตุ — ความผิดพลาดที่ผมใส่เข้าไปเองใน `6654b7e`

`Map/SceneDeferredInvoke.NextFrame` สร้าง `GameObject` เปล่า **ไม่มี `DontDestroyOnLoad`** ตัวมันจึงเกิดใน**ซีนปัจจุบัน** (ดันเจี้ยน)

```
LoadScene("Main")  →  ซีนดันเจี้ยนถูกทำลายตอนจบเฟรม
                   →  coroutine ที่ yield ค้างอยู่ ถูกทำลายไปด้วย
                   →  callback ไม่เคยถูกเรียก
```

ผมใช้มันหน่วงเฟรมเพื่อแก้ปัญหา "ค้นหาผิดซีน" แต่ผลคือการวางตำแหน่งตอนตาย**ไม่ได้รันเลยสักครั้ง**เมื่อมีการโหลดซีน ซึ่งคือทุกครั้งที่ตายในดันเจี้ยน จากนั้นตำแหน่งที่เซฟไว้จึงเป็นคนตัดสินว่าผู้เล่นตื่นที่ไหน

หมายเหตุ: `SceneDeferredInvoke` **ไม่ได้พัง** — ผู้เรียกรายอื่นใช้มันภายในซีนเดียวกันซึ่งถูกต้อง จึงไม่แตะไฟล์นั้น

### การแก้ (ไฟล์ใหม่ 1 ไฟล์ + แก้ 6 บรรทัดในไฟล์เดิม)

`Player/DeathRespawnHouseBedRetryHost.cs` — host แบบ `DontDestroyOnLoad` ที่

1. **รอดข้าม scene load** ได้จริง
2. **ลองซ้ำได้ถึง 90 เฟรม** ไม่ใช่ครั้งเดียว เพราะ `PlayerStats` และ `HouseInteriorManager` ยังไม่พร้อมในเฟรมแรกของซีนใหม่
3. สำเร็จเมื่อไหร่ `TryWakeOnOwnBed` จะสั่ง hold กันตำแหน่งเซฟเขียนทับเองอยู่แล้ว
4. ถ้าครบ 90 เฟรมแล้วห้องยังไม่พร้อม → ถอยไปใช้จุดหน้าบ้านเดิม ดีกว่าปล่อยให้ผู้เล่นค้างที่ไหนก็ไม่รู้

`DeathPenaltyHandler` เปลี่ยนเฉพาะบล็อกที่เรียก `SceneDeferredInvoke` เป็นเรียก host ตัวนี้ ส่วนเส้นทางที่ไม่โหลดซีน (harness) คงเดิมทุกอย่าง

เพิ่ม guard `if (!Application.isPlaying) return;` ใน `EnsureHost` แบบเดียวกับที่ `PlayerPositionMainLateApplyBridge` ใช้ เพราะ `DontDestroyOnLoad` เรียกใน EditMode ไม่ได้

### ขอบเขตที่เทสต์อัตโนมัติครอบไม่ถึง — พูดให้ชัด

`DeathPenaltyPlayModeTests` ตั้ง `BlockSceneLoadForTests = true` คือ **จงใจไม่โหลดซีน** บั๊กนี้จึงอยู่นอกสิ่งที่ชุดเทสต์มองเห็นมาตลอด เทสต์ใหม่ 4 ตัวครอบได้แค่สัญญาของ pending state ส่วนพฤติกรรมข้าม scene load จริง **ต้องให้เจ้าของเล่นเท่านั้น**

### Gate

- EditMode **1457/1457** ✅ · PlayMode **50/50** ✅ · ไฟล์ล็อกที่แตะ **0**
- Manual (รอมิ้ว): ตายในดันเจี้ยน → ตื่นบนเตียงในบ้าน · ตายบน Main → ตื่นบนเตียงเหมือนกัน · ตื่นแล้วเดินออกจากบ้านได้ปกติ

---

*อัปเดต: 2026-11-29 — NC-U ปิด automated gate · รอ manual ของมิ้ว*

---

## P1 · Boss Heart ดรอปได้จริง (2026-11-29)

> หมายเหตุ: หัวข้อนี้ไม่ใช่งาน NC แต่บันทึกต่อในไฟล์เดียวกันเพื่อให้ไล่ลำดับงานรอบ 10–14 ได้ครบในที่เดียว

### แก้ข้อมูลที่ผมเคยเสนอผิด

ในแผนผมเขียนว่า "`BossHeartManager` ไม่มี `[RuntimeInitializeOnLoadMethod]` จึงไม่เคยถูกสร้าง" — **ไม่ถูกต้อง** พอตรวจลึกแล้วพบว่ามันถูกสร้างจริงที่ `GameBootstrapper:260` ผ่าน `EnsureComponent` ปัญหาอยู่ที่มัน**ไม่รอดข้าม scene load** ต่างหาก

### ต้นเหตุจริง (2 จุด)

**จุดที่ 1 — ตัวจัดการตายตอนเปลี่ยนซีน**

- `GameBootstrapper` อยู่ใน **`Main.unity` ซีนเดียว** และ `DontDestroyOnLoad` เฉพาะ**ตัวมันเอง**
- `EnsureComponent` สร้างระบบเป็น **root GameObject ใหม่** ไม่ parent ไว้กับใคร ไม่มี `DontDestroyOnLoad`
- ไม่มีซีนไหน bake `BossHeartManager` ไว้เลย
- → พอโหลดซีนถัดไป ซีน Main ถูกทิ้ง **ตัวจัดการตายไปด้วย**
- บอสอยู่ใน Dungeon กับ CityIndoor **ไม่เคยอยู่ใน Main** → ตอนบอสตายจึงหาไม่เจอทุกครั้ง

`Core/BootstrapOrphanSystemParentFix` มีอยู่แล้วเพื่อแก้ปัญหานี้โดยเฉพาะ — doc ของมันเขียนไว้ตรง ๆ ว่า *"Those roots are destroyed on the next single-scene load unless parented under the DDOL bootstrap"* มันย้าย 11 ระบบไปอยู่ใต้ bootstrapper แต่ **`BossHeartManager` ไม่อยู่ในลิสต์**

**จุดที่ 2 — ฝั่งดันเจี้ยนเงียบสนิท**

`Combat/Dungeon/DungeonSystem.cs:872` ใช้แค่ serialized `bossHeartManager` ซึ่งไม่มีซีนไหนตั้งค่าให้ → `return false` โดย**ไม่มี warning เลย** บอสประจำชั้นจึงไม่เคยทอยหัวใจ และไม่มีร่องรอยใน console ด้วยซ้ำ (ต่างจากฝั่ง raid ที่อย่างน้อยยัง log เตือน)

**ผลรวม:** ระบบเกรดฮีโร่ C/B/A/S ที่อิง Boss Heart (BH001/BH002/BH003) ไม่เคยทำงานจริงเลย

### การแก้ — 2 บรรทัด + 5 บรรทัด ไม่สร้างระบบใหม่

| ไฟล์ | แก้ |
|------|-----|
| `Core/BootstrapOrphanSystemParentFix.cs` | เพิ่ม `using` + `ReparentIfRootOrphan<BossHeartManager>(host);` ต่อท้ายลิสต์เดิม |
| `Combat/Dungeon/DungeonSystem.cs` | เพิ่ม fallback `FindFirstObjectByType` เมื่อ serialized ref ว่าง (ถ้าตั้งค่าไว้ ใช้ของเดิมเหมือนเดิม) |

**ไม่สร้าง self-install host ใหม่** ตามที่เคยเสนอ เพราะจะกลายเป็นกลไกซ้ำซ้อนกับ `BootstrapOrphanSystemParentFix` ที่มีอยู่และทำงานถูกต้องกับอีก 11 ระบบแล้ว · **ไม่แตะ `GameBootstrapper`** ซึ่งเป็นไฟล์ล็อก

**จังหวะปลอดภัย:** `EnsureReferences` รันใน `Awake` ส่วน `BootstrapOrphanSystemParentFix.Install` รันที่ `AfterSceneLoad` คือหลัง Awake ของซีนแรก — เป็นจังหวะเดียวกับที่ 11 ระบบเดิมใช้อยู่แล้วและรอดมาตลอด

### Gate

- EditMode **1459/1459** ✅ (เพิ่ม 2 เทส) · PlayMode **50/50** ✅ · ไฟล์ล็อกที่แตะ **0**
- เทสใหม่ล็อกไว้ 2 อย่าง: manager ที่เป็น root ถูกย้ายไปใต้ bootstrapper · manager ที่ซีนเป็นเจ้าของอยู่แล้ว **ห้ามถูกแย่ง** parent
- **เทสอัตโนมัติครอบไม่ถึง:** การรอดข้าม scene load จริง และการทอยหัวใจตอนบอสตาย ต้องให้เจ้าของเล่น

---

### เพิ่มเติม — ทำให้ฝั่งดันเจี้ยนตรวจสอบได้ (เจ้าของสั่ง 2026-11-29)

**เรทดรอปไม่เปลี่ยน** หัวใจบอสยังสุ่มตามตารางเดิม BOSS_T1 **10%** · T2 **8%** · T3 **6%** (`BossHeartDropTable.csv`) บวก pity ที่ทำงานตั้งแต่ Phase2 ขึ้นไป

ปัญหาคือฝั่งดันเจี้ยน `return false` เงียบ ๆ เจ้าของจึงแยกไม่ออกว่า "ตัวจัดการหาย" กับ "ทอยไม่ติด" ต่างกันตรงไหน ที่ 6–10% ต้องฆ่าบอสราว 20 ครั้งถึงจะเดาได้

เพิ่ม log 2 บรรทัดใน `TryRollBossHeartDropFromDungeon` ให้เทียบเท่าฝั่ง raid:

```
[Dungeon] BossHeartManager not found — no heart roll.          ← ยังพัง
[Dungeon] Boss heart roll: boss=BOSS_T1 floor=1 heart=False    ← ทำงานแล้ว แค่ทอยไม่ติด
```

`heart=False` คือผลปกติของ 90% ของการฆ่าบอส สิ่งที่พิสูจน์ว่าแก้สำเร็จคือ**บรรทัดที่สองโผล่มา** ไม่ใช่ `heart=True`

### ยังไม่ได้แตะ รอเจ้าของตัดสิน

`guaranteeFirstHeartDrop = true` → **หัวใจดวงแรกของเซฟยังได้แน่นอน** ดวงที่สองเป็นต้นไปจึงสุ่ม อันนี้อยู่ในแผน V9 §26 H2 ("10/8/6%, pity, first drop") จึงคงไว้ ถ้าเจ้าของอยากให้สุ่มล้วนตั้งแต่ดวงแรก แก้ flag เดียวที่ `BossHeartManager:14`

### ข้อสังเกต ไม่ได้แก้

`Mathf.Clamp(currentFloor, 1, 3)` → ชั้น 4–20 แมปเป็น `BOSS_T3` (6%) ทั้งหมด ตารางมีแค่ T1–T3 ถ้าอยากให้ชั้นลึกมีบอสเทียร์สูงกว่านี้ ต้องขยายตารางก่อน

---

*อัปเดต: 2026-11-29 — P1 ปิด automated gate (EditMode 1459/1459 · PlayMode 50/50) · รอ manual ของมิ้ว*

---

## P1-B · เตือนบอสบุกเมือง + หัวใจบอสในรายงานประจำวัน (2026-11-29)

### ผลเทส P1 จากมิ้ว — ผ่านครบ

| เรื่อง | ผล |
|--------|-----|
| ดันเจี้ยนชั้น 1 — `heart=True` ได้ Boss Heart T1 เข้ากระเป๋า | ✅ ผ่าน |
| ดันเจี้ยนชั้น 2 — `heart=False` (สุ่มไม่ติด) | ✅ ผ่าน (พฤติกรรมถูกต้อง) |
| บอสบุกเมือง — ไม่มี `BossHeartManager not found` แล้ว | ✅ ผ่าน |

### เรื่องที่ 1 — ข้อความเตือนบอสบุกเมืองหายไป

**ต้นเหตุ: บั๊กคลาสเดียวกับ Boss Heart เป๊ะ**

`UI/RaidAlertUI` อยู่ใน **`Main.unity` ซีนเดียว** และไม่มีใครสร้างตอน runtime แต่บอสบุกเมืองเกิดใน **CityIndoor** → `BossRaidAlertUiGuard.Resolve` หาไม่เจอ → พาเนลเตือนไม่เคยขึ้นในซีนนั้น เหลือแค่ status line สั้น ๆ บรรทัดเดียว

**ทำไมไม่ใช้วิธีเดียวกับ Boss Heart:** `BossRaidDontDestroyOnLoadBridge` เป็นตัว pin ของข้ามซีน (pin `BossRaidManager` + `CityDefenseSystem` อยู่แล้ว) แต่ **ตั้งใจไม่เพิ่ม `RaidAlertUI` เข้าไป** เพราะ parent chain ของมันคือ `Canvas` หลักของ Main → pin แล้วจะลาก HUD ทั้งหน้าจอไป CityIndoor ด้วย

**การแก้:** ไฟล์ใหม่ 2 ไฟล์ที่ทำงานได้ทุกซีน

| ไฟล์ | หน้าที่ |
|------|---------|
| `BossRaidWarningCountdownRules.cs` | กฎบริสุทธิ์ — นับถอยหลังเฉพาะ 10 วินาทีสุดท้าย + ข้อความ |
| `BossRaidWarningCountdownHost.cs` | host `DontDestroyOnLoad` ยิงข้อความผ่าน `UIManager.ShowGlobalStatus` |

เรียกเพิ่ม 1 บรรทัดใน `BossRaidManager.RaidCoroutine` ตรงจุดที่เข้าสถานะ Warning อยู่แล้ว

นับเฉพาะ 10 วินาทีสุดท้ายเพราะ `warningSeconds` ดีฟอลต์ 60 ถ้านับทั้งหมดจะได้ข้อความ 60 บรรทัด

### เรื่องที่ 2 — หัวใจบอสไม่ขึ้นในรายงานประจำวัน

`DailySummaryPanel:161` **มีบรรทัด Boss loot อยู่แล้ว** แต่ซ่อนเมื่อตัวนับเป็น 0 ทั้งคู่

`BossRaidDailyLootTracker.RecordDrop` ถูกเรียกจาก `RaidBossEnemy` **ที่เดียว** → หัวใจที่ได้จากบอสประจำชั้นในดันเจี้ยนไม่เคยถูกนับ มิ้วจึงได้หัวใจชั้น 1 แต่รายงานเงียบ

**การแก้:** เรียก `RecordDrop(granted, 0)` ที่จุดเดียวกับ log การทอย · gold = 0 เพราะดันเจี้ยนจ่ายทองผ่านเส้นทางรางวัลของตัวเอง ถ้านับที่นี่ด้วยจะซ้ำ

### Gate

- EditMode **1465/1465** ✅ (เพิ่ม 6 เทส) · PlayMode **50/50** ✅ · ไฟล์ล็อกที่แตะ **0**
- Manual (รอมิ้ว): เรียกบอสบุกเมือง → เห็นข้อความนับถอยหลัง 10→1 แล้วตามด้วย "arriving now" · ได้หัวใจในดันเจี้ยนแล้วกด Sleep → เห็นบรรทัด `Boss loot: +0 gold, hearts 1`

### ยังไม่ทำ — สรุปรายเดือน (ต้องให้เจ้าของตัดสินก่อน)

ของที่มีอยู่แล้วและใช้ต่อได้:

- `Environment/GameClock` มี `DaysPerMonth = 30`, property `Month`, และ **event `OnNewMonth`** พร้อมใช้
- `Economy/LedgerSystem` มีแค่ `TodaySummary` ไม่มีประวัติรายเดือน และเป็น**ไฟล์ล็อก** แก้ไม่ได้

**คำถามที่ต้องตอบก่อนเริ่ม:** HUD แสดง `Summer Day 9/40` (ฤดู 40 วัน) แต่ `GameClock` ใช้เดือนละ **30 วัน** สองค่านี้ไม่ตรงกัน → "รายเดือน" ที่มิ้วต้องการหมายถึงรอบ 30 วันของ `GameClock` หรือจบฤดู 40 วัน

**โครงที่เสนอ (3 ไฟล์ใหม่ ไม่แตะ LedgerSystem):** tracker สะสมตัวเลขรายวัน → rules บริสุทธิ์ประกอบข้อความ (เทสต์ได้) → พาเนลแสดงผลตอน `OnNewMonth`

---

*อัปเดต: 2026-11-29 — P1-B ปิด automated gate · สรุปรายเดือนรอเจ้าของเลือกรอบวัน*

---

## P1-C · สรุปรายเดือน รอบ 30 วัน (2026-11-29)

เจ้าของเลือกแล้ว: **รอบ 30 วันของ `GameClock`** (ไม่ใช่ฤดู 40 วันบน HUD)

### ของที่มีอยู่แล้วและใช้ต่อ

| มีอยู่ | ใช้ยังไง |
|--------|----------|
| `GameClock.DaysPerMonth = 30`, `Month`, **event `OnNewMonth`** | event มีอยู่แล้วแต่**ไม่เคยมีใครฟัง** — ผูกเข้าไปเลย |
| `DailySummaryPanel` + layout/visibility bridges | ใช้พาเนลเดิมแสดงผล ไม่ต้องสร้าง modal ใหม่ |
| ตัวเลขรายวันที่พาเนลคำนวณอยู่แล้ว | เก็บจากจุดเดียวกับที่แสดง สองฝั่งจึงขัดกันไม่ได้ |

`LedgerSystem` เก็บแค่วันเดียว ไม่มีประวัติ และเป็น**ไฟล์ล็อก** → ยอดสะสมจึงเก็บในไฟล์ใหม่แทน ไม่แตะของเดิม

### ไฟล์ใหม่ 3 ไฟล์

| ไฟล์ | หน้าที่ |
|------|---------|
| `Economy/MonthlySummaryRules.cs` | กฎบริสุทธิ์ — `MonthlyDayRecord`, `MonthlyTotals`, บวกยอด, เฉลี่ยต่อวัน, วันที่ดีที่สุด, ประกอบข้อความ |
| `Economy/MonthlySummaryTracker.cs` | ยอดสะสมของเดือน + กันนับซ้ำวันเดิม |
| `Economy/MonthlySummaryHost.cs` | ฟัง `OnNewMonth` → แสดงรายงาน → เริ่มเดือนใหม่ |

### แตะไฟล์เดิม 2 จุดเท่านั้น

`UI/DailySummaryPanel.cs`

1. เก็บตัวเลขของวันเข้ากองรวม ณ จุดที่ค่าทั้งหมดถูกคำนวณเสร็จแล้ว
2. เพิ่มเมธอด `ShowTextPage(body, onClose)` สั้น ๆ เลียนแบบ `ShowAnimalsSupplement` ที่มีอยู่ — รายงานเดือนมีฟิลด์ของตัวเองจึงส่งผ่าน `ShowSummary` ไม่ได้ และใช้ layout path เดียวกับหน้าอื่นทุกอย่าง

**กันนับซ้ำ:** โค้ดเดิมเขียนไว้เองว่าพาเนลวันถูกเรียกซ้ำวันเดิมได้ ตัว tracker จึงเมินวันที่เก็บไปแล้ว

### รายงานเดือนมีอะไรบ้าง

```
Month 3 Summary
────────────────
Days recorded · Gold earned · Gold spent · Net profit
Average per day · Best day (Day N + กำไรสุทธิ)

Items collected · Dungeons cleared · Farm harvest
Boss hearts · Boss gold
Wild mushrooms / Winter resources (ขึ้นเฉพาะเมื่อมากกว่า 0)
```

`Best day` ใช้**กำไรสุทธิ** ไม่ใช่ยอดรายรับ — วันที่ขายได้เยอะแต่จ่ายหนักกว่าจะไม่ถูกนับว่าดีที่สุด (มีเทสต์ล็อกไว้)

### Gate

- EditMode **1473/1473** ✅ (เพิ่ม 8 เทส) · PlayMode **50/50** ✅ · ไฟล์ล็อกที่แตะ **0**
- **เทสต์อัตโนมัติครอบไม่ถึง:** การยิง `OnNewMonth` จริงตอนวันที่ 30 → 31 และหน้าตาพาเนล ต้องให้เจ้าของเล่น
- Manual (รอมิ้ว): เล่นให้ครบ 30 วัน (หรือข้ามวันรัว ๆ) → ตอนขึ้นเดือนใหม่ต้องเห็นหน้า `Month N Summary` · ตัวเลขรวมควรตรงกับผลรวมของรายงานรายวัน · เดือนถัดไปต้องเริ่มนับใหม่จาก 0

---

*อัปเดต: 2026-11-29 — P1-C ปิด automated gate · รอ manual ของมิ้ว*

---

## P1-D · บรรทัด Boss loot แสดงเสมอ (2026-11-29)

### ผลเทสรอบก่อน

| เรื่อง | ผล |
|--------|-----|
| ข้อความเตือนบอสบุกเมือง ("Boss Raid Incoming!") | ✅ ผ่าน (เห็นในรูป) |
| หัวใจบอสในรายงานประจำวัน | ❓ ไม่เห็นบรรทัด → ตรวจแล้ว **ไม่ใช่บั๊ก** |

### สิ่งที่เกิดขึ้นจริง — ไม่ใช่บั๊ก

`DungeonSystem.HandleMonsterDefeated:429` เรียกการทอยหัวใจ**เฉพาะเมื่อ `spawner.ActiveMonsterCount == 0`** คือต้องเคลียร์มอนในชั้นนั้น**หมดทุกตัว** การทอยถึงจะเกิด แล้วค่อย `clearCount++`

ใน Day 9 Conclusion ที่เจ้าของส่งมาเขียนว่า **`Dungeons cleared: 0`** → วันนั้นไม่ได้เคลียร์ชั้นไหนเลย → ไม่มีการทอย → ไม่มีหัวใจ → บรรทัด Boss loot ถูกซ่อนเพราะตัวนับเป็น 0

**กฎที่ผู้เล่นต้องรู้:** ฆ่าบอสอย่างเดียวไม่พอ ต้องเก็บมอนให้หมดชั้น การทอยเกิดตอนตัวสุดท้ายตาย

### ปัญหาจริงที่ควรแก้ — รายงานกำกวม

เมื่อบรรทัดถูกซ่อนที่ 0 สามสถานการณ์นี้หน้าตาเหมือนกันหมดในรายงาน:

1. วันนี้ไม่ได้เคลียร์ชั้นไหน
2. เคลียร์แล้วแต่ทอย 10/8/6% ไม่ติด
3. ระบบพัง

เจ้าของเสียเวลาเทสไปสองรอบเพื่อแยกสามอย่างนี้ออกจากกัน

**การแก้:** `DailySummaryPanel` แสดงบรรทัด Boss loot **เสมอ** แม้เป็น 0 — ตรงกับที่เจ้าของเคยขอว่าอยากได้รายงานประจำวันแบบละเอียด

```
Boss loot: +0 gold, hearts 0     ← วันที่ไม่ได้อะไร ก็ยังเห็นว่าระบบทำงาน
```

แก้จุดเดียว 3 บรรทัดในที่เดิมที่เคยแตะแล้ว ไม่กระทบส่วนอื่น

### Gate

- EditMode **1473/1473** ✅ · PlayMode **50/50** ✅ · ไฟล์ล็อกที่แตะ **0**
- Manual (รอมิ้ว): กด Sleep วันไหนก็ได้ → ต้องเห็นบรรทัด `Boss loot:` เสมอ · เคลียร์ชั้นดันเจี้ยนให้หมดมอน → `Dungeons cleared` เพิ่ม และเห็น `[Dungeon] Boss heart roll:` ใน console

---

*อัปเดต: 2026-11-29 — P1-D ปิด automated gate · รอ manual ของมิ้ว*

---

## P1-E · สามเรื่องจากรายงานประจำวัน/รายเดือน (2026-11-29)

เรื่องแรกสองข้อเป็น**ความผิดพลาดของผมเอง** เรื่องที่สามเป็นช่องโหว่เดิมในโปรเจกต์

### 1 · สรุปรายเดือนไม่ขึ้นตอนวันที่ 30 — ผมผูกผิดนาฬิกา

ผมใช้ `GameClock.OnNewMonth` แต่ **`GameClock.AdvanceDay` เดินจาก `Update()` ตามเวลาจริง ไม่ได้เดินตอนนอน**

วันที่เกมใช้จริงคือ `DailyCycleSystem.TotalDaysElapsed` ซึ่งพาเนลสรุปวันใช้อยู่แล้ว (`cycle.TotalDaysElapsed + 1`) นอน 30 ครั้งจึงไม่เคยทำให้ event ยิง เจ้าของเล่นถึงวันที่ 30 แล้วไม่เห็นอะไร

**แก้:** ย้ายการตรวจขอบเดือนไปไว้ที่ `MonthlySummaryTracker` โดยดูจากเลขวันชุดเดียวกับรายงานวัน — วันที่ 30/60/90 = จบเดือน แล้วยิง event `MonthCompleted` · host รอให้หน้าสรุปวันปิดก่อนค่อยแสดงหน้าเดือน

### 2 · หัวใจบอสขึ้น 0 ทั้งที่ได้มาวันนั้น — ตัวนับถูก reset ก่อนอ่าน

`DailySummaryPanel` เขียนคอมเมนต์ไว้เองว่าถูกเรียก**สองครั้งต่อวัน** และหลังเรียกครั้งแรก `SleepSequence:77` ก็สั่ง `BossRaidDailyLootTracker.ResetDay()` ทันที การ build ครั้งที่สองจึงอ่านตัวนับได้ **0**

**แก้:** เก็บค่า boss loot ครั้งเดียวต่อวันแล้วจำไว้ — รูปแบบเดียวกับที่ไฟล์นี้จำ `lastShownAnimalLines` อยู่แล้ว · ยอดเดือนก็หายพร้อมกันเพราะอ่านเลข 0 ชุดเดียวกัน ตอนนี้ถูกต้องทั้งคู่

### 3 · Items collected ค้างที่ 1 ทั้งที่เก็บของเต็มกระเป๋า

`LedgerSystem.RecordTodayItemCollected` ถูกเรียกจาก **ฟาร์มเท่านั้น** 3 จุด (`ActiveHarvestSystem`, `FarmPlotWorldInteract`, `FarmSystem`) ของที่เก็บในดันเจี้ยนหรือในโลก **ไม่เคยถูกนับเลย** เก็บ Wood Log 20 ชิ้นก็ยังขึ้น 1

`LedgerSystem` เป็น**ไฟล์ล็อก** แก้วิธีนับไม่ได้ → เพิ่มตัวนับแยก

**ไฟล์ใหม่** `Inventory/DailyItemPickupTracker.cs` — นับที่จุดของเข้ากระเป๋าจริง 2 จุด (`DungeonItemPickupHeroBagBridge`, `WorldItemPickupHeroBagBridge`) แล้วพาเนลเอาค่าที่มากกว่าระหว่างของเดิมกับตัวนี้

ใช้การปิดยอดด้วย**เลขวัน** ไม่ใช่คำสั่ง reset เพราะพาเนลถูกเรียกซ้ำ ถ้า reset คั่นกลางจะเจอปัญหาเดียวกับข้อ 2

### Gate

- EditMode **1480/1480** ✅ (เพิ่ม 7 เทส) · PlayMode **50/50** ✅ · ไฟล์ล็อกที่แตะ **0**
- เทสใหม่ล็อกไว้: ขอบเดือนที่วัน 30/60/90 · เลขเดือนจากเลขวัน · event ยิงครั้งเดียวแล้วเริ่มนับใหม่ · ถามยอดวันเดิมซ้ำต้องได้ค่าเดิม
- **เทสอัตโนมัติครอบไม่ถึง:** การนอนจริง 30 ครั้ง และหน้าตาพาเนล

### Manual (รอมิ้ว)

1. ได้หัวใจบอสในดันเจี้ยน → นอน → ต้องเห็น `Boss loot: +0 gold, hearts 1` (ไม่ใช่ 0)
2. เก็บของเยอะ ๆ ในดันเจี้ยน → นอน → `Items collected` ต้องขึ้นตามจำนวนที่เก็บจริง
3. นอนจนถึง **วันที่ 30** → ปิดหน้าสรุปวัน → ต้องมีหน้า `Month 1 Summary` ตามมา
4. วันที่ 31 เป็นต้นไป ยอดเดือนต้องเริ่มนับใหม่จาก 0

---

*อัปเดต: 2026-11-29 — P1-E ปิด automated gate · รอ manual ของมิ้ว*

---

## P1-F · สรุปเดือนรายงานวันเดียว (2026-11-29)

### ผลเทสรอบก่อน — ผ่าน 3 จาก 4

| เรื่อง | ผล |
|--------|-----|
| หัวใจบอสในรายงานวัน — Day 9 ขึ้น `hearts 1` | ✅ ผ่าน |
| Items collected — Day 9 ขึ้น **5** (จากเดิมค้าง 1) | ✅ ตัวนับใหม่ทำงาน |
| หน้า `Month 1 Summary` โผล่ตอนวันที่ 30 | ✅ ผ่าน |
| ตัวเลขในสรุปเดือน — ขึ้น `Days recorded: 1` ควรเป็น 30 | ❌ |

### ต้นเหตุ — เบาะแสอยู่ใน console ของเจ้าของเอง

```
[13:16:09] [MonthlySummary] Month 1 complete.    ← ครั้งที่ 1
[13:16:09] [MonthlySummary] Month 1 complete.    ← ครั้งที่ 2
```

**ยิงสองครั้ง** เพราะพาเนลสรุปวันถูก build สองครั้งต่อวัน (คอมเมนต์ในไฟล์เขียนไว้เอง) และในสาขาจบเดือนผมเรียก `ResetMonth()` ซึ่ง**ล้าง `s_lastCapturedDayNumber` ด้วย**

```
build ครั้งที่ 1 ของวัน 30 → เก็บครบ 30 วัน → ยิงรายงานถูกต้อง → ResetMonth() ล้าง last day
build ครั้งที่ 2 ของวัน 30 → ไม่ถือว่าซ้ำแล้ว → เก็บใหม่ 1 วัน → จบเดือนอีก → ยิงรายงาน 1 วัน
```

รายงานใบที่สองคือใบที่เจ้าของเห็น ส่วนใบแรกที่ถูกต้องถูกทับไปแล้ว

**แก้:** ในสาขาจบเดือน ล้างแค่ยอดรวม **แต่เก็บเลขวันล่าสุดไว้** → build ครั้งที่สองยังถือว่าซ้ำ ไม่เปิดเดือนใหม่ · `ResetMonth()` สาธารณะยังล้างทั้งคู่เหมือนเดิมสำหรับเกมใหม่/เทสต์

เทสต์ใหม่ล็อกไว้ว่า capture วัน 30 ซ้ำต้องยิงครั้งเดียว และรายงานต้องมี 30 วัน

### Items collected: 1 ในวันที่ไม่ได้เก็บอะไร — ยังไม่รู้ต้นตอ

ตัวนับใหม่พิสูจน์แล้วว่าทำงาน (วันที่เล่นจริงขึ้น 5) แต่วันที่นอนรัว ๆ ยังขึ้น 1

**ตัดออกไปแล้ว:**

- ของขวัญคู่สมรสรายวัน → `MarriageSystem:181` ใช้ `InventorySystem.AddItem` ซึ่งไม่แตะ `RecordTodayItemCollected`
- ตัวนับเห็ด/ของป่าหน้าหนาวค้าง → ทั้งคู่ถูก `ResetDay()` ทุกคืนที่ `SleepSequence:93-94` และ `SleepPanel:508-509`
- ฟาร์ม → `Farm harvest (crop items)` ขึ้น 0 ซึ่งอ่านจาก `today.ItemsCollected` ตัวเดียวกัน

**ยังไม่เดาต่อ** ใส่ log แทนเพื่อให้รอบหน้าชี้จุดได้ทันที:

```
[DailySummary] day=10 itemsCollected=1 (fromCallers=1 bagPickups=0)
```

`fromCallers` คือค่าที่ `SleepSequence`/`SleepPanel` ส่งมา · `bagPickups` คือตัวนับกระเป๋าใหม่ ดูบรรทัดนี้แล้วรู้เลยว่าเลข 1 มาจากฝั่งไหน

### Gate

- EditMode **1481/1481** ✅ · PlayMode **50/50** ✅ · ไฟล์ล็อกที่แตะ **0**

### Manual (รอมิ้ว)

1. นอนถึงวันที่ 30 → `Month 1 Summary` ต้องขึ้น **`Days recorded: 30`** และ console ต้องมี `Month 1 complete.` **บรรทัดเดียว**
2. วันที่ 60 → `Month 2 Summary` เริ่มนับใหม่
3. วันที่ไม่ได้เก็บอะไร ดู console บรรทัด `[DailySummary] day=... (fromCallers=? bagPickups=?)` แล้วส่งมาให้ดู

---

*อัปเดต: 2026-11-29 — P1-F ปิด automated gate · Items collected รอ log จาก manual*

---

## P1-G · หัวใจผีข้ามรอบเล่น (2026-11-29)

### ผลเทสรอบก่อน — สรุปเดือนถูกแล้ว

```
Month 1 Summary
Days recorded: 22        ← เริ่มเล่นวันที่ 9 จึงได้ 22 วัน ถูกต้อง
Items collected: 26
Boss hearts: 1
Best day: Day 9
```

และ console มี `Month 1 complete.` **บรรทัดเดียว** → บั๊กยิงซ้ำปิดแล้ว ✅

### เรื่องที่ 1 — รายงานว่าได้หัวใจทั้งที่วันนั้นไม่ได้

`BossRaidDailyLootTracker` **ไม่มี `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]`** ต่างจากตัวนับรายวันตัวอื่นในโปรเจกต์ทุกตัว

ถ้า Enter Play Mode Options ปิด domain reload ไว้ ค่า `static` จะ**ข้ามรอบเล่น** → รอบ 13:16 ได้หัวใจ 1 ดวง ค่าค้างอยู่ → รอบ 13:27 วันที่ 9 เลยรายงาน `hearts 1` ทั้งที่ลงดันแล้วไม่ได้

**แก้:** เพิ่ม reset ตอนเข้า Play แบบเดียวกับตัวนับอื่น — 1 เมธอดในไฟล์ที่เป็นต้นเหตุเอง

### เรื่องที่ 2 — Items collected: 1 ยังไม่รู้ต้นตอ แต่แคบลงมาก

log ที่ใส่ไว้ตอบได้แล้วว่า**ไม่ใช่ตัวนับใหม่ของผม**

```
[DailySummary] day=31 itemsCollected=1 (fromCallers=1 bagPickups=0)
```

`fromCallers=1` คือค่าที่ `SleepSequence`/`SleepPanel` ส่งมา ซึ่งคำนวณเป็น

```csharp
Mathf.Max(today.ItemsCollected, Mathf.Max(wildMushroom, winterForest))
```

และ `Farm harvest (crop items): 0` ซึ่งอ่าน `today.ItemsCollected` ตัวเดียวกัน → ledger = **0**

**สรุป: `Max(mushroom, winter) = 1`**

**ตรวจแล้วตัดออก:**

| สมมติฐาน | ผลตรวจ |
|---|---|
| `ClearAll` รายวันนับเป็นการเก็บ | ไม่ใช่ — ทั้งสองไฟล์ใช้ `Active.Clear()` ไม่แตะ `RecordPickup` |
| reset ถูกข้าม | ไม่ใช่ — `SleepSequence:93-94` อยู่หลัง `while (!dismissed)` ซึ่งเจ้าของกดปิดพาเนลจริง |
| ของขวัญคู่สมรส | ไม่ใช่ — `MarriageSystem:181` ใช้ `InventorySystem.AddItem` ไม่แตะ ledger |

**ยังไม่เดาต่อ** ขยาย log ให้ชี้ตัวได้ในรอบเดียว:

```
[DailySummary] day=31 itemsCollected=1 (fromCallers=1 bagPickups=0 ledgerToday=0 mushroom=? winter=?)
```

ตัวไหนเป็น 1 คือตัวนั้น

### Gate

- EditMode **1481/1481** ✅ · PlayMode **50/50** ✅ · ไฟล์ล็อกที่แตะ **0**

### Manual (รอมิ้ว)

1. **ปิดเกมแล้วเปิดใหม่ → วันแรกต้องขึ้น `hearts 0`** (ไม่ใช่ค้างจากรอบก่อน)
2. ลงดันได้หัวใจ → นอน → `hearts 1` · วันถัดไป → กลับเป็น 0
3. ส่งบรรทัด `[DailySummary] ... mushroom=? winter=?` มาให้ดู แล้วผมปิดเรื่องเลข 1 ให้จบ

---

*อัปเดต: 2026-11-29 — P1-G ปิด automated gate · เลข 1 รอ log ชุดใหม่*

---

## P1-H · หัวใจบอสเข้ากระเป๋าที่ผู้เล่นเปิดดูได้ (2026-11-29)

### ผลเทสรอบก่อน — หัวใจผีหายแล้ว ✅

รอบเล่นใหม่ วันที่ 9 ขึ้น `Boss loot: +0 gold, hearts 0` ไม่ค้างจากรอบก่อนแล้ว

### ต้นเหตุใหม่ — ดรอปจริงแต่ไม่เข้ากระเป๋า

console ยืนยันว่าทอยติด:

```
[13:38:11] [Dungeon] Boss heart roll: boss=BOSS_T1 floor=1 heart=True
```

แต่เปิดกระเป๋าฮีโร่แล้วไม่มีหัวใจ

`GameBootstrapper:146` → `bossHeart?.Initialize(ledger, inventory)` โดย `inventory` คือ **`Economy.InventorySystem` ตัวเก่า** จากนั้น `BossHeartManager:129` → `inventory.AddItem(data.HeartId, 1)`

ปุ่ม **[I]** เปิด**กระเป๋าฮีโร่** หัวใจจึงถูกเก็บไปไว้ในที่ที่ผู้เล่นเปิดดูไม่ได้ — **บั๊กคลาสเดียวกับของเก็บในโลก** ที่แก้ไปแล้วด้วย `WorldItemPickupHeroBagBridge`

### การแก้

**ไฟล์ใหม่** `Inventory/BossHeartHeroBagGrantBridge.cs` — ใส่กระเป๋าฮีโร่ก่อน · ถ้ากระเป๋าเต็มหรือไม่มีฮีโร่ประจำการ **ยังใส่ลง inventory เดิมเป็น fallback** เพื่อไม่ให้รางวัลหาย และแจ้งเตือนผู้เล่น

แก้ `BossHeartManager` **1 บรรทัด** ตรงจุดที่ใส่ของ · ไม่แตะ `GameBootstrapper` ซึ่งเป็นไฟล์ล็อก

### Gate

- EditMode **1481/1481** ✅ · PlayMode **50/50** ✅ · ไฟล์ล็อกที่แตะ **0**

### Manual (รอมิ้ว)

1. ลงดัน เคลียร์ชั้นจนได้ `heart=True` → **เปิดกระเป๋า [I] ต้องเห็น Boss Heart T1**
2. ยังเห็นข้อความ `Boss Heart acquired: ...` และ (ดวงแรกของเซฟ) เอฟเฟกต์ `Attack boosted to ...`
3. นอน → `Boss loot: ... hearts 1` ยังถูกเหมือนเดิม

### ค้าง — Items collected: 1

log ที่ขยายแล้วยังไม่ได้เห็นค่าเต็ม (ภาพตัดท้ายบรรทัด) ขอบรรทัดเต็ม:

```
[DailySummary] day=9 itemsCollected=1 (fromCallers=1 bagPickups=0 ledgerToday=? mushroom=? winter=?)
```

ตัวไหนเป็น 1 คือต้นตอ

---

*อัปเดต: 2026-11-29 — P1-H ปิด automated gate · รอ manual + log เต็มบรรทัด*

---

## P1-I · ปิดเรื่อง Items collected: 1 (2026-11-29)

### ต้นตอ — ตัวเลขไม่ได้ผิด แต่ไม่มีใครบอกว่ามาจากไหน

```
MarriageSystem:174-181   คู่สมรสให้ของขวัญรายวัน → InventorySystem ตัวเก่า +1 ทุกวัน
SleepPanel:458           inventoryDeltaItems = currentItems - dayStartItemCount = 1
SleepPanel:462           itemsCollected = Max(..., inventoryDeltaItems, ...) = 1
```

**ทำไมผมเคยตัดสมมติฐานนี้ทิ้ง:** ผมดูแค่ `LedgerSystem.RecordTodayItemCollected` ซึ่งของขวัญไม่แตะจริง ๆ แต่ `SleepPanel` ประกอบตัวเลขจาก **7 แหล่ง** ไม่ใช่แหล่งเดียว และ `inventoryDeltaItems` คือแหล่งที่ผมยังไม่เคยเปิดดูตอนนั้น เป็นความผิดพลาดของผมที่ตัดทิ้งเร็วเกินไป

**เลข 1 ถูกต้องแล้ว** — วันนั้นได้ของมา 1 ชิ้นจริง ปัญหาคือรายงานไม่บอกว่าคืออะไร

### การแก้ — ไม่แตะไฟล์ stabilized

`MarriageSystem` อยู่ในรายการ stabilized (UI Polish OFFICIAL CLOSE) ห้ามแก้ แต่**มี event `OnDailyGiftFromSpouse` เปิดไว้อยู่แล้ว และไม่เคยมีใครฟัง**

**ไฟล์ใหม่** `NPC/DailySpouseGiftTracker.cs` — static tracker + host แบบ `DontDestroyOnLoad` ที่ผูก event นั้น · ปิดยอดด้วย**เลขวัน** ไม่ใช่คำสั่ง reset เพราะพาเนลถูก build สองครั้งต่อวัน

`DailySummaryPanel` เพิ่มบรรทัดเดียว:

```
Spouse gift: Milk x1
```

ตอนนี้วันที่ไม่ได้เก็บอะไร รายงานจะอ่านว่า

```
Items collected: 1
Spouse gift: Milk x1          ← อธิบายเลข 1 ทันที
Boss loot: +0 gold, hearts 0
```

และ log วินิจฉัยที่ใส่ไว้ชั่วคราวถูกถอดออกแล้ว เพราะหมดหน้าที่

### หมายเหตุออกแบบ — `itemsCollected` เป็น Max ไม่ใช่ผลรวม

`SleepPanel:462` ใช้ `Max` ของ 7 ตัวประมาณ ไม่ได้บวกกัน วันที่เก็บของ 5 ชิ้นบวกของขวัญ 1 จึงขึ้น **5 ไม่ใช่ 6** ตัวเลขจึงเป็น "ค่าประมาณที่สูงสุด" ไม่ใช่จำนวนจริง

**ไม่แก้** เพราะเป็นตรรกะเดิมที่ทำงานอยู่และเสี่ยงกระทบจุดอื่น บันทึกไว้ให้เจ้าของตัดสินถ้าอยากให้เป็นผลรวมจริง

### Gate

- EditMode **1486/1486** ✅ (เพิ่ม 5 เทส) · PlayMode **50/50** ✅ · ไฟล์ล็อก/stabilized ที่แตะ **0**

### Manual (รอมิ้ว)

1. นอนวันที่ไม่ได้เก็บอะไร → ต้องเห็น `Items collected: 1` **พร้อมบรรทัด `Spouse gift: ... x1` ใต้ลงมา**
2. วันที่เก็บของเยอะ → `Items collected` ขึ้นตามของที่เก็บ และยังมีบรรทัดของขวัญ
3. ถ้ายังไม่ได้แต่งงาน → ไม่มีบรรทัดของขวัญ และ `Items collected` ควรเป็น 0 ในวันที่ไม่ได้ทำอะไร

---

*อัปเดต: 2026-11-29 — P1-I ปิด automated gate · ปิดคำถามเลข 1 แล้ว*

---

## P1 · ปิดงานทั้งชุด — ผลเทสจากเจ้าของ (2026-11-29)

### ผ่านครบทุกข้อ

| เรื่อง | commit | ผล |
|--------|--------|-----|
| Boss Heart ดรอปได้ (manager รอดข้ามซีน) | `f451369` | ✅ |
| log ฝั่งดันเจี้ยนตรวจสอบได้ | `fcfcb4e` | ✅ |
| ข้อความเตือนบอสบุกเมือง | `a1bfd84` | ✅ |
| หัวใจบอสเข้ารายงานประจำวัน | `7849d1b` | ✅ |
| บรรทัด Boss loot แสดงเสมอ | `ad070d9` | ✅ |
| สรุปรายเดือน (รอบ 30 วัน) | `4c9db85` → `0eef3fe` → `67c3b99` | ✅ `Days recorded: 22` |
| Items collected นับของที่เก็บจริง | `238f8bd` | ✅ วันลงดันขึ้น 5 |
| ตัวนับไม่ค้างข้ามรอบเล่น | `f48807b` | ✅ วันแรกขึ้น 0 |
| **หัวใจบอสเข้ากระเป๋าฮีโร่** | `371683c` | ✅ เปิด [I] เห็นแล้ว |
| **Spouse gift อธิบายเลข 1** | `4e8f9ae` | ✅ |

### คำตอบสุดท้ายเรื่อง "Items collected: 1"

**ไม่ใช่บั๊ก เป็นระบบแต่งงาน**

`MarriageSystem:24-28` มีคลังของขวัญ 8 ชิ้น

```
Apple · Bread · ChickenEgg · Milk · Tomato · Cucumber · ChiliPepper · Fish
```

`TryGrantDailyGiftFromSpouse` ทำงานทุกวันอัตโนมัติ **เมื่อแต่งงานแล้วเท่านั้น** แล้วสุ่ม 1 ชิ้นด้วย `Random.Range` → ตรงกับที่เจ้าของเห็น (Milk → Cucumber → Tomato → Apple → ChiliPepper)

คู่สมรส `puri` ให้ของทุกเช้าโดยไม่ต้องทำอะไร → ได้ของ 1 ชิ้น/วัน → `Items collected: 1` ทุกวัน

ตอนนี้รายงานบอกชัดแล้วว่ามันคืออะไร จึงไม่ต้องแก้อะไรเพิ่ม

### บทเรียนจากชุดนี้ — บั๊กซ้ำแบบเดียวกัน 4 ครั้ง

| ครั้ง | ของที่หาย |
|------|-----------|
| 1 | ของเก็บในโลก → `WorldItemPickupHeroBagBridge` |
| 2 | `BossHeartManager` ตายตอนเปลี่ยนซีน → reparent list |
| 3 | `RaidAlertUI` อยู่แค่ Main → countdown host ใหม่ |
| 4 | หัวใจบอสเข้า inventory เก่า → `BossHeartHeroBagGrantBridge` |

**รูปแบบร่วม:** ของที่ `GameBootstrapper` สร้างหรือ inject จะอยู่ใน Main เท่านั้น และ "กระเป๋า" ในเกมมีสองใบ (legacy `InventorySystem` กับ hero bag ที่ปุ่ม I เปิด) เวลาเจออาการ "ระบบทำงานแต่ผู้เล่นไม่เห็นผล" ให้สงสัยสองจุดนี้ก่อน

### ค้างไว้ ไม่ได้แก้ — บันทึกให้เจ้าของตัดสิน

`SleepPanel:462` คำนวณ `itemsCollected` เป็น **`Max` ของ 7 ตัวประมาณ ไม่ใช่ผลรวม** วันที่เก็บของ 5 ชิ้น + ของขวัญ 1 จึงขึ้น **5 ไม่ใช่ 6** ถ้าอยากให้เป็นจำนวนจริงต้องแก้สูตรนี้ ซึ่งมีอีก 6 ทางเข้าที่อาจกระทบ

### Gate สุดท้าย

EditMode **1486/1486** ✅ · PlayMode **50/50** ✅ · ไฟล์ล็อก/stabilized ที่แตะ **0**

---

*ปิดงาน P1: 2026-11-29 — ถัดไปคือ P2 (มอนสเตอร์เกิด 5–6 ตัว ทั้งที่ตั้งเป้า 30)*

---

## INV-1 · Inventory gateway — ประตูเข้าออกเดียว (2026-11-29)

เจ้าของเลือก: **รวมประตูเข้าออก** ตามแผน V9 §11.3 (ไม่ใช่รวมคลัง ไม่ใช่ลบตัวเก่า)

### ทำไมไม่ลบ `InventorySystem` — หลักฐาน

| | จำนวน |
|---|---|
| ไฟล์ production ที่อ้างถึง | **113** |
| ไฟล์เทส | **76** |

`SaveSystem` อ้าง 4 จุด → ลบแล้วเซฟเก่าพัง · และแผน §11.3 เขียนห้ามไว้ตรง ๆ: **"ไม่ลบ Legacy/Hero Inventory จนมี ownership matrix ที่ trace เสร็จ"**

### ทำไมรวมเป็นคลังเดียวไม่ได้

| | `InventorySystem` | `HeroInventorySystem` |
|---|---|---|
| โครงเก็บ | `Dictionary<string,int>` | `Dictionary<string, HeroItemSlot[]>` |
| ขอบเขต | คลังกลางใบเดียว | แยกตามฮีโร่ |
| ช่อง | **ไม่จำกัด** | **20 ช่อง/ฮีโร่** |
| เทียร์ | ไม่มี | มี `upgradeTier` ต่อช่อง |
| เซฟโดย | `SaveSystem` | `HeroInventorySaveBridge` |

รวมเป็นใบเดียวต้องเลือกอย่างใดอย่างหนึ่ง — บังคับ 20 ช่องกับทุกอย่าง (ฟาร์มล้นทันที) หรือปลดเพดาน (เสีย gameplay การบริหารกระเป๋า + logic bag-full ทั้งชุดไร้ความหมาย)

### สิ่งที่ทำ — ไฟล์ใหม่ 2 ไฟล์ ไม่แตะ caller เดิมสักตัว

| ไฟล์ | หน้าที่ |
|------|---------|
| `Inventory/InventoryOwnershipRules.cs` | ตาราง §11.2 เป็น**ข้อมูล** แทนการตัดสินใจซ้ำที่ทุก call site · 24 หมวดจริงใน ItemDB |
| `Inventory/InventoryGateway.cs` | ประตูเดียว: `TryAdd` · `TryRemove` · `Count` · `TryTransfer` |

**การแบ่งเจ้าของ**

- **กระเป๋าฮีโร่** (ของที่ฮีโร่พกใช้ระหว่างทาง) — `weapon` `armor` `head` `ring` `tool` `food` `food_hp` `food_stamina` `meat` `fish` `mineral` `material` `natural` `mushroom_gift` `special_seed`
- **คลังหลัก** (ของผลิต/เศรษฐกิจ ไม่มีเพดานจึงปฏิเสธผลผลิตไม่ได้) — `seed` `crop_harvest` `animal_product` `animal_livestock` `animal_feed` `farm_decoration` `fishing_supply` `wedding` `npc_only`
- หมวดที่ไม่รู้จัก → คลังหลัก เพราะไม่มีวันเต็ม ของจึงไม่หาย

**การรับประกันตาม §11.3**

- คำขอที่ถูกปฏิเสธไม่เปลี่ยนอะไรเลย — ตรวจ qty, item id, ช่องว่าง ก่อนเขียนครั้งเดียว
- `TryTransfer` **ไม่มีทางค้างครึ่งทาง** — เติมปลายทางก่อน ตัดต้นทางเมื่อสำเร็จแล้วเท่านั้น ถ้าต้นทางปฏิเสธทีหลังจะคืนของที่ปลายทาง ไม่ duplicate

### ขัดกับแผน 1 แถว — บันทึกไว้ให้เจ้าของตัดสิน

§11.2 ระบุ **Boss Heart → คลังหลัก ไม่ย้ายออก** แต่ Boss Heart มี category `special_seed` ซึ่งตารางนี้ให้อยู่กระเป๋าฮีโร่ **ตามที่เจ้าของเทสและอนุมัติเมื่อ 2026-11-29** เพราะหัวใจต้องมองเห็นได้ — ตารางเดินตามการตัดสินใจที่เทสแล้ว ไม่ใช่ตามเอกสาร ถ้าจะให้กลับไปตามแผน แก้แถวเดียวในไฟล์กฎ

### Gate

- EditMode **1494/1494** ✅ (เพิ่ม 8 เทส) · PlayMode **50/50** ✅ · ไฟล์ล็อก/stabilized ที่แตะ **0**
- เทสล็อกไว้: การแบ่งเจ้าของทั้งสองฝั่ง · fallback · ไม่สนตัวพิมพ์/ช่องว่าง · **ไม่มีหมวดไหนถูกอ้างสองฝั่ง** · **ทุกหมวดใน ItemDB มีเจ้าของจริง** (หมวดใหม่โผล่มาแล้วไม่มีบ้านจะเทสแดงทันที)

### ยังไม่ทำ — ย้าย caller (ขั้นถัดไป)

gateway ยังไม่มีใครเรียก **ตั้งใจ** — ย้าย 113 ไฟล์รวดเดียวคือการพนัน ขั้นถัดไปควรย้ายเฉพาะจุดที่เคยเป็นต้นเหตุบั๊กก่อน (3 bridge ที่เพิ่งเขียน: world pickup · dungeon pickup · boss heart) ซึ่งความเสี่ยงต่ำสุดเพราะเพิ่งผ่านการเทสจริงมาแล้ว

---

*อัปเดต: 2026-11-29 — INV-1 ปิด automated gate · รอเจ้าของตรวจตารางเจ้าของก่อนย้าย caller*

---

## INV-2 · ย้าย 3 bridge ต้นเหตุบั๊กเข้า gateway (2026-11-29)

เลือกย้ายสามตัวนี้ก่อน เพราะเป็นจุดที่ทำให้เกิดบั๊ก "ของลงกระเป๋าที่เปิดไม่ได้" และเพิ่งผ่านการเทสจริงมาแล้ว ความเสี่ยงต่ำสุด

| bridge | เดิม | ใหม่ |
|--------|------|------|
| `WorldItemPickupHeroBagBridge` | เช็ก + `TryGrantToActiveHero` เอง | `InventoryGateway.TryCollectFieldPickup` |
| `DungeonItemPickupHeroBagBridge` | เช็ก + `TryGrantToActiveHero` เอง | `InventoryGateway.TryCollectFieldPickup` |
| `BossHeartHeroBagGrantBridge` | `TryGrantToActiveHero` เอง | `InventoryGateway.TryAddTo(HeroBag, …)` |

### สิ่งที่ค้นพบระหว่างย้าย — เจ้าของของมีสองแกน ไม่ใช่แกนเดียว

ถ้าให้ pickup วิ่งตาม **หมวดหมู่** อย่างเดียว ของบางอย่างจะกลับไปลงคลังหลักและมองไม่เห็นอีก — เช่น `crop_harvest` ที่เก็บได้กลางดันเจี้ยน

แผน §11.2 มีแถว **"ของในกระเป๋าฮีโร่ระหว่างเดินทาง"** อยู่แล้ว ซึ่งเป็นเจ้าของตาม**บริบท** ไม่ใช่ตามหมวด

```
ผักในยุ้งฉาง        → คลังหลัก   (ตามหมวด)
ผักที่เก็บกลางทาง   → กระเป๋าฮีโร่ (ตามบริบท)
```

จึงเพิ่ม `ResolveOwnerForFieldPickup()` แยกจาก `ResolveOwnerForCategory()` และมีเทสล็อกไว้ว่าสองตัวนี้**ตอบต่างกันโดยตั้งใจ**

### สิ่งที่ตั้งใจไม่รวม — พฤติกรรมกระเป๋าเต็มของสามตัวไม่เหมือนกัน

| bridge | กระเป๋าเต็มแล้วทำยังไง |
|--------|------------------------|
| world / dungeon pickup | **ปล่อยของไว้ในโลก** ไม่กินของทิ้ง |
| boss heart | **ใส่คลังหลักเป็น fallback** ไม่ให้รางวัลหาย |

gateway จึง**ไม่มี fallback** — ถือแค่ส่วนที่สามตัวเหมือนกัน (เช็ก + grant + validate) ส่วนการตัดสินใจเรื่องกระเป๋าเต็มยังอยู่ที่ caller ถ้ารวมเข้าไปด้วย ของที่ควรค้างอยู่บนพื้นจะหายเข้าคลังหลักเงียบ ๆ

### Gate

- EditMode **1496/1496** ✅ (เพิ่ม 2 เทส) · PlayMode **50/50** ✅ · ไฟล์ล็อก/stabilized ที่แตะ **0**
- **พฤติกรรมไม่เปลี่ยน** — ของทั้งหมดที่สาม bridge จัดการยังลงกระเป๋าฮีโร่เหมือนเดิมทุกชิ้น เปลี่ยนแค่ว่าใครเป็นคนตัดสิน

### Manual (รอมิ้ว) — เทสซ้ำของเดิมว่าไม่ถอยหลัง

1. เก็บเห็ด/ของชายหาด/ของป่าหน้าหนาว → เข้ากระเป๋า [I] เหมือนเดิม
2. เก็บ Wood Log ในดันเจี้ยน → เข้ากระเป๋า และ `Items collected` ขึ้นตามจริง
3. ได้หัวใจบอส → เห็นในกระเป๋า
4. **กระเป๋าเต็มแล้วเก็บของในโลก → ของต้องยังอยู่บนพื้น ไม่หายไปไหน**

### ขั้นถัดไปของ INV

เหลือ caller อีกราว 110 ไฟล์ ควรย้ายทีละกลุ่มตามความเสี่ยง — กลุ่มที่ปลอดภัยสุดคือรางวัล/ของดรอปที่เหลือ ส่วน UI กับ Farm ควรย้ายทีหลังเพราะมี logic ของตัวเองพันอยู่

---

*อัปเดต: 2026-11-29 — INV-2 ปิด automated gate · รอ manual ยืนยันว่าไม่ถอยหลัง*

---

## INV-3 · trace ของจริง แล้วแก้ตารางที่ผมเขียนผิด (2026-11-29)

เจ้าของถามว่าของแต่ละประเภทเข้าคลังไหน และสงสัยว่าเฟอร์นิเจอร์น่าจะอยู่คลังแยก — **ถูกต้อง** และการ trace ครั้งนี้พบว่า**ตารางเจ้าของที่ผมเขียนรอบก่อนผิด 2 แถว**

### แผนที่ของจริง (trace จาก call site 2026-11-29)

| สิ่งของ | ปลายทางวันนี้ | หลักฐาน |
|---------|----------------|---------|
| ของในดัน (Wood Log) | กระเป๋าฮีโร่ | `DungeonItemPickupHeroBagBridge` |
| ของชายหาด (Seashell/Starfish) | กระเป๋าฮีโร่ | `WorldItemPickupHeroBagBridge` |
| ปลาที่ตกได้ | กระเป๋าฮีโร่ | `FishingCatchHeroBagBridge:22` |
| อุปกรณ์สวมใส่ที่ซื้อ | กระเป๋าฮีโร่ | `HeroInventoryNpcShopGrantBridge:27` |
| ของจากบอส | กระเป๋าฮีโร่ | `BossHeartHeroBagGrantBridge` |
| **ผลผลิตฟาร์ม** | **กระเป๋าฮีโร่** | `FarmHarvestItemPickupBridge:24` |
| ผลผลิตสัตว์ / อาหารสัตว์ | คลังหลัก | `AnimalFarmSystem:320, 456, 469` |
| ของขวัญคู่สมรส | คลังหลัก | `MarriageSystem:181` |
| **เฟอร์นิเจอร์** | **คลังที่สาม** | `HouseDecorationSystem.virtualInventory` + เซฟแยก `HouseDecorationSaveBridge` |

### ตารางผมผิด 2 แถว — และเกือบทำบั๊กเดิมซ้ำด้วยมือตัวเอง

**แถวที่ 1 — `crop_harvest`** ผมใส่ไว้ที่คลังหลัก แต่ของจริงผลผลิตฟาร์มเข้ากระเป๋าฮีโร่

หลักฐานอยู่ในรูปที่เจ้าของส่งมาเอง: **Cucumber หมวด `crop_harvest` x7 อยู่ในกระเป๋าฮีโร่**

ถ้าเอาตารางเวอร์ชันแรกไปย้าย caller ของฟาร์ม **ผลผลิตจะย้ายออกจากกระเป๋าที่ผู้เล่นเฝ้าดูอยู่** — คือบั๊กเดียวกับที่ตารางนี้ถูกสร้างมาเพื่อป้องกัน

**แถวที่ 2 — `farm_decoration`** ผมใส่ไว้ที่คลังหลัก แต่มันอยู่**คลังที่สาม**

`HouseDecorationSystem` เขียน summary ของตัวเองไว้ว่า *"virtual furniture inventory (not main InventorySystem)"* มีเซฟของตัวเองผ่าน `HouseDecorationSaveBridge` → เฟอร์นิเจอร์ดูและติดตั้งจาก UI ตกแต่งบ้าน ไม่ใช่จากกระเป๋าฮีโร่ **ตรงกับที่เจ้าของเดา**

แผน V9 บรรทัด 22 เขียนว่า "พบ **3 คลัง**" — ผมนับไปแค่ 2 รอบก่อน

### สิ่งที่แก้

1. เพิ่ม `InventoryOwner.HouseDecoration` เป็นเจ้าของที่สาม
2. ย้าย `crop_harvest` → กระเป๋าฮีโร่ · `farm_decoration` → `HouseDecoration`
3. **แยกแถวที่ trace แล้วออกจากแถวที่ยังเดา** ในโค้ดเลย — `animal_product` `animal_livestock` `animal_feed` มีหลักฐาน ส่วน `seed` `fishing_supply` `wedding` `npc_only` ยังไม่ได้ trace และเขียนกำกับไว้ว่ายังไม่ได้ trace
4. gateway **ปฏิเสธ** คำขอที่เป็นของ `HouseDecoration` พร้อม warning แทนที่จะ fallback เงียบ ๆ ลงคลังอื่น — fallback ตรงนี้จะซ่อนเฟอร์นิเจอร์แบบเดียวกับที่คลังอื่นเคยซ่อนของมาแล้ว

### บทเรียน

ตารางที่เขียนจาก**ชื่อหมวด** ดูสมเหตุสมผลแต่ผิดได้ เพราะเกมจริงตัดสินจาก**เส้นทางที่ของเดินมา** ไม่ใช่จากหมวด แผน §11.2 เขียนว่า "ต้อง trace ก่อนล็อก" ด้วยเหตุผลนี้เอง — ผมข้ามขั้นนั้นไปรอบก่อน

### Gate

EditMode **1497/1497** ✅ · PlayMode **50/50** ✅ · ไฟล์ล็อก/stabilized ที่แตะ **0**

### ยังไม่ได้ trace — ห้ามย้าย caller ของกลุ่มนี้จนกว่าจะ trace

`seed` · `fishing_supply` · `wedding` · `npc_only` · และ `FishingSystem:85` ที่ยังมี `inv.AddItem` อีกทางคู่กับ `FishingCatchHeroBagBridge` (ตกปลามีสองเส้นทาง เข้าคนละคลัง)

---

*อัปเดต: 2026-11-29 — INV-3 แก้ตารางตามของจริง · ไม่ต้อง manual เพราะยังไม่มี caller ใช้แถวที่แก้*

---

## INV-4 · ปิดงานกระเป๋า — trace ครบ + gateway ไม่สนว่าของอยู่คลังไหน (2026-11-29)

### trace ครบทุกหมวดแล้ว

| หมวด | เจ้าของ | หลักฐาน |
|------|---------|---------|
| `wedding` | คลังหลัก | `MarriageSystem:223` |
| `npc_only` | — | **ไม่มีโค้ดอ้างถึงเลย** เป็นหมวดข้อมูลล้วน |
| `seed` | **ทั้งสองคลัง** | `FarmPanel:188/1528/1537` (คลังหลัก) · `FarmPlotHeroBagBridge:84` (กระเป๋า) |
| `fishing_supply` | **ทั้งสองคลัง** | `FishingSystem:85` (คลังหลัก) · `FishingCatchHeroBagBridge:22` (กระเป๋า) |

### รากของปัญหาจริง — ไม่ใช่ 136 จุดเรียก

เมล็ดกับปลา **มีสองเส้นทางเข้าคนละคลัง** การเขียนว่าหมวดไหน "เป็นของ" คลังใดคลังหนึ่งจึงเป็นการโกหกทั้งสองทาง

และไม่มีโค้ดที่ไหนในเกมรวมสองคลังเข้าด้วยกัน → คำถาม "มีของชิ้นนี้ไหม" จริง ๆ แล้วแปลว่า "มีอยู่ในคลังที่ฉันบังเอิญเปิดดูไหม" ผู้เล่นจึงอาจถูกบอกว่าไม่มีเมล็ด ทั้งที่เมล็ดอยู่ตรงหน้า

### วิธีปิดให้จบโดยไม่ต้องย้าย 136 จุด

ทำให้ gateway **ไม่สนว่าของอยู่คลังไหน** สำหรับการอ่านและการหยิบออก มีแค่การ**ใส่**ที่ต้องเลือกปลายทาง

| เมธอดใหม่ | หน้าที่ |
|-----------|---------|
| `CountTotal(itemId)` | รวมสองคลัง — คำถามที่ไม่เคยมีใครในเกมตอบได้ |
| `TryRemoveAnywhere(itemId, qty)` | หยิบจากคลังเจ้าของก่อน แล้วค่อยอีกคลัง **all-or-nothing** |

`TryRemoveAnywhere` ถ้ายอดรวมไม่พอจะไม่หยิบอะไรเลย และถ้าคลังที่สองปฏิเสธหลังคลังแรกให้มาแล้ว **จะคืนของกลับ** ไม่ปล่อยให้ผู้เล่นเสียของฟรี

เฟอร์นิเจอร์ถูกกันออกจาก "anywhere" เพราะเป็นระบบแยก การไปหยิบจากคลังอื่นคือคำตอบที่ผิด ไม่ใช่ fallback

**ผลคือ:** consumer ไม่ต้องรู้และไม่ต้องเดาว่าเมล็ดของมันไปอยู่คลังไหน ย้ายมาใช้ gateway เมื่อไหร่ บั๊กสองคลังของจุดนั้นหายทันที

### สถานะงานกระเป๋า

| ความเสี่ยงที่เคยระบุไว้ | สถานะ |
|---|---|
| 1 · บั๊กคลาสเดิมยังเขียนได้ (136 จุด bypass) | **ลดลง** — จุดที่ย้ายมาแล้วปลอดภัย และ gateway พร้อมรับจุดที่เหลือ |
| 2 · ทุกฟีเจอร์เขียนสองรอบ | **ยังอยู่** — ต้องย้ายทางอ่านถึงจะหาย |
| 3 · ตอบไม่ได้ว่ามีของกี่ชิ้น | **ปิดแล้ว** — `CountTotal` |

### Gate

EditMode **1503/1503** ✅ (เพิ่ม 6 เทส) · PlayMode **50/50** ✅ · ไฟล์ล็อก/stabilized ที่แตะ **0**

เทสครอบฝั่งคลังหลักและสัญญา all-or-nothing · **ฝั่งกระเป๋าฮีโร่ต้องมีฮีโร่ประจำการ จึงต้องเทสในเกมจริง**

### ยังไม่ได้ทำ และเป็นของจริงที่เหลือ

ย้าย caller ที่เหลือ (~110 ไฟล์) ให้ใช้ `CountTotal` / `TryRemoveAnywhere` แทนการถามคลังเดียว กลุ่มที่คุ้มสุดคือ **จุดที่ผู้เล่นถูกบอกว่า "ไม่มีของ"** — ปลูกพืช คราฟต์ ขาย เพราะเป็นจุดที่บั๊กสองคลังทำร้ายผู้เล่นตรง ๆ

---

## INV-5 · แกนที่สามของ ownership — ของที่ซื้อเข้ากระเป๋าฮีโร่เสมอ (2026-11-29)

### มาจากภาพเทสของ owner ไม่ได้มาจากโค้ด

ภาพ runtime 2026-11-29 แสดง **Flower Feed หมวด `animal_feed` นั่งอยู่ในกระเป๋าฮีโร่** หลังซื้อ — แต่ตาราง INV-4 เขียนว่า `animal_feed` เป็นของคลังหลัก

ตารางไม่ได้ผิด แต่ **trace เจอแกนเดียว ทั้งที่มีสาม**

`NpcShopSystem:58` → `NpcShopPurchaseGrantBridge:51` → **ของที่ซื้อทุกชิ้นเข้ากระเป๋าฮีโร่ ไม่ว่าหมวดอะไร** (เช่นเดียวกับ `BuildingSystem`, craft panel, `WeddingShopNpc`)

### ownership มีสามแกน ไม่ใช่แกนเดียว

| แกน | กฎ |
|-----|-----|
| หมวดของไอเท็ม | ของในคลังแบบ bulk อยู่ที่ไหน |
| `ResolveOwnerForFieldPickup()` | เก็บในสนาม → กระเป๋าที่ฮีโร่ถืออยู่ |
| `ResolveOwnerForShopPurchase()` ← **ใหม่** | ซื้อ → กระเป๋าที่ผู้ซื้อถืออยู่ |

**แถวหมวดบอกว่าของแบบ bulk อยู่ไหน ไม่ได้บอกว่าชิ้นที่ผู้เล่นเพิ่งจ่ายเงินซื้ออยู่ไหน**

### หมวดสองเส้นทางเพิ่มอีกสอง

| หมวด | คลังหลัก | กระเป๋าฮีโร่ |
|------|----------|--------------|
| `animal_feed` | `AnimalFarmSystem:434` กินอาหารสัตว์ | ซื้อจากร้าน · `AnimalFeedHeroBagBridge:31` |
| `wedding` | `MarriageSystem:223` | `WeddingShopNpc:328` · `MarriageWeddingRingInventoryBridge:68` |

รวมกับ `seed` / `fishing_supply` จาก INV-4 เป็น **4 หมวดที่เชื่อแถวหมวดเดี่ยว ๆ ไม่ได้**

### หลักฐานว่าปัญหานี้เป็นของจริง ไม่ใช่ทฤษฎี

`AnimalBarnPanelFeedBridge:66-68` **บวกสองคลังด้วยมือไว้ก่อนแล้ว** ก่อนจะมี gateway:

```
int heroHave = FarmPlotHeroBagBridge.CountItem(feedId);
int merchantHave = InventorySystem.Instance != null ? InventorySystem.Instance.GetCount(feedId) : 0;
```

คือ `CountTotal` ที่เขียนยาวออกมา — เคยมีคนเจอบั๊กนี้แล้วแก้เฉพาะจุดเดียว

### ทำอะไรบ้าง

**ไม่เปลี่ยนพฤติกรรมใด ๆ** เพิ่ม `ResolveOwnerForShopPurchase()` + หมายเหตุ trace ในตาราง เพื่อไม่ให้คนที่ย้าย caller ต่อเชื่อแถว `animal_feed → คลังหลัก` แล้วย้ายอาหารสัตว์ที่ซื้อมาออกจากกระเป๋าที่ผู้เล่นมองเห็น — ซึ่งคือบั๊กเดิมเป๊ะ ๆ มาทางตารางเอง

วันนี้ยังไม่เป็นบั๊ก เพราะ caller ที่ย้ายแล้ว 3 ตัวใช้ปลายทางชัดเจน/field pickup ไม่ได้ตัดสินจากหมวด และ `TryRemoveAnywhere` ครอบสองคลังอยู่แล้ว

### Gate

EditMode **1506/1506** ✅ (เพิ่ม 3 เทส) · ไฟล์ล็อก/stabilized ที่แตะ **0**

ไม่รัน PlayMode ซ้ำเพราะ**ไม่มีโค้ด runtime เปลี่ยน** — เพิ่ม static method ที่ยังไม่มี caller + คอมเมนต์ + เทส เท่านั้น

---

## P2-A · ทำให้ `monster_count` ใน CSV มีผลจริง (2026-11-29)

### ปัญหาไม่ใช่ "เลขน้อยไป" แต่เป็น "เลขไม่ถูกใช้"

`DungeonFloors.csv` สั่ง **12 ตัวทุกชั้น** (ชั้น 10 = 18) แต่เกมสปอว์นตามจำนวนช่อง `S` ในผัง ASCII ซึ่งมีแค่ 4-15 ช่อง แล้ว `MonsterSpawner:137` ตัดทิ้งด้วย `Min(positions, pool)`

**แปลว่าผังด่านเป็นคนกำหนดจำนวนมอนสเตอร์ ไม่ใช่ CSV** — คอลัมน์ `monster_count` ไม่มีผลเลยบน 9 ใน 10 ชั้น **ถ้าแก้ CSV เป็น 30 วันนี้ จะไม่มีอะไรเปลี่ยนแม้แต่ตัวเดียว**

จุดที่ชัดที่สุดคือ `DungeonArenaLayoutBootstrap:98` อ่านค่า planned จาก CSV มาเก็บไว้ใน `maxSpawns` **แล้วทิ้งทันที** ถ้าผังมีช่อง `S` — ใช้แค่ตอนผังไม่มี `S` เลย

| ชั้น | CSV สั่ง | ช่อง `S` | สปอว์นจริง (เดิม) | หลังแก้ |
|------|---------|----------|-------------------|---------|
| 1 | 12 | 5 | **5** | 12 |
| 2 | 12 | 6 | **6** | 12 |
| 3 | 12 | 6 | **6** | 12 |
| 4 | 12 | 4 | **4** | 12 |
| 5 | 12 | 4 | **4** | 12 |
| 6 | 12 | 6 | **6** | 12 |
| 7 | 12 | 4 | **4** | 12 |
| 8 | 12 | 10 | 10 | 12 |
| 9 | 12 | 10 | 10 | 12 |
| 10 | 18 | 15 | 15 | 18 |

### วิธีแก้ — ผังบอก "ตรงไหน" CSV บอก "กี่ตัว"

ไฟล์ใหม่ `DungeonSpawnPointTopUpRules.cs` (pure static + เทสได้) เติมช่องสปอว์นจาก**พื้นเดินได้ของผังเอง**จนครบตามแผน

| กฎ | เหตุผล |
|----|--------|
| ช่อง `S` มาก่อนเสมอ ตามลำดับที่วางไว้ | คนออกแบบวาง `S` ตรงไหน ยังได้มอนสเตอร์ตรงนั้น |
| ช่องที่เติมเลือกแบบ **ไกลสุดก่อน** (max-min spread) | ไม่ให้ตัวที่เพิ่มมากระจุกข้างตัวเดิม |
| ช่องใกล้จุดผู้เล่นเข้าด่าน (รัศมี 3) **กันไว้ก่อน** | โผล่มากลางวงมอนสเตอร์ไม่ใช่ความยาก |
| ถ้ากันแล้วไม่พอ ค่อยใช้ช่องที่กันไว้ | กันช่องต้องไม่ทำให้มอนสเตอร์หาย |
| ช่องไม่พอจริง ๆ → ใช้ช่องซ้ำแต่เยื้องออก | ด่านเล็กก็ยังได้ครบ และไม่ซ้อนทับกันสนิท |
| ผลลัพธ์ deterministic | เข้าด่านเดิมได้ผังเดิม เทสซ้ำได้ |

แตะ `DungeonArenaLayoutBootstrap.cs` **เฉพาะ branch ที่ทิ้ง `maxSpawns`** + helper เก็บช่องพื้น 1 ตัว · **ไม่แตะ `MonsterSpawner.cs`** เพราะเมื่อจำนวนช่องเท่าแผนแล้ว `Min()` ก็ไม่ได้ตัดอะไรอีก

### ความจุผังจริง — รองรับ 30 ได้ทุกชั้นโดยไม่ต้องวาดด่านใหม่

พื้นเดินได้ **265-513 ช่องต่อชั้น** เทส `EveryRealFloor_HasRoomForTheOwnersTargetOfThirty` ยิงกับผังจริงทั้ง 10 ชั้น ได้ครบ 30 ตำแหน่ง ไม่ซ้ำช่อง

### พบระหว่างทาง — ยังไม่แตะ

`DungeonFloorLayoutSpawnBridge.RefreshMonsterSpawnGrid` **ไม่มีใครเรียกเลย** และทำงานซ้ำกับ path นี้ แต่**ไม่มี top-up** ถ้าวันหน้ามีคนต่อสายมันเข้าไป บั๊กตัดจำนวนจะกลับมาทันที — รายงานไว้ ไม่แก้เพราะไม่ใช่ไฟล์ต้นเหตุวันนี้

### Gate

EditMode **1516/1516** ✅ (เพิ่ม 10 เทส) · PlayMode ✅ · ไฟล์ล็อก/stabilized ที่แตะ **0**

### ต้องเทสในเกม

1. ลงดันชั้น 4 / 5 / 7 (เดิม 4 ตัว) → ต้องเห็น **12 ตัว**
2. มอนสเตอร์ที่เพิ่มมาต้องยืนบนพื้น **ไม่จมกำแพง** และไล่ตามได้ปกติ
3. ตอนเข้าด่าน **ต้องไม่มีมอนสเตอร์ติดตัวทันที**
4. ชั้น 10 ต้องได้ 18 ตัว

### P2-B ยังไม่ทำ — เป็นการตัดสินใจบาลานซ์ของ owner

เลข 30 ต้องแก้ที่ `DungeonFloors.csv` ซึ่งเป็นเรื่องความยาก ไม่ใช่เรื่องโค้ด **รอ owner เลือกเส้นโค้ง** หลังเทสข้อ 1-4 ข้างบนแล้ว

---

## P2-B · เส้นโค้ง B — 12 → 30 ตัว (owner เลือก 2026-11-29)

owner เลือก **B** และสั่งให้แก้เลยโดยไม่ต้องเทส P2-A ก่อน

**ชั้น 1 = 12 เพิ่มชั้นละ 2 ชั้น 10 = 30**

| Floor | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
|-------|---|---|---|---|---|---|---|---|---|----|
| เดิมสปอว์นจริง | 5 | 6 | 6 | **4** | **4** | 6 | **4** | 10 | 10 | 15 |
| ใหม่ | 12 | 14 | 16 | 18 | 20 | 22 | 24 | 26 | 28 | **30** |

สัดส่วนหลัก:รอง ยังเป็น **8:4 ตามที่ออกแบบไว้** — บรรทัดรองปัดเศษ บรรทัดหลักรับเศษ ทุกชั้นรวมได้ตรงเส้นโค้งพอดี ชั้น 10 มอนย่อย 6 ชนิดเท่ากันชนิดละ 3 ที่เหลือ 12 เป็น Phantom

### เทสจับได้ว่าเลขอยู่สองที่ — ไม่ได้แก้เทส

แก้ CSV อย่างเดียวแล้ว `DungeonFloorMonsterLayoutRulesTests.CsvRows_MatchRules_AllFloors` **แดงทันที** (`Floor 2 line 0 count Expected: 8 But was: 9`)

เพราะจำนวนมอนสเตอร์มีอยู่ **สองที่**: `DungeonFloors.csv` กับตารางออกแบบ `DungeonFloorMonsterLayoutRules.cs` ที่ mirror `SYSTEM_Dungeon.md §2.1` และเทสตัวนี้มีหน้าที่ผูกสองอันไว้ด้วยกัน

**ไม่แก้เทส** (V9 §16.4) แต่แก้ที่ตารางต้นทางให้เป็นเส้นโค้ง B ด้วย เทสจึงยังทำงานเดิมทุกอย่าง — ถ้าวันหน้ามีคนแก้ CSV ฝั่งเดียวอีก มันจะจับได้อีก

เขียนเป็นสูตรไม่ใช่เลขตายตัว:

```csharp
public const int FloorOneMonsterCount = 12;
public const int MonsterCountStepPerFloor = 2;
GetFloorMonsterCount(f) => 12 + (f - 1) * 2;
```

ปัดเศษด้วย integer ล้วน (`RoundedShare`) ไม่ใช้ float เพื่อให้ CSV กับตารางไม่มีทางต่างกันเพราะ rounding mode

### Gate

EditMode **1516/1516** ✅ · PlayMode ✅ · ไฟล์ล็อก/stabilized ที่แตะ **0**

ความจุผังพอทุกชั้น (ต้องการ 12-30 มีพื้นเดินได้ 265-513) **ไม่ต้องวาดด่านใหม่**

### ต้องเทสในเกม — ยังไม่ได้เทส

owner สั่งแก้โดยไม่เทส P2-A ก่อน ดังนั้นสองอย่างนี้ยังไม่มีใครยืนยัน:

1. **ชั้น 1 ต้องได้ 12 ตัว** (เดิม 5) · ชั้น 10 ต้องได้ **30**
2. มอนสเตอร์ที่เพิ่มมายืนบนพื้น **ไม่จมกำแพง** ไล่ตามได้ปกติ
3. เข้าด่านแล้ว **ไม่มีมอนสเตอร์ติดตัวทันที**
4. **เฟรมเรตตอน 30 ตัวไล่พร้อมกัน** — ข้อนี้ automated test ยืนยันแทนไม่ได้เลย
5. ชั้นลึกยังเล่นจบไหวไหม (26-30 ตัว/ชั้น) หรือต้องลดเส้นโค้ง

`clear_reward_gold` **ยังเท่าเดิม** (100 +50/ชั้น) ทั้งที่มอนสเตอร์เพิ่มเกือบเท่าตัวในชั้นลึก — ถ้าเทสแล้วรู้สึกว่าคุ้มค่าเวลาน้อยลง บอกได้ ปรับได้

---

## P2 · ผลเทสในเกม — ปิดงาน (owner ยืนยัน 2026-11-29)

| ข้อ | ผล |
|-----|-----|
| 1 · ชั้น 1 = 12 ตัว | ✅ **ผ่าน** |
| 2 · มอนไม่จมกำแพง ไม่จมเพดาน ไม่เดินทะลุ | ✅ **ผ่าน** |
| 3 · เข้าด่านแล้วไม่มีมอนติดตัว | ✅ **ผ่าน** |
| 4 · เฟรมเรตตอน 30 ตัว | ✅ **owner ติดผ่าน** (ดูหมายเหตุ) |
| 5 · ชั้นลึกเล่นไหว | ✅ ตอบด้วย design ไม่ใช่ด้วยการลดเลข |

### HP ไม่ฟื้นระหว่างชั้น = ตั้งใจ (owner ยืนยัน)

ตอนเทส ตายที่ชั้น 2 โดยเข้าไปด้วย HP 40/100 ผมเสนอให้คืนเลือดตอนลงชั้น **owner ปฏิเสธ — เป็น design ที่ตั้งใจ ต้องกินอาหารที่คราฟมา ซึ่งเพิ่มเลือดและให้บั๊ฟ**

ตรวจแล้วว่าเส้นทางนี้ต่อกันจริง ไม่ใช่แค่ความตั้งใจ:

| ตรวจ | ผล |
|------|-----|
| กินได้ในซีน Dungeon ไหม | `HeroFoodHeroBagEatBridge` ไม่มีเงื่อนไขเรื่องซีนเลย · รูปเทสของ owner คือกระเป๋าเปิดอยู่ใน Dungeon จริง |
| อาหารมีค่าเลือดจริงไหม | ItemDB มี **11 รายการที่ hpBonus > 0** — SalmonSteak +60, ChickenPorridge +55, GrilledPork +50 |
| อาหารอยู่กระเป๋าที่เปิดดูได้ไหม | หมวด `food*` → กระเป๋าฮีโร่ (INV-4) · ของคราฟเข้ากระเป๋าผ่าน `NpcCraftFoodCraftHeroBagDeliverBridge` |

**SalmonSteak ชิ้นเดียวคืนเลือดมากกว่าที่ชั้น 1 เสียไป** — ที่ตายชั้น 2 คือไม่ได้กิน ไม่ใช่ระบบพัง เส้นโค้ง B จึงอยู่ได้ ไม่ต้องลด

### หมายเหตุข้อ 4 — ผ่านโดยการตัดสินใจ ไม่ใช่โดยการวัด

owner ติดผ่านข้อนี้เองโดยยังไม่เคยเล่นถึงชั้น 10 **ไม่มีใครวัดเฟรมเรตตอนมอน 30 ตัวไล่พร้อมกัน** และ automated test วัดแทนไม่ได้

บันทึกไว้ให้ตรง เผื่อวันหน้าเจออาการกระตุกในชั้นลึก จะได้รู้ว่าจุดนี้ไม่เคยถูกวัด ไม่ใช่เคยวัดแล้วผ่าน

### ยังค้าง

`clear_reward_gold` ยังเท่าเดิม (100 +50/ชั้น) ทั้งที่ชั้นลึกยาวขึ้นเกือบเท่าตัว

---

## P3 · ของดรอปในดัน — 8 ใน 10 ชั้นไม่ดรอปอะไรเลย (2026-11-29)

### ผมเคยรายงานผิด

เคยบอกว่า "ตารางดรอปครอบแค่ชั้น 1-3" **ความจริงแย่กว่านั้น**

ตารางคีย์ด้วย **ชั้น + ชนิดมอนสเตอร์** และ `DungeonSystem:497` แมตช์ทั้งคู่เป๊ะ ๆ **ไม่มี fallback** แต่ไม่เคยมีใครเช็กว่าคีย์ตรงกับมอนที่สปอว์นจริงไหม

| ชั้น | มอนที่สปอว์น | มีแถวดรอป |
|------|--------------|-----------|
| 1 | MS001 | ✅ |
| 2 | MS002, MS001 | MS002 เท่านั้น — **สไลม์ดรอปอะไรไม่ได้** |
| 3-10 | ทุกชนิด | ❌ **ไม่มีสักแถว** |

**10 จาก 17 แถวยิงไม่ออกตลอดกาล** เพราะอ้างมอนที่ไม่เคยเกิดในชั้นนั้น — แถวชั้น 3 ทั้งหมดอ้าง MS005/MS006/MS007 แต่ชั้น 3 เกิด MS003/MS002

อาการคือ **เงียบสนิท** ไม่มี error ไม่มี warning มีแต่ดันที่ไม่จ่าย

### ทำอะไร

เติมตารางครบ 10 ชั้นตาม **§4.2 ของ `SYSTEM_Dungeon.md` เอง** (Rare Item Unlock ตาม Floor) ผูกกับมอนที่สปอว์นจริงจาก `DungeonFloors.csv`

**3 แถวที่ทำงานอยู่แล้วเก็บไว้เหมือนเดิมทุกตัวอักษร** (ชั้น 1 MS001 · ชั้น 2 MS002 ×2) เพิ่มใหม่ 50 แถว ลบแถวตาย 14 แถว เหลือ 53 แถว

| ชั้น | มอน | EV/ฆ่า | มูลค่าต่อเคลียร์ชั้น | เทียบชั้น 1 |
|------|-----|--------|---------------------|-------------|
| 1 | 12 | 4.8 | 58 | 1.0x |
| 2 | 14 | 9.7 | 136 | 2.4x |
| 3 | 16 | 16.7 | 267 | 4.6x |
| 4 | 18 | 27.8 | 500 | 8.7x |
| 5 | 20 | 37.2 | 744 | 12.9x |
| 6 | 22 | 48.4 | 1,064 | 18.5x |
| 7 | 24 | 59.4 | 1,425 | 24.7x |
| 8 | 26 | 71.5 | 1,858 | 32.3x |
| 9 | 28 | 97.2 | 2,721 | 47.2x |
| 10 | 30 | 107.8 | **3,234** | 49.4x |

รอบแรกชั้น 7-8 **ตกต่ำกว่าชั้น 6** และชั้น 10 ต่ำกว่าชั้น 9 เพราะของที่ §4.2 ปลดล็อกที่ชั้น 7-8 (BrassGear 60, SilverOre 45) **ถูกกว่า Crystal 120 ที่ปลดที่ชั้น 6** ปรับเรตและจำนวนจนขึ้นเป็นขั้นทุกชั้น

### เทสที่เพิ่ม — ตัวที่ควรมีตั้งแต่แรก

`DungeonItemDropTableCoverageTests` 4 ตัว:

| เทส | กัน |
|-----|-----|
| `EveryMonsterThatSpawns_CanDropSomething` | มอนที่เกิดแล้วฆ่าได้ไม่มีของ |
| `NoRowNamesAMonsterThatNeverAppearsOnThatFloor` | แถวตายแบบที่เพิ่งเจอ |
| `AmountsAndRatesAreUsable` | เรต 0 หรือเกิน 1 จำนวนกลับหัว |
| `ClearingADeeperFloorIsAlwaysWorthMoreThanTheOneAbove` | ชั้น 9 กลายเป็นที่ฟาร์มดีที่สุด ชั้น 10 ไม่มีเหตุผลให้เข้า |

### test conflict — owner เลือก A

ลบแถวตายแล้ว `BossHeartUnifiedIdV9Tests.DungeonFloor3_DropsHeartT1_NotLegacyId` แดง เพราะ assert ว่าตารางมี `,HEART_T1,`

แถวนั้นคือ `3,HEART_T1,1,1,0.20,MS007` — **ยิงไม่ออกมาตั้งแต่ต้น** และหัวใจบอสไม่เคยมาจากตารางนี้อยู่แล้ว มาจาก `BossHeartDropTable.csv` ผ่าน `TryRollBossHeartDropFromDungeon()` ตอนเคลียร์ชั้น ซึ่งเป็นระบบที่ owner เทสผ่านแล้ว

เจตนาจริงของเทส (ดูจากชื่อ `_NotLegacyId`) คือกัน id เก่า `BossHeart` ไม่ใช่กฎเรื่องชั้น **แต่ชี้ผิดไฟล์**

**owner เลือก A: ให้เทสอ่าน `BossHeartDropTable.csv` แทน assert เดิมทุกตัวอักษร** ไม่ได้ลดความเข้มของเทส — ย้ายไปเฝ้าไฟล์ที่คุมหัวใจจริง

> ชื่อเมธอดยังขึ้นต้นว่า `DungeonFloor3_` ซึ่งตอนนี้อ่านแล้วชวนเข้าใจผิด **ไม่ได้เปลี่ยนชื่อเพราะ owner อนุมัติแค่ "เปลี่ยนไฟล์ที่อ่าน"** ถ้าอยากให้เปลี่ยนชื่อ บอกได้

### พบแล้วไม่ได้ทำ

`SYSTEM_Dungeon.md §4.1` ระบุ **Drop Rate Bonus ตามช่วงชั้น** (+0% / +5% / +10% / +15%) และ **Drop Value Multiplier** (×1.0 ถึง ×2.0) — `GetCombinedDropRateScale()` คืนค่าเฉพาะ day/night **ยังไม่มีส่วนของชั้นเลย** ตารางนี้ชดเชยด้วยเรตและจำนวนรายชั้นแทน ถ้าจะทำ §4.1 จริงต้องคิดใหม่ทั้งคู่ไม่ให้คูณซ้อนกัน

### Gate

EditMode **1520/1520** ✅ (เพิ่ม 4 เทส) · ไฟล์ล็อก/stabilized ที่แตะ **0**

### ต้องเทสในเกม

1. ชั้น 3-10 **ต้องมีของดรอป** (เดิมไม่มีเลย)
2. ชั้น 2 ฆ่าสไลม์ต้องได้ของ (เดิมได้เฉพาะก็อบลิน)
3. ของที่ดรอปต้อง**เข้ากระเป๋าที่เปิดดูได้** และตรงกับชั้น — ชั้นลึกต้องเห็น SilverOre / Crystal / BrassGear
4. ชั้น 9-10 ต้องเจอ MagicFruit บ้าง
5. **หัวใจบอสยังดรอปตอนเคลียร์ชั้นเหมือนเดิม** (ไม่ควรเปลี่ยน แต่ควรเช็กว่าไม่พัง)

---

## P3-B · ป้ายชื่อมอนสเตอร์บนหัว — เครื่องมือเทส (2026-11-29)

owner ขอป้ายชื่อบนหัวมอน "จะได้เทสทีเดียวเลย" — เทสของดรอป P3 ต้องรู้ว่าฆ่าตัวไหนถึงได้ของอะไร

### ไม่ได้สร้างระบบ UI ใหม่เลย

ของที่ต้องใช้มีครบอยู่แล้ว **ไม่ต้องแตะไฟล์ระบบเดิมสักไฟล์**

| มีอยู่แล้ว | ใช้ยังไง |
|-----------|---------|
| `HPBarUI` สร้าง `NameLabel` เหนือหลอดเลือดอยู่แล้ว | บอสบุกเมืองใช้มาตลอด (`RaidBossEnemy:76`) |
| `HPBarUI.SetLabel()` เป็น public | เรียกได้เลย |
| `SimpleEnemy` สร้าง `HPBarUI` ใน `Awake()` | ป้ายพร้อมใช้ตั้งแต่มอนเกิด |
| `SimpleEnemy.MonsterTypeId` | รู้ว่าเป็นมอนอะไร |
| `Fixed_Monster_Types.csv` | มีชื่อ MS001-MS007 อยู่แล้ว |

ที่ขาดคือ**ข้อความ** ซึ่งมอนธรรมดาถูกปล่อยว่างไว้ งานนี้คือเติมข้อความลงช่องที่มีอยู่

### ป้ายแสดงชื่อ **และ id**

`Slime · MS001`

เพราะ id คือคีย์ที่ตารางดรอป ตารางสปอว์น และเอกสารออกแบบใช้ร่วมกัน — **อ่านชื่อรู้ว่าฆ่าอะไร อ่าน id รู้ว่าแถวไหนควรจ่าย** ซึ่งคือสิ่งที่ต้องใช้เทส P3 พอดี

ชื่ออ่านจาก `Fixed_Monster_Types.csv` **ไม่ก๊อปมาไว้ในโค้ด** เพราะข้อมูลสองก๊อปแยกกันคือสาเหตุที่ชั้น 3-10 ไม่ดรอปอะไรเลยใน P3

### ไฟล์ใหม่ 2 ไฟล์

| ไฟล์ | หน้าที่ |
|------|---------|
| `MonsterNameplateRules.cs` | pure static — อ่าน CSV, ประกอบข้อความ, เทสได้ |
| `MonsterNameplateHost.cs` | self-installing host — ติดป้ายตอนมอนเกิด + กวาดซ้ำตอนโหลดซีน |

ติดป้ายสองทางเพราะทางเดียวไม่พอ: `OnMonsterSpawned` จับมอนที่เพิ่งเกิด และการกวาดต่อซีนจับมอนที่อยู่ก่อนแล้ว **และ hook ต้อง retry 90 เฟรม** เพราะ spawner ถูกสร้างระหว่าง setup ซีน ไม่ใช่ก่อน — contention แบบเดียวกับที่เคยทำให้หัวใจบอสและการเกิดใหม่หลังตายพังมาแล้ว

`MonsterNameplateHost.Enabled = false` ปิดป้ายได้โดยไม่ต้องลบระบบ

### Gate

EditMode **1526/1526** ✅ (เพิ่ม 6 เทส) · PlayMode ✅ · ไฟล์ล็อก/stabilized ที่แตะ **0** · **ไม่แก้ไฟล์เดิมเลยสักไฟล์**

เทสคลุม: ชื่อมาจาก CSV จริง · **ทุกมอนที่สปอว์นได้ต้องมีชื่อ** · รูปแบบป้าย · id ที่ไม่มีชื่อแสดง id เดี่ยว · CSV พังต้องเสียแค่ป้ายไม่ใช่ทั้งเกม

### ต้องเทสในเกม

1. ลงดัน **เห็นชื่อบนหัวมอนทุกตัว** เช่น `Slime · MS001`
2. ชั้นลึกต้องเห็นชื่อตรงกับชั้น — ชั้น 9 ต้องเจอ `Phantom · MS007`
3. ป้าย**ไม่บังหลอดเลือด** และไม่ค้างหลังมอนตาย
4. **บอสบุกเมืองยังแสดงชื่อบอสเหมือนเดิม** (ไม่ควรเปลี่ยน แต่ใช้ป้ายตัวเดียวกัน ต้องเช็ก)

---

## P3 / P3-B · ผลเทสในเกมรอบแรก (2026-11-29)

### ผ่านแล้ว

| ข้อ | หลักฐานจากรูปเทส |
|-----|-------------------|
| ป้ายชื่อบนหัวมอน | `Slime · MS001` ครบทุกตัวในชั้น 1 |
| ป้ายไม่บังหลอดเลือด | อยู่เหนือหลอด จัดกึ่งกลางตรงทุกตัว |
| บอสบุกเมืองยังเป็น `BOSS` | ป้ายตัวเดียวกันแต่ไม่ทับกัน — `MonsterNameplateHost` แตะเฉพาะ `SimpleEnemy` |
| **หัวใจบอสยังดรอป** | log `[Dungeon] Boss heart roll: boss=BOSS_T1 floor=1 heart=True` |
| อาหารกินในดันได้ (ปิดจาก P2) | Grilled Fish HP+30 · `Food eaten — buff active` |

ข้อที่เสี่ยงที่สุดคือหัวใจบอส เพราะ P3 ลบแถว `3,HEART_T1,...,MS007` ออก **ยืนยันแล้วว่าไม่พัง** — หัวใจมาจาก `BossHeartDropTable.csv` ตอนเคลียร์ชั้น ตามที่วิเคราะห์ไว้

### ยังไม่ได้เทส — และเป็นแก่นของ P3

ของที่สไลม์ดรอปในรูปคือ **ชั้น 1** ซึ่งเป็น 1 ใน 3 แถวที่**ทำงานอยู่แล้วก่อนแก้** และถูกเก็บไว้เหมือนเดิมทุกตัวอักษร

**สิ่งที่ P3 แก้คือชั้น 2-10 ซึ่งยังไม่มีใครเห็น** บันทึกไว้ให้ชัดเพื่อไม่ให้ติดผ่านทั้งก้อนแล้วมารู้ทีหลังว่าชั้นลึกยังเงียบ

| ไปถึง | ถ้าแก้ติดจะเห็น |
|-------|------------------|
| ชั้น 2 | สไลม์ดรอป **Wood Log x2** ได้ — ชั้น 1 ดรอปได้แค่ x1 ตลอด (แถวเดิม 1-1 แถวใหม่ 1-2) |
| **ชั้น 3** | เดิม**ไม่ดรอปอะไรเลยสักชิ้น** — มีของตกคือแก้ติด |
| ชั้น 6-10 | SilverOre · Crystal · BrassGear · MagicFruit |

**ชั้น 3 คือข้อพิสูจน์** ไม่ต้องถึงชั้น 10

### อุปสรรคของการเทสชั้นลึก

ตรวจแล้ว **ไม่มีปุ่มลัดข้ามชั้นในโปรเจกต์เลย** (`Assets/Scripts/Tools/*` มีแต่ทอง/เลเวล/ของ/นาฬิกา) จะเห็นของชั้น 9-10 ต้องไต่จริง 9 ชั้น ซึ่งรอบที่แล้วตายตั้งแต่ชั้น 2

เสนอทำปุ่มลัดข้ามชั้นเป็นไฟล์ใหม่ (ไม่แตะของเดิม) **owner ยังไม่ได้สั่ง จึงยังไม่ทำ**

---

## TOOL-1 · ปุ่มลัดข้ามชั้นดัน — **เครื่องมือชั่วคราว ต้องลบหลังเทสเสร็จ** (2026-11-29)

> ⚠️ **owner สั่งไว้ว่า "ถ้าเทสผ่านแล้ว ต้องเอาออก"** — ลบไฟล์ 2 ไฟล์นี้แล้วจบ ไม่มีอะไรอ้างถึง
> `Assets/Scripts/Tools/EditorPlayDungeonFloorSkipHotkey.cs`
> `Assets/Tests/Editor/EditorPlayDungeonFloorSkipHotkeyTests.cs`

### ทำไมต้องมี

P2 ใส่มอน 30 ตัวที่ชั้น 10 · P3 ให้ชั้น 2-10 มีแถวดรอปครั้งแรก — **ทั้งคู่ดูไม่ได้เลยถ้าไปชั้นลึกไม่ถึง** และรอบเทสที่ผ่านมาตายตั้งแต่ชั้น 2

### ปุ่ม (กด Shift ค้าง ในซีน Dungeon เท่านั้น)

| ปุ่ม | ผล |
|------|-----|
| `Shift + .` | ลงลึก 1 ชั้น |
| `Shift + ,` | ขึ้น 1 ชั้น |
| `Shift + /` | ไปชั้น 10 ทันที |

### ไม่วาร์ปเอง — เดินบันไดจริงทีละชั้น

เรียก `DungeonFloorAscendAuthority.TryAscendViaStairs()` ซ้ำทีละชั้น ซึ่งเป็น**เส้นทางเดียวกับบันไดจริง** ได้ครบทั้ง spawn plan · เก็บกวาด pickup · วางตำแหน่งผู้เล่น

**ถ้าเซ็ตเลขชั้นตรง ๆ จะได้เห็นชั้นที่ผู้เล่นจริงไปไม่ถึง ซึ่งแย่กว่าไม่เทสเลย**

### ความปลอดภัยของการลืมลบ

| | |
|---|---|
| ครอบด้วย `#if UNITY_EDITOR` ทั้งไฟล์ | **หลุดไป build ของผู้เล่นไม่ได้** แม้ลืมลบ |
| host ตัวเอง ไม่มีใครเรียก | ลบไฟล์แล้วหายหมด ไม่มี reference ค้าง |
| ไม่ใช้ shared static ของใคร | ไม่กระทบระบบ hotkey เดิม |

เขียน edge detection เองในไฟล์แทนการใช้ `EditorPlayShiftHotkeyRules` เพราะ state ที่ class นั้นแชร์ถูก commit โดย `EditorPlayShiftGrantHotkeyBridge` ซึ่ง **return ทันทีในซีน Dungeon** (บรรทัด 31) → ใน dungeon state ไม่เคยถูก commit ปุ่มที่กดค้างจะอ่านว่า "เพิ่งกด" ทุกเฟรม **ข้ามชั้นรัวทันที**

### Gate

EditMode **1529/1529** ✅ (เพิ่ม 3 เทส) · PlayMode ✅ · **ไม่แตะไฟล์เดิมเลยสักไฟล์**

เทสคลุมเฉพาะส่วนที่พลาดแบบเงียบ ๆ ได้ (ขอชั้นที่ไม่มีผัง) ส่วนปุ่มกับการเดินบันไดต้องดูในเกม

### ใช้เทสอะไรบ้าง

1. **P3 ชั้น 3** — เดิมไม่ดรอปอะไรเลย ถ้ามีของตกคือแก้ติด
2. **P3 ชั้น 6-10** — SilverOre · Crystal · BrassGear · MagicFruit
3. **P2 ชั้น 10** — มอน 30 ตัว + **เฟรมเรต** ซึ่ง owner ติดผ่านไปแล้วโดยยังไม่เคยวัด

---

## P3 · ปิดงาน — ชั้น 3 ดรอปของแล้ว (owner ยืนยัน 2026-11-29)

**ชั้น 3 เดิมไม่ดรอปอะไรเลยสักชิ้น** — owner เทสแล้วมีของตก นี่คือข้อพิสูจน์ที่ตั้งไว้ว่าจะชี้ขาด P3

| ข้อ | ผล |
|-----|-----|
| ชั้น 1 ดรอป (แถวเดิม) | ✅ |
| **ชั้น 3 ดรอป** | ✅ **ข้อพิสูจน์ของ P3** |
| หัวใจบอสยังดรอปตอนเคลียร์ชั้น | ✅ |
| ป้ายชื่อมอน · บอสเมืองยังเป็น BOSS | ✅ |
| ชั้น 6-10 เห็นของจริง (SilverOre/Crystal/BrassGear/MagicFruit) | ⬜ ยังไม่ได้ดู |

### ทำไมชั้น 3 พอที่จะปิดงานได้

ทุกชั้นผ่าน lookup เดียวกัน (`DungeonSystem:497` แมตช์ floor + monsterTypeId) **พอชั้น 3 ยิงออก แปลว่ากลไกทำงาน** และเทส `EveryMonsterThatSpawns_CanDropSomething` พิสูจน์แล้วว่าทุกคู่ floor/type มีแถวครบทั้ง 10 ชั้น

ที่เหลือของชั้นลึกจึงเป็น**เรื่องความรู้สึกว่าของเหมาะไหม ไม่ใช่เรื่องว่ามันทำงานไหม** — ดูเมื่อไหร่ก็ได้

### ยังค้าง

- ชั้น 6-10 ยังไม่เคยเห็นของจริง (ใช้ TOOL-1 ดูได้)
- **เฟรมเรตชั้น 10** — owner ติดผ่านไปแล้วโดยยังไม่เคยวัด
- `clear_reward_gold` ยังเท่าเดิมทั้งที่ชั้นลึกยาวขึ้นเกือบเท่าตัว
- **TOOL-1 ยังไม่ได้ลบ — owner เลือกเก็บไว้จนดูชั้นลึกเสร็จก่อน (2026-11-29)** ยังเป็นของชั่วคราวเหมือนเดิม ลบ 2 ไฟล์แล้วจบ · `#if UNITY_EDITOR` ครอบไว้ จึงหลุดไป build ผู้เล่นไม่ได้ระหว่างนี้

---

## TAG-1 · tag `Hazard` ไม่ได้ลงทะเบียน — error 108 ตัวที่ชั้น 10 (2026-11-29)

### เจอได้เพราะปุ่มลัด

owner กด `Shift + /` ไปชั้น 10 แล้ว console แดง **108 ตัว** `Tag: Hazard is not defined`

**ไม่ใช่ของใหม่จาก P2/P3** เป็นของเดิมที่ซ่อนอยู่ เพราะไม่เคยมีใครไปถึงชั้นที่มีช่องอันตราย (`~`) — TOOL-1 เพิ่งทำให้มองเห็น

### ต้นเหตุ — ลงทะเบียน tag ไว้ 3 ใน 4 ตัว

`DungeonFloorLayoutBootstrap` เขียน tag 4 แบบ:

| tag | ใน Project Settings |
|-----|---------------------|
| `SpawnZone` | ✅ |
| `PlayerStart` | ✅ |
| `BossSpawn` | ✅ |
| **`Hazard`** | ❌ **ขาด** |

ระบบเดียวกันลงทะเบียนไว้ครบ 3 ตัว ขาดตัวที่ 4 — เป็นการลืม ไม่ใช่การตั้งใจ

### ทำไม try/catch ที่มีอยู่ไม่ช่วย

`DungeonFloorLayoutPhysics.cs:36-43` ดักไว้แล้ว:

```csharp
try { go.tag = tagName; }
catch (UnityException) { /* Tag not registered — keep Untagged. */ }
```

แต่ **Unity log error ออกมาเฉย ๆ ไม่ได้ throw** — stack ในรูปคือ `UnityEngine.GameObject:set_tag (string)` ไม่ใช่ exception `catch` จึงไม่เคยทำงาน

### ผลกระทบจริง — console รกอย่างเดียว ไม่ได้พังเกม

ตรวจแล้ว **ไม่มีโค้ดที่ไหนอ่าน `HazardTag` เลย มีแต่เขียน** และความเสียหายของกับดักมาจาก trigger ของ `DungeonFloorHazardTile` ไม่ได้มาจาก tag

**กับดักในดันยังทำงานปกติมาตลอด** ไม่มีอะไรเสียหายย้อนหลัง

### ทำอะไร

เพิ่ม `Hazard` เข้า `ProjectSettings/TagManager.asset` **บรรทัดเดียว ไม่แตะโค้ดเลยสักบรรทัด**

แก้ที่ต้นเหตุ (tag หาย) ไม่ใช่ที่อาการ (error รก) — ถ้าไปแก้ `TrySetTag` ให้เงียบ จะได้ console สะอาดแต่ tag ยังไม่มีอยู่ดี

### เทสใหม่ — ตัวที่ควรมีตั้งแต่แรก

`RequiredTagsAreRegisteredTests` — ทุก tag ที่โค้ดเขียนต้องมีใน Project Settings โดยอ้างจาก **const ในโค้ดจริง** ไม่ใช่พิมพ์ซ้ำ

### พบแล้วไม่ได้แก้

- `SceneSetupTool.cs:74` เขียน tag `Interactable` ซึ่ง**ไม่มีใน TagManager เหมือนกัน** แต่เป็น editor tool ไม่ใช่ runtime ที่ owner เจอ จึงไม่แตะ และไม่ใส่ในเทส
- `TrySetTag` ทั้งสองตัว (`DungeonFloorLayoutPhysics`, `WorldMovementTagApplyRules`) ยัง catch ไม่ได้ผลเหมือนเดิม — ถ้าวันหน้ามี tag หายอีกจะรัวอีก **ไม่แก้เพราะไม่ใช่จุดที่เป็นปัญหาวันนี้** และเทสตัวใหม่จะจับได้ก่อน

### Gate

EditMode **1530/1530** ✅ (เพิ่ม 1 เทส) · PlayMode ✅ · แตะโค้ด **0 บรรทัด**

### ผลเทสในเกม — ผ่าน (owner ยืนยัน 2026-11-29)

| ข้อ | ผล |
|-----|-----|
| ไม่มี `Tag: Hazard is not defined` แล้ว | ✅ console เหลือ **error 0** (เดิม 108) |
| ยืนช่องอันตรายเลือดยังลด | ✅ ตรงกับที่วิเคราะห์ว่า tag ไม่เกี่ยวกับความเสียหาย |

พร้อมกันนี้ชั้น 10 ยืนยันเพิ่ม: `Monster loot: Silver Ore x1` · `Coal x3` · ป้ายชื่อครบ `Slime · MS001` `Phantom · MS007` `Wolf · MS003` `Orc · MS005` `Elemental · MS006` · `Floor 1 → 10` ทำงานถูก

### แผง `[E] Enter` — ปกติ ไม่ใช่บั๊ก (owner ยืนยัน)

ผมเห็นแผง `[E] Enter` กลางจอในซีน Dungeon แล้วเดาว่าเป็นป้ายของ `DungeonGate` ที่หลงซีนมา **เดาผิด**

owner ยืนยันว่าเป็น **popup บอกผู้เล่นให้กด E เก็บของ** ขึ้นปกติ ซึ่งตรงกับ log ในรูปเองอยู่แล้ว (`[UI Prompt] Press E to collect ...`) — ผมดูแต่ตัวแผง ไม่ได้เทียบกับ log ที่อยู่ข้าง ๆ

บันทึกไว้เพราะถ้าไม่เขียน คนอ่านทีหลังจะเจอแต่ข้อสงสัยที่ค้างอยู่

---

## TOOL-1 · ลบแล้วตามที่ owner สั่ง (2026-11-29)

ปุ่มลัดข้ามชั้นดันทำหน้าที่เสร็จแล้ว — ทำให้เทสได้ 3 อย่างที่ก่อนหน้านี้ไม่มีทางดูเลย:

| ใช้ยืนยันอะไร | ผล |
|----------------|-----|
| P3 ของดรอปชั้นลึก | `Silver Ore x1` · `Coal x3` ที่ชั้น 10 |
| P3-B ป้ายชื่อมอนชั้นลึก | `Phantom · MS007` · `Wolf · MS003` · `Orc · MS005` · `Elemental · MS006` |
| **TAG-1** | **ทำให้เจอ error 108 ตัวที่ซ่อนมานาน** ซึ่งไม่มีใครเคยเห็นเพราะไปไม่ถึงชั้นที่มีช่องอันตราย |

ลบแล้วทั้ง 2 ไฟล์ (+ .meta) ไม่มี reference ค้างในโค้ดหรือเอกสาร:

```
Assets/Scripts/Tools/EditorPlayDungeonFloorSkipHotkey.cs
Assets/Tests/Editor/EditorPlayDungeonFloorSkipHotkeyTests.cs
```

**EditMode 1527/1527** (ลดจาก 1530 เพราะเทสของ TOOL-1 หายไป 3 ตัว) · PlayMode 50/50

---

## CORE-1 · ย้ายรายได้ไปที่ของที่แบกกลับ + บทลงโทษเมื่อรันล้มเหลว (2026-11-29)

ยกมาจาก branch `backup/core-loop-rebalance-2026-11-28` ตามที่ owner สั่ง — **แต่ยกได้ไม่ครบตามที่สั่ง และต้องรายงานว่าทำไม**

### สั่งมา 4 commit ผลจริงไม่เหมือนกันสักตัว

| commit | ผล |
|--------|-----|
| `313ba70` stamina 5 → 1 | ❌ **ข้าม — main มีแล้วและดีกว่า** `PlayerAttackStaminaRules` เป็น const ในโค้ด (ไม่ต้องแก้ซีน 20 ไฟล์) และคิด 0 เมื่อโจมตีพลาด · cherry-pick แล้วชนจริงจึง abort |
| `dcb1300` เสียครึ่งของที่แบกเมื่อรันล้มเหลว | ✅ cherry-pick สะอาด |
| `1dbde07` เทสของข้อบน | ✅ cherry-pick สะอาด |
| `f6e22eb` ย้ายรายได้ | ⚠️ ยกได้เฉพาะส่วน — ขน CSV 20 ชั้น และ ItemDB ที่**ลบ `HEART_T1/T2/T3`** มาด้วย |

### ของที่ยกมาจริงจาก `f6e22eb`

| ส่วน | |
|------|---|
| `clear_reward_gold` ลดสิบเท่า | ✅ **ชั้น 1 = 10 · ชั้น 10 = 55** (เดิม 100/550) แก้ทั้ง `GetClearRewardGold()` และ CSV พร้อมกันเพราะเทสผูกไว้ |
| `PriceVolatility.csv` 4 → 19 แถว | ✅ แก้ `Bone` → `MT009` ให้ตรง main (แถวเดิมมี `Turnip` ซึ่งไม่มีไอเทมนี้อยู่จริง) |
| `CommerceZoneUniversalSellRules.cs` | ✅ **แต่ไม่ได้ใช้เพื่อการขาย** ดูหัวข้อถัดไป |
| CSV ดัน 2 ไฟล์ · `ItemDB.json` · `DungeonFloorMonsterLayoutRules` | ❌ ไม่เอา — จะล้าง P2-B/P3 และทำให้หัวใจบอสพัง |

### ผมเข้าใจผิดเรื่องการขาย owner เป็นคนจับได้

ผมเชื่อ commit message ของ branch ว่า "แร่/วัสดุขายไม่ได้สักร้าน" แล้วยก hook เข้า `NpcShopSellActions` **ซึ่งไม่มีผลอะไรเลย**

owner เทสแล้วพบว่าขายได้ทุกร้านอยู่แล้ว ตามโค้ดจึงเจอว่า `NpcShopHeroBagSellBridge.CollectSellRows()` คือตัวสร้างรายการขายจริง **กรองด้วยราคาอย่างเดียว ไม่ดูชนิดร้าน** ส่วน `NpcShopSellActions.IsSellEligible` / `MatchesMerchantCatalog` **ไม่มีใครเรียกทั้งคู่**

**คืนค่า `NpcShopSellActions.cs` แล้ว** — คำอธิบายของ branch จริงกับโค้ดของ branch เอง ไม่จริงกับ main ผมควรอ่านโค้ด main ก่อนเชื่อ

`CommerceZoneUniversalSellRules` ยังอยู่เพราะ `DungeonHaulPenaltyRules` ใช้ตัดสินว่าหมวดไหนหายตอนตาย

### ผลเทสในเกม — ผ่านทั้งสองข้อ (owner ยืนยัน)

| ข้อ | หลักฐาน |
|-----|---------|
| ตายในดัน → ของที่แบกหายครึ่ง | ✅ log `You went down — you dropped 13 item(s) from your haul.` |
| ไม่กลับทันเที่ยงคืน → หายครึ่ง | ✅ |
| ขายได้ทุกร้านรวมเมล็ด/อาวุธ/ปศุสัตว์ | ✅ (ถูกมาก่อนแล้ว ไม่ใช่ผลจากงานนี้) |

หายเฉพาะแร่/วัสดุ/ของธรรมชาติ · เครื่องมือ อาหาร อุปกรณ์ที่เตรียมไปเอง**ไม่หาย** — ลงโทษความโลภ ไม่ลงโทษการเตรียมตัว

### Gate

EditMode **1541/1541** ✅ · PlayMode **50/50** ✅ · ไฟล์ล็อก/stabilized ที่แตะ **0**

### หมายเหตุ

`DungeonHaulPenaltyBridge` อ่าน `HeroInventorySystem` ตรง ๆ ไม่ผ่าน `InventoryGateway` — **ถูกคลังอยู่แล้ว** (ของที่แบกอยู่กระเป๋าฮีโร่) แต่เป็น 1 ใน caller ที่ยังไม่ได้ย้ายตาม INV-5

---

## RPT-1 · "Items collected" หมายถึงของที่เก็บเอง (2026-11-29)

### ผมเสนองานนี้ด้วยคำวินิจฉัยที่ผิด

ผมบอกว่า `SleepPanel:462` ใช้ `Mathf.Max` ซึ่ง "ผิด ควรเป็นผลรวม"

**ไม่จริง** — 7 แหล่งนั้นนับทับกันเอง ยอดกระเป๋าฮีโร่มีทั้งของในดัน ของในโลก และเห็ดอยู่ในตัวแล้ว **ถ้าทำเป็นผลรวมตามที่ผมเสนอ ตัวเลขจะพองขึ้น 3-4 เท่า** `Max` คือการป้องกันเรื่องนี้ ไม่ใช่ความผิดพลาด

สิ่งที่ `Max` เสียจริงคืออีกทาง — **รายงานแค่แหล่งเดียวแล้วทิ้งที่เหลือ** ของขวัญคู่สมรสที่เข้าคลังหลักหายไปหลังยอดของในดัน และของที่**ซื้อ**ถูกนับเป็น "เก็บได้" เพราะทำให้กระเป๋าขยับ

### owner ตัดสินความหมาย

**"Items collected" = ของที่ผู้เล่นเก็บเอง (ดัน/โลก/ชายหาด) เท่านั้น**

เหตุผล: ของขวัญคู่สมรส · หัวใจบอส · ผลผลิตฟาร์ม **มีบรรทัดของตัวเองอยู่แล้วบนจอเดียวกัน** รวมเข้ามาก็เท่ากับรายงานซ้ำ

### ทำอะไร

| ไฟล์ | แก้ |
|------|-----|
| `UI/DailySummaryPanel.cs` | เอาเลขจาก `DailyItemPickupTracker` ตัวเดียว เลิกใช้ค่าที่ caller ส่งมา |
| `UI/SleepPanel.cs` | ลบตัวประมาณ 7 แหล่ง + snapshot ต้นวัน 2 ตัวที่ป้อนมัน |
| `Core/SleepSequence.cs` | ลบตัวประมาณแบบเดียวกัน |

ตัวประมาณพวกนี้**มีไว้ป้อนค่านี้อย่างเดียว** ถ้าปล่อยไว้ก็จะคำนวณทุกคืนเพื่อค่าที่ไม่มีใครอ่าน — แบบเดียวกับ `MatchesMerchantCatalog` ที่เพิ่งเจอว่าเป็น dead code

รายงานรายเดือนดึงจากค่าเดียวกัน **สองอันจึงไม่มีทางไม่ตรงกัน**

### ผลเทสในเกม — ผ่านครบ (owner ยืนยัน)

| ข้อ | หลักฐาน |
|-----|---------|
| เก็บของ + ได้ของขวัญ → นับเฉพาะของที่เก็บ | วัน 9: **Items collected: 9** · `Spouse gift: Milk x1` แยกบรรทัด |
| ไม่ได้เก็บอะไร → 0 | วัน 10, 11: **0** ทั้งที่ได้ของขวัญทั้งสองวัน |
| ของที่ได้มาโดยไม่ได้เก็บ → ไม่นับ | วัน 11 กด `Shift+C` แจกของเข้ากระเป๋า รายงานยังขึ้น **0** |

**อาการ "Items collected: 1 ค้างทุกวัน" ที่ owner เจอตั้งแต่ต้นเซสชัน หายแล้ว** — รอบก่อนแก้ที่การแสดงชื่อของขวัญ แต่ยอดยังรวมอยู่ รอบนี้แยกขาด

### Gate

EditMode **1546/1546** ✅ (เพิ่ม 5 เทส) · PlayMode **50/50** ✅ · console **0 error** · ไฟล์ล็อก/stabilized ที่แตะ **0**

### พบแล้วไม่แตะ

`SleepPanel` มี `using FantasyMerchant.Environment;` ซ้ำสองบรรทัด (CS0105) — **มีมาก่อนงานนี้** ตรวจกับ commit ก่อนหน้าแล้ว ไม่เกี่ยวกัน

---

## NPC-1 · รัศมีชนของ NPC ร้านค้า มาจากขนาดตัวจริง (ทาง C · owner เลือก 2026-11-29)

### ต้นเหตุของอาการ "เดินทะลุ NPC ร้านค้า"

| | ค่า |
|---|-----|
| รัศมีชนเดิม | `0.35` → **เดินชนได้กว้าง 0.7** |
| ภาพที่เห็น | **กว้าง 2.2** |

**ตัวที่มองเห็นกว้างกว่าตัวที่ชนได้ 3 เท่า** — ทั้งสองค่า*ถูก*ตามที่ตั้งไว้ (0.35 ตรงแผน §19.2 เป๊ะ) **แต่ไม่มีใครผูกสองค่านี้เข้าหากัน**

### ค่าคงที่ตัวเดียวใช้ไม่ได้

NPC ที่ใช้ระบบ solid นี้มี **สองขนาดต่างกัน**

| ที่มา | ขนาดภาพ |
|------|---------|
| `ShopInteriorNpcSpawner` | 2.2 × 2.2 |
| `CityIndoorSceneBootstrap` | **2.5 × 2.0** |

ตั้ง 1.1 ให้พอดีตัวแรก → **ตัวที่สองจะล้นออกนอกตัวในแนวสูง**

### วิธีแก้ — วัดจากตัว NPC เอง

`ResolveShopNpcWorldRadius` = **ครึ่งของด้านที่แคบกว่า** และไม่ต่ำกว่า 0.35 เดิม

| NPC | ภาพ | รัศมีใหม่ |
|-----|-----|-----------|
| ร้านในห้อง | 2.2 × 2.2 | **1.1** (พอดีตัว) |
| CityIndoor | 2.5 × 2.0 | **1.0** (ไม่ล้นแนวสูง) |
| Kappa / ร้านแต่งงาน | 1.0 × 1.0 | **0.5** |
| ไม่มี renderer ให้วัด | — | 0.35 เดิม (ไม่เสีย collider ที่เคยมี) |

**ข้อดีที่ตามมา:** ตอนใส่ art จาก Asset Store รัศมีจะปรับตามขนาดจริงเอง ไม่ต้องมาไล่แก้ค่าคงที่อีก (สอดคล้องกับภาคผนวก A ของ `Asset_Import_SOP.md`)

### ห้องมีที่พอไหม

ห้องร้าน **11 × 7 unit** · NPC กินกว้าง 2.2 → เหลือทางเดินข้างละ **4.4 unit** ซึ่งเกินเกณฑ์แผน §19.1 (ทางเดิน ≥ 2.0) มาก

### แตะอะไร

| ไฟล์ | |
|------|---|
| `World/WorldMovementCoverageSolidRules.cs` | เปลี่ยนสูตร + เพิ่มเมธอดคำนวณรัศมีโลก |
| `World/WorldMovementCoverageSolidHost.cs` | วัด `SpriteRenderer.bounds` แล้วส่งเข้าไป |

`ResolveShopNpcLocalRadius` **มี caller เดียว** การเปลี่ยน signature จึงไม่กระทบใครอีก — ตรวจก่อนแก้แล้ว

### Gate

EditMode **1552/1552** ✅ (เพิ่ม 6 เทส) · PlayMode **50/50** ✅ · ไฟล์ล็อก/stabilized ที่แตะ **0**

### ผลเทสในเกม — ผ่านครบ 4 ข้อ (owner ยืนยัน)

| ข้อ | ผล |
|-----|-----|
| เดินชน NPC ร้านในห้องร้าน | ✅ |
| NPC ร้านใน CityIndoor | ✅ |
| ยังเดินผ่านประตูเข้า/ออกร้านได้ | ✅ |
| ยังกด E คุยกับ NPC ได้ | ✅ |

---

## APE-1 · อาแปะกู้เงินกด E ไม่ติด — **ของเดิม ไม่ใช่ผลจาก NPC-1** (2026-11-29)

owner เจอระหว่างเทส NPC-1 **ตรวจแล้วไม่เกี่ยวกัน** — `LoanSharkApeNpc` ไม่มีคอมโพเนนต์ `NpcShopMerchantNpc` ซึ่งเป็นสิ่งเดียวที่ `WorldMovementCoverageSolidHost.Rescan()` ไปแตะ

### อาการบอกตำแหน่งบั๊กได้เลย

**ป้ายขึ้นแล้ว** (`Press E or F to talk with Ape Loan Broker`) แปลว่า**อยู่ในระยะแล้ว** แต่กดไม่ติด → ปัญหาไม่ได้อยู่ที่ระยะ แต่อยู่ที่**ตัวรับปุ่ม**

### ต้นเหตุ — static ค้างข้ามรอบเล่น

`LoanSharkApeInteractFlowGateBridge` กันการกดซ้ำภายใน 0.4 วินาที โดยจำเวลาไว้ใน static

| | |
|---|---|
| โปรเจกต์นี้ **ปิด domain reload** | `EditorSettings: m_EnterPlayModeOptionsEnabled: 1` |
| → static **ไม่ถูกล้างตอนออกจาก Play Mode** | แต่ `Time.unscaledTime` **เริ่มนับใหม่จาก 0** |

รอบที่แล้วคุยกับอาแปะตอนวินาทีที่ 300 → static ค้างค่า 300
รอบใหม่เริ่มที่ 0 → `0 - 300 = -300` ซึ่ง `< 0.4` → **ถูกตีความว่าเป็นการกดซ้ำ ทุกครั้ง**

**จนกว่านาฬิการอบใหม่จะเดินเกิน 300 วินาที อาแปะจะกดไม่ติดเลย**

> เป็นคลาสบั๊กเดียวกับที่เจอซ้ำในเซสชันนี้ — หัวใจบอสตายข้ามซีน · ป้ายชื่อมอน · การเกิดใหม่หลังตาย ทั้งหมดมาจาก "ของที่ค้างอยู่เมื่อ domain reload ปิด"

### แก้ 2 จุด ในไฟล์เดียว

| | |
|---|---|
| เพิ่ม `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` ล้าง static | ตามสำนวนที่โปรเจกต์ใช้อยู่แล้วใน 4 ไฟล์ |
| `IsDuplicate` ถือว่า **เวลาเดินถอยหลัง = นาฬิกาเริ่มใหม่ ไม่ใช่การกดซ้ำ** | กันไว้แม้ static จะค้างด้วยเหตุอื่น |

`TryEnterInteract` **มี caller เดียว** (`LoanSharkApeInteractFlowBridge:15`) ตรวจก่อนแก้แล้ว

### เทสของผมเองผิดหนึ่งข้อ

เขียน `IsDuplicate(10.4f, 10.0f, 0.4f)` ควรได้ false แต่ได้ true — เพราะ `10.4f - 10.0f` ในทศนิยมได้ `0.3999996` **ผมไปเทสตรงขอบที่ความคลาดเคลื่อนทศนิยมเป็นตัวตัดสิน ซึ่งไม่ใช่ข้อกำหนดที่มีความหมาย** แก้เทสให้ห่างขอบแล้ว ไม่ได้แก้โค้ด

### Gate

EditMode **1557/1557** ✅ (เพิ่ม 5 เทส) · PlayMode **50/50** ✅ · แตะ **1 ไฟล์**

### ต้นเหตุจริง — เจอหลังเดาผิด 3 รอบ

สิ่งที่หาเจอไม่ใช่การเดาที่ดีขึ้น แต่คือ **การทำให้ทุกทางที่เคยเงียบพูดออกมา แล้วอ่านสิ่งที่มันพูด**

| รอบ | เดาว่า | ผล |
|-----|--------|-----|
| 1 | `static` ของประตูกันกดซ้ำค้างข้ามรอบเล่น | บั๊กจริง **แต่ไม่ใช่ตัวนี้** · เก็บไว้ |
| 2 | แผงหา Canvas ไม่เจอ → `Show()` เงียบ | บั๊กจริง (2 ใน 3 แผงไม่ log) **แต่ไม่ใช่ตัวนี้** · เก็บไว้ |
| 3 | ทางเงียบใน `HandleApeInteract` | ไม่ใช่ |

พอทุกทางพูดได้แล้ว log ก็ชี้เอง:

```
[LoanShark] Ape interact suppressed as a duplicate. now=23.43 last=23.23
```

`last` ถูกตั้งค่าได้**ก็ต่อเมื่อมีการเรียกที่ผ่านประตูไปแล้ว** → **การกดครั้งแรกวิ่งจนจบ** → ไม่ใช่เรื่องระยะ ไม่ใช่เรื่องปุ่ม และไม่ใช่ทางเงียบ

**เหลือความเป็นไปได้เดียว: แผงถูกสร้าง `SetActive(true)` ถูกเรียก แต่ไม่ปรากฏบนจอ**

### ต้นเหตุ: ยืม Canvas โดยไม่ตรวจว่ามันวาดอยู่จริงไหม

`LoanSharkApePanelUiHostBridge.FindOverlayCanvas()` เลือก Canvas ที่ `sortingOrder` สูงสุด **โดยไม่เช็ก `isActiveAndEnabled`**

**Canvas ที่ถูกปิด หรืออยู่ใต้ของที่ปิดอยู่ วาดอะไรไม่ได้ และทุกอย่างที่แปะใต้มันก็วาดไม่ได้ตาม** — `SetActive(true)` ที่ตัวแผงเอาชนะเรื่องนี้ไม่ได้

### แก้

| | |
|---|---|
| ยืม Canvas ได้เฉพาะตัวที่ `isActiveAndEnabled` | เช็กที่ขาดไป |
| ไม่มีตัวไหนผ่าน → **สร้าง Canvas ของตัวเอง** (`sortingOrder 5000`) | สำนวนเดียวกับ `EnsureEventSystem` ที่สร้าง EventSystem ให้ซีนที่ไม่มีอยู่แล้ว |

แผงกู้เงินเป็น modal **ไม่ควรขึ้นกับว่าซีนนั้นบังเอิญสร้างอะไรไว้บ้าง**

### ผลเทสในเกม — ผ่าน (owner ยืนยัน)

```
[LoanShark] Debt repay panel shown: 11000G.
```
ทอง 342 → **10,342** = กู้ 10,000 สำเร็จ · หนี้ 11,000 · แผงจ่ายหนี้ทำงานต่อถูกต้อง **ครบวงจร**

### Gate

EditMode **1557/1557** ✅ (เพิ่ม 5 เทส) · PlayMode **50/50** ✅ · แตะ 4 ไฟล์ · ไฟล์ล็อก/stabilized ที่แตะ **0**

### บทเรียนที่บันทึกไว้

**การล้มเหลวแบบเงียบทำให้หาสาเหตุไม่ได้** — 3 จุดในเส้นทางนี้ปฏิเสธงานโดยไม่บอกใคร ทำให้ "ถูกปฏิเสธ" กับ "ไม่เคยถูกเรียก" หน้าตาเหมือนกันเป๊ะ ตอนนี้ทุกจุดพูดแล้ว และนั่นคือสิ่งที่ทำให้แก้ได้

---

## PRICE-1 · ราคาพืช/สัตว์/ซอส ตามแผน §5.1 §5.2 §6.2 (2026-11-30)

### ระบบมีครบอยู่แล้ว — ขาดแค่ตัวเลข

```
ราคาขายจริง = base × ฤดูกาล × ดีมานด์ × global × hero × ช่องทางขาย
```

`MarketPriceRules` · `SeasonalPriceRules` · `PriceVolatilitySystem` · `MarketDemandState` **ทำงานครบ** ไม่ต้องสร้างอะไรใหม่ สิ่งที่ขาดคือ `base` ซึ่งแผนกำหนดไว้แล้วแต่**ไม่เคยถูกใส่ลงข้อมูลเลยสักตัว**

### ราคาอยู่ 2 ที่ แต่เกมอ่านที่เดียว

| ไฟล์ | เกมอ่าน |
|------|---------|
| `ItemDB.json` → `sellPrice` | ✅ **ของจริง** |
| `CropData.csv` → `sell_price`, `seed_buy_price` | ❌ `CropDefinition` ไม่มีฟิลด์ราคา |
| `CropData.csv` → `yield_count` | ✅ อ่านจริง |

หลักฐานว่าคอลัมน์ราคาใน CropData ตายแล้ว: **สองไฟล์ขัดกันอยู่ก่อนแล้ว** — เมล็ดหญ้า CropData เขียน 3 แต่ ItemDB เขียน 5 และผู้เล่นจ่าย 5

### ที่แก้

| กลุ่ม | จาก → เป็น |
|-------|-----------|
| **พืชโตช้า** §5.1 | Chili 12→**35** · BellPepper 20→**60** · Lettuce 25→**75** · Apple 35→**100** (**ผลผลิตคง 1 ลูก** ดูข้างล่าง) |
| **ผลผลิตสัตว์** §5.2 | Milk 30→**80** · Pork 40→**85** |
| **ซอส** §6.2 | TomatoSauce 100→**300** · ChiliSauce 100→**210** · AppleVinegar 150→**480** |

### ทำไมต้องแก้พร้อมกัน

| พืช | net/วัน เดิม | **ใหม่** |
|-----|-------------|---------|
| Chili | 10.3 | **33.3** |
| BellPepper | 8.2 | **28.3** |
| Lettuce | 7.0 | **23.7** |
| Apple | **3.1** | **11.2** |

พืชช้าเคยได้กำไรต่อวัน **ต่ำกว่าพืชเร็วเกือบ 10 เท่า** ไม่มีเหตุผลให้ปลูก และยังต่ำกว่าพืชเร็วหลังแก้ (RedBean 74) จึงไม่แซง

**ซอสต้องขยับพร้อมพืช** — ขึ้นราคา Chili เป็น 35 แล้วไม่แตะ ChiliSauce จะกลายเป็นวัตถุดิบ 175 ขายได้ 100 **ขาดทุนทันที** และ TomatoSauce เดิม**ขาดทุน 60% อยู่แล้ว** (วัตถุดิบ 250 ขาย 100)

### แอปเปิ้ลเก็บได้ลูกเดียว — owner แก้ความเข้าใจผิดของแผน

แผน §5.1 เขียนว่า `Apple: yield 1 → 2, sell 35 → 100` **เป็นคู่กัน** เพื่อให้ได้ 23.8/วัน ผมใส่ทั้งคู่ตามแผน

**owner ยืนยันว่าแอปเปิ้ลเก็บได้ทีละ 1 ลูกคือดีไซน์ที่ถูก** — เลข 2 ในแผนจึงตั้งอยู่บนสมมติฐานที่ไม่ตรงกับเกมจริง คืน `yield_count` กลับเป็น 1 แล้ว

ผลคือแอปเปิ้ลได้ **11.2/วัน** ไม่ใช่ 23.8 — **ต่ำกว่าเป้าของแผน (14-35) และ owner รับทราบและยอมรับ**

| พืช | กำไร/วัน |
|-----|---------|
| RedBean (เร็ว) | 74.0 |
| Chili | 33.3 |
| BellPepper | 28.3 |
| Lettuce | 23.7 |
| **Apple** | **11.2** — ต่ำสุดโดยตั้งใจ: รอ 8 วันเพื่อผลเดียว |

ยังดีขึ้นจากเดิม **3.6 เท่า** (3.1 → 11.2)


### เทสที่เพิ่ม

`CropAnimalSauceBalanceV9Tests` — ล็อกราคาทั้ง 9 ค่า + กฎที่ราคาเหล่านั้นมีไว้รับใช้

| เทส | กัน |
|-----|-----|
| `EverySauceClearsTheTradeRule` | **§6.1 อัตรา 1.15-1.50 เท่าของวัตถุดิบ** — ต่ำกว่านี้ขายดิบคุ้มกว่า สูงกว่านี้คราฟแซงทุกอย่าง |
| `SlowCropsStayBehindTheFastOnes` | พืชช้าแซงพืชเร็ว · และพืชช้ากลับไปต่ำจนไม่มีใครปลูกอีก |
| `AppleStaysTheLongHaulCrop` | แอปเปิ้ลกลับไปต่ำเหมือนเดิม (เคย 3.1) และต้องไม่แซงพืชอื่น — **เขียนตามดีไซน์ 1 ผล ไม่ใช่ตามเป้าแผนที่ตั้งบนสมมติฐาน 2 ผล** |

**เทสนี้คือสิ่งที่ทำให้การแก้ราคาครั้งหน้าไม่ทำให้ซอสขาดทุนเงียบ ๆ อีก**

### Gate

EditMode **1568/1568** ✅ (เพิ่ม 11 เทส) · PlayMode **50/50** ✅ · **ไม่แตะโค้ดเลยสักบรรทัด** · ไฟล์ล็อก/stabilized ที่แตะ **0**

### พบแล้วไม่แก้

`PriceVolatility.csv` **ไม่มี Chili · BellPepper · Catnip · Milk · Pork และซอสทุกตัว** — ของพวกนี้ไม่ได้รับตัวคูณผันผวนราคา รายงานไว้ ไม่ใช่จุดที่เป็นปัญหาวันนี้

### ต้องเทสในเกม

1. **ขาย Chili / BellPepper / Lettuce / Apple → ราคาต้องขึ้นตามตาราง** (Lettuce 25→75 เห็นชัดสุด)
2. **คราฟซอสแล้วขาย ต้องได้กำไร** — TomatoSauce เดิมขาดทุน 60%

เท่านี้พอ — **ไม่มีโค้ดเปลี่ยนเลย** จึงไม่มีระบบอื่นที่ต้องเทสซ้ำ · ผลผลิตแอปเปิ้ลคงเดิม 1 ลูก ไม่ต้องเทส

---

---

## C07 · อากาศมีผลต่อการเดิน + stamina กลางแจ้ง (2026-12-03) — ✅ ปิด (ผลเทสอยู่ท้ายหัวข้อ)

**ที่มา:** V9 §20.6 ตั้งเป้าไว้ว่าฝน/หนาว/ร้อนต้องมีผลต่อการเดิน แต่โค้ดไม่เคยมี · batch G ของ V9 report เสนอ diff ไว้และขึ้น ⏸ **รออนุมัติ** มาตั้งแต่ต้น · owner อนุมัติ 2026-12-03 ให้ทำทั้ง 2 ครึ่งตามตัวเลขแผน

### ไม่ได้เขียนระบบใหม่ — เสียบในโซ่ที่มีอยู่แล้ว

`PlayerController.FixedUpdate` มีโซ่ตัวคูณความเร็วอยู่แล้ว 2 ตัว (`FoodBuffRuntimeBridge` · `BuildingCityBuffSpeedBridge`) C07 เป็นตัวที่สาม · ฝั่ง stamina เสียบที่ `FarmSystem.GetActionCost()` ข้าง `ApplyHeroResourceCost` ที่มีอยู่แล้ว

| ไฟล์ | เปลี่ยน |
|------|---------|
| `Environment/WeatherMovementSpeedRules.cs` | **ใหม่** — ตรรกะล้วน: `(WeatherType, outdoor) → float` ครบ 11 ชนิด |
| `Environment/WeatherOutdoorStaminaRules.cs` | **ใหม่** — ตรรกะล้วน: ตัวคูณ stamina |
| `Environment/WeatherOutdoorScopeRules.cs` | **ใหม่** — ตรรกะล้วน: ชื่อซีน + อยู่ในบ้าน → กลางแจ้งหรือไม่ |
| `Environment/WeatherOutdoorEffectBridge.cs` | **ใหม่** — cache + `SubsystemRegistration` reset |
| `Player/PlayerController.cs` | **+2 บรรทัด** — `using` + ตัวคูณในโซ่เดิม |
| `Farm/FarmSystem.cs` | **+1 wrap + helper 4 บรรทัด** — `ApplyWeatherCost(ApplyHeroResourceCost(...))` |
| `Tools/Editor/WeatherManualTestEditorMenu.cs` | **ใหม่ (Editor only)** — บังคับอากาศได้ 6 แบบ เพราะอากาศสุ่มรายวัน เทสมือไม่ได้ |
| `Tests/Editor/WeatherOutdoorEffectV9Tests.cs` | **ใหม่** — 9 เทส |

**ไม่แตะ:** `WeatherSystem.cs` · ไฟล์ล็อกทุกไฟล์ · stabilized ทุกไฟล์ · collision ทุกจุด

### ตัวเลขตาม §20.6 (ครบ 11 ชนิด)

| อากาศ | ความเร็ว | stamina |
|-------|----------|---------|
| Sunny · Cloudy · Brisk · Foggy | ×1.00 | ×1.00 |
| Drizzle · Rainy · SteadyRain | ×0.97 | ×1.00 |
| Scorching | ×0.95 | ×1.20 |
| HeavyRain | ×0.92 | ×1.10 |
| Freezing | ×0.90 | ×1.15 |
| Storm | ×0.85 | ×1.20 |

### 3 กับดักที่เจอจากการอ่านโค้ด และวิธีกัน

**1 · บ้านอยู่ในซีน `Main`** — เข้าบ้านแล้ว `SceneManager.GetActiveScene().name` ยังคืน `Main` เพราะระบบสร้าง `HouseInterior_Runtime` ขึ้นมาในซีนเดิม ไม่ได้โหลดซีนใหม่ · ถ้าเช็กแค่ชื่อซีน **ฝนจะตกในบ้าน** → `WeatherOutdoorScopeRules` รับ `insideHouseInterior` เป็นพารามิเตอร์ที่สอง และ bridge อ่านจาก `HouseInteriorManager.Instance.IsInsideHouse`

**2 · `FixedUpdate` รัน 50 ครั้ง/วินาที** — `WeatherSystem` ไม่มี `Instance` static ทางเดียวที่เข้าถึงได้คือ `FindFirstObjectByType` · เรียกทุกเฟรมคือการค้นทั้งซีน 50 ครั้ง/วินาที → bridge cache ทั้ง reference และคำตอบ **เฟรมละครั้ง** และถ้าหาไม่เจอจะรอ 30 เฟรมก่อนค้นใหม่ ไม่ใช่ค้นรัว

**3 · domain reload ปิดอยู่ในโปรเจกต์นี้** — static จะค้างข้ามรอบเล่น แต่ `Time.frameCount` เริ่มที่ 0 ใหม่ · reference ที่ค้างจะชี้ไปที่ object ที่ถูกทำลาย และเลขเฟรมที่ค้างจะดูเหมือนอนาคต → `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` ล้างทั้งคู่ (บั๊กคลาสเดียวกับที่เจอมาแล้ว 4 ครั้งในโปรเจกต์นี้)

### จุดที่แผนเขียนไว้แต่ไม่มีที่เสียบ

§20.6 บอกว่าตัวคูณ stamina ใช้กับ *"งานฟาร์ม/ตกปลา/เก็บของ"* แต่ **ตกปลาและเก็บของไม่หัก stamina เลยในโค้ดวันนี้** — `StaminaCost.csv` มีแค่ `Plant` `Water` `Harvest` `Dungeon` `BossFight` `CityBuild` และ `FarmSystem.GetActionCost` เรียกเฉพาะ 3 ตัวแรก · C07 จึงมีผลกับ **ฟาร์มเท่านั้น** ไม่ใช่ 3 อย่างตามแผน · `Dungeon`/`BossFight` ไม่ผ่าน `GetActionCost` จึงไม่โดน ตรงตาม §22 ที่ตรึงการตีไว้ที่ 1 ต่อครั้ง

### ตัวกันเทสเดิมพัง

ไม่เจอ `WeatherSystem` ในซีน → คืน **1.0 ทั้งคู่** และ**ไม่ mark เฟรมว่าคำนวณแล้ว** (เผื่อซีนกำลังถูกประกอบ) · ซีนสังเคราะห์ใน PlayMode และ EditMode ทั้งหมดไม่มี WeatherSystem จึงไม่มีอะไรเปลี่ยน · มีเทสล็อกข้อนี้ไว้ (`NoWeatherSystemInScene_LeavesSpeedAndStaminaUntouched`)

และมีเทส `PlanTable_CoversEveryWeatherType` ที่จะ **fail ถ้ามีใครเพิ่ม `WeatherType` ใหม่แล้วไม่ใส่ค่า** — กันไม่ให้ชนิดใหม่ตกไปที่ default เงียบ ๆ

### เทสอัตโนมัติ

**EditMode 1578/1578 ✅** (เพิ่ม 9 เทสจาก 1569) · **PlayMode 50/50 ✅**

### ⏳ เหลือ: เทสในเกมจริง

อากาศสุ่มรายวัน เลยทำเมนู Editor ให้บังคับ — **เข้า Play Mode ก่อน** แล้ว `FantasyMerchant → Debug → C07 Weather →` เลือกอากาศ

| ต้องเช็ก | คาดว่าจะเห็น |
|----------|---------------|
| บังคับ **Storm** แล้วเดินใน `Main` | เดินช้าลงชัดเจน (×0.85) |
| บังคับ **Sunny** แล้วเดินใน `Main` | เร็วเท่าเดิม |
| Storm อยู่ แล้ว**เข้าร้าน / เข้า CityIndoor / เข้าดัน** | **เร็วเท่าเดิม** ไม่ช้า |
| Storm อยู่ แล้ว**เข้าบ้าน** (ซีนยังเป็น Main) | **เร็วเท่าเดิม** ไม่ช้า ← กับดักข้อ 1 |
| Storm อยู่ แล้ว **ปลูก/รดน้ำ/เก็บ** ที่แปลง | stamina ลดเร็วกว่าปกติ 20% |
| Storm อยู่ แล้ว **ตีมอน** | stamina ยังหัก 1 ต่อครั้ง **ไม่เปลี่ยน** |
| ออกจาก Play Mode แล้วเข้าใหม่ | ความเร็วไม่ค้างค่าเก่า ← กับดักข้อ 3 |
| Console | ไม่มี error ใหม่ |

**ยังไม่ OFFICIAL CLOSE จนกว่า owner เทสผ่าน** (V9 §16.4)

---

## C07 · ผลเทสในเกม (2026-12-03) — ✅ ผ่าน

owner เทสแล้ว log ยืนยันครบทุกเคส ไม่ต้องเดาอีก

```
[C07] speed x0.85 - stamina x1.20 | Storm | outdoor=True  scene='Main'       insideHouse=False
[C07] speed x1.00 - stamina x1.00 | Sunny | outdoor=True  scene='Main'       insideHouse=False
[C07] speed x1.00 - stamina x1.00 | Storm | outdoor=False scene='Main'       insideHouse=True
[C07] speed x1.00 - stamina x1.00 | Storm | outdoor=False scene='CityIndoor' insideHouse=False
[C07] speed x1.00 - stamina x1.00 | Storm | outdoor=False scene='Dungeon'    insideHouse=False
```

**กับดักทั้ง 3 ข้อกันได้จริง** — เข้าบ้าน (ซีนยังเป็น `Main`) ได้ ×1.00 · เข้า CityIndoor/Dungeon ได้ ×1.00 · ออกจากบ้านกลับมาได้ ×0.85 ทันที

**สมมติฐานที่ผิด:** ผมเคยสงสัยว่าหลายซีนโหลดพร้อมกันแล้ว `GetActiveScene()` จะอ่านผิด — **ไม่จริง** อ่านถูกทุกเคส

---

## FARM-STAM-1 · ปลูก/รดน้ำ/เก็บ ไม่หัก stamina (2026-12-03) — ⏳ รอ owner เทสในเกม

**อาการที่ owner เจอ:** ปลูกผักแล้ว stamina ไม่ลดเลย

**ไม่ใช่ของใหม่จาก C07 — เป็นของเดิมที่ไม่เคยหักมาตั้งแต่แรก**

### ต้นเหตุ: ฟาร์มมี 2 เส้นทาง และ stamina อยู่บนเส้นที่เกมไม่ใช้

| เส้นทาง | ใช้จริงไหม | หัก stamina ไหม |
|---------|------------|------------------|
| `FarmPanel` / `FarmInteraction` → `FarmSystem.PlantCrop/WaterCrop/Harvest` → `GetActionCost` | **ไม่** — console ขึ้น `[Farm] No tracked farm tiles` | ✅ หักมาตลอด |
| **`WorldFarmTile.Interact()` → `ActivePlantingSystem` / `ActiveWateringSystem` / `ActiveHarvestSystem`** | **ใช่** — ดีไซน์ "เดินไปกด E ที่แปลง" | ❌ **ไม่มีโค้ด stamina เลยสักบรรทัด** |

ยืนยันด้วย grep: ทั้งโฟลเดอร์ `Assets/Scripts/Farm/` มีคำว่า `Stamina` แค่ใน `CropData.cs` · `FarmSystem.cs` · `StaminaCostTable.cs` — ไฟล์ `WorldFarmTile.cs` และ `Active*System.cs` ทั้ง 3 ตัว **ไม่มีเลย**

แปลว่า `StaminaCost.csv` แถว `Plant` `Water` `Harvest` = 1 **ไม่เคยถูกใช้ในเกมจริง** — รูปแบบเดียวกับที่ P2 เจอ (CSV อ่านแล้วโยนทิ้ง)

### ผลข้างเคียงกับ C07 ที่ต้องยอมรับตรง ๆ

ตัวคูณ stamina ของ C07 ผมไปเสียบที่ `FarmSystem.GetActionCost` ซึ่งอยู่บน**เส้นที่ตายแล้ว** → **ครึ่ง B ของ C07 ไม่เคยมีผลในเกมจริง** จนกว่าจะแก้ข้อนี้ · ตอนนี้ย้ายมาอยู่บนเส้นที่ใช้จริงแล้ว

### ที่แก้

| ไฟล์ | เปลี่ยน |
|------|---------|
| `Farm/ActiveFarmStaminaRules.cs` | **ใหม่** — ตรรกะล้วน: `(tableCost, hero, weather) → cost` + ชื่อ action ตรง CSV |
| `Farm/ActiveFarmStaminaBridge.cs` | **ใหม่** — `CanAfford` / `SpendAfterSuccess` · cache + `SubsystemRegistration` reset |
| `Farm/WorldFarmTile.cs` | **แตะเฉพาะ `Interact()`** — 3 ที่ ใส่เช็กก่อนทำ และหักหลังทำสำเร็จ |
| `Tests/Editor/ActiveFarmStaminaV9Tests.cs` | **ใหม่** — 5 เทส |

**ไม่แตะ:** `ActivePlantingSystem` · `ActiveWateringSystem` · `ActiveHarvestSystem` · `FarmSystem` · ไฟล์ล็อกทุกไฟล์

### ทำไมเช็กก่อน แล้วค่อยหักหลังสำเร็จ

`TryPlantOnTile` คืน false ได้หลายกรณี (ไม่ได้ถือเมล็ด · ผิดฤดู · แปลงไม่พร้อม) ถ้าหักก่อนแล้วคืนทีหลังจะยุ่งและพลาดง่าย — **เช็กว่าพอไหม → ทำ → สำเร็จค่อยหัก** กดแล้วไม่ได้ปลูกจึงไม่เสีย stamina ฟรี

ค่าที่ใช้ตามลำดับเดียวกับ `FarmSystem.GetActionCost` เป๊ะ: `StaminaCost.csv` → ตัวคูณสายฮีโร่ → ตัวคูณอากาศ (C07)

### ตัวกันเทสเดิมพัง

ไม่เจอ `PlayerStats` ในซีน → **ปล่อยให้ทำได้** ไม่บล็อก (เหมือน `FarmSystem.TrySpendStamina` ที่ข้ามเมื่อไม่มี stats) · `SeasonalPlantingPlayModeTests` 18 เทสจึงไม่กระทบ

### เทสอัตโนมัติ

**EditMode 1583/1583 ✅** (เพิ่ม 5) · **PlayMode 50/50 ✅**

### ⏳ เหลือ: เทสในเกม

| ต้องเช็ก | คาดว่าจะเห็น |
|----------|---------------|
| ปลูก 1 ครั้ง (อากาศปกติ) | stamina ลด **1** |
| รดน้ำ 1 ครั้ง | stamina ลด **1** |
| เก็บเกี่ยว 1 ครั้ง | stamina ลด **1** |
| บังคับ **Storm** แล้วปลูก | stamina ลด **1.2** |
| กด E แล้ว**ปลูกไม่สำเร็จ** (ไม่ได้ถือเมล็ด) | stamina **ไม่ลด** |
| stamina เหลือ 0 แล้วกดปลูก | ขึ้นเตือน ปลูกไม่ได้ |

---

## C01 · ตีมอนหัก stamina เท่าไร (2026-12-03) — ✅ ปิด ไม่มีบั๊ก

**อาการที่ owner เจอ:** ตีมอนหัก 2 ไม่ใช่ 1

**ยังไม่แก้ เพราะอ่านโค้ดแล้วไม่เจอจุดที่หัก 2** ไล่มาแล้ว:

| ตรวจ | ผล |
|------|-----|
| `PlayerController.TryAttack` หักกี่ครั้ง | **1 ครั้ง** — `SpendStamina` อยู่**นอกลูป** ตีโดน 2 ตัวก็ยังหักครั้งเดียว |
| `PlayerCombat` หักด้วยไหม | มีโค้ดหัก แต่ **ไม่ได้ติดอยู่กับซีนหรือ prefab ไหนเลย** (grep guid ไม่เจอ) และ `Update()` ข้ามการตีของตัวเองเมื่อมี combat module อยู่แล้ว |
| `SpendStamina` มีตัวคูณซ่อนไหม | **ไม่มี** — ลบตรง ๆ |
| `PlayerAttackStaminaRules.ResolveCost` | คืน **1** เมื่อโดน · 0 เมื่อไม่โดน |
| มี `PlayerController` ซ้อนกัน 2 ตัวไหม | `GameBootstrapper.EnsurePlayerRuntime` กันซ้ำอยู่ — ถ้ามี `PlayerStats` แล้วจะไม่สร้างใหม่ |
| ระบบอื่นหัก stamina ตอนสู้ไหม | ไม่มี — `SpendStamina` ทั้งโปรเจกต์มีแค่ฟาร์ม · ตี · เครื่องมือเทส |

**โค้ดบอกว่า 1 แต่ owner เห็น 2** → ใส่ log นับให้เห็นตัวเลขจริงแทนการเดา

```
[C01] attack stamina -1 | 83 -> 82
```

ถ้าตี 1 ครั้งแล้วขึ้น **2 บรรทัด** = ถูกเรียกซ้ำ · ถ้าขึ้นบรรทัดเดียวแต่เลขลด 2 = มีคนอื่นหักด้วย · ถ้าลด 1 ตามปกติ = เป็นเรื่องการอ่านหลอดเลือด

### ผล: log บอกว่าโค้ดถูก — หัก 1 ต่อหนึ่งที

ตี 3 ครั้ง ได้ 3 บรรทัด แต่ละบรรทัดลด 1:

```
[C01] attack stamina -1 | 88 -> 87
[C01] attack stamina -1 | 87 -> 86
[C01] attack stamina -1 | 86 -> 85
```

**ไม่มีการเรียกซ้ำ ไม่มีใครหักซ้อน โค้ดเดิมถูกอยู่แล้ว** — ไม่ได้แก้อะไรเลย ถอด log วินิจฉัยออกแล้ว เพราะมันขึ้นทุกหมัด

*อัปเดต: 2026-12-01 — **ปิดครบทุกงานในรอบนี้** P1 · INV-4/5 · P2 · P3 · P3-B · TAG-1 · CORE-1 · RPT-1 · NPC-1 · APE-1 · PRICE-1 · TOOL-1 ลบแล้ว · INV-6 ถอดออก (แก้ปัญหาที่ไม่มีจริง) · งานที่เหลือดูที่ `Doc/Dev/V9_Targeted_Fixes_Report.md`*


---

## FARM-STAM-1 · ผลเทสในเกม (2026-12-03) — ✅ ผ่าน

owner ปลูกผักแล้ว **stamina ลดทีละ 1** ตาม `StaminaCost.csv` — เส้นทางที่เกมใช้จริงคิดเงินแล้ว

---

## WEATHER-HUD-1 · บังคับ Storm แล้ว HUD ขึ้น "-- Unknown" (2026-12-03) — ✅ ผ่าน

**อาการ:** กด Debug บังคับ Storm แล้ว กรอบขวาล่างยังไม่ขึ้น Storm

**ต้นเหตุ:** `WeatherType` มี 11 ค่า แต่ switch ของ `SeasonWeatherHUD.FormatWeatherLine` เขียนไว้แค่ 9 — **ขาด `Storm` กับ `Rainy`** สองค่านี้จึงตกที่ `_ => "-- Unknown"`

บรรทัด **Summer** ที่ owner เห็นคือบรรทัด ฤดู ถูกอยู่แล้ว อากาศอยู่บรรทัดถัดมา และ**ระบบอากาศเองทำงานปกติ** (log C07 ขึ้น `x0.85 | Storm` ถูกต้อง) — พังเฉพาะป้าย

### ไฟล์ที่แตะ

| ไฟล์ | สิ่งที่ทำ |
|------|-----------|
| `UI/WeatherHudLabelRules.cs` | **ใหม่** — ตรรกะล้วน: `WeatherType → ป้าย` ครบทั้ง 11 ค่า |
| `UI/SeasonWeatherHUD.cs` | **แตะเฉพาะ `FormatWeatherLine`** — เรียก rules แทน switch เดิม |
| `Tests/Editor/WeatherHudLabelV9Tests.cs` | **ใหม่** — 4 เทส · เทสแรกเดินทุกค่าใน enum ถ้าเพิ่มอากาศใหม่แล้วลืมใส่ป้าย เทสจะแดง |

**ไม่แตะ:** `WeatherSystem` · การสุ่มอากาศ · ส่วนอื่นของ HUD

---

## DUN-VIT-1 · เข้าดันเจี้ยนแล้ว stamina เต็ม 100 (2026-12-03) — ✅ ผ่าน

**อาการ:** เดินเข้าดันเจี้ยนแล้ว stamina เด้งกลับเต็ม ทั้งที่ควรเท่าเดิมกับก่อนเข้า

**ต้นเหตุ:** ทุกประตูข้ามโซนในเกมเรียกผ่าน `ZoneSceneTeleport` ซึ่ง **เก็บ snapshot HP/STA ก่อน `LoadScene`** แล้วคืนค่าให้หลังซีนใหม่โหลด — มีอยู่ประตูเดียวที่ไม่ผ่าน คือ **`DungeonGate.Interact()` เรียก `SceneManager.LoadScene` เอง**

`PlayerStats.Awake()` ตั้ง `currentHp = maxHp` ทุกครั้ง และ stamina ก็คือค่า serialize ในซีน (100) — พอไม่มี snapshot หลอดจึงเต็มใหม่ · **ขาออกดันไม่พัง** เพราะ `DungeonSystem` ขาออกผ่าน `ZoneSceneTeleport`

### ไฟล์ที่แตะ

| ไฟล์ | สิ่งที่ทำ |
|------|-----------|
| `Map/DungeonGate.cs` | **เพิ่ม 1 บรรทัด** ใน `Interact()` — เก็บ snapshot ก่อน `LoadScene` |
| `Tests/Editor/DungeonEntryVitalsV9Tests.cs` | **ใหม่** — 2 เทส ล็อกลำดับ snapshot → LoadScene |

**ไม่แตะ:** `PlayerStats` · `PlayerVitalsScenePersistBridge` · `ZoneSceneTeleport` · ประตูอื่นทุกบาน

### เจอแต่ยังไม่แก้ — โรงนา

`LivestockBarnEntrance` · `BarnExitPortal` · `BarnInteriorController` ก็เรียก `SceneManager.LoadScene` เองเหมือนกัน — **บั๊กชนิดเดียวกัน** แต่ owner ยังไม่ได้เทสโรงนา จึงยังไม่แตะตามกติกา — **รอคำสั่ง**


### ผลเทสในเกม — owner ยืนยัน 2026-12-03

| เทส | ผล |
|------|-----|
| ป้ายอากาศ Sunny / Rainy / Storm | ✅ ขึ้นครบ ไม่มี `-- Unknown` อีก |
| stamina/HP ก่อนเข้าดัน → หลังเข้าดัน | ✅ **95/100 ทั้งสองหลอด เท่าเดิม** |
| ออกจากดันกลับป่า/เมือง | ✅ ไม่พังเพิ่ม |

---

## SEASON-1 · "กดฤดูหนาวแล้วยังขึ้น Summer" (2026-12-03) — ✅ ผ่าน · ไม่ใช่บั๊ก · **โปรเจกต์ไม่มีปุ่มเปลี่ยนฤดู**

ไล่ทั้งโปรเจกต์แล้ว **ไม่มีเมนู ไม่มีหน่วย ไม่มีปุ่มไหนที่บังคับฤดูได้** — เมนู `FantasyMerchant → Debug → C07 Weather` เป็น **อากาศ** ล้วน สิ่งที่ชื่อคล้ายฤดูหนาวคือ `Freezing` ซึ่งเป็นอากาศ ไม่ใช่ฤดู

ฤดูเป็น**ผลลัพธ์ของวันล้วน ๆ** (`SeasonSystem.RefreshSeason`): วัน 1–40 = Summer · 41–80 = Rainy · **81–120 = Winter** — เกมอยู่วันที่ 9 HUD จึงขึ้น `Summer` **ถูกแล้ว**

ไม่มีอะไรต้องซ่อม — สิ่งที่ขาดคือ**เครื่องมือเทสฤดู**

### สิ่งที่ทำ — พรีวิวฤดู ไม่แตะตัวนับวัน (owner เลือก)

เมนูใหม่ `FantasyMerchant → Debug → SEASON-1 Season (preview)` — Summer / Rainy / Winter / **Back To The Real Day**

วิธีทำ: เรียก `SeasonSystem.RefreshSeason(วันแรกของฤดูนั้น)` ทุก instance ที่โหลดอยู่ — **ไม่แตะ `DailyCycleSystem.TotalDaysElapsed` ไม่ fire `OnDayAdvanced` ไม่เขียนเซฟ** · พืช รายได้ หนี้ ไม่ขยับสักวัน

ข้อแลก: **พอข้ามวันจริง ฤดูเด้งกลับตามวันจริง** — เป็นพรีวิว ไม่ใช่การข้ามเวลา

| ไฟล์ | สิ่งที่ทำ |
|------|-----------|
| `Tools/Editor/SeasonPreviewDayRules.cs` | **ใหม่** — ฤดู → วันแรกของฤดู (1 / 41 / 81) |
| `Tools/Editor/SeasonManualTestEditorMenu.cs` | **ใหม่** — เมนู 4 อัน · ใส่ทุก `SeasonSystem` ที่เจอ |
| `Tests/Editor/SeasonPreviewV9Tests.cs` | **ใหม่** — 3 เทส · เอาเลขวันของเมนูไปยิง `SeasonSystem` จริง ถ้าความยาวฤดูเปลี่ยน เทสแดง |

**ไม่แตะไฟล์ runtime สักไฟล์** — `SeasonSystem` · `DailyCycleSystem` · `WeatherSystem` · HUD คงเดิมทั้งหมด


### ผลเทสในเกม — owner ยืนยัน 2026-12-03

| เวลา | กด | HUD |
|------|-----|-----|
| 23:24:35 | preview **Rainy** | `Rainy / Day 1/40 / Sunny` ✅ |
| 23:24:54 | preview **Winter** | `Winter / Day 1/40 / Sunny` ✅ |
| 23:25:11 | + บังคับ **Storm** | `Winter / Day 1/40 / Storm` ✅ |
| 23:25:22→32 | preview **Rainy** + **Heavy Rain** | `Rainy / Day 1/40 / Heavy Rain` ✅ |

**สองแถวล่างพิสูจน์ว่าฤดูกับอากาศแยกกันจริง** — เปลี่ยนอย่างหนึ่งไม่ลากอีกอย่าง · log `[C07]` ยังให้ `x0.85 | Storm` และ `x0.92 | HeavyRain` ถูกต้องขณะอยู่ในฤดูที่ preview ไว้

**ยังไม่ได้กด:** `Back To The Real Day` — ไม่มีบรรทัดนี้ใน log จึงยังไม่นับว่าเทสแล้ว (ควรได้ `Summer / Day 9/40`) · เทส `BackToTheRealDay_UndoesThePreviewExactly` ครอบตรรกะนี้แล้ว แต่เทสไม่ได้กดเมนูจริง

### สรุปรอบ 2026-12-03

| รหัส | เรื่อง | สถานะ |
|------|--------|--------|
| C07 | อากาศมีผลต่อการเดิน + stamina กลางแจ้ง | ✅ |
| FARM-STAM-1 | ปลูก/รดน้ำ/เก็บ หัก stamina บนเส้นทางจริง | ✅ |
| C01 | ตีมอนหัก 1 | ✅ ไม่ใช่บั๊ก |
| WEATHER-HUD-1 | ป้ายอากาศ Storm/Rainy | ✅ |
| DUN-VIT-1 | เข้าดันแล้วหลอดไม่เต็ม | ✅ |
| SEASON-1 | เครื่องมือพรีวิวฤดู | ✅ |

**EditMode 1592/1592 · PlayMode 50/50** · branch `feature/v9-targeted-fixes` · ยังไม่ merge เข้า `main`

---

## BARN-VIT-1 · เข้า/ออกโรงนาแล้วหลอดเต็ม (2026-12-03) — ✅ ปิด (owner เทสในเกมผ่าน 2026-12-04)

**บั๊กชนิดเดียวกับ DUN-VIT-1 เป๊ะ** — ประตูโรงนาเรียก `SceneManager.LoadScene` เอง ไม่ผ่าน `ZoneSceneTeleport` จึงไม่มี snapshot · owner อนุมัติให้แก้พร้อม DUN-VIT-1

| ไฟล์ | สิ่งที่ทำ |
|------|-----------|
| `Farm/LivestockBarnEntrance.cs` | **เพิ่ม 1 บรรทัด** ใน `Interact()` — เก็บ snapshot ก่อนเข้าโรงนา |
| `Farm/BarnExitPortal.cs` | **เพิ่ม 1 บรรทัด** ใน `ExitBarnToMain()` — เก็บ snapshot ก่อนกลับ Main |
| `Tests/Editor/BarnEntryVitalsV9Tests.cs` | **ใหม่** — 3 เทส |

### ทำไมไม่แตะ `BarnInteriorController` ทั้งที่มันก็ `LoadScene` เอง

บรรทัดนั้นอยู่ใน `Start()` เส้นทาง error (หาคอกสัตว์ไม่เจอ → เด้งกลับ Main) — ตอนนั้นอยู่**เฟรมแรกของซีนโรงนา ก่อน restore จะทำงานเสร็จ** ถ้าไปเก็บ snapshot ตรงนั้น **จะทับ snapshot ดีด้วยหลอดเต็ม** — กลายเป็นการสร้างบั๊กแทน

ปล่อยไว้เฉย ๆ ถูกแล้ว: snapshot จากประตูขาเข้ายัง pending อยู่ พอโหลด Main ก็คืนค่าเดิมให้เอง · ส่วนการกด Escape ในโรงนาเรียก `BarnExitPortal.ExitBarnToMain()` อยู่แล้ว จึงได้ snapshot ไปด้วย — **มีเทสล็อกข้อนี้ไว้**

### ✅ เทสในเกม — ผ่าน (owner 2026-12-04)

ขาเข้า: Main 91/100 → Barn 91/100 · bonus: log `[C07] ... outdoor=False scene='Barn'` ยืนยันว่าโรงนานับเป็นในร่ม

ขาออก: owner แคปคู่ **ก่อนเข้าโรงนา / หลังออกจากโรงนา** แล้วเลขเท่ากัน

> **หมายเหตุวิธีอ่านหลักฐาน** — รอบแรกผมค้างไว้ไม่ยอมสรุป เพราะเข้าใจผิดว่าสกรีนช็อตหนึ่งถ่ายตอน**อยู่ใน**โรงนา จึงไปเทียบผิดคู่แล้วเห็นเลขไม่ตรง · owner ชี้แจงว่าเป็นคู่ ก่อนเข้า/หลังออก ซึ่งเท่ากัน — หลักฐานไม่เคยขัดกัน ผมอ่านผิดเอง
>
> ในโปรเจกต์**ไม่มี log ค่า stamina** จึงยืนยันด้วยวิธีอื่นนอกจากสกรีนช็อตไม่ได้ ถ้าต่อไปต้องเทสหลอดข้ามซีนอีก การเติม log ชั่วคราวจะเร็วกว่าการเทียบรูป

---

## FARM-TILE-PERSIST-1 · แปลงผักที่ขุด/ปลูกไว้หายหลัง Save & Quit (2026-12-03) — ✅ ปิด (owner เทสในเกมผ่าน 2026-12-04)

**owner รายงาน:** ขุด+ปลูกไว้ → Save & Quit → เข้าเกมใหม่ แปลงผักหายหมด **แต่คอกวัว โรงนา วัว ยังอยู่**

### หลักฐานจากไฟล์เซฟจริง (อ่านอย่างเดียว ไม่เขียนทับ)

เซฟอยู่ใน PlayerPrefs (registry) ไม่ใช่ไฟล์ JSON บนดิสก์ · อ่านของจริงออกมาได้:

| ช่อง | ค่า | แปลว่า |
|------|-----|--------|
| `worldFarmTiles` | `[]` | **แปลงผักไม่ถูกเขียนลงไปตั้งแต่ตอนเซฟ** |
| `animalFarmPens` | มีคอก AF001 + สัตว์ครบ | คนละเส้นทางเซฟ จึงไม่พัง |
| `farmPlots` | `[]` | ถูกแล้ว — ยังไม่ได้วาง FP001 |
| `gold` | 1367 | ตรงกับสกรีนช็อตเป๊ะ → เซฟสำเร็จจริง |
| `savedAtUnixSeconds` | 23:47:27 | **หลัง**ปลูกเสร็จ (23:45:28) ราว 2 นาที |

→ **พลาดที่ขา capture ไม่ใช่ขา restore** ตัดเรื่อง "โหลดแล้วหาย" ออกได้เลย

### ต้นเหตุ — ช่องเดียวกับ DUN-VIT-1 / BARN-VIT-1 ห่างกันบรรทัดเดียว

แปลงผักเป็น GameObject (`WorldFarmTile`) ที่อยู่**ในซีน Main** — unload Main ทีไร **มันถูกทำลายไปกับซีน** `ZoneSceneTeleport` รู้เรื่องนี้ จึง stash ไว้ก่อนทุกครั้ง:

```csharp
WorldFarmTileZoneTransitionBridge.CaptureBeforeSceneLoadIfOnMain();   // ← แปลงผัก
PlayerVitalsScenePersistBridge.CaptureActivePlayerBeforeSceneLoad();  // ← หลอดเลือด
```

ตอนแก้ DUN-VIT-1 กับ BARN-VIT-1 **เติมให้แค่บรรทัดที่สอง** บรรทัดแรกยังขาด → เดินเข้าโรงนา/ดันเจี้ยนจาก Main = ลบแปลงผักทิ้งเงียบ ๆ กลับมาก็ไม่มีอะไรให้คืน เซฟตอนหลังจึงเขียน `[]`

ตรงกับที่ owner เล่น: Main → (ซื้อคอก) → Main → **โรงนา** → Main → ขุด/ปลูก → **โรงนา** → Save & Quit

| ไฟล์ | สิ่งที่ทำ |
|------|-----------|
| `Farm/LivestockBarnEntrance.cs` | **เพิ่ม 1 บรรทัด** — stash แปลงผักก่อนเข้าโรงนา |
| `Map/DungeonGate.cs` | **เพิ่ม 1 บรรทัด + 1 using** — stash ก่อนเข้าดันเจี้ยน |
| `Tests/Editor/FarmTilePersistAcrossZonesV9Tests.cs` | **ใหม่** — 5 เทส |

รวม **9 บรรทัด ไม่ลบอะไรเลย** ไม่แตะ `WorldFarmTileSaveBridge` · ไม่แตะ `SaveSystem` (ไฟล์ล็อก) · ไม่แตะเส้นทางเซฟสัตว์ที่ทำงานดีอยู่

### ประตูที่เหลือ — ตรวจแล้วว่าไม่ต้องแก้

`DeathPenaltyHandler` / `StaminaDepletionHandler` โหลด **Main เท่านั้น** (ตายแล้วเด้งกลับ) — `CaptureBeforeSceneLoadIfOnMain` จะ no-op อยู่แล้วเพราะไม่ได้อยู่บน Main และขา restore ทำงานตอนมาถึง · `BarnExitPortal` ออกจากโรงนาไม่ใช่จาก Main จึง no-op เหมือนกัน · **มีเทสล็อกเหตุผลนี้ไว้ทั้งสองข้อ** กันคนมา "แก้" เพิ่มทีหลัง

### เทสที่ปิดบั๊กทั้งคลาส

`NoUnreviewedDoorLoadsASceneByHand` ไล่ไฟล์ทุกไฟล์ใต้ `Assets/Scripts` ที่เรียก `SceneManager.LoadScene(` เอง แล้วเทียบกับลิสต์ที่ review แล้ว — **ถ้ามีประตูใหม่โผล่มา เทสแตกทันที** พร้อมบอกว่าต้องเติมบรรทัดอะไร นี่คือตัวกันพลาดรอบที่ 4 (DUN-VIT-1 · BARN-VIT-1 · FARM-TILE-PERSIST-1 คือบั๊กเดียวกันคนละประตู)

### ⚠️ จุดเสี่ยงที่เจอแต่ยังไม่แตะ (รออนุมัติ)

ใน `WorldFarmTileSaveBridge.ReplaceRuntimeTiles` — มันสั่ง `ClearExistingRuntimeTiles()` **ก่อน** เช็ก `rows.Length == 0` แปลว่าถ้า pending array ว่าง (ไม่ใช่ null) มันจะ**ลบแปลงผักทิ้งแทนที่จะไม่ทำอะไร** · และ `s_pendingRestore = null` ถูกตั้งก่อนเรียก restore ถ้าหา controller ไม่เจอ ข้อมูลหายไปเลยไม่มี retry

ไล่ดูแล้ว **ยังไม่ใช่ต้นเหตุของบั๊กรอบนี้** และสถานการณ์ที่จะ trigger ได้ต้องแปลก ๆ มาก (array ว่าง + มีแปลงผักอยู่ ซึ่งเกิดไม่ได้เพราะออกจาก Main ทีไรแปลงก็หายไปด้วย) — แต่เป็นกับดักรออยู่ · **ไฟล์นี้เป็นขา save/restore ที่ผ่านเทสแล้ว แก้แล้วกระทบระบบที่ปิดไปแล้ว จึงยังไม่แตะจนกว่า owner อนุมัติ**

### ✅ เทสในเกม — ผ่าน (owner 2026-12-04)

owner ขุด 3 ช่อง → เข้าโรงนา → ออกมา → Save & Quit → เข้าเกมใหม่ · แปลงอยู่ครบทุกขั้น

**log ยืนยันว่าเข้าโรงนาจริง ไม่ใช่เดินผ่าน:**

```
[00:24:56] [C07] ... outdoor=False scene='Barn'
[00:24:58] [C07] ... outdoor=True  scene='Main'
```

**ยืนยันจากไฟล์เซฟจริง** (อ่าน registry อย่างเดียว ไม่เขียนทับ) — ช่องที่เมื่อวานเป็น `[]`:

| | ก่อนแก้ (2026-12-03 23:47) | หลังแก้ (2026-12-04 00:25) |
|---|---|---|
| `worldFarmTiles` | **0 แถว** | **3 แถว** — `(1,1) (2,1) (3,1)` state=`Tilled` |
| `animalFarmPens` | 1 | 1 |
| `gold` | 1367 | 1367 |

> **ข้อจำกัดของหลักฐานรอบนี้** — ทั้ง 3 แถวเป็น `Tilled` เฉย ๆ รอบนี้ owner ขุดอย่างเดียวยังไม่ได้ปลูก (log ขึ้น "equip a seed to plant" ตลอด) · สถานะ "ปลูกแล้ว" จึงยังไม่ได้เทสตรง ๆ — แต่พืช/วันโต/รดน้ำ อยู่ใน snapshot แถวเดียวกันนี้ พอ tile รอด ทุกช่องรอดตาม ไม่ใช่ความเสี่ยงแยก

---

## NC-DIAG-1 · ทำไม C05/C06 ถึงสรุปไม่ได้มาตลอด (2026-12-04) — ✅ **ปิดแล้ว**

**owner สั่งทำข้อ 8** — "C05/C06 collision: รายงานจาก static trace ยังไม่เคยดู runtime log จริง"

### C05/C06 คืออะไร (จาก Master Plan §20.3–20.4)

| | เป้า |
|---|---|
| **C05** | collider อาคาร = **กล่องฐาน** (ลึก 55–65% ของ sprite ใช้ 0.6) ไม่ใช่ทั้งแผ่น → เดินอ้อมหลังอาคารได้ หลังคาไม่ชน |
| **C06** | ปิด 3 ช่องที่ยังเดินทะลุ: **NPC ร้านค้า** (วงกลม 0.35 solid) · **WaterZone** (polygon เว้นขอบ 0.3 เว้นสะพาน) · **Placed_\*** (solid ทันทีที่วาง รวมที่โหลดจากเซฟ) |

### ต้นเหตุที่สรุปไม่ได้ — หลักฐานเสียเอง ไม่ใช่ระบบ

`MainSceneContentCleanup` **ปิดใช้งาน 13 อ็อบเจกต์** บน Main โดยตั้งใจ (ย้ายไป CityIndoor / ForestZone):

```
NpcShopSeedMerchant · NpcShopLivestockMerchant · NpcShopMaterialMerchant
NpcShopBuildingMerchant · DungeonGate · WaterZone · KappaNpcPlaceholder
WeddingShopNpc_World · ConstructionShopNpc_World · CityZone · MARKET_HALL · Puri
```

**2 ใน 3 ช่องของ C06 อยู่ในลิสต์นี้** (NPC ร้านค้า · WaterZone)

แต่ `NcBlockingDiagnostic` ใช้ `FindObjectsInactive.Include` ทั้ง 2 จุด → **เอาของที่ปิดไปแล้วมาลงรายงาน** รายการนี้หัวตารางเขียนเองว่า `block=<none> means walk-through` ของที่ถูกปิดจึงอ่านออกมาเป็น "ช่องโหว่ที่เดินทะลุได้" ทั้งที่**ไม่ได้อยู่ในเกมแล้ว**

ตัวอย่างจาก log จริงของ owner (รอบเทสแปลงผัก):

```
[NC] NpcShopSeedMerchant      vis=(1.10, 1.10) tag='Solid' block=<none> add=False
[NC] NpcShopLivestockMerchant vis=(1.10, 1.10) tag='Solid' block=<none> add=False
```

→ **ไม่ใช่บั๊ก collision** ทั้งคู่ถูกปิดใช้งานอยู่ · ของจริงไปอยู่ใน `ShopInterior_*` แล้ว

| ไฟล์ | สิ่งที่ทำ |
|------|-----------|
| `Tools/NcBlockingDiagnostic.cs` | **แก้ 2 จุด** — ตารางนับ collider และรายการ walk-through ข้ามอ็อบเจกต์ที่ปิดใช้งาน **และรายงานจำนวนที่ข้ามไป** ไม่ได้ทิ้งเงียบ |
| `Tests/Editor/NcDiagnosticActiveOnlyV9Tests.cs` | **ใหม่** — 4 เทส |

**ไม่แตะโค้ด collision เลยสักบรรทัด** — ที่พังคือเครื่องมือวัด ไม่ใช่สิ่งที่ถูกวัด

### ทำไมถึงรายงานจำนวนที่ข้าม ไม่ตัดทิ้งเฉย ๆ

ถ้าตัดเงียบ ของที่ถูกปิด**โดยพลาด**จะหายไปจากรายงานแทนที่จะโผล่มาเป็น "ปิดอยู่" — กลายเป็นซ่อนบั๊กอีกชนิด · ตอนนี้ log บอกว่า `inactiveSkipped=N` และ `N disabled object(s) skipped`

### ✅ อ่านค่าใหม่แล้ว — เครื่องมือใช้งานได้จริง

อ่านครั้งแรกหลังแก้ **เจอช่องจริงทันที** คือ `Placed_AF001` (ดู C06-PEN-1 ข้างล่าง) — สิ่งที่ log ชุดเก่ามองไม่เห็นเพราะจมอยู่ใต้ของที่ปิดใช้งาน 13 ชิ้น

รอบเทส 2026-12-04 รอบสอง รายงานอ่านได้เป็นประโยคเดียวแล้ว:

```
[NC] sample pos=(0.86, 6.18) r=0.4 blocked=False | area=False lake=False solid=False
     near: [PenFenceRail_1 tag='Solid' solid=True d=0.43]
```

ระยะห่าง `d=0.43` คือเหตุผลที่ `blocked=False` — ไม่ใช่รั้วไม่ทำงาน รายงานอ่านแบบนี้ได้ก็ต่อเมื่อแยกออกจากอ็อบเจกต์ที่ปิดอยู่ได้สำเร็จ

---

## PERF-1 · เฟรมเรตตอนมอน 30 ตัว (2026-12-04) — ✅ **วัดแล้ว ผ่าน**

**owner สั่งทำข้อ 9** — เอกสารเดิมบันทึกไว้ตรง ๆ ว่า:

> *owner ติดผ่านข้อนี้เองโดยยังไม่เคยเล่นถึงชั้น 10 — **ไม่มีใครวัดเฟรมเรตตอนมอน 30 ตัวไล่พร้อมกัน** และ automated test วัดแทนไม่ได้*

ตอนนี้ปุ่ม **`Shift + /` ไปชั้น 10 ทันที** มีแล้ว (ชั้น 10 = 30 ตัว) → ไปถึงสภาพที่ต้องวัดได้แล้ว **ขาดแค่เครื่องวัด**

| ไฟล์ | |
|------|---|
| `Tools/FrameTimeSampleRules.cs` | **ใหม่** — คณิตศาสตร์ล้วน เทสได้ |
| `Tools/MonsterLoadFrameProbe.cs` | **ใหม่** — กด **F7** ใน Play Mode เก็บ 10 วินาที |
| `Tests/Editor/FrameTimeSampleV9Tests.cs` | **ใหม่** — 6 เทส |

**ไฟล์ใหม่ทั้งหมด ไม่แตะระบบเดิม** ตามกฎ "เพิ่มระบบใหม่ ให้สร้างไฟล์ใหม่"

### ทำไมไม่ดูแค่ค่าเฉลี่ย

ค่าเฉลี่ยกลบอาการกระตุก — 594 เฟรมดี + 6 เฟรมแย่ ยังเฉลี่ยออกมาเหมือนลื่น **แต่ผู้เล่นรู้สึกที่ 6 เฟรมนั้น** จึงรายงาน **worst 1%** กับ **จำนวน hitch** (เฟรมเกิน 33.34 ms = ต่ำกว่า 30 FPS) ด้วย · มีเทสจับเคสนี้ตรง ๆ

### สิ่งที่ probe ตั้งใจไม่ทำ

**ไม่ spawn มอนเอง** — ถ้าสร้างเวทีเทสขึ้นมาเอง ตัวเลขจะไม่ใช่ของการต่อสู้จริง · นับ `SimpleEnemy` ที่มีอยู่ และใช้ `unscaledDeltaTime` เพื่อไม่ให้การ pause อ่านออกมาเป็นปัญหาประสิทธิภาพ · **มีเทสล็อกทั้ง 2 ข้อ**

### ✅ วัดจริงแล้ว (2026-12-04, ชั้น 10, Editor Play Mode)

| รอบ | มอน | เฟรม | เฉลี่ย | FPS |
|---|---|---|---|---|
| 1 | **30** | 396 | 22.02 ms | **45.4** |
| 2 | **30** | 249 | 30.86 ms | **32.4** ← แย่สุด |
| 3 | 29 | 192 | 15.64 ms | 63.9 |
| 4 | 25 | 481 | 14.01 ms | 71.4 |

**เกณฑ์ ≥ 30 FPS ที่มอน 30 ตัว — ผ่านทั้ง 4 รอบ** รอบที่แย่สุดผ่านอยู่ **2.4 FPS เหนือเส้น** — ผ่านจริง แต่ไม่ได้สบาย

ตัวเลขไล่ลงตามจำนวนมอนอย่างเป็นระเบียบ (30→45.4/32.4 · 29→63.9 · 25→71.4) **เองก็เป็นหลักฐานว่าจำนวนมอนคือสิ่งที่กำหนดตัวเลขจริง**

### สิ่งที่ยังไม่ได้อ่าน — บันทึกไว้ตามจริง

Console ย่อแต่ละรายการเหลือ 2 บรรทัด จึงเห็นแค่ `average` — **บรรทัด `worst 1%` กับ `hitches` ยังไม่ได้อ่าน** ค่าอยู่ใน log แล้ว (คลิกที่บรรทัดนั้นกาง Console จะกางออกครบ) แต่ยังไม่มีใครเห็น

อีกข้อ: ทุกรอบขึ้น `stopped early` ไม่มีรอบไหนครบ 10 วิ — ไม่กระทบค่าเฉลี่ย (รอบสั้นสุดยังเก็บ 192 เฟรม) แต่ส๊ามเปิลนาน ๆ จะเชื่อถือกว่านี้

### อ่านตัวเลขนี้อย่างไร

ตัวเลขใน Editor **ต่ำกว่า build จริงเสมอ** ยิ่งรอบนี้เปิด Console ค้างไว้ (203 ข้อความ) มี NC diagnostic ยิง log ตลอด และมีหน้าต่างตายค้างจอ — อ่านเป็น **"พื้น"** ถ้าพื้นผ่าน build ยิ่งผ่าน

---

## C06-PEN-1 · คอกสัตว์เดินทะลุได้ (2026-12-04) — ✅ **ปิดแล้ว owner ยืนยันผ่าน**

**เครื่องมือที่แก้ใน NC-DIAG-1 เจอของจริงทันที** — owner อ่าน log รอบใหม่แล้วเห็น:

```
[NC] Placed_AF001_fb87bf56 c=(3.48, 6.18) vis=(3.50, 3.50) tag='Untagged' block=<none> add=False
```

`block=<none>` บนอ็อบเจกต์ที่ **active อยู่จริง** = **C06 ช่องที่ 3** (`Placed_*` ต้องมี solid ทันทีที่วาง รวมที่โหลดจากเซฟ) ซึ่งรอบก่อน ๆ พิสูจน์ไม่ได้เพราะ log เต็มไปด้วยของที่ปิดใช้งาน

### ตรวจก่อนแก้ — พบว่า "เดินเข้าได้" เป็นดีไซน์ ไม่ใช่ของลืม

| หลักฐาน | |
|---|---|
| `WorldMovementObstacleColliderRules.ShouldAddSolidCollider` | มีบรรทัด**ยกเว้น** `LivestockPenWorldSlotsController` ไว้เฉพาะเจาะจง |
| collider ของคอก | `BoxCollider2D` **`isTrigger = true`** คลุมทั้ง sprite = โซน `[E] Enter pen` |
| ตำแหน่งสัตว์ | `PenWorldAnimal_0..3` ที่ **y = 5.87 กลางคอก** (คอกกิน y 4.43–7.93) |
| การลูบ/ให้อาหาร | collider สัตว์เป็น trigger ขนาด ≈ ตัวผู้เล่น → **ต้องเดินไปทับตัวสัตว์** |

→ **ถ้าทำให้คอกตันทั้งก้อน จะลูบ/ให้อาหารสัตว์ไม่ได้อีกเลย** และ blast radius ชน `[E] Enter pen` ที่เพิ่งปิดไปใน BARN-VIT-1

**แจ้ง owner ก่อนแก้ตามกฎ** → owner เลือก **"ตันเฉพาะรั้ว เว้นช่องประตู"**

### ที่ทำ — ไฟล์ใหม่ล้วน ไม่แตะระบบเดิมสักไฟล์

| ไฟล์ | |
|------|---|
| `Farm/LivestockPenFenceRules.cs` | **ใหม่** — เรขาคณิตล้วน เทสได้ · คำนวณรั้ว 5 ชิ้น (บน/ซ้าย/ขวา/ล่างซ้าย/ล่างขวา) |
| `Farm/LivestockPenFenceColliderBridge.cs` | **ใหม่** — สร้างลูกเป็น `PenFence/PenFenceRail_*` tag `Solid` non-trigger |
| `Farm/LivestockPenFenceInstallHost.cs` | **ใหม่** — สแกนทุก 0.5 วิ ติดรั้วให้คอกทุกอัน |
| `Tests/Editor/LivestockPenFenceV9Tests.cs` | **ใหม่** — 8 เทส |

**ไม่แตะ** `WorldMovementObstacleColliderRules` (ไฟล์กติกาที่ใช้ร่วมกันทั้งเกม) · **ไม่แตะ** `BuildingSystem` · **ไม่แตะ** trigger เดิมของคอก

### ประตูอยู่ตรงไหน — ไม่ได้เลือกเอง

`LivestockBarnEntrancePortalBridge` วาง `BarnEnterPortal` ไว้ที่ **ขอบล่าง** (`y = -0.38 × สูง`) กว้าง `clamp(กว้าง × 0.55, 1.1, 2.2)` อยู่แล้ว

รั้วจึง**เว้นช่องตรงนั้นพอดี** ใช้สูตรเดียวกัน — เดินเข้าประตู = ทับ portal = ขึ้น `[E] Enter pen` พอดี · **มีเทสผูกสูตรทั้งสองไว้** ถ้า portal ย้ายหรือเปลี่ยนขนาด เทสแตกทันที

### ทำไมใช้การสแกน ไม่ใช่ hook ตอนวาง

§20.4 สั่งว่าต้องมี solid **ทั้งตอนเพิ่งวางและตอนโหลดจากเซฟ** · การสแกนไม่ต้องแก้ `BuildingSystem` และไม่พลาดเส้นทางสร้างคอกทางอื่นที่อาจมีอยู่

### รอบเทสที่ 1 (2026-12-04) — เข้าคอกไม่ได้ · เจอ 2 เรื่อง

owner รายงาน "กด E แล้วเข้าคอกไม่ได้" ขึ้นป้าย **`[E] Interact`** ไม่ใช่ `[E] Enter pen`

ป้ายมาจาก `InteractionHintLabelRules.ResolveLabel` ซึ่งอ่าน `owner.GetType().Name` → ตัวที่ชนะคือ `LivestockPenWorldAnimalInteract` (ไม่มีคำว่า "LivestockBarn" จึงตกไปที่ default) **ไม่ใช่** `LivestockBarnEntrance` → แปลว่า**ไปไม่ถึง portal**

#### ① ข้อบกพร่องจริงในโค้ด — ประตูกับ portal อ้างอิงคนละระบบพิกัด

| | อ้างอิงจาก |
|---|---|
| `BarnEnterPortal` | `localPosition = (0, -0.38 × สูง)` — **จุดกำเนิดของ pen root** |
| ช่องประตูเดิมที่ผมเจาะ | กึ่งกลาง `penBox.offset` — **กึ่งกลาง sprite** |

สองจุดนี้ตรงกันก็ต่อเมื่อ pivot ของ sprite อยู่ที่จุดกำเนิดพอดี · **แก้แล้ว** — ช่องประตูยึดตำแหน่ง portal และ stub ซ้าย/ขวาวิ่งจากมุมของตัวเองมาหาประตู (กว้างไม่เท่ากันได้)

**เทสเดิมเป็นส่วนหนึ่งของปัญหา** — ผูกแค่*สูตรความกว้าง* ไม่ได้ผูก*ตำแหน่ง* จึงผ่านทั้งที่ของจริงอาจอยู่คนละที่ · ตอนนี้เลื่อน rect 5 ค่าแล้วยืนยันว่าประตูยังคร่อม portal ทุกครั้ง

#### ② สาเหตุที่น่าจะจริงกว่า — รั้วมองไม่เห็น

ไล่พิกัดที่ owner เดินจาก log (คอกกิน x 1.73–5.23 · y 4.43–7.93):

```
(0.40, 1.14) → (0.80, 5.06) → (0.80, 8.18)     ขึ้นด้านซ้าย  ห่างรั้ว 0.93
(1.20, 8.82) → (3.92, 8.82) → (5.68, 8.42)     ข้ามด้านบน   ห่างรั้ว 0.90
(6.08, 6.42) → (6.08, 4.55) → (6.08, 5.83)     ลงด้านขวา    ห่างรั้ว 0.85
```

**เดินวนรอบคอกแต่ไม่เคยแตะขอบล่างตรงกลางที่ประตูอยู่** · `blocked=False` ทุกจุดเพราะอยู่ห่างรั้วเกือบ 1 ช่องตลอด ไม่ได้แปลว่ารั้วไม่ทำงาน

> **แก้บันทึกของตัวเอง** — ตอนแรกผมสรุปว่า "ลูบหมูได้ = ข้อเสี่ยงผ่าน" **ผิด** ตอนลูบ owner อยู่ที่ `(6.08, 5.83)` ห่างหมูที่ `(5.01, 5.87)` **1.07 ช่อง = ลูบจากนอกคอก** trigger ของสัตว์เอื้อมออกมานอกรั้วอยู่แล้ว เรื่องนี้จึงไม่เคยเสี่ยง และหลักฐานนั้นไม่ได้พิสูจน์อะไร

**ปัญหาจริงของสิ่งที่ผมทำ: รั้วมีแต่ collider ไม่มีภาพ** ผู้เล่นต้องหาช่องที่มองไม่เห็นด้วยการเดินชนไปเรื่อย ๆ

#### ③ วาดรั้ว (owner เลือก)

| | |
|---|---|
| รูปกับ collider | รูปทรงอยู่ที่ `transform.localScale` ตัวเดียว · collider เป็นกล่องหน่วย → **เถียงกันไม่ได้เชิงโครงสร้าง** |
| ลำดับวาด | คอก `42` → **รั้ว `43`** → สัตว์ `44` · ไม่จมพื้น ไม่บังสัตว์ · เทสผูกตัวเลขข้ามทั้ง 3 ไฟล์ |
| art | 1×1 ขาวย้อมสีไม้ — placeholder วิธีเดียวกับที่ proxy สัตว์ใช้ |

**ตรงกับดีไซน์เดิม** — คอมเมนต์ใน `WorldMovementPlacedFootprintSolidBridge` เขียนเองว่า *"FP001 (walkable farm plot), **AF001 (own pen fence)** ... get nothing"* ระบบเดิมเว้นคอกไว้ให้ทำรั้วแยกอยู่แล้ว

### ✅ รอบเทสที่ 2 (2026-12-04) — **ผ่าน**

owner รายงานสั้น ๆ ว่า "เทส A · คอกสัตว์ (รอบ 2) ผ่าน"

สิ่งที่**อ่านได้จาก log ตรง ๆ** (แยกจากคำยืนยันของ owner เพื่อไม่ให้บันทึกเกินหลักฐานอีก):

| ข้อ | หลักฐาน |
|---|---|
| รั้วอยู่จริงและกันได้ | `near: [PenFenceRail_1 tag='Solid' solid=True d=0.43]` — rail มีชื่อ มี tag มี collider จริง |
| **ประตูเดินทะลุได้จริง** | รอยเดิน `(2.95, 4.26)` → `(2.95, 5.86)` = เข้าจาก**ขอบล่างกึ่งกลาง** ทะลุเข้ากลางคอก `blocked=False` — ช่องประตูคร่อม portal ตามที่ตั้งใจ |
| ลูบสัตว์ยังทำงาน | `You petted Pig! Bond Lv.1` · `You petted Chicken! Bond Lv.1` |
| BARN-VIT-1 ไม่ regress | `[C07] ... outdoor=True scene='Main'` — กลับ Main ได้ปกติ |

> **ขอบเขตของหลักฐาน** — 2 บรรทัด "petted" ใน log นั้นเกิดที่ y ≈ −3.9 ซึ่งอยู่คนละที่กับคอกนี้ (y 4.4–7.9) จึง**พิสูจน์ได้แค่ว่าการลูบยังทำงาน ไม่ได้พิสูจน์ว่าลูบจากข้างในคอก** — ข้อนั้นยืนบนคำยืนยันของ owner ที่เล่นเอง ซึ่งเป็นการ verify ของ manual test ตามปกติ บันทึกแยกไว้เพราะรอบก่อนผมเคยบันทึก pass ปลอมจากหลักฐานที่ไม่ได้พิสูจน์อะไรเลย

---

## TOOL-1 (กลับมา) · ปุ่มลัดชั้นดันเจี้ยน (2026-12-04)

**owner กด `Shift + /` ไม่ได้** — ผมบอกไปว่ามีปุ่มนี้โดยอ่านจากเอกสารแล้ว**ไม่ได้เช็กโค้ด** ความจริงคือ:

```
4bab599  Temporary floor-skip hotkey, to be deleted after the deep floors are checked
88385a7  Delete TOOL-1 and bring the status files up to date    ← ถูกลบตามที่ owner สั่งเอง
```

เอกสารยังเขียนไว้เหมือนยังมี **เป็นความผิดของผมที่อ้างอิงเอกสารโดยไม่ตรวจโค้ด** — บันทึกไว้เพื่อไม่ให้ซ้ำ

**owner อนุมัติให้เอากลับมา** → กู้ไฟล์เดิมจาก `88385a7^` ตรง ๆ ไม่เขียนใหม่ · API ที่มันเรียก (`DungeonFloorAscendAuthority.TryAscendViaStairs` / `TryDescendViaStairs` / `DungeonFloorAscendRules.MaxFloor`) **ตรวจแล้วยังอยู่ครบ**

| ปุ่ม (กด Shift ค้าง ในซีน Dungeon เท่านั้น) | ผล |
|---|---|
| `Shift + .` | ลงลึก 1 ชั้น |
| `Shift + ,` | ขึ้น 1 ชั้น |
| `Shift + /` | ไปชั้น 10 ทันที |

**ยังลบง่ายเหมือนเดิม** — `#if UNITY_EDITOR` ทั้งไฟล์ ไม่มีใครอ้างถึง ลบ 2 ไฟล์ (+ .meta) จบ · **วัดเฟรมเรตเสร็จแล้วบอกได้ ผมลบให้**

### owner เลือกเก็บไว้ (2026-12-04, หลังวัด PERF-1 เสร็จ)

แผนเดิมคือลบทิ้งหลังวัดเสร็จ — **owner เลือกเก็บไว้แทน** ด้วยเหตุผลตรง ๆ ว่ามันเพิ่งถูกลบไปครั้งหนึ่งแล้วต้องกู้กลับมาภายในสัปดาห์เดียว และงานข้างหน้า (§16.3 simulation 7/30/90 วัน) อาจต้องเข้าชั้นลึกอีก

**สถานะยังเหมือนเดิม: ของชั่วคราว** ไม่ได้เลื่อนขั้นเป็นของถาวร · `#if UNITY_EDITOR` ยังครอบทั้งไฟล์ หลุดไป build ผู้เล่นไม่ได้แม้ลืม · สั่งเมื่อไร ลบ 2 ไฟล์ (+ .meta) จบเหมือนเดิม

---

## C11 · Hero City Defense — **ยกเลิก ไม่ทำ** owner ตัดสิน (2026-12-04)

**owner ถามเองว่า "เหมือนมีเรื่องค้างอยู่อีก ฮีโร่ปะ"** → ไล่โค้ดแล้วเจอว่าเรื่องนี้ไม่ใช่งานที่ค้าง แต่เป็น**งานที่ไม่ควรทำ**

### สิ่งที่เจอ — ผู้เล่นกดไม่ได้ตั้งแต่แรก

| หลักฐาน | |
|---|---|
| ปุ่มใน `HeroManagementPanel` | `swapButton` · `berserkerButton` · `guardianButton` · `traderButton` — **ไม่มีปุ่มมอบหมายป้องกันเมือง** |
| `HeroManagementPanel.SetCityDefense()` | **ไม่มีใครเรียก** ไม่มีปุ่มผูก |
| `HeroRosterSystem.AssignHeroToCityDefense()` | ผู้เรียกมีแค่ **เทส 2 ตัว** |
| `GetCityDefenseHeroes()` | ผู้เรียกมีแค่เทส |

→ ธง `assignedToCityDefense` **ตั้งค่าไม่ได้ในเกมจริง** ตั้งได้เฉพาะในเทส

### เจตนาของระบบ — owner อธิบายเอง และโค้ดยืนยันตรงกัน

> *"ผู้เล่นสามารถเลือกฮีโร่ได้ 1 ตัว แต่สลับได้ มีคูลดาวน์ · ฮีโร่นำมาเล่นแทนตัวละครหลักได้จริง ทำฟาร์มได้ ลงดันได้ ปกป้องเมืองได้ ทำทุกอย่างเหมือนตัวละครหลัก · สเตตัสแต่ละอาชีพต่างกัน"*

```
SaveSystem.cs:319   playerStats.SetPlayerHeroId(roster.ActiveDungeonHeroId)
PlayerCombat.cs:67  heroRoster.GetActiveHeroCombatMultiplier()
```

**ฮีโร่ที่เลือก = ตัวละครที่เล่นจริง** · README เขียนไว้เองว่า *"player-first control (single hero focus), with UI guidance replacing mandatory multi-hero assignment flows"*

### ทำไมแผน §8.5 ใช้ไม่ได้

`Master_Plan_V9_rev76 §8.5` เขียนบนโมเดล **"ฮีโร่สำรองสูงสุด 3 ตัวยืนเฝ้ากำแพง ลด siege damage เพดาน 20%"** และสั่งให้**ตัดตัวที่ผู้เล่นควบคุมอยู่ออก** จากการนับ

เกมที่เล่นทีละตัวจึงไม่เหลือใครให้นับ — **สูตรนี้ให้ 0% เสมอ** ไม่ว่าจะทำ UI เพิ่มหรือไม่ · §8.5 เป็นของ**ดีไซน์ multi-hero เดิม** ก่อนเปลี่ยนมาเป็น single hero

### คำตัดสินของ owner

**"ปกป้องเมือง" = ผู้เล่นไปตีบอสเอง ไม่มีตัวเลขลดอัตโนมัติ**

→ **ถอนงาน C11 ออกทั้งก้อน** `main` ไม่มีโค้ดส่วนนี้ · เก็บไว้ที่ branch `wip/v9-hero-city-defense-garrison` (ไฟล์ใหม่ 3 · เทส 24 · EditMode 1648/1648 · PlayMode 50/50 ตอนที่ถอน) เผื่อวันหน้าดีไซน์เปลี่ยนกลับ

### บันทึกความผิดพลาดของผมไว้กันซ้ำ

**ผมบอก owner ให้ไปกด "หน้าฮีโร่ → มอบหมายฮีโร่ป้องกันเมือง" ทั้งที่ไม่มีปุ่มนั้น** — เห็นเมธอด `SetCityDefense` แล้วสรุปว่าผู้เล่นเข้าถึงได้ โดยไม่ตามไปดูว่ามีใครเรียกมัน **ซ้ำรอยเรื่อง `Shift + /` ที่บอกว่ามีทั้งที่ถูกลบไปแล้ว**

และ**ลงมือทำตามแผนโดยไม่ถามเจตนาก่อน** ทั้งที่กฎข้อ 2 เขียนว่า *"ตรวจเจตนาของระบบก่อน ไม่สรุปจากโค้ด"* — แผนเป็นเอกสาร ไม่ใช่เจตนาปัจจุบันของเจ้าของ

### ⚠️ ของที่ยังค้างอยู่จริงจากเรื่องนี้ — ต้องขออนุมัติก่อน

ธง `assignedToCityDefense` ยังอยู่ในโค้ดและยัง**เซฟลงไฟล์เซฟ** ทั้งที่ไม่มีใครใช้ · `HeroSwapPanel` ยังโชว์ `City defense (no effect on raids yet)` ใต้ชื่อฮีโร่ที่ติดธง (ซึ่งติดได้แค่ในเทส จึงไม่โผล่ในเกมจริง)

การลบธงต้องแก้ **`HeroRosterSystem.cs` 🔒 ไฟล์ล็อก** (4 จุด) + `GameSaveFile.cs` (รูปแบบเซฟ) + `HeroInstanceState.cs` + UI + เทส — **ยังไม่ทำ รอ owner อนุมัติไฟล์ล็อกเป็นรายครั้ง**

---

## §9.2 · รายได้อาคารไม่คูณตัวคูณ (2026-12-04) — ✅ ต่อสายแล้ว ⏳ รอเทสในเกม

**งานแรกภายใต้ feature freeze** — เป็นการ**ต่อสายระบบที่มีอยู่** ไม่ได้เพิ่มระบบใหม่

### ปัญหา — อัปเกรดเมืองแล้วอาคารตัวเองไม่ได้อะไรเลย

รายได้อาคารมี **2 เส้นทาง จ่ายอาคารคนละชุด**:

| | เส้นที่ 1 `TickIncome()` | เส้นที่ 2 `TickBuildingDbDailyIncome()` |
|---|---|---|
| อาคารชุดไหน | **อาคารเมือง** `CityBuildingSystem` (CSV) | **อาคารที่ผู้เล่นวางเอง** `BuildingSystem` + `BuildingDB.json` |
| ตัวคูณ | ✅ delinquency × happiness × water | ❌ **จ่ายแบน ไม่คูณอะไรเลย** |

→ ผู้เล่นจ่ายเงินอัปเกรด tier เมือง หรือทำให้ชาวเมืองมีความสุข **แล้วรายได้อาคารที่ตัวเองวางไม่ขยับสักบาท** · คอมเมนต์ `VERIFY` คาอยู่ในโค้ดมานาน

### ตัวคูณทั้ง 4 มีของจริงอยู่แล้ว — ไม่ได้ประดิษฐ์ใหม่สักตัว

| §9.2 | โค้ดที่มีอยู่ | ช่วงค่าจริง |
|---|---|---|
| `tierMult` | `CityBuildingSystem.GetPassiveIncomeMultiplier()` ← `BuildingBuffs.csv` | 1.0 – ~1.8 |
| `happinessMult` | `CityScoreManager.GetPassiveIncomeMultiplier()` ← `BuildingRules.json` `sentimentBands` | **0.9 / 1.0 / 1.1 ตรงกับแผนเป๊ะ** |
| `serviceFactor` | `UtilityUbServicesAccessBridge.GetResidentialRevenueMultiplier()` | 1.0 / 1.05 / 1.1 |
| `delinquencyFactor` | `CityBuildingSystem.GetDelinquencyPenaltyMultiplier()` | 1.0 → **0.0** |

`sentimentBands` ในไฟล์ตรงกับที่แผนเขียนทุกช่วง (Happy 80–100 ×1.1 · Neutral 50–79 ×1.0 · Unhappy 20–49 ×0.9 · Riot 0–19 ×0.9 + blockProduction) — **ไม่ต้องแปลงอะไร เรียกใช้ได้เลย**

### ทำไมไม่รวม 2 เส้นเป็นเส้นเดียว

owner ถามตัวเลือกนี้ไว้ — **ไม่ควรรวม**

| | |
|---|---|
| มันจ่ายอาคารคนละชุด | ไม่ใช่งานซ้ำซ้อน · รายงาน **D05** ตรวจแล้วว่ารหัสอาคารไม่ทับกัน instance เดียวจ่ายแหล่งเดียว |
| รวม = blast radius กว้าง | ต้องแตะทั้งระบบเมืองและระบบวางอาคาร ซึ่งทั้งคู่ผ่านเทสแล้ว |
| แผน §9.2 เขียนสูตรให้เส้นที่ 2 โดยเฉพาะ | |

### ที่ทำ

| ไฟล์ | |
|---|---|
| `City/BuildingDbIncomeMultiplierRules.cs` | **ใหม่** — คณิตศาสตร์ล้วน ไม่พึ่ง Unity |
| `City/PassiveIncomeSystem.cs` | แก้ **เฉพาะจุดจ่ายเงิน** — อ่านตัวคูณวันละครั้งตาม "แต่ละตัวคูณใช้ครั้งเดียว" |
| `Tests/Editor/BuildingDbIncomeMultiplierV9Tests.cs` | **ใหม่** — 15 เทส |

**ไม่แตะไฟล์ล็อก** · ไม่แตะเส้นที่ 1 · ไม่แตะ `BuildingSystem` · ไม่แตะรูปแบบเซฟ

### ตัดสินใจไว้ 3 เรื่อง — บันทึกไว้เพราะเถียงได้

**① ซีนที่ยังไม่ wire ต้องจ่ายเท่าเดิมเป๊ะ**
ทุกตัวคูณ fallback เป็น `1f` เมื่อระบบไม่มีในซีน → **เทสเดิม 1628 ตัวไม่แตกสักตัว** ยืนยันว่าไม่ได้เปลี่ยนพฤติกรรมของอะไรที่ทำงานอยู่แล้ว

**② ติดหนี้ 10 วัน = รายได้อาคารเป็น 0**
`GetDelinquencyPenaltyMultiplier()` = `Clamp01(1 − วัน × 0.1)` **แรงมาก แต่ตั้งใจ** — เส้นที่ 1 ทำแบบนี้มาตลอด ถ้าเส้นที่ 2 ใจดีกว่าจะกลายเป็นหนี้ 2 มาตรฐานในเกมเดียว · ผู้เล่นยังมีรายได้จากฟาร์ม/ดัน/ขายของ จึงไม่ softlock
> ⚠️ **ข้อนี้ §16.3 ต้องจับตา** — เกณฑ์ "ไม่มี softlock" ต้องยืนยันว่าหนี้ยาวแล้วยังกู้สถานการณ์กลับได้

**③ ใส่เพดานรวมไว้ที่ ×4**
ค่าสูงสุดที่เป็นไปได้จริงคือ ~2.2 (1.8 × 1.1 × 1.1) · เพดานมีไว้กัน**แถว CSV ที่พิมพ์ผิด** ไม่ให้ทำเศรษฐกิจหลุดช่วงที่ §16.3 จะวัด

### ผลที่ควรเห็นในเกม

| สถานการณ์ | RS003 (1,800/วัน) ได้ |
|---|--:|
| เมืองเปล่า ไม่มีอะไร | 1,800 |
| ชาวเมืองมีความสุข | 1,980 |
| ชาวเมืองไม่พอใจ | 1,620 |
| เมือง tier 3 + สุข + น้ำ tier 3 | **3,920** |
| ติดหนี้ 5 วัน | 900 |
| ติดหนี้ 10 วัน | **0** |

### ⏳ เหลือ: เทสในเกม

~~1. วางอาคาร RS001–003 แล้วปล่อยผ่านวัน → ดู ledger ว่าได้ `BuildingIncome_RS00x`~~
~~2. อัปเกรด tier เมือง → รายได้ต่อวันต้องเพิ่มขึ้น~~
~~3. ทำให้ชาวเมืองไม่พอใจ → รายได้ต้องลดลง~~
~~4. ติดหนี้หลายวัน → รายได้อาคารต้องลดลงตามวัน และถึง 0 ที่ 10 วัน~~
~~5. AM007 ยังโชว์ toast กลางคืนปกติ~~

> **ยกเลิก 5 ข้อข้างบน — ผิด 3 จุด** (ตรวจ UI ทั้งเส้นทาง 2026-12-04 หลัง owner ถามว่า
> "ที่ให้เทสเนี่ย มีโค้ดครบแล้วหรอ") ใช้ **`Doc/Dev/Playtest_V9_92_Building_Income.md`** แทน

### §9.2-WIRE · เหตุผลที่วิธีเทสเดิมใช้ไม่ได้

**ผิดจุดที่ 1 — ข้อ 2 และ 4 เป็นไปไม่ได้เลย: ฟิลด์ไม่ถูกต่อในซีน**

`PassiveIncomeSystem.cityBuildingSystem` เป็น null ตลอดใน `Main.unity` หลักฐาน 4 ชั้น:

| เช็ก | ผล |
|---|---|
| `Main.unity` → GameBootstrapper | `passiveIncome: {fileID: 0}` · `city: {fileID: 0}` ว่างทั้งคู่ |
| grep guid `CityBuildingSystem` ทุก `*.unity` / `*.prefab` | ไม่อยู่ที่ไหนเลย |
| `GameBootstrapper:156` | `passiveIncome?.Initialize(ledger)` — ส่งแต่ ledger ไม่เคยส่ง city |
| `PrototypeImplementationTool:330` | ต่อ `bootstrapper.passiveIncome` แต่ไม่เคยต่อ `passiveIncome.cityBuildingSystem` |

ผล: `TickIncome()` return ที่ null check → **ทาง CSV passive income ไม่จ่ายเลยแม้แต่บาทเดียว** ·
`TickBuildingDbDailyIncome()` ได้ `tierMultiplier = 1` และ `delinquencyFactor = 1` →
**อัปเกรดเมืองและค้างหนี้ไม่มีผลต่อรายได้** เหลือทำงานจริงแค่ happiness + water service

**ซ่อมแล้ว**: เพิ่ม fallback lookup ใน `PassiveIncomeSystem.cs` (ไฟล์ไม่ล็อก) ตามที่ AGENTS.md
กำหนด "Add fallbacks for missing scene references" และตามรูปแบบที่ `EconomyDashboard` ใช้อยู่แล้ว
ไม่แตะ `GameBootstrapper.cs` ซึ่งเป็นไฟล์ล็อก

**ทำไมเทส 1,643 ตัวจับไม่ได้** — ทุกตัวที่แตะระบบนี้ inject ฟิลด์ด้วย reflection ก่อน
(`Am007DailyIncomeV9Tests.SetUp:46`) เทสที่ยื่น dependency ให้โค้ดเอง ค้นไม่เจอว่าไม่มีใครยื่นให้จริง
→ เทสใหม่ `PassiveIncomeCityWiringV9Tests` **ตั้งใจไม่ inject** สร้างระบบแบบเดียวกับที่เกมสร้าง

**ผิดจุดที่ 2 — ข้อ 1 จะได้รายได้ศูนย์: ติดแบนด์ Riot**

sentiment = ค่าเฉลี่ยของอาคารที่วางทุกหลัง + โบนัส EcoCity 5 แต้มเมื่อ netCarbon ≤ 0
RS001+RS002+RS003 → (5+8+15)/3 + 5 = **14.3** → ต่ำกว่า 20 → แบนด์ Riot มี `blockProduction: true`
→ `TickBuildingDbDailyIncome` return 0 ทั้งก้อน
(ยังไม่นับว่า RS003 ราคา 50,000 และต้องเลเวล 6 — เริ่มเกมมี 15,000)

ชุดที่ใช้ได้จริง: **SE003 ×1 → +WT001 ×1 → +WT001 ×9** ให้ 30% / 57.5% / 80% = ×0.9 / ×1.0 / ×1.1
ทำให้รายได้ SE003 เดินเป็น **90 → 100 → 110** และเป็นบรรทัดเดียวใน ledger (WT001 income 0)

**ผิดจุดที่ 3 — ทั้ง 5 ข้อไม่ได้บอกว่าต้องหาเงินก่อน**

`DailySettlementCoordinator` จ่าย building income เฉพาะเมื่อ `realPlayDay == true` ซึ่งต้องมีรายได้จาก
`MarketSell` · `NpcShopSell` · `NpcShopHeroBagSell` · `DungeonClear` · `RaidClear` · `BossDrop`
รวม **≥ 150 ทอง** ในวันนั้น (`ActivePlayDayTracker.ActiveDayIncomeThreshold`)
**วางอาคารแล้วนอนเลย = ไม่ได้เงินสักบาท** และ Console จะบอกตรง ๆ ว่า `realPlayDay=False`

### §9.2-UI · แดชบอร์ดที่มีอยู่จริง (ตอบคำถาม owner)

| ปุ่ม | แผง | เงื่อนไข | โชว์อะไร |
|---|---|---|---|
| `C` | `CityDashboardPanel` | ไม่มีเลย สร้างตัวเองด้วย `RuntimeInitializeOnLoadMethod` | City Happiness % · Net Carbon · Today P&L · Balance · Day |
| `L` | `EconomyDashboard` | **Day 3** (หรือ Phase 3 / Phase 2+§U-A) ถ้าล็อกมีกล่องบอก | Balance · Income/Expense today · Daily P&L + sparkline · ไทล์ Consumption/Production/**Happiness %**/Tourism/Taxes · Maintenance · **Delinquency: N day(s)** · Loan · City buffs · Alerts · History |

ทั้งสองแผง**สร้าง UI ด้วยโค้ดตอนรันไทม์** ไม่พึ่ง prefab หรือ wiring ในซีน — ต่างจากเคส C11 ที่ไม่มีปุ่มจริง

**ไม่มี UI ที่โชว์**: ตัวคูณ §9.2 ทั้ง 4 ตัวเป็นเลข (grep `GetPassiveIncomeMultiplier` → ไม่มีไฟล์ UI เรียกเลย) ·
`BuildingIncome_<id>` รายอาคาร (มีแต่ยอดรวม) · ช่อง "City buffs" คือ buff อาคาร Amusement **ไม่ใช่** tier multiplier

⚠️ `CityDashboardPanel.RefreshStats()` ถูกเรียกตอนเปิดครั้งเดียว — ต้องปิดเปิดใหม่ตัวเลขจึงอัปเดต

### §9.2-PT1 · ผลเทสในเกมรอบ 1 (2026-12-04)

| ข้อ | ผล | หลักฐาน |
|---|---|---|
| กด `C` → แผงขึ้น มี City Happiness | ✅ ผ่าน | `City Happiness: 11%` · `Net Carbon: 0` · `Balance: 1367 gold` · `Day: 1` |
| กด `L` → แผงเศรษฐกิจขึ้น | ✅ ขึ้นจริง | เห็น Revenue trend · ไทล์ Consumption/Production/Happiness/Tourism · Taxes · Maintenance · History · `Loan: none` |
| วาง SE003 → หาเงิน ≥150 → รายได้เข้า | ❌ **ยังไม่ได้เริ่ม** | ดูด้านล่าง |

**ข้อ 3 ติด 3 อย่างพร้อมกัน**

1. Console: `[DailySettlement] day=11 realPlayDay=False` และ `day=14 realPlayDay=False`
   → ยังไม่ถึงเกณฑ์ 150 ทองจาก source ที่นับ (`Production 11367G` ที่เห็นบนแผงมาจากแหล่งที่ไม่นับ)
2. `Happiness 11%` → แบนด์ **Riot** → `blockProduction` ตัดรายได้อาคารทั้งหมดอยู่แล้ว
3. `Happiness` คงที่ 11% ตั้งแต่ day 1 ถึง day 14 → SE003 ยังไม่ได้วาง (ถ้าวางแล้วต้องเป็น ~20%)

### §9.2-UI2 · บั๊กแผง `L` ที่เจอจากการเล่นจริง — ซ่อมแล้ว

**ก. แผงล้นจอแนวตั้ง** `CanvasScaler` ตั้ง `ScaleWithScreenSize` แต่ไม่ได้ตั้ง `referenceResolution`
→ Unity ใช้ default 800×600 และ `matchWidthOrHeight = 0` (match width)
→ ใน Game view ที่กว้างแต่เตี้ย แผงสูง 640 ถูกขยายจนหัวข้อ · `Balance` · **`Income today`** · `Daily P&L` หลุดขอบบน
**`Income today` คือเลขที่ใช้วัด §9.2 โดยตรง — เทสจึงวัดผลไม่ได้เลย**
ซ่อม: `referenceResolution = 1920×1080` · `matchWidthOrHeight = 1` (match height)
แผง `C` ไม่เป็นเพราะใช้ `ConstantPixelSize`

**ข. ป้ายล่างทับกัน** `Loan` (+118 สูง 32) · `Delinquency` (+90 สูง 32) · `CityBuffs` (+108 สูง 56)
ซ้อนกันอยู่ในช่วงเดียวกัน → ซ่อมเป็น +140 / +110 / +70 / +22 สูง 26/26/48/40

เทสใหม่ `EconomyDashboardLayoutV9Tests` สร้างแผงจริงแล้ววัดสี่เหลี่ยม ไม่ใช่สแกน source
เพราะการทับกันเป็นคุณสมบัติของพิกัด ไม่ใช่ของบรรทัดโค้ด

### §9.2-BAL1 · คอกสัตว์หลังเดียวทำให้เมืองเข้า Riot — ⏸ พักไว้ (owner ตัดสิน 2026-12-04)

sentiment ของเมือง = **ค่าเฉลี่ย** ของอาคารที่วาง + โบนัส EcoCity 5 (`CityScoreManager.ComputeAverageSentimentScore`)

เซฟที่ใช้เทสมีอาคารที่นับแค่ **AF001 คอกสัตว์ตัวเดียว** (sentiment 6)
→ 6 + 5 = **11** พอดีเป๊ะกับที่แผงโชว์ (log ยืนยัน `Placed_AF001_fb87bf56/PenWorldAnimal_3`)
→ ต่ำกว่า 20 = แบนด์ Riot → `blockProduction: true` → **รายได้อาคารทั้งเมืองเป็นศูนย์**

ผู้เล่นที่เริ่มจากทำฟาร์ม/เลี้ยงสัตว์ก่อน จะเจออันนี้ทุกคนโดยไม่มีอะไรเตือน
(Power Station / Waste Center ไม่นับ เพราะอยู่คนละระบบ — ถ้านับด้วยจะยิ่งต่ำ)

**owner ตัดสิน**: ข้ามไปก่อน เทส §9.2 ให้จบก่อน แล้วค่อยกลับมาคุยตอน §16.3 รวมรอบเดียว
เป็นงาน CSV tuning (`sentiment` ของ AF001/FP001 ใน `BuildingDB.json` หรือขอบแบนด์ Riot ใน
`BuildingRules.json`) ไม่ใช่ระบบใหม่ — แต่กระทบเลขบาลานซ์ทั้งเกม จึงไม่แก้เดี่ยว ๆ

### §9.2-PT2 · ผลเทสในเกมรอบ 2 (2026-12-04)

| ข้อ | ผล | หลักฐาน |
|---|---|---|
| วาง SE003 | ✅ | `[MerchantExp] +10 from building_place:SE003` · `[BuildingPlacementMode] Confirm RMB world=(8.87, 3.23, 0.00)` |
| Happiness พ้น Riot | ✅ | `City Happiness: 20%` — ตรงกับที่คำนวณ (11 + 30) ÷ 2 = 20.5 → 20 |
| ขาย ≥150 ทอง | ✅ | `realPlayDay=True` (ถ้าไม่ถึงจะเป็น False) |
| `realPlayDay=True` | ✅ | `[DailySettlement] day=9 realPlayDay=True opex=64` |
| แผง `L` อ่านได้ครบ | ✅ | หัวข้อ · Balance · Income today · Expense · Daily P&L · Delinquency: 0 day(s) · City buffs · Alerts 4 บรรทัด — **การซ่อม layout ใช้ได้จริง** |
| SE003 จ่าย 90 จริงไหม | ⏳ | **ยังวัดไม่ได้** — ดู §9.2-DIAG |

`opex=64` = SE003 (40) + AF001 (24) ตรงเป๊ะ → ยืนยันว่า settlement มองเห็นอาคารทั้งสองหลัง

### §9.2-DIAG · ทำไมถึงยังวัดยอดรายได้อาคารไม่ได้ — เพิ่ม log แล้ว

เจอ 3 ชั้นที่บังตัวเลขอยู่:

1. **แผง `Day N Conclusion` ถ่าย snapshot ก่อน settlement**
   `SleepSequence.RunSequence()` ทำตามลำดับ: `today = ledger.GetTodaySummary()` → `cycle.AdvanceDay()`
   (ซึ่งเป็นจังหวะที่ `DailySettlementCoordinator.Settle` จ่ายรายได้) → `ShowSummary(today.GoldEarned ...)`
   → **`Gold earned: +0` จึงขึ้นเสมอ ไม่ว่าจะจ่ายหรือไม่จ่าย** ไม่ใช่หลักฐานว่า §9.2 พัง
2. **`Income today` ปนกับ SaveLoadSync** — `SaveSystem.cs:369` บันทึก
   `ledger.RecordIncome("SaveLoadSync", clampedGold - ledger.Gold)` ตอนโหลดเซฟ
   → เงินทั้งก้อนกลายเป็น "รายได้วันนี้" (เห็นได้จาก `Income today: 11489G` ≈ `Balance: 10225G`)
3. **ไม่มี UI หรือ log ของรายได้รายอาคาร** — `BuildingIncome_<id>` เข้า ledger แต่ไม่มีใครแสดง

**ซ่อม**: เพิ่ม `Debug.Log` 3 จุดใน `PassiveIncomeSystem.cs` (ไฟล์เดิม ไม่แตะที่อื่น)

```
[BuildingIncome] blocked - city sentiment (11%) is in the Riot band, so no building is paid today.
[BuildingIncome] factors tier=1.00 happy=0.90 water=1.00 debt=1.00
[BuildingIncome] SE003 base=100 x0.900 paid=90
```

บรรทัดแรกคือสิ่งที่ควรมีตั้งแต่รอบ 1 — ตอนนั้นได้ศูนย์แล้วไม่มีอะไรบอกว่าเพราะ Riot
log ออกวันละชุด และเฉพาะวันที่เป็น real play day เท่านั้น จึงไม่รก และใช้ดูตอนทำ §16.3 ได้ต่อ

### §9.2-UI3 · จุดเล็กที่เจอระหว่างทาง (ยังไม่แก้)

- **แผง `C` โชว์ `Day: 1` ตลอด** — แก้คำอธิบายแล้ว 2026-12-04 (รอบ 4)
  เดิมเขียนไว้ว่า "เฉพาะซีน CityIndoor ที่หา TimeSystem ไม่เจอ" — **ผิด** รอบ 4 เห็นในซีน `Main`
  ขณะ HUD เป็น `Day: 10` แปลว่าไม่เกี่ยวกับซีน
  เหตุจริง: **อ่านนาฬิกาคนละเรือน** — `CityDashboardPanel.cs:148` อ่าน `TimeSystem.CurrentDay`
  ซึ่งขยับจาก `TimeSystem.AdvanceHour()` เท่านั้น ส่วนการนอนขยับ `DailyCycleSystem.TotalDaysElapsed`
  ซึ่งเป็นตัวที่ HUD กับ settlement ใช้ → สองค่านี้ไม่เคยตรงกัน
  ⚙ **ยังไม่แก้ — อยู่นอกขอบเขต §9.2 รอ owner สั่ง** (แก้บรรทัดเดียว ในโฟลเดอร์ `UI/` ที่แก้ได้)
- **`gridW` / `gridH` ไม่ใช่ขนาดพื้นที่** — ใช้เป็นแค่ขนาดรูป
  `sizeHint = (gridW + gridH) × 0.12` (`BuildingPlacementMode.cs:251`, `BuildingSystem.cs:520`)
  ไม่มีการจองช่องหรือเช็กที่ว่างตามตาราง — เอกสารเทสเคยเขียนว่า "ใช้ที่ 4×4" ซึ่งผิด แก้แล้ว

---

### §9.2-LIFE · ระบบรายได้ตายเมื่อเปลี่ยน scene — ต้นเหตุจริงของ §9.2 (แก้แล้ว 2026-12-04)

**อาการ:** เทสรอบ 3 ผ่านทุกขั้น (`realPlayDay=True` · Happiness 20% · `opex=64`)
แต่ **ไม่มีบรรทัด `[BuildingIncome]` เลย** — คือโค้ดจ่ายเงินไม่เคยถูกเรียก ไม่ใช่คิดได้ 0

**ห่วงโซ่:** `GameBootstrapper.EnsureComponent` สร้างระบบเป็น GameObject รากลอย ๆ ที่ถูกทำลาย
ทุกครั้งที่ `LoadScene` แบบ Single · `BootstrapOrphanSystemParentFix` มีหน้าที่เก็บระบบเหล่านี้
ไปไว้ใต้ bootstrap ที่ DontDestroyOnLoad — **แต่เป็นบัญชีรายชื่อแบบเขียนมือ**

สิ่งที่ทำให้หายาก: component ที่ถูกทำลายแล้วเท่ากับ `null` ใน Unity เพราะฉะนั้น
`if (result.realPlayDay && passiveIncome != null)` ใน `DailySettlementCoordinator`
จึงข้ามขั้นจ่ายรายได้ทั้งก้อน **โดยไม่ log อะไรเลย** ขณะที่ `opex` ยังหักได้ตามปกติ

| ระบบ | DDOL | อยู่ในบัญชีเดิม | สถานะ |
|---|---|---|---|
| `BuildingSystem` | ✓ | ✓ | รอด → opex ทำงานตลอด |
| `DailyCycleSystem` | ✓ | ✓ | รอด → `[DailySettlement]` ยังพิมพ์ |
| `LedgerSystem` | ✗ | ✓ | รอด → เงินไม่หาย |
| `CityScoreManager` | ✓ | – | รอด → Happiness อ่านได้ |
| **`PassiveIncomeSystem`** | ✗ | ✗ | **ตาย → รายได้อาคารไม่เคยจ่าย** |
| **`CityBuildingSystem`** | ✗ | ✗ | **ตาย → tier/delinquency ค้างที่ 1 ตลอด** |

**แก้ไป 3 จุด (ไม่แตะไฟล์ที่ล็อก):**

1. `Assets/Scripts/Core/BootstrapOrphanSystemParentFix.cs` — เพิ่ม 2 บรรทัดเข้าบัญชี
2. `Assets/Scripts/City/DailySettlementCoordinator.cs` — ใส่ `else` ให้การข้ามขั้นจ่ายบอกเหตุออกมา
3. `Assets/Tests/Editor/BootstrapSystemSceneSurvivalV9Tests.cs` — เทส 4 ตัว ตรึงทั้งสองเรื่อง

**เทส:** EditMode 1658/1658 ✅

**⚙ รอ owner ตัดสิน — ระบบอื่นที่ตกหลุมเดียวกัน (ยังไม่แตะ):**
`CityFinanceSystem` กับ `DelinquencySystem` ก็ตายทุกครั้งที่เปลี่ยน scene เหมือนกัน
→ ขั้น (4) ของ settlement (ค่าซ่อม CSV · งวดหนี้ · วันค้างชำระ · Ape) ถูกข้ามเงียบ ๆ มาตลอด
การปลุกขึ้นมาเท่ากับเปิดหนี้/ค่าซ่อมให้เดินจริง ซึ่งเปลี่ยนเศรษฐกิจที่ owner เทสผ่านมาแล้ว
จึงยังไม่แตะ และน่าจะเหมาะกับ §16.3 ที่วัดเศรษฐกิจ 7/30/90 วันอยู่แล้ว

---

### §9.2-DONE · ✅ ปิดงาน §9.2 — ตัวคูณรายได้อาคาร ผ่าน runtime จริงแล้ว (2026-12-04 รอบ 4)

**เทสอัตโนมัติ:** EditMode **1658/1658** ✅ · PlayMode **50/50** ✅ (0 fail · 0 skip)

**เทสในเกมจริง — Console ซีน `Main` วันที่ 9:**
```
[BuildingIncome] factors tier=1.00 happy=0.90 water=1.00 debt=1.00
[BuildingIncome] SE003 base=100 x0.900 paid=90
[DailySettlement] day=9 realPlayDay=True opex=64
```

ตัวคูณทั้ง 4 ตัวถูกอ่านจากระบบที่เป็นเจ้าของจริงครบ:

| ตัวคูณ | ค่าที่ได้ | ที่มา | ถูกเพราะ |
|---|---|---|---|
| tier | 1.00 | `CityBuildingSystem.GetPassiveIncomeMultiplier()` | เมืองยังไม่อัปเกรด tier (ระบบมีชีวิตแล้วหลัง §9.2-LIFE) |
| happiness | 0.90 | `CityScoreManager.GetPassiveIncomeMultiplier()` | Happiness 20% = แบนด์ Unhappy |
| service (น้ำ) | 1.00 | `UtilityUbServicesAccessBridge` | SE003 หมวด Recovery ไม่ใช่ Residential |
| delinquency | 1.00 | `CityBuildingSystem.GetDelinquencyPenaltyMultiplier()` | ไม่มีหนี้ค้าง |

**กระทบยอดเงินได้ทั้งก้อน (ไม่ใช่แค่ log):**

| | ก่อนนอน | หลังนอน | ส่วนต่าง |
|---|---|---|---|
| Gold (HUD) | 305 | 331 | **+26** = รายได้อาคาร +90 − opex −64 |

แผง `L` ตรงกันทุกช่อง — `Income today 1595G` = 1367 + 138 (ขายของ) + **90** ·
`Expense today 1264G` = 1200 (ซื้อ SE003) + **64** · `Balance 331G` = 1595 − 1264

ตัวเลข 3 ที่ (Console · HUD · แดชบอร์ด `L`) พูดตรงกันหมด → เงินเข้า `LedgerSystem` จริง

**สรุป commit ของสาขา `feature/v9-building-income-multipliers`:**

| commit | เรื่อง |
|---|---|
| `ce7aad1` | ให้เมืองที่อัปเกรดมีผลต่ออาคารที่วาง |
| `5538ef1` | ต่อเมืองเข้ากับรายได้ที่มันควรคูณ (fallback resolver) |
| `80a3e7c` | ทำแดชบอร์ดให้อ่านออกพอจะใช้วัดผลได้ |
| `cbda398` | ให้แต่ละอาคารบอกว่าได้เงินเท่าไร และทำไมถึงไม่ได้ |
| `f8d1024` | ทำให้ระบบรายได้รอดข้าม scene (§9.2-LIFE — ต้นเหตุจริง) |

**งานที่ยังค้างไว้ รอ owner ตัดสิน:**
- §9.2-BAL1 — คอกสัตว์หลังเดียวดึงเมืองเข้า Riot (owner สั่งพักไว้ไปรวมกับ §16.3)
- §9.2-LIFE — `CityFinanceSystem` / `DelinquencySystem` ตกหลุมเดียวกัน ยังไม่ปลุก
- §9.2-UI3 — แผง `C` โชว์ `Day: 1` เพราะอ่านคนละนาฬิกากับ HUD

---

### §9.2-FU · ✅ ปิดงานสาขา `feature/v9-92-followups` — ของค้าง 3 ข้อจาก §9.2-DONE (2026-12-04 รอบ 5)

ของค้างทั้ง 3 ข้อที่ §9.2-DONE บันทึกไว้ เก็บครบแล้ว ผ่าน runtime จริงทั้งหมด

| ข้อค้างเดิม | commit | ยืนยันในเกม |
|---|---|---|
| §9.2-UI3 — แผง `C` อ่านคนละนาฬิกากับ HUD | `33bd52e` | HUD `Day: 10` · แผง `Day: 10` · นอนแล้วเป็น `Day: 11` ทั้งคู่ |
| §9.2-LIFE — `CityFinanceSystem` / `DelinquencySystem` ยังไม่ปลุก | `b58a146` | `[CityFinance] day=10 overdue=0 loanDebt=0 installment=0 unpaidUpkeep=0` |
| ขั้นการเงินเงียบจนเทสไม่ได้ | `5164941` | Gold 454 − 64 = **390** เป๊ะ = หัก opex อย่างเดียว ไม่มีอะไรหักเกิน |

**เรื่องที่ต้องบันทึกไว้ให้ชัด — ทำไม `b58a146` ต้องมี `5164941` ต่อท้าย**

เซฟที่ owner ใช้เทสไม่มีหนี้และไม่มีอะไรปลดล็อก ผลที่ถูกต้องของการปลุก `CityFinanceSystem` จึงคือ
**ไม่มีเลขไหนขยับ** ซึ่งหน้าตาเหมือนตอนที่มันยังตายอยู่เป๊ะ — เป็นการแก้ที่ยืนยันไม่ได้
`5164941` จึงใส่ log ให้ขั้นนั้นประกาศตัวเลขตัวเองออกมา เพื่อให้แยกสองกรณีนี้ออกจากกันได้

> บทเรียนเดียวกับ §9.2-LIFE: **"ระบบตาย" กับ "ระบบทำงานแล้วผลเป็นศูนย์" ต้องแยกจากกันได้ด้วยตา**
> ไม่ใช่ด้วยการเดา ถ้าแยกไม่ได้ ก็เทสไม่ได้ และบั๊กจะซ่อนได้นานเท่าที่มันอยากซ่อน

เทส: EditMode **1670/1670** ✅ · PlayMode **50/50** ✅

---

### §9.2-WARP · 🔴 วาร์ปกลับจากศูนย์การค้าแล้วเด้งเข้าห้องนอน — แก้แล้ว (owner เจอ 2026-12-04 รอบ 5)

**อาการ:** กดวาร์ปเข้าศูนย์การค้า แล้วกดออกกลับมา `Main` ตัวละครถูกลากเข้าไปอยู่ในห้องนอนในบ้าน
ทั้งที่เดินออกจากบ้านมานานแล้ว

**ไม่ใช่บั๊กใหม่ และไม่ได้เกิดจากงาน §9.2** — ไฟล์ทั้ง 5 ตัวในสายนี้ไม่มีตัวไหนอยู่ใน commit ของ
สาขานี้หรือสาขา §9.2 เลย แก้ล่าสุดที่ `ee3092f` / `30e8a58` ซึ่งเก่ากว่างาน §9.2 ทั้งหมด

**ต้นเหตุ: อายุของ pending restore ไม่ใช่ตัว restore**

`PlayerPositionPendingRestoreBridge` มีเมธอด `ClearPending()` เขียนไว้ครบ แต่
`TryApplyNowIfSceneReady()` **ไม่เคยเรียกมันหลังใช้งานสำเร็จ** ธงจึงค้างติดอยู่ทั้ง session

| # | เกิดอะไร | ที่ไหน |
|---|---|---|
| 1 | นอน (นอนบนเตียง = อยู่ในบ้าน) → เซฟบันทึก `playerInsideProceduralHouse = true` | `SleepMainSaveInvoker` → `CaptureForSaveQuit()` |
| 2 | โหลดเกม → ตั้ง pending แล้วใช้ไปหนึ่งครั้ง **ถูกต้อง** | `PlayerPositionGameSaveWireBridge:69-70` |
| 3 | แต่ `s_hasPending` / `s_insideHouse` **ยังเป็น true ค้างอยู่** | ← **ต้นเหตุ** |
| 4 | เดินออกจากบ้าน — ไม่มีใครเขียนเซฟใหม่ ธงในหน่วยความจำยังเดิม | — |
| 5 | วาร์ปไปศูนย์การค้า → เก็บแปลงฟาร์มไว้ก่อน `Main` ถูก unload | `WorldFarmTileSaveBridge.StashRuntimeTilesForSceneReturn()` |
| 6 | กลับมา `Main` → คืนแปลงฟาร์ม **แล้วเรียก `TryApplyNowIfSceneReady()` ต่อท้าย** | `WorldFarmTileSaveBridge:106` |
| 7 | pending ยังค้าง + scene = Main + `s_insideHouse` ยัง true → **ลากกลับเข้าห้องนอน** | `PendingRestoreBridge:71-87` |

เส้นที่ข้อ 6 ใช้ มีคอมเมนต์ในโค้ดบอกไว้เองว่าทำมาเพื่อวาร์ปแบบนี้:
*"Session stash before Main unloads (commerce hub / forest warp) — restored on return without full save."*
ตรงกับที่ owner กดเป๊ะ

**หลักฐานจาก Console ของ owner** — บรรทัดฟาร์มมาก่อนบรรทัดบ้านติดกันเลย:
```
15:44:30  [Farm] FarmInteraction registered with InteractionManager
15:44:31  [HouseInteriorManager] Resumed procedural house interior from save.
15:44:31  [C07] ... scene='Main' insideHouse=True
```

**ทำไมเพิ่งเจอ:** ต้องครบ 3 เงื่อนไขพร้อมกัน — นอนในบ้าน (เซฟติดธง) + เดินออกจากบ้าน +
วาร์ปออกแล้วกลับ รอบเทสก่อน ๆ นอนแล้วจบรอบเลย ไม่ได้วาร์ปต่อ

**ที่แก้:** ให้ `TryApplyNowIfSceneReady()` เรียก `ClearPending()` หลัง apply สำเร็จ ทั้ง 3 ทางออก
— +10 บรรทัด ไฟล์เดียว ไม่แตะไฟล์อื่นในสาย

เส้นทางที่ `return false` (scene ยังไม่พร้อม / ยังไม่มี `PlayerStats`) **ไม่ถูกเคลียร์** เพราะนั่นคือ
เหตุผลที่ bridge นี้มีอยู่ตั้งแต่แรก — restore ต้องรอ scene ของตัวเองมาถึง

**ตรวจแล้วว่าไม่กระทบใคร:** `PlayerPositionPostSaveLoadRestoreBridge.RestoreAfterDelay` เรียกเมธอดนี้
ด้วย แต่มันเก็บ `s_*` ของตัวเองแยกและทำ restore เองต่อ จึงไม่ได้พึ่ง state ของ pending bridge
· เทสเดิม `PlayerPositionSaveBridgeTests` ยังผ่านทั้ง 2 ตัว ไม่ต้องแก้เทสแม้แต่บรรทัดเดียว

**เทสใหม่ 4 ตัว + พิสูจน์ว่าเทสจับบั๊กได้จริง** (`PlayerPositionPendingRestoreSpentOnceV9Tests`)

รันเทสใหม่บนโค้ด **ก่อน**แก้ เพื่อยืนยันว่าไม่ใช่เทสที่ผ่านเปล่า ๆ:

| เทส | ก่อนแก้ | หลังแก้ | ตรึงอะไร |
|---|---|---|---|
| `ReturningToMain_CannotReapplyTheBedroomRestore` | 🔴 Failed | ✅ | บั๊กของ owner ตรง ๆ — เรียกครั้งที่ 2 ต้องไม่ทำอะไร |
| `AnOutdoorMainRestore_IsAlsoSpentByItsApply` | 🔴 Failed | ✅ | restore นอกบ้านมีอายุเดียวกัน และยังย้ายตัวละครได้ |
| `ARestoreForASceneThatIsNotLoadedYet_StaysArmed` | ✅ | ✅ | **กันผมเคลียร์เกิน** — restore ที่ scene ยังไม่มาต้องรออยู่ |
| `ClearedPending_StaysCleared` | ✅ | ✅ | เคลียร์แล้วต้องไม่ฟื้นกลับมาเอง |

สองตัวล่างผ่านทั้งก่อนและหลัง นั่นคือหน้าที่ของมัน — มันไม่ได้ตรึงบั๊ก มันตรึงไม่ให้การแก้บั๊ก
กลายเป็นบั๊กใหม่ (เคลียร์ทุกครั้งที่ถูกเรียก ก็จะทำให้ restore ที่ยังรอ scene หายไปเฉย ๆ)

---

### §9.2-BAL2 · แบนด์ Riot 0-19 → 0-9 + คำเตือนบนแผง `L` (2026-12-04, owner อนุมัติ)

ต่อจาก §9.2-BAL1 ที่ owner สั่งพักไว้ — กลับมาทำเป็น "ข้อ 1️⃣" ของลำดับงานหลังปิด §9.2

**ปัญหา: Riot เป็นกับดัก และเป็นกับดักที่เงียบ**

อาคาร **21 จาก 38 หลังมี sentiment ต่ำกว่า 20** และคะแนนความสุขเมืองคิดเป็น *ค่าเฉลี่ย* ของอาคารที่วาง
คนเล่นที่วางคอกสัตว์หลังเดียวจึงได้ 11 = เข้าแบนด์ Riot ซึ่งตั้ง `blockProduction` → **รายได้อาคารทุกหลังเป็น 0 พร้อมกัน**
และไม่มีหน้าจอไหนบอกเลยว่าเพราะอะไร — เทส §9.2 เสียไปหนึ่งรอบเต็มเพราะอ่านอาการนี้เป็นบั๊กของสูตร

**ที่แก้ — 2 ค่าใน `BuildingRules.json` ไม่ใช่ค่าเดียว**

| แบนด์ | เดิม | ใหม่ |
|---|---|---|
| Unhappy ×0.9 | 20-49 | **10**-49 |
| Riot ×0.9 + block | 0-**19** | 0-**9** |

> ⚠️ **ต้องขยับ Unhappy ลงมาด้วย** ถ้าแก้แค่ Riot เป็น 0-9 คะแนน 10-19 จะไม่ตรงกับแบนด์ไหนเลย
> แล้ว `GetPassiveIncomeMultiplier()` จะตกไปที่ค่า default `1.0` — กลายเป็นว่า**เมืองที่แย่กว่าได้เงินมากกว่า**
> เทส `EveryScoreFromZeroToHundred_MatchesExactlyOneBand` ตั้งไว้ดักจุดนี้โดยเฉพาะ

**ผลกับเมืองจริง** (คำนวณจาก `BuildingDB.json` + `BuildingCityBuffData.json` ตรง ๆ)

| ชุดอาคาร | คะแนน | เดิม Riot 0-19 | ใหม่ Riot 0-9 |
|---|---:|---|---|
| คอกสัตว์หลังเดียว (เซฟ owner รอบ 1) | 11.0 | 🔴 รายได้ = 0 | Unhappy ×0.9 ✅ |
| บ้าน 3 หลัง RS001-003 | 14.3 | 🔴 รายได้ = 0 | Unhappy ×0.9 ✅ |
| 4 UT + AF001 + SV001 + AM001 | 15.4 | 🔴 รายได้ = 0 | Unhappy ×0.9 ✅ |
| AF001 + SE003 (เซฟ owner ตอนนี้) | 20.5 | Unhappy ×0.9 | Unhappy ×0.9 (ไม่เปลี่ยน) |
| **4 สาธารณูปโภคเปล่า** | **5.0** | 🔴 รายได้ = 0 | 🔴 **ยังเป็น 0** |
| **4 UT + AF001 + ร้าน SV001** | **8.0** | 🔴 รายได้ = 0 | 🔴 **ยังเป็น 0** |

**⚠️ ช่องที่ยังเหลือ — ต้องบอกไว้ ไม่ใช่ปล่อยให้ไปเจอในเทสรอบหน้า**

สองแถวล่างยังติด Riot เพราะ **UT001-004 เป็นโครงสร้างพื้นฐานบังคับที่มี sentiment = 0**
พอคะแนนคิดเป็นค่าเฉลี่ย อาคารบังคับเหล่านี้จึง *ถ่วงค่าเฉลี่ยลง* — คนเล่นที่ทำตามลำดับปกติ
(สร้างสาธารณูปโภคก่อน) จะโดนลงโทษ

แก้จุดนี้ต้องเปลี่ยน**วิธีคิดคะแนน** ไม่ใช่เปลี่ยนตำแหน่งแบนด์ (เช่น ไม่นับ Utility เข้าค่าเฉลี่ย
หรือคิดจาก baseline 50 แล้วบวก/ลบ) ซึ่งเป็นเรื่องที่ owner สั่งพักไว้ไปรวมกับ §16.3
**ยังไม่ทำในรอบนี้** — เทส `ACityOfNothingButUtilities_StillRiots_AndNowSaysWhy` บันทึกช่องนี้ไว้เป็นลายลักษณ์

**คำเตือนบนแผง `L` — ไฟล์ใหม่ ไม่แก้ระบบเดิม**

`Assets/Scripts/UI/EconomyDashboardSentimentAlertBridge.cs` (เลียนแบบ `EconomyDashboardUtilityAlertBridge`
ที่มีอยู่แล้วทุกประการ) ต่อเข้าแถว Alerts ด้วยการเพิ่ม 1 บรรทัดใน `EconomyDashboardAlertRules.CollectAlerts`

```
Warning: city in Riot (happiness 5%) — ALL building income blocked; raise happiness to restart it
```

อ่านเงื่อนไขจาก `CityScoreManager.BlocksProduction()` **ไม่ใช่เทียบเลข 9 ตรง ๆ** — ปรับแบนด์ใน JSON
ครั้งหน้าคำเตือนจะขยับตามเอง ไม่ต้องแก้โค้ด

**เทสใหม่ 6 ตัว** (`CityRiotBandV9Tests`)

| เทส | ตรึงอะไร |
|---|---|
| `EveryScoreFromZeroToHundred_MatchesExactlyOneBand` | ไม่มีช่องว่าง/ซ้อนทับ — ดักพลาดที่การแก้นี้ชวนให้พลาด |
| `OnlyRiotBlocksProduction_AndItEndsAtNine` | มีแบนด์เดียวที่ปิดรายได้ได้ และจบที่ 9 |
| `AnAnimalPenAlone_NoLongerBlacksOutTheCity` | เคสจริงของ owner — 11.0 → Unhappy ×0.9 ไม่ใช่ 0 |
| `ACityOfNothingButUtilities_StillRiots_AndNowSaysWhy` | **บันทึกช่องที่ยังเหลือ** + เตือนขึ้นจริงพร้อมเลข |
| `AHappyEnoughCity_GetsNoRiotLine` | เมืองปกติต้องไม่โดนเตือน |
| `WithNoCityScoreManager_TheBridgeAddsNothing` | ฉากที่ไม่มี manager ต้องเงียบ ไม่งั้นบรรทัด `OK: no economy alerts` หายทั้งเกม |

> **บันทึกข้อผิดพลาดของผมไว้กันซ้ำ:** เทสสองตัวแรกที่เขียน "ผ่าน" ทั้งที่วัดค่าได้ 0 เพราะ `Awake`
> ไม่รันใน EditMode ทั้ง `BuildingSystem.Instance` และ `CityScoreManager.Instance` จึงเป็น null
> และ `AHappyEnoughCity_GetsNoRiotLine` ก็ **ผ่านแบบหลอก** (เงียบเพราะไม่มีเมือง ไม่ใช่เพราะเมืองสุขดี)
> แก้โดยให้ helper ตั้ง singleton และเรียก `RecomputeCache()` แบบเดียวกับที่ `LateUpdate` ทำทุกเฟรม
> — ไม่ได้ลดเกณฑ์เทส แต่เติมสิ่งที่ EditMode ไม่มีให้ (เฟรม)

### §9.2-BAL2-DONE · ✅ ยืนยันในเกมแล้ว — แบนด์ Riot ใหม่ทำงานตามเจตนา (2026-12-04 รอบ 7)

owner เทสเองในเกม 2 รอบติด ผลตรงกับที่คำนวณล่วงหน้าทุกหลัก

**รอบแรก (Day 10) — จับรูรั่วของแบนด์เก่าได้โดยบังเอิญ**

วาง SV001 เพิ่ม 1 หลัง → AF001 + SE003 + SV001 = `(11+30+17)/3` = **19.33**

| | แบนด์เก่า | แบนด์ใหม่ |
|---|---|---|
| 19.33 | **ไม่ตรงแบนด์ไหนเลย** (`19.33 ≤ 19` เท็จ, `19.33 ≥ 20` ก็เท็จ) → ตกไปที่ default ×1.00 | Unhappy ×0.9 |

รอบนี้จึงพิสูจน์ได้แค่ว่า**แบนด์ใหม่ต่อกันไม่มีรูรั่ว** — ของเก่ามีช่วง 19.x ที่จ่ายเต็มโดยไม่ตั้งใจ
ยังไม่ได้พิสูจน์ข้อหลัก เพราะ 19.33 ไม่เคยโดนปิดรายได้

> บันทึกไว้: ผมเคยบอก owner ว่า "19% โค้ดเก่าจะได้ 0" ซึ่ง**ผิด** แก้คำพูดแล้วและออกแบบรอบต่อไปใหม่

**รอบที่สอง (Day 11) — จุดชี้ขาด**

วาง SV001 หลังที่สอง → `(11+30+17+17)/4` = **18.75** คราวนี้ `18.75 ≤ 19` เต็ม ๆ ไม่ตกร่อง

```
[BuildingIncome] factors tier=1.00 happy=0.90 water=1.00 debt=1.00
[BuildingIncome] SE003 base=100 x0.900 paid=90
[BuildingIncome] SV001 base=15  x0.900 paid=13
[BuildingIncome] SV001 base=15  x0.900 paid=13
[DailySettlement] day=11 realPlayDay=True opex=76
```

| | โค้ดเก่า (Riot 0-19) | โค้ดใหม่ (Riot 0-9) |
|---|---|---|
| แบนด์ | 🔴 Riot → `blockProduction` | Unhappy ×0.9 |
| รายได้อาคาร | **0** | 90 + 13 + 13 = **116** |
| เงินขยับ | **−76** (เสีย opex เปล่า) | **+40** |

**ผลจริง: Gold 1,214 → 1,254 = +40** · `Day 11 Conclusion` แสดง `Gold earned: +40`
ตรงกับที่ทำนายไว้ทุกตัว (คะแนน 18.75 · opex 76 · รายได้ 116 · สุทธิ +40) — **ส่วนต่าง 116 ทอง/วัน**

**หมายเหตุการอ่านแผง:** ทั้ง `C` และ `L` ใช้ `Mathf.RoundToInt` คะแนน 18.75 จึงโชว์เป็น **19%**
อย่าอ่านตัวเลขบนแผงเป็นค่าจริงตอนเทสแบนด์ — ต้องคำนวณจาก `BuildingDB.json` เอง

**ไม่ regress ของเดิม:**
- `Day: 12` บนแผง `C` ตรงกับ HUD → §9.2-UI3 ยังดี
- `[CityFinance] day=11 overdue=0 loanDebt=0 installment=0 unpaidUpkeep=0` ยังพิมพ์ → §9.2-LIFE ยังดี
- รายได้ขยับตามจำนวนอาคาร: 1 หลัง +33 → 2 หลัง +40

EditMode **1676/1676** ✅ · PlayMode **50/50** ✅ · error 0 ทั้งสองชุด

**ข้อ 2️⃣ ที่ยังไม่ได้ทำในรอบนี้** (ตามลำดับงานที่ตกลงไว้): ต่อสาย synergy — `BuildingSynergyRuntimeStore`
เปิด `ActivePairCount` / `CritPercentBonus` / `PairedBuildingIncomeBonus` / `ResidentSpendingBonus`
ไว้ครบ แต่**ยังไม่มีใครอ่านสักตัว** เริ่มจาก SY007 StaminaRegenFlat และ SY009 CritRate

---

### §15.2-SY · ต่อสาย synergy — SY007 StaminaRegen ต่อแล้ว · SY009 CritRate ⛔ ติด freeze (2026-12-04)

ข้อ 2️⃣ ของลำดับงานหลังปิด §9.2 — "ต่อสาย synergy ที่คำนวณไว้แล้วแต่ไม่มีใครอ่าน"

#### 🔴 SY009 CritRate — ทำไม่ได้ ต้องขออนุมัติ (owner สั่งข้ามไปก่อน)

ตอนเสนอแผนผมคิดว่าเป็นงาน "ต่อสาย" ไล่โค้ดจริงแล้ว**ไม่ใช่** — **เกมนี้ไม่มีระบบคริติคอลเลย**

| ที่เก็บค่า crit | โค้ดที่อ่าน |
|---|---|
| `BuildingSynergyRuntimeStore.CritPercentBonus` (SY009) | **0** |
| `PlayerStats.CityAmusementCritBonusPercent` (AM003/AM006) | **0** |
| `FoodBuffRuntimeBridge.GetCritPercentBonus()` | **0** |

สูตรดาเมจจริง `PlayerCombat.cs:68-69` คือ `baseAttack * heroMultiplier` ไม่มีการสุ่มคริติคอล ·
`Random` ในโฟลเดอร์ Combat ใช้กับการดรอปของอย่างเดียว · CSV ฮีโร่ไม่มีคอลัมน์ crit

→ ต่อ SY009 = **สร้างกลไกใหม่** (สุ่ม + ตัวคูณดาเมจ + ตัวเลขเด้ง) ติด feature freeze ใน `AGENTS.md`
**หยุดถาม owner ก่อน ไม่สร้างแล้วค่อยอธิบาย** · owner ตัดสิน: ข้ามไปทำ SY007 ก่อน
ค่า crit ทั้ง 3 แหล่งยังเก็บไว้เหมือนเดิม ไม่ได้ลบ

#### ✅ SY007 ผ่อนคลายริมทะเลสาบ — ต่อแล้ว

`AM004 ชิงช้าสวรรค์ (600G)` + `SE001 อาบน้ำแร่ร้อน (300G)` ห่างกัน ≤ 5 ช่อง (Manhattan) → `StaminaRegenFlat +10`

**ทำไมมันไม่เคยทำงาน:** `CityBuffManager.ApplyStaminaRegenHourly()` จ่ายสตามินาทุกชั่วโมงอยู่แล้ว
แต่อ่านแค่โบนัสรายอาคารใน `BuildingCityBuffData.json` — ไม่เคยถามค่า synergy
ทั้งที่ `BuildingSynergyBonusAggregateRules.SumBonusValue(active, "StaminaRegenFlat")` รวมค่าได้มาตลอด
**ไม่มีใครเรียก** → วางคู่ที่ catalog บอกไว้แล้วได้ +10 จากชิงช้าสวรรค์อย่างเดียว การจับคู่ไม่ให้อะไรเลย

**ที่แก้:**
- ไฟล์ใหม่ `Assets/Scripts/City/BuildingSynergyStaminaRegenBridge.cs` — อ่าน `BuildingSynergySystem.ActiveEntries` รวมค่า `StaminaRegenFlat`
- `CityBuffManager.ApplyStaminaRegenHourly()` แก้จุดเดียว: บวกค่า synergy เข้า `flat` ก้อนเดิมก่อน cap

**ตัดสินใจเรื่อง cap — อยู่ใน cap เดิม ไม่ใช่บวกทับ**

ไม่ได้คิดเอง แต่ยึดกฎที่โค้ดนี้ใช้อยู่แล้ว: `ComputeCritPercentBonus` ให้ synergy ทะลุ cap
**เฉพาะเมื่อ `isRareSynergy = true`** และ **SY007 ไม่ใช่ rare** → รวมแล้วตัดที่ `caps.staminaRegenFlat` = 30

| เมือง | ก่อน | หลัง |
|---|---:|---:|
| AM004 หลังเดียว | 10/ชม. | 10/ชม. (ไม่เปลี่ยน) |
| AM004 + SE001 ติดกัน | 10/ชม. | **20/ชม.** |
| AM004 ×3 + SE001 | 30/ชม. | 30/ชม. (ชน cap) |

**ใส่ log ด้วย** `[SynergyStamina] +20 stamina this hour (buildings + synergy 10, cap 30)` — พิมพ์เฉพาะตอน
synergy มีผลจริง เพราะแถบสตามินาขยับทั้งสองแบบ ถ้าไม่มี log ก็แยกไม่ออกว่านับ synergy แล้วหรือยัง
(บทเรียนเดียวกับ §9.2-LIFE และ `5164941`)

**เทสใหม่ 8 ตัว + พิสูจน์ว่าจับบั๊กได้จริง** (`SynergyStaminaRegenSY007V9Tests`)

รันบนโค้ด**ก่อน**ต่อสาย:

| เทส | ก่อนแก้ | หลังแก้ |
|---|---|---|
| `TheHourlyRegen_PaysTheSynergyOnTopOfTheBuilding` | 🔴 **Failed** (ได้ 10 ต้องการ 20) | ✅ |
| `SY007_IsWorthTenAndActivates...` · `TooFarApart_PaysNothing` | ✅ | ✅ |
| `AnUnrelatedSynergy_ContributesNoStamina` | ✅ | ✅ |
| `TheBuildingAlone_StillPaysExactlyWhatItAlwaysPaid` | ✅ | ✅ |
| `TheSynergy_CannotPushRegenPastTheCap` | ✅ | ✅ |
| `WithNoSynergySystem_TheBridgeIsZero` · `WithNoHero_...DoesNotThrow` | ✅ | ✅ |

ตัวที่ผ่านทั้งสองแบบคือตัวกันขอบเขต — มันไม่ได้ตรึงบั๊ก มันกันไม่ให้การแก้ไปพังของเดิม
(จ่ายเกิน cap / นับ synergy ผิดประเภท / เมืองที่ไม่มีคู่ต้องได้เท่าเดิมเป๊ะ)

#### ยังเหลือใน SynergyPairs.json — ยังไม่มีใครอ่านอีก 7 คู่

| bonusType | สถานะ |
|---|---|
| `ResidentSpending` (SY001) · `PairedBuildingIncome` (SY002) · `CityPassiveIncome` (SY008) | เก็บค่าใน store แล้ว ยังไม่มีผู้อ่าน — ต่อได้ แต่กระทบบาลานซ์รายได้ |
| `HappinessAndTrade` (SY003) · `CarbonOffsetBoost` (SY004) · `CrystalProductionRate` (SY005) · `HappinessAndCarbon` (SY010) | **ไม่มีโค้ดเลยแม้แต่การรวมค่า** |
| `TourismMultiplier` (SY006) | ยังไม่ตรวจ |

---

### §15.2-SY-DONE — SY007 พิสูจน์ในเซสชันจริงแล้ว (รอบ 9, 2026-12-04)

สองรอบแรกเทสไม่ได้ผลเพราะ**ของในร้าน ไม่ใช่เพราะโค้ด** — บันทึกไว้เพราะเสียไปสองรอบเต็ม:

| รอบ | เกิดอะไร | เหตุ |
|---|---|---|
| 7 | ซื้อ **AM001 Carousel** แทน SE001 | ราคาเท่ากัน 300G · ขนาดเท่ากัน 3×3 · อยู่ห่างกัน 5 แถวในร้าน |
| 8 | หา "อาบน้ำแร่ร้อน" ในร้านไม่เจอ | `NpcShopPanel.cs:214` แสดง `nameEn` เท่านั้น ร้านขึ้นคำว่า **"Hot Spring"** ไม่เคยใช้ `nameTh` |

> บทเรียน: สั่งเทสโดยอ้างชื่อจาก DB โดยไม่เปิดไฟล์ UI ดูว่าแสดงฟิลด์ไหน = สั่งให้หาของที่ไม่มีอยู่บนจอ
> ร้านอาคารเรียงตาม `nameEn` A→Z ไม่แยกหมวด — Hot Spring อยู่แถว 10, Ferris Wheel แถว 6

#### หลักฐานรอบ 9 (Day 12, Summer)

```
[NpcShop] TryBuyFromNpc("SE001"): return true — paid 300G, hero bag +1 'SE001'.
[BuildingPlacementMode] Confirm RMB world=(6.45, 2.16, 0.00) ... SE001
[BuildingPlacementMode] Confirm RMB world=(7.19, 2.24, 0.00) ... buildingId="AM004"
```

ระยะ Manhattan = |7.19−6.45| + |2.24−2.16| = **0.82 ช่อง** (เพดาน 5) → คู่ติด

```
[SynergyStamina] +20 stamina this hour (buildings + synergy 10, cap 30)
```

| ตรวจ | คาด | จริง |
|---|---:|---|
| โบนัส synergy | 10 | **synergy 10** ✅ |
| รวมต่อชั่วโมง (AM004 1 หลัง = 10, + synergy 10) | 20 | **+20** ✅ |
| เพดาน | 30 | cap 30 ไม่ตัด ✅ |
| แถบสตามินาขยับจริง 10:40 → 11:13 | 80 → 100 | **80 → 100 = +20** ✅ |
| toast ตอนวาง | ขึ้น synergy | **"+10 Stamina Regen"** ✅ |

Console `Errors 0` ตลอด รวมช่วงตีบอสบุกเมือง (Gold 354 → 424)

**แถบสตามินาขยับ 20 จริง** คือจุดสำคัญ — ไม่ใช่แค่ log พิมพ์เลขสวย แต่ `RestoreStamina(flat)` จ่ายออกจริง

#### แก้เพิ่มระหว่างทาง — log ต้องพิมพ์ตอน synergy 0 ด้วย (`92dad17`)

เดิม log ขึ้นเฉพาะ `synergyFlat > 0` รอบ 8 จึงเงียบสนิท และ**แยกไม่ออกว่า "คู่ไม่ติด" หรือ "ขั้นตอนรายชั่วโมงไม่เคยทำงาน"**
— อาการเงียบแบบเดียวกับที่ซ่อนรายได้อาคารไว้ทั้ง §9.2 ตอนนี้พิมพ์ทุกชั่วโมงที่จ่ายสตามินา พร้อมเลข synergy
ไฟล์เดียว −6/+6 **ไม่แตะค่าสตามินาสักตัว**

#### สถานะ

- EditMode **1684/1684** ✅ · PlayMode **50/50** ✅ (รันซ้ำหลังแก้ log)
- สาขา `feature/v9-synergy-sy007-stamina` — `be1498d` (ต่อสาย) + `92dad17` (log)
- SY009 CritRate **ยังไม่ทำ** ตาม feature freeze — ต้องสร้างกลไกคริติคอลใหม่ รอ owner ตัดสิน ค่าทั้ง 3 แหล่งยังอยู่ครบ


---

### §10.4-GOLD — ทองเริ่มต้น 15,000 → 5,000 (owner อนุมัติ 2026-12-04)

มาจากการไล่แผนทั้งไฟล์: `LoanPlans.csv` ยังเป็นค่าเก่า แต่พอคำนวณจริงแล้ว**ปัญหาไม่ได้อยู่ที่ตารางเงินกู้**

#### ทำไมไม่แตะ `LoanPlans.csv`

| | |
|---|---:|
| กู้ STARTER | 10,000 |
| คืนรวม (×1.10) | 11,000 |
| ระยะใน CSV | **20 วัน** (แผน §10.2 คำนวณจาก 7 วัน จึงได้ 1,571 ที่ไม่ตรงของจริง) |
| งวด/วัน | **550** |
| **เงินที่กู้มาจ่ายงวดตัวเองได้** | **90.9%** — ต้องหาเพิ่มแค่ 1,000 ตลอดสัญญา = 50 ทอง/วัน |

เงินกู้จึง**ไม่เสี่ยงเลย**ถ้ากู้มาแล้วนั่งทับไว้ และจะมีความหมายก็ต่อเมื่อผู้เล่นเอาไปลงอาคารจนหมด
— ซึ่งส่วนนั้น**ปรับมาดีอยู่แล้ว**: อาคารชุด 6,500 ให้กำไรสุทธิ 336/วัน เทียบงวด 550/วัน → ขาด 214/วัน
ต้องหาจากการเล่น และวันที่ไม่ใช่วันเล่นจริง (§25) อาคารจ่าย 0 แต่ยังเสีย opex 225 + งวด 550 = **−775/วัน**

#### ตัวที่ขวางจริงคือทองเริ่มต้น

ที่ 15,000 ผู้เล่นซื้ออาคาร Merchant Lv.1 ได้**ครบทั้ง 11 หลัง** แล้วยังเหลือ 3,500
→ **ไม่มีใครต้องกู้เลย** → อาแปะ · วันค้าง · ตีอาคารวันละหลัง · ค่าซ่อม 40%
**สร้างครบและทำงานถูก แต่ไม่มีวันได้ออกโรงในเซสชันจริง**

| ทองเริ่มต้น | ซื้ออาคาร Lv.1 | เหลือ | กำไรสุทธิ |
|---|---|---:|---:|
| 15,000 เดิม | ครบ 11 หลัง | 3,500 | 463/วัน |
| **5,000 ใหม่** | **9 หลัง — ต้องเลือก** | 0 | 269/วัน |

#### ที่แก้ — บรรทัดเดียว

`GameBootstrapper.cs:89` (**ไฟล์ล็อก — owner อนุมัติแล้ว**) · `15000` → `5000` พร้อมคอมเมนต์เหตุผล
**ไม่แตะอย่างอื่นเลย** · ยืนยันว่าเป็นแหล่งเดียวจริง: `LedgerSystem.startingGold` ซีเรียลไลซ์เป็น `0` และ `Main.unity` ไม่ได้ override

> **มีผลกับเซฟใหม่เท่านั้น** — `GameBootstrapper.cs:133` ให้ทองตอน `!HasSaveFile()` เซฟเดิมไม่กระทบ

#### เทส 4 ตัว + negative control (`StartingGoldV9Tests`)

| เทส | ที่ 15,000 | ที่ 5,000 |
|---|---|---|
| `AFreshSave_Starts_WithFiveThousandGold` | 🔴 **Failed** | ✅ |
| `StartingGold_DoesNotCover_AWholeStarterCity` | 🔴 **Failed** | ✅ |
| `TheStarterLoan_IsWorthMoreThanStartingGold` | 🔴 **Failed** | ✅ |
| `StartingGold_StillAffords_TheFirstIncomeBuilding` | ✅ | ✅ |

สองตัวกลางตรึง**เหตุผล**ไม่ใช่ตัวเลข — "ซื้อเมืองชุดเปิดไม่ครบ" และ "เงินกู้ต้องใหญ่กว่าเงินในกระเป๋า"
ตัวสุดท้ายผ่านทั้งสองแบบโดยตั้งใจ: กันไม่ให้ใครลดจนซื้ออาคารแรก (SV001 150G) ไม่ได้ = softlock ไม่ใช่ความยาก
อ่านค่าคงที่ผ่าน reflection ไม่ได้ก๊อปตัวเลขมาเทียบ และอ่านเงินกู้ผ่าน parser จริงของ `LoanPlans.csv`

**EditMode 1688/1688 ✅ · PlayMode 50/50 ✅**

#### ยังไม่ได้ทำ — ฝากไว้

แผน §10.2 สั่งให้มี **coverage warning ก่อนกดกู้** (เตือนเมื่อ surplus ÷ งวด < 1.5) · ยังไม่มีในเกม
ผู้เล่นกดกู้โดยไม่เห็นตัวเลขงวดเลย · และ `CityFinanceSystem.cs:305` `remainingDays` ลดเฉพาะวันที่จ่ายได้
→ **พลาดแล้วหนี้ไม่มีวันหมดอายุ** รวมกับ §21 อาแปะวันที่ 4 เป็นวงจรที่ออกยาก — ต้องดูใน §16.3

---

### §10.4-GOLD-NEWGAME — ปุ่ม New Game ล้างทองเริ่มต้นเป็น 0 (owner อนุมัติ 2026-12-05)

เจอตอนไปไล่ว่า "จะเทส §10.4 ในเกมยังไง" — ไม่ใช่งานที่วางไว้ แต่มันทำให้ §10.4 วัดผลไม่ได้เลย

#### เส้นทางของบั๊ก

| # | ที่ไหน | เกิดอะไร |
|---|---|---|
| 1 | `GameBootstrapper.cs:132-135` | ไม่มีเซฟ → `SetStartingGold(5000)` → ทอง **5,000** ✅ |
| 2 | `OnboardingTitleScreenModal.cs:153` | กด **New Game** → `PrepareNewGame(save)` |
| 3 | `OnboardingEntrySaveSlotBridge.cs:98` | สร้าง `fresh = new GameSaveFile{...}` โดย**ไม่เซ็ต `gold`** → `gold = 0` |
| 4 | `SaveSystem.cs:159` → `:359` | `ApplyGold(0)` หัก `SaveLoadSync` เท่ายอดทั้งหมด → **ทอง 0** |

`SetStartingGold` ถูกเรียกแค่ที่เดียวในเกมทั้งเกม และไม่มี onboarding ไหนเติมทองให้
**ค่า 15,000 เดิมก็ไม่เคยถึงผู้เล่นที่กด New Game เหมือนกัน** — ทุกคนเริ่มที่ 0 มาตลอด
ไม่มีเทสจับได้เพราะไม่มีเทสไหนเรียก `PrepareNewGame` และเทสเรื่องทองทุกตัวเซ็ตยอดเองก่อน

#### แก้ 2 บรรทัด (ทาง A ที่ owner เลือก)

| ไฟล์ | แก้ |
|---|---|
| `GameBootstrapper.cs:89` 🔒 | `private const` → `internal const` (เปลี่ยน accessibility เท่านั้น ไม่แตะพฤติกรรม) |
| `OnboardingEntrySaveSlotBridge.cs:104` | `+ gold = GameBootstrapper.DefaultPlayStartingGold,` |

อ่านค่าคงที่ ไม่ก๊อปเลข 5,000 มาวางซ้ำ — ก๊อปไว้คือสาเหตุที่บั๊กนี้มองไม่เห็นตั้งแต่แรก
`internal` ใช้ได้เพราะ Core กับ UI อยู่ใน `FantasyMerchant.Runtime.asmdef` เดียวกัน
แต่ assembly เทสแยกและโปรเจกไม่มี `InternalsVisibleTo` → เทสยังต้องอ่านผ่าน reflection

#### Blast radius ที่ตรวจก่อนแก้

- `PrepareNewGame` มี caller เดียวในเกมทั้งเกม = ปุ่ม New Game
- ไม่มีเทสไหนเรียกหรืออ้าง `PrepareNewGame` → ไม่มีเทสที่ตรึงพฤติกรรมเดิมไว้
- `RecordIncome("SaveLoadSync", …)` ไม่นับเป็นวันเล่นจริง (`ActivePlayDayTracker` เขียนยกเว้นไว้ชัด) → ไม่ปลุก passive income ผิดวัน
- `internal` ไม่ทำให้เทสเดิมพัง: reflection `BindingFlags.NonPublic` ครอบ `internal` อยู่แล้ว (ถ้าเปลี่ยนเป็น `public` จะพัง)

#### เทส 3 ตัว + negative control (`NewGameStartingGoldV9Tests`)

| เทส | ก่อนแก้ | หลังแก้ |
|---|---|---|
| `NewGame_BuildsItsFreshSaveFile_WithTheBootstrapsStartingGold` | 🔴 **Failed** | ✅ |
| `ApplyingASaveFileWithNoGold_EmptiesTheLedger` | ✅ | ✅ |
| `ApplyingTheFreshFileThatNewGameBuilds_LeavesTheStartingGoldAlone` | ✅ | ✅ |

สองตัวหลังตรึง**กลไก** (ทองในไฟล์เซฟมีอำนาจสูงสุด รวมถึงตอนเป็น 0) ไม่ใช่ผลลัพธ์
ใช้ `saveDataVersion = 0` เพื่อให้ `ApplySaveFile` เข้า branch สั้น ไม่ไปยุ่ง static ของอาคาร/ไร่/spawn
และไม่เรียก `PrepareNewGame` ตรง ๆ เพราะมันเขียน PlayerPrefs จริงและรีเซ็ต `GamePhaseManager`

**EditMode 1691/1691 ✅ · PlayMode 50/50 ✅**

> หมายเหตุ: ชุดเทสเดิมลบคีย์ `FantasyMerchant.SaveFile` ใน SetUp/TearDown อยู่แล้ว
> (`SaveSystemTests`, `ErrorUxP1CTests`, `BuildingDamageSaveV9Tests`) → **รัน batch เสร็จคือไม่มีเซฟ**
> ซึ่งพอดีกับที่ §10.4 ต้องเทสด้วยเซฟใหม่ — กด Play ได้เลย

---

### §SHOP-BAGFULL — กดซื้ออาคารแล้วเงียบ เพราะกระเป๋าฮีโร่เต็ม (owner แจ้งจาก playtest 2026-12-05)

owner รายงานว่า "บางรายการกดซื้อแล้วไม่หักเงิน" — **ไม่ใช่บั๊กเงิน** เงินไม่ถูกหักเพราะการซื้อ
ถูก**ปฏิเสธ**ตั้งแต่ก่อนจะคิดเงิน แต่ไม่มีอะไรบอกผู้เล่นเลย

#### หลักฐานจาก console ของ owner

```
[NpcShop] TryBuyFromNpc("SE001"): return true — paid 300G, hero bag +1 'SE001'
[NpcShop] TryBuyFromNpc("EC002"): return true — paid 800G, hero bag +1 'EC002'
[NpcShop] TryBuyFromNpc("SE002"): return false — hero bag full for 'SE002'
[NpcShop] TryBuyFromNpc("SV004"): return false — hero bag full for 'SV004'
[NpcShop] TryBuyFromNpc("SE003"): return false — hero bag full for 'SE003'
[NpcShop] TryBuyFromNpc("EC003"): return false — hero bag full for 'EC003'
```

`BuildingSystem.cs:385-389` เช็กที่ว่างในกระเป๋า**ก่อน** `TryRecordExpense` — ลำดับถูกต้องแล้ว
เงินปลอดภัย แต่ `NpcShopPanel.TryPurchase` เอา bool กลับมาแล้ว**ทิ้ง**

| สาขา | ซื้อไม่ได้แล้วทำอะไร |
|---|---|
| ไอเทม (`purchaseAsItem`) | `ErrorToastBridge.ShowBagFull()` ✅ มีมาตลอด |
| **อาคาร** | `return shop.TryPurchaseBuildingFromNpc(...)` ❌ **ไม่บอกอะไรเลย** |

ปุ่ม Buy ยัง interactable (เพราะ `purchaseGateOk` ดูแค่ dual gate) และเงินพอ → ผู้เล่นเห็นแค่
"กดแล้วไม่เกิดอะไร" ซึ่งอ่านได้ว่า "ร้านกินเงินไปแล้วไม่ได้ของ" — ตรงข้ามกับที่เกิดจริง

#### แก้จุดเดียว — `NpcShopPanel.cs:546` (`Assets/Scripts/UI/*` = โซนที่อนุญาต)

เช็กที่ว่างก่อนเรียกซื้อ แล้ว toast แบบเดียวกับสาขาไอเทม · ไม่แตะ `BuildingSystem` ซึ่งทำถูกอยู่แล้ว

#### เทส 3 ตัว + negative control (`NpcShopBuildingBagFullV9Tests`)

| เทส | ก่อนแก้ | หลังแก้ |
|---|---|---|
| `TheShopPanel_SaysSomething_WhenTheBagIsFull` | 🔴 **Failed** | ✅ |
| `AFullHeroBag_RefusesTheBuilding_WithoutTakingAnyGold` | ✅ | ✅ |
| `AnEmptyHeroBag_HasRoom_ForTheSameBuilding` | ✅ | ✅ |

สองตัวหลังเป็นคู่กัน — ตัวที่สองกันไม่ให้ตัวแรกผ่านด้วยเหตุผลอื่น (ถ้ากระเป๋าว่างแล้วยังใส่ไม่ได้
แปลว่าที่ปฏิเสธไม่ใช่เพราะเต็ม) และตัวแรกยืนยันสิ่งที่ owner ถาม: **เงินไม่ขยับจริง**
เติมกระเป๋าด้วย id ที่ไม่ซ้ำกัน 20 ช่อง เพราะ id ซ้ำจะ stack แล้วกระเป๋าจะไม่เต็มจริง

**EditMode 1694/1694 ✅ · PlayMode 50/50 ✅**

#### ⚠️ ยังไม่ได้แก้ — ทำไมกระเป๋าถึงเต็มตั้งแต่ Day 2 ของเกมใหม่

จาก console ของ owner รอบเดียวกัน: `[MerchantExp] +25 from building_buy:EC002 (Lv.6, total=1095)`
— **Merchant Lv.6 ในเกมที่เพิ่งเริ่มวันที่ 2** และร้านขึ้น "Need Hero Lv.7" แปลว่าประตู merchant ผ่านแล้ว

`PrepareNewGame` สร้าง `GameSaveFile` ใหม่ แต่ระบบที่เก็บของตัวเองใน PlayerPrefs **ไม่ถูกล้าง**:
`GameSaveHeroEquipmentWireBridge.WritePrefsIfPresent` ข้ามเมื่อ json ว่าง (= ไม่เขียนทับ)
แล้ว `TryApplySaved()` ก็โหลดของเก่ากลับมา → **เกมใหม่ได้กระเป๋าฮีโร่ + EXP พ่อค้าของรอบก่อน**

รากเดียวกับบั๊กทองใน §10.4-GOLD-NEWGAME เป๊ะ ๆ — ไฟล์เซฟใหม่ปล่อยฟิลด์ว่าง แล้วฝั่ง apply
ตีความว่า "ไม่ต้องเปลี่ยน" แทนที่จะเป็น "ล้าง"

มี `PlayerPrefsKey` แบบนี้ **15 ระบบ** (hero inventory, merchant progression, equipment upgrade/
durability, hero/skill progression, house tier/decoration, Zincrae friendship, utility placement ฯลฯ)
`HeroInventorySaveBridge.ClearSaved()` มีอยู่แล้วแต่ **ไม่มีใครเรียก**

→ blast radius กว้างกว่าที่แก้รอบนี้มาก **รอ owner อนุมัติก่อน**

---

### §10.4-GOLD — ✅ VERIFIED RUNTIME (owner playtest 2026-12-05 10:25–10:33)

เกมใหม่จริง ไม่ใช่เทส — ยืนยันครบทั้งลูป

| ข้อ | คาดไว้ | ที่เกิดจริง |
|---|---|---|
| ทองเริ่มต้น | 5,000 | `Gold: 5,000 \| Day: 1` ✅ |
| ซื้อชุดเปิด | 9 หลัง แล้วเงินหมดพอดี | `Gold: 0 \| Day: 2` หลังซื้อ 9 รายการ ✅ |
| ข้อเสนอเงินกู้ | 10,000 · คืน 11,000 · 550/วัน · 20 วัน | ตรงทุกตัวเลขบนแผง Ape ✅ |
| จ่ายเงินกู้ | gold 0 → 10,000 | `[LoanShark] Loan disbursed plan=STARTER_LOAN principal=10000 gold 0 -> 10000` ✅ |
| หักงวดรายวัน | 550/วัน | debt 11,000 → **10,450** (d2) → **9,900** (d3) ✅ |
| ค่าใช้จ่ายรายวัน | งวด 550 + opex | `Gold spent: -729` = 550 + opex 179 ✅ |
| ผิดนัด | ไม่ควรมี | `overdue=0 · Delinquency: 0 day(s)` ✅ |
| §25 วันเล่นจริง | ไม่เล่น = ไม่จ่าย passive | `[BuildingIncome] skipped — not a real play day (under the 150 gold threshold)` ✅ |

**EditMode 1694/1694 ✅ · PlayMode 50/50 ✅** (ฝั่ง owner ใน editor)

> สองเทส `SleepSaveOrderingTests` ที่ตกรอบ 10:17 กลับเขียวเมื่อรันใหม่ตอนหน้าต่าง Unity focus
> → ยืนยันว่าเป็นเรื่อง editor player loop ไม่ tick ไม่ใช่โค้ด (ดูหลักฐานเวลา 0.28s/4000 รอบ)

#### ⚠️ เจอใหม่ระหว่าง verify — Economy Dashboard นับสะสม ไม่ใช่รายวัน

| วัน | Dashboard "Income today" | "Expense today" | Day Conclusion |
|---|---|---|---|
| d2 | 15,000 | 5,729 | −729 |
| d3 | 15,000 | 6,458 | −729 |

15,000 = SaveLoadSync 5,000 (เกมใหม่) + เงินกู้ 10,000 · expense เพิ่มวันละ 729 = **สะสมทั้ง session**

ต้นเหตุ: `LedgerSystem.ResetTodaySummary()` มี caller เดียวคือ `SleepSequence.cs:106`
แต่ผู้เล่นนอนผ่าน `SleepPanel.SleepSequenceRoutine` (`SleepPanel.cs:180`) ซึ่ง**ไม่เคยเรียกมัน**

แผง Day Conclusion ถูกต้องเพราะมันคิดจาก balance delta (`SleepPanel.cs:451-452`) ไม่ได้ใช้ `todaySummary`
→ แผงสองอันอ่านคนละแหล่ง เลยไม่ตรงกัน · **ยังไม่แตะ รอ owner อนุมัติ**

#### แก้ความเข้าใจผิดของผมเอง — raid วันที่ 2 ไม่ใช่บั๊ก

ผมอ่าน `BossEventTable.csv` ว่า `wave_001,10` คือ **วันที่ 10** — ผิด คอลัมน์นั้นชื่อ `raid_hour`
`BossRaidManager.cs:287` ใช้ `raidWaves.Find(w => w.raidHour == hour)` → **เป็นชั่วโมงในเกม ทุกวัน**

owner ยืนยันว่าไม่ได้กดเรียกบอสเอง และนาฬิกาในภาพคือ **Day 10:34 / 11:54** → ตรงเวลา raid พอดี
`[CityDefense] CITY_MARKET_HALL took 10 siege damage` จึงเป็นพฤติกรรมตามตาราง ไม่ใช่ของเสีย

---

## §9.4-REV — อาคารผลิต/กำจัดของเสีย ให้รายได้ 70% (owner decision 2026-12-05)

### ปัญหา

V9 §9.4 ตั้งใจให้ PR001-003 / WT001 / AF001 `incomePerDay = 0` เพราะ "ผลตอบแทนคือวัตถุดิบที่มันผลิต"
BuildingDB ยังเขียนไว้ครบ — "+Wood auto", "+Iron auto", "+Crystal", "Recycle plants" พร้อม capacity

แต่ `grep -rn "PR001\|PR002\|PR003\|WT001" Assets/Scripts` = **ไม่มี runtime code อ้างถึงเลย**
→ ระบบผลิตไม่เคยถูกสร้าง อาคารพวกนี้จึง **จ่าย opex ทุกวันโดยไม่คืนอะไรเลย**
ผู้เล่นใหม่ที่มี 5,000 ซื้อ Sawmill + Livestock Pen = ติดลบ 1,600 แล้วจ่ายค่าดูแลไปเรื่อย ๆ

`PassiveIncomeSystem.cs:136` ข้าม `def.incomePerDay <= 0` → ไม่มีทางได้เงินจากมันแม้แต่บาทเดียว

### การแก้ (CSV tuning เท่านั้น — ไม่มีโค้ดใหม่)

`Assets/Resources/Data/BuildingDB.json` แก้ 4 ค่า (`git diff --stat` = 4 insertions / 4 deletions)

| id | ชื่อ | buy | income/day (เดิม 0) | opex/day | net | payback |
|---|---|---|---|---|---|---|
| PR001 | Sawmill | 200 | **14** | 6 | +8 | 25 วัน |
| PR002 | Iron Foundry | 400 | **27** | 10 | +17 | 24 วัน |
| WT001 | Organic Composter | 500 | **33** | 10 | +23 | 22 วัน |
| PR003 | Research Laboratory | 800 | **49** | 20 | +29 | 28 วัน |
| AF001 | Livestock Pen | 1400 | **0 (ไม่แก้)** | 24 | — | จ่ายเป็นผลผลิต |

สูตร: 70% ของอัตรา §9.3 (k = 0.10 / 0.095 / 0.0875 ตามช่วงราคา) · opex ไม่แตะ
**AF001 คงไว้ที่ 0** เพราะมันเป็นหลังเดียวใน 5 หลังที่ wiring จริง — `AnimalFarmSystem.LivestockPenBuildingId`
ถ้าให้ gold ด้วยจะกลายเป็นจ่ายค่าอาคารเดียวกันสองรอบ

payback 22-28 วัน เทียบกับ 16-21 วันของอาคารที่ "ทำเงินอย่างเดียว"
→ ยังด้อยกว่า Tavern/Inn ชัดเจน แต่ไม่ใช่กับดักอีกต่อไป · และเหลือที่ให้ลดลงถ้าระบบผลิตมาจริงในอนาคต

### Test

- `BuildingDailyIncomeOpexV9Tests.cs` — แก้ TestCase 3 แถวที่ pin เจตนาเดิม (0) + เพิ่ม PR002
  **แจ้งเพื่อความโปร่งใส:** เทสนี้เดิม pin §9.4 ว่า income = 0 ไว้ถูกต้องตามดีไซน์เก่า
  การแก้ครั้งนี้คือเปลี่ยน **ดีไซน์** ตามที่ owner เคาะ ไม่ใช่แก้เทสให้ผ่าน (V9 §16.4)
- `ProductionBuildingIncomeV9Tests.cs` (ใหม่, 9 เคส) — pin **กรอบ** ไม่ใช่ตัวเลข
  `FastestAllowedPaybackDays = 22` / `SlowestAllowedPaybackDays = 30`
  ถ้าใครปรับตัวเลขหลุดกรอบ (เร็วกว่าอาคารทำเงินล้วน หรือกลายเป็นกับดักอีก) เทสจะดัก

**Negative control:** ย้อน income กลับเป็น 0 ทั้ง 4 → 12 เคสพัง · คืนค่าแล้วยืนยัน 4 บรรทัดกลับมาครบ

### ยังค้าง — ขอ owner ตัดสิน

`WT002` (buy 20,000 · opex 400/วัน) และ `WT003` (buy 50,000 · opex 1,000/วัน) ยัง income = 0 เหมือนกัน
ผมไม่แก้เพราะอยู่นอกชุดที่ owner เคาะ (ภาพที่แคปคือ 5 หลังระดับ Lv.1) และราคาคนละสเกล
ถ้าจะใช้สูตรเดียวกันคือ WT002 → 1,400/วัน, WT003 → 3,500/วัน

---

---

## §NEWGAME-PROFILE — New Game ไม่สืบทอด progress ของรอบก่อน (option A, owner 2026-12-05)

### อาการที่ owner เจอ

เปิดเกมใหม่วันที่ 1 แต่ log ขึ้น `[MerchantExp] +15 from sleep_day:1 (Lv.6, total=945)`
วันที่ 2 กระเป๋าฮีโร่เต็มตั้งแต่ต้น · ร้านอาคารขึ้น "Need Hero Lv.7"

### ต้นเหตุ — error class เดียวกับบั๊กทองเริ่มต้น

`PrepareNewGame` สร้าง `GameSaveFile` ใหม่ แต่ **ระบบที่เก็บ PlayerPrefs ของตัวเองอยู่นอกไฟล์นั้น**

`GameSaveHeroEquipmentWireBridge.cs:52-54` เขียนแค่ 3 key และเขียน**เฉพาะเมื่อ json ไม่ว่าง**
(`WritePrefsIfPresent`, บรรทัด 75-83) → ของเดิมรอดมาทั้งก้อน แล้ว `TryApplySaved()` โหลดกลับเข้าไป

ทั้งโปรเจกต์มี **15 ระบบ** ที่มี `public const string PlayerPrefsKey` ของตัวเอง · ไม่มีอันไหนถูกล้างตอน New Game

ลบ PlayerPrefs อย่างเดียวไม่พอ เพราะ host โหลดค่าเข้า **ระบบที่ยังมีชีวิต** ตอน startup
ก่อนหน้าจอ title จะโผล่ด้วยซ้ำ:
- `MerchantProgressionRuntimeBootstrap` — `[RuntimeInitializeOnLoadMethod(AfterSceneLoad)]` → `TryApplySaved()`
- `HeroProgressionRuntimeHost.cs:55-57` — `if (unlock != null && !HeroProgressionSaveBridge.TryApplySaved()) unlock.ApplyDefaultNewGameState();`

### การแก้ (option A — ไฟล์เดียว, ใช้ public API ที่มีอยู่แล้วทั้งหมด)

`Assets/Scripts/UI/OnboardingEntrySaveSlotBridge.cs` (+30 บรรทัด, ไม่ลบอะไร)

เพิ่ม `private static void ResetProfileScopedProgress()` และเรียกมันต่อจาก
`OnboardingNewGameSessionResetBridge.ApplyForNewGame()` — **ก่อน** `save.ApplySaveFile(fresh)`
(ลำดับสำคัญ: ApplySaveFile โหลดกระเป๋าฮีโร่กลับ ถ้าล้างทีหลังก็เท่าทุน)

| ระบบ | ล้าง storage | ล้างระบบที่กำลังรัน |
|---|---|---|
| Merchant exp/level | `MerchantProgressionSaveBridge.ClearForTests()` | `SetTotalExp(0)` (sync PlayerStats level → 1 ด้วย) |
| กระเป๋าฮีโร่ | `HeroInventorySaveBridge.ClearSaved()` | — (ApplySaveFile จะ seed ใหม่) |
| Hero exp/level | `HeroProgressionSaveBridge.ClearSaved()` | `ApplyExpRows(null)` (clear dict ก่อนใส่ → wipe สะอาด) |
| ฮีโร่ที่ปลดล็อก + active | ^ key เดียวกัน | `ApplyDefaultNewGameState()` → เหลือ HR000 |

**ไม่เพิ่มเมธอดใหม่ในไฟล์ระบบใดเลย** — เรียกของที่ public อยู่แล้วทั้งหมด
ใช้ชื่อ fully-qualified (`FantasyMerchant.Economy.*` ฯลฯ) เหมือนที่ไฟล์นี้ทำกับ `FarmDecorationPlacedEntry`
เพื่อไม่ให้ `using FantasyMerchant.Core` ชนกับ type ชื่อซ้ำ

**ทำไมไม่ใส่ใน `OnboardingNewGameSessionResetBridge`** (ซึ่งดูเป็นที่ที่ถูกกว่าตามสถาปัตยกรรม):
เพราะจะกลายเป็นแตะ 2 ไฟล์แทน 1 และไฟล์นั้นทำงานดีอยู่แล้ว — ตามกฎ "แก้เฉพาะจุด"

### Test — `NewGameProfileResetV9Tests.cs` (ใหม่, 5 เคส)

เรียก `ResetProfileScopedProgress()` ผ่าน reflection ไม่เรียก `PrepareNewGame`
(PrepareNewGame ลบเซฟจริงและเขียน PlayerPrefs จริง — เทสไม่ควรทำกับเครื่อง owner)
SetUp/TearDown สำรองและคืน 3 key จริงใน registry ทุกครั้ง → ข้อมูลเล่นของ owner ไม่หาย

| เคส | ยืนยันว่า |
|---|---|
| `AFreshProfile_DropsTheMerchantLevelCarriedOverFromTheLastRun` | exp 945 → 0, level → 1, key หาย |
| `AFreshProfile_DropsTheHeroLevelsCarriedOverFromTheLastRun` | hero level → 1 (ประตู "Need Hero Lv.7" อ่านค่านี้) |
| `AFreshProfile_ForgetsTheStoredHeroBag` | key กระเป๋าหาย |
| `AFreshProfile_StartsWithTheMerchantAsTheOnlyHero` | active = HR000, HR001 ล็อกกลับ |
| `NewGame_RunsTheReset_BeforeItAppliesTheFreshSaveFile` | pin ลำดับในซอร์ส |

**Negative control** (2 แผล: ถอด call site + ล้างไส้เมธอด): **5/5 พัง** · คืนไฟล์แล้วยืนยัน diff เหลือ +30

### ยังไม่ครอบ — ขอ owner ตัดสิน (รูปแบบเดียวกันทั้งหมด)

| ระบบ | ทำไมยังไม่แก้ | ถ้าจะแก้ |
|---|---|---|
| **Skill progression** | `SkillProgressionSaveBridge` **ไม่มี `ClearSaved`** และ `SkillProgressionSystem` มีแค่ `ResetRuntimeForTests()` → ต้องเพิ่มเมธอดในไฟล์ระบบที่ stable | ต้องเพิ่ม `ClearSaved()` ในบริดจ์ |
| **Equipment upgrade** | มี `ClearSaved()` พร้อมใช้ แต่ owner เคาะ option A ตามอาการที่เห็น (merchant + กระเป๋า) — อันนี้ยังไม่เคยเห็นอาการ | +1 บรรทัด |
| **Equipment durability** | เหมือนกัน | +1 บรรทัด |
| อีก 9 key (clock, position, house, zincrae, utility ฯลฯ) | ต้องดูทีละอันว่าเป็น progress หรือ world state | — |

หมายเหตุ: equipment 2 ตัวนั้นอยู่ใน 3 key ที่ `WritePrefsIfPresent` เขียน แปลว่าเกมใหม่
**สืบทอดอุปกรณ์ที่อัปเกรด/สึกหรอของรอบก่อน** ด้วยกลไกเดียวกันแน่นอน ไม่ใช่การเดา

---

## §25-OPEXGATE-REVERTED — เคยลอง gate opex แล้วถอยกลับ (2026-12-05)

> **อ่านก่อนเสนอให้ opex ไม่ถูกเก็บในวันที่ไม่ได้เล่น — มันขัดกับ §25 โดยตรง**

### สิ่งที่เกิดขึ้น

owner playtest แล้วเจอว่าทอง 5,000 → 4,800 → 194 → 27 ใน 3 วัน (ซื้ออาคาร 9+ หลัง ไม่ได้ขายอะไรเลย)
ผมอ่านคอมเมนต์ `// (3) opex — always` แล้ว**สรุปเองว่าเป็นความไม่สมมาตรที่หลุดมา** → เสนอทาง A/B/C โดยไม่ได้เปิด §25 ดูก่อน
owner เลือก B บนข้อมูลที่ไม่ครบ · commit `f36d520` → **revert แล้ว**

### เอกสารเขียนไว้ว่าอย่างไร — 6 จุด ตรงกันหมด

| ที่ | ข้อความ |
|---|---|
| **§25.1** (plan:1228) | *"ถ้าไม่ใช่จ่าย 0 แต่ **อาคารยังถูกหัก opexPerDay** (**บทลงโทษของ AFK**)"* |
| **§25.2** ตาราง | `AFK ทั้งวัน \| 0 \| หัก \| ทองลดลงวันละเท่า opex รวมทุกอาคาร` |
| **§24.2** (plan:1156) | "AFK ทั้งวันได้รายได้อาคาร **0** แต่ opex ยังถูกหัก (TARGET, ต้อง simulate)" |
| **§24.8 LP3** (plan:1212) | เกณฑ์ผ่าน: "AFK 30 วัน → รายได้ = 0 ทุกวัน, **opex ถูกหักครบ**" |
| **§25.3** (plan:1245) | รายการเทส: "**AFK 3 วัน opex ถูกหักครบ**" |
| `V9_Targeted_Fixes_Report.md:229, 323` | สเปก LP8: "วัน AFK 3 วัน → ไม่มีรายได้ **แต่ opex หักครบ 3 ครั้ง**" |

→ เทส `DailySettlementLp8V9Tests.AfkDay_NoIncome_ButOpexCharged` **ถูกเขียนขึ้นตามสเปกบรรทัดสุดท้ายนั้นเป๊ะ**
ไม่ใช่เทสที่บังเอิญ pin ของเก่า · การเขียนทับมันขัด **§16.4 "ห้ามแก้ test เพื่อให้ผ่าน"**

และ §25 **ไม่ได้ถูกยกเลิก** — `Project_Systems_Status.md:488` จัดมันไว้ในกลุ่ม "✅ ส่วนที่ยังใช้ได้เต็ม ๆ"

### แผนสั่งไว้แล้วว่าอาการนี้ให้ตัดสินที่ไหน

§25.2 บรรทัดถัดจากตาราง **ทำนายอาการนี้ไว้ล่วงหน้า**:

> ต้องระวัง: AFK ทั้งวันแล้วทองลด อาจทำให้ผู้เล่นหนี้ไม่ได้แล้วใช้แรงกดดัน **ให้พิจารณาใน simulation (§24.8 LP3)**

→ เจตนาคือ **"ตั้งใจให้เจ็บ · ส่วนจะเจ็บเกินไปไหม ให้ §16.3 / LP3 เป็นคนตัดสิน"** — **ยังค้างอยู่**

### อีกเรื่องที่เพิ่งรู้ — ชุดเปิด 9 หลังไม่ใช่เส้นทางที่ออกแบบไว้

§24.5 สคริปต์ 7 วันแรก (เริ่ม 5,000 — ตรงกับ§10.4-GOLD):

| วัน | ออกแบบไว้ | เงินสิ้นวัน |
|---|---|---|
| 1 | ปลูกผักกาด **ขายผลผลิตแรก** | ~5,200 |
| 3 | คราฟซอสขาย | ~5,800 |
| **5** | **ซื้ออาคาร หลังแรก (~3,000)** | ~3,300 |
| 7 | เสนอกู้ STARTER (ไม่บังคับ) | ~4,500 |

ขายก่อนตั้งแต่วันที่ 1 แล้วซื้ออาคาร**หลังเดียว**วันที่ 5
ชุดเปิด "9 หลัง 5,000 พอดีเป๊ะ" มาจากการคำนวณ greedy ของผมเอง — **ไม่มีในแผน**
ทางหนีตอนถังแตกที่§24.5 ออกแบบไว้คือ **"เมล็ดพืชให้เสมอ · เห็ด/ของป่าขายได้ (gather node)"** ไม่ใช่การยกเว้น opex

### K2 — อย่ายุบ

§3.4 ข้อ 5 (สัญญาธุรกรรม): *"หักหนี้หรือค่าใช้จ่ายไม่ได้: บันทึกผ่านระบบหนี้ที่มีอยู่ (`unpaidMaintenanceDebt`) **ห้ามหายเงียบ**"*
K2 (Q15, commit `4200eee`) คือ implementation ของข้อนี้ → **คงไว้**

### บทเรียน

ก่อนเสนอเปลี่ยนพฤติกรรมของระบบ ต้องเปิดแผนหาหัวข้อที่เกี่ยวก่อน ไม่ใช่อ่านแค่คอมเมนต์ในโค้ด
คอมเมนต์หนึ่งบรรทัดอาจเป็น**บทสรุปของกฎที่ออกแบบไว้ทั้งหน้า** — อย่าอ่านมันเป็นหลักฐานว่าเจตนาคืออะไร

---

## §DEBUG-HOTKEY-REMOVED — ถอด hotkey/grant ที่ตั้งไว้เพื่อเทส (owner 2026-12-06)

อาการ: กด New Game แล้วกระเป๋าฮีโร่มีของเต็ม ทั้งที่ควรเริ่มจากศูนย์

**แผนว่าไง:** ไล่ `Master_Plan_V9_rev76` · `Project_Systems_Status.md` · `Release_Readiness_Checklist.md`
→ **ไม่มีบทไหนออกแบบ debug grant hotkey ไว้** ไม่ชนแผน — เป็นการตัดสินของ owner ล้วน ๆ

### ต้นเหตุจริง — ไม่ใช่ hotkey

`Hero/HeroInventoryDebugGrantHost.cs` เติมของให้**ทุกครั้งที่เข้าเกม โดยไม่ต้องกดอะไร**
FriedEgg×2 · GrilledFish×2 · ChickenSalad×1 · Cucumber×3 แล้วเซ็ต Farming EXP=180 · Fishing EXP=7

⚠️ ไฟล์นี้**ไม่มี `#if UNITY_EDITOR`** → ถ้า build เกมจริงออกไป ผู้เล่นจะได้ของแถม + สกิลฟรีด้วย — บั๊กจริง ไม่ใช่แค่ความรก

### ที่ลบ (7 ไฟล์)

| ไฟล์ | เคยทำอะไร |
|---|---|
| `Tools/EditorPlayShiftGrantHotkeyBridge.cs` | ตัวดักปุ่ม Shift+ **ทั้งหมด** — B W F C D M K U 0 7 L P 9 ] N 8 |
| `Tools/TestItemGranter.cs` | F8 — 13 stack วัตถุดิบ |
| `Tools/RuntimeTestGoldHotkey.cs` | F9 / Shift+G — ทอง |
| `Tools/EditorPlayDungeonFloorSkipHotkey.cs` | Shift+ `.` `,` `/` — ข้ามชั้นดันเจี้ยน |
| `Hero/HeroInventoryDebugGrantHost.cs` | — (อัตโนมัติ) |
| `Hero/HeroSitRestDebugFoodGrantHost.cs` | legacy shim ของตัวข้างบน |
| `Hero/HeroSitRestDebugFoodGrantBridge.cs` | legacy shim ชั้นถัดไป |

ทั้ง 7 ตัวสร้างตัวเองด้วย `RuntimeInitializeOnLoadMethod` — เช็ก guid ใน `.unity`/`.prefab` แล้ว **ไม่มี scene ไหนอ้างถึง**

### ที่ห้ามลบ — ใช้ร่วมกับโค้ดเกมจริง

| ไฟล์ | ใครเรียก |
|---|---|
| `Tools/EditorPlayShiftHotkeyRules.cs` | `PlayerController.cs:53` · `PlayerStats.cs:141` · `CityDashboardPanel.cs:69,75` |
| `Tools/EditorPlayGrantMovementSuppressBridge.cs` | `PlayerController.cs:52` |

ตรวจแล้วว่าลบตัวดักปุ่มทิ้ง **ไม่ทำให้ 2 ตัวนี้ค้างสถานะ**:
`CommitComboHeldStates()` เขียน cache ให้ `WasShiftComboPressedThisFrame` เท่านั้น ซึ่งตอนนี้ไม่มีใครเรียกแล้ว
ส่วน `IsShiftComboHeld` ที่ PlayerController ใช้ **อ่านปุ่มสดทุกครั้ง ไม่พึ่ง cache**

### ที่ไม่แตะ (นอกขอบเขต "hotkey")

- **Editor เมนู** `FantasyMerchant/Debug/...` (P1-C grants, P3A craft kit, Season, Weather) — กดเองจากเมนูเท่านั้น ไม่เด้งขึ้นเองระหว่าง playtest
- **`Economy/InventorySystem.cs`** `[ContextMenu]` GiveCucumber / GiveTestSeeds — ไฟล์**ล็อก** (AGENTS.md) และกดเองจาก Inspector เท่านั้น → รอ owner สั่ง
- ไฟล์ `EditorPlay*Grant.cs` ที่เหลือ (~15) — เป็นแค่ static helper ไม่มี `Update()` ไม่มีใครเรียกก็ไม่ทำงาน · สองตัวยังถูกเมนู Editor เรียกอยู่ (`EditorPlayCraftTestKitGrant` ← P3A, `P1CManualTestGrantBridge` ← ErrorUx)

### แก้เพิ่ม 2 ไฟล์ (เฉพาะจุด)

- `UI/RuntimeEconomyHudStrip.cs` — ตัดข้อความบนจอที่โฆษณาปุ่มที่ไม่มีแล้ว + `Debug.Log` รายการปุ่ม + ฟิลด์ `loggedHint` ที่กลายเป็นขยะ → เหลือ `Gold | Day`
- `Tests/Editor/TestItemGranterHeroBagGrantTests.cs` — **เก็บไว้** ชื่อหลอก แต่เนื้อในเทส `HeroInventoryNpcShopGrantBridge` ซึ่งเป็นโค้ดร้านค้าจริง — แก้แค่ doc comment

### ผลเทส

| | ก่อน | หลัง |
|---|---|---|
| EditMode | 1709/1709 | **1706/1706** (−3 = `EditorPlayDungeonFloorSkipHotkeyTests` ที่ลบพร้อมเครื่องมือ) |
| PlayMode | 50/50 | **50/50** |

### เทสในเกม (owner)

1. กด New Game → เปิดกระเป๋าฮีโร่ (I) → **ควรว่าง** ไม่มีอาหาร debug
2. กด Shift+W / Shift+F / Shift+G / F8 / F9 → **ต้องไม่เกิดอะไรขึ้นเลย**
3. แถบ HUD บนสุด → เหลือแค่ `Gold: 5,000 | Day: 1`
4. เดินชนกำแพง/ต้นไม้ปกติ → ตัวละครยังเดินได้ปกติ (`EditorPlayGrantMovementSuppressBridge` ยังอยู่)

---

## §NEWGAME-LIVE-STATE — ลบ key อย่างเดียวไม่พอ (playtest 2026-12-06)

อาการ 2 ข้อ จากสาเหตุเดียว:

| อาการที่ owner เจอ | ต้นเหตุ |
|---|---|
| New Game → กระเป๋าฮีโร่มี **Flower Feed** ค้าง 1 ชิ้น | `HeroInventorySaveBridge.ClearSaved()` ลบแค่ PlayerPrefs · **`HeroInventorySystem` ตัวเป็น ๆ ยังถือช่องของรอบก่อนไว้ในหน่วยความจำ** — กระเป๋าที่ผู้เล่นเปิดคือ instance ไม่ใช่ key |
| Day 1 Conclusion ขึ้น **"Spouse gift: ChiliPepper x1"** ทั้งที่ยังไม่ได้แต่งงาน | `NPCRelationshipSaveBridge` เก็บ `married = true` ไว้ใน key ของมันเอง ซึ่ง New Game ไม่เคยล้าง → `MarriageSystem.GetMarriedNpcId()` resolve เมียเก่า (`puri`) ได้ |

ทั้งสองเคสคือ**รูปเดียวกันกับบั๊ก Merchant Lv.6**: ลบที่เก็บแล้ว แต่ไม่ได้ล้างของที่รันอยู่
คอมเมนต์ใน `NPCRelationshipSaveBridge` เตือนเรื่องนี้ไว้อยู่ก่อนแล้ว — *"Wiping only PlayerPrefs is insufficient…"*

### ที่แก้ (3 ไฟล์ เพิ่มอย่างเดียว ไม่แก้ของเดิม)

| ไฟล์ | เพิ่ม |
|---|---|
| `Inventory/HeroInventorySystem.cs` | `ClearAllBags()` — เมธอดใหม่ล้วน ๆ `_bags.Clear()` + `NotifyChanged()` |
| `NPC/NPCRelationshipSaveBridge.cs` | ย้ายไส้ในของ `DebugClearSave()` ออกมาเป็น `ClearSavedAndLiveState()` **ลอจิกเดิมทุกบรรทัด** · ContextMenu เรียกตัวใหม่แทน |
| `UI/OnboardingEntrySaveSlotBridge.cs` | `ResetProfileScopedProgress()` เรียกเพิ่ม 2 บรรทัด |

**ไม่แตะ `MarriageSystem.cs`** ซึ่งอยู่ในรายการ Stabilized ของ AGENTS.md — ต้นเหตุไม่ได้อยู่ที่นั่น มันอ่านสถานะที่ไม่มีใครล้างเฉย ๆ

### เทส

เพิ่ม 3 เคสใน `NewGameProfileResetV9Tests` (5 → 8)

- `AFreshProfile_EmptiesTheBagTheGameIsActuallyShowing`
- `AFreshProfile_ForgetsTheMarriageFromTheLastRun`
- `TheBackedUpMarriageKey_IsStillTheBridgesKey` — กัน fixture backup ผิด key แล้วลบ save จริงของ owner ทิ้ง

**Negative control:** ปิด 2 บรรทัดที่เพิ่ม → 8 เคสเหลือผ่าน 6 **ตก 2 เคสใหม่พอดี** → คืนโค้ด → 8/8 ผ่าน

| | ก่อน | หลัง |
|---|---|---|
| EditMode | 1706/1706 | **1709/1709** ✅ (+3 เคสใหม่) |
| PlayMode | 50/50 | **50/50** ✅ |

### เทสในเกม (owner)

1. **New Game → เปิดกระเป๋าฮีโร่ (I) → ว่างทุกช่อง** ไม่มี Flower Feed
2. **นอนจบวัน 1 → Day 1 Conclusion ต้องไม่มีบรรทัด Spouse gift** และ Console ต้องไม่มี `[Marriage] Spouse '…' gave a daily gift`
3. หัวใจ NPC ยังเป็น 0 ทุกคน (เปิด Relationship Panel ดู)

---

## §HEROSWAP-ONE-KEY — เอา H ออก เหลือ J ปุ่มเดียว (owner 2026-12-06)

อาการ: วันที่ 1 ของเกมใหม่ — กด **H แผงเปิด** · กด **J ขึ้น "Hero swap locked · Reach day 3, or hero level 2"**

### แผนว่าไง

| ที่มา | ข้อความ |
|---|---|
| `HeroSwapUnifiedOpenBridge.cs:3` | *"HS3 — **H and J share same panel**"* |
| `HERO_System_Integration_Checkpoints.md:205` | *"`HeroActiveSwapPanel.cs` (UI กด `J` / `H` ผ่าน `HeroSwapUnifiedOpenBridge`)"* |
| `UI_Polish_Implementation_Plan_v1_0.md:300` | *"HeroActiveSwapPanel **[J] | วันที่ 3 หรือ Lv.2 | ProgressCondition**"* |

สองปุ่ม**เปิดแผงเดียวกันอยู่แล้ว** (`HeroActiveSwapPanel`) — ไม่ใช่สองแผง
ปัญหาคือ**มันไม่ได้ผ่านประตูเดียวกัน**:

| ปุ่ม | เส้นทาง | ด่าน วัน 3 / Lv.2 |
|---|---|---|
| J | `HeroActiveSwapPanel.Update` → `TryOpenOrShowLocked` → `SetPanelOpen` | ✅ เช็ก |
| **H** | `HeroSwapPanel.Update:116` → `ToggleProgressionHeroPanel()` → `active.OpenPanel()` | ❌ **ไม่เช็ก** |
| ปุ่มบนจอ "Swap Hero" | `HeroSwapPanel.cs:414` → `TryOpenProgressionHeroPanel()` | ❌ **ไม่เช็ก** |

### ที่แก้ (2 ไฟล์)

| ไฟล์ | แก้ |
|---|---|
| `UI/HeroSwapPanel.cs` | ลบบล็อกดักปุ่ม H ใน `Update()` + ฟิลด์ `toggleKey` + แก้ doc comment |
| `UI/HeroSwapUnifiedOpenBridge.cs` | ใส่ด่าน `TryOpenOrShowLocked(HeroActiveSwapPanelKey)` ใน `TryOpenProgressionHeroPanel()` — **จุดเดียวที่ปุ่มบนจอกับ bridge วิ่งผ่าน** |

ด่านไม่ขึ้นซ้ำ: J เช็กด่านเองแล้วเรียก `SetPanelOpen` ตรง ๆ **ไม่ได้วิ่งผ่าน bridge**
การ**ปิด**แผงไม่ผ่านเงื่อนไขนี้ → ไม่มีทางโดนล็อกค้าง

### ⚠️ ขัดแผน — owner เคาะทับ

§HS3 ระบุไว้ว่า **"UI กด `J` / `H`"** คือต้องมีสองปุ่ม
owner ได้เห็นบรรทัดนี้แล้วเลือก **"เอา H ออก"** (2026-12-06) — บันทึกไว้เป็น override ไม่ใช่การตีความเอง

### ที่เจอระหว่างทาง — ยังไม่แตะ รอ owner

- **แผง dungeon picker ของ `HeroSwapPanel` เอง ไม่มีใครเปิดได้อีกแล้ว** — `OpenPanel()`/`TogglePanel()` ไม่มี caller จากข้างนอกเลย มีแต่ bridge ที่เรียก `ClosePanel()`
- `HeroSelectPanelOpenBridge.cs` — **ไม่มีใครเรียกเลยสักที่** (dead code)
- `CraftingStationProximityRules.ShouldSuppressHeroPanelToggle()` — ถูกเรียกจากบล็อกที่ลบไปที่เดียว → ตอนนี้ไม่มีใครเรียก
- H ยังเป็นปุ่ม interact ของ `CraftingStationUnifiedInteraction` และ `WeaponCraftingInteraction` — **ไม่แตะ ตอนนี้ H เหลืองานเดียวคือคราฟ**

### เทส

ไฟล์ใหม่ `HeroSwapHKeyRemovedV9Tests` 3 เคส · **negative control:** คืนโค้ดเก่า → ตก 2 ผ่าน 1 (ตัวที่ผ่านคือตัวกันไม่ให้ J หายไปด้วย ต้องผ่านทั้งสองขา)

| | ก่อน | หลัง |
|---|---|---|
| EditMode | 1709/1709 | **1712/1712** ✅ |
| PlayMode | 50/50 | **50/50** ✅ |

รัน `HeroSwapPanelTests` · `HeroSwapSystemTests` · `ProgressiveUIGatekeeperRulesTests` แยกด้วย → 15/15 ผ่าน

### เทสในเกม (owner)

1. วันที่ 1 **กด H → ต้องไม่มีอะไรขึ้น**
2. วันที่ 1 **กด J → ขึ้น "Hero swap locked"** เหมือนเดิม
3. ~~กดปุ่ม "Swap Hero" มุมซ้ายล่าง~~ — **รันไม่ได้: owner รายงาน  2026-12-06 ว่าไม่เห็นปุ่มนี้บนจอ**
   `BuildOpenButton()` ถูกเรียกใน `Awake()` และไม่มีโค้ดไหนปิดมัน — ทำไมถึงไม่ขึ้นจอ ยังไม่รู้
   อยู่นอกขอบเขตการแก้ครั้งนี้ และ commit `2ae7795` ไม่ได้แตะ `BuildOpenButton` — สภาพนี้มีมาก่อนแล้ว
   ด่านอยู่ที่ bridge แล้ว ปุ่มจะขึ้นหรือไม่ขึ้นก็เปิดแผงก่อนวันที่ 3 ไม่ได้ → **ไม่ใช่ตัวบล็อก**
4. พอถึงวันที่ 3 หรือ hero Lv.2 → **J เปิดแผงได้ปกติ**
5. เข้าใกล้โต๊ะคราฟ **กด H → ต้องยังคราฟได้เหมือนเดิม**

---

## §BUILDINGINCOME-PROVEN — PR001 จ่ายจริงในเกม (verified runtime 2026-12-06)

สิ่งที่ค้างมาตั้งแต่ commit `077723d` (สูตร 70%): ตัวเลข income ใหม่ใน `BuildingDB.json`
ผ่าน test หมด แต่ **ไม่เคยเห็นมันจ่ายจริงในเกมสักครั้ง** — รอบนี้เห็นแล้ว

### สิ่งที่ owner ทำ

ซื้อ **PR001 Sawmill** (200G) จาก Roy ที่ Building Shop → วางบนแท่นขวาใน CityIndoor
ซื้อเครื่องมือที่ Material Shop 425G → ขายคืนได้ 260G → ข้ามเกณฑ์ §25 (≥150) → นอน

### Console ที่ได้ (วันที่ 2)

```
[BuildingIncome] factors tier=1.00 happy=1.00 water=1.00 debt=1.00
[BuildingIncome] PR001 base=14 x1.000 paid=14
[CityFinance] day=2 overdue=0 loanDebt=0 installment=0 unpaidUpkeep=0
[DailySettlement] day=2 realPlayDay=True opex=6
```

### กระทบยอด — ทุกตัวเลขลงตัวพอดี

| รายการ | คำนวณ | ค่าบนจอ |
|---|---|---|
| Expense today | 200 (Sawmill) + 425 (เครื่องมือ) + 6 (opex) | **631G** ✓ |
| Income today | 5000 (SaveLoadSync) + 260 (ขายคืน) + 14 (PR001) | **5274G** ✓ |
| Balance | 5000 − 631 + 274 | **4643G** ✓ |
| Net Carbon | PR001 `carbonProduction` = 25 | **25 (Pollution 25%)** ✓ |
| Day 2 Conclusion net | 14 − 6 | **+8** ✓ |

### สองตัวเลขที่ดูเหมือนผิด — ตรวจแล้วไม่ใช่บั๊กของ branch นี้

**1. Day 2 Conclusion ขึ้น "Gold spent: -0" ทั้งที่จ่าย opex 6 ไป**

`SleepPanel.ShowDailySummaryBeforeSleep()` คิด earned/spent จาก `balanceDelta` ตัวเดียว
(`SleepPanel.cs:450-452`) — มันแยกเลขเดียวออกเป็นสองช่อง ไม่ได้อ่าน gross เข้า/ออกจริง
และ `dayStartBalance` ถูกจับใหม่ทุกครั้งที่ `Awake()` → เดินข้ามฉากก็รีเซ็ต
เลข +8 จึงเหลือแค่ส่วน settlement — **บังเอิญมาก่อน branch นี้**

**2. City Economy Dashboard ขึ้น "Income today: 5274G" / "Daily P&L: +4643G"**

รวม entry `SaveLoadSync` 5,000 ของเงินตั้งต้นเข้ามาด้วย → P&L เท่า balance พอดี
และ "Taxes (est.) 527G" = 10% ของ 5274 → พองตามต้นเหตุเดียวกัน
**เป็นข้อที่รายงานค้างไว้แล้วก่อนหน้านี้ ยังรอ owner เคาะ** — ไม่ได้แก้ใน branch นี้

**3. City Happiness 0% + คำเตือน utility 4 บรรทัด**

ถูกต้อง — ยังไม่ได้สร้าง UT001-UT004 และยังไม่มีอาคาร Amusement
`happy=1.00` ใน log ยืนยันว่า sentiment ยังไม่เข้า Riot band → ไม่บล็อกรายได้

### เทส

| | |
|---|---|
| EditMode | **1712/1712** ✅ |
| PlayMode | **50/50** ✅ |

### สถานะ

§25 real play day · opex · BuildingIncome · carbon · CityFinance — **เชื่อมกันครบและพิสูจน์ใน runtime แล้ว**

---

## §WT-ESG-NOINCOME — WT002 / WT003 ไม่ใส่ income (ตรวจ 2026-12-06 · ไม่แก้)

owner สั่งให้เอาสูตร 70% ไปลง WT002/WT003 ตามข้อที่รายงานไว้
ตรวจแล้ว **ข้อที่รายงานไว้ผิดเอง** — สองหลังนี้ไม่ใช่กับดัก จึงไม่ได้แก้ และรายงานไว้แทน

### 📗 แผนว่าไง

`Fantasy_Merchant_Master_Plan_V9_rev76.md:497` — ข้อเดียวที่แผนเขียนถึง WT002/WT003:

> "WT002 Wastewater ทุน 20,000 แต่ `opexGold` 20,000/24 ชม. … หากมี consumer จริง
> ให้ปรับเป็น ≤ 2% ของทุนต่อวัน (400 / 1,000) หากไม่มี consumer ให้บันทึกเป็น dead data"

และ Q7 ในตารางคำถามค้าง (`:853`) ถามเรื่อง **opex อย่างเดียว**
ค่า 400 / 1,000 ที่อยู่ใน `BuildingDB.json` ตอนนี้ **คือคำตอบของ §497 ที่ลงไปแล้ว**
แผน **ไม่เคยขอให้สองหลังนี้มีรายได้เป็นทอง**

ตารางดีไซน์ `Doc/Data/Waste Management  ESG/` — คอลัมน์มีแค่ Carbon Offset · Capacity ·
Sentiment · ค่าดำเนินการ · หน้าที่ — **ไม่มีคอลัมน์รายได้เลย**

### 📙 โค้ดทำอะไรอยู่

เหตุผลที่ commit `077723d` ให้เงิน PR001-003 + WT001 คือ **"ไม่มีโค้ดไหนเก็บผลผลิต"**
— `+Wood auto` / `+Iron auto` ไม่มี runtime ตัวไหนอ้างถึง id เหล่านั้นเลย **เหตุผลนั้นใช้กับ WT002/WT003 ไม่ได้**

| สิ่งที่สองหลังนี้คืน | ต่อสายแล้วหรือยัง |
|---|---|
| `carbonOffset` (WT002 = 20 · WT003 = 100) | ‎✅ `CityScoreManager.cs:236` — หักออกจาก netCarbon |
| `sentiment` (WT002 = 90 · WT003 = 100) | ‎✅ `CityScoreManager.cs:172` — เข้าค่าเฉลี่ย sentiment ของเมือง |
| sentiment → ตัวคูณรายได้ | ‎✅ `GetPassiveIncomeMultiplier()` — แถบ Happy (80-100) = **×1.1 กับทุกอาคาร** |
| netCarbon ≤ 0 | ‎✅ แถบ EcoCity — **+5 sentiment ให้ทุกอาคารในเมือง** |

คือเหตุผลเดียวกับที่ AF001 ไม่ได้ income ใน `077723d` — **มันจ่ายอยู่แล้วด้วยของอย่างอื่น
ให้ทองอีกคือจ่ายค่าอาคารหลังเดียวสองรอบ**

### 📕 ขัดกันตรงไหน

**ไม่ขัด** — แผนไม่เคยสั่งให้มีรายได้ ดีไซน์ไม่มีช่องรายได้ โค้ดจ่ายผลตอบแทนครบแล้ว
ตามกฎ 📗📙📕 ใน `AGENTS.md`: **แผนกับโค้ดตรงกัน = ไม่ใช่บั๊ก อย่าแก้**

### เช็กเพิ่ม — opex รายชั่วโมงเก่าเป็น dead path จริงหรือไม่

`BuildingDB.json` ยังเก็บ `opexGold` 20,000 / 50,000 ต่อ 24 ชม. ไว้เหมือนเดิม — คือเลขที่ §497 บอกว่าผิด
ไล่แล้ว: `BuildingSystem.HandleHourChanged()` (`:863`) เป็นที่เดียวที่อ่าน `opexGold`
แต่บรรทัดแรกคือ `if (OpexSettledDaily) return;` และ `OpexSettledDaily` เป็น `static readonly bool = true` (`:809`)
→ **เส้นทางรายชั่วโมงตายสนิท ไม่มีทางเกิด** · ทางจริงอ่าน `opexPerDay` (`:845`) คือ 400 / 1,000

### WT001 — owner เคาะแล้ว 2026-12-06: ปล่อยไว้ที่ 33/วัน

WT001 ก็อยู่หมวด Waste เหมือนกัน (carbonOffset 5 · sentiment 80) และตาราง ESG ก็ไม่มีช่องรายได้
แต่ `077723d` ให้มัน 33/วัน — **ถ้าเหตุผลข้างบนถูก WT001 ก็ไม่ควรได้** เป็นข้อที่ owner เคหยอนอยู่แล้ว
และ verify runtime ผ่านแล้ว

**owner เลือกปล่อยไว้ (2026-12-06)** — ส่วนต่าง 33 ทอง/วัน จากอาคาร 500 เล็กเกินกว่าจะคุ้ม
กับรอบเทสอีกหนึ่งรอบ · **§16.3 ออกแบบมาวัดเรื่องนี้พอดี** — ถ้า WT001 แรงเกินจริง ตัวจำลอง
จะโชว์เป็นตัวเลข แล้วค่อยปรับพร้อมตัวอื่นในรอบเดียว → **ไม่แก้ตอนนี้ ปิดคำถาม**

### สิ่งที่เปลี่ยนใน commit นี้

**ไม่มีไฟล์รันไทม์เลย** — `BuildingDB.json` ไม่ถูกแตะ เอกสารอย่างเดียว

---

## §DASH-INCOME-142 — "Income today" นับเงินโหลดเซฟเป็นรายได้ (2026-12-06)

owner เห็นบน dashboard วันที่ 3: **Income today 5,274G · Daily P&L +4,643G · Taxes (est.) 527G**
ทั้งที่เซฟเริ่มที่ 5,000 และของที่ขายจริงมีแค่ 260

### 📗 แผนว่าไง

`Fantasy_Merchant_Master_Plan_V9_rev76.md:744` — §14.2 หัวข้อ **"สถิติที่ต้องตัดออก"**:

> "`SaveLoadSync`, Refund (คืนอาคาร/ซ่อม/อัปเกรด), `LoanDisbursement` จากรายได้
> และให้ EXP เฉพาะการขายที่ commit แล้ว"

§14.1 ข้อ 2 ยังระบุว่า P&L รายวันคือ "Operating revenue − Operating expense" อัปเดต **"ปลายวัน"**

### 📙 โค้ดทำอะไรอยู่ — เจอ 2 ต้นเหตุ ไม่ใช่หนึ่ง

**ต้นเหตุ A — §14.2 ไม่เคยถูกใช้**

`SaveSystem.ApplyGold` (`:369`) เรียก `ledger.RecordIncome("SaveLoadSync", …)` → `LedgerSystem.RecordIncome` (`:67`)
บวกเข้า `todaySummary.GoldEarned` → dashboard อ่านค่านั้นตรง ๆ
เงินกู้กับเงินคืนก็เข้าทางเดียวกัน

**ต้นเหตุ B — ตัวเลขรายวันไม่เคยรีเซ็ต ถ้านอนบนเตียง**

`ledger.ResetTodaySummary()` ถูกเรียกที่เดียวคือ `SleepSequence.cs:106`
แต่ `SleepSequence.Begin()` มีแค่ 2 caller: `StaminaDepletionHandler` กับ `HeroGlobalSleepinessBridge`
— คือ **ทางหมดแรงล้ม** ไม่ใช่การนอนบนเตียง ซึ่งไปทาง `SleepPanel` และ **`SleepPanel` ไม่เรียกมันเลย**

หลักฐาน: หน้าจอของ owner เป็นวันที่ 3 แต่ยอดรวมยังมีของวันที่ 1 กับ 2 → รีเซ็ตไม่เคยทำงาน

### 📕 ขัดกันตรงไหน

แผนสั่งตัด 3 อย่างนี้ออกจากรายได้ โค้ดนับมันทั้งสาม และแผนสั่งให้เป็น "รายวัน"
โค้ดนับรวมทั้ง session → **เป็นบั๊กจริงทั้งสองข้อ**

### ข้อจำกัด: ไฟล์ล็อกอยู่กลางทาง

`LedgerSystem.cs` · `SaveSystem.cs` · `CityFinanceSystem.cs` อยู่ใน **Do Not Modify** ของ `AGENTS.md`
และ `LedgerSystem` ไม่เก็บยอดแยกราย source ไว้เลย → แก้ที่ต้นทางไม่ได้

สิ่งที่มีอยู่แล้ว: `LedgerSystem.RecordIncome` เรียก `ActivePlayDayTracker.NotifyIncome(source, amount)` ทุกครั้ง
และไฟล์นั้น **ไม่ได้ล็อก** → ใช้เป็นทางผ่าน เพิ่มบรรทัดเดียว ไม่แตะตรรกะเดิม

### ไฟล์ที่เปลี่ยน

| ไฟล์ | แก้อะไร |
|---|---|
| **ใหม่** `Economy/LedgerOperatingIncomeTracker.cs` | รายชื่อ source ที่ §14.2 สั่งตัด + ยอดรายได้ดำเนินงานของวัน |
| `Economy/ActivePlayDayTracker.cs` | **+1 บรรทัด** — ส่งต่อ (source, amount) ก่อน guard ของ §25 |
| `City/DailySettlementCoordinator.cs` | step (7) — รีเซ็ต tracker และ `LedgerSystem.Instance?.ResetTodaySummary()` |
| `UI/EconomyDashboardMetricsSnapshotRules.cs` | income อ่านจาก tracker แทน `GoldEarned` |
| `UI/CityDashboardPanel.cs` | "Today P&L" — เลขเดียวกัน โชว์ผิดอยู่คนละหน้า |
| `UI/EconomyDashboardHistoryRefreshBridge.cs` | "Today (live)" |
| `UI/EconomyDashboardHistoryDisplayRules.cs` | จุดของวันนี้บน sparkline |

**ไม่แก้:** `LedgerSystem` · `SaveSystem` · `CityFinanceSystem` · `SleepPanel` · `SleepSequence` · `BuildingDB.json`

เหตุผลที่รีเซ็ตอยู่ที่ settlement ไม่ใช่ `SleepPanel`: settlement คือจุดเดียวที่ทุกทางการขึ้นวันวิ่งผ่าน
(นอนเตียง · หมดแรง · เที่ยงคืน) · ทั้งสองหน้าสรุปอ่าน summary **ก่อน** `AdvanceDay()` → ไม่มีหน้าไหนเสียตัวเลข

### เทส

ไฟล์ใหม่ `EconomyDashboardOperatingIncomeV9Tests` 23 เคส

| | ก่อน | หลัง |
|---|---|---|
| EditMode | 1712/1712 | **1735/1735** ✅ |
| PlayMode | 50/50 | **50/50** ✅ |

**negative control:** คืนโค้ดรันไทม์กลับ → ตก 3 เคสจาก 43
(`LoadingASave_IsNotRevenue` 5000→0 · `ARefundOfABuilding` 200→100 · `TheSettlement_ClearsTheDayTallies` 400→0)
เคสที่ผ่านทั้งสองขาคือตัวปักกฎ §14.2 กับตัวกัน §25 ไม่เพี้ยน — ถูกแล้ว มันเป็น guard ไม่ใช่พฤติกรรมใหม่

แก้ `[SetUp]` ของเทสเดิม 2 ไฟล์ (`EconomyDashboardMetricsSnapshotRulesTests` · `EconomyDashboardHistoryDisplayRulesTests`)
เพิ่ม `LedgerOperatingIncomeTracker.ResetForNewDay()` เพราะ tracker เป็น static — **assertion เดิมไม่ถูกแก้สักบรรทัด** (§16.4)

### เทสในเกม — รอ owner

1. **New Game → เปิด Economy Dashboard ทันที (วันที่ 1 ยังไม่ทำอะไร)**
   → `Income today: 0G` · `Daily P&L: +0G` · `Taxes (est.) 0G` · **`Balance: 5,000G` ต้องเต็ม**
   (เดิมจะขึ้น Income 5,000 / Taxes 500)
2. **ขายของให้ได้สัก 100 ทอง → เปิด dashboard**
   → `Income today` ขึ้นตามยอดขายจริง · `Taxes` = 10% ของยอดนั้น
3. **ซื้ออาคาร แล้วขายคืนทันที**
   → เงินคืน **ไม่เข้า Income today** (เป็น refund ตาม §14.2) · Balance ขึ้นตามปกติ
4. **นอน → ตื่นมาเปิด dashboard**
   → `Income today` กับ `Expense today` **กลับเป็น 0** (เดิมค้างข้ามวัน)
5. **กด C เปิด City Dashboard**
   → `Today P&L` ต้องตรงกับ Economy Dashboard ไม่ใช่เท่า Balance
6. **กู้เงิน STARTER_LOAN**
   → เงินกู้เข้า Balance แต่ **ไม่ขึ้น Income today** (`LoanDisbursement` ตาม §14.2)

### รู้ไว้ — ยังไม่ได้ทำ รอ owner

- **ฝั่งรายจ่ายยังรวม CapEx** — §14.1 ข้อ 2 ขอให้แยก CapEx / Financing / Refund ออกจาก operating expense
  ตอนนี้ "Expense today" ยังรวมค่าซื้ออาคาร · **§14.2 พูดถึงรายได้อย่างเดียว จึงแก้แค่ขาเดียว**
- **`EditorTestGold` / `P1CManualTestGold` ยังนับเป็นรายได้** — §14.2 ไม่ได้เอ่ยถึง และทั้งคู่เป็น editor-only
- **tracker ไม่ถูก persist** — โหลดกลางวันแล้วยอดจะเริ่มที่ 0 — เหมือน `todaySummary` ที่ไม่ persist เหมือนกัน

## §DASH-BASELINE-TIMING — baseline ถูกจับก่อนเซฟโหลด และจับใหม่ทุกครั้งที่เปลี่ยนฉาก (2026-12-06)

ต่อจาก §DASH-INCOME-142. owner playtest รอบยืนยันของ §14.2 ผ่านแล้ว แต่ในภาพเดียวกันโผล่เลขสองจุดที่ไม่ตรง:

| ที่เห็น | ควรเป็น |
|---|---|
| Economy Dashboard history `Day -1: +5000G` | `+0G` — วันนั้นแค่โหลดเซฟ |
| Day 2 Conclusion `Gold earned: +0 / Gold spent: -0` | วันนั้นซื้ออาคาร 1,500 ขายคืน 750 |

### 📗 แผนว่าไง

`Fantasy_Merchant_Master_Plan_V9_rev76.md:729` — §14.2 "สถิติที่ต้องตัดออก":

> "`SaveLoadSync`, Refund (คืนอาคาร/ซ่อม/อัปเกรด), `LoanDisbursement` จากรายได้"

§14 หัวข้อ: "ทุกตัวเลขอ่านจาก Ledger"

### 📙 โค้ดทำอะไรอยู่ — รากเดียว สองที่

ทั้งสองที่**ไม่ได้อ่าน Ledger** แต่จำ baseline ของยอดเงินไว้เอง แล้วลบกันตอนสิ้นวัน

**A — `EconomyDashboardHistoryDayAdvanceBridge.cs:13-18`**
`Bootstrap()` เป็น `[RuntimeInitializeOnLoadMethod(AfterSceneLoad)]` ซึ่งรัน **ก่อน** `SaveSystem` ใส่เงิน
→ `dayStartGold = 0` → นอนคืนแรกได้ `pnl = 5000 - 0`

**B — `SleepPanel.cs:78`**
`Awake()` เรียก `CaptureDayStartSnapshot(force: true)` และ SleepPanel **ไม่มี `DontDestroyOnLoad`**
→ เข้าร้านทีนึงมันถูกทำลายแล้วสร้างใหม่ → baseline ขยับมาอยู่หน้าประตูร้าน

ตรงกับ log ทั้ง 3 วัน: วัน 3 กู้ 10,000 ที่ `ShopInterior_ApeLoan` แล้วกลับ Main → สรุปวันเห็นแค่ −550 (ค่างวด)

### 📕 ขัดกันตรงไหน

แผนบอกว่าเงินโหลดเซฟไม่ใช่รายได้ โค้ดรายงานมันเป็นกำไร → **ขัด เป็นบั๊ก**
สรุปวันควรสรุปทั้งวัน ไม่ใช่เฉพาะช่วงหลังเข้าร้านครั้งสุดท้าย → **ขัด เป็นบั๊ก**

### สิ่งที่แก้

| ไฟล์ | แก้อะไร |
|---|---|
| `LedgerOperatingIncomeTracker.cs` | เพิ่ม `SaveSyncTotalGold` — ยอดสะสมของ `SaveLoadSync` ทั้ง session (ไม่รีเซ็ตรายวัน) |
| `SleepDaySummaryBaselineStore.cs` **(ไฟล์ใหม่)** | เก็บ baseline แบบ static key ด้วย day index → รอดการเปลี่ยนฉาก |
| `SleepPanel.cs` | แก้เฉพาะ `CaptureDayStartSnapshot` + บรรทัด `balanceDelta` |
| `EconomyDashboardHistoryDayAdvanceBridge.cs` | หักส่วนที่มาจาก `SaveLoadSync` ออกจาก pnl |

ไม่แตะไฟล์ล็อก: `SaveSystem.cs:369` เป็นต้นทางของสัญญาณ แต่อ่านผ่าน `ActivePlayDayTracker.NotifyIncome` ที่มีอยู่แล้ว

### ✅ Checklist

- [x] EditMode **1744/1744** (1735 + 9 ใหม่)
- [x] negative control — revert `EconomyDashboardHistoryDayAdvanceBridge.cs` แล้ว **3/9 fail**
- [x] guid ใหม่ 2 ตัว ไม่ชน · ไม่มี class ชื่อซ้ำ
- [x] **runtime จริง** — owner เทส 2026-12-19 ข้อ ①② ผ่าน · ข้อ ③ แก้เพิ่มในรอบที่ 2

### วิธีเทสในเกม

1. โหลดเซฟ → นอนเลยโดยไม่ทำอะไร → กด **L** → history ต้องเป็น `+0G` (เดิม `+5000G`)
2. วันถัดมา ซื้ออาคาร → **เข้าออกร้าน/ช่วงฉากอย่างน้อย 1 ครั้ง** → นอน → Day Conclusion ต้องเห็นยอดที่ใช้ไปจริง (เดิมเป็น 0)
3. กู้เงิน → นอน → history ของคืนนั้นต้องไม่มีเงินกู้อยู่

### รอบ playtest 2026-12-19 — ข้อ ①② ผ่าน ข้อ ③ ไม่ผ่าน → แก้เพิ่ม

| ข้อ | หลักฐาน | ผล |
|---|---|---|
| ① history ไม่นับเงินโหลดเซฟ | วัน 3 กด `L`: `Day -1: +0G` · `Today: +0G` | ✅ (เดิม `+5000G`) |
| ② Day Conclusion ข้ามฉาก | ซื้อ EC003 1500 ที่ CityIndoor + opex 50 → `Gold spent: -1550` | ✅ (เดิม `-0`) |
| ③ เงินกู้ | กู้ 10,000 → **`Gold earned: +9400`** | ❌ |

วันที่ 4: `3450 + 10000 − 550 (ค่างวด) − 50 (opex) = 12850` → delta `+9400`
ขณะที่ dashboard ข้าง ๆ อ่าน `Income today: 0G` ถูกแล้ว — **สองหน้าจอคนละสูตร**

ราก: ตัวนับที่เพิ่มรอบก่อนนับเฉพาะ `SaveLoadSync` ทั้งที่ §14.2 ระบุไว้ 3 อย่าง
(`SaveLoadSync` + `LoanDisbursement` + Refund) และ `CityFinanceSystem.cs:186` ใช้ `RecordIncome("LoanDisbursement", principal)`
ซึ่ง**อยู่ใน exclusion list ของ tracker อยู่แล้ว** → แก้ด้วยกลไกเดิม ไม่ต้องเพิ่มระบบ

`SaveSyncTotalGold` → `NonOperatingIncomeTotalGold` (นับทุก source ที่ `IsOperatingIncome()` ตอบ false)

ผลหลังแก้:

| กรณี | Day Conclusion / history |
|---|---|
| กู้ 10,000 · ค่างวด 550 · opex 50 | `−600` (เดิม `+9400`) |
| ซื้ออาคาร 1500 · ขายคืน 750 | `−1500` (เดิม `−750`) — **ตรงกับ dashboard แล้ว** |

⚠หมายความว่า Day Conclusion **จะไม่เท่ากับเงินในกระเป๋าอีกต่อไป** เพราะมันกลายเป็น P&L ตาม §14.2
ไม่ใช่ส่วนต่างยอดเงิน — เป็นไปตามที่แผนขอ แต่เปลี่ยนความหมายของตัวเลข

### ✅ Checklist รอบที่ 2

- [x] EditMode **1746/1746** (เพิ่ม 2 เทส: เงินกู้ / ขายคืนอาคาร)
- [x] negative control — ถอดการหักออก → **5/11 fail**
- [x] **runtime จริง** — owner เทสข้อ ③ ซ้ำผ่าน 2026-12-19 (`Gold earned: +0` · `Gold spent: -550`) · merge `b83f571`

### ยังค้าง — ไม่ได้แก้รอบนี้

- ➡️ **ทำต่อแล้วใน §DASH-EXPENSE-141** · §14.1 ข้อ 2 ขอ "แยก CapEx/Financing/Refund" — **ทำครบแล้วเฉพาะฝั่งรายได้** ฝั่งรายจ่ายยังไม่แยก
  ผลที่เห็น: ซื้ออาคาร (CapEx) กับค่างวดเงินกู้ (Financing) ยังถูกนับเป็นรายจ่าย operating
  เช่น กู้ 10,000 คืนงวด 550 → โชว์ `−600` ทั้งที่ operating จริงคือ `−50` (opex อย่างเดียว)
- สองฝั่งใช้คนละกลไก: dashboard อ่าน `OperatingIncomeToday` ส่วน history/Day Conclusion ใช้ balance delta หักตัวที่ §14.2 ตัด
  ตอนนี้ให้ผลเท่ากันแล้ว แต่ยังเป็นคนละทาง
  รวมเป็นสูตรเดียวได้ แต่มีความเสี่ยงเรื่องลำดับ event: `GameBootstrapper` สมัคร `OnDayAdvanced` ก่อน bridge นี้
  → settlement รีเซ็ต tally ไปก่อน bridge จะอ่าน ถ้าเปลี่ยนไปอ่าน tally ตอนนี้จะได้ 0 ทุกวัน

## §DASH-EXPENSE-141 — ค่าซื้ออาคารกับค่างวดกู้ ไม่ใช่รายจ่ายของวัน (2026-12-19)

ปิดครึ่งที่เหลือของ §DASH-INCOME-142 · สาขา `feature/v9-141-operating-expense`

### 📗 แผนว่าไง

`Fantasy_Merchant_Master_Plan_V9_rev76.md`

> §14.1 แถว 2: "P&L รายวัน | Operating revenue − Operating expense (E05) แยก CapEx/Financing/Refund | ปลายวัน + พรีวิวระหว่างวัน"
>
> §3.1 E02: "แยกหมวด 5 ประเภทในรายงาน: Operating revenue, Operating expense, Capital expenditure, Financing, Refund"
>
> §3.2: "`SaveLoadSync` | Technical | ต้องตัดออกจากสถิติทุกอย่าง"

**หาไม่เจอ:** ตารางจัดหมวดฝั่งรายจ่าย — §3.2 มีเฉพาะแหล่งรายได้ จึงถาม owner

### 📙 โค้ดทำอะไรอยู่ (ก่อนแก้)

ทุกที่ใช้ `GoldSpent` ก้อนเดียว และ `LedgerSystem.TryRecordExpense` รับชื่อรายจ่ายมาแต่ไม่ส่งต่อให้ใคร

### 📕 ขัดกันตรงไหน

ซื้ออาคาร 1,500 + opex 50 → dashboard ขึ้น `-1550` ทั้งที่ E05 คือ `-50` → **ขัด เป็นบั๊ก**

### owner เคาะ 2026-12-19

| เรื่อง | คำตอบ |
|---|---|
| แก้ `LedgerSystem.cs` (ไฟล์ล็อก) | อนุมัติ **1 บรรทัด** |
| อะไรเป็นเงินลงทุน (CapEx) | **ของถาวรทั้งหมด** — ซื้อ/อัปเกรดอาคาร · อัปเกรดบ้าน · สาธารณูปโภค · อัปเกรดอุปกรณ์ · เฟอร์นิเจอร์และของแต่งร้าน Robin |
| Financing | ค่างวดกู้ · จ่ายคืนเอง |
| ที่เหลือ | รายจ่ายปกติ — opex · ค่าบำรุง · ค่าซ่อม · ของในร้าน · โทษตาย |
| หน้า Day Conclusion | **คงเดิม** แสดงเงินที่จ่ายทั้งหมด — `SleepPanel.cs` ไม่ถูกแตะ |

### อาการเดียวกันอยู่ที่ไหนบ้าง — แก้ครบทั้ง 5 จุด

| จุด | ไฟล์ |
|---|---|
| Economy Dashboard `Expense today` / `Daily P&L` | `EconomyDashboardMetricsSnapshotRules.cs` |
| City Dashboard `Today P&L` | `CityDashboardPanel.cs` |
| history บรรทัด `Today (live)` | `EconomyDashboardHistoryRefreshBridge.cs` |
| จุดของวันนี้บน sparkline | `EconomyDashboardHistoryDisplayRules.cs` |
| history ที่ล็อกตอนนอน | `EconomyDashboardHistoryDayAdvanceBridge.cs` |

ไฟล์อื่น: **ใหม่** `LedgerExpenseCategoryRules.cs` (กฎจัดหมวด) · `LedgerOperatingIncomeTracker.cs` (ยอดแต่ละหมวด)
· `LedgerSystem.cs` **+1 บรรทัด** · `EconomyDashboardRuntimeUiBridge.cs` (บรรทัดที่สองใต้ Daily P&L)

ช่อง `Consumption` ยังเป็นยอดจ่ายรวมเหมือนเดิม

### เทส

| | ก่อน | หลัง |
|---|---|---|
| EditMode | 1746/1746 | **1781/1781** ✅ |
| PlayMode | 50/50 | **50/50** ✅ |

negative control: ถอดบรรทัดใน `LedgerSystem` → ตก 11/51 · ถอดการบวกคืนใน history → ตก 4/51

**แก้ค่าคาดหวังของเทสเดิม 2 ตัว** ใน `DaySummaryBaselineSnapshotV9Tests` เพราะ owner เปลี่ยนกฎ ไม่ใช่เพื่อให้ผ่าน
- คืนที่กู้เงิน `-600` → `-50`
- ซื้อแล้วขายคืน `-1500` → `0` · เทสเดิมใช้ชื่อ `"BuildingBuy"` ซึ่งเกมไม่เคยส่ง ของจริงคือ `"NpcBuildingBuy"`

### ✅ Checklist

- [x] EditMode · PlayMode · negative control 2 จุด
- [x] guid ไม่ชน · ไม่มีชื่อคลาสซ้ำ
- [x] **runtime จริง** — owner เทสผ่านครบ 2026-12-19

### ผลเทสในเกม — ✅ ผ่าน (owner 2026-12-19)

owner นอนเพิ่มหนึ่งคืน จึงเป็นวัน 4–5 แทนวัน 3–4 · ตัวเลขตรงทุกช่อง

| จังหวะ | ที่เห็น |
|---|---|
| ซื้อ EC003 | Balance 3500 · Expense 0 · P&L +0 · CapEx 1500 · หน้า `C` P&L +0 |
| กู้ 10,000 | Balance 13500 · Income 0 · P&L +0 · Financing +10000 / -0 |
| นอน | Day 4 Conclusion `Gold spent: -2100` · `Gold earned: +0` |
| เช้าวัน 5 | Balance 12900 · history `Today: -50G` · ทุกหมวดกลับเป็น 0 |
| ซื้อแล้วขายคืน | Balance 12150 · CapEx 1500 · Refunds 750 · P&L +0 |

### วิธีเทสที่ใช้

เริ่ม New Game (5,000) แล้วนอน 2 คืนโดยไม่ทำอะไร เพราะปุ่ม `L` เปิดวันที่ 3

1. **วัน 3 ซื้อ Bank (EC003) 1,500 แล้ววาง → กด `L`**
   → `Expense today: 0G` · `Daily P&L: +0G` · บรรทัดใต้ `CapEx: 1500G` · `Balance: 3500G` · กด `C` → `Today P&L: +0 gold`
2. **กู้ STARTER_LOAN → กด `L`**
   → `Income today: 0G` · `Daily P&L: +0G` · `Financing: +10000G / -0G` · `Balance: 13500G`
3. **นอน** → Day 3 Conclusion `Gold spent: -2100` (1,500 + opex 50 + งวด 550 · แบบเดิม)
   → กด `L` วันถัดมา: history `Today: -50G` · CapEx/Financing กลับเป็น 0
4. **วัน 4 ซื้อ Bank อีกหลังแล้วขายคืนที่ร้านทันที → กด `L`**
   → `CapEx: 1500G` · `Refunds: 750G` · `Daily P&L: +0G`

### เจอระหว่างทาง — ➡️ ทำต่อใน §COLLAPSE-DAY-SUMMARY

**สรุปวันตอนหมดแรงล้ม** (`SleepSequence.cs:65-70`) เป็นคนละโค้ดกับการนอนเตียง และยังไม่เคยถูกแก้:
- อ่าน `GoldEarned` ตรง ๆ → เงินกู้และเงินโหลดเซฟยังขึ้นเป็น Gold earned (ขัด §14.2)
- ใช้ `TotalDaysElapsed + 1` หลัง `AdvanceDay()` แล้ว ส่วน `SleepPanel` ใช้ `TotalDaysElapsed` → เลขวันน่าจะเกินไป 1

## §COLLAPSE-DAY-SUMMARY — ล้มหรือโดนเที่ยงคืน แล้ววันกับเงินผิด (2026-12-19)

สาขา `feature/v9-collapse-day-summary` · ต่อจากข้อที่เจอระหว่าง §DASH-EXPENSE-141

### อาการที่วัดได้บนโค้ดเดิม

เล่นวัน 4 · กู้ 10,000 · ซื้ออาคาร 1,500 · งวด 550

| | สรุปขึ้นว่า | ตื่นวัน | งวดที่ถูกหัก |
|---|---|---|---|
| หมดแรง | Day **5** · earned **+10000** · spent -1500 (ไม่มีงวด) | 5 | 1 |
| เที่ยงคืน | Day **6** · **+0 / -0** | **6** | **2** |

### 📗 แผนว่าไง

`Fantasy_Merchant_Master_Plan_V9_rev76.md`

> §2: "นอน | AdvanceDay + save + Merchant EXP 15 | คงเดิม ชำระรายได้/ค่าใช้จ่ายรายวันครั้งเดียว"
>
> §2 ตารางเวลา: "24:00 | 900 | นอนบังคับผ่าน bridge เดิม"
>
> §14.2: ตัด "`SaveLoadSync`, Refund …, `LoanDisbursement` จากรายได้"

### 📙 โค้ดทำอะไรอยู่ · 📕 ขัดตรงไหน

| อาการ | ต้นเหตุ (บรรทัดบน `main` ก่อนแก้) |
|---|---|
| วันข้าม 2 วัน หักเงินซ้ำ | `GameBootstrapper.cs:390` นับวันตอนเที่ยงคืน แล้ว `SleepSequence.cs:51` นับซ้ำ — ขัด §2 |
| เงินกู้เป็น Gold earned | `SleepSequence.cs:68` อ่าน `GoldEarned` ตรง ๆ — ขัด §14.2 |
| ไม่รวม opex/งวดกู้ · เที่ยงคืนได้ 0 | `SleepSequence.cs:50` จำยอดก่อนตัดบัญชี ซึ่งตอนเที่ยงคืนถูกตัดไปแล้ว |
| เลขวันเกิน 1 | `SleepSequence.cs:67` ใช้ `+ 1` · ผลพ่วง: รายงานเดือนและตัวนับของที่เก็บข้ามวันถัดไป |
| Dungeons cleared เป็นยอดทั้งเกม | `SleepSequence.cs:116` ไม่หักยอดตอนเช้า |
| คืนถัดไปบนเตียงสรุปรวม 2 วัน | `SleepPanel` ไม่จับ baseline ใหม่หลังล้ม |
| อ่านสรุปค้างจนเลยเที่ยงคืน/02:00 แล้ววันเพิ่มอีก | นาฬิกาเดินต่อหลังหน้าสรุป |

owner อนุมัติแก้เรื่องเที่ยงคืนพร้อมกัน 2026-12-19

### สิ่งที่แก้

| ไฟล์ | แก้อะไร |
|---|---|
| **ใหม่** `Economy/ClosedDayTotals.cs` | ยอดของวันที่เพิ่งตัดบัญชี |
| `City/DailySettlementCoordinator.cs` | +1 บรรทัด จับยอดก่อนรีเซ็ต |
| `Core/SleepSequence.cs` | ไม่นับวันซ้ำ · เลขวัน · ยอดเงิน · ดันเจี้ยนเฉพาะวันนี้ · ตั้ง 06:00 ทันทีที่วันจบ |
| `Player/StaminaDepletionHandler.cs` | จำว่าล้มในวันไหน |
| `UI/SleepPanel.cs` | จับ baseline ใหม่หลังล้ม (หน้านอนเตียงคงเดิม) |
| `UI/SleepDaySummaryBaselineStore.cs` | จำยอดดันเจี้ยนของเช้าวันก่อนหน้า |

ไม่แตะไฟล์ล็อก

### เทส

| | ก่อน | หลัง |
|---|---|---|
| EditMode | 1781/1781 | **1792/1792** ✅ |
| PlayMode | 50/50 | **50/50** ✅ |

`CollapseDaySummaryV9Tests` 11 เคส เดินทั้งสายจริง: นาฬิกา → บังคับนอน → ตัดบัญชี → สรุป
negative control: ใช้ 3 ไฟล์เดิมจาก `main` → **ตก 11/11**

### ✅ Checklist

- [x] EditMode · PlayMode · negative control
- [x] guid ไม่ชน · ไม่มีชื่อคลาสซ้ำ · ไม่แตะไฟล์ล็อก
- [x] runtime รอบ 1 (owner 2026-12-19) — ❌ **ไม่ผ่าน** เที่ยงคืนไม่พากลับบ้าน → แก้ในรอบที่ 2 ข้างล่าง
- [x] runtime รอบ 2 (owner 2026-12-19) — ผ่าน 3 ใน 4 · หน้าสรุปหลังเที่ยงคืนแวบปิด → แก้ในรอบที่ 3
- [x] runtime รอบ 3 (owner 2026-12-19) — ✅ หน้าสรุปค้างจนกด Close · แต่เห็นว่าหลอดสูงสุดตกเป็น 100/100 → แก้ในรอบที่ 4
- [x] **runtime รอบ 4 (owner 2026-12-19) — ✅ ผ่าน · ปิดหัวข้อนี้**

### รอบที่ 2 — owner เล่นแล้วเจอว่าไม่มีใครพาไปนอน

ภาพ owner 11:24:44 อยู่ `CityIndoor`: วันขยับและหักเงินถูก แต่ไม่วาร์ปกลับบ้าน ไม่มีสรุป · 11:25 stamina 0 ยังเดินได้

| ต้นเหตุ | ไฟล์ | แก้ |
|---|---|---|
| ตัวสั่งนอนเกิดครั้งเดียวและไม่มี `DontDestroyOnLoad` เข้าประตูแรกก็ถูกทำลาย | `StaminaDepletionHandler.cs` | ให้รอดข้ามฉาก |
| หาจุดเกิดด้วยแท็ก `HouseSpawn` ที่ไม่มีในโปรเจกต์ | `StaminaDepletionHandler.cs` | ใช้ทางกลับบ้านเดียวกับตอนตาย (`DeathRespawnHouseBedBridge`) ตื่นบนเตียง |
| แผงสรุปใน `Main` ปิดอยู่ · เปิดครั้งแรก `Awake()` สั่งปิดตัวเอง → จอดำ | `SleepSequence.cs` | ปลุกแผงก่อนแล้วค่อยแสดง |
| `SleepPanel` ยังไม่ตื่นจนกว่าจะเปิดครั้งแรก จึงไม่มีใครจับ baseline เช้าวันใหม่ | `SleepSequence.cs` | จับเองตอนตื่น |
| เที่ยงคืนตีขณะนอนเตียงอยู่จะเริ่มนอนซ้อน | `StaminaDepletionHandler.cs` + property 1 ตัวใน `SleepPanel.cs` | ถ้าเตียงกำลังจบวัน ให้ข้าม |

**stamina 0 — owner เลือกตามแผน §22.4** ("stamina 0 → ตีไม่ได้ ตีได้อีกเมื่อพัก +30 ที่ rest spot")
→ ไม่ส่งกลับบ้านและไม่จบวันแล้ว · ขึ้นข้อความเตือนเดิม (E-T06)

**ทำไมเทสรอบแรกจับไม่ได้:** EditMode สร้างตัวพวกนี้ขึ้นเองและ `Awake()` ไม่ทำงาน
รอบนี้จึงเล่นฉากจริงด้วยโค้ด `CityIndoor` · `Dungeon` · `ShopInterior_Building` → เที่ยงคืน → ได้ผลเหมือนกันทั้ง 3 ที่:
สรุปถูกวัน · ข้ามวันเดียว · หักงวดเดียว · ตื่นบนเตียง 06:00 · เดินได้ · เซฟแล้ว
เทสถาวร: `ForcedSleepPlayModeTests` 2 เคส (ถอดการแก้ → ตก 2/2)

| | รอบ 1 | รอบ 2 |
|---|---|---|
| EditMode | 1792/1792 | **1792/1792** ✅ |
| PlayMode | 50/50 | **52/52** ✅ |

### ผลเทสในเกม รอบ 2 (owner 2026-12-19)

| จังหวะ | ที่เห็น | |
|---|---|---|
| stamina 0 ในเมือง | ขึ้น "Out of stamina — rest or eat food." · ยังอยู่ CityIndoor · Day 2 | ✅ |
| เที่ยงคืน Day 2 | นับวันครั้งเดียว · `loanDebt=10450` · 13,500 → 12,900 | ✅ |
| กลับบ้าน | ในบ้าน Day 3 06:01 · stamina เต็ม | ✅ |
| หน้าสรุป Day 2 | เข้าบ้านกับเซฟในวินาทีเดียวกัน (11:54:59) — แวบปิดก่อนอ่าน | ❌ |
| นอนเตียง Day 3 | `Gold spent: -600` · Day 4 · `loanDebt=9900` · 12,300 | ✅ |

### รอบที่ 3 — หน้าสรุปแวบปิด

📗 สเปกเดิม `FantasyMerchant_MasterPlan_v7.md`: "[ปิด] button → close panel"
📙 `SleepSequence.cs` ปิดเมื่อ `Input.anyKeyDown` — ปุ่มหรือคลิกใดก็ได้
📕 ขัดสเปก และผู้เล่นที่กำลังกด WASD ตอนเที่ยงคืนจะไม่ได้เห็นหน้าสรุปเลย

แก้: ปิดด้วยปุ่ม Close อย่างเดียว เหมือนนอนเตียง
เล่นฉากจริงยืนยัน: ค้างให้อ่าน · คลิกโดน Close จริง ตำแหน่งเดียวกับทางเตียง · กดแล้วตื่นและเดินได้ (CityIndoor · Dungeon)
EditMode 1792/1792 · PlayMode 52/52

### ผลเทสในเกม รอบ 3 (owner 2026-12-19) — ✅ หน้าสรุปผ่าน

12:10:59 เที่ยงคืนขณะเดินอยู่ในเมือง → `Day 2 Conclusion` · `+0` · `-2100` · ค้าง 17 วินาทีจนกด Close (12:11:20)
→ ตื่นในบ้าน Day 3 06:01 · 12,900 ทอง

### รอบที่ 4 — หลอดสูงสุดหายหลังถูกพากลับบ้าน

ภาพเดียวกัน: ในเมือง HP 130/130 · stamina 125/125 → ตื่นมา **100/100 ทั้งคู่**

| | |
|---|---|
| ต้นเหตุ | `StaminaDepletionHandler` โหลด Main เองโดยไม่เก็บ snapshot เหมือนประตูอื่น — บั๊กชนิดเดียวกับ **BARN-VIT-1** / **DUN-VIT-1** |
| แก้ | +1 บรรทัด `PlayerVitalsScenePersistBridge.CaptureActivePlayerBeforeSceneLoad()` |
| ผลพ่วงที่ต้องปิด | พอจำค่าแล้ว HP ที่เหลือน้อยจะติดมาด้วย · แผน §24.1 "24:00 นอน | บังคับนอน, เซฟ, คืน HP/stamina, EXP +15" แต่โค้ดคืนแค่ stamina → `SleepSequence.cs` +1 บรรทัดคืน HP |
| ฉากจริง | CityIndoor และ Dungeon: 40/130 · 10/125 → ตื่น **130/130 · 125/125** |
| เทส | EditMode **1793/1793** · PlayMode **53/53** · ถอดสองบรรทัด → ตกทั้งคู่ |

### ผลเทสในเกม รอบ 4 (owner 2026-12-19) — ✅ ผ่าน

CityIndoor Day 1: HP 130/130 · stamina 125/125 → เที่ยงคืน → ในบ้าน Day 2 06:02: **130/130 · 125/125**
log: นับวันครั้งเดียว (`TotalDaysElapsed=1`) · ตัดบัญชีครั้งเดียว · เซฟแล้ว · ไม่มี error

### เจอระหว่างทาง — ไม่ได้แก้ รอ owner

- **ตายแล้วกลับบ้าน หลอดสูงสุดตกเป็น 100/100 เหมือนกัน และได้ HP เต็มแทนที่จะได้บางส่วน** — พิสูจน์ในฉากจริงแล้ว
  `DeathPenaltyHandler.cs:211` โหลด Main เองโดยไม่เก็บ snapshot · มีอยู่เดิมบน `main`
- **ซื้อของตั้งแต่วันแรกของรอบเล่น แล้วนอนเตียง สรุปวันลืมค่าของ** — พิสูจน์ในฉากจริงแล้ว: ซื้อ 1,500 + งวด 550
  บันทึกแค่ 550 (ควรเป็น 2,050) · เกิดบน `main` เหมือนกัน · `SleepPanel` จับ baseline ตอนเปิดเตียง ไม่ใช่ตอนเช้า
  แก้ได้โดยให้หน้านี้อ่าน `ClosedDayTotals` แทน
- **นอนเตียงแล้วเปิดสรุปค้างจนเลยเที่ยงคืน วันถูกนับซ้ำเหมือนกัน** — พิสูจน์ด้วยเทสชั่วคราวแล้ว (1 → 2 วัน)
  `SleepPanel.ShowDailySummaryBeforeSleep` นับวันก่อนเปิดสรุป แล้วนาฬิกาเดินต่อ · แก้ได้ด้วยบรรทัดเดียวกับทางล้ม
- **โบนัสนักท่องเที่ยว AM009 น่าจะหายถ้าจบวันด้วยเที่ยงคืน** — อ่านจากโค้ด ยังไม่ได้พิสูจน์
  `Am009FamilyVisitorDailyBridge` เช็ก "วันเล่นจริง" หลังตัวนับถูกรีเซ็ตไปแล้ว
- **รัน EditMode แล้วเซฟ Continue หาย** — `SaveSystemTests` · `BuildingDamageSaveV9Tests` · `ErrorUxP1CTests`
  ลบคีย์ `FantasyMerchant.SaveFile` ตัวจริง · มีมาก่อนงานนี้

## §DEATH-AND-BED-DAY-END — ตายแล้วหลอดตก · นอนเตียงลืมค่าของ · สรุปค้างแล้ววันเพิ่ม (2026-12-19)

สาขา `feature/v9-death-and-bed-day-end` · owner สั่งทำ 3 ข้อในสาขาเดียว แก้และเทสทีละข้อ

### ข้อ 1 — ตายแล้วกลับบ้านได้ 100/100 ✅ แก้แล้ว ✅ owner เทสผ่าน 2026-12-19

📗 §7.5 "ฟื้น HP 35%, กลับบ้าน ไม่จบวัน" · stamina แผนไม่ได้เขียน → owner เลือก **เท่าที่เหลือก่อนตาย**
📙 `DeathPenaltyHandler.cs` โหลด Main ก่อน แล้วค่อยฟื้น HP ให้ตัวที่กำลังถูกทิ้ง และไม่เก็บ snapshot
แก้: ฟื้น HP ก่อน → เก็บ snapshot → โหลด
ฉากจริง (Dungeon · CityIndoor · ForestZone · Main): 30/130 · 10/125 → ตายแล้วตื่น **46/130 · 10/125** วันเดิม บนเตียง

**รอบเทส owner 2026-12-19:** HP 46/130 ✅ · ค่ารักษา 50 ✅ · วัน 4 เดิม ✅ · บนเตียง ✅ · หลอดเขียว **76 → 75** ❌
📙 ฮีโร่ทุกฉากตีผ่าน `PlayerController.Update` ซึ่งไม่เช็ก `CanMove` — ตอนตายล็อกแค่การเดิน คลิกซ้ายที่ปุ่ม Return Home จึงเป็นการตีมอนข้างตัวด้วย (§22: ตีโดน 1)
แก้ใน `DeathPenaltyHandler.FreezePlayer/UnfreezePlayer` ที่เดียว: ปิด `PlayerController` ระหว่างตาย แล้วเปิดคืน · ไม่แตะ `PlayerController`
ฉากจริง (Dungeon ข้างมอน): ตายแล้วคลิก 3 ครั้ง → 76 คงเดิม กลับบ้านได้ **76/125** เดินได้ปกติ ✅ owner เทสซ้ำผ่าน 2026-12-19 (**108/125 → 108/125**)

### ข้อ 2 — นอนเตียงลืมค่าของ ✅ แก้แล้ว ✅ owner เทสผ่าน 2026-12-19 (`+58 / -2195` · ทอง 13,463 → 12,863)

📗 สเปกเดิม v7: "LedgerSystem: income today, expenses today (maintenance + loan interest), net profit" · §14.2 ตัดเงินกู้ออกจากรายได้
📙 `SleepPanel` เทียบเงินกับ "ตอนเช้า" แต่ใน Main แผงนี้ปิดอยู่จนเปิดครั้งแรก คืนแรกหลังเปิดเกม "ตอนเช้า" จึงเป็นเวลานอน
แก้: อ่าน `ClosedDayTotals` ตัวเดียวกับหน้าหลังเที่ยงคืน · แสดงรับ/จ่ายแยกกัน (owner เลือก)

| ฉากจริง: จ่าย 2,050 · ขาย 100 · ดัน 2 · ผัก 6 | earned | spent | ดัน | ผัก |
|---|---|---|---|---|
| เดิม | 0 | 550 | 0 | 0 |
| ตอนนี้ | 100 | 2,050 | 2 | 6 |

เจอและแก้ไปด้วยเพราะอยู่ในหน้าเดียวกัน
- **`Farm harvest` เป็น 0 ทุกคืนที่นอนเตียง** — ผลข้างเคียงของ §DASH-INCOME-142 (`956fb59`) ที่ให้ settlement ล้างยอดวัน · ปุ่ม Sleep ผูก 2 ทาง หน้าสรุปถูกสร้าง 2 รอบ รอบที่ผู้เล่นเห็นอ่านหลังล้าง
- **ค่าสาธารณูปโภคถูกหักหลังตัดบัญชี** จึงตกไปวันถัดไป — รวมเข้าคืนที่จ่ายและไม่นับซ้ำ ทั้งทางเตียงและทางเที่ยงคืน

### ข้อ 3 — เปิดสรุปค้างแล้ววันเพิ่ม ✅ แก้แล้ว ✅ owner เทสผ่าน 2026-12-19 (รอบ 2: `Day 1 Conclusion` · ตื่นวัน 2 · ไม่มีบอสบุก)

📗 §2 "ชำระรายได้/ค่าใช้จ่ายรายวันครั้งเดียว" · 📙 นาฬิกาเดินต่อหลังหน้าสรุป ทั้ง `SleepPanel` และ `SleepSequence`
แก้: ตั้ง 06:00 ทันทีที่เตียงจบวัน และตรึงไว้จนกว่าจะปิดหน้าสรุป (รวมหน้าเตือนอาแปะ) — `GameClockSleepBridge.HoldAtWakeHour`

| ฉากจริง: ปล่อยค้าง 22 ชั่วโมงเกม | เดิม | ตอนนี้ |
|---|---|---|
| นอนเตียง | วัน 2→4 · หัก 2 งวด | วัน 2→2 · ไม่หัก |
| หลังเที่ยงคืน | วัน 7→9 · หัก 2 งวด | วัน 5→5 · ไม่หัก |

**รอบเทส owner 2026-12-19:** ไม่ผ่าน ❌ — เปลี่ยน Seconds Per Hour 50 → 1 ระหว่างเปิดสรุปคืนแรก แล้ววัน 2 กลายเป็นวัน 4 (`Day 3 Conclusion`)
📙 `GameBootstrapper.Update` มี `while (hourTickTimer >= secondsPerHour)` — เวลาที่ค้างในตัวนับ (ได้ถึง 49 วิ) วิ่งหมดในเฟรมเดียว แต่ `HoldAtWakeHour` เช็กเฟรมละครั้ง จึงข้ามเที่ยงคืนและ 02:00 ไปก่อน
แก้ใน `GameClockSleepBridge` ไฟล์เดียว: ระหว่างตรึง ทุกชั่วโมงที่ตีจะถูกหมุนกลับ 06:00 ทันที · ไม่แตะ `GameBootstrapper` (ล็อก)

| ฉากจริง: เปลี่ยน 50 → 1 แล้วปล่อย 30 วินาที | ตอนนี้ |
|---|---|
| นอนเตียง | วัน 2→2 · หนี้ 10,450→10,450 |
| หลังเที่ยงคืน | วัน 3→3 · หนี้ 9,900→9,900 |

### เทสรวม

EditMode **1802/1802** · PlayMode **54/54** · ใช้โค้ดเดิมจาก `main` กับเทสใหม่ → ตก 7 ตัว · เทสคลิกตอนตายกับโค้ดก่อนแก้ → ตก
ไม่แตะไฟล์ล็อก · แยก commit: ข้อ 1 `11e76f4` · ข้อ 2 `053abd8` · ข้อ 3 `5969fda`

- [x] EditMode · PlayMode · negative control · ฉากจริง
- [x] **runtime จริง** — owner เทสผ่านครบทั้ง 3 ข้อ 2026-12-19

### ป้ายในช่องประวัติ dashboard: `Today` → `Yesterday` (owner สั่ง 2026-12-19)

📙 `EconomyDashboardHistoryRules.FormatHistoryLines` — วันถูกบันทึกตอนจบวัน แถวล่างสุดจึงเป็นเมื่อวานเสมอ (เช้าวัน 3 ขึ้น `Today: -87G` ทั้งที่ยอดวันนี้ 0)
แก้เฉพาะคำ · ยอดเงินคงเดิม · `Today (live)` คงเดิมเพราะเป็นยอดวันนี้จริง
**รอบ 2 (owner สั่ง 2026-12-19):** `Day -1` ที่อยู่เหนือ `Yesterday` คือวันเดียวกัน → เลื่อนเลขแถวเก่าขึ้น 1 (`Day -7` … `Day -2`, `Yesterday`) ✅ owner เทสผ่าน 2026-12-19 (`Day -2: +0G` · `Yesterday: -95G`)
ฉากจริง 8 คืน: แถวล่างสุดขึ้น `Yesterday` · 7 แถวไม่ล้นกรอบ · EditMode **1800/1800** · PlayMode **54/54**

- [x] **runtime จริง** — owner เทสผ่าน 2026-12-19 (`Day -2` · `Day -1` · `Yesterday: +0G`)

### นอนเตียงไม่เซฟ และไม่คืน HP/stamina ✅ แก้แล้ว ✅ owner เทสผ่าน 2026-12-19

📗 แผน §2 "นอน | AdvanceDay + save + Merchant EXP 15" · §11.5 "จุดเซฟ | หลังนอนทุกครั้ง"
📙 `SleepPanel.cs` เรียกเซฟและคืนหลอดอยู่แล้ว แต่ช่อง `saveSystem` และ `playerStats` ใน `Main.unity` ว่าง และ `ResolveSystemsIfNeeded` ไม่ได้หาให้ · โค้ดบน `main` เป็นแบบนี้อยู่ก่อนแล้ว
ฉากจริง: 40/130 · 20/125 → นอนเตียง → 40/130 · 20/125 · ไม่มีเซฟ · ทางเที่ยงคืนปกติ (130/130 · 125/125 · มีเซฟ)

สาเหตุมี 3 ชั้น แก้แค่ชั้นแรกยังไม่เซฟ (พิสูจน์ด้วยเทส):
1. ช่องว่างใน `SleepPanel` → `ResolveSystemsIfNeeded` หาให้
2. ปุ่ม Sleep ผูก 2 ทาง กดทีเดียวเข้า 2 รอบ รอบสองล้างสถานะ → `SleepSaveOrderingGuard` บล็อก (`AdvanceDay has not run`) → ล้างเฉพาะตอนที่วันยังไม่จบ
3. เซฟจากการนอนเข้าช่องหลัก แต่ `Play The Old One` โหลด `OldSlot` แล้วเขียนทับช่องหลัก → `SleepMainSaveInvoker` เรียก `SyncActiveSlotAfterSave` เหมือน Save & Quit · **มีผลกับทางเที่ยงคืนด้วย** เพราะเสียแบบเดียวกัน

| ฉากจริง: มีเซฟรอบก่อน (วัน 30 · 9,999) → New Game | เดิม | ตอนนี้ |
|---|---|---|
| นอนเตียง 40/130 · 20/125 | 40/130 · 20/125 · ไม่เซฟ | **130/130 · 125/125 · เซฟวัน 2 / 5,777** |
| ปิดเกมโดยไม่ Save & Quit → Play The Old One | — | **วัน 2 / 5,777** |
| เที่ยงคืน → ปิดเกม → Play The Old One | วัน 30 / 9,999 (เซฟวัน 4 หาย) | **วัน 4 / 5,333** |

ผลที่ตามมา: เซฟรอบก่อนถูกแทนตั้งแต่คืนแรกที่นอนใน New Game (เดิมแทนตอน Save & Quit) เพราะเกมมีช่องโหลดช่องเดียว
EditMode **1804/1804** · PlayMode **54/54** · ชุดเทสไม่แตะช่องที่ Play The Old One โหลด · ไม่แตะไฟล์ล็อก

- [x] EditMode · PlayMode · negative control · ฉากจริง
- [x] **runtime จริง** — owner เทสผ่าน 2026-12-19 (40/130 · 20/125 → เต็ม · หยุดเกมโดยไม่ Save & Quit → Play The Old One → วัน 3 / 4,905)

---

## §NEWGAME-CLEARS-ALL — New Game เริ่มใหม่หมดจริง (2026-12-19)

สาขา `feature/v9-new-game-clears-progress` · ต่อจาก **§NEWGAME-PROFILE** ที่เว้น 3 ตัวไว้รอ owner
owner สั่ง: ล้างสกิล · การอัปเกรดอุปกรณ์ · ความทนทาน → วัดแล้วเจอของอื่นค้างอีก → owner เลือก **ล้างทั้งหมด**

📗 แผนไม่ได้เขียนเรื่อง New Game (ค้นแล้วหาไม่เจอ) → ทำตามที่ owner เลือก
📙 มี 2 กลไกที่ทำให้ของรอบเก่าติดมา
1. ระบบที่เก็บ PlayerPrefs ของตัวเอง โหลดตัวเองก่อนหน้าจอ title — ต้องล้างทั้งตัวที่กำลังรันและ key
2. ตัวโหลดเซฟอ่าน "ช่องว่าง" ว่า "เซฟเก่าที่ยังไม่รู้จักช่องนี้ ปล่อยไว้เหมือนเดิม" — New Game ต้องบอกชัดว่าว่างจริง

แก้ที่ `OnboardingEntrySaveSlotBridge.cs` + เปิดเมธอดล้างใน `HeartEventSystem.cs` (ย้ายไส้เดิมออกมา แบบเดียวกับ `NPCRelationshipSaveBridge`) · ไม่แตะไฟล์ล็อก

| ฉากจริง กดปุ่ม New Game จริง | เดิม | ตอนนี้ |
|---|---|---|
| สกิลทำฟาร์ม / ตกปลา | 5,000 / 5,000 | 0 / 0 |
| ระดับอัปเกรด · ความทนทาน | 3 · 40/100 | 0 · 100/100 |
| พลังโจมตีวันแรก | 67.6 | 10 |
| อาวุธ · แหวนที่ใส่ | ติดมา | ไม่มี |
| ระดับบ้าน · เฟอร์นิเจอร์ | 2 · 2 ชิ้น | 1 · 0 |
| หัวใจ Zincrae · อีเวนต์หัวใจที่ดูแล้ว | 7 · 2 | 0 · 0 |
| โบนัส EXP ซื้อตึกครั้งแรก | ไม่ได้อีก | ได้ |
| เวลารอสลับฮีโร่ | ติดมา | ไม่มี |
| เวลา · จุดเริ่ม | 16:00 · ที่เดิม | 06:00 วัน 1 · จุดเริ่มของ Main |
| เกรด/เลเวลฮีโร่ในทีม | S / 20 | C / 1 |
| ตึกที่ปลดด้วยหัวใจบอส · pity · หัวใจดวงแรก +30% | ติดมา | ไม่มี |
| โรงไฟฟ้าในเมือง | ตั้งอยู่ฟรี | ไม่มี |

**เทียบครบทุกช่อง:** ไฟล์เซฟหลัง New Game ของเครื่องที่มีรอบเก่า (เติม 51–55 จาก 75 ช่อง) เทียบกับเครื่องที่ไม่เคยเล่น → **ไม่ต่างเลย** · ทำ 3 กรณี: เซฟกลางแจ้ง · ในบ้าน · ในเมือง
**บทเรียน:** `PlayModeTestRuntimeGuard` ปิดการคืนตึกสาธารณูปโภคและการข้ามฉากระหว่างเทส วัดรอบแรกเลยไม่เห็นโรงไฟฟ้า ต้องปิดตัวกันนี้ก่อนวัด

เทส: `NewGameProfileResetV9Tests` +5 ตัว · หนึ่งในนั้นเทียบเซฟทั้งไฟล์ก่อน/หลัง ช่องที่เพิ่มในอนาคตจะถูกจับด้วย · ตกบนโค้ดเดิมทุกตัว
EditMode **1809/1809** · PlayMode **54/54**

⚠️ **กด New Game ผิดแล้วปิดเกมก่อนนอนคืนแรก:** Play The Old One ยังโหลดรอบเก่าได้ (วัน · ทอง · ตึก · อาวุธ · อัปเกรด) แต่ของที่เก็บแยกจากไฟล์เซฟหายไปแล้ว (สกิล · แหวน · บ้าน · เฟอร์นิเจอร์ · Zincrae · อีเวนต์หัวใจ) — เหมือนที่ Merchant EXP / hero exp / ความสัมพันธ์เป็นมาตั้งแต่ 2026-12-05

### เจอระหว่างตรวจ — อาวุธไม่มีผลหลังเดินข้ามฉาก (owner เลือกให้ทำต่อ)

ใส่ WP-MC04 อัปเกรด 3 → พลังโจมตี 52 · เข้า Dungeon / ForestZone / CityIndoor หรือกลับ Main → **10** ทั้งที่ยังใส่อยู่
📙 `EquipmentSystem` บวกโบนัสให้ `PlayerStats` ของฉากนั้นครั้งเดียวตอนใส่ · ฮีโร่ของฉากใหม่เริ่มที่ 10 และไม่มีใครบวกให้ใหม่

- [x] EditMode · PlayMode · negative control · ฉากจริง
- [x] **runtime จริง** — owner เทสผ่าน 2026-12-19

| จังหวะ (owner เล่นเอง) | ที่เห็น |
|---|---|
| รอบเก่า วัน 3 | Farming Lv.2 80/150 · Fishing 7/120 · Merchant Lv.6 · Head 88/100 · แหวน 2 วง |
| กด New Game | Day 1 · 5,000 · 06:15 · จุดเริ่มของ Main · ทุกสกิล 0 · ช่องใส่ของว่างหมด |
| นอน 1 คืน ปิด เปิดใหม่ | Day 2 · 5,000 · ในบ้าน · ค่าที่บันทึกในเครื่อง: สกิล · อัปเกรด · ความทนทาน · ช่องใส่ของ ว่าง · บ้านระดับ 1 |

---

## §POWER-SCENE-PERSIST — พลังของฮีโร่ไม่หายตอนเปลี่ยนฉาก (2026-12-19)

สาขา `feature/v9-gear-survives-scene-change` · ต่อจากที่เจอใน **§NEWGAME-CLEARS-ALL** · owner เลือกให้แก้ และให้แก้บัฟ Kappa พร้อมกัน

📗 แผน §6.4 ให้อัปเกรดเพิ่ม "ATK × ต่อเทียร์" · `WeaponCraft_ByHero_v1_2.md`: `ATK = round(BaseATK × (1 + รวม% / 100))` · Kappa: "ATK buff ×1.5 นาน 180 วินาที" — ไม่มีที่ไหนบอกว่ามีผลเฉพาะฉากที่ใส่
📙 ทุกฉากมี `PlayerStats` ของตัวเอง เริ่มที่ 10 · อาวุธ/เกราะ/อัปเกรด/หัวใจบอสดวงแรก/Kappa ถูกบวกครั้งเดียวให้ฮีโร่ของฉากที่ได้มา
📕 หน้า Q โชว์ ATK 42 แต่ตีจริง 10

| ฉากจริง (WP-MC04 +3) | เดิม | ตอนนี้ |
|---|---|---|
| ใส่ใน Main | 52 | 52 |
| ไป ForestZone · Dungeon · LakeZone · CityIndoor · ร้าน · Barn · กลับ Main | **10** | 52 |
| ถอดดาบหลังเปลี่ยนฉาก | **0** (ตีไม่เข้าเลย) | 10 |
| อัปเป็น +4 หลังเปลี่ยนฉาก | 20 | 58 |
| ตีมอนสเตอร์ชั้น 1 (HP 30) หนึ่งที | เหลือ 20 | ตาย |
| หัวใจบอสดวงแรก +30% ออกจากฉาก | 10 | 13 |
| Kappa ×1.5 ออกจากป่า | หาย | อยู่จนครบเวลา แล้วหมดจริง |
| โหลดเซฟในฉากเดิมหลังเคยเปลี่ยนฉาก | 28 | 52 |

ไฟล์ใหม่ `Player/PlayerPowerScenePersistBridge.cs` (แบบเดียวกับ `PlayerVitalsScenePersistBridge` ที่ส่งต่อ HP/stamina) · แตะ `EquipmentUpgradeCombatBonusBridge.cs` (จำว่าบวกให้ฮีโร่ตัวไหน) และ `KappaBuffSystem.cs` (เพิ่มเมธอดเดียว) · ไม่แตะไฟล์ล็อก · บัฟตึกในเมืองไม่มีปัญหานี้ (คำนวณใหม่ทุก 0.5 วินาที)

เทส: `PlayerPowerScenePersistV9Tests` 7 ตัว · `KappaBlessingSceneChangePlayModeTests` 1 ตัว · ปิดโค้ดที่แก้ทีละส่วนแล้วเทสตกจริง
EditMode **1816/1816** · PlayMode **55/55**

⚠️ ผลต่อบาลานซ์: ดันเจี้ยนจะง่ายกว่าที่เคยเล่น เพราะอาวุธมีผลจริงเป็นครั้งแรก — การจำลอง §16.3 ต้องวัดหลังจากนี้

### เจอระหว่างตรวจ — ยังไม่แก้ รอ owner
- เกราะไม่ลดดาเมจ: `PlayerStats._equipmentDefenseBonus` ถูกบวกแต่ไม่มีใครอ่าน · `TakeDamage` ใช้แค่ DEF จากอาหาร
- ตัวนับเวลา Kappa ไม่ขึ้นใน ForestZone กับ Dungeon (ไม่มี GameObject ชื่อ `Canvas`) ขึ้นเฉพาะ Main

- [x] EditMode · PlayMode · negative control · ฉากจริง · ปิดเปิดเกมใหม่
- [x] **runtime จริง** — owner เทสผ่าน 2026-12-19 (EditMode 1816/1816 · PlayMode 55/55 บนเครื่อง owner ด้วย)

| จังหวะ (owner เล่นเอง) | ที่เห็น |
|---|---|
| ใส่ Steel Sword ใน Main | Q: ATK 15 · ความทนทาน 100/100 |
| ตี Slime ชั้น 1 หนึ่งที | แถบเลือดเหลือราว 1/6 = 30 → 5 |
| ถอดดาบแล้วตีต่อ | ดาบสึกรวม 6 ครั้ง แต่ตีโดนแล้ว 10 ครั้ง (stamina 115/125) Slime ยังตายและดรอปของ · จำนวนทีต่อตัวไม่ได้อยู่ในภาพ วัดเองในฉากจริงได้ 3 ที |

---

## §ARMOR-DEF — เกราะและหมวกลดดาเมจจริง (2026-12-19)

สาขา `feature/v9-armor-reduces-damage` · owner เลือกสูตร **A** และ "เกราะพัง = ไม่กัน"

📗 แผน §6.4 ให้อัปเกรดเพิ่ม DEF แต่ไม่มีสูตรลดดาเมจ (ค้นแล้วหาไม่เจอ) → owner เลือก `ดาเมจ × 100 / (100 + DEF)` · `WeaponCraft_ByHero_v1_2.md`: "Durability = 0 → ไอเทม ใช้งานไม่ได้ แต่ไม่หาย · ต้องซ่อมก่อนใช้ใหม่"
📙 `PlayerStats.TakeDamage` ใช้แค่ DEF จากอาหาร · หมวกไม่ถูกนับเลยทั้งในดาเมจและหน้า Q
📕 หน้า Q โชว์ DEF · อัปเกรดเสียทอง · โดนตีแล้วสึก แต่เจ็บเท่าเดิม

| โดน Orc ตี 25 | DEF 12 | DEF 25 | DEF 70 | DEF 70 อัป +10 (153) |
|---|---|---|---|---|
| เจ็บ | 22 | 20 | 15 | 10 |

- เก็บเศษทศนิยมไว้ทบครั้งถัดไป ไม่ปัดทุกครั้ง — Slime ตีแค่ 5 ถ้าปัดทุกครั้ง เกราะ DEF ต่ำกว่า 12 จะไม่มีผลเลย · พื้นลาวาที่ไหม้ทีละ 1 ก็ยังไหม้อยู่
- คิดหลัง DEF จากอาหาร · ใช้กับทุกอย่างที่เรียก `TakeDamage` (มอนสเตอร์ · บอสบุก · พื้นอันตราย)
- หน้า Q อ่านค่าเดียวกับที่ใช้คิดดาเมจ: รวมหมวก · ของพังนับเป็น 0 · แถวหมวกในรายการขึ้น `DEF +3` แทน `no bonus` · หน้า Refine โชว์ DEF ของหมวกด้วย
- ปรับสมดุลได้ที่ `EquipmentUpgradeData.json` → `defenseHalfDamageAt` (DEF เท่าไหร่จึงลดครึ่งหนึ่ง)

ไฟล์ใหม่ `Equipment/EquipmentDefenseDamageBridge.cs` · แตะ `PlayerStats.cs` (1 บรรทัดที่คิดดาเมจ) · `HeroProgressionDataCatalog.cs` (1 ช่อง) · UI 3 ไฟล์ · ไม่แตะไฟล์ล็อก

| ฉากจริง ยืนให้ Slime (5) ตี | ที่เห็น |
|---|---|
| เกราะ 12 + หมวก 3 | 100 → 95 → 91 → 87 → 82 → 78 → 74 → 69 |
| ทั้งสองชิ้นพัง | 100 → 95 → 90 → 85 → 80 → 75 → 70 |

**เจอระหว่างทดสอบ — แก้แล้ว:** `EquipmentDurabilityCombatWearBridgeTests` ใส่หมวก AR-MC01 กับแหวน RG-MC01/02 ลงเซฟจริงทุกครั้งที่รัน EditMode · เดิมไม่มีผล ตอนนี้จะได้ DEF 3 ฟรี → เทสคืนค่าเดิมให้แล้ว
**บทเรียน:** เทสที่วัดดาเมจต้องไม่ขึ้นกับหมวกที่เครื่องนั้นใส่อยู่ — รันทั้งสองชุดโดยมีหมวกอยู่ในเซฟแล้ว

เทส: `EquipmentDefenseDamageV9Tests` 13 ตัว · เอาบรรทัดที่แก้ออกแล้วตก 5 ตัว
EditMode **1831/1831** · PlayMode **55/55** (หลังแก้ 2 จุดจากรอบเทสของ owner ด้านล่าง)

### ยังไม่แก้ รอ owner
- ดาบความทนทาน 0 ยังตีแรงเท่าเดิม (owner ให้แยกเป็นงานถัดไป)
- EditMode/PlayMode ยังเขียนทับของจริงอีกหลายอย่าง: Merchant EXP (→ 930–960) · อีเวนต์หัวใจ puri · กระเป๋าฮีโร่ · ตำแหน่ง · เซฟหลัก — เล่นต่อหลังรันเทสจึงได้ Merchant Lv.6 ทั้งที่เพิ่งวัน 2

- [x] EditMode · PlayMode · negative control · ฉากจริง
- [x] **runtime จริง — สูตรเกราะ/หมวก** owner เทสผ่าน 2026-12-19: Q ขึ้น DEF 12 → 15 · เลือด 130 → **108** ตรงกับลำดับที่วัดได้ 126, 121, 117, 113, 108 (ทีแรกตอนเข้าฉากไม่นับ เพราะ `PlayerVitalsScenePersistBridge` คืนเลือด 4 เฟรมแรก)

### เจอจากรอบเทสของ owner — แก้แล้ว รอเทส

| | เดิม | ตอนนี้ |
|---|---|---|
| ตายแล้วนอนรอที่หน้า Return Home 20 วินาที | เกราะ 69 → **0** (มอนสเตอร์ตีศพต่อ) | 69 → 69 |
| เลขแดงตอนโดนตี | **ไม่เคยเห็น** — วาดที่ order 0 ใต้พื้นดันเจี้ยน และสูง 0.27 ช่อง | อยู่บนสุด สูง 0.8 ช่อง |

แก้ใน `PlayerStats.cs` ทั้งคู่ · `TakeDamage` เรียกการสึกเฉพาะตอนเลือดยังเหลือ · เทสเพิ่ม 2 ตัว ตกเมื่อเอาที่แก้ออก

- [x] **runtime จริง** — owner เทสผ่าน 2026-12-20: เข้าด้วยเลือด 15 ตายแล้วเกราะเหลือ 95 (โดนตี 5 ที รวมทีแรกในเฟรมที่เข้าฉาก) · เลข `-1` บนพื้นชมพูเห็นชัด

### เจอเพิ่ม ยังไม่แก้ รอ owner
- พื้นอันตราย (ชั้น 6) ตั้งไว้ `damagePerSecond = 4` แต่วัดจริงได้ **50 ต่อวินาที**: `DungeonFloorHazardTile` ปัดขึ้นเป็น 1 ทุก physics step (50 ครั้ง/วินาที) และเกราะสึกตามทุกครั้ง

---

## §TEST-SAVE · §BROKEN-GEAR · §HAZARD-RATE · §FLOOR-LAYOUT (2026-12-19)

owner สั่งทำ 3 เรื่องตามลำดับ: เทสไม่แตะเซฟจริง → ดาบพังแล้วไม่แรง → พื้นอันตราย · เรื่องที่ 4 เจอระหว่างทำเรื่องที่ 3 และจำเป็นต้องแก้ เพราะพื้นอันตรายไม่เคยโผล่ในเกมจริง
แต่ละเรื่องเป็น commit ของตัวเองบนสาขาที่ต่อกัน จาก `feature/v9-armor-reduces-damage` · ยังไม่ merge

### §TEST-SAVE — `feature/v9-tests-keep-the-save`
📙 เทสใช้ PlayerPrefs ชุดเดียวกับเกม · รันแล้วเล่นต่อ: Merchant Lv.6 วัน 2 · อีเวนต์หัวใจ puri ดูแล้ว · กระเป๋าเป็นของเทส
ไฟล์ใหม่ `Assets/Editor/PlayerSaveKeptDuringTests.cs`: คัดลอกทุกค่าก่อนรัน คืนหลังจบ (ทั้ง EditMode และ PlayMode) · เก็บเป็นไฟล์ใน `Library/` ถ้าเทสแครช เปิด Unity ใหม่แล้วคืนให้เอง (ลองแล้ว)
วัด: EditMode เคยเปลี่ยน 11 ค่า · PlayMode 4 ค่า → **0**

### §BROKEN-GEAR — `feature/v9-broken-weapon-is-useless`
📗 `WeaponCraft_ByHero_v1_2.md`: "Durability = 0 → ไอเทม ใช้งานไม่ได้ แต่ไม่หาย · ต้องซ่อมก่อนใช้ใหม่" · คราฟต์ "ได้รับไอเทม Durability 100/100"
📙 ดาบพังยังตีเต็ม · Steel Sword / Magic Shield คราฟต์ใหม่ไม่ถูกตั้งเป็น 100 (ความทนทานเก็บต่อชนิด เล่มใหม่จึงพังตามเล่มเก่า)
ไฟล์ใหม่ `Equipment/EquipmentBrokenGearRules.cs` · หน้า Q ขึ้น `BROKEN` สีแดงและ ATK 0 · ซ่อมแล้วได้คืนครบ
ฉากจริง: ตี 30→5 สามที → พัง → 30→20 → ซ่อม 50 ทอง → 30→5
ของที่ใส่อยู่ซ่อมไม่ได้ ต้องถอดก่อน (เป็นแบบนี้อยู่แล้ว ไม่ได้แก้)

### §HAZARD-RATE — `feature/v9-hazard-floor-rate`
📗 `DUNGEON_FloorLayouts.md`: "OnTriggerStay2D → ลด HP/sec" · โค้ดตั้ง `damagePerSecond = 4`
📙 ปัดขึ้นเป็น 1 ทุก physics step ต่อแผ่น = 50/วินาที (ยืนคร่อม 2 แผ่น 100) · เกราะสึกตามทุกครั้ง
ตอนนี้ 4/วินาที ไม่ว่ายืนกี่แผ่น · เกราะลดได้ตามสูตร · ไม่ทำให้เกราะสึก (ไม่ใช่การโจมตี)

### §FLOOR-LAYOUT — `feature/v9-even-floors-keep-their-layout`
📗 `DUNGEON_FloorLayouts.md` ออกแบบผังครบทุกชั้น · 📙 ขึ้นบันไดไปชั้น **2 4 6 8** ได้ห้องโล่ง กำแพง 0 ประตูบอส 0 หีบ 0 พื้นอันตราย 0
ต้นเหตุ: `Destroy` ลบตอนจบเฟรม แต่ผังใหม่ถูกสร้างใส่กลุ่มเก่าที่รอลบ · แก้ใน `DungeonFloorLayoutBootstrap.cs`
ต้นไม้ชั้น 8 กว้าง 3 ช่อง ฮีโร่เกิดมาโดนล้อม เดิมมุดออกได้เพราะไม่มีกำแพง → ต้นไม้ 1 ต้น = 1 ช่อง
ตรวจชั้น 1–8 ด้วยขนาดตัวฮีโร่จริง ประตูบอสปิดอยู่: ถึงมอนสเตอร์ครบทุกตัว ถึงบันไดทั้งสองฝั่ง
⚠️ ชั้น 2 4 6 8 จะยากขึ้นกว่าที่เคยเล่น เพราะมีกำแพงให้อ้อม

เครื่องมือเทส (Editor เท่านั้น): `FantasyMerchant → Debug → GEAR-1 Gear And Hazard`
เทสเพิ่ม: EditMode 8 · PlayMode 3 · ตกบนโค้ดเดิมทุกเรื่อง
EditMode **1839/1839** · PlayMode **58/58**

### §TRAP-SPIKE — `feature/v9-trap-spikes-hurt`
owner 2026-12-19: เก็บผังชั้น 2 4 6 8 ไว้ และให้กับดักหนาม (สีส้ม) ทำงาน · เลือก "ยิ่งลึกยิ่งแรง"
📗 `DUNGEON_FloorLayouts.md` มีแค่ "🪤 = Trap" ไม่มีตัวเลข · 📙 เดิมเป็นแค่ภาพ ไม่มีโค้ดทำดาเมจ
เจ็บ **ชั้น × 3** ตอนเหยียบ · ยืนทับโดนซ้ำทุก 2 วินาที · เกราะลดได้ · ไม่ทำให้เกราะสึก
ไฟล์ใหม่ `Combat/Dungeon/DungeonTrapSpike.cs` · ปรับรายชั้นได้ที่ `FloorData_XX` → Trap Damage (0 = ชั้น × 3)

| ฉากจริง เลือด 130 | ชั้น 2 | 3 | 4 | 5 | 6 | 7 | 8 |
|---|---|---|---|---|---|---|---|
| จำนวนกับดัก | 1 | 1 | 5 | 1 | 4 | 2 | 5 |
| เหลือหลังเหยียบ | 124 | 121 | 118 | 115 | 112 | 109 | 106 |

หลังเรื่องนี้: EditMode **1839/1839** · PlayMode **60/60**

- [x] EditMode · PlayMode · negative control · ฉากจริงทั้งเส้น
- [x] **runtime จริง** — owner เทสผ่าน 2026-12-20: 1847/68 เขียวแล้ว EXP ยัง 0 · ดาบ BROKEN ATK 0 → ซ่อม 50 ทอง ATK 15 · ชั้น 6 ผังครบ · ช่องส้ม 88 → 70

---

## §SMALL-LEFTOVERS — งานเล็ก 5 เรื่อง (2026-12-20)

สาขา `feature/v9-small-leftovers` ต่อจาก `feature/v9-trap-spikes-hurt` · owner สั่งทำทั้ง 5 แล้วเทสทีเดียว · แต่ละเรื่องเป็น commit ของตัวเอง · ไม่แตะไฟล์ล็อก

| # | เรื่อง | เดิม | ตอนนี้ |
|---|---|---|---|
| 1 | Kappa | คำพูดและตัวนับเวลาไม่ขึ้นในป่า/ดันเจี้ยน | ขึ้นทุกฉาก ไม่ทับบรรทัด Rest |
| 1ข | แตงกวา | มีในกระเป๋า (I) แต่ตอบ "No cucumber?" | รับจากทั้งสองกระเป๋า |
| 1ค | เวลา Kappa | เที่ยงคืน — โผล่ 2 วินาทีแล้วฮีโร่ถูกพากลับบ้าน | **20:00 ถึงเที่ยงคืน** (owner เลือก 2026-12-20) |
| 2 | AM009 จบวันด้วยเที่ยงคืน | โบนัส 0 (นอนเตียงได้ 36) | 36 เท่ากัน ขึ้นในสรุป จ่ายครั้งเดียว |
| 3 | §9.1 ข้อ 3 รายได้เมือง | บวกตัวคูณ 1.10 / 1.00 เป็นทอง | ฐาน × ตัวคูณ = 0 (อาคารหัวใจไม่มีฐาน) · ตัวคูณยังเพิ่มรายได้อาคารที่วาง |
| 4 | §21.5 `severe` | 3 | 4 · **ไม่มีใครในเกมอ่านค่านี้** อาแปะมาวันที่ 4 ถูกอยู่แล้ว |
| 5 | เซฟกลางวัน | `Income today: 0G` · สรุปคืนและแถว Yesterday ไม่มีช่วงเช้า | ยอดของวันแยกหมวดถูกเซฟ รวมส่วนที่สรุปคืนก่อนโชว์ไปแล้ว (กันค่าสาธารณูปโภคซ้ำ) |

1ค เกิดจาก `7e0b3a8` (2026-12-19) ที่ทำให้เที่ยงคืนพากลับบ้านได้จากทุกฉาก — ก่อนหน้านั้นฮีโร่อยู่ในป่าต่อได้ จึงเคยเจอ Kappa
สุ่มตอน 20:00 ไม่ว่าฮีโร่อยู่ไหน (ฝนหนัก · 30%) แล้ว Kappa รอในป่า · คุยแล้วไม่กลับมาในคืนเดียวกัน · ปรับชั่วโมงได้ที่ `KappaData.csv` → `spawn_hour`

ไฟล์ใหม่: `UI/KappaHudCanvasBridge.cs` · เมนูเทส `FantasyMerchant → Debug → KAPPA-1`
เทสเพิ่ม: EditMode 8 · PlayMode 8 · ตกบนโค้ดเดิมทุกเรื่อง
EditMode **1847/1847** · PlayMode **68/68**

ฉากจริง: AM009 เที่ยงคืน = เตียง +122 ทอง/คืนทั้งคู่ · Kappa พลัง 25 → 37.5 เข้าดันเจี้ยนแล้ว Slime ตายทีเดียว ตัวนับเดินต่อ

ป้ายตอนเข้าใกล้ขึ้นว่า `Kappa` แล้ว (owner สั่ง 2026-12-20) · วัตถุยังชื่อ `KappaNpcPlaceholder` เพราะหลายระบบค้นด้วยชื่อนี้

### เจอจากรอบเทสของ owner — แก้แล้ว 2026-12-20

| | เดิม | ตอนนี้ |
|---|---|---|
| คำพูด Kappa ตอนยังเล่นบทสอนไม่จบ | อยู่หลังกล่อง "With the Hoe equipped…" (order 32060) | อยู่เหนือกล่อง |
| กด Return Home ตอนมอนสเตอร์พร้อมตี | โดนอีกตัวละทีหลังเลือดฟื้น: เกราะ 94 → 89 · ตีแรง 90 = ตายซ้ำ หน้าตายขึ้นอีกรอบที่บ้าน | 94 → 94 · ไม่ตายซ้ำ |

`LoadScene` เสร็จตอนจบเฟรม ฉากเก่าจึงยังเดินต่ออีกเฟรม → `DeathPenaltyHandler.IsBodyLeftBehind` · ค่าปรับและเลือดที่ฟื้น (35%) เท่าเดิม
เทสเพิ่ม PlayMode 2 ตัว ตกเมื่อเอาที่แก้ออก · EditMode **1847/1847** · PlayMode **70/70**

### รู้ไว้ ยังไม่แก้ รอ owner
- ประวัติในหน้า L (แถว Yesterday · Revenue trend) ไม่เคยถูกเซฟ หายทุกครั้งที่โหลดเกม
- กด New Game แล้วออกโดยไม่นอน → Play The Old One ได้วันกับทองของรอบเก่า แต่เลเวล กระเป๋า หัวใจ NPC ถูกล้างไปแล้ว

- [x] EditMode · PlayMode · negative control · ฉากจริง
- [x] **runtime จริง** — owner เทสผ่าน 2026-12-20: Income today 10000G (หลังโหลดยืนยันจากเซฟของ owner) · Kappa ATK buff 155s ในดันเจี้ยน · Slime 6 ตัวตายทีเดียว

---

## §BALANCE-163 — แก้ 5 ข้อที่ตัวจำลอง §16.3 เจอ (2026-12-20)

สาขา `feature/v9-163-balance-fixes` ต่อจาก `feature/v9-163-economy-simulation` · owner สั่ง "แก้ทุกอย่างเลย แล้วเทสทีเดียว" · แต่ละเรื่องเป็น commit ของตัวเอง · ไม่แตะไฟล์ล็อก · ตัวเลขก่อน/หลังอยู่ใน `Doc/Dev/Economy_Simulation_16_3.md`

| # | 📗 แผน/เอกสาร | 📙 เดิม | ตอนนี้ |
|---|---|---|---|
| 1 | §6.2 TomatoSauce "Tomato×5" · Chili×5 · Apple×4 | จอคราฟต์ใช้ 2–3 ลูก ได้กำไร 2–3 เท่า | 5 / 5 / 4 ทั้งสองไฟล์สูตร → 1.2 เท่า |
| 2 | แผนไม่มีเลข → owner เลือก 3 เท่า | 1.7–25 เท่า | 44 ชิ้น = 3 × วัตถุดิบ ทั้ง `ItemDB` และ `WeaponCraftByHeroData` |
| 3 | `MonsterDropData` "เหล็ก: MS004, MS005" · `GameData` "ชั้น 1–10" | ดรอป Iron Bar ที่ไม่มีใครใช้ · 33 สูตรทำไม่ได้ | ดรอป Steel Bar |
| 4 | §9.2-BAL2 "ไม่นับ Utility เข้าค่าเฉลี่ย" รอรวมกับ §16.3 | สาธารณูปโภค 4 + บ้าน 6 = Riot รายได้ 0 | 10% · ×0.9 · +600 ทอง/คืน |
| 5 | §7.3 "Skeleton 200/20 … Elemental 400/30 คงเดิม" | prefab 50/8 และ 80/12 | 200/20 · 400/30 (แก้ `BasicEnemyPrefabFactory` ด้วย ไม่งั้นสร้างใหม่แล้วกลับเป็นค่าเดิม) |

เทส: `EverySauceClearsTheTradeRule` เดิมเขียนจำนวน 5 ไว้ในเทสเองจึงไม่เคยเห็นของจริง → อ่านจากไฟล์สูตร · `ACityOfNothingButUtilities_StillRiots…` ที่จดช่องโหว่ไว้ → เปลี่ยนเป็นเทสว่าปิดแล้ว · ใหม่ `DungeonMatchesItsTablesV9Tests`
ค่าเก่าทำให้ตก 11 ตัว · EditMode **1863/1863** (อีก 2 ตัวเป็นตัวจำลอง ต้องกดรันเอง) · PlayMode **70/70**
เมนูเทส `FantasyMerchant → Debug → BAL-1 Balance`

ฉากจริง: TomatoSauce ขาย 370 · Helm 01 = 22 · Armor 03 = 170 · Steel Sword = 392 · Magic Shield = 1,278 · Skeleton กัด 3000 → 2980 · ฆ่า 12 ตัวได้ Steel Bar 5

**เทสซ้ำผ่านปุ่มจริง (2026-12-20 ค่ำ)** New Game → เตียง 2 คืน → `H` → แท็บ Sell → `L` → `Q` Equip → ชั้น 4 และ 6: ครบทั้ง 5 ข้อ ตัวเลขตรงหมด · ซอส 6 แถวขึ้น 5/5/4 · Steel Bar เก็บด้วย E ได้ · Elemental 400/30
ระหว่างเทสเจอจุดไม่สมเหตุสมผลที่มีอยู่ก่อนแล้ว 15 จุด **ยังไม่แก้** และตัวจำลองของผมเองผิด 2 จุด (แก้แล้ว รายได้จริงสูงกว่าที่เคยรายงาน) → `Doc/Dev/Economy_Simulation_16_3.md` รอบ 3

- [x] EditMode · PlayMode · negative control · ฉากจริง · ปุ่มจริง
- [ ] **runtime จริง — รอ owner**

## §FIX-15 — แก้ 15 จุดที่ไม่สมเหตุสมผลจากการตรวจรอบ 3 (2026-12-21)

สาขาเดียวกับ §BALANCE-163 · owner: "แก้ที่ หมดเลย เทสทีเดียว" และตอบ 4 ข้อก่อนลงมือ (ดู `Doc/Dev/Economy_Simulation_16_3.md` รอบ 4) · แต่ละระบบเป็น commit ของตัวเอง · ไม่แตะไฟล์ล็อก

| ระบบ | เทสอัตโนมัติ | ฉากจริง (ปุ่ม/คำสั่งเดียวกับปุ่ม) |
|---|---|---|
| เครื่องมือ: ซ่อม · ซื้อใหม่ · ของหายาก | `FarmToolRepairAndRareToolV9Tests` | Repair tab มี 6 เครื่องมือ · ขวาน −20 → 100/100 · จอบซื้อ −95 → 100 · ขวานหายาก 199/200 |
| อัปเกรดไม่หายตอนคราฟต์ซ้ำ | `CraftingACopyOfWornGearV9Tests` | — |
| ของริมหาดวันละครั้ง | `LakeBeachOncePerDayV9Tests` | วันเดียวกันไม่กลับ · วันถัดไปกลับครบ |
| เห็ดป่า / ของป่าฤดูหนาว | `WildAndWinterPickupsV9Tests` | วัน 41 ได้ Common Mushroom |
| New Game ล้างตู้เสื้อผ้า | `NewGameProfileResetV9Tests.AFreshProfile_EmptiesTheHomeWardrobe` | ดาบ 3 เล่มหาย |
| หินธรรมดา | `FarmGatherRulesTests` | Stone 4 จากพลั่วหายาก |
| ตกปลา | `FishingOddsV9Tests` | Noland 5 / 7 / 12 |
| อาหาร · เนื้อไก่ · น้ำ | `FoodSourcesAndPricesV9Tests` | ปลาย่าง 37 · เนื้อไก่ 43 · น้ำ 10 |
| ราคาชุด 31 ชิ้น | `CropAnimalSauceBalanceV9Tests` (75 ชิ้น) | — |
| ฮีโร่ + แหวน | `HeroStatsAndRingsV9Tests` | 130/10 → DK 220/37 → แหวน 250 / 42.55 · ประตูไม่ซ้อน |
| เลเวลฟาร์ม + อาคารวิจัย | `FarmLevelsAndResearchBuildingsV9Tests` | — |

PlayMode ตก 3 ตัวรอบแรก (เทสกับดักตั้งเลือด 1,000 แล้วโดนตัวปรับเลือดฮีโร่ทับ) → แก้ให้ปรับเฉพาะส่วนต่าง `dda9c91` → **70/70** · EditMode **1,904** ผ่าน (ไม่นับตัวจำลอง 2 ตัว)
เมนูเทส: `FantasyMerchant → Debug → BAL-1 Balance → Break My Farm Tools` · `Give Me Rare Tools, Two Rings And Every Hero`

- [x] EditMode · PlayMode · ฉากจริง
- [ ] **runtime จริง — รอ owner**

## §WEATHER-AUDIT — อากาศกับฮีโร่ เมือง และของพิเศษ (2026-12-21)

owner: "แล้วระบบสภาพภูมิอากาศที่มีผลต่อฮีโร่ เมือง รวมถึงไอเทมพิเศษต่างๆ ล่ะ คุณตรวจเช็คและแก้ไขให้ด้วยได้ไหม" · ตอบ 4 ข้อก่อนลงมือ · งานอยู่ในสาขา `feature/v9-home-weather-audit` แล้วรวมใน `integration/home-mac-2026-12-21`

| ผลตรวจ (📗 แผน · 📙 โค้ด) | ข้อสรุป |
|---|---|
| ความเร็วเดินและ stamina กลางแจ้ง (แผน V9 §20.6, `WeatherOutdoorEffectBridge`) | ✅ ตรงแผน · Main/ForestZone/LakeZone · ในอาคาร ดันเจี้ยน และการตีไม่โดน |
| ตกปลาและเก็บของ × stamina (§20.6, §22.2) | ✅ ไม่ใช่บั๊ก · สองงานนี้ไม่ใช้ stamina ตัวคูณจึงไม่มีอะไรให้คูณ |
| ฝนรดน้ำ · วันร้อนจัดบัวรดน้ำใช้ 2 · ผลไม้เวทมนตร์ฤดูร้อนวันแดดจัด · กัปปะวันฝนหนัก | ✅ |
| สุ่มอากาศฤดูฝน 90–99 เป็น Drizzle | ✅ ตาม checklist ฤดูกาลที่บันทึกไว้ |
| เมนูฤดูกาล FD-NEW01–04 (แผนฤดูกาล §5.5 §13, checklist ติ๊ก ✅) | ❌ ไม่มีในข้อมูล main → ใส่คืน |
| เชื้อราหลังฝนหนัก + ปุ๋ย TL002 (แผนฤดูกาล §9 §13) | ❌ ผูกกับแปลง FP001 ที่ถอดจากร้าน (FarmEnhancement v1.3) และไม่มีปุ๋ยใน ItemDB → owner: ต่อเข้าแปลงจอบ + ขายปุ๋ย |
| ทีวี "market mood (season + weather)" (แผน V9 §4.1 ไม่มีตัวคูณอากาศ) | ❌ ตัวเลขไม่ถูกใช้ → owner: บอกผลอากาศจริง |
| บทพูดฮีโร่วันฝนหนัก (UI design §19.2) | ❌ ไม่เคยถูกเรียก → owner: ต่อ วันละครั้ง |
| หมอก/ฝนบังสายตา · ภัยพิบัติต่อเมือง | ไม่มีโค้ด · owner: ยังไม่ทำ (ระบบใหม่) |

| ระบบ | ไฟล์ | เทสอัตโนมัติ | ฉากจริง |
|---|---|---|---|
| W1 เมนูฤดูกาล | `ItemDB.json` · `FoodCraftRecipes.json` | `SeasonalDishesAndFungicideV9Tests` · `FoodSourcesAndPricesV9Tests` | ซุปเห็ดคราฟต์ด้วยปุ่ม Craft จริง กิน HP +20 Stamina +10 · สตูว์ (ดูรอบสั้น) |
| W2 เชื้อราแปลงจอบ | `WorldFarmTile.Fungus.cs` · `WorldFarmTileFungusRules.cs` (ใหม่) · แตะ `WorldFarmTile.cs` `GameSaveFile.cs` `ActiveHarvestSystem.cs` เฉพาะจุด | `WorldFarmTileFungusV9Tests` (8) | แปลงที่ทายไว้ติดเชื้อตรง 3/3 · ป้ายบนแปลงขึ้น · กด E ใช้ปุ๋ยแล้วหาย · เชื้อลามเก็บได้ 1 จาก 2 · วันที่ 5 พืชตาย |
| W3 ทีวีบอกผลอากาศ | `TVWeatherNewsRules.cs` (ใหม่) · `TVNewsSystem.cs` | `WeatherNewsAndHeavyRainSpeechV9Tests` | ฝนหนัก: เดิน x0.92 · stamina x1.10 · ฝนรดน้ำ · กัปปะ · ปุ๋ยที่ Seed Shop 20 G · หนาวจัด: x0.90 / x1.15 |
| W4 ฮีโร่พูดวันฝนหนัก | `HeroSpeechHeavyRainRules.cs` · `HeroSpeechBubbleHeavyRainBridge.cs` (ใหม่) | เทสเดียวกับ W3 | พูด "Everything's soaked. Keep moving." ครั้งเดียว ไม่พูดซ้ำวันเดียวกัน |

- [x] EditMode · PlayMode · ฉากจริง
- [ ] **runtime จริง — รอ owner**

## §INTEGRATION-1221 — รวมงานบ้าน (Windows) กับ Mac (2026-12-21)

owner: "สร้าง Integration Branch แยกสำหรับรวมงานจากทั้งสองเครื่อง ห้ามเขียนทับงานเดิมและห้าม Merge เข้า main จนกว่าจะตรวจสอบเสร็จ"

- สำรองก่อนรวม: `Documents/FantasyMerchant_Backups/2026-12-21-home` (bundle ทุกสาขา · patch งานค้าง · เซฟ Registry)
- สาขา: บ้าน `feature/v9-163-economy-simulation` → `feature/v9-163-balance-fixes` → `feature/v9-home-weather-audit` · Mac `origin/feature/v9-weather-synergy` (`87bb438`, มี `9c9ed5a` = dungeon sim "local 7111971")
- ชน 11 ไฟล์ · Git รวมเอง 9 ไฟล์ที่สองฝั่งแก้ · ตรวจทุกไฟล์ด้วยมือ
- owner ตัดสิน 5 ข้อ: เหยื่อชุด Mac 15/23/34 · FD-NEW ตามแผน §13 · เห็ดแบบบ้านราคา Mac · TL002 20 G Seed Shop · มอนดันเจี้ยนคง P2 12→30

| จุดที่สองฝั่งต่อกันไม่สนิท — แก้แล้ว | ไฟล์ |
|---|---|
| เนื้อไก่ (บ้าน) เข้าคลังเก่า ขณะไข่ (Mac) เข้ากระเป๋า → ให้ตามไข่เข้ากระเป๋า เต็มจึงเข้าคลัง | `AnimalAffectionProductionBridge.cs` · `AnimalFarmSystem.cs` |
| ตัวป้องกันเซฟของ Mac อ่านชื่อคีย์ไทยใน Registry ไม่ได้ (Windows code page 874) | `Assets/Editor/PlayerSaveKeptDuringTests.cs` |
| เทสตกปลา Mac นับปลาหายากไม่รวมแซลมอน (บ้านให้ marlin เป็น SalmonMeat) | `LifeIntegrationTests.cs` |
| เทสจำลอง Mac คาดชั้น 10 ซึ่งมากับมอน 65 ตัว → P2 ได้ชั้น 4–5 | `WeatherEconomyScenariosV9.cs` |
| เทส Mac ที่ผูกสูตรชั่วคราว/รหัส SHR → ใช้สูตรตามแผนและรหัสเห็ดในกระเป๋า | `NpcShopHeroBagSellBridgeTests.cs` · `ZincraeFriendshipSystemTests.cs` |
| คำเตือนเชื้อราตอนเช้าถูกข้อความทั่วไปบัง → ระดับ P2 · "รักษาแล้ว" ขึ้นแถบสถานะทันที | `WorldFarmTile.Fungus.cs` |

| การตรวจ | ผล |
|---|---|
| EditMode ทั้งชุด | 2,106/2,108 (ข้าม 2 = ตัวจำลอง [Explicit] ที่รันแยกแล้วผ่าน) (รอบแรกหลังรวมตก 16 ข้อ ตามตารางบน แก้แล้ว) |
| PlayMode ทั้งชุด | 71/71 |
| ฉากจริงด้วยปุ่มเกม (สคริปต์ชั่วคราว ลบแล้ว) | 4 ฉาก + ร้านก่อสร้าง error 0 · Noland 15/23/34 · ร้านเมล็ดฤดูร้อนไม่มีปุ๋ย ฤดูฝน "Fungicide 20 gold" ซื้อได้ −20 · ฤดูหนาวไม่มี · เชื้อรา/ปุ๋ย/ผลผลิตครึ่ง/พืชตาย · ทีวี · ฮีโร่พูด · เห็ด 3 ดอก · ของหนาว · ซุปเห็ด สตูว์ · บ้าน 30,000 → ขั้น 2 · 70,000 → ขั้น 3 |
| เซฟจริงของ owner | ตรงเดิม 27 คีย์ (รันเทสด้วย companyName QA แล้วคืนค่า) |
| ตัวจำลอง Mac 120 รอบ | ผ่าน · Adventurer เคลียร์ชั้น 5 ต่อวันตั้งแต่วัน 61 (Far วันฝน 4) |
| ตัวจำลองบ้าน 7/30/90 + Stress | ผ่าน · ดู `Doc/Dev/Economy_Simulation_16_3.md` รอบ 5 |

| เมนู SEASON-2 กระโดดวัน (owner เลือกหลังสรุป) | `CalendarJumpManualTestEditorMenu.cs` (ใหม่ Editor เท่านั้น) · ฉากจริง: วัน 40 → นอน → วัน 41 "Rainy Day 1/40" ปุ๋ย 20 G เห็ด 4 ดอก ทองไม่ลด ไม่มีหนี้ค้าง · วัน 80 → นอน → วัน 81 ฤดูหนาว ไม่มีปุ๋ย ของหนาว 2 กวาง 1 · error 0 |

ยังไม่ทำ: ปิดเปิดแอปแล้ว "Play The Old One" · build Windows · รายการ 19 หมวดที่ต้องเล่นด้วยมือ (ดู `Doc/Dev/Weather_Economy_Handoff_2026-12-21.md`)

- [x] EditMode · PlayMode · ฉากจริง
- [ ] **runtime จริง — รอ owner**
- [ ] **merge `main` — รอ owner อนุมัติหลังสรุปผล**

## §WIN-1222 · ข้อ 4.16 บิลด์ Windows (2026-12-22)

สาขา `integration/home-mac-2026-12-21` ฐานล่าสุด `40e6d50` ตาม GitHub · Unity 6000.3.12f1 · ระหว่างพัก `origin/main` ขยับไป `6ebbf6f` ซึ่งมีฐานนี้แล้ว รอบนี้อัปเดตเฉพาะ integration และยังไม่รวมงาน Windows เข้า main

- [x] ยืนยันสาเหตุจากการ build จริง ก่อนแก้บน `e5ce4e0` Windows Player ติด CS0246 ที่ `OnboardingEntryWorldBackdropBridge.cs` บรรทัดเดิม 74 และ 187 เพราะ `RuntimeEconomyHudStrip.cs:1` มีเฉพาะใน Editor
- [x] ครอบเฉพาะสองจุดเปิด/ปิดแถบนี้ด้วย `#if UNITY_EDITOR` โดยคงลำดับ HUD อื่นและไฟล์ฉากเดิม
- [x] `SteamReadyBuildPipeline.BuildWindows` ผ่านบน StandaloneWindows64 · เปิดไฟล์ที่ส่งมอบผ่าน Direct3D 12 หน้าต่าง FantasyMerchant ตอบสนองต่อเนื่อง 5 วินาทีหลังโหลดบทพูด 16 รายการ ปิดได้ด้วย exit 0
- [x] ไฟล์เกม QA ใช้ชื่อบริษัทแยกเซฟ ไม่มีตัวกดปุ่มอัตโนมัติ · ทดสอบการเล่นด้วยสำเนาที่เพิ่มสคริปต์ชั่วคราวบน Direct3D 11 แยกอีกชุด

## §RIOT-1222 · คะแนนเมืองติดลบ (2026-12-22)

- 📗 แผน §9.2 บรรทัด 455 ระบุ “Riot 0–9 ×0.9 + blockProduction” ข้อความกำหนดค่าติดลบหาไม่เจอ · owner อนุมัติให้นับเป็น 0% เข้า Riot
- 📙 เดิม `CityScoreManager.cs:102–104,225–227` จำกัดเฉพาะเพดาน · หน้าจอ `EconomyDashboardMetricsSnapshotRules.cs:85–88` แสดง 0% แต่ตัวเลขติดลบหลุดทุกช่วง `PassiveIncomeSystem.cs:95` จึงยังจ่ายได้
- 📕 เทสใหม่ 2 ข้อใน `CityRiotBandV9Tests.cs` ก่อนแก้พบ −2 และ −16.5 · แก้เฉพาะผลเฉลี่ยหลังรวมโบนัสที่ `CityScoreManager.cs:228` ให้ไม่ต่ำกว่า 0 · ชุดเมืองเดิมผ่าน 33/33 บน `e5ce4e0` และสองเคสใหม่ผ่านอีกครั้งในชุดเต็มฐานล่าสุด
- [x] ฉาก Main วัน 3 ทดสอบด้วยรายรับตั้งต้น 150 G และตำแหน่งอาคารจำลอง เปิดแผงผ่านเงื่อนไขของ L แล้วกด X, Sleep และ Close ในเกม

| เมืองที่ทดสอบ | แผงเศรษฐกิจ | รายได้อาคาร | รายจ่าย | ทองเช้าวัน 4 |
|---|---|---:|---:|---:|
| PR001 ×2 | Happiness 0% · Warning: city in Riot (happiness 0%) | 0 | 12 | 5,138 |
| RS001 ×6 + UT001–004 | Happiness 10% · ×0.9 ไม่มี Riot | 834 | 480 | 5,504 |

ฐานล่าสุดใช้ LocalDemand กับบ้านซ้ำ 6 หลัง ได้หลังละ 139 G รวม 834 G · แถวที่สองทดสอบคะแนนจากตำแหน่งอาคารตาม BAL-1 การเปิดบริการจริงผ่านพิมพ์เขียวแยกอยู่คนละขั้น · เมื่อมีคำเตือน 5 บรรทัดที่ 1280×720 บรรทัด Riot ยังอ่านได้แต่เลยขอบล่างของแผง ยังไม่ได้เปลี่ยนผังหน้าจอ

## §BED-1222 · เปิดแผงนอนครั้งแรก (2026-12-22)

- 📗 แผน §2 ระบุ “นอนปกติ/บังคับ” จำนวนครั้งที่กด E หาไม่เจอ · owner อนุมัติให้กดครั้งเดียว
- 📙 `Main.unity:4108–4113` เริ่มด้วยแผงปิด · `BedInteraction.cs:67–76` เรียก Show แต่ `SleepPanel.cs` บรรทัดเดิม 89 ปิดแผงใน Awake ที่เพิ่งทำงานจาก Show ครั้งแรก
- 📕 เกิดทั้งวัน 1 และ 120 ใน Player ก่อนแก้ · เทสใหม่ใน `ForcedSleepPlayModeTests.cs:130` ตกตรงการเปิดครั้งแรก · `SleepPanel.cs:41,91,159–161` คงการซ่อนตอนเริ่มตามปกติ ยกเว้นขณะ Show เปิดแผง
- [x] ฐานเดิมเทสการนอน 4/4 · สรุปวัน เดือน และลำดับเซฟ 49/49 · ตรวจการเปิดครั้งเดียวใน Player บนฐานล่าสุด 14/14 คืน กด Close ยกเลิกได้ใน PlayMode ไม่มีการแก้ขั้นคิดเงินหรือบันทึกเซฟ

## §DUNGEON-1222 · PlayMode แยกฉาก (2026-12-22)

- [x] Dragon Knight Lv20 ถือ WP-DK04 +5 และมีหอกสำรอง · ชั้น 7–10 มีศัตรู 24/26/28/30 ตัว · โจมตี 16/21/15/13 ครั้ง ความทนหอกรวมเหลือ 184/163/148/135 ตรงกับจำนวนโจมตีที่โดน · HP 220 ตลอด · จบที่ ForestZone
- [ ] ระยะเดิน การเก็บของ และการหลบศัตรูยังรอเจ้าของเล่นเอง ตัวทดสอบจัดตำแหน่งและเร่งเวลา

## §PLAYTEST-1222 · ข้อ 4.13–4.15 และผลรวม (2026-12-22)

| ข้อ | หลักฐานในเกม Windows |
|---|---|
| 4.13 | วัน 2 ร้านวัสดุ กระเป๋าเต็มกด Buy แถว Hoe ทองยัง 5,000 · เมื่อมีที่ว่างจ่าย 91 เหลือ 4,909 · Sell เสนอ 58 และจ่าย 58 เหลือ 4,967 · แถวหาย เรียกขายซ้ำถูกปฏิเสธ · Day 2 Conclusion สุทธิ −33 และตื่นวัน 3 ยอดตรงกัน |
| 4.14 | เตรียมเซฟ QA ในเกมด้วยเงินกู้ คู่สมรส Puri และฮีโร่ 2 ตัว · นอน ปิดโปรเซส เปิดใหม่ กด Play The Old One แล้ว Next · วัน 2 ทอง 14,450 หนี้ 10,450 · HR000 มี Salt ×3, Chili ×1 และ HR006 มี RG-DK01 ×1 ตรงก่อนปิด |
| 4.14 เกมใหม่ | เริ่ม New Game จากเซฟวัน 121 ได้ 5,000 G หนี้ 0 ไม่มีคู่สมรส เหลือ HR000 กระเป๋าว่าง · นอนแล้วปิดเปิดใหม่วัน 2 ตัวเลขยังตรง · ใช้เซฟที่สร้างใน QA เท่านั้น |
| 4.14 เซฟต่างรุ่น | เซฟ QA จากบิลด์เดิมเปิดใน 40e6d50 ได้ วัน 3 ทอง 4,963 G ประวัติเริ่มว่าง · เริ่มรอบใหม่จากเซฟวัน 2 ที่มีคู่สมรสแล้วปิดก่อนเซฟครั้งแรก เปิดใหม่ได้ของสองฮีโร่และยอดเดิม |
| 4.14 ประวัติหน้า L | ตั้งรายการขายและซื้อสลับกันใน Ledger แล้วกด Sleep และ Close วัน 3–10 · เปิดใหม่ 2 รอบ หน้าประวัติมี 7 แถว −32, +33, −34, +35, −36, +37, −38 G วันปัจจุบัน 0 G · เมื่อยืนข้างเตียง [E] Interact ทับช่องกลางแผง ยังไม่ได้เปลี่ยน UI |
| 4.15 | ตั้งปฏิทินทดสอบที่วัน 120 แล้วนอนจริง · Winter Day 40/40 Brisk → Day 120 Conclusion → Close → Month 4 Summary → Close → Summer Day 1/40 Foggy · ทอง 13,900 หนี้ 9,900 หักงวด 550 ครั้งเดียว |
| 4.15 โหลดซ้ำ | ปิดเปิดใหม่สองรอบ อีกครั้งเปลี่ยน seed และตั้ง Freezing ก่อนโหลด · ทั้งสองรอบได้ Foggy วัน 121 เงิน หนี้ คู่สมรส และของตรงกับหลังนอน |

- [x] ทดสอบ Player 14 รอบ 86 คลิก ตรวจ 245 จุด เก็บภาพ 91 ภาพ ทุกครั้งตรวจตำแหน่งปุ่มผ่าน raycast และส่ง pointer click ด้วย Unity EventSystem · เตรียมตำแหน่งตัวละคร ร้าน อาคาร วันและสิ่งของด้วยตัวช่วย QA · ใช้คำสั่งของเป้าหมาย E และเส้นทางเปิด L หลังตรวจสิทธิ์ ยังต้องลองการเดินและปุ่มคีย์บอร์ดจริงด้วยมือ
- [x] ฐานล่าสุด EditMode 2,123 จาก 2,125 และ PlayMode 73 จาก 74 · [Explicit] ที่ข้ามรันแยกผ่านทั้ง Simulate_7_30_90_Days, Stress และ DungeonScene_FloorsSevenThroughTen · ตรวจชื่อเทสไม่ซ้ำครบ 2,199
- [x] ตรวจชื่อไฟล์ C# ชื่อคลาส และ GUID ซ้ำ ไม่พบ · ฉากเปิดใช้ 21 ฉากอ้างอิงตรง · `Main.unity` และ ProjectSettings เดิม · ดูตัวเลขก่อนและหลังใน `Doc/Dev/Economy_Simulation_16_3.md` รอบ 6
- [ ] รอ owner ตรวจรายการที่เหลือใน `Doc/Dev/Playtest_List_2026-12-21.md` · ยังไม่รวมจุดแก้ Windows เข้า main ไม่ push และไม่ได้แก้กลไกหมวด 5

## §DASHBOARD-1222 · หน้า L และคำใบ้ในบ้าน · Windows 22 ธันวาคม 2026

- [x] owner อนุมัติให้แก้สองจุดนี้เท่านั้น ทดสอบบนโค้ดฐาน `main` ที่ `6ebbf6f` รวมงาน Windows
- [x] คำใบ้ข้างเตียงเคยบัง Production, Happiness และ Tourism ขณะเปิดหน้า L · ตรวจสถานะของแผงใน InteractionHintUI โดยตรง ไม่เปลี่ยนกฎที่ตลาดใช้ซ่อนบทพูด
- [x] คำเตือนใต้ City buffs เคยล้นกรอบเมื่อมีสาธารณูปโภคขาด 4 รายการกับ Riot · ตัวหนังสือ 9 บรรทัดสูง 134.1 หน่วย เพิ่มพื้นที่จาก 40 เป็น 160 โดยคงขนาดอักษร เนื้อหา ตัวเลขและสูตร
- [x] EconomyDashboardLayoutV9Tests สองกรณีใหม่ล้มบนโค้ดเดิมและผ่านหลังแก้ · ชุดหน้า L คำใบ้และ Riot ผ่าน 116/116
- [x] บิลด์ทดสอบ Windows ที่ 1280×720 และ 1600×900 · ใช้ EventSystem กดปุ่มในฉาก ตั้งวันที่ 3 กับ PR001 สองหลัง วางผู้เล่นที่เตียง เปิดผ่านเงื่อนไขและคำสั่งของ L ตรวจ 0% กับคำเตือน Riot ภายในกรอบ กด X แล้วเห็น [E] Interact อีกครั้ง · ยังไม่ได้กดแป้น L ด้วยมือ
- [x] งานตลาดและป่าของ main · PlayMode ฉากจริงตรวจการเดินในตลาดและข้ามสะพานทั้งสองทาง · เปิดฉากด้วยกล้องทดสอบใน Windows เห็นคำพูดภาษาไทยตอน Freezing และหายไปเมื่อเปลี่ยนเป็น Scorching ตรวจภาพสะพาน ลำธารและน้ำตก

## §MAIN-1222 · รวม Windows QA เข้ากับตลาดและป่า · 22 ธันวาคม 2026

- [x] owner อนุมัติให้ใช้ผล QA รอบนี้ · merge `107d4d8` มี parent `6ebbf6f` และ `df7752f` · แก้ข้อขัดแย้งเฉพาะ 3 เอกสาร คงบันทึกทั้งสองฝั่ง
- [x] ก่อนรวม EditMode รอบแรกขาดเอกสาร C11 ในสำเนา QA จึงใส่ไฟล์จริงแล้วรันใหม่ทั้งชุด ไม่แก้เทสเดิม · หลังรวมตรวจไฟล์จาก merge commit ตรงกัน 4,565 ไฟล์ ยกเว้นชื่อบริษัทชั่วคราวขณะเทส
- [x] สองรอบผ่านชุดเดียวกัน EditMode 2,129 + 2 และ PlayMode 77 + 1 รวม 2,209 ชื่อไม่ซ้ำ · ไม่มีข้อข้ามค้าง · ผล daily.csv, items.csv, runs.csv และ stress.txt ตรงกับรอบ 6
- [x] Windows 64 บิตจาก main เปิดเกมและปิดได้โดยไม่มีสคริปต์ทดลอง เก็บหลักฐานแยกใน Builds · คืน companyName แล้ว ไม่เปลี่ยนฉากหรือไฟล์ล็อก
- [ ] คง 53 ช่องสำหรับการเล่นด้วยมือใน Playtest_List โดยไม่ได้ใช้เป็นเกณฑ์รวมรอบนี้

## §HILLFOLK-1224 · error ใน Console และเทสเวลาเปิดร้าน · Windows 24 ธันวาคม 2026

- [x] ดึง `main` ที่ `816c55c` (งาน Mac 23 ธ.ค.) ลงเครื่องบ้านแบบ fast-forward · ไม่แตะ stash และสาขา wip สองสาขาที่มีเฉพาะในเครื่อง · สำรองเซฟจริง 27 คีย์ก่อนเปิด Unity
- [x] 📙 เปิดใน Unity 6000.3.12f1 พบ Console แดง 2 บรรทัด `Script error (MarketHillFolk): Awake() can not take parameters.` · `MarketHillFolk.cs` มีเมธอดช่วยชื่อ `Awake(int)` ซึ่ง Unity สงวนชื่อไว้ Unity ไม่เคยเรียกเมธอดนี้ ชาวเมืองจึงเดินปกติ
- [x] `2f57e75` เปลี่ยนชื่อเป็น `IsAwake` ที่นิยาม 1 จุดและที่เรียก 2 จุดในไฟล์เดียว · ค้นทั้ง `Assets/Scripts` ไม่พบเมธอดชื่อเดียวกับของ Unity ที่รับพารามิเตอร์อีก · Console ใน Unity ของ owner เหลือ error 0
- [x] PlayMode ทั้งชุดในสำเนา QA พบ `MarketHillPlayModeTests.ShopDoors_AreLockedAtNight_AndOpenAgainAtNine` ตก 2 รอบ แต่ผ่านเมื่อรันเดี่ยว · ใส่ข้อความตรวจชั่วคราวเฉพาะสำเนา QA พบนาฬิกาตัวเดียวใน DontDestroyOnLoad ถูกตั้งเป็น 18:02 ขณะที่ `TimeSystem` ซึ่งนาฬิกาเดินตามยังอยู่ 7 โมง · เมื่อ `TimeSystem` ขึ้นชั่วโมงใหม่ นาฬิกาถูกดึงตาม (`GameClock.SyncToSourceHour`) ป้ายจึงขึ้น "We open at 9:00." แทน "Please come back tomorrow!"
- [x] `ee960ca` แก้เฉพาะไฟล์เทส: ตัวช่วย `SetClock` ตั้งนาฬิกาและ `TimeSystem.SetHourSilently` พร้อมกันแบบ `IntroStoryModal.WakeAtSix` · ข้อ Residents ที่ตั้งเวลาทุกเฟรมคงเดิม · ไม่แก้โค้ดเกม
- [x] สำเนา QA `C:\FantasyMerchant_QA` (companyName `MilkyzStudioQA`) บน `ee960ca`: EditMode 2,218 + Explicit 2 · PlayMode 124 + Explicit 1 (Dungeon ชั้น 7–10) ผ่านครบ 2,345 ข้อ · ชุด MarketHill ผ่าน 4/4 ทั้ง EditMode และ PlayMode · ตัวป้องกันเซฟคืนค่าทุกรอบ
- [ ] เทสที่ owner กดในโปรเจกต์หลัก (ใช้เซฟจริง): รอบแรก EditMode ตก `PlayerSaveKeptDuringTestsTests.ThisVeryRun_IsProtected` ตัวป้องกันไม่ได้สำเนาเซฟก่อนรัน เซฟจริงเปลี่ยนจาก 27 เหลือ 23 คีย์ · log ไม่มี error และไม่พบโค้ดที่ลบไฟล์สำเนา ยังหาสาเหตุไม่ได้ · ใน QA ผ่านทุกรอบ · ไฟล์สำรอง `2026-12-24-before-unity-open` รอคืนหลัง owner ปิด Unity
- [ ] PlayMode ในโปรเจกต์หลักตก 5 ข้อซึ่งผ่านใน QA: Kappa ข้อความใต้กล่องสอนเล่น · ชาวเมืองบนเนินกลับบ้านตอนกลางคืน · เดินถึงประตู Door_Seed · ชาวเมืองพูดไทย · ฝนนอกอาคาร · คาดว่าเกิดจากเซฟจริงที่เปลี่ยนไปและหน้าต่าง Editor ยังไม่ได้ยืนยัน จึงยังไม่แก้

## §BOSS-1224 · 24 ธันวาคม 2026 · Mac · จาก main 3c7d04e

ใช้ Unity 6000.3.12f1 ในโปรเจกต์สำเนาแยกชื่อบริษัท เซฟจริงไม่ถูกแตะ (เทียบ checksum ก่อนและหลัง)

| จุดตรวจการเชื่อมระบบ | หลักฐาน |
|---|---|
| บอสประจำชั้น | ห้องบอสครบ 10 ชั้นใน Dungeon จริง มอนสเตอร์ตัวสุดท้ายล้มแล้วบอสถูกตัวปรากฏที่จุด `K` ประตูเปิด บันไดและทางออกยังปิดจนบอสล้ม · ชั้น 7–10 สู้จนจบด้วยฮีโร่จริง |
| ฉากเปิดตัว | เล่นทุกครั้งที่เข้าใกล้ ไม่เล่นจากนอกระยะ หลังกำแพง หรือระหว่างสู้ จบแล้วเวลาเดินต่อ กดข้ามแล้วไม่กลายเป็นการฟัน |
| ชื่อและหลอดเลือด | มอนสเตอร์ 7 ชนิดและบอส 10 ตัว ท่าปกติ ง้าง ตี คำราม หลอดเลือดอยู่เหนือหัว ชื่ออยู่ใต้เท้าและวาดครบทุกตัวอักษร |
| กล้อง | ภาพจากกล้องจริงพบหลอดเลือดของบอสชั้น 6–10 หลุดขอบบน กล้องจึงเงยขึ้นระหว่างสู้ วัดซ้ำชั้น 1, 4, 7, 9, 10 ทั้งยืนข้างและยืนใต้บอส อยู่ในจอทุกครั้ง |
| คิวเกิดของบอสบุกเมือง | เทส `RaidThatRanOut_LeavesNoBossInTheMarket` ตกกับโค้ดเดิม ผ่านหลังแก้ |
| เทสที่ขึ้นกับลำดับการรัน | `SimpleEnemy_Attack_ReducesPlayerHp` และ `RaidBoss_ArrivesRoarsStrikesAndFalls` รับผลค้างจากเทสก่อนหน้า ปรับขั้นจัดฉากให้แยกขาด คงเงื่อนไขที่ตรวจเดิม |

## §GATES-1224 · 24 ธันวาคม 2026 (ค่ำ) · Mac · จาก main 178d545

- ประตูทุกโซนย้ายไปสุดขอบแมพ ตำแหน่งอยู่ใน `HomeYardLayoutRules`, `ForestZoneExpandedLayoutRules`, `LakeZoneBiomeLayoutRules`, `CityIndoorCommercialZoneLayoutRules` ตารางล่าสุดอยู่ใน `MultiSceneZoneLayout.md`
- กฎจุดมาถึงเหลือข้อเดียว: ยืนตรงหน้าประตูที่เดินเข้า ลงมา `ZoneReturnAnchorRules.GateClearance` = 2.2 หน่วย พ้นแถบทริกเกอร์ของทุกประตู `DungeonSystem.LoadReturnFromDungeon` ใช้กฎเดียวกันผ่าน `ZoneWarpReturnLateApplyBridge`
- `GateArrivalPlayModeTests` เดินผ่านทุกประตูไปและกลับ ตรวจว่าตรงหน้าประตู ไม่ชนของ และไม่ถูกส่งกลับทันที · `WiderZonesPlayModeTests` และ `HomeYardPlayModeTests` ตรวจว่าเดินถึงประตู ม้านั่ง ทาง และบันไดทุกจุด
- `WorldMovementColliderBootstrap` เดิมถ้าตั้งขอบแมพสองครั้งในเฟรมเดียว กำแพงล่องหนชุดแรกจะค้าง ตอนนี้ปิดชุดเก่าทันทีก่อนลบ
- `WorldBodies` เป็นที่เดียวที่ตอบว่าฮีโร่เดินเข้าไปในตัวใครไหม ใช้ใน `PlayerMovementBlockingBridge` ทุกฉากรวมดันเจี้ยน ส่วน `EnemyMovementBlockingBridge`, `NpcMovementBlockingBridge`, `AnimalNpc` และ `HouseCorgi` หยุดก่อนถึงฮีโร่ · ใครที่เดินมาทับฮีโร่ ฮีโร่เดินออกได้ทุกทางที่พาออกห่าง
- `WalkThroughPlayModeTests` เปิดสี่โซนและร้านทุกร้าน ตรวจโคนของต้นไม้ หิน บ้าน ร้าน ประตู และผลักฮีโร่ชนทุกตัวจากแปดทิศ
- `DoorReachPlayModeTests` ใช้ขนาดตัวจริงของฮีโร่เดินไปทุกประตูและตรวจว่า `InteractionManager.PickClosest` ได้สิ่งนั้น · ร้าน Noland ใช้ผนังตามแนวตัวบ้าน ไม่ยื่นออกมาหน้าบันไดอีก
- อาคารตลาดกลางเดิมไม่มีพื้นที่ชน เพราะคิดจากภาพเดิมที่เล็กเท่าจุด ตอนนี้ใช้ `CityIndoorCommercialZoneBootstrap.MarketHallWalls`
- `BuiltGround.Occupied` ปฏิเสธการวางบนน้ำ กำแพง บันได และหน้าประตู เพราะสิ่งปลูกสร้างเคยลบพื้นที่ชนของสิ่งที่อยู่ใต้มัน
- `MiniMap` สร้างตัวเองตอนเริ่มเกมแบบเดียวกับ `RuntimeEconomyHudStrip` ไม่ต้องวางในฉาก ลำดับวาด 30480 อยู่ใต้ทุกหน้าต่าง

ผลตรวจบน Mac (Unity 6000.3.12f1): EditMode 2,272 ผ่าน 0 ไม่ผ่าน ข้าม 2 · PlayMode 154 ผ่าน 0 ไม่ผ่าน · ยังไม่ได้รันบน Windows

## §PIXEL-1224 · 24 ธันวาคม 2026 · Windows · จาก main 1fa767d

ใช้ Unity 6000.3.12f1 ในโปรเจกต์สำเนาแยกชื่อบริษัท ทดสอบก่อนแก้ด้วยสำเนาเซฟที่อยู่ในบ้านและมีโบนัสโจมตีติดตัว PlayMode ผ่าน 119 ตก 5 เว้น Explicit 1 ตรงกับภาพจากเครื่องบ้าน กลุ่มนี้ต่างจากรายการท้าย §HILLFOLK-1224

| จุดตรวจการเชื่อมระบบ | หลักฐานก่อนแก้ | ผลหลังแก้ |
|---|---|---|
| บ้านและการโหลดเซฟ | §9.2-WARP เคลียร์คิวแรกแล้ว แต่ `PlayerPositionPostSaveLoadRestoreBridge` ยังสั่งกลับเข้าบ้านซ้ำหลัง 45 เฟรม | `ExitHouse` ยกเลิกเฉพาะคำสั่งคืนตำแหน่งในบ้าน Main ที่ค้างอยู่ โหลดในบ้านแล้วออกทันที ตัวละครยังอยู่ข้างนอกหลัง 60 เฟรมใน PlayMode และ 65 เฟรมในบิลด์ |
| ปลูก รดน้ำ เก็บเกี่ยว ลูบและให้อาหารสัตว์ | ตำแหน่งตามเซฟและขอบเขตการเดินรบกวนจุดยืนที่แปลงทดสอบ จึงเห็นเฟรมเดิน | เทสรอคืนตำแหน่ง ออกจากบ้านก่อนจัดแปลง และซิงก์จุดยืนกับตัวตรวจการชน ผ่าน 3 ข้อรวมเดินออกแล้วท่าต้องหยุด คงกลไกฮีโร่เดิม |
| พรคัปปะ | เทสเริ่มในป่าด้วยพลังฐาน 10 แต่หลังย้ายฉากมีโบนัสเดิมเป็น 13 จึงเทียบ 15 กับ 19.5 | ให้ฮีโร่เริ่มต้นรับโบนัสติดตัวทางเดียวกับหลังเปลี่ยนฉาก ตรวจผล ×1.5 ครั้งเดียว หมดเวลาแล้วกลับสู่ค่าก่อนรับพรและไม่กลับมาอีก |
| ภาพอากาศ | แผน §20.6 “ในอาคาร/ดันเจี้ยนไม่โดนผลอากาศ” และบันทึก 23 ธ.ค. ให้แยกภาพตามวัน เทสเดิมคาดเกิน 80 เกล็ดทุกวัน Freezing | ตรวจฝนหนักและพายุแยกกัน หนาว 25 หิมะเบา 115 หิมะหนัก 360 เกล็ด ในบ้านเอฟเฟกต์ดับ ยังคงเกณฑ์เกิน 80 ที่กรณีหิมะหนัก |
| ปฏิทิน ภาพ การเดิน สตามินา บทพูด | เมื่อแหล่งอากาศตัวเก่ายังอยู่ `WorldWeather` ให้ฝน 0 แทน 0.62 การเดินยัง ×1.00 และฮีโร่ไม่ตอบสนองต่อฝนหนักตาม UI §19.2 | ทั้งสามจุดอ่านตามปฏิทินผ่าน `DailyCycleEnvironmentResolver` ตรวจฝน ×0.97 ฝนหนัก ×0.92 และสตามินา ×1.10 พร้อมตัวกระตุ้นบทพูด คงสูตร §20.6 และข้อความเดิม |
| โปรไฟล์ภาพ | Unity รายงานสคริปต์หายและโหลด `Config/GamePresentationProfile` ไม่สำเร็จ | ใช้ GUID จาก `GamePresentationProfile.cs.meta` ของจริง ผ่านทั้ง EditMode และบิลด์ ช่อง Asset Store เก่ายังเป็นค่าตัวอย่าง ภาพในเกมโหลดจาก PixelArt โดยตรง |
| บอสบุกเมือง | ในชุดเต็มมีคำเตือนบุกล่วงหน้า 10 วินาทีจากฉากก่อนหน้า จำลองซ้ำที่วินาที 11.23 แล้วพบวงของบอสตามตารางที่ (26, −2.96) ส่วนตัวทดสอบอยู่ที่ (30, −8) | ยกเลิกเฉพาะคำเตือนเดิมในขั้นจัดฉากเทส ตรวจว่ามีหนึ่งวงตอนเริ่มและไม่มีวงเหลือหลังจบ เล่นเงื่อนไขเดิมซ้ำแล้วผ่าน เทสบอสผ่าน 9 ข้อ คงเวลาเกิดและพลังบอสเดิม |

### ตรวจภาพในเกม Windows

- ใช้ EventSystem ตรวจตำแหน่งคลิกที่ปุ่มจริง กด New Game → Next → กรอกช่องสร้างตัวละคร → Start Adventure → ตรวจเนื้อเรื่อง 6 หน้า → Skip (Esc) → Got it สามครั้ง เมื่อเปิดแผงคราฟต์พบสูตร 3 แถว
- โหลด PNG ครบ 185 ไฟล์ รายการภาพโลก 1,685 รายการ ภาพ UI 54 รายการ และเชดเดอร์ 6 ตัว ตรวจ Main ครบ 13 แบบเทียบภาพ ไอคอน ชื่ออากาศ และข้อความที่ระบบข่าวทีวีสร้าง ตรวจฝนหนักซ้ำใน CityIndoor, LakeZone, ForestZone ตรวจในบ้านและ Dungeon ว่าไม่มีฝนหรือหิมะตก
- ผ่าน 67 จุด เก็บ 31 ภาพที่ 1280×720 ใช้ตัวช่วยในบิลด์ตรวจภาพเพื่อเปลี่ยนวัน อากาศ ฉากและตรวจสถานะ ถอดตัวช่วยออกก่อนรันชุดเต็ม ไม่ได้เดินดูทุกพิกเซลหรือเปิดทีวีผ่านเฟอร์นิเจอร์ทุกหลัง
- ตรวจ 21 ฉากเกมใน Build Settings กับ 17 prefab ไม่พบ GUID ขาดในสองกลุ่มนี้ ยังมีการอ้างอิงเครื่องมือดีบักแสง Probe 6 ช่องใน Renderer2D ที่หาไม่พบในชุดแพ็กเกจปัจจุบัน ไม่พบภาพเกมเสียจากจุดนี้

### ผลชุดเต็มก่อนรวม

ผ่าน 2,348 ชื่อไม่ซ้ำกัน รวม EditMode 2,219 + Explicit 2 และ PlayMode 126 + Explicit 1 ชุดเศรษฐกิจ 4 เงื่อนไข × 8 รูปแบบผู้เล่น × 3 จังหวะ × 3 seed รวม 288 รอบ ช่อง `problem` ว่างทุกแถว ยังต้องวัดผลรายได้ตามชั่วโมงเปิดร้านด้วยการเล่นจริง

### ผลหลังรวม main ที่ `c2e4996` · 24 ธันวาคม 2026

- ตรวจไฟล์จาก Git 5,170 ไฟล์ต่อสำเนาใน Assets, Packages, ProjectSettings, Doc และ AGENTS.md ตรงกันทั้งสองสำเนาก่อนเปลี่ยนชื่อบริษัทเพื่อแยกเซฟ
- รันใหม่บนโค้ดที่รวมแล้ว EditMode 2,219 + 2 ตัวจำลอง PlayMode 126 + 1 กรณี Dungeon รวม 2,348 ชื่อ ตรงกับก่อนรวมทุกข้อ ไฟล์ผลเศรษฐกิจ `daily.csv`, `items.csv`, `runs.csv`, `stress.txt` ตรงกันทุกไบต์
- บิลด์ Windows 64 บิตสำหรับเล่นแยกเซฟ ไม่มีสคริปต์เก็บภาพในชุดส่งมอบ เปิดจนโหลดข้อมูลบทสนทนาแล้วปิดปกติ ยังเห็นคำเตือน DontDestroyOnLoad ที่ UI ลูก และ ComputeBuffer ตอนปิด โดยไม่พบ exception ในบิลด์รอบนี้ คืนค่า companyName ในโปรเจกต์ทดสอบแล้ว ค่าทั้ง 29 รายการในโปรไฟล์ Editor จริงตรงกับก่อนเริ่มงาน
- คง 53 ช่องที่ยังไม่ได้เล่นด้วยมือใน Playtest List เน้นอุปกรณ์สึกเมื่อสลับฮีโร่ ผังเดิมในเซฟเก่า และผลเวลาเปิดตลาดต่อรายได้

## §EVENTS-1224 · 24 ธันวาคม 2026 · Windows · จาก main 9022d0e หลัง §GATES-1224

ตรวจ GitHub ใหม่หลังเจ้าของแจ้งว่ามีงานระหว่างพัก พบ 4 คอมมิตต่อจาก `3c7d04e` รวม 512 ไฟล์ ปรับบนฐานใหม่โดยเก็บงานบอส ประตู ร้าน มินิแมพ Biscuit โลโก้ และรูปแบบภาพพิธีที่เพิ่งเพิ่ม ตรวจ EditMode เฉพาะกลุ่ม 26/26 และ PlayMode 15/15 ก่อนรันเต็ม

### Goblin King · §8.1

- เจ้าของเลือก 500/30 ตรงกับแถว “Goblin King | 500 / 30” ใน §8.1 และ BS001 ใน `Fixed_Boss_Types.csv` แต่ `Assets/Resources/Prefabs/RaidBoss.prefab` บรรทัด 154, 162 เดิมเป็น 200/25 แก้เฉพาะสองค่านั้น คงเวลา 10:00 เงื่อนไขเกิด การป้องกัน และรอบอื่น
- เทสเดิมพร้อมข้อยืนยันใหม่ล้มก่อนแก้ที่ HP 200 หลังแก้ PlayMode บอส 10/10 (รวมกรณีหมดเวลาบุกขณะที่อยู่นอกตลาด) รวมอัญเชิญบอสจริงใน CityIndoor ตรวจ HP 500 และค่าพื้นฐาน 30 ก่อนคำนวณการป้องกัน ดูท่าเข้าฉาก เงื้อ ฟาด โดนตี และพ่ายแพ้

### งานแต่งและป้ายมอบของ · §13.3

- เจ้าของยืนยัน Rawin ชายและ Mawinie หญิง ภาพในเมืองถูกอยู่แล้ว แต่ข้อมูลเดิมกับชุดพิธีกลับด้าน เทสจับได้ทั้ง 2 ราย แก้เฉพาะข้อมูลเพศ สรรพนาม 4 บรรทัดใน Heart Event และต้นแบบ `couple.py` พร้อม Dyes และภาพพิธี 10 ไฟล์ของทั้งคู่ (ภาพเดิน 6 ภาพระยะใกล้ 2 และ `kiss_npc_*.bytes` 2) ใช้ `forge.c`, `wedding.py` และ `kiss.py` ของสาขาใหม่ คงมือรับแหวนส่วนกลางที่ `WeddingLook.TakingHand` เลือกจากเพศ ตรวจ Husband/Wife ในกฎข้อความ ไม่เปลี่ยนเงื่อนไขแต่งงาน
- ก่อนแก้ภาพในร้านเห็นป้ายให้ของบังหัวข้อ Propose เจ้าของอนุมัติให้ซ่อนเฉพาะป้ายนี้ เทสพบก่อนแก้และผ่านหลังแก้ เงื่อนไขอยู่ที่ `InteractionHintGiftNpcProximityRules` คงการกด F การวัดระยะเดิม และไฟล์แต่งงานที่ล็อกไว้
- บิลด์จริงเข้าเกมผ่าน New Game, Next, Start Adventure และ Skip ตั้งเงื่อนไขในสำเนา QA ย้ายเข้าร้านส้มและร้านตกปลา ตรวจผู้เล่นอยู่ใกล้และขอได้ เปิดหน้าต่างด้วย `OpenModal` ที่ P ใช้ คลิก No และ Yes ด้วยการตรวจตำแหน่งปุ่มผ่าน EventSystem ป้ายกลับมาหลังยกเลิกและหลังจบงานทั้งสองราย ไม่ได้จำลองเหตุการณ์ตอบรับโดยตรง
- No คงแหวน 1 วงและไม่เริ่มพิธี Yes ใช้ 1 วง Rawin รอ 1.44 วินาที Mawinie 1.41 วินาที แล้วพิธีเต็มจอเริ่มเองหนึ่งชุดในร้านเดิม เห็นเดินเข้าพิธี คำสัญญา สวมแหวน และ Just Married จบแล้วเกมเดินต่อและระบบจำคู่ได้ แยกสถานะสมรสใน QA ระหว่างสองกรณี รอทดสอบปุ่ม P ทางกายภาพและการเล่นชีวิตคู่ระยะยาวตามข้อ 4.2

### Zincrae · §HS11

- แผนหลัก §13.3 “คงตารางชีวิต NPC, ความสัมพันธ์/Heart Event, Kappa/Zincrae, Night Market” ระบุโอกาสใน [Hero System §NPC Zincrae](Hero_System_Design_/Hero_System_Design_v1_7.md) “ไม่มาทุกวัน” และ “สุ่ม **30%** ต่อคืน Night Market” โค้ดเดิม `ZincraeNightMarketSpawnController.cs` บรรทัด 125 ไม่บันทึกคืนว่าง พิสูจน์ใน Windows ด้วยค่าเริ่มสุ่ม 1 แล้ว 4 คืนเดียวกัน 21:00 ว่าง เข้าออกร้านแล้ว 22:00 กลับพบตัว
- บันทึก `Empty = 3` ในคีย์เดิม แยกจากยังไม่สุ่ม คงค่า Zincrae = 1 และ Note = 2 และไม่แปลงข้อมูลนอกช่วงเป็นโน้ต ยืนยันซ้ำว่าผลว่างคงอยู่ข้ามฉากแล้ว คืนถัดไปสุ่มใหม่ ตรวจคนและโน้ตกลับมาได้เหมือนเดิม ค่าอินพุตห่างเท่ากัน 100 จุดผ่าน 30 จุด เป็นการทดสอบเกณฑ์ ไม่ใช่สถิติเล่น 100 คืน
- ใน CityIndoor ไฟฟ้าระดับ 0 ไม่เปิด ระดับ 1 เปิด 21:00 ยืนยันในบิลด์ว่า 20:59 ยังปิด และเมื่อข้ามเที่ยงคืนเกมพากลับ Main ตาม §24.1 ช่วงเล่นจริง 21:00–23:59 ต่างจากการตั้งนาฬิกาทดสอบโดยตรงซึ่งตลาดเปิดถึง 04:59 และปิด 05:00
- ภาพ NPC `npc_zincrae` ชุดม่วงกับแสงสีฟ้าจากคทา ปรากฏที่ด้านขวาแผง NIGHT ไม่มีคัตซีนเปิดตัว เมื่อไม่มาและมีหัวใจตั้งแต่ 1 ขึ้นไปพบ `p_note` ที่เดียวกัน ในฉากนี้ใช้ตำแหน่งสำรอง (7.5, −2) ยังไม่ได้วางจุดสุ่มหลายตำแหน่งตามแนวคิด Night Market Zone ในเอกสารเก่า

### หลักฐาน Windows

- Unity 6000.3.12f1 ใช้โปรไฟล์ทดสอบแยก บิลด์เก็บภาพที่ 1280×720 ผ่าน 48/48 จุด รวมโลโก้เปิดเกมและตรวจป้าย การยกเลิกและตอบรับของทั้งสองคน กับการพบตัว โน้ต และคืนว่าง ผลพร้อมภาพอยู่ใน `Builds/QA-Events-2026-12-24-Latest/` เฉพาะเครื่องทดสอบ ตัวช่วยและเซฟไม่อยู่ใน Git

### 24 ธันวาคม 2026 · เช็กคำเตือนบอสกับการคืนเวลาหลังเทส

| จุดตรวจ | หลักฐานก่อนแก้ | การแก้และยืนยัน |
|---|---|---|
| เตือนบอสเมือง §8.1 | เทสแยกทำซ้ำได้เมื่อหน้าที่เคยเป็นแม่ของแผงปิดอยู่ `BossRaidCommerceAlertPanel.cs` เดิมบรรทัด 38 คืนแผงเดิมโดยไม่ตรวจ Canvas ทำให้เริ่มนับเวลาที่บรรทัด 160 ไม่ได้ | เจ้าของอนุมัติให้ย้ายเฉพาะเมื่อ Canvas ใช้ไม่ได้ ทดสอบว่าเป็นแผงเดิม แสดงได้ หน้าเก่ายังปิดและคำเตือนหายเองหลัง 5 วินาที ไม่มีการเปลี่ยนข้อความ |
| บ้าน → ทะเลสาบ → ตลาด | ทดสอบกับฐาน `9022d0e` ในสำเนาที่จำลองชั่วโมงถัดไปเป็น 10:00 เทส Biscuit ทิ้งนาฬิกาที่ 23:02 และสถานะในบ้าน เวลาไล่ข้าม 02:00 จน `HeroGlobalSleepinessBridge` โหลด Main ทับทะเลสาบ แล้วฉากตลาดแบบ Additive มีสิ่งกีดขวางจาก Main | คืนเฉพาะสถานะใน `HouseCorgiPlayModeTests` หลังจบเคส ได้ 06:02 อยู่นอกบ้าน ข้ามไป 10:00 แล้วยังวันเดิมและทะเลสาบยังอยู่ ไม่แก้การนอน แผนที่ รั้ว หรือทางเดิน |
| เปิดปิดร้าน | จำลองนาฬิกาครบ 50 วินาทีตอนรอฉาก 8 เฟรม ตั้ง 18:00 แต่ตรวจจริง 19:02 ร้านปิดถูกต้องตาม `ShopHoursRules` | `MarketHillPlayModeTests` ตั้งและยืนยันชั่วโมง 18 ตอนตรวจจริง คงข้อยืนยันเดิมที่ 19:00 และ 09:00 ทดสอบซ้ำขณะนาฬิกาเปลี่ยนชั่วโมงผ่าน 2/2 รวมแผงบอส |

ชุดที่ทดสอบต่อเนื่องใน Unity ผ่าน 11/11 ทั้งคอร์กี้ ทะเลสาบ ตลาดและแผงเตือน นำตัวจำลองเวลาออกก่อนรันชุดเต็ม ผลเฉพาะกลุ่มไม่นับเพิ่มในยอดรวม



## §APELETTER-1225 · ภาพจดหมายอาแปะบน Windows · 25 ธันวาคม 2026

- [x] ดึง `main` ที่ `4c0806d` (Mac 25 ธ.ค. 11 commit) ลงเครื่องบ้านแบบ fast-forward · สำรองเซฟจริงก่อนรัน · เทสในสำเนา QA `C:\FantasyMerchant_QA` (companyName `MilkyzStudioQA`) เท่านั้น
- [x] 📙 รอบแรกบน Windows: EditMode ตก 2 (`ApeLetterRulesTests` หาภาพ `stamp-*` และ `ape-sweet-*` ไม่เจอ) · PlayMode ตก 6 (`ApeLetterPlayModeTests` 4 ข้อ NullReference ที่ภาพ `day-*` และ `RaidBoardPlayModeTests` 2 ข้อไม่เห็นป้าย) · Mac ผ่านทั้งหมด
- [x] ต้นเหตุ: `Assets/Resources/PixelArt/ApeLetter.png.meta` มีแค่ guid ไม่มีค่า `TextureImporter` เครื่องที่นำเข้าใหม่จึงใช้ค่าเริ่มต้น `PictureSheet` โหลดภาพในชุดไม่ได้ · ภาพชุดอื่นทุกชุดมีค่าครบ · ลองในสำเนา QA ก่อน: ใส่ค่าเดียวกับ `Honours.png.meta` แล้ว `ApeLetterRulesTests` ผ่าน 10/10 และ ApeLetter + RaidBoard PlayMode ผ่าน 12/12 (แก้บันทึก: เดิมเขียนว่าป้ายบอสตกเพราะจดหมายค้าง ไม่ถูก · log รอบนั้นมี `raid already in progress` ต้นเหตุคือนาฬิกาที่เดินข้ามเทส ดู **§QUIETNOON-1226**)
- [x] `eaba913` แก้ไฟล์เดียว: ค่าการนำเข้าเหมือน Honours (point filter · ไม่ย่อขยายเป็นกำลังสอง · ไม่บีบอัด) · guid เดิม · ไม่แก้โค้ด
- [x] สำเนา QA บน `eaba913`: EditMode 2,350 + Explicit 2 ผ่าน · PlayMode รอบแรกตก 7 ข้อเรื่องเดินชนและท่าเดิน (Kappa แตงกวา · ทางเดินทะเลสาบ · ประตูบนเนิน · ชาวเมืองชนกำแพง · ประตู Pharmacy · ชาวเมืองพูด · ฮีโร่สั่นในกล้อง) ซึ่งผ่านในรอบก่อนแก้ · รอบสองผ่าน 214/214 + Explicit 1 · รอบสามตก 5 ข้อกลุ่มเดียวกัน (แก้บันทึก: เดิมเขียนว่ารอบสามผ่าน เพราะเขียนก่อนผลออก) · ต้นเหตุอยู่ใน **§QUIETNOON-1226**
- [x] (รวมเข้า main แล้วใน **§HOME-1225** `c2cfac8`) ตอนเขียนหัวข้อนี้ งานบนเครื่องบ้านของ AI อีกตัวยังไม่ commit อยู่ใน `%TEMP%\FM_BondSource_1224B` และ `FM_BondSource_1224C` (เพศ Mawinie/Rawin ภาพงานแต่ง prefab บอส Zincrae) · บันทึกของ Mac ขอให้ส่งขึ้น `home/2026-12-25` · ไม่ได้แตะ

## §HOME-1225 · รวมงานเครื่องบ้านวันที่ 24–25 ธ.ค. เข้ากับ main 25 ธ.ค. · 25 ธันวาคม 2026

- [x] งานของ AI อีกตัวที่ยังไม่ commit อยู่ 2 โฟลเดอร์ใน `%TEMP%` สำรองเป็น patch ก่อนแล้วที่ `Documents\FantasyMerchant_Backups\2026-12-25-other-ai-work` · `FM_BondSource_1224C` (แก้ล่าสุด 25 ธ.ค. 01:53) มีทุกบรรทัดที่ `1224B` (24 ธ.ค. 08:23) เพิ่มไว้ จึงใช้ `1224C` อย่างเดียว · ไม่ได้แก้โฟลเดอร์ของ AI ตัวนั้น
- [x] สาขา `home/2026-12-25` จาก `main` `5864e55` ใส่ patch แบบ 3-way · มาจากงานเครื่องบ้าน: Rawin ชาย Mawinie หญิงใน `NPCData` และ Heart Event · Goblin King 500/30 ตามแผน §8.1 · การแก้ Zincrae ตลาดกลางคืน คำใบ้ให้ของ ภาพเดินงานแต่ง และเทสของระบบเหล่านี้
- [x] ไฟล์ที่ทั้งสองฝั่งแก้ ยึดของ 25 ธ.ค.: ป้ายเตือนบอส `BossRaidCommerceAlertPanel` ที่ Mac เขียนใหม่ และเทสหมาคอร์กี้ · ลบเทส `CommerceWarning_ReusesThePanelWhenItsCanvasWasClosed` ที่ทดสอบป้ายแบบเก่า (`s_instance`) · เอกสารเก็บบันทึกทั้งสองฝั่งตามลำดับวัน
- [x] ภาพงานแต่ง: Mac วาดใหม่ 25 ธ.ค. แต่ยังเป็นเพศเดิม · owner เลือกสไตล์ใหม่และสลับเพศ · วาดด้วย `couple.py npc_mawinie npc_rawin` และ `kiss.py npc_mawinie npc_rawin` จาก `couple.py` ที่รวมสองฝั่งแล้ว เปลี่ยนแค่ 4 ไฟล์ · บน Windows ใช้ Pillow ใน venv และคอมไพล์ `forge.c` ด้วย Visual Studio 2022: `cl /O2 /fp:fast /std:c11 /LD forge.c /link /EXPORT:colour /EXPORT:hands /EXPORT:model /EXPORT:shade` แล้ววางเป็น `%TEMP%\fm_forge_<sha1 12 ตัว>.so`
- [x] สำเนา QA (`MilkyzStudioQA`) บน `83b36e2`: ทีละระบบ EditMode งานแต่ง/Zincrae/คำใบ้ 18/18 · PlayMode งานแต่ง/บอส/ป้ายบอส/คอร์กี้/เนิน 15/15 · ทั้งชุด EditMode 2,356 + Explicit 2 · PlayMode 214 + Explicit 1 ผ่านครบ
- [x] เทสเดินชนที่ไม่นิ่งจาก §APELETTER-1225 เจอต้นเหตุและแก้แล้วใน **§QUIETNOON-1226** · คำเตือนที่ `ForestSceneryPlayModeTests.Cleanup` ปิดฉากป่าไม่ได้เกิดทั้งรอบที่ผ่านและตก ไม่ใช่ต้นเหตุ

## §QUIETNOON-1226 · เทส PlayMode ที่ตกบ้างผ่านบ้าง · 26 ธันวาคม 2026

- [x] 📙 ต้นเหตุหลัก: เกมที่เทสเปิดไว้อยู่ใน DontDestroyOnLoad นาฬิกา (`GameBootstrapper` → `TimeSystem.AdvanceHour`) จึงเดินต่อข้ามเทส 50 วินาทีต่อชั่วโมง · เที่ยงคืน `StaminaDepletionHandler` พาฮีโร่กลับบ้านโดยโหลด `Main` บ้าน กำแพง และต้นไม้ของโซนบ้านจึงขวางทางในเทสทะเลสาบ เนิน ทางเท้าตลาด และกัปปะ · 10:00 บอสบุกตามตาราง เทสป้ายบอสจึงสั่งบุกไม่ได้ (`raid already in progress`) · ไม่เกิดในเกมจริงเพราะเปิดทีละโซน
- [x] พิสูจน์ในสำเนา QA: ปล่อยนาฬิกาที่ 23 แล้วเดินหนึ่งชั่วโมง ฉากเปล่ากลายเป็น `Main` · ที่ 9 ได้ `raid=Warning` · รอบที่ตกโหลดฉาก 184 ครั้ง รอบที่ผ่าน 183
- [x] แก้ด้วยไฟล์ใหม่ `Assets/Tests/PlayMode/QuietNoon.cs`: ก่อนทุกเทสตั้ง `TimeSystem` และ `GameClock` ที่ค้างอยู่เป็นเที่ยงวัน ไม่ตีชั่วโมงและไม่เปลี่ยนวัน · ลอง 06:00 ก่อนแล้วตลาดเปิดมาคนน้อย (พบกัน 72–81 ครั้ง เกณฑ์ต้องเกิน 60) จึงใช้เที่ยง (144–163) · เทสใหม่ที่ขึ้นกับชั่วโมงให้ตั้งเองทั้ง `GameClock` และ `TimeSystem`
- [x] `TheHero_TakesEveryStepInTurn_AndDoesNotTremble`: `CameraFollow2D` ใช้ค่าที่มากกว่าระหว่างเวลาเกมกับเวลาจริง ส่วนเทสล็อกเวลาเกมไว้ เครื่องสะดุดเฟรมเดียวกล้องจึงกระโดด · แก้ในกล้องให้ใช้เวลาเกมเมื่อ `Time.captureDeltaTime` ถูกตั้ง (เทสหรืออัดวิดีโอ) · ตอนเล่นปกติค่านี้เป็น 0 ผลเท่าเดิม และไม่มีโค้ดเกมตั้งค่านี้ · สะดุด 70 ms เดิมวัดได้ 3.18 และ 5.62 หลังแก้ 0.00 และ 0.04 (เกณฑ์ 0.5) · ลองเลี่ยงในเทสก่อนแล้วไม่พอเมื่อเครื่องช้าทุกเฟรม จึงถอนออก
- [x] `Townsfolk_AreMetFaceToFace_AndNeverSteppedThrough`: เมื่อสองคนยืนใกล้กัน ฮีโร่ถูกพาอ้อมคนแรกแล้วเลยอ้อมคนที่สอง · จำลองกฎเดียวกัน 470,639 ครั้ง นับทุกก้าวกับทุกคน ไม่เคยเข้าไปในตัวใคร · เทสตรวจทุกครั้งว่าไม่เหยียบเข้าไปในตัวคน และตรวจการหยุดข้างหน้าเฉพาะคนที่ยืนคนเดียว · ปิดกฎกันเดินทะลุแล้วเทสจับได้
- [x] สำเนา QA สองชุด (`MilkyzStudioQA` และ `MilkyzStudioQA2`) บน `f6c460f`: EditMode 2,356 + Explicit 2 · PlayMode ทั้งชุด 215 ผ่านสองรอบ + Explicit 1 (Dungeon ชั้น 7–10) · เซฟจริงของ owner ตรงกับสำรองก่อนเริ่มงานทุกค่า

## §SHOPHINT-1226 · ป้ายกด E หน้าร้านและเตียง · 26 ธันวาคม 2026

- [x] คำสั่ง owner 26 ธ.ค.: หน้าร้านไม่ต้องบอกว่าร้านใคร ร้านอะไร แค่กด E เข้าร้าน · เตียงขึ้น `[E] Sleep`
- [x] 📙 `InteractionHintNpcNameRules` เติมชื่อคนขายและชื่อร้านหน้าประตูร้านทุกบาน · แก้ให้ประตูร้าน 15 บานในเมือง ร้าน Noland ที่ทะเลสาบ ร้านอาแปะ และมิกช่าง ไม่แสดงชื่อ
- [x] `InteractionHintLabelRules`: ประตูร้าน `Enter shop` · ประตูทางออกจากในร้าน `Leave shop` (เดิมเขียน `Open shop` ทั้งที่เป็นทางออก) · เตียง `Sleep`
- [x] `MikChangShopInteractable` เอาข้อความเด้งที่บอกชื่อร้านออก ป้ายเหลือ `[E] Open shop`
- [x] ไม่แตะ: คนที่ไม่ใช่ร้าน (Zincrae ตลาดกลางคืน อาคารสาธารณูปโภค อาแปะในบทคุย) ยังบอกชื่อ
- [x] EditMode `InteractionHintNpcNameRulesTests` เพิ่ม 8 กรณี ผ่าน

## §MORNING-1226 · จดหมายอาแปะและการทุบบ้านย้ายไป 06:00 · 26 ธันวาคม 2026

- [x] คำสั่ง owner 26 ธ.ค.: ฮีโร่นอนและตื่นก่อน จดหมายค่อยขึ้น · ทุบบ้าน 06:00 · เก็บฉากวาร์ปไปจุดที่โดนทุบ · จำนวนวันนับถอยหลังเท่าเดิม
- [x] `LoanApeSabotageExecutor`: เที่ยงคืนจดวันไว้ แล้ว `ComeWithTheMorning()` ลงมือครั้งเดียวตอน 06:00 ทั้งตอนตื่นจากเตียงและตอนนาฬิกาเดินผ่านเอง · `CityFinanceSystem` (ไฟล์ล็อก) ไม่แตะ กฎวันที่ 4 และยอดหนี้เท่าเดิม
- [x] `DelinquencyLoanNoticeBridge`: จดหมายรอจน `GameClock.Hour >= 6` · `GameClockSleepBridge.WakeHour = 6` ค่าเดียวที่ทุกที่อ้าง
- [x] เหมือนเดิม: จดหมายก่อนนอนเมื่อค้างตั้งแต่ 3 วัน นับถอยหลัง 10 วินาที วาร์ปไป CityIndoor และฉากอาแปะเดินเข้ามา
- [x] PlayMode `ApeLetterPlayModeTests` เพิ่ม 2 ข้อ (จดหมาย 06:00 · ทุบ 06:00) ผ่านครบ 16/16 กับ `ForcedSleep` และ `BuildingDamage`

## §BRIDGE-1226 · สะพานในโซนป่าเดินลื่นทุกสะพาน · 26 ธันวาคม 2026

- [x] 📙 สามจุดที่ติด: กล่องน้ำข้างสะพานกว้างเข้ามาถึงแผ่นไม้ · ฮีโร่กว้าง .5 หน่วยแต่คิดไว้ .4 · หินก้อนหนึ่งยืนที่ปากสะพานใหญ่
- [x] `WorldStream`: กล่องน้ำจบที่ราวสะพานพอดี และเมื่อก้าวถูกกันจะพาเข้าหาแนวกลางสะพาน (`Lead`) · `PlayerMovementBlockingBridge` เรียกใช้เฉพาะก้าวที่ถูกกันทั้งก้าว · `ForestScenery` ขยับหินก้อนนั้น .4 หน่วย
- [x] PlayMode `ForestSceneryPlayModeTests` เดินข้ามสะพานทั้ง 5 ทั้งไปและกลับ เท้าห่างแนวกลาง −1.3 ถึง 1.3 ผ่านหมด

## §WALLS-1226 · กำแพงในดันเจี้ยนทั้ง 10 ชั้น · 26 ธันวาคม 2026

- [x] คำสั่ง owner 26 ธ.ค.: ฮีโร่ มอนสเตอร์ มินิบอส ไม่เดินทับ ไม่ทะลุกำแพง และตีกันผ่านกำแพงไม่ได้
- [x] ตีผ่านกำแพง: ไฟล์ใหม่ `DungeonWallBetweenRules` · ฮีโร่ตีไม่ถึงคนที่มีกำแพงกั้น (`PlayerCombat`, `PlayerController`) มอนสเตอร์และบอสไม่ง้างและไม่ตี (`SimpleEnemy`) เอฟเฟกต์ไม่หันหาคนหลังกำแพง (`WorldStrike`)
- [x] ตัวทับกำแพงด้านข้าง: ไฟล์ใหม่ `DungeonWallBesideRules` ค่อยๆ พาตัวที่กว้างกว่าวงชนออกห่างกำแพงข้างตัว ทีละไม่เกินหนึ่งก้าว ในทางแคบอยู่กลางทาง
- [x] `DungeonEnemyWallCollisionClamp`: ตัวที่เกิดในช่องแคบกว่าตัวเองเดินออกเอง ไม่ถูกดีดครึ่งหน่วย · ดึงกลับเฉพาะตัวที่จมถึงครึ่งวง และไม่ดึงไปโผล่อีกฝั่งกำแพง
- [x] EditMode `DungeonWallRulesTests` · PlayMode `DungeonWallsPlayModeTests` สามข้อเดินครบ 10 ชั้นของจริง: ตีผ่านกำแพงไม่ได้ทั้งสองทาง · ฮีโร่เบียดกำแพงทุกแบบไม่เข้าไป · มอนสเตอร์และบอสไล่ตามโดยก้าวไม่เกิน .05 หน่วยต่อเฟรมฟิสิกส์
- [x] วัดในดันเจี้ยนจริงทุกชั้น: กลางตัวมอนสเตอร์ห่างกำแพงอย่างน้อยเท่าช่องที่มันเกิด (.38–.48) และยังไล่ตีฮีโร่ได้เท่าเดิม
- [x] พบระหว่างตรวจ: ประตูบอสกว้าง 2.2 หน่วยแต่ช่องกว้างกว่า จึงเดินอ้อมข้างประตูเข้าไปได้ทุกชั้นตั้งแต่ก่อนกำจัดมอนสเตอร์หมด · แก้แล้วใน §BOSSDOOR-1226
- [x] สำเนา QA: EditMode กลุ่มเกี่ยวข้อง 331/331 · PlayMode กลุ่มเกี่ยวข้อง 31/31

## §BLOWS-1226 · ท่าตีของฮีโร่ทั้ง 7 คนไม่กระตุก และแสงลงตรงตัวเป้า · 26 ธันวาคม 2026

- [x] คำสั่ง owner 26 ธ.ค.: ท่าตีบอสกระตุก · ท่าพาลาดินลอย ไม่ตรงตัว ไม่เหมือนโดน · ให้เช็กฮีโร่ทุกคน
- [x] ต้นเหตุที่กระตุก (วัดจากในเกม): เกมเดินปกติราว 7 ms ต่อเฟรม แต่ภาพแสงวาดไว้ 22 ภาพต่อวินาที · อาวุธกระโดดเป็นท่าๆ มากสุด 140° ในเฟรมเดียว · อาวุธหายไประหว่างตีมากสุด 40 จาก 62 เฟรม
- [x] ต้นเหตุที่พาลาดินดูลอย: แสงยืนตามจุดที่ฮีโร่เล็ง ไม่ได้ยืนที่เท้าเป้า
- [x] ภาพแสงวาดใหม่ 60 ภาพต่อวินาที แยกเป็นแผ่นของตัวเอง `PixelArt/Blows` (`Doc/Dev/PixelArt/blows.py`) · แขนมีภาพเพิ่ม 17 ท่า (`folk.py` ตาราง `ARC`)
- [x] ไฟล์ใหม่ `WorldSwing.cs`: ทางเดินของอาวุธเป็นเส้นโค้งต่อเนื่อง ฟันไป ฟันกลับ แล้วท่าใหญ่ · ตีต่อกันอาวุธเริ่มจากจุดที่ค้างอยู่ ไม่หาย
- [x] `WorldStrike`: ดาบแสง ไม้กางเขน เหรียญ และดาวตกยืนที่เท้าเป้าและตามเป้าไป · ประกายโดนอยู่บนตัวเป้า · รอยฟันของนักฆ่าไขว้กันบนตัวเป้า · มังกรของอัศวินมังกรไม่กลับหัว
- [x] `WorldArms`: ท่าตีเล่นจนจบแม้โดนตีสวน · ตอนกระโดดตีบอสตัวฮีโร่อยู่หน้าบอส ลงมาแล้วกลับที่เดิม
- [x] ไม่แตะ: ดาเมจ ความเร็วตี ระยะตี และพลังงาน (`PlayerCombat` ส่วนคำนวณเท่าเดิม) · รูปเดิมใน `Extras` 376 รูปและ `Merchant` 180 รูปเหมือนเดิมทุกจุดสี
- [x] วัดหลังแก้: อาวุธไม่หายสักเฟรมตอนตีบอส ทุกคน · เฟรมที่ช้าที่สุดหลังตี 8.8–23.5 ms ค่ากลาง 7.9–8.3 ms
- [x] เทส: `WorldSwingTests` (ใหม่) `WorldStrikeTests` `HeroStrikePlayModeTests` เพิ่มแสงตรงเท้าเป้า ประกายบนตัว ตามเป้า อาวุธอยู่ในมือตลอดสี่ครั้งติดกัน และฮีโร่อยู่หน้าบอสตอนกระโดด · EditMode 2,383/2,383 · PlayMode กลุ่มเกี่ยวข้องผ่านครบ

## §STAMP-1226 · ตราประทับในจดหมายอาแปะไม่ทับตัวหนังสือ · 26 ธันวาคม 2026

- [x] คำสั่ง owner 26 ธ.ค.: ตรา TINY REMINDER ทับตัวหนังสือในจดหมาย
- [x] ต้นเหตุ: ตราวางที่จุดตายตัว ส่วนตัวหนังสือสูงไม่เท่ากันตามขนาดหน้าต่างเกม · หน้าต่างเตี้ยและกว้าง (เช่นเปิด Console ไว้ข้างล่าง) จดหมายวันแรกยาวลงมาใต้ตราพอดี
- [x] `DelinquencyLoanAlertPanel`: `PlaceStamp()` หาที่ว่างบนกระดาษจากบรรทัดจริงก่อนประทับทุกครั้ง · `FitWords()` ย่อตัวหนังสือลงเล็กน้อยเฉพาะตอนที่ล้นลงมาหาแถวค้อน
- [x] ไม่แตะ: ข้อความ ยอดหนี้ ปุ่ม จังหวะที่จดหมายขึ้น และรูปตรา
- [x] PlayMode `TheStamp_NeverLiesOnTheWords` วัดทุกตัวอักษรของจดหมาย 14 ฉบับ ที่หน้าต่าง 8 ขนาด · โค้ดเดิมไม่ผ่านที่ 1200x400 โค้ดใหม่ผ่านครบ · กลุ่ม `ApeLetter` ผ่าน 10/10

## §FISHING-1226 · ท่าตกปลาและมินิเกมตกปลา · 26 ธันวาคม 2026

- [x] คำสั่ง owner 26 ธ.ค.: เช็กท่าทางตกปลา ระบบตกปลา และมินิเกม มีอะไรผิดให้แก้
- [x] เทียบแผน `PHASE1_LakeZone.md` §2.1–§2.2 และ `FarmEnhancement_Design_v1_3.md` (ท่าตกปลา) · จุดที่ผิดที่เจอ: กดพลาดแล้วไม่บอกอะไรและเริ่มรอบใหม่ทันที · แถบวิ่งเร็วเท่ากันทุกชนิดน้ำ · ฮีโร่เหวี่ยงครั้งเดียวแล้วยืนมือเปล่า ไม่มีสาย ไม่มีทุ่น · เดินหนีไปทั้งที่ยังตกปลาอยู่ได้ · กล่องข้อความเทาไม่เข้ากับเกม · Space ฟันดาบไปด้วย · F กินส้มหรือขนมปังไปด้วย · โบนัสกลางคืนหายหลังเปลี่ยนฉาก · ป้าย [F] บังตัวฮีโร่
- [x] ท่าใหม่ (`WorldAngling.cs` ใหม่ + `WorldArms`): เงื้อเบ็ด เหวี่ยง ทุ่นลอยในน้ำ รอ ทุ่นจมคันเบ็ดงอตอนปลากิน ปลาหลุดกระโดดหนี และดึงปลาขึ้นมาชู ปลาหายากมีประกาย · คันเบ็ด 2 แบบ ทุ่น 3 ภาพ (`chores.py` `make_tackle`)
- [x] `FishingFloatRules.cs` (ใหม่): ทุ่นลงน้ำเปิดเสมอ ทุกจุดบนสะพาน ไม่ทับเสาและทุ่นแดง
- [x] `FishingBoard.cs` (ใหม่): แผงไม้แบบเดียวกับหน้าต่างอื่น บอกชนิดน้ำ เหยื่อที่เหลือ และแถบจับจังหวะที่มีทุ่นวิ่ง · ใบ้หลังพลาด 3 ครั้งตามแผน §2.2
- [x] `FishingLakePlaySession`: รอปลา 1–3 วินาทีตามแผน · พลาดแล้วบอกว่าปลาหนี รอสักครู่แล้วมีตัวใหม่ · ฮีโร่อยู่กับที่จนจบ · Esc เลิก
- [x] ความเร็วแถบ `GetIndicatorSpeed` 1.35 / 1.6 / 1.85 (แผนเขียนแค่ "ปกติ / เร็วขึ้น / เร็วมาก" ไม่มีตัวเลข ตัวเลขนี้ตั้งเอง รอ owner ลองเล่น)
- [x] ไม่แตะ: โอกาสได้ปลาแต่ละชนิด ราคาเหยื่อ ความกว้างแถบเขียว 35/20/10% และความทนของเบ็ด
- [x] เทส: `FishingAndRestLookTests` (ใหม่) `FishingAndRestPlayModeTests` (ใหม่) · EditMode กลุ่มตกปลา 62/62 · PlayMode ทะเลสาบ งานฟาร์ม และท่าตี ผ่านครบ
- [ ] รอ owner ตัดสิน: จุดน้ำ Rare/Legendary ปลายสะพานทำให้แถบยากขึ้นอย่างเดียว ปลาที่ได้มีโอกาสเท่ากันทุกจุด

## §SITREST-1226 · ท่านั่งพักของฮีโร่ (Z) · 26 ธันวาคม 2026

- [x] คำสั่ง owner 26 ธ.ค.: เพิ่มท่านั่งตอนกด Z เพื่อนั่งพัก
- [x] เดิมกด Z แล้วฮีโร่ยืนเฉยๆ มีแค่ข้อความมุมจอ
- [x] ภาพใหม่คนละ 3 ภาพ (หายใจเข้า หายใจออก กะพริบตา) ครบ 7 คน `folk.py` `SIT` · พ่อค้านั่งได้ทุกทรงผม ทุกสี ทุกเครื่องประดับ (`merchant.py`, `MerchantLook`) · คทาและหอกวางตั้งข้างตัว
- [x] `WorldArtSkin.Seated`: เห็นท่านั่งเมื่อ `HeroSitRestSystem` บอกว่านั่ง ลุกแล้วกลับท่ายืน · ไม่แตะค่าพลังที่ได้คืนและเงื่อนไขเดิม · กำลังตกปลาอยู่นั่งไม่ได้
- [x] แก้เพิ่ม `WorldGlow`: แสงคทาอยู่ผิดข้างตอนหันซ้าย ตอนนี้ตามตัวไป
- [x] รูปเดิมใน `Extras` และ `Merchant` เหมือนเดิมทุกจุดสี
- [x] เทส: ทุกคนนั่ง หายใจ กะพริบตา ลุกได้ เท้าอยู่ที่เดิม แสงตามข้าง

## §WINDOWDRAG-1226 · กดค้างแล้วลากหน้าต่างได้ทุกบาน · 26 ธันวาคม 2026

- [x] คำสั่ง owner 26 ธ.ค.: "อยากให้สามารถคลิปค้างเพื่อเลื่อนหน้าต่าง Panel ได้ทุก Panel เลยค่ะ เพราะตอนนี้มันเลื่อนไม่ได้ มันดูบังๆ"
- [x] `PixelUiDrag.cs` (ใหม่): กดเมาส์ซ้ายค้างที่หัว กรอบ หรือที่ว่างของหน้าต่าง แล้วลาก · ปุ่มยังเป็นปุ่ม รายการยังเลื่อนได้ · หน้าต่างอยู่ที่เดิมที่วางไว้จนกว่าจะปิดเกม · หัวหน้าต่างหลุดออกนอกจอไม่ได้
- [x] ติดให้เองทุกหน้าต่างที่ `PixelUiDresser` แต่งกรอบ รวมหน้าต่างที่มีกรอบของตัวเอง (ตั้งค่า เมนู สูตรอาหาร) · หน้าฮีโร่ 2 หน้าและจดหมายอาแปะเรียกเอง
- [x] จดหมายอาแปะยังสั่นตอนประทับตรา แต่สั่นตรงที่วางไว้ (`Place`)
- [x] `PixelUiFit.cs` (ใหม่): หน้าต่างที่ใหญ่กว่าจอถูกย่อให้พอดีตอนเปิดอยู่ · วัดทุกบานที่ 1920x1080, 1440x755 และ 1200x400 ก่อนแก้หัวกับปุ่มหลุดขอบ 11 บาน (ที่ 1920x1080 มีใบข้อมูลพิมพ์เขียวและหน้าต่างอาคารที่วางแล้ว) หลังแก้ไม่มีบานไหนหลุด · บานที่พอดีอยู่แล้วขนาดเท่าเดิม
- [x] บรรทัดใหม่ในตั้งค่า: `Hold and drag` / `Move a window` (หน้าต่างสูงขึ้น 26 หน่วย)
- [x] ตั้งใจให้อยู่กับที่: กล่องทองและวัน แผนที่เล็ก อากาศ พลังชีวิต ปุ่มเมนู ข้อความเด้ง แผงบอสบุกเมือง แผ่นเมนูหน้าชื่อเกม แผงตกปลา และฉากหนัง
- [x] ลองลากจริงทุกบานด้วยเมาส์จำลอง: ขยับตามเมาส์ ไม่มีปุ่มไหนลากหน้าต่าง ลากออกนอกจอแล้วจับกลับได้
- [x] พบเพิ่มตอนดูภาพรอบสุดท้าย: บรรทัด `Rest: Standing (Z)` อยู่ชั้นสูงกว่าหน้าต่างหลายบาน จึงลอยทับตัวหนังสือเมื่อหน้าต่างอยู่ตรงนั้น ตอนนี้อยู่ชั้นเดียวกับปุ่มเมนูและหลอดพลังชีวิต (30490)
- [x] เทส: `WindowDragPlayModeTests` (ใหม่ 6 ข้อ) ร่วมกับ PixelUi, WindowReach, ApeLetter, AchievementsPage, HeroShow, MenuAndRecipeBook ผ่านครบ

## §WAREHOUSE-1226 · หน้าต่างคลัง (Warehouse) แบบใหม่ · 26 ธันวาคม 2026

- [x] คำสั่ง owner 26 ธ.ค.: "อยากให้ออกแบบ Panel ส่วนของ คลังให้สวยกว่านี้"
- [x] เดิมเป็นกล่องสีล้วนกับรายการข้อความ ตอนนี้เป็นห้องเก็บของไม้โอ๊กใต้หลังคากระเบื้อง ภาพทั้งหมด 27 ภาพวาดด้วย `store.py` ลง `PixelArt/Warehouse`
- [x] แท็บ Storage: ของทุกอย่างยืนบนชั้น ชั้นละ 5 พร้อมภาพ ชื่อ และจำนวน เลื่อนดูได้ถึงชั้นสุดท้าย · กดของแล้วใบรายการด้านขวาบอกจำนวนในคลังและในกระเป๋าฮีโร่ · ปุ่ม `Take` หยิบทีละ 1 เหมือนเดิม
- [x] แท็บ Animals: คอกละแถว ช่องละตัว เห็นสัตว์ตัวจริงขยับหายใจ หัวใจ สถานะ จำนวนวันที่ให้อาหารแล้ว และฟองความคิดบอกอาหารที่อยากกินหรือผลผลิตที่เก็บได้ · ปุ่ม Collect, Remove, Add animal ทำงานเหมือนเดิม · เลือกสัตว์จากป้ายที่มีภาพ
- [x] ไม่มีรหัสสินค้าหรือคำอย่าง "(AF001)" และ "day tick" ให้ผู้เล่นเห็นแล้ว
- [x] หน้าต่างบอกผลเองทุกครั้ง (หยิบแล้ว กระเป๋าเต็ม ยังไม่มีอะไรให้เก็บ) เพราะข้อความเด้งของเกมถูกซ่อนไว้ตามคำสั่งเดิม
- [x] ไฟล์ใหม่ใน `UI/Warehouse/` · `FarmPanel.cs` แก้ 5 จุด: หน้าเดิมยังอยู่เป็นตัวสำรองถ้าไม่มีไฟล์ภาพ · Esc ปิดหน้าต่าง · กด E ซ้ำไม่เด้งกลับแท็บแรก · อยู่เหนือกล่องทองและแผนที่เล็ก
- [x] แก้บั๊กเดิม: ปิดคลังด้วยปุ่มแล้วคำใบ้ "E" หายไปจนกว่าจะเดินออกจากจุดนั้น (`InteractionHintSuppressRules` ถามว่าวัตถุยังเปิดอยู่ไหม ตอนนี้ถามว่าผู้เล่นเห็นหน้าต่างไหม, `FarmPanel.IsOpen`)
- [x] ดูภาพจริงที่ 1920x1080, 1440x755 และ 1200x400: ไม่มีคอก คอก 1 ถึง 5 คอก คลังว่าง ของ 50 ชนิด
- [x] เทส: `WarehousePagePlayModeTests` 5/5, `WarehouseRulesTests` 4/4, `WindowDragPlayModeTests` 5/5, กติกาฟาร์มและคำใบ้ผ่านครบ

## §SHOPGOODS-1226 · ภาพและชื่อสินค้าในร้านทุกร้าน · 26 ธันวาคม 2026

- [x] คำสั่ง owner 26 ธ.ค.: วาดภาพสินค้าที่ยังไม่มีให้ครบทุกร้าน และไม่ต้องแสดงรหัสสินค้า ใส่แค่ชื่อ
- [x] เปิดดูจริงทุกร้าน: เมล็ด 10, ปศุสัตว์ 4, วัสดุ 9, Noland 6, Mik Chang 4, เฟอร์นิเจอร์ของ Robin 24 แท็บ (เฟอร์นิเจอร์ 176 ชิ้นและของแต่งฟาร์ม), ชุดแต่งงาน 4 และร้านสิ่งก่อสร้างทุกแถว
- [x] ที่ขาดภาพจริงมี 4 รายการในร้านสิ่งก่อสร้าง: RD001 Nano Bio-Fertilizer, RD002 Hero CRM System, RD003 Smokeless Steel Smelting, AF001 Livestock Pen · วาดใหม่ใน `labs.py` พร้อมสภาพเสียหาย 3 ระดับของอาคารวิจัย และวาด FP001 แปลงผักเพิ่ม (ไม่ได้ขาย แต่เคยเป็นก้อนสีในคลัง)
- [x] ร้านชุดแต่งงานมีแต่ตัวหนังสือ ตอนนี้ทุกแถวมีภาพ (`WeddingShopRowPictures.cs` วางจากนอกไฟล์ `WeddingShopNpc.cs` ที่ล็อกไว้)
- [x] หน้าต่างของตกแต่งของ Robin: ชื่อสินค้าถูกกล่องไม้เปล่าทับ เพราะพื้นที่กดที่มองไม่เห็นเข้มพอให้ตัวแต่งหน้าต่างคิดว่าเป็นปุ่ม (alpha 0.02 → 0.01) และรายการไม่ทับบรรทัดอธิบายด้านล่างแล้ว
- [x] หน้าต่าง Mik Chang: ปุ่ม Buy กับ Sell เคยซ้อนกัน ตอนนี้วางข้างกัน หน้าต่างกว้างขึ้น 100
- [x] ไม่มีรหัสให้ผู้เล่นเห็นในร้านแล้ว: หมวดเป็นคำอ่าน (`ItemCategoryWords.cs`) แถวสูตรที่โต๊ะคราฟต์ไม่มีรหัสสูตร ป้ายหน้าร้านแต่งงานไม่เขียน "WeddingShopNpc"
- [x] อาคารวิจัย 3 หลังเดิมไม่มีขนาด (0x0) เพราะยังไม่มีภาพ ตอนนี้ 4x4 ช่อง เดินทะลุไม่ได้และวางซ้อนไม่ได้เหมือนอาคารอื่น (แผน §19.3 ให้กรอกขนาดจริงตอนนำภาพเข้า) · **แก้ข้อความ 27 ธ.ค.:** ตอนนั้นอาคารทุกหลังยังวางซ้อนกันได้ เพิ่งห้ามจริงใน §ROOM-1227
- [x] ภาพเดิมในแผ่น Extras 528 ภาพเหมือนเดิมทุกจุดสี เพิ่ม 14 ภาพ (857 จาก 1,024 แถว)
- [x] ดูภาพจริงที่ 1920x1080, 1440x755 และ 1200x400 และลองสร้างอาคารวิจัยทั้งสามหลังในเมือง ทั้งสภาพดีและเสียหาย
- [x] เทสใหม่: `ShopGoodsTests` (ทุกสินค้าทุกร้านมีภาพและชื่อ ไม่มีรหัสในการ์ดรายละเอียด) และ `ShopGoodsPlayModeTests` 4/4 (เปิดหน้าต่างจริง) · ชุดภาพ ป้าย และฟุตปรินต์ผ่าน 63/63
- ค้างไว้ให้ owner ทราบ: ร้านชุดแต่งงานเปิดด้วย F ไม่ใช่ E และหัวหน้าต่างเขียน "Wedding Shop NPC" เพราะอยู่ในไฟล์ที่ล็อก (owner อนุมัติแล้ว แก้ใน **§WEDDINGKEY-1226**) · รหัสฮีโร่ HR000 ยังอยู่ในชื่อหน้าต่างกระเป๋า (ไม่ใช่สินค้า)

## §WEDDINGNECK-1226 · คอสั้นลงในฉากแต่งงาน · 26 ธันวาคม 2026

- [x] คำสั่ง owner 26 ธ.ค.: คอของตัวละครในฉากแต่งงานยาวเกินไป ให้สั้นกว่านี้
- [x] ต้นเหตุ: `couple.py` วางศีรษะไว้สูงจากคอเสื้อราว 10 หน่วย และในฉากจูบศีรษะถูกยกขึ้นอีกตามระดับริมฝีปาก
- [x] แก้: ศีรษะต่ำลง 7 หน่วย (`CHIN`) ทั้งภาพยืน แว่น ผ้าปิดตา ผ้าคลุมหน้า และทุกเฟรมของฉากจูบ · ริมฝีปากยังตรงกันทุกคู่ · มือที่ประคองแก้มต่ำลง 5 หน่วยตามใบหน้า
- [x] วัดจากภาพจริง: คอที่เห็นเดิมสูง 10 ถึง 14 จุด ตอนนี้ 4 ถึง 6 จุด · ภาพยืนของตัวเอก 20 แบบและคู่แต่งงาน 9 คน
- [x] ภาพมือสวมแหวน ฉากจัตุรัส และจดหมายอาแปะไม่ถูกแตะ
- [x] ดูภาพจริงในเกมของ 3 คู่: กล่าวคำสาบาน สบตา จูบ และหลังจูบ
- [x] เทส: `WeddingTests` 13/13 (ใหม่ 1 ข้อ วัดความยาวคอ) และ `WeddingScenePlayModeTests` 3/3

## §BOSSINTRO-1226 · ฉากเปิดตัวบอสทั้ง 15 ตัววาดใหม่ · 26 ธันวาคม 2026

- [x] คำสั่ง owner 26 ธ.ค.: ออกแบบฉากเปิดตัวบอสใหม่ทุกตัว ใช้ลายเส้นเดียวกับตัวเกม ไม่ให้เหมือน Final Fantasy รายละเอียดของบอสประมาณภาพตัวอย่าง 2 ภาพ และ "ใช้แค่ฉากเปิดตัวบอส"
- [x] ภาพตัวอย่างใช้ดูระดับความละเอียดเท่านั้น ไม่ได้ลอกตัวละครในภาพ บอสทุกตัวเป็นตัวเดิมของเกม (อาวุธ สี เครื่องประดับเดิม)
- [x] `dread.py` (ใหม่): บอส 15 ตัว 12 ท่าต่อตัว ลงหมึกด้วย `ink.c` / `ink.py` (ใหม่ คอมไพล์แบบเดียวกับ `forge.c`)
- [x] `stages.py` (ใหม่): ห้องของบอสต่อจากพื้น กำแพง ไฟ ต้นไม้ และบ้านในแผ่น `World.png` จริง 1 จุดในภาพเท่ากับ 1 จุดในเกม · บอสดันเจี้ยนอยู่ในห้องของชั้นตัวเอง บอสบุกเมืองอยู่บนถนนในเมืองที่บ้านพังแล้ว · ห้องกว้าง 816x288 จอกว้างจึงเห็นห้องมากขึ้นแทนการตัดหัวหรือเท้าบอส
- [x] ในฉากเห็นฮีโร่ที่กำลังเล่นอยู่จากด้านหลัง เดินเข้ามา 1.1 วินาที แล้วถูกเสียงคำรามผลักถอยหลังก่อนก้าวกลับมา
- [x] ชื่อบอสอยู่บนริบบิ้นและป้ายไม้ของเกมแทนกล่องข้อความใหญ่ด้านล่าง ขอบบนล่างเป็นไม้บาง
- [x] ไม่ได้เปลี่ยน: ความยาวฉาก จังหวะคำราม เสียง ระยะที่ฉากเริ่ม ฉายา ปุ่มข้าม
- [x] ภาพบอสบนกระดานเตือนบอสบุกเมืองเป็นภาพเดิม (`BS001` ถึง `BS005.bytes` ตรงกันทุกไบต์) และ `Bosses.png` ที่เดินในเกมไม่ถูกแตะ
- [x] `foes.py` เขียนเฉพาะภาพบนกระดาน `lairs.py` ไม่เขียนลงเกมแล้ว แต่ `splash.py` กับ `summon.py` ยังใช้แปรงในไฟล์นั้น
- [x] ดูภาพจริงในเกมครบ 15 ฉากทั้งตอนนิ่งและตอนคำราม ที่ 16:9 และ 1200x400 · ฮีโร่ครบ 7 คน · 1024x768 กับ 1440x755 ดูที่ฉากมังกร
- [x] แก้ระหว่างตรวจ: แสงโคมเคยถูกตัดเป็นเส้นตรงและขอบห้องเป็นหินดำทึบเมื่อจอกว้าง ตอนนี้แสงจางเองและห้องต่อไปจนมืด
- [x] วัดจริง: เปิดฉาก 15 ถึง 43 มิลลิวินาที เฟรมที่ช้าที่สุดตลอดฉาก 27 มิลลิวินาที
- [x] เทส: `DungeonFloorBossTests` 6/6 (ใหม่ 1 ข้อ) `DungeonBossPlayModeTests` 6/6 (ใหม่ 1 ข้อ) และ RaidBoard, RaidBossActs, MenuAndRecipeBook, DungeonWalls 24/24
- จอ 4:3 ยังเห็นปลายปีกและหางมังกรไม่หมด เหมือนฉากเดิม

## §LOANDAY-1226 · อาแปะเริ่มให้กู้วันที่ 7 · 26 ธันวาคม 2026

- [x] คำสั่ง owner 26 ธ.ค.: วันที่ 5 มีทอง 9 G แต่หนี้อาแปะ 9,405 G เช็กว่ากู้ได้เร็วหรือเยอะเกินไปไหม · และ "ถ้ามีต้องแก้ไข แก้เลยนะคะ"
- [x] ที่มาของหนี้: กู้ `STARTER_LOAN` 10,000 G ตั้งแต่วันแรก ยอดคืน 11,000 จ่าย 3 คืน คืนละ 550 คืนที่ 4 ทองไม่พอ โดนค่าปรับ 55 เหลือ 9,405
- [x] แผน V9 §24.5 วันที่ 7 "เสนอเงินกู้ STARTER 800 (ไม่บังคับ)" · §16.3 วันที่ 1–7 "ไม่ต้องกู้ ทองรวม/วัน 200–500" · โค้ดเดิม `LoanBorrowEligibilityBridge` ให้กู้ได้ตั้งแต่วันแรก
- [x] แก้: `LoanBorrowEligibilityBridge.FirstLoanDay` = 7 · ก่อนวันนั้นอาแปะตอบว่า "I never lend to a newcomer. Come back on day 7." ในหน้าต่างเดิมของเขา ไม่มีหน้าจอใหม่
- [x] ไม่แตะ: ยอดกู้ 10,000 / 50,000 / 200,000 งวด ดอกเบี้ย และค่าปรับ (owner ตัดสินคงไว้ 4 ธ.ค.) · หนี้และเซฟที่กู้ไปแล้วจ่ายต่อได้ตามเดิม
- [x] ตัวจำลองรายได้ 48 เกมต่อวันเริ่มกู้: ถ้าเอาเงินกู้ไปลงทุน ไม่มีใครผิดนัดเลยไม่ว่ากู้วันไหน · ถ้าใช้เงินกู้หมดไปเฉยๆ ผิดนัด 7 จาก 48 เกมเมื่อกู้วันแรก 5 จาก 48 เมื่อกู้วันที่ 3 และ 4 จาก 48 เมื่อกู้วันที่ 5, 7 และ 8 · วันเริ่มกู้จึงช่วยได้บางส่วน เหตุผลหลักคือแผน
- [x] เทส: `LoanSharkLoanRequestBridgeTests` และ `LoanRepayBorrowCooldownBridgeTests` (ใหม่ 2 ข้อ) · PlayMode `ApeLetterPlayModeTests.InTheFirstWeek_HeSendsThePlayerAway_AndLendsOnDaySeven`
- [x] ดูภาพจริงในตลาดวันที่ 5 ที่ 1440x755 และ 1200x400 และหน้ากู้ในวันที่ 7

## §BOSSDOOR-1226 · ประตูห้องบอสปิดเต็มช่อง · 26 ธันวาคม 2026

- [x] ต่อจากคำสั่ง owner 26 ธ.ค. ข้อกำแพงในดันเจี้ยน (§WALLS-1226) และ "ถ้ามีต้องแก้ไข แก้เลยนะคะ"
- [x] แผน `DUNGEON_FloorLayouts.md`: "B = Boss Door (เปิดเมื่อ clear mob ทั้งหมด)" · โค้ดเดิมปิดแค่ 2.2 หน่วยกลางช่องที่กว้าง 3.66–7.11 หน่วย เดินอ้อมได้ทุกชั้น · ตัวซ่อมแผนที่เจาะกำแพงแถวเดียวกันเพิ่ม · มอนสเตอร์ธรรมดาชั้น 1–9 เกิดในห้องบอสหรือในช่องประตูชั้นละ 2–7 ตัว ทั้งที่ประตูจะเปิดเมื่อมันตายหมด
- [x] ไฟล์ใหม่ `DungeonBossDoorRules.cs`: อ่านช่องประตูจากแผนที่ชั้น กำแพงถึงกำแพง
- [x] `DungeonBossDoorGate.Fill`: ตัวชนเต็มช่อง · เปิดเมื่อมอนสเตอร์หมดเหมือนเดิม และเปิดเมื่อฮีโร่อยู่ในห้องบอส เพราะบันไดลงจากชั้นบนพามาโผล่ในห้องนั้น
- [x] `DungeonFloorLayoutGridConnectivityFixRules`: ไม่เจาะกำแพงแถวที่มีประตู ทุกชั้นยังเดินถึงกันหมด · `DungeonArenaLayoutBootstrap`: มอนสเตอร์ธรรมดาทุกตัวเกิดในโถงหน้าประตู จำนวนเท่าเดิม
- [x] ภาพประตู 9 แบบ `d_bossdoor_1` ถึง `d_bossdoor_9` (`Doc/Dev/PixelArt/bossgate.py`): บานแดงหัวกะโหลกเดิมอยู่กลาง ลูกกรงเหล็กสองข้าง หินและสันกำแพงของชั้นนั้น กว้างเท่าช่องพอดี · ภาพเดิม 542 ภาพใน `Extras.png` เหมือนเดิมทุกจุดสี
- [x] แผนที่ย่อวาดประตูเต็มช่อง
- [x] ไม่แตะ: จำนวน ชนิด และค่าของมอนสเตอร์ บอส จังหวะที่บอสออกมา บันได ประตูออก กล่องสมบัติ · ชั้น 10 ไม่มีประตูตามแผน
- [x] เทส: `DungeonBossDoorRulesTests` 5 ข้อ (ประตูปิดแล้วเหลือแต่บอส บันได และทางออกที่ไปไม่ถึง) · `DungeonWallsPlayModeTests` ใหม่ 2 ข้อ (ฮีโร่ตัวจริงเดินชนทั้งช่องไม่ผ่าน เปิดแล้วผ่านทั้งช่อง) · `DungeonBossDoorPlayModeTests` เดินขึ้นและลงบันไดครบ 10 ชั้นในฉากจริง
- [x] ดูภาพจริงครบ 9 ชั้น ทั้งตอนปิดและตอนเปิด

## §ONEKEY-1226 · ปุ่ม F ทำทีละอย่าง และป้ายปุ่มเรียกชื่อคนให้ถูก · 26 ธันวาคม 2026

- [x] ที่มา: รีเช็กงาน 17 ข้อตามคำสั่ง owner 26 ธ.ค. "ลองรีเซ็กและเทสใหม่ว่ามีอะไรต้องแก้ไขไหม ถ้ามีต้องแก้ไข แก้เลยนะคะ"
- [x] ปุ่ม F ให้ของขวัญ (`GiftInteraction`) และเปิดร้านแต่งงาน (`WeddingShopNpc`) และในจังหวะเดียวกัน `PlayerStats` ก็กินขนมปังหรือส้มจากคลังไปด้วยทุกครั้ง (ของเริ่มเกมมีขนมปัง 3 ก้อน)
- [x] แก้: `InteractionHintRegistry.Offers(ปุ่ม)` บอกว่าป้ายข้างฮีโร่กำลังเสนอปุ่มนั้นอยู่ไหม · `PlayerStats` ไม่กินอาหารด้วย F ตอนที่ป้ายเสนอ F ให้ทำอย่างอื่น · ที่อื่น F ยังกินอาหารได้เหมือนเดิม และตอนตกปลาไม่กินตาม §FISHING-1226
- [x] ป้ายปุ่มข้างตัวละครใช้ชื่อวัตถุในโค้ด: "marisa npc", "NolandNpc", "Zincrae NPC HS11", "LoanSharkApeNpc" · `InteractionHintNpcNameRules` ตัดส่วนที่เป็นโค้ดออก ขึ้นเป็น Marisa, Marin, Astra, Mawinie, Rawin, Set, Noland, Zincrae และ Ape
- [x] ไม่แตะ: ชื่อวัตถุในฉาก เพราะระบบอื่นใช้หาตัวละคร · `WeddingShopNpc.cs` (ไฟล์ล็อก) · ข้อความหน้าร้านที่ owner สั่งไว้ใน §SHOPHINT-1226
- [x] เทส: `InteractionHintRegistryTests.Offers_OnlyTheKeysThatDoSomethingHereAndNow` · `InteractionHintNpcNameRulesTests.Neighbours_AreCalledByTheirNames` 11 ชื่อ
- [x] เทส `WindowReachPlayModeTests.ATalk_EndsWhenTheHeroWalksAway` ล้มหนึ่งครั้งในรอบที่สองของวันนี้: เกมหาว่าใครเป็นใครใหม่ทุกครึ่งวินาที ถ้าจังหวะนั้นตกใน 4 เฟรมที่ฮีโร่กำลังเดิน Puri ตัวจริงในตลาดจะเข้ามาแทนเพื่อนบ้านของเทส · เทสวางเพื่อนบ้านหลังเดินเสร็จ ข้อที่ตรวจเหมือนเดิมทุกข้อ

## §ENTRY-1226 · ไม่มีมอนสเตอร์ยืนรอตรงจุดที่ฮีโร่เข้าชั้น · 26 ธันวาคม 2026

- [x] ที่มา: รอบเทสเต็มของงาน 17 ข้อ `WarpHudPlayModeTests.TheHero_TakesEveryStepInTurn_AndDoesNotTremble` ล้มทั้งสองสำเนาที่จุดเดียวกัน: ฮีโร่โดนตีระหว่างที่เทสกำลังนับก้าวในดันเจี้ยน
- [x] วัดเทียบ main `c45d1a9` กับสาขา `0df1920` ด้วยการเดินแบบเดียวกัน: ชั้น 1 มีสไลม์ยืนห่างจุดเข้า 0.98 หน่วยทั้งสองเวอร์ชัน · ที่ต่างคือมอนสเตอร์ที่เคยไปเกิดหลังประตูบอสตอนนี้อยู่ในโถง (§BOSSDOOR-1226) ตัวหนึ่งจึงเดินมาเจอฮีโร่พอดีในช่วงที่เทสนับ
- [x] 📗 แผน `DUNGEON_FloorLayouts.md` ชั้น 1: "ความรู้สึก: โล่ง ปลอดภัย ไม่งง — เหมาะ Floor แรก" และวาด S ตัวแรกห่างจาก P หลายช่อง · 📙 `DungeonSpawnPointTopUpRules` เขียนกฎไว้เองว่า "Keep the entry tile clear so the player is not spawned on top of a monster" แต่เช็กเฉพาะจุดที่เติมเพิ่ม ไม่เช็กจุด S ที่วาดไว้ · 📕 ขัดกัน: ชั้น 1 / 5 / 6 / 7 / 8 มีมอนสเตอร์ห่างจุดเข้า 1.0 / 1.1 / 0.8 / 1.1 / 0.0 หน่วย
- [x] แก้: จุด S ที่ใกล้จุดเข้าน้อยกว่า 3 หน่วยถูกพักไว้เหมือนจุดอื่น มอนสเตอร์ตัวนั้นไปยืนที่ว่างไกลออกไป · วัดจากจุดที่ฮีโร่ยืนจริงตอนเข้าชั้น (`GetStandAfterAscendingToFloor`) ไม่ใช่ช่อง P
- [x] ไม่แตะ: จำนวน ชนิด และค่าของมอนสเตอร์ แผนที่ชั้น ความเร็วและระยะที่มอนสเตอร์มองเห็น
- [x] เทสนับก้าวของฮีโร่ให้มอนสเตอร์หลับก่อน เพราะคนที่โดนตีไม่ได้ก้าว · เงื่อนไขที่เทสตรวจเท่าเดิมทุกข้อ
- [x] เทสยาว `DungeonScene_FloorsSevenThroughTen` (Explicit รันแยก) ค้างที่ชั้น 9: เทสวางฮีโร่เหนือมอนสเตอร์ 0.35 หน่วยเสมอ ตัวที่ยืนชิดใต้กำแพงจึงถูกตีจากในกำแพง ซึ่ง §WALLS-1226 ห้ามแล้ว · ตอนนี้เทสเลือกข้างที่ผู้เล่นยืนได้จริง · วัดแล้วมอนสเตอร์ทั้ง 210 ตัวใน 10 ชั้นมีข้างให้ยืนตีทุกตัว
- [x] เทสใหม่: `DungeonSpawnPointTopUpRulesTests` 11 ข้อ (ทั้ง 10 ชั้นที่มอนสเตอร์ 30 ตัว) · PlayMode `DungeonScene_NobodyStandsWhereTheHeroComesIn_OnAnyFloor` ฉากดันเจี้ยนจริงครบ 10 ชั้น ใกล้สุด 3.02 หน่วย

## §LIST17-1226 · ปิดงาน 17 ข้อของ owner · 26 ธันวาคม 2026

- [x] รันครบบนสำเนา QA สองชุด: EditMode 2,434 ผ่าน 0 ไม่ผ่าน · ตัวจำลองรายได้ 2 ตัวผ่าน · PlayMode 245 จาก 245 ผ่าน (แบ่งสองครึ่งรันพร้อมกัน 116 + 129 รวมเทสยาวชั้น 7–10)
- [x] ข้อที่ล้มระหว่างทางและต้นเหตุ: `TheHero_TakesEveryStepInTurn` ล้มทั้งสองสำเนา มอนสเตอร์ยืนรอที่จุดเข้าชั้น (แก้เกม §ENTRY-1226) · เทสยาวชั้น 9 วางฮีโร่ในกำแพง (แก้เทส) · `TheApesLetter_TremblesWhereItWasPut` วัดตรงจังหวะที่ตราประทับทำให้จดหมายสั่น เพราะเครื่องช้าลงตอนรันสองชุดพร้อมกัน (แก้เทสให้รอตราประทับ จดหมายเท่าเดิม)
- [x] companyName ในคอมมิตยังเป็น `MilkyzStudio` · ไม่มีไฟล์ `Probe` ไม่มีเซฟ ไม่มี Library ในคอมมิต
- [x] รวมเข้า `main` แบบ `--no-ff` ตามคำสั่ง owner 26 ธ.ค. "งั้นแก้ให้จบเอาให้จบเทสให้จบ เทสให้ผ่านรวมเข้า Main ให้จบก่อน"
- [ ] owner ลองเล่นด้วยมือ ([รายการให้ลอง หมวด 9](../Dev/Playtest_List_2026-12-21.md))

## §SOUND1-1226 · เสียงของเกม ก้อนที่ 1: เพลงและเสียงธรรมชาติของทุกที่ · 26 ธันวาคม 2026

- [x] ที่มา: คำสั่ง owner 26 ธ.ค. "ทุกโซนอยากให้มีเสียงดนตรีบรรเลงคลิๆหมดเลย" "เหมือนเกมบอย เกมกดสมัยก่อน เป็นเสียงฟังสบายหู นุ่มๆ ฟังแล้วติดหู" "เลือกเสียงที่ไม่ผิดลิขสิทธิ์นะ" "ไม่ต้องเอาเสียงพูดของตัวละคร" "เอาทีละก้อนนะ"
- [x] 📗 แผน `FantasyMerchant_MasterPlan_v7.md` PART 5 "DLC List (เอาไว้ทำทีหลัง)": "🎵 Sound & Music | BGM + SFX ทุก action" · 📙 โค้ดเดิมมีแต่เสียงติ๊ดของตัวหนังสือ (`RetroTextBlip`) และมีหู (`AudioListener`) เฉพาะฉาก `Main` ฉากอื่นจึงเงียบสนิท · 📕 แผนให้ทำทีหลัง owner สั่งให้ทำตอนนี้ คำสั่ง owner เป็นตัวตัดสิน
- [x] ลิขสิทธิ์: เสียงทุกไฟล์สร้างจากโปรแกรมของเราเองใน `Doc/Dev/Sound` ทำนองแต่งใหม่ทั้งหมด ไม่ได้ดาวน์โหลดเสียงหรือเพลงจากที่ไหน ไม่ได้ลอกทำนองของเกมอื่น
- [x] เพลง 23 เพลง (`Assets/Resources/Sound/Tunes`): หน้าไตเติล เรื่องเล่าเปิดเกม บ้านกลางวันและกลางคืน ในบ้าน ตลาดกลางวันและกลางคืน ร้านค้า อาแปะ ช่าง ครัว หมอดู ร้านชุดแต่งงาน ป่า ทะเลสาบ คอกสัตว์ ดันเจี้ยน 4 ช่วง สู้บอส บอสบุกเมือง งานแต่งงาน · วนต่อกันโดยไม่มีรอยต่อ
- [x] เสียงบรรยากาศ 12 แบบ: ลม ใบไม้ น้ำตก ลำธาร คลื่น ฝน ฝนหนัก พายุ ลมหิมะ จิ้งหรีด ถ้ำ ไฟ · ดังตามที่ฮีโร่ยืนจริง (น้ำตกและลำธารดังขึ้นเมื่อเดินเข้าใกล้) ตามอากาศจริงของวัน และตามเวลา · ในบ้านและในร้านได้ยินฝนเบา ๆ ผ่านผนัง
- [x] เสียงสัตว์: นก 6 แบบ นกฮูก กบ นางนวล แมวน้ำ หยดน้ำในถ้ำ · สัตว์ที่เห็นในฉาก (ไก่ วัว แกะ แพะ หมู ม้า ควาย แมว หมา เป็ด กวาง ผึ้ง) ร้องจากจุดที่ยืนอยู่จริง · ฝนตกนกเงียบ ฤดูหนาวนกน้อยลง
- [x] ไฟล์ใหม่ใน `Assets/Scripts/Sound`: `SoundTable` (อ่าน `Data/Sounds.csv`) `SoundRules` (ที่ไหน เวลาไหน เล่นอะไร) `SoundReel` `SoundTurn` (เปลี่ยนเพลง) `SoundSenses` (ฮีโร่อยู่ใกล้อะไร อากาศเป็นอย่างไร) `SoundCreatures` และ `SoundHost` (ตัวเล่น อยู่ข้ามทุกฉาก) · ปรับความดังรายเสียงได้ที่ `Sounds.csv` ช่อง `Loud` · ความดังรวมยังอยู่ที่หน้า Settings เดิม
- [x] ออกจากร้านแล้วเพลงตลาดเล่นต่อจากจุดเดิม ไม่เริ่มใหม่ · โลโก้ค่ายมีเพลงสั้นของตัวเอง กดข้ามแล้วเพลงจางตาม
- [x] ไม่แตะ: ไฟล์เดิมของเกมทุกไฟล์ (ก้อนนี้เป็นไฟล์ใหม่ทั้งหมด) ฉาก เซฟ และค่าบาลานซ์
- [x] เทส: `SoundRulesTests` 145 ข้อ (ทุกแถวในตารางมีไฟล์ ทุกไฟล์มีแถว ทุกฉากมีเพลง ทุกบอสมีเสียงคำราม) · `SoundPlayModeTests` 7 ข้อในฉากจริง (เพลงของทุกฉาก หูเดียวทุกฉาก กลางคืนเปลี่ยนเพลง น้ำตกและคลื่นดังเมื่อเข้าใกล้ วนเพลงไม่มีช่องเงียบ ออกจากร้านเพลงเล่นต่อ)
- [x] รอบเต็มบนสำเนา QA: EditMode 2,579 ผ่าน 0 ไม่ผ่าน · PlayMode 252 จาก 252 ผ่าน (คอมมิต `d054639`)
- [ ] owner ฟังด้วยหู: หนูตรวจได้แค่ตัวโน้ต ความดัง และจังหวะที่เล่น ฟังไม่ได้ ([รายการให้ลอง หมวด 10](../Dev/Playtest_List_2026-12-21.md))
- [x] ก้อนที่ 2: เสียงบทพูดในหน้าต่าง ปุ่ม การต่อสู้ เสียงคำราม ฉากเปิดตัวบอส งานแต่งงาน ฉากสุ่มฮีโร่ งานฟาร์ม ตกปลา และทอง → **§SOUND2-1226**

## §SOUND2-1226 · เสียงของเกม ก้อนที่ 2: บทพูดในหน้าต่าง ปุ่ม การต่อสู้ และฉากพิเศษ · 26 ธันวาคม 2026

- [x] ที่มา: คำสั่ง owner 26 ธ.ค. "เอาแค่เวลาเป็นบทพูดที่เป็น Panel อย่ากให้เป็นเสียงปุ่มกดเกมบอยสมัยก่อน" "เวลาลงดันอยากให้มัเสียงตีมอนสเตอร์ มินิบอส" "ฉากแต่งงานก็อยสกให้มีดนตรีแต่งงาน" "ฉากเปิดตัวบอสก็อยากให้มีดนตรี เสียงคำรามของบอส" "เสียงอะไรอีกที่คุณคิดว่าควรใส่เพิ่ม ใส่ให้ครบเลยนะคะ"
- [x] 📗 แผน: `FantasyMerchant_MasterPlan_v7.md` PART 5 "🎵 Sound & Music | BGM + SFX ทุก action" · `UI_Feedback_Polish_Design_v2_2.md` "BossHeart | Pulse สีแดง + เสียงพิเศษ" · 📙 โค้ดเดิมมีเสียงเฉพาะตัวหนังสือในหน้าเรื่องเล่า ป้ายประทับในจดหมาย และสุนัขเห่า · 📕 ไม่ขัดกัน ก้อนนี้เติมเสียงให้ครบ ไม่เปลี่ยนการทำงานของระบบใด
- [x] บทพูดในหน้าต่าง: ตัวหนังสือออกทีละตัวพร้อมเสียงปุ่มเกมกดเบา ๆ (`SpokenWords`) แต่ละคนเสียงสูงต่ำต่างกัน อาแปะเสียงทุ้ม · กดเมาส์หรือปุ่มใดก็ได้ ข้อความขึ้นครบทันที · ไม่มีเสียงพูดของตัวละคร
- [x] การต่อสู้: เสียงเหวี่ยงอาวุธและเสียงโดนของฮีโร่ 7 คนต่างกัน ดังตรงจังหวะที่แสงลงบนตัวมอนสเตอร์ · มอนสเตอร์ 7 ชนิดร้องและล้มด้วยเสียงของตัวเอง · บอส 15 ตัวและอาแปะคำรามคนละเสียง · ฮีโร่เจ็บและหมดแรง · กับดัก หีบสมบัติ ประตูห้องบอส บันได
- [x] ฉากพิเศษ: เปิดตัวบอสมีเพลงและเสียงคำรามตรงจังหวะที่บอสอ้าปาก · งานแต่งงานมีเพลง ระฆังตอนจูบ และเสียงปรบมือ · ฉากสุ่มฮีโร่ได้ยินหัวใจเต้นในมือ Zincrae แล้วมีเพลงสามช่วง · ได้หัวใจบอสมีเพลงเต้น · ก่อนนอนและตอนเช้ามีเพลงสั้นกับไก่ขัน
- [x] งานประจำวัน: ขวาน จอบ พลั่ว เคียว รดน้ำ หว่านเมล็ด เก็บเกี่ยว ให้อาหารสัตว์ ลูบสัตว์ · ตกปลาตั้งแต่เหวี่ยงจนได้ปลา · กิน ดื่ม ทำอาหาร คราฟ ซ่อม อัปเกรด วางอาคารและเฟอร์นิเจอร์ · ทองเข้าออก ให้ของขวัญ ข้อความเตือน เข้าออกร้านและย้ายที่
- [x] การเดิน: เสียงฝีเท้าเบามาก ดังเฉพาะจังหวะที่ส้นเท้าแตะพื้นในภาพ (`SoundSteps`) · หญ้า ทราย ไม้ หิน หิมะ เสียงต่างกัน โดยถามจากกติกาที่ใช้วาดพื้นอยู่แล้ว · ปิดได้ด้วยการตั้ง `Loud` ของแถว `step_…` ใน `Sounds.csv` เป็น 0
- [x] ไฟ: กองไฟในแคมป์ เตาตีเหล็กที่บ้าน คบเพลิงหน้าประตู และซากที่ยังไหม้ แตกเปาะแปะเมื่อเดินเข้าใกล้ ฝนตกแล้วเบาลง · ปลดล็อกช่วงใหม่ของเกมมีเพลงสั้น
- [x] ปุ่มและหน้าต่าง: ทุกปุ่มที่กดด้วยเมาส์และทุกหน้าต่างที่เปิดปิดมีเสียงเอง ไม่ต้องแก้หน้าต่างทีละบาน (`SoundHands`)
- [x] ไฟล์ใหม่ใน `Assets/Scripts/Sound`: `SoundNames` (อะไรใช้เสียงไหน) `SoundDeeds` (คิวเสียงให้ตรงจังหวะ) `SoundWatch` (ฟังสิ่งที่เกมประกาศอยู่แล้ว) `SoundHands` `SoundSteps` `SpokenWords` · ไฟล์เดิม 29 ไฟล์แก้เฉพาะจุด เกือบทั้งหมดเป็นบรรทัดเดียวที่บอกว่าเกิดอะไรขึ้น · เสียงเก่าสามจุด (ตัวหนังสือหน้าเรื่องเล่า ป้ายประทับ สุนัขเห่า) ย้ายมาเล่นผ่านระบบเดียวกัน · ไม่แตะไฟล์ล็อก
- [x] เจอและแก้ระหว่างทำ: กด New Game หรือเล่นเซฟเก่าแล้วมีเสียงเหรียญดังเอง เพราะทองของเซฟถูกใส่กลับทีเดียว ตอนนี้เงียบตลอดที่หน้าแรกยังเปิดอยู่ · จดหมายทวงหนี้ดังซ้อนสองครั้ง แก้แล้ว · เดินผ่านประตูแล้วมีเสียงก้าวเกินมาหนึ่งครั้งทั้งที่ยังไม่ได้เดิน แก้แล้ว · ข้อความได้พลังโจมตีจากหัวใจบอสดวงแรกเคยได้เสียง "ไม่ได้" เพราะมีคำว่า first ตอนนี้นับเฉพาะประโยคที่บอกให้ทำอะไรก่อน · ขายไม่สำเร็จ กระเป๋าเต็ม และยังสลับฮีโร่ไม่ได้ เปลี่ยนเป็นเสียง "ไม่ได้"
- [x] เทส: `SoundNamesTests` 39 ข้อ · `SoundStepsTests` 8 ข้อ · `SoundDeedsPlayModeTests` 18 ข้อในฉากจริง (ลำดับเหวี่ยง→โดน→ร้อง เพลงและเสียงคำรามเปิดตัวบอส ตัวหนังสือทีละตัว ปุ่มและหน้าต่าง ทอง ฝีเท้า งาน ตกปลา แต่งงาน สุ่มฮีโร่ และเข้าแต่ละที่แล้วไม่มีเสียงแทรก)
- [x] รอบเต็มบนสำเนา QA: EditMode 2,627 ผ่าน 0 ไม่ผ่าน · PlayMode 271 จาก 271 ผ่าน (คอมมิต `4dbbb10`)
- [ ] owner ฟังด้วยหู ([รายการให้ลอง หมวด 11](../Dev/Playtest_List_2026-12-21.md))

## §WEDDINGKEY-1226 · ร้านชุดแต่งงานเปิดด้วย E เหมือนร้านอื่น · 26 ธันวาคม 2026

- [x] ที่มา: คำสั่ง owner 26 ธ.ค. "แก้ไฟล์นี้ให้กด E เหมือนร้านอื่น และเปลี่ยนชื่อเป็น "Wedding Shop" เลย" · owner อนุมัติให้แตะไฟล์ล็อก `WeddingShopNpc.cs` เฉพาะสองเรื่องนี้ ไฟล์ยังอยู่ในรายชื่อล็อกเหมือนเดิม
- [x] ปุ่มเปิดร้านเปลี่ยนจาก F เป็น E · หัวหน้าต่างเขียน "Wedding Shop" · บรรทัดใต้หัวเขียน "(E to open / ESC to close)"
- [x] ประตูออกจากร้านใช้ E อยู่แล้ว ถ้าเปลี่ยนแค่ตัวอักษร กดครั้งเดียวข้างประตูจะทั้งเปิดร้านและออกจากร้าน · ร้านนี้จึงลงทะเบียนกับ `InteractionManager` เหมือนร้านอื่น กดหนึ่งครั้งทำหนึ่งอย่าง และกด E ซ้ำตอนหน้าต่างเปิดอยู่ไม่พาออกจากร้าน
- [x] ป้าย `[E] Open shop` ขึ้นเฉพาะระยะที่กดได้จริง (เดิมป้ายขึ้นที่ 2.75 หน่วย แต่ปุ่มทำงานที่ 2.5) · ตอนหน้าต่างเปิดอยู่ไม่มีป้ายอื่นทับ เหมือนร้านอื่น
- [x] F ข้างคนขายกลับเป็นปุ่มกินอาหารตามปกติ
- [x] ไม่แตะ: ราคา รายการสินค้า การซื้อขาย กระเป๋า ระยะ 2.5 หน่วย ทางเดินของคนขาย และระบบแต่งงาน
- [x] เทสใหม่ `WeddingShopKeyPlayModeTests` 3 ข้อในห้องจริง: เปิดด้วย E และชื่อถูก · ข้างประตูกดหนึ่งครั้งทำหนึ่งอย่างตรงกับป้าย กดซ้ำไม่พาออกจากร้าน · คนขายหายไปแล้วปุ่มกลับเป็นของประตู
- [x] เดินจริงจากประตูตลาดเข้าร้าน เปิดและปิดหน้าต่าง ดูภาพที่ 1440×755, 1920×1080 และ 1200×400
- [x] รอบเต็มบนสำเนา QA: EditMode 2,627 ผ่าน 0 ไม่ผ่าน · PlayMode 273 จาก 274 ผ่านในรอบเต็ม · ข้อที่ตกคือเทสใหม่ของงานนี้เอง: วางฮีโร่ตรงจุดที่คนขายเดินมายืนพอดี เกมกันไม่ให้ยืนทับกันจึงพากลับที่เดิม (ถูกต้องแล้ว ลองวาง 660 ครั้ง ที่ว่างอยู่ได้ทุกครั้ง) · แก้ที่เทสให้คนขายหลบก่อน แล้วรันซ้ำพร้อมเทสข้างเคียง ผ่าน 14 จาก 14
- [x] เจอระหว่างตรวจ แจ้ง owner แล้ว ยังไม่แก้: ร้าน Robin (`ConstructionShopNpc.cs`) ตอน Robin เดินมาใกล้ประตู กด E ครั้งเดียวจะทั้งเปิดร้านและออกจากร้าน · บรรทัด "Your gold" ในหน้าต่างร้านชุดแต่งงานถูกแถวแรกทับ (ทองดูได้ที่มุมขวาบนของจอ) · **แก้แล้วทั้งสองจุดใน §TIDY-1226**

## §ITEMCARD-1226 · หน้าต่างรายละเอียดไอเทมเป็นตู้โชว์ · 26 ธันวาคม 2026

- [x] ที่มา: คำสั่ง owner 26 ธ.ค. "มันจะมีหน้าต่างที่กดดูรายละเอียดไอเทมอยู่ค่ะ อันนี้ออกแบบให่สวยแล้วหรือยัง และสามารถเลื่อนได้ไหม ถ้ายัง ็จัดการให้เลยนะคะ"
- [x] ของเดิม: กระดาษเปล่ากับตัวหนังสือ ไม่มีรูปของ · ลากได้อยู่แล้ว แต่รายการเลื่อนไม่ได้
- [x] ของใหม่: กรอบไม้มุมทอง ตู้กำมะหยี่มีม่านและแท่น ของยืนบนแท่น · เกรด Common ถึง Legendary มีอัญมณี ริบบิ้น และแสงคนละสี · ชื่อบนป้ายทอง จำนวนบนป้ายกระดาษ · รายละเอียดเป็นแถว ชื่อซ้าย ค่าขวา มีภาพเล็กนำ · ความทนเป็นแถบสี คำเตือนเป็นสีแดง
- [x] ข้อความชุดเดิมทุกคำ (`ItemDetailPanelUiRules` และ `FurnitureDetailPanelUiRules` ไม่ถูกแตะ) · อาหารที่เคยบอกค่าฟื้นสองครั้งเหลือครั้งเดียว · "Payback no payback" เขียนว่า "Payback none"
- [x] กระดาษยาวเท่าที่มีเรื่องให้บอก หัวหน้าต่างอยู่ที่เดิมเสมอ · ยาวเกินแล้วเลื่อนด้วยล้อเมาส์ (ชี้ตรงไหนของหน้าต่างก็ได้) ลากรายการ หรือลากแถบข้าง
- [x] ลากหน้าต่างได้จากรูป ชื่อ กรอบ และแถวที่ไม่ต้องเลื่อน · จำที่ไว้ให้ของชิ้นต่อไป
- [x] แก้ระหว่างทาง: คลิกเฟอร์นิเจอร์แล้วคลิกไอเทมในหน้าต่างของ Robin เดิมหน้าต่างไอเทมเปิดอยู่ข้างใต้มองไม่เห็น ตอนนี้บานใหม่ปิดบานเก่า
- [x] ของยืนด้วยจุดล่างสุดที่วาดจริง เพราะภาพ 92 จาก 453 ภาพมีขอบว่างข้างล่างจนดูลอย · ของที่กว้างไม่เกินแท่น
- [x] ไม่แตะ: ปุ่มที่ใช้เปิด (คลิกซ้ายในกระเป๋า คลิกขวาในร้าน) Esc ลำดับชั้นของหน้าต่าง ราคา และข้อมูลไอเทม
- [x] เทสใหม่: `ItemCardRulesTests` 10 ข้อ (ทุกไอเทม อาคาร และสัตว์ ไม่มีคำไหนหาย ทุกแถวมีภาพ) · `ItemCardPlayModeTests` 7 ข้อ (ของทุกชิ้นรวมเฟอร์นิเจอร์ 176 ชิ้นที่ 1920×1080, 1440×755 และ 1200×400 ไม่มีอะไรล้นหรือทับกัน · ลากด้วยเมาส์จริงทั้งสองบาน · เลื่อนรายการ · ปิดด้วย X · แถบความทน · เปลี่ยนขนาดจอ)
- [x] ดูภาพจริงที่สามขนาดจอ และคู่กับร้านค้า กระเป๋า และรายการของ Robin
- [x] ผลเทสรวม: เทสในโปรแกรมผ่าน 2,637 จาก 2,637 ข้อ เทสในเกมผ่าน 281 จาก 281 ข้อ (ครึ่งแรก 127 ครึ่งหลัง 154) · รอบแรกครึ่งหลังตก 3 ข้อ ทั้งสามเป็นเทสใหม่ของหน้าต่างนี้เอง เพราะหน้าต่างฉลองชนะบอสที่เทสก่อนหน้าเปิดค้างไว้มาบังเมาส์ แก้ที่เทสให้ปิดก่อนเริ่ม แล้วรันครึ่งหลังใหม่ทั้งหมด
- [x] เจอระหว่างตรวจ แจ้ง owner ในรายงาน ยังไม่แก้: ปิดร้านหรือรายการของ Robin ด้วยปุ่ม X แล้วหน้าต่างรายละเอียดยังเปิดค้าง (เป็นมาก่อน) · คำอธิบายอาคารบางหลังเป็นคำย่อจากตารางข้อมูล เช่น "demand small", "stardew plot" · **แก้แล้วใน §TIDY-1226**
- [ ] owner ดูหน้าตาและลองลาก ([รายการให้ลอง หมวด 12](../Dev/Playtest_List_2026-12-21.md))

## §LEVELUP-1226 · แสงและเสียงตอนเลเวลอัป · 26 ธันวาคม 2026

- [x] ที่มา: คำสั่ง owner 26 ธ.ค. "เรามีเอฟเฟคตอนเลเวลอัพหรือยังคะ พร้อมเสียงเลยนะ ถ้ายังไม่มีออกแบบให้ด้วยเลยนะคะ"
- [x] ของเดิม: กล่องข้อความด้านบนจอ (`HeroLevelUpToastUiRules`) กับเพลงสั้นเพลงเดียวทุกแบบ · ไม่มีภาพที่ตัวฮีโร่
- [x] แบบใหญ่ (เลเวลฮีโร่และเลเวลพ่อค้า ยาว 2.5 วินาที): วงเวทใต้เท้า ริบบิ้นแสงสองเส้นหมุนขึ้นรอบตัวตามเสียงที่ไล่สูงขึ้น ลำแสง แล้วดาวแตกเหนือหัวตรงคอร์ดของเพลง (0.47 วินาที) ฮีโร่ชูแขนสองข้าง คำว่า "LEVEL UP!" เด้งขึ้นพร้อมเลขเลเวล
- [x] แบบเล็ก (เลเวลฟาร์มและตกปลา ยาว 1.9 วินาที): วงเล็กกว่า ใบไม้หรือฟองน้ำลอยขึ้น เพลงสั้นกว่า
- [x] สี: ฮีโร่ 7 คนใช้สีเดียวกับแสงท่าตีของตัวเอง พ่อค้าเป็นทองและมีเหรียญกระเด็น ฟาร์มเขียว ตกปลาฟ้า
- [x] เสียง: `levelup` + `shine` และ `skillup` + `twinkle` สร้างจาก `Doc/Dev/Sound` · ดังพร้อมแสง ครั้งเดียว ข้อความด้านบนไม่เล่นเพลงซ้ำ
- [x] แก้ระหว่างทาง: ถ้ามีข้อความอื่นรออยู่ในคิว ข้อความเลเวลจะขึ้นหลังแสงหลายวินาทีแล้วส่งเสียงติ๊งซ้ำ · ตอนนี้เงียบถ้าแสงขึ้นไปแล้ว มีเสียงเฉพาะตอนที่แสงยังต้องรอ (`SoundWatch.Tell`)
- [x] รอให้เห็นก่อน: มีหน้าต่างเปิด นอน สรุปวัน ฉากบอส งานแต่ง สุ่มฮีโร่ หรือเพิ่งเปลี่ยนฉาก แสงจะรอจนจบแล้วค่อยขึ้น · เดินเข้าประตูก่อนดาวแตก จะเห็นอีกฝั่งหนึ่ง ไม่เห็นซ้ำสองครั้ง · เลเวลที่อ่านจากเซฟไม่ขึ้นแสง
- [x] ไม่หยุดตัวฮีโร่ เดินและสู้ได้ตลอด · มีมอนสเตอร์อยู่ใกล้ ไม่ชูแขน
- [x] คำอ่านได้ครบทุกจอ: หลบกล่องข้อความด้านบน ถ้าที่ไม่พอลงไปอยู่ใต้เท้า
- [x] ไม่แตะ: ค่า EXP ตารางเลเวล รางวัล และกล่องข้อความเดิม
- [x] เทสใหม่: `LevelUpRulesTests` (ภาพครบทุกฮีโร่ทุกสี เลขทุกเลเวลเขียนได้ จังหวะตรงกับเสียง) · `LevelUpShowPlayModeTests` 11 ข้อ (ขึ้นและหายหมด เสียงครั้งเดียวแม้ข้อความมาช้า ขึ้นพร้อมกันรวมเป็นแสงเดียว คำไม่ล้นที่ 1920×1080, 1440×755 และ 1200×400 รอหน้าต่างและกลางคืน เปลี่ยนฉาก เซฟ มอนสเตอร์ใกล้)
- [x] เมนูทดลองใน Unity: **FantasyMerchant → Debug → LEVELUP-1** กดจริงครบ 4 แบบ แสงกับเพลงขึ้น ค่า EXP ก่อนและหลังเท่ากัน (`LevelUpManualTestEditorMenu`)
- [x] ดูภาพจริงในเกม: ลานบ้าน ป่า เมืองตอนกลางคืน และดันเจี้ยน ฮีโร่ครบ 7 คน
- [x] ผลเทสรวม: เทสในเกมผ่าน 292 จาก 292 ข้อ (ครึ่งแรก 138 ครึ่งหลัง 154) บนคอมมิต `99a7fd5` · หลังเพิ่มเมนูทดลองของ Editor (`68280dd`) เทสในโปรแกรมผ่าน 2,655 จาก 2,655 ข้อ · รอบแรกครึ่งแรกตก 1 ข้อ เป็นเทสใหม่ของแสงเลเวลอัป เจอเสียงติ๊งซ้ำตอนข้อความมาช้า แก้ในโค้ดแล้วรันใหม่ทั้งหมด
- [ ] owner ดูและฟัง ([รายการให้ลอง หมวด 13](../Dev/Playtest_List_2026-12-21.md))

## §NAMES-1226 · ชื่อแทนรหัสทุกที่ที่ผู้เล่นเห็น · 26 ธันวาคม 2026

- [x] ที่มา: คำสั่ง owner 26 ธ.ค. "ทำไมอันนี้ยังเป็นรหัสอยู่เลยคะ ไม่เอารหัสค่ะ เอาเป็นชื่อสินค้าไปเลย"
- [x] ภาพที่ owner เห็นเป็นภาพร่างตอนทำงาน ไม่ใช่จอเกม · แต่ไล่ตรวจแล้วเจอรหัสในเกมจริงด้วย จึงแก้ทั้งหมด
- [x] หน้าเลือกฮีโร่ตอนเริ่มเกมและกระเป๋าฮีโร่: "(HR000)" → ชื่ออย่างเดียว · ข้อความสลับฮีโร่และผลสุ่มฮีโร่: "HR003" → ชื่อฮีโร่
- [x] แผงอาคารที่วางแล้วและหน้า Synergy: "Placed: SV003", "Hotel (SV004)" → "Café", "Hotel"
- [x] หน้าต่างให้ของขวัญ: "IronOre  x3" → "Iron Ore  x3" และมีรูปของหน้าชื่อทุกแถว
- [x] แบบแปลนของ Mik Chang และปุ่มอัปเกรดอาคารสาธารณูปโภค: "IronOre x3" → "Iron Ore x3"
- [x] ป้ายเตือน: ตลาดกลางคืน ไฟฟ้า ขยะ น้ำ ขนส่ง น้ำของฟาร์ม ยาฆ่าเชื้อรา คอกสัตว์ และหน้าต่างเปิดเฟสใหม่ ตัด "(UT001)" "(TL002)" "(AM001+)" ออก
- [x] "BossHeart" → "Boss Heart" · "MikChang" → "Mik Chang" · ข้อความกู้เงินสำเร็จไม่บอกรหัสแผนแล้ว
- [x] ข้อความเตือนบอสบุกเมืองและเมืองเสียหายแก้เป็นชื่อแล้วเช่นกัน แต่ตอนนี้เกมซ่อนแถบข้อความนั้นอยู่ (`UIManager.UpdateGlobalStatusText`)
- [x] เหลือไว้ตั้งใจ: ข้อความสำรองเมื่อข้อมูลเสียหรือไม่รู้จักของชิ้นนั้น และแผงเก่าที่ไม่มีปุ่มเปิดในเกม
- [x] เทสใหม่ `NamesNotCodesTests` 8 ข้อ: อ่านทุกประโยคในโค้ดของเกมและทุกหน้าต่างหลัก ถ้ามีรหัสโผล่จะไม่ผ่าน · ลองใส่ไฟล์เก่ากลับ 4 ไฟล์ในสำเนาทดสอบ เทสจับได้ครบทั้ง 4
- [x] เปิดแผงอาคารจริงครบ 38 แบบ หน้าต่างของขวัญ แผงสาธารณูปโภค 4 แบบ และป้ายตลาดกลางคืนในเกม ไม่พบรหัส
- [x] ผลเทสรวม: เทสในเกมผ่าน 292 จาก 292 ข้อ (ครึ่งแรก 138 ครึ่งหลัง 154) บนคอมมิต `99a7fd5` · หลังเพิ่มเมนูทดลองของ Editor (`68280dd`) เทสในโปรแกรมผ่าน 2,655 จาก 2,655 ข้อ · รอบแรกครึ่งแรกตก 1 ข้อ เป็นเทสใหม่ของแสงเลเวลอัป เจอเสียงติ๊งซ้ำตอนข้อความมาช้า แก้ในโค้ดแล้วรันใหม่ทั้งหมด
- [x] เจอระหว่างตรวจ แจ้ง owner ในรายงาน ยังไม่แก้: แผงอาคารที่วางแล้ว หัวข้อทับบรรทัดที่สองของรายละเอียด (`CommercialPadPlacedBuildingPanel` หัวข้ออยู่ที่เดิมตอนแผงถูกขยาย) · **แก้แล้วใน §TIDY-1226**

## §TIDY-1226 · แก้ 6 จุดที่เจอระหว่างตรวจ · 26 ธันวาคม 2026

- [x] ที่มา: คำสั่ง owner 26 ธ.ค. "แก้ทั้ง 6 จุดนี้ต่อเลย"
- [x] 1 แผงของอาคารที่วางแล้ว: ชื่ออยู่บนสุดบรรทัดเดียว รายละเอียดเริ่มใต้ชื่อ และไม่เขียนชื่อซ้ำ · วัดจริงครบ 38 หลัง ไม่ทับชื่อและไม่ทับปุ่ม (`CommercialPadPlacedBuildingPanelLayoutBridge`)
- [x] 2 ร้าน Robin: เดิม Robin ฟังปุ่ม E เอง ส่วนประตูรับ E จาก `InteractionManager` กดครั้งเดียวจึงได้สองอย่าง · ตอนนี้ Robin ลงชื่อกับ `InteractionManager` เหมือนร้านอื่น (ลำดับ 48) กดครั้งเดียวได้อย่างเดียว และป้ายขึ้นตรงกับที่กดได้จริง
- [x] 3 ร้านชุดแต่งงาน: แถวแรกเริ่มต่ำลง บรรทัด "Your gold" โล่ง · แก้เลขเดียวใน `WeddingShopNpc.cs` ตามที่ owner อนุญาต ไฟล์ยังล็อกเหมือนเดิม
- [x] 4 คำอธิบายอาคาร 38 หลังเป็นประโยคเต็มที่อ่านรู้เรื่อง (`BuildingDB.json`) · เขียนเฉพาะสิ่งที่เกมทำจริง เทสเทียบตัวเลขในประโยคกับตัวเลขที่เกมใช้คิด · ปุ๋ย Nano ยังเก็บ "30d" ในข้อมูล เพราะเกมนับวันจากช่องนั้น บนหน้าจอเป็น "It works for 30 days after you place it."
- [x] 5 ปิดร้านด้วย X แล้วหน้าต่างรายละเอียดปิดตาม · เจออีก 2 หน้าต่างที่เป็นแบบเดียวกันและแก้ด้วย: รายการของ Robin (Tab) และหน้าต่างอุปกรณ์ (Q)
- [x] 6 หน้าต่างทิ้งของและตู้เก็บของในบ้านมีรูปของทุกแถว · รายการเดิมกว้างกว่ากรอบ ปลายซ้ายของแถวจึงขาด แก้แล้ว
- [x] เทสใหม่: `TidyWindowsPlayModeTests` 3 ข้อ · `ConstructionShopKeyPlayModeTests` 3 ข้อ · `BuildingSentencesTests` 5 ข้อ · เพิ่มใน `WeddingShopKeyPlayModeTests` 1 ข้อ
- [x] ดูภาพจริงที่ 1920×1080 และ 1200×400: แผงอาคารที่ข้อความยาวที่สุด หน้าต่างทิ้งของ ตู้เก็บของ ร้านชุดแต่งงาน · ร้าน Robin และหน้าประตูที่ 1920×1080
- [x] เจอระหว่างเขียนคำอธิบาย แจ้ง owner ในรายงาน ยังไม่แก้ (ข้อมูลเดิมเขียนไว้ แต่โค้ดไม่ทำ จึงไม่เขียนบนหน้าจอ): ผลเรื่องพลังและความเหนื่อยของ Tavern, Restaurant, Café, Hotel, Hot Spring, Luxury Spa, Recovery Center · ของที่ Sawmill, Iron Foundry, Research Laboratory ควรผลิตเอง
- [x] เจอแบบเดียวกัน แต่ยังเขียนอยู่บนหน้ารายละเอียด: DEF ของ Arena Stadium และ Water Park, ความแรงกายของ Water Park, คริติคอลของ Haunted House · Theme Park บอกว่าทุกค่า +10% แต่เพิ่มจริงแค่พลังโจมตี (`PlayerStats.cs:64`)
- [x] เจอจากเทสชุดเต็มและแก้แล้ว: ตั้งแต่มีแสงเลเวลอัป (main `e0cee8a`) ถ้าเคยเปิดเมนู Esc แล้วหนึ่งครั้ง แสงและเพลงเลเวลอัปจะไม่ขึ้นอีกจนกว่าจะเปิดเกมใหม่ และเสียงเปิดปิดเมนูหายตั้งแต่ครั้งที่สอง · สาเหตุ: แผงของเมนูเปิดค้างไว้ตลอด ปิดเฉพาะแผ่นข้างใน เกมจึงนึกว่ายังมีหน้าต่างเปิดอยู่ · ตอนนี้ดูว่าแผ่นมองเห็นจริงไหม (`PixelUiDrag.IsUp`, `SoundHands.IsSeen`) · เทสใหม่ `AfterTheEscMenu_ItComesAsBefore`
- [x] เทส 4 ข้อที่ผลขึ้นกับลำดับการรันหรือที่ยืนของน้องหมา ตอนนี้ตั้งฉากเอง: รายการของ Robin · ต้นไม้ข้างคนขายของอีกฉาก · ฮีโร่ชิดผนังข้างน้องหมา (ลองครบ 1,007 จุดในห้อง ไม่พลาด) · หน้าต่างที่ปิดแล้ว · โค้ดเกมไม่เปลี่ยนจาก 4 ข้อนี้
- [x] เจอจากเทสชุดเต็มและแก้แล้ว: เวลาภาพกระตุก เสียงที่ค้างหลายเสียงออกตามลำดับที่จดไว้ ไม่ใช่ลำดับเวลา เสียงมอนสเตอร์ล้มจึงมาก่อนเสียงอาวุธโดน · ตอนนี้เสียงที่ถึงเวลาก่อนออกก่อนเสมอ (`SoundDeeds.Update`) · เทสใหม่ `AfterASlowFrame_TheBlowIsHeardFirst_AndThenTheCry` ตกกับโค้ดเดิมและผ่านกับโค้ดใหม่
- [x] ผลเทสรวม: เทสในโปรแกรมผ่าน 2,664 จาก 2,664 ข้อ · เทสในเกมชุดเต็มบน `6d2ffdb` ผ่าน 302 จาก 303 ข้อ ข้อที่ตกคือลำดับเสียงตอนภาพกระตุก แก้ที่ต้นเหตุแล้ว (`9d415d1`) และรันกลุ่มเสียง แสงเลเวลอัป และการลากหน้าต่างซ้ำ ผ่าน 45 จาก 45 ข้อ
- [ ] owner ลองเอง ([รายการให้ลอง หมวด 14](../Dev/Playtest_List_2026-12-21.md))

## §KEYS-1226 · หน้ารวมปุ่มลัด · 26 ธันวาคม 2026

- [x] ที่มา: คำสั่ง owner 26 ธ.ค. "เพิ่มปุ่มจัดการคีย์ลัดด้วยนะ จะได้รู้ว่า กดตัวไหน ทำอะไรบ้าง"
- [x] เปิดได้ 3 ทาง: ปุ่มรูปคีย์บอร์ดใต้แผนที่ (ข้างตำราสูตร) · ปุ่ม **K** · ปุ่ม **Shortcut Keys** ในเมนู Esc · ปิดด้วย X, Esc หรือ K · เกมหยุดรอระหว่างเปิด และลากหน้าต่างได้
- [x] เห็นครบในหน้าเดียว ไม่ต้องเลื่อน 8 หมวด: On foot · At the lake · In a story · Windows · Placing a building · With the mouse · Farm decorations · Furniture at home · ปุ่มวาดเป็นแป้นนูน เมาส์วาดเป็นรูป มีสีแดงตรงส่วนที่ต้องกด
- [x] ทุกบรรทัดมาจากการไล่โค้ดทุกจุดที่ฟังปุ่ม · ลองคลิกของในกระเป๋าจริง 7 ชิ้น ได้ผลตามที่เขียน · เจอว่าร้าน Robin ดูรายละเอียดด้วยคลิกซ้าย ส่วนร้านอื่นคลิกขวา จึงเขียนแยกกัน
- [x] หน้า Settings ยังมีรายการสั้นเหมือนเดิม เพิ่มแถว K
- [x] แก้ปุ่มที่บอกผิด: หน้ารายละเอียดเฟอร์นิเจอร์เขียนว่า "press Y to place" แต่ไม่มีโค้ดไหนฟังปุ่ม Y · ตอนนี้เป็น "Enter your house and press Tab to place it."
- [x] ภาพใหม่ใน `Ui.png`: แป้นปุ่ม คีย์บอร์ดเล็ก และเมาส์ 3 แบบ (`keys()` ใน `Doc/Dev/PixelArt/ui.py`) · ภาพเดิม 59 ชิ้นไม่เปลี่ยน
- [x] เทสใหม่ `KeysWindowTests` 4 ข้อ: ทุกปุ่มที่เกมฟังต้องอยู่บนหน้านี้ ทุกปุ่มบนหน้าต้องมีโค้ดฟังจริง รายการสั้นใน Settings ต้องตรงกัน และไม่มีประโยคไหนบอกให้กดปุ่มที่ไม่มีใครฟัง · ลองใส่ข้อผิด 3 จุดในสำเนาทดสอบ ทั้ง 4 ข้อจับได้
- [x] เทสใหม่ `KeysWindowPlayModeTests` 3 ข้อ · เทสเมนู ปุ่มใต้แผนที่ และการลากหน้าต่างรวมหน้านี้ด้วยแล้ว
- [x] หน้านี้บอกอย่างเดียว ยังเปลี่ยนปุ่มไม่ได้ เพราะแต่ละปุ่มเขียนตายตัวกระจายอยู่ราว 40 ไฟล์ รวมไฟล์ที่ล็อกไว้ 2 ไฟล์ · แจ้ง owner ในรายงาน
- [x] เจอระหว่างไล่ปุ่ม แจ้ง owner ในรายงาน ยังไม่แก้: **F** ถูกเขียนให้กินของเพิ่มเลือดด้วย แต่หาแค่ `Orange` กับ `Bread` ซึ่งกด New Game แล้วไม่มีให้ (ลองเรียกจริง เลือดไม่ขึ้น) จึงไม่เขียนบนหน้านี้ · ข้อความแนะนำบางจุดยังใช้คำย่อ RMB และ LMB
- [x] ดูภาพจริงที่ 1920×1080, 1440×755 และ 1200×400 ตัวหนังสือไม่ล้นและไม่ทับกัน · ปุ่มใต้แผนที่ดูที่บ้าน ตลาด และทะเลสาบ
- [x] ผลเทสรวม: เทสในโปรแกรมผ่าน 2,664 จาก 2,664 ข้อ · เทสในเกมชุดเต็มบน `6d2ffdb` ผ่าน 302 จาก 303 ข้อ ข้อที่ตกคือลำดับเสียงตอนภาพกระตุก แก้ที่ต้นเหตุแล้ว (`9d415d1`) และรันกลุ่มเสียง แสงเลเวลอัป และการลากหน้าต่างซ้ำ ผ่าน 45 จาก 45 ข้อ
- [ ] owner ลองเอง ([รายการให้ลอง หมวด 14](../Dev/Playtest_List_2026-12-21.md))

## §ROOM-1227 · อาคารวางทับกันไม่ได้ · 27 ธันวาคม 2026

- [x] ที่มา: คำถาม owner 26 ธ.ค. "ไม่สามารถวางอาคารพาณิชย์ซ้อนทับกันได้ใช่ไหม เช็กหน่อยค่ะ"
- [x] ตรวจจริงก่อนแก้: วางทับกันได้ · Café สองหลังจุดเดียวกัน Shopping Mall ทับสองหลังนั้น Tavern สามหลังเหลื่อมกัน Carousel บน Market Hall · ที่บ้านวางแปลงปลูกบนบ้าน โกดัง บ่อน้ำ โต๊ะคราฟ และคอกสัตว์ได้
- [x] 📗 แผน `Placement & Move System — Design/PlacementMove_Design_and_CursorPrompts.md` บรรทัด 459 "TryPlace on occupied tile → fail, stays in Inventory" และบรรทัด 520 "Occupied | มีอาคาร/แปลงปลูกอยู่" · 📙 โค้ด `BuildingPlacementMode.InTheWay` เดิมดูแค่ต้นไม้ ท่อนไม้ หิน แร่ น้ำ กำแพง และประตู · 📕 ขัดกัน จึงเป็นบั๊ก
- [x] ไฟล์ใหม่ `BuildingRoom.cs`: ทุกหลังมีที่ดินของตัวเอง (ลึกตามการ์ด กว้างตามการ์ดหรือภาพ) วางชิดได้ ทับไม่ได้ · ของในฉากมีที่ดินด้วย รวมที่ว่างหน้าประตูบ้าน โกดัง บ่อน้ำ และโต๊ะคราฟ
- [x] วางไม่ได้แล้วของไม่หาย อาคารยังอยู่ในกระเป๋า และบอกชื่อสิ่งที่ขวาง เช่น "The Tavern is in the way here"
- [x] อัปเกรดที่ต้องใช้ที่ดินมากขึ้น เช่น บ้าน 4→6→10 ช่อง ถามที่ว่างก่อน ไม่พอจะไม่เก็บทอง ปุ่มเขียน "No room to grow" และหน้าต่างบอกว่าอะไรขวาง
- [x] เจอระหว่างตรวจและแก้แล้ว: อัปเกรดเสร็จ ภาพ ตัวชน และหน้าต่างยังเป็นหลังเดิมจนกว่าจะออกจากเมืองแล้วกลับมา กดซ้ำจึงจ่ายราคาของขั้นถัดไปโดยไม่เห็น (เขียน 12,000 G แต่เก็บ 40,000 G) · เทสใหม่ตกกับโค้ดเดิม ("the small house still stands there") และผ่านกับโค้ดใหม่
- [x] โบนัสอาคารคู่กันยังทำได้ครบทุกคู่โดยไม่ต้องทับกัน · คู่เดียวที่เอื้อมไม่ถึงคือ Luxury Mansion กับ Café เพราะคฤหาสน์ลึก 10 ช่อง คู่นี้จึงเป็น 6 ช่อง คู่อื่นยัง 5 ช่องตาม `Building_Catalog_Data_Spec_v1_0.md` บรรทัด 233
- [x] เซฟเก่าที่มีอาคารทับกันอยู่: อยู่ที่เดิมทุกหลัง ไม่มีอะไรถูกย้ายหรือลบ
- [x] เทสใหม่: `BuildingRoomTests` 5 ข้อ · `BuildingRoomPlayModeTests` 5 ข้อ (ในเมือง ของประจำเมือง การวาง การอัปเกรด ที่บ้าน) · เพิ่มใน `BuildingSynergyRangeRulesTests` 1 ข้อ
- [x] ดูภาพจริง: อาคาร 12 หลังวางชิดกันที่สุดที่เกมยอม และหน้าต่างอาคารที่ 1920×1080, 1440×755, 1200×400 · ถามที่ว่างหนึ่งครั้งใช้ 0.8 มิลลิวินาที ไม่กระตุก
- [x] ผลเทสรวม: เทสในโปรแกรมผ่าน 2,670 จาก 2,670 ข้อ · เทสในเกมผ่าน 309 จาก 309 ข้อ
- [x] รอบแรกบน `bdcf7ce` ตก 2 ข้อ ทั้งคู่เป็นจุดอ่อนของตัวเทส ไม่ใช่ของเกม แก้ใน `8fbdfa4` แล้วรันครึ่งนั้นซ้ำทั้งหมด: (1) เทสเพลงกลางคืนหมุนนาฬิกาแค่เรือนเดียวจากสองเรือน พอชั่วโมงในเกมตี (ทุก 50 วินาที) เวลาจึงกลับเป็นกลางวัน · (2) เทสท่าเดินยืนไกลจุดกลางโลก (700, 900) จนเลขปัดเศษสั่น 0.0001 ซึ่งนับเป็นก้าวเดิน วัดได้ 72 จาก 3,000 ภาพ · ที่บ้านในเกม (0, 420) วัดได้ 0 จาก 3,000
- [x] เจอระหว่างตรวจ แจ้ง owner ในรายงาน ยังไม่แก้: อาคารวัดจากจุดกึ่งกลางว่าอยู่ในเขตก่อสร้างไหม หลังใหญ่ที่ริมซ้ายจึงล้ำไปบนถนนได้ · คลิกนอกเขตก่อสร้างไม่มีข้อความบอกผู้เล่น · ของแต่งฟาร์มยังวางบนอาคารหรือแปลงปลูกได้ · อาคารแถวหน้าบังท่อนล่างของแถวหลัง
- [ ] owner ลองเอง ([รายการให้ลอง หมวด 15](../Dev/Playtest_List_2026-12-21.md))

## §WARDROBE-1227 — หน้าต่างตู้เสื้อผ้าในบ้าน (27 ธันวาคม 2026 · Windows)

สาขา `feature/wardrobe-window-2026-12-27` · คอมมิต `568b482` (ภาพ) และ `cbbd64e` (โค้ดกับเทส) · คำถาม owner 26 ธ.ค. "panel ตู้เสื้อผ้า ตกแต่งออกมาสวยงามแล้วใช่ไหมคะ"

- [x] ตรวจก่อนแก้: ยังไม่สวย หน้าต่างเดิมเป็นรายการตัวหนังสือสองช่องบนพื้นสี ไม่มีภาพตู้และไม่บอกว่าของแต่ละชิ้นให้อะไร
- [x] ไฟล์ใหม่ `Assets/Scripts/UI/Wardrobe/` (`WardrobePage`, `WardrobeWords`, `WardrobePictures`) และภาพ `Wardrobe.png` จาก `Doc/Dev/PixelArt/wardrobe.py` · ซ้ายเป็นตู้ไม้เปิดบานบุกำมะหยี่แดง มีราวทองเหลือง ขวาเป็นหีบหนังของฮีโร่ ด้านล่างเป็นป้ายของชิ้นที่เลือก มีภาพใหญ่ ชื่อ ชนิด เกรด ผลที่ให้ และปุ่มเก็บหรือหยิบ
- [x] ไฟล์เดิมแก้เฉพาะจุด: `HouseWardrobePanel.cs` เพิ่ม 10 บรรทัดให้เรียกหน้าใหม่ · กฎเดิมไม่เปลี่ยน (รับเฉพาะอาวุธและชุด เก็บได้ 50 ช่อง คลิกขวาย้ายทันที เปิดได้ตั้งแต่วันที่ 7)
- [x] เจอตอนเปิดด้วยปุ่ม E จริงและแก้แล้ว: ป้าย "[E] Wardrobe" ทับหน้าต่างใหม่ เพราะป้ายอยู่ชั้นสูงกว่า · เพิ่มชื่อหน้าต่างใน `InteractionHintSuppressRules.cs` (2 บรรทัด) และเทสถามกฎนี้ด้วย
- [x] เทสใหม่ `WardrobePagePlayModeTests` 5 ข้อ: ของทุกชิ้นอยู่ถูกฝั่งและย้ายไปอีกฝั่งได้ · ของที่อัปเกรดไม่เท่ากันแยกช่องและไม่เสียเลขอัปเกรด · ตู้เต็มยังเลื่อนเห็นถึงช่องสุดท้ายและไม่รับเพิ่ม · ทุกคำพอดีช่องและไม่มีรหัส · ปิดด้วย X และอยู่ใต้กระเป๋า · `TidyWindowsPlayModeTests` ปรับตัวช่วยหาแถวให้รู้จักหน้าใหม่
- [x] ดูภาพจริง: ตู้ว่าง มีของ และเต็ม 50 ช่อง ที่ 1920×1080, 1440×755 และ 1200×400
- [x] ผลเทสรวมบน `cbbd64e`: เทสในโปรแกรมผ่าน 2,670 จาก 2,670 ข้อ · เทสในเกมผ่าน 314 จาก 314 ข้อ (ครึ่งแรก 156 ครึ่งหลัง 158)
- [ ] owner ลองเอง ([รายการให้ลอง หมวด 16](../Dev/Playtest_List_2026-12-21.md))

## §LANGUAGE-1227 — เลือกภาษาได้ 10 ภาษา (27 ธันวาคม 2026 · Windows)

สาขา `feature/ten-languages-2026-12-27` · คอมมิต `b0773e0` (ตัวอักษรและภาพลูกโลก) `6f3c840` (คำแปล) `3faffc7` (โค้ดกับเทส) `befb7cb` (ชื่อภาษาอ่านจากตาราง) `8baf0bd` `b1d9fc5` `de6602f` `d6d6c9a` `701f53e` `350d7e9` (เก็บคำ) `aa0793c` `0cb02ea` (ตัวอักษรไทย) · คำสั่ง owner 26 ธ.ค. "อยากทำภาษา อังกฤษ จีน(จีนกลาง กับจีนอะไรสักอย่างที่เค้านิยมทำกัน) ไทย เกาหลี ญี่ปุ่น สเปน รัสเซีย ดัช เยอรมัน สามารถทำให้ได้ไหมคะ เพิ่มปุ่มเลือกภาษาด้วย"

- [x] 10 ภาษา: English · จีนตัวย่อ (จีนแผ่นดินใหญ่ สิงคโปร์) · จีนตัวเต็ม (ไต้หวัน ฮ่องกง) · ไทย · เกาหลี · ญี่ปุ่น · สเปน · รัสเซีย · ดัตช์ · เยอรมัน
- [x] ปุ่มรูปลูกโลก 2 ที่: มุมขวาบนของหน้าแรก และ Esc → Settings → Language · กดแล้วเปลี่ยนทันทีทั้งเกม จำไว้หลังปิดเกม และเริ่มเกมใหม่ก็ไม่หาย · ชื่อภาษาเขียนด้วยตัวอักษรของภาษานั้นเอง
- [x] แปลเฉพาะตอนวาดตัวหนังสือ (`Assets/Scripts/UI/Language`) · โค้ด ข้อมูล กฎเกม และเซฟยังเป็นอังกฤษเหมือนเดิม · เลือก English แล้วไม่มีอะไรถูกติดเพิ่มในเกม · ข้อความที่ยังไม่มีคำแปลแสดงเป็นอังกฤษ
- [x] คำแปล 3,045 ข้อความต่อภาษา ใน 22 รายการ (`Doc/Dev/Languages/words`) · `tables.py` ตรวจและเขียนตารางให้เกม · วิธีเพิ่มและแก้อยู่ใน [README ของภาษา](../Dev/Languages/README.md)
- [x] ฟอนต์พิกเซลของเกมเพิ่มจาก 134 เป็น 340 ตัว: ไทยพร้อมสระและวรรณยุกต์ทุกตำแหน่ง (หลบก้าน ป ฝ ฟ และหางของ ช ซ ศ ส ฬ ฮ คำว่า "ฮีโร่" จึงไม่อ่านเป็น "ธีโร่") รัสเซีย และตัวมีเครื่องหมายของยุโรป · จีน เกาหลี และญี่ปุ่นใช้ฟอนต์ที่มีอยู่ในเครื่องผู้เล่น
- [x] คำที่ยาวกว่าอังกฤษ: บรรทัดชิดกันขึ้นก่อน ถ้ายังไม่พอจึงย่อตัวอักษร ไม่เล็กกว่า 11 พิกเซล · บรรทัดไทยตัดที่ท้ายคำทุกครั้ง (ก่อนแก้ 678 จาก 3,111 บรรทัดตัดกลางคำ หลังแก้ 0)
- [x] ของอย่างเดียวกันใช้ชื่อเดียวกันทุกประโยค (เช่น ผลไม้เวทมนตร์ ไม่มีที่ไหนเขียนผลไม้วิเศษ) ตามชื่อไทยของ owner ในข้อมูลไอเทม · ผู้เล่นเป็นชายหรือหญิงก็ได้ บทพูดไทยจึงเรียกว่า "นักค้าขาย" ส่วนชื่ออาชีพและไอเทมยังเป็น "พ่อค้า" · Ape กับกัปปะพูด "ข้า/เจ้า" ทุกที่
- [x] ไฟล์เดิมของเกมแก้เฉพาะจุด 14 ไฟล์ ส่วนใหญ่คือจุดที่ตัดกล่องตามความยาวของคำ และจุดวางปุ่ม · ไม่แตะไฟล์ที่ล็อกไว้
- [x] เทสใหม่ `LanguageTests` 36 ข้อ และ `LanguagePlayModeTests` 7 ข้อ · ถ้ามีไอเทม อาคาร หรือบทพูดใหม่ในข้อมูลที่ยังไม่มีคำแปลจะไม่ผ่าน · เทสทุกข้อของเกมเริ่มเป็นอังกฤษเสมอ
- [x] เทสใหม่จับบั๊กของระบบนี้ได้ 3 ตัว แก้แล้ว: ป้ายในฉากค้างภาษาเดิมเมื่อเปลี่ยนจากภาษาหนึ่งไปอีกภาษา · ปุ่ม Home บนคีย์บอร์ดถูกแปลเป็น "บ้าน" · Git บน Windows เปลี่ยนรหัสขึ้นบรรทัดในตาราง ทำให้ข้อความหลายบรรทัดหาไม่เจอ
- [x] เทสเดิม `EnglishOnlyTextTests` (ห้ามมีข้อความภาษาอื่นในโค้ด) ไม่ผ่านในรอบแรก เพราะชื่อภาษาบนปุ่มเขียนไว้ในโค้ด · ย้ายชื่อไปไว้ในตารางคำแปล (แถว `This language`) ไม่ได้แก้เทส
- [x] ดูภาพจริงทุกภาษา: หน้าแรก เมนู ตั้งค่า ปุ่มลัด กระเป๋า ร้านทุกร้าน ฮีโร่ เมือง สมุดบัญชี บทพูด เนื้อเรื่อง 6 หน้า บอส เรียกฮีโร่ งานแต่ง สรุปประจำวัน และป้ายเตือน · เปลี่ยนภาษาใช้ 0.02–0.11 วินาที และหาข้อความใหม่ใช้ 0.04 มิลลิวินาทีต่อภาพ ไม่กระตุก
- [x] ยังเป็นอังกฤษโดยตั้งใจ: ชื่อคน ชื่อเกม และคำที่วาดอยู่ในภาพ (ป้าย WORKSHOP, STORE, PHARMACY และคำว่า LEVEL UP!)
- [x] คำแปลทั้งหมดเขียนโดย AI ยังไม่มีเจ้าของภาษาตรวจ · แจ้ง owner ในรายงาน
- [x] เจอระหว่างดูภาพ แจ้ง owner ในรายงาน ยังไม่แก้ (เป็นในภาษาอังกฤษด้วย): ป้าย "Bag full!" ปุ่มสองปุ่มไม่มีคำและข้อความถูกบัง · ปุ่ม Close ของคอกสัตว์ห้อยออกนอกหน้าต่าง · หน้าต่างให้ของขวัญของ Zincrae และหน้าต่างอาคารสาธารณูปโภค บรรทัดซ้อนกัน
- [x] ผลเทสรวมบน `0cb02ea`: เทสในโปรแกรมผ่าน 2,706 จาก 2,706 ข้อ · เทสในเกมชุดเต็มผ่าน 321 จาก 321 ข้อ
- [x] คอมไพล์โค้ดแบบตัวเกมจริง (ไม่มีส่วนของ Unity Editor) ผ่าน
- [ ] owner ลองเอง ([รายการให้ลอง หมวด 17](../Dev/Playtest_List_2026-12-21.md))

## §TIDY-1227 — หน้าต่างที่ล้นและซ้อน กับการวางอาคาร (27 ธันวาคม 2026 · Windows)

สาขา `feature/tidy-windows-and-placing-2026-12-27` · คอมมิต `21cd6a9` (หน้าต่าง) `6093784` (การวาง) `fcbd3c2` (เสียงก้าวเท้า) และ `9efa730` (ภาพของสิ่งที่เพิ่งวาง) · คำสั่ง owner 27 ธ.ค. "แก้ข้อ 1 กับ 2 ก่อน แล้วตามด้วย 3 4" (ข้อ 1 หน้าต่าง · ข้อ 2 การวาง ในรายงานของวันเดียวกัน)

**หน้าต่าง**

- [x] ป้าย "Bag full!" และป้าย Boss Heart: ชื่อ ข้อความ และปุ่มมีแถวของตัวเอง ไม่บังกัน · ปุ่มมีคำครบ (Open bag (I) · Leave it · View recipe) และทำตามที่เขียน · ลองครบ 10 ภาษา
- [x] ป้ายที่ขึ้นพร้อมกันหลายป้ายเรียงต่อกัน ไม่ทับกันแม้จะลอยขึ้นด้วยความเร็วต่างกัน · กระเป๋าเต็มซ้ำใช้ป้ายใหม่แทนป้ายเดิม
- [x] หน้าต่างคอกสัตว์: ปุ่ม Close อยู่ในกรอบ และชื่อคอก "Chicken (#1)" แปลครบทุกภาษา (เดิมค้างเป็นอังกฤษ)
- [x] หน้าต่างให้ของขวัญ Zincrae: คำตอบของ Zincrae ไม่ทับรายการและปุ่มแล้ว · หน้าต่างอาคารสาธารณูปโภค: ชื่อไม่ทับรายละเอียด
- [x] ต้นเหตุร่วมที่เจอระหว่างทำ: ป้ายที่ตั้งให้ตัดคำ จะทิ้งทั้งบรรทัดถ้าตัวอักษรพิกเซลสูงเกินกล่องนิดเดียว · แก้ที่ `PixelUiInk` จุดเดียว: ถ้าขนาดที่เลือกพอดีกับกล่องแล้ว จะวาดเต็มบรรทัดเสมอ · ที่จอ 2560×1440 ได้คืนมา: ส่วนผสมของอาหาร 5 สูตร บรรทัด Active ของหน้าสลับฮีโร่ และหัวข้อช่องกรอก 4 ช่องของหน้าสร้างตัวละคร · ทุกขนาดจอ: "0/10 · Stranger" ของ Zincrae
- [x] ทัวร์ทุกหน้าต่างที่จอ 2560×1440, 1440×755 และ 1920×1080: ไม่มีคำที่ถูกตัดเหลือ

**การวาง**

- [x] ในเมือง อาคารต้องอยู่บนลานก่อสร้างทั้งหลัง เดิมดูแค่จุดกึ่งกลาง หลังใหญ่ริมซ้ายจึงล้ำขึ้นถนนได้ · หลังที่วางไว้ก่อนแล้วอยู่ที่เดิม แต่อัปเกรดให้ใหญ่จนล้ำขอบไม่ได้ และไม่เก็บทอง
- [x] คลิกนอกเขตแล้วบอกเหตุผลทุกครั้ง: "Build on the lots, to the right of the avenue" หรือ "The edge of the lots is in the way here"
- [x] **แก้คำที่เคยรายงานผิด:** §ROOM-1227 เขียนว่าภาพอาคารที่ถืออยู่เป็นสีแดงในที่ที่วางไม่ได้ แต่ในเกมจริงไม่เคยแดง เพราะ `WorldArtDresser` แต่งภาพใหม่ทุกเฟรมแล้วจำสีแดงเป็นสีเดิมของภาพ · เห็นจากภาพหน้าจอรอบนี้ แก้แล้ว (แต่งครั้งเดียวตอนยังเป็นสีของตัวเอง) และมีเทสดูสีที่วาดจริง
- [x] ของแต่งที่ฟาร์มวางทับบ้าน โกดัง บ่อน้ำ แปลงปลูก คอก และของแต่งชิ้นอื่นไม่ได้ และบอกว่าอะไรขวาง · วางหน้าประตูได้
- [x] สิ่งที่เพิ่งวาง (อาคาร อาคารสาธารณูปโภค ของแต่งฟาร์ม เฟอร์นิเจอร์) เห็นเป็นภาพจริงตั้งแต่ภาพแรก · เดิมเห็นเป็นวงกลมหรือสี่เหลี่ยมสีเปล่าได้นานถึง 0.1 วินาที เพราะ `WorldArtDresser` มองหาของใหม่ทุก 0.1 วินาที · ตอนนี้แต่งภาพทันทีที่สร้าง (`WorldArtDresser.AtOnce`)
- [x] โบนัสอาคารคู่: สองหลังที่วางชิดกัน (ห่างไม่ถึง 1 ช่อง) ได้โบนัสเสมอไม่ว่าจะใหญ่แค่ไหน · ระยะเดิม 5 ช่องจากกึ่งกลางถึงกึ่งกลางยังอยู่ · มีเทสลองทุกคู่ทุกด้าน

**เทสและสิ่งที่เจอ**

- [x] เทสใหม่ 14 ข้อ: `ItemPickupPopupUiRulesTests` 2 · `BuildingRoomTests` 3 · `BuildingSynergyRangeRulesTests` 1 · `BuildingRoomPlayModeTests` 4 · `TidyWindowsPlayModeTests` 2 (ลองทุกหน้าต่างครบ 10 ภาษา) · `SoundStepsTests` 1 · `SoundDeedsPlayModeTests` 1
- [x] โค้ดใหม่ของป้ายที่เรียงต่อกันเคยวนไม่จบจนเกมค้าง เจอในสำเนาทดสอบก่อนขึ้น main แก้แล้ว: ดันขึ้นได้ไม่เกินจำนวนป้ายที่มีอยู่
- [x] เทสในเกมรอบแรกผ่าน 325 จาก 326 ข้อ ข้อที่ไม่ผ่านคือเสียงก้าวเท้า (`TheHero_IsHeardWalking_FootByFoot`) · ต้นเหตุอยู่ในเกม ไม่ใช่ในเทส: ถ้าเครื่องสะดุดนานกว่าหนึ่งภาพของท่าเดิน ภาพที่เท้าแตะพื้นถูกข้ามไป เสียงก้าวนั้นจึงหาย · แก้ที่ `SoundSteps.Down` ให้นับเท้าที่ลงระหว่างสองภาพด้วย และเพิ่มเทสเครื่องช้า · เทสเดิมยังตรวจเหมือนเดิม แค่เดินด้วยเวลาที่สม่ำเสมอ
- [x] รอบที่สองบน `fcbd3c2` ผ่าน 326 จาก 327 ข้อ ข้อที่ไม่ผ่านคือ `AnUpgrade_NeedsRoomToGrow_AndTheBiggerHouseStandsThereAtOnce` · ต้นเหตุอยู่ในเกมอีกครั้ง คือภาพของสิ่งที่เพิ่งวางมาช้า (ข้อข้างบน) · แก้ที่เกมแล้ว และเทสเข้มขึ้น: ต้องเห็นบ้านหลังใหญ่ในภาพถัดไปเลย ไม่ใช่ในห้าภาพ
- [x] ผลเทสรวมบน `9efa730`: เทสในโปรแกรมผ่าน 2,712 จาก 2,712 ข้อ · เทสในเกมชุดเต็มผ่าน 328 จาก 328 ข้อ · คอมไพล์แบบตัวเกมจริงผ่าน
- [ ] owner ลองเอง ([รายการให้ลอง หมวด 18](../Dev/Playtest_List_2026-12-21.md))

## §PIXEL-LETTERS-1227 — ฟอนต์พิกเซลจีน ญี่ปุ่น และเกาหลี (27 ธันวาคม 2026 · Windows)

สาขา `feature/pixel-letters-2026-12-27` · `f26dc41` ไฟล์ฟอนต์และสิทธิ์การใช้งาน · `c9eabe4` การเลือกฟอนต์ การจัดบรรทัด คำแปล และเทส

- [x] ชุดกลาง 35,248 อักขระ รวมเกาหลี · ชุดเสริมสำหรับจีนตัวเต็ม 4,284 และญี่ปุ่น 4,884 อักขระ ดู [วิธีสร้างฟอนต์และลำดับการเลือก](../Dev/Languages/README.md)
- [x] สร้างตารางคำแปลจากต้นฉบับเทียบกับไฟล์เกมครบ 22 ตาราง ตรงกันเมื่อปรับรูปแบบขึ้นบรรทัดใหม่ · 3,051 ข้อความต่อภาษา ไม่มีตัวอักษรที่ขาดในชุดฟอนต์ของแต่ละภาษา
- [x] EditMode ผ่าน 2,713 ข้าม 2 · PlayMode ผ่าน 329 ข้าม 1 · ไม่พบข้อที่ล้มเหลว · EditMode ข้าม `Simulate_7_30_90_Days` และ `Stress` ตามที่กำหนดให้เรียกแยก · PlayMode ข้าม `DungeonScene_FloorsSevenThroughTen` ซึ่งต้องใช้โปรเจกต์ QA แยก · เทสภาษาใน PlayMode ผ่านครบ 9 ข้อ
- [ ] - [x] เทสป้ายบอส `ARealRaid_PutsUpOneBoard_WithoutCodeNames` ผ่านทั้ง `Main` และ `CityIndoor` ในรอบเต็มบน `c9eabe4` · รอบแบ่งชุดก่อนหน้าเคยไม่ผ่านทั้งสองฉาก ยังยืนยันสาเหตุไม่ได้
ตรวจความอ่านง่ายและการสลับภาษาด้วยตา ([หมวด 17](../Dev/Playtest_List_2026-12-21.md))
