using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static class SurrenderTerms
{
    public static readonly string[] Groups={"Inhabitants","Military","Emperor","Imperial household","Nobility","Religious worship","The City"};
    public static readonly string[] Fates={"Spared under Ottoman rule","Exile","Enslavement","Execution","Vassalage"};
    public static bool HasOffer=>CouncilActions.Int("iTermsDay")>0;
    public static bool Valid=>!SultanNegotiations.Broken && HasOffer && CouncilActions.Int("iTermsDay")==TrainingPool.Day(VariableSingleton.GetDate()) && CouncilActions.Int("iSurrenderEnding")==0;
    static int[] previewFates;
    public static string Preview(){
        try{
            Request(true);
            string body="";
            for(int i=0;i<Groups.Length;i++)body+=Groups[i]+" · "+Heading(i)+"\n"+Detail(i)+"\n\n";
            return EspionageSystem.HasDetailedIntelligence?body+"Risk of assassination on acceptance · "+AssassinationRisk+"%":body;
        }finally{previewFates=null;}
    }
    public static void Charter(Transform parent,bool preview,bool confirm=false){
        try {
            if(preview)Request(true);
            bool intelligence=EspionageSystem.HasDetailedIntelligence;
            float bottom=intelligence?.206f:.14f;
            var paper=new GameObject("Articles of surrender",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
            paper.transform.SetParent(parent,false);paper.raycastTarget=false;
            var rt=paper.rectTransform;rt.anchorMin=new Vector2(.025f,bottom);rt.anchorMax=new Vector2(.975f,.98f);rt.offsetMin=rt.offsetMax=Vector2.zero;
            paper.texture=Resources.Load<Texture2D>("UI/Gifts/treaty");
            var brown=new Color(.18f,.09f,.04f);
            var red=new Color(.43f,.095f,.04f);
            void Inscribe(string value,float l,float b,float r,float t,int size,Color ink,FontStyles style,bool centre=false){
                var words=CampaignHUD.Label(rt,value,new Vector2(l,b),new Vector2(r,t),size);
                words.fontStyle=style;words.color=ink;words.enableAutoSizing=true;words.fontSizeMin=12;words.fontSizeMax=size;
                words.alignment=centre?TextAlignmentOptions.Center:TextAlignmentOptions.MidlineLeft;
                words.raycastTarget=false;
            }
            Inscribe(confirm?"Seal the surrender of Constantinople":preview?"The Sultan’s offer":Valid?"Terms of surrender  ·  Valid until nightfall":"Terms of surrender  ·  Expired",.12f,.835f,.88f,.915f,34,red,FontStyles.Bold,true);
            for(int i=0;i<Groups.Length;i++){
                float top=.834f-i*.101f;
                Inscribe(Groups[i].ToUpperInvariant(),.134f,top-.097f,.321f,top,19,brown,FontStyles.Bold);
                Inscribe(Heading(i),.324f,top-.047f,.872f,top,23,red,FontStyles.Bold);
                Inscribe(Detail(i),.324f,top-.099f,.872f,top-.043f,21,brown,FontStyles.Italic);
                if(i!=6){
                    var line=CampaignHUD.Panel(rt,"Rule",new Vector2(.11f,top-.101f),new Vector2(.872f,top-.0995f)).GetComponent<Image>();
                    line.color=new Color(.38f,.17f,.07f,.42f);line.raycastTarget=false;
                }
            }
            if(intelligence){
                var box=CampaignHUD.Panel(parent,"Detailed intelligence",new Vector2(.13f,.124f),new Vector2(.87f,.203f));ImperialTheme.Panel(box,false);
                var hint=CampaignHUD.Label(box.transform,"<color=#E3BD71>Detailed intelligence</color>   ·   If you accept, your own followers have a "+AssassinationRisk+"% chance of assassinating you.",new Vector2(.03f,.06f),new Vector2(.97f,.94f),22);
                hint.enableAutoSizing=true;hint.fontSizeMin=14;hint.fontSizeMax=22;hint.alignment=TextAlignmentOptions.Center;
            }
        }finally{previewFates=null;}
    }
    public static int Fate(int group)=>previewFates!=null?previewFates[group]:CouncilActions.Int("iTermsFate"+group);
    public static bool Severe(int group)=>Fate(group)==2 || Fate(group)==3;
    public static int AssassinationRisk=>(Severe(0)?10:0)+(Severe(1)?50:0)+(Severe(3)?20:0);
    public static float DefensiveLoss(string wall,int health) {int lost=wall=="InnerWall"?2:wall=="MiddleWall"?1:0;return (lost*100f+100-Mathf.Clamp(health,0,100))/3f;}
    public static void Request(bool preview=false)
    {
        if(Valid||SultanNegotiations.Broken)return;
        int fury=Mathf.RoundToInt(VariableSingleton.GetFloatVariable("fSultanRage")*100),alert=EspionageSystem.Alert;
        int walls=Mathf.RoundToInt(VariableSingleton.Instance.EnduringWall.GetHealth()*100);
        int pressure=Mathf.RoundToInt(fury*.4f+alert*.2f+DefensiveLoss(VariableSingleton.Instance.EnduringWall.GetCodeName(),walls)*.4f);
        int[] fates;
        if(pressure<25) fates=new[]{0,4,4,1,4,0,0};
        else if(pressure<50) fates=new[]{fury>=50?1:0,1,1,1,1,1,1};
        else if(pressure<75) fates=alert>=60?new[]{0,3,2,1,1,1,1}:new[]{0,4,3,2,1,1,1};
        else fates=new[]{fury>=95 && walls<=10?3:2,3,3,alert>=90?3:2,3,2,2};
        if(preview){previewFates=fates;return;}
        for(int i=0;i<fates.Length;i++) VariableSingleton.SetInt("iTermsFate"+i,fates[i]);
        VariableSingleton.SetInt("iTermsDay",TrainingPool.Day(VariableSingleton.GetDate()));
        VariableSingleton.SetInt("iTermsFury",fury);VariableSingleton.SetInt("iTermsAlert",alert);VariableSingleton.SetInt("iTermsWalls",walls);
        VariableSingleton.SetInt("iTermsPressure",pressure);
    }
    public static string Detail(int group)
    {
        int fate=Fate(group);
        if(group==5) return fate==0?"Christian worship continues under Ottoman authority; the City pays tribute.":fate==1?"Worship continues in designated churches. Hagia Sophia and selected foundations pass to the Sultan.":"The principal churches are seized. Public Christian worship is suspended until the Sultan grants permission.";
        if(group==6) return "Constantinople passes to Mehmed. Condition · "+FinalStand.Condition(DailyLifeEvents.I("iFinalStandDamage"))+". "+
            (fate==0?"Local magistrates retain office at his pleasure.":fate==1?"An Ottoman governor takes the keys.":"The imperial estates are confiscated.");
        if(fate==4) return group==2?"You keep a subordinate title, swear obedience, pay tribute and supply men when summoned.":group==1?"The troops swear service to the Sultan and may be sent to fight in his wars.":"Nobles retain selected estates in return for tribute and service to the Sultan.";
        if(fate==0) return "Lives and homes are spared. The inhabitants become Ottoman subjects and owe taxes to their new ruler.";
        if(fate==1) return group==1?"The soldiers surrender their weapons and leave under escort; their units are dissolved.":"Safe passage into exile, with personal possessions. Estates and offices in the City are forfeited.";
        if(fate==2) return "Freedom and property are forfeited. Those surrendered become captives at the Sultan's disposal.";
        return "Those covered by this term are put to death after the gates are opened.";
    }
    public static string Heading(int group)=>group<5?Fates[Fate(group)]:group==5?new[]{"Worship protected","Restricted worship","Public worship suspended"}[Math.Min(2,Fate(group))]:new[]{"Ottoman rule with local magistrates","Ottoman governor","Ottoman rule and confiscation"}[Math.Min(2,Fate(group))];
    public static bool Accept(out string report)
    {
        report="The offer has expired. Request new terms.";if(!Valid)return false;
        VariableSingleton.SetInt("iLifeKjeldRescue",0);
        int risk=AssassinationRisk;
        bool assassinated=risk>0 && UnityEngine.Random.Range(0,100)<risk;
        if(assassinated&&CourtServiceBenefits.TryRescue())assassinated=false;
        VariableSingleton.SetInt("iSurrenderEnding",assassinated?2:1);
        VariableSingleton.SetInt("iSurrenderDays",VariableSingleton.CompletedSiegeDays);
        if(assassinated) Achievements.Unlock(1); else Achievements.Unlock(2);
        VariableSingleton.Instance.Save();report=EndingText;return true;
    }
    public static string EndingText {
        get {
            if(CouncilActions.Int("iSurrenderEnding")==2) return "Before your envoys can deliver acceptance, men of your own City strike you down. The surrender is repudiated. Another council takes command, and the siege continues without you.\n\nYour reign ends in assassination.";
            string result=(DailyLifeEvents.I("iLifeKjeldRescue")==1?CourtServiceBenefits.RescueText+"\n\n":"")+"The seals are exchanged. Ottoman officers enter the gates, and Constantinople passes into the Sultan's hands.\n";
            for(int i=0;i<Groups.Length;i++) result+="\n"+Groups[i]+": "+Heading(i)+". "+Detail(i)+"\n";
            return result;
        }
    }
}
