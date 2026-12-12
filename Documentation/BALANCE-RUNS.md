# V51 lightweight balance runs

From the repository root in PowerShell:

```powershell
.\Tools\balance.ps1 preview
.\Tools\balance.ps1 verify
.\Tools\balance.ps1 run --seeds 4530 --focus 2 --batch output\balance-single
.\Tools\balance.ps1 run --workers 2 --batch output\balance-survey
.\Tools\balance.ps1 stop --batch output\balance-survey
.\Tools\balance.ps1 resume --workers 2 --batch output\balance-survey
.\Tools\balance.ps1 --replay output\balance-survey\balance-runs.jsonl --run 017
```

Preview is offline and starts no player. Run creates a new batch. Use a fresh directory name for each comparison. The bare survey command schedules 100 campaigns. Account for validation and replays separately before starting it under a shared execution budget. Use `--master-seed 921` to generate a reproducible fresh 20-seed panel or `--seeds '4530,4531'` for selected cases. Focus IDs follow the in-game order, from Fortifications and Artillery (0) through Diplomacy and Spycraft (4).

The baseline uses the existing mixed policy, which rests on every council turn. The focus-aware policy (`--policy focus-aware`) prefers an eligible focus-tagged Yarn choice when one is visible. This measures a narrow policy change. A bot victory rate needs the policy name, starting route, difficulty, and number of completed cases beside it.

V51 enables Normal difficulty. For siege starts supply `--route siege --presets DIRECTORY` and place actual preparation exports named `focus-0.json` through `focus-4.json` for the requested focuses there. The launcher copies and fingerprints the required input. Keep the preset with the batch for replay.

## Implementation and evidence

The private player loads V51's shipped resources, Yarn and assemblies. The light adapter is pinned to the reviewed SHA-256 of Assembly-CSharp.dll. In its private copy it retains the production checkpoint guards, PalaceAdministration.Checkpoint, sequence and phase bookkeeping, terminal state and last-checkpoint turn. It bypasses archive construction, validation, durable writes and optional save export. Full verification, manual save/load checks, and preparation exports use the disk-backed tester. The lightweight policy must never request a reload or the archives policy.

The prepared player cache uses the actual build file and tester hashes. Immutable game files share disk storage on the same volume. Rewritten assemblies, startup registration, and company identity are private. Up to four worker slots use separate Unity preference identities. A worker runs one campaign per process.

Each sampled turn records sorted changes to the production integer, float and boolean dictionaries, story/event pools, training, wall and city state, Unity RNG, checkpoint phase and sequence, and an incremental digest of newly appended public journal entries. Zero/default variables are canonicalized. Turn actions are ordered within the turn. The first turn of a normal campaign precedes focus selection. The end record includes the observed ending and final stats. A zero-resource count means the stock was observed at zero during the siege and does not by itself establish the cause of defeat.

The full tester remains available via `Tools/headless.ps1`. Use a separate save/load test for archive integrity. Neither default mixed policy requests a reload.

## Version 51 verification

Extract the [Windows release](https://github.com/skargan/BesiegedInConstantinopole/releases/tag/v51) directly into Builds/Version-51. Run verify before surveying. Use short batch names on Windows. The driver cache is under output/h51. For a campaign CSV run `python Tools/campaign_metrics.py output/baseline/balance-runs.jsonl output/focus-aware/balance-runs.jsonl > output/metrics.csv`. The arrival check compares the sampled completion date with the convoy due date. It assumes daily siege samples. See [the audit](V51-AUDIT.md).

## Historical V50 verification, 7 December 2026

The five-focus smoke used seed 4530, the 1452 start and the baseline policy. All five configurations were observed in game state and reached endings. Two workers completed 342 turns in 142.28 seconds after 42.64 seconds of preparation. The consolidated JSONL was 1,198,855 bytes. Peak sampled working set for an individual worker was 279,306,240 bytes. All five runs ended in defeat. Three ended through loss of popular support, one in the final stand and one through loss of army morale. Treat these as observations from one seed.

The reference check compared the disk-backed campaign and lightweight campaign on seed 4530. All 76 turn records, actions, final state and ending agreed, including four assaults and a chosen focus-specific option. The worker times were 73.27 and 26.67 seconds. Seed 4531 also matched from a real siege preset, including its unusually early death on the starting turn. Both cases reproduced alone in reversed order and on two workers. For this uneven pair, wall time was 33.19 seconds serial and 31.53 seconds parallel. The deliberate invalid infantry count and stalled process were both detected. The 100-case survey remains a separate explicit command.

## Historian · Version 51

Run from the checkout with a fresh output directory.

```powershell
.\Tools\balance.ps1 run --policy historian --workers 2 --seeds 4530,4531,921,1453 --batch output/historian
.\Tools\balance.ps1 --replay output/historian/balance-runs.jsonl --run 003
python Tools/campaign_metrics.py output/historian/balance-runs.jsonl > output/historian.csv
```

This opt-in QA policy models a cautious steward. It buys the least expensive available grain band during preparation, aiming for 150 days at current normal demand with 25,000 gold held back. Siege buying starts below 25 days, targeting 35 while preserving 2,000 gold. It replenishes materials, responds to support and reserves with taxes and rations, and receives delegations for the weakest faction. These thresholds describe the bot only.

The steward rests to recover vitality, prioritises the active wall below 80%, maintains harbour defence, selects defensive research, and ranks eligible appeals by cargo, travel time and acceptance. It can expedite a late grain convoy. Monthly priorities use available projects. Five event nodes have explicit English choice preferences. Other options use the focus-aware policy with seeded fallback. Combat and the final stand use the same scripted decisions as the baseline. This is a strategy comparison, not a reconstruction of Constantine XI or a human difficulty estimate.

Trace entries distinguish free council business from turn-ending orders. Use rest_orders to count deliberate rests. The older rest column counts every transition through the rest screen, including after an order. Replay feeds recorded event and preparation choices back to the same policy and verifies the recomputed council orders and observed state. Keep the matching player, harness and manifest available.

## SmokeTest and comparisons

Run from the checkout with Python 3.10+ and the same Unity installation as above. The wrapper also locates the bundled Python. Use short, new directories on the same volume as each player.

```powershell
.\Tools\balance.ps1 SmokeTest
.\Tools\balance.ps1 run --policy Machiavelli --workers 4 --seeds '3119,8039' --focus 1 --batch output\sweep
python Tools/machiavelli.py output/sweep/balance-runs.jsonl --confirm 8191,9409
python Tools/test_balance.py
```

SmokeTest checks the ordinary Standard campaign menu and guide callbacks, Previous and Next, highlights, detail returns and completion without advancing time. The released DLL has eight detail screens. Current source has nine. This is a functional check, not pixel or mouse coverage. The private archive test changes the treasury after saving and restores it from disk. Then the suite detects an invalid resource and a stalled process, starts normal and preset campaigns, requires a siege of at least 30 samples and runs Historian. It compares all four disk-backed traces to reverse-order serial runs and concurrent runs. Inspect verification.json, the .part traces and each player's log under the printed output/h51 folder. A successful suite writes passed=true. The smaller verify command retains the two-case check.

Machiavelli schedules four campaigns per seed and focus, 400 on the default panel. Control follows Historian. Reserve postpones repair until below 35% wall health. Granary replenishes below 55 days toward 75. Envoys tries relief every eligible day after higher priorities. Each uses the production rules. Rankings use completed matched sets, wins first, then quicker victories or longer survival for strategies without wins. In the summary median_days is the paired change against control. The focus group aggregates all variants.

The investigation command ranks individual deviations by improved outcome, faster victory or longer survival, then ending gold. It lists technology flags seen, including starting technologies, and repeated major orders with next-sample treasury changes. Taxes, events and campaign length can confound these associations. Treat these as leads. Use --confirm on a normal-start V51 panel to replay the top case with disk saves and compare its strategy against control on fresh seeds. Inspect findings.json and confirmation.json. Omit --confirm for offline analysis.

### Compare two players

```powershell
.\Tools\balance.ps1 run --reference --workers 4 --seeds '3119,8039' --focus 1 --policy historian --batch output\old
.\Tools\balance.ps1 run --reference --workers 4 --seeds '3119,8039' --focus 1 --policy historian --build Builds\Candidate --batch output\new
.\Tools\balance.ps1 compare --reports output\old\balance-runs.jsonl output\new\balance-runs.jsonl --out output\comparison.json
```

Use a compatible Windows Mono player with the same game API. Supply --build again on resume or replay. Only the reviewed V51 gameplay DLL can use lightweight checkpoints. Other assemblies automatically use real private saves, including both sides of SmokeTest. Use --reference for explicit disk-backed batches or replay. Keep a single batch active to avoid competing for the same private worker slots.

Comparison rejects failed or incomplete reports and mismatched seeds, focus, policy, strategy, difficulty, route, preset hashes or tester. It ignores timing and run numbering. Exit 0 means matching traces. Changes return nonzero with the first differing turn for each pair and a field diagnostic for the first changed trace. Invalid inputs also return nonzero without a comparison. Check the build fingerprints. Identical builds give a reproducibility check. Ending categories group known outcomes and use a normalized first sentence as a fallback. The win-rate delta is candidate minus original. Its 95% interval resamples whole seeds 2,000 times and is omitted for a single seed. Small panels only test plumbing. Hunger means observed positive hunger days. Focus counts separate declined, taken and unavailable options.

When compiling an experimental runtime outside the Unity editor include the package's YarnSpinner.Unity.SourceCodeGenerator.dll analyzer. An ordinary C# compile can succeed while the first story fails to find SetInt.
