using System;
using UnityEngine;

public static class FinalStand
{
    const string Prefix = "iFinalStand";
    static readonly string[] Enemy = {"iBazouks","iBalkans","iOttLightCavalry","iJanissaries"};
    static readonly string[] Titles = {"", "Through the Breach", "The Varangians’ Stand", "The Imperial Counterattack",
        "The Resistance Is Crushed", "The City Lives. The Emperor Has Fallen.", "The Emperor Holds Constantinople"};
    static readonly string[] Art = {"","breach","reserve","standard","fallen","mourning","endures"};
    static readonly string[] Scenes = {"",
        "Dust rolls across the square. The first men through the breach are already among the defenders.",
        "Fresh Ottoman ranks close around the defenders. The imperial reserve can still turn the fight.",
        "Byzantine and Italian shields gather in the streets. The Sultan has committed every soldier he has left. Stop 70% of this wave to break the siege.",
        "The last defenders lose sight of one another in the smoke. By dusk the imperial standard has come down. Constantinople has fallen.",
        "The Ottoman host leaves the field. When the bells begin to ring, the men who carried the Emperor from the square lay his crown beside him.",
        "The Ottoman host breaks. The Emperor stands beneath the battered standard while, one by one, the bells of Constantinople answer each other."};
    static int Read(string key) => DailyLifeEvents.I(Prefix+key);
    static void Write(string key,int value) => VariableSingleton.SetInt(Prefix+key,value);
    public static int Stage => Read("Stage");
    public static bool Active => Stage>=1 && Stage<=3;
    public static bool Won => Stage==5 || Stage==6;
    public static string Title => Titles[Stage];
    public static string Artwork => "stand-"+Art[Stage];
    static int Count(string key) => Math.Max(0,DailyLifeEvents.I(key));
    static int Ready(int u) => Count(MedicalRecovery.Units[u]);
    static int Wounded(int u) => MedicalRecovery.CountFor(MedicalRecovery.Units[u]);
    static int WaveCount(int unit)
    {
        int survivors=Count(Enemy[unit]);
        return Active ? (int)Math.Ceiling(survivors/(double)(4-Stage)) : 0;
    }
    static int Incoming {get {int n=0;for(int u=0;u<4;u++)n+=WaveCount(u);return n;}}
    static int Evacuees => Math.Min(500,Math.Max(0,Count("iPopulation")-RecruitmentLogistics.Serving-Ready(3)-MedicalRecovery.Total-RecruitmentLogistics.Queued-RagusaDiplomacy.PeopleAbroad));
    public static void Reset()
    {
        foreach(string key in new[]{"Stage","Seed","Lost","EnemyLost","Escaped","EmperorDead","SultanDead","Routed","LastWave","LastOwn","LastEnemy"}) Write(key,0);
    }
    public static void Begin()
    {
        if(Stage!=0)return;
        SallyOut.EnsureLightCavalry();
        Write("Seed",UnityEngine.Random.Range(1,int.MaxValue));
        Write("EmperorDead",VariableSingleton.GetFloatVariable("fHealth")<=0?1:0);
        Write("Stage",1);
        if(Incoming==0) Finish(true);
    }
    static void Finish(bool won) => Write("Stage",won?(Read("EmperorDead")==1?5:6):4);
    public static string Description {
        get {
            string report=Scenes[Stage];
            if(Active){
                int ready=0,wounded=0;
                for(int u=0;u<4;u++){ready+=Ready(u);wounded+=Wounded(u);}
                report+="\n\n"+Incoming.ToString("N0")+" attackers this wave. "+ready.ToString("N0")+" defenders fit for duty, "+wounded.ToString("N0")+" wounded fighting at half strength.";
            }
            if(Read("LastWave")>0)report+="\n\nWave "+Read("LastWave")+": "+Read("LastEnemy").ToString("N0")+" Ottoman losses, "+Read("LastOwn").ToString("N0")+" defenders lost.";
            if(!Active) report+="\nBattle losses: "+Read("EnemyLost").ToString("N0")+" Ottoman and "+Read("Lost").ToString("N0")+" imperial troops.";
            if(Read("SultanDead")>0)report+=" The Sultan fell in the fighting.";
            if(Read("Routed")>0)report+=" "+Read("Routed").ToString("N0")+" surviving Ottomans fled.";
            if(Read("Escaped")>0)report+=" "+Read("Escaped")+" civilians reached safety.";
            return report;
        }
    }
    public static string Order(int choice)
    {
        if(choice==0)return Stage==1?"Hold the square · save ammunition":Stage==2?"Hold the square · keep the guard in reserve":"Hold the square · stay behind the line";
        if(Stage==1 && choice==1 && Count("iCannons")>0 && Count("iAmmunition")>=3)return "Fire the guns · spend 3 ammunition";
        if(Stage==2 && choice==1 && Ready(3)>0)return "Commit the Varangians · heavier guard losses";
        if(Stage==2 && choice==2 && Evacuees>0)return "Cover the evacuation of "+Evacuees+" civilians · reduced fighting strength";
        if(Stage==3 && choice==1 && Read("EmperorDead")==0)return "Lead in person · stronger attack, 1 in 4 risk of death";
        if(Stage<3 && choice==3 && Ready(2)+Ready(3)>0)return "Contest the Sultan’s standard · 1 in 12 chance to kill Mehmed, heavier losses";
        return null;
    }
    public static bool Resolve(int wave,int choice)
    {
        if(!Active||Stage!=wave||choice<0||choice>3||Order(choice)==null)return false;
        var random=new System.Random(unchecked(Read("Seed")+wave*7919));
        int incoming=Incoming, ownLost=0, enemyLost=0;
        double power=0;
        for(int u=0;u<4;u++){
            double quality=u==3?2.4:1+TroopTraining.Lethality(u);
            power+=(Ready(u)+Wounded(u)*.5)*quality;
        }
        power*= (.85+.3*VariableSingleton.GetFloatVariable("fTroopRep"))*(1+CourtRoster.Bonus(0,.05f,.15f));
        if(wave==1 && choice==1){VariableSingleton.ChangeInt("iAmmunition",-3);power+=Math.Min(incoming,Count("iCannons")*150);}
        if(wave==2 && choice==1)power+=Ready(3)*2;
        if(wave==2 && choice==2){int n=Evacuees;PopulationAccounting.Add(-n);Write("Escaped",n);power*=.8;}
        if(wave==3 && choice==1){
            power*=1.35;
            if(random.Next(4)==0){Write("EmperorDead",1);VariableSingleton.ChangePercentFloat("fHealth",-1f);}
        }
        bool sultan=choice==3 && random.Next(12)==0;
        if(sultan)Write("SultanDead",1);
        double effective=power*(.9+.2*random.NextDouble());
        int stopped=Math.Min(incoming,(int)Math.Min(int.MaxValue,Math.Floor(effective+(power>0&&TechnologySystem.Has("GreekFire")?incoming*.05:0))));
        bool rout=sultan||(wave==3 && stopped>=Math.Ceiling(incoming*.7));
        bool held=rout||stopped==incoming;
        double losses=held?Math.Min(.85,(incoming/(power+1))*.27*(choice==3?1.6:1)):1;
        for(int u=0;u<4;u++){
            int left=WaveCount(u);
            int killed=Math.Min(stopped-enemyLost,left);
            VariableSingleton.ChangeInt(Enemy[u],-killed);enemyLost+=killed;
            double fraction=Math.Min(1,losses*(wave==2&&choice==1&&u==3?1.5:1));
            int regular=Math.Min(Ready(u),(int)Math.Round(Ready(u)*fraction));
            int patients=(int)Math.Round(Wounded(u)*fraction);
            if(regular>0)VariableSingleton.ChangeInt(MedicalRecovery.Units[u],-regular);
            MedicalRecovery.RemoveFinalBattleLosses(u,patients);
            ownLost+=regular+patients;
        }
        Write("Lost",Read("Lost")+ownLost);Write("EnemyLost",Read("EnemyLost")+enemyLost);
        Write("LastWave",wave);Write("LastEnemy",enemyLost);Write("LastOwn",ownLost);
        if(rout){int routed=0;foreach(string key in Enemy)routed+=Count(key);Write("Routed",routed);}
        if(!held || rout || wave==3)Finish(held);
        else {Write("Stage",wave+1);if(Incoming==0)Finish(true);}
        return true;
    }
}
