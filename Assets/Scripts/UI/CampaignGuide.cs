using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public static class CampaignGuide {
    static GameObject panel;
    static readonly string[] Titles={"Your campaign","Preparation and repeat preparation","Ottoman actions","Spies, research and relief"};
    static readonly string[] Pages={
        "<b>Before the siege</b>\nBegin in January 1452. Dated events anchor the calendar; flexible months let you choose one preparation from the available pool. You cannot complete every project. Some preparations require career achievements earned across campaigns.\n\n<b>A siege day</b>\nInspect the council screens and make affordable purchases. An hourglass marks orders that finish council business. Resting does the same. Resolve the day's event, then read the Ottoman report. An assault may require a decision at the breach. Advancing the calendar consumes food and advances incoming aid and other timed consequences.\n\n<b>Holding the walls</b>\nRepairs preserve the current line. If an assault breaches it, enough Varangians can hold the breach at the stated cost; otherwise the defenders fall back. When the last wall falls, the surviving garrison makes its final stand. Protect your own health as well as the army.\n\nSpace / Enter advances narrative text. Escape returns or opens the campaign menu. Checkpoints resume at management.",
        "<b>Choosing preparations</b>\nEach flexible slot spends a month on one available preparation. Fixed milestones still occur on their dates. A preparation normally leaves the pool after selection; read its conditions and costs before committing. Achievement locks refer to your main-menu career achievements, not accomplishments in another event.\n\n<b>Repeat preparation = restart at the siege</b>\nWhen you reach the siege, the game records a preparation snapshot. This menu option loads that snapshot: the resulting forces, resources, decisions and relationships. It skips the preparation months rather than making you choose them again. Later siege losses and gains are not carried back into it.\n\nTo change your preparation decisions, choose New campaign. To resume your latest progress, choose Continue checkpoint. A later campaign that reaches the siege replaces the stored preparation snapshot.",
        "<b>Bombardment</b> — Each Ottoman cannon removes one percentage point from the current wall.\n<b>Fill the moat</b> — Labourers reduce the moat's protection by roughly 9–20 points.\n<b>Build a ramp</b> — The siege ramp gains 10–20 points of progress.\n<b>Build tower / ram</b> — The corresponding siege engine becomes available to the enemy.\n<b>Bring another cannon</b> — Ottoman artillery increases by one.\n<b>Assault</b> — Balkan troops, irregulars or Janissaries attack. The battle report shows losses and whether a breach needs your decision.\n<b>Secure provisions</b> — When Ottoman stores run out, they spend the day resupplying instead of attacking; 1% of remaining irregulars desert and 15 days of stores arrive.\n<b>Attack Galata</b> — Possible when Galata is held by you or Giovanni; its defences face a separate attack.\n<b>Operations delayed</b> — No Ottoman land action that turn. Remaining delay drops by one; food consumption and naval pressure continue.\n<b>No major operation completed</b> — The Ottomans carried out no major land action today.\n\nThe enemy chooses tactics according to the moat and current wall condition.",
        "<b>Enemy camp alert</b>\nThis is Ottoman counter-intelligence awareness, from 0 to 100%. Zero means the camp is not alerted; it does not mean your missions cannot fail. Operations show their alert increase and agent-loss risk before you commit.\n\n<b>The siege-opening infiltration</b>\nThe 5,000-gold mission seeks local informants. The size of the resulting network is uncertain; the outcome reports the agents recruited and your new total. Other intelligence preparations have their own stated rewards.\n\n<b>Research</b>\nSecrets pay for research. An active technology is highlighted in gold and remains in effect; it cannot be purchased twice.\n\n<b>Committed relief</b>\nA request can be declined. Accepted expeditions appear in Diplomacy with their full promised cargo and days until arrival. The briefing identifies the next arrival and counts all committed expeditions. Expediting an accepted expedition spends gold to shorten its remaining journey."
    };
    public static void Show(Transform parent,int page=0)
    {
        Draw(parent,page,-1);
    }

    static void Draw(Transform parent,int page,int topic)
    {
        if(panel!=null){ panel.SetActive(false); Object.Destroy(panel); }
        var articles=CampaignHUD.MechanicsArticles().ToArray();
        bool index=topic>=0;
        panel=CampaignHUD.Panel(parent,"Campaign guide",new Vector2(.045f,.055f),new Vector2(.955f,.945f));
        ImperialTheme.Panel(panel);
        var heading=CampaignHUD.Label(panel.transform,index?"Full list of mechanics":"How to play",new Vector2(.035f,.865f),new Vector2(.965f,.98f),36);
        heading.color=ImperialTheme.Gold;
        float left=index?.36f:.055f;
        var card=CampaignHUD.Panel(panel.transform,"Guide reading panel",new Vector2(left,.15f),new Vector2(.965f,.865f));
        ImperialTheme.Panel(card,false);
        var title=CampaignHUD.Label(card.transform,index?articles[topic].Title:Titles[page],new Vector2(.035f,.84f),new Vector2(.965f,.975f),30);
        title.color=ImperialTheme.Gold;
        var viewport=CampaignHUD.Panel(card.transform,"Reading area",new Vector2(.035f,.045f),new Vector2(.94f,.82f));
        viewport.GetComponent<Image>().color=Color.clear;
        viewport.AddComponent<RectMask2D>();
        var label=CampaignHUD.Label(viewport.transform,index?articles[topic].Body:Pages[page],new Vector2(0,1),Vector2.one,25);
        var rect=label.rectTransform;
        rect.pivot=new Vector2(.5f,1);
        label.alignment=TextAlignmentOptions.TopLeft;
        var fitter=label.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit=ContentSizeFitter.FitMode.PreferredSize;
        var scroll=viewport.AddComponent<ScrollRect>();
        scroll.viewport=(RectTransform)viewport.transform;
        scroll.content=rect;
        scroll.horizontal=false;
        scroll.movementType=ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity=42;
        CampaignHUD.AddScrollbar(scroll,card.transform,new Vector2(.95f,.045f),new Vector2(.967f,.82f));
        if(index){
            float height=.70f/articles.Length;
            for(int i=0;i<articles.Length;i++){
                int select=i;
                float top=.855f-i*height;
                var tab=GuideButton(articles[i].Title,.035f,.34f,top-height+.009f,top,()=>Draw(parent,page,select));
                if(i==topic){
                    tab.interactable=false;
                    tab.GetComponentInChildren<TMP_Text>().color=ImperialTheme.Gold;
                }
            }
            GuideButton("Back to How to play",.035f,.34f,.03f,.12f,()=>Show(parent,page));
        }else{
            GuideButton("Previous",.055f,.225f,.03f,.12f,()=>Show(parent,(page+Titles.Length-1)%Titles.Length));
            GuideButton("Next",.24f,.41f,.03f,.12f,()=>Show(parent,(page+1)%Titles.Length));
            GuideButton("Full list of mechanics",.43f,.74f,.03f,.12f,()=>Draw(parent,page,0));
        }
        GuideButton("Return to menu",.76f,.965f,.03f,.12f,()=>Object.Destroy(panel));
    }

    static Button GuideButton(string caption,float left,float right,float bottom,float top,UnityEngine.Events.UnityAction action)
    {
        var button=CampaignHUD.MakeButton(panel.transform,caption,new Vector2(left,bottom),new Vector2(right,top),action);
        ImperialTheme.Button(button);
        return button;
    }
}
