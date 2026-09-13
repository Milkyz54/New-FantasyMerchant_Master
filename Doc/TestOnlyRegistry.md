# Test-Only Registry

This file tracks runtime/editor helpers that are intended for testing, debugging, or temporary fallback behavior.

## Active Test-Only Flags And Helpers

- `Assets/Scripts/Combat/Dungeon/DungeonSystem.cs`
  - `allowDropsOutsideDungeonForTesting`: allows drops outside the `Dungeon` scene for testing only.
  - `TryGrantItemDropsForCurrentFloor()`: backward-compatible API kept for tests/tools.
  - Runtime creation of `RuntimeMonsterSpawner` when scene wiring is missing.
- `Assets/Scripts/Combat/Dungeon/MonsterSpawner.cs`
  - Fallback ring spawning (`fallbackSpawnCount`, `fallbackSpawnRadius`) and runtime `RuntimeMonster` creation.
- `Assets/Scripts/Core/GamePhaseManager.cs`
  - `[ContextMenu("Force Phase 3")]` and `ForcePhase3()`: phase/loan test shortcut.
- `Assets/Scripts/Environment/WeatherSystem.cs`
  - `[ContextMenu("Force Heavy Rain")]` and `ForceHeavyRain()`.
- `Assets/Scripts/NPC/KappaSpawnSystem.cs`
  - `[ContextMenu("Force Spawn Kappa")]` and `ForceSpawnKappa()`.
- `Assets/Scripts/NPC/KappaNpc.cs`
  - Temporary interaction debug logs marked as test-only diagnostics.
- `Assets/Scripts/Economy/InventorySystem.cs`
  - `[ContextMenu("Give Cucumber")]` and `GiveCucumber()`.
- `Assets/Scripts/Economy/CityFinanceSystem.cs`
  - `ClearLoanForTesting()` helper for loan/delinquency reset.
- `Assets/Scripts/Combat/BossRaid/BossRaidManager.cs`
  - `ForceClearActiveRaid()` test shortcut.
- `Assets/Scripts/Map/DungeonGate.cs`
  - Temporary gate interaction debug logs.

## Cleanup Policy

- Keep these helpers while systems are still under active development.
- Before demo/code-freeze, either remove or gate test-only behavior behind a single production flag.
- Keep this file updated whenever test-only helpers are added/removed.
