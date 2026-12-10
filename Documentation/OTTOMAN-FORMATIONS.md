# Ottoman land muster

The full-strength campaign muster is 91,000 people. It includes 88,300 combatants and 2,700 specialists and auxiliaries. Fleet crews are accounted for separately. Campaign events, detachments, casualties and reinforcements can change the number actually present. Raising the starting strength applies to new games. Loading an existing campaign preserves its surviving manpower.

| Formation | Full muster |
|---|---:|
| Bashi-bazouks | 16,000 |
| Gönüllü | 19,000 |
| Azabs | 20,000 |
| Storm Janissaries | 1,800 |
| Janissary archers | 1,000 |
| Gunpowder Janissaries | 200 |
| Household cavalry | 1,000 |
| Timariot Sipahis and retainers | 22,000 |
| Akıncı | 5,800 |
| Serbian cavalry | 1,500 |
| Ottoman engineers | 500 |
| Novo Brdo miners | 200 |
| Voynuks | 2,000 |

### Arrival during the siege

The opening force has 61,000 people before campaign-specific changes. Another 30,000 can arrive through the existing provincial convoys. Their full complement comprises 7,000 irregulars, 7,000 volunteers, 5,000 Azabs, 10,000 Timariot cavalry and 1,000 Akıncı. The household, Serbian contingent and siege specialists accompany the opening host.

Each province has a finite share proportional to its configured recruiting output. A fortnightly dispatch can carry twice the ordinary recruit output while that share lasts. At full wealth the eleven provinces can send 11,800 men on each of the first two dispatches and 6,400 on the third. Travel takes another 5–15 days. A province lost before dispatch withholds its outstanding share. Wealth loss slows recruitment. Troops begin consuming camp provisions and contributing to assaults on arrival. The convoy records its slice of the call-up on dispatch, so a save during the journey retains its composition. The 30,000 is a ceiling across the entire siege. Pre-feature saves retain their existing provincial recruitment rules.

## Historical interpretation

The figures are design assumptions. The increase from 56,700 chiefly represents additional volunteers and irregular foot, preserving the approved Azab and Janissary benchmarks. Contemporary testimony illustrates the uncertainty. Nicolò Barbaro estimated about 160,000 men on 5 April. His diary provides an observer’s impression of the host and a chronology of operations. It cannot establish the exact strength of each corps. [Barbaro’s diary, translated by J. R. Jones](https://deremilitari.org/RESOURCES/SOURCES/constantinople3.htm)

The household, timar system and frontier forces give the roster its institutional structure. The three Janissary subdivisions represent duties assigned for gameplay. Early firearms receive a deliberately small contingent. Bashi-bazouk is a retrospective umbrella term. The miners’ place of origin and headcount should be treated as a scenario interpretation. Voynuks represent service communities with a wider historical role than the logistical role used here. [Pál Fodor, Ottoman warfare, 1300–1453](https://www.cambridge.org/core/books/abs/cambridge-history-of-turkey/ottoman-warfare-13001453/89BAC2DCA843E3C3D97F820C3F2FAF5E) · [Gábor Ágoston, Guns for the Sultan](https://assets.cambridge.org/052184/3138/excerpt/0521843138_excerpt.pdf)

## Simulation and saves

The catalogue in `Assets/Scripts/OttomanFormations.cs` owns the starting strengths, assault weights, affiliations, replacement and desertion parameters. The thirteen saved counts are mutually exclusive. Older scripts can read or change the four legacy troop pools through the variable store. A pre-roster save distributes its recorded survivors across eligible formations once. Some of its former Balkan pool becomes specialists. Existing roster saves keep their individual counts.

All thirteen formations consume supplies. A general assault can dismount selected cavalry. Equipment, doctrine and surviving formation strengths constrain each commitment. The approach uses one reciprocal missile budget spread across the volleys. Only the two ranged Janissary formations contribute dedicated Ottoman missile fire. The assault fixture compares interactive and automatic resolution on the same seed.

## Artwork manifest

Retain the shared assault illustrations under `Assets/Resources/UI/MidnightMosaic/Scenes`: `assault-formation`, `assault-battlefield`, `assault-reserves` and `assault-line-holds`. Use them for stages of the engagement. `soldier-janissary` is a candidate for a general corps illustration. The two generic soldier images supply no reliable visual distinction between formations.

The intelligence screen uses four grouped text lists with historical hover descriptions. Dedicated illustrations remain open for the three ordinary infantry types, three Janissary duties, four mounted formations and three specialist or auxiliary groups. For future portraits, distinguish duty through equipment, work and setting. Research fifteenth-century references before assigning a costume to a named formation.
