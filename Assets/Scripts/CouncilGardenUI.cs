using UnityEngine;
using UnityEngine.UI;
using TMPro;

public partial class CouncilUI
{
    public void Garden()=>Location(1);
    static string Salutation(int person){
        if(person==GardenConversations.Kjold)return "“At your service, my Emperor.”";
        if(person==ChurchCourt.Gennadios)return "“May God grant you discernment, Majesty.”";
        if(person==KjoldCourtOrders.Storyteller)return "“Shall I put down my book, Majesty?”";
        switch(person){
            case 0:return "“Salute, Maestà! What good news do you bring me?”";
            case 1:return "“Buon giorno, Maestà.”";
            case 2:return "“My Emperor, how may I serve you?”";
            case 3:return "“Peace be upon you, my lord.”";
            case 4:return "“I am listening, my Emperor.”";
            case 5:return "“My lord, forgive the soot on my hands.”";
            case 6:return "“What would you have me look at, Majesty?”";
            case 7:return "“Pax vobiscum, Majesty.”";
            default:return "“Your Majesty, I am honoured.”";
        }
    }

    private void GardenTalk(int person,int topic)
    {
        if(!GardenConversations.Available(person)){Location(conversationLocation);return;}
        if(person==GardenConversations.Kjold){KjoldTalk(topic==0?0:topic==1?2:topic<0?-1:1);return;}
        if(person==KjoldCourtOrders.Storyteller){
            string passage=DailyLifeEvents.I("iShahStatus")==7
                ?"She turns a letter face down. ‘Your secretary has given me a beautiful hand, Majesty. I had to copy the whole thing out again. The man who taught me my letters would know at once I never wrote it.’"
                :"She keeps her place in the green book with one finger. ‘Yesterday I let the fox get away. A little girl in the kitchens made me go back three pages and catch him properly. Where did we leave off, Majesty?’";
            AudiencePage(person,topic<0?Salutation(person):passage);
            AudienceChoice(0,"What are you reading?",()=>GardenTalk(person,0));
            return;
        }
        if(person==ChurchCourt.Gennadios){
            AudiencePage(person,topic<0?Salutation(person):topic==1?ChurchCourt.LatinChurch:ChurchCourt.Biography);
            AudienceChoice(0,"Tell me about yourself.",()=>GardenTalk(person,0));
            AudienceChoice(1,"What is your opinion of the Latin Church?",()=>GardenTalk(person,1));
            if(ChurchCourt.CanReconcile && DailyLifeEvents.I("iLifeChurchReconciled")==0)
                AudienceChoice(2,"Debate theology and seek an accord with Isidore",ReconcileChurchmen);
            return;
        }
        if(person==7){
            AudiencePage(person,topic<0?Salutation(person):topic==1?GardenConversations.Florence:GardenConversations.Introduction(person));
            AudienceChoice(0,"Tell me about yourself",()=>GardenTalk(person,0));
            AudienceChoice(1,"How should I think about the Union of Florence?",()=>GardenTalk(person,1));
            return;
        }
        if(person==1||person==2){
            string passage=topic<0?Salutation(person):topic==0?GardenConversations.Introduction(person):
                person==1?GardenConversations.FleetAssessment():GardenConversations.Siege(person);
            AudiencePage(person,passage);
            AudienceChoice(0,"Tell me about yourself",()=>GardenTalk(person,0));
            AudienceChoice(1,person==1?"What is your opinion of our fleet?":"What do you make of the siege?",()=>GardenTalk(person,1));
            if(person==1)AudienceChoice(2,"Tell me about 1204. Why do you defend the City now?",DiedoOn1204);
            else AudienceChoice(2,"You have a request for me?",NotarasRequest);
            return;
        }
        string text=topic<0?Salutation(person):topic==0?GardenConversations.Introduction(person):topic==1?GardenConversations.Siege(person):GardenConversations.Advice(person);
        AudiencePage(person,text);
        AudienceChoice(0,"Tell me about yourself",()=>GardenTalk(person,0));
        AudienceChoice(1,"What do you make of the siege?",()=>GardenTalk(person,1));
        AudienceChoice(2,"What should I attend to?",()=>GardenTalk(person,2));
        if(CharacterQuestions.For(person)!=null)AudienceChoice(3,"Was there something you wished to ask me?",()=>PersonalQuestion(person));
    }
    void ReconcileChurchmen()
    {
        AudiencePage(ChurchCourt.Gennadios,"‘Tell me, Majesty. If the Cardinal and I cannot agree on the procession of the Holy Spirit, what agreement do you expect either of us to keep?’");
        AudienceChoice(0,"Accept the decree of Florence as binding on your conscience.",()=>ChurchDebateResult(false));
        AudienceChoice(1,"Keep your convictions. Give Isidore your word that you will defend the City together.",()=>ChurchDebateResult(true));
        AudienceChoice(2,"Let the arguments be settled by whichever side sends soldiers.",()=>ChurchDebateResult(false));
    }
    void ChurchDebateResult(bool accepted)
    {
        string reply=accepted && ChurchCourt.Reconcile()
            ?"‘Then I can give him my word. I shall dispute with him again, Majesty, but when the City calls on us, he will find me here.’"
            :"‘I cannot bring him an agreement I could not keep. Ask something of me that is within my power, Majesty.’";
        SaveGames.Checkpoint();
        AudiencePage(ChurchCourt.Gennadios,reply);
        AudienceChoice(0,"Return to our conversation",()=>GardenTalk(ChurchCourt.Gennadios,-1));
    }

    void DiedoOn1204()
    {
        int answer=DailyLifeEvents.I("iLifeDiedo1204");
        string words="‘I cannot answer for men who died two centuries ago, Majesty. I grieve that Christians fought Christians here and left the Empire weaker for it. Venice has tried, by many deeds since then, to restore its standing with your emperors. Today the Sultan is our common enemy. I hope that, when you see us at our posts, you will know that Venice has not abandoned you in your need.’";
        AudiencePage(1,words+(answer==0?"":answer==1?"\n\nDiedo bows. “You have my word, Majesty.”":"\n\nDiedo lowers his eyes. “I understand why you remember.”"));
        ControlSingleton.Instance.ReturnAction=()=>GardenTalk(1,-1);
        if(answer!=0)return;
        void Reply(bool trust)
        {
            if(DailyLifeEvents.I("iLifeDiedo1204")!=0)return;
            VariableSingleton.SetInt("iLifeDiedo1204",trust?1:2);
            PreparationCampaign.Loyalty(1,trust?10:-10);
            if(!trust)VariableSingleton.ChangePercentFloat("fTroopRep",.02f);
            SaveGames.Checkpoint();DiedoOn1204();
        }
        AudienceChoice(0,"I believe you. I am glad you and the Venetians are here. · +10 loyalty",()=>Reply(true));
        AudienceChoice(1,"I cannot forget what was done to my ancestors. · −10 loyalty, +2 army morale",()=>Reply(false));
    }

    void NotarasRequest()
    {
        int answer=DailyLifeEvents.I("iLifeNotarasFamily");
        string request="‘My Emperor, I have a request. My family has served the Empire long and faithfully. I have never seen it in greater danger. Allow me to send my family to Italy. I would be forever grateful. I shall stay here, by your side.’";
        AudiencePage(2,request+(answer==0?"":answer==1?"\n\nNotaras bows. “My family will remember what you have done.”":"\n\nNotaras bows without speaking."));
        ControlSingleton.Instance.ReturnAction=()=>GardenTalk(2,-1);
        if(answer!=0)return;
        for(int i=0;i<screen.transform.childCount;i++)
            if(screen.transform.GetChild(i).name=="Return")screen.transform.GetChild(i).gameObject.SetActive(false);
        var farewell=questions.Find("Response 4");
        if(farewell)farewell.gameObject.SetActive(false);
        var control=ControlSingleton.Instance;
        control.ReturnAction=NotarasRequest;control.SuppressHudBack=true;control.ImperialCouncilShortcut=null;
        void Reply(bool allow)
        {
            if(DailyLifeEvents.I("iLifeNotarasFamily")!=0 || allow&&Horn.Outside<1)return;
            VariableSingleton.SetInt("iLifeNotarasFamily",allow?1:2);
            PreparationCampaign.Loyalty(2,allow?20:-10);
            if(allow)
            {
                VariableSingleton.ChangeInt("iShips",-1);
                foreach(string faction in new[]{"fPeopleRep","fNobleRep","fTroopRep","fPriestRep"})
                    if(Random.Range(0,2)==0)VariableSingleton.ChangePercentFloat(faction,-.01f);
            }
            DecisionJournal.Record("notaras-family","Notaras’s request",allow?"The Emperor granted a warship to take Notaras’s family to Italy. Notaras remained in the City.":"The Emperor refused passage for Notaras’s family.",true);
            control.SuppressHudBack=false;
            SaveGames.Checkpoint();NotarasRequest();
        }
        AudienceChoice(0,"Approved · 1 warship, +20 loyalty, possible loss of faction support",()=>Reply(true));
        var button=questions.Find("Response 0").GetComponent<Button>();
        button.interactable=Horn.Outside>0;
        if(!button.interactable)CampaignChoiceTooltip.Attach(button,"Requires one warship.");
        AudienceChoice(1,"Not approved · −10 loyalty",()=>Reply(false));
    }

    private void PersonalQuestion(int person)
    {
        if(!GardenConversations.Available(person)){Location(conversationLocation);return;}
        var exchange=CharacterQuestions.For(person);if(exchange==null)return;
        int chosen=DailyLifeEvents.I("iLifeQuestionReply"+person)-1;
        string passage=exchange.Question;
        if(chosen>=0&&chosen<exchange.Replies.Length)passage+="\n\n<b>Your reply</b>\n"+exchange.Replies[chosen]+"\n\n"+exchange.Responses[chosen];
        AudiencePage(person,passage);
        ControlSingleton.Instance.ReturnAction=()=>GardenTalk(person,-1);
        if(chosen<0)for(int i=0;i<exchange.Replies.Length;i++){
            int answer=i;
            AudienceChoice(i,exchange.Replies[i],()=>{VariableSingleton.SetInt("iLifeQuestionReply"+person,answer+1);PersonalQuestion(person);});
        }
        AudienceChoice(3,"Return to our conversation",()=>GardenTalk(person,-1));
    }

    Transform questions;
    static readonly Color Ink=new Color(.20f,.105f,.055f);
    void AudiencePage(int person,string passage)
    {
        Open("","");ControlSingleton.Instance.ReturnAction=()=>Location(conversationLocation);
        foreach(Transform child in screen.transform)child.gameObject.SetActive(false);
        var rim=CampaignHUD.Panel(screen.transform,"Illuminated folio",new Vector2(.025f,.055f),new Vector2(.975f,.945f));
        rim.GetComponent<Image>().color=ImperialTheme.Gold;
        var page=CampaignHUD.Panel(rim.transform,"Parchment",new Vector2(.002f,.005f),new Vector2(.998f,.995f));
        page.GetComponent<Image>().color=new Color(.94f,.82f,.62f);
        var paper=new GameObject("Vellum grain",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
        paper.transform.SetParent(page.transform,false);paper.rectTransform.anchorMin=Vector2.zero;paper.rectTransform.anchorMax=Vector2.one;paper.rectTransform.offsetMin=paper.rectTransform.offsetMax=Vector2.zero;
        paper.texture=Resources.Load<Texture2D>("UI/PalaceLibrary/sunset");paper.uvRect=new Rect(.43f,.07f,.53f,.86f);paper.raycastTarget=false;
        var sheet=page.transform;
        var mount=CampaignHUD.Panel(sheet,"Portrait mount",Vector2.zero,new Vector2(.28f,1));
        mount.GetComponent<Image>().color=new Color(.115f,.061f,.042f);
        CharacterPortraits.Draw(mount.transform,person,new Vector2(.05f,.24f),new Vector2(.95f,.95f));
        var name=CampaignHUD.Label(mount.transform,GardenConversations.Name(person),new Vector2(.035f,.115f),new Vector2(.965f,.26f),32);
        name.alignment=TextAlignmentOptions.Center;name.enableAutoSizing=true;name.fontSizeMin=19;name.fontSizeMax=32;
        var role=CampaignHUD.Explanation(mount.transform,person==KjoldCourtOrders.Storyteller?"Storyteller":GardenConversations.Role(person),new Vector2(.045f,.025f),new Vector2(.955f,.135f),21);
        role.alignment=TextAlignmentOptions.Center;role.color=ImperialTheme.Gold;
        var heading=CampaignHUD.Label(sheet,new[]{"The Imperial Palace","The Palace Garden","Hagia Sophia"}[conversationLocation],new Vector2(.305f,.85f),new Vector2(.68f,.96f),29);
        heading.color=Ink;heading.alignment=TextAlignmentOptions.Center;
        var rule=CampaignHUD.Panel(sheet,"Rubric",new Vector2(.33f,.843f),new Vector2(.655f,.847f));rule.GetComponent<Image>().color=new Color(.57f,.30f,.13f);
        var view=CampaignHUD.Panel(sheet,"Conversation reading",new Vector2(.306f,.08f),new Vector2(.678f,.80f));
        view.GetComponent<Image>().color=Color.clear;view.AddComponent<RectMask2D>();
        var label=CampaignHUD.Label(view.transform,passage,Vector2.zero,Vector2.one,26);label.color=Ink;
        label.alignment=TextAlignmentOptions.TopLeft;label.enableWordWrapping=true;label.overflowMode=TextOverflowModes.Overflow;
        label.lineSpacing=6;label.paragraphSpacing=9;
        var cr=label.rectTransform;cr.anchorMin=new Vector2(0,1);cr.anchorMax=Vector2.one;cr.pivot=new Vector2(.5f,1);cr.anchoredPosition=Vector2.zero;
        Canvas.ForceUpdateCanvases();
        var area=view.GetComponent<RectTransform>();
        cr.sizeDelta=new Vector2(0,Mathf.Max(area.rect.height,label.GetPreferredValues(passage,area.rect.width,float.PositiveInfinity).y+12));
        var scroll=view.AddComponent<ScrollRect>();scroll.content=cr;scroll.viewport=area;scroll.horizontal=false;scroll.scrollSensitivity=40;scroll.movementType=ScrollRect.MovementType.Clamped;
        if(cr.sizeDelta.y>area.rect.height)CampaignHUD.AddScrollbar(scroll,sheet,new Vector2(.683f,.08f),new Vector2(.694f,.80f));
        questions=CampaignHUD.Panel(sheet,"Your words",new Vector2(.708f,0),Vector2.one).transform;
        ImperialTheme.Frame(questions.gameObject);
        questions.GetComponent<Image>().color=new Color(.32f,.145f,.065f,.13f);
        AudienceChoice(4,"Farewell",()=>Location(conversationLocation));
    }
    void AudienceChoice(int i,string title,UnityEngine.Events.UnityAction choose)
    {
        float top=i==4?.186f:.944f-i*.185f;
        var option=CampaignHUD.Panel(questions,"Response "+i,new Vector2(.055f,top-(i==4?.123f:.157f)),new Vector2(.945f,top));
        ImperialTheme.Frame(option);
        var surface=option.GetComponent<Image>();surface.color=Color.white;
        option.AddComponent<ButtonAudioBound>();
        var button=option.AddComponent<Button>();button.targetGraphic=surface;
        var colours=button.colors;colours.normalColor=i==4?new Color(.31f,.145f,.08f):new Color(1f,.91f,.74f,.85f);
        colours.highlightedColor=new Color(1,.95f,.76f);colours.selectedColor=colours.normalColor;colours.pressedColor=new Color(.87f,.62f,.34f);
        if(i==4)colours.highlightedColor=new Color(.48f,.23f,.10f);
        button.colors=colours;button.onClick.AddListener(choose);button.onClick.AddListener(ButtonAudio.Play);
        var edge=option.AddComponent<Outline>();edge.effectDistance=new Vector2(1,-1);edge.effectColor=new Color(.47f,.25f,.095f,.8f);
        var caption=CampaignHUD.Label(option.transform,title,new Vector2(.055f,.07f),new Vector2(.945f,.93f),24);
        caption.color=i==4?ImperialTheme.Ivory:Ink;caption.alignment=TextAlignmentOptions.Center;caption.enableAutoSizing=true;caption.fontSizeMin=15;caption.fontSizeMax=24;caption.raycastTarget=false;
    }

    private void FitConversation(){Canvas.ForceUpdateCanvases();BodyHeight(((RectTransform)body.parent).rect.height);}
    private void ConversationText(string text,Vector2 min,Vector2 max){var label=CampaignHUD.Explanation(body,text,min,max,25);label.enableAutoSizing=true;label.fontSizeMin=18;label.fontSizeMax=25;}

    private void FocusCard(Transform row)
    {
        int focus=DailyLifeEvents.I("iFocus",-1);
        bool chosen=focus>=0&&focus<FocusIcon.Names.Length;
        if(chosen)ImperialTheme.Icon(row,focus,new Vector2(.012f,.09f),new Vector2(.103f,.91f));
        CampaignHUD.Label(row,"SIEGE FOCUS",new Vector2(.115f,.70f),new Vector2(.34f,.95f),21).color=ImperialTheme.Gold;
        CampaignHUD.Label(row,chosen?FocusIcon.Names[focus]:"Undecided",new Vector2(.115f,.43f),new Vector2(.36f,.71f),27);
        CampaignHUD.Explanation(row,chosen?FocusIcon.Descriptions[focus]:"",new Vector2(.115f,.04f),new Vector2(.498f,.43f),21);
        var review=CampaignHUD.MakeButton(row,"Review focus",new Vector2(.36f,.50f),new Vector2(.49f,.88f),ReviewFocus);
        CampaignChoiceTooltip.Attach(review,FocusReorganisation.Terms);
    }
    public void ReviewFocus()
    {
        Open("Change strategic focus","Completed preparations keep their rewards. Future focus-dependent choices use the new focus.");ControlSingleton.Instance.ReturnAction=Overview;BodyHeight(1000);
        for(int i=0;i<5;i++)
        {
            int target=i;var row=Row(i,200);ImperialTheme.Icon(row.transform,i,new Vector2(.025f,.12f),new Vector2(.14f,.88f));
            CampaignHUD.Label(row.transform,FocusIcon.Names[i],new Vector2(.17f,.40f),new Vector2(.68f,.90f),26);
            var description=CampaignHUD.Explanation(row.transform,FocusIcon.Descriptions[i],new Vector2(.17f,.08f),new Vector2(.68f,.43f),21);
            description.enableAutoSizing=true;description.fontSizeMin=18;description.fontSizeMax=21;
            string reason=FocusReorganisation.Unavailable(i);
            var button=CampaignHUD.MakeButton(row.transform,reason??("Review · "+FocusReorganisation.Cost.ToString("N0")+" gold"),new Vector2(.71f,.15f),new Vector2(.98f,.85f),()=>ConfirmFocus(target));button.interactable=reason==null;
        }
    }
    public void IntelligenceBriefing()
    {
        const string title="Reading the enemy's actions";
        if(!SiegeIntelligenceBriefing.HasReport){
            var card=(RectTransform)MilitaryCanvas(title,"intelligence","",showSceneHeading:false);
            ControlSingleton.Instance.ReturnAction=Overview;
            card.anchorMin=new Vector2(.51f,.28f);
            card.anchorMax=new Vector2(.97f,.72f);
            CompactText(card,title,.06f,.76f,.94f,.95f,30);
            CampaignHUD.Label(card,SiegeIntelligenceBriefing.Text(),new Vector2(.06f,.26f),new Vector2(.94f,.75f),22);
            CampaignHUD.MakeButton(card,"Siege overview",new Vector2(.18f,.06f),new Vector2(.82f,.23f),Overview);
            return;
        }
        Open(title,"");
        ControlSingleton.Instance.ReturnAction=Overview;BodyHeight(700);
        CampaignHUD.Explanation(body,SiegeIntelligenceBriefing.Text(),new Vector2(.04f,.08f),new Vector2(.96f,.96f),26);
    }
    private void ConfirmFocus(int focus)
    {
        Open("Confirm strategic change",FocusIcon.Names[Mathf.Clamp(CouncilActions.Int("iFocus"),0,4)]+" → "+FocusIcon.Names[focus]);ControlSingleton.Instance.ReturnAction=ReviewFocus;BodyHeight(440);
        CampaignHUD.Explanation(body,"Spend "+FocusReorganisation.Cost.ToString("N0")+" gold. "+(FocusReorganisation.AdviserAvailable?"Sphrantzes allows another change after 30 days while he remains available.":"This uses your one ordinary focus change for the campaign.")+" Completed preparations are retained.",new Vector2(.05f,.38f),new Vector2(.95f,.93f),28);
        bool submitted=false;CampaignHUD.MakeTurnButton(body,"Confirm change",new Vector2(.53f,.08f),new Vector2(.95f,.30f),()=>{if(submitted)return;submitted=true;bool ok=FocusReorganisation.Change(focus,out var report);if(!ok)submitted=false;Finish(ok,report);});
        CampaignHUD.MakeButton(body,"Keep current focus",new Vector2(.05f,.08f),new Vector2(.47f,.30f),ReviewFocus);
    }
}
