# Version 51 development and simulation audit · 12 December 2026

**Use the runner for regression testing. Build an active council policy before tuning difficulty.** Both tested policies rested every time. The game knew how to tax, ration and buy supplies. The player never asked it to change course.

## Evidence and limits

GitHub development branch main-current-november-2026 and tag v51 matched local base 8bed0ce21f6261e88f6764a440c7f795a25429d7. All 3,963 tracked paths were present with Windows long paths enabled. Every tracked Assets file had metadata, direct dependency versions matched the lock and the local Yarn package was present. Keep checkouts short, especially for Windows backup staging. The released Windows ZIP matched GitHub SHA-256 ce9ccf6f50a8344bc367508f0fdfe7ba22dbf7e1859e4e30988136ac5a02fcdf.

Unity 2022.3.15f1 matches the project and player. Editor licence inactive. No fresh Unity import, editor suite, clean export or exhaustive artwork validation. Bundled Roslyn compiled 366 runtime sources plus a temporary test driver against shipped dependencies. Only unused and unassigned field warnings. A private player with this assembly exercised New campaign, Standard, Begin campaign, and Start at the Siege from a real preset. Both traversed all 14 steps, highlights, nine detail returns, Previous, Next and Done without advancing time. Ironman skip wrote its checkpoint. Automated button invocations exercised the callbacks. Treasury and walls were visually reviewed at 1280×720. The siege route also ran at 1600×900. The tutorial is suppressed in normal automated campaigns, so those runs are separate evidence.

Corrected the overview and its shared mechanics articles, including market price bands versus fixed siege prices, weekly tax commitment, ration tradeoffs, fleet restrictions, relief, intelligence, engineering, moat work, sallies, Rest, research timing and siege-start wording. No layout or balance changes. All council targets resolved. Two outdated assertions were repaired. Medical accounting still checks the exact fractional stock while prose follows whole-unit display. Provincial replay differed only in integer key ordering, verified by comparing both snapshots. Sorting retains every key and value. Monastic 36, provincial food 31, provincial war 1,343 and engineering 3,088 checks passed. Eighteen separate seeded assault fixtures passed.

## Campaign engine

The shipped player runs actual campaign scenes, Yarn, production orders, time progression, enemy director and endings. The private overlay replaces duplicate V51 driver registrations. A second failure involved a long Windows preset backup path. Shorter paths fixed it. The lightweight adapter is pinned to the reviewed release assembly. It skips archive serialization, validation, writes and preset export while preserving checkpoint counters and palace accounting. Never use it to test saving. Workers use isolated preferences and per-case saves. Full mode writes archives. Neither default policy loads them.

Invalid infantry and stall injections were detected. Full versus light matched on 82 samples at seed 4530 and a day-zero death at siege seed 4531, serially and concurrently. The latter chose to lead the charge in story23. An additional siege start at seed 1 from the 4530 preset matched for 63 samples. Full smoke replayed two campaigns in reverse order exactly. Scripted replay of focus-aware case 003 matched. Comparisons cover observed turn state, decisions and ending. They cannot guarantee every RNG source or future seed. Watchdogs, turn and step ceilings, numeric checks and saved traces catch many failures. Add terminal invariants, missing ending detection and diagnostic captures for unhandled modal buttons. The full 100-slot acceptance suite was not run.

## Matched panel

Normal difficulty, 1452 starts, five focuses × seeds 4530, 4531, 921, 1453 × two policies. Run Tools/balance.py run --workers 2 --seeds 4530,4531,921,1453 --policy baseline --batch output/baseline and repeat with focus-aware in both places. Export using [the runner instructions](BALANCE-RUNS.md). Local evidence under output includes metrics.csv, both balance-runs.jsonl files and h51 diagnostics.

| Policy | Completed | Mean / median siege days | Public support | Final stand loss | Poison | Wins |
|---|---:|---:|---:|---:|---:|---:|
| Baseline | 20/20 | 53.2 / 55 | 13 | 6 | 1 | 0 |
| Focus-aware | 20/20 | 52.65 / 55.5 | 10 | 10 | 0 | 0 |

Mean 52.925, median 55, range 28–91. Focus-aware survived longer in 10 pairs, shorter in nine and tied once. Four seeds give little precision. Survival differences do not establish focus strength. Two workers took 95.84 s plus 6.94 s setup, 25.0 campaigns/minute during execution or 23.4 including setup. Mean process duration 4.65 s, effective wall cost 2.40 s per case, mean CPU 4.75 core-seconds, about 1.98 cores combined, peak individual working set 328.4 MiB. No combined RAM or audio profile. Seed 4530 took 8.78 s full and 4.77 s light. Siege seed 1 took 7.03 and 3.78 s. At this mix 1,000 cases project to 40 minutes before setup and retries. Stronger players surviving longer will cost more.

Median whole provisions were 6,000 at siege start, 1,903 at day 30 (39 survivors) and 66 at ending. Median gold was 69,750, 71,813 and 72,041 respectively. All 23 public support losses experienced hunger and ended with at least 9,007 gold. Two other campaigns experienced hunger. Blockade and finite merchant stock limit what cash can buy. Compare early stockpiling against late buying before attributing these losses to food policy. All 1,165 completed convoys out of 1,474 dispatched matched their scheduled dates in sampled state. None outstanding was overdue. This tests scheduling, not every cargo amount.

The bot selects the requested opening focus, chooses random unlocked preparations (400 total) and random available event options (2,881 choices). Focus-aware prefers the first matching tagged option. Both rest for all 2,792 council orders. No intentional diplomatic requests, stockpiling, taxation changes, fleet management, research purchases, repairs or sallies. Automated achievement restrictions can narrow the available pool. Legacy specialist branches are separate and sometimes write state directly. Combat uses production resolution with scripted timing, reserve, sortie and guard decisions. Final stand favours the first order. All 130 assaults emitted engineering records. Six extreme ratios remain recorded warnings consistent with the production probe. Investigate separately. No difficulty changes justified.

## Next cycle in priority order

| Priority | Proposal and benefit | Estimate | Risk |
|---|---|---|---|
| 1 | Historian. Use legal purchases and orders. Forecast shortages, compare aid dates and blockade, manage rations, defence and diplomacy. Measure coverage against the passive control. | 2–4 days | Medium, policy bias |
| 2 | Smoke Test. Gate each candidate on fault detection, full/light comparison, long siege, archive round-trip and menu tour. Keep the failing decision stream and first difference. | 1–2 days | Low |
| 3 | Version comparisons. Store stable ending IDs, build and policy hashes, paired seeds, first hunger and missed opportunities. Bootstrap by seed. Gate regressions before proposing difficulty changes. | 1–2 days | Low |
| 4 | Machiavelli. Vary legal strategies, rank unusually profitable loops and rarely used technologies, replay outliers on held-out seeds and full saves. | 3–5 days | Medium, overfitting |
| 5 | Benchmark four isolated workers against two. Best case twice the throughput. Profile UI searches, audio initialization, allocation and trace flushing first. Graphics already disabled. | 0.5–1 day | Medium, contention |

Retain one process per case for now. A faster driver should call the same rules and compare against golden player traces. Avoid a second rules engine. Profile before extracting simulation state or pooling processes. Consider larger changes only if thousands of active campaigns exceed the budget.

Director decision for later work — choose Historian priorities and the intended difficulty benchmark. No balance or architectural changes made. No publication.
