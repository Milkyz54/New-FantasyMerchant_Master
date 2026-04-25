# Unity Play Mode Smoke Script (5 Minutes)

Purpose: quick confidence pass before handoff/build upload.

## Preconditions (30s)

1. Open `Assets/Scenes/Main.unity`.
2. Run `Tools/FantasyMerchant/Setup/Rebuild Main Scene Objects`.
3. Save scene if Unity prompts.

## Step 1 - Hero Panel Validation (60s)

1. Enter Play Mode.
2. On `HeroManagementPanel`, set:
   - Hero ID: `INVALID`
   - Heart ID: `HEART_T1`
3. Expected:
   - Berserker/Guardian/Trader buttons are disabled.
4. Change Hero ID to `HERO_FALLBACK`.
5. Expected:
   - Buttons become enabled.

## Step 2 - Specialization Action (60s)

1. Keep Hero ID: `HERO_FALLBACK`, Heart ID: `HEART_T1`.
2. Click `Use Heart: Trader`.
3. Expected:
   - Status text updates with specialization success/failure message.
   - No exceptions in Console.
4. Repeat once with `Use Heart: Berserker`.
5. Expected:
   - Action resolves cleanly; no null-reference errors.

## Step 3 - Hero Swap Cooldown (60s)

1. Trigger dungeon hero swap via panel flow or debug UI hook.
2. Attempt immediate second swap.
3. Expected:
   - Swap is blocked while cooldown is active.
   - Cooldown text shows remaining seconds and counts down.

## Step 4 - Building Panel Preview + Repair Flow (60s)

1. Ensure `BuildingInfoPanel` is visible in Play Mode (from scene setup tool output).
2. Trigger panel `Show` flow for a known building (for example `WATCH_TOWER`).
3. Expected:
   - `Next upgrade` preview text appears (tier + heart id + amount), or explicitly reports max tier/locked.
   - `Repair cost` preview text appears (gold + optional heart requirement), or reports `no damage`.
4. If possible, apply sabotage path to damage the same building, then reopen panel.
5. Expected:
   - Repair preview changes to actionable cost after damage.
6. Trigger `Repair` action.
7. Expected:
   - Building repair resolves without null-reference exceptions.
   - Repair preview returns to `no damage`.

## Step 5 - Core Loop Sanity (60s)

1. Run a short dungeon encounter.
2. Clear encounter and return to Main flow.
3. Expected:
   - Return to `Main` works.
   - Reward/ledger updates without errors.

## Step 6 - Exit Criteria (30s)

Release candidate is smoke-pass ready when all conditions hold:

- No runtime exceptions in Console.
- Hero panel buttons gate correctly for invalid/valid IDs.
- Specialization actions execute without broken wiring.
- Cooldown behavior is visible and enforced.
- Building panel preview/wiring is present and updates before/after repair actions.
- Main <-> Dungeon loop remains intact.

## If Any Step Fails

1. Stop release packaging.
2. Capture:
   - Failing step number
   - Console error line(s)
   - Scene and object involved
3. Fix and rerun full 5-minute script from Step 1.
