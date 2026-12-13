# Archive

## 1. Purpose and usage

Historical evidence is preserved for selective retrieval. Historical proposals and superseded instructions are not current requirements. Current operating state belongs in [PROJECT_COORDINATION.md](PROJECT_COORDINATION.md). Canonical archive index, 6 November 2026. Legacy files are retained as historical evidence, not active governing instructions.

### Studio migration

13 December 2026. ConstantineX froze a95a538b4541887a21f10515a9ed52ed9d0b64b0 and accepted the permanent root in [Current Snapshot](PROJECT_COORDINATION.md#0-current-snapshot). The former Codex project folder saving-constantinople-current was a shallow checkout. GitHub supplied its missing ancestors. The migration preserved 17 unpublished commits, the Council archive branch, upstream settings and Git metadata. No changes were pushed.

Recovery root is Desktop/Aeonwright Games/Historical Archives/Saving Constantinople. **Legacy Development/Repositories.json** records original absolute locations, refs, upstream and dirty status. Current-a95a538.zip restores the frozen source, Git database and QA evidence. Extract to an empty folder, verify SHA-256 using _migration_sha256.json and recreate each _migration_links.json key as a hard link to its relative value inside that folder. Remove the two manifest files from the recovered working tree. Verify Git status and fsck. Fetch missing ancestors from origin if restoring this shallow snapshot. The restored copy passed 23,527 file hashes and 1,129 internal links.

Legacy Development holds release18.zip (detached fc5ad71), consolidation.zip (bd173e0) and coordination-migration.zip (72165a7). Restore the three together and run git worktree repair from the restored release18 root with the two restored linked paths. Their shared history contains ten commits outside the new branch. candar.zip and consolidation-next.zip preserve two and five additional distinct-from-current commits respectively. game-repo.zip and murder.zip preserve local edits. These archives include Git metadata and untracked files. Inspect before selectively porting anything. Never develop directly from a restored archive.

Original Prototype 2025/original.zip preserves the programmer checkout at f560bc1. The original remains in Documents/GitHub/BesiegedInConstantinopole. desktop-prototype.zip and studio-v38.zip preserve early project materials. Supplement.zip includes the last 36.20 and 36.21 exports, auxiliary diagnostics and legacy QA reports. Retained players holds 36.22, 38, 39.1, 40 and 44. restore-staging.zip preserves the former temporary script staging area. Historical archives exclude disposable caches and most expanded players.

Verification under the new root used Unity 2022.3.15f1. See output/studio-export.log, studio-recheck.log, studio-smoke.log, h51/verify-bdd509/verification.json and StudioCheck/Captures. The ordinary Windows player launched. The separate offline QA player checked 83 views and 3,320 labels, 300 Council and 75 ship checks. The initial storm fixture omitted expedition timers. Correcting the fixture to mirror accepted aid produced 2,840 completed paths with no errors and 465 selectable choices. All 1,178 imported strings matched. Market purchase and reload passed. V51 SmokeTest passed separately. Historical user saves were outside test scope.

## 2. Chronological decision history

The original [coordination content](Documentation/agent_coordination_content.json) preserves dated decisions and changelog entries. The migration must distinguish approved intent from speculative messages. October Isidore arrival supersedes the earlier both-clerics-at-start proposal; later implemented discovery achievements supersede their original planned status.

## 3. Superseded architectures, mechanics and workflows

Old faction, merchant-favour, separate fencing, generic engineer mentorship and archived quest prototypes are not authority to recreate these systems. Old JSON-to-Word coordination remains historical evidence with explicit archival reproduction, not the future governing format.

## 4. Completed and inactive workstreams

Original ConstantineX, JohanX and OrbanX handovers remain in the preserved records. An inactive or interrupted stream is not proof that its deliverables were integrated. Current ownership is listed only in the active coordination document.

## 5. Historical versions and releases

[PROJECT_STATUS](Documentation/PROJECT_STATUS.txt) retains older Version32/31/30/28 snapshots. These are superseded release claims. [Version43 publication](Documentation/Version43%20publication.json) records public release43; newer private builds do not replace it.

## 6. Integration failures and lessons

Preserve evidence boundaries: compile success is not runtime success; export is not publication. Recent private candidates required correction of text encoding, a reflection-test fixture, a transparent map backdrop and a generic square seal border. Final corrected combined preview passed the focused checks recorded by ConstantineX. Do not report failed candidate checks as failures of the later verified revision.

## 7. Historical communications index

[Original messages](Documentation/agent_coordination_messages.json) retain communication evidence and source references. [Extractor](Documentation/extract_coordination_messages.py) documents capture scope. Missing original OrbanX history and messages outside the captured sessions are coverage gaps. A recorded outgoing message demonstrates an attempted handover, not recipient acceptance.

## 8. Original-source index and provenance

| Source | Use |
| --- | --- |
| [Original Word coordination](AGENT%20COORDINATION.docx) / [text](AGENT%20COORDINATION.txt) | Preserved combined operating/history exports |
| [Content JSON](Documentation/agent_coordination_content.json) | Original standing rules, decisions, ownership and changelog |
| [Message JSON](Documentation/agent_coordination_messages.json) | Preserved original interagent communications |
| [Studio doctrine](Documentation/AI_GAME_STUDIO.txt) | Original operating principles |
| [Brief](Documentation/PROJECT_BRIEF.txt) | Original project identity |
| [Architecture](Documentation/ARCHITECTURE_MAP.txt) | Detailed system references, dated snapshots |
| [Decisions](Documentation/DECISIONS.txt) | Original decision register |
| [Design priorities](Documentation/Development%20priorities%20and%20design%20philosophy.txt) | Creative intent |
| [Art bible](Documentation/ART_BIBLE.txt) | Visual direction |
| [Legacy generator](Documentation/generate_agent_coordination.py) | Historical export reproduction; explicit archival output required |

Original files remain at their existing locations, unchanged by this migration. Pre-cutover revision is `b1e12b1771cf154456729be602f2dfcb8015a3f6`, preserved on `archive/pre-three-document-migration`. [Coverage, hashes and reconciliation](Documentation/COORDINATION-MIGRATION-AUDIT.md) record the evidence inventory and remaining limits. Legacy Word/TXT exports and generators can be retired from routine use; retain originals for reconstruction.

### Migration reconciliation — 6 November 2026

- Current public43 supersedes old status32 and intermediate '43 in progress' messages.
- October arrival and both clerics under wartime compact supersede the earlier start-roster/unspecified-compact proposal.
- Versions40–42 integrated mercenaries, Candar, Ragusa and Theodoro numerical terms; Version39 deferrals no longer describe those features. Bank takeovers/reincorporation and longer dialogue prototypes remain future work.
- Discovery achievements in Normal override the older blanket Ironman-only statement; performance achievements remain restricted.
- The latest combined preview supersedes preliminary ship/eagle/research verification claims; focused assertions are not whole-campaign QA.
- New bootstrap supersedes the six-master-document studio template, Word/TXT maintenance convention and ceremonial every-message reporting. Supporting technical specs remain useful, but dated ownership/status sections are historical.
- The old infiltration blank-screen report was traced to a raw Yarn command variable and received an interpolated-argument fix and regression; do not resurrect it as a confirmed current defect without reproduction.

### Historical release index

- **41 — Desktop and GitHub playtest published**: Candar negotiations, Ragusa private arrangements, distinct Gazaria/Caffa encounter, Copa compound/convoys/recruitment, Theodoro illustrated narrative encounter, Genoa/Venice visits. Evidence and original publication details: preserved content JSON `changelog`, version `41`. Pending items describe that historical release only.
- **40 — Desktop and GitHub published**: Base-game mercenary brokers,20companies,monthlyoffers,savedvoyages/incidents,personnel/foodintegration; illustratedgifts,provincelandscapes,Senate,landmarks,palaceandachievementpresentation. Evidence and original publication details: preserved content JSON `changelog`, version `40`. Pending items describe that historical release only.
- **39.1 — Verified Windows export; desktop publication**: Saving Constantinople rename; five-choice Our Turks; Tavern event and delayed pledge; Giustiniani portrait/figure/arrival art; six defeat illustrations; nine session-selected launch backgrounds from JohanX. Evidence and original publication details: preserved content JSON `changelog`, version `39.1`. Pending items describe that historical release only.
- **39 — GitHub playtest published**: Combined Version 38 systems with technology desk, Ionian court and saved chatter, journal icon, wall-repair presentation, provincial artwork and 74 additional event-art mappings. Archived older prototypes and DLC with provenance. Evidence and original publication details: preserved content JSON `changelog`, version `39`. Pending items describe that historical release only.
- **38 — Desktop published**: Shared physical provisions and fractions; finite provincial reserves; actual fortnightly convoy cargo; proportional Wealth destruction; capped summer harvest; escalating city hunger and Ottoman desertion; one extra provision per 20 patients treated; corrected earlier-save state reset. Centred HUD groups and vertically ordered new-campaign choices with hover explanations. Evidence and original publication details: preserved content JSON `changelog`, version `38`. Pending items describe that historical release only.
- **37 — Desktop published**: Atmospheric Byzantine council chamber; integrated event, HUD and fleet-chain presentation; first persistent Decision Journal and council access; development tools moved into the campaign menu; standalone Albanian war test removed in favour of the provincial framework. Evidence and original publication details: preserved content JSON `changelog`, version `37`. Pending items describe that historical release only.
- **36.21 — Historical integration evidence**: Council chamber and event/HUD/chain presentation supplied the baseline for Version 37. Evidence and original publication details: preserved content JSON `changelog`, version `36.21`. Pending items describe that historical release only.
- **36.19 — Archived release note**: Lithuania and Poland court identity, paired Vytis and eagle banners, Lithuanian frontier narrative, and gold-and-sapphire monk allocation slider. Existing court ID, embassy and aid balance retained. Evidence and original publication details: preserved content JSON `changelog`, version `36.19`. Pending items describe that historical release only.
- **42 — Published — 6 November 2026**: Separate journal/status tabs; Malta/Candar/history and court-religion map fixes; compact discoveries; military/shipyard and Fleet revisions; Senate/intelligence/court/Ragusa/Theodoro improvements; approved merchant text; layered chamber/vulture atmosphere; undeveloped Copa initial scene. See Documentation/Version42 release.md. Evidence and original publication details: preserved content JSON `changelog`, version `42`. Pending items describe that historical release only.


## 2026-11-06 — Biševo implementation and asset provenance

ConstantineX. Director approved retaining the combined landing composition. Five generated assets are imported under Assets/Resources/UI/Maps/Bisevo: landing.png, monastery.png, pirates.png (transparent), sanctuary.png, cave.png. Generated using OpenAI image generation for this project; originals in the session generated_images directory, IDs respectively 90734118-1aa7-4b8f-b44f-11de0ad79368, 970cbf0f-f788-4547-a29c-7b4c0b5d7aae, 35852505-af47-47f6-9e56-b9c8293f7e43, 484a5f8e-e7f0-4427-95a6-e1af50e73d82, 05c7834b-8d8b-45c9-ac50-ad3f3c79fb60. All five inspected; preserve composition.

Historical references: https://www.zmgv.hr/en/museum/about-the-city-of-vis/ (Venetian Vis); https://www.geopark-vis.com/eng/geostaza-bisevo (Saint Sylvester foundation and Benedictines); https://bisevo.hr/otok-bisevo/ and https://www.geopark-vis.com/eng/zasticeni-spomenici-prirode-i-znacajni-krajobrazi (antiquities and cave). The 1453 pirate ransom and surviving pagan sanctuary are deliberate fiction, not documented historical episodes. Cave presentation does not assert the later enlarged tourist entrance existed in 1453.

Implementation: BisevoDiscovery.cs owns consequences; BisevoUI.cs owns presentation; VariableSingleton serialises its two campaign keys; SaveResume restores a pending ransom; WarTheatreUI routes the island click; BisevoCapture.cs runs isolated development checks. BuildBisevoPreview.cs exports only a private test player. No campaign reward is issued by opening the view or reading the journal.


## 2026-11-06 — Cursor proportion correction

ConstantineX: Director requested preserving the existing cursor while using the supplied white gauntlet as an anatomy reference, with an even shorter index finger. Replaced the active black/gold point-and-grip texture with generated edit exec-f97ae3e9-57db-49b3-bd94-324ccaf81a6f.png (OpenAI image generation; session generated_images directory). Original alpha retained; 1774×887 sheet, two square cells. Existing resource path and Unity GUID retained. Pointer tip measured at (208,168) within the 887px left cell; ByzantineCursor pivot updated accordingly. Visible size stays 56px. Updated obsolete square-single-image preview assertion and enlargement UVs to match the existing two-cell runtime design. Private Windows build succeeded; CURSOR_CHECKS 12 passed. Actual-size and 4× pointer/grip captures inspected at 1600×900; RGBA32 imported, 56px display, active resource and hotspot confirmed. Not published.

Theodoro Maria palace asset - 6 November 2026, ConstantineX.
Generated with image_gen, source exec-59d5cbd1-6ba2-4ac9-ab9e-d3a383f63601.png. Integrated asset: Assets/Resources/UI/MidnightMosaic/Scenes/theodoro-maria-palace.png. Original illustration prompted from the user's costume/carved-stone references, not a reconstruction of a documented room. Young adult Maria in red/gold embroidered court dress, white veil and crown; Crimean Byzantine carved limestone and imported textiles. Historical reference: https://www.putna.ro/ro/acoperamantul-de-mormant-al-mariei-de-mangop-broderii ; genealogy discussion https://www.ceeol.com/search/article-detail?id=2325 . Olubey's coma, witch allegation and Maria's stewardship are user-approved fiction. Artwork visually inspected before integration; no real-person portrait accuracy claimed.
