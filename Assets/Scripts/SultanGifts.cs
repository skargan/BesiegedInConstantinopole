using UnityEngine;
using Yarn.Unity;

public static class SultanGifts
{
    public class Gift {
        public string Name, Description, Resource; public int Gold, Quantity, Fury;
        public Gift(string name,string description,int gold,int fury,string resource=null,int quantity=0) {Name=name;Description=description;Gold=gold;Fury=fury;Resource=resource;Quantity=quantity;}
        public string Cost=>Gold.ToString("N0")+" gold"+(Quantity>0?" + "+Quantity+" "+(Resource=="iProvisions"?"provisions":Resource=="iMaterials"?"materials":"secrets"):"");
    }
    public static readonly Gift[] Gifts={
        new Gift("A casket of sweetmeats","Candied quince, honeyed almonds and rosewater sweets, sealed with the imperial eagle.",250,2),
        new Gift("Bursa silk and a silver clasp","Fine silk bought from the City's merchants, with a clasp worked by a palace goldsmith.",500,3),
        new Gift("An illuminated Alexander manuscript","A Greek account of Alexander's campaigns, copied on vellum and bound in crimson leather.",1000,5),
        new Gift("An ivory chess set","Two little armies carved in ivory and ebony. Your envoy is instructed to make no joke about the kings.",2000,8),
        new Gift("A jewelled astronomical instrument","A brass astrolabe with silver scales and a case set with garnets, fit for a ruler who studies the heavens.",3500,12),
        new Gift("A feast for the Sultan's household","Oil, preserved fruit, flour and spices leave your stores beneath an escort carrying a flag of truce.",300,6,"iProvisions",200),
        new Gift("Timber for a pleasure pavilion","Seasoned wood and dressed stone, offered for a garden pavilion. Your own workshops must surrender the stock.",600,8,"iMaterials",100),
        new Gift("A portfolio of distant courts","Your agents prepare an account of foreign courts and their rivalries. The intelligence leaves your own archive.",1200,10,"iSecrets",2)
    };
    public static bool Sent(int i)=>(DailyLifeEvents.I("iGiftsSent")&(1<<i))!=0;
    public static string GiftUnavailable(int index) {
        if(SultanNegotiations.Broken)return "Diplomatic customs broken";
        if(index<0 || index>=Gifts.Length)return "Unknown gift";
        if(Sent(index))return "Already sent";
        var g=Gifts[index];
        if(CouncilActions.Int("iMoney")<g.Gold)return "Requires "+g.Gold.ToString("N0")+" gold";
        if(g.Quantity>0 && CouncilActions.Int(g.Resource)<g.Quantity)return "Requires "+g.Cost;
        return null;
    }
    public static bool Send(int index,out string report) {
        report=GiftUnavailable(index);if(report!=null)return false;
        var g=Gifts[index];var before=VariableSingleton.Instance.CaptureState();
        VariableSingleton.SetInt("iGiftsSent",DailyLifeEvents.I("iGiftsSent")|(1<<index));
        VariableSingleton.ChangeInt("iMoney",-g.Gold);
        if(g.Quantity>0)VariableSingleton.ChangeInt(g.Resource,-g.Quantity);
        VariableSingleton.ChangePercentFloat("fSultanRage",-g.Fury/100f);
        report="Your envoy lays "+g.Name.ToLowerInvariant()+" before Mehmed. The Sultan has the gift brought closer and listens while the imperial letter is read. ‘Tell your Emperor that his courtesy has been received.’ His seal accompanies the answer; no promise of peace does."
            +ReturnGift(Random.Range(0,100))+"\n\n"+EventOutcome.Describe(before,VariableSingleton.Instance.CaptureState());
        return true;
    }
    static int Get(string suffix)=>CouncilActions.Int("iShah"+suffix);
    static void Set(string suffix,int value)=>VariableSingleton.SetInt("iShah"+suffix,value);
    static int Today=>TrainingPool.Day(VariableSingleton.GetDate());
    public static bool Known=>Get("Stage")>0;
    public static string PendingNode=>Get("Stage")>=1 && Get("Stage")<=3 && Get("Due")<=Today ? "shah"+Get("Stage") : null;
    static readonly bool StorytellerOfferEnabled=false; // Pending approval of the revised opening.
    // One roll per paid exchange. Identity is drawn once and saved with all other campaign state.
    public static string ReturnGift(int roll)
    {
        if(roll<0 || roll>=35) return "";
        if(StorytellerOfferEnabled && roll<10 && !Known && VariableSingleton.GetFloatVariable("fSultanRage")<.10f) {
            Set("Stage",1);Set("Due",Today);Set("Identity",Random.Range(0,2));Set("Status",1);
            return "\n\nYour envoy returns with Shaherezade, an enslaved storyteller from Mehmed's household. She carries her own green book. The envoy carries a letter in the Sultan's hand. ‘She used to read to me in the evenings,’ Mehmed writes. ‘I thought you might enjoy her company.’";
        }
        if(roll<18) {VariableSingleton.ChangeInt("iProvisions",40);return "\n\nMehmed returns baskets of figs, rice and preserved fruit. ‘Your cooks may appreciate a change.’ Provisions +40.";}
        if(roll<27) {VariableSingleton.ChangeInt("iSecrets",1);return "\n\nA manuscript arrives with the Sultan's compliments. Between its pages your secretary finds a discarded quartermaster's account. Whether it was left there deliberately is unclear. Secrets +1.";}
        VariableSingleton.ChangeInt("iMoney",300);return "\n\nThe envoy delivers a silver cup. ‘For the wine you will drink when this is over,’ reads the note. Your treasurer values it at 300 gold.";
    }
    public static string Status {
        get {string[] names={"Unknown","Awaiting an audience","Under palace guard","Guest in the palace","Court storyteller","Departed","Prisoner","Working with your spies"};return names[Mathf.Clamp(Get("Status"),0,7)];}
    }
    public static string Note=>Get("Stage")==4 ? (Get("Status")==7?"She writes to her Ottoman contact under your agents’ supervision.":Get("Status")==4?"She reads to you in the evenings and tells stories to the household.":"Her audience and its consequences are recorded in the palace ledger.") : "Sent from Mehmed's household with a book of tales. The chamberlain is responsible for her quarters.";
    public const string VitalityBonus="The Emperor recovers 1% vitality per day.";
    public static void RestoreVitality(System.DateTime date)
    {
        if(!KjoldCourtOrders.IsServing(KjoldCourtOrders.Storyteller))return;
        int day=TrainingPool.Day(date);
        if(DailyLifeEvents.I("iLifeShahVitalityDay")>=day)return;
        VariableSingleton.SetInt("iLifeShahVitalityDay",day);
        float vitality=VariableSingleton.GetFloatVariable("fHealth");
        if(vitality>0 && vitality<1)VariableSingleton.ChangePercentFloat("fHealth",.01f);
    }

    static void Next(int stage) {Set("Stage",stage);Set("Due",Today+2);}
    [YarnCommand("ShahChoose")]
    public static void Choose(string choice)
    {
        int stage=Get("Stage");
        if(choice=="return" && stage>=1 && stage<=3) {Set("Status",5);Set("Stage",4);return;}
        if(stage==1) {
            if(choice=="guard") {Set("Status",2);Next(2);}
            if(choice=="free") {Set("Status",3);Set("Mercy",1);Next(2);}
        } else if(stage==2) {
            if(choice=="investigate" && CouncilActions.Int("iSecrets")>=1) {VariableSingleton.ChangeInt("iSecrets",-1);Set("Evidence",1);Next(3);}
            if(choice=="trust") {Set("Access",1);Set("Status",3);Next(3);}
            if(choice=="watch") {Set("Access",0);Set("Status",2);Next(3);}
        } else if(stage==3) {
            if(choice=="recruit" && Get("Identity")==1 && (Get("Evidence")==1 || Get("Mercy")==1)) {Set("Status",7);VariableSingleton.ChangeInt("iSecrets",2);Set("Stage",4);}
            if(choice=="prison") {Set("Status",6);Set("Stage",4);}
            if(choice=="storyteller" && Get("Identity")==0) {Set("Status",4);VariableSingleton.ChangeInt("iSecrets",1);Set("Stage",4);}
        }
    }
    [YarnCommand("ShahAttempt")]
    public static void Attempt() {
        if(Get("Stage")!=3 || Get("Attempted")==1) return;
        Set("Attempted",1);
        if(Get("Identity")!=1 || Get("Access")!=1 || Get("Evidence")!=0)return;
        int damage=Random.Range(35,136);
        VariableSingleton.ChangePercentFloat("fHealth",-damage/100f);
        if(VariableSingleton.GetFloatVariable("fHealth")<=0){
            VariableSingleton.SetInt("iLifeShahPoisonFatal",1);
            Set("Stage",4);
        }
    }
}
