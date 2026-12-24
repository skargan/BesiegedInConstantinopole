using System;
using System.Linq;
using UnityEngine;

// A pending assault owns all casualties until its single CommitPhased checkpoint.
public sealed class CoastalLanding
{
    readonly System.Random dice;
    readonly PhasedAssault battle;
    readonly int[] roster;
    readonly int[] defenders;
    public readonly DefencePosture.Coast Coast;
    public int Men=>roster.Sum();
    public int Ashore {get;private set;}
    public int Ammo, Sunk, Damaged, Pressure;
    public int FootLost=>Coast.Foot-defenders[0];
    public int BowsLost=>Coast.Bows-defenders[1];
    public int MountedLost {get;private set;}
    public int GuardLost {get;private set;}
    public int Lost=>lost;
    public int Extra=>FootLost+BowsLost+(battle.InitialCavalry==0?MountedLost:0);
    public int Available=>DailyLifeEvents.I("iAmmunition")-battle.Ammo;
    public int Guns=>Mathf.Clamp(Available,0,Coast.Guns);
    public bool Local=>defenders[0]+defenders[1]>0;
    public bool CanFight=>defenders.Sum()>0;
    public bool CanFire(bool guns,bool greek)=>(!guns||Guns>0)&&(!greek||Local&&TechnologySystem.Has("GreekFire")&&Available>=5+(guns?Guns:0));
    public string Forces=>$"{defenders[0]} infantry and {defenders[1]} archers";
    public string Reinforcements=>$"{defenders[2]} cavalry and {defenders[3]} Varangians";
    public string Log="",Last="",Reckoning="";
    public static bool CanFallBack=>!WallRepairRules.InnerWallsSalvaged&&VariableSingleton.Instance.EnduringWall.GetCodeName()!="InnerWall";
    static double[] Weights(int[] counts)=>counts.Select(v=>(double)v).ToArray();
    public static int[] Embark(int wanted,int[] spare){
        var cap=new int[spare.Length];
        foreach(int i in new[]{1,2,3,4,5,9})cap[i]=Math.Max(0,spare[i]);
        var weights=new double[cap.Length];
        weights[1]=weights[2]=35;
        int guard=cap[3]+cap[4]+cap[5];
        for(int i=3;i<=5;i++)weights[i]=30d*cap[i]/Math.Max(1,guard);
        if(guard==0)weights[3]=30; // Keep the vacant quota for proportional redistribution.
        var primary=OttomanFormations.Allocate(wanted,Enumerable.Repeat(wanted,cap.Length).ToArray(),weights);
        for(int i=0;i<cap.Length;i++){primary[i]=Math.Min(primary[i],cap[i]);cap[i]-=primary[i];}
        var fill=OttomanFormations.Allocate(wanted-primary.Sum(),cap,Weights(cap));
        return primary.Zip(fill,(a,b)=>a+b).ToArray();
    }
    public static CoastalLanding TryPlan(PhasedAssault b){
        if(b.Practice||!VariableSingleton.HasSiegeStarted()||Horn.Day<DailyLifeEvents.I("iPortLanding")||OttomanDirector.Morale<=0)return null;
        var north=DefencePosture.Watch(true);var south=DefencePosture.Watch(false);
        if(north.Ships+south.Ships==0)return null;
        var rng=new System.Random(b.Seed^0x172905);
        int chance=25+(NavalState.Uncontested?-15:NavalState.Dominance==NavalState.Control.Ottoman?15:0)+(Horn.Theirs>0?20:0)
            +(DailyLifeEvents.I("iOttConfidence")>=60&&Math.Max(north.Risk,south.Risk)>=30?20:0)-DailyLifeEvents.I("iPortCostly")*20;
        if(rng.Next(100)>=Mathf.Clamp(chance,0,85))return null;
        int n=north.Capacity*north.Risk,s=south.Capacity*south.Risk;
        var coast=rng.NextDouble()*(n+(double)s)<n?north:south;
        var spare=OttomanFormations.Counts();
        if(b.Expanded){for(int i=0;i<spare.Length;i++)spare[i]-=b.StillCommitted(i);}
        else {
            spare[1]-=b.Mixed?b.RoleStrength(0):b.Type==1?b.Attackers:0;
            spare[2]-=b.Mixed?b.RoleStrength(1):b.Type==0?b.Attackers:0;
            int reserve=b.Mixed?b.RoleStrength(2):b.Type==2?b.Attackers:0;
            var caps=new[]{spare[3],spare[4],spare[5]};
            var reserved=OttomanFormations.Allocate(reserve,caps,Weights(caps));
            for(int i=0;i<3;i++)spare[i+3]-=reserved[i];
        }
        var men=Embark(coast.Capacity,spare);
        return men.Sum()==0?null:new CoastalLanding(b,coast,rng,men);
    }
    CoastalLanding(PhasedAssault b,DefencePosture.Coast c,System.Random rng,int[] men){
        dice=rng;battle=b;Coast=c;roster=men;
        defenders=new[]{c.Foot,c.Bows,DailyLifeEvents.I("iCavalry"),b.Guards};
    }
    void Note(string line){Last=line;Log+=line+"\n";}
    int Hits(int n,int pct){int hits=0;for(int i=0;i<n;i++)if(dice.Next(100)<pct)hits++;return hits;}
    public void Fire(bool guns,bool greek){
        if(!CanFire(guns,greek))throw new InvalidOperationException("Unavailable coastal order");
        int count=guns?Guns:0;
        Ammo=count+(greek?5:0);
        int bows=Hits(Coast.Ships,Coast.Hit),shot=Hits(count,50),flame=greek?Hits(5,75):0;
        int volley=Math.Min(Men,Mathf.RoundToInt(Coast.Bows*TroopTraining.Lethality(1)));
        int alive=Men-volley,atSea=0;
        for(int i=0;i<bows+shot+flame&&Sunk<Coast.Ships;i++){
            if(Damaged>0&&(Sunk+Damaged==Coast.Ships||dice.Next(100)<65)){
                Damaged--;Sunk++;
                atSea+=Mathf.RoundToInt(alive/(float)Coast.Ships*dice.Next(30,81)/100f);
            }else Damaged++;
        }
        atSea=Math.Min(alive,atSea);
        Ashore=Sunk<Coast.Ships&&dice.Next(100)<Coast.Risk?alive-atSea:0;
        lost=volley+atSea;
        Log=$"{Coast.Name} · {Men:N0} aboard. Hull hits · watch {bows}, guns {shot}, Greek Fire {flame}. Ammunition spent · {Ammo}.\n";
        Note($"Our archers struck down {volley}. We sank {Sunk} ships and damaged {Damaged}. {atSea} men drowned. {Ashore:N0} reached shore.");
    }
    int lost;
    bool stranded;
    void AddPressure(int amount){Pressure+=amount;battle.PressureRelief-=amount;}
    public void Wait(){AddPressure(5);Note("The enemy secured a foothold while the horsemen gathered. Breach pressure +5.");}
    public bool Fight(bool first,bool lead){
        lead=lead&&!first&&CanFight;
        int attackers=first?(Ashore+1)/2:Ashore;
        int[] line=(int[])defenders.Clone();
        if(first)line[2]=line[3]=0;
        float power=line[0]*TroopTraining.Lethality(0)+line[1]*TroopTraining.Lethality(1)*.5f+line[2]*TroopTraining.Lethality(2)+line[3]*battle.GuardPower;
        int kills=Math.Min(attackers,Mathf.RoundToInt(power*(lead?1.25f:1)*dice.Next(80,121)/100f));
        int blows=Mathf.RoundToInt(attackers*battle.EnemyEffectiveness*dice.Next(20,41)/100f);
        var casualties=OttomanFormations.Allocate(blows,line,Weights(line));
        for(int i=0;i<4;i++){defenders[i]-=casualties[i];line[i]-=casualties[i];}
        lost+=kills;Ashore-=kills;
        MountedLost+=casualties[2];GuardLost+=casualties[3];
        battle.Guards-=casualties[3];
        if(battle.InitialCavalry>0)battle.Cavalry-=casualties[2];
        int wounds=lead&&dice.Next(100)<30?Math.Min(battle.Health,dice.Next(15,111)):0;
        battle.Health-=wounds;
        bool won=Ashore==0||line.Sum()>0&&(first?kills*2>=attackers:line[0]+line[1]+2*line[2]+2*line[3]>=Ashore);
        int pressure=won?0:first?10:15;
        if(!won)AddPressure(pressure);
        stranded=!first&&!won&&Ashore>0;
        Note($"{(first?"Beachhead":"Waterfront")} · {kills} Ottoman casualties. We lost {casualties[0]} infantry, {casualties[1]} archers, {casualties[2]} cavalry and {casualties[3]} Guards."+(wounds>0?$" Vitality −{wounds}.":"")+(Ashore==0?" No attackers remain.":won?" The survivors fled to the boats.":$" Breach pressure +{pressure}."));
        return won||Ashore==0;
    }
    public void Settle(){
        if(stranded&&battle.Held&&battle.Health>0){
            int trapped=Sunk>=Coast.Ships?Ashore:Mathf.RoundToInt(Ashore*dice.Next(40,71)/100f);
            lost+=trapped;
            Reckoning=$"Cut off from the Sultan\n{trapped} raiders fell or surrendered. {Ashore-trapped} escaped.";
            Log+=Reckoning;
        }else if(stranded)Log+="The raiders joined the advancing army.";
        var dead=OttomanFormations.Allocate(lost,roster,Weights(roster));
        for(int i=0;i<dead.Length;i++)if(dead[i]>0)OttomanFormations.CombatLoss(i,dead[i]);
        Log+="\nLanding losses · "+string.Join(" · ",dead.Select((v,i)=>v>0?v+" "+OttomanFormations.All[i].Name:"").Where(s=>s.Length>0).DefaultIfEmpty("None"))+"\nPressure +"+Pressure;
        Horn.EnemyLosses(Sunk,Damaged,Coast.North);
        VariableSingleton.ChangeInt("iAmmunition",-Ammo);
        VariableSingleton.SetInt("iPortCostly",lost*2>=Men?1:0);
        VariableSingleton.SetInt("iPortLanding",Horn.Day+10);
        NavalState.Sync();
    }
}
