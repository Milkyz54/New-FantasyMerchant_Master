# Fantasy Merchant Pre-Release Verification (2026-04-26)

## Automated Checks (PASS)

- Git working tree clean (`git status` empty).
- Build scenes configured:
  - `Assets/Scenes/Main.unity`
  - `Assets/Scenes/Dungeon.unity`
- No linter errors in `Assets/Scripts` and `Assets/Tests`.
- No duplicate C# filenames in `Assets`.
- No duplicate class names in `Assets`.
- No leftover `DropCalculator` class file.
- No `TODO/FIXME/HACK/XXX` markers in runtime scripts.
- No duplicate `class` declarations detected across runtime/editor C# sources.
- Wiring consistency verified for:
  - `heroSpecializationBalance` across bootstrap, validator, and scene wiring tests.
  - Hero specialization default button methods across UI panel and setup tool.
  - `BuildingInfoPanel` preview references (`upgradePreviewText`, `repairPreviewText`) via setup tool + scene wiring tests.

## Runtime Hardening Confirmed

- Hero panel now auto-resolves missing runtime references.
- Hero specialization action buttons are validation-gated (disabled on invalid IDs).
- Hero/Heart input fallbacks are safe (`input -> default -> active hero`).
- Exchange system auto-resolves roster/inventory dependencies.
- Invalid specialization (`None`) does not consume hearts.
- Roster cooldown state resets on re-initialize.
- Building repair now supports CSV-driven costs with safe refund path if mixed-cost payment fails.
- Building upgrade/repair preview queries are exposed via non-mutating APIs before action commit.
- Hero reroll now uses isolated local RNG and no longer mutates Unity global random state.
- Market sell flow now rejects overflow-prone transactions and validates amount/item inputs.
- Save payload now includes integrity signature and rejects tampered payloads while preserving legacy load fallback.
- First Boss Heart drop can be guaranteed for onboarding WOW flow and emits celebration status.
- Boss raid warning now supports soft-intro mode that can end without immediate attack.

## Editor/Test Coverage Confirmed

- `Assets/Tests/Editor/MainSceneWiringTests.cs`
- `Assets/Tests/Editor/HeroSystemsTests.cs`
- `Assets/Tests/Editor/CityBuildingSystemTests.cs`
- `Assets/Scripts/Tools/Editor/BootstrapReferenceValidator.cs`
- `Assets/Tests/Editor/BossHeartSystemTests.cs` (first-drop guarantee coverage)
- `Assets/Tests/Editor/BossRaidManagerTests.cs` (soft-intro warning coverage)
- `Assets/Tests/Editor/SaveSystemTests.cs` (tamper-signature rejection coverage)
- `Assets/Tests/Editor/MarketSystemTests.cs` (overflow transaction rejection coverage)

## Manual In-Editor Smoke Test (Recommended Before External Build)

1. Run `Tools/FantasyMerchant/Setup/Rebuild Main Scene Objects`.
2. Enter Play Mode in `Main.unity`.
3. In Hero panel:
   - Verify invalid IDs disable specialization buttons.
   - Verify valid `HERO_*` + `HEART_T*` enable buttons.
   - Verify applying specialization updates status text.
4. Verify hero swap cooldown counts down and blocks immediate re-swap.
5. Verify building panel preview and repair flow updates before/after damage.
6. Verify delinquency loop (loan/maintenance -> penalties -> sabotage -> repair) resolves cleanly.
7. Verify dungeon clear returns to Main and reward/gold flow still works.

## Release Readiness Status

Current codebase is stable under available automated checks and wiring validation.
Proceed to Unity Play Mode smoke test for final runtime confidence before release packaging.

Play script reference: `Doc/Dev/Unity_PlayMode_Smoke_5min.md`
