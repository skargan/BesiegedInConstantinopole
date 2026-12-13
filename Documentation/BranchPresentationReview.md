# Second presentation pass · 13 December 2026

Fresh Windows x64 QA export from d1a4819, agreed with ConstantineX. Includes the second pass and living Council. Historical saves excluded by the Director. Shared Version 51 and publication unchanged.

## Evidence

- Unity 2022.3.15f1 imported a private project from scratch. Retried packaging after freeing disk space. Build GUID 42c8ac65c82a4d04913c5ff357276509, local output/qa51, isolated AF Second Review preferences, no PlayerConnection boot entries. All 15 suites exited 0 on final runs. All 1,178 source strings matched exported localization across 14 campaign files and 142 nodes.
- Used the real option prefab and synthetic substitutions for layout. Tested 470 choices at two widths with availability on and off, 1,880 layouts. Corrected the five court intrigue options whose letters took the place of bold orders, storm agent count and awkward spy recruitment text.
- Ran 20 fixtures per node with the Yarn VM and registered game commands. 2,840 completed runs, 465 distinct choices selected, 7,052 command calls and 6,018 lines. All five unselected choices explicitly use false in Preparation_campaign.yarn at lines 100, 103, 106, 109 and 112. Neither prepNaval nor story18 is listed for normal preparation. Galata governance requires capture and pending governance. The retired fleet node requires ships.
- Fixtures execute recompiled scripts in the player. Natural campaign reachability, every random path and every resulting stat remain outside this check.
- 258 view checks, including 84 personal reply activations, 32 extended reports, zero supplies and gold, court sentences, advisers and visiting characters. Checked zero, one and several enemy spies. Corrected Kjeld's name, singular spy count and Palace Garden casing.
- Additional checks passed for imperial audiences (137), cardinal arrival (82), Kjeld (337), chatter (198), Sultan audiences (947), event frames (8,534 across six resolutions) and final stand (18). No changes to balance or campaign rules.

## Repeat

The presentation sweep found zero flags across 83 views and 3,317 labels. Chamber 251, event presentation 254, return navigation 36, intelligence 664, technology 11,343, market 113 and compact military 823 passed. Visually sampled the chamber, dialogue, garden, relations, market, fleet hover, research and event frame. See output/qa51/Captures and the per-suite logs.

Use the **same absolute Assets/Yarn/Test path as the Unity import** for AF_YARN_REVIEW. Running from a different checkout gave 1,178 generated ID mismatches archived under Captures/Initial. The corrected run is Captures/Branches. Create Captures/Presentation before running the exported -audit-presentation harness. This directory was created manually on retry. The subsequent automatic creation line was compiled separately.

Compile Tools/BranchPresentationAudit.cs into an isolated QA assembly with DEVELOPMENT_BUILD and invoke BranchPresentationAudit.Begin from a registered BeforeSceneLoad test callback. Set AF_YARN_REVIEW to the absolute Assets/Yarn/Test directory. Run with -branch-audit in a private test player with isolated preferences and a 140-second timeout. Check exit status, log and Captures/Branches for result.txt, compiler.txt, issues.txt, choices.tsv, outcomes.txt, outcome-errors.txt and selected.txt. Compare the selected source lines with the current catalogue. Run the separate cardinal, Kjeld, chatter, event frame, Sultan and final stand captures on the same baseline. Never run this harness on a player used for live campaigns.
