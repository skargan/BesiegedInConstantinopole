using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PhasedAssaultUI : MonoBehaviour
{
    public const float VolleyDuration=7f,CoverDuration=3f,SortieDuration=8f;
    public static bool CanAnimate {get {bool focus=Application.isFocused;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if(TestFocus&&!string.IsNullOrEmpty(VariableSingleton.TestSavePath))focus=true;
#endif
        return focus&&(CampaignHUD.Instance==null||!CampaignHUD.Instance.HasModal)&&(Current==null||!Current.paused);}}
    public static bool Enabled=true;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
    public static bool TestFocus;
#endif
    public static bool ActiveMode { get=>PlayerPrefs.GetInt("Besieged.ActiveAssault",0)==1; set {PlayerPrefs.SetInt("Besieged.ActiveAssault",value?1:0);PlayerPrefs.Save();} }
    public static PhasedAssaultUI Current;
    public PhasedAssault Battle;public int CurrentIncident=-1;
    GameObject panel,choices,arena; TMP_Text title,description,ledger,timer,phaseText;RectTransform marker;
    float elapsed,deadline; RectTransform formation,hourglass; int lastEnemyDead,lastOurDead;Action timeout; bool active,paused,waiting;string activity="";int sortieStrength;
    BattleCrowdView crowd;TMP_Text cue;RectTransform aim;Vector2 aimPoint=new Vector2(.5f,.45f);bool loaded,drawn;float drawAge,feedbackUntil;int firedWindow=-1;Button loadButton,drawButton,fireButton;bool contactsRunning,approachIncident,contactIncident,cannonOffered;
    public static void Open(PhasedAssault battle,Transform parent) {
        if(Current!=null)return;
        var go=new GameObject("Phased assault controller");var ui=go.AddComponent<PhasedAssaultUI>();Current=ui;CouncilMusic.Conflict(go);ui.Battle=battle;if(battle.Practice&&!battle.CurrentCampaignPractice){
            ui.active=ActiveMode;ui.Build(parent);ui.Briefing();
        }else ui.BuildCommand(parent);
    }
    void BuildCommand(Transform parent)
    {
        ControlSingleton.Instance.ClearHistory();
        panel=CampaignHUD.Panel(parent,"Assault command",new Vector2(.015f,.025f),new Vector2(.985f,.87f));
        ImperialTheme.Panel(panel);panel.transform.SetAsLastSibling();
        arena=CampaignHUD.Panel(panel.transform,"Assault painting",new Vector2(.02f,.08f),new Vector2(.54f,.92f));
        title=CampaignHUD.Label(panel.transform,"",new Vector2(.565f,.74f),new Vector2(.975f,.93f),36);
        description=CampaignHUD.Explanation(panel.transform,"",new Vector2(.565f,.46f),new Vector2(.975f,.74f),24);
        description.enableAutoSizing=true;description.fontSizeMin=18;description.fontSizeMax=24;
        choices=CampaignHUD.Panel(panel.transform,"Command orders",new Vector2(.565f,.065f),new Vector2(.975f,.45f));
        choices.GetComponent<Image>().color=Color.clear;
        if(Battle.Landing==null)CommandPost();else LandingOrders();
    }
    void LandingOrders(){
        var sea=Battle.Landing;
        CommandPage("Boats off the "+sea.Coast.Name,$"{sea.Coast.Ships} ships are making for the sea wall with {sea.Men:N0} men. Our watch has {sea.Forces}. Chance of landing · {sea.Coast.Risk}%. Ammunition free after land orders · {sea.Available}.","naval-bosphorus");
        for(int i=0;i<4;i++){
            bool guns=(i&1)!=0,fire=(i&2)!=0;
            int cost=(guns?sea.Guns:0)+(fire?5:0);
            CommandOrder((sea.Coast.Bows>0?"Loose a volley":"Hold the shore")+(guns?" · "+sea.Guns+" guns":"")+(fire?" · Greek Fire":"")+(cost>0?"\n"+cost+" ammunition":""),
                i,()=>{sea.Fire(guns,fire);Beachhead();},sea.CanFire(guns,fire),4);
        }
    }
    void Beachhead(){
        var sea=Battle.Landing;
        if(sea.Ashore==0){LandingResult();return;}
        if(!sea.Local){sea.Wait();Waterfront();return;}
        CommandPage("The Beachhead",sea.Last+$"\nOur {sea.Forces} can strike the first {(sea.Ashore+1)/2} before the rest form up.","naval-smugglers");
        CommandOrder("Drive them into the water\nDefeat · +10 breach pressure",0,()=>{if(sea.Fight(true,false))LandingResult();else Waterfront();});
        CommandOrder("Wait for reinforcements\n+5 breach pressure",1,()=>{sea.Wait();Waterfront();});
    }
    void Waterfront(){
        var sea=Battle.Landing;
        CommandPage("The Enemy Has Landed",sea.Last+$"\n{sea.Ashore} attackers remain. {(sea.CanFight?$"Our strength · {sea.Forces}, {sea.Reinforcements}.":"The waterfront lies undefended.")} Defeat adds 15 breach pressure.","assault-reserves");
        if(!sea.CanFight){
            CommandOrder("Warn the land walls\n+15 breach pressure",0,()=>{sea.Fight(false,false);LandingResult();});
        }else{
        CommandOrder("Lead the charge\n+25% lethality · 30% risk of losing 15–110 vitality",0,()=>{sea.Fight(false,true);LandingResult();});
        CommandOrder("Entrust the attack to the captains",1,()=>{sea.Fight(false,false);LandingResult();});
        }
        CommandOrder(CoastalLanding.CanFallBack?"Withdraw to the next wall":"There is nowhere left to retreat.",2,LeaveCoast,CoastalLanding.CanFallBack);
    }
    void LeaveCoast(){
        Battle.LeaveCoast();AI.Instance.CommitPhased(Battle);CommandAftermath();
    }
    void LandingResult(){
        var sea=Battle.Landing;
        CommandPage("The coastal watch",sea.Last+$"\nTotal breach pressure from the shore · +{sea.Pressure}.","naval-expedition");
        CommandOrder(Battle.Health>0?"To the land walls":"Receive the dispatch",0,()=>{if(Battle.Health>0)CommandPost();else LeaveCoast();});
    }
    int commandPageId;
    string exchangeReport="";
    void CommandPage(string heading,string prose,string art)
    {
        commandPageId++;
        foreach(Transform child in choices.transform){child.gameObject.SetActive(false);Destroy(child.gameObject);}
        title.text=heading;description.text=exchangeReport.Length==0?prose:exchangeReport+"\n\n"+prose;
        exchangeReport="";
        if(Resources.Load<Texture2D>("UI/MidnightMosaic/Scenes/"+art)==null)art="assault-battlefield";
        SceneBackdrop.Apply(arena,art,fitInsideFrame:true);
        var painting=arena.transform.Find("Scene artwork");
        if(painting!=null)ImperialTheme.Frame(painting.gameObject);
    }
    void CommandOrder(string label,int slot,Action action,bool available=true,int rows=3)
    {
        int page=commandPageId;
        float step=.96f/rows,top=1-slot*step;
        var button=CampaignHUD.MakeButton(choices.transform,label,new Vector2(0,top-step+.035f),new Vector2(1,top),()=>{
            if(page!=commandPageId||Current!=this||!choices.activeInHierarchy||CampaignHUD.Instance.HasModal)return;
            action();
        });
        button.interactable=available;
        var text=button.GetComponentInChildren<TMP_Text>();text.enableAutoSizing=true;text.fontSizeMin=16;text.fontSizeMax=24;
    }
    bool dispatchOnly;
    string comparison;
    bool Observing=>Battle.Command==PhasedAssault.Authority.Observer;
    void CommandPost(){
        string address=Battle.CommanderId<0?"Captains":Battle.Commander;
        string equipment=Battle.Tower?" A siege tower approaches.":Battle.Ram?" A ram approaches.":"";
        CommandPage("Who will command the defence?",AssaultDispatch.Opening(Battle,VariableSingleton.GetFloatVariable("fMoat")>0)+equipment+
            (Battle.Guards>0?" Your personal Guard awaits your express order.":""),"assault-watch");
        CommandOrder("I will command the defence.\nArmy morale +1"+(Battle.CommanderId<0?"":" · "+Battle.Commander+"’s loyalty −1"),0,()=>Begin(PhasedAssault.Authority.Emperor));
        CommandOrder(address+", you have the command. I shall observe from the tower.\nOne personal intervention",1,()=>Begin(PhasedAssault.Authority.Observer));
        CommandOrder("Take command. Send word to the palace when the fighting is over.\nReceive the dispatch · No personal risk",2,()=>Begin(PhasedAssault.Authority.Palace));
    }
    void Begin(PhasedAssault.Authority role){
        if(!Battle.ChooseAuthority(role))return;
        dispatchOnly=role==PhasedAssault.Authority.Palace;
        if(Observing && Battle.CommanderId>=0)CharacterPortraits.Draw(panel.transform,Battle.CommanderId,new Vector2(.025f,.09f),new Vector2(.13f,.29f));
        CommandStep();
    }
    void ApproachOrder(PhasedAssault.Order order){
        Battle.ExecuteOrder(order,VariableSingleton.GetFloatVariable("fMoat"),TechnologySystem.Has("GreekFire")?Battle.Attackers*.05f:0);
        exchangeReport=Battle.TargetReport.Length>0?Battle.TargetReport:"The archers bring down "+Battle.ArcherApplied+" attackers on the approach.";
        CommandStep();
    }
    void Officer(string heading,string order,string reason,Action execute,string art){
        if(dispatchOnly){execute();return;}
        CommandPage(heading,"<b>"+order+"</b>  "+reason,art);
        CommandOrder("Let the order stand",0,execute);
        CommandOrder("Go to the parapet",1,Parapet,HasDeed());
        CommandOrder("Send me the final report",2,()=>{dispatchOnly=true;execute();});
    }
    void CommandStep(){
        if(Battle.Stage==PhasedAssault.Phase.Approach){
            if(Observing || dispatchOnly){
                var order=Battle.OfficerOrder;
                Officer(Battle.Commander,order==PhasedAssault.Order.Engine?"Fire on the engine.":"Order a general volley.",
                    order==PhasedAssault.Order.Engine?"Its crew is within bowshot.":"The leading ranks have come within range.",()=>ApproachOrder(order),"assault-formation");
            }else{
                CommandPage("Orders from the tower","The watch awaits your standing order. "+(Battle.CanCommandVolley?"Your archers can fire as the attackers approach.":"The garrison will meet the advance with the forces available."),"assault-formation");
                CommandOrder(Battle.CanCommandVolley?"Order a general volley":"Meet the advance",0,()=>ApproachOrder(PhasedAssault.Order.General));
                CommandOrder("Choose a target",1,Targets,(Battle.CanCommandVolley&&(Battle.Tower||Battle.Ram||(Battle.Mixed&&!Battle.Engineering))) || (Battle.ArrowScreens&&Battle.Cannons>0&&Battle.Ammo>0&&!Battle.GunResolved));
                CommandOrder("Go to the parapet",2,Parapet,HasDeed());
            }
            return;
        }
        while(Battle.Round<3 && Battle.EnemyLeft>0){
            Battle.OpenContactRound();
            if(Battle.TargetRole>=1){
                int role=Battle.TargetRole;
                CommandPage("A formation comes into range",role==1?"The Balkan main body has joined the vanguard. One volley remains.":"The Janissaries have entered the fighting. One volley remains.","assault-formation");
                CommandOrder(role==1?"Fire on the Balkan main body":"Fire on the Janissaries",0,()=>{Battle.ReleaseVolley(true);CommandStep();});
                CommandOrder(role==1?"Hold for the reserve":"Resume general fire",1,()=>{if(role==2)Battle.ReleaseVolley(false);Battle.Clash();CommandStep();});
                return;
            }
            if(Battle.ContactExpected && Battle.Round==0 && !dispatchOnly){
                if(Observing)Officer(Battle.Commander,"Hold the line.","The leading ranks have reached the parapet.",Engage,"assault-battlefield");
                else{
                    CommandPage("Contact at the wall",Battle.Type==3?"The garrison meets the advance.":"The first ladders reach the parapet. The garrison holds its positions.","assault-battlefield");
                    CommandOrder("Hold the line",0,Engage);
                    CommandOrder("Go to the parapet",1,Parapet,HasDeed());
                }
                return;
            }
            Battle.Clash();
        }
        if(Battle.GuardsNeeded==0 || Battle.Health==0){CommandResult(Battle.GuardsNeeded==0);return;}
        if(!Battle.ReserveAssigned){
            string threat=Battle.SignalFront==0?"gate":"curtain wall";
            if(Observing||dispatchOnly)Officer(Battle.Commander,"Reinforce the "+threat+".","The watch signals heavy fighting there.",()=>Reinforce(Battle.OfficerReserve),"assault-reserves");
            else{
                CommandPage("Send in the reserve","The watch signals the "+threat+". Where will you send the greater part of the reserve?","assault-reserves");
                CommandOrder("Reinforce the gate",0,()=>Reinforce(75));
                CommandOrder("Divide the reserve evenly",1,()=>Reinforce(50));
                CommandOrder("Reinforce the curtain wall",2,()=>Reinforce(25));
            }
            return;
        }
        int needed=Battle.GuardsNeeded;
        if(dispatchOnly){CommandResult(!Battle.Practice&&!CoastalLanding.CanFallBack&&Battle.Guards>=Battle.GuardsNeeded);return;}
        CommandPage("The breach",(Observing&&(Battle.Practice||CoastalLanding.CanFallBack)?"<b>Withdraw from the line.</b> Only the Emperor can release the personal Guard. ":"")+needed+" Varangians can hold the breach at the cost of their lives. You have "+Battle.Guards+" available.","assault-reserves");
        CommandOrder("Commit "+needed+" Varangians",0,()=>CommandResult(true),Battle.Guards>=needed,Observing?4:3);
        bool retreat=Battle.Practice||CoastalLanding.CanFallBack;
        CommandOrder(retreat?(Observing?"Let the order stand":"Withdraw from this line"):Battle.Guards<needed?"The breach is lost":"There is nowhere left to retreat.",1,()=>CommandResult(false),retreat||Battle.Guards<needed,Observing?4:3);
        CommandOrder("Go to the parapet",2,Parapet,HasDeed(),Observing?4:3);
        if(Observing)CommandOrder("Send me the final report",3,()=>CommandResult(!retreat&&Battle.Guards>=needed),true,4);
    }
    void Engage(){Battle.Clash();CommandStep();}
    void Reinforce(int share){Battle.AssignReserve(share);CommandStep();}
    void Targets(){
        CommandPage("Choose a target","Concentrated fire trades some immediate losses for a particular objective.","assault-formation");
        int slot=0;
        if(Battle.ArrowScreens && Battle.Cannons>0 && Battle.Ammo>0 && !Battle.GunResolved)
            CommandOrder("Fire on the mantlets",slot++,()=>{Battle.FireAtScreens();ApproachOrder(PhasedAssault.Order.General);});
        if(Battle.Tower||Battle.Ram)CommandOrder("Target the siege engine",slot++,()=>ApproachOrder(PhasedAssault.Order.Engine));
        if(Battle.Mixed && !Battle.Engineering)CommandOrder("Hold one volley for the following ranks",slot++,()=>ApproachOrder(PhasedAssault.Order.HoldVolley));
        CommandOrder("Return to orders",slot,CommandStep);
    }
    bool HasDeed(){
        foreach(PhasedAssault.Deed d in Enum.GetValues(typeof(PhasedAssault.Deed)))if(Battle.CanAttempt(d))return true;
        return false;
    }
    void Parapet(){
        CommandPage("On the parapet",Battle.Stage==PhasedAssault.Phase.Approach && !Observing?
            "The captains will order a general volley. You may intervene personally once.":"You may intervene personally once. Orders already given remain in force.","assault-battlefield");
        int slot=0;
        foreach(PhasedAssault.Deed d in Enum.GetValues(typeof(PhasedAssault.Deed))){
            if(Battle.CanAttempt(d))CommandOrder(PhasedAssault.DeedName(d),slot++,()=>Wager(d),true,4);
        }
        CommandOrder("Return to the tower",slot,CommandStep,true,4);
    }
    void Wager(PhasedAssault.Deed d){
        int min=PhasedAssault.Minimum(d),max=PhasedAssault.Maximum(d);
        string effect=d==PhasedAssault.Deed.Cannon?"8–24 enemy losses. This replaces the ordinary gun allocation of about "+Mathf.RoundToInt(Battle.GunBudget*Battle.GunFactor)+" enemy losses.":
            d==PhasedAssault.Deed.Bow?"1–3 enemy losses.":d==PhasedAssault.Deed.Ladders?"3–8 enemy losses and less pressure at the wall.":"4–12 enemy losses and less pressure at the breach. Failure costs 2 additional Vitality.";
        CommandPage(PhasedAssault.DeedName(d),effect+" Resistance "+min+"–"+max+". Match or exceed it to succeed. The stake is spent either way.","assault-battlefield");
        for(int i=1;i<=3;i++){
            int stake=i;string label=stake<min?"Cannot overcome resistance":Battle.Health<=stake?"Insufficient Vitality":"Vitality "+Battle.Health+" → "+(Battle.Health-stake);
            if(d==PhasedAssault.Deed.Breach && Battle.CanStake(d,stake) && Battle.Health-stake<=2)label+=" · Failure could kill the Emperor";
            CommandOrder("Stake "+stake+" · "+label,i-1,()=>{
                if(!Battle.Intervene(d,stake))return;
                CommandPage(Battle.PersonalHeading,Battle.PersonalResult,"assault-battlefield");
                CommandOrder(Battle.Health==0?"Receive the dispatch":"Return to the tower",0,()=>{
                    if(Battle.Stage==PhasedAssault.Phase.Approach)ApproachOrder(Observing?Battle.OfficerOrder:PhasedAssault.Order.General);
                    else CommandStep();
                });
            },Battle.CanStake(d,stake),4);
        }
        CommandOrder("Back",3,Parapet,true,4);
    }
    void CommandResult(bool hold)
    {
        if(Battle.Finished)return;
        Battle.Resolve(hold);
        if(!Battle.Finished)return;
        AI.Instance.CommitPhased(Battle);
        exchangeReport="";
        if(Battle.RecoveryAttempt){
            CommandPage("The Price of Retreat",AssaultDispatch.Retreat(Battle),"assault-line-holds");
            CommandOrder("Continue",0,CommandAftermath);return;
        }
        CommandAftermath();
    }
    void CommandAftermath(){
        CommandPage(Battle.Health==0?"The Emperor falls":Battle.Held?"The line holds":"The line falls",
            AssaultDispatch.CommandSummary(Battle)+(Battle.Landing?.Reckoning.Length>0?"\n"+Battle.Landing.Reckoning:""),"assault-"+(Battle.Held?"line-holds":"reserves"));
        bool practice=Battle.CurrentCampaignPractice;
        if(practice)comparison=AssaultPractice.FinishAttempt(Battle);
        int rows=practice?4:3;
        CommandOrder("Read the assault report",0,()=>CampaignHUD.Instance.ShowReport("Assault report",AssaultDispatch.Report(Battle)+(practice?"\n\n"+comparison:""),()=>CampaignHUD.Instance.DismissReport(),dispatch:true),true,rows);
        if(practice){
            CommandOrder("Replay the same assault",1,()=>NextPractice(true),true,rows);
            CommandOrder("Face another assault",2,()=>NextPractice(false),true,rows);
        }
        CommandOrder(Battle.Practice?"Return to Testing Mode":"Continue to siege report",practice?3:1,()=>{
            panel.SetActive(false);Destroy(panel);Current=null;
            if(Battle.Practice)AssaultPractice.Return();else FindObjectOfType<AssaultUI>(true).AssaultAftermathUI();
            Destroy(gameObject);
        },true,rows);
    }
    void NextPractice(bool replay)
    {
        panel.SetActive(false);Destroy(panel);Current=null;
        AssaultPractice.ContinueSeries(replay);
        Destroy(gameObject);
    }
    void Build(Transform parent) {
        ControlSingleton.Instance.ClearHistory();
        panel=CampaignHUD.Panel(parent,"The assault",new Vector2(.015f,.015f),new Vector2(.985f,.865f));ImperialTheme.Panel(panel);panel.transform.SetAsLastSibling();
        title=CampaignHUD.Label(panel.transform,"",new Vector2(.035f,.91f),new Vector2(.74f,.98f),32);
        phaseText=CampaignHUD.Explanation(panel.transform,"",new Vector2(.035f,.85f),new Vector2(.96f,.91f),19);
        arena=CampaignHUD.Panel(panel.transform,"Battlefield",new Vector2(.035f,.45f),new Vector2(.64f,.83f));
        var art=Resources.Load<Texture2D>("UI/MidnightMosaic/Scenes/assault-battlefield");if(art==null)art=Resources.Load<Texture2D>("UI/MidnightMosaic/Scenes/walls-war");
        SceneBackdrop.Apply(arena,Resources.Load<Texture2D>("UI/MidnightMosaic/Scenes/assault-battlefield")!=null?"assault-battlefield":"walls-war");
        var painting=arena.transform.Find("Scene artwork");
        if(painting!=null)ImperialTheme.Frame(painting.gameObject);
        crowd=arena.AddComponent<BattleCrowdView>();crowd.Initialise(Battle);
        cue=CampaignHUD.Label(arena.transform,"",new Vector2(.04f,.84f),new Vector2(.96f,.99f),21);cue.alignment=TextAlignmentOptions.Center;cue.fontStyle=FontStyles.Bold;cue.raycastTarget=false;
        aim=Picture(arena.transform,"Arrow landing area",AssaultImpact.Glow,new Vector2(.4f,.35f),new Vector2(.6f,.5f));aim.GetComponent<RawImage>().color=new Color(.95f,.78f,.30f,.35f);aim.gameObject.SetActive(false);
        var read=CampaignHUD.Panel(panel.transform,"Situation",new Vector2(.035f,.24f),new Vector2(.64f,.43f));read.GetComponent<Image>().color=ImperialTheme.Navy;
        description=CampaignHUD.Explanation(read.transform,"",new Vector2(.025f,.02f),new Vector2(.975f,.98f),23);description.enableAutoSizing=true;description.fontSizeMin=18;
        var log=CampaignHUD.Panel(panel.transform,"Assault ledger",new Vector2(.66f,.24f),new Vector2(.965f,.83f));log.GetComponent<Image>().color=ImperialTheme.Navy;
        ledger=CampaignHUD.Explanation(log.transform,"",new Vector2(.04f,.04f),new Vector2(.96f,.96f),22);ledger.enableAutoSizing=true;ledger.fontSizeMin=17;
        choices=CampaignHUD.Panel(panel.transform,"Orders",new Vector2(.035f,.025f),new Vector2(.965f,.22f));choices.GetComponent<Image>().color=Color.clear;
        timer=CampaignHUD.Label(panel.transform,"",new Vector2(.75f,.92f),new Vector2(.96f,.98f),23);
        var hour=Resources.Load<Texture2D>("UI/MidnightMosaic/Scenes/assault-hourglass");if(hour!=null){hourglass=Picture(panel.transform,"Hourglass",hour,new Vector2(.72f,.92f),new Vector2(.75f,.98f));}
    }
    static RectTransform Picture(Transform parent,string name,Texture2D texture,Vector2 min,Vector2 max) {
        var go=new GameObject(name,typeof(RectTransform),typeof(RawImage));go.transform.SetParent(parent,false);
        var r=go.GetComponent<RectTransform>();r.anchorMin=min;r.anchorMax=max;r.offsetMin=r.offsetMax=Vector2.zero;
        var image=go.GetComponent<RawImage>();image.texture=texture;image.raycastTarget=false;return r;
    }
    void Screen(string heading,string text,int phase) {
        waiting=false;timeout=null;activity="";timer.text="";if(cue!=null)cue.text="";if(aim!=null)aim.gameObject.SetActive(false);
        foreach(Transform child in choices.transform)Destroy(child.gameObject);
        if(marker!=null)Destroy(marker.parent.gameObject);
        title.text=heading;description.text=text;
        string[] names={"Command","Approach","Engines","At the walls","Breach","Aftermath"};
        phaseText.text="";for(int i=0;i<names.Length;i++)phaseText.text+=(i==phase?"<color=#E8C36F>"+names[i]+"</color>":names[i])+(i<5?"   →   ":"");
        RefreshLedger();
    }
    void Order(string label,int slot,int count,Action action,bool enabled=true) {
        float w=1f/count;var button=CampaignHUD.MakeButton(choices.transform,label,new Vector2(slot*w+.008f,.07f),new Vector2((slot+1)*w-.008f,.93f),()=>{if(paused||CampaignHUD.Instance.HasModal)return;action();});button.interactable=enabled;
        var text=button.GetComponentInChildren<TMP_Text>();text.enableAutoSizing=true;text.fontSizeMin=16;text.fontSizeMax=23;
    }
    void RefreshLedger() {
        if(Battle.Dead>lastEnemyDead || Battle.OurDead>lastOurDead)Impact(Battle.OurDead>lastOurDead);
        lastEnemyDead=Battle.Dead;lastOurDead=Battle.OurDead;if(crowd!=null)crowd.FloatLosses();
        ledger.text="<b>THIS ASSAULT</b>\nCommitted attackers: "+Battle.Attackers.ToString("N0")+"\nEnemy survivors: "+Battle.EnemyLeft.ToString("N0")+"\nEnemy dead: "+Battle.Dead.ToString("N0")+"\nOur casualties: "+Battle.OurDead+"\n\nArchers "+Battle.VolleyMultiplier.ToString("0%")+"\nReserve guards: "+Battle.Guards+"\nBreach pressure: "+(Battle.Finished?0:Battle.GuardsNeeded)+"\nEmperor vitality: "+Battle.Health+"%\n\n"+(Battle.Journal.Count>0?Battle.Journal[Battle.Journal.Count-1]:"");
    }
    public void Briefing() {
        Screen("The Ottoman assault",(Battle.Mixed?Battle.FormationReport+"\n":"")+"Choose where you command. Frontline leadership adds 8% to melee output but increases exposure and can bring a personal emergency. Safe command has no personal combat risk. Timed play is optional."+(!Battle.Practice?"\n"+DefencePosture.Summary:""),0);
        if(!Battle.Practice)Order("Review land / sea dispositions",3,4,()=>DefencePosture.Show(FindObjectOfType<ManagerUI>(true),()=>{AI.Instance.RefreshDisposition(Battle);Briefing();}));
        Order(active?"Minigames: ON\nSwitch off":"Minigames: OFF\nSwitch on",0,Battle.Practice?3:4,()=>{active=!active;ActiveMode=active;Briefing();});
        Order("Command from shelter",1,Battle.Practice?3:4,()=>{Battle.Frontline=false;PrepareApproach();});
        Order("Join the parapet\nPersonal risk",2,Battle.Practice?3:4,()=>{Battle.Frontline=true;PrepareApproach();});
    }
    void BeginTimer(string kind,float seconds,Action onTimeout) {
        activity=kind;elapsed=0;deadline=seconds;timeout=onTimeout;waiting=true;Battle.TimedMoments++;
        var track=CampaignHUD.Panel(arena.transform,"Timing track",new Vector2(.08f,.10f),new Vector2(.92f,.21f));track.GetComponent<Image>().color=ImperialTheme.Navy;
        var zone=CampaignHUD.Panel(track.transform,"Effective range",new Vector2(kind=="cover"?.45f:.30f,0),new Vector2(kind=="cover"?.80f:.70f,1));zone.GetComponent<Image>().color=new Color(.22f,.40f,.36f);
        var centre=CampaignHUD.Panel(track.transform,"Ideal range",new Vector2(kind=="cover"?.57f:.36f,0),new Vector2(kind=="cover"?.68f:.64f,1));centre.GetComponent<Image>().color=new Color(.8f,.64f,.3f);
        marker=CampaignHUD.Panel(track.transform,"Enemy advance",new Vector2(0,0),new Vector2(.015f,1)).GetComponent<RectTransform>();marker.GetComponent<Image>().color=Color.white;
    }
    void PrepareApproach(){if(!approachIncident){approachIncident=true;Incident(0,Cover);}else Cover();}
    void Incident(int phase,Action next){
        int id=Battle.Practice&&AssaultPractice.ForcedIncident>=0&&AssaultIncidents.All[AssaultPractice.ForcedIncident].Phase==phase?AssaultPractice.ForcedIncident:AssaultIncidents.Select(phase,Battle);
        if(id<0){next();return;}var e=AssaultIncidents.All[id];
        Screen(e.Title,e.Text,phase==0?1:3);CurrentIncident=id;Battle.Journal.Add("Incident: "+e.Title);
        for(int i=0;i<e.Choices.Length;i++){int choiceIndex=i;var c=e.Choices[i];string why=AssaultIncidents.Unavailable(c,Battle);Order(c.Name+"\n"+(why??(string.IsNullOrEmpty(c.Terms)?"Ordinary response":c.Terms)),i,e.Choices.Length,()=>{if(CurrentIncident==id&&AssaultIncidents.Choose(id,choiceIndex,Battle)){CurrentIncident=-1;RefreshLedger();next();}},why==null);}
    }
    void Cover() {
        if(!active || CouncilActions.Int("iTurkCannons")==0){Battle.Shelter(.65f);Volley();return;}
        Screen("Watch the Ottoman gun crews","The fuse is lit. Order cover as the gun crews pull back. Green/gold means safe timing; waiting through the blast risks archers. Read first, then start the three-second challenge.",1);
        Order("Start cover drill · 3 seconds",0,1,()=>{
            OrderLive("Take cover [Space]",()=>{Battle.Shelter(Mathf.Clamp01(elapsed/CoverDuration));Volley();});
            BeginTimer("cover",CoverDuration,()=>{Battle.Shelter(1f);Volley();});
        });
    }
    public void Volley() {
        if(!cannonOffered&&Battle.Cannons>0&&Battle.Ammo>0&&(active||Battle.ArrowScreens||Battle.Mixed)){cannonOffered=true;Cannon();return;}
        Screen("Archers to the parapet",active?"Three volleys over seven seconds. A: load. W: draw. D: fire. Move the mouse over the battlefield to place your landing area. Loose when the fresh rank enters effective range. Instructions are untimed; start when ready.":"Minigames are off: the captains manage cover and range at ordinary strength. No timing bonus, penalty or cover casualties apply.",1);
        if(Battle.Archers==0){AfterVolley();return;}
        if(active)Order("Start volleys · 7 seconds",0,1,StartVolleys);
        else Order("Automatic volleys · ×1.00",0,1,()=>{Battle.Shelter(.65f);while(Battle.Shots<3)Battle.Volley(0);Arrows();AfterVolley();});
    }
    void OrderLive(string label,Action action){foreach(Transform t in choices.transform)Destroy(t.gameObject);Order(label,0,1,action);}
    void StartVolleys(){
        description.text="A: load → W: draw → D: loose. Aim at the advancing rank. Gold marks the best timing. Three volleys; seven seconds.";feedbackUntil=0;
        foreach(Transform t in choices.transform)Destroy(t.gameObject);loaded=drawn=false;firedWindow=-1;drawAge=0;aim.gameObject.SetActive(true);
        loadButton=LiveButton("A · Load",0,LoadBow);drawButton=LiveButton("W · Draw",1,DrawBow);fireButton=LiveButton("D · Fire",2,Fire);
        BeginTimer("volley",VolleyDuration,()=>{while(Battle.Shots<3)Battle.Volley(-.25f);AfterVolley();});
    }
    Button LiveButton(string text,int n,Action action){Order(text,n,3,action);return choices.transform.GetChild(choices.transform.childCount-1).GetComponent<Button>();}
    void LoadBow(){if(activity!="volley"||!waiting)return;int window=Mathf.Min(2,(int)(elapsed/(VolleyDuration/3)));if(firedWindow==window||loaded)return;loaded=true;drawn=false;drawAge=0;}
    void DrawBow(){if(activity=="volley"&&waiting&&loaded&&!drawn){drawn=true;drawAge=0;}}

    void Fire() {
        if(activity!="volley"||!waiting||!loaded||!drawn||drawAge<.16f)return;
        float slice=VolleyDuration/3;int window=Mathf.Min(2,(int)(elapsed/slice));if(firedWindow==window)return;
        while(Battle.Shots<window)Battle.Volley(-.25f);
        float progress=(elapsed-window*slice)/slice;Vector2 target=new Vector2(Mathf.Lerp(.83f,.20f,progress),Mathf.Lerp(.64f,.16f,progress));
        float aimPenalty=Mathf.Clamp(Vector2.Distance(aimPoint,target)-.14f,0,.5f)*.5f;
        float score=Mathf.Clamp(PhasedAssault.VolleyScore(progress)-aimPenalty,-.25f,.25f);Battle.Volley(score);firedWindow=window;loaded=drawn=false;feedbackUntil=elapsed+.45f;
        Arrows();RefreshLedger();cue.text="Volley "+(window+1)+"/3 · "+score.ToString("+0%;-0%;0%")+" · reloading";
    }
    void AfterVolley() {
        waiting=false;crowd.Advance(.78f);Battle.Approach(VariableSingleton.GetFloatVariable("fMoat"),TechnologySystem.Has("GreekFire")?Battle.Attackers*.05f:0);
        if(Battle.EnemyLeft<=0){FinishBattle(true);return;}
        if(Battle.Tower||Battle.Ram)SortieMenu();else Contact();
    }
    void Cannon(){
        if(Battle.Mixed && !Battle.Engineering){
            Screen("Give the gunners their orders","The irregulars are crossing first. Fire now, or keep the guns loaded until the Azab infantry advance.",1);
            int options=Battle.ArrowScreens?3:2;
            Order("Fire on the vanguard",0,options,()=>{Battle.FireGun(0);Volley();});
            Order("Hold fire for the main body",1,options,()=>{Battle.HoldShot();Volley();});
            if(Battle.ArrowScreens)Order("Shatter the arrow shields",2,3,()=>{Battle.FireAtScreens();Volley();});
            return;
        }
        if(!active){Screen("Choose the gunners' target","Timber mantlets protect the advancing ranks from arrows. Fire into the ranks for ordinary cannon damage, or fire at the screens: half cannon damage and fewer shields against our archers. This choice is untimed.",1);Order("Fire into the ranks",0,2,()=>{Battle.FireGun(0);Volley();});Order("Shatter the arrow shields",1,2,()=>{Battle.FireAtScreens();Volley();});return;}
        Screen("Command the wall gun","Move the mouse over the ground to aim. Fire once into the approaching ranks: D or the fire button. Your shot uses this assault's gun allocation; it cannot create unlimited extra damage. This aiming encounter is untimed.",1);
        Order("Take the gun · aim and fire",0,Battle.ArrowScreens?3:2,()=>{foreach(Transform t in choices.transform)Destroy(t.gameObject);Order("Fire the cannon [D]",0,1,CannonShot);activity="cannon";waiting=true;elapsed=0;aim.gameObject.SetActive(true);cue.text="AIM INTO THE DENSEST RANKS · D: FIRE";crowd.Advance(.5f,true);});
        Order("Let the gunners fire normally",1,Battle.ArrowScreens?3:2,Volley);
        if(Battle.ArrowScreens)Order("Shatter the arrow shields\nHalf gun damage; restore arrows",2,3,()=>{Battle.FireAtScreens();RefreshLedger();Volley();});
    }
    void CannonShot(){
        if(activity!="cannon"||!waiting)return;waiting=false;float distance=Vector2.Distance(aimPoint,new Vector2(.515f,.40f));Battle.FireGun(Mathf.Clamp(.25f-distance,-.25f,.25f));crowd.Blast(aimPoint);RefreshLedger();cue.text="SHOT AWAY · "+Battle.Dead+" total enemy losses";StartCoroutine(AfterCannon());
    }
    System.Collections.IEnumerator AfterCannon(){float t=0;while(t<.65f){if(CanAnimate)t+=Time.unscaledDeltaTime;yield return null;}Volley();}
    void SortieMenu() {
        Screen("A target outside the gate","A siege engine has advanced beyond its escort. A brief sortie risks fewer men; a heavy sortie has a better chance of destroying it. Casualties rise sharply with time outside. Success reduces breach pressure by 12.",2);
        Order("Keep the gates shut",0,3,()=>{Battle.Sortie(0,0);Contact();});
        Order("Send up to 100 raiders",1,3,()=>StartSortie(1),Battle.Infantry>0);
        Order("Send up to 300 men",2,3,()=>StartSortie(2),Battle.Infantry>0);
    }
    void StartSortie(int strength) {
        sortieStrength=strength;Screen("Recall the sortie","Enemy reinforcements gather beyond the smoke. A longer stay improves the chance of burning the engine but increases losses. If time expires, the party withdraws.",2);
        if(active&&Battle.TimedMoments<2){Order("Begin sortie · 8 seconds",0,1,()=>{OrderLive("Recall now",()=>{Battle.Sortie(sortieStrength,Mathf.Clamp01(elapsed/SortieDuration));Contact();});BeginTimer("sortie",SortieDuration,()=>{Battle.Sortie(sortieStrength,1);Contact();});});}
        else{Order("Quick strike\nLow exposure",0,3,()=>{Battle.Sortie(strength,.2f);Contact();});Order("Press the attack\nModerate exposure",1,3,()=>{Battle.Sortie(strength,.55f);Contact();});Order("Stay until it burns\nHigh exposure",2,3,()=>{Battle.Sortie(strength,.9f);Contact();});}
    }
    public void Contact() {
        if(Battle.Round>=3||Battle.EnemyLeft<=0){Reserve();return;}
        if(!contactIncident){contactIncident=true;Incident(1,Contact);return;}
        if(!contactsRunning){contactsRunning=true;StartCoroutine(ContactWaves());}
    }
    System.Collections.IEnumerator ContactWaves(){
        while(Battle.Round<3&&Battle.EnemyLeft>0){
            Screen(Battle.Engineering?"Contact at the wall":Battle.Mixed?new[]{"Irregular vanguard","Balkan main body","Janissary reserve"}[Battle.Round]:"Contact · wave "+(Battle.Round+1)+" of 3","Ladders strike stone. The enemy meets your companies on the wall. Losses appear over the fighting ranks; the right-hand ledger retains the totals.",3);
            Order("Resolve remaining contact",0,1,()=>{while(Battle.Round<3&&Battle.EnemyLeft>0)Battle.Clash();});
            float t=0;while(t<1.1f){if(CanAnimate)t+=Time.unscaledDeltaTime;yield return null;}
            Battle.Clash();RefreshLedger();crowd.Advance(.8f+Battle.Round*.06f);
        }
        contactsRunning=false;Reserve();
    }
    void Reserve() {
        if(Battle.EnemyLeft<=0||Battle.GuardsNeeded==0){Danger();return;}
        string clue=Battle.SignalFront==0?"The drums gather near the gate, while scattered ladders still threaten the curtain.":"Dense shield formations gather below the curtain, while the gate is loudly threatened.";
        Screen("Two threatened positions",clue+" These signs may conceal a feint. Divide the same reserve between the two fronts. Correct concentration lowers pressure; leaving the main effort thin increases it.",4);
        Order("Gate 75% · Curtain 25%",0,3,()=>{Battle.AssignReserve(75);Danger();});
        Order("Divide evenly · 50 / 50",1,3,()=>{Battle.AssignReserve(50);Danger();});
        Order("Gate 25% · Curtain 75%",2,3,()=>{Battle.AssignReserve(25);Danger();});
    }
    void Danger() {
        if(Battle.Frontline && Battle.GuardsNeeded>0){Battle.Journal.Add("Incident: "+AssaultIncidents.All[23].Title);Screen("The Emperor at the breach","The fighting has reached your position. Your guard can escort you away with a non-fatal wound. Leading a countercharge reduces breach pressure by 8, but costs 15–40 health and can kill you. No timer applies.",4);Order("Accept the escort\nLose 3–10 health; survive",0,active?3:2,()=>{Battle.Emergency(false);Breach();});Order("Lead the countercharge\n15–40 health; possible death",1,active?3:2,()=>{Battle.Emergency(true);Breach();});if(active)Order("Hold the passage personally\nMouse-sword duel; nonfatal exit",2,3,()=>{panel.SetActive(false);AssaultDuelUI.Open(panel.transform.parent,(won,wounds)=>{panel.SetActive(true);Battle.CompleteDuel(won,wounds);Breach();});});}
        else Breach();
    }
    void Breach() {
        if(Battle.Health<=0||Battle.GuardsNeeded==0){FinishBattle(true);return;}
        Screen("Hold the breach","The line has been penetrated. Commit "+Battle.GuardsNeeded+" Varangians to hold it, at the cost of those guards, or fall back to the next defensive line. Surviving attackers remain in the Ottoman army.",4);
        Order("Commit "+Battle.GuardsNeeded+" guards",0,2,()=>FinishBattle(true),Battle.Guards>=Battle.GuardsNeeded);
        Order("Abandon this line",1,2,()=>FinishBattle(false));
    }
    public void FinishBattle(bool guards) {
        if(Battle.Health<=0)guards=false;
        Battle.Resolve(guards);if(!Battle.Finished)return;
        AI.Instance.CommitPhased(Battle);
        if(Battle.RecoveryAttempt){CommandPage("The Price of Retreat",AssaultDispatch.Retreat(Battle),"assault-line-holds");CommandOrder("Continue",0,PhaseAftermath);return;}
        PhaseAftermath();
    }
    void PhaseAftermath(){
        Screen("Assault aftermath",Battle.Result+(Battle.Mixed?"\n"+Battle.LossReport:"")+"\nEnemy losses: "+Battle.Dead+". Our losses: "+Battle.OurDead+". Read the ledger or return to the siege report; the next siege day awaits your orders.",5);
        Order("Read phase ledger",0,2,()=>CampaignHUD.Instance.ShowReport("Assault ledger",AssaultDispatch.Report(Battle),()=>CampaignHUD.Instance.DismissReport(),dispatch:true));
        Order(Battle.Practice?"Return to Testing Mode":"Continue to siege report",1,2,()=>{Destroy(panel);Current=null;if(Battle.Practice)AssaultPractice.Return();else FindObjectOfType<AssaultUI>(true).AssaultAftermathUI();Destroy(gameObject);});
    }
    void Impact(bool ourLoss) {
        for(int i=0;i<12;i++) {
            var go=new GameObject("Impact smoke",typeof(RectTransform),typeof(RawImage));go.transform.SetParent(arena.transform,false);
            var r=go.GetComponent<RectTransform>();float x=PresentationRandom.Range(.25f,.8f),y=ourLoss?.13f:PresentationRandom.Range(.3f,.6f);
            r.anchorMin=r.anchorMax=new Vector2(x,y);r.sizeDelta=new Vector2(30,30);var image=go.GetComponent<RawImage>();image.texture=AssaultImpact.Glow;image.raycastTarget=false;image.color=ourLoss?new Color(.8f,.32f,.12f,.6f):new Color(.8f,.69f,.4f,.6f);go.AddComponent<AssaultImpact>();
        }
    }
    void Arrows() {
        var rect=arena.GetComponent<RectTransform>();
        for(int i=0;i<16;i++){var go=new GameObject("Arrow",typeof(RectTransform),typeof(Image));go.transform.SetParent(arena.transform,false);var r=go.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=Vector2.zero;r.sizeDelta=new Vector2(11,2);var img=go.GetComponent<Image>();img.color=new Color(.95f,.85f,.6f);img.raycastTarget=false;
            Vector2 origin=new Vector2(.07f+i*.006f,.09f),end=aimPoint+new Vector2((i%4-1.5f)*.013f,(i/4-1.5f)*.012f);go.AddComponent<AssaultArrow>().Initialise(Vector2.Scale(origin,rect.rect.size),Vector2.Scale(end,rect.rect.size));}
    }
    void Update() {
        bool focused=Application.isFocused;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if(!string.IsNullOrEmpty(VariableSingleton.TestSavePath)&&TestFocus)focused=true;
#endif
        paused=!focused||(CampaignHUD.Instance!=null&&CampaignHUD.Instance.HasModal);
        if(hourglass!=null)hourglass.localRotation=Quaternion.Euler(0,0,waiting&&!paused?Mathf.Sin(elapsed*2)*12:0);
        if(!waiting||paused)return;
        elapsed+=Time.unscaledDeltaTime;
        if(activity!="cannon"&&elapsed>=deadline){waiting=false;var expired=timeout;timeout=null;expired?.Invoke();return;}
        if(activity=="cannon"){
            Vector2 point;var frame=arena.GetComponent<RectTransform>();if(RectTransformUtility.ScreenPointToLocalPointInRectangle(frame,Input.mousePosition,null,out point)&&frame.rect.Contains(point))aimPoint=new Vector2((point.x-frame.rect.xMin)/frame.rect.width,(point.y-frame.rect.yMin)/frame.rect.height);
            aim.anchorMin=aimPoint-new Vector2(.065f,.035f);aim.anchorMax=aimPoint+new Vector2(.065f,.035f);timer.text="Aim · D to fire";if(Input.GetKeyDown(KeyCode.D))CannonShot();return;
        }
        float slice=VolleyDuration/3;int window=Mathf.Min(2,(int)(elapsed/slice));
        float pos=activity=="volley"?(elapsed-window*slice)/slice:elapsed/deadline;
        if(crowd!=null)crowd.Advance(activity=="volley"?pos:.2f+pos*.2f,activity=="volley");
        if(marker!=null){marker.anchorMin=new Vector2(Mathf.Clamp01(pos)*.985f,0);marker.anchorMax=new Vector2(Mathf.Clamp01(pos)*.985f+.015f,1);}
        timer.text=(activity=="volley"?"Volley "+(window+1)+"/3 · ":"")+Mathf.CeilToInt(Mathf.Max(0,deadline-elapsed)).ToString()+"s";
        if(activity=="cover"){
            cue.text=pos<.45f?"FUSE LIT · WAIT":pos<=.8f?"GUN CREW WITHDRAWS · COVER NOW":"GUN FLASH · TAKE COVER";
            if(Input.GetKeyDown(KeyCode.Space)){Battle.Shelter(pos);Volley();return;}
        }
        if(activity=="volley"){
            if(drawn)drawAge+=Time.unscaledDeltaTime;
            // Settle an expired volley before accepting controls for the new rank.
            if(window>Battle.Shots){while(Battle.Shots<window)Battle.Volley(-.25f);Arrows();loaded=drawn=false;RefreshLedger();}
            Vector2 local;var rect=arena.GetComponent<RectTransform>();
            if(RectTransformUtility.ScreenPointToLocalPointInRectangle(rect,Input.mousePosition,null,out local)&&rect.rect.Contains(local))aimPoint=new Vector2((local.x-rect.rect.xMin)/rect.rect.width,(local.y-rect.rect.yMin)/rect.rect.height);
            aim.anchorMin=aimPoint-new Vector2(.09f,.045f);aim.anchorMax=aimPoint+new Vector2(.09f,.045f);
            if(Input.GetKeyDown(KeyCode.A))LoadBow();if(Input.GetKeyDown(KeyCode.W))DrawBow();if(Input.GetKeyDown(KeyCode.D))Fire();
            if(firedWindow!=window&&elapsed>=feedbackUntil){
                if(!loaded)cue.text="VOLLEY "+(window+1)+"/3 · A: LOAD";
                else if(!drawn)cue.text="W: DRAW · enemy approaching";
                else cue.text=pos<.3f?"DRAWN · WAIT":pos<=.7f?"EFFECTIVE RANGE · D: LOOSE":"TOO CLOSE · D: RELEASE";
            }
            loadButton.interactable=firedWindow!=window;drawButton.interactable=loaded&&!drawn;fireButton.interactable=drawn&&drawAge>=.16f&&firedWindow!=window;
        }
        if(elapsed>=deadline){waiting=false;var call=timeout;timeout=null;call?.Invoke();}
    }
    void OnDestroy(){if(panel!=null)Destroy(panel);if(Current==this)Current=null;}
}
public class AssaultArrow : MonoBehaviour {
    float age;RectTransform rect;Vector2 start,end;
    public void Initialise(Vector2 from,Vector2 to){rect=GetComponent<RectTransform>();start=from;end=to;rect.anchoredPosition=start;}
    void Update(){if(!PhasedAssaultUI.CanAnimate||rect==null)return;age+=Time.unscaledDeltaTime;float t=Mathf.Clamp01(age/.65f);Vector2 point=Vector2.Lerp(start,end,t)+new Vector2(0,Mathf.Sin(t*Mathf.PI)*45);Vector2 d=point-rect.anchoredPosition;rect.anchoredPosition=point;rect.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg);if(t>=1)Destroy(gameObject);}
}

public class AssaultImpact : MonoBehaviour {
    static Texture2D glow;float age;Vector2 velocity;RawImage image;RectTransform rect;Color colour;
    public static Texture2D Glow {get {if(glow!=null)return glow;glow=new Texture2D(32,32,TextureFormat.RGBA32,false);for(int y=0;y<32;y++)for(int x=0;x<32;x++){float alpha=Mathf.Clamp01(1-Vector2.Distance(new Vector2(x,y),new Vector2(15.5f,15.5f))/16);glow.SetPixel(x,y,new Color(1,1,1,alpha*alpha));}glow.Apply();return glow;}}
    void Awake(){image=GetComponent<RawImage>();rect=GetComponent<RectTransform>();colour=image.color;velocity=new Vector2(PresentationRandom.Range(-25,25),PresentationRandom.Range(15,55));}
    void Update(){if(!PhasedAssaultUI.CanAnimate)return;age+=Time.unscaledDeltaTime;rect.anchoredPosition+=velocity*Time.unscaledDeltaTime;rect.localScale=Vector3.one*(1+age*2);image.color=new Color(colour.r,colour.g,colour.b,Mathf.Max(0,colour.a*(1-age)));if(age>=1)Destroy(gameObject);}
}
