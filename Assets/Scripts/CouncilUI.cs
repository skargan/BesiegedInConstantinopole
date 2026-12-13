using System;



using UnityEngine;



using UnityEngine.UI;



using TMPro;







// Adds working council screens without replacing the authored management/turn components.



public partial class CouncilUI : MonoBehaviour



{



    public static string BuildLabel => "Version "+Application.version+" · Saving Constantinople";



    private GameObject screen;
    private GameObject screenBacking;



    private ManagerUI manager;



    private Transform body;



    private TMP_Text notice;



    private bool paySecret;



    private TMP_Text briefing;







    public static CouncilUI For(ManagerUI owner)



    {



        var ui=owner.GetComponent<CouncilUI>();



        if(ui==null) ui=owner.gameObject.AddComponent<CouncilUI>();



        ui.manager=owner;



        return ui;



    }



    public void BuildManagementMenu()



    {



        // Preserve the original phase objects and callbacks; only replace the management navigation.



        foreach(var button in manager.GetComponentsInChildren<Button>(true)) button.gameObject.SetActive(false);



        foreach(var label in manager.GetComponentsInChildren<TMP_Text>(true)) label.gameObject.SetActive(false);



        var backdrop=CampaignHUD.Panel(manager.transform,"Council backdrop",Vector2.zero,Vector2.one);
        ImperialTheme.Panel(backdrop);
        var chamber=CouncilChamber.Create(manager.transform);

        var rect=manager.GetComponent<RectTransform>();



        rect.anchorMin=new Vector2(0,0);rect.anchorMax=new Vector2(1,.87f);rect.offsetMin=rect.offsetMax=Vector2.zero;



        var background=manager.GetComponent<Image>(); if(background!=null) background.color=new Color(0,0,0,0);



        var heading=CampaignHUD.Label(manager.transform,"THE IMPERIAL COUNCIL",new Vector2(.28f,.943f),new Vector2(.72f,1f),28);heading.alignment=TextAlignmentOptions.Center;



        var briefingPanel=CampaignHUD.Panel(manager.transform,"Council briefing",new Vector2(.303f,.04f),new Vector2(.697f,.225f));



        briefingPanel.GetComponent<Image>().color=new Color(.035f,.040f,.052f,.93f);
        ImperialTheme.Frame(briefingPanel);



        briefing=CampaignHUD.Label(briefingPanel.transform,"",new Vector2(.075f,.12f),new Vector2(.925f,.88f),22);
        CouncilQuoteView.Attach(briefing);
        chamber.gameObject.AddComponent<CouncilDesk>().Bind(briefingPanel.gameObject);



        string[] labels={"Siege overview","Military and recruitment","Fleet","Spies and intelligence","The Palace","Rest","Defence of the walls","The Senate","Diplomacy and Court","Research and Rediscovery","Treasury and Granaries"};



        UnityEngine.Events.UnityAction[] actions={Overview,manager.BringUpTroopsUI,Fleet,Spies,Palace,manager.ContinueToRest,manager.BringUpSiegeUI,Factions,Diplomacy,Technologies,TreasuryAndGranaries};



        RectTransform restControl = null;
        for(int i=0;i<labels.Length;i++)



        {



            int row=i<6?i:i-6;float x=i<6?.025f:.771f;float top=.904f-row*.1465f;



            var button=CampaignHUD.MakeButton(manager.transform,labels[i],new Vector2(x,top-.112f),new Vector2(x+.204f,top),actions[i]);



            CouncilEmblems.Add(button.transform,i);

            var caption=button.GetComponentInChildren<TMP_Text>();caption.rectTransform.anchorMin=new Vector2(.23f,.03f);caption.rectTransform.anchorMax=new Vector2(.96f,.97f);

            if(i==5) {
                button.name="ButtonToContinue";
                TurnActionButton.Mark(button,"Time passes after this order. The Emperor rests and restores 7–15 vitality.");
                restControl = (RectTransform)button.transform;
            }



        }



        var journalButton=CampaignHUD.MakeButton(manager.transform,"Decision Journal",new Vector2(.771f,.0595f),new Vector2(.975f,.1715f),()=>DecisionJournal.Show());
        CouncilEmblems.Add(journalButton.transform,11);
        var journalCaption=journalButton.GetComponentInChildren<TMP_Text>();
        journalCaption.rectTransform.anchorMin=new Vector2(.23f,.03f);journalCaption.rectTransform.anchorMax=new Vector2(.96f,.97f);
        foreach(var label in manager.GetComponentsInChildren<Button>()){
            var text=label.GetComponentInChildren<TMP_Text>();if(text==null)continue;
            text.enableWordWrapping=false;text.enableAutoSizing=true;text.fontSizeMin=17;text.fontSizeMax=26;
        }
        CampaignHUD.Instance.ObserveCouncilForGuide(manager, restControl);
    }



    public void Hide() { if(screenBacking!=null) screenBacking.SetActive(false); }

    public void ReturnToImperialCouncil()
    {
        Hide();
        ControlSingleton.Instance.ClearHistory();
        manager.gameObject.SetActive(true);
    }

    private void LabelCouncilReturn(string destination)
    {
        var back=screen.transform.Find("Return");
        if(back!=null)back.GetComponentInChildren<TMP_Text>().text=destination;
    }



    private void Open(string title,string introduction)



    {



        if(screenBacking!=null) {screenBacking.SetActive(false);Destroy(screenBacking);}



        // The inset frame keeps its layout while the opaque backing covers the legacy view.
        screenBacking=CampaignHUD.Panel(manager.transform.parent,"Council page backing",Vector2.zero,Vector2.one);
        screen=CampaignHUD.Panel(screenBacking.transform,"Council screen",new Vector2(.015f,.025f),new Vector2(.985f,.865f));



        screen.transform.SetAsLastSibling();



        ImperialTheme.Panel(screen);
        string sceneArt=SceneBackdrop.ForCouncil(title);
        if(sceneArt!=null){SceneBackdrop.Apply(screen,sceneArt);var shade=CampaignHUD.Panel(screen.transform,"Readable heading",new Vector2(0,.80f),Vector2.one);shade.GetComponent<Image>().color=new Color(.015f,.035f,.05f,.90f);shade.GetComponent<Image>().raycastTarget=false;}




        CampaignHUD.Label(screen.transform,title,new Vector2(.035f,.90f),new Vector2(.965f,.98f),34);



        CampaignHUD.Explanation(screen.transform,introduction,new Vector2(.035f,.81f),new Vector2(.965f,.90f),21).gameObject.name="Council introduction";



        notice=CampaignHUD.Label(screen.transform,"",new Vector2(.035f,.02f),new Vector2(.75f,.09f),21);



        var back=CampaignHUD.MakeButton(screen.transform,"Return",new Vector2(.79f,.02f),new Vector2(.965f,.09f),()=>ControlSingleton.Instance.GoBack());



        var viewport=CampaignHUD.Panel(screen.transform,"Council scroll",new Vector2(.035f,.11f),new Vector2(.945f,.79f));



        if(sceneArt!=null){var artRect=viewport.GetComponent<RectTransform>();artRect.anchorMax=new Vector2(.945f,.61f);if(title=="Diplomacy and Court"){artRect.anchorMin=new Vector2(.57f,.11f);artRect.anchorMax=new Vector2(.945f,.77f);}}
        viewport.AddComponent<RectMask2D>();



        viewport.GetComponent<Image>().color=ImperialTheme.Navy;



        var content=new GameObject("Council content",typeof(RectTransform));content.transform.SetParent(viewport.transform,false);



        var rect=content.GetComponent<RectTransform>();rect.anchorMin=new Vector2(0,1);rect.anchorMax=Vector2.one;rect.pivot=new Vector2(.5f,1);rect.offsetMin=rect.offsetMax=Vector2.zero;



        body=content.transform;



        var scroll=viewport.AddComponent<ScrollRect>();scroll.content=rect;scroll.viewport=viewport.GetComponent<RectTransform>();scroll.horizontal=false;scroll.scrollSensitivity=45;scroll.movementType=ScrollRect.MovementType.Clamped;



        CampaignHUD.AddScrollbar(scroll,screen.transform,new Vector2(.95f,.11f),new Vector2(.965f,.79f));



        ControlSingleton.Instance.ClearHistory();



        ControlSingleton.Instance.LogToEsc(manager.gameObject,screenBacking);
        ControlSingleton.Instance.ImperialCouncilShortcut=ReturnToImperialCouncil;



        manager.gameObject.SetActive(false);



    }



    private void BodyHeight(float height) { ((RectTransform)body).sizeDelta=new Vector2(0,height); }



    private GameObject Row(int index,float height)



    {



        var row=CampaignHUD.Panel(body,"Council row",Vector2.zero,Vector2.one);



        var r=row.GetComponent<RectTransform>();r.anchorMin=new Vector2(0,1);r.anchorMax=Vector2.one;r.pivot=new Vector2(.5f,1);



        r.offsetMin=new Vector2(8,-(index+1)*height+6);r.offsetMax=new Vector2(-8,-index*height-6);



        row.GetComponent<Image>().color=ImperialTheme.Surface;ImperialTheme.Frame(row);



        return row;



    }



    private void Finish(bool success,string result)



    {



        if(!success) {notice.text=result;return;}
        ManagerUI.CommitImperialOrder();
        PalaceAdministration.RecordOrder("Imperial order",(result??"").Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries).Length>0?(result??"").Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries)[0]:"");



        Achievements.CheckCampaign();
        Hide();ActionResults.Instance.Message=result;manager.CompleteAction();



    }



    // Legacy navigation bindings now open the five civic measures directly.
    public void Factions()=>CivicRelations();

    public void CivicRelations() => ShowSenate();

    private void ReviewCard(float left,float right,string kind,string resource,string change,string current,Color colour)

    {

        var card=CampaignHUD.Panel(screen.transform,"Review "+kind,new Vector2(left,.38f),new Vector2(right,.70f));

        card.GetComponent<Image>().color=ImperialTheme.Surface;ImperialTheme.Frame(card);

        var border=card.AddComponent<Outline>();border.effectColor=new Color(.50f,.40f,.23f);border.effectDistance=new Vector2(1,-1);

        var category=CampaignHUD.Label(card.transform,kind,new Vector2(.04f,.79f),new Vector2(.96f,.97f),20);category.alignment=TextAlignmentOptions.Center;category.color=new Color(.87f,.75f,.55f);

        var name=CampaignHUD.Label(card.transform,resource,new Vector2(.04f,.58f),new Vector2(.96f,.79f),27);name.alignment=TextAlignmentOptions.Center;

        var amount=CampaignHUD.Label(card.transform,change,new Vector2(.04f,.27f),new Vector2(.96f,.60f),40);amount.alignment=TextAlignmentOptions.Center;amount.color=colour;

        var holding=CampaignHUD.Label(card.transform,current,new Vector2(.04f,.04f),new Vector2(.96f,.25f),24);holding.alignment=TextAlignmentOptions.Center;

    }



    public void TroopUpgrades(int selected=0) => CompactTroopUpgrades(selected);




    public void ReviewTraining(int unit)

    {

        Open("Upgrade training","");

        foreach(Transform child in screen.transform) child.gameObject.SetActive(false);

        ControlSingleton.Instance.ReturnAction=()=>TroopUpgrades(unit);

        var title=CampaignHUD.Label(screen.transform,"Upgrade "+TroopTraining.Units[unit].ToLower()+" training",new Vector2(.06f,.83f),new Vector2(.94f,.96f),34);title.alignment=TextAlignmentOptions.Center;

        var intro=CampaignHUD.Explanation(screen.transform,"Experienced officers drill your troops for five days. They remain available for battle.",new Vector2(.07f,.72f),new Vector2(.93f,.83f),24);intro.alignment=TextAlignmentOptions.Center;

        ReviewCard(.06f,.48f,"COST","GOLD","−5,000","Current treasury: "+CouncilActions.Int("iMoney").ToString("N0"),new Color(.89f,.67f,.59f));

        ReviewCard(.52f,.94f,"TRAINING",TroopTraining.Ranks[Mathf.Min(4,TroopTraining.Rank(unit)+1)].ToUpperInvariant(),TroopTraining.Base(unit).ToString("0%")+" → "+TroopTraining.Next(unit).ToString("0%"),"Ready "+VariableSingleton.GetDate().AddDays(5).ToString("d MMM yyyy"),new Color(.72f,.80f,.67f));


        notice=CampaignHUD.Label(screen.transform,"",new Vector2(.1f,.01f),new Vector2(.9f,.08f),21);

        CampaignHUD.MakeButton(screen.transform,"Return",new Vector2(.15f,.10f),new Vector2(.46f,.21f),()=>TroopUpgrades(unit));

        bool submitted=false;

        var button=CampaignHUD.MakeTurnButton(screen.transform,"Confirm training",new Vector2(.51f,.10f),new Vector2(.85f,.21f),()=>{if(submitted)return;bool ok=TroopTraining.Order(unit,out var report);if(ok)submitted=true;Finish(ok,report);});button.interactable=TroopTraining.Unavailable(unit)==null;

    }



    public void Training()
    {
        Open("Recruitment and recovery","");
        CampaignHUD.MakeButton(screen.transform,"Infirmary · "+MedicalRecovery.Total+" wounded",new Vector2(.62f,.87f),new Vector2(.96f,.95f),Infirmary);
        ControlSingleton.Instance.ReturnAction=()=>{Hide();manager.BringUpTroopsUI();};
        var orders=new System.Collections.Generic.List<TrainingPool.Order>(TrainingPool.Orders);orders.Sort((a,b)=>a.readyDay.CompareTo(b.readyDay));
        var lines=new System.Collections.Generic.List<string>();
        foreach(var o in orders)lines.Add(TrainingPool.OrderName(o)+" · "+o.quantity.ToString("N0")+"\nReady "+TrainingPool.ReadyDate(o).ToString("d MMM")+(lines.Count==0?" · in "+PlayerCount.Days(TrainingPool.Remaining(o)):"")+(o.engineersReserved>0?" · "+PlayerCount.Of(o.engineersReserved,"engineer")+" committed":""));
        for(int i=0;i<3;i++)if(TroopTraining.Due(i)>0){var ready=new DateTime((long)TroopTraining.Due(i)*TimeSpan.TicksPerDay);lines.Add(TroopTraining.Units[i]+" · advanced drills\nReady "+ready.ToString("d MMM"));}
        float height=Mathf.Max(620,90+lines.Count*100);BodyHeight(height+92);
        var queue=SpyPanel("Recruitment queue",0,height-8);var qr=queue.GetComponent<RectTransform>();qr.anchorMax=new Vector2(.51f,1);
        var stock=SpyPanel("Manpower and losses",0,612);var sr=stock.GetComponent<RectTransform>();sr.anchorMin=new Vector2(.51f,1);
        var heading=CampaignHUD.Label(queue.transform,"RECRUITMENT & CONSTRUCTION",Vector2.zero,Vector2.one,26);heading.rectTransform.anchorMin=new Vector2(.04f,1);heading.rectTransform.anchorMax=new Vector2(.96f,1);heading.rectTransform.offsetMin=new Vector2(0,-64);heading.rectTransform.offsetMax=new Vector2(0,-10);
        if(lines.Count==0)lines.Add("No orders in progress.");
        for(int i=0;i<lines.Count;i++){var label=CampaignHUD.Label(queue.transform,lines[i],Vector2.zero,Vector2.one,24);label.rectTransform.anchorMin=new Vector2(.04f,1);label.rectTransform.anchorMax=new Vector2(.96f,1);label.rectTransform.offsetMin=new Vector2(0,-164-i*100);label.rectTransform.offsetMax=new Vector2(0,-74-i*100);}
        CampaignHUD.Label(stock.transform,"AVAILABLE MANPOWER",new Vector2(.05f,.87f),new Vector2(.95f,.97f),26);
        CampaignHUD.Label(stock.transform,RecruitmentLogistics.AvailableManpower.ToString("N0"),new Vector2(.05f,.73f),new Vector2(.95f,.88f),42);
        CampaignHUD.Label(stock.transform,"Recruitment pool: "+RecruitmentLogistics.ManpowerPool.ToString("N0")+"\nServing: "+RecruitmentLogistics.Serving.ToString("N0")+" · In recruitment: "+RecruitmentLogistics.Queued.ToString("N0")+"\nRecovering: "+MedicalRecovery.RegularWounded.ToString("N0")+" regular soldiers\nSpecialists and crews committed: "+SpecialistPersonnel.LocalManpowerCommitted.ToString("N0"),new Vector2(.05f,.53f),new Vector2(.95f,.73f),21);
        CampaignHUD.Label(stock.transform,"LOSSES · INCLUDES WOUNDED",new Vector2(.05f,.43f),new Vector2(.95f,.53f),26);
        string[] keys={"iInfantry","iArchers","iCavalry","iVarangians"};string[] names={"Infantry","Archers","Cavalry","Varangian Guard"};
        for(int i=0;i<4;i++){float y=.40f-i*.09f;CampaignHUD.Label(stock.transform,names[i],new Vector2(.05f,y-.08f),new Vector2(.68f,y),24);var value=CampaignHUD.Label(stock.transform,RecruitmentLogistics.LossText(keys[i]),new Vector2(.70f,y-.08f),new Vector2(.95f,y),24);value.alignment=TextAlignmentOptions.Right;}
        var specialistLink=SpyPanel("Specialist recruitment",height,80);
        CampaignHUD.MakeButton(specialistLink.transform,"Specialists · engineers, monks, agents and envoys",new Vector2(.03f,.12f),new Vector2(.97f,.88f),Specialists);
    }

    private GameObject SpyPanel(string name,float top,float height)

    {

        var panel=CampaignHUD.Panel(body,name,Vector2.zero,Vector2.one);

        var rect=panel.GetComponent<RectTransform>();rect.anchorMin=new Vector2(0,1);rect.anchorMax=Vector2.one;rect.pivot=new Vector2(.5f,1);

        rect.offsetMin=new Vector2(8,-top-height);rect.offsetMax=new Vector2(-8,-top);

        panel.GetComponent<Image>().color=ImperialTheme.Surface;ImperialTheme.Frame(panel);

        return panel;

    }

    public void Spies() { IntelligenceMenu(false); }

    public void ReviewDisruption()

    {

        bool useSecret=paySecret;

        Open("Disrupt Ottoman preparations",EspionageSystem.Descriptions[5]);
        CouncilMusic.Intrigue(screen);

        foreach(Transform child in screen.transform) child.gameObject.SetActive(false);

        ControlSingleton.Instance.ReturnAction=Spies;

        var title=CampaignHUD.Label(screen.transform,"Disrupt Ottoman preparations",new Vector2(.06f,.83f),new Vector2(.94f,.96f),34);title.alignment=TextAlignmentOptions.Center;

        var intro=CampaignHUD.Explanation(screen.transform,EspionageSystem.Descriptions[5],new Vector2(.07f,.72f),new Vector2(.93f,.83f),24);intro.alignment=TextAlignmentOptions.Center;

        ReviewCard(.06f,.48f,"COST",useSecret?"SECRETS":"GOLD",useSecret?"−1":"−1,000","Available: "+CouncilActions.Int(useSecret?"iSecrets":"iMoney").ToString("N0"),new Color(.89f,.67f,.59f));

        ReviewCard(.52f,.94f,"BENEFIT","OPERATIONS DELAY","+1 siege day","Current delay: "+PlayerCount.Days(CouncilActions.Int("iEnemyDelay")),new Color(.72f,.80f,.67f));

        var terms=CampaignHUD.Explanation(screen.transform,"Enemy camp alert +20 points · Agent loss risk "+EspionageSystem.LossChance(5).ToString("0")+"%\nDelays accumulate and begin taking effect during the siege.",new Vector2(.06f,.23f),new Vector2(.94f,.37f),22);terms.alignment=TextAlignmentOptions.Center;

        notice=CampaignHUD.Label(screen.transform,"",new Vector2(.06f,.01f),new Vector2(.94f,.08f),21);

        CampaignHUD.MakeButton(screen.transform,"Return",new Vector2(.15f,.10f),new Vector2(.46f,.21f),Spies);

        bool submitted=false;

        var confirm=CampaignHUD.MakeTurnButton(screen.transform,"Confirm disruption",new Vector2(.51f,.10f),new Vector2(.85f,.21f),()=>{

            if(submitted)return;

            submitted=true;

            if(!CouncilActions.SpyMission(5,useSecret,out var report)){submitted=false;notice.text=report;return;}

            Finish(true,report);

        });

        confirm.name="Confirm spy disruption";

        confirm.interactable=CouncilActions.Int("iSpies")>0 && CouncilActions.Int(useSecret?"iSecrets":"iMoney")>=(useSecret?1:1000);

    }



    public void Fleet() => CompactFleet();




    private TMP_Text FleetText(Transform parent,string text,float x0,float y0,float x1,float y1,int size)

    {

        var label=CampaignHUD.Label(parent,text,new Vector2(x0,y0),new Vector2(x1,y1),size);

        label.alignment=TextAlignmentOptions.Center;label.enableAutoSizing=true;

        label.fontSizeMin=16;label.fontSizeMax=size;label.overflowMode=TextOverflowModes.Ellipsis;

        return label;

    }



    public void Diplomacy()=>Diplomacy(false);

    private void Diplomacy(bool foreignAid)
    {
        Open("Diplomacy and Court","Receive your advisers, send envoys abroad or exchange messages with the Sultan.");
        LabelCouncilReturn("Imperial Council");
        const int linksHeight=290;
        var links=Row(0,linksHeight);
        CampaignHUD.MakeButton(links.transform,"Relations Overview · "+CouncilActions.Allies.Length+" powers",new Vector2(.04f,.77f),new Vector2(.96f,.97f),DiplomaticRelations);
        CampaignHUD.MakeButton(links.transform,"Negotiate with the Sultan",new Vector2(.04f,.53f),new Vector2(.96f,.73f),Sultan);
        CampaignHUD.MakeButton(links.transform,"Blachernae Imperial Court",new Vector2(.04f,.29f),new Vector2(.96f,.49f),Court);
        CampaignHUD.MakeButton(links.transform,"War Beyond the Walls",new Vector2(.04f,.05f),new Vector2(.96f,.25f),()=>WarTheatreUI.Show("Diplomacy and Court",()=>Diplomacy(foreignAid)));

        var incoming=new System.Collections.Generic.List<string>();
        if(foreignAid)
        {
            for(int i=0;i<CouncilActions.Allies.Length;i++)
                if(CouncilActions.Int("iAidState"+i)==1)
                    incoming.Add(CouncilActions.Allies[i].Name+" · "+ArrivalDays(CouncilActions.Int("iAidDays"+i)));
            if(RagusaDiplomacy.FoodAtSea)incoming.Add("Ragusa · "+RagusaDiplomacy.FoodStatus);
            for(int i=0;i<MercenaryRoster.All.Length;i++)
            {
                var state=MercenaryContracts.State(i);
                if(state==MercenaryContracts.Status.Travelling)incoming.Add(MercenaryRoster.All[i].Name+" · "+ArrivalDays(MercenaryContracts.Remaining(i)));
                if(state==MercenaryContracts.Status.Decision||state==MercenaryContracts.Status.Payment)incoming.Add(MercenaryRoster.All[i].Name+" · "+MercenaryContracts.StatusText(i));
            }
        }
        else incoming.AddRange(EnvoyRoster.StatusLines(true));

        float summaryHeight=Mathf.Max(130,78+incoming.Count*42);
        var summary=Row(0,summaryHeight);
        summary.GetComponent<RectTransform>().anchoredPosition+=new Vector2(0,-linksHeight);
        BodyHeight(linksHeight+summaryHeight);
        float tabsBottom=1f-56f/summaryHeight;
        var envoys=CampaignHUD.MakeButton(summary.transform,"Envoys",new Vector2(.03f,tabsBottom),new Vector2(.49f,.97f),()=>Diplomacy(false));
        var aid=CampaignHUD.MakeButton(summary.transform,"Foreign aid",new Vector2(.51f,tabsBottom),new Vector2(.97f,.97f),()=>Diplomacy(true));
        (foreignAid?aid:envoys).interactable=false;
        if(incoming.Count==0)
            CampaignHUD.Label(summary.transform,foreignAid?"No foreign expeditions are currently committed.":"No envoys in your service.",new Vector2(.04f,.05f),new Vector2(.96f,tabsBottom-.02f),23);
        for(int i=0;i<incoming.Count;i++)
        {
            float top=1-(61f+42f*i)/summaryHeight;
            var entry=CampaignHUD.Label(summary.transform,incoming[i],new Vector2(.04f,top-40f/summaryHeight),new Vector2(.96f,top),22);
            entry.enableAutoSizing=true;entry.fontSizeMin=15;entry.fontSizeMax=22;
        }
    }

    static string ArrivalDays(int days)=>days<=0?"Arrives today":days==1?"Arrives in 1 day":"Arrives in "+days+" days";

    public void DiplomaticRelations() => UnifiedDiplomaticRelations();



    public void DiplomaticRelationsFor(string group)
    {
        int index=CouncilActions.AllyIndexForRealm(group);
        if(index<0) { DiplomaticRelations(); return; }
        DiplomaticPower(index);
    }

    public void DiplomaticPower(int index) => UnifiedDiplomaticPower(index);

    public void Chronicle(int index)

    {

        var profile=DiplomaticChronicles.All[index];

        Open("About "+CouncilActions.Allies[index].Name,profile.Religion+" · The realm and its stake in the siege");

        ControlSingleton.Instance.ReturnAction=DiplomaticRelations;

        BodyHeight(1050);

        var article=Row(0,1050);

        var prose=CampaignHUD.Label(article.transform,DiplomaticChronicles.Article(index),new Vector2(.055f,.02f),new Vector2(.945f,.98f),28);

        Canvas.ForceUpdateCanvases();

        float height=Mathf.Max(400,prose.GetPreferredValues(prose.text,prose.rectTransform.rect.width,0).y+70);

        BodyHeight(height);

        var articleRect=article.GetComponent<RectTransform>();articleRect.offsetMin=new Vector2(8,-height+6);

    }



    public void AssaultPracticeMenu(){
        Open("Assault practice","Practise with your current garrison. Replay an attack to compare orders or try another. Each attempt starts from the same campaign position.");ControlSingleton.Instance.ReturnAction=AssaultPractice.Exit;BodyHeight(650);
        bool available=AI.PracticeFormation()>=0 && FindObjectOfType<AI>(true)!=null;
        var launch=CampaignHUD.MakeButton(body,available?"Ottoman assault simulator · current campaign":"No Ottoman infantry available",new Vector2(.012f,.795f),new Vector2(.988f,.985f),AssaultPractice.LaunchCurrent);
        launch.interactable=available;
        string[] names={"Ladder assault","Ram and siege tower","Janissary breach","Command a cannon","Mouse-sword duel","24 assault incidents"};
        for(int i=0;i<6;i++){int n=i;float x=i%2*.5f,y=.78f-i/2*.245f;var tile=CampaignHUD.Panel(body,names[i],new Vector2(x+.012f,y-.225f),new Vector2(x+.488f,y-.015f));ImperialTheme.Panel(tile,false);CampaignHUD.Label(tile.transform,names[i],new Vector2(.04f,.55f),new Vector2(.96f,.94f),25);CampaignHUD.MakeButton(tile.transform,i==5?"Choose an incident":"Launch practice",new Vector2(.04f,.07f),new Vector2(.96f,.48f),()=>{if(n==4)AssaultPractice.Duel();else if(n==5)AssaultIncidentPractice();else {AssaultPractice.ForcedIncident=-1;AssaultPractice.Launch(n);}});}
    }
    public void AssaultIncidentPractice(){
        Open("Assault incident catalogue","Choose an incident to practise during an assault.");ControlSingleton.Instance.ReturnAction=AssaultPracticeMenu;BodyHeight(24*130);
        for(int i=0;i<AssaultIncidents.All.Length;i++){int n=i;var e=AssaultIncidents.All[i];var row=Row(i,130);CampaignHUD.Label(row.transform,(i+1)+" · "+e.Title+"\n"+e.Condition,new Vector2(.03f,.1f),new Vector2(.70f,.9f),24);CampaignHUD.MakeButton(row.transform,"Test incident",new Vector2(.75f,.15f),new Vector2(.97f,.85f),()=>{AssaultPractice.ForcedIncident=n;AssaultPractice.Launch(n==23?2:1);});}
    }

    public void SultanGiftMenu() {
        ShowGiftGallery();
    }
    private void ReviewSultanGift(int index) {
        ShowGiftReview(index);
    }

    public void Sultan()=>SultanAudience();

    public void ReviewTerms()

    {

        Open("The Sultan's terms",SurrenderTerms.Valid?"The sealed offer remains open today. Your council awaits your decision.":"This offer has expired. Send an envoy to request fresh terms.");

        ControlSingleton.Instance.ReturnAction=Sultan;BodyHeight(7*185+220);

        for(int i=0;i<7;i++) {

            var row=Row(i,185);

            CampaignHUD.Label(row.transform,SurrenderTerms.Groups[i],new Vector2(.025f,.15f),new Vector2(.24f,.87f),26);

            CampaignHUD.Label(row.transform,SurrenderTerms.Heading(i),new Vector2(.27f,.70f),new Vector2(.97f,.97f),25);

            CampaignHUD.Explanation(row.transform,SurrenderTerms.Detail(i),new Vector2(.27f,.08f),new Vector2(.97f,.68f),22);

        }

        var footer=Row(7,185);

        CampaignHUD.Label(footer.transform,"Assassination risk: "+SurrenderTerms.AssassinationRisk+"%\nInhabitants "+(SurrenderTerms.Severe(0)?10:0)+"% + military "+(SurrenderTerms.Severe(1)?50:0)+"% + household "+(SurrenderTerms.Severe(3)?20:0)+"%",new Vector2(.03f,.12f),new Vector2(.65f,.9f),23);

        var accept=CampaignHUD.MakeButton(footer.transform,"Accept terms…",new Vector2(.70f,.2f),new Vector2(.97f,.8f),ConfirmTerms);accept.interactable=SurrenderTerms.Valid;

        notice.text="At offer: fury "+CouncilActions.Int("iTermsFury")+"% · camp alert "+CouncilActions.Int("iTermsAlert")+"% · active wall "+CouncilActions.Int("iTermsWalls")+"%";

    }

    public void ConfirmTerms()

    {

        Open("Confirm surrender","Your acceptance ends this campaign. The terms shown in the sealed offer will determine the City's fate.");

        ControlSingleton.Instance.ReturnAction=ReviewTerms;BodyHeight(600);

        var text=CampaignHUD.Label(body,"Your fate: "+SurrenderTerms.Heading(2)+"\n\nInhabitants: "+SurrenderTerms.Heading(0)+"\nMilitary: "+SurrenderTerms.Heading(1)+"\nHousehold: "+SurrenderTerms.Heading(3)+"\nNobility: "+SurrenderTerms.Heading(4)+"\n\nAssassination risk: "+SurrenderTerms.AssassinationRisk+"%",new Vector2(.06f,.25f),new Vector2(.94f,.96f),28);text.alignment=TextAlignmentOptions.Center;

        bool submitted=false;

        var confirm=CampaignHUD.MakeButton(body,"Confirm surrender",new Vector2(.55f,.05f),new Vector2(.94f,.20f),()=>{if(submitted)return;if(SurrenderTerms.Accept(out var report)){submitted=true;Hide();CampaignHUD.Instance.CheckEnding();}else notice.text=report;});confirm.interactable=SurrenderTerms.Valid;

        CampaignHUD.MakeButton(body,"Return to terms",new Vector2(.06f,.05f),new Vector2(.45f,.20f),ReviewTerms);

    }



    // Retired faction screen: preserve the callback for older scene bindings.
    public void Politics()=>CivicRelations();

    public void Overview()
    {
        Open("Siege overview",VariableSingleton.HasSiegeStarted()?"Siege day "+VariableSingleton.SiegeDay+" · "+VariableSingleton.GetDate().ToString("d MMMM yyyy"):"Preparing the City · "+VariableSingleton.GetDate().ToString("d MMMM yyyy"));
        float offset=CityStatistics()-204;
        var defence=SpyPanel("Defences",offset+204,260);
        CampaignHUD.Label(defence.transform,"DEFENCES",new Vector2(.025f,.81f),new Vector2(.97f,.98f),28);
        var meters=CampaignHUD.Panel(defence.transform,"Wall and moat integrity",new Vector2(.015f,.02f),new Vector2(.985f,.80f));meters.GetComponent<Image>().color=Color.clear;
        string wall=VariableSingleton.Instance.EnduringWall.GetCodeName();
        wall=wall=="OuterWall"?"Theodosian Wall":wall=="MiddleWall"?"Constantinian Wall":wall=="InnerWall"?"Severan Wall":wall;
        OverviewMeter(meters.transform,"ACTIVE DEFENCE · "+wall,VariableSingleton.Instance.EnduringWall.GetHealth(),.03f,.48f);
        OverviewMeter(meters.transform,"MOAT",VariableSingleton.GetFloatVariable("fMoat"),.52f,.97f);
        var command=SpyPanel("Siege commander",offset+478,100);
        int commander=CouncilActions.Int("iCommander");
        var commandName=CampaignHUD.Label(command.transform,"SIEGE COMMANDER · "+CourtRoster.CommanderName(commander),new Vector2(.025f,.53f),new Vector2(.72f,.96f),26);
        var commandBonus=CampaignHUD.Label(command.transform,CourtRoster.CommanderBenefit(commander),new Vector2(.025f,.06f),new Vector2(.72f,.52f),23);
        foreach(var label in new[]{commandName,commandBonus}){label.enableAutoSizing=true;label.fontSizeMin=17;label.fontSizeMax=label.fontSize;}
        CampaignHUD.MakeButton(command.transform,"Change commander",new Vector2(.75f,.18f),new Vector2(.975f,.82f),CommanderSelection);
        FocusCard(offset+592);
        var links=SpyPanel("Defence navigation",offset+826,90);
        CampaignHUD.MakeButton(links.transform,"Spies and intelligence",new Vector2(.03f,.12f),new Vector2(.48f,.88f),Spies);
        CampaignHUD.MakeButton(links.transform,"Defence of the walls",new Vector2(.52f,.12f),new Vector2(.97f,.88f),()=>{Hide();manager.BringUpSiegeUI();});
        var camp=SpyPanel("Enemy camp",offset+944,200);
        CampaignHUD.Label(camp.transform,"ENEMY CAMP",new Vector2(.025f,.76f),new Vector2(.97f,.97f),28);
        int delay=CouncilActions.Int("iEnemyDelay");
        CampaignHUD.Label(camp.transform,"Operations delay: "+delay+(delay==1?" day":" days")+" · Agents in camp: "+CouncilActions.Int("iSpies")+" · Secrets: "+CouncilActions.Int("iSecrets")+" · Alert: "+EspionageSystem.Alert+"%",new Vector2(.025f,.43f),new Vector2(.97f,.73f),24);
        CampaignHUD.Label(camp.transform,"Siege ramp: "+VariableSingleton.GetPercentFloat("fSiegeRamp")+" · Siege tower: "+(VariableSingleton.GetBoolVariable("bSiegeTower")?"ready":"none")+" · Battering ram: "+(VariableSingleton.GetBoolVariable("bBatteringRam")?"ready":"none"),new Vector2(.025f,.08f),new Vector2(.97f,.40f),24);
        float top=offset+1158;
        for(int row=0;row<5;row++){
            float height=row>=3?240:120;
            for(int col=0;col<2;col++){
                int n=row*2+col;bool known=CouncilActions.Int("iSpies")>n;
                var item=SpyPanel("Enemy report "+n,top,height);var rect=item.GetComponent<RectTransform>();rect.anchorMin=new Vector2(col*.5f,1);rect.anchorMax=new Vector2(col*.5f+.5f,1);
                var label=CampaignHUD.Label(item.transform,EspionageSystem.IntelligenceLabels[n],new Vector2(.04f,.71f),new Vector2(.96f,.96f),24);
                var value=CampaignHUD.Label(item.transform,known?EspionageSystem.IntelligenceValue(n):"Requires "+PlayerCount.Of(n+1,"agent"),new Vector2(.04f,.06f),new Vector2(.96f,.69f),23);
                value.enableAutoSizing=true;value.fontSizeMin=19;value.fontSizeMax=23;
                if(!known){label.color=value.color=new Color(.55f,.60f,.63f);value.fontStyle|=FontStyles.Italic;}
                if(n==0){label.text="Enemy soldiers · View types";EnemyTroopsLink(item,Overview);ButtonAudio.Attach(item.GetComponent<Button>());label.margin=Vector4.zero;}
            }
            top+=height+14;
        }
        var briefingLink=SpyPanel("Intelligence briefing",top,90);
        CampaignHUD.MakeButton(briefingLink.transform,"Read the latest enemy action",new Vector2(.03f,.12f),new Vector2(.97f,.88f),IntelligenceBriefing);
        BodyHeight(top+104);
        foreach(var label in body.GetComponentsInChildren<TMP_Text>()) {
            if(label.enableAutoSizing)continue;
            label.enableAutoSizing=true;label.fontSizeMax=label.fontSize;label.fontSizeMin=Mathf.Min(18,label.fontSize);
        }
    }

    private void OverviewMeter(Transform parent,string name,float value,float left,float right)
    {
        var title=CampaignHUD.Label(parent,name,new Vector2(left,.70f),new Vector2(right,.96f),25);
        var amount=CampaignHUD.Label(parent,Mathf.RoundToInt(value*100)+"% integrity",new Vector2(left,.38f),new Vector2(right,.68f),30);
        var track=CampaignHUD.Panel(parent,name+" meter",new Vector2(left,.15f),new Vector2(right,.29f));ImperialTheme.Panel(track,false);
        var fill=CampaignHUD.Panel(track.transform,"Integrity",new Vector2(0,.12f),new Vector2(Mathf.Clamp01(value),.88f));
        var image=fill.GetComponent<Image>();image.sprite=null;image.color=name=="MOAT"?new Color(.23f,.66f,.67f):new Color(.83f,.77f,.63f);image.raycastTarget=false;
        track.transform.Find("Imperial goldwork").SetAsLastSibling();
        title.alignment=amount.alignment=TextAlignmentOptions.Center;
    }

    public void Technologies() => ShowTechnologyDesk();

    private void CourtBonuses(Transform row,int person,float left=.64f)
    {
        bool commanding=CouncilActions.Int("iCommander")==person;
        bool harbourDefended=person!=1 || (CouncilActions.Int("iFleet")==3 && CouncilActions.Int("iShips")>0);
        string passive=CourtRoster.CharacterBenefit(person);
        string command=CourtRoster.CommanderBenefit(person);
        switch(person){
            case 1:
                passive="Archers +5% lethality on harbour defence.";
                command="Archers +15% lethality on harbour defence.";
                break;
            case 2:
                passive="Wall repair gold cost −5%.";
                command="Wall repair gold cost −15%.";
                break;
            case GardenConversations.Kjold:
                passive="Bodyguard: 50% chance to intercept an assassin.";
                command="Train 10 Varangians per period in 15 days.";
                break;
            case ChurchCourt.Gennadios:
                passive="Daily sermon restores 1 support point.";
                command="Daily sermon restores 3 support points.";
                break;
        }
        void Line(string title,string effect,float bottom,bool active){
            var label=CampaignHUD.Label(row,"<b>"+title+"</b>  —  "+effect,new Vector2(left,bottom),new Vector2(.97f,bottom+.27f),21);
            label.color=active?new Color32(255,215,132,255):new Color32(187,194,201,255);
            label.fontStyle=TMPro.FontStyles.Normal;
            label.enableAutoSizing=true;
            label.fontSizeMin=17;
            label.fontSizeMax=21;
        }
        Line("Passive Bonus",passive,.62f,!commanding && harbourDefended);
        Line("Commander Bonus",command,.33f,commanding && harbourDefended);
    }

    private void CourtSpeak(Transform row,int person,float left=.64f,float right=.97f)
    {
        int room=PalaceLocations.RoomFor(person);
        var button=CampaignHUD.MakeButton(row,"Speak",new Vector2(left,.08f),new Vector2(right,.30f),()=>{
            int destination=PalaceLocations.RoomFor(person);
            if(destination>=0)Location(destination);
            else Court();
        });
        button.interactable=room>=0;
        CampaignChoiceTooltip.Attach(button,room<0?PalaceLocations.Away(person):new[]{"In the Palace","In the Palace Garden","In Hagia Sophia"}[room]);
    }

    public void Court()

    {

        Open("Blachernae Imperial Court","");

        ControlSingleton.Instance.ReturnAction=Diplomacy;
        LabelCouncilReturn("Diplomacy and Court");

        bool shahServing=SultanGifts.Known && (DailyLifeEvents.I("iShahStatus")==4 || DailyLifeEvents.I("iShahStatus")==7);

        int count=ChurchCourt.GennadiosAvailable?1:0;for(int i=0;i<8;i++)if(CourtRoster.InService(i)||KjoldCourtOrders.Sentenced(i))count++;
        bool showKjold=DailyLifeEvents.I("iKjoldState",1)==1;
        bool sentencedShah=KjoldCourtOrders.Sentenced(KjoldCourtOrders.Storyteller);
        bool sentencedVisitor=CharacterPreparations.Invited&&KjoldCourtOrders.Sentenced(CharacterPreparations.CommanderId);

        BodyHeight(Mathf.Max(210,(count+(shahServing||sentencedShah?1:0)+(CharacterPreparations.InService||sentencedVisitor?1:0)+(showKjold?1:0))*230));

        int position=0;

        for(int i=0;i<10;i++) {

            if(KjoldCourtOrders.Sentenced(i)){CourtSentenceRow(i,position++);continue;}
            if(!CourtRoster.InService(i))continue;

            var row=Row(position++,230);IllustratedIdentity.Portrait(row.transform,i);

            CampaignHUD.Label(row.transform,CourtRoster.Names[i],new Vector2(.20f,.74f),new Vector2(.62f,.98f),29);

            CampaignHUD.Label(row.transform,CourtRoster.Status(i)+" · Loyalty "+CouncilActions.Int("iLoyalty"+i)+" / 100",new Vector2(.20f,.53f),new Vector2(.62f,.75f),22);

            CampaignHUD.Explanation(row.transform,CourtRoster.Roles[i]+"\n"+CourtRoster.Notes[i],new Vector2(.20f,.09f),new Vector2(.60f,.52f),22);

            CourtBonuses(row.transform,i);
            CourtSpeak(row.transform,i);

        }

        if(ChurchCourt.GennadiosAvailable)
        {
            var row=Row(position++,230);
            IllustratedIdentity.Portrait(row.transform,ChurchCourt.Gennadios);
            CampaignHUD.Label(row.transform,"Gennadios Scholarios",new Vector2(.20f,.74f),new Vector2(.62f,.98f),29);
            CampaignHUD.Label(row.transform,"In service · Loyalty "+DailyLifeEvents.I("iLoyalty203")+" / 100",new Vector2(.20f,.53f),new Vector2(.62f,.75f),22);
            CampaignHUD.Explanation(row.transform,"Theologian and preacher\nHis daily sermon helps one group, favouring the one whose support is at least 10 points below the others.",new Vector2(.20f,.09f),new Vector2(.60f,.52f),22);
            CourtBonuses(row.transform,ChurchCourt.Gennadios);
            CourtSpeak(row.transform,ChurchCourt.Gennadios);
        }
        if(sentencedShah)CourtSentenceRow(KjoldCourtOrders.Storyteller,position++);
        else if(shahServing) {
            var row=Row(position++,230);
            IllustratedIdentity.Portrait(row.transform,KjoldCourtOrders.Storyteller);
            CampaignHUD.Label(row.transform,"Shaherezade",new Vector2(.20f,.74f),new Vector2(.62f,.98f),29);
            CampaignHUD.Label(row.transform,SultanGifts.Status,new Vector2(.20f,.53f),new Vector2(.62f,.75f),22);
            CampaignHUD.Explanation(row.transform,SultanGifts.Note,new Vector2(.20f,.09f),new Vector2(.60f,.52f),22);
            var bonus=CampaignHUD.Label(row.transform,"<b>Passive Bonus</b>  —  "+SultanGifts.VitalityBonus,new Vector2(.64f,.42f),new Vector2(.97f,.89f),21);
            bonus.color=new Color32(255,215,132,255);
            CourtSpeak(row.transform,KjoldCourtOrders.Storyteller);
        }
        if(showKjold)CourtKjoldRow(position++);
        if(sentencedVisitor)CourtSentenceRow(CharacterPreparations.CommanderId,position++);

        if(CharacterPreparations.InService) {

            int c=CharacterPreparations.Candidate;var row=Row(position++,230);IllustratedIdentity.Portrait(row.transform,100+c);

            CampaignHUD.Label(row.transform,CharacterPreparations.Names[c]+" · "+CharacterPreparations.Status+" · Loyalty "+CharacterPreparations.Loyalty+" / 100",new Vector2(.20f,.72f),new Vector2(.59f,.97f),26);

            CampaignHUD.Explanation(row.transform,CharacterPreparations.Roles[c]+"\n"+CharacterPreparations.Profiles[c],new Vector2(.20f,.13f),new Vector2(.56f,.68f),23);

            CourtBonuses(row.transform,CharacterPreparations.CommanderId,.60f);

            var appoint=CampaignHUD.MakeTurnButton(row.transform,CharacterPreparations.IsCommander?"Siege commander":"Appoint commander",new Vector2(.60f,.08f),new Vector2(.83f,.30f),()=>{bool ok=CharacterPreparations.Appoint(out var report);Finish(ok,report);});appoint.interactable=!CharacterPreparations.IsCommander;
            CourtSpeak(row.transform,CharacterPreparations.CommanderId,.84f,.97f);

        }

        if(position==0)CampaignHUD.Label(body,"No advisers are currently in your service.",new Vector2(.04f,.2f),new Vector2(.96f,.9f),28);

        if(CharacterPreparations.Invited&&!CharacterPreparations.InService&&!sentencedVisitor)notice.text="Expected arrival: "+CharacterPreparations.Name()+" · "+CharacterPreparations.Status;

    }



    public void WallSpecialActions()

    {

        Open("Wall defences · Special actions","");

        ControlSingleton.Instance.ReturnAction=()=>{Hide();manager.BringUpSiegeUI();};
        LabelCouncilReturn("Defence of the walls");

        var viewport=(RectTransform)body.parent;
        viewport.anchorMax=new Vector2(.945f,.895f);
        Canvas.ForceUpdateCanvases();
        float rowHeight=Mathf.Max(116f,viewport.rect.height/5f);
        BodyHeight(rowHeight*5);
        UnityEngine.UI.Button Order(int index,string title,string description,string terms,string action,UnityEngine.Events.UnityAction click,bool endsDay=false){
            var row=Row(index,rowHeight);
            CampaignHUD.Label(row.transform,title,new Vector2(.03f,.64f),new Vector2(.71f,.96f),28);
            CampaignHUD.Explanation(row.transform,description,new Vector2(.03f,.34f),new Vector2(.71f,.65f),21);
            var cost=CampaignHUD.Label(row.transform,terms,new Vector2(.03f,.045f),new Vector2(.72f,.345f),21);
            cost.enableAutoSizing=true;cost.fontSizeMax=21;cost.fontSizeMin=16;cost.color=ImperialTheme.Gold;
            var min=new Vector2(.735f,.19f);var max=new Vector2(.975f,.81f);
            return endsDay?CampaignHUD.MakeTurnButton(row.transform,action,min,max,click):CampaignHUD.MakeButton(row.transform,action,min,max,click);
        }
        Order(4,"Deepen the Imperial Moat","Send a work party to clear the ditch before the walls.","500–2,000 workers · Pay citizens or spend army morale","Plan work",()=>MoatOrders());
        var defence=FindObjectOfType<DefenseActions>(true);
        string line=VariableSingleton.Instance.EnduringWall.GetCodeName();
        bool last=line=="InnerWall"||WallRepairRules.InnerWallsSalvaged;
        string wall=line=="OuterWall"?"Theodosian Wall":line=="MiddleWall"?"Constantinian Wall":"Severan Wall";
        Order(3,"Abandon wall","Withdraw the garrison from the "+wall+".",last?"Last line of defence · The City will fall":"Surrender this wall permanently","Withdraw",()=>defence.AbandonCurrentWall(),true).interactable=defence!=null&&defence.CanAbandonCurrentWall;
        Order(2,"Sally out","Choose a target and how many riders to send beyond the gates.","Requires cavalry · Riders risk being cut off","Plan sortie",()=>SallyOrders());
        bool fired=false;
        string reason=TechnologySystem.ArtilleryUnavailable(false);
        Order(0,"Counter-battery fire","Destroy 1–5 Ottoman cannons.",
            ArtilleryTerms(false,reason),"Fire",()=>{
                if(fired)return;
                fired=TechnologySystem.CounterBattery(out string result);
                Finish(fired,result);
            },true).interactable=reason==null;
        reason=TechnologySystem.ArtilleryUnavailable(true);
        Order(1,"Fire the Grand Cannon","Choose one of five targets beyond the walls.",
            ArtilleryTerms(true,reason),"Choose target",GrandOrders).interactable=reason==null;
    }

    static string ArtilleryTerms(bool grand,string reason=null) =>
        "Ammunition: "+TechnologySystem.ArtilleryCost(grand)+(TechnologySystem.OrbanCommands?" · Orban’s command":"")+
        (reason==null?"":" · "+reason);

    void GrandOrders()
    {
        string danger=CourtRoster.InService(5)?"Explosion destroys the cannon and kills Orban.":"Explosion destroys the cannon.";
        Open("Fire the Grand Cannon",ArtilleryTerms(true)+$"   ·   Hit {TechnologySystem.GrandHitChance}%   ·   Explosion {TechnologySystem.GrandExplosionChance}%   ·   "+danger);
        ControlSingleton.Instance.ReturnAction=WallSpecialActions;
        LabelCouncilReturn("Wall special actions");
        Canvas.ForceUpdateCanvases();
        float height=Mathf.Max(89f,((RectTransform)body.parent).rect.height/6f);
        BodyHeight(6*height);
        var scene=Row(0,height);
        SceneBackdrop.Apply(scene,"training-cannons",.45f);
        ImperialTheme.Frame(scene);
        bool fired=false;
        void Target(TechnologySystem.GrandTarget target,string title,string effect){
            var row=Row(1+(int)target,height);
            bool available=TechnologySystem.TargetPresent(target);
            var name=CampaignHUD.Label(row.transform,title,new Vector2(.03f,.51f),new Vector2(.72f,.93f),27);
            var detail=CampaignHUD.Explanation(row.transform,effect,new Vector2(.03f,.09f),new Vector2(.72f,.51f),21);
            var fire=CampaignHUD.MakeTurnButton(row.transform,"Fire",new Vector2(.74f,.17f),new Vector2(.97f,.83f),()=>{
                if(fired)return;
                fired=TechnologySystem.FireGrandCannon(target,out string report);
                Finish(fired,report);
            });
            fire.gameObject.name="Fire at "+title;
            fire.interactable=available;
            if(!available)name.color=detail.color=Color.gray;
        }
        Target(TechnologySystem.GrandTarget.Fleet,"Ottoman fleet","Target an Ottoman warship.");
        Target(TechnologySystem.GrandTarget.Tower,"Siege tower","Target a siege tower.");
        Target(TechnologySystem.GrandTarget.Ramp,"Siege ramp","Target the ramp. A hit reduces current progress by a quarter.");
        Target(TechnologySystem.GrandTarget.Janissaries,"Janissary camp","On a hit: 100–200 Janissaries lost.");
        Target(TechnologySystem.GrandTarget.Followers,"Followers’ camp","On a hit: morale −5 · Sultan’s fury +3 · One day of delay.");
    }

    // The palace map now opens the actual defensive orders.
    public void PalaceActions()
    {
        Hide();
        manager.BringUpSiegeUI();
    }
}
