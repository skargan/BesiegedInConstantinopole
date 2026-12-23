# Project Coordination

> Canonical operating state — 13 December 2026. ConstantineX owns integration.

## 0. Current Snapshot

**[Version 55 published](https://github.com/skargan/BesiegedInConstantinopole/releases/tag/v55)** · Tag e0356b9. [Release notes](Documentation/Version55%20release%20notes.md) and [court review](Documentation/Testing%20Mode%20review.md). The new-campaign siege lasts 165 days. The desktop shortcut points to Builds/Version-55. GitHub and local ZIP SHA-256 match ec633c6e965d7ba18617bb7f5c3ff8bcb6d484c6f34bfbc39f6020f021e14b15. All 217 packaged files verified against the export. Personal saves and notes excluded.

Testing Mode uses 193 stable codes in Assets/Scripts/DirectorReview.cs. Preserve codes across revisions. High priority covers eight decisions affecting later systems. Easy to miss covers 21 less visible scenes. When the Director quotes a code, resolve the ID and revision there. Freeze completed work, put substantial changes in Second review for approval, retain notes and outcome history. The review notebook is local under DevelopmentReview/review.json in the Unity persistent data folder. Keep personal decisions out of distributed builds.

Unity export and unmodified launch passed. Private player checks covered four starting previews, eight priority entries, guidance, queue transitions, five added endings and campaign restoration. Final Stand passed 59 checks. Logs in output/Release55-build.log and output/Verify55QA. All branches still require individual editorial review. Release reservation released.

**14 December 2026 · [Version 54 published](https://github.com/skargan/BesiegedInConstantinopole/releases/tag/v54)**

Official tag v54 at 3fc8fc0, public Windows download HTTP 200. GitHub and local ZIP SHA-256 match ad068ce2b0ccafadc35981493ab9cbc1855da9d3def90753afd37a1c754067fc. Desktop shortcut verified against Builds/Version-54/Saving Constantinople.exe. Preserve Versions 52 and 53. Release reservation released. See [release notes](Documentation/Version54%20release%20notes.md).

Final Unity export and two unmodified launches passed. Private QA with final exported assets verified all four starting-condition previews, native Bithynian artwork, Testing Mode guidance and return to the original campaign. Earlier integrated export passed native wall controls and art, 263 map checks, 216 fleet and research checks, 407 chamber checks, 30 formation checks and five Historian smoke campaigns. Evidence in output/Ship54QA, output/Native54 and output/Native54Campaigns. Superseded candidate resources retired to recover 1.8 GB. Check free disk before another full export.

**14 December 2026 | Winter and the Sultan** [Design, QA and event proposals](Documentation/WinterAndTheSultan.md). Private WinterViews54 and BalkanAutumn54 / BalkanWinter54. Christian Balkan subjects use roster index 9 as infantry. No release or ongoing build reservation. Reconcile isolated 536ec39 against this roster before integration. Keep 00121b5 and the d191a83 then 3ae4770 pair queued. Preserve separate wall panel and Bithynian work.

**14 December 2026 | Unpublished last order** [Campaign panel and QA](Documentation/LastOrder54.md). Four starts with Balanced default. Endgame54B completed 100 campaigns. EndgameViews54 verified follow-up scripts privately. Preserve output/EndgamePanel, the staged shots and the overnight baseline. No release. Queue isolated manuscript 00121b5 and portrait 536ec39 for integration checks before next release.

**14 December 2026 | Private campaign review** [Findings and next experiments](Documentation/CampaignReview54.md). Normal remains default. Bard enabled, labelled wall integrity, Hagia Sophia history retained at docks. Private StandReview54 recompiled against ArcheryQA, 44 stand checks and targeted start/restore checks passed. No public build or balance changes to Normal. Keep OperationConstantinople baseline frozen.

**14 December 2026 · Unpublished event pass** · [Review scope and release checklist](Documentation/ReleaseReadiness.md). New opening audience and day-two moat event, deferred crusades, recurring events and sea storms. Private output/Petitions54 passed 193 checks including current Yarn source compilation against a recompiled private player. Fresh content export and end-to-end playthrough pending. Reserve visual-polish-v53 (fb3aebf, de47f9b and forthcoming emblem/recruitment handover) for next integrated QA. Check free space first.

**14 December 2026 · [Version 53 published](https://github.com/skargan/BesiegedInConstantinopole/releases/tag/v53)**

Official tag v53 at e5d038b. Public download HTTP 200. GitHub and local ZIP SHA-256 match 4e45a1af466b15e6d2220bc78af208ccfa563ebd8c589d4c67e1bbf1f397619d. Verified desktop shortcut to Builds/Version-53/Saving Constantinople.exe. Shared build reservation released. See [release notes](Documentation/Version53%20release%20notes.md).

Unity 2022.3.15f1 exports passed. Private output/Release53QA passed 44 stand and 37 diplomacy checks, 3,090 engineering checks, 43 campaign polish checks, 179 moat checks, 403 chamber checks and 1,209 quotation layouts. Larger campaign balance validation remains open. Check disk before another export (about 12 GiB free). Source includes The Last Days of Rome, diplomatic relief, revised Ottoman formations and the court and Council updates. Preserve Versions 51 and 52. See [design record](Documentation/ReliefAndLastStand.md).

**13 December 2026 · [Version 52 published](https://github.com/skargan/BesiegedInConstantinopole/releases/tag/v52)**

Official tag v52 at f633772 includes Johan X's ccb4e81 and final gatehouse art. Desktop shortcut targets Builds/Version-52/Saving Constantinople.exe. Preserve Version 51 as rollback. Windows ZIP SHA-256 verified against GitHub `6561a2c564f784fb41357ca2b92bef11abe3565766a5919abd133a98e27581e2`. See [release notes](Documentation/Version52%20release%20notes.md).

Separate QA export passed seven suites including 179 moat checks and 1,194 quotation layouts. SmokeTest passed tour, fault detection and four serial/parallel comparisons against reference runs (output/v52verified.txt). Historical saves excluded. Ottoman morale redesign remains a proposal.


**13 December 2026 · Studio cutover**
Open **C:/Users/Dainius/Desktop/Aeonwright Games/Against Fate/Saving Constantinople**. ConstantineX accepted this as the sole integration root. Origin remains skargan/BesiegedInConstantinopole, branch **main-current-november-2026**. Migration baseline a95a538, full branch history restored. No publication. Open Unity 2022.3.15f1 via Launch-Unity.cmd. Play-Saving-Constantinople.cmd launches the current local routine export. Use Builds/Version-51 separately for the existing release. See [migration evidence](ARCHIVE.md#studio-migration) and [build workflow](#unattended-windows-workflow).


13 December 2026 — Council harbour revision in source. The foreground tower represents the active wall, using intact, battered below 75% and ruined below 40% artwork. Anchor towers remain when the chain is absent. Ottoman patrols require siege and Ottoman dominance. Private Unity player passed 300 Council and 75 window/ship checks. Captures in output/living/Captures/Chamber and ChamberShip. Approved painting reference in output/living/Harbour. No release. Later work includes evolving civilian districts, broader seasonal effects, correspondence and exceptional night and apparition scenes.

QA handover cb4b5db — isolated d1a4819 export in output/qa51 predates this artwork. 15 suites passed per handover. Historical saves excluded. See Documentation/BranchPresentationReview.md.

13 December 2026 — Living Imperial Council composition review. Local archive branch `archive/council-before-living-c563ed8` retains both original chamber textures, importer settings and source. Private Unity captures in `output/living/` include Original.png, Baseline.mp4 (two 64-second cycles sampled at 10 fps) and A/B/C-Council.png. Director approved B/C hybrid with exactly three arches. Hybrid.png corrects the fourth scallop. Chart.html is a private interactive desk-map proposal with illustrative states only. Desktop V51 unchanged.

Menu theme in source — The Last Ison opens the shared Council playlist and continues into play. Desktop V51 unchanged.

12 December 2026 — [V51 campaign panel](Documentation/V51-CAMPAIGN-PANEL.md) completed. The private runner handles automatic tax audiences. All 20 SmokeTest suites passed.

12 December 2026 — [Campaign QA](Documentation/BALANCE-RUNS.md#smoketest-and-comparisons) now includes SmokeTest, Machiavelli, four isolated workers and strict cross-build comparisons. Use output/h51 for these private players only. Other build verification can use separate tools and output. No distribution or gameplay change.

Development branch `main-current-november-2026` and GitHub release tag `v51` matched `8bed0ce21f6261e88f6764a440c7f795a25429d7` at takeover. The former checkout is retired. Earlier November records below are historical. The desktop installation was not updated during this audit.

The [Version 51 audit](Documentation/V51-AUDIT.md) covers the revised Imperial Council tour, verification, runner fixes and next steps. Unity 2022.3.15f1 editor activation remains outstanding here. Source compilation and private player tests passed. No new release. Historian v1 is now available in the private runner. Validate it on fresh seeds before changing difficulty.

## 1. Project Identity and Vision

**Against Fate: Saving Constantinople**, short name **Saving Constantinople**. Preserve repository names, stable keys and historical release URLs. A historical strategy game about preserving the city through preparation, resource management, diplomacy and consequential decisions. Defeat should remain plausible and invite another campaign; stronger play improves survival without eliminating risk. Preserve the Creative Director’s language, humour and intent.

## 2. Agent Operating Doctrine

The Director owns vision, scope and consequential rules. ConstantineX owns shared integration, builds, publication and this document after cutover. Specialists submit structured handovers and obtain file ownership before shared edits. One accountable owner per modification; one active build owner and one release owner. Sending a message is not acknowledgement. Preserve interrupted work before reassignment.

Prefer bounded, independently verifiable increments; inspect relevant code and evidence only. Reuse valid test evidence until changes invalidate it. After two unproductive approaches, diagnose and change method. Record unrelated discoveries without expanding scope. Do not measure progress by agent activity or code volume.

Meaningful handovers distinguish proposed, approved, staged, integrated, compiled, runtime-tested, visually reviewed, committed, pushed and published. Include affected files, actual checks, limitations, ownership and next action.

## 3. Architecture and Technical Authorities

### Unattended Windows workflow

12 December 2026 · ConstantineX owns builds. Reserve the active checkout and close its routine player before rebuilding. Use Unity 2022.3.15f1 **Build → Routine Windows Player** or invoke the matching Editor with `-batchmode -quit -projectPath "<checkout>" -executeMethod BuildRoutine.Build -logFile "<absolute log path>"` under a bounded job. Check exit status and the build log before launching `Builds/Routine/Saving Constantinople.exe`. This [visual build](Assets/Scripts/UI/Editor/BuildRoutine.cs) uses a private preference identity and local Saves. Keep graphics for visual checks. Use separate Development builds for opt-in captures or diagnostics. Preserve numbered release procedures.

For automated campaigns use `Tools/balance.ps1 SmokeTest` and the [campaign runner](Documentation/BALANCE-RUNS.md). Use V51 or a compatible development assembly with QA hooks. The visual build omits those hooks. [Private workers](Tools/headless.py) use fingerprinted output/h51/players slots, isolated preferences and per-case saves. Set UNITY_EDITOR_DATA to the matching Editor Data directory if installed elsewhere. Record fresh runs after harness changes. Preserve historical caches for evidence.

V51 advertised Unity PlayerConnection even in headless mode with its boot entries removed. Private QA now verifies the source runtime against the installed Win64 Mono pair and uses the matching nondevelopment runtime. Missing or unmatched runtime files fail preparation. Inspect verification.json, per-case result.json and unity.log. Recheck process endpoints and repeated launches after platform changes. Keep public builds and firewall policy intact.

Local verification on 12 December · SmokeTest passed (output/h51/verify-1ae361). Four workers reproduced all eight archived q4 campaign traces in output/offline-final4. Three private QA assembly rebuilds and campaign launches passed. Runtime sources and the editor entry compiled separately. Unity activation remains necessary for a fresh routine export and clean-machine prompt testing.

### System authorities

| Area | Authority and boundaries |
| --- | --- |
| Campaign | VariableSingleton and capture/restore; SaveGames persistence. Preserve stable IDs and serialized references. |
| Orders and interface | CouncilActions applies outcomes; CouncilUI, CampaignHUD and ControlSingleton present and navigate. |
| Ottoman actions | OttomanDirector, strategy content and OttomanSiegeOperations; execute scheduled actions and food consumption once. |
| Assaults | PhasedAssault temporary snapshot; frozen result committed once. Practice state remains isolated. UI breadcrumbs do not add simulation phases. |
| Content | Existing Yarn stories and structured catalogues; do not introduce a parallel content engine. |
| Food and provincial war | SharedProvisions and finite provincial cargo/reserves; debit at departure, credit on arrival. |
| Fleet | FleetOperations/FleetMissionRules; operational reporting separate from narrative scheduling. |
| Personnel | TrainingPool and existing return queues; troops abroad do not consume city provisions. |
| Journal | Existing persistent records and derived strategic status; viewing transcripts never replays effects. |
| Presentation | EventCardArt/EventArtworkView and established manifests; cosmetic motion must not consume gameplay randomness. |

Campaign calendar, battle resolution and presentation clocks are separate. Do not reorder food, fleet, political or event resolution without checking dependencies. Preserve Unity/C#/Yarn, scenes, prefabs and third-party packages; no unrelated replacement or refactor.

Supporting references: [architecture](Documentation/ARCHITECTURE_MAP.txt), [core rules](Documentation/Core%20mechanics%201.3.docx). Older specifications fill gaps; contradictions require reconciliation with approved intent and current implementation.

Known technical debt: legacy instant-assault and phased paths coexist; never commit both. Model major phases are guarded, while some UI orchestration remains. Turn progression calls multiple systems directly; preserve order before any resolver extraction. String-named campaign setters and public legacy encounter fields require narrow edits. Full deterministic campaign replay and in-progress battle persistence are not established. The old CampaignSave v1 constraint was a dated pass, not the current schema authority: inspect SaveGames before persistence changes.

Detailed current authorities: [journal](Documentation/JOURNAL-ADMINISTRATION-AND-REPLAY.md), [strategic status](Documentation/JOURNAL-STRATEGIC-STATUS.md), [fleet](Documentation/FLEET-CORE-ORDERS.md), [asset provenance](Documentation/ASSET%20SOURCES.md). Cosmetic frame changes must not spawn encounters or consume campaign RNG. Verify navigation callbacks as well as visibility.

## 4. Style and Quality Standards

The Director approved the interface-economy rules on 6 November 2026; see AGENTS.md section 5 for the general policy. Apply them within Midnight Mosaic's established visual language.

| Information or change | Placement and review rule |
| --- | --- |
| Sources, historical context, methodology | Check existing realm/history/help/reference sections first. Extend the appropriate section; link only where useful. Keep decision-critical qualifications next to the choice. Do not add a new explanatory panel merely because more source material exists. |
| Main screens | Essential state and actions; remove redundant control instructions, production caveats and irrelevant negatives such as 'No war commitment' for a court without war options. |
| Orders | Costs and commitments before confirmation; outcomes afterwards. Avoid repeating the same explanation in title, body, button and footer. |
| Additional options | Reuse spacing, typography and shared controls. Consolidate repeated actions where useful. Preserve all functionality; assess readability and art visibility before accepting a layout change. |
| Writing | Preserve approved voice, humour and context. Correct unclear references without replacing the text with generic aphorisms. Reactive dialogue must follow from the actual question, report and known state. |
| Artwork | Reserve character/object space and protect focal landmarks. Match perspective, lighting and scale; inspect at actual display sizes. |

Trace the actual visible silhouette, including clothing, arms and held objects; share the same contour between hover and hit testing. Do not substitute coarse rectangles or ellipses for requested tracing. Inspect against the displayed artwork.

Use immersive second-person present where established; distinguish documented history, interpretation and deliberate alternatives internally. Preserve material/geographic constraints (Golden Horn/Galata/Marmara, distinct wall systems). Do not invent consultation or claim every proposed event is live. No universal two-outcome rewrite: preserve existing event structures and approved exceptions. Profile measured bottlenecks; use deterministic tests for logic and human visual/experiential review for feel. Test unreachable conditions, duplicate rewards, underflow, softlocks and dominant strategies proportionately.

Generated assets need provenance, correct import settings and runtime inspection. No pre-conquest minarets. Prefer 2048×1152 event artwork with safe margins, transparent 512px icons and full figures prepared for floor alignment. Follow [art standards](Documentation/Art%20assets%20and%20presentation%20standard.txt) and [art bible](Documentation/ART_BIBLE.txt).

Source inspection, compilation, automated checks, runtime tests and visual review are distinct evidence. Preserve save compatibility by default under the new bootstrap; earlier permission to discard development saves is a scoped exception, not permanent permission to break persistence.

## 5. Current Project State

See [Version 51 release notes](Documentation/Version51%20release%20notes.md) for the published baseline. Local changes cover guidance and QA only.

Monastic research produces no progress during monthly preparations; existing progress and allocations persist. Siege-day production retains the 1,000-point threshold. Golden Horn chain state and Bosphorus interdiction are separate systems; scrapping the harbour chain must affect its own depiction and protection, not imply removal of the strait fortress.

Longer Isidore theology, Orban philosophy and the Notaras/Giustiniani frenemy arc remain approved writing or development material unless independently evidenced as integrated. Do not infer implementation from this conversation alone.

## 6. Active Workstreams

| Owner | Scope/location | Confirmed state | Next action |
| --- | --- | --- | --- |
| ConstantineX | Main integration/build/release | Studio workspace verified | Resume pending Council ship work here |
| JohanX | main-current-november-2026; isolated coordination-migration worktree | November cutover historical | No active assignment confirmed |
| OrbanX | Historical specialist stream | Inactive; no new assignment confirmed | Preserve historical handovers; do not assume active ownership |

Other historical agent names are not evidence of live assignments. Verify before allocating shared files.

## 7. Binding Decisions

- Latest explicit user decisions establish intent; source establishes implementation; executed checks establish verification. Unresolved conflicts must be visible.
- Isidore returns in October before flexible preparation content. Welcome: +5 Isidore/−5 Gennadios; Orthodox robes: −5/+10; no action: no loyalty effect. Full Union exiles Gennadios; rejection exiles Isidore; symbolic Union and wartime compact retain both. Earlier both-present-at-start proposal is superseded by the October implementation.
- Character loyalty remains; retired general faction/prototype systems must not be revived from old notes. Separate fencing is folded into martial skill.
- Discovery achievements can apply in Normal and Ironman; performance achievements remain Ironman-only. Automated/practice runs do not unlock them.
- Aid transports do not become owned warships unless explicitly granted. Sea hazards apply to sea transport. Operational reports are independent of daily narrative events.
- Fixed dated milestones take priority over ordinary follow-ups. Preserve approved dates; do not silently make historical milestones random.
- One provision feeds 1,000 people/day; medical extra consumption is based on actual treatment. Do not revive superseded rounded consumption rules.
- Preserve the approved native-name presentation preference without renaming stable country IDs.

Additional approved decisions, reconciled against later handovers:

| Decision | Status and authority |
| --- | --- |
| Ragusa | Resident envoy required to conclude agreements; recall does not cancel them. Only the monthly spokesman interacts. Return goes to theatre map. Verified before42. |
| Candar | Independent Sinop coastal `candar_realm`; inland Ottoman Paphlagonia retains `candar`. No extra provincial economy. Integrated before42. |
| Fleet | Naval Warfare preparation effects deferred; five texts under development. Golden Horn defence has no routine reports; exact final ranges and independent rare rolls in [Fleet rules](Documentation/FLEET-CORE-ORDERS.md). Verified before42. |
| Copa | 100 provisions OR350 gold weekly, finite2,400 reserve,14-day baseline voyage, existing hazards and closed-strait departure hold. Approved5Nov; existing saved convoy lifecycle. |
| Theodoro | Once-only free+10 goodwill;1,500 gold for multiplicative+5% total archer lethality; Dismounted Champions unlocks80 cavalry for10,800 gold, half advance/half arrival. Verified211 diplomatic+275 mercenary checks before42. Reincorporation/Bank takeover remain future. |
| Food tuning | June–August harvest and13,200 opening provincial provisions are provisional balance, not historical measurements; long-campaign balance pending. |
| Discoveries | Once per campaign: alchemy+1secret; letter+1secret; treasure2,500gold+1secret; fossil journal only. Alchemy resets on leaving/60seconds inactivity. Bronze ring drags horizontally or switches sides on click. Implemented; old 'not yet' label superseded. |
| Research | Compact catalogue and selected detail; stable tech IDs/costs. Initial monks split equally, odd remainder care; restore never reapplies default, recruits join care. Latest siege-only progress rule in section5. |
| Appearance | Warm side-lantern button lighting; realistic leather/aged-gold point/grip cursor; council desk/windows/candles preserve navigation and quotations. Approved and implemented presentation. |
| Senate | Five traced delegation groups, central emperor, Galata envoy/guards/banner; low-support variants deferred. Support/Galata mechanics unchanged. |
| Court religion | Ruling court, not population. Bosnia Catholic under Tomaš; Lithuania/Gazaria/Cyprus/Athens/Ionian Catholic; use structured Definitions.Catholic. Non-Ottoman Powers is the map view name. |
| Names | Most Serene Republic of Venice; intentional Officium Gazarie; approved native scripts/Latin readings. Fixed map plaque, no floating country tooltip. Mercenary historical H icon cancelled; retain descriptions/departure. Naples/Sicily/Sardinia separate lands, one Alfonso court. |
| Navigation/audio | Research and Rediscovery title; shipyard Return to Cannons; audio/music On defaults and saved preferences preserved. |

Dates and original approval wording are recoverable through the [coverage audit](Documentation/COORDINATION-MIGRATION-AUDIT.md). Source decisions about maintaining Word/TXT and the sole-main-branch policy are superseded only for this expressly approved migration.

## 8. Priorities and Release Plan

**Living Imperial Council** — At 1600×900 the preview uses an 835×729 painting and 20% narrower menus. The old square fit, separate haze loops and right-window ship clipping constrain motion. Build one continuous exterior behind foreground architecture, with independent sky, drifting clouds, skyline, water, shipping and wakes. Keep visitors behind the desk. Use separate manuscript overlays and traced page targets. Replace square and two-window capture assumptions. Check full crossings, scaling, save compatibility and simulation equivalence. Keep ambient time and random draws independent of campaign logic. Read existing campaign state for seasonal detail, siege changes and visitors. Keep the sunset.

**13 December implementation** — Oblique three-bay room, adviser space, candles, harbour, illuminated focus, temporary quote and two desk charts integrated. Chart ink uses elapsed days and cumulative damage to the active defence. Current public siege works and blockade update independently. Rolled chart switches views during siege. The diary is an additional Decision Journal tab. Hover for 0.45 seconds. Eligibility follows GardenConversations availability and active wall under 40%, city provisions under 14 days or 100% blockade in that order. Unseen candidates re-evaluate. A presented visitor expires after three siege days inclusive, sooner on loss of eligibility. Saved negative flags close acknowledged or expired encounters.

Private QA at output/living, base V51 plus recompiled scripts and StreamingAssets/Council. 251 Council assertions, 75 ship and stencil assertions, three guest captures, signed checkpoint restore, chart raycast and 24s sampled recording. Local uGUI references in the 2022.3.15f1 installation include Canvas, Basic Layout, Rect Transform, Canvas Scaler, Mask and Raw Image. No public release. Remaining art work includes clean city and sky separation, convincing district destruction beyond the current smoke and darkening, and greater seasonal variety. Before release repeat the campaign suite and fresh Editor export including Yarn QA.

**Council backlog**

- Siege correspondence from European rulers and thinkers. An intact wax seal on the foreground letter indicates unread correspondence. Click to break the seal and read an offer of support, counsel or a warning. Keep it distinct from mandatory events. Reserve the scroll coffer for possible archives.

- **Critical narrative and cinematic priority** — The apparition of the Virgin Mary above Constantinople. Reserve a dedicated night scene with the city silhouette, bells, candles going out and a moment of silence. Reserve other night treatments for exceptional events.
- After soundtrack development, test location-specific ambience against the music, starting with the harbour and shipyard.
- Reserve space for personal objects, achievements and discoveries. Expand visitor encounters after the three siege warnings. Audit character deaths across events, roster and saves before introducing keepsakes and visible absences.

Finish and polish coherent work before adding scope. ConstantineX approved documentation-only cutover on6November. Preserve originals for evidence; legacy exporters require explicit archival output and cannot overwrite canonical state. New operational updates belong here, not in legacy JSON/Word. Completed work and superseded decisions receive concise archival entries at meaningful checkpoints.

For game releases, retain actual source revision, checks, package identity and publication location. A private successful export does not update Desktop or GitHub release assets. Do not package personal captures, caches or saves.

## 9. Version Changelog

| State | Revision/evidence | Scope |
| --- | --- | --- |
| GitHub v51 | 8bed0ce | [Release](https://github.com/skargan/BesiegedInConstantinopole/releases/tag/v51) |
| Public43 | 04ed197a648b7bdb4a0af68d3a2c49978590093c; [publication record](Documentation/Version43%20publication.json) | Historical release |
| Private journal | 6e07f60; lead reports 1,130 runtime +57 editor checks | Journal/palace presentation integration |
| Private combined | b1e12b1; latest lead handover | Vicinity, research phase, names, ship and eagle; 2,226 focused player assertions |

[Historical records](ARCHIVE.md) preserve earlier versions. Stale PROJECT_STATUS Version32 is not the current release.

## 10. Current Handover

13 December · The studio checkout supersedes all previous locations. Offline Windows export and private QA passed. Council development materials are in output/living, including Harbour, Study, Reel and Watch. Pending ship variants remain separate from the integrated harbour revision. Coordinate any external art import with ConstantineX. A running pre-cutover V51 session may still write saves under the previous Builds/Version-51. Reconcile any further session saves before retiring that folder.


12 December — Menu and campaign use one persistent music source. Private offline runtime checked the opening clip, mute and volume, single source and advancing playback across Menu, Continue Game and Menu. Test listener muted. No animation changes.

12 December — Historian 57/100, Machiavelli 52/100 including 25 matched controls. Local output/d12/h3 and m3 supersede partial runs. Test alternative final stand orders and intermediate repair thresholds before tuning. No balance change.

12 December — SmokeTest passed in output/h51/verify-820c7d. V51 has eight guide details and the source rebuild nine. Include the Yarn source generator in external builds to register dialogue commands. One 82-turn reference campaign matched across these builds (output/candidate51.json). This was a managed rebuild using V51 assets, not an editor export.

Machiavelli matched 993 turns on two and four workers in 33.23 and 18.89 seconds respectively, excluding preparation (output/parallel51.json). Normal, Mobilisation, seeds 3119 and 8039, all four strategies. Case 008 won four days earlier with 55,591 more gold than its control. Full-save replay matched. Two held-out seeds 8191 and 9409 showed no outcome change or comparable gold gain. Do not tune from this sample. Next expand to all focuses and new seeds. Keep full-save comparisons for unreviewed assemblies.

12 December — Historian v1 is an opt-in QA policy. See [running Historian](Documentation/BALANCE-RUNS.md#historian--version-51). Normal, 1452 start, all five focuses and seeds 4530, 4531, 921, 1453. All 20 finished in 92.52 seconds with two workers after setup. Ten final stand victories, eight final stand losses, one poisoning and one public support loss. Mean 133.5 days, median 152. Previous passive baseline recorded 0/20 wins and median 55 days. Hunger occurred in 4/20 versus 13/20. Opening median provisions 17,125 versus 6,000. Computed on the same release with different policies, so later random draws can diverge.

307 purchases, 678 repairs, 432 relief actions, 78 research orders, 22 tax changes and 64 ration orders. Fleet already defended the Golden Horn throughout. No delegation was received. Case 003 scripted replay and case 002 full-save versus lightweight comparison matched. Local evidence in output/historian-comparison.csv and output/historian. Next test fresh seeds and vary the scripted final stand before inferring balance. No gameplay changes or publication.


12 December — ConstantineX verified both tutorial routes, Ironman skip, 40 matched campaigns, fault injection, replay and targeted suites. The passive bot rested on every council turn. See the audit before interpreting losses. No publication authorised for this audit.

### Historical November handovers

The Director and ConstantineX authorised cutover on6November; no source/build work was active. Original Word/text/JSON evidence remains unchanged; archival branch preserves the full pre-cutover tree. Preserve unrelated `.vscode/settings.json` and `Tools/__pycache__/` in consolidation. ConstantineX resumes current-state maintenance and development on the new branch after handover.

This is ConstantineX — 6 November 2026 — BLUF: the approved combined Biševo composition is retained and its encounter is implemented in a private preview. No numbered publication.

Biševo: island-only entry, shore/sanctuary/Blue Cave/monastery scenes, separate pirate sprite. A warship is required to enter the monastery. First entry reserves a free envoy if available; pay 5,000 gold or lose that envoy. Without a free envoy, pay or lose one warship. Never substitute a ship for an envoy. Pending hostage state persists; resolved visits are empty. Sanctuary discovery awards one secret once per campaign and records it in the journal. Existing campaign integer/save infrastructure is authoritative.

Verification checkpoint: final private Windows preview compiled successfully and passed 87 focused runtime assertions, including the resume-screen hook, with screenshots at 1280×720 and 1600×900. Landing, pirate, sanctuary and Blue Cave presentation were visually inspected; all five source images were inspected. Hungary/Croatia polygons have been merged with equal-area and valid-geometry checks to remove their internal seam; visual map verification remains pending.

Remaining queue: trace remaining Venetian Adriatic islands and visually verify the merged Hungarian border; reconcile outstanding work against actual source before expanding scope. Public/Desktop43 is unchanged. Asset provenance and historical-fiction boundary are recorded at the end of ARCHIVE.md.


This is ConstantineX — 6 November 2026 — BLUF: cursor proportions corrected and connected to the active point/grip resource. Shorter index finger, existing black leather/aged gold/blue cuff retained; fingertip click pivot realigned. Private Windows build and 12 cursor assertions passed, actual-size/enlarged captures inspected. Source artwork provenance in ARCHIVE.md. Desktop/public43 unchanged. This narrow cursor request does not complete the remaining Adriatic map queue.


This is ConstantineX — 6 November 2026 — BLUF: Version 44 combined Windows candidate built and checked; preparing publication package, not publishing.

Completed 24 traced Venetian island components, preserved discovery island and Ragusan fringe, and visually confirmed removal of the Hungarian internal seam. Live map raycast opens Biševo correctly. Combined player: Biševo/map 91, vicinity/native names 189, journal history 87 checks passed; editor save/technology 57. Initial restricted preference write failed; normal-access rerun passed. Geometry: all polygons valid, unique IDs, eleven economic provinces unchanged. Release notes: Documentation/Version44 release notes.md. Public/Desktop43 unchanged. No further gameplay development is required for this candidate; long-campaign balancing and explicitly deferred content remain outside scope.

Version 44 publication readiness: READY. Candidate source cc36032; 287 player files packaged, ZIP CRC verified, SHA-256 2d63c52159d7e10fb91b9405aa3eb0fc6db3a368ba3219704bbcf71c24c80d3e. Package: Builds/Saving-Constantinople-Version-44-Windows.zip (1,341,405,886 bytes). No saves, captures or DoNotShip folders. Candidate manifest: Documentation/Version44 candidate.json. Next action is Desktop/GitHub publication of this exact candidate; no publication performed in this checkpoint.


This is ConstantineX — 6 November 2026 — BLUF: Version 44 published to GitHub and installed on Desktop. Release: https://github.com/skargan/BesiegedInConstantinopole/releases/tag/v44 . Desktop: C:/Users/Dainius/Desktop/Saving Constantinople - Version 44. Source 96b3ad6; public download returns HTTP 200 and 1,341,405,886 bytes; GitHub digest matches tested ZIP. Desktop launch verified. Publication record: Documentation/Version44 publication.json. Version43 retained.


### ConstantineX — 6 November 2026 — Map and encounter presentation corrections
Completed: map header menu/date and left navigation; Romanian realm names; Kuban bottom desk; Candar/Ionian map returns; independent Venice/Genoa city coordinates; Venetian coastal fill and Po fragment colour; Biševo silhouette refinement. Gameplay rules unchanged. Private Windows preview compiled successfully; BISEVO_CHECKS 97 passed, including navigation and bottom-panel assertions. Runtime captures of the Adriatic map, Kuban panel, landing silhouettes and flowers were visually inspected. Seven tiny disconnected raster coast patches remain outside the mainland union; the marked connected coastal gap is filled. Published Version 44 is unchanged.

Clickable artwork must use the same carefully traced silhouette for hit testing and highlighting, including visible recesses and projections. Check outlines against the source painting and at runtime scale; do not substitute broad ovals or boxes. Coastline polygons follow the painted shore, with shared diplomatic ownership for dependencies.

This is ConstantineX - 6 November 2026 - BLUF: Maria Asanina audience implementation in progress.
Approved fiction: Maria appears about 19-20, manages the palace in Prince Olubey's name, and describes his three-year unresponsive condition as a witch's spell. No confirmation of supernatural causation. Display name Maria Asanina; no ruling-queen claim. Full historical name Maria Asanina Palaiologina and uncertain genealogy retained internally. Her plague allegation is character speech, not a narrator claim. Existing agreements and costs preserved.
Integrated first chunk: audience with three conversations, generated palace artwork, fortress bird circuit changed from 32 to 42.6667 seconds (25 percent slower). Compilation/runtime verification pending at this checkpoint.
Remaining larger encounter: gate guards and traced gate, permanent riddle/payment entrance, reviewed Crimean Tatar lines, Tibetan traveller and garden, archive room and traced doors. These are not completed by the audience addition. No new campaign rewards added in this chunk.

This is ConstantineX - 6 November 2026 - BLUF: Maria audience chunk verified. Final Windows preview build succeeded; BISEVO_CHECKS 102 passed, covering audience navigation, three conversations, art loading and slower bird circuit. Longest conversation runtime capture visually checked for text fit and portrait visibility. Published Version 44 unchanged; remaining encounter scope listed above.


This is ConstantineX - 6 November 2026 - BLUF: expanded Theodoro encounter implemented and verified, replacing the rejected Maria art. Gate riddle/payment, persistent admission, shroud-inspired Maria, garden traveller and Chamber of Seals are connected. Private build succeeded; BISEVO_CHECKS 133 passed; four runtime scenes visually inspected. Handover and art sources: Documentation/THEODORO-EXPANDED-HANDOFF.txt. Ten Tatar taunts remain an editorial review item. Public Version44 unchanged.

COORDINATION: JohanX requested TrainingPool/TroopTraining, Kjeld/Gennadios benefits, assassination integration, Gennadios portrait and public-support icon ownership. ConstantineX confirmed no collision; retains Theodoro files and build/release ownership. No publication until combined verification.


This is ConstantineX - 6 November 2026 - BLUF: corrected Golden Horn marker to painted inlet (.441,.393 top-origin); removed regional Rumeli marker/leader while retaining local fortress access; Original capital name now names the city, Κωνσταντινούπολις (Konstantinoupolis), and local detail heading follows selector. Windows preview compiled; 193 vicinity/name checks passed at 1280x720 and 1600x900; runtime placement visually inspected. Source for written Greek name: https://constantinethegreatcoins.com/articles/Georgacas_The_Names_of_Constantinople.pdf . Public44 unchanged.


This is ConstantineX - 6 November 2026, 21:15 - BLUF: Aegean island correction ready in the private preview. Traced 65 island components, retaining Genoese, Hospitaller, Venetian/Latin and Greek dependencies; added local island descriptions while preserving shared diplomatic destinations and eleven economic provinces. Windows build passed; AEGEAN_CHECKS 395 and SAVE_AND_TECH_CHECKS 57 passed; runtime Aegean capture visually inspected. Ownership sources and grouping simplifications: Documentation/Aegean-island-ownership.md. Public44 unchanged. JohanX handover received (17 isolated checks plus compile); his files excluded from this commit and still await their own combined runtime checks.

## 6 November 2026 — ConstantineX: map grab cursor and campaign review

BLUF: map dragging now uses the existing fist cursor in War Beyond the Walls, Constantinople vicinity and retained reference atlas. Shared MapDragScrollRect preserves ScrollRect behaviour and clears grip on release, disable and focus loss; use it for future draggable maps. Private build passed 57 editor checks and 24 cursor/map runtime assertions. Regional and vicinity captures visually reviewed.

Twenty automated scenarios completed: 968 siege days, 1,130 dialogue choices, 100 resolved assaults, 52 semantic save/load checks. Final outcomes: 14 public-support defeats, five wall defeats, one emperor death. No runtime exception or UI stall recorded. Not a human win-rate sample: twelve scenarios omit preparation rewards and policies are deliberately narrow. Raw negative-integer warnings are the intentional provincial pre-first-tick sentinel. Earlier save warnings were default-zero fields materialising on restoration, resolved by semantic comparison.

Review and per-run evidence: Documentation/QA/Map-drag-and-twenty-campaigns/Review.md. Follow-ups: story23 fatal charge wrongly uses successful-return prose; review food scarcity communication (10/day market cap versus ~100/day demand); balanced policy testing before retuning difficulty. Optional mercenary/provincial/court interactions not comprehensively covered. No publication this task. Other workstreams' pre-existing edits preserved.


This is ConstantineX — 6 November 2026 — BLUF: Version45 exported with 57 save/technology checks and 3,102 player assertions passed across 600 sally cases. Special actions visually inspected. Director authorised Desktop/GitHub publication; see Version45 release notes and publication record. Light cavalry currently intercepts sallies; no additional autonomous wall-assault schedule.

Version45 published: https://github.com/skargan/BesiegedInConstantinopole/releases/tag/v45 . Desktop: C:/Users/Dainius/Desktop/Saving Constantinople - Version 45. Public release verified; asset bytes and SHA-256 match local ZIP. Full record: Documentation/Version45 publication.json.


This is ConstantineX — 7 November 2026 — BLUF: Frameless vicinity camps and Fortress Stadia integrated and privately verified. Retired Stoudios Monastery marker; renamed/repositioned stadia at (.08,.63 top-origin), coastal spot selected by Director. New generated three-tower seaside illustration wired to existing visit/return screen; provenance in ASSET SOURCES.md. ImperialTheme skips VicinityCampArt so late styling cannot add rectangular frames or suppress silhouette hover. Windows preview export passed 57 save/technology checks and STADIA_CHECKS 17; map and fortress screenshots visually inspected at1600x900. Version45 public/Desktop build unchanged; these changes await next publication.

### ConstantineX — 8 November 2026 — Repository backup handover
BLUF: Final approved Fortress Stadia painting, seven preserved artwork variants, provenance and the Morea character backlog note are included in this source backup, alongside the preceding Stadia/map implementation commit. This is a GitHub source update, not a new playable release. Version 45 remains the published build. Before the next build, adjust the Stadia information panel so it does not obscure the offshore tower and quay, then visually verify it. Machine-specific editor settings, runtime logs and Python caches remain local.


## V55 laptop handover

Use main-current-november-2026 for development and v55 for the published baseline. Unity 2022.3.15f1. BuildEndgameQA is an optional editor-only QA export to output/Winter54, separate from retail builds. The Ottoman countryside notes are proposals only. Keep campaigns, the review notebook and publishing materials outside version control. Sync the branch before switching machines.
