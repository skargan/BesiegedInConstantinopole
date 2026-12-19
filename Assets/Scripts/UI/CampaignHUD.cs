using UnityEngine;

using UnityEngine.UI;

using UnityEngine.SceneManagement;

using TMPro;
using System.Linq;
using System.Text.RegularExpressions;



// Shared campaign status and modal screens. The existing phase components own the turn flow.

public partial class CampaignHUD : MonoBehaviour

{

    public static int EnduranceDays=>DailyLifeEvents.I("iWinterSiege")>0?240:165;
    static string SiegeOutlasted => "After "+EnduranceDays+" days, the Ottoman siege collapses. Constantinople endures.";
    const string InfantryExhausted = "The Ottoman infantry is spent. The Sultan lifts the siege.";

    public static CampaignHUD Instance { get; private set; }

    private Canvas canvas;

    private TMP_Text status;



    private Button back;

    public bool HasModal => modal != null;
    internal void MarkConflictReport(){ if(modal!=null)CouncilMusic.Conflict(modal); }

    private GameObject modal;

    private GameObject pausedReport;
    private GameObject pausedMap;

    public void PauseMap(GameObject map)
    {
        if (ended || FinalStand.Active || guideOpen || pausedMap != null) return;
        TogglePause();
        if (modal == null || modal.name != "Campaign Modal") return;
        pausedMap = map;
        map.SetActive(false);
    }

    private bool ended;
    public bool HasEnded => ended;



    private void Awake()

    {

        Instance = this;

        var root = new GameObject("Campaign HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));

        root.transform.SetParent(transform, false);

        canvas = root.GetComponent<Canvas>();

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        canvas.sortingOrder = 100;

        var scaler = root.GetComponent<CanvasScaler>();

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;

        scaler.referenceResolution = new Vector2(1600, 900);

        scaler.matchWidthOrHeight = 0.5f;

        var bar = Panel(root.transform, "Campaign Status", new Vector2(0, .88f), Vector2.one);

        ImperialTheme.Panel(bar);

        status = Label(bar.transform, "", new Vector2(.889f,.33f), new Vector2(.988f,.56f), 19);
        status.alignment=TextAlignmentOptions.Center;status.enableAutoSizing=true;status.fontSizeMin=15;status.fontSizeMax=19;status.enableWordWrapping=false;
        CampaignStatusStrip.Create(bar.transform);
        back=MakeButton(bar.transform,"Return",new Vector2(.889f,.065f),new Vector2(.988f,.30f),()=>{
            var control=ControlSingleton.Instance;
            if(control.ReturnAction!=null&&control.ImperialCouncilShortcut!=null)control.ImperialCouncilShortcut();
            else control.GoBack();
        });
        var menu=MakeButton(bar.transform,"Campaign menu",new Vector2(.889f,.60f),new Vector2(.988f,.95f),TogglePause);
        foreach(var control in new[]{back,menu}) {
            ImperialTheme.Button(control);
            var label=control.GetComponentInChildren<TMP_Text>();label.fontSizeMin=14;label.fontSizeMax=19;label.margin=new Vector4(6,0,6,0);
        }

    }



    private void Start() { CheckEnding(); }

    private void Update()

    {

        if (!VariableSingleton.IsInitialized) return;

        back.gameObject.SetActive(ControlSingleton.Instance != null && ControlSingleton.Instance.CanGoBack && !ControlSingleton.Instance.SuppressHudBack && !HasModal);
        if(back.gameObject.activeSelf)
        {
            var control=ControlSingleton.Instance;
            back.GetComponentInChildren<TMP_Text>().text=control.ReturnAction!=null&&control.ImperialCouncilShortcut!=null?"Imperial Council":"Return";
        }

        CheckCouncilGuide();
        status.text = VariableSingleton.GetDate().ToString("d MMM yyyy");


    }



    public void CheckEnding()

    {

        if (ended || !VariableSingleton.IsInitialized) return;

        string reason = null;

        if(MehmedAssassination.Victory) reason="Mehmed is dead. The Ottoman commanders abandon the siege. Constantinople endures.";
        else if(CouncilActions.Int("iSurrenderEnding")>0) reason=SurrenderTerms.EndingText;
        else if (VariableSingleton.Instance.EnduringWall.CityLost && DailyLifeEvents.I("iDeposed")==0)
        {
            if(VariableSingleton.CompletedSiegeDays>=EnduranceDays&&FinalStand.Stage==0) reason=SiegeOutlasted;
            else {
                if(FinalStand.Stage==0){FinalStand.Begin();if(FinalStand.Active)SaveGames.Checkpoint();}
                if(FinalStand.Active){ShowStand();return;}
                reason=FinalStand.Description;
            }
        }

        else if (VariableSingleton.GetFloatVariable("fHealth") <= 0) reason = DailyLifeEvents.I("iMoatRescueFatal")==1 ? "The Emperor died with honour in the battle to save the prisoners at the moat." : DailyLifeEvents.I("iLifeShahPoisonFatal")==1 ? "The Emperor dies after Shaherezade poisons his evening wine." : DailyLifeEvents.I("iCombatAssassinationFatal")==1 ? "Assassinated in the palace. The Emperor dies of wounds sustained fighting his attacker." : DailyLifeEvents.I("iLifePoisonEnding")==1 ? "Assassinated by poison. The Emperor dies after eating a poisoned loaf." : "The Emperor has died.";

        else if (VariableSingleton.GetFloatVariable("fTroopRep") <= 0) reason = "Your army has lost the will to defend the city.";

        else if (VariableSingleton.GetFloatVariable("fPeopleRep") <= 0) reason = "The people have lost faith in your rule.";

        else if (VariableSingleton.GetFloatVariable("fNobleRep") <= 0) reason = "The nobility has withdrawn its support.";

        else if (VariableSingleton.GetFloatVariable("fPriestRep") <= 0) reason = "The Church has turned against your rule.";

        else if (OttomanFormations.Foot == 0) reason = InfantryExhausted;

        else if (VariableSingleton.CompletedSiegeDays >= EnduranceDays) reason = SiegeOutlasted;

        if(!MehmedAssassination.Victory && VariableSingleton.GetIntVariable("iDeposed")>0)reason="Giovanni has seized the imperial throne. Your reign ends; the defence continues under another emperor.";
        if (reason == null) return;

        if(!SaveGames.Terminal && (FinalStand.Won || MehmedAssassination.Victory || reason==InfantryExhausted || reason==SiegeOutlasted)) { PreparationCampaign.HonourVictory(); Achievements.Unlock(0); Achievements.Victory(); }
        bool ionianVictory=FinalStand.Won || MehmedAssassination.Victory || reason==InfantryExhausted || reason==SiegeOutlasted;
        bool ordinaryVictory=reason==InfantryExhausted || reason==SiegeOutlasted;
        if(FinalStand.Stage<4)reason+=IonianDiplomacy.EndingReflection(ionianVictory);
        if(!SaveGames.Terminal)Achievements.CampaignEnded();
        string title=FinalStand.Stage>=4?FinalStand.Title:"Campaign ended";
        string summary="Siege days survived: "+VariableSingleton.CompletedSiegeDays;
        bool reflection=FinalStand.Stage==4&&DailyLifeEvents.I("iFinalStandFlight")==0&&DailyLifeEvents.I("iFinalStandLastWave")>0;
        string outcome=FinalStand.Stage>=4?FinalStand.Description:reason;
        if(reflection)outcome+="\n\nDid you save Constantinople?";
        outcome+=FinalStand.Reckoning(ionianVictory);
        if(!SaveGames.Terminal)SaveGames.End(title,outcome);
        ended = true;
        if (FinalStand.Stage < 4) CouncilMusic.Silence(6f);
        CouncilMusic.Finale(gameObject);

        string headline=FinalStand.Stage>=4?reason.Split('\n')[0]:reason;
        ShowModal(title, headline+"\n\n"+summary, false, ordinaryVictory, outcome);

    }



    public void TogglePause()

    {

        if(DirectorReview.Active){DirectorReview.Home();return;}
        if (ended || FinalStand.Active || guideOpen) return;

        if (modal != null && modal.name == "Campaign Modal")

        {

            Destroy(modal); modal = pausedReport; pausedReport = null;

            if (modal != null) modal.SetActive(true);
            if (pausedMap != null) { pausedMap.SetActive(true); pausedMap = null; }

            return;

        }

        if (modal != null) { pausedReport = modal; pausedReport.SetActive(false); modal = null; }

        ShowPauseMenu();

    }



    public void DismissReport()

    {

        if(modal!=null && !ended && !FinalStand.Active){Destroy(modal);modal=null;}

    }

    public void ShowReport(string title,string body,UnityEngine.Events.UnityAction next,bool dispatch=false)

    {

        if(ended || FinalStand.Active) return;

        if(modal!=null) Destroy(modal);

        modal=Panel(canvas.transform,"Event outcome",Vector2.zero,Vector2.one);

        bool daily=title=="Daily council report";
        if(dispatch || daily)ImperialTheme.Panel(modal);
        var heading=Label(modal.transform,title,new Vector2(.10f,.83f),new Vector2(.90f,.94f),36);
        if(dispatch)heading.color=new Color(.91f,.76f,.47f);

        if(daily){
            var frame=Panel(modal.transform,"Daily council report frame",new Vector2(.095f,.195f),new Vector2(.91f,.815f));
            ImperialTheme.Panel(frame,false);
        }
        var viewport=Panel(modal.transform,"Outcome scroll",new Vector2(.10f,.21f),new Vector2(.88f,.81f));

        viewport.AddComponent<RectMask2D>();

        var text=daily?null:Label(viewport.transform,body,Vector2.zero,Vector2.one,25);
        if(dispatch){
            viewport.GetComponent<Image>().color=ImperialTheme.Surface;
            text.alignment=TextAlignmentOptions.TopLeft;
            text.margin=new Vector4(25,18,24,16);
            text.lineSpacing=10;
        }

        var scroll=viewport.AddComponent<ScrollRect>();scroll.horizontal=false;scroll.vertical=true;scroll.scrollSensitivity=35;

        scroll.viewport=viewport.GetComponent<RectTransform>();
        if(daily){
            scroll.content=DrawDailyCouncilNotices(viewport.transform,body);
        }else{
            scroll.content=text.rectTransform;
            var r=text.rectTransform;
            r.anchorMin=new Vector2(0,1);r.anchorMax=Vector2.one;r.pivot=new Vector2(.5f,1);
            Canvas.ForceUpdateCanvases();
            r.sizeDelta=new Vector2(0,Mathf.Max(scroll.viewport.rect.height,text.GetPreferredValues(body,scroll.viewport.rect.width-(dispatch?49:0),9999).y+(dispatch?48:20)));
            r.anchoredPosition=Vector2.zero;
        }

        AddScrollbar(scroll,modal.transform,new Vector2(.89f,.21f),new Vector2(.90f,.81f));

        MakeButton(modal.transform,"Continue",new Vector2(.34f,.07f),new Vector2(.66f,.16f),next);

    }



    static RectTransform DrawDailyCouncilNotices(Transform viewport,string body)
    {
        var content=new GameObject("Council notices",typeof(RectTransform)).GetComponent<RectTransform>();
        content.SetParent(viewport,false);
        content.anchorMin=new Vector2(0,1);
        content.anchorMax=Vector2.one;
        content.pivot=new Vector2(.5f,1);
        content.anchoredPosition=Vector2.zero;
        var ornament=Resources.Load<Texture2D>("UI/MidnightMosaic/audience-lozenge");
        Canvas.ForceUpdateCanvases();
        float width=((RectTransform)viewport).rect.width-64;
        float offset=18;
        foreach(string entry in Regex.Split(body.Trim(),@"\r?\n[ \t]*\r?\n+").Where(entry=>!string.IsNullOrWhiteSpace(entry))){
            var marker=new GameObject("Council notice ornament",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
            marker.transform.SetParent(content,false);
            marker.texture=ornament;
            marker.raycastTarget=false;
            marker.rectTransform.anchorMin=marker.rectTransform.anchorMax=new Vector2(0,1);
            marker.rectTransform.pivot=new Vector2(0,1);
            marker.rectTransform.sizeDelta=new Vector2(16,16);
            marker.rectTransform.anchoredPosition=new Vector2(18,-offset-5);
            var notice=Label(content,entry.Trim(),new Vector2(0,1),Vector2.one,25);
            notice.alignment=TextAlignmentOptions.TopLeft;
            var rect=notice.rectTransform;
            rect.pivot=new Vector2(.5f,1);
            float height=notice.GetPreferredValues(notice.text,width,9999).y;
            rect.offsetMin=new Vector2(46,-offset-height);
            rect.offsetMax=new Vector2(-18,-offset);
            offset+=height+17;
        }
        content.sizeDelta=new Vector2(0,Mathf.Max(((RectTransform)viewport).rect.height,offset));
        return content;
    }

    public void ShowEventReport(string title,EventDecisionHistory.Outcome outcome,UnityEngine.Events.UnityAction next)
    {
        if(ended || FinalStand.Active)return;
        if(modal!=null){modal.SetActive(false);Destroy(modal);}
        modal=Panel(canvas.transform,"Event outcome",Vector2.zero,Vector2.one);
        ImperialTheme.Panel(modal);
        var tablet=Panel(modal.transform,"Outcome title",new Vector2(.03f,.867f),new Vector2(.97f,.987f));
        ImperialTheme.Panel(tablet,false);
        Label(tablet.transform,title,new Vector2(.018f,.05f),new Vector2(.98f,.95f),32).alignment=TextAlignmentOptions.Center;
        if(!string.IsNullOrEmpty(outcome.verdict))
        {
            var plaque=Panel(modal.transform,"Outcome seal",new Vector2(.36f,.802f),new Vector2(.64f,.888f));
            ImperialTheme.Panel(plaque,false);
            var verdict=Label(plaque.transform,outcome.verdict=="Succeeded"?"Success":outcome.verdict,Vector2.zero,Vector2.one,42);
            verdict.alignment=TextAlignmentOptions.Center;
            verdict.fontStyle=FontStyles.Bold;
            verdict.characterSpacing=3;
            verdict.color=outcome.verdict=="Succeeded"?new Color(.65f,.82f,.66f):new Color(.94f,.65f,.60f);
        }

        string story=(string.IsNullOrEmpty(outcome.order)?"":"<i>"+outcome.order+"</i>\n\n")+outcome.narrative;
        bool hasChanges=!string.IsNullOrWhiteSpace(outcome.changes);
        if(!string.IsNullOrEmpty(outcome.artwork))
        {
            EventCardArt.Refresh(modal.transform,outcome.artwork,story);
            var art=modal.transform.Find("Event artwork") as RectTransform;
            if(art!=null)
            {
                art.anchorMin=new Vector2(.03f,.20f);
                art.anchorMax=new Vector2(.515f,.85f);
            }
            EventReportPanel("Account of the decision",outcome.narrative,new Vector2(.53f,hasChanges?.48f:.20f),new Vector2(.97f,.85f),false);
            if(hasChanges)EventReportPanel("What changed",outcome.changes,new Vector2(.53f,.18f),new Vector2(.97f,.47f),true);
        }
        else
        {
            EventReportPanel("Account of the decision",story,new Vector2(.075f,.20f),new Vector2(hasChanges?.585f:.925f,.795f),false);
            if(hasChanges)EventReportPanel("What changed",outcome.changes,new Vector2(.595f,.20f),new Vector2(.925f,.795f),true);
        }
        MakeButton(modal.transform,"Continue",new Vector2(.34f,.07f),new Vector2(.66f,.16f),next);
    }

    void EventReportPanel(string name,string body,Vector2 min,Vector2 max,bool showHeading)
    {
        var card=Panel(modal.transform,name,min,max);
        ImperialTheme.Panel(card,false);
        if(showHeading)Label(card.transform,name,new Vector2(.045f,.85f),new Vector2(.95f,.97f),24);
        var viewport=Panel(card.transform,"Outcome scroll",new Vector2(.045f,.035f),new Vector2(.91f,showHeading?.84f:.95f));
        viewport.GetComponent<Image>().color=Color.clear;
        viewport.AddComponent<RectMask2D>();
        var scroll=viewport.AddComponent<ScrollRect>();
        scroll.viewport=(RectTransform)viewport.transform;
        scroll.horizontal=false;scroll.scrollSensitivity=35;scroll.movementType=ScrollRect.MovementType.Clamped;
        Canvas.ForceUpdateCanvases();
        if(showHeading)DrawEventChanges(scroll,body);
        else
        {
            var text=Label(viewport.transform,body,Vector2.zero,Vector2.one,22);
            text.alignment=TextAlignmentOptions.TopLeft;
            var rect=text.rectTransform;
            rect.anchorMin=new Vector2(0,1);rect.anchorMax=Vector2.one;rect.pivot=new Vector2(.5f,1);
            rect.anchoredPosition=Vector2.zero;
            scroll.content=rect;
            rect.sizeDelta=new Vector2(0,Mathf.Max(scroll.viewport.rect.height,text.GetPreferredValues(body,scroll.viewport.rect.width,Mathf.Infinity).y+12));
        }
        AddScrollbar(scroll,card.transform,new Vector2(.925f,.035f),new Vector2(.975f,showHeading?.84f:.95f));
    }

    static void DrawEventChanges(ScrollRect scroll,string body)
    {
        var content=new GameObject("Outcome changes",typeof(RectTransform)).GetComponent<RectTransform>();
        content.SetParent(scroll.viewport,false);
        content.anchorMin=new Vector2(0,1);content.anchorMax=Vector2.one;content.pivot=new Vector2(.5f,1);
        content.anchoredPosition=Vector2.zero;
        var layout=content.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.spacing=5;layout.childControlWidth=true;layout.childControlHeight=true;layout.childForceExpandHeight=false;
        const float rowHeight=44;
        int rows=0;
        void AddRow(string label,string delta,string now)
        {
            var row=Panel(content,"Outcome change",Vector2.zero,Vector2.one);
            row.GetComponent<Image>().color=rows++%2==0?ImperialTheme.Surface:Color.clear;
            row.AddComponent<LayoutElement>().preferredHeight=rowHeight;
            var name=Label(row.transform,label,new Vector2(.025f,.03f),new Vector2(delta==null?.975f:.55f,.97f),21);
            name.alignment=TextAlignmentOptions.MidlineLeft;name.enableAutoSizing=true;name.fontSizeMin=16;name.fontSizeMax=21;
            if(delta==null)return;
            var change=Label(row.transform,delta,new Vector2(.56f,.03f),new Vector2(.765f,.97f),21);
            var total=Label(row.transform,now,new Vector2(.775f,.03f),new Vector2(.975f,.97f),21);
            foreach(var text in new[]{change,total})
            {
                text.alignment=TextAlignmentOptions.MidlineRight;text.enableAutoSizing=true;text.fontSizeMin=15;text.fontSizeMax=21;
            }
        }
        AddRow("", "Change", "Now");
        foreach(string raw in body.Split('\n'))
        {
            string line=raw.Trim();
            if(line.Length==0)continue;
            if(line.StartsWith("Rumeli Recon:") && line.EndsWith("1")){AddRow("Fortress plans secured",null,null);continue;}
            if(line.StartsWith("Rumeli Landmark:")){
                string[] states={"","Rumeli Fortress located","Rumeli Fortress in ruins","Rumeli Fortress captured","Rumeli guns silenced"};
                int end=line.LastIndexOf(' ');
                if(end>=0 && int.TryParse(line.Substring(end+1),out int state) && state>0 && state<states.Length){AddRow(states[state],null,null);continue;}
            }
            int colon=line.IndexOf(':');
            int arrow=line.IndexOf("→",System.StringComparison.Ordinal);
            if(colon<0||arrow<=colon){AddRow(line,null,null);continue;}
            string total=line.Substring(arrow+1).Trim();
            if(total.StartsWith("now ",System.StringComparison.Ordinal))total=total.Substring(4);
            AddRow(line.Substring(0,colon),line.Substring(colon+1,arrow-colon-1).Trim(),total);
        }
        content.sizeDelta=new Vector2(0,Mathf.Max(scroll.viewport.rect.height,rows*(rowHeight+layout.spacing)));
        scroll.content=content;
    }

    public void MarkReportAdvance(string hint)
    {
        if(modal==null)return;
        var button=modal.GetComponentInChildren<Button>();if(button!=null)TurnActionButton.Mark(button,hint);
    }

    private void ShowPauseMenu()
    {
        // Keep the report/ending layout independent of the compact pause menu.
        modal=Panel(canvas.transform,"Campaign pause backdrop",Vector2.zero,Vector2.one);
        modal.name="Campaign Modal";
        modal.GetComponent<Image>().color=new Color(0,.015f,.025f,.82f);
        var card=Panel(modal.transform,"Campaign menu card",new Vector2(.31f,.18f),new Vector2(.69f,.82f));ImperialTheme.Panel(card,false);
        var title=Label(card.transform,"Campaign menu",new Vector2(.10f,.83f),new Vector2(.90f,.95f),34);title.alignment=TextAlignmentOptions.Center;
        var version=Label(card.transform,CouncilUI.BuildLabel,new Vector2(.06f,.025f),new Vector2(.94f,.085f),16);version.alignment=TextAlignmentOptions.Center;version.enableAutoSizing=true;version.fontSizeMin=12;version.fontSizeMax=16;
        var mode=Explanation(card.transform,SaveGames.Ironman?"Ironman · achievements enabled":"Standard campaign · named saves",new Vector2(.08f,.73f),new Vector2(.92f,.83f),21);mode.alignment=TextAlignmentOptions.Center;
        ImperialTheme.Button(MakeButton(card.transform,"Resume",new Vector2(.12f,.59f),new Vector2(.88f,.69f),TogglePause));
        ImperialTheme.Button(MakeButton(card.transform,"Save / load",new Vector2(.12f,.47f),new Vector2(.88f,.57f),()=>SaveMenu.Show(canvas.transform)));
        ImperialTheme.Button(MakeButton(card.transform,"Settings",new Vector2(.12f,.35f),new Vector2(.88f,.45f),()=>AudioSettingsUI.Show(canvas.transform)));
        var testing=MakeButton(card.transform,"Testing Mode",new Vector2(.12f,.23f),new Vector2(.88f,.33f),()=>{TogglePause();AssaultPractice.Show(FindObjectOfType<ManagerUI>(true));});
        ImperialTheme.Button(testing);
        testing.interactable=SaveGames.CanCheckpointCouncil && pausedReport==null && pausedMap==null;
        if(!testing.interactable)CampaignChoiceTooltip.Attach(testing,"Finish the current decision and return to the Council first.");
        ImperialTheme.Button(MakeButton(card.transform,"Return to main menu",new Vector2(.12f,.11f),new Vector2(.88f,.21f),()=>{if(DirectorReview.Active){DirectorReview.Home();return;}if(SaveGames.CanCheckpointCouncil)VariableSingleton.Instance.Save();SceneManager.LoadScene("Menu");}));
    }

    int displayedStand=-1;
    void ShowStand()
    {
        int wave=FinalStand.Stage;
        int screen=FinalStand.Screen;
        bool submitted=false;
        string name="Final stand wave "+wave+" mode "+FinalStand.Mode;
        if(modal!=null && modal.name==name&&displayedStand==screen)return;
        displayedStand=screen;
        if(modal!=null){modal.SetActive(false);Destroy(modal);}
        modal=Panel(canvas.transform,name,Vector2.zero,Vector2.one);
        CouncilMusic.Finale(gameObject);
        ImperialTheme.Panel(modal);
        var frame=Panel(modal.transform,"The square",new Vector2(.025f,.08f),new Vector2(.52f,.92f));
        ImperialTheme.Panel(frame,false);
        var image=new GameObject("Wave illustration",typeof(RectTransform),typeof(RawImage));
        image.transform.SetParent(frame.transform,false);
        var artRect=(RectTransform)image.transform;
        artRect.anchorMin=Vector2.zero;artRect.anchorMax=Vector2.one;
        artRect.offsetMin=new Vector2(12,12);artRect.offsetMax=new Vector2(-12,-12);
        var raw=image.GetComponent<RawImage>();
        raw.texture=Resources.Load<Texture2D>("UI/Endings/"+FinalStand.Artwork);
        raw.raycastTarget=false;
        if(raw.texture!=null){
            var fit=image.AddComponent<AspectRatioFitter>();
            fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent;
            fit.aspectRatio=(float)raw.texture.width/raw.texture.height;
        }
        Label(modal.transform,FinalStand.Chapter,new Vector2(.55f,.88f),new Vector2(.96f,.95f),23);
        Label(modal.transform,FinalStand.Title,new Vector2(.55f,.76f),new Vector2(.97f,.89f),40);
        bool report=FinalStand.Mode==3, pairs=FinalStand.Mode==2;
        float top=report?.15f:FinalStand.Mode==1||pairs?.54f:(FinalStand.Mode==4||FinalStand.Mode==7)?.47f:.39f;
        string body=FinalStand.Description;
        if(report){
        var viewport=Panel(modal.transform,"Campaign outcome scroll",new Vector2(.55f,.19f),new Vector2(.94f,.75f));
        viewport.AddComponent<RectMask2D>();
        var outcome=Label(viewport.transform,body,Vector2.zero,Vector2.one,25);
        var scroll=viewport.AddComponent<ScrollRect>();scroll.horizontal=false;scroll.scrollSensitivity=40;scroll.viewport=viewport.GetComponent<RectTransform>();scroll.content=outcome.rectTransform;
        var r=outcome.rectTransform;r.anchorMin=new Vector2(0,1);r.anchorMax=Vector2.one;r.pivot=new Vector2(.5f,1);
        Canvas.ForceUpdateCanvases();r.sizeDelta=new Vector2(0,Mathf.Max(viewport.GetComponent<RectTransform>().rect.height,outcome.GetPreferredValues(body,viewport.GetComponent<RectTransform>().rect.width,9999).y+20));r.anchoredPosition=Vector2.zero;
        AddScrollbar(scroll,modal.transform,new Vector2(.95f,.19f),new Vector2(.96f,.75f));

        }else{
            var words=Label(modal.transform,body,new Vector2(.55f,top+.01f),new Vector2(.96f,.75f),24);
            words.enableAutoSizing=true;words.fontSizeMin=14;words.fontSizeMax=24;
        }
        int shown=0;
        for(int i=0;i<FinalStand.Options;i++){
            string order=FinalStand.Order(i);
            if(order==null)continue;
            int choice=i;
            float height=FinalStand.Mode==1?.069f:pairs?.08f:.092f;
            float y=top-(pairs?shown/2:shown)*(height+.007f);
            float x=pairs&&shown%2==1?.765f:.55f;
            shown++;
            var button=MakeButton(modal.transform,order,new Vector2(x,y-height),new Vector2(pairs?x+.205f:.97f,y),()=>{
                if(submitted||screen!=FinalStand.Screen||!FinalStand.Resolve(wave,choice))return;
                submitted=true;
                if(FinalStand.Active)SaveGames.Checkpoint();
                CheckEnding();
            });
            ImperialTheme.Button(button);
            var caption=button.GetComponentInChildren<TMP_Text>();
            caption.enableAutoSizing=true;caption.fontSizeMin=13;caption.fontSizeMax=24;
        }
    }

    void ShowEndingWitnesses(string epilogue,bool ordinaryVictory,int index)
    {
        var scenes=FinalStand.WitnessScenes();
        if(index>=scenes.Count){ShowModal("Epilogue",epilogue,false,ordinaryVictory);return;}
        string scene=scenes[index];
        int split=scene.IndexOf("\n\n",System.StringComparison.Ordinal);
        string title=split>=0?scene.Substring(0,split):"A last dispatch";
        string text=split>=0?scene.Substring(split+2):scene;
        ShowModal(title,text,false,ordinaryVictory,followup:()=>ShowEndingWitnesses(epilogue,ordinaryVictory,index+1));
    }

    private void ShowModal(string title, string body, bool resume, bool ordinaryVictory = false, string epilogue=null, System.Action followup=null)

    {

        if (modal != null) Destroy(modal);

        modal = Panel(canvas.transform, "Campaign Modal", Vector2.zero, Vector2.one);

        string artKey=resume?null:ordinaryVictory?"stand-endures":EndingArtwork.Current;
        bool illustrated=!string.IsNullOrEmpty(artKey);
        if(illustrated){
            var frame=Panel(modal.transform,"Ending illustration",new Vector2(.035f,.07f),new Vector2(.50f,.91f));
            ImperialTheme.Panel(frame,false);
            var image=new GameObject("Cause artwork",typeof(RectTransform),typeof(RawImage));image.transform.SetParent(frame.transform,false);
            var rect=(RectTransform)image.transform;rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=new Vector2(10,10);rect.offsetMax=new Vector2(-10,-10);
            var raw=image.GetComponent<RawImage>();raw.texture=Resources.Load<Texture2D>("UI/Endings/"+artKey);raw.raycastTarget=false;
            var fit=image.AddComponent<AspectRatioFitter>();fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent;fit.aspectRatio=(float)raw.texture.width/raw.texture.height;
        }
        Label(modal.transform, title, new Vector2(illustrated?.54f:.12f,.83f), new Vector2(.94f,.96f), 42);

        var viewport=Panel(modal.transform,"Campaign outcome scroll",new Vector2(illustrated?.54f:.12f,.42f),new Vector2(illustrated?.93f:.86f,.82f));
        viewport.AddComponent<RectMask2D>();
        var outcome=Label(viewport.transform,body,Vector2.zero,Vector2.one,25);
        var scroll=viewport.AddComponent<ScrollRect>();scroll.horizontal=false;scroll.scrollSensitivity=40;scroll.viewport=viewport.GetComponent<RectTransform>();scroll.content=outcome.rectTransform;
        var r=outcome.rectTransform;r.anchorMin=new Vector2(0,1);r.anchorMax=Vector2.one;r.pivot=new Vector2(.5f,1);
        Canvas.ForceUpdateCanvases();r.sizeDelta=new Vector2(0,Mathf.Max(viewport.GetComponent<RectTransform>().rect.height,outcome.GetPreferredValues(body,viewport.GetComponent<RectTransform>().rect.width,9999).y+20));r.anchoredPosition=Vector2.zero;
        AddScrollbar(scroll,modal.transform,new Vector2(illustrated?.94f:.87f,.42f),new Vector2(illustrated?.95f:.88f,.82f));

        if (resume) MakeButton(modal.transform, "Resume", new Vector2(.3f,.3f), new Vector2(.7f,.39f), TogglePause);

        else MakeButton(modal.transform,"Start a new campaign",new Vector2(illustrated?.55f:.3f,.3f),new Vector2(illustrated?.94f:.7f,.39f),()=>SaveMenu.NewCampaign(canvas.transform));

        if(resume){
            MakeButton(modal.transform,"Save / load",new Vector2(.08f,.04f),new Vector2(.48f,.13f),()=>SaveMenu.Show(canvas.transform));
            MakeButton(modal.transform,"Settings",new Vector2(.52f,.04f),new Vector2(.92f,.13f),()=>AudioSettingsUI.Show(canvas.transform));
        }
        else if(followup!=null)
            ImperialTheme.Button(MakeButton(modal.transform,"Continue",new Vector2(illustrated?.55f:.3f,.04f),new Vector2(illustrated?.94f:.7f,.13f),()=>followup()));
        else if(epilogue!=null)
            ImperialTheme.Button(MakeButton(modal.transform,"Read the epilogue",new Vector2(illustrated?.55f:.3f,.04f),new Vector2(illustrated?.94f:.7f,.13f),()=>ShowEndingWitnesses(epilogue,ordinaryVictory,0)));
        else ImperialTheme.Button(MakeButton(modal.transform,"Credits",new Vector2(illustrated?.55f:.3f,.04f),new Vector2(illustrated?.94f:.7f,.13f),()=>MainMenuUI.ShowCredits(canvas.transform)));
        MakeButton(modal.transform, "Return to main menu", new Vector2(illustrated?.55f:.3f,.17f), new Vector2(illustrated?.94f:.7f,.26f), () => {if(DirectorReview.Active){DirectorReview.Home();return;}if(SaveGames.CanCheckpointCouncil)VariableSingleton.Instance.Save();SceneManager.LoadScene("Menu");});

    }



    public static void AddScrollbar(ScrollRect scroll,Transform parent,Vector2 min,Vector2 max)

    {

        var track=Panel(parent,"Scroll track",min,max);

        track.GetComponent<Image>().color=new Color(.08f,.10f,.12f);

        var handle=Panel(track.transform,"Scroll handle",Vector2.zero,Vector2.one);

        handle.GetComponent<Image>().color=new Color(.66f,.54f,.32f);

        var bar=track.AddComponent<Scrollbar>();bar.handleRect=handle.GetComponent<RectTransform>();

        bar.targetGraphic=handle.GetComponent<Image>();bar.direction=Scrollbar.Direction.BottomToTop;

        ImperialTheme.ScrollbarSkin(bar);
        scroll.verticalScrollbar=bar;scroll.verticalScrollbarVisibility=ScrollRect.ScrollbarVisibility.AutoHide;

    }



    public static GameObject Panel(Transform parent, string name, Vector2 min, Vector2 max)

    {

        var obj = new GameObject(name, typeof(RectTransform), typeof(Image));

        obj.transform.SetParent(parent, false);

        var rect = obj.GetComponent<RectTransform>();

        rect.anchorMin = min; rect.anchorMax = max;

        rect.offsetMin = rect.offsetMax = Vector2.zero;

        obj.GetComponent<Image>().color = ImperialTheme.Navy;
        if(name=="Event outcome" || name=="Campaign Modal" || name=="Achievements") ImperialTheme.Panel(obj);

        return obj;

    }

    // Secondary prose has a consistent role, independent of the chosen font family.
    public static TMP_Text Explanation(Transform parent, string text, Vector2 min, Vector2 max, float size)
    {
        var label = Label(parent, text, min, max, size);
        label.fontStyle |= FontStyles.Italic;
        return label;
    }

    public static TMP_Text Label(Transform parent, string text, Vector2 min, Vector2 max, float size)

    {

        var obj = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));

        obj.transform.SetParent(parent, false);

        var rect = obj.GetComponent<RectTransform>();

        rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = rect.offsetMax = Vector2.zero;

        var label = obj.GetComponent<TextMeshProUGUI>();

        label.font = ImperialTheme.Font;

        label.text = text; label.fontSize = size; label.color = new Color(.94f,.88f,.73f);

        label.enableWordWrapping = true; label.raycastTarget = false;

        return label;

    }

    public static Button MakeTurnButton(Transform parent,string text,Vector2 min,Vector2 max,UnityEngine.Events.UnityAction action)
    {
        var button=MakeButton(parent,text,min,max,action);TurnActionButton.Mark(button);return button;
    }

    public static Button MakeButton(Transform parent, string text, Vector2 min, Vector2 max, UnityEngine.Events.UnityAction action)

    {

        var obj = Panel(parent, text, min, max);

        obj.GetComponent<Image>().color = new Color(.30f,.14f,.21f,1);

        var button = obj.AddComponent<Button>();

        var colours=button.colors;

        colours.highlightedColor=new Color(1f,.89f,.64f);colours.pressedColor=new Color(.72f,.59f,.38f);

        colours.selectedColor=new Color(1f,.89f,.64f);colours.disabledColor=new Color(.45f,.45f,.45f);

        button.colors=colours;

        var border=obj.AddComponent<Outline>();border.effectColor=new Color(.65f,.52f,.29f,.6f);border.effectDistance=new Vector2(1,-1);

        var label = Label(obj.transform, text, new Vector2(.03f,.03f), new Vector2(.97f,.97f), 25);

        label.alignment = TextAlignmentOptions.Center;

        label.enableAutoSizing = true; label.fontSizeMin = 18; label.fontSizeMax = 25;

        ButtonAudio.Attach(button);
        button.onClick.AddListener(action);

        return button;

    }

}

