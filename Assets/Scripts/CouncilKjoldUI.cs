using TMPro;
using UnityEngine;

public partial class CouncilUI
{
    private void KjoldTalk(int topic=0)
    {
        if(!GardenConversations.Available(GardenConversations.Kjold)){Location(conversationLocation);return;}
        string text=topic==1?KjoldConversations.SecurityAssessment():topic==2?KjoldConversations.Text.guardHistory:topic==3?"‘Put us where the line must hold, Majesty. A Varangian needs muscle like steel and a heart like ice. Send us on an exceptional task or throw us into a breach. But men like these take years to find. Keep some of us together. If it comes to your last hour, you will want us there.’":KjoldConversations.Text.introduction;
        if(topic==1){KjoldConversations.HearSecurity();SaveGames.Checkpoint();}
        AudiencePage(GardenConversations.Kjold,topic<0?Salutation(GardenConversations.Kjold):text);
        AudienceChoice(0,"Tell me about yourself",()=>KjoldTalk(0));
        AudienceChoice(1,"How do you assess my security?",()=>KjoldTalk(1));
        AudienceChoice(2,"Tell me about the Varangian Guard",()=>KjoldTalk(2));
        AudienceChoice(3,"How should I use the Varangian Guard?",()=>KjoldTalk(3));
        if(KjoldConversations.SecurityHeard){questions.Find("Response 4").gameObject.SetActive(false);AudienceChoice(4,"I have orders",KjoldOrders);}
    }
    private void KjoldOrders()
    {
        if(!KjoldCourtOrders.Available){KjoldTalk(0);return;}
        AudiencePage(GardenConversations.Kjold,"“Of course, my Emperor. What are your orders?”");
        var actions=new[]{KjoldCourtOrders.Sentence.Exile,KjoldCourtOrders.Sentence.Imprison,KjoldCourtOrders.Sentence.Execute};
        string[] labels={"Exile a courtier","Imprison a courtier","Execute a courtier"};
        for(int i=0;i<actions.Length;i++){var order=actions[i];AudienceChoice(i,labels[i],()=>KjoldTargets(order));}
        AudienceChoice(3,"Nothing for now",()=>KjoldTalk(1));
    }
    private void KjoldTargets(KjoldCourtOrders.Sentence sentence)
    {
        if(!KjoldCourtOrders.Available){KjoldTalk(0);return;}
        Open("Kjold · "+sentence,"Choose a character currently serving at your court.");ControlSingleton.Instance.ReturnAction=KjoldOrders;
        var targets=KjoldCourtOrders.Targets();BodyHeight(Mathf.Max(200,targets.Count*140));
        for(int i=0;i<targets.Count;i++){
            int person=targets[i];var row=Row(i,140);IllustratedIdentity.Portrait(row.transform,person);
            CampaignHUD.Label(row.transform,KjoldCourtOrders.Name(person),new Vector2(.20f,.25f),new Vector2(.65f,.80f),26);
            CampaignHUD.MakeButton(row.transform,"Review sentence",new Vector2(.70f,.23f),new Vector2(.97f,.78f),()=>KjoldConfirm(person,sentence));
        }
        if(targets.Count==0)CampaignHUD.Label(body,"No eligible courtiers are in your service.",new Vector2(.05f,.25f),new Vector2(.95f,.8f),25);
    }
    private void KjoldConfirm(int person,KjoldCourtOrders.Sentence sentence)
    {
        Open(KjoldCourtOrders.Name(person)+" · "+sentence,"Review your order before it is carried out.");ControlSingleton.Instance.ReturnAction=()=>KjoldTargets(sentence);FitConversation();
        CharacterPortraits.Draw(body,person,new Vector2(.04f,.20f),new Vector2(.31f,.96f));
        ConversationText(KjoldCourtOrders.Review(person,sentence),new Vector2(.36f,.30f),new Vector2(.95f,.95f));
        bool submitted=false;
        CampaignHUD.MakeButton(body,"Confirm sentence",new Vector2(.65f,.08f),new Vector2(.95f,.23f),()=>{
            if(submitted)return;
            if(!KjoldCourtOrders.CarryOut(person,sentence,out var report)){notice.text=report;return;}
            submitted=true;ManagerUI.CommitImperialOrder();SaveGames.Checkpoint();Hide();
            CampaignHUD.Instance.ShowReport("Order carried out",report,()=>{
                CampaignHUD.Instance.DismissReport();
                KjoldOrders();
            });
        });
        CampaignHUD.MakeButton(body,"Cancel",new Vector2(.36f,.08f),new Vector2(.62f,.23f),()=>KjoldTargets(sentence));
    }
    private void CourtSentenceRow(int person,int position)
    {
        var row=Row(position,230);IllustratedIdentity.Portrait(row.transform,person);
        CampaignHUD.Label(row.transform,KjoldCourtOrders.Name(person),new Vector2(.20f,.68f),new Vector2(.97f,.94f),29);
        CampaignHUD.Explanation(row.transform,"Imperial service ended. Unavailable for conversation or command.",new Vector2(.20f,.10f),new Vector2(.61f,.60f),22);
        var stamp=CampaignHUD.Panel(row.transform,"Court sentence stamp",new Vector2(.65f,.25f),new Vector2(.95f,.63f));
        stamp.GetComponent<UnityEngine.UI.Image>().color=KjoldCourtOrders.For(person)==KjoldCourtOrders.Sentence.Execute?new Color(.28f,.055f,.045f):new Color(.12f,.16f,.20f);
        ImperialTheme.Frame(stamp);CampaignHUD.Label(stamp.transform,KjoldCourtOrders.Stamp(person),new Vector2(.03f,.05f),new Vector2(.97f,.95f),25).alignment=TextAlignmentOptions.Center;
    }
    private void CourtKjoldRow(int position)
    {
        var row=Row(position,230);IllustratedIdentity.Portrait(row.transform,GardenConversations.Kjold);
        CampaignHUD.Label(row.transform,"Kjeld Haraldsson",new Vector2(.20f,.74f),new Vector2(.98f,.98f),29);
        CampaignHUD.Label(row.transform,(CouncilActions.Int("iCommander")==GardenConversations.Kjold?"In service · Appointed commander":"In service")+" · Loyalty: Unquestionable",new Vector2(.20f,.53f),new Vector2(.98f,.75f),22);
        CampaignHUD.Explanation(row.transform,"Varangian officer · Imperial Guard",new Vector2(.20f,.09f),new Vector2(.60f,.52f),22);
        CourtBonuses(row.transform,GardenConversations.Kjold);
        CourtSpeak(row.transform,GardenConversations.Kjold);
    }
}
