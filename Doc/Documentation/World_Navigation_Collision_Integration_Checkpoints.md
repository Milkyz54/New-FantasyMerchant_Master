# World Navigation & Collision — Integration Checkpoints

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
> **🔧 Fix 8 — coverage audit ข้อ (1) + (2) (2026-09-13 · ไฟล์ใหม่ล้วน ไม่แก้ไฟล์ระบบเดิมแม้จุดเดียว):**
>
> **(1) NPC ร้านค้าเดินทะลุ (NC-A.5):** NPC ในร้าน (Tina / Millie / Vitra / Roy / …) ถูกสร้าง runtime โดย `ShopInteriorNpcSpawner` ซึ่งจบงานได้**หลัง**หน้าต่าง bootstrap 4 เฟรมปิดไปแล้ว · ชื่อ object เป็นชื่อคน จึงไม่เข้า whitelist `ShouldAddSolidCollider` (ไม่ขึ้นต้น `ShopArea_`, ไม่มี `CityBuilding`) → พึ่ง `WorldMovementActorColliderBridge` ทางเดียว · watcher เดียวที่มีคือ `WorldMovementPlacedContentWatchHost` ซึ่ง **rescan เฉพาะ scene Main และผูกกับจำนวนคอกปศุสัตว์** จึงไม่เคยยิงในฉากร้าน → NPC เหลือแต่ trigger interact ไม่มี solid child = `block=<none>` ทั้งที่ root มี `tag='Solid'` (บทเรียนเดียวกับ gather node ใน Fix 7: ของที่ spawn ช้าต้องมี rescan ไม่ใช่ pass เดียวจบ)
>
> **แก้:** `Assets/Scripts/World/WorldMovementActorSolidRescanRules.cs` (pure gate: `ShouldEnsureActorColliders` — scan รอบแรกของฉาก · จำนวน actor เปลี่ยน · เงียบเมื่อไม่มี actor/ไม่มีอะไรเปลี่ยน) + `Assets/Scripts/World/WorldMovementActorSolidRescanHost.cs` (rescan 1s ทุกฉากที่ NC เปิด · probe ราคาถูกด้วยจำนวน `NpcShopMerchantNpc` + `ShopNpcWander` · reset เมื่อเปลี่ยนฉาก · เรียก `EnsureAllActorColliders()` ซึ่ง idempotent อยู่แล้ว)
>
> **(2) เดินบนน้ำได้ใน Main:** `SceneSetupTool` วาง `WaterZone` ที่ **(0, 1.5)** เป็น object ระดับ root ของ Main โดยไม่ใส่ collider · ส่วน §NC-D (`LakeBridgeWalkableRules.IsInsideForestWaterLocal`) กันน้ำด้วย rect แต่ตอบเฉพาะเมื่อ `IsForestScene()` **และ** หา `WaterZone` จาก `ForestRoot` เท่านั้น → น้ำใน Main ไม่มีทั้ง collider และ rect rule = เดินทะลุ
>
> **แก้:** `Assets/Scripts/World/WorldMovementSceneWaterObstacleRules.cs` (pure: `ShouldAddWaterSolid` — ใส่ solid เฉพาะน้ำที่ rect rule **ไม่ได้**ดูแล · `ResolveSolidLocalSize` ratio 0.9 floor 0.35 ตามอาคาร) + `Assets/Scripts/World/WorldMovementSceneWaterSolidHost.cs` (rescan 1s · ข้ามน้ำที่อยู่ใต้ `ForestRoot`) · **เจตนา:** น้ำใน Forest ต้องไม่มี solid เพราะ Kappa spawn ทับผิวน้ำ — solid จะตรึง NPC ทั้งที่ rect rule กันฮีโร่อยู่แล้ว
>
> **🧪 Test (Fix 8):** `WorldMovementSceneWaterObstacleRulesTests` (6 เคส) — น้ำนอก rect rule บล็อก · น้ำใต้ ForestRoot ไม่แตะ · `SeaZone`/`House`/ว่าง/null ไม่โดน · sprite 1×1→0.9 · sprite จิ๋วได้ floor · sprite ใหญ่ไม่ถูก cap · `WorldMovementActorSolidRescanRulesTests` (5 เคส) — scan แรกของฉาก · NPC spawn ช้า · จำนวนลด · ไม่เปลี่ยน=เงียบ · ไม่มี actor=เงียบ
>
> **📋 Coverage audit ข้อ (3) — ยังไม่แตะ รอเจ้าของตัดสินใจ:** `Placed_*` marker ของอาคารที่วางเอง · ตัวเลขจริงจากโค้ด: กิ่ง `else` ใน `BuildingSystem.SpawnPlacementWorldMarker` ใช้ `Texture2D.whiteTexture` (4×4 px) @64 ppu → sprite **0.0625** local · scale = `clamp((gridW+gridH)*0.12, 0.35, 2.5)` → **ที่เห็นจริงแค่ 0.02–0.16 world unit** (เล็กกว่าฮีโร่ r=0.4 หลายเท่า) · ถ้าใส่ solid ทางปกติจะได้ floor 0.35 local × scale = **0.12–0.88 world** = กำแพงล่องหนใหญ่กว่าภาพได้ถึง ~40 เท่า → **ห้ามใส่ solid จนกว่าจะแก้ขนาด marker** · ทางแก้ที่แนะนำ: ทำแบบเดียวกับ marker AF001 (คอกสัตว์) ที่ทำถูกอยู่แล้ว คือใช้เท็กซ์เจอร์ 1×1 @ppu 1 แล้วตั้ง `localScale = (gridW, gridH)` ให้ภาพเท่ากับ footprint จริง — พอภาพตรง footprint แล้ว path เดิม (`WorldMovementObstacleColliderSizeRules` ratio 0.9) จะได้ solid ที่ถูกต้องทันทีโดยไม่ต้อง special case · **เป็นการเปลี่ยนหน้าตาอาคารทั้งเกม + แตะ `BuildingSystem.cs` จึงรอเจ้าของสั่ง** · หมายเหตุ: marker คอกสัตว์/แปลงฟาร์มตั้งใจให้เดินทับได้อยู่แล้ว (คอกมีรั้ว `PenMovementBoundary` เอง · แปลงฟาร์มต้องเดินทับตามลูปฟาร์ม)
>
> **⏳ Coverage ที่รู้แล้วว่ายังขาด (รอ log ยืนยันก่อนแก้):** object ที่มีแต่ SpriteRenderer และไม่อยู่ใน whitelist จะถูก `IsFloorDeco` จับเป็น FloorDeco = เดินทะลุ เช่น `Placed_*` (world marker ของอาคารที่วางเอง จาก `BuildingSystem.SpawnPlacementWorldMarker`) — **ยังไม่ใส่ solid** เพราะ sprite ของ marker กลุ่มนี้เล็กมาก (`Texture2D.whiteTexture` 64 ppu ≈ 0.06 unit) ถ้าใส่ตอนนี้จะได้ floor 0.35 local = กำแพงล่องหนใหญ่กว่าภาพหลายเท่า · ต้องดู `VISIBLE` log ก่อนว่าอันที่ชนจริงคือตัวไหน แล้วค่อยกำหนดขนาดให้ตรงภาพ
>
> **✅ Regression:** EditMode **1180/1180** · PlayMode **44/44** (batch mode · 2026-09-13 · หลัง Fix 8) — ยืนยัน Fix 7 ได้ **1169/1169** ตามที่คาดไว้ก่อน แล้ว Fix 8 เพิ่มอีก 11 เคสเป็น 1180 · **NC-A.6 `[E]` warp ผ่านแล้ว** (Fix 6 ยืนยัน runtime 2026-08-26)
>
> **🔧 Fix 9 — ขยาย coverage ตาม feedback runtime ของมิ้ว (2026-09-13 · หลัง NC-A.7 ผ่าน):** โจทย์: ศูนย์การค้าต้องไม่ทะลุร้าน/NPC/สิ่งปลูกสร้าง/บอสบุกเมือง · ป่า-ทะเลสาบต้องไม่ทะลุต้นไม้/หิน/บ่อน้ำ/มอนสเตอร์ · แต่ยังเดินเข้าวาร์ป-ประตูได้
>
> **(a) มอนสเตอร์ + NPC ทุกชนิดยัง spawn ช้ากว่า rescan:** probe ของ Fix 8 นับแค่ `NpcShopMerchantNpc` + `ShopNpcWander` → มอนสเตอร์ (`MonsterSpawner` สร้าง `SimpleEnemy`/`EnemyChaseAI` ระหว่างเล่น) และ Kappa ไม่ทำให้ตัวเลขเปลี่ยน → rescan ไม่ยิง → ยังทะลุ · **แก้:** ขยาย probe เป็น 6 type (`NpcShopMerchantNpc` · `ShopNpcWander` · `KappaNpc` · `EnemyChaseAI` · `SimpleEnemy` · `RaidBossEnemy`) — ยังเป็น typed search ราคาถูก ส่วน pass เต็ม (ที่ไล่ทุก GameObject หา `Pedestrian_`) ยังอยู่หลัง gate เหมือนเดิม
>
> **(b) บอสบุกเมืองเดินทะลุ:** `RaidBossEnemy` เป็น MonoBehaviour เปล่า — **ไม่อยู่ใน `EnsureAllActorColliders` และไม่อยู่ใน `IsActorRoot`** จึงไม่เคยได้ solid เลย · **แก้ (surgical บรรทัดเดียวต่อไฟล์):** `EnsureOnType<RaidBossEnemy>()` ใน `WorldMovementActorColliderBridge` + เพิ่ม `RaidBossEnemy` ใน `WorldMovementActorRootRules.IsActorRoot`
>
> **(c) สิ่งปลูกสร้างที่ผู้เล่นวาง (`Placed_*`) เดินทะลุ — ปลดล็อก coverage audit ข้อ (3):** ทำได้แล้วเพราะพบว่า marker มี **2 path คนละขนาด** — commercial pad ใช้วงกลม `MarkerWorldScale 0.5` @32 ppu = **~0.5 world** (เห็นชัด เท่าตัวฮีโร่ r=0.5) ส่วน marker ทั่วไปใน Main ใช้ `Texture2D.whiteTexture` = **0.02–0.16 world** (จุดเล็ก) · **แก้:** ไฟล์ใหม่ `WorldMovementPlacedBuildingObstacleRules` + `...SolidHost` ตัดสินจาก **ขนาดที่เรนเดอร์จริง (`SpriteRenderer.bounds`)** ไม่ใช่ชื่อ — ต่ำกว่า `MinVisibleWorldSize 0.25` ไม่ใส่ solid (กันกำแพงล่องหนตามที่เตือนไว้ในข้อ 3) · ยกเว้นคอกสัตว์ (`LivestockPenWorldSlotsController` มีรั้วเอง) และแปลงฟาร์ม (`FarmPlotWorldInteract` ต้องเดินทับ) · scan gate ด้วยจำนวน `BuildingSystem.GetPlacedBuildings()` (probe ถูกมาก) · **ผลพลอยได้:** ถ้าวันหลังแก้ marker ทั่วไปให้ใหญ่เท่า footprint จริง มันจะเริ่มบล็อกเองทันทีโดยไม่ต้องแก้กฎ
>
> **(d) วาร์ป/ประตูต้องเดินเข้าได้:** host ใหม่ทั้ง 3 ตัวใส่ guard `IsWarpWalkableObject` แล้ว — ถ้าไม่ใส่ `ReinforceWarpGateObject` จะลบ `MovementBlockCollider` ทุกรอบ tag pass แล้วกลายเป็นสร้าง-ลบวนกัน
>
> **🧪 Test (Fix 9):** `WorldMovementPlacedBuildingObstacleRulesTests` (7 เคส) — marker commercial pad บล็อก · marker จุดเล็กไม่บล็อก · คอก/แปลงฟาร์มเดินทับได้ · ชื่ออื่น/ว่าง/null ไม่โดน · marker บางแกนเดียวไม่บล็อก · ชื่อ `Placed_` ถูกจับ `GatherNode_` ไม่โดน · ขนาด solid = 0.9 ของภาพที่เห็น
>
> **🔧 Fix 10 — แก้ regression "เข้าใกล้ของที่ต้องกด [E] ไม่ได้" + เฟอร์นิเจอร์ในบ้าน + ขนาด NPC ร้าน (2026-09-13):**
>
> **(a) 🔴 บ่อน้ำ/ถังขยะเข้าใกล้ไม่ได้ (บั๊กเก่า ไม่ใช่ของ Fix 8/9):** whitelist ของ `ShouldAddSolidCollider` เป็น name-based จึงจับ **จุด interact ที่วาดเป็นจุดจิ๋ว** ไปด้วย — `WellInteract` สร้าง sprite จาก `Texture2D.whiteTexture` (4×4 px @64 ppu) = **0.06 world** แต่มี interact trigger 1.2 · พอเข้า path ปกติ floor 0.35 เลยให้ solid **0.35 world = ใหญ่กว่าภาพ ~5.6 เท่า** → กลายเป็นกำแพงล่องหนคั่นระหว่างฮีโร่กับ `[E]` ที่ตั้งใจจะกด (เติมบัวรดน้ำ · ทิ้งของ) · **แก้:** ไฟล์ใหม่ `WorldMovementSolidVisibilityRules` (`MinVisibleWorldSize 0.25` — ตัวฮีโร่กว้าง 0.5 การบล็อกอะไรที่เล็กกว่าครึ่งนั้นผู้เล่นอ่านว่า "ชนอากาศ") + guard จุดเดียวใน `WorldMovementObstacleColliderRules.EnsureSolidCollider` · **หลักการเดียวกับ Fix 9c:** ตัดสินจากขนาดที่เรนเดอร์จริง ไม่ใช่ชื่อ · ของที่ไม่มี sprite เลย (ผนัง interior, perimeter) ไม่โดนกระทบ
>
> **(b) เฟอร์นิเจอร์ในบ้านเดินทะลุ:** `HouseDecorationSystem` สร้างของชื่อ `"Placed_" + itemId` — **ชื่อเดียวกับที่ host ของ Fix 9c จับอยู่แล้ว** และ sprite เป็น ppu = ขนาดเท็กซ์เจอร์ = 1.0 local (ขนาดจริง ไม่ใช่จุด) · แต่ gate ของ host ผูกกับจำนวน `BuildingSystem.GetPlacedBuildings()` อย่างเดียว → วางเฟอร์นิเจอร์แล้วตัวเลขไม่ขยับ scan ไม่ยิง · **แก้:** รวม `HouseDecorationSystem.GetPlacedItems().Count` เข้า gate ด้วย
>
> **(c) จุดร้านค้า NPC เล็กเกิน:** `ShopInteriorNpcSpawner.AddVisual` ตรึง ppu ไว้ที่ 64 กับเท็กซ์เจอร์ 4×4 → sprite 0.06 local × scale 2.2 = **0.14 world** (จุดจิ๋ว) ทั้งที่ solid ของมัน (r=0.3 × 2.2) ใหญ่กว่าภาพ ~10 เท่า · **แก้:** ตั้ง ppu = `tex.width` ให้ sprite เป็น 1 unit ก่อน scale → NPC เต็ม 2.2 world ตามที่ตั้งใจ และ solid อยู่ในตัวพอดี (เห็นชัด · ชนได้ · ยังกด `[E]` ได้)
>
> **🧪 Test (Fix 10):** `WorldMovementSolidVisibilityRulesTests` (5 เคส) — จุดจิ๋วไม่ได้ solid · อาคารจริงยังบล็อก · ของที่ไม่มี sprite ไม่เปลี่ยนพฤติกรรม · ขนาดพอดี threshold บล็อก · บางแกนเดียวไม่บล็อก
>
> **🔧 Fix 11 — ดันเจี้ยน: ชนมอนสเตอร์ได้แล้ว (2026-09-13 · ไม่แตะ clamp เดิมแม้จุดเดียว):** กำแพง/ต้นไม้/หิน ในดันเจี้ยนบล็อกอยู่แล้วผ่าน floor grid + Ground layer · ที่ขาดคือ **มอนสเตอร์** ซึ่งไม่อยู่ในทั้งสองระบบ · **ย้ายมอนสเตอร์ไป Ground layer ไม่ได้** เพราะ `DungeonEnemyWallCollisionRules.OverlapsBlockingTerrain` overlap mask เดียวกันที่ตำแหน่งตัวเอง → มอนสเตอร์จะอ่านตัวเองเป็นกำแพงแล้วค้าง (deadlock แบบเดียวกับ Fix 4) · **แก้:** ไฟล์ใหม่ `DungeonActorBlockingRules` (pure: `Overlaps` · `ResolvePushOut` — ดันฮีโร่ออกจากตัวมอนสเตอร์ ไม่ใช่บล็อกแข็ง เพื่อให้มอนสเตอร์ที่ spawn/พุ่งทับฮีโร่ดันออกแทนที่จะขังไว้) + `DungeonActorBlockingHost` (order 210 · หลัง `DungeonFloorLayoutMovementClamp` order 200 เพื่อให้ floor grid ยังชี้ขาดเรื่องพื้นเดินได้ · rescan 0.5s · ทำงานเฉพาะ scene `Dungeon`) · **NC ยังปิดในดันเจี้ยนเหมือนเดิม** ไม่แตะสวิตช์ · วาร์ป/บันไดไม่กระทบเพราะระบบนี้ดันออกจาก "ตัวมอนสเตอร์" อย่างเดียว
>
> **🧪 Test (Fix 11):** `DungeonActorBlockingRulesTests` (5 เคส) — ฮีโร่ทับตัวมอนสเตอร์=บล็อก · อยู่ห่าง=ไม่บล็อก · ดันออกไปขอบตัวพอดีและคงทิศเดิม · ฮีโร่พ้นอยู่แล้วไม่ถูกขยับ · จุดศูนย์กลางทับกันสนิทก็ยังหลุดออกได้ (ไม่ติดตาย)
>
> **🔧 Fix 11b — วาร์ป: ออกมาแล้วเด้งไปกลางแมป (คนละระบบ แต่เจอจากรอบเทสเดียวกัน):** `ShopInteriorExitPortal.ExitToCityIndoor` และ `CityExitPortal.ExitToMain` ใช้ตำแหน่งที่จำไว้จาก NavContext ซึ่งถูก `Clear()` ทุกครั้งที่ออก → ถ้าเข้าฉากโดยไม่ได้ผ่านประตู (โหลดเซฟในร้าน · เข้าฉากตรงๆ) ค่าที่ได้คือ **`Vector3.zero` = กลางแมป** · **แก้:** ไฟล์ใหม่ `ZoneWarpReturnAnchorRules` (pure: `IsUsableReturn` ปฏิเสธค่า zero ที่แปลว่า "ไม่เคยตั้ง" · `ResolveStandingSpot` = หน้าประตู เว้น 1.5 หน่วยให้พ้น trigger ไม่งั้นเด้งเข้าร้านเดิมซ้ำ) + `ShopInteriorReturnAnchorBridge` (หาประตูของร้านนั้นเองจาก `ShopInteriorRegistry` → `TryGetShopDoorWorldPosition`) + `ZoneWarpArrivalFallbackBridge` (ฝั่ง Main ต้องรอฉากโหลดก่อนถึงจะหา `CommerceHubWarp` เจอ จึงเลื่อนไปวางตำแหน่งหลังโหลด 1 เฟรม)
>
> **🧪 Test (Fix 11b):** `ZoneWarpReturnAnchorRulesTests` (4 เคส) — ตำแหน่งที่จำไว้ถูกใช้ · ค่า zero/ไม่มี return ถูกปฏิเสธ · จุดยืนอยู่หน้าประตูตามแกน · ระยะห่างพอให้พ้น trigger
>
> **🔧 Fix 12 — 🔴 root cause ตัวจริงของ "เดินทับ NPC ในร้านได้" (2026-09-13 · บั๊กที่ปิดระบบบล็อกทั้งห้องโดยไม่มีใครรู้):** ห้องร้านถูกสร้างรอบ `ShopInteriorRoot` ที่ (0,0) ด้วย `PatrolHalfExtents (5.5, 3.5)` → ห้องจริงคือ Y ∈ [−3.5, 3.5] · แต่ `WorldMovementPlayAreaBoundsRules` เอากล่องขนาดเดียวกันไป**ตั้งศูนย์กลางที่ `PlayerSpawn (0, −2.5)`** → play area กลายเป็น Y ∈ [−6.0, **1.0**] · NPC ยืนที่ Y = 0.5 และฮีโร่ที่เดินเข้าไปหาจะข้ามเส้น Y = 1.0 → `IsOutsidePlayArea` = true ทุกตำแหน่ง (to · slideX · slideY · **รวมทั้ง from**) → `WorldMovementStuckEscapeRules.AllowMoveWhileStuck(true)` สรุปว่าฮีโร่ติดอยู่ในเนื้อวัตถุจึง **ปล่อยให้เดินทะลุทุกอย่าง** = ระบบบล็อกถูกปิดเงียบๆ เฉพาะครึ่งห้องที่มีร้านอยู่พอดี · อธิบายได้ว่าทำไม Fix 8/9/10 (ที่ทำให้ NPC มี solid จริงแล้ว) ยังไม่เห็นผล — solid มีอยู่ แต่ไม่มีใครถาม
>
> **แก้:** ไฟล์ใหม่ `ShopInteriorPlayAreaRules` (`ResolveBounds` ตั้งศูนย์กลางที่ interior root ตรงกับที่ `EnsurePatrolZone` สร้างจริง · `ContainsRoomPoint` เป็น guard) + แก้ `WorldMovementPlayAreaBoundsRules` จุดเดียวให้เรียกใช้และหา root จาก `ShopInteriorRoot`
>
> **🧪 Test (Fix 12):** `ShopInteriorPlayAreaRulesTests` (5 เคส) — ขอบเขตตรงกับห้องจริง · ครอบตำแหน่ง NPC ทั้งช่อง merchant/cashier · **regression guard: กล่องแบบเก่า (ศูนย์กลาง PlayerSpawn) ต้องกินไม่ถึงฝั่งเคาน์เตอร์** · ตามการย้าย root · นอกห้องถูกปฏิเสธ
>
> **🔧 Fix 12b — ออกจากวาร์ปแล้วต้องยืนหน้าวาร์ปนั้นเสมอ:** เปลี่ยนจาก "ใช้ตำแหน่งที่จำไว้ ถ้าเสียค่อย fallback" เป็น **"ยืนหน้าประตู/วาร์ปที่เพิ่งออกมาเสมอ"** ตามที่มิ้วสั่ง — ตำแหน่งที่จำไว้เป็นที่ไหนก็ได้ใน Main (หรือเป็น 0 ถ้าเข้าเมืองโดยไม่ผ่านวาร์ป) ซึ่งคือเหตุที่เด้งไปโผล่ที่อื่น · ฝั่ง Main ต้องรอฉากโหลดก่อนถึงจะหา `CommerceHubWarp` เจอ และมี bootstrap หลายตัวขยับผู้เล่นในเฟรมแรกๆ จึง**ใส่ตำแหน่งซ้ำ 12 เฟรม** (แพทเทิร์นเดียวกับ `ZoneWarpSpawnLateApplyBridge` ที่ใช้ 45 เฟรมอยู่แล้ว)
>
> **🔧 Fix 12c — บ่อน้ำ/ถังขยะยังเป็นจุดจิ๋ว:** `WellInteract` และ `TrashCanInteract` ตรึง ppu ไว้ที่ 64 กับ `Texture2D.whiteTexture` (4×4) → **0.06 world** อยู่ในวง trigger 1.2 · แม้ Fix 10a จะเอากำแพงล่องหนออกแล้วจนกด `[E]` ได้ แต่ภาพยังเล็กจนดูเหมือน "เข้าไปไม่ถึง" · **แก้:** ppu = ความกว้างเท็กซ์เจอร์ → ภาพ 1 หน่วย พอดีกับ trigger (solid ที่ได้ 0.9 ยังเล็กกว่า trigger จึงกด `[E]` ได้เหมือนเดิม)
>
> **⏳ ยังรอ manual runtime (ทำ automated แทนไม่ได้):** NC-A.7 (ชนต้นไม้/หิน · `[E]` chop/mine · ฟันหมดแล้วไม่มีกำแพงล่องหน) · NC-A.5 หลัง Fix 8 (ชน NPC ในร้านไม่ทะลุ · `[E]` เปิดร้านยังได้) · เดินลงน้ำใน Main ไม่ได้แล้ว หลัง Fix 8 · NC-A.1–A.4 · NC-B · NC-C · NC-D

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
| Fix 8a: rescan actor solid ทุกฉาก (`WorldMovementActorSolidRescanRules` + `...Host`) — NPC ร้านที่ spawn ช้า | [x] 2026-09-13 |
| Fix 8b: solid ให้น้ำที่ rect rule ไม่ดูแล (`WorldMovementSceneWaterObstacleRules` + `...SolidHost`) — WaterZone ใน Main | [x] 2026-09-13 |
| Manual NC-A.1–A.7 | [ ] มิ้ว re-test หลัง Fix 8 |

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
