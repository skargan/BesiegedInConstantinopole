using UnityEngine;

public partial class CouncilUI
{
    void MoatOrders(int cavalry=0,bool citizens=false,bool night=false,int size=0)
    {
        Open("Deepen the Imperial Moat","");
        System.Action back=()=>{if(cavalry>0)SallyOrders(cavalry);else WallSpecialActions();};
        ControlSingleton.Instance.ReturnAction=back;
        LabelCouncilReturn(cavalry>0?"Sally out":"Wall special actions");
        BodyHeight(560);
        var header=Row(0,140);
        SceneBackdrop.Apply(header,"sally-out",.45f);
        ImperialTheme.Frame(header);
        var panel=Row(1,140);
        string[][] choices={new[]{"Infantry","Citizen workers"},new[]{"Daytime","Nighttime"},MoatRecovery.Scales};
        string[] titles={"Workforce","Timing","Scale"};
        int[] selected={citizens?1:0,night?1:0,size};
        for(int col=0;col<3;col++){
            int column=col;
            float left=.015f+col*.33f,right=left+.31f;
            CampaignHUD.Label(panel.transform,titles[col],new Vector2(left,.78f),new Vector2(right,.99f),21);
            for(int i=0;i<choices[col].Length;i++){
                int pick=i;float top=.77f-i*.25f;
                var b=CampaignHUD.MakeButton(panel.transform,choices[col][i],new Vector2(left,top-.24f),new Vector2(right,top),()=>{
                    if(selected[column]!=pick)
                        MoatOrders(cavalry,column==0?pick==1:citizens,column==1?pick==1:night,column==2?pick:size);
                });
                if(col==1 && i==1 && !MoatRecovery.NightAvailable){
                    b.interactable=false;
                    b.GetComponentInChildren<TMPro.TMP_Text>().color=Color.gray;
                    CampaignChoiceTooltip.Attach(b,"Night work requires Grant in command or the Fortifications and Artillery focus.");
                }
                else if(selected[col]==i){
                    var fill=CampaignHUD.Panel(b.transform,"Selected choice",Vector2.zero,Vector2.one);
                    var rect=(RectTransform)fill.transform;
                    rect.offsetMin=new Vector2(6,4);rect.offsetMax=new Vector2(-6,-4);
                    rect.SetAsFirstSibling();
                    var tint=fill.GetComponent<UnityEngine.UI.Image>();
                    tint.color=new Color(.01f,.43f,1f,.84f);
                    tint.raycastTarget=false;
                    b.GetComponentInChildren<TMPro.TMP_Text>().color=Color.white;
                }
            }
        }
        var detail=Row(2,140);
        string block=MoatRecovery.Block(citizens,night,size,cavalry);
        CampaignHUD.Explanation(detail.transform,MoatRecovery.Quote(citizens,night,size,cavalry)+(block==null?"":"\n"+block),new Vector2(.03f,.03f),new Vector2(.97f,.97f),22);
        var buttons=Row(3,140);
        CampaignHUD.MakeButton(buttons.transform,"Cancel",new Vector2(.03f,.22f),new Vector2(.40f,.77f),()=>back());
        bool commissioned=false;
        var confirm=CampaignHUD.MakeTurnButton(buttons.transform,cavalry>0?"Send riders and work party":"Send work party",new Vector2(.43f,.22f),new Vector2(.97f,.77f),()=>{
            if(commissioned)return;
            bool success=MoatRecovery.Resolve(citizens,night,size,cavalry,out string report);
            commissioned=success;
            Finish(success,report);
        });
        confirm.interactable=block==null;
        if(cavalry>0)TurnActionButton.MarkIntensive(confirm,10);
    }
}
