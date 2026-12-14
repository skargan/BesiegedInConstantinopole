using System.Collections.Generic;

using System.Linq;

using System.Text;

using UnityEngine;



// Reports actual state changes after Yarn commands run, including random outcomes.

public static class EventOutcome

{

    private static readonly Dictionary<string,string> Names = new Dictionary<string,string> {

        {"iLoyalty0","Giovanni loyalty"},{"iLoyalty7","Isidore loyalty"},{"iLoyalty203","Gennadios loyalty"},
        {"iCampAlert","Enemy camp alert (points)"},{"iIncome","Daily merchant levy (gold)"},{"fSultanRage","Sultan's fury"},{"iEnemyDelay","Enemy operations delayed (days)"},{"iTurkCannons","Ottoman cannons"},{"iTurkSpies","Ottoman spies in Constantinople"},{"iPopulation","City population"},{"iMoney","Gold"},{"iInfantry","Infantry"},{"iArchers","Archers"},{"iCavalry","Cavalry"},

        {"iVarangians","Varangian Guard"},{"iShips","Ships"},{"iCannons","Cannons"},{"iProvisions","Provisions"},{"iMaterials","Materials"},

        {"iEngineers","Engineers"},{"iSpies","Spies"},{"iSecrets","Secrets"},{"iAmmunition","Ammunition"},{"iHealers","Monks"},

        {"iBalkans","Azab infantry"},{"iBazouks","Gönüllü irregulars"},{"iJanissaries","Janissaries"},{"iFood","Ottoman provisions"},

        {"fHealth","Emperor's vitality"},{"fOuterWall","Theodosian Wall"},{"fMiddleWall","Constantinian Wall"},{"fInnerWall","Severan Wall"},

        {"fMoat","Moat integrity"},{"fNobleRep","Noble support"},{"fPeopleRep","Public morale"},{"fPriestRep","Clergy support"},{"fTroopRep","Army morale"},

        {"fGalataRep","Galata relations"},{"fInfantryQuality","Infantry quality"},{"fArchersQuality","Archer quality"},{"fCavalryQuality","Cavalry quality"},

        {"bCharWarrior0","Giovanni Giustiniani"},{"bCharAdmiral1","Alvise Diedo"},{"bCharDiplomat4","George Sphrantzes"},{"bCharAdministrator2","Loukas Notaras"},{"bCharEnemy8","Hasan the Janissary"},{"bCharNomad3","Prince Orhan"},{"bCharArtillerist5","Orban"},{"bCharArchitect6","Johannes Grant"},{"bCharCardinal7","Cardinal Isidore"},

        {"bGalataIndependence","Galata independence"},{"bStraitsOpen","Bosphorus passage"},{"bMoreanDistraction","Morean diversion"},

        {"bTechGreekFire","Greek fire"},{"bTechCounterCannons","Counter-battery artillery"},{"bTechGrapeshot","Grapeshot"}

    };

    private static string Name(string key) => Names.TryGetValue(key,out var value) ? value : System.Text.RegularExpressions.Regex.Replace(key.Substring(1),"([a-z])([A-Z])","$1 $2");

    static double FoodBalance(VariableSingleton.CampaignSave state,string key)=>
        (state.ints.FirstOrDefault(v=>v.key==key)?.value??0)+(state.ints.FirstOrDefault(v=>v.key=="iProvisionPart_"+key)?.value??0)/1000000d;
    static readonly HashSet<string> LowerIsBetter=new HashSet<string>{
        "iCampAlert","fSultanRage","iTurkCannons","iTurkSpies","iBalkans","iBazouks","iJanissaries",SharedProvisions.Camp
    };

    public static string Describe(VariableSingleton.CampaignSave before, VariableSingleton.CampaignSave after,bool styled=false)

    {

        var report=new StringBuilder();
        string Delta(string key,double value,string amount)
        {
            if(!styled)return amount;
            bool good=(value>0)!=LowerIsBetter.Contains(key);
            return "<color="+(good?"#A8D3A9":"#ECA59A")+">"+amount+"</color>";
        }
        report.Append(PopulationAccounting.Report(before,after));
        foreach(string food in new[]{SharedProvisions.City,SharedProvisions.Camp}) {
            if(food==SharedProvisions.Camp&&DailyLifeEvents.I("iSpies")<3)continue;
            double prior=FoodBalance(before,food),current=FoodBalance(after,food),delta=SharedProvisions.WholeShown(current)-SharedProvisions.WholeShown(prior);
            if(delta!=0)report.AppendLine(Name(food)+": "+Delta(food,delta,(delta>0?"+":"")+SharedProvisions.Format(delta))+"  →  now "+SharedProvisions.Format(current));
        }

        var ints=before.ints.ToDictionary(v=>v.key,v=>v.value);

        foreach(var v in after.ints)

        {
            if(v.key=="iGiftsSent"||v.key=="iSerbianService"||System.Array.IndexOf(OttomanFormations.Pools,v.key)>=0)continue;
            if(v.key.StartsWith("iOttUnit")){
                var formation=System.Array.Find(OttomanFormations.All,f=>f.Key==v.key);
                if(formation!=null&&formation.Group>=0&&ints.TryGetValue(v.key,out int previous)&&previous!=v.value){
                    int diff=v.value-previous;
                    report.AppendLine(formation.Name+": "+Delta("iCampAlert",diff,diff.ToString("+#,0;-#,0;0"))+"  →  now "+v.value.ToString("N0"));
                }
                continue;
            }
            if(v.key=="iCardinalReceptionDone"||v.key=="iGennadiosPresent")continue;
            if(v.key==SharedProvisions.City||v.key==SharedProvisions.Camp||v.key.StartsWith("iRecruitmentLost")||v.key==TheodoroVisit.FailedRiddleDayKey)continue;
            if(v.key.StartsWith("iProvision")&&v.key!="iProvisions")continue;

            if(v.key=="iCustomsBroken"||v.key=="iEnvoyRush"||v.key=="iEnvoyLoss"||v.key=="iStartLevel")continue;
            if(v.key.StartsWith("iWbw") || v.key.StartsWith("iOtt") || v.key.StartsWith("iHard") || v.key.StartsWith("iCombat") || v.key=="iEmperorAtWall" || v.key=="iFencing" || v.key.StartsWith("iLife") || v.key.StartsWith("iPopulation") || v.key=="iMerchantFavor")continue;
            if(v.key.StartsWith("iPrepDone") || v.key.StartsWith("iGalataEvent") || v.key=="iPreparationVersion" || v.key.StartsWith("iShah") || v.key=="iFoodShortfall" || v.key=="iHungerDays" || v.key=="iHungerOfferedDay") continue;
            if(v.key.StartsWith("iSultanVisit") || v.key.StartsWith("iSultanTalk") || v.key.StartsWith("iSultanSeen") || v.key=="iSultanConversationDay" || v.key=="iTurkPolicy" || v.key.StartsWith("iAdventurer")) continue;
            if(v.key=="iTurkSpies" && before.ints.FirstOrDefault(x=>x.key=="iTurkPolicy")?.value!=after.ints.FirstOrDefault(x=>x.key=="iTurkPolicy")?.value)continue;
            if(v.key.StartsWith("iPol")) continue;
            if(v.key.StartsWith("iBloc") || v.key.StartsWith("iAllegiance") || v.key=="iBanishmentUsed") continue;
            if(v.key.StartsWith("iCourtState") || v.key=="iTurkConfiscatedGold" || v.key=="iTurkishBattalionCreated" || v.key=="iTurkScreeningIntercepted") continue;

            if(v.key.StartsWith("iAidState") || v.key.StartsWith("iAidDays")) continue;

            if(!ints.TryGetValue(v.key,out var old) || old==v.value) continue;

            const string goodwillPrefix = "iDiplomacyGoodwill_";
            if (v.key.StartsWith(goodwillPrefix) && int.TryParse(v.key.Substring(goodwillPrefix.Length), out int country)
                && country >= 0 && country < CountryDiplomacy.Definitions.Length)
            {
                long difference = SharedProvisions.WholeShown(v.value / 100d) - SharedProvisions.WholeShown(old / 100d);
                if (difference == 0) continue;
                report.AppendLine(CountryDiplomacy.Definitions[country].Name + " goodwill: " + Delta(v.key,difference,difference.ToString("+0;-0;0")) + " → now " + SharedProvisions.Format(v.value / 100d));
                continue;
            }
            if(v.key=="iRumeliRecon" && v.value==1){report.AppendLine("Fortress plans secured");continue;}
            if(v.key=="iRumeliLandmark" && v.value>=1 && v.value<=4){
                report.AppendLine(new[]{"","Rumeli Fortress located","Rumeli Fortress in ruins","Rumeli Fortress captured","Rumeli guns silenced"}[v.value]);continue;
            }
            if(v.key=="iFocus") {report.AppendLine("Siege Focus: "+FocusIcon.Names[Mathf.Clamp(v.value,0,4)]);continue;}

            if(v.key=="iGrandCannon") {report.AppendLine("Grand Cannon: "+new[]{"None in service","Ottoman possession","City possession"}[Mathf.Clamp(v.value,0,2)]);continue;}
            if(v.key=="iFleet"&&Relief.Escorting){report.AppendLine("Escorting relief from "+CouncilActions.Allies[Relief.Escort].Name);continue;}
            if(v.key=="iFleet") {report.AppendLine("Fleet orders: "+new[]{"Raid Ottoman supplies","Raid the coast and shipping","Bring grain from Crimea","Defend the Golden Horn","Bring volunteers",DailyLifeEvents.I("iShips")>0?"Awaiting orders":"Fleet destroyed"}[Mathf.Clamp(v.value,0,5)]);continue;}
            if(v.key=="iCommander" && v.value<0) {report.AppendLine("Commander: vacant");continue;}
            if(v.key=="iCommander") {report.AppendLine("Commander: "+CourtRoster.CommanderName(v.value));continue;}

            if(v.key=="iReligion") {report.AppendLine("Religious policy: "+new[]{"Orthodoxy retained","Full Union","Partial Union"}[Mathf.Clamp(v.value,0,2)]);continue;}

            if(v.key=="iHarvestDay") {report.AppendLine(v.value==0?"The garden harvest has been collected.":"First garden harvest expected "+new System.DateTime((long)v.value*System.TimeSpan.TicksPerDay).ToString("d MMM yyyy")+".");continue;}
            long factor=1;

            long change=(v.value-(long)old)*factor;

            report.AppendLine(Name(v.key)+": "+Delta(v.key,change,(change>0 ? "+" : "")+change.ToString("N0"))+"  →  now "+(v.value*factor).ToString("N0"));

        }

        var floats=before.floats.ToDictionary(v=>v.key,v=>v.value);

        foreach(var v in after.floats)

        {

            if(!floats.TryGetValue(v.key,out var old) || Mathf.Abs(v.value-old)<.0001f) continue;

            if(v.key.EndsWith("Quality")) {
                float improvement=v.value-old;
                report.AppendLine(Name(v.key)+": "+Delta(v.key,improvement,(improvement>0?"+":"")+improvement.ToString("0%"))+" → now "+v.value.ToString("0%")+" lethality");continue;
            }
            long delta=SharedProvisions.WholeShown(v.value*100)-SharedProvisions.WholeShown(old*100);
            if(delta==0)continue;

            report.AppendLine(Name(v.key)+": "+Delta(v.key,delta,(delta>0?"+":"")+delta.ToString("0")+" points")+"  →  now "+SharedProvisions.Format(v.value*100)+"%");

        }

        var bools=before.bools.ToDictionary(v=>v.key,v=>v.value);

        foreach(var v in after.bools)

        {

            if(!bools.TryGetValue(v.key,out var old) || old==v.value) continue;

            string state=v.key.StartsWith("bChar") ? (v.value?"available":"no longer available") : (v.value?"active":"inactive");

            report.AppendLine(Name(v.key)+": "+state);

        }

        return report.Length>0 ? report.ToString() : "";

    }

}

