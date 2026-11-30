using TMPro;
using UnityEngine;
using UnityEngine.UI;

public partial class CampaignHUD
{
    const string CouncilGuideSeen = "iCouncilGuideSeen";
    ManagerUI guideCouncil;
    bool guideOpen;

    static readonly (string Title, string Brief, string Detail)[] CouncilGuide = {
        ("Siege overview",
         "Check the condition of the city before spending your next turn. Compare the food remaining, the weakest source of support and any relief already on its way.",
         "The food estimate uses the current stock and daily demand. One provision feeds 1,000 people for a day. Treat the estimate as a snapshot: changes in the population, treatment at the infirmary and incoming supplies can change how long the stores last."),
        ("Military and recruitment",
         "Recruit troops early enough for them to reach the walls. Visit the infirmary to see how many wounded could return to duty.",
         "New recruits enter a queue with a ready date. Troops receiving drills remain available while their training improves. Wounded taken to the infirmary are out of action until they complete 15 days of treatment, with the pace limited by the monks and provisions available."),
        ("Fleet",
         "Give the ships a mission that matches your immediate need. A fleet guarding the city serves a different purpose from one sent away on an operation.",
         "The fleet and the harbour chain both matter to the Golden Horn. The chain protects the harbour entrance. Control of the Bosphorus affects routes through the strait separately. Check a mission’s commitments and return time before you dispatch ships."),
        ("Spies and intelligence",
         "Send agents to learn what the Ottoman camp is doing and to disrupt its preparations. Use counterespionage to hunt spies inside the city.",
         "Your agents in the enemy camp and Ottoman spies inside the city are separate counts. Deeper operations require enough agents in position. Read each operation’s requirements and risks before committing the turn."),
        ("The Palace",
         "Speak to your court and visit the palace rooms. Use conversations to understand what your advisers want before asking them to support you.",
         "A character’s loyalty belongs to that person. The Senate tracks the support of whole groups. Court appointments and favours can matter well after the conversation in which you make them."),
        ("Rest",
         "Rest when the Emperor needs time to recover or when you are ready to move on. Check your pending orders and supplies before you confirm.",
         "Rest advances the campaign through the normal turn sequence. Scheduled arrivals and other dated effects resolve as time passes. During the siege the Ottomans also have their own activity phase."),
        ("Defence of the walls",
         "Inspect the active line and repair it before the next assault. Check which line the defence will fall back to before ordering a retreat.",
         "The landward defence has outer, middle and inner lines. Repair orders use engineering capacity and materials. The sea walls have their own garrison and integrity. Review both when a coastal attack is expected."),
        ("The Senate",
         "Meet the groups whose support keeps the city functioning. Attend to a delegation when its support is falling and check what its demands will cost.",
         "The army, townspeople, nobility and clergy have separate support values. The city can fall politically before its walls give way. Galata’s entry reflects who governs it, including Giovanni’s loyalty if he takes control."),
        ("Diplomacy and court",
         "Look beyond the city for grain, troops and allies. Check current goodwill and allow time for any help to arrive.",
         "An agreement and its delivery are separate steps. Check whether aid is promised, travelling, or already available. Some agreements require an envoy or a specific concession, and transport can face delays or hazards."),
        ("Research and Rediscovery",
         "Spend Secrets to unlock an improvement suited to your plans. Visit Monastic Research to assign monks between the infirmary and study.",
         "Unlocking a technology spends the displayed Secrets immediately. During the siege, assigned monks produce research progress toward another Secret. At the standard rate one assigned monk contributes one point per day, and 1,000 points produce a Secret. Monks assigned to research cannot tend the wounded at the same time."),
        ("Treasury and market",
         "Buy what the city needs and compare the market’s capacity with the rate you consume supplies. Arrange other sources of grain before the stock runs low.",
         "A market purchase is limited by the supply available that day. A full purchase can still cover only part of the city’s daily needs. Use the food estimate and the arrival dates of shipments to decide how early to act."),
        ("Decision Journal",
         "Revisit your earlier orders and their outcomes. Use the journal to reconnect a new development with the decision that set it in motion.",
         "Reading a past entry does not run the event again. Use the recorded outcomes to review what actually changed and the strategic summaries to see which commitments are still pending.")
    };

    public void ObserveCouncilForGuide(ManagerUI council)
    {
        guideCouncil = council;
    }

    void CheckCouncilGuide()
    {
        if (guideCouncil == null || !guideCouncil.isActiveAndEnabled || HasModal || ended ||
            SaveGames.Automated || SaveGames.PendingResume != null || AssaultPractice.Active ||
            DailyLifeEvents.I(CouncilGuideSeen) > 0 || !SaveGames.CanCheckpointCouncil) return;

        guideOpen = true;
        DrawCouncilGuide(-2);
    }

    void DrawCouncilGuide(int step, bool detail = false)
    {
        if (modal != null) {
            modal.SetActive(false);
            Destroy(modal);
        }

        modal = Panel(canvas.transform, "Imperial Council guide", Vector2.zero, Vector2.one);
        modal.GetComponent<Image>().color = new Color(.015f, .022f, .034f, .64f);
        var card = Panel(modal.transform, "Guide card", new Vector2(.235f,.225f), new Vector2(.765f,.775f));
        ImperialTheme.Panel(card);

        string title = step < 0 ? "Imperial Council" : CouncilGuide[step].Title;
        string copy = step == -2
            ? "You are in " + VariableSingleton.GetDate().Year + ". The campaign begins in 1452 with one turn per month. When the siege begins on 6 April 1453, turns become daily.\n\nOrders marked with this hourglass move time forward."
            : step == -1 ? "Tour the council to see what each room is for."
            : detail ? CouncilGuide[step].Detail : CouncilGuide[step].Brief;

        var heading = Label(card.transform,title,new Vector2(.07f,.77f),new Vector2(.93f,.94f),40);
        heading.alignment = TextAlignmentOptions.Center;
        if (step >= 0) {
            var progress = Label(card.transform,(detail ? "Additional information · " : "")+(step+1)+" / "+CouncilGuide.Length,
                new Vector2(.07f,.69f),new Vector2(.93f,.78f),20);
            progress.alignment = TextAlignmentOptions.Center;
        }
        var body = Label(card.transform,copy,new Vector2(.09f,step == -2 ? .29f : .34f),new Vector2(.91f,.69f),27);
        body.alignment = TextAlignmentOptions.MidlineLeft;
        body.enableAutoSizing = true;
        body.fontSizeMin = 20;
        body.fontSizeMax = 27;

        if (step == -2) {
            var hourglass = Panel(card.transform,"Turn hourglass example",new Vector2(.46f,.19f),new Vector2(.54f,.30f)).GetComponent<Image>();
            hourglass.sprite = TurnActionButton.Emblem;
            hourglass.color = Color.white;
            hourglass.preserveAspect = true;
            hourglass.raycastTarget = false;
            AddGuideButton(card.transform,"OK",.34f,.66f,()=>DrawCouncilGuide(-1));
        } else if (step == -1) {
            AddGuideButton(card.transform,"I’ll discover it myself",.07f,.49f,FinishCouncilGuide);
            AddGuideButton(card.transform,"Tutorial",.51f,.93f,()=>DrawCouncilGuide(0));
        } else if (detail) {
            AddGuideButton(card.transform,"Return",.34f,.66f,()=>DrawCouncilGuide(step));
        } else {
            if (step > 0) AddGuideButton(card.transform,"Previous",.06f,.25f,()=>DrawCouncilGuide(step-1));
            AddGuideButton(card.transform,"Additional information",.265f,.735f,()=>DrawCouncilGuide(step,true));
            if (step+1 < CouncilGuide.Length)
                AddGuideButton(card.transform,"Next",.75f,.94f,()=>DrawCouncilGuide(step+1));
            else
                AddGuideButton(card.transform,"Done",.75f,.94f,FinishCouncilGuide);
        }
    }

    static void AddGuideButton(Transform parent,string label,float left,float right,UnityEngine.Events.UnityAction action)
    {
        var control = MakeButton(parent,label,new Vector2(left,.055f),new Vector2(right,.175f),action);
        ImperialTheme.Button(control);
        var caption = control.GetComponentInChildren<TMP_Text>();
        caption.fontSizeMin = 14;
        caption.fontSizeMax = 24;
    }

    void FinishCouncilGuide()
    {
        guideOpen = false;
        VariableSingleton.SetInt(CouncilGuideSeen,1);
        DismissReport();
        SaveGames.Checkpoint();
    }
}
