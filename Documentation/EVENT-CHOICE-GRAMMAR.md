# Event choices and outcomes

Start a choice with the order in a short sentence. Follow it on the same line with context where the player needs it. In direct conversation, the opening can be the exact words the Emperor says. Keep the existing character voice and event account.

The interface emphasizes the opening and places commitments and chance underneath. An unavailable choice shows its requirement in grey. State fixed prices and contracted quantities openly. Describe uncertain commitments in terms such as troop losses or warships at risk. Show the expected reward beneath the order. Warn about a grave consequence that the Emperor can foresee.

| Chance of success | Label |
|---|---|
| 100% | Certain |
| 90% to under 100% | Expected |
| Above 55% to under 90% | Likely |
| 45% to 55% | Even |
| 25% to under 45% | Unlikely |
| 10% to under 25% | Slim |
| Under 10% | Remote |

Use the Council's terms for resources and support. Use points for changes to a support percentage. Use **you** for the Emperor in narration and **we** where a speaker means their court, army, or city.

## Yarn annotations

Annotations follow the existing choice conditions and focus tags. Use underscores for spaces and double underscores between details.

- `#cost:7500_gold` records a known commitment. `#cost:Varangian_losses__warship_losses__one_Secret` gives the direction when exact losses belong in the inspection.
- `#odds:65` uses the actual chance of the stated objective. Use `#odds:rumeli` or `#odds:naval` for their existing dynamic calculations.
- `#need:iVarangians:50` supplies the reason when the available count is below the requirement. The Yarn condition still controls the choice. For a complex condition, use an accurate `#locked:` explanation if a specific reason can be stated.
- `#inspect:` adds known exact details. Use `#intel:camp` for Ottoman information available at six camp agents, `#intel:galata` for the neutral Galata decision, and `#intel:public` for details known independently of camp intelligence. Players inspect details with the mouse or keyboard focus.
- Add `<<EventVerdict success>>` and `<<EventVerdict failure>>` inside the existing branches of a clear attempt. Use the event account for ambiguous or mixed outcomes. The verdict never calculates or repeats the roll.

The outcome preserves the chosen order and the account, then lists what changed. Author changes through the existing campaign commands so the report reads the actual state deltas, including any caps.

Keep the Emperor’s order and its purpose in the main sentence. Put commitments in `#cost`, gains in `#reward`, and the likelihood of an attempted objective in `#odds`. Use `#cost:None` for an explicitly free alternative. Use `#terms` for strategic consequences, timing and qualifications. If a figure depends on campaign state, place its existing Yarn expression after a spaced vertical bar (` | `) in the localized line. The card displays this preview below the order and the journal records the order alone. Distinguish certain payments from resources at risk, and conditional gains from guaranteed deliveries. Outcomes may confirm the actual transaction after selection.

## Whole numbers in player-facing accounts

Show resource balances, changes and percentages in whole numbers. Derive ledger changes from the displayed opening and closing balances. Show complete days of supplies by rounding down. Express fractional multipliers as whole percentages and small recurring rates over a clearly labelled longer period. Keep full precision in simulation, eligibility checks and saves.
