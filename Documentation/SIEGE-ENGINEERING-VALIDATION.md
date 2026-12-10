# Siege engineering playtest handover

8 December 2026. Local candidate tested in a private Windows player.

## What changed for the player

The moat now protects the approach in proportion to its condition. At full strength it improves the contribution of archers and land guns by 30%. From Wall Special Actions the Emperor can choose a workforce, time of day and scale of excavation. A cavalry sortie can cover the workers for an additional 10 vitality. A completed Ottoman ramp blocks excavation until disrupted. The optional public morale penalty for employing civilians is off.

The besiegers accumulate ladders and choose how much of their army and equipment to commit. A ladder admits 100 attackers, a completed ramp 2,000 and a tower 1,000. At most 300 ladders can deploy. Ordinary days produce 10 ladders and dedicated production yields 30–50 in total. The five assault doctrines change when troops are exposed and how hard they press the walls. Provincial deliveries can replenish equipment. Three camp agents reveal supply information, four reveal the equipment inventory and six enable informed choices.

After a retreat, the disposition of abandoned equipment and the men sent to recover it are resolved separately. Equipment has independent 10% recovery rolls. The casualty rule applies once to the eligible surviving assault force at 5%. An intact battering ram persists. The aftermath decision uses existing artwork.

## Production-engine checks

- The runtime C# sources compiled against the cached Unity references. A private Windows player ran 3,047 engineering assertions, including 500 large combined assaults across the five doctrines. Checks covered ramp and moat prerequisites, ladder supply, the 33,000 maximum frontage, ram persistence, arrow-screen limits, intelligence thresholds and save/load.
- 17,238 of 171,000 equipment recovery rolls succeeded (10.08%).
- At 1,280 and 1,600 pixels wide the player exercised wall selection, excavation choices, cancellation and covered dispatch. A confirmed covered dispatch charged 11 vitality including the ordinary action cost. Repeat confirmation did not charge again.
- Raw fixture and UI receipts are in the local output/engineering-check directory. The lasting fixture is Assets/Scripts/SiegeEngineeringChecks.cs.

## Campaign comparison

Fresh preparation starts, Normal difficulty, Fortifications focus and the existing simulator policy. The baseline uses the former assault model with the revised moat, so the paired runs compare assault models. Each campaign continued to a terminal outcome.

| Seed | Model | Siege days | Assaults | Defender losses | Ottoman losses |
|---|---|---:|---:|---:|---:|
| 4530 | Former | 63 | 4 | 1,236 | 13,266 |
| 4530 | Revised | 65 | 7 | 5,800 | 13,537 |
| 4531 | Former | 36 | 5 | 2,513 | 20,652 |
| 4531 | Revised | 42 | 1 | 306 | 5,452 |
| 4532 | Revised | 0 | 0 | 0 | 0 |
| 4533 | Revised | 54 | 11 | 5,204 | 18,630 |

Five of the 19 assaults committed fewer than 5,000 men, 13 committed between 5,000 and 20,000, and one exceeded 20,000. The cautious Sultan in seed 4530 eventually committed 32,000 using 300 ladders and a ramp. The balanced Sultan in 4531 committed 8,900 once. In 4533 an aggressive Sultan using a predominantly methodical strategy mounted 11 assaults, ending with three commitments of 4,500. In 4532 the Emperor died before the siege. None of the four revised campaigns won.

## Balance recommendation

Retain the production rate and deployment cap for the next playtest. They allowed a major assault without making it routine. Defender losses diverged sharply between the two paired seeds. Changing global lethality on that evidence would be premature. In the next comparison, prioritise the incentive for repeated small attacks, the value of informed disruption and excavation, and how much pressure persists when enemy supply is interrupted. The campaign policy did not independently choose excavation. Its value to a player remains an open playtest question.
