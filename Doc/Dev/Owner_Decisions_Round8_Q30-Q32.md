# Owner decisions — Round 8 follow-ups (Q30–Q32)

Source: owner's chat reply after the Round 8 report. Not yet merged into the Master Plan Doc (rev76); fold into §8 / §10.2 / §28 at the next Doc edit.

## Q30 — Boss raid outcome (owner wording)
- The boss raids the city for the configured duration.
- If the boss dies: the player gets the reward and a random Boss Heart drop.
- If the boss does not die and disappears when time runs out: the player gets nothing.
- Therefore the "= 50 gold when a building is destroyed" line in the Round 8 prompt is superseded; a failed raid pays nothing.

### Open gap (code vs. owner rule)
Current code ends the raid at the FIRST destroyed building and the boss disappears without dying. The owner's wording is time-based (full duration, or boss death). Not yet decided whether the early end at the first ruin stays. Changing it touches the raid flow (combat/AI constraint) and needs explicit owner approval before any prompt.

## Q31 — BIG loan coverage below §10.2 threshold
Accepted as an intentional high-risk option. Loan numbers live in `LoanPlans.csv` (tuning) and are revisited after playtest.

## Q32 — loan fallback 200/500 in CityFinanceSystem
No change (locked file, dead path while `LoanPlans.csv` loads). Unity check: confirm the CSV loads at runtime.
