using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public sealed class CouncilDesk : MonoBehaviour
{
    CouncilArtwork scroll,focus,chart,guest;
    CanvasGroup quotation;
    float nextCheck,visitAfter;
    int load=-1;
    int active=-1,shownDay,lastFocus=-2;
    string campaign;
    bool heard;
    static readonly int[] priority={0,2,1};
    static readonly string[] keys={"iCounselWalls","iCounselSea","iCounselFood"};
    static readonly string[] warnings={
        "The men will hold, Majesty. Of that I have little doubt. It is the walls I am no longer certain of.",
        "I have spent the morning looking for a way through, Majesty. There is none. Constantinople is surrounded.",
        "I have counted the grain twice, Majesty. I had rather hoped that one of my clerks had made a mistake. We have less than a fortnight.",
        "There is nothing left to count, Majesty. This morning the clerks brought me an empty book."};
    static readonly string[] notes={
        "Giustiniani came to see me this evening. He expressed grave doubts concerning the endurance of the walls.",
        "Diedo has confirmed our fears. The enemy has closed the sea to us. Constantinople is surrounded.",
        "Notaras brought me the accounts of the imperial granaries. Our provisions will scarcely last another fortnight.",
        "Notaras brought me the accounts of the imperial granaries. There was nothing left to count."};
    CouncilArtwork Art(string name,params int[] pts){
        var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(CouncilArtwork));
        go.transform.SetParent(transform,false);
        var a=go.GetComponent<CouncilArtwork>();var r=a.rectTransform;
        r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;
        if(pts.Length>0){
            a.path=new Vector2[pts.Length/2];
            for(int i=0;i<a.path.Length;i++)a.path[i]=new Vector2(pts[2*i],pts[2*i+1]);
        }
        a.raycastTarget=false;return a;
    }
    CouncilTouch Touch(CouncilArtwork a,System.Action click,string hint){
        a.raycastTarget=true;
        var t=a.gameObject.AddComponent<CouncilTouch>();t.art=a;t.click=click;
        var pin=new GameObject("Tooltip anchor",typeof(RectTransform)).GetComponent<RectTransform>();
        pin.SetParent(a.transform,false);
        pin.anchorMin=pin.anchorMax=a==guest?new Vector2(.5f,.39f):a==focus?new Vector2(.27f,.37f):a==scroll?new Vector2(.68f,.36f):new Vector2(.16f,.295f);
        pin.sizeDelta=Vector2.zero;pin.anchoredPosition=Vector2.zero;
        t.tip=pin.gameObject.AddComponent<CampaignChoiceTooltip>();t.tip.Hint=hint;
        if(a==scroll)t.tip.MaxWidth=260;
        return t;
    }
    public void Bind(GameObject panel){
        quotation=panel.AddComponent<CanvasGroup>();
        panel.GetComponent<Image>().raycastTarget=false;
        panel.GetComponentInChildren<CouncilQuoteView>(true).GetComponent<TMPro.TMP_Text>().raycastTarget=false;
        var close=CampaignHUD.MakeButton(panel.transform,"X",Vector2.one,Vector2.one,()=>ShowQuotation(false));
        close.name="Close wisdom";
        var corner=(RectTransform)close.transform;
        corner.pivot=Vector2.one;corner.sizeDelta=new Vector2(32,32);corner.anchoredPosition=new Vector2(-9,-9);
        close.GetComponent<Image>().color=new Color(.085f,.065f,.045f,.95f);
        close.GetComponentInChildren<TMPro.TMP_Text>().color=ImperialTheme.Gold;
        CampaignChoiceTooltip.Attach(close,"Close · Select the Gospel inscription to read again.");
        ShowQuotation(false);
        guest=Art("Visitor by the window");guest.texture=CouncilArtwork.Load("Visitors");
        Touch(guest,null,null).dwell=Acknowledge;guest.gameObject.SetActive(false);
        chart=Art("Imperial siege chart");chart.texture=CouncilArtwork.Load("Miniatures");chart.chart=true;chart.enabled=false;
        scroll=Art("Rolled chart",826,716,838,708,850,711,1060,750,1072,760,1070,779,1059,786,839,742,828,734);
        Touch(scroll,Toggle,"Unroll the small siege chart");
        var miniature=Art("Small siege chart",735,720,820,710,825,741,1048,790,1016,842,755,818);
        Touch(miniature,()=>DefenceMap.Open(),"The Defence of Constantinople");
        focus=Art("Illuminated siege focus",264,805,388,797,467,917,327,934);
        focus.texture=CouncilArtwork.Load("Pages");focus.color=new Color(.9f,.76f,.61f);
        Touch(focus,null,null);
        var verse=Art("Gospel inscription",136,941,210,930,278,932,293,969,224,971,149,983);
        verse.inscription=true;
        verse.raycastTarget=true;
        verse.texture=CouncilArtwork.Load("GospelInk");
        var inscription=verse.gameObject.AddComponent<CouncilTouch>();
        inscription.art=verse;
        inscription.click=ToggleQuotation;
        focus.enabled=false;scroll.gameObject.SetActive(false);
        nextCheck=Time.unscaledTime+.25f;
    }
    void ToggleQuotation(){
        if(!quotation || !ClearView())return;
        ShowQuotation(quotation.alpha==0);
    }
    void ShowQuotation(bool show){
        quotation.alpha=show?1:0;
        quotation.blocksRaycasts=quotation.interactable=show;
        if(show)quotation.GetComponentInChildren<CouncilQuoteView>().Refresh();
        else {
            var tooltip=quotation.GetComponentInChildren<CampaignChoiceTooltip>(true);
            if(tooltip)tooltip.OnPointerExit(null);
        }
    }
    void Toggle(){
        if(!VariableSingleton.HasSiegeStarted())return;
        VariableSingleton.SetInt("iCouncilCleanChart",chart.enabled?1:0);
        Refresh();
        var tip=scroll.GetComponent<CouncilTouch>().tip;tip.OnPointerEnter(null);
    }
    void Refresh(){
        if(!VariableSingleton.IsInitialized||!quotation)return;
        int f=DailyLifeEvents.I("iFocus",-1);
        if(f!=lastFocus){
            lastFocus=f;focus.enabled=focus.texture!=null;
            int k=f<0||f>4?5:f;
            focus.uvRect=new Rect(k%3/3f+.005f,k>=3?.014f:.531f,.323f,k>=3?.49f:.46f);
            focus.GetComponentInChildren<CampaignChoiceTooltip>(true).Hint=k==5?null:FocusIcon.Names[k];
            focus.raycastTarget=k!=5;
        }
        bool siege=VariableSingleton.HasSiegeStarted();
        scroll.gameObject.SetActive(siege);
        bool show=siege&&VariableSingleton.CouncilValue("iCouncilCleanChart")==0;
        chart.enabled=show;
        scroll.GetComponentInChildren<CampaignChoiceTooltip>(true).Hint=show?"Roll up the siege chart":"Unroll the siege chart";
        if(show){
            var wall=VariableSingleton.Instance.EnduringWall.GetCodeName();
            int line=wall=="OuterWall"?0:wall=="MiddleWall"?1:2;
            int days=VariableSingleton.SiegeDay,damage=VariableSingleton.CouncilValue("iCouncilDamage"),block=SiegeTreasury.Blockade;
            bool tower=VariableSingleton.GetBoolVariable("bSiegeTower"),ram=VariableSingleton.GetBoolVariable("bBatteringRam");
            float ramp=VariableSingleton.GetFloatVariable("fSiegeRamp");
            if(chart.days!=days||chart.damage!=damage||chart.blockade!=block||chart.line!=line||chart.tower!=tower||chart.ram!=ram||chart.ramp!=ramp){
                chart.days=days;chart.damage=damage;chart.blockade=block;chart.line=line;chart.tower=tower;chart.ram=ram;chart.ramp=ramp;
                chart.SetVerticesDirty();
            }
        }
        if(!siege||campaign!=SaveGames.CampaignId||load!=VariableSingleton.CouncilLoad){Dismiss();campaign=SaveGames.CampaignId;load=VariableSingleton.CouncilLoad;}
        if(siege&&guest.texture&&ClearView()&&Time.unscaledTime>=visitAfter)Visit();
    }
    static bool ClearView()=>!DecisionJournal.IsOpen&&(!CampaignHUD.Instance||!CampaignHUD.Instance.HasModal);
    static bool Eligible(int i){
        var wall=VariableSingleton.Instance.EnduringWall;
        return GardenConversations.Available(i)&&!wall.CityLost &&
            (i==0?wall.GetHealth()<.40f:i==2?SharedProvisions.CityDays<14:SiegeTreasury.Blockade==100);
    }
    // Zero = unpresented. A positive siege day starts the three-day window.
    // Negative values close a visit permanently (-1 heard, -2 expired).
    void Visit(){
        int day=VariableSingleton.SiegeDay;
        if(heard&&shownDay==day&&active>=0&&Eligible(active))return;
        int best=-1;
        foreach(int i in priority){
            int stamp=VariableSingleton.CouncilValue(keys[i]);
            if(stamp<0)continue;
            if(!Eligible(i)||stamp>0&&day-stamp>=3){
                if(stamp>0)VariableSingleton.SetInt(keys[i],-2);
                continue;
            }
            if(best<0)best=i;
        }
        if(best==active&&!heard)return;
        Dismiss();
        if(best<0)return;
        active=best;shownDay=day;
        if(VariableSingleton.CouncilValue(keys[active])==0)VariableSingleton.SetInt(keys[active],day);
        guest.visitor=active;guest.X=active==0?810:active==1?210:230;
        guest.Y=194;guest.color=new Color(.91f,.8f,.75f);
        guest.gameObject.SetActive(true);guest.SetVerticesDirty();
    }
    void Dismiss(){
        active=-1;heard=false;
        if(guest){guest.gameObject.SetActive(false);guest.GetComponentInChildren<CampaignChoiceTooltip>(true).Hint=null;}
    }
    void Acknowledge(){
        if(active<0||heard||load!=VariableSingleton.CouncilLoad||!ClearView()||!VariableSingleton.HasSiegeStarted()||!Eligible(active))return;
        int n=active==2&&SharedProvisions.CityDays<=0?3:active;
        var tip=guest.GetComponentInChildren<CampaignChoiceTooltip>(true);
        tip.Hint=CourtRoster.Names[active]+"\n“"+warnings[n]+"”";tip.OnPointerEnter(null);
        DecisionJournal.Record("counsel_"+active,CourtRoster.Names[active],notes[n]);
        VariableSingleton.SetInt(keys[active],-1);heard=true;shownDay=VariableSingleton.SiegeDay;
    }
    void OnDisable(){Dismiss();if(quotation)ShowQuotation(false);}
    void OnEnable(){visitAfter=Time.unscaledTime+.2f;nextCheck=0;}
    void Update(){
        if(!quotation)return;
        if(Time.unscaledTime>=nextCheck){nextCheck=Time.unscaledTime+.35f;Refresh();}
    }
}

public sealed class CouncilTouch:MonoBehaviour,IPointerEnterHandler,IPointerExitHandler,IPointerClickHandler
{
    public System.Action click,dwell;
    public CouncilArtwork art;
    public CampaignChoiceTooltip tip;
    float due;
    public void OnPointerEnter(PointerEventData e){if(tip)tip.OnPointerEnter(e);art.lit=true;art.SetVerticesDirty();due=Time.unscaledTime+.45f;}
    public void OnPointerExit(PointerEventData e){if(tip)tip.OnPointerExit(e);due=0;art.lit=false;art.SetVerticesDirty();}
    public void OnPointerClick(PointerEventData e){if(e.button==PointerEventData.InputButton.Left)click?.Invoke();}
    void Update(){if(due>0&&Time.unscaledTime>=due){due=0;dwell?.Invoke();}}
    void OnDisable(){due=0;if(art){art.lit=false;art.SetVerticesDirty();}}
}
