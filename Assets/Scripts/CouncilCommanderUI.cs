using System.Linq;
using UnityEngine;
using TMPro;
public partial class CouncilUI
{
    public void CommanderSelection()
    {
        Open("Siege commander","Choose a serving adviser to review their appointment. Characters at court support the siege with their character bonuses. Only one can command, and their commander bonus replaces their character bonus.");
        ControlSingleton.Instance.ReturnAction=Overview;
        var candidates=Enumerable.Range(0,8).Where(CourtRoster.InService).ToList();
        foreach(int special in new[]{200,203})if(CourtRoster.CanCommand(special))candidates.Add(special);
        if(CharacterPreparations.InService)candidates.Add(CharacterPreparations.CommanderId);
        const int rowHeight=166;
        BodyHeight(Mathf.Max(rowHeight,candidates.Count*rowHeight));
        for(int i=0;i<candidates.Count;i++){
            int id=candidates[i];var row=Row(i,rowHeight);bool current=CouncilActions.Int("iCommander")==id;
            CharacterPortraits.Draw(row.transform,id,new Vector2(.018f,.06f),new Vector2(.115f,.94f));
            var title=CampaignHUD.Label(row.transform,CourtRoster.CommanderName(id)+(current?" \u00B7 Current commander":""),new Vector2(.13f,.72f),new Vector2(.74f,.97f),26);
            var character=CampaignHUD.Label(row.transform,"<b>Character bonus</b>  "+CourtRoster.CharacterBenefit(id),new Vector2(.13f,.41f),new Vector2(.74f,.71f),22);
            var commander=CampaignHUD.Label(row.transform,"<b>Commander bonus</b>  "+CourtRoster.CommanderBenefit(id),new Vector2(.13f,.04f),new Vector2(.74f,.40f),22);
            foreach(var text in new[]{title,character,commander}){text.enableAutoSizing=true;text.fontSizeMin=17;text.fontSizeMax=text.fontSize;}
            var review=CampaignHUD.MakeButton(row.transform,current?"Appointed":"Review appointment",new Vector2(.76f,.18f),new Vector2(.98f,.82f),()=>ReviewCommander(id));review.interactable=!current;
        }
        if(candidates.Count==0)CampaignHUD.Label(body,"No serving adviser is available for appointment.",new Vector2(.03f,.2f),new Vector2(.97f,.9f),26);
    }
    public void ReviewCommander(int id)
    {
        if(!CourtRoster.CanCommand(id)){CommanderSelection();return;}
        Open("Appoint siege commander",CourtRoster.CommanderName(id));
        ControlSingleton.Instance.ReturnAction=CommanderSelection;BodyHeight(360);
        CampaignHUD.Label(body,"<b>Character bonus</b>  "+CourtRoster.CharacterBenefit(id)+"\n\n<b>Commander bonus</b>  "+CourtRoster.CommanderBenefit(id)+"\n\nReplaces "+CourtRoster.CommanderName(CouncilActions.Int("iCommander"))+" as siege commander. The outgoing adviser resumes their character bonus while in service.",new Vector2(.05f,.29f),new Vector2(.95f,.97f),24);
        CampaignHUD.MakeButton(body,"Return",new Vector2(.05f,.08f),new Vector2(.46f,.26f),CommanderSelection);
        bool submitted=false;
        var appoint=CampaignHUD.MakeTurnButton(body,"Confirm appointment",new Vector2(.52f,.08f),new Vector2(.95f,.26f),()=>{if(submitted)return;bool ok=CourtRoster.AppointCommander(id,out var report);submitted=ok;Finish(ok,report);});
        appoint.interactable=CouncilActions.Int("iCommander")!=id&&CourtRoster.CanCommand(id);
    }
}
