# The Lost Inheritance of Bithynia

Only the three illustrated visits are active. All interactions below remain proposals. The original brief follows for reference. Its preliminary locations are superseded by the survey notes below. Voynuks are a historical suggestion only, subject to roster review.

## Survey and implementation notes

The [map extent](../ArtSources/Cartography/ConstantinopleVicinity/extent.json) spans 28.60–29.37 E and 40.86–41.18 N. Use x = (longitude − 28.60)/0.77 and y from top = (41.18 − latitude)/0.32. The [painted coastline](../ArtSources/Cartography/ConstantinopleVicinity/sources.json) is approximate. All sites fall inside it.

- Satyros · 40.94332 N, 29.11482 E · (0.6686, 0.7396). [Excavation report, note 2](https://journals.openedition.org/anatoliaantiqua/pdf/1204). The identification with Ignatios’s monastery is an archaeological interpretation. The degree of abandonment in 1452 is speculative.
- Auxentios · 40.97083 N, 29.16417 E · (0.7327, 0.6537). [Mountain coordinates](https://en.wikipedia.org/wiki/Mount_Auxentius) and [Belke on Bithynian monastic geography](https://www.austriaca.at/0xc1aa5572_0x001e8a07.pdf). The hermit and individual surviving buildings are artistic conjecture.
- Aydos · 40.94972 N, 29.25833 E · (0.8550, 0.7196). [Erdoğan and Maktav, GPS survey and aerial views](https://www.earsel.org/symposia/2012-symposium-Mykonos/Proceedings/04-08_EARSeL-Symposium-2012.pdf). The capture legend and the depicted garrison are uncertain.

## Codex painting sources · 14 December 2026

- satyros.png · exec-a96e3209-7bc0-4124-a002-bd62a2ed6029.png · SHA256 2EB4F7983784E99BC69112DCAEFC066500F7D37589A696EC7B94B6CC7BB5A554
- auxentios.png · exec-f3bc75da-0b81-4b2e-8c3d-36e1dc0f4548.png · SHA256 44B41413355DB15144C3451158C696AB7D53E593F79EACEE1DDDFB190524558F
- aydos.png · exec-3e9c1fa2-a3df-42be-b28b-076a2d04801a.png · SHA256 2325DDA1E17BD8A4068D2753FDB28DD5A1422F89975E2C9E1AD578E6B2AAB524

# AGAINST FATE: SAVING CONSTANTINOPLE
## The Lost Inheritance of Bithynia

### 1. Objective

Add three historically significant locations to the Asiatic side of the Constantinople vicinity map:

- Monastery of Satyros.
- Mount Auxentios.
- Aydos Castle — Aetos.

For now, implement only their geographical placement, location artwork, historical descriptions and visitable location screens.

Preserve the proposed quests, interactive hotspots, characters, dangers and gameplay outcomes in the FutureDevelopment directory for subsequent development.

Do not implement the actual quest mechanics yet.

### 2. Technical integration

Inspect the latest development branch and coordinate with the Lead Integrator.

Reuse the existing infrastructure, particularly:

- `ConstantinopleVicinityUI.cs`
- `VicinityLocations.cs`
- `Assets/Resources/UI/Maps/VicinityLocations/`
- Existing vicinity map projection and coastline references.
- Existing historical location descriptions and navigation conventions.

Introduce stable location identifiers:

- `satyros`
- `auxentios`
- `aydos`

Use the existing location visit functionality.

Viewing these locations must not advance campaign time, consume resources or trigger gameplay consequences.

Do not introduce a new exploration subsystem.

### 3. Geographical placement

Use the following modern geographical references to determine the appropriate position on the illustrated vicinity map.

| Location | Modern reference | Approximate coordinates |
|---|---|---|
| Monastery of Satyros | Küçükyalı archaeological site | 40.95° N, 29.12° E |
| Mount Auxentios | Kayışdağı | 40.97° N, 29.17° E |
| Aydos Castle | Aydos Kalesi, Sultanbeyli | 40.96° N, 29.23° E |

These coordinates are preliminary references and must be checked against reliable geographical sources.

Use the original map projection and geographical calibration where available.

Do not simply distribute the markers evenly for visual convenience.

Satyros should be positioned relatively close to the Marmara coast, southeast of Chalcedon. Mount Auxentios should be further inland, with Aydos Castle further east.

Ensure labels do not overlap at the default map scale. Use subtle leader lines if necessary.

If a location falls outside the actual geographical coverage of the map, use an appropriate edge marker or report the limitation rather than substantially falsifying its location.

---

# LOCATION I — MONASTERY OF SATYROS

### 4. Historical identity

A monumental ninth-century Byzantine monastery founded by Patriarch Ignatios, associated with the Archangel Michael and constructed above an extensive underground cistern.

By 1452, represent the complex as abandoned or substantially neglected. Its precise condition at this date is uncertain.

### 5. Location artwork prompt

Create a wide historical oil painting of the abandoned Byzantine Monastery of Satyros on the Asiatic shores of the Sea of Marmara in 1452.

Viewed from an elevated position overlooking the monastery courtyard. A weathered Byzantine church stands upon a monumental raised stone platform. Its deteriorating dome and partially collapsed brickwork reveal centuries of neglect.

On the left, a broken stone staircase descends into a vast underground vaulted cistern. Nearby stands a partially ruined funerary chapel surrounded by cypress trees and fragments of carved marble. A weathered defensive tower overlooks the complex.

Wildflowers, ivy, scattered architectural fragments and abandoned paths suggest that nature is reclaiming the former imperial sanctuary. The Sea of Marmara and distant Princes' Islands are visible beyond.

Late afternoon sunlight, muted gold, olive green, weathered terracotta and deep blue shadows.

Atmosphere: forgotten imperial grandeur, sacred silence and restrained mystery.

Historically credible Byzantine architecture, classical painterly realism, detailed environmental storytelling.

Use archaeological reconstructions of the Küçükyalı complex as architectural references where available.

### 6. Location description

"Upon these ancient vaults, Patriarch Ignatios founded a sanctuary dedicated to the Archangel Michael. Once a monument to imperial devotion, Satyros now stands weathered and largely forgotten. Beneath its ruined church, immense cisterns and silent chambers preserve the craftsmanship of earlier centuries."

### 7. Future interactive hotspots

Reserve visually distinct locations in the artwork for:

- Church entrance and surviving mosaics.
- Staircase into the underground cistern.
- Funerary chapel.
- Ruined defensive tower.
- Marble fragments and inscriptions.
- Coastal landing.

### 8. Future quest concepts

**The Waters Beneath Satyros**

Explore the ancient cistern and recover architectural knowledge. Johannes Grant may provide a safer and more productive expedition. Potential rewards include technology secrets.

**The Patriarch's Tomb**

Discover a damaged reliquary or traces of the former funerary chapel. Decide whether to seek clerical authentication, preserve the burial place or confiscate valuable materials for the war effort.

**Something Still Burns**

Investigate reports of a mysterious lamp appearing within the ruins. Possible explanations include a hermit, refugees, smugglers or an unreliable local legend.

Potential dangers: structural collapse, injury, misleading information and Ottoman patrols.

---

# LOCATION II — MOUNT AUXENTIOS

### 9. Historical identity

Mount Auxentios, modern Kayışdağı, was an important Byzantine monastic landscape associated with Saint Auxentios, Saint Stephen the Younger and later imperial monastic foundations.

The condition of individual monasteries in 1452 is uncertain. Represent a landscape containing abandoned religious structures and the possibility of isolated surviving ascetics.

### 10. Location artwork prompt

Create a majestic yet intimate historical oil painting of the sacred Byzantine mountain of Auxentios in Bithynia in 1452.

A steep wooded mountain rises above the Asiatic hinterland of Constantinople, with rocky slopes, oak trees, pines, scattered cypresses and a narrow winding pilgrimage path.

This is a modest mountain of approximately 440 metres, not an alpine landscape.

In the foreground, the entrance to an ancient hermit's cave is partially concealed among rocks. A small wooden cross and weathered oil lamp mark its entrance.

Further along the path stands a modest abandoned Byzantine monastery with a brick-domed chapel, crumbling stone walls and remnants of an enclosed courtyard.

An elderly Orthodox hermit in simple dark robes sits beneath a tree beside a mountain spring.

On the upper slope, a rocky promontory overlooks the distant Sea of Marmara and the faint silhouette of Constantinople.

Early morning mist, pale golden sunlight breaking through the trees, subdued greens, ancient stone and soft blue atmospheric perspective.

Atmosphere: contemplative, sacred, melancholic and intellectually mysterious.

Classical painterly realism, historically credible Byzantine architecture and natural landscape. Restrained spiritual atmosphere without explicit supernatural phenomena.

### 11. Location description

"For centuries, ascetics withdrew to this mountain to seek wisdom beyond the quarrels of emperors and kingdoms. Its monasteries witnessed the struggles over sacred images and the divisions of the Roman Church. Though many sanctuaries have fallen silent, the mountain still commands a view of the City across the waters."

### 12. Future interactive hotspots

- Hermit's cave.
- Elderly hermit.
- Abandoned monastery.
- Mountain spring.
- Ancient religious icon.
- Rocky summit.
- Pilgrimage path.

### 13. Future quest concepts

**The Last Hermit**

Introduce Brother Makarios, a fictional elderly ascetic. Develop approximately 15–20 philosophical and theological conversation exchanges concerning providence, fear, imperial duty, Church Union, sacrifice and the mortality of civilizations.

**The Testament of the Palaiologoi**

Discover a damaged manuscript associated with Michael VIII Palaiologos, the restoration of Constantinople and the ecclesiastical controversies of his reign.

The emperor may use the discovery to support Church Union, reinforce Roman imperial identity, preserve historical knowledge or initiate a theological discussion.

**The Emperor Ascends the Mountain**

A personal pilgrimage before the siege, potentially restoring vitality and offering philosophical insights. Travel into Ottoman territory entails risk.

**The Iconoclast's Memory**

Discover an icon associated with traditions of resistance to Iconoclasm. Explore the conflict between obedience to imperial authority and loyalty to religious conviction.

Potential dangers: difficult terrain, Ottoman patrols, religious controversy and unreliable accounts.

The location should principally offer spiritual and intellectual depth rather than function as a treasure-hunting site.

---

# LOCATION III — AYDOS CASTLE

### 14. Historical identity

Aydos Castle, formerly the Byzantine fortress of Aetos, occupies a prominent hill overlooking routes through inland Bithynia.

The fortress was conquered by the Ottomans around 1328.

Ottoman chronicles associate its capture with a romantic legend concerning the daughter of its Byzantine commander and Abdurrahman Gazi.

Treat this story as a historical literary tradition, not an established factual account.

The precise condition and garrison of the fortress in 1452 remain uncertain.

### 15. Location artwork prompt

Create a dramatic historical oil painting of Aydos Castle, formerly the Byzantine fortress of Aetos, in Ottoman-controlled Bithynia in 1452.

An imposing oval medieval fortress crowns a densely wooded hill overlooking routes between Constantinople and inland Anatolia.

The fortress has two defensive circuits, weathered stone curtain walls, irregular Byzantine towers and a fortified gate approached by a winding road.

Use archaeological photographs and plans of Aydos Castle as references for its distinctive layout.

The walls show their Byzantine origins, with scattered repairs and signs of later Ottoman occupation. Some buildings are neglected, while a modest Ottoman guard detachment watches the entrance.

Pack animals and merchants wait outside the gate.

In the foreground, an ancient Byzantine roadside shrine stands beside the road. A rural settlement lies below the fortress, with stone houses, cultivated fields and smoking hearths.

A forest path leads towards a secluded ruined chapel. A caravan travels along a distant valley road.

Clouds gather over the hills while warm sunlight illuminates portions of the ancient fortifications.

Atmosphere: occupation, historical loss, uneasy coexistence and concealed political intrigue.

Classical historical oil painting, realistic early Ottoman and late Byzantine architectural details, muted earth colours, cinematic depth and restrained grandeur.

### 16. Location description

"The fortress of Aetos once guarded the imperial roads of Bithynia. More than a century has passed since its towers fell to the Ottoman warriors. The descendants of those who once served Constantinople now live beneath another sovereign, and the roads below the castle carry merchants, soldiers and news from inland Anatolia."

### 17. Future interactive hotspots

- Fortress gate.
- Merchant caravan.
- Local village.
- Ruined Byzantine chapel.
- Roadside shrine.
- Forest path.
- Inland valley road.

### 18. Future quest concepts

**The Descendants of the Eagle**

Contact a family claiming descent from former Byzantine defenders of the fortress. Their sympathies and political reliability may vary between campaigns.

**The Daughter of Aetos**

Explore the legend surrounding the fortress's capture. Use the story to develop philosophical discussions concerning loyalty, love, betrayal, survival and the responsibilities of rulers.

**The Merchants of Bithynia**

Establish a commercial intelligence source capable of providing reports concerning Ottoman mobilisation, reinforcements, supplies and siege preparations.

**Between Two Worlds**

Contact an Ottoman-serving soldier of Byzantine ancestry. Potential outcomes include diplomatic mediation, prisoner exchanges, refugee assistance or the establishment of a local intelligence contact.

Connect future events with the existing Ottoman formation system, particularly Christian Timariot Sipahis and Voynuks.

Potential dangers: exposure of agents, misleading intelligence, loss of contacts and Ottoman detention.

Personal imperial visits should generally be inappropriate here. Future interactions should principally occur through agents, merchants and intermediaries.

---

# 19. Future interconnected storyline

Preserve a possible overarching quest chain entitled:

**The Lost Inheritance of Bithynia**

The locations may gradually unlock information concerning one another.

- Satyros provides knowledge of displaced monastic communities.
- Mount Auxentios reveals manuscripts and historical traditions.
- Aydos provides contacts with surviving communities of former imperial territories.

Completing substantial encounters at all three locations could unlock a final imperial decision concerning what aspect of Roman civilization should be preserved.

Possible priorities:

- Preserve our knowledge: technology secrets.
- Preserve our faith: clergy support.
- Preserve our people: public support and refugee assistance.
- Prepare for imperial restoration: army morale and noble support.

All quest mechanics, rewards, costs and outcomes remain future-development proposals.

# 20. Artwork requirements

Generate exactly three main location paintings for this implementation package.

Follow the existing art bible and presentation standards.

- Target resolution: 2048 × 1152.
- Consistent classical historical oil-painting style.
- Distinct interactive landmarks reserved for future hotspot development.
- Appropriate composition for existing location description panels.
- No text, interface or modern objects.
- No inappropriate post-conquest architectural elements.
- No generic fantasy buildings.
- Preserve original generated assets and provenance.

Suggested resource names:

- `satyros.png`
- `auxentios.png`
- `aydos.png`

Do not generate secondary event artwork yet.

# 21. Current implementation scope

Implement now:

- Three geographical map markers.
- Three location paintings.
- Three location descriptions.
- Existing visit and return navigation.
- Historical research and future quest documentation.

Defer:

- Clickable quest hotspots.
- New characters and dialogues.
- Expedition mechanics.
- Espionage interactions.
- Randomized quest outcomes.
- Resource rewards and penalties.
- Secondary event artwork.
- Interconnected storyline completion mechanics.

# 22. Documentation and verification

Create a dedicated future-development specification, provisionally:

`FutureDevelopment/The Lost Inheritance of Bithynia.md`

Preserve the complete quest concepts, hotspot lists, historical references, potential dangers and proposed future development direction.

Verify geographical placement against the existing map projection.

Inspect all three locations in Unity at 1280 × 720 and 1920 × 1080.

Verify artwork visibility, label readability and return navigation.

Confirm that visiting the locations does not modify campaign state or consume an action.

Do not alter other map locations, existing quest mechanics, campaign balancing or unrelated systems.

Report the completed integration, historical uncertainties, files affected, artwork provenance and actual verification results.

Do not publish a new numbered release without separate authorization.
