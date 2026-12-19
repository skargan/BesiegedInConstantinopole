using TMPro;
using UnityEngine;
using UnityEngine.UI;

public partial class CouncilUI
{
    // Presentation only: the existing mission and intelligence rules remain authoritative.
    private void IntelligenceMenu(bool operations)
    {
        var desk=MilitaryCanvas("Spies and intelligence","intelligence","",showSceneHeading:false);
        int agents=CouncilActions.Int("iSpies");
        var network=CampaignHUD.Panel(desk.transform,"Intelligence network",new Vector2(.025f,.72f),new Vector2(.975f,.93f));
        ImperialTheme.Panel(network,false);
        IntelligenceText(network.transform,"Spies and intelligence",new Vector2(.02f,1.02f),new Vector2(.98f,1.22f),24,TextAlignmentOptions.Center);
        IntelligenceStat(network.transform,"Our agents in the camp",agents.ToString("N0"),0,0,"Agents embedded in the Ottoman camp unlock reports and carry out operations.");
        IntelligenceStat(network.transform,"Our agents abroad",ProvinceCampaign.Assigned.ToString("N0"),0,1,"Agents assigned to provincial networks beyond Constantinople.");
        IntelligenceStat(network.transform,"Enemy operations delay",PlayerCount.Days(CouncilActions.Int("iEnemyDelay")),1,0,"Days of delay secured against Ottoman operations.");
        IntelligenceStat(network.transform,"Secrets",CouncilActions.Int("iSecrets").ToString("N0"),0,2,"Knowledge available for research and covert operations.");
        // Do not read the hidden enemy count below intelligence level VIII.
        string enemySpies=agents>=8?CouncilActions.Int("iTurkSpies").ToString("N0"):"?";
        var spies=IntelligenceStat(network.transform,"Enemy spies in the City",enemySpies,1,1,"Ottoman infiltrators in the City. Revealed when you have 8 agents in the Ottoman camp.");spies.name="Enemy spies summary";
        string alertHint="Higher alert increases the risk of losing an agent on most camp operations. Alert falls by 1–10 percentage points per turn."+(EspionageSystem.AlertFloor>0?" It cannot fall below "+EspionageSystem.AlertFloor+"% after the failed assassination attempt.":"");
        var alert=IntelligenceStat(network.transform,"Ottoman camp alert",EspionageSystem.Alert+"%",1,2,alertHint);
        if(EspionageSystem.Alert>=50)alert.GetComponentInChildren<TMP_Text>().color=new Color(1f,.65f,.49f);

        var reports=IntelligenceButton(desk.transform,"Reports",new Vector2(.025f,.63f),new Vector2(.23f,.705f),()=>IntelligenceMenu(false));
        reports.name="Intelligence reports tab";
        var orders=IntelligenceButton(desk.transform,"Operations",new Vector2(.24f,.63f),new Vector2(.46f,.705f),()=>IntelligenceMenu(true));
        orders.name="Intelligence operations tab";
        var selected=operations?orders:reports;selected.interactable=false;var selectionColours=selected.colors;selectionColours.disabledColor=new Color(.72f,.58f,.34f);selected.colors=selectionColours;
        if(operations){
            CouncilMusic.Intrigue(screen);
            var paymentLabel=IntelligenceText(desk.transform,"PAY WITH",new Vector2(.46f,.63f),new Vector2(.59f,.705f),18);
            paymentLabel.alignment=TextAlignmentOptions.Center;
            var gold=IntelligenceButton(desk.transform,"1,000 gold",new Vector2(.59f,.63f),new Vector2(.79f,.705f),()=>{paySecret=false;IntelligenceMenu(true);});gold.name="Spy payment gold";
            var secrets=IntelligenceButton(desk.transform,"1 secret",new Vector2(.80f,.63f),new Vector2(1,.705f),()=>{paySecret=true;IntelligenceMenu(true);});secrets.name="Spy payment secrets";var payment=paySecret?secrets:gold;var paymentColours=payment.colors;paymentColours.normalColor=new Color(.72f,.58f,.34f);paymentColours.selectedColor=paymentColours.normalColor;payment.colors=paymentColours;
            IntelligenceOperations(desk.transform);
        }else{
            IntelligenceLedger(desk.transform,agents);
        }
        IntelligenceButton(desk,"War Beyond the Walls",new Vector2(.025f,.02f),new Vector2(.45f,.085f),()=>WarTheatreUI.Show("Spies and intelligence",Spies));
        IntelligenceButton(desk,"Specialists",new Vector2(.46f,.02f),new Vector2(.69f,.085f),Specialists);
        IntelligenceButton(desk,"Return",new Vector2(.70f,.02f),new Vector2(.975f,.085f),()=>ControlSingleton.Instance.GoBack());
        notice.rectTransform.anchorMin=new Vector2(.50f,.02f);notice.rectTransform.anchorMax=new Vector2(.77f,.09f);
    }

    private GameObject IntelligenceStat(Transform parent,string title,string value,int column,int row,string hint)
    {
        float left=.015f+column*.5f,top=.98f-row*.325f;
        var box=CampaignHUD.Panel(parent,title,new Vector2(left,top-.30f),new Vector2(left+.47f,top));ImperialTheme.Panel(box,false);
        box.GetComponent<Image>().color = column == 0 ? new Color32(47, 83, 109, 255) : new Color32(72, 39, 49, 255);
        var label=IntelligenceText(box.transform,title+" · "+value,new Vector2(.035f,.05f),new Vector2(.965f,.95f),21);label.alignment=TextAlignmentOptions.Center;
        box.AddComponent<CampaignChoiceTooltip>().Hint=hint;return box;
    }

    private void IntelligenceLedger(Transform parent,int agents)
    {
        var ledger=CampaignHUD.Panel(parent,"Intelligence ledger",new Vector2(.025f,.10f),new Vector2(.975f,.61f));
        ImperialTheme.Panel(ledger,false);
        string[] tiers={"I","II","III","IV","V","VI","VII","VIII","IX","X"};
        var detail=CampaignHUD.Panel(ledger.transform,"Selected intelligence report",new Vector2(.49f,.02f),new Vector2(.98f,.98f));ImperialTheme.Panel(detail,false);
        System.Action<int> select=null;
        select=(i)=>{
            foreach(Transform child in detail.transform){child.gameObject.SetActive(false);Destroy(child.gameObject);}
            bool known=agents>i;
            if(!known){
                IntelligenceText(detail.transform,EspionageSystem.IntelligenceLabels[i],new Vector2(.05f,.72f),new Vector2(.95f,.91f),25, TextAlignmentOptions.Center).color=ImperialTheme.Gold;
                var source=IntelligenceText(detail.transform,"<i>"+EspionageSystem.Source(i)+"</i>",new Vector2(.07f,.40f),new Vector2(.93f,.72f),22, TextAlignmentOptions.Center);
                source.color=new Color(.74f,.82f,.86f);
                IntelligenceText(detail.transform,EspionageSystem.Locked(i),new Vector2(.04f,.16f),new Vector2(.96f,.37f),23, TextAlignmentOptions.Center).color=new Color(1f,.83f,.44f);
                return;
            }
            if(i==0){IntelligenceArmyReport(detail.transform);return;}
            IntelligenceText(detail.transform,EspionageSystem.IntelligenceLabels[i],new Vector2(.05f,.82f),new Vector2(.95f,.97f),25).color=ImperialTheme.Gold;
            var report=IntelligenceText(detail.transform,EspionageSystem.IntelligenceValue(i),new Vector2(.05f,.20f),new Vector2(.95f,.80f),23);
            report.alignment=TextAlignmentOptions.TopLeft;
            if(i==5){
                var badge=IntelligenceButton(detail.transform,"I · Detailed intelligence",new Vector2(.04f,.025f),new Vector2(.96f,.18f),()=>EnemyTroops(Spies));
                CampaignChoiceTooltip.Attach(badge,"Six camp agents reveal guns, prisoners, forced labour, raids, and the risk disclosed in surrender terms. Click for the Ottoman field army.");
            }
            if(i==9){var attempt=IntelligenceButton(detail.transform,"Review attempt",new Vector2(.04f,.025f),new Vector2(.96f,.18f),ReviewAssassination);attempt.name="Intelligence assassination";}
        };
        for(int i=0;i<10;i++){int tier=i;float top=.985f-i*.097f;
            var button=IntelligenceButton(ledger.transform,"",new Vector2(.015f,top-.09f),new Vector2(.475f,top),()=>select(tier));
            button.GetComponentInChildren<TMP_Text>().gameObject.SetActive(false);
            var numeral=IntelligenceText(button.transform,tiers[i],new Vector2(.035f,.06f),new Vector2(.14f,.94f),18);
            var name=IntelligenceText(button.transform,EspionageSystem.IntelligenceLabels[i],new Vector2(.16f,.06f),new Vector2(.965f,.94f),18);name.alignment=TextAlignmentOptions.Center;name.fontSizeMin=14;name.enableWordWrapping=false;
            if(agents<=i){numeral.color=name.color=new Color(.61f,.59f,.54f);}
            var hint=button.gameObject.AddComponent<CampaignChoiceTooltip>();
            hint.Hint="<i>"+EspionageSystem.Source(i)+"</i>";
            button.onClick.AddListener(()=>hint.OnPointerExit(null));
            button.name="Select intelligence report "+i;
        }
        select(0);
    }

    void IntelligenceArmyReport(Transform panel)
    {
        IntelligenceText(panel,"OTTOMAN FIELD ARMY",new Vector2(.05f,.87f),new Vector2(.95f,.97f),23).color=ImperialTheme.Gold;
        IntelligenceText(panel,"Reported strength",new Vector2(.05f,.72f),new Vector2(.65f,.85f),22);
        var total=IntelligenceText(panel,EspionageSystem.IntelligenceValue(0),new Vector2(.67f,.72f),new Vector2(.95f,.85f),31);
        total.alignment=TextAlignmentOptions.MidlineRight;
        for(int i=0;i<OttomanFormations.Groups.Length;i++)
        {
            float top=.69f-i*.118f;
            var row=CampaignHUD.Panel(panel,OttomanFormations.Groups[i],new Vector2(.045f,top-.105f),new Vector2(.955f,top));
            row.GetComponent<Image>().color=ImperialTheme.Surface;
            var name=IntelligenceText(row.transform,OttomanFormations.Groups[i],new Vector2(.035f,.06f),new Vector2(.70f,.94f),20);
            name.alignment=TextAlignmentOptions.MidlineLeft;name.enableWordWrapping=false;
            var count=IntelligenceText(row.transform,OttomanFormations.GroupCount(i).ToString("N0"),new Vector2(.72f,.06f),new Vector2(.965f,.94f),22);
            count.alignment=TextAlignmentOptions.MidlineRight;count.enableWordWrapping=false;
        }
        var button=IntelligenceButton(panel,"Detailed report",new Vector2(.05f,.045f),new Vector2(.95f,.165f),()=>EnemyTroops(Spies));
        button.name="Intelligence troop details";
    }

    private void IntelligenceOperations(Transform parent)
    {
        var area=CampaignHUD.Panel(parent,"Spy operations",new Vector2(.025f,.10f),new Vector2(.975f,.61f));
        area.GetComponent<Image>().color=Color.clear;area.GetComponent<Image>().raycastTarget=false;
        for(int i=0;i<CouncilActions.SpyOrders.Length;i++){
            int mission=i;float left=i%2*.51f,top=1-i/2*.335f;
            string reason=SpyMissionUnavailable(i);
            var card=IntelligenceButton(area.transform,"",new Vector2(left,top-.32f),new Vector2(left+.49f,top),()=>{if(mission==5)ReviewDisruption();else ReviewSpyMission(mission);});
            card.interactable=reason==null;card.name="Review spy mission "+i;
            IntelligenceText(card.transform,CouncilActions.SpyOrders[i],new Vector2(.04f,.68f),new Vector2(.96f,.96f),23);
            IntelligenceText(card.transform,CouncilActions.SpyEffects[i],new Vector2(.04f,.34f),new Vector2(.96f,.67f),20);
            string terms=(paySecret?"1 secret":"1,000 gold")+" · Agent risk "+EspionageSystem.LossChance(i).ToString("0")+"%";
            if(i!=3)terms+=" · Alert +"+EspionageSystem.AlertGain[i];
            IntelligenceText(card.transform,reason??terms,new Vector2(.04f,.04f),new Vector2(.96f,.33f),18);

        }
    }

    private string SpyMissionUnavailable(int mission)
    {
        if(mission!=0&&CouncilActions.Int("iSpies")<1)return "Recruit an agent first";
        if(paySecret?CouncilActions.Int("iSecrets")<1:CouncilActions.Int("iMoney")<1000)return paySecret?"Requires 1 secret":"Requires 1,000 gold";
        if(mission==1&&CouncilActions.Int("iTurkCannons")==0||mission==2&&SharedProvisions.Stock(SharedProvisions.Camp)<=0||mission==3&&CouncilActions.Int("iTurkSpies")==0)return "No targets remain";
        return null;
    }

    private void ReviewSpyMission(int mission)
    {
        bool useSecret=paySecret;
        Open(CouncilActions.SpyOrders[mission],EspionageSystem.Descriptions[mission]);
        CouncilMusic.Intrigue(screen);
        ControlSingleton.Instance.ReturnAction=()=>IntelligenceMenu(true);
        var scroll=body.parent.GetComponent<ScrollRect>();
        if(scroll.verticalScrollbar!=null)scroll.verticalScrollbar.gameObject.SetActive(false);
        body.parent.gameObject.SetActive(false);
        var review=CampaignHUD.Panel(screen.transform,"Spy mission review",new Vector2(.10f,.24f),new Vector2(.90f,.77f));
        ImperialTheme.Panel(review,false);
        IntelligenceText(review.transform,"EXPECTED EFFECT",new Vector2(.04f,.82f),new Vector2(.96f,.96f),24);
        IntelligenceText(review.transform,CouncilActions.SpyEffects[mission],new Vector2(.04f,.57f),new Vector2(.96f,.82f),28);
        IntelligenceText(review.transform,"Cost: "+(useSecret?"1 secret":"1,000 gold"),new Vector2(.04f,.40f),new Vector2(.96f,.56f),25);
        IntelligenceText(review.transform,"Risk of losing an agent: "+EspionageSystem.LossChance(mission).ToString("0")+"%\nCamp alert: "+(mission==3?"unchanged":"+"+EspionageSystem.AlertGain[mission]+" points")+". Higher alert increases the risk of future missions.",new Vector2(.04f,.09f),new Vector2(.96f,.39f),23);
        bool submitted=false;
        var cancel=IntelligenceButton(screen.transform,"Cancel",new Vector2(.10f,.115f),new Vector2(.46f,.205f),()=>IntelligenceMenu(true));cancel.name="Cancel spy mission";
        var confirm=IntelligenceButton(screen.transform,"Confirm operation",new Vector2(.54f,.115f),new Vector2(.90f,.205f),()=>{
            if(submitted)return;
            bool ok=CouncilActions.SpyMission(mission,useSecret,out var report);
            if(ok)submitted=true;
            Finish(ok,report);
        });TurnActionButton.Mark(confirm);confirm.name="Confirm spy mission "+mission;confirm.interactable=SpyMissionUnavailable(mission)==null;
    }

    private TMP_Text IntelligenceText(Transform parent,string text,Vector2 min,Vector2 max,float size,TextAlignmentOptions alignment=TextAlignmentOptions.MidlineLeft)
    {
        var label=CampaignHUD.Label(parent,text,min,max,size);label.alignment=alignment;
        label.enableAutoSizing=true;label.fontSizeMin=Mathf.Min(18,size);label.fontSizeMax=size;label.raycastTarget=false;
        return label;
    }

    private Button IntelligenceButton(Transform parent,string text,Vector2 min,Vector2 max,UnityEngine.Events.UnityAction action)
    {
        var button=CampaignHUD.MakeButton(parent,text,min,max,action);ImperialTheme.Button(button);return button;
    }
}
