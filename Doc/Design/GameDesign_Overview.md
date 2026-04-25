# Game Design Overview

This document captures the gameplay intent used to evaluate feature fit and prioritization.

## 1) Core Loop Intent

Primary loop:
1. Prepare in `Main` (manage heroes, city, economy, resources).
2. Enter dungeon/boss activities for combat rewards.
3. Return to city, process income/costs, upgrade/repair, and plan next run.

Design goal:
- Balance risk/reward between combat progression and city/economy stability.
- Force meaningful tradeoffs (hero specialization choice, swap cooldown, debt pressure).

## 2) Win / Lose Direction

Current prototype direction (subject to future tuning):

- **Progress / soft-win trajectory**
  - Build sustainable economy (income > maintenance + loan pressure).
  - Keep city intact under raid/delinquency pressure.
  - Improve hero capability via grade/specialization and stable resource flow.

- **Failure / fail-state trajectory**
  - Repeated severe delinquency causing system lock pressure (hero labor strike + sabotage).
  - Economy collapse where player cannot recover maintenance/loan loops in practical time.

Note: final formal win/lose screens can be added later; current systems model progression/failure pressure through runtime loops.

## 3) Target Session Length

- **Micro session:** 5-10 minutes
  - Quick daily cycle checks, small dungeon run, one or two management decisions.
- **Standard session:** 20-30 minutes
  - Multi-loop play: dungeon -> city maintenance/repairs -> hero/city upgrades -> next push.

## 4) Feature Fit Heuristic

A new feature is a fit when it improves at least one:
- combat decision depth,
- economy/city tradeoff depth,
- readability of player feedback (UI clarity),
- long-term progression pacing.

A feature is likely out-of-scope when it adds complexity without affecting the loop above.
