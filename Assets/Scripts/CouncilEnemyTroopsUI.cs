using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public partial class CouncilUI
{
    private void EnemyTroopsLink(GameObject card,UnityAction back)
    {
        var button=card.AddComponent<Button>();button.targetGraphic=card.GetComponent<Image>();
        var colours=button.colors;colours.highlightedColor=new Color(1f,.87f,.58f);button.colors=colours;
        button.onClick.AddListener(()=>EnemyTroops(back));
        foreach(var text in card.GetComponentsInChildren<TMPro.TMP_Text>())text.raycastTarget=false;
    }
    public void EnemyTroops(UnityAction back)
    {
        Open("The Ottoman field army","");
        ControlSingleton.Instance.ReturnAction=()=>back();
        ControlSingleton.Instance.SuppressHudBack=true;
        LabelCouncilReturn(back==Spies?"Spies and intelligence":"Siege overview");
        bool known=CouncilActions.Int("iSpies")>=1;
        var viewport=(RectTransform)body.parent;
        viewport.anchorMax=new Vector2(viewport.anchorMax.x,.88f);
        Canvas.ForceUpdateCanvases();
        BodyHeight(((RectTransform)body.parent).rect.height);
        var heading=ArmyCell(body,known?"Reported strength · "+OttomanFormations.Total.ToString("N0"):
            "Strength unknown · Requires one camp agent",.025f,.98f,.92f,1f,26,false);
        heading.color=ImperialTheme.Gold;
        var detail=CampaignHUD.Panel(body,"Formation profile",new Vector2(.605f,.02f),new Vector2(.982f,.91f));
        ImperialTheme.Panel(detail,false);
        var rows=new Button[OttomanFormations.All.Length];
        var name=ArmyCell(detail.transform,"",.055f,.96f,.86f,.98f,27,false);
        name.color=ImperialTheme.Gold;
        var caption=ArmyCell(detail.transform,"",.49f,.95f,.06f,.84f,22,false);
        caption.enableWordWrapping=true;
        caption.alignment=TMPro.TextAlignmentOptions.TopLeft;
        GameObject portrait=null;
        void Select(int index){
            var formation=OttomanFormations.All[index];
            name.text=formation.Name;
            caption.text=FormationProfiles[index];
            if(portrait) {portrait.SetActive(false);Destroy(portrait);}
            var texture=CouncilArtwork.Load("Ottoman-"+formation.Key.Substring("iOttUnit".Length));
            if(texture) portrait=FramedRosterPortrait(detail.transform,"Formation portrait",texture,
                new Vector2(.045f,.055f),new Vector2(.46f,.84f));
            for(int i=0;i<rows.Length;i++) if(rows[i]){
                var colours=rows[i].colors;
                colours.normalColor=i==index?new Color(.49f,.69f,.84f):new Color(.30f,.39f,.50f);
                rows[i].colors=colours;
            }
        }
        float top=.91f;
        for(int group=0;group<OttomanFormations.Groups.Length;group++){
            ArmyCell(body,OttomanFormations.Groups[group]+(known?"  ·  "+OttomanFormations.GroupCount(group).ToString("N0"):""),
                .025f,.58f,top-.051f,top,21,false).color=ImperialTheme.Gold;
            top-=.051f;
            for(int i=0;i<OttomanFormations.All.Length;i++){
                var f=OttomanFormations.All[i];if(f.Group!=group)continue;
                int index=i;
                var row=CampaignHUD.MakeButton(body,"",new Vector2(.025f,top-.062f),new Vector2(.58f,top),()=>Select(index));
                row.name=f.Name;
                rows[i]=row;
                ArmyCell(row.transform,f.Name,.04f,.78f,0,1,22,false).raycastTarget=false;
                ArmyCell(row.transform,known?OttomanFormations.Count(i).ToString("N0"):"Unknown",.78f,.98f,0,1,22,true).raycastTarget=false;
                CampaignChoiceTooltip.Attach(row,f.Tip);
                top-=.073f;
            }
        }
        if (EspionageSystem.HasDetailedIntelligence)
        {
            var intelligence=CampaignHUD.Panel(body,"Camp intelligence",new Vector2(.025f,.02f),new Vector2(.58f,.185f));
            ImperialTheme.Panel(intelligence,false);
            string summary=$"Cannons · {CouncilActions.Int("iTurkCannons"):N0}   |   Prisoners · {OttomanFormations.Captives:N0}\nForced labour · +{Mathf.RoundToInt(OttomanFormations.Labour*100)}% work   |   Raids · {OttomanFormations.Raids}/3";
            ArmyCell(intelligence.transform,summary,.04f,.98f,.05f,.95f,20,false);
        }
        Select(1);
    }

    // The corps is historical. The three Janissary entries describe assignments in this campaign.
    static readonly string[] FormationProfiles={
        "Lightly equipped irregulars with clothing and weapons of their own choosing. The game uses a familiar later name for these bands.\n\nAt the siege, they probe the approaches and put early pressure on the walls.",
        "Gönüllü means volunteer. The Sultan’s host drew men seeking pay, advancement or a share of the spoils.\n\nThey swell the opening waves and keep the defenders occupied.",
        "Azabs were provincial foot levies and formed much of the Ottoman infantry.\n\nThey provide the mass for sustained attacks once the approaches are prepared.",
        "Janissaries were salaried infantry of the Sultan’s household. Contemporary accounts place them in the decisive fighting at the walls.\n\nIn the game, assault Janissaries press the breach in close combat.",
        "Archery was part of the Janissaries’ military repertoire. This name describes a battlefield assignment.\n\nTheir arrows cover the advance and threaten defenders on the parapets.",
        "The siege is well attested for its artillery. This small game detachment represents early handheld firearms among the Sultan’s troops.\n\nIts shot threatens exposed defenders during the approach.",
        null,
        "Provincial sipahis owed mounted service. The game counts them together with household horsemen and frontier riders.\n\nMounted forces give the siege army reach beyond the walls and strength in the field.",
        null,
        "Serbian horsemen served Mehmed under Despot Đurađ Branković’s vassal obligations.\n\nIn the game, they dismount to fight as infantry during major assaults.",
        "The siege train relied on carpenters and other skilled workers to build and maintain its equipment.\n\nTheir numbers affect how quickly Ottoman siege works advance."
    };

    static GameObject FramedRosterPortrait(Transform parent,string name,Texture2D texture,Vector2 from,Vector2 to){
        var slot=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
        slot.SetParent(parent,false);slot.anchorMin=from;slot.anchorMax=to;
        slot.offsetMin=slot.offsetMax=Vector2.zero;
        var image=new GameObject("Painting",typeof(RectTransform),typeof(CanvasRenderer),typeof(RawImage)).GetComponent<RawImage>();
        image.transform.SetParent(slot,false);
        image.texture=texture;image.raycastTarget=false;
        var fit=image.gameObject.AddComponent<AspectRatioFitter>();
        fit.aspectRatio=(float)texture.width/texture.height;
        fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent;
        ImperialTheme.Frame(image.gameObject);
        return slot.gameObject;
    }

    static TMPro.TMP_Text ArmyCell(Transform parent,string text,float left,float right,float bottom,float top,int size,bool numeric)
    {
        var label=CampaignHUD.Label(parent,text,new Vector2(left,bottom),new Vector2(right-.01f,top),size);
        label.enableAutoSizing=true;label.fontSizeMin=14;label.fontSizeMax=size;
        label.alignment=numeric?TMPro.TextAlignmentOptions.MidlineRight:TMPro.TextAlignmentOptions.MidlineLeft;
        return label;
    }
}

