using UnityEngine;
using System.Linq;

public static class EspionageSystem
{
    public static readonly int[] AlertGain = {3,15,30,0,25,20};
    public static readonly string[] Descriptions = {
        "A cook, a discontented captain, a beggar at the camp gates: each new contact sees something others miss. More agents reveal more of the enemy's plans.",
        "Ottoman bombards threaten the very stones of our walls. Send agents among the batteries to damage guns and put them out of action.",
        "An army marches on its stores. Burn the grain and fodder to force fresh supply runs; hunger and interrupted pay can drive soldiers to desert.",
        "Ottoman informants move among the people of Constantinople. Trace their contacts and uncover their hiding places before they can betray the City's defences.",
        "Bribe a clerk, copy a letter, listen beyond a tent flap. Gather the knowledge and contacts that can open doors for the Empire.",
        "Mislead the camp clerks and interrupt deliveries to the siege works. A day spent untangling false orders gives our defenders time to breathe."
    };
    public static readonly string[] IntelligenceLabels = {
        "Enemy soldiers", "Ottoman siege engineering", "Ottoman fleet", "Ottoman logistics",
        "Ottoman morale", "Detailed Intelligence", "Next Ottoman operation", "Enemy spies and their assessment", "Ottoman strategy and fury", "Assassinate Mehmed"
    };
    static readonly string[] Sources={
        "Rolls from the pay tent reveal which formations the Sultan can still call upon.",
        "Carpenters and gun crews tell us what the Sultan can bring against the walls.",
        "Boatmen count warships along the shore. Their reports show the strength of the blockade.",
        "Our agents watch the ration wagons to learn how long the army can stay.",
        "Camp followers hear how the ranks are holding up.",
        "Contacts close to command reveal exact odds and known stakes on informed choices.",
        "Contacts near the officers hear which orders are being read.",
        "Captured letters name infiltrators and reveal what the enemy believes about our defences.",
        "Interpreters follow the Sultan’s strategy and temper.",
        "A contact inside the household can bring an agent within reach of Mehmed."
    };
    public static string Source(int level) => Sources[level];
    public static string Locked(int level) => $"Requires {level+1} {(level==0?"agent":"agents")} in the Ottoman camp.";
    public const int EngineeringAgents = 2;
    public const int FleetAgents = 3;
    public const int LogisticsAgents = 4;
    public const int DetailedIntelligenceAgents = 6;
    public static bool HasDetailedIntelligence => CouncilActions.Int("iSpies")>=DetailedIntelligenceAgents;
    public static int AlertFloor => MehmedAssassination.HasFailed ? 50 : 0;
    public static int ClampAlert(int value) => Mathf.Clamp(value,AlertFloor,100);
    public static int Alert => ClampAlert(CouncilActions.Int("iCampAlert"));
    public static void EnforceAlertFloor() => VariableSingleton.SetInt("iCampAlert",Alert);
    public static float LossChance(int mission) => mission==3 ? 5f : 5f+Alert*.5f;
    public static string IntelligenceValue(int level)
    {
        if(CouncilActions.Int("iSpies")<level+1) return "Unknown";
        switch(level) {
            case 0: return OttomanFormations.Total.ToString("N0");
            case FleetAgents-1: return PlayerCount.Of(NavalState.EnemyShips,"warship")+$" at sea · {Horn.Theirs} in the Horn · {Horn.DisabledOutside+Horn.DisabledInside} damaged";
            case LogisticsAgents-1: return SharedProvisions.Format(SharedProvisions.Stock(SharedProvisions.Camp))+" provisions · "+SharedProvisions.Format(SharedProvisions.OttomanDemand)+" per day · "+PlayerCount.Days(Mathf.FloorToInt((float)SharedProvisions.CampDays))+" remaining";
            case EngineeringAgents-1: return PlayerCount.Of(CouncilActions.Int("iTurkCannons"),"cannon")+(DailyLifeEvents.I("iOttGrandCannon")>0?" and the great bombard":"")+
                "\nRamp "+VariableSingleton.GetPercentFloat("fSiegeRamp")+" · Tower "+SiegeEngineering.TowerStatus+" · Ram "+(VariableSingleton.GetBoolVariable("bBatteringRam")?"ready":"absent")+
                (SiegeEngineering.Active?$"\n{SiegeEngineering.Ladders:N0} ladders in camp ({Mathf.Min(SiegeEngineering.Cap,SiegeEngineering.Ladders)} deployable) · {SiegeEngineering.Screens} shields ({Mathf.Min(SiegeEngineering.Rules.maxScreens,SiegeEngineering.Screens)} deployable)\nEstimated capacity {SiegeEngineering.Capacity:N0} men.":"");
            case 4: return "Ottoman morale · "+OttomanDirector.Morale+"% · assault effectiveness "+(OttomanDirector.Morale==0?"suspended":OttomanDirector.AssaultEffectiveness.ToString("0%"));
            case 5: return "Inspect an informed choice to see exact odds and known commitments or rewards.";
            case 6: return OttomanDirector.PlanReport+(SiegeEngineering.Active && (OttomanDirector.Plan==OttomanDirector.Operation.BalkanAssault || OttomanDirector.Plan==OttomanDirector.Operation.IrregularAssault || OttomanDirector.Plan==OttomanDirector.Operation.JanissaryAssault)?" · Expected formation: "+SiegeEngineering.Intent:"");
            case 7: return CouncilActions.Int("iTurkSpies")+" infiltrators. "+OttomanDirector.BeliefReport;
            case 8: return OttomanDirector.StrategyReport+"\n\nSultan’s fury · "+VariableSingleton.GetPercentFloat("fSultanRage");
            case 9: return MehmedAssassination.Status;
            default: return VariableSingleton.GetFloatVariable("fMoat")>0?"Preparations at the moat":VariableSingleton.Instance.EnduringWall.GetHealth()>.5f?"Artillery and probing attacks":"Assaults increasingly likely";
        }
    }
    public static bool FinishOperation(int mission, float risk)
    {
        VariableSingleton.SetInt("iCampAlert",ClampAlert(Alert+AlertGain[mission]));
        bool lost=Random.value*100f<risk && CouncilActions.Int("iSpies")>0;
        if(lost) VariableSingleton.ChangeInt("iSpies",-1);
        return lost;
    }
    // Screening stops an applicant before infiltration; it must not remove an unrelated live spy.
    public static void RecordRecruitScreening(){
        if(DailyLifeEvents.I("iTurkScreeningIntercepted")!=0)return;
        VariableSingleton.SetInt("iTurkScreeningIntercepted",1);
        DecisionJournal.Record("our_turks_interception","Recruit screening","Our agents detained a suspected Ottoman operative among the recruits before he established himself inside the City.",true);
    }
    public static void AdvanceTurn()
    {
        if(Alert>0) VariableSingleton.SetInt("iCampAlert",ClampAlert(Alert-Random.Range(1,11)));
    }
}
