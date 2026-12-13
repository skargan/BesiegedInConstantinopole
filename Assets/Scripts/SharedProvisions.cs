using System;
using System.Globalization;
using System.Linq;
using System.Text;
using Yarn.Unity;

// One physical food unit feeds 1,000 people for one day. Persist millionths in the
// existing campaign dictionary; whole-value legacy callers are adapters, not a second stock.
public static class SharedProvisions
{
    public const string City="iProvisions", Camp="iFood";
    const long Scale=1000000;
    static string Whole(string key)=>key==City||key==Camp?key:"iProvisionStock_"+key;
    static string Part(string key)=>"iProvisionPart_"+key;
    static int I(string key)=>DailyLifeEvents.I(key);
    public static long OttomanPeople {get { SallyOut.EnsureLightCavalry();return OttomanFormations.Total;}}
    // City population is inclusive of the garrison. Recruiting residents does not add mouths.
    public static long CityPeople=>Math.Max(PopulationAccounting.People,(long)RecruitmentLogistics.Serving+RecruitmentLogistics.Queued+Math.Max(0,I("iVarangians"))+MedicalRecovery.RegularWounded);
    public static double CityDemand=>Math.Max(0,CityPeople-RagusaDiplomacy.PeopleAbroad)/1000d;
    public static double OttomanDemand=>OttomanPeople/1000d;
    public static double ReferenceDemand {get {Ensure();return I("iProvisionReferencePeople")/1000d;}}
    public static long WholeShown(double amount)=>(long)Math.Round(amount,MidpointRounding.AwayFromZero);
    public static string Format(double amount)=>WholeShown(amount).ToString("N0",CultureInfo.InvariantCulture);
    public static void Ensure()
    {
        if(!VariableSingleton.IsInitialized||I("iProvisionModel")>0)return;
        int oldDays=Math.Max(0,I(Camp));
        VariableSingleton.SetInt("iProvisionModel",1);
        VariableSingleton.SetInt("iProvisionReferencePeople",(int)Math.Min(int.MaxValue,OttomanPeople));
        Set(Camp,oldDays*OttomanDemand);
    }
    public static void ClearFraction(string key){if(key==City||key==Camp)VariableSingleton.SetInt(Part(key),0);}
    public static void ResetForRestore()
    {
        foreach(var pair in VariableSingleton.Instance.CaptureState().ints)
            if(pair.key.StartsWith("iProvision")&&pair.key!=City)VariableSingleton.SetInt(pair.key,0);
        VariableSingleton.SetInt("iHungerDays",0);VariableSingleton.SetInt("iFoodShortfall",0);
    }
    static long Units(string key)=>Math.Max(0,(long)I(Whole(key))*Scale+I(Part(key)));
    public static double Stock(string key){if(key==Camp)Ensure();return Units(key)/(double)Scale;}
    static void Write(string key,long units)
    {
        units=Math.Max(0,Math.Min((long)int.MaxValue*Scale,units));
        VariableSingleton.SetInt(Whole(key),(int)(units/Scale));
        VariableSingleton.SetInt(Part(key),(int)(units%Scale));
    }
    static long Quantise(double amount)
    {
        if(double.IsNaN(amount)||double.IsInfinity(amount))throw new ArgumentOutOfRangeException(nameof(amount));
        return (long)Math.Round(Math.Max(-int.MaxValue,Math.Min(int.MaxValue,amount))*Scale,MidpointRounding.AwayFromZero);
    }
    public static void Set(string key,double amount)=>Write(key,Quantise(amount));
    public static void Add(string key,double amount){if(key==Camp)Ensure();Write(key,Units(key)+Quantise(amount));}
    public static double Take(string key,double amount)
    {
        if(key==Camp)Ensure();long take=Math.Min(Units(key),Math.Max(0,Quantise(amount)));Write(key,Units(key)-take);return take/(double)Scale;
    }
    public static double Transfer(string from,string to,double amount)
    {
        if(from==to)return 0;double taken=Take(from,amount);if(to!=null)Add(to,taken);return taken;
    }
    public static double CityDays=>SiegeTreasury.OrderedDemand>0?Stock(City)/SiegeTreasury.OrderedDemand:0;
    public static double CampDays=>OttomanDemand>0?Stock(Camp)/OttomanDemand:0;
    [YarnCommand("EnemyFoodDays")]
    public static void ChangeEnemyFoodDays(int days)=>Add(Camp,days*ReferenceDemand);
    static bool ClaimDay(string key)
    {
        int day=TrainingPool.Day(VariableSingleton.GetDate());if(I(key)==day)return false;VariableSingleton.SetInt(key,day);return true;
    }
    public static string ConsumeCityDay(bool usePolicy=false)
    {
        if(!ClaimDay("iProvisionCityDay"))return "";
        double need=CityDemand;
        string rationReport="";
        bool hunger=true;
        double used=usePolicy?SiegeTreasury.IssueRations(need,out rationReport,out hunger):Take(City,need);
        double missing=hunger?Math.Max(0,need-used):0;
        int days=missing>.0000005?I("iHungerDays")+1:0;VariableSingleton.SetInt("iHungerDays",days);
        Set("cityShortfall",missing);VariableSingleton.SetInt("iFoodShortfall",(int)Math.Ceiling(missing));
        double penalty=need>0?days*missing/need:0;int others=(int)Math.Floor(penalty/2+1e-10);
        VariableSingleton.ChangePercentFloat("fPeopleRep",-(float)(penalty/100));
        foreach(var key in new[]{"fTroopRep","fPriestRep","fNobleRep"})VariableSingleton.ChangePercentFloat(key,-others/100f);
        Set("cityPenalty",penalty);VariableSingleton.SetInt("iProvisionCommunityPenalty",others);
        return (usePolicy?rationReport+" ":"Daily provisions: "+Format(used)+" consumed; "+Format(Stock(City))+" remain. Demand: "+Format(need)+". ")+
            (days>0?"Shortage day "+days+": public morale −"+Format(penalty)+" points; army morale, clergy and noble support −"+others+" each.":"Food remaining: "+PlayerCount.Of((long)Math.Floor(CityDays),"full day")+".")+"\n\n";
    }
    public static string ConsumeOttomanDay()
    {
        Ensure();if(!ClaimDay("iProvisionOttomanDay"))return "";
        double need=OttomanDemand,used=Take(Camp,need),missing=Math.Max(0,need-used);
        int days=missing>.0000005?I("iProvisionOttomanHungerDays")+1:0;
        VariableSingleton.SetInt("iProvisionOttomanHungerDays",days);Set("ottomanShortfall",missing);
        double exact=Stock("deserterRemainder")+(need>0?100d*days*missing/need:0);
        long people=OttomanPeople;
        bool rout=OttomanDirector.Morale==0 && people>0;
        double hungerLoss=Math.Floor(exact+1e-10);
        double moraleLoss=rout?Math.Max(1000,Math.Ceiling(people*.15d)):0;
        int losses=(int)Math.Min(people,Math.Max(hungerLoss,moraleLoss));
        Set("deserterRemainder",people>losses?Math.Max(0,exact-hungerLoss):0);
        var counts=OttomanFormations.Counts();
        var split=OttomanFormations.Allocate(losses,counts,OttomanFormations.All.Select((f,i)=>(double)counts[i]*f.Flight).ToArray());
        for(int i=0;i<split.Length;i++)if(split[i]>0)VariableSingleton.SetInt(OttomanFormations.All[i].Key,counts[i]-split[i]);
        VariableSingleton.SetInt("iProvisionDeserters",losses);
        if(rout)return I("iSpies")>=4
            ? $"The Ottoman camp is in rout. {losses:N0} soldiers desert. Orders for today's operation go unanswered."
            : "Ottoman soldiers leave camp in droves. Orders for today's operation go unanswered.";
        if(days==0)return "";
        if(I("iSpies")<4)return "Ottoman foraging parties leave the camp. Hunger interrupts today's operation; the full losses are unknown.";
        return "Ottoman food shortage, day "+days+". "+PlayerCount.Of(losses,"soldier")+(losses==1?" deserts":" desert")+". Demand before desertions: "+Format(need)+" provisions; unmet: "+Format(missing)+".";
    }
    public static string CityReport=>Format(Stock(City))+" provisions · "+Format(CityDemand)+" / day · shortage "+PlayerCount.Days(I("iHungerDays"));
    public static string CampStockReport=>Format(Stock(Camp))+" provisions"+(I("iSpies")>=4?" · "+PlayerCount.Days((long)Math.Floor(CampDays))+" at current strength":"");
    public static string CampConsumptionReport=>Format(OttomanDemand)+" provisions / day · shortage "+PlayerCount.Days(I("iProvisionOttomanHungerDays"))+" · deserters today "+I("iProvisionDeserters").ToString("N0");
}
