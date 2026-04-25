# Contributing to Fantasy Merchant

This guide defines the default workflow for code, content, and release contributions.

## 1) Branch + Commit Workflow

- Branch from `main` using a focused name:
  - `feature/<short-topic>`
  - `fix/<short-topic>`
  - `docs/<short-topic>`
- Keep commits small and reviewable (one concern per commit).
- Use commit messages that explain why the change was needed.

## 2) Local Setup (First Time)

1. Open project with Unity `6000.3.12f1`.
2. Open `Assets/Scenes/Main.unity`.
3. Run `Tools/FantasyMerchant/Setup/Rebuild Main Scene Objects`.
4. Run `Tools/FantasyMerchant/Validate/Validate Main Bootstrap References`.

Reference docs:
- `README.md` (quick run summary)
- `Doc/Dev/Unity_Quickstart_For_Mew_Illustrated.md`
- `Doc/Dev/Unity_PlayMode_Smoke_5min.md`
- `Doc/Design/GameDesign_Overview.md`

## 3) Coding Rules

- Keep gameplay tuning in CSV files under `Assets/Resources/Data`.
- Prefer extending existing systems over creating parallel duplicate flows.
- If you add UI dependencies, also update:
  - `Assets/Scripts/Tools/Editor/PrototypeImplementationTool.cs`
  - `Assets/Tests/Editor/MainSceneWiringTests.cs`
- If behavior changes, update relevant docs in `Doc/Dev`.

For AI/Cursor-specific do/don't constraints, follow `AGENTS.md`.

## 4) PR Readiness Checklist

- [ ] Scope is clear and limited
- [ ] No unrelated file changes
- [ ] Lint/IDE diagnostics resolved for changed files
- [ ] Duplicate filename scan (`*.cs`) completed
- [ ] Duplicate class name scan completed
- [ ] Scene/setup wiring integrity verified (`Rebuild Main Scene Objects` + validator)
- [ ] Relevant editor tests in `Assets/Tests/Editor` pass
- [ ] Wiring/tooling updated if UI/bootstrap references changed
- [ ] README/docs updated for user-visible behavior or workflow changes
- [ ] Manual smoke script pass completed (`Doc/Dev/Unity_PlayMode_Smoke_5min.md`)

## 5) Reviewer / Approver

- Default code owner and final approver: project owner (Mew).
- Until a reviewer pool is defined, changes should not be merged without owner review.
- Suggested future extension: add reviewer list by area (`Core`, `UI`, `Economy`, `Docs`).

## 6) Release Gate

Before tagging/releasing, run:

- latest dated `Doc/Dev/PreRelease_Verification_YYYY-MM-DD.md`
- `Doc/Dev/Release_Readiness_Checklist.md`

Release should be blocked if any checklist section fails.

Pre-release doc workflow:
1. Copy the most recent `PreRelease_Verification_YYYY-MM-DD.md`.
2. Rename with current date.
3. Update findings for the current release candidate before merge/tag.
