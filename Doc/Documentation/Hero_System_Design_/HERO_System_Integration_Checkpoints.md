# ⚔️ Hero System — Integration Checkpoints
> อ้างอิง: [`Hero_System_DevPlan_v1_4.md`](Hero_System_DevPlan_v1_4.md) · [`Hero_System_Design_v1_7.md`](Hero_System_Design_v1_7.md)  
> ลำดางานรวม: [`WORK_Master_Order_After_Hero_v1_0.md`](../Ui%20polish%20and%20onboarding%20design/WORK_Master_Order_After_Hero_v1_0.md)  
> เริ่ม: 2026-05-23

---

## กฎ (บังคับทุก §)

- ระบบใหม่ → **ไฟล์ใหม่** · **ห้าม rewrite** ทั้งไฟล์
- **ห้ามแตะ frozen** (`AGENTS.md`): `GameBootstrapper`, `SaveSystem`, `LedgerSystem`, `InventorySystem`, `MarketSystem`, **`HeroRosterSystem`**, `HeroGradeExchangeSystem`, `CityFinanceSystem`
- ไฟล์เดิมที่ดีอยู่แล้ว → แตะได้เฉพาะจุดที่ checkpoint ระบุ (1–3 บรรทัด)
- EditMode test → (ถ้ามี) PlayMode verify → **STOP** ก่อน § ถัดไป

---

## สเตปทั้งหมด (ภาพรวม)

| § | DevPlan | Sprint | สถานะ | STOP หลัง |
|---|---------|--------|--------|-----------|
| **§HS1** | HS1 Data JSON | S1 | ✅ **OFFICIAL CLOSE** (2026-05-23) | parse tests ผ่าน |
| **§HS2** | HS2 Progression + Unlock | S1 | ✅ **OFFICIAL CLOSE** (2026-05-23) | Rules tests + runtime host |
| **§HS3** | HS3 Swap + cooldown | S2 | ✅ **OFFICIAL CLOSE** (2026-05-23) | swap UI EN · H/J unified · manual 2+8 |
| **§HS4** | HS4 Sit rest + food | S2 | ✅ **OFFICIAL CLOSE** (2026-05-23) | Z sit · food · vitals persist |
| **§HS5** | HS5 Inventory + wardrobe | S3 | ✅ **OFFICIAL CLOSE** (2026-05-20) | bags + wardrobe save/load · home E sign-off |
| **§HS6** | HS6 Inventory UI | S3 | ✅ **OFFICIAL CLOSE** (2026-05-23) | I grid 20 · eat · X close |
| **§HS6b** | HS6b HeroDetailPanel | S4b | ✅ **OFFICIAL CLOSE** (2026-05-23) | 3 bars real-time |
| **§HS6c** | HS6c Unified hero bag + RMB place | S3b | ✅ **OFFICIAL CLOSE** (2026-05-20) | I = hero bag · RMB place · hotfix |
| **§HS6c-ui** | HS6c UI polish | S3b | ✅ **OFFICIAL CLOSE** (2026-05-20) | HP/STA numbers · item detail name |
| **§HS7** | HS7 Hero EXP HUD | S4 | ✅ **OFFICIAL CLOSE** (2026-05-23) | bottom bar + toast |
| **§HS8** | HS8 Dungeon EXP bridge | S4 | ✅ **OFFICIAL CLOSE** (2026-05-23) | kill slime +4 EXP |
| **§HS8b** | HS8b Skill EXP | S4b | ✅ **OFFICIAL CLOSE** (2026-05-23) | farm/fish skill · lake bait hero bag |
| **§HS9** | HS9 Equipment upgrade | S5 | ✅ **OFFICIAL CLOSE** (2026-05-20) | craft · Q RO-lite · home wardrobe E |
| **§HS9b** | HS9b Durability repair + RO craft UI | S5b | ✅ **OFFICIAL CLOSE** (2026-05-20) | repair · workstation UI · tier stacks |
| **§HS10** | HS10 Zincrae friendship | S6 | ✅ **OFFICIAL CLOSE** (2026-05-23) | CityIndoor · R · save/load |
| **§HS11** | HS11 Zincrae spawn + gacha | S7 | ✅ **OFFICIAL CLOSE** (2026-05-20) | spawn/Note EN · gacha 3× · save/load |
| **§WC** | Weapon Craft By Hero v1.3 | WC | ✅ **OFFICIAL CLOSE** (2026-05-24) | §WC-A–D closed · EditMode **677** · PlayMode **44** · `WeaponCraft_ByHero_Integration_Checkpoints.md` |
| **§FC** | Food Craft & Buff v1.0 | FC | ✅ **OFFICIAL CLOSE** (2026-05-24) | §FC-A–D closed · EditMode **693** · PlayMode **44** · `FoodCraft_BuffSystem_Integration_Checkpoints.md` |
| **§HS12** | HS12 Building Dual Gate | S8 | ✅ **OFFICIAL CLOSE** (2026-05-20) | Dual Gate · right-click · Sell hero bag |
| **§MP1** | Merchant bar + hero bag Sell | MP1 | ✅ **OFFICIAL CLOSE** (2026-05-20) | Merchant bar · Shift+P · Sell I |
| **§MP4** | Merchant EXP gameplay | MP4 | ✅ **OFFICIAL CLOSE** (2026-05-24) | sell/sleep/buy/place · persist · doc `Merchant_Progression_Integration_Checkpoints.md` |
| **§MP** | Merchant Progression (รวม MP1–MP5) | MP | ✅ **OFFICIAL CLOSE** (2026-05-24) | MP3=Details bar · MP5=§HS12 Dual Gate · **718** EM · **44** PM |
| **§LU1** | Level-up toast (top only) | S8b | ✅ **OFFICIAL CLOSE** (2026-05-20) | ไม่มี popup กลางจอ · Merchant → top toast |
| **§HS13** | Hero Select + regression matrix | S9 | ✅ **OFFICIAL CLOSE** (2026-05-20) | J panel · 3s unlock popup · smoke 5 · **718** EM |

> **Merchant + Building P2:** ปิดครบแล้ว — ถัดไป **[4] UI Polish M1+** ตาม [`WORK_Master_Order_After_Hero_v1_0.md`](../Ui%20polish%20and%20onboarding%20design/WORK_Master_Order_After_Hero_v1_0.md) · P2: `Building_P2_Integration_Checkpoints.md`

---

## แมปไฟล์ DevPlan ↔ Repo (มีแล้ว / สร้างใหม่ / ห้ามแตะ)

### Data JSON

| DevPlan ไฟล์ | Repo ตอนนี้ | การทำ §HS1 |
|--------------|-------------|------------|
| `HeroProgressionData.json` | ไม่มี | **สร้างใหม่** |
| `HeroRosterData.json` | ไม่มี (มี `HeroData.csv` คนละ schema) | **สร้างใหม่** |
| `SkillProgressionData.json` | ไม่มี | **สร้างใหม่** |
| `ZincraeSpawnData.json` | ไม่มี | **สร้างใหม่** |
| `ZincraeFriendshipData.json` | ไม่มี | **สร้างใหม่** |
| `DurabilityRepairData.json` | ไม่มี | **สร้างใหม่** |
| `EquipmentUpgradeData.json` | ไม่มี | **สร้างใหม่** |
| `BuildingDB.json` | มี · ไม่มี `heroUnlockLevel` | **§HS12 เท่านั้น** — surgical field |

### Scripts — มีใน repo แล้ว (ใช้ต่อ / bridge)

| Repo (มีแล้ว) | บทบาทปัจจุบัน | แผน Hero — **ไม่แก้ไฟล์นี้** |
|---------------|----------------|---------------------------|
| `Hero/HeroRosterSystem.cs` | สลับดันเจียน · grade · save roster | ❌ **frozen** — §HS2 ใช้ `HeroUnlockStateSystem` (ยังไม่ sync กับ roster) |
| `Hero/HeroProgressionSystem.cs` | — | ✅ §HS2 |
| `Hero/HeroUnlockStateSystem.cs` | — | ✅ §HS2 |
| `Hero/HeroInstanceState.cs` | `level` field (ไม่เติบโต) | sync จาก `HeroProgressionSystem` ผ่าน bridge ทีหลัง |
| `Hero/HeroData.cs` | ScriptableObject starter | คงไว้ · อ่าน `HeroRosterData.json` คู่กัน |
| `Hero/HeroGradeExchangeSystem.cs` | BossHeart → grade | ❌ frozen · คงแยกจาก Hero Lv.1–20 |
| `UI/HeroSwapPanel.cs` | UI สลับดันเจียน | §HS3 อาจเพิ่ม bridge ไม่ rewrite panel |
| `UI/HeroManagementPanel.cs` | จัดการ roster | คงไว้ |
| `Combat/Dungeon/SimpleEnemy.cs` | `OnAnyDefeated` event | §HS8 `HeroExpDungeonKillBridge` subscribe |
| `Combat/Dungeon/DungeonSystem.cs` | จัดการ dungeon | ไม่แก้ — bridge only |
| `Farm/FarmPlotWorldInteract.cs` | ปลูก/เก็บ | §HS8b 1 hook → `FarmingSkillExpBridge` |
| `Fishing/FishingSystem.cs` | roll ปลา | §HS8b hook (อาจต้องเพิ่ม event ใน fishing catch path) |
| `Environment/NightMarketController.cs` | night market | §HS11 (ชื่อ DevPlan `NightMarketSystem` ≠ repo) |
| `City/BuildingSystem.cs` | `unlockLevel` vs `PlayerStats.Level` | §HS12 +1 บรรทัด hero gate |
| `Player/PlayerStats.cs` | Merchant-like `level` | แยกความหมาย · Hero Lv. จาก `HeroProgressionSystem` |
| `Core/GameSaveFile.cs` | `heroRosterSnapshots[].level` | §HS2 save bridge ใหม่ — **ไม่แก้** `SaveSystem` |

### Scripts — สร้างใหม่ตาม DevPlan (ยังไม่มีใน repo)

| ไฟล์ใหม่ | § |
|----------|---|
| `Hero/HeroProgressionDataCatalog.cs` | HS1 |
| `Hero/HeroProgressionRules.cs` | HS2 |
| `Hero/HeroProgressionSystem.cs` | HS2 |
| `Hero/HeroUnlockStateSystem.cs` | HS2 *(แทนแก้ HeroRosterSystem)* |
| `Hero/HeroProgressionRuntimeHost.cs` | HS2 |
| `Hero/HeroGachaRules.cs` | HS2 |
| `Hero/HeroProgressionSaveBridge.cs` | HS2 |
| `Hero/HeroSwapSystem.cs` | HS3 ✅ |
| `Hero/HeroSwapCooldownBridge.cs` | HS3 ✅ |
| `Hero/HeroSwapContextRules.cs` | HS3 ✅ |
| `UI/HeroActiveSwapPanel.cs` | HS3 ✅ |
| `Hero/HeroExpDungeonKillBridge.cs` | HS8 |
| `Hero/SkillProgressionSystem.cs` | HS8b |
| `Hero/FarmingSkillExpBridge.cs` | HS8b |
| `Hero/FishingSkillExpBridge.cs` | HS8b |
| `Hero/HeroSitRestSystem.cs` | HS4 ✅ |
| `Hero/HeroSitRestRules.cs` | HS4 ✅ |
| `Hero/HeroFoodRecoveryBridge.cs` | HS4 ✅ |
| `Hero/HeroBuildingUnlockBridge.cs` | HS12 |
| `Inventory/HeroInventorySystem.cs` | HS5 ✅ |
| `Inventory/WardrobeSystem.cs` | HS5 ✅ |
| `Inventory/HeroInventorySaveBridge.cs` | HS5 ✅ |
| `UI/HeroExpBar.cs` | HS7 |
| `UI/HeroLevelUpToastBridge.cs` | HS7 |
| `UI/HeroDetailPanel.cs` | HS6b |
| `UI/HeroSelectPanel.cs` | HS12 |
| `NPC/Zincrae*.cs` | HS10–11 |
| `Equipment/*.cs` | HS9–9b |

### Touch surgical (รอบละ §)

| ไฟล์ | § | จุดที่แตะ |
|------|---|----------|
| `BuildingDB.json` | HS12 | เพิ่ม `heroUnlockLevel` ต่อ AM |
| `City/BuildingSystem.cs` | HS12 | เช็ค `HeroProgressionSystem.GetLevel(activeId)` |
| `FarmPlotWorldInteract.cs` | HS8b | หลัง harvest/plant สำเร็จ |
| `Fishing/*.cs` | HS8b | หลัง catch สำเร็จ (หา hook จริงใน repo) |
| `UI/CraftingSetup.cs` หรือ craft UI ที่มี | HS9/9b | ปุ่ม repair/upgrade — **ไม่มี `NpcCraftPanel.cs`** |

### Tests

| ไฟล์ | § |
|------|---|
| `Assets/Tests/Editor/HeroProgressionDataLoadTests.cs` | HS1 |
| `Assets/Tests/Editor/HeroProgressionRulesTests.cs` | HS2 (+ skill ใน HS8b) |

---

## §HS1 — Data JSON + Catalog Load

**Scope:** สร้าง 7 JSON + `HeroProgressionDataCatalog` + EditMode load tests — **ไม่แตะ gameplay**

**ไฟล์ใหม่:**
- `Assets/Resources/Data/HeroProgressionData.json`
- `Assets/Resources/Data/HeroRosterData.json`
- `Assets/Resources/Data/SkillProgressionData.json`
- `Assets/Resources/Data/ZincraeSpawnData.json`
- `Assets/Resources/Data/ZincraeFriendshipData.json`
- `Assets/Resources/Data/DurabilityRepairData.json`
- `Assets/Resources/Data/EquipmentUpgradeData.json`
- `Assets/Scripts/Hero/HeroProgressionDataCatalog.cs`
- `Assets/Tests/Editor/HeroProgressionDataLoadTests.cs`

**EditMode checklist:**
- [x] โหลดทุก JSON ผ่าน `Resources.Load` ไม่ throw
- [x] `HeroRosterData` gacha_weight HR001–006 รวม = 100
- [x] `HeroProgressionData.levelThresholds` ยาว 20 · `maxLevel` = 20
- [x] `SkillProgressionData` มี farming + fishing
- [x] `ZincraeSpawnData.spawnChancePerNightMarket` ≈ 0.3
- [x] `DurabilityRepairData.repairTiers` ยาว 5

**บันทึกรัน:** `HeroProgressionDataLoadTests` **7/7** · EditMode filter HS1 · `Logs/TestResults-HS1-HeroData.xml`

**Manual / runtime:** ไม่บังคับ §HS1 (data-only)

**🎉 STOP §HS1 OFFICIAL CLOSE** → ถัดไป **§HS2** (ยังไม่เริ่ม)

---

## §HS2 — Hero EXP Rules + Unlock State + Save

**Scope:** ไฟล์ใหม่เท่านั้น · **ไม่แตะ** `HeroRosterSystem.cs` (frozen) · ใช้ `HeroUnlockStateSystem` แทน roster unlock ในแผน DevPlan

**ไฟล์ใหม่:**
- `HeroProgressionRules.cs` · `HeroGachaRules.cs`
- `HeroProgressionSystem.cs` · `HeroUnlockStateSystem.cs`
- `HeroProgressionSaveBridge.cs` · `HeroProgressionRuntimeHost.cs`
- `Assets/Tests/Editor/HeroProgressionRulesTests.cs`

**EditMode checklist:**
- [x] EXP 0→Lv.1 · 150→Lv.2 · 36500→Lv.20 (clamp)
- [x] MaxStamina Lv.1=100 · Lv.5=120 · Lv.20=195
- [x] Merchant HR000 active+unlocked · HR001–006 locked
- [x] Gacha ไม่คืนตัว unlocked · all unlocked → null
- [x] Gacha 10,000 rolls — grade + Warrior/Archer bands
- [x] Save bridge round-trip (PlayerPrefs)
- [x] Farm mock — Hero EXP ไม่เพิ่มเอง (ยังไม่มี bridge)

**บันทึกรัน:** `HeroProgressionRulesTests` **12/12** + `HeroProgressionDataLoadTests` **7/7** = **19/19** · `Logs/TestResults-HS2-Hero.xml`

**Manual Play Mode (มิ้ว ยืนยัน 2026-05-23):**
1. Play จาก `Main` · `HeroProgressionRuntimeHost` (DDOL) + 3 scripts ✅
2. EditMode **533/533** · PlayMode **44/44** ✅
3. Console **0 error** (warning font emoji / Kappa placeholder — ไม่บล็อก)

**🎉 STOP §HS2 OFFICIAL CLOSE** → ถัดไป **§HS3**

---

## §HS3 — Active Hero Swap + 10 นาที Cooldown

**Scope:** สลับ **Active Hero** (`HeroUnlockStateSystem`) · cooldown 600s · PlayerPrefs · UI ใหม่ (ไม่ rewrite `HeroSwapPanel` / frozen roster)

**ไฟล์ใหม่:**
- `HeroSwapCooldownBridge.cs` · `HeroSwapContextRules.cs` · `HeroSwapSystem.cs`
- `HeroActiveSwapPanel.cs` (UI กด `J` / `H` ผ่าน `HeroSwapUnifiedOpenBridge`)
- `HeroSwapUnifiedOpenBridge.cs` · `HeroActiveSwapUiRules.cs` · `HeroSwapPortraitSprites.cs`
- `Assets/Tests/Editor/HeroSwapSystemTests.cs`

**Touch surgical (ถ้ามี):**
- `HeroSwapCooldownHUD.cs` — subscribe event จาก `HeroSwapSystem` (แสดง MM:SS)
- `HeroProgressionRuntimeHost.cs` — โหลด cooldown ตอน boot

**EditMode checklist:**
- [x] `HeroSwapSystemTests` 6/6
- [x] Swap สำเร็จ → cooldown ~600s เริ่ม
- [x] Swap ระหว่าง cooldown / dungeon / combat → blocked
- [x] Cooldown PlayerPrefs round-trip

**บันทึกรัน:** `HeroSwapSystemTests` **6/6** · `HeroActiveSwapUiRulesTests` **2/2** · filter HS3 UI **11/11** · `Logs/TestResults-HS3-ui.xml`

**HS3.1 UI polish (2026-05-23):** hero count header · portraits · per-row **Swap** button · **`H` + `J` → same panel** (`HeroSwapUnifiedOpenBridge`) · **UI strings English**

**HS3.2 หน้าต่างใหม่ (owner 2026-12-25):** เวที + การ์ด 7 ใบ + การ์ด Zincrae · กดการ์ดคือดู กด Swap จึงสลับ · กฎและ cooldown เดิม · ปุ่มของตัวที่ล็อกพาไปที่การ์ด Zincrae แทนคำใบ้ 3 วินาทีของ §HS13

**Manual Play Mode (มิ้ว) — verified:**
- [x] **#2** Panel: count · portrait · Swap/Locked · **English** UI
- [x] **#3** Locked hero cannot swap
- [x] **#8** `H` / `J` same progression swap panel (not dungeon roster)
- [x] **#4–5** Swap HR000↔HR001 · cooldown ~10m blocked · **Shift+0** clears · quit/reload คง cooldown (2026-05-20)
- [x] **#6–7** Swap ใน dungeon / ตอนต่อสู้ → blocked (2026-05-20, ≥2 unlocked ผ่าน Shift+U / §HS11)

**Touch surgical:**
- [x] `HeroSwapCooldownHUD.cs` — subscribe `HeroSwapSystem` events
- [x] `HeroProgressionRuntimeHost.cs` — `HeroSwapCooldownBridge.LoadFromPrefs()`

**🎉 STOP §HS3 OFFICIAL CLOSE** → ถัดไป **§HS4** (Sit rest + food)

---

## §HS4 — Sit Rest (Z) + Food Recovery

**Scope:** `HeroSitRestSystem` · Z sit +15 STA / 5s · damage interrupt · food `hpBonus`/`staminaBonus` from `ItemDB.json`

**ไฟล์ใหม่:**
- `HeroSitRestRules.cs` · `HeroSitRestSystem.cs` · `HeroSitRestInputGate.cs` · `HeroSitRestRuntimeHost.cs`
- `HeroFoodRecoveryRules.cs` · `HeroFoodRecoveryBridge.cs` · `HeroFoodInventoryUseBridge.cs`
- `Assets/Tests/Editor/HeroSitRestRulesTests.cs` · `HeroSitRestSystemTests.cs` · `HeroFoodRecoveryRulesTests.cs`

**Touch surgical:**
- `PlayerCombat.cs` — skip Z attack when sit-rest owns Z
- `PlayerController.cs` — skip Z attack when sit-rest owns Z
- `InventoryPanel.cs` — Eat button + double-click for recovery food rows

**EditMode checklist:**
- [x] `HeroSitRestRulesTests` 3/3 · `HeroSitRestSystemTests` 1/1 · `HeroFoodRecoveryRulesTests` 4/4 — **8/8** (`Logs/TestResults-HS4b.xml`)
- [x] MaxStamina Lv.1/5/20 (`HeroProgressionRulesTests` — existing)

**HS4.1 polish:** Z = sit · Space = attack · numeric HP/STA · Rest label · debug food host

**HS4.2 fix:** `HeroSitRestDebugFoodGrantHost` · vitals persist via `CaptureActivePlayerBeforeSceneLoad` in `ZoneSceneTeleport` (before `LoadScene`)

**HS4.3 fix:** removed `sceneUnloaded` capture (was overwriting snapshot with new scene’s full vitals)

**Manual Play Mode (มิ้ว):**
- [x] Main · Z sit/stand · STA +15/5s · Space attack
- [x] Dungeon · Z blocked
- [x] **I** → Grilled Fish · **Eat** → HP up
- [x] Dungeon low HP/STA → Exit → Main **same numbers** (HS4.3)

**Touch surgical (HS4):**
- `PlayerStats.cs` — `ApplyRuntimeVitals`
- `PlayerCombat.cs` / `PlayerController.cs` — Space attack · Z free
- `InventoryPanel.cs` — Eat + double-click food
- `ZoneSceneTeleport.cs` — capture vitals before `LoadScene`

**UI/runtime polish:** `PlayerVitalsNumericHudBridge` · `HeroSitRestStatusHudBridge` · `HeroSitRestDebugFoodGrantHost`

**บันทึกรัน:** HS4 food/sit **9/9** · vitals persist **2/2** · มิ้ว manual A+B ผ่าน

**🎉 STOP §HS4 OFFICIAL CLOSE** → ถัดไป **§HS5**

---

## §HS5 — Hero Inventory + Wardrobe (per-hero bags)

**Scope:** `HeroInventorySystem` 20 ช่อง/ฮีโร่ · `WardrobeSystem` 50 ช่อง equipment · PlayerPrefs save (ไม่แตะ `SaveSystem` / `InventorySystem`)

**ไฟล์ใหม่:**
- `Inventory/HeroItemSlot.cs` · `HeroInventoryRules.cs` · `HeroInventorySystem.cs`
- `Inventory/WardrobeRules.cs` · `Inventory/WardrobeSystem.cs`
- `Inventory/HeroInventorySaveBridge.cs` · `HeroInventoryRuntimeHost.cs`
- `Assets/Tests/Editor/HeroInventorySystemTests.cs` · `WardrobeSystemTests.cs` · `HeroInventorySaveBridgeTests.cs`

**EditMode checklist:**
- [x] แต่ละ hero bag แยกกัน (`HeroInventorySystemTests`)
- [x] Wardrobe รับ weapon · ปฏิเสธ food (`WardrobeSystemTests`)
- [x] Save/load PlayerPrefs (`HeroInventorySaveBridgeTests`) — **4/4** · `Logs/TestResults-HS5d.xml`

**Manual Play Mode (มิ้ว) — verified (2026-05-20):**
- [x] ตู้เสื้อผ้าบ้าน — เก็บ equipment · save/load คงอยู่ (logic ปิด UI manual sign-off)

**🎉 STOP §HS5 OFFICIAL CLOSE** → ถัดไป **§HS6** Inventory UI

---

## §HS6 — Hero Bag Grid UI (กด I)

**Scope:** `HeroActiveInventoryPanel` 5×4 grid · icon per slot · double-click eat from hero bag · **I** ไม่เปิด merchant list แล้ว

**ไฟล์ใหม่:**
- `UI/HeroActiveInventoryPanel.cs` · `HeroInventoryPanelUiRules.cs` · `HeroInventoryPanelOpenBridge.cs`
- `Hero/HeroFoodHeroBagRecoveryBridge.cs` · `Hero/HeroInventoryDebugGrantHost.cs`
- `HeroInventoryPanelUiRulesTests.cs`

**Touch surgical:**
- `InventoryPanel.cs` — `I` → `HeroInventoryPanelOpenBridge.ToggleHeroBagPanel()`

**EditMode checklist:**
- [x] `HeroInventoryPanelUiRulesTests` 2/2 (+ HS5 regress **5/5**) · `Logs/TestResults-HS6b.xml`

**HS6.1:** ปุ่ม **X** มุมขวาบน header

**Manual Play Mode (มิ้ว) — verified:**
- [x] กด **I** → grid 20 ช่อง + ไอคอน
- [x] Double-click food → HP/STA ขึ้น
- [x] **I** / **ESC** ปิด
- [x] ปุ่ม **X** ปิด (HS6.1)

**🎉 STOP §HS6 OFFICIAL CLOSE** → ถัดไป **§HS6b** HeroDetailPanel

---

## §HS6b — Hero Detail Panel (ปุ่ม Character Details)

> **25 ธ.ค. 2026 (owner):** หน้านี้ออกแบบใหม่และปุ่มเปลี่ยนชื่อเป็น **Achievements** · สีของแถบ MAX และการอัปเดตสดเหมือนเดิม · เกมหยุดระหว่างเปิด · รายละเอียดใน `Doc/Dev/Weather_Economy_Handoff_2026-12-21.md` · บันทึกด้านล่างคือของเดิมตอนปิดงาน

**Scope:** ปุ่ม **Character Details** ใน hero bag · แถบ Hero Level (ทอง) · Farming (เขียว) · Fishing (ฟ้า) · MAX · real-time · ESC/X ปิด

**ไฟล์ใหม่:**
- `UI/HeroDetailPanel.cs` · `HeroDetailPanelUiRules.cs` · `HeroDetailPanelOpenBridge.cs`
- `Hero/SkillProgressionRules.cs` · `SkillProgressionSystem.cs` · `SkillProgressionSaveBridge.cs` · `SkillProgressionRuntimeHost.cs`
- `HeroDetailPanelUiRulesTests.cs` · `SkillProgressionRulesTests.cs`

**Touch surgical:**
- `HeroActiveInventoryPanel.cs` — ปุ่ม **Character Details** → `HeroDetailPanelOpenBridge.Toggle()`
- `HeroInventoryDebugGrantHost.cs` — sample farming 180 / fishing 7 EXP (debug bars)

**EditMode checklist:**
- [x] `HeroDetailPanelUiRulesTests` 5/5
- [x] `SkillProgressionRulesTests` 3/3
- [x] HS6 regress `HeroInventoryPanelUiRulesTests` 2/2 · EditMode **566** · PlayMode **44**

**Manual Play Mode (มิ้ว) — verified:**
- [x] กด **I** → **Character Details** → panel เปิด 3 แถบ (ทอง / เขียว / ฟ้า)
- [x] Farming Lv.2 / Fishing Lv.1 (debug) · ไม่มี debug → 0 ผ่าน
- [x] **Character Details** / **ESC** / **X** ปิด
- [x] ปิด bag **I** → detail ปิดตาม
- [x] สลับ hero **J** → detail แสดง hero ใหม่

**🎉 STOP §HS6b OFFICIAL CLOSE** → **§HS6c** Unified hero bag

---

## §HS6c — Unified Hero Bag + Right-Click Placement

**Scope:** กด **I** = กระเป๋าฮีโร่ที่ active เท่านั้น (ไม่เปิด merchant `InventoryPanel`) · ซื้อของ/อาคาร → hero bag · วางแปลง/อาคาร/สวนสนุก = **คลิกขวา** ช่องใน bag แล้ว **คลิกขวา** ยืนยันตำแหน่ง · คลังรวมตามดีไซน์ → ตู้เสื้อผ้าบ้าน (§HS5)

**ไฟล์ใหม่:**
- `Inventory/HeroInventoryNpcShopGrantBridge.cs` · `HeroInventoryLegacyMerchantMigrateBridge.cs`
- `Inventory/HeroBagPlacementRules.cs`
- `City/BuildingPlacementHeroBagBridge.cs`
- `UI/HeroBagRightClickPlacementBridge.cs`
- `Farm/FarmPlotHeroBagBridge.cs`
- `Utilities/UtilityBlueprintHeroBagConsumeBridge.cs`
- `Tests/Editor/HeroBagPlacementRulesTests.cs`

**แตะเดิม (จุดเดียว):** `HeroInventoryPanelOpenBridge` · `HeroActiveInventoryPanel` (RMB + hint) · `BuildingPlacementMode` (hero stock + RMB confirm) · `NpcShopSystem.TryPurchaseItem` · `BuildingSystem.TryBuyFromNpc` · `MikChangShopInventoryBridge` · `FarmPlotWorldInteract` (plant/harvest)

**EditMode checklist:**
- [x] `HeroBagPlacementRulesTests` 2/2 (`FP001` eligible) · EditMode **586** pass

**Manual Play Mode (มิ้ว) — verified:**
- [x] กด **I** → เฉพาะ **Hero Bag**
- [x] ซื้อเมล็ด/แปลง/อาคาร → hero bag
- [x] **คลิกขวา** token → ghost → **คลิกขวา** วาง
- [x] Double-click อาหาร · detail · X/ESC (§HS6 regress)
- [x] ปลูกถึงเก็บเกี่ยว → Hero EXP ไม่ขึ้น (ถูกต้องจน §HS8b)

**HS6c hotfix (2026-05-20) — hero bag consumables:**
- [x] รดน้ำแปลง (WateringCan ใน hero bag) · `FarmPlotHeroBagBridge.CountItem`
- [x] Warehouse **Add** สัตว์เข้าคอก · `AnimalFarmHeroBagBridge`
- [x] สรุปผลรายวัน (`SleepPanel`) นับ hero bag + ledger · `DailySummaryHeroBagSnapshotBridge`
- [x] ปลูก/เก็บเกี่ยว → ของเข้า hero bag
- [x] รดน้ำ · คอก · สรุปรายวัน · HP/STA โซน · I เฉพาะ hero bag

**🎉 STOP §HS6c OFFICIAL CLOSE** → **§HS6c-ui** polish

---

## §HS6c-ui — Vitals numbers + Item detail names

**Scope:** ForestZone/CityIndoor HP/STA แสดง `current/max` · คลิกซ้าย hero bag → ชื่อไอเทม + รายละเอียด (BuildingDB / livestock)

**ไฟล์ใหม่:** `ItemDetailPanelDisplayResolver.cs`

**แตะเดิม:** `PlayerVitalsNumericHudBridge.BindGlobalHudLabels` · `ItemDetailPanelUiRules` (delegate)

**EditMode:** `ItemDetailPanelUiRulesTests` + UT002 title test

**Manual (มิ้ว) — verified:**
- [x] ForestZone / CityIndoor → HP/STA มีตัวเลข `current/max` ข้างหลอด
- [x] Hero bag → คลิก UT002/FP001/อาคาร → ชื่อ EN + รายละเอียด

**🎉 STOP §HS6c-ui OFFICIAL CLOSE** → **§HS8b**

---

## §HS8b — Farming / Fishing Skill EXP

**Scope:** ปลูก/เก็บเกี่ยว → **Farming Skill EXP** (ไม่ Hero EXP) · ตกปลา → **Fishing Skill EXP** · Lv.15 ×1.15 · toast + Character Details

**ไฟล์ใหม่ (ทำในรอบนี้):**
- `Hero/FarmingSkillExpRules.cs` · `FarmingSkillExpBridge.cs`
- `Hero/FishingSkillExpRules.cs` · `FishingSkillExpBridge.cs`
- `Tests/Editor/FarmingSkillExpRulesTests.cs` · `FishingSkillExpRulesTests.cs` · `SkillProgressionSystemExpTests.cs`

**Touch surgical:** `FarmPlotWorldInteract.cs` (plant/harvest) · `FishingLakePlaySession.cs` (after catch)

**EditMode:**
- [x] `FarmingSkillExpRulesTests` 3/3 · `FishingSkillExpRulesTests` 2/2 · `SkillProgressionSystemExpTests` 2/2
- [x] `SkillProgressionRulesTests` (HS6b) · EditMode **596** pass

**Manual (มิ้ว) — verified:**
- [x] ปลูก → +3 Farming · Hero EXP ไม่ขึ้น
- [x] เก็บเกี่ยว · toast Farming Skill
- [x] detail ชื่อ EN (§HS6c-ui regress)

**HS8b hotfix — Lake bait/fish hero bag:**
- `FishingBaitHeroBagBridge` · `FishingCatchHeroBagBridge`
- [x] ซื้อเหยื่อ Noland → กด **I** เห็นเหยื่อ → **F** ตกปลาได้ · ปลาเข้า hero bag · Fishing EXP +5 · Hero EXP ไม่ขึ้นจากตกปลา (ถูกต้อง)

**🎉 STOP §HS8b OFFICIAL CLOSE** (2026-05-23) → **§HS9**

---

## §HS9 — Equipment Upgrade (+0 → +5)

**Scope:** อัปเกรดอาวุธ/เกราะใน **Wardrobe** ที่ NPC คราฟ · Gold ผ่าน `LedgerSystem` · tier ติด `itemId` · combat bonus จาก tier

**ไฟล์ใหม่:**
- `Equipment/EquipmentUpgradeRules.cs` · `EquipmentUpgradeTierStore.cs` · `EquipmentUpgradeSystem.cs` · `EquipmentUpgradeSaveBridge.cs`
- `Equipment/EquipmentUpgradeCombatBonusBridge.cs` · `EquipmentUpgradeRuntimeHost.cs`
- `UI/NpcCraftUnifiedPanel.cs` · `NpcCraftUnifiedPanelContentBridge.cs` · `CraftingStationUnifiedInteraction.cs` · `CraftingStationUnifiedBinder.cs`
- `UI/NpcCraftUpgradePanel.cs` (legacy · superseded by unified Upgrade tab) · `EquipmentUpgradeUiRules.cs`
- `Tests/Editor/EquipmentUpgradeRulesTests.cs` · `EquipmentUpgradeSystemTests.cs`

**Touch surgical:** ไม่แก้ `LedgerSystem` / `WardrobeSystem` core — bridge คำนวณ bonus จาก tier · `EquipmentSystem` เฉพาะ `RegisterInstanceForEditModeTests()` + `OnDestroy` clear `Instance` (EditMode)

**EditMode checklist:**
- [x] `EquipmentUpgradeRulesTests` · `EquipmentUpgradeSystemTests`
- [x] `EquipmentWardrobeEquipBridgeTests` (2/2) · `EquipmentHeroBagEquipBridgeTests` (2/2)
- [x] `NpcCraftUnifiedPanelCraftBridgeTests` (1/1)
- [x] `HouseWardrobeTransferBridgeTests` · `HouseWardrobePanelListBridgeTests`
- [x] `EquipmentCharacterPanelStatsBridgeTests` (2) · `HouseWardrobeDepositOnlySaveMigrationBridgeTests` (1)
- [x] `HeroProgressionDataLoadTests.EquipmentUpgradeData_HasFiveGoldSteps`
- [x] EditMode full regression **616/616** (2026-05-20) · PlayMode **44/44**

**Editor debug (Play Mode เท่านั้น):**
- **Shift+W** — วัตถุดิบคราฟอาวุธ/เกราะ → merchant bag (`EditorPlayWeaponCraftGrant`)
- **Shift+G** — Gold · **F8** — วัตถุดิบคราฟทั่วไป (`TestItemGranter`)

**Equipment (Q) + home wardrobe (2026-05-23 UX):**
- คราฟอาวุธ/เกราะ → **hero bag (I)** · **Q** สวมจากกระเป๋า · ตู้เสื้อผ้าในบ้าน (ม่วง **WARDROBE E**) ฝาก/ถอน RMB
- ใหม่: `EquipmentHeroBagEquipBridge` · `EquipmentPanelHeroBagListBridge` · `HouseWardrobePanel` · `HouseWardrobeTransferBridge` · `HouseInteriorDefaultWardrobeBootstrap`
- Touch: `HeroInventoryRules` (รับ weapon/armor) · `NpcCraftUnifiedPanelCraftBridge` · `EquipmentPanel.cs` · `EquipmentUpgradeItemResolveBridge`

**§HS9-UI Phase A — RO-lite Q panel (2026-05-20):**
- `EquipmentCharacterPanel.cs` (~440×540, ขนาดใกล้ RO) · ช่อง Weapon/Armor · preview ฮีโร่กลาง · ATK/DEF · รายการ hero bag (I)
- `EquipmentCharacterPanelLayoutRules` · `EquipmentCharacterPanelStatsBridge` · `EquipmentCharacterPanelPreviewBridge`
- Legacy `EquipmentPanel` ไม่เปิดเมื่อมี `__EquipmentCharacterPanelHost` (fallback คงไว้)
- EditMode: `EquipmentCharacterPanelStatsBridgeTests` (2) · `HouseWardrobeDepositOnlySaveMigrationBridgeTests` (1)
- Q panel: `EquipmentCharacterPanelDurabilityBridge` — แถบ durability อาวุธ/เกราะที่สวม + ตัวเลข current/max (§HS9b)
- `HouseWardrobeDepositOnlySaveMigrationBridge` — ล้างของเก่าใน PlayerPrefs ที่เคย craft/auto ใส่ตู้ (ตู้ว่างจนกว่าผู้เล่น RMB ฝากเอง)

**Manual (มิ้ว) — verified (2026-05-20):**
- [x] **Shift+W** → กด **I** เห็น SteelBar / WoodLog / SilverOre / Crystal
- [x] ยืนใกล้ CraftingStation (Main) · กด **H** → **Crafting Station** panel (ไม่เปิด Hero panel)
- [x] แท็บ **Food** · **Weapons / Gear** · **Upgrade** ในหน้าต่างเดียว
- [x] คราฟ SteelSword → กด **I** เห็นในกระเป๋า · แท็บ Upgrade อัป +0→+5 (จากกระเป๋าหรือตู้ในบ้าน)
- [x] Preview ATK/DEF before/after ถูก · ยืนยัน → Gold หัก · ชื่อ `+N`
- [x] Tier 5 → ปุ่ม disabled · equip แล้ว combat bonus ตาม tier
- [x] Save/load เกม → tier ยังอยู่
- [x] เข้าบ้าน → **WARDROBE (E)** · เปิดครั้งแรกตู้ขวา **ว่าง** (`Stored: 0`) · RMB ฝาก/ถอน
- [x] กด **Q** → RO-lite · Equip/RMB · ถอดช่อง → รายการ `Steel Sword +5 ×1 [ATK …]` + ปุ่ม **Equip**
- [x] กด **I** · RMB สวมอาวุธจากกระเป๋าได้
- [x] Save/load → tier + ของในตู้ + กระเป๋ายังอยู่

**🎉 STOP §HS9 OFFICIAL CLOSE** (2026-05-20) → **§HS9b**

---

## §HS9b — Durability Repair + RO Craft Workstation UI

**Scope:** ซ่อม durability อาวุธ/เกราะ · UI แบบ RO (รายการซ้าย + รายละเอียดขวา) สำหรับ Craft / Refine / Repair

**ไฟล์ใหม่ (logic):**
- `Equipment/EquipmentDurabilityRules.cs` · `EquipmentDurabilityStore.cs` · `EquipmentDurabilitySaveBridge.cs`
- `Equipment/DurabilityRepairSystem.cs` · `DurabilityRepairMaterialBridge.cs` · `DurabilityRepairRuntimeHost.cs`
- `Core/GameSaveHeroEquipmentWireBridge.cs` · `Equipment/EquipmentEquippedRestoreBridge.cs` (hero bag · tier · durability · equipped → `GameSaveFile`)
- `Tools/EditorPlayEquipmentWearGrant.cs` (Shift+D สึกหรอ — equipped ก่อน แล้วค่อย hero bag)

**ไฟล์ใหม่ (UI):**
- `UI/NpcCraftWorkstationPanel.cs` · `NpcCraftWorkstationDetailBridge.cs` · `NpcCraftWorkstationLayoutRules.cs` · `NpcCraftWorkstationTab.cs`
- `UI/NpcCraftWorkstationRefineListBridge.cs` · `NpcCraftWorkstationCompareLayoutBridge.cs`
- `UI/HeroInventorySlotTierLabelBridge.cs` · `Inventory/HeroInventoryGearTierStackRules.cs` · `Inventory/HeroInventorySaveTierLegacyBridge.cs`
- `Equipment/EquipmentStackSelectionKey.cs` · `Equipment/EquipmentUpgradeSlotBridge.cs`

**Touch surgical:**
- `CraftingStationUnifiedInteraction.cs` — เปิด `NpcCraftWorkstationPanel` แทน unified list เดิม
- `RuntimeEconomyHudStrip.cs` · `EditorPlayWeaponCraftGrant.cs` (+ StoneOre) · `ItemDB.json` (+ StoneOre row)
- `NpcCraftUnifiedPanel` คงเป็น fallback (ไม่ลบ)
- `GameSaveFile.cs` · `SaveSystem.cs` (2 จุด capture/apply) · `SleepMainSaveInvoker` · `PauseMenuSetup` — hero equipment snapshot
- `NpcCraftWorkstationLayoutRules` · `EquipmentCharacterPanelLayoutRules` · `EquipmentCharacterPanelStatsBridge` · `ItemDetailPanelDisplayResolver`
- `Economy/EquipmentSystem.cs` — `ReleaseEquippedSlot` (hero-bag equip path)
- `HeroItemSlot.upgradeTier` · `HeroInventorySystem` / `WardrobeSystem` / `HeroInventorySaveBridge` (v2 tiers)
- `EquipmentHeroBagEquipBridge` · `HouseWardrobeTransferBridge` · `EquipmentPanelHeroBagListBridge`

**EditMode checklist:**
- [x] `EquipmentDurabilityRulesTests` (2) · `DurabilityRepairSystemTests` (2)
- [x] `GameSaveHeroEquipmentWireBridgeTests`
- [x] `HeroInventorySystemTests` — gear stacks separate by tier
- [x] EditMode **622/622**
- [x] PlayMode **44/44**

**Manual (มิ้ว) — verified 2026-05-20:**
- [x] **H** → RO UI · แท็บ Food/Gear/Refine/Repair · รายการซ้ายเห็นชื่อชัด
- [x] **H / Gear** · **H / Food** — Materials/Output ไม่ซ้อนแบนเนอร์/รายการ
- [x] **H / Refine** — สถานะใต้ปุ่ม Refine · ซ้ายเฉพาะที่ยังตีบวกได้
- [x] **I** — gear แยกช่องตาม +N · ซ้อนเมื่อ +N เดียวกัน
- [x] **Close (H)** · **Gear Craft → I** · **Refine** · **Repair** · **Shift+D** · **Q** durability
- [x] **สวม/ถอด (Q / I)** — สลับชิ้นใน slot คืนกระเป๋า · ถอดไม่หาย
- [x] **Save & Quit / นอน save** — tier · durability · ตู้ · กระเป๋า · ชุดที่สวม

**🎉 STOP §HS9b OFFICIAL CLOSE** (2026-05-20) → **§HS10**

---

## §HS10 — Zincrae Friendship + Dialog

**Scope:** ยื่นเห็ด Night Market → ❤️ friendship · dialog states · 1 gift/คืน · persist · cutscene ที่ 10 ❤️

**Data (มีแล้ว §HS1):**
- `Resources/Data/ZincraeFriendshipData.json` — `mushroomHearts` per item id

**ไฟล์ใหม่ (§HS10):**
- `NPC/ZincraeFriendshipSystem.cs` · `ZincraeFriendshipRules.cs` · `ZincraeFriendshipSaveBridge.cs`
- `NPC/ZincraeFriendshipRuntimeHost.cs` · `ZincraeMushroomItemBridge.cs`
- `NPC/ZincraeDialogController.cs` · `ZincraeDialogStateRules.cs`
- `NPC/ZincraeGiftUiBridge.cs` · `ZincraeGiftMushroomListBridge.cs`
- `NPC/ZincraeNpcRuntimeBootstrap.cs` · `ZincraeNightMarketInteractable.cs` (**CityIndoor** เท่านั้น — HS11 = 30% roll)
- `Environment/NightMarketSceneScopeRules.cs` · `Map/MainScenePlaytestVisualSuppressBridge.cs` — ไม่ spawn บน **Main**
- `Environment/NightMarketVisitEndBridge.cs` — `OnVisitEnd()` reset gift/visit
- `Environment/NightMarketRuntimeResyncBridge.cs` · `NightMarketPostLoadResyncBridge.cs` — save/load หลัง restore UT001 เปิด market + Zincrae กลับ
- `Tools/EditorPlayZincraeMushroomGrant.cs` — **Shift+M** → hero bag (I)
- `UI/RelationshipPanelZincraeBridge.cs` · `RelationshipPanelZincraeCardBridge.cs` · `RelationshipPanelZincraeRefreshBridge.cs` — **ปุ่ม R** แสดง Zincrae ❤️
- `ItemDB.json` — mushroom_gift ids (surgical append)

**ห้ามแตะ frozen:** `SaveSystem` core · `LedgerSystem` · `InventorySystem` · `HeroRosterSystem`

**Touch surgical:**
- `UI/RuntimeEconomyHudStrip.cs` — Shift+M hotkey + HUD label
- `UI/RelationshipPanel.cs` — append Zincrae card + `RequestRefreshIfVisible()` เท่านั้น

**EditMode checklist:**
- [x] `ZincraeFriendshipRulesTests` — hearts lookup · clamp 10 · reject poison
- [x] `ZincraeFriendshipSaveBridgeTests` — round-trip PlayerPrefs
- [x] `ZincraeFriendshipSystemTests` — gift/visit · clamp · poison no consume
- [x] `RelationshipPanelZincraeBridgeTests` — R-panel snapshot
- [x] `NightMarketSceneScopeRulesTests` · `NightMarketRuntimeResyncBridgeTests`
- [x] EditMode **636/636** (มิ้ว)
- [x] PlayMode **44/44** (มิ้ว)

**Manual (มิ้ว) — OFFICIAL CLOSE:**
- [x] **CityIndoor** กลางคืน → Night Market + Zincrae (ไม่บน Main)
- [x] Shift+M → hero bag (I) เห็ดครบ
- [x] Golden → +5 · clamp 10 · cutscene ครั้งเดียว
- [x] ยื่นซ้ำคืนเดิม → blocked
- [x] **R** → Zincrae hearts ตรงหลังยื่นเห็ด
- [x] Poisonous → ปฏิเสธ
- [x] Save/load → hearts + R คงอยู่ · market + Zincrae กลับ (CityIndoor)
- [x] **Main** — ไม่มี TestEnemy / Night Market / Zincrae placeholder

**🎉 STOP §HS10 OFFICIAL CLOSE** (2026-05-23) → **§HS11**

---

## §HS11 — Zincrae Spawn + BossHeart Gacha

**Scope:** 30% Zincrae / Note prop · BossHeart ที่ Zincrae (❤️ 10) · **CityIndoor** · editor grants สลับ hero

**ไฟล์ใหม่:**
- `NPC/ZincraeSpawnRules.cs` · `ZincraeSpawnPointBridge.cs` · `ZincraeNpcVisualFactory.cs`
- `NPC/ZincraeNightMarketSpawnController.cs` · `ZincraeNotePropInteractable.cs` · `ZincraeNoteBusyPopupBridge.cs`
- `NPC/ZincraeBossHeartUseBridge.cs` · `ZincraeBossHeartInventoryBridge.cs` · `ZincraeBossHeartGachaRules.cs` · `ZincraeBossHeartGachaFlowBridge.cs`
- `NPC/ZincraeBossHeartVisitRollBridge.cs` · `ZincraeNightMarketVisitSaveBridge.cs` · `ZincraeSpawnHeartsBridge.cs`
- `NPC/ZincraeGiftUiBossHeartRowBridge.cs` · `UI/ZincraeBossHeartGachaResultPanel.cs`
- `UI/Story/SummonScene.cs` · `SummonRules.cs` — ฉากสุ่มฮีโร่พร้อมปุ่ม Skip (owner 2026-12-25) · โอกาสและราคาเดิม · `ZincraeBossHeartGachaResultPanel` เหลือไว้เป็นทางสำรอง
- `Tools/EditorPlayHeroTestGrant.cs` — **Shift+U** · **Shift+0** · **Shift+7 / Shift+H** BossHeart
- `Tools/EditorPlayClockTestGrant.cs` · `EditorPlayClockNightMarketSyncBridge.cs` — **Shift+N** · **Shift+]**

**Touch surgical:**
- `NPC/ZincraeNpcRuntimeBootstrap.cs` — ปิด debug always-spawn (HS11 controller แทน)
- `NPC/ZincraeGiftUiBridge.cs` — แถว BossHeart เมื่อ ❤️ เต็ม
- `NPC/ZincraeDialogController.cs` — cutscene ข้อความ BossHeart
- `UI/RuntimeEconomyHudStrip.cs` — hotkeys เทส hero

**EditMode checklist:**
- [x] `ZincraeSpawnRulesTests`
- [x] `ZincraeBossHeartUseBridgeTests`
- [x] `ZincraeBossHeartGachaRulesTests` · `ZincraeBossHeartGachaFlowBridgeTests` · `ZincraeBossHeartInventoryBridgeTests`
- [x] `ZincraeSpawnHeartsBridgeTests` · `ZincraeNightMarketVisitSaveBridgeTests`
- [x] EditMode **649/649** · PlayMode **44/44** (มิ้ว 2026-05-20)

**Manual (มิ้ว) — OFFICIAL CLOSE 2026-05-20:**

**A — เตรียมของ (Main หรือ CityIndoor)**
1. [x] **Shift+U** → ปลดล็อก **HR001** (Warrior)
2. [x] **Shift+0** → ล้าง swap cooldown
3. [x] **Shift+M** → เห็ดใน hero bag (I)
4. [x] **Shift+7** (หรือ Shift+H) → **BossHeart** (hero bag **I** หรือ merchant)

**B — สลับฮีโร่ (§HS3)** — ✅ มิ้วผ่าน 2026-05-20
5. [x] **J** → swap panel · สลับ **HR000 ↔ HR001** สำเร็จ
6. [x] สลับซ้ำระหว่าง cooldown → blocked · **Shift+0** แล้วสลับได้อีก

**Runtime fix (2026-05-20):** เพิ่ม tag `NightMarketZone` ใน `TagManager` · `ZincraeSpawnPointBridge` ไม่ throw เมื่อ tag ยังไม่มีใน scene · ลบ emoji ใน `Main` `CooldownText` (warning font)

**BossHeart fix (2026-05-20):** `ZincraeBossHeartInventoryBridge` หักจาก **hero bag (I) ก่อน** แล้ว merchant · popup success/fail · J refresh

**BossHeart gacha rules (2026-05-20):** **30%** ได้ฮีโร่ · หัก BossHeart ทุกครั้ง · popup fail / no rolls · **3 รอบ/เจอ Zincrae** · save/load คืนเดิม (`ZincraeNightMarketVisitSaveBridge`) · Note = popup busy · Close ปุ่ม gift UI แก้ raycast

**C — Zincrae friendship (§HS10, CityIndoor)**
7. [x] **CityIndoor** · **Shift+N** (~22:00) · **UT001** ถ้าตลาดปิด
8. [x] **Shift+]** ข้ามชั่วโมงได้
9. [x] **R** / **E** ยื่นเห็ด · hearts ขึ้น · 1 gift/คืน
10. [x] **❤️ 10** → cutscene · แถว **Use BossHeart**

**D — Spawn (§HS11)**
11. [x] หลายคืน → บางคืนมี **Zincrae** (~30%)
12. [x] ไม่มี Zincrae + **❤️≥1** → **Note** · **E** → popup **English**: *I'm busy tonight. See you next time. — Z*
20. [x] เช้า (ตลาดปิด) → Zincrae + Note หาย

**D2 — BossHeart gacha (§HS11) — เทสต่อเนื่องหลัง ❤️10 + เจอ Zincrae**
13. [x] **E** Zincrae → ปุ่ม **Use BossHeart (30% hero, 3 rolls left)** แสดง
14. [x] กดสุ่ม **ล้มเหลว** → Popup **Summon Failed** · BossHeart ลด · rolls left ลด
15. [x] กดสุ่ม **สำเร็จ** → Popup **Hero Unlocked!** · **J** เห็นฮีโร่ใหม่
16. [x] ครั้งที่ **4** → Popup **No Rolls Left** · BossHeart ไม่ลด
17. [x] BossHeart ตอน ❤️ &lt; 10 → ปฏิเสธ · BossHeart ไม่หาย
18. [x] Save&Quit กลางคืน Zincrae → โหลดกลับยังเป็น Zincrae
19. [x] **Close (Esc)** ปิด menu ได้ · สุ่มได้ **3 ครั้ง** ต่อ visit

**E — Regression**
20. [x] EditMode **649/649** · PlayMode **44/44**

**บันทึกปิด (2026-05-20):** Note popup **English only** (ไม่มีไทยใน TMP) · gacha 30% · 3 rolls/visit · save/load Zincrae · gift UI Close + สุ่ม 3 ครั้ง

**🎉 STOP §HS11 OFFICIAL CLOSE (2026-05-20)** → ถัดไป **§HS12**

---

## §HS12 — Building Dual Gate (AM · Merchant + Hero Lv.)

**Scope:** `heroUnlockLevel` ใน BuildingDB · `HeroBuildingUnlockBridge` · `BuildingSystem.TryBuyFromNpc` · ร้านอาคารแสดง hint

**ไฟล์ใหม่:**
- `Hero/HeroBuildingUnlockBridge.cs`
- `Assets/Tests/Editor/HeroBuildingUnlockBridgeTests.cs`
- `Assets/Tests/Editor/HeroBuildingUnlockDataLoadTests.cs`

**Touch surgical:**
- `BuildingDataCatalog.cs` — field `heroUnlockLevel`
- `BuildingSystem.cs` — Dual Gate แทน merchant-only check
- `BuildingDB.json` — AM001–AM010 `heroUnlockLevel` ตาม Hero v1.7
- `UI/NpcShopPanel.cs` — ปิด Buy + ข้อความ `Need Hero Lv.N`

**EditMode checklist:**
- [x] `HeroBuildingUnlockBridgeTests` — AM006 Lv.14/15 · merchant fail
- [x] `HeroBuildingUnlockDataLoadTests` — AM006 heroUnlockLevel = 15

### Manual (Play Mode)

- [x] เลเวลไม่ถึง → ซื้อไม่ได้ · ปุ่ม Buy เทา + ข้อความแดง (`Need Merchant Lv.N` / `Need Hero Lv.N`)
- [x] เลเวลถึง + gold พอ → ซื้อได้ · gold ลดตามราคา
- [x] คลิกขวาที่ไอคอน/ชื่อสินค้า (ทุกร้าน NPC Buy+Sell) → เปิด Item Detail · X/ESC ปิด
- [x] Building shop: AM001 ซื้อได้เมื่อ Hero Lv. ≥ 1 + Merchant Lv.2
- [x] AM006 Theme Park: Merchant Lv.10 + Hero Lv.14 → Buy ปิด · `Need Hero Lv.15`
- [x] AM006: Hero Lv.15 (+ Merchant Lv.10) → ซื้อได้ — **Shift+L** hero · **Shift+P** merchant
- [x] Merchant Lv. ไม่ถึง · Hero ถึง → ซื้อไม่ได้ (`Need Merchant Lv.N` เท่านั้น)

**บันทึกปิด (2026-05-20):** Dual Gate AM001–AM006 · right-click Item Detail ทุกร้าน · Sell จาก hero bag (I) · EditMode **702** · PlayMode **44**

**🎉 STOP §HS12 OFFICIAL CLOSE (2026-05-20)** → ถัดไป **§HS13**

---

## §MP1 — Merchant Level bar + Hero bag Sell (2026-05-20)

**Scope:** แถบ Merchant Level ใน Character Details · Sell tab อิงกระเป๋า I · ขายได้ทุกร้าน

**ไฟล์ใหม่:**
- `Resources/Data/MerchantProgressionData.json`
- `Economy/MerchantProgression*.cs` (Rules, System, Save, PlayerLevel bridge, Bootstrap)
- `UI/HeroDetailPanelMerchantUiRules.cs`
- `UI/NpcShopHeroBagSellBridge.cs`
- `Tools/EditorPlayMerchantExpGrant.cs` (Shift+P +80 EXP)
- `MerchantProgressionRulesTests` · `NpcShopHeroBagSellBridgeTests`

**Touch surgical:**
- `HeroDetailPanel.cs` — แถบ Merchant + panel สูงขึ้น
- `HeroDetailPanelUiRules.cs` — enum `MerchantLevel`
- `NpcShopPanel.cs` — Sell จาก hero bag
- `RuntimeEconomyHudStrip.cs` — Shift+P hint

### Manual (Play Mode)

- [x] Character Details: แถบ **Merchant Level** · Lv. x/10 · % · EXP (merchant)
- [x] Shift+P → Merchant EXP/Level เพิ่ม (เทส)
- [x] ใส่ของในกระเป๋า I → เปิดร้านใดก็ได้ → แท็บ **Sell** มีรายการ · ขายแล้ว gold เพิ่ม · ของใน I ลด
- [x] Sell + คลิกขวารายการ → Item Detail

**🎉 STOP §MP1 OFFICIAL CLOSE (2026-05-20)** — รวมใน §HS12 sign-off

---

## §LU1 — Level-Up Toast (top bar only · 2026-05-20)

**Scope:** แจ้ง Level Up ที่ **ด้านบน** (§HS7) · Hero · Merchant · Farming · Fishing · **ไม่มี popup กลางจอ**

**Touch surgical:**
- `HeroLevelUpToastBridge.cs` — ฟัง `OnMerchantLevelUp`
- `HeroLevelUpToastUiRules.cs` — `FormatMerchantLevelUp`
- ลบ `LevelUpCenterToastBridge` (miu: เอากลางจอออก)

### Manual (Play Mode)

- [x] **Shift+L** / skill level → toast **ด้านบน** เท่านั้น
- [x] **Shift+P** → `Merchant Level Up! Lv.N` **ด้านบน**
- [x] **ไม่มี** banner ซ้ำกลางจอ

**🎉 STOP §LU1 OFFICIAL CLOSE (2026-05-20)** → ถัดไป **§HS13**

---

## §HS13 — Hero Select Panel + Regression Matrix (Sprint 9)

**Scope:** HS13 hero picker polish (J/H) · EditMode regression smoke · manual matrix จาก DevPlan Sprint 9 · HS9 polish (audio/VFX) = deferred

**ไฟล์ใหม่:**
- `UI/HeroSelectPanelUiRules.cs` · `HeroSelectPanelLockedHintBridge.cs` · `HeroSelectPanelOpenBridge.cs`
- `UI/HeroSelectLockedHintPopupBridge.cs` · `HeroSelectLockedHintPopupUiRules.cs` (3s center popup)
- `HeroSelectPanelUiRulesTests.cs` · `HeroSystemRegressionSmokeTests.cs` (5 tests)
- `HS13_Regression_Matrix.md` (manual checklist)

**Touch surgical:**
- `UI/HeroActiveSwapPanel.cs` — ▶ Active · Lv. on row · [Unlock] popup · header CD

**EditMode checklist:**
- [x] `HeroSelectPanelUiRulesTests` 3/3 · `HeroSelectLockedHintPopupUiRulesTests` 2/2
- [x] `HeroSystemRegressionSmokeTests` 5/5 (Dual Gate · Merchant Lv.10 · roster 7 · hero bag sell price)
- [x] Full suite EditMode **713** · PlayMode **44** (miu 2026-05-20)

### Manual — Hero Select (HS13) — verified (miu)

- [x] กด **J** → เห็น **7 ตัว** (HR000–HR006)
- [x] Active hero → **▶ Active** (ไม่มีปุ่ม Swap)
- [x] Locked → **🔒** · **[Unlock]** → popup กลางจอ **3 วิ** (Zincrae + BossHeart)
- [x] Unlocked → **Lv.N** · ปุ่ม Swap
- [x] หลัง swap → header **CD MM:SS** · Swap disabled จนครบ

### Manual — Regression matrix

- [x] ระบบหลักปิดแล้วใน §HS4–§HS12 · §MP1 · §LU1 (ไม่ต้องรัน matrix ซ้ำทั้งก้อน)
- [x] รายการอ้างอิง: [`HS13_Regression_Matrix.md`](HS13_Regression_Matrix.md)

**บันทึกปิด (2026-05-20):** Hero picker = `HeroActiveSwapPanel` + `HeroSelectPanel*` bridges · unlock hint 3s · ไม่มี `HeroSelectPanel.cs` แยก (ใช้ panel เดิม HS3)

### Deferred (ไม่บล็อก Hero System close)

- Sound FX / particles / EXP bar tween (DevPlan Sprint 9 polish)
- Tutorial tooltips (BossHeart · Farming Lv.1)
- ~~Merchant EXP จากขายของ/นอน (MP4+)~~ → ✅ **§MP4 OFFICIAL CLOSE** (2026-05-24) · `Merchant_Progression_Integration_Checkpoints.md`

**🎉 STOP §HS13 OFFICIAL CLOSE (2026-05-20)** — **Hero HS1–HS13 + WC + FC + Merchant MP ปิดครบ** → **Building P2 ✅ (2026-05-20)** → ถัดไป **UI Polish M1+** ตาม `WORK_Master_Order_After_Hero_v1_0.md`

---

## §HS7 — Hero EXP HUD + Level-Up Toast

**Scope:** มุมบนซ้าย · portrait + Lv + gold bar · MAX · toast Hero/Farming/Fishing 2 วิ · ไม่ toast ที่ Lv.20

**ไฟล์ใหม่:**
- `UI/HeroExpBar.cs` · `HeroExpBarUiRules.cs`
- `UI/HeroLevelUpToastBridge.cs` · `HeroLevelUpToastUiRules.cs`
- `HeroExpBarUiRulesTests.cs` · `HeroLevelUpToastUiRulesTests.cs`

**EditMode checklist:**
- [x] `HeroExpBarUiRulesTests` 3/3 · `HeroLevelUpToastUiRulesTests` 5/5 · EditMode **574** · PlayMode **44**

**Manual Play Mode (มิ้ว) — verified:**
- [x] แถบยาวล่างจอ portrait + Lv + % (`BottomInsetPixels = 20`)
- [x] ไม่ซ้อน HP/STA · เหนือ widget ฤดูกาล

**Manual (มิ้ว) — verified (2026-05-20):**
- [x] สลับ hero (**J**) → แถบ EXP เปลี่ยนตามฮีโร่ที่ active

**Deferred (ไม่บล็อกปิด):** toast/MAX ทดเต็มเมื่อมี EXP สะสมมาก (§HS8 มี kill EXP แล้ว)

**🎉 STOP §HS7 OFFICIAL CLOSE** → **§HS8**

---

## §HS8 — Dungeon Hero EXP Bridge

**Scope:** ฆ่ามอนสเตอร์ใน Dungeon → Hero EXP active hero · กลางคืน ×1.1 · floor clear +25+(floor×5)

**ไฟล์ใหม่:**
- `Hero/HeroExpDungeonKillRules.cs` · `HeroExpDungeonKillBridge.cs`
- `HeroExpDungeonKillRulesTests.cs`

**Touch:** ไม่แก้ `DungeonSystem` / `SimpleEnemy` — subscribe `OnAnyDefeated`

**EditMode checklist:**
- [x] `HeroExpDungeonKillRulesTests` 4/4 · EditMode **579**

**Manual Play Mode (มิ้ว) — verified:**
- [x] ฆ่า Slime → +4 Hero EXP · แถบล่างขึ้น (37% ใน screenshot)

**Deferred manual:** Phantom · กลางคืน ×1.1 · floor clear +40 · farm ไม่ให้ Hero EXP

**🎉 STOP §HS8 OFFICIAL CLOSE** → **§HS8b**

---

## Hotfix — Vitals + Shop inventory (หลัง HS7/HS8)

**Scope:** HP/STA ทุกโซน · กด **I** เห็นเมล็ด/แปลง/อาคาร (merchant) + hero bag

**ไฟล์ใหม่:** `PlayerVitalsGlobalHudBridge.cs` · `PlayerVitalsGlobalHudRules.cs`

> 2026-12-25: เหลือหลอดเลือดและสตามินาคู่เดียวทั้งเกมใน `PlayerVitalsGlobalHudBridge` · ถอด `PlayerVitalsGlobalHudRules` `PlayerVitalsNumericHudBridge` `PlayerVitalsSceneHudVisibilityBridge` `PlayerHudRuntimeBootstrap` `PlayerHudCombatAuthority` ออก

**Touch surgical:**
- `HeroInventoryPanelOpenBridge.cs` — I เปิด merchant + hero bag คู่กัน
- `InventoryPanel.cs` — `Open()` / `IsPanelOpen` · panel ซ้าย
- `HeroActiveInventoryPanel.cs` — panel ขวา

**Manual (มิ้ว):**
- [ ] ForestZone / CityIndoor → เห็น HP/STA มุมบนซ้าย
- [ ] ซื้อเมล็ด/แปลง/อาคาร → กด **I** → รายการซ้าย (Merchant) + hero bag ขวา

**Item detail (left-click):**
- `ItemDetailPanel.cs` · `ItemDetailPanelUiRules.cs` · `ItemDetailPanelOpenBridge.cs` · `ItemDetailPanelClickBindBridge.cs`
- คลิกซ้าย 1 ครั้งที่แถว/ช่อง → panel รายละเอียด · **X** / **ESC** ปิด

**Manual item detail (มิ้ว):**
- [ ] Merchant list → คลิกซ้ายไอเทม → detail เปิด · X ปิด
- [ ] Hero bag → คลิกซ้ายช่อง → detail เปิด · double-click ยังกินอาหารได้

**STOP hotfix** → **§HS8b**

---

*อัปเดตสถานะ § หลังแต่ละ STOP ใน chat / commit แยกตาม §*
