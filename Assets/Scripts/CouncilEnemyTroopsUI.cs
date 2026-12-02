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
        Open("The Ottoman field army","Reported strength and combat profile");
        ControlSingleton.Instance.ReturnAction=()=>back();
        ControlSingleton.Instance.SuppressHudBack=true;
        LabelCouncilReturn(back==Spies?"Spies and intelligence":"Siege overview");
        Canvas.ForceUpdateCanvases();BodyHeight(((RectTransform)body.parent).rect.height);
        bool known=CouncilActions.Int("iSpies")>=1;
        var ai=AI.Instance;
        var names=EspionageSystem.ArmyNames;
        var keys=EspionageSystem.ArmyKeys;
        string[] descriptions={"Contingents drawn from the Sultan’s Balkan subjects.","Irregulars deployed in mass attacks.","The Sultan’s elite infantry.","Mounted troops that can intercept sallies."};
        var totals=CampaignHUD.Label(body,known?"REPORTED STRENGTH  ·  "+EspionageSystem.IntelligenceValue(0):"STRENGTH UNKNOWN  ·  Requires one camp agent",new Vector2(.025f,.90f),new Vector2(.97f,.995f),25);
        totals.color=ImperialTheme.Gold;
        string[] columns={"Formation","Remaining","Assault pressure","Lethality","Available wave"};
        float[] edges={.025f,.41f,.56f,.71f,.82f,.975f};
        for(int j=0;j<columns.Length;j++) ArmyCell(body,columns[j],edges[j],edges[j+1],.79f,.89f,18,j>0);
        for(int i=0;i<4;i++)
        {
            float top=.78f-i*.153f;
            var row=CampaignHUD.Panel(body,names[i],new Vector2(0,top-.143f),new Vector2(1,top));
            row.GetComponent<Image>().color=ImperialTheme.Surface;
            int count=CouncilActions.Int(keys[i]);
            string[] values={names[i],known?count.ToString("N0"):"Unknown",ai==null?"—":ai.TroopAssaultRating(i)+" points",ai==null?"—":ai.TroopLethality(i).ToString("0.###"),ai==null||!known?"—":Mathf.Min(count,ai.TroopWaveSize(i)).ToString("N0")};
            for(int j=0;j<values.Length;j++) ArmyCell(row.transform,values[j],edges[j],edges[j+1],j==0?.42f:.12f,.93f,23,j>0);
            var detail=ArmyCell(row.transform,descriptions[i],edges[0],edges[1],.05f,.43f,17,false);
            detail.fontStyle=TMPro.FontStyles.Italic;
        }
        ArmyCell(body,"Assault pressure affects breaches. Lethality is the base casualty contribution per attacker reaching the wall. Waves are capped by remaining strength.",.025f,.975f,.01f,.16f,18,false);
    }

    static TMPro.TMP_Text ArmyCell(Transform parent,string text,float left,float right,float bottom,float top,int size,bool numeric)
    {
        var label=CampaignHUD.Label(parent,text,new Vector2(left,bottom),new Vector2(right-.01f,top),size);
        label.enableAutoSizing=true;label.fontSizeMin=14;label.fontSizeMax=size;
        label.alignment=numeric?TMPro.TextAlignmentOptions.MidlineRight:TMPro.TextAlignmentOptions.MidlineLeft;
        return label;
    }
}

