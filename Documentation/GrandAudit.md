# Saving Constantinople · 1,000 campaign audit

13 December 2026 · Normal difficulty, 1452 start · private Unity players

## Director's brief

**Keep the current combat numbers while testing relief and warning design.** A responsive strategy won 69 of 100 games against 48 on the same starts for Historian. The novice rules won 1 of 75. These differences measure scripted strategies. They say little about the percentage of people who would win.

**The first hungry day is a design opportunity.** All 160 public-support defeats had hunger recorded. Median time from first hunger to defeat was 15 siege days, with at least a week in 155 cases. Waiting for support below 25% left a median of three days and a week in just 38 cases. Of 278 games with hunger, 118 ended some other way. Give a clear course of action without predicting defeat.

**The decisive encounter is usually the final stand.** 777 campaigns reached it, producing 440 defeats and 337 wins. Of those wins, 302 were ordinary survivals, 34 cost the Emperor his life and one involved the enemy standard. All other wins came from exhausting Ottoman infantry. No one reached a 240-day victory. Before adjusting that target, test whether dedicated endurance play can attain it.

## Main results

1,000 terminal campaigns, 136,996 turns, 7,096 assaults, 23,662 repairs, 15,241 relief actions, 2,040 sallies and 38 counter-battery orders. Median siege duration was 117 days. There were 373 wins, 440 final-stand losses, 160 public-support losses, 26 poisonings and one day-zero death after story23. Low usage partly reflects which orders bots can take.

| Strategy | Wins | Median siege days |
|---|---:|---:|
| Adaptive | 69/100 | 126 |
| Diplomat | 43/75 | 140 |
| Economy | 39/75 | 113 |
| Naval | 24/50 | 126.5 |
| Historian | 70/150 | 138 |
| Machiavelli mixture | 70/150 | 122 |
| Aggressive | 27/75 | 107 |
| Exploit probes | 16/75 | 75 |
| Fortress | 12/75 | 145 |
| Unconventional | 1/50 | 92 |
| Chaos | 1/50 | 100 |
| Novice | 1/75 | 114 |

The main matrix shares 30 seeds and five focuses across policies. Machiavelli rotates control, reserve, granary and envoys. Its 38 controls replay Historian. All 38 matched the ending and duration, 37 matched every recorded state fingerprint. In 037 and M144 the first divergence involved the sea adviser flag at turn index 144. Both lost public support on day 162. Treat timing-sensitive presentation fields separately in future determinism tests. Four additional pilot replays matched throughout.

Adaptive tries to buy grain below 35 days, repair below 75% wall health, commission up to 200 archers every three days with a 10,000 gold reserve, support a struggling faction, research and seek relief every second day or sooner below 25 days of grain. Major actions depend on health and availability. Relative to Historian, it rescued 30 starts and lost nine previously won. The paired change was +21 percentage points, with an exploratory 95% seed bootstrap interval of +10 to +32. Fortress survived longer but requested no relief and ended with a mean of just 543 gold.

## Fresh tests of the strategy

On six new seeds crossed with all five focuses, the adaptive policy won 22/30. Each comparison changes one rule. Later actions and random draws can diverge.

| Change | Wins | Wins gained / lost | Median siege days |
|---|---:|---:|---:|
| Adaptive baseline | 22 | — | 131 |
| Disable relief orders | 2 | 0 / 20 | 138.5 |
| Skip scheduled archer orders | 23 | 5 / 4 | 132.5 |
| Repair below 35% instead of 75% | 20 | 3 / 5 | 102 |

**Relief was the largest dependency.** Disabling it lowered wins by 66.7 percentage points (seed bootstrap −83.3 to −53.3). It also raised mean assaults from 6.13 to 9.93 and cut mean terminal gold from 13,171 to 555. The policy ranks eligible allies by expected supplies and soldiers, using exact acceptance chance and travel time. It triples the weight of food below 45 days of stores. It can also expedite urgent grain, but the 679 observed actions were 378 commitments and 301 refusals. No ally committed twice in the same game. Commitments do not guarantee arrivals.

The policy without scheduled archers made 814 appeals and received 439 commitments. Five of its wins cost the Emperor his life versus two with archers. This is a substitution effect worth testing. Compare a fixed aid budget, a human-visible ally ranking, and a domestic recruitment path on the same starts. Keep relief valuable. Test alternatives before reducing it.

## Focus, adversary and exploitation

Fortifications won 57/202, Mobilisation 98/202, War Economy 53/200, Faith 92/198 and Diplomacy 73/198. War Economy finished with mean gold of 38,356. Check whether players have useful late purchases and know when to abandon cash reserves. Focus rankings are mixed across strategies and event paths.

**Can the player win by waiting?** X063, seed 1077449396, Faith, won on siege day 37 with no recorded major orders, purchases or commissions. The bot still prepared, governed, handled events and fought. In 75 fresh low-intervention campaigns, Faith won 2/15, both martyr endings (SP063, SP133), and other focuses won 0/60. Treat the early result as a rare rescue, with weak evidence for a repeatable exploit.

The cautious Ottoman personality coincided with 81 public-support losses in 320 campaigns and median duration of 143 days. Aggressive had 11/205 and 105 days, balanced 68/475 and 111 days. Personality shares seed effects. Force each personality on identical starts before attributing these gaps to AI. In the 50 development runs, minimum recorded Ottoman morale was 62, above the discipline triggers. This sample leaves morale collapse untested.

The automation could directly request extractive taxation outside War Economy. The ordinary UI already restricts that choice. Enforced the restriction in the experimental bot and found zero illegal plan samples in accepted traces. Add a shared rule in the transaction layer if any other entry point exposes this. No reliable unlimited resource loop was demonstrated. Dedicated save/reload abuse, repeated dialogue rewards and every minigame remain outside this sample.

## Sea, victory rules and private variants

* Full Ottoman dominance in 119,116 of 120,996 siege snapshots (98.4%). Zero imperial dominance. An early fleet and mission change cut full dominance from 3,587/3,637 to 2,277/3,599 in the intervention. It won 14/30 versus 13/30, with seven gains and six reversals. The intervention changes two things. Separate construction from mission choice next.
* In all 36 field victories, the three relevant infantry pools were exhausted while 4,664–30,300 mounted troops remained. The previous text overstated the victory. The new text says the infantry is spent. The rule and achievement remain intact.
* Active final orders won 26/50 against 25/50 for holding. Seven victories cost the Emperor his life against zero for holding. Show personal risk before the decision.
* Version 51 won 14/30 versus 15/30 for QA52 across six seeds. Six gained, five lost. QA52 won 25/50 versus 27/50 on development. Six gained, four lost. Neither comparison establishes a clear difficulty shift.
* On 25 shared starts, development won 15. Also requiring light cavalry depletion gave 14. Adding an 85% final threshold gave 13. Requiring 100% and increasing the tested casualty coefficient from .27 to .35 gave nine. These are cumulative experiments. Avoid shipping the combined change on this evidence.

## Evolutionary optimisation

Six candidates per generation, three generations, four shared scenarios per generation, 72 training campaigns. Nine genes control repair, relief, food, recruitment, taxes, technology, final orders, raids and health. Keep the top two, mix genes independently and mutate with probability .22 per gene. Wins scored 1,000 each and defeats scored days survived. This rewards long losses. One shared early death removed one of four scenarios for all six candidates in a generation.

The final candidate g95_2_55_0_5_0_2_0_35 repaired early, sought frequent relief, aimed for 55 days of grain, skipped recruitment and research, varied early final orders and led the last wave when available. It won 21/50 on unseen starts against Historian's 29/50. Seven gains and 15 losses, −16 points (seed bootstrap −32 to −4). **Keep the adaptive strategy as the next benchmark.** Train on more starts, rotate the five focuses evenly, score Emperor survival separately, retest finalists against fixed opponents and reserve a new blind panel. A training win does not establish a stronger player.

## Player-facing priorities

The first three copy changes are implemented locally. The remaining items are proposals, in priority order. Costs are relative. These are engineering and design observations supported by bot traces, existing UI captures and a private final-stand test. Human comprehension has yet to be tested.

| # | Improvement | Effort |
|---|---|---|
| 1 | Explain why infantry exhaustion ends the siege | Done |
| 2 | State the 70% goal on the last wave | Done |
| 3 | Give the hold order different wording for ammunition, reserves and personal safety | Done |
| 4 | At first hunger, link directly to the soonest available food source | Small |
| 5 | Put days of food beside the arrival date of the next grain shipment | Small |
| 6 | Sort allies by arrivals before stores run out, respecting intelligence limits | Medium |
| 7 | Distinguish an appeal, a promise and a delivered shipment in the journal | Small |
| 8 | Preview the revised arrival date when expediting aid | Small |
| 9 | Show ships needed to escape full blockade and resulting market grain | Small |
| 10 | Show the difference between contested waters and control on the fleet screen | Small |
| 11 | Flag the Emperor's personal risk before the last order | Small |
| 12 | Preview repair cost alongside remaining reserves after the order | Small |
| 13 | Show the remaining public-support trend alongside food ration changes | Medium |
| 14 | Give a first-siege prompt when the player has viable unused diplomatic options | Medium |
| 15 | Add an ending timeline with the first food shortage, last relief and decisive breach | Medium |

## Evidence and reruns

The ledger contains 1,607 accepted terminal records including 1,000 main, 72 training, 100 holdout, 195 stress, 30 V51, 50 development, 75 variants, 50 final orders, 30 fleet, four replays and one unused spare. These are not independent samples. Matched comparisons use the same seed and focus. Intervals use 3,000 bootstrap resamples of seed groups with equal seed weights. Small panels and multiple comparisons warrant fresh replication.

The primary player is the QA52 development sibling with the test save hook, build fingerprint d2a4d4a6280ac5eb533b80b1bac643b7f1f2c03959165aa3642cd5bda4fc0ae1. Retail V52 lacks that hook. V51 used its own private copy. Development used a frozen C# snapshot of c81aa29 plus local changes on QA52 content, compiled with the Yarn generator. It was not a full content export. The dashboard and CSV files are in output/ga52/review. See snapshot/sources.json and snapshot/git.txt under the batch for exact provenance.

Rejected records comprise 13 development startup failures before Yarn generation was restored and one Council visitor-state false alarm. ReC072 replaced C072 on the same settings. ZC072 is excluded from the main panel. The separate diagnostic set of 48 training runs and four replays was discarded before the clean experiment after the tax issue. Private counter-battery pricing used a seed-derived campaign ID. Production saves and balance rules were unchanged. The updated final-stand test passed 19 checks including the terminal checkpoint. The balance unit suite passed eight tests. SmokeTest verify-833402 passed on the same QA52 build, including invalid resource and stall detection and four parallel matches against serial references.

Use the studio root with fresh output, four isolated workers, the preserved QA52Balance player, Version-51 and Unity 2022.3.15f1. Run each step after the preceding step succeeds. The source freeze is automatic at the start of grand_audit. Keep inputs stable throughout. A new source revision is a new experiment.

```powershell
python Tools/balance.py smoketest --build output/QA52Balance
python Tools/balance.py run --build output/QA52Balance --policy historian --workers 4 --master-seed 520001 --batch output/NEW
python Tools/grand_audit.py output/NEW
python Tools/grand_stress.py output/NEW
python Tools/grand_report.py output/NEW --verify
```

Open review/dashboard.html locally. Main is the default filter. Clear role when switching cohorts. Matched comparisons always use the full data. Inspect replication.csv for exact state agreement and invalid.json for rejected cases. A HALT file in the batch directory pauses new dispatch in the experimental runner.
