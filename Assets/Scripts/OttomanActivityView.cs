using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// A read-only view of the siege works. Artwork uses its own random stream.
public sealed class OttomanActivityView
{
    public static readonly string[] ArtPaths={"UI/SiegeActivity/calm-watch","UI/SiegeActivity/moat-assault","UI/SiegeActivity/varangian-defence"};
    static readonly System.Random artRandom=new System.Random();
    static int lastArt=-1;
    readonly GameObject panel;
    readonly Button shoreline;
    readonly RawImage painting;
    readonly TMP_Text day,report,ladderStock;
    readonly ScrollRect scroll;
    readonly TMP_Text[] statuses=new TMP_Text[7];
    readonly Image[] fills=new Image[7];
    public GameObject Panel=>panel;
    public int ArtworkIndex {get;private set;}
    public static int NextArtwork(){lastArt=lastArt<0?artRandom.Next(3):(lastArt+artRandom.Next(1,3))%3;return lastArt;}

    public OttomanActivityView(Transform root,Button proceed)
    {
        // Retire the old centred presentation, retaining its result/decision objects.
        foreach(Transform child in root)child.gameObject.SetActive(false);
        var back=new GameObject("Ottoman siege painting",typeof(RectTransform),typeof(RawImage),typeof(AspectRatioFitter));
        back.transform.SetParent(root,false);back.transform.SetAsFirstSibling();
        painting=back.GetComponent<RawImage>();painting.raycastTarget=false;
        var fit=back.GetComponent<AspectRatioFitter>();fit.aspectMode=AspectRatioFitter.AspectMode.EnvelopeParent;fit.aspectRatio=16f/9;
        panel=CampaignHUD.Panel(root,"Ottoman activity report",new Vector2(.555f,.035f),new Vector2(.985f,.965f));ImperialTheme.Panel(panel,false);
        var title=CampaignHUD.Label(panel.transform,"OTTOMAN SIEGE ACTIVITY",new Vector2(.045f,.905f),new Vector2(.955f,.975f),30);title.alignment=TextAlignmentOptions.Center;
        day=CampaignHUD.Label(panel.transform,"",new Vector2(.045f,.855f),new Vector2(.955f,.91f),23);day.alignment=TextAlignmentOptions.Center;day.color=ImperialTheme.Gold;
        var viewport=CampaignHUD.Panel(panel.transform,"Daily report viewport",new Vector2(.045f,.535f),new Vector2(.925f,.845f));viewport.GetComponent<Image>().color=Color.clear;viewport.AddComponent<RectMask2D>();
        report=CampaignHUD.Label(viewport.transform,"",Vector2.zero,Vector2.one,25);
        report.rectTransform.anchorMin=new Vector2(0,1);report.rectTransform.anchorMax=Vector2.one;report.rectTransform.pivot=new Vector2(.5f,1);
        scroll=viewport.AddComponent<ScrollRect>();scroll.viewport=viewport.GetComponent<RectTransform>();scroll.content=report.rectTransform;scroll.horizontal=false;scroll.scrollSensitivity=32;scroll.movementType=ScrollRect.MovementType.Clamped;
        CampaignHUD.AddScrollbar(scroll,panel.transform,new Vector2(.94f,.535f),new Vector2(.953f,.845f));
        var works=CampaignHUD.Label(panel.transform,"SIEGE ENGINES & WORKS",new Vector2(.045f,.465f),new Vector2(.955f,.525f),24);works.color=ImperialTheme.Gold;
        string[] names={"Siege ramp","Siege tower","Battering ram","Arrow shields","Overland slipways","Great Chain anchorage damage","Moat protection remaining"};
        string[] hints={
            "An earth ramp lets more attackers reach the walls. Construction begins once the moat stops obstructing the approach.",
            "A wheeled tower carries troops up to the rampart. It takes three construction orders. Once ready, it can add up to "+SiegeEngineering.Rules.towerPlaces.ToString("N0")+" places for attackers to reach the wall.",
            "A covered ram strikes gates and weak masonry, increasing pressure on the defences. Artillery can target it during the approach.",
            "Timber mantlets protect men from arrows. Each deployed shield cuts damage from defending archers by one percentage point. Artillery can break the shields.",
            "The Ottomans lay a timber route to haul warships overland into the Golden Horn. Completion gives their fleet access behind the Great Chain.",
            "Ottoman guns batter the tower and fittings that hold the harbour chain. At 100% damage, the anchorage fails and the fleet can enter the Golden Horn.",
            "The ditch slows attackers. Filling it makes the approach easier and eventually lets the Ottomans build a ramp."
        };
        var ladderRow=CampaignHUD.Panel(panel.transform,"Scaling ladders",new Vector2(.045f,.428f),new Vector2(.955f,.467f));
        ladderRow.GetComponent<Image>().color=Color.clear;
        ladderRow.AddComponent<CampaignChoiceTooltip>().Hint="Scaling ladders let troops reach the parapet. The camp can stockpile ladders, but only a limited number can be deployed in one assault. Defenders can break ladders in the fighting.";
        var ladderLabel=CampaignHUD.Label(ladderRow.transform,"Scaling ladders",Vector2.zero,new Vector2(.60f,1),21);
        ladderLabel.raycastTarget=false;
        ladderStock=CampaignHUD.Label(ladderRow.transform,"",new Vector2(.60f,0),Vector2.one,21);
        ladderStock.alignment=TextAlignmentOptions.Right;
        ladderStock.raycastTarget=false;
        for(int i=0;i<names.Length;i++){
            float y=.386f-i*.043f;
            var row=CampaignHUD.Panel(panel.transform,names[i]+" row",new Vector2(.045f,y),new Vector2(.955f,y+.039f));
            row.GetComponent<Image>().color=Color.clear;
            row.AddComponent<CampaignChoiceTooltip>().Hint=hints[i];
            CampaignHUD.Label(row.transform,names[i],Vector2.zero,new Vector2(.73f,1),21).raycastTarget=false;
            statuses[i]=CampaignHUD.Label(row.transform,"",new Vector2(.73f,0),Vector2.one,21);
            statuses[i].alignment=TextAlignmentOptions.Right;
            statuses[i].raycastTarget=false;
            var track=CampaignHUD.Panel(panel.transform,names[i]+" progress",new Vector2(.045f,y-.005f),new Vector2(.955f,y-.001f));track.GetComponent<Image>().color=ImperialTheme.Surface;track.GetComponent<Image>().raycastTarget=false;
            var fill=CampaignHUD.Panel(track.transform,"Progress",Vector2.zero,Vector2.one);fills[i]=fill.GetComponent<Image>();fills[i].color=ImperialTheme.Gold;fills[i].raycastTarget=false;
        }
        proceed.transform.SetParent(panel.transform,false);var r=proceed.GetComponent<RectTransform>();r.anchorMin=new Vector2(.045f,.025f);r.anchorMax=new Vector2(.955f,.092f);r.offsetMin=r.offsetMax=Vector2.zero;
        proceed.gameObject.SetActive(true);ImperialTheme.Button(proceed);
        shoreline=CampaignHUD.MakeButton(panel.transform,"Watch",new Vector2(.045f,.025f),new Vector2(.475f,.092f),()=>DefenceMap.Open(Refresh,Horn.Quiet?4:0));
        shoreline.gameObject.SetActive(false);
    }
    public void Show(bool assault){
        panel.SetActive(true);ArtworkIndex=NextArtwork();painting.texture=Resources.Load<Texture2D>(ArtPaths[ArtworkIndex]);
        if(painting.texture!=null)painting.GetComponent<AspectRatioFitter>().aspectRatio=painting.texture.width/(float)painting.texture.height;
        var button=panel.GetComponentInChildren<Button>(true);var caption=button.GetComponentInChildren<TMP_Text>(true);caption.text=assault?"Prepare the defence":"Continue";
        bool offer=!assault&&(Horn.Quiet||Horn.Known);
        shoreline.gameObject.SetActive(offer);
        shoreline.GetComponentInChildren<TMP_Text>().text=Horn.Quiet?"Investigate":"Harbour orders";
        button.GetComponent<RectTransform>().anchorMin=new Vector2(offer?.49f:.045f,.025f);
        Refresh();scroll.verticalNormalizedPosition=1;
    }
    public void Hide()=>panel.SetActive(false);
    public static float[] Progress()=>new[]{Mathf.Clamp01(VariableSingleton.GetFloatVariable("fSiegeRamp")),SiegeEngineering.TowerPercent/100f,VariableSingleton.GetBoolVariable("bBatteringRam")?1f:0f,DailyLifeEvents.I("iOttArrowScreens")>0?1f:0f,Horn.Known?Mathf.Clamp01(DailyLifeEvents.I("iOttHornWorks")/100f):0f,Mathf.Clamp01(DailyLifeEvents.I("iOttChainDamage")/100f),Mathf.Clamp01(VariableSingleton.GetFloatVariable("fMoat"))};
    public void Refresh(){
        day.text="Siege day "+VariableSingleton.SiegeDay;
        report.text=AI.Instance.LastReport;
        bool engineeringKnown=DailyLifeEvents.I("iSpies")>=EspionageSystem.EngineeringAgents;
        ladderStock.text=SiegeEngineering.Active?(engineeringKnown?$"{SiegeEngineering.Ladders:N0} in camp":"Stock unknown"):"Unknown";
        Canvas.ForceUpdateCanvases();var viewport=scroll.viewport.rect;
        report.rectTransform.sizeDelta=new Vector2(0,Mathf.Max(viewport.height,report.GetPreferredValues(report.text,viewport.width,99999).y+12));report.rectTransform.anchoredPosition=Vector2.zero;
        var values=Progress();for(int i=0;i<values.Length;i++){
            statuses[i].text=i>=1&&i<=3?(values[i]>0?"Ready":"Not built"):Mathf.RoundToInt(values[i]*100)+"%";
            if(i==4&&!Horn.Known)statuses[i].text=Horn.Chain?"Unconfirmed":"—";
            if(i==4&&Horn.Known&&DailyLifeEvents.I("iPortSurvey")==0&&values[i]<1){statuses[i].text="Under construction";values[i]=0;}
            if(i==1)statuses[i].text=SiegeEngineering.TowerStatus;
            if(i==3 && SiegeEngineering.Active && engineeringKnown)statuses[i].text=$"{SiegeEngineering.Screens:N0} in camp";
            fills[i].rectTransform.anchorMax=new Vector2(values[i],1);
            statuses[i].color=values[i]>=1?ImperialTheme.Gold:ImperialTheme.Ivory;
        }
    }
}
