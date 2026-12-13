using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class ImperialAudiences
{
    [Serializable] public class Family { public int group; public string context; public string[] lines; public int[] weights; }
    [Serializable] public class Passage { public string text; public int[] praise,offend; }
    [Serializable] public class Catalogue {
        public Incident[] inspection; public Family[] families; public Passage[] passages; public string[] groups;
        public int cooldown, maxReward, highThreshold, veryHighThreshold, highCap, veryHighCap, patronageCost, giftStep;
        public int[] negotiationPreferred, negotiationOther;
        public int patronagePairBonus;
        public int urgentFoodDays, lowFoodDays, lowSupport, poorTreasury, recencyDays;
    }
    static Catalogue data;
    public static Catalogue Rules => data ?? (data=JsonUtility.FromJson<Catalogue>(Resources.Load<TextAsset>("ImperialAudiences").text));
    public static readonly string[] Titles = {"Imperial inspection","Imperial address","Imperial patronage","Theological audience","Commercial negotiation"};
    public static readonly string[] Directions = {"Hear the three reports and give a judgement in each case.","Choose two passages for your address.","Honour one noble in public and favour another in private.","Choose one reply that addresses both priests’ concerns.","Choose an approach and a gift."};
    static readonly string[][] choices = {
        new[]{"Discipline","Provisions","Courage","Recognition"}, null, null,
        new[]{"Concord","Tradition","Pastoral duty","Restraint"},new[]{"Commercial security","Neutrality and autonomy","Mutual goodwill"} };
    static readonly string[][] clergyWords = {
        new[]{"Begin with the faith you share.","Keep the prayers handed down to you.","Go where your people need you.","Give both parties time to be heard."},
        new[]{"Invite both parishes to pray together.","Let the congregation hear its familiar responses.","Attend to the sick and those in want.","Let tempers cool before the next sermon."} };
    static readonly string[][] merchantWords = {
        new[]{"Ask which cargoes the shipowners fear to send.","Give your word that Galata may govern its own affairs.","Receive the delegation as old friends."},
        new[]{"Hear the concerns of shipowners.","Respect the council’s freedom to deliberate.","Recall the ties between the two shores."} };
    static readonly string[][] reactions = {
        new[]{"The listeners take their leave quietly.","A few heads nod. No one asks to stay.","The doors open. The first to leave are already talking among themselves."},
        new[]{"A murmur of assent reaches the back of the room.","Several listeners stay to thank you.","One of the visitors repeats your words to a neighbour."},
        new[]{"The visitors thank you before the herald can dismiss them.","Word of your answer reaches the doorway before the audience ends.","Those at the back ask to hear your answer again."} };
    public sealed class Session {
        public int group, family, serial, seed, variant;
        public int[] delegates, order, incidents, passages;
        public string[] names, requests;
        public Family[] pool;
        public string briefing;
        public string Option(int i) {
            if(group==0)return Rules.inspection[incidents[i]].text;
            if(group==2)return names[i];
            if(group==1)return "“"+Rules.passages[passages[i]].text+"”";
            string[] phrases=group==3?clergyWords[variant%clergyWords.Length]:merchantWords[variant%merchantWords.Length];
            return phrases[i];
        }
    }
    static int Read(int g,string field)=>DailyLifeEvents.I("iAudience"+g+field);
    static void Write(int g,string field,int value)=>VariableSingleton.SetInt("iAudience"+g+field,value);
    static int Today=>TrainingPool.Day(VariableSingleton.GetDate());
    public static int Wait(int g)=>Math.Max(0,Read(g,"Due")-Today);
    public static float Support(int g)=>100f*VariableSingleton.GetFloatVariable(CouncilActions.FactionKeys[g]);
    public static float Ceiling(float support) {
        float s=(float)Math.Round(support,4);
        return Mathf.Clamp(Mathf.Min(100-s,s>=Rules.veryHighThreshold?Rules.veryHighCap:s>=Rules.highThreshold?Rules.highCap:Rules.maxReward),0,Rules.maxReward);
    }
    public static string Metric(int g)=>g==4?PreparationCampaign.GalataMeasure:CouncilActions.FactionNames[g];
    public static string Unavailable(int g) {
        if(g==4 && PreparationCampaign.GalataState==3)return "Galata is under Ottoman control.";
        if(Wait(g)>0)return "Available in "+Wait(g)+(Wait(g)==1?" day.":" days.");
        if(Ceiling(Support(g))<=0)return Metric(g)+" is at its maximum.";
        if(g==2 && DailyLifeEvents.I("iMoney")<Rules.patronageCost)return Rules.patronageCost+" gold required.";
        return null;
    }
    static int[] Priorities(int g) {
        var r=Rules;
        bool hardship=SharedProvisions.CityDays<=r.urgentFoodDays, wounded=MedicalRecovery.Total>0;
        bool clergyLow=Support(3)<r.lowSupport;
        bool policy=DailyLifeEvents.I("iReligion")!=0;
        bool interrupted=!VariableSingleton.GetBoolVariable("bStraitsOpen");
        switch(g){
        case 0:case 1:
        case 2:return Array.Empty<int>();
        case 3:return new[]{policy&&clergyLow?3:1,policy?2:1,hardship?3:wounded?2:0,policy?2:1,clergyLow?2:0,1,policy&&clergyLow?3:1,policy?2:1};
        default:return new[]{interrupted?3:1,interrupted?3:1,Support(4)<r.lowSupport?2:1,Support(4)<r.lowSupport?2:1,Support(4)>=r.highThreshold?2:1,1};
        }
    }
    static int Hash(string text) {unchecked{int h=17;foreach(char c in text)h=h*31+c;return h;}}
    static int[] Shuffle(int count,System.Random random) {
        var ids=Enumerable.Range(0,count).ToArray();
        for(int i=count-1;i>0;i--){int j=random.Next(i+1);int tmp=ids[i];ids[i]=ids[j];ids[j]=tmp;}
        return ids;
    }
    public static Session Open(int g) {
        var pool=Rules.families.Where(f=>f.group==g).ToArray();
        var priorities=Priorities(g);
        int serial=Read(g,"Count"), older=Read(g,"Older")-1,last=Read(g,"Last")-1;
        int seed=Hash(SaveGames.CampaignId+"/"+g+"/"+serial+"/"+string.Join(",",priorities));
        var rng=new System.Random(seed);
        var s=new Session {group=g,pool=pool,serial=serial,seed=seed};
        if(g==1){PrepareAddress(s,rng,Shuffle(Rules.groups.Length,rng).Take(3).ToArray());return s;}
        if(g==0){PrepareInspection(s,rng);return s;}
        if(g==2){
            PreparePatronage(s,rng);
            return s;
        }
        var candidates=new List<int>();
        for(int i=0;i<pool.Length;i++)if(priorities[i]==priorities.Max())candidates.Add(i);
        var fresh=candidates.Where(id=>id!=last&&id!=older).ToList();
        var shortlist=fresh.Count>0?fresh:candidates;
        s.family=shortlist[rng.Next(shortlist.Count)];
        s.variant=(int)((uint)(Hash(SaveGames.CampaignId+"/"+g+"/"+s.family)+serial)%3);
        var f=pool[s.family];string line=f.lines[s.variant];
        s.briefing=g==3?"“"+line.Replace(" / ","”\n“")+"”":g==4?"“"+line+"”":f.context+" "+line;
        s.order=Shuffle(g==4?3:4,rng);
        return s;
    }
    [Serializable] public class Incident {
        public string title,text,reason;
        public int best,other;
        public int Points(int choice)=>choice==best?2:choice==other?1:choice==4?-2:choice==3||choice==6?-1:0;
    }
    public static readonly string[] Judgements={"Make a joke of it","Grant a pardon","Reprimand him","Order a beating","Order execution","Praise him before the men","Award him 50 gold"};
    public static int InspectionCost(int[] answers)=>50*answers.Count(a=>a==6);
    const int Spy=12;
    static void PrepareInspection(Session s,System.Random rng){
        bool siege=VariableSingleton.HasSiegeStarted();
        bool spy=siege && DailyLifeEvents.I("iTurkSpies")>0;
        int previous=Read(0,"Cases");
        s.incidents=Shuffle(Rules.inspection.Length,rng)
            .Where(i=>(i!=Spy||spy)&&(i!=14||siege)&&(previous&(1<<i))==0).Take(3).ToArray();
        s.briefing=string.Join("\n",s.incidents.Select(i=>Rules.inspection[i].text));
        s.order=new[]{0,1,2};
    }
    public static string InspectionNews(){
        int due=Read(0,"SpyDue");
        if(due==0 || VariableSingleton.Turn<due)return "";
        Write(0,"SpyDue",0);
        return "A letter found among the dead man’s belongings confirms that the soldier you had executed was a Turkish spy. The Sultan has lost an agent in the City.\n\n";
    }
    public static bool ConfirmInspection(Session s,int[] answers,out string result){
        result=Directions[0];
        if(s==null||s.group!=0||answers==null||answers.Length!=3||answers.Any(a=>a<0||a>=Judgements.Length))return false;
        result=Unavailable(0);
        if(result!=null)return false;
        var live=Open(0);
        if(live.serial!=s.serial||live.seed!=s.seed||!live.incidents.SequenceEqual(s.incidents)){
            result="The reports have changed. Hear the officer again.";return false;
        }
        int cost=InspectionCost(answers);
        if(DailyLifeEvents.I("iMoney")<cost){result="The treasury cannot cover these awards.";return false;}
        var rows=new List<string>{Titles[0]};
        int score=0,mask=0;
        for(int i=0;i<3;i++){
            int id=s.incidents[i],answer=answers[i];
            var incident=Rules.inspection[id];
            int points=incident.Points(answer);
            score+=points; mask|=1<<id;
            string colour=points>0?"#91E2AD":points<0?"#E79B92":"#D6C7AB";
            rows.Add("<b>"+incident.title+"</b>  ·  "+Judgements[answer]+"  <color="+colour+">"+points.ToString("+0;-0;0")+"\n"+incident.reason+"</color>");
            if(id==Spy && answer==4){
                VariableSingleton.ChangeInt("iTurkSpies",-1);
                Write(0,"SpyDue",VariableSingleton.Turn+1);
            }
        }
        float before=Support(0);
        if(cost>0)VariableSingleton.ChangeInt("iMoney",-cost);
        VariableSingleton.ChangePercentFloat(CouncilActions.FactionKeys[0],score/100f);
        Write(0,"Cases",mask);Write(0,"Count",s.serial+1);Write(0,"Due",Today+Rules.cooldown);
        float after=Support(0);
        rows.Add("Army morale   "+before.ToString("0.##")+"% → "+after.ToString("0.##")+"%    ("+(after-before).ToString("+0.##;-0.##;0")+")"+(cost>0?"  ·  "+cost+" gold spent":""));
        result=string.Join("\n\n",rows);
        return true;
    }
    static int Reaction(int group,Passage a,Passage b){
        bool praised=a.praise.Contains(group)||b.praise.Contains(group);
        bool offended=a.offend.Contains(group)||b.offend.Contains(group);
        return offended?(praised?-1:-2):(praised?2:0);
    }
    static int SpeechScore(int[] crowd,Passage a,Passage b){
        int score=0;
        foreach(int group in crowd)score+=Reaction(group,a,b);
        return score;
    }
    internal static void PrepareAddress(Session s,System.Random rng,int[] crowd){
        var passages=Rules.passages;
        int first=-1,second=-1,count=0;
        // Reservoir sampling gives every perfect pair an equal chance.
        for(int i=0;i<passages.Length;i++)for(int j=i+1;j<passages.Length;j++){
            if(SpeechScore(crowd,passages[i],passages[j])==6 && rng.Next(++count)==0){first=i;second=j;}
        }
        if(count==0)throw new InvalidOperationException("No winning address for "+string.Join(",",crowd));
        var draw=new[]{first,second}.Concat(Shuffle(passages.Length,rng).Where(i=>i!=first&&i!=second).Take(3)).ToArray();
        s.passages=Shuffle(5,rng).Select(i=>draw[i]).ToArray();
        s.order=new[]{0,1,2,3,4};
        s.delegates=crowd;
        s.briefing="Today the square is filled with "+Rules.groups[crowd[0]].ToLowerInvariant()+", "+
            Rules.groups[crowd[1]].ToLowerInvariant()+" and "+Rules.groups[crowd[2]].ToLowerInvariant()+".";
    }
    static readonly string[] Cheers={
        "A flour-covered hand goes up. A dozen more follow.",
        "The farmers raise their caps and cheer.",
        "A smith calls for three cheers. His fellows give you four.",
        "The butchers whistle their approval from the front row.",
        "A roar goes up from the men of the quays.",
        "The traders applaud. Even the money-changers join in.",
        "The weavers wave their coloured scarves above the crowd."
    };
    static string AddressReport(Session s,int a,int b,float before,float after){
        var rows=new List<string>{Titles[1]};
        foreach(int group in s.delegates){
            int points=Reaction(group,Rules.passages[s.passages[a]],Rules.passages[s.passages[b]]);
            string colour=points>0?"#91E2AD":points<0?"#E79B92":"#D6C7AB";
            string response=points==2?Cheers[group]:points==-1?"Your praise cannot quite undo the insult.":
                points==-2?"They take offence at your words.":rows.Count==1?"They listen in silence.":rows.Count==2?"A few exchange glances.":"They drift away as you finish.";
            rows.Add("<b>"+Rules.groups[group]+"</b>  <color="+colour+">"+points.ToString("+0;-0;0")+"\n"+response+"</color>");
        }
        rows.Add("Public morale   "+before.ToString("0.##")+"% → "+after.ToString("0.##")+"%    ("+(after-before).ToString("+0.##;-0.##;0")+")");
        return string.Join("\n\n",rows);
    }
    static readonly string[] NobleNames={
        "Alexios Philanthropenos","Demetrios Laskaris","Manuel Tarchaneiotes",
        "Andronikos Raoul","Nikolaos Argyros","Ioannes Kabasilas",
        "Theodoros Metochites","Konstantinos Melissenos","Michael Chortatzes",
        "Georgios Goudeles","Isaakios Asanes","Leon Doukas"
    };
    static void PreparePatronage(Session s,System.Random rng){
        s.delegates=Shuffle(3,rng);
        s.order=new[]{0,1,2};
        s.names=Shuffle(NobleNames.Length,rng).Take(3).Select(i=>NobleNames[i]).ToArray();
        s.requests=new string[3];
        for(int i=0;i<3;i++){
            int type=s.delegates[i];
            var lines=s.pool[type].lines;
            // Each role has a separate ten-audience deck reconstructed from the saved count.
            int cycle=s.serial/lines.Length;
            int seed=Hash(SaveGames.CampaignId+"/patronage/"+type+"/"+cycle);
            var deck=Shuffle(lines.Length,new System.Random(seed));
            s.requests[i]=lines[deck[s.serial%lines.Length]];
        }
        s.briefing=string.Join("\n",s.names.Select((name,i)=>name+"  “"+s.requests[i]+"”"));
    }

    public const string PatronageTitle="Imperial patronage";
    static string PatronageReport(Session s,int publicIndex,int privateIndex,float before,float after){
        var rows=new List<string>{PatronageTitle};
        for(int i=0;i<3;i++){
            var noble=s.pool[s.delegates[i]];
            int gesture=i==publicIndex?0:i==privateIndex?1:-1;
            string response;
            if(gesture<0){
                response=noble.weights[0]==1?"You passed him over. He takes it in his stride."
                    :"You passed him over. He leaves disappointed.";
            }else if(noble.weights[gesture]==0){
                response=gesture==0?"You praised him in public. He stiffens as the hall turns to look."
                    :"You thanked him in private. He takes the lack of public praise as a slight.";
            }else if(noble.weights[gesture]==1){
                response=gesture==0?"You praised him in public. He bows, satisfied."
                    :"You received him in private. He leaves quite content.";
            }else{
                response=gesture==0?"You praised him in public. He beams as the court applauds."
                    :"You received him in private. He speaks freely once the doors close.";
            }
            string colour=gesture<0?"#D6C7AB":noble.weights[gesture]==0?"#E79B92":"#91E2AD";
            rows.Add("<b>"+s.names[i]+"</b>  ·  "+noble.context+"\n<color="+colour+">"+response+"</color>");
        }
        float net=(float)Math.Round(after-before,3);
        rows.Add("Noble support   "+before.ToString("0.##")+"% → "+after.ToString("0.##")+"%    ("+net.ToString("+0.##;-0.##;0")+")");
        return string.Join("\n\n",rows);
    }
    public static bool Valid(Session s,int a,int b) {
        if(a<0 || a>=s.order.Length)return false;
        if(s.group==3)return b==-1;
        if(s.group==4)return b>=0 && b<=3;
        return b>=0 && b<s.order.Length && a!=b;
    }
    public static int Cost(Session s,int b)=>s.group==2?Rules.patronageCost:s.group==4?Math.Max(0,b)*Rules.giftStep:0;
    public static int Score(Session s,int a,int b) {
        if(s.group==1)return SpeechScore(s.delegates,Rules.passages[s.passages[a]],Rules.passages[s.passages[b]]);
        if(s.group==0)return s.incidents.Select((id,i)=>Rules.inspection[id].Points(i==0?a:i==1?b:2)).Sum();
        if(s.group==2){int points=s.pool[s.delegates[a]].weights[0]+s.pool[s.delegates[b]].weights[1];return points==4?points+Rules.patronagePairBonus:points;}
        var w=s.pool[s.family].weights;
        if(s.group==4){bool right=a==w[0];int expected=Math.Max(1,w[1]/100-(right?1:0));
            int shortfall=Mathf.Clamp(expected-b,0,2);return (right?Rules.negotiationPreferred:Rules.negotiationOther)[shortfall];}
        return s.group==3?w[a]:w[a]+w[b];
    }
    public static bool Confirm(Session s,int a,int b,out string result) {
        result=Unavailable(s.group);
        if(result!=null)return false;
        if(!Valid(s,a,b)){result=Directions[s.group];return false;}
        // Legacy two-choice simulation policy supplies a reprimand for the third report.
        if(s.group==0)return ConfirmInspection(s,new[]{a,b,2},out result);
        var live=Open(s.group);
        if(live.seed!=s.seed || live.family!=s.family || live.serial!=s.serial){result="Circumstances have changed. Hear the delegation again.";return false;}
        if(s.group==1)s=live;
        int cost=Cost(s,b);
        if(DailyLifeEvents.I("iMoney")<cost){result="The treasury cannot cover this audience.";return false;}
        int score=Score(s,a,b);float before=Support(s.group),gain=s.group==1?score:Mathf.Min(score,Ceiling(before));
        if(cost>0)VariableSingleton.ChangeInt("iMoney",-cost);
        if(gain!=0)VariableSingleton.ChangePercentFloat(CouncilActions.FactionKeys[s.group],gain/100f);
        Write(s.group,"Older",Read(s.group,"Last"));Write(s.group,"Last",s.family+1);
        Write(s.group,"Count",s.serial+1);Write(s.group,"Due",Today+Rules.cooldown);
        if(s.group==1){result=AddressReport(s,a,b,before,Support(1));return true;}
        string explanation;
        if(s.group==2){
            result=PatronageReport(s,a,b,before,Support(s.group));
            return true;
        }
        if(s.group==4){bool right=a==s.pool[s.family].weights[0];explanation=(right?"Your assurance addressed the delegation’s chief concern.":"The delegation had hoped to hear about "+choices[4][s.pool[s.family].weights[0]].ToLowerInvariant()+".")+" "+(score>=4?"The gift met its expectations.":"The gift fell short of its expectations.");}
        else {
            var f=s.pool[s.family];int best=Array.IndexOf(f.weights,f.weights.Max());
            string priority=choices[s.group][best];
            explanation=
                "The concern that mattered most was "+priority.ToLowerInvariant()+". "+reactions[score<=1?0:score<=3?1:2][s.variant];
        }
        if(s.group==4)explanation+=" "+reactions[score<=1?0:score<=3?1:2][s.variant];
        result=Titles[s.group]+" · "+(score>=4?"Excellent audience":score>=2?"Measured approval":"Little response")+"\n"+
            Metric(s.group)+"  "+before.ToString("0")+"% → "+Support(s.group).ToString("0")+"%"+(cost>0?" · "+cost+" gold spent":"")+
            "\n\n"+explanation+"\n\nNext audience in "+Rules.cooldown+" days.";
        return true;
    }
}
