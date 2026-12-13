# Second presentation pass · 13 December 2026

Private QA based on eebb93f and this change. ConstantineX is editing Council composition and strategic focus separately. Historical saves excluded by the Director.

## Evidence

- Recompiled the C# scripts and all 14 campaign Yarn files using the packaged Yarn compiler. 142 nodes, 1,178 strings. Existing Windows player and artwork. Two Editor export attempts stopped before import because Unity 2022.3.15f1 reported an inactive licence.
- Used the real option prefab and synthetic substitutions for layout. Tested 470 choices at two widths with availability on and off, 1,880 layouts. Corrected the five court intrigue options whose letters took the place of bold orders, storm agent count and awkward spy recruitment text.
- Ran 20 fixtures per node with the Yarn VM and registered game commands. 2,840 completed runs, 465 distinct choices selected, 7,051 command calls and 6,016 lines in the recorded run. Five prepNaval choices explicitly use false. Neither prepNaval nor story18 is listed for normal preparation. Galata governance requires capture and pending governance. The retired fleet node requires ships. Counts may vary with random outcomes.
- The fixtures test execution and errors, not normal campaign reachability, all random paths, or the correctness of every resulting stat. Unmodified event scene wiring and compiled content in a new export still need verification.
- 258 view checks, including 84 personal reply activations, 32 extended reports, zero supplies and gold, court sentences, advisers and visiting characters. Checked zero, one and several enemy spies. Corrected Kjeld's name, singular spy count and Palace Garden casing.
- Additional checks passed for imperial audiences (137), cardinal arrival (82), Kjeld (337), chatter (198), Sultan audiences (947), event frames (8,534 across six resolutions) and final stand (18). No changes to balance or campaign rules.

## Repeat

Compile Tools/BranchPresentationAudit.cs into an isolated QA assembly with DEVELOPMENT_BUILD and invoke BranchPresentationAudit.Begin from a registered BeforeSceneLoad test callback. Set AF_YARN_REVIEW to the absolute Assets/Yarn/Test directory. Run with -branch-audit in a private test player with isolated preferences and a 140-second timeout. Check exit status, log and Captures/Branches for result.txt, compiler.txt, issues.txt, choices.tsv, outcomes.txt, outcome-errors.txt and selected.txt. Compare the selected source lines with the current catalogue. Run the separate cardinal, Kjeld, chatter, event frame, Sultan and final stand captures on the same baseline. Never run this harness on a player used for live campaigns.
