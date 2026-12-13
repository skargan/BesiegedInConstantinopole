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
        if(index==0){DrawInspection(desk.transform,session);return;}
        if(index==2){
            MedicalText(desk.transform,
                "Three nobles are vying for your attention. You can honour one in public and favour another in private. Weigh your words carefully. What pleases one man may offend another.",
                new Vector2(.04f,.775f),new Vector2(.96f,.885f),22);
            for(int i=0;i<3;i++){
                float top=.77f-i*.071f;
                MedicalText(desk.transform,session.names[i],new Vector2(.04f,top-.07f),new Vector2(.265f,top),21).color=ImperialTheme.Gold;
                MedicalText(desk.transform,"“"+session.requests[i]+"”",new Vector2(.27f,top-.07f),new Vector2(.96f,top),21);
            }
        }else if(index==1){
            MedicalText(desk.transform,session.briefing,new Vector2(.04f,.807f),new Vector2(.96f,.89f),24);
            MedicalText(desk.transform,ImperialAudiences.Directions[1],new Vector2(.04f,.748f),new Vector2(.96f,.817f),21).color=ImperialTheme.Gold;
        }else{
            MedicalText(desk.transform,session.briefing,new Vector2(.04f,.67f),new Vector2(.96f,.88f),24);
            MedicalText(desk.transform,ImperialAudiences.Directions[index],new Vector2(.04f,.60f),new Vector2(.96f,.67f),22);
        }
        int first=-1,second=-1;bool submitted=false;
        var controls=new List<Action>();
        var terms=MedicalText(desk.transform,"",new Vector2(.04f,.135f),new Vector2(.96f,.22f),20);
        Button confirm=null;
        void Refresh(){
            foreach(var update in controls)update();
            int cost=ImperialAudiences.Cost(session,second);
            string blocked=ImperialAudiences.Unavailable(index);
            bool affordable=CouncilActions.Int("iMoney")>=cost;
            terms.text=blocked??((index==2?"On confirmation · ":"")+"−1% vitality"+(cost>0?" · "+cost+" gold":"")+(affordable?"":" · Insufficient gold"));
            confirm.interactable=!submitted && blocked==null && affordable && ImperialAudiences.Valid(session,first,second);
        }
        void Choice(string label,float left,float right,float top,float height,Action choose,Func<bool> active,Func<bool> enabled){
            var button=CampaignHUD.MakeButton(desk.transform,label,new Vector2(left,top-height),new Vector2(right,top),()=>{choose();Refresh();});
            ImperialTheme.Button(button);
            var caption=button.GetComponentInChildren<TMP_Text>();
            if(index==1){caption.enableWordWrapping=true;caption.enableAutoSizing=true;}
            caption.fontSizeMin=15;caption.fontSizeMax=23;
            var jewel=new GameObject("Chosen",typeof(RectTransform),typeof(RawImage));
            jewel.transform.SetParent(button.transform,false);
            var mark=jewel.GetComponent<RawImage>();
            mark.texture=Resources.Load<Texture2D>("UI/MidnightMosaic/audience-lozenge");
            mark.raycastTarget=false;
            mark.rectTransform.anchorMin=mark.rectTransform.anchorMax=new Vector2(0,.5f);
            mark.rectTransform.anchoredPosition=new Vector2(24,0);
            mark.rectTransform.sizeDelta=new Vector2(22,22);
            caption.margin=new Vector4(38,0,38,0);
            controls.Add(()=>{bool selected=active();button.interactable=enabled();jewel.SetActive(selected);
                caption.color=selected?new Color(1f,.86f,.57f):ImperialTheme.Ivory;});
        }
        if(index==2){
            MedicalText(desk.transform,"Honour in public",new Vector2(.05f,.515f),new Vector2(.47f,.557f),22);
            MedicalText(desk.transform,"Favour in private",new Vector2(.53f,.515f),new Vector2(.95f,.557f),22);
            for(int i=0;i<3;i++){int recipient=i;float top=.51f-i*.094f;
                Choice(session.Option(i),.04f,.49f,top,.085f,()=>first=recipient,()=>first==recipient,()=>second!=recipient);
                Choice(session.Option(i),.51f,.96f,top,.085f,()=>second=recipient,()=>second==recipient,()=>first!=recipient);}
        }else if(index==4){
            for(int i=0;i<3;i++){int id=session.order[i];Choice(session.Option(id),.04f,.66f,.585f-i*.119f,.105f,()=>first=id,()=>first==id,()=>true);}
            for(int i=0;i<4;i++){int gift=i,gold=i*ImperialAudiences.Rules.giftStep;
                Choice(i==0?"No gift":gold+" gold",.68f,.96f,.585f-i*.09f,.081f,()=>second=gift,()=>second==gift,()=>CouncilActions.Int("iMoney")>=gold);}
        }else{
            float top=index==1?.745f:.59f;
            float height=(top-.218f)/session.order.Length;
            for(int i=0;i<session.order.Length;i++){int id=session.order[i];
                Choice(session.Option(id),.04f,.96f,top-i*height,height-.006f,()=>{
                    if(index==3){first=id;return;}
                    if(first==id){first=second;second=-1;}else if(second==id)second=-1;else if(first<0)first=id;else second=id;
                },()=>first==id||second==id,()=>index==3||first<0||second<0||first==id||second==id);}
        }
        var back=CampaignHUD.MakeButton(desk.transform,"Return to Senate",new Vector2(.04f,.03f),new Vector2(.43f,.12f),ShowSenate);
        ImperialTheme.Button(back);
        confirm=CampaignHUD.MakeButton(desk.transform,index==1?"Deliver address":"Confirm audience",new Vector2(.48f,.03f),new Vector2(.96f,.12f),()=>{
            if(submitted)return;
            if(!ImperialAudiences.Confirm(session,first,second,out string report)){Refresh();terms.text=report;return;}
            submitted=true;confirm.interactable=false;Finish(true,report);
        });
        confirm.name="Confirm society action";ImperialTheme.Button(confirm);TurnActionButton.Mark(confirm);Refresh();
    }
    void DrawInspection(Transform desk,ImperialAudiences.Session session){
        MedicalText(desk,"“Majesty, three matters have come to my attention since your last visit. The men are waiting for your judgement.”",
            new Vector2(.04f,.795f),new Vector2(.96f,.89f),22);
        int[] answers={-1,-1,-1};
        var captions=new TMP_Text[3];
        var terms=MedicalText(desk,"",new Vector2(.04f,.13f),new Vector2(.96f,.198f),20);
        GameObject menu=null;
        Button confirm=null;
        bool sent=false;
        void Refresh(){
            int cost=ImperialAudiences.InspectionCost(answers);
            bool affordable=CouncilActions.Int("iMoney")>=cost;
            string blocked=ImperialAudiences.Unavailable(0);
            terms.text=blocked??("On confirmation · −1% vitality"+(cost>0?" · "+cost+" gold":"")+(affordable?"":" · Insufficient gold"));
            confirm.interactable=!sent && affordable && blocked==null && Array.IndexOf(answers,-1)<0;
        }
        void CloseMenu(){
            if(menu==null)return;
            menu.SetActive(false);Destroy(menu);menu=null;
        }
        void Choose(int row){
            CloseMenu();
            menu=CampaignHUD.Panel(desk,"Judgements",Vector2.zero,Vector2.one);
            menu.GetComponent<Image>().color=new Color(0,0,0,.2f);
            menu.AddComponent<Button>().onClick.AddListener(CloseMenu);
            var list=CampaignHUD.Panel(menu.transform,"Judgement list",new Vector2(.665f,.14f),new Vector2(.97f,.92f));
            ImperialTheme.Panel(list,false);
            MedicalText(list.transform,ImperialAudiences.Rules.inspection[session.incidents[row]].title,new Vector2(.05f,.88f),new Vector2(.95f,.99f),22).color=ImperialTheme.Gold;
            for(int j=0;j<7;j++){
                int choice=j;
                float top=.88f-.122f*j;
                var option=CampaignHUD.MakeButton(list.transform,ImperialAudiences.Judgements[j],new Vector2(.035f,top-.11f),new Vector2(.965f,top),()=>{
                    answers[row]=choice;
                    captions[row].text=ImperialAudiences.Judgements[choice];
                    captions[row].color=ImperialTheme.Gold;
                    CloseMenu();Refresh();
                });
                option.name="Judgement "+j;ImperialTheme.Button(option);
            }
        }
        for(int i=0;i<3;i++){
            int row=i;
            var incident=ImperialAudiences.Rules.inspection[session.incidents[i]];
            float top=.795f-.20f*i;
            var panel=CampaignHUD.Panel(desk,"Report "+i,new Vector2(.035f,top-.19f),new Vector2(.965f,top));
            ImperialTheme.Panel(panel,false);
            MedicalText(panel.transform,incident.title,new Vector2(.018f,.66f),new Vector2(.67f,.99f),22).color=ImperialTheme.Gold;
            var body=MedicalText(panel.transform,incident.text,new Vector2(.018f,.035f),new Vector2(.665f,.68f),21);
            body.enableAutoSizing=true;body.fontSizeMin=16;body.fontSizeMax=21;
            var button=CampaignHUD.MakeButton(panel.transform,"Give judgement",new Vector2(.68f,.24f),new Vector2(.98f,.76f),()=>Choose(row));
            button.name="Decide "+i;ImperialTheme.Button(button);
            captions[i]=button.GetComponentInChildren<TMP_Text>();
        }
        ImperialTheme.Button(CampaignHUD.MakeButton(desk,"Return to Senate",new Vector2(.04f,.03f),new Vector2(.43f,.12f),ShowSenate));
        confirm=CampaignHUD.MakeButton(desk,"Confirm judgements",new Vector2(.48f,.03f),new Vector2(.96f,.12f),()=>{
            if(sent)return;
            if(!ImperialAudiences.ConfirmInspection(session,answers,out string report)){Refresh();terms.text=report;return;}
            sent=true;confirm.interactable=false;Finish(true,report);
        });
        confirm.name="Confirm society action";ImperialTheme.Button(confirm);TurnActionButton.Mark(confirm);Refresh();
    }
}
