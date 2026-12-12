# Version 51 campaign panel, 12 December 2026

Normal difficulty, 1452 start, all five focuses, four offline workers per panel. The 100 Historian runs used the standard 20-seed panel. The 100 Machiavelli runs used 71837, 104729, 286031, 392699 and 580621. Each Machiavelli strategy faced the same 25 starts. All 25 control traces matched their Historian counterparts. The panels therefore include 25 deliberate repeats. The 75 variations share five seeds. Do not treat 200 runs as independent player observations.

## Results

| Historian focus | Wins out of 20 | Median siege days | Hunger observed |
|---|---:|---:|---:|
| Fortifications and Artillery | 9 | 117 | 4 |
| Mobilisation | 14 | 108 | 4 |
| War Economy | 10 | 119 | 6 |
| Faith and Unity | 12 | 147.5 | 6 |
| Diplomacy and Spycraft | 12 | 115 | 4 |

| Machiavelli strategy | Wins out of 25 | Gained vs control | Lost vs control | Hunger observed |
|---|---:|---:|---:|---:|
| Historian control | 16 | 0 | 0 | 4 |
| Repair below 35% | 6 | 0 | 10 | 3 |
| Larger food buffer | 15 | 1 | 2 | 4 |
| Daily relief attempts when eligible | 15 | 3 | 4 | 8 |

Historian won 57 campaigns and Machiavelli won 52 across its four strategies. Historian reached the final stand in 81 campaigns, winning 53 there. Four other wins came from defeating the field army. The runner picks the first final stand order. Test each legal alternative from identical late saves before adjusting difficulty.

Waiting until 35% wall health instead of 80% reduced repair actions from 690 to 492 and cost ten wins. Four seeds lost wins and one was unchanged. Test intermediate triggers on the remaining seeds. A change to repair timing also changes subsequent decisions and random draws.

Historian won 9 of 24 campaigns with hunger and 48 of 76 without. All 11 popular-support defeats occurred 6 to 22 days after the first observed hunger day. Longer campaigns have more time to encounter shortages. In five Historian runs the treasury still held at least 10,000 gold with zero whole provisions at the end, including two victories. Check the market supply and remaining purchase allowance when hunger first appears. Try forecasting the gap to the next shipment before increasing starting food. The larger buffer alone improved one result and worsened two.

Historian recorded unavailable Diplomacy options in both story8 and story15 in every Diplomacy start. Test different preparation sequences that satisfy their prerequisites. Focus counts cover choices tagged focus, excluding opening choices. They do not measure every opportunity in the game.

## Reproduction

Run from the root with fresh output directories.

```powershell
.\Tools\balance.ps1 run --policy historian --workers 4 --batch output\hist100
.\Tools\balance.ps1 run --policy machiavelli --workers 4 --seeds '71837,104729,286031,392699,580621' --batch output\mach100
.\Tools\balance.ps1 SmokeTest
```

Early attempts stopped on the automatic tax audience. The QA driver now chooses its weakest faction using the actual treasury buttons and returns to the council. The complete reruns replace partial attempts. Regression examples include Historian seed 918041 focus 2 and seed 104729 focus 4. No player rules changed. Local evidence is under output/d12, with h3 and m3 holding the final panels. The two panels contain 28,124 sampled turns.

All 20 SmokeTest suites passed. Each toured the Standard campaign guide, tested archive restoration, detected a deliberately invalid resource and a stalled process, then compared four reference campaigns with serial and parallel lightweight runs. Across repetitions all reference traces matched. These are repeated fixed cases and do not add to the balance sample.
