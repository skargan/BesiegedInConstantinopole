# Version 51 headless acceptance

Run from the checkout with Python 3.10+ and Unity 2022.3.15f1 installed. Set `UNITY_EDITOR_DATA` to the Editor/Data directory if Unity lives outside its default Windows location.

On the development laptop, `.\Tools\headless.ps1` accepts the same arguments and locates the bundled Python interpreter.

| Action | Command |
|---|---|
| Run acceptance | `python Tools/headless.py run` |
| Recheck both known seeds in reverse order | `python Tools/headless.py smoke` |
| Replay one original case | `python Tools/headless.py replay "path/to/original/campaign-01"` |
| Stop the latest suite | `python Tools/headless.py stop` |
| Stop a named suite | `python Tools/headless.py stop "path/to/run-directory"` |

The launcher fingerprints the installed Windows player under Builds/Version-51 and copies it to output/h51/players. It replaces the shipped driver registrations in the private copy to avoid starting two drivers. It compiles a separate QA assembly against that player's managed assemblies and registers the probe in the private copy. The compiled game and packaged Yarn content are the ones under test. Save files supplied with the game installation are excluded. The private player uses its own Unity preference identity, and each case starts in a fresh process with its own save directory. A siege-start case copies a preparation preset made by a normal campaign with the same focus.

The runner records the player fingerprint, scenario, focus, policy, seed, issued decisions, compressed turn snapshots, ending and process exit. The test process seeds the policy, Unity and the packaged Yarn standard library before entering the campaign. Replay runs the recorded policy and compares the resulting decisions and campaign states. Keep the case directory and its fingerprinted private player together. Use an original campaign directory as replay input. A replay divergence reports the first differing saved turn and field. A turn boundary is a sampling point; the underlying change can have occurred during the preceding event.

The default batch budgets two fault injections and eighteen assault cases, sixty campaign starts and twenty replay attempts. It begins with the faults and two normal campaigns, then replays those campaigns in reverse order. A successful negative-resource injection records a failed worker with the expected field. A successful stall injection records a timed-out worker and its last action. Repeated failure signatures or replay divergences end the batch early. Check report.json for completed coverage before using the results.

The watchdog gives a worker 60 seconds without trace progress and 300 seconds overall. The stall injection has a shorter idle allowance once it reaches the injected wait. The stop command writes a signal to the selected run directory. The supervisor terminates and waits for its own worker, then stops scheduling cases. Automated checks exercise simulation and navigation. Visual presentation, audio and human difficulty need separate evidence.

See [the December audit](V51-AUDIT.md) for measured coverage. Smoke checks state and decisions across fresh runs. It does not exercise the archives policy or verify manual loading. Keep the checkout path short enough for Windows to create temporary backup files.
