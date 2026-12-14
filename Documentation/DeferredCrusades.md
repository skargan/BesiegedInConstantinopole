# Deferred crusade branches

Preserved from story8 for future design. Do not reconnect instant army grants. Review routes, costs and arrival timing first.

```yarn
-> As we have accepted Catholicism fully, send our envoy to the Pope and request him to launch a new crusade to help us! <<if GetInt("iReligion") == 1 && GetInt("iFocus") == 4>>  #focus:4 #needfocus:4 #odds:30 #terms:Chance_of_a_full_crusade__lesser_aid_is_also_possible
    <<set $chance = dice(100)>>
    <<if $chance <= 30>>
    Tireless work of your diplomats and the wise decision to mend the Schism create the conditions which allow the Pope to call the Xth crusade, this time to protect Constantinople and repay the sins of the IVth crusade, when Western crusaders sacked the City! Soon, pilgrim warriors flock to your cause, Italians, French, English, Scottish, Spanish, Germans, Portuguese, Hungarians, Polish, Lithuanians, Danes and even a few Swedes. Over the coming months some 3000 infantry, 4000 archers and 800 cavalry arrive, along with maybe 15 000 pilgrims and camp followers who join your general population. The morale of your defenders has never been higher!
    <<Change iInfantry 3000>>
    <<Change iArchers 4000>>
    <<Change iCavalry 800>>
    <<Change fTroopRep 0.4>>
    <<Change iPopulation 15000>>
    <<elseif $chance <= 80>>
    While the Christian kingdoms are not yet ready to commit to a full crusade, many send their volunteers to help you. Venetian and Genoese mercenaries also soon arrive, bringing 600 infantry and 600 archers to support the defence of your city.
    <<Change iInfantry 600>>
    <<Change iArchers 600>>
    <<else>>
    Memories of the defeat at Varna are too fresh... Your call for a new crusade falls on deaf ears, but you do receive a lot of supportive thoughts and prayers directed your way. Some even send you some money, but it feels like a disappointment...
    <<RndChange iMoney 1000 5000>>
    <<endif>>
-> As we have embraced the truth of Orthodoxy and rejected Roman heresy, we send our envoys to Trebizond and the Georgian Kingdom, stressing that if Constantinople falls, it will be the end of the Orthodox world and that they will be next. Announce the first Orthodox Crusade to save Constantinople and call all righteous Stavrophoroi - Orthodox crusaders - to our banner! <<if GetInt("iReligion") == 0 && GetInt("iFocus") == 3>>  #focus:3 #needfocus:3 #odds:20 #terms:Chance_of_a_full_crusade__volunteers_may_still_answer
    <<set $chance = dice(100)>>
    <<if $chance <= 20>>
    In our days, Orthodox realms are few and weak, but your call raises their hearts and triggers an unexpected movement of support for your cause. Orthodox monks from the villages of Ruthenia to the mountains of Armenia ring bells and preach the need to defend Constantinople. Soon, pilgrim warriors flock to your cause, Bulgarians, Georgians, Armenians, Serbs, Ruthenians and even a few Cossacks. Over the coming months some 8000 infantry, 2500 archers and 1200 cavalry arrive, along with maybe 15 000 pilgrims and camp followers who join your general population.
    <<Change iInfantry 8000>>
    <<Change iArchers 2500>>
    <<Change iCavalry 1200>>
    <<Change fTroopRep 0.5>>
    <<Change iPopulation 15000>>
    <<elseif $chance <= 80>>
    In our days, Orthodox realms are few and weak, and there is no will among them for a crusade, but some nonetheless answer the call. Georgian nobility sends 100 young knights and soon a ship of volunteers from Ruthenia arrives, adding another 400 infantry. Also 200 Armenian archers join your cause as well.
    <<Change iInfantry 400>>
    <<Change iArchers 200>>
    <<Change iCavalry 100>>
    The vessel lands its passengers and resumes its own voyage.
    <<else>>
    In our days, Orthodox realms are few and weak. They close their eyes and ears to your pleas.
    <<endif>>
```
