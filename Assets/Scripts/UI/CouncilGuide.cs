using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public partial class CampaignHUD
{
    const string CouncilGuideSeen = "iCouncilGuideSeen";
    ManagerUI guideCouncil;
    bool guideOpen;
    bool guideShowsStatus;

    internal bool CanShowCampaignStatTooltip => !HasModal || (guideOpen && guideShowsStatus);

    static readonly (string Title, string Brief, string Detail)[] CouncilGuide = {
        ("Campaign status",
         "At the top of the screen you can see the Emperor’s vitality, gold, population, materials, provisions and Secrets, along with your troops and the support of the city’s factions. Hover over any icon or number for more information.",
         null),
        ("Siege overview",
         "See the state of the siege in one place. Compare your defences, supplies, reinforcements and support to decide what needs attention first. Open the relevant council screen for a fuller report or to issue orders.",
         null),
        ("Military and recruitment",
         "Organise and build up your army. You have four core troop types.\n\n"
         + "• <b>Archers.</b> Your main source of damage as enemies advance. Their volleys thin the assault before it reaches the walls.\n"
         + "• <b>Infantry.</b> Your cheapest recruits. They do their most important work when the enemy reaches the walls and the fighting closes.\n"
         + "• <b>Cavalry.</b> Expensive and well trained, cavalry can fight dismounted on the walls or ride out to strike at the besiegers. Swift enough to answer a landing and return to the land walls, they serve as the Emperor’s mobile reserve.\n"
         + "• <b>Varangian Guard.</b> Bound by an oath of unquestionable loyalty, the Varangians guard the Emperor’s person and undertake his most dangerous missions. They can reinforce the waterfront, fight in the streets and hold a breach at the cost of their lives.",
         "<b>Recruitment</b>\nOrders enter a queue with a ready date. Recruit before you need the troops. Drilling existing soldiers improves their training while they remain available for duty.\n\n"
         + "<b>Wounded and the infirmary</b>\nSome battle casualties are wounded and taken out of action. Those admitted need 15 days of treatment before returning to duty. Monks assigned to care and available provisions limit treatment.\n\n"
         + "<b>Manpower</b>\nThe local pool is one tenth of the city’s population. Regulars already serving, queued recruits, regular wounded, and commitments such as specialist crews reduce how many people remain available. Foreign regulars do not draw from the local pool.\n\n"
         + "<b>Varangian Guard</b>\nThe Guard can intervene in threats to the Emperor and fight at a breach. You can recruit five per calendar month before the siege, or five per seven-day siege period. They take 30 days to train. If Kjeld commands, the allowance rises to ten and training takes 15 days."),
        ("Fleet",
         "Access to the sea has helped Constantinople survive for centuries. While the army holds the walls, your ships can defend the harbour, bring in grain and volunteers, or raid Ottoman shipping. New warships are costly, and a risky battle can cost you ships and crews you still need to survive the siege.",
         "<b>The harbour chain</b>\nThe chain blocks the entrance to the Golden Horn while its defences hold. The Ottomans can try to breach the anchorage or bring ships overland behind it. The Bosphorus is a separate passage, and the Crimean grain mission depends on it staying open.\n\n"
         + "<b>Mission commitments</b>\nStanding orders govern the ships outside the chain. To raid or collect volunteers, you must at least contest the seas. If the Ottomans gain control, those missions pause. Ships inside the Horn support the walls even when the outer fleet sails. Only ships outside the Horn contest the sea.\n\n"
         + "<b>Fleet reports</b>\nReporting missions deliver results after 14–21 active siege days. Changing orders restarts that interval. Defending the Golden Horn produces no routine reports.\n\n"
         + "<b>Land defence and sea dominance</b>\nMove ships inside the chain to support the walls. If the chain falls, order the fleet to defend the Golden Horn to keep that support. Either side dominates at sea when it has more than one and a half times the other side’s operational ships. Otherwise the waters are contested."),
        ("Spies and intelligence",
         "Reports from the camp. Orders from the shadows.\n\nThe Roman Empire has long relied on spies. So have its enemies. Keep track of three groups.\n\n"
         + "• <b>Our agents in the Ottoman camp.</b> Each agent reveals more about the army and its plans. An attempt on Mehmed’s life requires deep infiltration and can fail with serious consequences.\n"
         + "• <b>Our agents in Ottoman provinces.</b> In former imperial lands, Greek-speaking communities and people loyal to the Emperor can be sources of information. Provincial reinforcements take time to reach the camp. Agents can track supplies and troops, disrupt preparations and help raise a rebellion.\n"
         + "• <b>Enemy spies in Constantinople.</b> The Ottomans may send new infiltrators during the siege to sabotage the city. Their numbers are initially hidden. Use counter-espionage to hunt them.",
         "<b>Launching operations</b>\nReview the cost, risk of losing an agent and effect on camp alert before committing. Camp operations can cost 1,000 gold or one Secret. A more alert camp makes most future operations riskier.\n\n"
         + "<b>Preparing a rebellion</b>\nUse War Beyond the Walls to build provincial networks and review local conditions. Prepare support before you commit to an uprising.\n\n"
         + "<b>Rebellions</b>\nAn uprising can draw Ottoman attention and resources away from Constantinople. Track the fighting and resolve who governs the province when the opportunity arises.\n\n"
         + "<b>Delaying Ottoman operations</b>\nDisruption buys time by adding days to the delay shown in the intelligence summary. Use the breathing room for repairs or arrivals.\n\n"
         + "<b>Agents in the Ottoman camp</b>\nEach additional agent unlocks another report or option.\n"
         + "• <b>1.</b> Ottoman field army strength and counts by troop type.\n"
         + "• <b>2.</b> Guns, siege works, ladders and shields. Compare stocks with what the enemy can deploy in one assault.\n"
         + "• <b>3.</b> Ottoman fleet strength.\n"
         + "• <b>4.</b> Camp provisions, daily rations and estimated days of food.\n"
         + "• <b>5.</b> Ottoman morale and assault effectiveness.\n"
         + "• <b>6.</b> Detailed intelligence on informed choices, including exact odds and known commitments or rewards.\n"
         + "• <b>7.</b> The next Ottoman operation.\n"
         + "• <b>8.</b> The number of enemy spies in the city and the Ottoman assessment of your defences.\n"
         + "• <b>9.</b> The Ottoman strategic plan and the Sultan’s fury.\n"
         + "• <b>10.</b> The option to review an attempt on Mehmed’s life."),
        ("The Palace",
         "Visit the palace rooms and speak with your advisers, companions and guests. Conversations reveal what each person wants and where their loyalties lie. Court appointments and favours can bear fruit well after the conversation in which you make them. The Senate tracks the support of wider groups in the city.",
         null),
        ("Rest",
         "Rest restores 7–15 vitality and ends council business for the turn. Make your purchases first. During the siege, resolve the day’s event and face the Ottoman response. As each day passes, the city draws on its stores and relief draws nearer.",
         "Some events appear automatically as the campaign advances. Others need a certain date, situation or earlier decision. Read the choices and select one. It can change resources, relationships, or what happens later. Watch for the hourglass on choices that advance time."),
        ("Defence of the walls",
         "Inspect the active line, its garrison and its condition before the next assault. Repair orders use engineers and materials. The landward defence has outer, middle and inner lines, so check where the army will fall back before ordering a retreat. The two coastal watches draw on the same garrison.",
         "<b>The moat</b>\nThe moat slows attackers on the approach and gives defenders more time to fire. At full depth it adds 30% to archer and land gun fire. While you hold the outer wall, send infantry or paid citizens through Special actions to restore the moat. If a ramp occupies the ditch, ride out to break it up first.\n\n<b>Sally out</b>\nUnder Special actions, choose a cavalry contingent and an objective. Raid provisions, disrupt the siege works or cover a work party. A sally ends the day. Larger parties risk being cut off on the way home.\n\n"
         + "<b>The sea walls</b>\nEach enemy ship calls for five archers and ten infantry. A full watch leaves a 1% chance of a landing during an assault. Guns assigned here cannot fire on the land front.\n\n"
         + "<b>Ottoman siege engines</b>\nThe Ottomans gather ladders and shields before an assault. Ramps and towers help their men reach the defenders. Battering rams threaten the gates, and arrow shields protect troops on the approach. Check the progress of the works before deciding where to reinforce.\n\n"
         + "<b>Cannons</b>\nYour guns help break up assaults. Keep ammunition in reserve, and use counter-battery fire when you have unlocked it to destroy Ottoman guns. Ottoman bombardment damages the walls, so track their batteries and repair the line while you have time."),
        ("The Senate",
         "The Senate is where you manage relations with the city’s four factions and with Galata. Each delegation can attend one Imperial Audience every ten days. Hear its concerns before choosing your response. A collapse in domestic support can end the campaign before the walls give way.",
         "• <b>The army.</b> Soldiers respond to pay, morale and the choices you make when committing them to battle.\n"
         + "• <b>The townspeople.</b> Food, civilian hardship and how you share the burden of the siege affect public support.\n"
         + "• <b>The nobility.</b> The great families take an interest in their privileges, appointments and demands on their wealth.\n"
         + "• <b>The clergy.</b> Religious policy, especially the Union of Florence, can decide how firmly the Church backs you.\n"
         + "• <b>Galata.</b> The Genoese colony across the Golden Horn has its own interests. Your treatment of its trade and autonomy can change its goodwill. If Giovanni takes control, his personal loyalty takes the place of Galata’s goodwill."),
        ("Diplomacy and Court",
         "Diplomacy had long been central to Roman government. By the mid-fifteenth century, Constantinople’s rulers knew the isolated city could scarcely withstand Ottoman power alone. As Emperor, you can bargain for grain, troops or allies. Allow time for help to arrive. An agreement made early may decide whether the city survives.",
         "<b>Foreign aid delivery</b>\nA promise of aid is the first step. Check when an envoy will reach the court, what concessions the agreement requires, and when any troops or cargo are due. At sea, transports unload their cargo and return home. Only warships pledged as aid join your fleet.\n\n"
         + "<b>Mercenaries</b>\nHire troops through brokers. Review the price, the size of the company and when it can enter service before you commit the treasury.\n\n"
         + "<b>Diplomatic attitude</b>\nAttitude ranges from Hostile to Allied. It affects how quickly a resident envoy can build goodwill and whether a court can be asked to enter the war.\n\n"
         + "<b>Goodwill</b>\nGoodwill is the numerical starting point for the odds of securing aid. Church policy, your focus, advisers and events can modify the final chance. Read the breakdown before making a request.\n\n"
         + "<b>War Beyond the Walls</b>\nForeign allies and provincial networks can bring the war to Ottoman territory. Check who is mobilising, where enemy supplies and reinforcements come from, and where a new front might divert them."),
        ("Research and Rediscovery",
         "Greek scholars and manuscripts helped accelerate the Renaissance. Here in Constantinople, scholars and libraries still preserve remarkable knowledge, though much has been lost or left unused. Set monks to search the old manuscripts at Blachernae and invite inventors and travellers from Italy and beyond. Put what they rediscover or invent to work in the city’s defence.",
         "New duties begin the following day. A monk in the library leaves one fewer to tend the wounded. Research begins with the siege. Each monk earns one point a day at 50% clergy support. Clergy support adjusts the rate by up to 10%. Every 1,000 points yield one Secret. Unlocking a technology spends its Secrets immediately."),
        ("Treasury and Granaries",
         "The city eats from the imperial stores. Grain held by merchants must be bought at the Market. Before the siege, prices rise as stocks fall. Lay in supplies while grain is plentiful.",
         "<b>The Market</b>\nA large purchase can cross several price bands. Check the total. During the siege each provision costs 10 gold. Control of the sea determines how much grain reaches the Market. Ottoman dominance stops imports.\n\n"
         + "<b>Taxation</b>\nThe rate at the start of each siege week governs that week’s collection. Heavy taxes cost support across all four factions. Forgo the levy to gain favour with one.\n\n"
         + "<b>Daily rations</b>\nCompare days of food with the next delivery. Reduced rations stretch your stores at the cost of public support. If grain runs short, the city issues what it can."),
        ("Decision Journal",
         "Use the journal to check where the campaign stands and what brought you there.\n\n"
         + "• <b>Strategic Status.</b> Check ongoing conditions, such as whether you accepted the Union of Florence or stayed on the Orthodox path.\n"
         + "• <b>Palace Administration.</b> Look up purchases, recruitment orders, losses and other public reports by date.\n"
         + "• <b>Emperor’s Decisions.</b> Find events by date and title. Review the original choices, see what you selected and open its recorded outcome.",
         null),
        ("Curiosities and discoveries",
         "Hover over figures, emblems and orders to see costs, requirements and current status. Look beyond the menus. Hover over the scenery for objects you can inspect, such as the shelves in the palace library. Try speaking to people you meet along the way. A careful look or a conversation can uncover stories, opportunities or Secrets.",
         null)
    };

    RectTransform guideRestControl;

    public void ObserveCouncilForGuide(ManagerUI council, RectTransform restControl)
    {
        guideCouncil = council;
        guideRestControl = restControl;
    }

    void CheckCouncilGuide()
    {
        if (guideCouncil == null || !guideCouncil.isActiveAndEnabled || HasModal || ended ||
            DirectorReview.Active || SaveGames.Automated || SaveGames.PendingResume != null || AssaultPractice.Active ||
            DailyLifeEvents.I(CouncilGuideSeen) > 0 || !SaveGames.CanCheckpointCouncil) return;

        guideOpen = true;
        DrawCouncilGuide(-1);
    }

    void DrawCouncilGuide(int step, bool detail = false)
    {
        if (modal != null) {
            modal.SetActive(false);
            Destroy(modal);
        }

        modal = Panel(canvas.transform, "Imperial Council guide", Vector2.zero, Vector2.one);
        var shade = modal.GetComponent<Image>();
        shade.color = new Color(.015f, .022f, .034f, .22f);
        guideShowsStatus = step == 0;
        if (guideShowsStatus) {
            // Keep the status hover targets reachable while blocking council orders and the campaign menu.
            shade.raycastTarget = false;
            Panel(modal.transform,"Council input shield",Vector2.zero,new Vector2(1,.88f)).GetComponent<Image>().color = Color.clear;
            Panel(modal.transform,"Menu input shield",new Vector2(.885f,.88f),Vector2.one).GetComponent<Image>().color = Color.clear;
        }

        bool compact = step < 0 || (!detail && (step == 0 || step == 1 || step == 5 || step == 6 || step == 11));
        var cardBounds = compact ? Rect.MinMaxRect(.295f,.25f,.705f,.73f)
            : Rect.MinMaxRect(.295f,.18f,.705f,.77f);
        if (step >= 0) DrawGuidePointer(step,cardBounds);

        var card = Panel(modal.transform, "Guide card", cardBounds.min, cardBounds.max);
        ImperialTheme.Panel(card);

        string title = step == -1 ? "Imperial Council tour" : step == -2 ? "Time and orders" : CouncilGuide[step].Title;
        string copy = step == -2 && VariableSingleton.HasSiegeStarted()
            ? "Each turn of the siege lasts one day."
            : step == -2
            ? "The campaign begins in January 1452 with one turn per month. When the siege begins on 6 April 1453, each turn becomes one day."
            : step == -1 ? "Tour the council to see what each room is for."
            : detail ? GuideDetails(step) : CouncilGuide[step].Brief;

        var heading = Label(card.transform,title,new Vector2(.12f,.85f),new Vector2(.88f,.96f),34);
        heading.alignment = TextAlignmentOptions.Center;
        heading.enableAutoSizing = true;
        heading.fontSizeMin = 21;
        heading.fontSizeMax = 34;
        heading.color = ImperialTheme.Gold;
        if (step >= 0) {
            var progress = Label(card.transform,(detail ? GuideDetailLabel(step)+" · " : "")+(step+1)+" / "+CouncilGuide.Length,
                new Vector2(.07f,.785f),new Vector2(.93f,.85f),18);
            progress.alignment = TextAlignmentOptions.Center;
        }
        bool palaceExample = step == CouncilGuide.Length-1;
        var image = detail && step == 6 ? Resources.Load<Texture2D>("UI/CouncilGuide/opening-focus")
            : palaceExample ? Resources.Load<Texture2D>("UI/MidnightMosaic/Locations/palace-interior") : null;
        if (step == -2 || step == -1) {
            var intro=Label(card.transform,copy,new Vector2(.085f,.58f),new Vector2(.915f,.79f),23);
            intro.alignment=TextAlignmentOptions.MidlineLeft;
            intro.enableAutoSizing=true;intro.fontSizeMin=17;intro.fontSizeMax=23;
        } else DrawGuideCopy(card.transform,copy,step,image,palaceExample);

        if (step == -2) {
            var hourglass = Panel(card.transform,"Turn hourglass example",new Vector2(.085f,.395f),new Vector2(.155f,.54f)).GetComponent<Image>();
            hourglass.sprite = TurnActionButton.Emblem;
            hourglass.color = Color.white;
            hourglass.preserveAspect = true;
            hourglass.raycastTarget = false;
            var explanation=Label(card.transform,"Orders marked with this hourglass move time forward.",
                new Vector2(.175f,.39f),new Vector2(.915f,.55f),22);
            explanation.alignment=TextAlignmentOptions.MidlineLeft;
            explanation.enableAutoSizing=true;explanation.fontSizeMin=17;explanation.fontSizeMax=22;
            AddGuideButton(card.transform,"OK",.30f,.70f,()=>DrawCouncilGuide(0));
        } else if (step == -1) {
            AddGuideButton(card.transform,"Tutorial",.19f,.81f,()=>DrawCouncilGuide(-2),.36f,.51f);
            AddGuideButton(card.transform,"I’ll discover it myself",.19f,.81f,FinishCouncilGuide,.17f,.32f);
        } else if (detail) {
            AddGuideButton(card.transform,"Return",.34f,.66f,()=>DrawCouncilGuide(step));
        } else {
            if (step > 0) AddGuideButton(card.transform,"Previous",.06f,.25f,()=>DrawCouncilGuide(step-1));
            if (CouncilGuide[step].Detail != null)
                AddGuideButton(card.transform,GuideDetailLabel(step),.265f,.735f,()=>DrawCouncilGuide(step,true));
            if (step+1 < CouncilGuide.Length)
                AddGuideButton(card.transform,"Next",.75f,.94f,()=>DrawCouncilGuide(step+1));
            else
                AddGuideButton(card.transform,"Done",.75f,.94f,FinishCouncilGuide);
        }
        var close = MakeButton(card.transform, "×", Vector2.one, Vector2.one, FinishCouncilGuide);
        close.name = "Close tutorial";
        var closeRect = (RectTransform)close.transform;
        closeRect.pivot = Vector2.one;
        closeRect.sizeDelta = new Vector2(38, 38);
        closeRect.anchoredPosition = new Vector2(-9, -9);
        ImperialTheme.Button(close);
        close.GetComponentInChildren<TMP_Text>().color = ImperialTheme.Gold;
        CampaignChoiceTooltip.Attach(close, "Close tutorial and return to the Imperial Council");
    }

    static string GuideDetailLabel(int step)
    {
        switch (step) {
            case 2: return "Deeper troop mechanics";
            case 3:
            case 4:
            case 7:
            case 11: return "Deeper mechanics";
            case 6: return "About events";
            case 8: return "More about factions";
            case 9: return "More about diplomacy";
            default: return "Additional information";
        }
    }

    internal static System.Collections.Generic.IEnumerable<(string Title,string Body)> MechanicsArticles()
    {
        for (int step=0; step<CouncilGuide.Length; step++)
        {
            if (CouncilGuide[step].Detail == null) continue;
            string title=CouncilGuide[step].Title=="Rest" ? "Events" : CouncilGuide[step].Title;
            yield return (title,GuideDetails(step));
        }
    }

    static string GuideDetails(int step)
    {
        string copy = CouncilGuide[step].Detail;
        if (CouncilGuide[step].Title != "Research and Rediscovery") return copy;
        var catalogue = new StringBuilder(copy).Append("\n\n<b>Technologies</b>");
        foreach (var tech in TechnologySystem.All)
            catalogue.Append("\n• <b>").Append(tech.Name).Append(".</b> ").Append(tech.Effect);
        return catalogue.ToString();
    }

    static void DrawGuideCopy(Transform card,string copy,int step,Texture2D illustration,bool palaceExample)
    {
        const float bottom = .21f;
        float top = illustration == null ? .76f : .43f;
        if (illustration != null) {
            var region = Panel(card,"Example region",new Vector2(.075f,.46f),new Vector2(.925f,.76f));
            region.GetComponent<Image>().color = Color.clear;
            var frame = Panel(region.transform,"Tutorial example",Vector2.zero,Vector2.one);
            var aspect = frame.AddComponent<AspectRatioFitter>();
            aspect.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            aspect.aspectRatio = (float)illustration.width/illustration.height;
            var art = new GameObject(palaceExample ? "Palace shelf example" : "Opening event screenshot",
                typeof(RectTransform),typeof(RawImage));
            art.transform.SetParent(frame.transform,false);
            var artRect = (RectTransform)art.transform;
            artRect.anchorMin = Vector2.zero;
            artRect.anchorMax = Vector2.one;
            artRect.offsetMin = Vector2.one*3;
            artRect.offsetMax = -Vector2.one*3;
            art.GetComponent<RawImage>().texture = illustration;
            art.GetComponent<RawImage>().raycastTarget = false;
            if (palaceExample) DrawGuideShelfExample(art.transform);
            ImperialTheme.Frame(frame);
        }
        var viewport = Panel(card,"Guide text viewport",new Vector2(.075f,bottom),new Vector2(.904f,top));
        viewport.GetComponent<Image>().color = Color.clear;
        viewport.AddComponent<RectMask2D>();
        var scroll = viewport.AddComponent<ScrollRect>();
        scroll.viewport = (RectTransform)viewport.transform;
        scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 35;

        var body = Label(viewport.transform,copy,new Vector2(0,1),Vector2.one,22);
        body.alignment = TextAlignmentOptions.TopLeft;
        body.rectTransform.pivot = new Vector2(.5f,1);
        body.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.content = body.rectTransform;
        AddScrollbar(scroll,card,new Vector2(.927f,bottom),new Vector2(.946f,top));
    }

    static void DrawGuideShelfExample(Transform art)
    {
        var shape = PalaceObjectContours.LibraryShelves[2];
        var shelf = LocationHotspot.Create(art,"Palace library",shape,null);
        shelf.raycastTarget = false;
        shelf.SetHighlighted(true);
        var caption = (RectTransform)shelf.transform.Find("Hover label");
        caption.anchorMin = caption.anchorMax = new Vector2(.25f,.58f);
        caption.anchoredPosition = Vector2.zero;
        caption.sizeDelta = new Vector2(145,27);
        caption.GetComponentInChildren<TMP_Text>().fontSize = 17;

        var cursorTexture = Resources.Load<Texture2D>(ByzantineCursor.ResourcePath);
        if (cursorTexture == null) return;
        var centre = Vector2.zero;
        foreach (var point in shape) centre += point;
        centre /= shape.Length;
        var hand = new GameObject("Example cursor",typeof(RectTransform),typeof(RawImage));
        hand.transform.SetParent(art,false);
        var rect = (RectTransform)hand.transform;
        rect.anchorMin = rect.anchorMax = centre;
        rect.pivot = ByzantineCursor.Hotspot;
        rect.sizeDelta = Vector2.one*31;
        rect.anchoredPosition = Vector2.zero;
        var image = hand.GetComponent<RawImage>();
        image.texture = cursorTexture;
        image.uvRect = new Rect(0,0,.5f,1);
        image.raycastTarget = false;
    }

    void DrawGuidePointer(int step,Rect card)
    {
        RectTransform target;
        if (step == 0)
            target = canvas.transform.Find("Campaign Status") as RectTransform;
        else if (step == CouncilGuide.Length-1)
            target = guideCouncil.transform.Find("The Palace") as RectTransform;
        else if (CouncilGuide[step].Title == "Rest")
            target = guideRestControl;
        else
            target = guideCouncil.transform.Find(CouncilGuide[step].Title) as RectTransform;
        if (target == null) return;

        Canvas.ForceUpdateCanvases();
        var overlay = (RectTransform)modal.transform;
        var corners = new Vector3[4];
        target.GetWorldCorners(corners);
        var min = Rect.PointToNormalized(overlay.rect,overlay.InverseTransformPoint(corners[0]));
        var max = Rect.PointToNormalized(overlay.rect,overlay.InverseTransformPoint(corners[2]));
        if (step == 0) {
            min.x += .004f;
            max.x -= .004f;
            max.y -= .004f;
        }

        const float thicknessX = .0015f, thicknessY = .0026f;
        var pixel = new Vector2(1f / overlay.rect.width, 1f / overlay.rect.height);
        void Frame(string name, Vector2 lower, Vector2 upper, float width, Color color)
        {
            var stroke = pixel * width;
            GuideMark(name+" bottom",lower,new Vector2(upper.x,lower.y+stroke.y),color);
            GuideMark(name+" top",new Vector2(lower.x,upper.y-stroke.y),upper,color);
            GuideMark(name+" left",lower,new Vector2(lower.x+stroke.x,upper.y),color);
            GuideMark(name+" right",new Vector2(upper.x-stroke.x,lower.y),upper,color);
        }
        // Keep both strokes visible where the status strip meets the screen edge.
        var lower = Vector2.Max(Vector2.zero,min-pixel*5f);
        var upper = Vector2.Min(Vector2.one,max+pixel*5f);
        Frame("Outer highlight",lower,upper,2f,new Color(1f,.83f,.34f));
        Frame("Highlight",lower+pixel*5f,upper-pixel*5f,3f,new Color(1f,.94f,.66f));

        if (step == 0) {
            const float pointerX = .65f;
            GuideMark("Status pointer",new Vector2(pointerX-thicknessX*.5f,card.yMax),
                new Vector2(pointerX+thicknessX*.5f,min.y));
            return;
        }

        bool left = max.x < card.center.x;
        float targetX = left ? max.x : min.x;
        float cardX = left ? card.xMin : card.xMax;
        float targetY = (min.y+max.y)*.5f;
        float cardY = Mathf.Clamp(targetY,card.yMin+.025f,card.yMax-.025f);
        float elbowX = (targetX+cardX)*.5f;
        GuideMark("Pointer to selection",new Vector2(Mathf.Min(targetX,elbowX),targetY-thicknessY*.5f),
            new Vector2(Mathf.Max(targetX,elbowX),targetY+thicknessY*.5f));
        if (!Mathf.Approximately(cardY,targetY))
            GuideMark("Pointer bend",new Vector2(elbowX-thicknessX*.5f,Mathf.Min(cardY,targetY)-thicknessY*.5f),
                new Vector2(elbowX+thicknessX*.5f,Mathf.Max(cardY,targetY)+thicknessY*.5f));
        GuideMark("Pointer from guide",new Vector2(Mathf.Min(cardX,elbowX),cardY-thicknessY*.5f),
            new Vector2(Mathf.Max(cardX,elbowX),cardY+thicknessY*.5f));
    }

    void GuideMark(string name,Vector2 min,Vector2 max,Color? color=null)
    {
        var mark = Panel(modal.transform,name,min,max).GetComponent<Image>();
        mark.color = color ?? new Color(1f,.79f,.38f);
        mark.raycastTarget = false;
    }

    static void AddGuideButton(Transform parent,string label,float left,float right,UnityEngine.Events.UnityAction action,float bottom=.055f,float top=.175f)
    {
        var control = MakeButton(parent,label,new Vector2(left,bottom),new Vector2(right,top),action);
        ImperialTheme.Button(control);
        var caption = control.GetComponentInChildren<TMP_Text>();
        caption.fontSizeMin = 14;
        caption.fontSizeMax = 24;
    }

    void FinishCouncilGuide()
    {
        guideOpen = false;
        guideShowsStatus = false;
        if (modal != null) modal.SetActive(false);
        VariableSingleton.SetInt(CouncilGuideSeen,1);
        DismissReport();
        SaveGames.Checkpoint();
    }
}
