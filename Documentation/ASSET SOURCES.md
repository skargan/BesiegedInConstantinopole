# Asset sources register

### Ten Director-approved event-art corrections — 12–13 November 2026

Director approved every item1–10 in `output/art-review-2026-11-11/ten-more-candidates.json`, then clarified that the letter reader's arm must occlude the guard behind him in item7. All ten revised locally using built-in image generation and region-limited compositing. Exact prompts: `output/art-corrections-2026-11-12/prompts.json`; selected generated-file identifiers and edit rectangles: `selections.json` in that folder. Selected raw generations are preserved under its `generated/` subfolder, selected composited game PNGs alongside the JSON. Original runtime PNGs: `ArtSources/ArtReview20261112/`. Before dimensions, source hashes and metadata hashes: `before-manifest.json`.

Items1–5 remove minarets from `EventArt/Covers/story4.png`, `story9.png`, `story12.png`, `EventArt/intrigue-r11.png` and `military-r11.png`. Items6 and8 correct Giovanni Giustiniani's head/short hair/clean-shaven identity in `EventArt/Covers/Handover/giovanniWarning.png` and `giovanniThrone.png`, using `UI/Identity/Characters/0.png` as identity reference; the throne scene additionally uses the selected warning revision as a consistency reference. Clothing, bodies and audience compositions preserved.

Item7, `EventArt/Covers/Handover/hardMissing2.png`: distinguish the leftmost guard, then rebuild the foreground letter reader's continuous left sleeve/elbow/forearm in front of the adjacent olive-cloaked guard. Initial face revision `exec-56c25204-cf6a-44fb-9e99-562c695aca09.png`; intermediate guard-pose attempt `exec-2a8a6396-af2b-46ce-906f-81112c03206a.png` superseded after the Director clarified depth. Selected `exec-5492eacc-672c-452f-be1e-c705e685fc1e.png`. The reader's overlapping robe silhouette also follows through to the lower hem so the sleeve does not connect to an inconsistent lower outline. Item9 `lifeInsult.png` differentiates two foreground soldiers while retaining their laughter; item10 `lifeGunnerResult.png` differentiates the far-right background guard.

All paths above are under `Assets/Resources/`. Four-pixel internal region blends preserve every pixel outside saved masks. Staged outputs and final composites visually inspected; all ten exact source/destination copy hashes, unchanged dimensions and unchanged Unity metadata verified in `integration-checks.json`; zero changed pixels outside masks. Event-art preflight equivalent135mappings/zeroerrors; git diff --check passed. Integrated locally only: no Unity compilation, rendered-screen test, commit, push, build or publication. No external imagery or gameplay changes. The accompanying source-based event explanation is `Documentation/GIUSTINIANI-THRONE-CRISIS-BREAKDOWN.txt`.

### GiustinianiX secondary approved corrections — 11 November 2026

Director instructions/annotated screenshots supplied in the secondary chat authorised: remove minarets from the army overview and training/equipment skyline; then remove all hillside archers/targets/lanes from the army overview and depict three relaxed joking archers beside an arrow-filled target on the dedicated archer-training screen. Also authorised: remove the specifically marked obscured leftmost monk in the clergy ending and repair Christ's mosaic blessing hand; support the floating column in the intelligence-preparation event; distinguish two attendants in the Ottoman visitor event while preserving the lead envoy.

Latest runtime files: `Assets/Resources/UI/MidnightMosaic/Scenes/army.png`, `troop-upgrades.png`, `training-archers.png`; `Assets/Resources/UI/Endings/clergy.png`; `Assets/Resources/EventArt/Covers/Handover/prepIntelligence.png`; `Assets/Resources/EventArt/Covers/story13.png`. Built-in image generation edits, existing project pictures as targets, no external source introduced. Full prompts, generation identifiers, before images, selected revisions and verification results are retained under `output/art-review-2026-11-11/secondary-skyline/`, `secondary-archery/`, and `secondary-marked/`. `secondary-clergy/` holds an additional before image. These source records are authoritative for exact prompts; preserve them. Secondary skyline army revision is superseded by the later archer-free army revision.

Secondary agent reports visual inspection, matching original dimensions, unchanged metadata and exact runtime copy verification. Integration owner independently checked the six latest runtime/candidate hashes; results in `secondary-consolidated-copy-checks.json`. No tracked metadata differences; `git diff --check` passed. Locally integrated only: no Unity compilation, runtime test, build replacement or publication. Other Hagia Sophia interiors remain deferred. `story13.png` attendant correction is complete locally and is excluded from the later ten-candidate review list.

### Approved Rumeli cannon geometry and mercenary portrait — 11 November 2026

Canvas normalization note: the ruined first-pass generation was 1671x941, one column narrower than its runtime original. The final 1672x941 image restores the original runtime PNG's rightmost column without rescaling or changing other pixels. The zero-outside-mask comparison covers the 1671-column generated baseline; the added edge column comes directly from the original. Do not rerun the staging script over the selected output without repeating this final column restoration.

Director approved both Rumeli corrections and the duplicate-captain correction, then requested straighter barrels, a steeper waterward orientation and preservation of the surrounding scene. Built-in image generation, existing project artwork as edit targets. Intact selected generation `exec-a9883fc4-ceb6-4ed8-9ae8-6cf703463a40.png`; ruined selected `exec-b0679284-6536-4bac-a2e0-be23beab13b5.png`. First-pass baselines `exec-ae6bfa35-3760-45e8-8c72-5288ccd4f69c.png` and `exec-84179bd9-6127-44d7-b75f-5fa81cfeb142.png` preserve the surrounding scene the Director liked. Prompt directions: straight coaxial barrel/rings; shorter, steeper projected diagonal; closed near breech; narrow waterward far end; coherent wooden support; thick cast-bronze fractures in the ruin. Generated corrections composited only through foreground cannon/carriage masks, with a three-pixel internal boundary blend. The masks include old and new support footprints to prevent remnants of the former gun. All pixels outside these masks remain unchanged from first-pass baselines. Intermediate straightening generation `exec-6931a323-6846-4385-9a69-c8c096c9b0bf.png` and ruined alignment generation `exec-1137c0da-caf3-4452-a28d-a191fa1d72c2.png` were not selected. Two initial correction requests were rejected by the image service; the successful request described the static geometry correction without targeting vessels.

Captain generation `exec-1881c7a4-e36e-4d6c-8130-47d55dda72f4.png`: distinguish row3/column2 from row1/column3 with a mature clean-shaven narrow face, cropped receding grey hair and different gaze, preserving ornate armour/red cloak and painterly style. Generator returned an altered/cropped atlas; only the selected complete portrait cell (source rectangle 293,586,294,294) was copied/scaled into the original atlas rectangle 280,561,281,281. All other cells are pixel-identical to the original, original atlas remains 1402x1122, UV mapping unchanged.

Runtime: `Assets/Resources/UI/Maps/Landmarks/rumeli-intact.png`, `rumeli-ruined.png`, and `Assets/Resources/UI/Mercenaries/captains.png`. Selected outputs, region masks and checks in `output/art-review-2026-11-11/`; original runtime PNGs in `ArtSources/ArtReview20261111/`. Unity metadata preserved. Visually inspected, integrated locally, not compiled/runtime-tested/published. No external source introduced. Full directions and image IDs above are the prompt/provenance record.

### Approved Candar entrance and library skyline corrections — 11 November 2026

Director requested both corrections. Built-in image generation edits: `candar-closed.png` final `exec-51708902-ec38-4bad-9350-fddf65f7451d.png`, using the existing closed entrance as edit target and `candar-open.png` as a supporting reference; `PalaceLibrary/fall.png` final `exec-d0cd3af7-65b7-4a28-a1e1-6e775806208f.png`, using the existing page as edit target. Candar prompt direction: preserve the envoy, door, harbour, lighting, composition and dark menu space; change host banners to the open scene's red/gold geometric motif, replace Christ mosaic with carved geometric ornament, and use distinct local guards in muted mail/clothing. This matches established game art, not a claim of independently verified Candar heraldry. Library prompt direction: remove minarets only; preserve parchment, sepia hatching, church cross, siege drawing, decorative corners and blank text region. Runtime paths: `Assets/Resources/UI/MidnightMosaic/Scenes/candar-closed.png` and `Assets/Resources/UI/PalaceLibrary/fall.png`. Original PNGs backed up under `ArtSources/ArtReview20261111/`; selected outputs and checksum/dimension checks in `output/art-review-2026-11-11/`. Existing metadata preserved. Visually reviewed and integrated locally; not compiled, runtime-tested or published. Library prose unchanged. No external source introduced.

### Approved agent-recruitment skyline correction — 11 November 2026

Director approved agent recruitment and deferred Hagia Sophia interior work. Built-in image generation localized edit of `Assets/Resources/UI/MidnightMosaic/Scenes/specialist-agents.png`, output `exec-61e280d5-6c4e-4db9-a12e-a982ee8be77b.png`. Prompt direction: remove both distant minarets while preserving the domed church, characters, letter, clothing, lighting, harbour and dark menu area. Selected output `output/art-review-2026-11-11/specialist-agents-revised.png`; original `ArtSources/ArtReview20261111/specialist-agents-original.png`. Visually reviewed and integrated locally, exact copy and unchanged metadata verified. No external source, gameplay change, compilation or publication.

### Approved army, envoys and garden-menu corrections — 11 November 2026

Director approved these three corrections by selecting their review thumbnails. Built-in image generation edits: army final `exec-86696991-5dd0-41ee-b3af-2702e5285dac.png`, after first directional pass `exec-93a680e2-ab21-440a-9525-c8050ff15a14.png`; envoy skyline `exec-17e37347-f266-4ec7-90d0-c669b3cc99e5.png`; garden chessboard `exec-e394439d-eb7c-462c-bcf3-50d51d6cc201.png`. Created 11 November 2026, using the corresponding existing project images as references. Locally replaced `Assets/Resources/UI/MidnightMosaic/Scenes/army.png`, `Assets/Resources/UI/MidnightMosaic/Scenes/specialist-envoys.png`, and `Assets/Resources/UI/MidnightMosaic/Launch/08-garden-between-councils.png`. Metadata preserved. Originals retained in `ArtSources/ArtReview20261111/`; selected outputs and checks in `output/art-review-2026-11-11/`. Prompt directions: correct archery direction and separate shooting lanes while preserving the larger army scene; remove two minarets while preserving envoy foreground/menu space; replace incomplete chess pattern with a complete framed board while retaining garden composition. Visually reviewed and integrated locally; no compilation, runtime verification or publication. No external image source introduced.

### Approved shipyard, burst cannon and foundry revisions — 11 November 2026

Director approved all three generated candidates in this chat. Built-in image generation edits of existing project artwork: shipyard `exec-2a76eca3-f0b1-4fec-82d9-3424600e8681.png`; burst cannon final `exec-4c48dedb-9ad9-48e0-b2ad-b2e0615d2200.png` following crew revision `exec-27a7b1fd-ab14-4795-81bd-540049274878.png`; foundry `exec-7319e4bf-3357-435e-b0d5-a960c296367e.png`. Created 11 November 2026. Replaced `Assets/Resources/UI/MidnightMosaic/Scenes/shipyard.png`, `Assets/Resources/EventArt/Covers/random5.png`, and `Assets/Resources/UI/MidnightMosaic/Launch/07-foundry.png`, preserving all Unity metadata. Originals retained in `ArtSources/ArtReview20261111/`; selected outputs, hashes and prompt directions in `output/art-review-2026-11-11/`. No external image source introduced. Integrated locally; not compiled, runtime-tested or published. Detailed handover: `Documentation/ART-REVIEW-2026-11-11-HANDOVER.txt`.

This is the central index for artwork, cursors, music and sound effects used in Saving Constantinople. Keep original sources and asset-specific manifests; link them here rather than losing their provenance during integration.

For each new asset record: local runtime path, creator/provider, original URL or generated-file identifier, retrieval/creation date, licence and attribution requirements, modifications, and integration status. A free download is not evidence of permission for commercial redistribution. Unverified assets stay out of published builds until their licence is recorded.

## Current discovery work â€” 4 November 2026

| Asset | Source | Rights/provenance | Status |
| --- | --- | --- | --- |
| Black leather/gold pointing and gripping cursor | OpenAI image generation, selected concept 14; generation `exec-121de055-b08d-4254-af1e-d569f8568954.png` | AI-generated for this project; not a third-party stock licence. Reference: `Documentation/CursorStudies/sheet-3.png`. Realistic leather and aged metal refinement. | Imported as `Assets/Resources/UI/MidnightMosaic/cursor-black-gold-pair.png`; shared cursor integration under verification. |
| Technology-room discovery artwork | Existing project technology-room illustration | Preserve generation history in `Documentation/Presentation40/CHECKPOINT.txt` | Integrated revised room: generation exec-caf40288-2da0-4747-90e9-1a7e2d06e745.png, 4 November 2026. Clear chalice/pipe, fossil skull, minaret removal, parchment perspective. |
| Grinding herbs; pouring water; ignition; chime; bubbling; brief choir; imagined creature growl; falling coins | OpenGameArt: eight attributed sources | See DiscoveryAssets/Attribution/SOUND-CREDITS.md and manifest.json | Eight short clips imported under Audio/Discoveries; credits and adapted CC-BY-SA growl shipped in StreamingAssets/Credits. |

Cursor refinement prompt: Produce two matching transparent cursors from concept 14, pointing upper-left and closed gripping hand. Black medieval leather glove, gold knuckle fittings and Byzantine cross, blue/gold cuff. Natural compact proportions, realistic leather grain/seams and restrained aged metal reflections; no cartoon/plastic finish, text or background.

## Existing provenance records

- `Documentation/Artwork/Diplomacy/prompts-and-sources.json`
- `Documentation/Artwork/Diplomacy/aq-source.json`
- `Documentation/Artwork/Diplomacy/asset-audit.json`
- `Documentation/Artwork/LithuaniaPoland/sources.txt`
- `Documentation/Artwork/Galata/art-source.json`
- `Documentation/Artwork/Infirmary/art-source.json`
- `Documentation/Artwork/MarketMerchant/art-source.txt`
- `Documentation/Artwork/Compact military/art-source.txt`
- `Documentation/UI-asset-prompts.txt`
- `Documentation/Art assets and presentation standard.txt`

This index is being consolidated, not a completed licence audit of every legacy asset. The Director reports generating The Last Ison with Suno. Record the original track link or ID, generation date, subscription or written commercial-use permission at generation, and download provenance before commercial distribution. The Civilization VI placeholder recording and its Unity scene references were removed from the working source after Version 46. The already-published Version 46 archive predates that removal.

## Discovery integration

Sources and exact edits: [sound credits](DiscoveryAssets/Attribution/SOUND-CREDITS.md), [machine-readable manifest](DiscoveryAssets/Attribution/manifest.json). Source-page snapshots and original downloads are retained in DiscoveryAssets for review. The generated skull is a playful fossil interpretation, not an authenticated historical object. The room illustration is AI-generated from the project artwork; the no-minarets art rule remains mandatory.

## Map landmarks — 5 November 2026
Gold city medallion and intact/ruined Rumeli scenes: OpenAI image generation, user-supplied icon reference. See MAP-LANDMARKS-HANDOVER.md for source files, prompts and interpretive-art limitations.


## Senate hall — 5 November 2026
- Asset: Assets/Resources/UI/MidnightMosaic/Scenes/senate.png
- Source: OpenAI image generation; original exec-11ac9765-2589-4e8b-810c-15ec062fd449.png.
- Use: The Senate support/delegation screen. Historical-fiction Blachernae-inspired reconstruction; see SENATE-PRESENTATION.md for architectural references. No external licensed image incorporated.


## Province inspection landscapes (5 November 2026)
Eleven OpenAI-generated original landscapes, installed in UI/MidnightMosaic/Scenes/Provinces. Historical inspirations, source URLs, limitations and file provenance: [PROVINCE-LANDSCAPES.md](PROVINCE-LANDSCAPES.md) and province-art-files.json. These are interpretive regional scenes, not exact reconstructions. All original PNGs visually reviewed; no third-party photographs incorporated.

## Nameless Fortress (5 November 2026)
Original OpenAI-generated mountain ruins and transparent vulture, installed in UI/Maps/Landmarks. Full prompts, generated originals and location references: Documentation/NAMELESS-FORTRESS.md. No third-party image copied.

## Mehmed gift illustrations (5 November 2026)
Eight original OpenAI-generated square still-life images in UI/Gifts. Prompts and original file provenance: gift-art-manifest.json. Presentation and validation: GIFT-GALLERY.md. No third-party imagery used.

## Version 41 diplomatic expansion — 5 November 2026
- Candar open/closed scenes: original OpenAI-generated artwork, files exec-73750897-a8d3-41df-bbff-4aadef1af557.png and exec-479b1dff-d3b0-4c42-9225-2e07ccc53776.png. Installed as Scenes/candar-open.png and candar-closed.png. Interpretive Sinop court/doorway; no exact reconstruction claimed. Hover silhouette traced against this artwork.
- Copa port/compound: original OpenAI-generated artwork, corrected originals exec-625a8ae6-8966-415c-a26d-2a143cc1677c.png and exec-160f906a-dfc0-4003-96b8-9e5b37c8e92a.png. Installed as Scenes/copa-port.png and copa-compound.png. Earlier cartridge-tube anachronism rejected; final costumes corrected. Fictional meeting in an existing trading port.
- Ragusa representative scenes: previously generated staged assets from ragusa-next/art/GazulusForeground.png and CotrugliForeground.png, now installed in UI/Diplomacy/Ragusa. Historical framing and voices preserved from ragusa-next/writing/history-and-voices.txt. Dialogue is fictional.
- Caffa harbour: staged diplomatic-expansion/caffa-harbour.png, installed as Scenes/caffa-harbour.png. Generated artistic reconstruction; historical cast and limitations in diplomatic-expansion/historical-cast-and-rules.md.
- Theodoro: staged theodoro/mangup.png, installed as Scenes/theodoro-mangup.png. Original generated artistic reconstruction, supplied by JohanX; THEODORO-NARRATIVE-HANDOFF.txt records scope.
- No new third-party audio or photographs were added in this expansion. Existing mercenary company art reused for the Copa contract.

## Layered council painting (5 November2026)
- council-chamber-clean.png: OpenAI edit of existing original council-chamber.png; generated exec-8afd373d-14ac-4e1e-94d9-d26334a43c4e.png. Water repaired after removing the foreground ship; railing apertures shaded.1254-square alignment preserved.
- council-cloud-wisp.png: original OpenAI-generated transparent sunset cloud overlay, generated exec-5fb53ca7-9920-40e6-afad-7b749c1eedf9.png (original retained in this chat generated_images folder). No third-party imagery.
- Animated ship: exact original-painting pixels rendered through an outlined UV mesh in ChamberShipGraphic, not the generated alternate boat. Original asset provenance remains applicable.
- The ornate generated ship alternative was rejected and is not installed. Layer design and limitations: COUNCIL-LAYERED-PAINTING.md.

## Military training and shipyard backgrounds — 5 November2026
Original OpenAI-generated painterly reconstructions, installed in Scenes. Original filenames:
- training-infantry.png: exec-d043d46c-51f6-433c-81dd-566ec227653e.png
- training-archers.png: exec-8a610ac8-690d-464e-825e-7a95f70e10de.png
- training-cavalry.png: exec-b3a6c348-4e04-4f81-b803-ff11eb8a8548.png
- training-varangians.png: exec-039e0fac-abf4-4b19-88d9-3d1ed9c4b005.png
- training-cannons.png: exec-36d5302f-aba7-41aa-b6cb-531d53160ec0.png
- shipyard.png: exec-575d7199-f2de-4853-b36a-cc491b97e319.png
Archery revision replaces exec-c1a72cfa-98ff-44df-a48b-9b1926b43d8c.png: archers share a firing line with separate parallel lanes. No third-party pictures incorporated. Equipment references: https://www.metmuseum.org/art/collection/search/27686 (brigandine/Chalcis hoard); https://www.metmuseum.org/art/collection/search/23229 (Italian sallet); https://art.thewalters.org/object/51.580.1/ (barbute circa1450). These inform equipment, not exact reconstruction of Byzantine uniforms. Varangian appearance in1453 is interpretive. Shipyard reserves clear foreground for a future visitor; no character added.

## Fleet orders command room — 5 November2026
Original OpenAI-generated fleet-orders.png, source exec-54f6bfea-3230-4258-8dbe-383727d05565.png. Captain and lieutenant studying charts, with astrolabe and compass; no looking glass or modern navigation instruments. Installed Scenes/fleet-orders.png. Historical-fiction illustration, no external photograph copied.

## Senate landmarks — 5 November 2026
OpenAI image generation edit of the existing original Senate painting. Output exec-3c663de1-fe7c-4926-991a-63fb3320ccff.png installed as Scenes/senate-landmarks.png; original senate.png retained. Enlarged fictional research tower with astronomical instrument and Byzantine galley under construction at the quay. Foreground delegations, emperor and Hagia Sophia composition preserved. No third-party imagery incorporated. This is historical-fiction scenery, not a claim about the actual 1453 Senate chamber or these landmarks' sightlines. Hand-traced interaction coordinates are in SenateHotspots.cs.

## Nameless Fortress vulture views — 6 November 2026
Original OpenAI-generated four-view transparent PNG, using the existing generated vulture as the edit reference. Source exec-2cd3f5b9-7c9f-4e99-be30-a455cc5c6aa5.png; installed UI/Maps/Landmarks/nameless-vulture-views.png. Runtime VultureFlight uses eased pose blending and deterministic orbit/banking. No third-party art. Documentation/Previews/vulture-loop.gif is an encoded Unity preview, not a production asset. Original single-bird PNG retained.

## Ragusa waiting terrace — 6 November 2026
OpenAI edit exec-1d66e679-48d2-4a4c-a121-8f2a701aa44d.png, using the existing original GazulusForeground painting. Installed UI/Diplomacy/Ragusa/WaitingTerrace.png. Removes both negotiators; preserves the empty chair, chess table, architecture and Ragusa sea view. No external artwork. Original two audience paintings preserved and used only with a resident envoy.

## Compact technology discovery workshop — 6 November 2026
OpenAI image edits of the existing generated technology painting, final output exec-6cf950cc-003f-49a6-a640-21122d7d97f3.png (intermediate exec-c4dede8a-ab2b-4a8b-876b-a9686610d388.png). Installed Scenes/technologies-compact.png; previous technologies.png retained. Compresses the alchemical apparatus beside the right-hand menu while preserving the courier, scholar, skull with Columns of Gediminas and hidden chest. No third-party artwork incorporated. TechnologyDiscoveryShapes.cs traces the resulting object silhouettes. Historical-fiction workshop with deliberately playful discoveries; no claim of a documented apparatus or magical practice.


## Original-name fallback fonts — Version 43
Unmodified Noto Serif, Noto Serif Georgian and Noto Naskh Arabic Regular, from the Noto Project. SIL Open Font License 1.1, reproduced at Assets/Resources/Fonts/Noto-OFL.txt. Download URLs and SHA-256 hashes: Documentation/Version43 font sources.json. Used only for glyphs missing from the existing Crimson Text interface. Fixed Arabic name runs are pre-shaped for TextMeshPro; the catalogue retains the underlying original Unicode strings. No runtime shaping dependency.


## Research and palace presentation — 6 November 2026
Original generated monastic archive/workshop and bronze pull-ring: [RESEARCH-PRESENTATION-HANDOFF.txt](RESEARCH-PRESENTATION-HANDOFF.txt), including source master paths and generation specifications. Generated Gennadios full-height figure, alpha cleanup and matching portrait: [PALACE-CONTOURS-GENNADIOS-HANDOFF.txt](PALACE-CONTOURS-GENNADIOS-HANDOFF.txt). Authored object contours are project code, not third-party artwork. Integrated and verified in private JournalPresentationPreview; not public43.


## Vicinity of Constantinople — 6 November 2026
Original OpenAI-generated local geographic painting, final edit exec-5dbb6937-896c-4672-97be-db29b2deaf06.png; initial exec-1b05e98b-3456-46f9-8b2b-0cb235884c8c.png. Installed UI/Maps/ConstantinopleVicinity.png. Natural Earth public-domain coastline guide, manually clarified Golden Horn, retained with extent, source URL and hashes in ArtSources/Cartography/ConstantinopleVicinity/sources.json. Existing regional painting supplied visual language only. Historical-fiction layout; no claim of surveyed 1453 urban detail. Capital medallion is authored Unity UI geometry. Original-name headings now consistently use Noto Serif and matching native fallback families under their existing OFL licence; approved name strings remain unchanged.

## Expanded Theodoro encounter - 6 November 2026
Four original generated scenes, source filenames, reference, import settings and fiction boundaries: [Theodoro handover](THEODORO-EXPANDED-HANDOFF.txt). Revised Maria costume follows the user-supplied burial-shroud reference. Integrated and checked in private Windows preview; public Version44 unchanged.


## Fortress Stadia — 7 November 2026
Generated with built-in image_gen. File: Assets/Resources/UI/Maps/VicinityLocations/stadia.png. Prompt: compact late Byzantine coastal castle, three unequal towers linked by crenellated walkways on a seaside rock, bird’s-eye view, countryside and distant minaret-free Constantinople, small seagull, warm painterly realism; right quarter reserved for location panel. Fictionalised Director-approved reconstruction, not an archaeological reconstruction. Source generation: exec-aec96969-e967-453b-a7eb-f70acb832945.png.

### Stadia revision — 7 November 2026
Built-in image_gen edit using the first painting as reference. Director correction: tall sea-cliff pinnacles, three unequal slender Byzantine towers with slight Minas Tirith influence, open-air arched parapet bridges, higher aerial viewpoint, close feather-detailed seagull, only one recognisable Hagia Sophia in distant Constantinople. Output exec-03e01ac9-aa9b-414c-89ae-043e0b389bfb.png replaces stadia.png; first pass retained at ArtSources/Stadia/stadia-first-pass.png. Generated result visually reviewed; installed player not rebuilt in this artwork iteration.

### Stadia restrained revision — 7 November 2026
Built-in image_gen edit. Final direction: retain two-rock composition and close seagull; reduce rocks to low coastal outcrops, towers to three modest practical Byzantine defensive structures, short sturdy masonry parapet bridge across narrow cleft, human figures for scale, simple garrison courtyard, one distant Hagia Sophia, warm painterly realism. Output exec-3832ba59-0461-4a82-982e-d0f806647ff1.png installed as stadia.png. Prior fantasy painting preserved separately at ArtSources/Stadia/stadia-fantasy-variant.png for Director reuse. Visual review of generated result only; installed build not updated.

### Stadia middle-ground revision — 7 November 2026
Built-in image_gen edit of modest variant: moderately taller coastal rocks, three unequal solid Byzantine towers, taller main keep with restrained arched detail, elevated two-arch parapet bridge, courtyard, close feather-detailed seagull, single distant Hagia Sophia. Intended middle ground between low historical outpost and archived fantasy spires. Output exec-d6c26b4e-203c-4a01-b188-034998840bb1.png replaces stadia.png. Modest variant retained at ArtSources/Stadia/stadia-modest-variant.png; fantasy variant retained separately. Generated painting visually reviewed, player not rebuilt.

### Stadia entrance correction — 7 November 2026
Built-in image_gen two-pass edit of middle-ground painting: raise and thicken inner curtain wall; remove branching/curled foreground wall and route; one approach road through one gatehouse onto a visible level two-arch bridge and through an opening in the far curtain. Second pass specifically aligned gate threshold and bridge deck. Final exec-1bde22a0-334f-4592-aaf5-3c42f6a01999.png replaces stadia.png. Previous middle-ground version preserved at ArtSources/Stadia/stadia-before-gate-correction.png. Generated result visually reviewed; no player rebuild in this art iteration.

### Stadia mainland correction — 7 November 2026
Built-in image_gen edit: double-arch foreground removed, replaced by solid curtain wall founded on continuous mainland rock, one approach road through gatehouse. Added smaller offshore watchtower on separate right-hand rock, linked by one narrow masonry bridge. Preserve countryside/seagull/single Hagia Sophia. Final exec-7d26091d-ac09-4876-a3df-13104d92e452.png replaces stadia.png. Previous version archived as ArtSources/Stadia/stadia-double-arch-variant.png. Artwork visually reviewed; before next player publication the right-hand location card needs repositioning to avoid obscuring offshore tower.

### Stadia sea gate and quay — 7 November 2026
Built-in image_gen targeted edit: proper open timber sea gate in castle wall aligned with bridge deck; larger stout offshore tower moved toward viewer with doorway on bridge axis; recast single-arch bridge perspective; modest stone quay, mooring posts, small boat and steps to postern. Preserve main castle, solid wall, seagull and skyline. Final exec-1e1464f9-1c71-4b5d-9bb1-ef36678225b5.png replaces stadia.png. Previous painting retained at ArtSources/Stadia/stadia-before-quay.png. Visually reviewed generated output; in-player panel placement and rebuild remain pending.

### Stadia material-realism pass — 7 November 2026
Built-in image_gen style edit preserving established architecture and route geometry. Prompt direction: gritty realistic historical matte painting, weathered irregular limestone and mortar, salt staining, worn tiles and wood, natural stratified rock, subdued olive vegetation, realistic wave foam, muted warm late-afternoon lighting and haze, no comic outlines or toy rendering. Output exec-4dbbff6f-d597-47d9-9d6b-9ce073b2e623.png replaces stadia.png. Prior stylised quay version preserved at ArtSources/Stadia/stadia-quay-stylised.png. Generated result visually reviewed; installed build not updated.

Senate, autonomous Galata (13 November 2026). UI/MidnightMosaic/Scenes/senate-giustiniani.png is a local 170 × 386 overlay. Built-in image generation edited the current Senate delegation detail using UI/Identity/CourtFigures/0.png as Giovanni’s likeness. Generation exec-7b8dc168-6548-4e7e-9d58-ea82429c139f. The edit replaces the foreground envoy with Giovanni in armour, facing the Emperor, while retaining the guard and standard positions. Registered on the 1672 × 941 Senate painting at (1327,396) from the top left.

Monastic Rediscovery tabletop prototype: OpenAI image edit 0fe75377-5157-4161-848b-736c5bf49f4d composited into the existing painting. The local mask covers the old tabletop model and its immediate footprint.

November 30 Archer Training lesson: OpenAI image generations 8c30f872-625b-4756-896e-655683e6b9d9 and ffb47de2-1488-4dd5-8f3d-328ec866123e (selected). The lesson stays visible left of the Military selection desk. Cavalry training lance correction by GiustinianiX: generation faad7b60-4caa-4441-a5c8-03fd5351a381. Both retain their Unity import settings at 1672 by 941 pixels.

Palace Library, Sunset of an Empire. Local chessboard and cannon vignette edits from OpenAI image generations eb915e79-e91a-44b8-8202-22fecfb9bdec and 288803eb-9268-48a4-87a7-31f211365b59. Selected edits composited over the existing 1536 by 1024 page.

Sunset of an Empire chess revision. OpenAI image generation selected 14e29296-d977-45ba-848a-98ca3925c578 after board and piece-count revisions. The chess region was composited into the 1536 by 1024 page. The cannon vignette and right text area retain their preceding pixels.

Sally out menu, 2 December 2026. `UI/MidnightMosaic/Scenes/sally-out.png` is a 1536 × 1024 OpenAI built-in image generation, `exec-0a36a43f-2c57-4087-be05-710cb0f40a2e`. A landscape revision of `exec-24c4cdb1-411f-4cf6-bd72-c7c796605c0a` shows a Byzantine officer directing mounted troops through a gate of the Theodosian walls toward distant Ottoman batteries. The composition keeps all three elements inside the left-hand menu pane.

### Campaign score additions, 4 December 2026

The Director supplied the desktop MP3 masters of The Unbroken Tread (main rotation) and The Walls Answer (conflict). The Unity source copies match the supplied bytes. SHA-256 respectively 37B9205DE0EDB84AC4E7D94D0E1BE20998590E57D50C6ECB0A90E66D32582C35 and 2E1B5362005DD1AF95FD31ED3359ECFE337F6B29959230D3D0D38911218C7E04. Commercial-use documentation was not supplied with these files. Playlist and effects authoring is described in SAVES-AND-CUSTOM-SOUNDTRACK.md.

- Envoy insignia (UI/Diplomacy/envoy-seal.png), generated for this game on 5 December 2026 using OpenAI image generation. Imperial diplomatic scroll with crimson cord and gold seal, reduced to a 256-pixel transparent sprite.

### Bosporus visits and imperial audience ornaments, 5 December 2026

OpenAI ImageGen produced the vicinity paintings. Anadolu Hisarı (99205364) follows the square keep at the Göksu mouth described by Istanbul Metropolitan Municipality (https://kulturelmiras.ibb.istanbul/anadolu-hisari/). Therapia is an interpretive reconstruction. Its initial view (0e778cdf) supplied the composition for the imperial garrison (be604090) and occupied ruins (5f1db2c8). Kritoboulos describes the bombardment of Therapia (https://epub.ub.uni-muenchen.de/11408/1/Kritoboulos_11408.pdf). The Stadia (f0c9ad00) and Prinkipo (233c5bc1) aftermaths use their existing game paintings as references. All three aftermath variants are reserved for confirmed capture outcomes. Chrysopolis history follows the municipality of Üsküdar (https://www.uskudar.bel.tr/en/main/pages/history-of-uskudar/313).

The calm-watch revision (4bd81784) uses the existing Ottoman activity painting as its source and replaces the extraneous wall with open ground. The audience selection lozenge is an original transparent geometric ornament of nested gold and garnet tesserae.

The next-release calm-watch revision uses OpenAI image generation, 13 December 2026 (1cdec1ce-712c-4787-b844-7937fb9e8b18, revised as 2e51def8-a437-462b-a3dc-c694d3de8be0). It adds a moat, defenders and an exchange of arrows around the Ottoman siege works.

- Ottoman assault command paintings, assault-watch.png and assault-reserves.png. Generated for the game with OpenAI image generation, 5 December 2026. A watchman sees the Ottoman approach, and an officer calls up the reserve at the gate.
- The 6 December 2026 OpenAI revision of the assault watch painting fits the watchman's helmet to the brow and nape. The revised painting uses the existing assault-watch resource identity.

A Thousand Daggers in the Night — MP3 supplied by the Director on 6 December 2026 for the intelligence score. Stored in Assets/Resources/Audio/Music. SHA-256 B36E5F90290143D0A9E96ECD42C2CC4DF01221C0BF4C59152799C81B45B34278.

Chaire — Director-supplied recording “Chaire Χαῖρε, Νύμφη Ἀνύμφευτε.mp3”, received 7 December 2026. Imported byte-for-byte as Chaire.mp3 for the main rotation. SHA-256 C18C1406D76203EC25A144B5939102325DD7AC890C3A53884EBDF549F430AB52.

Fleet standing orders, 7 December 2026. ImageGen edit exec-a0c78243-e19a-4810-86ed-eed960c90bcf of the original fleet-orders painting. The wall instrument was removed and the table chart redrawn with a sea wash, compass rose and opposing galley markers. Installed as Scenes/fleet-orders.png.

Treasury and Granaries, 7 December 2026. ImageGen source exec-90e3a958-df79-4b64-9e8e-ae7eb88ecc43.png, revised from exec-8f292317-7a31-4f9b-b517-2365a6cddfbb.png. A clerk weighs silver in the foreground and workers measure wheat in a separate storeroom behind the pier. Installed as Scenes/treasury-and-granaries.png.

The line holds, 7 December 2026. ImageGen source exec-79dc168a-7318-4031-a63b-611b3b1723c1.png. Three defenders on the parapet watch the Ottoman retreat. Installed as Scenes/assault-line-holds.png for the successful defence. The previous reserve painting remains in service.

The line holds tower revision, 7 December 2026. ImageGen source exec-bed83ccb-bdbe-40bb-a8e5-6f4ffff529b9.png, edited from exec-79dc168a-7318-4031-a63b-611b3b1723c1.png. The defenders now sit on a tower roof above the curtain wall and retreat. Replaced Scenes/assault-line-holds.png with the same 1536 by 1024 canvas and Unity asset metadata.

The line holds siege landscape revision, 7 December 2026. ImageGen source exec-0f1101e5-0a08-4a5e-a277-7f1a6a983270.png, edited from exec-bed83ccb-bdbe-40bb-a8e5-6f4ffff529b9.png. The lower outer wall and ditch accompany the inner curtain around the slope. The Ottoman camp lies outside the defences, beyond the retreating troops. The layout is informed by the land-wall survey in Alexander Van Millingen’s Byzantine Constantinople (https://www.gutenberg.org/cache/epub/61475/pg61475-images.html) and Nicolo Barbaro’s siege diary (https://deremilitari.org/RESOURCES/SOURCES/constantinople3.htm).

The line holds battlefield revision, 7 December 2026. ImageGen source exec-6ff85c64-7b62-4bb6-b967-45c74700874c.png, via exec-5faafa73-5265-481b-bc34-b050339c3398.png from the siege landscape revision. Reworked the landward slope from the Director's annotated reference with dispersed retreating ranks, broken ladders, scattered casualties and fallen horses. Both the battlefield and retreat lie on the camp side of the fortifications.

### Court portrait repaint — 8 December 2026

Built-in image generation, original seven-sitter sheet `exec-dc88b81a-9721-441e-9032-bd430dace655.png` (1254 × 1254). Reading across rows: Gennadios, Sphrantzes, Kjeld, Barbaro, Bertrandon, Fontana, Cyriacus. Six 416 × 416 portraits replace their stable Characters resource files. Sphrantzes occupies the original 393 × 406 cell in court-portraits.png. The other cells were checked for pixel equality. These are imagined character likenesses. Review covered all 19 court portrait IDs at roster scale.

Generation prompt:

Create one square 3 by 3 portrait texture atlas for a premium hand-painted historical strategy game, nine exact equal square cells, each completely independent, edge to edge, NO frames, lettering, lines or gutters. Each chest-up subject fully inside their own tile with headroom. All portraits share a quiet deep midnight blue charcoal ground, soft daylight from upper left, subtle brushwork in egg tempera and oil, vivid lifelike eyes, convincing painted skin and brocade or wool, beautiful early Renaissance portraiture. Every sitter should look unrelated, immediately recognisable in miniature, never reuse the same facial proportions. 1452 Constantinople and its visitors. TOP ROW left: Gennadios, contemplative Greek Orthodox monk about 50, large bald domed forehead under a loose black monastic hood pulled far back, gentle heavy-lidded dark eyes, long thin tapering salt and pepper beard, lean hollow cheeks, ascetic intelligence, front facing, coarse plain umber mantle. TOP CENTER: George Sphrantzes, middle-aged Roman diplomat, alert, clean-shaven with a broad pear-shaped jaw, arched questioning eyebrow, slightly skewed smile, well-fed cheeks, maroon soft court cap, understated dark fur-trimmed robe, turning slightly left. TOP RIGHT: Kjeld, sturdy older blond Varangian officer, broken broad flat nose, wide-set pale blue eyes, square brow, sunburn, blond split short beard and swept-back hair, dark blue wool over mail and lamellar, slight good-humoured squint. MIDDLE LEFT: Giosafat Barbaro, Venetian traveller late thirties, elongated face, olive skin, prominent convex nose, smiling crow's feet and thin moustache, navy soft cap, travelling coat. MIDDLE CENTER: Bertrandon de la Broquière, middle-aged Burgundian traveller, smooth-shaven long chin, deep-set blue eyes, ruddy cheekbones, close-cropped chestnut hair under dark Burgundian chaperon, wine-red sleeves. MIDDLE RIGHT: Giovanni Fontana, senior Italian engineer with a bald crown and flyaway silver hair, broad flattened forehead, wide nose, bushy white eyebrows, small white chin tuft, dark robe, russet cap held low out of view. BOTTOM LEFT: Cyriacus of Ancona, mature antiquarian, clean-shaven distinctive Roman profile facing left, short curled iron-grey hair, projecting lower lip, black soft cap, warm chestnut scholar's gown. BOTTOM CENTER and BOTTOM RIGHT: separate neutral midnight-blue ground swatches with no figures or objects. Seven people total. Ensure the centres of their eyes are near 40 percent down each cell. Portraits fill their individual frames. Museum-quality painting, cohesive series.

## Wall repair seal · 13 December 2026

Assets/Resources/UI/MidnightMosaic/RepairSeal.png is an original transparent OpenAI image generation for the engineer slider. Crossed hammer and trowel on a blue and gold roundel. Generation exec-120ba039-3bc7-4768-af4f-84c4b106ffb7. SHA-256 8b9de821b1bccaad803c36ba0d23e2901a61121e112215ce470d00a80ffc9a7e.

## Sunset of an Empire · 13 December 2026

OpenAI image edit of the existing Assets/Resources/UI/PalaceLibrary/sunset.png. Generation exec-3de8475a-35fc-4ba0-a05b-19b4f2baff10 harmonised the chessboard with the sepia manuscript. The conversation panel samples the blank parchment on the same sheet. SHA-256 e8ba3141a8c0962a31ea056bff805aedf2a2f6ebbe6fe41f56e005a5dee7b0cc.


The two chess compositions use OpenAI image edits, 13 December 2026. Main-menu garden (c29c0c2c-454e-46cb-8623-eab8dda4c66c) revises the terrace. Sunset of an Empire (7b93be2b-b422-425a-bdac-074ff4fd39e5) retains the two advisers, city and cannon studies. Both put the ivory king behind his infantry pawns.

- Wartime marketplace foreground figure revision. OpenAI image edit of the existing market-war.png, image d682a132-4ddd-4f87-931a-cd77e8bb16a3.
- Diplomacy and Court palace audience revision. OpenAI image edit of the existing diplomacy.png, image a90f084d-1316-4c0f-a686-c63d6bd6ea95. The hall is a fictional late Byzantine palace interior inspired by Blachernae.
