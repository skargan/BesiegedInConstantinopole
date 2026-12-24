using System;
using UnityEngine;
using Yarn.Unity;

public static class DefencePosture
{
    public static bool Dismounted=>DailyLifeEvents.I("iWallCavalry",1)==1;
    public static bool HornOpen=>!Horn.Chain||Horn.Theirs>0;
    public static int SeaInfantry=>Watch(false).Foot+Watch(true).Foot;
    public static int SeaArchers=>Watch(false).Bows+Watch(true).Bows;
    public static int LandInfantry=>CouncilActions.Int("iInfantry")-SeaInfantry;
    public static int LandArchers=>CouncilActions.Int("iArchers")-SeaArchers;
    public static int LandGuns=>CouncilActions.Int("iCannons")-Watch(false).Guns-Watch(true).Guns;
    public static int Strength=>SeaInfantry+SeaArchers;
    public static int RepairMaterials=>Mathf.CeilToInt(40*TechnologySystem.SeaRepairMultiplier);
    public static string Summary=>$"Land walls · {LandInfantry} infantry · {LandArchers} archers · {LandGuns} guns\nSea walls · {SeaInfantry} infantry · {SeaArchers} archers";
    public static string Key(bool north)=>north?"iPortNorth":"iPortSouth";
    public struct Coast
    {
        public int Ships,Step,Guns;
        public bool North;
        public int Bows=>(Ships*Step+1)/2;
        public int Foot=>Ships*Step;
        public int Risk=>Ships==0?0:risks[Step];
        public int Capacity=>Ships*(Step==10?5:100-10*Step);
        public int Hit=>hits[Step];
        public string Name=>North?"Golden Horn":"Marmara";
        public string Info=>Ships==0?"No enemy ships off this coast.":$"{Ships} Ottoman ships\nArchers   {Bows} / {5*Ships}    Infantry   {Foot} / {10*Ships}\nWatch   {Step*10}%    Guns   {Guns}\nLanding   {Risk}%   ·   Up to {Capacity:N0} men";
    }
    static readonly int[] risks={100,85,70,55,42,30,20,12,7,3,1},hits={0,1,2,4,5,6,7,8,10,11,12};
    public static Coast Fit(bool north,int ships,int step,int bows,int foot,int guns){
        var c=new Coast{North=north,Ships=ships,Step=ships>0?Mathf.Clamp(step,0,10):0,Guns=ships>0?Mathf.Clamp(guns,0,10):0};
        while(c.Step>0&&(c.Bows>bows||c.Foot>foot))c.Step--;
        return c;
    }
    public static Coast Watch(bool north){
        int n=Horn.Chain?Horn.Theirs:Horn.Enemy/2;
        int ships=VariableSingleton.HasSiegeStarted()?(north?n:Horn.Chain?Horn.Enemy:Horn.Enemy-n):0;
        var prior=north?Watch(false):default(Coast);
        return Fit(north,ships,DailyLifeEvents.I(Key(north),10),DailyLifeEvents.I("iArchers")-prior.Bows,DailyLifeEvents.I("iInfantry")-prior.Foot,
            Mathf.Min(DailyLifeEvents.I(Key(north)+"Guns"),DailyLifeEvents.I("iCannons")-prior.Guns));
    }
    public static void Initialise(){
        VariableSingleton.SetInt("iWallCavalry",1);
        Horn.Reset();
    }
    [YarnCommand("OttomanHornAccess")] public static void SetHornAccess(){Horn.Merge();}
    public static string Advance()=>Horn.Advance();
    public static void Show(ManagerUI manager,Action after)=>DefenceMap.Open(after);
}
