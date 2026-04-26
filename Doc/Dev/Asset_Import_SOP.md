# Fantasy Merchant Asset Store Import SOP

Purpose: import third-party assets safely without destabilizing core gameplay/runtime systems.

## Scope

- Applies to all Asset Store packages (art, audio, VFX, tools, scripts, editor extensions).
- Applies to all branches that may later be merged into `main`.

## Non-Negotiable Rules

- Never import directly into core runtime folders.
- Never overwrite project core scripts with vendor scripts.
- Treat every asset import as a change request that requires validation.
- Keep package source files isolated from production-ready assets.

## Required Folder Policy

- Incoming raw package content: `Assets/Art/AssetStore/_Incoming`
- Curated production assets: `Assets/Art/Production/*`
- Runtime-facing configuration/profile: `Assets/Resources/Config/*`

If a package includes scripts/editor tools, keep them in a clearly isolated vendor path and do not mix with project core systems.

## Import Workflow

1. Create a dedicated branch:
   - `feature/asset-import-<short-name>`
2. Import package into `_Incoming` first.
3. Remove demo scenes, sample code, and unused assets immediately.
4. Resolve naming/path collisions before wiring any runtime reference.
5. Move only approved assets into `Assets/Art/Production/*`.
6. Keep gameplay logic integration behind adapters/wrappers in project-owned code.
7. Run validation + tests + smoke checks before merge.

## Script Safety Rules (If Package Contains Code)

- Do not modify protected core systems to fit package code.
- Prefer adapter pattern:
  - project calls adapter
  - adapter calls vendor API
- Keep vendor namespaces explicit to avoid symbol clashes.
- Reject packages that require hard replacement of bootstrap/save/economy core flows.

## Scene and Prefab Wiring Rules

- Never wire vendor objects straight into critical bootstrap references without validation.
- Re-run scene setup tooling after import:
  - `Tools/FantasyMerchant/Setup/Rebuild Main Scene Objects`
- Re-run bootstrap validator:
  - `Tools/FantasyMerchant/Validate/Validate Main Bootstrap References`

## Required Verification After Import

Run all checks below before merge:

1. Lint/diagnostics: no new errors in changed files.
2. Duplicate scan:
   - duplicate `.cs` filenames
   - duplicate class names
3. Editor tests pass for affected systems.
4. Main scene wiring tests pass.
5. Manual smoke pass:
   - `Main -> Dungeon -> Main`
   - core HUD/UI interactions
   - no runtime exceptions in Console
6. Docs updated if behavior/workflow changed.

## Risk Classification

- Low risk:
  - textures, sprites, icons, SFX, VFX-only assets with no scripts
- Medium risk:
  - animation controllers, materials/shaders, prefab-heavy UI kits
- High risk:
  - packages with runtime scripts, save/economy hooks, scene management, or input framework overrides

High-risk imports must be integrated in smaller commits and reviewed with extra care.

## Rollback Strategy

- Keep imports in isolated commits so rollback is one commit revert.
- Do not combine asset import and gameplay feature refactor in the same commit.
- If regression appears, revert import commit first, then re-apply curated subset.

## PR Checklist for Asset Imports

- [ ] Package imported to `_Incoming` first
- [ ] Unused/demo assets removed
- [ ] No core system overwrite
- [ ] No duplicate script/class conflicts
- [ ] Scene wiring validator passed
- [ ] Relevant editor tests passed
- [ ] Manual smoke passed
- [ ] Docs updated (if needed)

## Notes for Future Automation

- Consider a pre-merge script that blocks PRs when:
  - duplicate class names detected
  - import touches protected core files unexpectedly
  - validation checklist fields are missing
