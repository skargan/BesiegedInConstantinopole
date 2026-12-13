# Player-facing quality review · 13 December 2026

Baseline 68da2d0 on main-current-november-2026. Private Windows player using recompiled scripts and the existing content bundle. ConstantineX retains shared builds, releases and main Council composition.

| Area | Inspected and corrected | Verification and gaps |
| --- | --- | --- |
| Launch, settings, soundtrack, achievements, guide | Menu sizing, track counts and errors, Standard versus Normal difficulty, achievement exception, research help | Captured launch, settings, music, achievements and four guide pages. Platform sync and unusual audio files outstanding. |
| Saves and pause | Replaced L with Open save folder, hid unusable manual controls, contained long text, kept technical errors in logs, named Assault practice | Empty, populated, malformed and Ironman archives, named save, rename and reload exercised. Real historical save files and cloud sync untested. |
| HUD, Council, Treasury, market, research, spies | Count agreement, return routes, selected and locked states | Market 113, research desk 11,343, intelligence 664 and navigation 36 assertions passed. Main Council redesign excluded. |
| Military, siege, fleet, supplies | Crew, delays, rations, training, purchases and personnel reports | Compact military 823 checks across three resolutions. Overview and wall actions captured. Full assault progression and every siege activity remain unsampled. |
| Palace, Garden, chamber, cathedral, Senate, court | Resized hotspot captions. Inspected location and appointment views and five book openings | Conversation branches, rare absences, every page and every hotspot require further playtesting. |
| Diplomacy and maps | Map caption fit, diplomatic counts, province reports | Relations, Sultan, Galata, Ragusa, Theodoro, Circassia, Ionian and Candar views, regional and vicinity maps captured. Individual negotiations and all map locations remain partial. |
| Events and tutorial | Fourteen campaign Yarn files and 23 resource JSON files screened. Edited two Yarn files including ten incomplete previews | 470 choice checks. Commands, nodes, conditions and substitutions preserved. 254 event presentation checks on existing bundled content. Reimport changed Yarn and inspect expanded previews in a fresh export. |
| Outcomes and exceptional states | Removed retry advice from successful endings. Checked loss of public confidence and 240-day victory | Forced states in private saves. Other endings, extreme values, rare focus combinations and complete campaign progression outstanding. |

## Reproduction

Compile [the audit driver](../Tools/PlayerPresentationAudit.cs) alongside the development checks in an isolated private player. Invoke PlayerPresentationAudit.Begin() from a registered BeforeSceneLoad test callback in the private compilation only. Launch with `-audit-presentation -screen-fullscreen 0` under a timeout. It uses a fresh temporary save directory and deliberately creates an invalid archive. Keep the player preference identity separate from real campaigns.

Run `python Tools/check_player_presentation.py <player-directory>/Captures/Presentation` and `python Tools/check_event_choice_copy.py`. The first exports inventory.csv and coverage.csv alongside labels.tsv and the screenshots. Source candidates do not prove reachability. Text checks include underlying active layers and repeated HUD elements. Intentional book pagination is excluded from overflow checks.

83 captures, 3,312 active text instances, zero flagged literals or overflows on the last sweep. Preparation at 1280×720 and forced siege at 1600×900. Thumbnail and targeted visual review cannot establish every interaction or detect every overlap. A deeply nested QA save path failed on Windows. The shorter private fixture passed. Long installation paths remain unverified.
