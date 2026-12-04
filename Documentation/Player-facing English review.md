# Player-facing English · proposed corrections

## First campaign and recurring events

The line numbers below refer to `Assets/Yarn/Test/Story_events_YARN_11.yarn` unless another source is named. Replacements apply to the quoted passage. They preserve the event choices and consequences.

| Where | Current wording | Suggested wording |
|---|---|---|
| Opening messenger, line 4 | “A dusty messenger stumbles into your courtroom, clearly after riding many miles.” | “A dusty messenger stumbles into your court. He has ridden many miles.” |
| Opening messenger, line 4 | “His criers are spreading the call of Jihad across Anatolia and the Balkans, his engineers are improving roads and bridges leading to Constantinople” | “His criers are spreading the call to jihad across Anatolia and the Balkans. His engineers are improving the roads and bridges leading to Constantinople” |
| Opening messenger, line 4 | “Although you have suspected that this attack will come, you hoped for more time.” | “You suspected this attack would come, but you hoped for more time.” |
| Orthodox settlement, line 27 | “Damned be those heretics, war or peace, we shall remain Orthodox.” | “Damned be those heretics! In war or peace, we shall remain Orthodox.” |
| Orthodox settlement, line 27 | “Cardinal Isidore is exiled to convert heathens in Lapland, he is never heard from again.” | “Cardinal Isidore is exiled to convert heathens in Lapland. He is never heard from again.” |
| Full union, line 33 | “We will fully embrace Union of Florence” | “We will fully embrace the Union of Florence” |
| Symbolic union, line 39 | “We need the Catholic aid, but also we need to maintain our priests happy.” | “We need Catholic aid, but we must also keep our priests on our side.” |
| Symbolic union, line 39 | “Let us adopt Catholic faith by symbolically accepting the Union of Florence, but without enforcing it.” | “Let us accept the Union of Florence in principle, without enforcing it.” |
| Wall preparation, line 55 | “The only time these walls have been breached was during the sack of the City in 1204 by the Frankish crusaders.” | For the tense alone, “These walls were breached only once, during the sack of the City by the Frankish crusaders in 1204.” Verify the reference to this particular stretch of wall before approving the claim. |
| Wall preparation, line 55 · rules correction | “If the enemy successfully breaches all the three walls ... after the final assault you will lose the game.” | “If the last defensive line falls, your remaining troops must make a final stand inside the City.” The current text tells players that defeat is certain. |
| Wall preparation, line 55 | “Do not let this happen, Empire must not be allowed to perish!” | “Do not let this happen. The Empire must not perish!” |
| Orban, lines 99 and 107 | “he is dealing with dark arts” | “he practises the dark arts” |
| Orban, line 107 | “Orban considers our offer and after some grumbling, agrees.” | “Orban considers our offer and, after some grumbling, agrees.” |
| Refugees, line 134 | “the gate of St.Romanus” | “the Gate of St Romanus” |
| Refugees, line 134 | “What effect it will have, only time will tell.” | “Only time will tell what effect it will have.” |
| Appeal to Christendom, line 242 | “Alone we shall fall, that is certain to everyone from megas doux himself down to the blind Cuman beggar” | “Alone we shall fall. Everyone knows it, from the megas doux himself down to the blind Cuman beggar” |
| Appeal to Christendom, line 242 | “The time has come to call upon Christendom and ask for their help.” | “The time has come to ask the rulers of Christendom for help.” |
| Appeal to Christendom, line 242 | “Recent battle of Varna in 1444 has been a major defeat for the Christian nations” | “The Battle of Varna in 1444 was a major defeat for the Christian nations” |
| Food riot · Random_events_recurring.yarn, line 79 | “the Emperor deploys city guard” | “the Emperor deploys the city guard” |

## Characters, controls and variable quantities

| Where | Current wording | Suggested wording |
|---|---|---|
| CandarRemarks.json, line 9 | “Rome has fallen so many times... You have becoming exceedingly efficient at it.” | “Rome has fallen so many times. You have become exceedingly efficient at it.” |
| Continue Game.unity, line 15909 · repair control | “This will order rapairs of the fortifications” | “Order repairs to the fortifications.” Check the duplicate label in Game.unity if that scene is retained. |
| ReliefStormSystem.cs, line 27 · Ottoman losses | “1 ships sunk.” | Display “1 ship sunk.” for one and “2 ships sunk.” for two. |
| ReliefStormSystem.cs, line 31 · imperial losses | “1 remain” and “1 ship engineers” | Use “1 ship remains” and “1 ship engineer”. For example, “We lost two ships in open water. One ship remains.” Keep the recorded crew and engineer totals in the report. |

## Scope

A local British-English grammar scan examined 8,206 prose fragments from 255 source files, including the active Yarn catalogue, content catalogues, game scripts, and text serialized in scenes and prefabs. The candidates above were checked against their source sentences. Proper names, historical quotations, deliberate character diction and specialist terminology account for many automatic flags. The scan also included some legacy scenes and internal strings. Runtime combinations, text embedded in artwork and line wrapping need a separate on-screen pass. This list contains proposed edits.
