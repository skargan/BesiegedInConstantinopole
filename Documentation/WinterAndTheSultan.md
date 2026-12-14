# Winter and the Sultan | Design review, 14 December 2026

## The price of another season

Starting on 6 April, 165 completed days takes us to 18 September and 240 to 2 December. The shorter game needs a political or logistical ending. Reserve snowfall for Winter. Neither threshold predicts the weather. The victory rule is time survived, with an active Last Stand resolved first.

| To reach endurance | First full campaign | Repeat campaign |
|---|---|---|
| Autumn, 165 | 3 h 15 to 4 h 58 | 1 h 19 to 2 h 24 |
| Winter, 240 | 4 h 30 to 6 h 50 | 1 h 50 to 3 h 20 |

Estimates assume 30–50 minutes preparing and 60–90 seconds per siege day on first reading, 10–20 minutes and 25–45 seconds on replay. The average includes fighting. Pauses and reloads excluded. Defeat can come much sooner. Measure active reading, town management and battle time separately in human playtests. Simulation speed cannot tell us player duration.

## The contingent

The opening return totals 59,000. Gönüllü irregulars and Azab infantry start at 17,600 each, rising to 27,600 each at full muster. Sipahi cavalry rise from 18,800 to 28,800. The Serbian contingent supplies all 1,500 Christian Balkan subjects at present. The three Janissary roles total 3,000. Engineers number 500. Total 89,000. Cannons and captives are counted separately.

[Warfare in the Serbian State](https://www.academia.edu/126626758/Warfare_in_the_Serbian_State_from_the_Late_14th_to_the_Mid_15th_Century) discusses Mihailović’s report of 1,500 horsemen. Dismounting at the walls, the blessing, deployment weights and comparative strength are game interpretations. Azab pressure 0.90 and contact 0.120 rise to 1.00 and 0.135 for this contingent. They join major infantry attacks, sit out probing attacks and cannot intercept sallies. Ordinary Ottoman reinforcements do not replace them. The existing paid preparation recruitment of 500 and intervention recall draw from surviving men. Neither is the proposed loyalty story.

**Future story | The Despot’s Oath.** Record what the contingent witnesses, including countryside raids, abuses and clemency. A captain first asks leave to bury his countrymen. A messenger then brings contradictory letters under the Despot’s seal. Only at the last decision does the whole remaining contingent choose allegiance. Staying preserves service. Breaking with Mehmed opens two mutually exclusive routes, withdrawal to Serbia for a land war or entry into the City with their commander. Deduct survivors once. Decide whether this supersedes the older paid recruitment event before enabling the arc. No loyalty meter, automatic desertion or new court character in this pass.

## Mehmed’s correspondence | proposals only

Fury now falls one point per completed siege day. Start by testing three quiet events and three wrath events. Use one shared 15-day interval, unique events, and at most two of either kind per campaign. At zero require three calm days and an occasional roll. At high fury draw only when crossing a threshold, never trigger the entire list after a large increase. Broken customs block personal correspondence. Witness reports can still arrive. Release or loss always draws from the remaining captive count. These are fictional possibilities.

### The Sultan’s Magnanimity | zero fury

1. **Five Hundred Names** — A list comes back from the camp with a cross beside each name. Up to 500 prisoners return. The City must feed them.
2. **A Couplet at Dusk** — Mehmed sends two lines on the brevity of kingship. Return a verse for a personal reply or make it public for noble support.
3. **The Sultan’s Table** — A covered dish arrives on silver. Give it to the infirmary for popular support or return the plate with thanks.
4. **The Physician’s Pass** — One physician may cross before midnight. Choose treatment for the Emperor or the wounded.
5. **The Bell for the Dead** — Both sides observe a burial hour. Recover morale at the cost of a day’s work on the walls.
6. **A Book in Greek** — A manuscript bears corrections in two hands. Study it for a research benefit or send it to the monastery.
7. **The Lost Apprentice** — A captive knows the names of the master builders. Ransom a small group to regain one engineer.
8. **An Old Woman’s Petition** — The Sultan has granted a widow her son. Let her tell the market or keep the favour private.
9. **Bread for the Children** — A cart of flour arrives under a flag. Accept provisions or refuse the public spectacle.
10. **The Missing Seal** — A lost imperial seal is returned. Gain one secret or quietly restore a compromised messenger.
11. **A Game by Correspondence** — Only after the chess set was sent, a position arrives on a slip of paper. Spend one secret to uncover the offer hidden in the reply.
12. **Water at the Gate** — A temporary pass lets families draw water. Reduce sickness or use the interval to bring in wounded.
13. **The Names of the Living** — A chaplain may enter the camp. Learn the prisoner count once without exposing unrelated intelligence.
14. **A Safe Boat** — A family may leave under protection. Decide between a court household and a boatful of orphans. Record the choice for the epilogue.
15. **A Word Without Witnesses** — An interpreter offers a private audience. Learn one proposed surrender condition without a formal request.

### The Sultan’s Wrath | minimum fury

1. **25 · The Letter Returned** — The seal is intact. No reply will come for three days.
2. **30 · The Merchant’s Warning** — A trader refuses the crossing. Pay insurance or lose a day of imports.
3. **35 · The Interpreter Is Gone** — Spend a secret to learn why or wait for the next report.
4. **40 · An Empty Cart** — Families recognise the cart that took their neighbours. A vigil costs gold and protects popular support.
5. **45 · No Ransom Today** — Pending exchanges stall. Recover the money or keep it in escrow.
6. **50 · The Captains Summoned** — A camp informant reports an angry audience. Reveal the next operation at the cost of losing contact for a week.
7. **55 · The Closed Tent** — A gift comes back unopened. Preserve the gift and its price, delay another attempt.
8. **60 · Names Struck Through** — The camp reports executions. Remove up to 100 captives. Public mourning restores church support at a morale cost.
9. **65 · The Valley Falls Silent** — Refugees arrive ahead of a raid. Open the gates to save families or preserve food. Require a remaining raid.
10. **70 · The Herald’s Ultimatum** — A public proclamation shakes the nobility. Answer in person or leave it to the Senate.
11. **75 · The Bell Across the Water** — News of a seized church reaches the City. Choose a public procession or keep the workers at their posts.
12. **80 · The Missing Envoy** — A messenger fails to return. Spend intelligence to distinguish captivity from death.
13. **85 · A Sentence at Dawn** — Ottoman officers are punished. The besiegers recover some discipline but lose a day of organisation.
14. **90 · The Prisoners’ Roll** — A death list reaches the gate. If customs permit, trade one concession for a reprieve. Resolve only the captives still present.
15. **95 · The Sultan Swears an Oath** — A proclamation threatens the City. Give the player one last opportunity to read altered terms before they lapse.

## Presentation review

A source survey of 277 non-editor scripts after excluding named checks, captures, probes and tests found 261 CampaignHUD.Panel calls, 131 ImperialTheme.Panel calls and 119 direct colour assignments in the searched spelling. These overlap and include transparent input elements. They are review leads, not a count of defects.

- Event choice and results screens now use consistent option weight, a framed title, dark mosaic surfaces and artwork boundaries. The assault loss appears once in the ledger. Leave negative space inside the illustration mount where cropping would remove the subject.
- The surrender scroll separates category, proposed outcome and italic explanation. Six agents unlock the separate intelligence strip. Gift names lead the card and the cost and fury change share a footer. Court response panels have additional framing.
- Next visual checks in order of risk are the assault and ladder screens with narrow value rows, the market with long price strings, Candar and recruitment with disabled buttons, and the map with its legend open. Capture at 1280×720 and 1920×1080 with text expansion. Preserve transparent map controls. Check the focus outline on dark surfaces. Do not frame every label individually.
- Historical H marks apply to decisions. Quoted wording, supposed motives and exact staging can be adaptations. [Doukas as discussed by Crowley](https://erenow.org/postclassical/1453theholywarforconstantinople/14.php) informs the late May refusal moved into the opening audience. [Barbaro as quoted by Genç](https://www.ancientportsantiques.com/wp-content/uploads/Documents/ETUDESarchivees/Chains/GoldenHornChain-Genc2023.pdf#page=275) informs the chain. [The Fall of Constantinople to the Ottomans](https://api.pageplace.de/preview/DT0400.9781317880523_A24446985/preview-9781317880523_A24446985.pdf#page=14) informs Giustiniani’s role. Leave invented tactical alternatives unmarked.

## Private verification

Winter54 is the initial Unity export. WinterViews54 uses a private recompiled script assembly with the subsequent changes. Check stand-review.log and Shots in that folder. Existing saves without a duration use Autumn. Old saves cannot reconstruct which gifts were sent before tracking. The initial 5,000 captives and maximum 10% labour benefit are tunable assumptions. Candar’s independent ransom convoys remain separate. No new exchange menu.


### Matched trials with the separate contingent

Results in output/BalkanAutumn54 and output/BalkanWinter54. Same player fingerprint, seed 77120, Historian policy, Balanced, normal preparation. The runner now accepts --winter. The other test batches predate the final Serbian change.

| Focus | Autumn | Winter | First hunger |
|---|---|---|---|
| Fortifications and Artillery | Support lost 153 | Support lost 153 | 137 |
| Mobilisation | Last Stand lost 105 | Last Stand lost 105 | None |
| War Economy | Endured 165 | Support lost 167 | 150 |
| Faith and Unity | Last Stand lost 153 | Last Stand lost 153 | 142 |
| Diplomacy and Spycraft | Last Stand lost 148 | Last Stand lost 148 | None |

One starting seed across five policies of focus choice can reveal a cut-off effect but cannot estimate a win rate. In the next panel test food-first play alongside the same baseline before tuning the extra 75 days. Prioritise long-run supply and political stamina.
