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
        "Enemy soldiers", "Ottoman artillery and fleet", "Enemy food stores", "Food consumption",
        "Sultan's fury", "Detailed Intelligence", "Morale and next operation", "Enemy spies and their assessment", "Ottoman strategy", "Assassinate Mehmed"
    };
    public const int DetailedIntelligenceAgents = 6;
    public static bool HasDetailedIntelligence => CouncilActions.Int("iSpies")>=DetailedIntelligenceAgents;
    internal static readonly string[] ArmyKeys={"iBalkans","iBazouks","iJanissaries","iOttLightCavalry"};
    internal static readonly string[] ArmyNames={"Christian Balkan contingents","Bashi-bazouks · irregulars","Janissaries","Ottoman light cavalry"};
    public static int AlertFloor => MehmedAssassination.HasFailed ? 50 : 0;
    public static int ClampAlert(int value) => Mathf.Clamp(value,AlertFloor,100);
    public static int Alert => ClampAlert(CouncilActions.Int("iCampAlert"));
    public static void EnforceAlertFloor() => VariableSingleton.SetInt("iCampAlert",Alert);
    public static float LossChance(int mission) => mission==3 ? 5f : 5f+Alert*.5f;
    public static string IntelligenceValue(int level)
    {
        if(CouncilActions.Int("iSpies")<level+1) return "Unknown";
        switch(level) {
            case 0: return ArmyKeys.Sum(key=>(long)CouncilActions.Int(key)).ToString("N0");
            case 1: return CouncilActions.Int("iTurkCannons")+" cannons · "+NavalState.EnemyShips+" vessels"+(DailyLifeEvents.I("iOttGrandCannon")>0?" · great bombard deployed":"");
            case 2: return SharedProvisions.CampStockReport;
            case 3: return SharedProvisions.CampConsumptionReport;
            case 4: return VariableSingleton.GetPercentFloat("fSultanRage");
            case 5: return "Inspect an informed choice to see exact odds and known commitments or rewards.";
            case 6: return "Ottoman morale · "+CouncilActions.Int("iMorale")+"\n\nNext Ottoman operation\n"+OttomanDirector.PlanReport;
            case 7: return CouncilActions.Int("iTurkSpies")+" infiltrators. "+OttomanDirector.BeliefReport;
            case 8: return OttomanDirector.StrategyReport;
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
