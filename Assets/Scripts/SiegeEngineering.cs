using System;
using UnityEngine;

// The trial is selected for a campaign once. Its equipment travels with the save.
public static class SiegeEngineering
{
    [Serializable] public sealed class Parameters
    {
        public int dailyLadders=10, dedicatedMin=30, dedicatedMax=50, menPerLadder=100, ladderLimit=300, rampPlaces=2000, towerPlaces=1000;
        public int maxScreens=50, screensPerGun=3, shieldMin=10,shieldMax=20,deliveryMin=30,deliveryMax=90;
        public float balkanWeight=.75f, irregularWeight=1, eliteWeight=1.25f, regularsPerHundred=8000, approachShare=.70f;
    }
    public static readonly Parameters Rules=new Parameters();
    static readonly string[] Args=Environment.GetCommandLineArgs();
    public static bool Active=>DailyLifeEvents.I("iEngineeringVersion")==1;
    public const int TowerWorkDays=3;
    public static int TowerWork=>Mathf.Clamp(DailyLifeEvents.I("iOttTowerWork"),0,TowerWorkDays-1);
    public static int TowerPercent=>VariableSingleton.GetBoolVariable("bSiegeTower")?100:Mathf.RoundToInt(100f*TowerWork/TowerWorkDays);
    public static string TowerStatus=>VariableSingleton.GetBoolVariable("bSiegeTower")?"Ready":TowerWork>0?$"{TowerPercent}% built":"Not built";
    public static int Ladders=>DailyLifeEvents.I("iSiegeLadders");
    public static int Screens=>DailyLifeEvents.I("iOttArrowScreens");
    public static int RampPlaces=>Mathf.RoundToInt(Mathf.Clamp01(VariableSingleton.GetFloatVariable("fSiegeRamp"))*Rules.rampPlaces);
    public static int Cap=>DailyLifeEvents.I("iLadderLimit",Rules.ladderLimit);
    public static int FixedPlaces=>RampPlaces+(VariableSingleton.GetBoolVariable("bSiegeTower")?Rules.towerPlaces:0);
    public static int Capacity=>FixedPlaces+Mathf.Min(Cap,Ladders)*Rules.menPerLadder;
    public static void Tick()
    {
        int day=VariableSingleton.CompletedSiegeDays;
        if(!Active){
            if(Array.IndexOf(Args,"-legacy-assault-model")>=0)return;
            int index=Array.IndexOf(Args,"-ladder-cap");
            int cap=index>=0 && index+1<Args.Length && int.TryParse(Args[index+1],out int value)?Mathf.Clamp(value,1,Rules.ladderLimit):Rules.ladderLimit;
            VariableSingleton.SetInt("iEngineeringVersion",1);
            VariableSingleton.SetInt("iLadderLimit",cap);
            // Old campaigns receive at most one day's kit on conversion. No retrospective stockpile.
            VariableSingleton.SetInt("iEngineeringDay",Mathf.Max(0,day-1));
            if(Screens==1)VariableSingleton.SetInt("iOttArrowScreens",25);
        }
        int elapsed=day-DailyLifeEvents.I("iEngineeringDay");
        if(elapsed<=0)return;
        VariableSingleton.SetInt("iSiegeLadders",Ladders+OttomanFormations.Work(Rules.dailyLadders)*elapsed);
        VariableSingleton.SetInt("iEngineeringDay",day);
    }
    public static int RequiredLadders(int men)=>Mathf.CeilToInt(Mathf.Max(0,men-FixedPlaces)/(float)Rules.menPerLadder);
    public static float Pressure(int irregular,int balkan,int elite)=>100*(Rules.irregularWeight*irregular+Rules.balkanWeight*balkan+Rules.eliteWeight*elite)/Rules.regularsPerHundred;
    public enum Doctrine { Attrition, Breakthrough, BroadFront, Probe, General }
    public static int Army=>DailyLifeEvents.I("iBalkans")+DailyLifeEvents.I("iBazouks")+DailyLifeEvents.I("iJanissaries");
    public static string IntentName=>Intent==Doctrine.BroadFront?"Supported":Intent.ToString();
    public static Doctrine Intent{
        get{
            var plan=Preferred;
            if(OttomanFormations.Available(plan)>0)return plan;
            return Doctrine.General;
        }
    }
    static Doctrine Preferred
    {
        get{
            bool aidNear=false;
            for(int i=0;i<CouncilActions.Allies.Length && !aidNear;i++)aidNear=DailyLifeEvents.I("iAidState"+i)==1 && DailyLifeEvents.I("iAidDays"+i)<=3;
            if(aidNear || SharedProvisions.CampDays<=5 || (DailyLifeEvents.I("iOttEstimateWall")<35 && Capacity>=20000))return Doctrine.General;
            if(DailyLifeEvents.I("iOttEstimateWall")<50 && DailyLifeEvents.I("iJanissaries")>0)return Doctrine.Breakthrough;
            if(OttomanDirector.CurrentStrategy==OttomanDirector.Strategy.MethodicalAssault)return Doctrine.Attrition;
            if(Capacity<6000 || OttomanDirector.Personality==OttomanDirector.Temperament.Cautious)return Doctrine.Probe;
            return Doctrine.BroadFront;
        }
    }
    public static int DesiredSize(Doctrine doctrine)
    {
        int estimate=Mathf.Max(1500,DailyLifeEvents.I("iOttEstimateLand"));
        int target=doctrine==Doctrine.General?Capacity:doctrine==Doctrine.Probe?estimate/2:estimate*(doctrine==Doctrine.Attrition?4:3);
        return Mathf.Min(Mathf.Max(500,target),Mathf.Min(Capacity,OttomanFormations.Available(doctrine)));
    }
    public static int LadderWeight()
    {
        if(Army<=Capacity || Capacity>=24000 || Intent==Doctrine.General && Capacity>=1000)return 0;
        if(Capacity<2000)return 65;
        if(DailyLifeEvents.I("iOttLastAssaultCommitted")>0 && DailyLifeEvents.I("iOttLastAssaultDead")>.6f*DailyLifeEvents.I("iOttLastAssaultCommitted"))return 38;
        return OttomanDirector.BuildingUp || OttomanDirector.Personality==OttomanDirector.Temperament.Cautious?28:10;
    }
    public static void Settle(PhasedAssault b)
    {
        if(!b.Engineering)return;
        int lost=b.Held?b.LaddersUsed-b.LaddersRecovered:b.BrokenLadders;
        VariableSingleton.SetInt("iSiegeLadders",Mathf.Max(0,Ladders-lost));
        VariableSingleton.SetInt("iOttArrowScreens",Mathf.Max(0,Screens-b.ScreensIssued+b.ScreensRecovered));
    }
}
