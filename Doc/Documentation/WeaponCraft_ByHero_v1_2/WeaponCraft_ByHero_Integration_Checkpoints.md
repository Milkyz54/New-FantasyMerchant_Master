# Weapon Craft By Hero — Integration Checkpoints

**Source:** `WeaponCraft_ByHero_v1_2.md` (v1.3)  
**Parent:** `HERO_System_Integration_Checkpoints.md` (§HS9/§HS9b extended)

---

## §WC-A — Data + Upgrade/Repair v1.2 + Catalog

| Item | Status |
|------|--------|
| `WeaponCraftByHeroData.json` (73 recipes / items) | ✅ |
| `ItemDB.json` craft item rows (WP-/AR-/RG-) | ✅ |
| `EquipmentUpgradeData.json` schema v3 (+10, risk tiers) | ✅ |
| `DurabilityRepairData.json` schema v2 (gold by upgrade level) | ✅ |
| `WeaponCraftByHeroCatalog` / `WeaponCraftByHeroRules` | ✅ |
| `EquipmentUpgradeDataV13Rules` + surgical `EquipmentUpgradeSystem` | ✅ |
| `DurabilityRepairV12Rules` + surgical `DurabilityRepairSystem` | ✅ |
| EditMode: `WeaponCraftByHeroRulesTests` | ✅ |
| EditMode: `EquipmentUpgradeDataV13RulesTests` | ✅ |
| EditMode: `DurabilityRepairV12RulesTests` | ✅ |
| Legacy HS9 load tests retargeted (schema v2/v3) | ✅ |

### Manual (Play Mode)

- [x] H → **Gear** tab (Workstation): ~75 rows (73 hero + W01/W02) · scroll list · Craft on right
- [x] Craft `WP-WR01` with mats in hero bag → item in bag, durability 100
- [x] Upgrade +6+ shows fail regression (gold spent, tier -1 on fail)
- [x] Repair damaged gear: gold only, cost scales with upgrade tier (+5 = 380g)

**✅ OFFICIAL CLOSE §WC-A** (2026-05-20) — EditMode 662 · manual sign-off.

---

## §WC-B — Panel Q (5 slots)

| Item | Status |
|------|--------|
| `EquipmentFiveSlotKind` Head/Body/Weapon/Ring L/Ring R | ✅ |
| `HeroFiveSlotEquipmentStore` + `HeroFiveSlotEquipBridge` | ✅ |
| `EquipmentCharacterPanelFiveSlotBridge` + section layout (no overlap) | ✅ |
| `CraftStationResultToastBridge` — craft/refine/repair toast (3s) | ✅ |
| `EquipmentCharacterPanelEquippedDurabilityBridge` — 5-slot durability | ✅ |
| `NpcCraftWorkstationWeaponCraftListBridge` → Gear tab | ✅ |
| Refine/Repair detail gold-only + risk hint | ✅ |
| `EquipmentCharacterPanel` surgical wiring | ✅ |
| Hero bag list includes head/ring | ✅ |
| Equip route via `HeroFiveSlotEquipBridge` | ✅ |
| `HeroBagEquipRightClickBridge` → five-slot route (ring/head) | ✅ |
| `EquipmentCharacterPanelSectionLayoutBridge` (mockup v4, no overlap) | ✅ |

### Manual (Play Mode)

- [x] Q panel mockup v4: slots ไม่ทับ bag · durability ครบ 5 ช่อง (Head/Weapon/Body/Ring L/R) · **Stop/Play**
- [x] Craft toast: Food/Gear craft, Refine, Repair — green/red strip ~3s (screen top, above station)
- [x] Q panel shows 5 slots: Head, Weapon, Body, Ring L, Ring R
- [x] Equip shared armor/head/rings on HR001, swap hero — shared slots persist per hero
- [x] Weapon `WP-WR01` only equips on HR001; blocked on other heroes with message
- [x] Two rings can equip (L then R) · Hero bag (I) right-click + Q Equip button
- [x] Ring/head/armor shared across heroes · weapon hero-locked only

**✅ OFFICIAL CLOSE §WC-B** (2026-05-20) — PlayMode 44 · manual sign-off (miu).

---

## §WC-B.5 — Class-prefix hero lock (head/body/ring + weapon)

| Item | Status |
|------|--------|
| `WeaponCraftByHeroEquipLockRules` (MC/WR/AR…/DK + GL all-hero) | ✅ |
| `WeaponCraftByHeroRules.CanHeroEquip` all five slots | ✅ |
| Q bag list filters wrong-class rows | ✅ |
| EditMode lock tests | ✅ |

### Rules

| Prefix / lock | Equip |
|---------------|--------|
| `*-MC*` | HR000 Merchant only |
| `*-WR*` | HR001 Warrior only |
| `*-AR*` / `*-AC*` (archer line) | HR002 Archer only |
| `*-MG*` … `*-DK*` | Matching HR003–HR006 |
| `RG-GL*` | All heroes |
| Legacy ids (no class code, e.g. `SteelSword`) | All heroes |
| Explicit `heroLockList` in catalog | Overrides prefix |

### Manual (Play Mode)

- [x] HR000: equip `RG-MC01` / `AR-MC01` · cannot equip `RG-WR01`
- [x] HR001: equip `AR-WR02` / `RG-WR01` · cannot equip `RG-MC01`
- [x] `RG-GL01` on any active hero
- [x] Q bag hides other-class gear for active hero

**✅ OFFICIAL CLOSE §WC-B.5** (2026-05-20) — EditMode 667 · PlayMode 44 · manual sign-off (miu).

---

## §WC v1.3 delivery summary

| Phase | Status |
|-------|--------|
| §WC-A Data + upgrade/repair | ✅ OFFICIAL CLOSE 2026-05-20 |
| §WC-B Panel Q + craft toasts + equip | ✅ OFFICIAL CLOSE 2026-05-20 |
| §WC-B.5 Class-prefix lock (head/body/ring) | ✅ OFFICIAL CLOSE 2026-05-20 |
| §WC-C UX polish | ✅ OFFICIAL CLOSE 2026-05-20 |
| §WC-D Combat durability hooks | ✅ OFFICIAL CLOSE 2026-05-24 |

**Tests:** EditMode **677** · PlayMode **44** (2026-05-24).

**✅ OFFICIAL CLOSE — Weapon Craft By Hero v1.3 (§WC-A–D)** (2026-05-24) — manual sign-off (miu).

---

## §WC-C — NPC craft UX polish

| Item | Status |
|------|--------|
| `NpcCraftWorkstationRefineDetailUxBridge` — risk % + safe zone copy | ✅ |
| `NpcCraftWorkstationRepairDetailUxBridge` — gold by upgrade tier | ✅ |
| `NpcCraftWorkstationGearHeroFilterBridge` — Gear tab hero filter | ✅ |
| EditMode: filter + refine hint tests | ✅ |

### Manual (Play Mode)

- [x] **Refine** item at +5: detail shows `RISK ZONE` + % success + tier -1 on fail
- [x] **Refine** item at +2: detail shows `Safe zone` + 100%
- [x] **Repair** damaged +5 gear: shows gold cost + `upgrade level: +5`
- [x] **Gear** tab HR000: no `WP-WR01` / `RG-WR*` recipes · shows MC class rows
- [x] Swap to HR001: Gear list updates to Warrior recipes

**✅ OFFICIAL CLOSE §WC-C** (2026-05-20) — EditMode 671 · PlayMode 44 · manual sign-off (miu).

---

## §WC-D — Durability combat hooks (after §WC-C)

| Item | Status |
|------|--------|
| `EquipmentDurabilityCombatWearRules` — loss from `DurabilityRepairData.json` | ✅ |
| `EquipmentDurabilityCombatWearBridge` — weapon/body/head/ring wear | ✅ |
| `PlayerCombatDurabilityWearBridge` / `PlayerStatsDurabilityWearBridge` hooks | ✅ |
| `PlayerController.TryAttack` → weapon wear (Main has no `PlayerCombat`) | ✅ |
| `ApplyHeadHitWear` on player damage (five-slot head) | ✅ |
| `EquipmentDurabilityRingDecayRuntimeBridge` — 600s ring tick | ✅ |
| `EquipmentDurabilityCombatWearBridgeTests` (EditMode weapon/head/ring wear) | ✅ |

### Manual (Play Mode)

- [x] Equip weapon · attack monster (Main / forest / raid) → weapon durability −1 per connected hit
- [x] Equip body armor · take damage → armor durability −1 per hit
- [x] Equip head · take damage → head durability −1 per hit
- [x] Equip 2 rings · wait **~600 real seconds** (10 min) → each ring −1 passive · reopen Q to refresh bars
- [x] Q panel durability bars update after combat wear (reopen Q or toggle panel)

**Note:** Refine tier (+5/+6) does **not** reduce wear rate — always flat −1 from `durabilityLossPerAction`.

**✅ OFFICIAL CLOSE §WC-D** (2026-05-24) — EditMode **677** · PlayMode **44** · manual sign-off (miu).

---

*Last updated: 2026-05-24 — §WC v1.3 OFFICIAL CLOSE (§WC-A–D).*
