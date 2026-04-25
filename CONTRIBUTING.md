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
- `README.md`
- `Doc/Dev/Unity_Quickstart_For_Mew_Illustrated.md`
- `Doc/Dev/Unity_PlayMode_Smoke_5min.md`

## 3) Coding Rules

- Keep gameplay tuning in CSV files under `Assets/Resources/Data`.
- Prefer extending existing systems over creating parallel duplicate flows.
- If you add UI dependencies, also update:
  - `Assets/Scripts/Tools/Editor/PrototypeImplementationTool.cs`
  - `Assets/Tests/Editor/MainSceneWiringTests.cs`
- If behavior changes, update relevant docs in `Doc/Dev`.

For AI/Cursor-specific do/don't constraints, follow `AGENTS.md`.

## 4) Required Checks Before PR

Run these checks and resolve issues before opening a PR:

- Lint/IDE diagnostics for changed files
- Duplicate filename scan (`*.cs`)
- Duplicate class name scan
- Scene/setup wiring integrity (`Rebuild Main Scene Objects` + validator)
- Relevant editor tests in `Assets/Tests/Editor`
- Manual smoke pass:
  - `Doc/Dev/Unity_PlayMode_Smoke_5min.md`

## 5) Pull Request Checklist

- [ ] Scope is clear and limited
- [ ] No unrelated file changes
- [ ] Wiring/tooling updated if UI or bootstrap references changed
- [ ] Tests added/updated for new behavior
- [ ] README/docs updated for user-visible behavior or workflow changes
- [ ] Smoke script still passes end-to-end

## 6) Release Gate

Before tagging/releasing, run:

- `Doc/Dev/PreRelease_Verification_2026-04-26.md`
- `Doc/Dev/Release_Readiness_Checklist.md`

Release should be blocked if any checklist section fails.
