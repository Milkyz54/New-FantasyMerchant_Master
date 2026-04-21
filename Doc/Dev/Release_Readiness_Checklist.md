# Fantasy Merchant - Release Readiness Checklist

Use this checklist before tagging a production build.

## 1) Core Architecture

- [ ] `GameBootstrapper` initializes every critical singleton without null errors.
- [ ] `StartupHealthReport` prints `RESULT: PASS` in Console at startup.
- [ ] No duplicate runtime classes in `Assets/Scripts`.
- [ ] Runtime data source is only `Assets/Resources/Data`.

## 2) Core Economy Loop

- [ ] Inventory + Warehouse transfer works and logs transactions.
- [ ] Weight/slot constraints block invalid adds.
- [ ] `EconomicLedger` records gold in/out categories correctly.
- [ ] `DynamicMarket` buy/sell responds to supply/demand and season locks.
- [ ] Gold sinks apply: upkeep, repair, dungeon death penalty.

## 3) City + Penalty Systems

- [ ] Building durability decays each day and state transitions are correct.
- [ ] Passive income scales by building state and active penalties.
- [ ] Unpaid upkeep increases debt and missed-day counters.
- [ ] Upkeep debt applies penalties (income/decay/defense) as designed.
- [ ] `DebtorNPC` appears for upkeep arrears (2+ days) and does not spam duplicates.
- [ ] Loan default triggers systemic penalties and debtor alert flow.

## 4) Time + Events

- [ ] Calendar/season progression runs in `GameTimeManager`.
- [ ] `DailyCycleManager` executes all day-end steps in order.
- [ ] Seasonal events apply and clear market modifiers correctly.
- [ ] Warnings refresh after events end.

## 5) Combat + Dungeon

- [ ] Hero recruit/level/fatigue/salary cycle runs without null references.
- [ ] Dungeon floor progression, stamina drain, and force-out timing work.
- [ ] Death penalty applies once and logs correctly.
- [ ] Boss invasion windows (10:00/15:00/20:00) trigger with city defense math.
- [ ] Boss heart drop path reaches hero grade roll/re-roll flow.

## 6) Farm + Resource + Crafting

- [ ] Farm plant/harvest obeys season/weather modifiers.
- [ ] Resource gathering (mining/fishing) consumes stamina and yields resources.
- [ ] Crafting consumes resources and creates buff/equipment items.

## 7) UI Signature Features

- [ ] `EconomyDashboardUI` updates P&L and distribution data.
- [ ] `PriceTickerUI` updates live market prices.
- [ ] Warning and notification UI bridges display/clear alerts correctly.

## 8) Save / Load Integrity

- [ ] Save creates a valid JSON save file for current profile.
- [ ] Load restores world, heroes, economy, debt, and warning state.
- [ ] Upkeep debt and loan/default states persist across save/load.
- [ ] Save migration path handles older versions gracefully.

## 9) Automated Test Gate (EditMode)

- [ ] `BankruptcyTests` passes.
- [ ] `UpkeepDebtorIntegrationTests` passes.
- [ ] `CsvReflectionTests` passes.
- [ ] `BuildingOverclockTests` passes.
- [ ] `BlackMarketTests` and `HeroTraitTests` are reviewed for runtime-safe assertions.

### Recommended CLI command

`Unity.exe -batchmode -quit -projectPath "c:\FantasyMerchant" -runTests -testPlatform EditMode -testResults "c:\FantasyMerchant\Logs\editmode-test-results.xml" -logFile "c:\FantasyMerchant\Logs\editmode-test-run.log"`

## 10) Final Production Gate

- [ ] Unity Console has no blocking errors at startup and after one in-game day.
- [ ] New Game -> Save -> Load -> Day End -> Invasion flow passes.
- [ ] Economy remains stable under 3+ day simulation.
- [ ] GitHub `main` includes latest code and checklist updates.
