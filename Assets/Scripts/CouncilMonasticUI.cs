using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public partial class CouncilUI
{
    void MonasticResearchPanel()
    {
        var card=MedicalCard("Monastic Research",new Vector2(.025f,.245f),new Vector2(.975f,.78f));
        MedicalText(card.transform,MonasticResearch.Progress+" / "+MonasticResearch.Rules.ProgressPerSecret+" toward the next Secret",new Vector2(.03f,.80f),new Vector2(.97f,.88f),22);
        var track=CampaignHUD.Panel(card.transform,"Research progress",new Vector2(.035f,.755f),new Vector2(.965f,.78f));
        track.GetComponent<Image>().color=new Color(.04f,.08f,.12f);track.GetComponent<Image>().raycastTarget=false;
        var fill=CampaignHUD.Panel(track.transform,"Knowledge recovered",Vector2.zero,new Vector2(Mathf.Clamp01((float)MonasticResearch.Progress/MonasticResearch.Rules.ProgressPerSecret),1));
        fill.GetComponent<Image>().color=ImperialTheme.Gold;fill.GetComponent<Image>().raycastTarget=false;
        int selected=MonasticResearch.PendingResearchMonks;
        var pending=MedicalText(card.transform,MonasticResearch.HasPending?"From "+MonasticResearch.PendingDate.ToString("d MMM")+" · "+selected+" researching · "+(MonasticResearch.TotalMonks-selected)+" tending the wounded":"",new Vector2(.03f,.64f),new Vector2(.97f,.74f),20,TextAlignmentOptions.Center);
        pending.color=ImperialTheme.Gold;
        var preview=MedicalText(card.transform,"",new Vector2(.025f,.225f),new Vector2(.975f,.475f),23,TextAlignmentOptions.Center);
        Button apply=null;
        Action refresh=()=>{
            int capacity=MonasticResearch.TotalMonks-selected;
            string estimate=selected==0?"Research paused":"+"+Math.Round(MonasticResearch.ProgressFor(selected),MidpointRounding.AwayFromZero)+" progress per day · Next Secret in "+PlayerCount.Days(MonasticResearch.DaysToDiscovery(selected));
            preview.text="<b>Research  "+selected+"     ·     Infirmary  "+capacity+"</b>\n"+estimate+
                (MedicalRecovery.Total>capacity?"\n"+(MedicalRecovery.Total-capacity)+" patients will wait for care.":"");
            if(apply!=null)apply.interactable=selected!=MonasticResearch.PendingResearchMonks&&VariableSingleton.GetFloatVariable("fHealth")>.010001f;
        };
        var slider=MonasticSlider(card.transform,selected,value=>{selected=Mathf.RoundToInt(value);refresh();});
        var sliderRect=slider.GetComponent<RectTransform>();sliderRect.anchorMin=new Vector2(.08f,.485f);sliderRect.anchorMax=new Vector2(.92f,.585f);
        apply=CampaignHUD.MakeButton(card.transform,"Reorder monastic priorities",new Vector2(.08f,.085f),new Vector2(.92f,.195f),()=>{
            if(MonasticResearch.ApplyAllocation(selected,out var report)){SaveGames.Checkpoint();InfirmaryPage("");}
            else {notice.text=report;notice.transform.parent.gameObject.SetActive(true);}
        });
        apply.name="Apply monk allocation";ImperialTheme.Button(apply);
        var cost=apply.gameObject.AddComponent<CampaignChoiceTooltip>();

        cost.Hint=VariableSingleton.GetFloatVariable("fHealth")>.010001f?"−1% vitality · New duties begin tomorrow.":"You need more than 1% vitality.";
        refresh();
    }
    Slider MonasticSlider(Transform parent,int value,UnityEngine.Events.UnityAction<float> changed)
    {
        return ImperialAllocationSlider.Create(parent,value,MonasticResearch.TotalMonks,changed);
    }
    void MonasticTechnologySummary()
    {
        var row=SpyPanel("Monastic Research summary",0,155);
        MedicalText(row.transform,"MONASTIC RESEARCH\n"+MonasticResearch.Summary,new Vector2(.025f,.08f),new Vector2(.70f,.95f),22);
        var button=CampaignHUD.MakeButton(row.transform,"Infirmary and\nMonasteries",new Vector2(.74f,.15f),new Vector2(.975f,.85f),()=>{Infirmary();ControlSingleton.Instance.ReturnAction=Technologies;});
        ImperialTheme.Button(button);
    }
}
