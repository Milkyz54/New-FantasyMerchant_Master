# Fantasy Merchant

Unified project workspace for the core Unity game.

## Project Structure

- `Assets/Scripts` - active runtime and editor systems (core, economy, combat, farm, city, UI, tools)
- `Assets/Resources/Data` - active CSV source data loaded by runtime systems
- `Assets/Tests/Editor` - editor/unit style regression tests
- `Archive` - archived original prototype scripts/data/prefabs kept for reference (excluded from Unity compile)
- `Doc` - concept PDF, alignment notes, and normalized/raw planning datasets

## Integration Rules

- Active game code lives only in `Assets/Scripts`
- Active CSV files live only in `Assets/Resources/Data`
- Prototype-only content stays in `Archive`
- Avoid duplicating runtime classes under different folders

## Bootstrap Flow

Runtime starts from `GameBootstrapper` in `Assets/Scripts/Core` and wires systems in dependency order:

1. CSV + data library
2. inventory/time/ledger/market
3. environment + warning + daily cycle
4. hero/farm/crafting/combat
5. login + save + session init

This keeps old and new systems merged in a single source-of-truth structure.
