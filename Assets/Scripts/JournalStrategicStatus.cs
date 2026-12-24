using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A read-only projection of existing campaign state, never a second simulation.
public static class JournalStrategicStatus
{
    public sealed class Indicator { public string Id,Name,Status; public Indicator(string id,string name,string status){Id=id;Name=name;Status=status;} }
    public static string Explanation(string id){
        switch(id){
            case "city":return "Damage to Constantinople, from untouched to razed. The final fighting can leave permanent scars.";
            case "customs":return SultanNegotiations.CustomsHint;
            case "marriage":return "The Emperor’s personal relationship status. An affair can influence his daily vitality and standing at court.";
            case "food":return "Consecutive days of shortages and their cost in public morale.";
            case "bosphorus":return "Whether Black Sea expeditions can pass the strait.";
            case "chain":return "The harbour barrier. Overland slipways can bypass an intact chain.";
            case "galata":return "Which ruler the Genoese colony favours.";
            case "union":return "Your policy towards union with Rome shapes church relations and western relief.";
            case "sea":return "The balance between the fleets affects blockades and interception.";
            case "battalion":return "Whether the Turkish mercenary battalion remains in service.";
            case "shelter":return "Whether the Ionian islands offer shelter to evacuees.";
            default:return "Whether the Emperor has secured a refuge in exile.";
        }
    }
    public static string UnionPosition {
        get {
            int policy=DailyLifeEvents.I("iReligion");
            if(policy==1)return "Implemented";
            if(policy==2)return "Symbolic";
            bool considered=DecisionJournal.Entries.Any(e=>e.id=="union-of-florence")||VariableSingleton.HasSiegeStarted()||VariableSingleton.Turn>11;
            return considered?"Rejected":"Undecided";
        }
    }
    public static List<Indicator> Read(){
        return Rows(key=>DailyLifeEvents.I(key), VariableSingleton.GetBoolVariable, id=>DecisionJournal.Entries.Any(e=>e.id==id),
            UnionPosition, SultanNegotiations.Customs, SharedProvisions.Stock("cityPenalty"));
    }
    public static string SavedBriefing(VariableSingleton.CampaignSave save){
        var numbers=save.ints.ToDictionary(v=>v.key,v=>v.value);
        int Number(string key,int fallback=0)=>numbers.TryGetValue(key,out var value)?value:fallback;
        bool Flag(string key)=>save.bools.Any(v=>v.key==key&&v.value);
        bool Recorded(string id)=>save.journal!=null&&save.journal.Any(e=>e.id==id);
        int focus=Number("iFocus",-1), religion=Number("iReligion");
        string union=religion==1?"Implemented":religion==2?"Symbolic":Recorded("union-of-florence")||save.turn>11?"Rejected":"Undecided";
        var rows=Rows(k=>Number(k),Flag,Recorded,union,Number("iCustomsBroken")>0?"Broken":save.floats.Any(x=>x.key=="fSultanRage"&&x.value>.500001f)?"Compromised":"In force",Number("iProvisionStock_cityPenalty")+Number("iProvisionPart_cityPenalty")/1000000d);
        return "Siege focus · "+(focus>=0&&focus<FocusIcon.Names.Length?FocusIcon.Names[focus]:"Undecided")+
            "\nCommander · "+CourtRoster.CommanderName(Number("iCommander",-1))+"\n\n"+
            string.Join("\n",rows.Take(10).Select(r=>r.Name+" · "+r.Status));
    }
    static List<Indicator> Rows(System.Func<string,int> number,System.Func<string,bool> flag,System.Func<string,bool> recorded,string union,string customs,double penalty){
        int galata=number("iGalataState"),shortageDays=number("iHungerDays");
        bool chain=flag("bGoldenHornChain");
        int inside=chain?number("iPortShips"):0, enemyInside=chain?number("iOttHornShips"):0;
        var dominance=NavalState.CompareFleets(number("iShips")-inside-(chain?System.Math.Abs(number("iPortPassage")):0),number("iTurkShips")-enemyInside);
        string foodStatus=shortageDays==0?"No shortages":
            "Shortage day "+shortageDays+" · Public morale −"+SharedProvisions.Format(penalty)+" points";
        var rows=new List<Indicator>{
            new Indicator("city","Condition of the City",FinalStand.Condition(number("iFinalStandDamage"))),
            new Indicator("customs","Diplomatic customs",customs),
            new Indicator("marriage","Emperor’s marriage",CourtIntrigue.MarriageStatus(number("iLadyMarriageState"),number("iLadyRoute")==1)),
            new Indicator("food","Food situation",foodStatus),
            new Indicator("bosphorus","Bosphorus Passage",flag("bStraitsOpen")?"Open":"Closed"),
            new Indicator("horn","Golden Horn",Horn.Status(chain,inside,enemyInside)),
            new Indicator("chain","Golden Horn Chain",flag("bGoldenHornChain")?"Present":"Absent"),
            new Indicator("galata","Galata Alignment",galata==3?"Pro-Ottoman":galata==1||galata==2?"Pro-Emperor":"Neutral"),
            new Indicator("union","Union of Florence",union),
            new Indicator("sea","Sea Dominance",dominance==NavalState.Control.Imperial?"Imperial Fleet":dominance==NavalState.Control.Ottoman?"Ottoman Fleet":"Contested")
        };
        bool battalion=number("iTurkishBattalionCreated")>0;
        if(battalion||recorded("turkish_battalion_created"))rows.Add(new Indicator("battalion","Turkish Mercenary Battalion",battalion?"Active":"Inactive"));
        if(number("iDiplomacyIonianShelter")>0)rows.Add(new Indicator("shelter","Ionian Refugee Shelter","Secured"));
        if(number("iDiplomacyIonianExile")>0)rows.Add(new Indicator("refuge","Personal Refuge","Secured"));
        return rows;
    }
}

public sealed class JournalStatusRefresh:MonoBehaviour
{
    string previous;
    void Update(){string current=string.Join("|",JournalStrategicStatus.Read().Select(r=>r.Id+":"+r.Status));if(current==previous)return;previous=current;DecisionJournal.RefreshStatus();}
}
