using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// One saved dispatch per court. Zero kind preserves shipments from older campaigns.
public static class Relief
{
    public const int Stores=1, Military=2;
    public sealed class Cargo
    {
        public readonly int[] Values;
        public int Ships=>Values[3];
        public Cargo(int foot=0,int bows=0,int horse=0,int ships=0,int gold=0,int food=0,int materials=0,int ammo=0,int secrets=0,int guns=0){
            Values=new[]{foot,bows,horse,ships,gold,food,materials,ammo,secrets,guns};
        }
        static readonly string[] Names={"infantry","archers","cavalry","warships","gold","provisions","materials","ammunition","secrets","cannons"};
        static readonly string[] Keys={"iInfantry","iArchers","iCavalry","iShips","iMoney","iProvisions","iMaterials","iAmmunition","iSecrets","iCannons"};
        public override string ToString(){
            var items=new List<string>();
            for(int j=0;j<Values.Length;j++)if(Values[j]>0)
                items.Add(Values[j].ToString("N0")+" "+(Values[j]==1&&(j==3||j==8||j==9)?Names[j].TrimEnd('s'):Names[j]));
            return string.Join(", ",items);
        }
        public void Deliver(){
            for(int j=0;j<Values.Length;j++)if(Values[j]>0)VariableSingleton.ChangeInt(Keys[j],Values[j]);
        }
    }
    static string Id(int i)=>CountryDiplomacy.Definitions[i].Id;
    static int Read(string key)=>DailyLifeEvents.I("iDiplomacyConvoy"+key);
    static void Set(string key,int value)=>VariableSingleton.SetInt("iDiplomacyConvoy"+key,value);
    public static int State(int i)=>DailyLifeEvents.I("iAidState"+i);
    public static int Kind(int i)=>Read("Kind"+i);
    public static bool Resident(int i)=>CountryDiplomacy.EnvoyState(i)==CountryDiplomacy.EnvoyAssignment.Resident;
    public static int Cost(int i)=>Resident(i)?250:1000;
    public static float Chance(int i)=>Mathf.Max(0,CountryDiplomacy.FinalChance(i)-(Resident(i)?0:30));
    public static bool BlackSea(int i){
        switch(Id(i)){
            case "poland_lithuania":case "wallachia":case "moldavia":case "crimea":case "theodoro":case "trebizond":case "georgia":return true;
            default:return false;
        }
    }
    public static bool Closed(int i)=>BlackSea(i)&&!VariableSingleton.GetBoolVariable("bStraitsOpen");
    public static Cargo Offer(int i,int kind){
        var a=CouncilActions.Allies[i];
        switch(Id(i)){
            case "hungary":case "serbia":case "bosnia":case "karaman":case "aq_qoyunlu":
            case "ragusa":case "ionian_tocco":case "gazaria":return null;
        }
        if(kind==Military){
            switch(Id(i)){
                case "venice":return new Cargo(500,500,0,10);
                case "france":return new Cargo(0,0,300,3);
                case "papacy":return new Cargo(0,300,0,2);
                case "mamluks":case "wallachia":case "moldavia":return null;
            }
            int troops=a.Infantry+a.Archers+a.Cavalry;
            return troops==0?null:new Cargo(a.Infantry,a.Archers,a.Cavalry,(troops+199)/200);
        }
        if(kind!=Stores)return null;
        switch(Id(i)){
            case "venice":return new Cargo(materials:300,ammo:100,food:500);
            case "naples":return new Cargo(gold:12500);
            case "papacy":return new Cargo(gold:8000,food:1500);
            case "france":return new Cargo(gold:7500,ammo:75);
            case "florence":return new Cargo(gold:3500,food:100,secrets:1);
            case "teutonic_order":case "albania":case "hospitallers":return null;
        }
        return a.Gold+a.Provisions>0?new Cargo(gold:a.Gold,food:a.Provisions):null;
    }
    public static int DefaultKind(int i)=>Offer(i,Military)!=null?Military:Stores;
    public static string Reason(int i,int kind){
        if(Offer(i,kind)==null)return "This court does not offer that expedition.";
        int state=State(i);
        if(state==1)return "Aid is already travelling.";
        if(state==2||state==4)return "This court has already sent its expedition.";
        if(state==3){
            if(!Resident(i))return "A resident envoy must prepare a new appeal.";
            if(!CountryDiplomacy.RenewalReady(i,false)){
                int left=CountryDiplomacy.RenewalDays(i,false);
                return "Your envoy is preparing a differently worded proposal. "+PlayerCount.Of(left>0?left:15,"resident day")+" remaining.";
            }
        }
        if(Id(i)=="hospitallers"&&MercenaryContracts.RhodianReserved)return "The Rhodian detachment is already contracted.";
        if(Closed(i))return "The Bosphorus must be open for a Black Sea expedition.";
        if(Chance(i)<=0)return Resident(i)?"Improve goodwill before making an appeal.":"The letter penalty leaves no chance of acceptance. Send an envoy.";
        if(DailyLifeEvents.I("iMoney")<Cost(i))return "Requires "+Cost(i).ToString("N0")+" gold.";
        return null;
    }
    public static string Terms(int i,int kind)=>(Resident(i)?"Resident envoy":"Letter · −30 points")+" · "+Cost(i).ToString("N0")+" gold · "+Chance(i).ToString("0.##")+"% acceptance\n"+Offer(i,kind)+"\n"+AidRouting.Route(i)+" · "+CouncilActions.Allies[i].Days+" days. One expedition per court. Patrol risk on approach, currently "+MercenaryContracts.PatrolRisk+"%.";
    public static void Dispatch(int i,int kind,bool accepted){
        Set("Kind"+i,accepted?kind:0);
        Set("Checked"+i,0);
        VariableSingleton.SetInt("iAidWarships"+i,accepted?Offer(i,kind).Ships:0);
        VariableSingleton.SetInt("iAidState"+i,accepted?1:3);
        VariableSingleton.SetInt("iAidDays"+i,accepted?CouncilActions.Allies[i].Days:0);
    }
    public static int Escort=>Read("Escort")-1;
    public static bool Eligible(int i)=>i>=0&&i<CountryDiplomacy.Definitions.Length&&State(i)==1&&Kind(i)>0&&Read("Checked"+i)==0;
    public static bool Escorting=>Eligible(Escort)&&DailyLifeEvents.I("iFleet")==5&&DailyLifeEvents.I("iShips")>0;
    public static void Cancel()=>Set("Escort",0);
    public static bool Assign(int i,out string report){
        report="Select an approaching expedition and an available fleet.";
        if(!Eligible(i)||DailyLifeEvents.I("iShips")<1||Escorting&&Escort==i)return false;
        VariableSingleton.SetInt("iFleet",5);
        FleetOperations.OrdersChanged(5);
        Set("Escort",i+1);
        report="The fleet sails to escort the expedition from "+CouncilActions.Allies[i].Name+".";
        return true;
    }
    public static bool Approach(int i,StringBuilder log,int roll){
        if(Read("Checked"+i)>0)return true;
        Set("Checked"+i,1);
        bool protectedRoute=EscortingAtArrival(i);
        if(Escort==i)Cancel();
        int risk=MercenaryContracts.PatrolRisk;
        if(roll>=risk||NavalState.EnemyShips==0)return true;
        string name=CouncilActions.Allies[i].Name;
        if(!protectedRoute&&roll<risk/2){
            VariableSingleton.SetInt("iAidDays"+i,UnityEngine.Random.Range(8,17));
            log.AppendLine(name+" evades Ottoman patrols. Arrival delayed by "+DailyLifeEvents.I("iAidDays"+i)+" days.");
            return false;
        }
        int lost=protectedRoute?NavalState.SinkShips(2):AidRouting.Warships(i);
        int enemy=Math.Min(lost,NavalState.EnemyShips);
        VariableSingleton.ChangeInt("iTurkShips",-enemy);NavalState.Sync();
        log.AppendLine(name+(protectedRoute?" breaks through with the escort. ":" is intercepted. The expedition is lost. ")+lost+" friendly and "+enemy+" Ottoman warships lost.");
        if(!protectedRoute)VariableSingleton.SetInt("iAidState"+i,4);
        return protectedRoute;
    }
    static bool EscortingAtArrival(int i)=>Escort==i&&DailyLifeEvents.I("iFleet")==5&&DailyLifeEvents.I("iShips")>0;
}
