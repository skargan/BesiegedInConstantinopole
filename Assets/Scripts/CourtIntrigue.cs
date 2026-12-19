using System.Collections.Generic;
using System.Linq;
using Yarn.Unity;

public static class CourtIntrigue
{
    static int I(string key)=>DailyLifeEvents.I(key);
    static int Day=>TrainingPool.Day(VariableSingleton.GetDate());
    // Fictional campaign matches. This list makes no claim about historical marital status.
    static readonly int[] Candidates={0,1,3,5,6};
    public static bool HelenaIsLover=>I("iLadyRoute")==1;
    public const int VitalityPerDay=1;

    public static string MarriageStatus(int state,bool affair)
    {
        switch(state)
        {
            case 2:return "Engaged";
            case 3:return "Married";
            default:return affair?"Love affair":"Bachelor";
        }
    }

    public static IEnumerable<string> OptionalNodes()
    {
        if(!VariableSingleton.HasSiegeStarted())yield break;
        if(I("iLadySeen")==0)yield return "courtLady";
        if(I("iLadyFollowup")==0 && I("iLadyDue")>0 && Day>=I("iLadyDue"))
        {
            if(HelenaIsLover)yield return "courtLadyLetters";
            // Already arranged marriages in older saves retain their pending scene.
            if(I("iLadyRoute")==2)yield return "courtLadyMarriage";
        }
    }

    [YarnCommand("LadyBegin")]
    public static void Begin()=>VariableSingleton.SetInt("iLadySeen",1);
    [YarnFunction("LadyEligible")]
    public static bool Eligible(int id)=>System.Array.IndexOf(Candidates,id)>=0 && CourtRoster.InService(id);
    [YarnFunction("LadyCanMarry")]
    public static bool CanMarry()=>Candidates.Any(Eligible);
    [YarnFunction("LadyHasMatch")]
    public static bool HasMatch()=>CourtRoster.InService(I("iLadyMatch")-1);
    [YarnFunction("LadyMatchName")]
    public static string MatchName()
    {
        int id=I("iLadyMatch")-1;
        return id>=0 && id<CourtRoster.Names.Length?CourtRoster.Names[id]:"the courtier";
    }
    [YarnCommand("LadyRoute")]
    public static void Route(int route)
    {
        if(route==1 && !HelenaIsLover)
        {
            VariableSingleton.ChangePercentFloat("fNobleRep",-.05f);
            VariableSingleton.ChangePercentFloat("fPriestRep",-.10f);
        }
        VariableSingleton.SetInt("iLadyRoute",route);
        VariableSingleton.SetInt("iLadyDue",route==1?Day+5:0);
    }
    [YarnCommand("LadyMarry")]
    public static void Marry(int id)
    {
        if(!Eligible(id))return;
        VariableSingleton.SetInt("iLadyMatch",id+1);
        VariableSingleton.SetInt("iLoyalty"+id,100);
        Route(2);
        VariableSingleton.SetInt("iLadyFollowup",1);
    }
    [YarnCommand("LadyLoyalty")]
    public static void Loyalty(int delta)
    {
        if(HasMatch())PreparationCampaign.Loyalty(I("iLadyMatch")-1,delta);
    }
    public static void CompleteSiegeDay()
    {
        if(HelenaIsLover && VariableSingleton.GetFloatVariable("fHealth")>0)
            VariableSingleton.ChangePercentFloat("fHealth",VitalityPerDay/100f);
    }
    [YarnCommand("HelenaBall")]
    public static void Ball()
    {
        if(!HelenaIsLover || I("iMoney")<1500)return;
        VariableSingleton.ChangeInt("iMoney",-1500);
        for(int i=0;i<8;i++)
            if(CourtRoster.InService(i))PreparationCampaign.Loyalty(i,10);
        if(ChurchCourt.GennadiosAvailable)PreparationCampaign.Loyalty(ChurchCourt.Gennadios,10);
        if(DailyLifeEvents.I("iKjoldState",1)==1)
            VariableSingleton.SetInt("iLoyalty200",UnityEngine.Mathf.Min(100,DailyLifeEvents.I("iLoyalty200",50)+10));
        if(CharacterPreparations.InService)VariableSingleton.SetInt("iAdventurerLoyalty",UnityEngine.Mathf.Min(100,CharacterPreparations.Loyalty+10));
    }
    [YarnFunction("HelenaCanCatchSpy")]
    public static bool CanCatchSpy()=>HelenaIsLover && I("iSecrets")>=2 && I("iTurkSpies")>0;
    [YarnCommand("HelenaCatchSpy")]
    public static void CatchSpy()
    {
        if(!CanCatchSpy())return;
        VariableSingleton.ChangeInt("iSecrets",-2);
        VariableSingleton.ChangeInt("iTurkSpies",-1);
    }
}
