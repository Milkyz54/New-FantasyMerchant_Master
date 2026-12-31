# Fantasy Merchant

Unity 2D project aligned to the **FantasyMerchant_CursorPlan_v1** architecture.
**Unity:** `6000.3.12f1` | **Type:** `2D`

Last updated: `2026-12-04`

Recent updates (2026-12):
- Closed a recurring bug class: zone doors that call `SceneManager.LoadScene` themselves
  skipped the pre-load captures `ZoneSceneTeleport` does, losing player vitals (dungeon, barn)
  and then whole tilled/planted farm tiles. A test now walks every hand-rolled scene load.
- Added a Play Mode season preview menu (`FantasyMerchant/Debug/SEASON-1`) that previews a
  season without touching the day counter.
- Weather HUD now labels every `WeatherType`; `Storm` and `Rainy` used to read `-- Unknown`.
- Weather affects walking speed and outdoor stamina (§20.6); farm actions spend stamina on
  the live `WorldFarmTile` path.

Earlier updates (2026-04):
- Added CSV-driven dungeon loot drops via `DungeonItemDropTable.csv`.
- Added global in-scene status history with `Clear Status` control.
- Expanded release smoke checks for finance delinquency and repair loops.
- Added first Boss Heart guaranteed WOW flow and celebration status messaging.
- Added soft-intro raid warning mode (warning-first, optional activation gate).
- Hardened reroll RNG isolation, market overflow guards, and save payload signature checks.

## Getting Started (How to Run)

Quick run path:
1. Open project folder `C:\New-FantasyMerchant_Master` in Unity `6000.3.12f1`.
2. Open `Assets/Scenes/Main.unity`.
3. Run `Tools/FantasyMerchant/Setup/Rebuild Main Scene Objects`.
4. Press Play.

For full contributor workflow (setup, checks, PR/release gates), use [CONTRIBUTING.md](CONTRIBUTING.md).

**Where the documentation starts: [Doc/README.md](Doc/README.md).**
There are over 150 markdown files under `Doc/`; most are history. That index says which one to
read, and which source wins when two documents disagree. The Master Plan is a design target, not a
status report, and several of its sections have been retired — the index lists them.

Quickstart docs:
- [Documentation index — start here](Doc/README.md)
- [Project systems status (the status source of truth)](Doc/Dev/Project_Systems_Status.md)
- [Unity Quickstart (Illustrated)](Doc/Dev/Unity_Quickstart_For_Mew_Illustrated.md)
- [5-Minute Play Mode Smoke Script](Doc/Dev/Unity_PlayMode_Smoke_5min.md)
- [Asset Store Import SOP](Doc/Dev/Asset_Import_SOP.md)
- [Contributing Guide](CONTRIBUTING.md)
- [Game Design Overview](Doc/Design/GameDesign_Overview.md)

## Current Runtime Architecture

The project now runs on the new modular structure under `Assets/Scripts`:

- `Core` — bootstrap, time, save, CSV data entry points
- `Player` — movement, animator, stats
- `Map` — zone management, triggers, dungeon gate
- `Sea` — the open sea The Long Blue: the boat, sailing, islands, waves and sunset, fishing, the Overdue Fleet, Samut with the dragon-horse Ink
- `Pawprint` — the cat town Pawprint Harbor: its boat, houses, story, fair, sky and windows; it reads the main story and never changes it
- `Farm` — tile lifecycle, interaction, stamina CSV table
- `Hero` — single-player hero progression (player-led decisions), swap cooldown, heart-based grade + specialization upgrades (`Berserker`, `Guardian`, `Trader`)
- `Combat/BossHeart` — drop context, table loader, drop calculator, manager
- `Combat/BossRaid` — warning/active raid lifecycle, raid boss, city defense
- `Combat/Dungeon` — player attack, enemies, spawner, dungeon completion flow
- `City` — unlock/repair/passive income systems
- `Economy` — ledger, inventory, market, volatility, item sink
- `Environment` — daily cycle, weather, and season systems
- `NPC` — townspeople, dialogue, relationships, marriage flow
- `Inventory` / `Items` / `Equipment` — bag, item definitions, durability and upgrades
- `House` — player house tiers, decoration, wardrobe, bed respawn
- `Fishing` — fishing spots and catch tables
- `World` / `Ambient` — world-space props, gather nodes, ambient population
- `Systems` / `Utilities` — shared services and helpers
- `UI` — UI manager, HUD/panels, raid alert, hero panel (class/spec switch + heart exchange + specialization choice)
- `Tools/Editor` — setup and validation tools for scene wiring

## Scenes and Build Settings

The project is multi-scene. `Assets/Scenes` holds 25 scenes; Build Settings carries the
playable set:

- **Outdoor zones** — `Main`, `ForestZone`, `LakeZone`
- **Interiors** — `CityIndoor`, `Barn`, and the `ShopInterior_*` scenes (seed, livestock,
  material, building, pharmacy, cake, fortune, brewery, construction, fish farm, fishing,
  orange farm, pet, wedding, ape loan)
- **Dungeon** — `Dungeon`
- **Open sea** — `OpenSea`, reached by the boat at the end of the pier in `LakeZone`
- **Undersea city** — `Pearlmere`, reached with Nerissa from Mermaid Shoal in `OpenSea`, later also from the pier in `LakeZone`
- **Cat town** — `PawprintHarbor`, reached by the boat that comes to the pier in `LakeZone` with the mist

`SampleScene` is removed from runtime flow.

**Scene transitions must go through `ZoneSceneTeleport`.** It snapshots player vitals and
stashes the Main scene's farm tiles before `LoadScene`, because both live on GameObjects that
are destroyed with the outgoing scene. A door that calls `SceneManager.LoadScene` itself has
to do the same two captures by hand — three separate bugs came from doors that did not.
`FarmTilePersistAcrossZonesV9Tests` fails on any new hand-rolled scene load that is not on its
reviewed list.
`GameBootstrapper` lives in `Main.unity` and is initialized during `Awake()` before feature systems are wired and used.

## Data Source of Truth

Frequently tuned balance/config tables are:

- `Assets/Resources/Data/StaminaCost.csv`
- `Assets/Resources/Data/BossEventTable.csv`
- `Assets/Resources/Data/BossHeartDropTable.csv`
- `Assets/Resources/Data/PriceVolatility.csv`
- `Assets/Resources/Data/HeroSpecialization.csv`
- `Assets/Resources/Data/BuildingBuffs.csv`
- `Assets/Resources/Data/BuildingUpgradeCosts.csv`
- `Assets/Resources/Data/BuildingMaintenanceCosts.csv`
- `Assets/Resources/Data/BuildingRepairCosts.csv`
- `Assets/Resources/Data/LoanPlans.csv`
- `Assets/Resources/Data/DungeonItemDropTable.csv`

The full CSV catalog (including fixed content tables for monsters, heroes, city/economy and other datasets) also lives under `Assets/Resources/Data/*.csv` and is discoverable through `CsvDataLibrary`.

## Legacy Backend Mapping

Legacy names from earlier prototype docs are mapped to current runtime systems:

- `CSVLoader` -> `CsvDataLibrary`
- `SaveManager` -> `SaveSystem`
- `DynamicMarket` -> `MarketSystem`
- `EconomicLedger` -> `LedgerSystem`
- Bankruptcy checks are handled through `LedgerSystem` expense gating + economy systems, not a standalone `BankruptcyManager` class.

AI/Cursor automation rules have been moved to [AGENTS.md](AGENTS.md).
Team contribution workflow is documented in [CONTRIBUTING.md](CONTRIBUTING.md).

## Editor/Test Gate

Use these menus in Unity:

- `Tools/FantasyMerchant/Setup/Setup All (Recommended)`
- `Tools/FantasyMerchant/Setup/Rebuild Main Scene Objects`
- `Tools/FantasyMerchant/Validate/Validate Main Bootstrap References`
- `FantasyMerchant/Build/Validate Build Gate`

Core editor tests live in `Assets/Tests/Editor` (scene wiring, bootstrap safety, farm/raid/heart/economy checks).
Manual runtime smoke flow: [Unity Play Mode Smoke (5 min)](Doc/Dev/Unity_PlayMode_Smoke_5min.md).
Illustrated setup guide: [Unity Quickstart For Mew](Doc/Dev/Unity_Quickstart_For_Mew_Illustrated.md).
Pre-release checklist: [PreRelease Verification](Doc/Dev/PreRelease_Verification_2026-04-26.md).
Release checklist: [Release Readiness Checklist](Doc/Dev/Release_Readiness_Checklist.md).

## Current Scope Notes

### Combat

- `Combat/Dungeon` includes clear reward + return-to-main flow and now supports CSV-driven per-floor item drops (`DungeonItemDropTable.csv`) into `InventorySystem`.
- `Combat/BossHeart` handles boss heart drop roll, pity tracking, and inventory grants.
- `Combat/BossRaid` handles city defense lifecycle and raid warnings.

### Hero

- Hero specialization is CSV-driven via `HeroSpecialization.csv` (`Berserker`, `Guardian`, `Trader`).
- Hero swap cooldown is enforced.
- Severe delinquency can block hero dungeon/defense assignment until recovery.
- Hero panel now reports clearer before/after feedback for grade reroll/upgrade and specialization effects.
- Runtime direction is player-first control (single hero focus), with UI guidance replacing mandatory multi-hero assignment flows.

### City + Economy

- City building unlock/upgrade/repair are CSV-driven (`BuildingBuffs.csv`, `BuildingUpgradeCosts.csv`, `BuildingRepairCosts.csv`).
- City finance supports maintenance, loans, delinquency penalties, and sabotage trigger (`LoanPlans.csv`, `BuildingMaintenanceCosts.csv`).
- Ape NPC loan interaction (`LoanSharkApeNpc`) is phase-locked and unlocks with full economy progression.

### Environment + Farm

- `DailyCycleSystem` applies season/weather multipliers to farm growth and market pricing.
- Farm stamina costs are CSV-driven and integrated with hero specialization multipliers.

### UI + Tooling

- `UIManager` shows global status history (last 3 lines) for outcomes like dungeon loot and supports a `Clear Status` action.
- `UIManager` now supports explicit celebration status entries for memorable progression moments.
- `BuildingInfoPanel` shows upgrade/repair previews before action.
- `PrototypeImplementationTool` auto-creates critical UI wiring to reduce scene setup mistakes.
- `RaidAlertUI` and `EconomyDashboard` are now progression-gated at bootstrap (`Step 8+` and `Step 9+` respectively).

## Phase Progression Locks

- `GameBootstrapper.progressionStep` is the single runtime gate for progression-sensitive systems.
- `Step < 8`: `RaidAlertUI` remains hidden.
- `Step < 9`: `PriceVolatility` is disabled in `MarketSystem`; `LoanSharkApeNpc` interaction and `CityFinanceSystem` loan intake stay locked; `EconomyDashboard` and `LoanPanel` remain hidden.
- `Step >= 9`: full economy behaviors unlock (volatility + loan/debt interaction + economy panel visibility).

## Asset Store Compatibility (In Progress)

This pipeline is currently scaffolded and still being expanded:

- Source packs: `Assets/Art/AssetStore/_Incoming`
- Production-ready assets: `Assets/Art/Production/*`
- Presentation profile: `Assets/Resources/Config/GamePresentationProfile.asset`
- One-click pipeline: `FantasyMerchant/Project Setup/Run Full Import Pipeline (One Click)`
