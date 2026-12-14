using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using TMPro;

public static class SaveMenu {
    static GameObject panel,overlay;
    static Transform Surface(){overlay=new GameObject("Archive overlay",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));var c=overlay.GetComponent<Canvas>();c.renderMode=RenderMode.ScreenSpaceOverlay;c.sortingOrder=250;var scale=overlay.GetComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scale.referenceResolution=new Vector2(1600,900);scale.matchWidthOrHeight=.5f;var shade=CampaignHUD.Panel(overlay.transform,"Archive shade",Vector2.zero,Vector2.one);shade.GetComponent<Image>().color=new Color(0,0,0,.65f);overlay.AddComponent<ArchiveHotkeys>();return overlay.transform;}

    public static bool Close(){if(overlay==null)return false;overlay.SetActive(false);UnityEngine.Object.Destroy(overlay);overlay=null;panel=null;return true;}
    public static void StartCampaign(bool ironman){Close();SaveGames.PrepareNew(ironman);VariableSingleton.ContinueRequested=false;VariableSingleton.QuickStartRequested=false;SceneManager.LoadScene("Continue Game");}
    public static void NewCampaign(Transform parent){
        Close();parent=Surface();panel=CampaignHUD.Panel(parent,"Choose campaign mode",new Vector2(.20f,.12f),new Vector2(.80f,.88f));ImperialTheme.Panel(panel);panel.transform.SetAsLastSibling();
        var title=CampaignHUD.Label(panel.transform,"Begin your reign",new Vector2(.06f,.84f),new Vector2(.94f,.96f),38);title.alignment=TextAlignmentOptions.Center;
        var normal=CampaignHUD.MakeButton(panel.transform,"Standard campaign",new Vector2(.20f,.66f),new Vector2(.80f,.77f),()=>ChooseDifficulty(false,false));
        CampaignChoiceTooltip.Attach(normal,"Begin in 1452 and prepare the City for the siege. Named saves are available.");
        var siege=CampaignHUD.MakeButton(panel.transform,"Start at the Siege",new Vector2(.20f,.49f),new Vector2(.80f,.60f),()=>StartAtSiege(parent));
        siege.interactable=VariableSingleton.HasPreparationPreset;
        CampaignChoiceTooltip.Attach(siege,SiegeStartExplanation());
        var ironman=CampaignHUD.MakeButton(panel.transform,"Ironman · achievements",new Vector2(.20f,.32f),new Vector2(.80f,.43f),()=>ChooseDifficulty(false,true));
        CampaignChoiceTooltip.Attach(ironman,"Ironman: one rolling autosave, no manual slots or earlier checkpoints. Achievements enabled. Good luck!");
        CampaignHUD.MakeButton(panel.transform,"Cancel",new Vector2(.35f,.08f),new Vector2(.65f,.18f),()=>Close());
    }
    static string SiegeStartExplanation()=>VariableSingleton.HasPreparationPreset
        ?"Begin at the Siege, skipping all 1452/1453 monthly preparation turns, and using choices from your latest completed preparations from the previous playthrough. This option gets you straight into the fighting, minimizing time spent strategizing. Useful for advanced players, especially if you want to rerun the siege using same preparation conditions."
        :"Complete the preparation turns once to unlock Start at the Siege.";
    public static void StartAtSiege(Transform parent){
        Close();parent=Surface();panel=CampaignHUD.Panel(parent,"Start at the Siege",new Vector2(.20f,.17f),new Vector2(.80f,.83f));ImperialTheme.Panel(panel);panel.transform.SetAsLastSibling();
        var title=CampaignHUD.Label(panel.transform,"Start at the Siege",new Vector2(.06f,.82f),new Vector2(.94f,.96f),38);title.alignment=TextAlignmentOptions.Center;
        var normal=CampaignHUD.MakeButton(panel.transform,"Standard campaign",new Vector2(.20f,.63f),new Vector2(.80f,.75f),()=>ChooseDifficulty(true,false));
        var ironman=CampaignHUD.MakeButton(panel.transform,"Ironman · achievements",new Vector2(.20f,.46f),new Vector2(.80f,.58f),()=>ChooseDifficulty(true,true));
        normal.interactable=ironman.interactable=VariableSingleton.HasPreparationPreset;
        CampaignChoiceTooltip.Attach(normal,SiegeStartExplanation());CampaignChoiceTooltip.Attach(ironman,SiegeStartExplanation());
        var explanation=CampaignHUD.Explanation(panel.transform,"Standard campaigns allow named saves. Ironman uses one rolling save and enables achievements.",new Vector2(.12f,.21f),new Vector2(.88f,.39f),24);explanation.alignment=TextAlignmentOptions.Center;
        CampaignHUD.MakeButton(panel.transform,"Back",new Vector2(.35f,.045f),new Vector2(.65f,.13f),()=>NewCampaign(parent));
    }
    public static void StartSiegeCampaign(bool ironman){
        if(!VariableSingleton.HasPreparationPreset)return;
        Close();SaveGames.PrepareNew(ironman);VariableSingleton.ContinueRequested=false;VariableSingleton.QuickStartRequested=true;SceneManager.LoadScene("Continue Game");
    }

    static readonly (string Name,string Description,string Art,Action<bool,bool> Start)[] Difficulties =
    {
        ("Bard","200,000 gold · 6,000 provisions · 10,950 defenders. A well supplied capital.","senate-landmarks",StartBard),
        ("Balanced","100,000 gold · 4,000 provisions · 5,350 defenders. Recommended for your first campaign.","council-chamber-clean",StartNormalDifficulty),
        ("Historical","45,000 gold · 3,500 provisions · 4,500 defenders. A treasury stretched thin.","walls-war",(s,i)=>StartScarce(2,s,i)),
        ("Against Fate","25,000 gold · 3,000 provisions · 3,525 defenders. Every promise costs you dearly.","assault-battlefield",(s,i)=>StartScarce(3,s,i))
    };

    static void StartScarce(int level,bool siege,bool ironman)
    {
        VariableSingleton.StartLevel=level;
        StartNormalDifficulty(siege,ironman);
    }
    static void StartBard(bool siege,bool ironman)
    {
        VariableSingleton.BardRequested=true;
        StartNormalDifficulty(siege,ironman);
    }

    static void StartNormalDifficulty(bool siege,bool ironman)
    {
        if(siege)StartSiegeCampaign(ironman);
        else StartCampaign(ironman);
    }

    static void ChooseDifficulty(bool siege,bool ironman)
    {
        if(siege){
            // A siege start reuses the actual prepared ledger, including its difficulty.
            if(VariableSingleton.HasPreparationPreset) StartSiegeCampaign(ironman);
            return;
        }
        Close();
        var parent=Surface();
        panel=CampaignHUD.Panel(parent,"Campaign difficulty",new Vector2(.055f,.065f),new Vector2(.945f,.935f));
        ImperialTheme.Panel(panel);
        var title=CampaignHUD.Label(panel.transform,"Choose your difficulty",new Vector2(.08f,.855f),new Vector2(.92f,.975f),43);
        title.alignment=TextAlignmentOptions.Center;
        var context=CampaignHUD.Label(panel.transform,(siege?"Start at the Siege":"Begin in 1452")+"  ·  "+(ironman?"Ironman":"Standard campaign"),
            new Vector2(.08f,.79f),new Vector2(.92f,.855f),21);
        context.alignment=TextAlignmentOptions.Center;

        var artwork=CampaignHUD.Panel(panel.transform,"Difficulty illustration",new Vector2(.555f,.305f),new Vector2(.96f,.75f));
        ImperialTheme.Panel(artwork,false);
        var caption=CampaignHUD.Label(panel.transform,"",new Vector2(.565f,.17f),new Vector2(.95f,.30f),21);
        caption.alignment=TextAlignmentOptions.TopLeft;
        var defaultDifficulty=Array.FindIndex(Difficulties,d=>d.Name=="Balanced");
        void Preview(int index){
            var difficulty=Difficulties[index];
            SceneBackdrop.Apply(artwork,difficulty.Art);
            caption.enableAutoSizing=true;
            caption.fontSizeMin=16;
            caption.fontSizeMax=21;
            caption.text="<b>"+difficulty.Name+"</b>  "+difficulty.Description;
        }

        Button launch=null;
        int selected=defaultDifficulty;
        var labels=new TMP_Text[Difficulties.Length];
        void Select(int index){
            selected=index;
            for(int i=0;i<labels.Length;i++)
                labels[i].text=Difficulties[i].Name+(i==selected?"  ·  Selected":Difficulties[i].Start!=null?"":"  ·  Unavailable");
            Preview(index);
        }
        for(int i=0;i<Difficulties.Length;i++){
            int index=i;
            var difficulty=Difficulties[i];
            float top=.75f-i*.145f;
            var button=CampaignHUD.MakeButton(panel.transform,difficulty.Name,
                new Vector2(.10f,top-.119f),new Vector2(.515f,top),()=>{
                    if(difficulty.Start==null)return;
                    Select(index);
                    launch.interactable=true;
                });
            button.name="Difficulty "+difficulty.Name;
            ImperialTheme.Button(button);
            button.interactable=difficulty.Start!=null;
            labels[i]=button.GetComponentInChildren<TMP_Text>();
            if(!button.interactable)labels[i].color=new Color(.58f,.61f,.65f);
            var events=button.gameObject.AddComponent<EventTrigger>();
            var enter=new EventTrigger.Entry{eventID=EventTriggerType.PointerEnter};
            enter.callback.AddListener(_=>Preview(index));
            var exit=new EventTrigger.Entry{eventID=EventTriggerType.PointerExit};
            exit.callback.AddListener(_=>Preview(selected));
            events.triggers.Add(enter);
            events.triggers.Add(exit);
        }

        CampaignHUD.MakeButton(panel.transform,"Back",new Vector2(.10f,.055f),new Vector2(.25f,.125f),
            ()=>{if(siege)StartAtSiege(parent);else NewCampaign(parent);});
        bool winter=false;
        Button length=null;
        length=CampaignHUD.MakeButton(panel.transform,"Autumn · 165 days",new Vector2(.712f,.055f),new Vector2(.973f,.125f),()=>{
            winter=!winter;
            length.GetComponentInChildren<TMP_Text>().text=winter?"Winter · 240 days":"Autumn · 165 days";
        });
        launch=CampaignHUD.MakeButton(panel.transform,siege?"Begin the siege":"Begin campaign",new Vector2(.32f,.055f),new Vector2(.68f,.125f),()=>{
            if(selected>=0){VariableSingleton.WinterRequested=winter;Difficulties[selected].Start?.Invoke(siege,ironman);}
        });
        launch.interactable=selected>=0;
        if(selected>=0)Select(selected);
    }
    public static void Show(Transform parent){
        Close();parent=Surface();panel=CampaignHUD.Panel(parent,"Campaign archives",new Vector2(.025f,.025f),new Vector2(.975f,.975f));ImperialTheme.Panel(panel);panel.transform.SetAsLastSibling();
        CampaignHUD.Label(panel.transform,"Campaign archives",new Vector2(.04f,.91f),new Vector2(.96f,.985f),35);
        string mode=VariableSingleton.IsInitialized?(SaveGames.Ironman?"Ironman · rolling autosave · achievements enabled":"Standard campaign · named saves"):"Select a campaign to continue";
        CampaignHUD.Explanation(panel.transform,mode,new Vector2(.04f,.80f),new Vector2(.96f,.91f),20);
        var viewport=CampaignHUD.Panel(panel.transform,"Saved campaigns",new Vector2(.04f,SaveGames.CanManualSave ? .28f : .14f),new Vector2(.93f,.79f));viewport.AddComponent<RectMask2D>();
        var entries=SaveGames.Entries();var content=CampaignHUD.Panel(viewport.transform,"Archive rows",Vector2.zero,Vector2.one);content.GetComponent<Image>().color=Color.clear;
        var cr=content.GetComponent<RectTransform>();cr.anchorMin=new Vector2(0,1);cr.anchorMax=Vector2.one;cr.pivot=new Vector2(.5f,1);cr.sizeDelta=new Vector2(0,Mathf.Max(300,entries.Count*135));
        if(entries.Count==0)CampaignHUD.Label(content.transform,"No campaigns saved here yet.",new Vector2(.04f,.5f),new Vector2(.96f,.95f),27);
        var hint=CampaignHUD.Label(panel.transform,"",new Vector2(.04f,.082f),new Vector2(.95f,.125f),18);
        for(int i=0;i<entries.Count;i++){
            var entry=entries[i];float top=1-i*135f/cr.sizeDelta.y,bottom=1-(i+1)*135f/cr.sizeDelta.y;
            var row=CampaignHUD.Panel(content.transform,"Save "+i,new Vector2(.01f,bottom+5f/cr.sizeDelta.y),new Vector2(.99f,top-5f/cr.sizeDelta.y));ImperialTheme.Panel(row,false);
            var a=entry.archive;
            string name=a?.name??"Unreadable campaign";
            if(SaveGames.CanRename(entry)){
                var field=NameField(row.transform,"Rename saved campaign",new Vector2(.025f,.48f),new Vector2(.68f,.94f),name);
                field.onEndEdit.AddListener(value=>{
                    if(field.wasCanceled||value.Trim()==entry.archive.name)return;
                    if(!SaveGames.Rename(entry,value,out var error))hint.text=error;
                    field.SetTextWithoutNotify(entry.archive.name);
                });
                CampaignChoiceTooltip.Attach(field,"Click the campaign name to rename it. Press Enter to keep it.");
            }else{
                var heading=CampaignHUD.Label(row.transform,name,new Vector2(.025f,.48f),new Vector2(.68f,.94f),25);
                heading.richText=false;heading.enableAutoSizing=true;heading.fontSizeMin=17;heading.fontSizeMax=25;
            }
            string when=SaveGames.SavedTime(entry).ToString("d MMM yyyy · HH:mm");
            string details=a==null?when:(a.ironman?"Ironman":"Standard")+"  ·  "+(a.calendar??("Turn "+a.campaign.turn))+"     |     Saved "+when;
            if(entry.error!=null)details+="\n"+entry.error;
            else if(a.build!=CouncilUI.BuildLabel)details+="\n"+a.build;
            var meta=CampaignHUD.Label(row.transform,details,new Vector2(.025f,.06f),new Vector2(.70f,.47f),20);
            meta.enableAutoSizing=true;meta.fontSizeMin=16;meta.fontSizeMax=20;
            meta.color=new Color(.79f,.79f,.74f);meta.richText=false;
            if(entry.Compatible){
                var crown=CampaignHUD.MakeButton(row.transform,"Campaign briefing",new Vector2(.715f,.25f),new Vector2(.77f,.76f),()=>{});
                crown.GetComponentInChildren<TMP_Text>().text="";
                var seal=new GameObject("Imperial crown",typeof(RectTransform),typeof(ArchiveCrown));
                seal.transform.SetParent(crown.transform,false);var icon=seal.GetComponent<ArchiveCrown>();
                icon.raycastTarget=false;icon.rectTransform.sizeDelta=new Vector2(38,38);
                CampaignChoiceTooltip.Attach(crown,JournalStrategicStatus.SavedBriefing(a.campaign));
                crown.GetComponent<CampaignChoiceTooltip>().LeftAlign=true;
            }
            var load=CampaignHUD.MakeButton(row.transform,entry.Compatible?"Load":"Unavailable",new Vector2(.79f,.23f),new Vector2(.975f,.76f),()=>ConfirmLoad(parent,entry));load.interactable=entry.Compatible;
        }
        var scroll=viewport.AddComponent<ScrollRect>();scroll.viewport=viewport.GetComponent<RectTransform>();scroll.content=cr;scroll.horizontal=false;scroll.scrollSensitivity=40;scroll.movementType=ScrollRect.MovementType.Clamped;CampaignHUD.AddScrollbar(scroll,panel.transform,new Vector2(.94f,SaveGames.CanManualSave ? .28f : .14f),new Vector2(.955f,.79f));
        var location=CampaignHUD.MakeButton(panel.transform,"Open save folder",new Vector2(.04f,.015f),new Vector2(.33f,.075f),SaveGames.OpenFolder);
        CampaignChoiceTooltip.Attach(location,SaveGames.Root);
        CampaignHUD.MakeButton(panel.transform,"Return",new Vector2(.67f,.015f),new Vector2(.96f,.075f),()=>Close());
        if(!SaveGames.CanManualSave)return;
        CampaignHUD.Label(panel.transform,"Save name",new Vector2(.04f,.24f),new Vector2(.66f,.275f),21);
        var input=NameField(panel.transform,"Save name",new Vector2(.04f,.16f),new Vector2(.66f,.235f),"");
        input.interactable=SaveGames.CanManualSave;
        var save=CampaignHUD.MakeButton(panel.transform,"Save campaign",new Vector2(.70f,.16f),new Vector2(.96f,.235f),()=>{
            if(SaveGames.Named(input.text,out var message))Show(parent);else hint.text=message;
        });
        save.interactable=false;
        input.onValueChanged.AddListener(value=>save.interactable=SaveGames.CanManualSave&&!string.IsNullOrWhiteSpace(value));
        input.onSubmit.AddListener(_=>{if(save.interactable)save.onClick.Invoke();});

    }
    static TMP_InputField NameField(Transform parent,string title,Vector2 min,Vector2 max,string initial){
        var box=CampaignHUD.Panel(parent,title,min,max);box.GetComponent<Image>().color=ImperialTheme.Surface;
        var rect=box.GetComponent<RectTransform>();
        var label=CampaignHUD.Label(box.transform,"",new Vector2(.025f,.04f),new Vector2(.975f,.96f),24);
        label.richText=false;label.enableWordWrapping=false;
        var field=box.AddComponent<TMP_InputField>();field.targetGraphic=box.GetComponent<Image>();field.textViewport=rect;
        field.textComponent=(TextMeshProUGUI)label;field.richText=false;field.characterLimit=60;
        field.lineType=TMP_InputField.LineType.SingleLine;field.customCaretColor=true;field.caretColor=ImperialTheme.Gold;
        field.selectionColor=new Color(.55f,.40f,.15f,.65f);field.SetTextWithoutNotify(initial);ImperialTheme.Frame(box);
        return field;
    }
    static void ConfirmLoad(Transform parent,SaveGames.Entry entry){
        Close();parent=Surface();panel=CampaignHUD.Panel(parent,"Load campaign confirmation",new Vector2(.18f,.22f),new Vector2(.82f,.78f));ImperialTheme.Panel(panel);panel.transform.SetAsLastSibling();
        CampaignHUD.Label(panel.transform,"Continue this campaign?",new Vector2(.06f,.77f),new Vector2(.94f,.95f),33);
        var confirmation=CampaignHUD.Explanation(panel.transform,entry.archive.name+"\n"+entry.archive.build+"\n\nLoading this campaign will discard unsaved progress.",new Vector2(.06f,.26f),new Vector2(.94f,.75f),25);
        confirmation.richText=false;
        CampaignHUD.MakeButton(panel.transform,"Cancel",new Vector2(.06f,.07f),new Vector2(.46f,.20f),()=>Show(parent));
        CampaignHUD.MakeButton(panel.transform,"Load campaign",new Vector2(.54f,.07f),new Vector2(.94f,.20f),()=>{SaveGames.RequestedFile=entry.path;VariableSingleton.ContinueRequested=true;VariableSingleton.QuickStartRequested=false;Close();SceneManager.LoadScene("Continue Game");});
    }
}

// A small ceremonial crown: arched cap, cross, jewelled brow and pearl pendants.
public sealed class ArchiveCrown : MaskableGraphic {
    protected override void OnPopulateMesh(VertexHelper mesh){
        mesh.Clear();
        var gold=new Color32(226,181,96,255);var pearl=new Color32(255,235,192,255);
        var silk=new Color32(126,46,66,255);
        void Quad(float x,float y,float w,float h,Color32 ink){
            int n=mesh.currentVertCount;
            mesh.AddVert(new Vector2(x,y),ink,Vector2.zero);mesh.AddVert(new Vector2(x,y+h),ink,Vector2.zero);
            mesh.AddVert(new Vector2(x+w,y+h),ink,Vector2.zero);mesh.AddVert(new Vector2(x+w,y),ink,Vector2.zero);
            mesh.AddTriangle(n,n+1,n+2);mesh.AddTriangle(n,n+2,n+3);
        }
        void Arch(float width,float height,Color32 ink){
            int n=mesh.currentVertCount;mesh.AddVert(new Vector2(0,-3),ink,Vector2.zero);
            for(int i=0;i<=24;i++){
                float angle=i*Mathf.PI/24;mesh.AddVert(new Vector2(width*Mathf.Cos(angle),-3+height*Mathf.Sin(angle)),ink,Vector2.zero);
                if(i>0)mesh.AddTriangle(n,n+i+1,n+i);
            }
        }
        Arch(15,15,gold);Arch(12,12,silk);
        Quad(-1,-3,2,20,gold);Quad(-4,14,8,2,gold);Quad(-15,-7,30,5,gold);
        for(int x=-10;x<=10;x+=5)Quad(x-1,-5,2,2,pearl);
        foreach(int x in new[]{-14,13}){Quad(x,-12,1,7,gold);Quad(x-1,-15,3,4,pearl);}
    }
}

// Menu-only counterpart to the existing turn-action hint, without a time-cost emblem.
// Disabled choices remain hoverable so their unlock requirements are discoverable.
public sealed class CampaignChoiceTooltip:MonoBehaviour,IPointerEnterHandler,IPointerExitHandler,ISelectHandler,IDeselectHandler {
    public Sprite Icon;
    public float MaxWidth=560;
    public bool LeftAlign; public string Hint;GameObject tip;static CampaignChoiceTooltip owner;
    public static void Attach(Selectable button,string hint){button.gameObject.AddComponent<CampaignChoiceTooltip>().Hint=hint;}
    public void OnPointerEnter(PointerEventData e){Show();}public void OnPointerExit(PointerEventData e){Hide();}
    public void OnSelect(BaseEventData e){Show();}public void OnDeselect(BaseEventData e){Hide();}
    void OnDisable(){Hide();}void OnDestroy(){Hide();}
    void Hide(){if(tip!=null){tip.SetActive(false);Destroy(tip);tip=null;}if(owner==this)owner=null;}
    void Show(){
        if(string.IsNullOrEmpty(Hint))return;
        Hide();if(owner!=null)owner.Hide();var canvas=GetComponentInParent<Canvas>();if(canvas==null)return;canvas=canvas.rootCanvas;owner=this;
        tip=new GameObject("Campaign choice explanation",typeof(RectTransform),typeof(Canvas),typeof(Image));tip.transform.SetParent(canvas.transform,false);
        var layer=tip.GetComponent<Canvas>();layer.overrideSorting=true;layer.sortingOrder=700;
        tip.GetComponent<Image>().color=ImperialTheme.Navy;tip.GetComponent<Image>().raycastTarget=false;ImperialTheme.Frame(tip);
        var rect=tip.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);
        var parent=(RectTransform)canvas.transform;var area=parent.rect;const float margin=12,padding=18,gap=10;
        float width=Mathf.Min(Icon!=null?128:MaxWidth,area.width-2*margin);
        var label=CampaignHUD.Label(tip.transform,Hint,Vector2.zero,Vector2.one,21);label.alignment=LeftAlign?TextAlignmentOptions.MidlineLeft:TextAlignmentOptions.Center;label.enableWordWrapping=true;label.raycastTarget=false;
        float height=Mathf.Min(area.height-2*margin,Mathf.Max(64,label.GetPreferredValues(Hint,width-2*padding,float.PositiveInfinity).y+28));
        rect.sizeDelta=new Vector2(width,height);label.rectTransform.offsetMin=new Vector2(padding,14);label.rectTransform.offsetMax=new Vector2(-padding,-14);
        if(Icon!=null){
            var image=CampaignHUD.Panel(tip.transform,"Cost icon",new Vector2(.55f,.19f),new Vector2(.86f,.81f)).GetComponent<Image>();
            image.sprite=Icon;image.preserveAspect=true;image.color=Color.white;image.raycastTarget=false;
            label.rectTransform.offsetMax=new Vector2(-width*.45f,-14);
        }
        var corners=new Vector3[4];((RectTransform)transform).GetWorldCorners(corners);var lower=(Vector2)parent.InverseTransformPoint(corners[0]);var upper=(Vector2)parent.InverseTransformPoint(corners[2]);
        float x=(lower.x+upper.x)*.5f,y=lower.y-gap-height*.5f;if(y-height*.5f<area.yMin+margin)y=upper.y+gap+height*.5f;
        rect.anchoredPosition=new Vector2(Mathf.Clamp(x,area.xMin+margin+width*.5f,area.xMax-margin-width*.5f),Mathf.Clamp(y,area.yMin+margin+height*.5f,area.yMax-margin-height*.5f))-area.center;
    }
}

public class ArchiveHotkeys:MonoBehaviour {void Update(){if(ControlSingleton.Instance==null&&Input.GetKeyDown(KeyCode.Escape))SaveMenu.Close();}}

// Resume only at declared safe boundaries; never replay a paid decision or reroll its reward.
public class SaveResume : MonoBehaviour {
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]static void Register(){SceneManager.sceneLoaded-=Attach;SceneManager.sceneLoaded+=Attach;}
    static void Attach(Scene scene,LoadSceneMode mode){if(UnityEngine.Object.FindObjectOfType<VariableSingleton>()!=null)new GameObject("Save continuation").AddComponent<SaveResume>();}
    System.Collections.IEnumerator Start(){
        yield return null;yield return null;
        var a=SaveGames.PendingResume;SaveGames.PendingResume=null;
        if(a!=null){
            var manager=UnityEngine.Object.FindObjectOfType<ManagerUI>(true);
            if(a.phase=="action"){manager.gameObject.SetActive(false);ActionResults.Instance.Message=a.report;UnityEngine.Object.FindObjectOfType<RestUI>(true).gameObject.SetActive(true);}
            else if(a.phase=="event"){manager.gameObject.SetActive(false);UnityEngine.Object.FindObjectOfType<EventUI>(true).ResumeCheckpoint(a.node,a.title,a.report);}
            else if(a.phase=="advance"){manager.gameObject.SetActive(false);CampaignHUD.Instance.ShowReport(a.title??"Siege report",a.report??"The operation is complete.",()=>{CampaignHUD.Instance.DismissReport();VariableSingleton.IncrementTurn();manager.gameObject.SetActive(true);});}
            else if(a.phase=="ended" && FinalStand.Stage<4)CampaignHUD.Instance.ShowReport(a.title??"Campaign ended",a.report??"This campaign has ended.",()=>SceneManager.LoadScene("Menu"));
        }
        if(BisevoDiscovery.Pending && !SaveGames.Terminal && string.IsNullOrEmpty(SaveGames.LastError)) BisevoUI.Show();
        if(!string.IsNullOrEmpty(SaveGames.LastError)&&CampaignHUD.Instance!=null)CampaignHUD.Instance.ShowReport("Save could not be loaded",SaveGames.LastError,()=>SceneManager.LoadScene("Menu"));
        Destroy(gameObject);
    }
}
