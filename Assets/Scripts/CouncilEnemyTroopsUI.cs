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
        Canvas.ForceUpdateCanvases();BodyHeight(Mathf.Max(650,((RectTransform)body.parent).rect.height));
        var heading=CampaignHUD.Label(body,known?"Reported strength"+" · "+OttomanFormations.Total.ToString("N0"):"Strength unknown · Requires one camp agent",new Vector2(.025f,.92f),new Vector2(.97f,1),25);
        heading.color=ImperialTheme.Gold;
        if(EspionageSystem.HasDetailedIntelligence){
            var details=CampaignHUD.Panel(body,"Camp intelligence",new Vector2(.015f,.074f),new Vector2(.98f,.162f));
            ImperialTheme.Panel(details,false);
            ArmyCell(details.transform,"Cannons  ·  "+CouncilActions.Int("iTurkCannons")+"      Prisoners in camp  ·  "+OttomanFormations.Captives.ToString("N0")+"      Forced labour  ·  works +"+Mathf.RoundToInt(OttomanFormations.Labour*100)+"%      Countryside raids  ·  "+OttomanFormations.Raids+"/3",.025f,.97f,0,1,20,false);
        }
        float top=.92f;
        for(int group=0;group<OttomanFormations.Groups.Length;group++){
            ArmyCell(body,OttomanFormations.Groups[group]+(known?"  ·  "+OttomanFormations.GroupCount(group).ToString("N0"):""),.025f,.96f,top-.045f,top,21,false).color=ImperialTheme.Gold;
            top-=.045f;
            for(int i=0;i<OttomanFormations.All.Length;i++){
                var f=OttomanFormations.All[i];if(f.Group!=group)continue;
                var row=CampaignHUD.Panel(body,f.Name,new Vector2(.025f,top-.053f),new Vector2(.97f,top));
                row.GetComponent<Image>().color=ImperialTheme.Surface;
                ArmyCell(row.transform,f.Name,.02f,.47f,0,1,20,false);
                ArmyCell(row.transform,f.Affiliation,.47f,.82f,0,1,18,false);
                ArmyCell(row.transform,known?OttomanFormations.Count(i).ToString("N0"):"Unknown",.82f,.99f,0,1,21,true);
                var hover=row.AddComponent<Button>();hover.targetGraphic=row.GetComponent<Image>();CampaignChoiceTooltip.Attach(hover,f.Tip);
                top-=.055f;
            }
        }
    }

    static TMPro.TMP_Text ArmyCell(Transform parent,string text,float left,float right,float bottom,float top,int size,bool numeric)
    {
        var label=CampaignHUD.Label(parent,text,new Vector2(left,bottom),new Vector2(right-.01f,top),size);
        label.enableAutoSizing=true;label.fontSizeMin=14;label.fontSizeMax=size;
        label.alignment=numeric?TMPro.TextAlignmentOptions.MidlineRight:TMPro.TextAlignmentOptions.MidlineLeft;
        return label;
    }
}

