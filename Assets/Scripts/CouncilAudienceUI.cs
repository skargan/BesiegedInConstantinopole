using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public partial class CouncilUI
{
    public void ReviewFaction(int index)
    {
        if(index<0 || index>=ImperialAudiences.Titles.Length)return;
        senateSelection=index;
        var session=ImperialAudiences.Open(index);
        Open(ImperialAudiences.Titles[index],"");
        foreach(Transform child in screen.transform)child.gameObject.SetActive(false);
        ControlSingleton.Instance.ReturnAction=ShowSenate;
        var desk=CampaignHUD.Panel(screen.transform,"Imperial audience",new Vector2(.055f,.045f),new Vector2(.945f,.955f));
        ImperialTheme.Panel(desk,false);
        var title=MedicalText(desk.transform,ImperialAudiences.Titles[index],new Vector2(.04f,.885f),new Vector2(.96f,.975f),34);
        title.color=ImperialTheme.Gold;
        MedicalText(desk.transform,session.briefing,new Vector2(.04f,.67f),new Vector2(.96f,.88f),24);
        MedicalText(desk.transform,ImperialAudiences.Directions[index],new Vector2(.04f,.60f),new Vector2(.96f,.67f),22);
        int first=-1,second=-1;bool submitted=false;
        var controls=new List<Action>();
        var terms=MedicalText(desk.transform,"",new Vector2(.04f,.135f),new Vector2(.96f,.22f),20);
        Button confirm=null;
        void Refresh(){
            foreach(var update in controls)update();
            int cost=ImperialAudiences.Cost(session,second);
            float support=ImperialAudiences.Support(index);
            string blocked=ImperialAudiences.Unavailable(index);
            bool affordable=CouncilActions.Int("iMoney")>=cost;
            terms.text=blocked??(ImperialAudiences.Metric(index)+" "+support.ToString("0.#")+"% · Up to +"+ImperialAudiences.Ceiling(support).ToString("0.#")+" points · "+
                (index==4&&second<0?"Choose a gift":cost==0?"No gold cost":cost+" gold")+
                " · −1% health · Every "+ImperialAudiences.Rules.cooldown+" days"+(affordable?"":" · Insufficient gold"));
            confirm.interactable=!submitted && blocked==null && affordable && ImperialAudiences.Valid(session,first,second);
        }
        void Choice(string label,float left,float right,float top,float height,Action choose,Func<bool> active,Func<bool> enabled){
            var button=CampaignHUD.MakeButton(desk.transform,label,new Vector2(left,top-height),new Vector2(right,top),()=>{choose();Refresh();});
            ImperialTheme.Button(button);
            var caption=button.GetComponentInChildren<TMP_Text>();
            caption.fontSizeMin=15;caption.fontSizeMax=23;
            controls.Add(()=>{bool selected=active();button.interactable=enabled();caption.text=(selected?"✓  ":"")+label;
                caption.color=selected?new Color(.65f,.88f,1f):ImperialTheme.Ivory;
                var colors=button.colors;colors.normalColor=selected?new Color(.55f,.80f,1f):Color.white;button.colors=colors;});
        }
        if(index==2){
            MedicalText(desk.transform,"Public distinction",new Vector2(.05f,.515f),new Vector2(.47f,.595f),22);
            MedicalText(desk.transform,"Private imperial favour",new Vector2(.53f,.515f),new Vector2(.95f,.595f),22);
            for(int i=0;i<3;i++){int recipient=i;float top=.51f-i*.094f;
                Choice(session.Option(i),.04f,.49f,top,.085f,()=>first=recipient,()=>first==recipient,()=>second!=recipient);
                Choice(session.Option(i),.51f,.96f,top,.085f,()=>second=recipient,()=>second==recipient,()=>first!=recipient);}
        }else if(index==4){
            for(int i=0;i<3;i++){int id=session.order[i];Choice(session.Option(id),.04f,.66f,.585f-i*.119f,.105f,()=>first=id,()=>first==id,()=>true);}
            for(int i=0;i<4;i++){int gift=i,gold=i*ImperialAudiences.Rules.giftStep;
                Choice(i==0?"No gift":gold+" gold",.68f,.96f,.585f-i*.09f,.081f,()=>second=gift,()=>second==gift,()=>CouncilActions.Int("iMoney")>=gold);}
        }else{
            float height=.36f/session.order.Length;
            for(int i=0;i<session.order.Length;i++){int id=session.order[i];
                Choice(session.Option(id),.04f,.96f,.59f-i*height,height-.006f,()=>{
                    if(index==3){first=id;return;}
                    if(first==id){first=second;second=-1;}else if(second==id)second=-1;else if(first<0)first=id;else second=id;
                },()=>first==id||second==id,()=>index==3||first<0||second<0||first==id||second==id);}
        }
        var back=CampaignHUD.MakeButton(desk.transform,"Return to Senate",new Vector2(.04f,.03f),new Vector2(.43f,.12f),ShowSenate);
        ImperialTheme.Button(back);
        confirm=CampaignHUD.MakeButton(desk.transform,"Confirm audience",new Vector2(.48f,.03f),new Vector2(.96f,.12f),()=>{
            if(submitted)return;
            if(!ImperialAudiences.Confirm(session,first,second,out string report)){Refresh();terms.text=report;return;}
            submitted=true;confirm.interactable=false;Finish(true,report);
        });
        confirm.name="Confirm society action";ImperialTheme.Button(confirm);TurnActionButton.Mark(confirm);Refresh();
    }
}
