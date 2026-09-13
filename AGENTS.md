# AGENTS Guidelines

Purpose: keep AI/Cursor edits safe, reviewable, and consistent with runtime architecture.

## Do Not Modify Without Owner Approval

- `Assets/Scripts/Core/GameBootstrapper.cs`
- `Assets/Scripts/Core/SaveSystem.cs`
- `Assets/Scripts/Core/CsvDataLibrary.cs`
- `Assets/Scripts/Economy/LedgerSystem.cs`
- `Assets/Scripts/Economy/InventorySystem.cs`
- `Assets/Scripts/Economy/MarketSystem.cs`
- `Assets/Scripts/Hero/HeroRosterSystem.cs`
- `Assets/Scripts/Hero/HeroGradeExchangeSystem.cs`
- `Assets/Scripts/Economy/CityFinanceSystem.cs`

### Stabilized — UI Polish track OFFICIAL CLOSE (verified runtime 2026-06-23)

> Marriage / propose / hero-bag purchase flow ผ่าน EditMode 1142/1142 + PlayMode 44/44 + manual runtime แล้ว — แก้เฉพาะเมื่อ owner อนุมัติ (กัน regress flow ที่ verify ยากผ่าน automated test เพราะเป็น MonoBehaviour runtime)

- `Assets/Scripts/NPC/MarriageSystem.cs`
- `Assets/Scripts/NPC/ProposeInteraction.cs`
- `Assets/Scripts/NPC/WeddingShopNpc.cs`
- `Assets/Scripts/Inventory/MarriageWeddingRingInventoryBridge.cs`

## Allowed Changes

- UI layout/text/prefab hookups (`Assets/Scripts/UI/*`, scene UI objects)
- Art/audio/VFX assets and import settings under `Assets/Art/*`
- CSV tuning rows under `Assets/Resources/Data/*` (do not break parser contracts)
- Editor utilities and docs (`Assets/Scripts/Tools/Editor/*`, `Doc/*`)
- New tests under `Assets/Tests/Editor/*`

## Required Safety Checks After Changes

1. Lint changed files and fix introduced diagnostics.
2. Recheck duplicate C# filenames and class names.
3. Keep `Main.unity` wiring consistent with setup tooling/tests.
4. Keep docs in sync when behavior or setup steps change.
5. Do not push partially integrated systems.

## Runtime Integration Rules

- Prefer CSV-driven tuning over hardcoded balance values.
- Add fallbacks for missing scene references where practical.
- When adding UI features, also update scene setup tool and wiring tests.
- When adding gameplay behavior, add/extend editor tests for critical paths.
