using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public partial class CouncilUI
{
    void ReturnToTheatre(){Hide();WarTheatreUI.Reopen();}
    Transform candarDesk;
    public void CandarCourt()=>CandarPage();
    void CandarPage()
    {
        Open("Candar · İsmail Bey","");
        ControlSingleton.Instance.ReturnAction=ReturnToTheatre;
        foreach(Transform child in screen.transform)child.gameObject.SetActive(false);
        string scene=CandarDiplomacy.Unlocked?"candar-open":"candar-closed";
        var texture=Resources.Load<Texture2D>("UI/MidnightMosaic/Scenes/"+scene);bool hasCandarPainting=texture!=null;
        if(texture==null)texture=Resources.Load<Texture2D>("UI/MidnightMosaic/Scenes/diplomacy");
        var art=new GameObject("Candar painting",typeof(RectTransform),typeof(RawImage),typeof(AspectRatioFitter));art.transform.SetParent(screen.transform,false);
        var rect=art.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,.5f);
        var image=art.GetComponent<RawImage>();image.texture=texture;image.raycastTarget=false;
        var fit=art.GetComponent<AspectRatioFitter>();fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent;fit.aspectRatio=texture==null?16f/9f:(float)texture.width/texture.height;
        if(CandarDiplomacy.Unlocked)CandarCharacter(art.transform,hasCandarPainting);
        var panel=CampaignHUD.Panel(art.transform,"Candar negotiations",new Vector2(.57f,.025f),new Vector2(.985f,.975f));
        ImperialTheme.Panel(panel,false);candarDesk=panel.transform;
        DiplomaticNames.Bind(CandarLabel(candarDesk,"CANDAR · İSMAİL BEY",new Vector2(.04f,.91f),new Vector2(.96f,.98f),28),"candar"," · İsmail Bey");
        CandarPlainButton(candarDesk,"Secret negotiations with Candar",new Vector2(.04f,.78f),new Vector2(.96f,.88f),CandarRealm);
        if(!CandarDiplomacy.Unlocked) {
            CandarLabel(candarDesk,"İsmail Bey governs a semi-independent principality. He owes allegiance to Mehmed and guards what remains of his freedom.",new Vector2(.04f,.25f),new Vector2(.96f,.441f),19);
            string requirements="Strait open: "+(CandarDiplomacy.StraitOpen?"yes":"required")+"\nOrhan Çelebi in service: "+(CandarDiplomacy.OrhanInService?"yes":"required");
            var button=CandarPlainButton(candarDesk,"Open secret negotiations\n"+requirements,new Vector2(.04f,.46f),new Vector2(.96f,.69f),CandarOpening);
            button.interactable=CandarDiplomacy.UnlockReason==null;
        }else {
            var icon=new GameObject("Sealed intelligence",typeof(RectTransform));icon.transform.SetParent(candarDesk,false);
            var iconRect=icon.GetComponent<RectTransform>();iconRect.anchorMin=new Vector2(.22f,.655f);iconRect.anchorMax=new Vector2(.32f,.745f);iconRect.offsetMin=iconRect.offsetMax=Vector2.zero;
            var emblem=new GameObject("Parchment and quill",typeof(RectTransform),typeof(RawImage),typeof(AspectRatioFitter));emblem.transform.SetParent(icon.transform,false);
            var iconImage=emblem.GetComponent<RawImage>();iconImage.texture=Resources.Load<Texture2D>("UI/MidnightMosaic/Council/spies");iconImage.raycastTarget=false;
            var iconFit=emblem.GetComponent<AspectRatioFitter>();iconFit.aspectMode=AspectRatioFitter.AspectMode.FitInParent;iconFit.aspectRatio=1;
            CandarLabel(candarDesk,"Secrets remaining: "+CandarDiplomacy.SecretsRemaining,new Vector2(.34f,.65f),new Vector2(.96f,.75f),23);
            CandarOrderButton(0,"Ransom Christian captives · 3,000 gold",CandarDiplomacy.RansomReason,.53f);
            CandarOrderButton(1,"Purchase a secret · 2,000 gold",CandarDiplomacy.SecretReason,.40f);
            CandarOrderButton(2,"Disrupt Ottoman preparations · 2,500 gold",CandarDiplomacy.DisruptionReason,.27f);
        }
        CandarPlainButton(candarDesk,"War Beyond the Walls",new Vector2(.20f,.025f),new Vector2(.80f,.09f),ReturnToTheatre);
    }
    void CandarCharacter(Transform painting,bool hasCandarPainting)
    {
        var speechPanel=CampaignHUD.Panel(painting,"İsmail Bey's words",new Vector2(.025f,.025f),new Vector2(.54f,.22f));
        speechPanel.GetComponent<Image>().color=new Color(.012f,.028f,.04f,.90f);ImperialTheme.Panel(speechPanel,false);
        var words=CandarLabel(speechPanel.transform,"",new Vector2(.045f,.055f),new Vector2(.955f,.945f),22);words.alignment=TextAlignmentOptions.Center;
        var data=Resources.Load<TextAsset>("Content/CandarHoverShape");
        var shape=data==null?null:JsonUtility.FromJson<CandarRulerRemarks.HoverShape>(data.text);
        // Do not pretend the generic fallback contains Ismail Bey. His silhouette is
        // interactive only when both the original painting and verified shape exist.
        CandarRulerRemarks remarks=null;LocationHotspot hotspot=null;
        if(hasCandarPainting&&shape!=null&&shape.points!=null&&shape.points.Length>=3) {
            hotspot=LocationHotspot.Create(painting,"İsmail Bey",shape.points,()=>remarks.Speak());
            hotspot.FineOutline=true;
            remarks=hotspot.gameObject.AddComponent<CandarRulerRemarks>();
        }else remarks=speechPanel.AddComponent<CandarRulerRemarks>();
        remarks.Bind(words,hotspot);
        speechPanel.transform.SetAsLastSibling();
        foreach(var g in speechPanel.GetComponentsInChildren<Graphic>())g.raycastTarget=false;
        speechPanel.SetActive(false);
    }
    void CandarOrderButton(int order,string title,string reason,float y)
    {
        var button=CandarPlainButton(candarDesk,title+(reason==null?"":"\n"+reason),new Vector2(.04f,y),new Vector2(.96f,y+.115f),()=>CandarReview(order));
        // Reviews remain readable when unavailable; confirmation rechecks eligibility.
        if(reason!=null)button.GetComponentInChildren<TMP_Text>().color=new Color(.73f,.68f,.57f);
    }
    string CandarReason(int order)=>order==0?CandarDiplomacy.RansomReason:order==1?CandarDiplomacy.SecretReason:CandarDiplomacy.DisruptionReason;
    void CandarReview(int order)
    {
        string title=order==0?"Ransom Christian captives":order==1?"Purchase a secret":"Disrupt Ottoman preparations";
        string next=VariableSingleton.GetDate().AddDays(CandarDiplomacy.ReplenishmentDays).ToString("d MMM yyyy");
        string terms=order==0?"For 3,000 gold, İsmail’s men will free 150–300 captives today. Among them, 20–60 infantry and 15–30 archers will join the defence.\n\nOthers may volunteer\n50% each · 1–5 cavalry, engineers or monks\n10% · 1–3 Varangian guards\n5% · One envoy\n\nNext convoy · "+next:
            order==1?"For 2,000 gold, the Bey’s secretary will share one of his master’s secrets today. Each can be bought only once.\n\nSecrets remaining · "+CandarDiplomacy.SecretsRemaining:
            "For 2,500 gold, a courier will lose a day on the road. The next Ottoman field order will arrive one day late.\n\nSupplies, reinforcements, naval operations and advances through fallen walls continue as usual.\n\nPay again from "+next+", once the first order has been delayed.";
        CandarPage();ClearCandarDesk();
        CandarLabel(candarDesk,title,new Vector2(.04f,.875f),new Vector2(.96f,.975f),27);
        CandarScroll(candarDesk,terms+"\n\nYou may issue another order today.",new Vector2(.04f,.29f),new Vector2(.96f,.855f),21);
        string reason=CandarReason(order);
        var reasonLabel=CandarLabel(candarDesk,reason??"",new Vector2(.04f,.17f),new Vector2(.96f,.275f),18);
        bool submitted=false;
        var confirm=CandarPlainButton(candarDesk,"Confirm payment",new Vector2(.04f,.09f),new Vector2(.96f,.16f),()=>{
            if(submitted)return;string report;bool ok=order==0?CandarDiplomacy.Ransom(out report):order==1?CandarDiplomacy.PurchaseSecret(out report):CandarDiplomacy.Disrupt(out report);
            if(ok){submitted=true;ManagerUI.CommitImperialOrder();VariableSingleton.Instance.Save();CandarReport(report);}else reasonLabel.text=report;
        });confirm.interactable=reason==null;
        CandarPlainButton(candarDesk,"Cancel",new Vector2(.20f,.02f),new Vector2(.80f,.08f),CandarCourt);
        ControlSingleton.Instance.ReturnAction=CandarCourt;
    }
    void ClearCandarDesk(){foreach(Transform child in candarDesk)if(child.name!="Imperial goldwork")child.gameObject.SetActive(false);}
    void CandarReport(string text,bool opened=false)
    {
        CandarPage();ClearCandarDesk();
        CandarLabel(candarDesk,"An understanding with Candar",new Vector2(.04f,.88f),new Vector2(.96f,.975f),27);
        CandarScroll(candarDesk,text,new Vector2(.04f,.12f),new Vector2(.96f,.855f),22);
        CandarPlainButton(candarDesk,opened?"Begin discussions":"Return to Candar",new Vector2(.20f,.025f),new Vector2(.80f,.095f),CandarCourt);
        ControlSingleton.Instance.ReturnAction=CandarCourt;
    }
    void CandarOpening()
    {
        CandarPage();ClearCandarDesk();
        CandarLabel(candarDesk,"A Door Left Unbarred",new Vector2(.04f,.87f),new Vector2(.96f,.975f),27);
        CandarScroll(candarDesk,"Orhan’s men have returned from Sinop. İsmail Bey will hear your proposals, provided no word of them reaches the Sultan.\n\nShall we accept his invitation?",new Vector2(.04f,.25f),new Vector2(.96f,.85f),23);
        bool submitted=false;
        CandarPlainButton(candarDesk,"Send word with Orhan’s men",new Vector2(.04f,.13f),new Vector2(.96f,.22f),()=>{
            if(submitted)return;bool ok=CandarDiplomacy.OpenNegotiations(out var report);if(ok){submitted=true;VariableSingleton.Instance.Save();}CandarReport(report,ok);
        });
        CandarPlainButton(candarDesk,"Return",new Vector2(.20f,.025f),new Vector2(.80f,.095f),CandarCourt);
        ControlSingleton.Instance.ReturnAction=CandarCourt;
    }
    void CandarRealm()=>CandarReport("İsmail Bey rules the semi-independent principality of Candar from Kastamonu and Sinop. He owes allegiance to Mehmed, but fears that the Sultan will take what remains of his independence. He was a guest at Mehmed’s wedding. He knows the Sultan well enough to fear what may follow the fall of Constantinople.\n\nWhile the City holds, Mehmed has business to the west. That gives the Bey a reason to hear us in private.\n\nWith the strait open, Prince Orhan can send word to Sinop. Through his contacts we can ransom captives, buy secrets or delay Ottoman orders.");
    static TMP_Text CandarLabel(Transform parent,string text,Vector2 min,Vector2 max,float size)
    {
        var label=CampaignHUD.Label(parent,text,min,max,size);label.enableAutoSizing=true;label.fontSizeMin=Mathf.Max(16,size-4);label.fontSizeMax=size;label.alignment=TextAlignmentOptions.MidlineLeft;label.overflowMode=TextOverflowModes.Ellipsis;return label;
    }
    static Button CandarPlainButton(Transform parent,string text,Vector2 min,Vector2 max,UnityEngine.Events.UnityAction action)
    {
        var b=CampaignHUD.MakeButton(parent,text,min,max,action);ImperialTheme.Button(b);var t=b.GetComponentInChildren<TMP_Text>();t.fontSizeMin=16;t.fontSizeMax=22;return b;
    }
    static void CandarScroll(Transform parent,string text,Vector2 min,Vector2 max,float size)
    {
        var view=CampaignHUD.Panel(parent,"Candar reading panel",min,max);view.GetComponent<Image>().color=new Color(.012f,.028f,.04f,.75f);view.AddComponent<RectMask2D>();
        var scroll=view.AddComponent<ScrollRect>();scroll.horizontal=false;scroll.vertical=true;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=24;scroll.viewport=view.GetComponent<RectTransform>();
        var content=CampaignHUD.Label(view.transform,text,new Vector2(.025f,1),new Vector2(.965f,1),size);content.rectTransform.pivot=new Vector2(.5f,1);content.rectTransform.anchoredPosition=Vector2.zero;content.alignment=TextAlignmentOptions.TopLeft;content.margin=new Vector4(0,6,0,12);
        content.gameObject.AddComponent<ContentSizeFitter>().verticalFit=ContentSizeFitter.FitMode.PreferredSize;scroll.content=content.rectTransform;
        var rail=CampaignHUD.Panel(parent,"Candar scroll rail",new Vector2(max.x-.012f,min.y),max);rail.GetComponent<Image>().color=new Color(.2f,.18f,.13f,.7f);
        var bar=rail.AddComponent<Scrollbar>();bar.direction=Scrollbar.Direction.BottomToTop;
        var handle=CampaignHUD.Panel(rail.transform,"Gold scroll handle",Vector2.zero,Vector2.one);handle.GetComponent<Image>().color=new Color(.72f,.55f,.25f,1);bar.handleRect=handle.GetComponent<RectTransform>();bar.targetGraphic=handle.GetComponent<Image>();
        ImperialTheme.ScrollbarSkin(bar);
        scroll.verticalScrollbar=bar;scroll.verticalScrollbarVisibility=ScrollRect.ScrollbarVisibility.AutoHide;
    }
}
