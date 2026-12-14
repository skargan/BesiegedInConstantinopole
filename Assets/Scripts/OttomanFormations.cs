using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Catalogue order is for presentation. Save keys and camp affiliations are stable.
public static class OttomanFormations
{
    public sealed class Formation
    {
        public readonly string Key,Name,Affiliation,Tip;
        public readonly int Group,Start,Pool;
        public readonly float Pressure,Contact,Missile,Ranged,Flight;
        public Formation(string key,string name,int group,int pool,int start,float pressure,float contact,float missile,float ranged,float flight,string affiliation,string tip){
            Key="iOttUnit"+key;Name=name;Group=group;Pool=pool;Start=start;Pressure=pressure;Contact=contact;Missile=missile;Ranged=ranged;Flight=flight;Affiliation=affiliation;Tip=tip;
        }
    }
    public static readonly string[] Groups={"General infantry","Janissaries","Cavalry","Siege workforce"};
    public static readonly string[] Pools={"iBalkans","iBazouks","iJanissaries","iOttLightCavalry"};
    public static readonly Formation[] All={
        new Formation("Irregular","",-1,-1,0,0,0,1,0,0,"",""),
        new Formation("Volunteer","Gönüllü irregulars",0,1,27600,.75f,.10f,1.10f,0,1.4f,"Volunteer bands","Volunteers bring bows and blades in pursuit of advancement and a share of the spoils. Their bands reinforce the opening attacks."),
        new Formation("Azab","Azab infantry",0,0,27600,.90f,.12f,1,0,1,"Provincial levies","Seasonal levies bring bows, swords and shields to the Sultan’s host. They supply the main body of foot for sustained assaults."),
        new Formation("Storm","Assault Janissaries",1,2,1800,1.60f,.30f,.75f,0,.4f,"Janissary corps","Household infantry in the Sultan’s pay, armed for close fighting. Storm troops represent a battlefield assignment within the corps."),
        new Formation("Bow","Ranged Janissaries",1,2,1000,1.10f,.15f,.90f,.06f,.4f,"Janissary corps","Professional household bowmen cover the approach and join the fighting at the wall. Their privileges and pay bind them to the corps."),
        new Formation("Gun","Gunpowder Janissaries",1,2,200,1.20f,.12f,.90f,.15f,.4f,"Janissary corps","This small gameplay detachment represents early handheld firearms among the Sultan’s professionals. Its fire threatens exposed defenders."),
        new Formation("HouseHorse","", -1,-1,0,0,0,1,0,0,"",""), // Reserved legacy index.
        new Formation("Timariot","Sipahi cavalry",2,3,28800,1.06f,.164f,.88f,0,.94f,"Mounted forces","One strength return covers the household horse, provincial sipahis and frontier akıncı."),
        new Formation("Akinci","", -1,-1,0,0,0,1,0,0,"",""), // Reserved legacy index.
        new Formation("Serb","Christian Balkan subjects",0,0,1500,1f,.135f,1,0,.98f,"Serbian contingent","The Despot’s men have come on horseback to fulfil his obligations to Mehmed. At the walls they dismount. A priest walks among them, blessing each man in turn."),
        new Formation("Engineer","Ottoman engineers",3,-1,500,0,0,1,0,.8f,"Siege workforce","Carpenters and construction crews serve the siege train. Their tools and skilled labour determine how quickly the works advance."),
        new Formation("Miner","", -1,-1,0,0,0,1,0,0,"",""), // Reserved legacy index.
    };
    // A combat loss advances the existing infantry achievement. Desertion and discipline do not.
    public static void CombatLoss(int index,int requested){
        var formation=All[index];
        int lost=Math.Min(Count(index),requested);
        if(lost<=0)return;
        VariableSingleton.ChangeInt(formation.Key,-lost);

    }
    public static int Janissaries=>Count(3)+Count(4)+Count(5);
    public static int LineInfantry=>Count(2)+Count(9);
    public static int Foot=>Count(1)+LineInfantry+Janissaries;
    public static void LoseJanissaries(int n){
        var numbers=new[]{Count(3),Count(4),Count(5)};
        var loss=Allocate(n,numbers,numbers.Select(x=>(double)x).ToArray());
        for(int i=0;i<3;i++)CombatLoss(i+3,loss[i]);
    }
    public static void Recall(int n){
        VariableSingleton.SetInt(All[9].Key,Math.Max(0,Count(9)-Math.Max(0,n)));
    }
    public static int Count(int i)=>DailyLifeEvents.I(All[i].Key);
    public static int[] Counts()=>All.Select(f=>DailyLifeEvents.I(f.Key)).ToArray();
    public static int GroupCount(int group)=>All.Where(f=>f.Group==group).Sum(f=>DailyLifeEvents.I(f.Key));
    public static int Total=>Counts().Sum();
    // Thirty equal shares make up the provincial call-up. A convoy owns one
    // consecutive slice, so splitting deliveries cannot change the final roster.
    static readonly int[] ReserveShares={0,10,10,0,0,0,0,10,0,0,0,0};
    public const int ProvincialMuster=30000;
    public static bool StagedMuster=>DailyLifeEvents.I("iOttStagedMuster")==1;
    static int MusterCountThrough(int end,int i,int preceding){
        return end/30*ReserveShares[i]+Mathf.Clamp(end%30-preceding,0,ReserveShares[i]);
    }
    public static void DeliverMuster(int offset,int delivered){
        int preceding=0;
        for(int i=0;i<All.Length;i++){
            int n=MusterCountThrough(offset+delivered,i,preceding)-MusterCountThrough(offset,i,preceding);
            if(n>0)VariableSingleton.ChangeInt(All[i].Key,n);
            preceding+=ReserveShares[i];
        }
    }
    public static int Captives=>DailyLifeEvents.I("iOttCaptives");
    public static int Raids=>DailyLifeEvents.I("iOttRaids");
    public static bool CanRaid=>Raids<3&&VariableSingleton.CompletedSiegeDays>=10+Raids*21
        &&VariableSingleton.CompletedSiegeDays-DailyLifeEvents.I("iOttRaidDay")>=10;
    public static string Raid(){
        if(!CanRaid)return "No raiding party left the camp.";
        int n=UnityEngine.Random.Range(1000,3001);
        VariableSingleton.SetInt("iOttCaptives",Captives+n);
        VariableSingleton.SetInt("iOttRaids",Raids+1);
        VariableSingleton.SetInt("iOttRaidDay",VariableSingleton.CompletedSiegeDays);
        return "Ottoman riders return from the villages with "+(EspionageSystem.HasDetailedIntelligence?n.ToString("N0")+" ":"")+"Greek captives."+(Raids==3?" The remaining villagers have fled.":"");
    }
    [Yarn.Unity.YarnCommand("LoseCaptives")]
    public static void LoseCaptives(int n)=>VariableSingleton.SetInt("iOttCaptives",Math.Max(0,Captives-Math.Max(0,n)));
    [Yarn.Unity.YarnCommand("FreeCaptives")]
    public static void FreeCaptives(int low,int high){
        int n=Math.Min(Captives,UnityEngine.Random.Range(low,high+1));
        LoseCaptives(n);PopulationAccounting.Add(n);
    }
    public static float Labour=>Mathf.Min(5000,Captives)/50000f;
    public static float Productivity=>Mathf.Min(1.25f,.5f+Count(10)/1000f)*(1+Labour);
    public static int Work(int n)=>Mathf.RoundToInt(n*Productivity);
    // Largest remainders with saturation. Positive weights identify eligible formations.
    public static int[] Allocate(int wanted,int[] limits,double[] weights){
        int n=limits.Length;var result=new int[n];var fractions=new double[n];
        int left=Math.Max(0,wanted);
        while(left>0){
            double sum=0;for(int i=0;i<n;i++)if(result[i]<limits[i])sum+=weights[i];
            if(sum<=0)break;
            int budget=left;
            for(int i=0;i<n;i++){
                fractions[i]=-1;if(result[i]>=limits[i]||weights[i]<=0)continue;
                double exact=budget*weights[i]/sum;int add=(int)Math.Min(limits[i]-result[i],Math.Floor(exact));
                result[i]+=add;left-=add;if(result[i]<limits[i])fractions[i]=exact-Math.Floor(exact);
            }
            foreach(int i in Enumerable.Range(0,n).OrderByDescending(i=>fractions[i])){
                if(left==0||fractions[i]<0)break;result[i]++;left--;
            }
        }
        return result;
    }
    public static readonly double[][] DoctrineWeights={
        new double[]{0,4,12,0,0,0,0,0,0,.65,0,0},
        new double[]{0,3,3,8,2,1,0,0,0,.2,0,0},
        new double[]{0,4,10,0,3,1,0,0,0,.55,0,0},
        new double[]{0,8,0,0,0,0,0,0,0,0,0,0},
        new double[]{0,6,12,3,2,1,0,7.2,0,.65,0,0}
    };
    public static int Available(SiegeEngineering.Doctrine doctrine)=>All.Select((f,i)=>DoctrineWeights[(int)doctrine][i]>0?Count(i):0).Sum();
    // One provincial delivery is apportioned once; most recruits belong to the levies.
    public static readonly double[] ReplacementWeights={0,38,38,1.8,1,.2,0,21,0,0,0,0};
    public static void Reinforce(int men){
        int[] split=Allocate(men,All.Select(f=>men).ToArray(),ReplacementWeights);
        for(int i=0;i<split.Length;i++)if(split[i]>0)VariableSingleton.ChangeInt(All[i].Key,split[i]);
    }
    [Yarn.Unity.YarnCommand("OttomanDiversion")]
    public static void Divert(int men){
        int[] counts=Counts();
        int[] split=Allocate(men,counts,All.Select((f,i)=>f.Pool==1 || f.Pool==0 || i==7 || i==8?(double)counts[i]:0).ToArray());
        for(int i=0;i<split.Length;i++)if(split[i]>0)VariableSingleton.SetInt(All[i].Key,counts[i]-split[i]);
    }
    public static void Initialize(Dictionary<string,int> data,bool migrate){
        if(!migrate){
            for(int i=0;i<All.Length;i++)data[All[i].Key]=All[i].Start-1000*ReserveShares[i];
            data["iOttStagedMuster"]=1;
        }
        else if(!data.ContainsKey(All[0].Key)){
            var legacy=Pools.Select(k=>data.TryGetValue(k,out int n)?Math.Max(0,n):0).ToArray();
            foreach(var f in All)data[f.Key]=0;
            // Allocate specialists from existing manpower, never mint them on load.
            for(int pool=0;pool<Pools.Length;pool++){
                var weights=All.Select(f=>(double)(f.Pool==pool || pool==0 && f.Pool<0?f.Start:0)).ToArray();
                var split=Allocate(legacy[pool],All.Select(f=>legacy[pool]).ToArray(),weights);
                for(int i=0;i<All.Length;i++)data[All[i].Key]+=split[i];
            }
        }
        // Preserve surviving manpower once when an older formation save is opened.
        if (data.TryGetValue("iOttUnitVoynuk", out int retired))
        {
            if (migrate) data["iOttUnitAzab"] += Math.Max(0, retired);
            data.Remove("iOttUnitVoynuk");
        }
        // Preserve the saved array layout while retiring three individual counters.
        foreach(int slot in new[]{0,6,8,11}){
            string oldKey=All[slot].Key;
            if(data.TryGetValue(oldKey,out int oldCount)){
                data[All[slot==11?2:slot==0?1:7].Key]+=Math.Max(0,oldCount);
                data[oldKey]=0;
            }
        }
        // An interim save counted allied service inside the single mounted total.
        if(migrate && data.TryGetValue("iSerbianService",out int service) && data[All[9].Key]==0){
            int returning=Math.Min(Math.Max(0,service),data[All[7].Key]);
            data[All[7].Key]-=returning;
            data[All[9].Key]=returning;
        }
        data.Remove("iSerbianService");
        if(!migrate||!data.ContainsKey("iOttCaptives"))data["iOttCaptives"]=5000;
        foreach(string key in Pools)data.Remove(key);
        data["iOttLightCavalryReady"]=1;
    }
    public static int PoolTotal(Dictionary<string,int> data,int pool){
        int sum=0;foreach(var f in All)if(f.Pool==pool)sum+=data[f.Key];return sum;
    }
    public static void SetPool(Dictionary<string,int> data,int pool,int value){
        int delta=Math.Max(0,value)-PoolTotal(data,pool);
        var limits=All.Select(f=>delta<0?data[f.Key]:delta).ToArray();
        var weights=All.Select(f=>f.Pool!=pool?0d:delta<0?data[f.Key]:f.Start).ToArray();
        var split=Allocate(Math.Abs(delta),limits,weights);
        for(int i=0;i<All.Length;i++)data[All[i].Key]+=Math.Sign(delta)*split[i];
    }
}
