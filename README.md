# Fantasy Merchant

Unity 2D project aligned to the **FantasyMerchant_CursorPlan_v1** architecture.

## Current Runtime Architecture

The project now runs on the new modular structure under `Assets/Scripts`:

- `Core` — bootstrap, time, save, CSV data entry points
- `Player` — movement, animator, stats
- `Map` — zone management, triggers, dungeon gate
- `Farm` — tile lifecycle, interaction, stamina CSV table
- `Hero` — hero data/fatigue, roster management, dungeon/city assignment, swap cooldown, heart-based grade + specialization upgrades (`Berserker`, `Guardian`, `Trader`)
- `Combat/BossHeart` — drop context, table loader, drop calculator, manager
- `Combat/BossRaid` — warning/active raid lifecycle, raid boss, city defense
- `Combat/Dungeon` — player attack, enemies, spawner, dungeon completion flow
- `City` — unlock/repair/passive income systems
- `Economy` — ledger, inventory, market, volatility, item sink
- `Environment` — daily cycle, weather, and season systems
- `UI` — UI manager, HUD/panels, raid alert, hero management panel (switch dungeon/city roles + heart exchange + specialization choice)
- `Tools/Editor` — setup and validation tools for scene wiring

## Scenes and Build Settings

The active scenes are:

1. `Assets/Scenes/Main.unity`
2. `Assets/Scenes/Dungeon.unity`

`SampleScene` is removed from runtime flow.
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

## Do Not Modify (Backend Logic)

For AI/Cursor automation safety, do not change core gameplay/accounting logic in these files unless explicitly requested by project owner:

- `Assets/Scripts/Core/GameBootstrapper.cs`
- `Assets/Scripts/Core/SaveSystem.cs`
- `Assets/Scripts/Core/CsvDataLibrary.cs`
- `Assets/Scripts/Economy/LedgerSystem.cs`
- `Assets/Scripts/Economy/InventorySystem.cs`
- `Assets/Scripts/Economy/MarketSystem.cs`
- `Assets/Scripts/Hero/HeroRosterSystem.cs`
- `Assets/Scripts/Hero/HeroGradeExchangeSystem.cs`
- `Assets/Scripts/Economy/CityFinanceSystem.cs`

Allowed changes without owner approval are limited to presentation/content wiring layers, for example:

- UI layout/text/prefab hookups (`Assets/Scripts/UI/*`, scene UI objects)
- Art/audio/VFX assets and import settings under `Assets/Art/*` and related content folders
- New data rows/tuning in CSV files (without changing backend parsing contracts)
- Editor utilities and documentation updates (`Assets/Scripts/Tools/Editor/*`, `Doc/*`)

## Editor/Test Gate

Use these menus in Unity:

- `Tools/FantasyMerchant/Setup/Setup All (Recommended)`
- `Tools/FantasyMerchant/Setup/Rebuild Main Scene Objects`
- `Tools/FantasyMerchant/Validate/Validate Main Bootstrap References`
- `FantasyMerchant/Build/Validate Build Gate`

Core editor tests live in `Assets/Tests/Editor` (scene wiring, bootstrap safety, farm/raid/heart/economy checks).
Manual runtime smoke flow: `Doc/Dev/Unity_PlayMode_Smoke_5min.md`.
Illustrated Unity setup guide: `Doc/Dev/Unity_Quickstart_For_Mew_Illustrated.md`.

## Current Scope Notes

- `Combat/Dungeon` includes clear reward + return-to-main flow and should be validated in Play Mode.
- `Combat/Dungeon` now includes CSV-driven item drops per floor (`DungeonItemDropTable.csv`) that grant loot directly to `InventorySystem` on clear resolution.
- `UIManager` now surfaces in-scene global status history (last 3 lines, including dungeon loot summaries) so players can see recent outcomes without debug logs.
- A `Clear Status` button is wired by scene setup to let players reset status history instantly.
- `Environment` applies weather/season multipliers to farm growth and market sell price via `DailyCycleSystem`.
- `Hero` specialization effects are wired and CSV-driven via `HeroSpecialization.csv`: `Berserker` boosts combat but increases resource/stamina costs, `Guardian` is safer but lowers money gain, `Trader` boosts market profits but lowers combat power.
- `City` building unlocks apply CSV-driven passive effects via `BuildingBuffs.csv`, including per-building tiers (e.g., `AMUSEMENT_PARK` boosts passive income, `WATCH_TOWER` improves defense multiplier).
- City building flow supports unlock + tier upgrades with heart consumption (`Unlock` / `UpgradeBuildingTier`), and upgrade heart type/amount is CSV-driven via `BuildingUpgradeCosts.csv`.
- City finance supports daily maintenance costs (`BuildingMaintenanceCosts.csv`), delinquency penalties for unpaid obligations, and loan plans with repayment/missed-payment penalties (`LoanPlans.csv`).
- Loan gameplay can be triggered from the in-world NPC `LoanSharkApeNpc` (default key: `F`, default plan: `STARTER_LOAN`).
- If debt remains overdue for more than 5 in-game days, Ape NPC sabotage can randomly damage one unlocked city building (and heroes may refuse dungeon/defense assignments until delinquency is reduced).
- Damaged buildings can be repaired through `TryRepairDamagedBuilding` with CSV-driven gold/heart costs (`BuildingRepairCosts.csv`).
- `BuildingInfoPanel` now supports pre-action previews for next-tier upgrade requirements and repair costs before confirming actions.

## Asset Store Compatibility

The project is prepared for future asset imports without changing core gameplay code:

- Source packs: `Assets/Art/AssetStore/_Incoming`
- Production-ready assets: `Assets/Art/Production/*`
- Presentation profile: `Assets/Resources/Config/GamePresentationProfile.asset`
- One-click pipeline: `FantasyMerchant/Project Setup/Run Full Import Pipeline (One Click)`
