using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AI: MonoBehaviour
{
    private static AI _instance;
    public static AI Instance => _instance;

    [SerializeField] AssaultUI assaultUI;

    OttomanDecision ottomanTactic;

    [SerializeField] GameObject TacticPrepare;
    [SerializeField] GameObject TacticBombardWall;
    [SerializeField] GameObject TacticTestWall;
    [SerializeField] GameObject TacticAttackWall;
    [SerializeField] GameObject TacticSendAssault;
    [SerializeField] GameObject TacticAdvance;

    [SerializeField] AssaultSystem assaultSystem;

    [SerializeField] int WallOverrunThreshold;

    [SerializeField] int christianBalkanSubjectAV;
    [SerializeField] int bashiBazoukAV;
    [SerializeField] int janissaryAV;

    [SerializeField] int averageBalkanSubjectForce;
    [SerializeField] int averageBashiBazoukForce;
    [SerializeField] int averageJanissaryForce;
    //fields for assault numbers

    [SerializeField] EnemyLossDisplay enemyLossDisplay;
    
    public int TroopAssaultRating(int type) => type==3?christianBalkanSubjectAV:type==0?christianBalkanSubjectAV:type==1?bashiBazoukAV:janissaryAV;
    public int TroopWaveSize(int type) => type==3?500:type==0?averageBalkanSubjectForce:type==1?averageBashiBazoukForce:averageJanissaryForce;
    public float TroopLethality(int type) => type==3?.15f:assaultSystem.EnemyLethality(type==2);
    public string LastReport { get; private set; } = "";
    public int GuardsRequired => assaultTest;
    public bool CanDeployGuards => assaultTest > 0 && VariableSingleton.GetIntVariable("iVarangians") >= assaultTest;
    public bool WasAssault { get; private set; }
    public bool AwaitingBreachDecision { get; private set; }

    public PhasedAssault PendingPhased { get; private set; }
    public bool HasPendingPhased=>PendingPhased!=null&&!PendingPhased.Committed;
    public bool TryMethodicalColumn(int type){
        if(!PhasedAssaultUI.Enabled || !OttomanDirector.MixedColumnAvailable)return false;
        BeginPhased(type,true);return true;
    }
    void BeginPhased(int type,bool plannedColumn=false) {
        WasAssault=true;AwaitingBreachDecision=false;assaultType=(AssaultType)type;
        var b=CreateAssault(type,plannedColumn,Random.Range(1,int.MaxValue),false);
        if(b==null){WasAssault=false;PendingPhased=null;LastReport="No troops remain to mount this assault.";return;}
        b.Landing=CoastalLanding.TryPlan(b);
        PendingPhased=b;LastReport=(type==3?"Sipahi cavalry":type==2?"Janissaries":type==1?"Gönüllü irregulars":"Azab infantry")+" assemble for an assault: "+b.Attackers.ToString("N0")+" committed attackers. Prepare to command the defence.";
        if(b.Mixed)LastReport=DailyLifeEvents.I("iSpies")>0?"An Ottoman column approaches. "+b.FormationReport:"The watch reports an Ottoman column approaching the walls.";
        assaultUI.SetAssaultResultButton(true);
    }
    public static int PracticeFormation(){
        if(OttomanDirector.Active){
            if(OttomanDirector.Plan==OttomanDirector.Operation.JanissaryAssault && OttomanFormations.Janissaries>0)return 2;
            if(OttomanDirector.Plan==OttomanDirector.Operation.BalkanAssault && OttomanFormations.LineInfantry>0)return 0;
        }
        if(CouncilActions.Int("iOttUnitVolunteer")>0)return 1;
        if(OttomanFormations.LineInfantry>0)return 0;
        return OttomanFormations.Janissaries>0?2:-1;
    }
    public PhasedAssault CurrentPractice()=>CurrentPractice(new System.Random().Next());
    public PhasedAssault CurrentPractice(int seed){
        int type=PracticeFormation();
        return type<0?null:CreateAssault(type,OttomanDirector.MixedColumnAvailable,seed,true);
    }
    PhasedAssault CreateAssault(int type,bool plannedColumn,int seed,bool practice){
        string key=type==0?"iOttUnitAzab":type==1?"iOttUnitVolunteer":"iOttUnitTimariot";
        var b=new PhasedAssault(seed){Practice=practice,CurrentCampaignPractice=practice,EnemyEffectiveness=OttomanDirector.AssaultEffectiveness};
        b.Type=type;b.Attackers=b.EnemyLeft=Mathf.Min(TroopWaveSize(type),type==2?OttomanFormations.Janissaries:VariableSingleton.GetIntVariable(key));
        if(SiegeEngineering.Active && type!=3){
            var intent=SiegeEngineering.Intent;
            b.DeployRoster(SiegeEngineering.DesiredSize(intent),intent);
            b.LaddersUsed=SiegeEngineering.RequiredLadders(b.Attackers);
            b.SpareLadderCapacity=Mathf.Min(SiegeEngineering.Cap,SiegeEngineering.Ladders-b.LaddersUsed)*SiegeEngineering.Rules.menPerLadder;
            b.ScreensIssued=b.ScreensLeft=Mathf.Min(SiegeEngineering.Screens,Mathf.Min(SiegeEngineering.Rules.maxScreens,Mathf.CeilToInt(b.Attackers/100f)));
        }
        else if(plannedColumn && b.FormColumn(TroopWaveSize(type),CouncilActions.Int("iOttUnitVolunteer"),CouncilActions.Int("iOttUnitAzab"),OttomanFormations.Janissaries,TroopLethality(2)))b.Type=0;
        if(b.Attackers==0)return null;
        if(practice)b.PersonalBudget=EmperorCombat.PersonalContribution;
        else EmperorCombat.PrepareAssault(b);
        b.ArrowScreens=b.Engineering?b.ScreensIssued>0:DailyLifeEvents.I("iOttArrowScreens")>0;
        b.InitialHealth=b.Health=Mathf.RoundToInt(VariableSingleton.GetFloatVariable("fHealth")*100);
        PopulateDisposition(b);
        b.Tower=VariableSingleton.GetBoolVariable("bSiegeTower");b.Ram=VariableSingleton.GetBoolVariable("bBatteringRam");
        b.MoraleGain=Mathf.RoundToInt(100*Mathf.Min(1,VariableSingleton.GetFloatVariable("fTroopRep")+.01f))-Mathf.RoundToInt(100*VariableSingleton.GetFloatVariable("fTroopRep"));
        if(b.Engineering && b.Attackers<=SiegeEngineering.RampPlaces)b.Tower=false;
        b.TowerIssued=b.Tower;
        b.EnginePressure=b.Engineering && b.Tower?0:assaultSystem.ApproachingEnginePressure(b.Tower);
        string wall=VariableSingleton.Instance.EnduringWall.GetCodeName();
        b.NextLine=WallRepairRules.InnerWallsSalvaged || wall=="InnerWall"?"The last defensive line has fallen.":
            "Next line: "+(wall=="OuterWall"?"Constantinian Wall.":"Severan Wall.");
        int commander=CouncilActions.Int("iCommander");
        if(commander>=0 && CourtRoster.CanCommand(commander)){
            b.CommanderId=commander;b.Commander=CourtRoster.CommanderName(commander);
        }
        return b;
    }
    // Recalculate allocation without creating another encounter or rerolling its random stream.
    void PopulateDisposition(PhasedAssault b) {
        b.InitialInfantry=b.Infantry=DefencePosture.LandInfantry;b.InitialArchers=b.Archers=DefencePosture.LandArchers;
        b.InitialCavalry=b.Cavalry=DefencePosture.Dismounted?CouncilActions.Int("iCavalry"):0;b.InitialGuards=b.Guards=CouncilActions.Int("iVarangians");

        b.Wall=VariableSingleton.Instance.EnduringWall.GetHealth();b.Breach=assaultSystem.TestAssault(b.Engineering?0:TroopAssaultRating(b.Type))-WallOverrunThreshold;
        if(b.Engineering)b.DefenceDetails=assaultSystem.DefenceDetails(WallOverrunThreshold);
        b.MoatEffectiveness=MoatRecovery.Effectiveness;
        float rangedMultiplier=MoatRecovery.Multiplier(b.MoatEffectiveness);
        b.ArcherBudget=rangedMultiplier*b.Archers*TroopTraining.Lethality(1)*(1+(Horn.Support>0?CourtRoster.Bonus(1,.05f,.15f):0));
        b.Cannons=DefencePosture.LandGuns;float supply=TechnologySystem.AssaultSupply(b.Cannons,out b.Ammo);
        b.GunBudget=rangedMultiplier*b.Cannons*assaultSystem.CannonLethality*supply+FleetMissionRules.Defence;
        b.FootBudget=.45f*b.Infantry*(TechnologySystem.Quality("Infantry")+(TechnologySystem.Has("Grenades")?.25f:0))*(1+CourtRoster.Bonus(0,.05f,.15f))*(1+CourtRoster.Bonus(3,.05f,.15f));
        b.CavalryBudget=b.Cavalry*TroopTraining.WallCavalry;b.GuardPower=assaultSystem.GuardLethality;b.EnemyLethality=TroopLethality(b.Type);
        if(!b.Engineering && b.Infantry+b.Archers+b.Cavalry==0)b.Breach=Mathf.Max(b.Breach,b.Attackers/20+1);
    }
    public void RefreshDisposition(PhasedAssault b){
        if(b==null||b.Practice||b.Stage!=PhasedAssault.Phase.Approach||b.Shots>0||b.GunResolved||b.CoverResolved)return;
        PopulateDisposition(b);
    }
    public void CommitPhased(PhasedAssault b) {
        if(b==null||(!b.Practice&&b!=PendingPhased)||!b.TryCommit())return;if(b.Practice)return;var r=b.Outcome;
        if(b.Command==PhasedAssault.Authority.Emperor){
            VariableSingleton.ChangePercentFloat("fTroopRep",.01f);
            if(b.CommanderId>=100 && b.CommanderId<200)
                VariableSingleton.SetInt("iAdventurerLoyalty",Mathf.Max(0,CharacterPreparations.Loyalty-1));
            else if(b.CommanderId>=0)PreparationCampaign.Loyalty(b.CommanderId,-1);
        }
        var sea=b.Landing;
        sea?.Settle();
        string medical=MedicalRecovery.ApplyCombatLosses(r.Held,-r.InfantryDelta+(sea?.FootLost??0),-r.ArcherDelta+(sea?.BowsLost??0),-r.CavalryDelta+(b.InitialCavalry==0?(sea?.MountedLost??0):0),-r.GuardDelta);
        medical+=DiplomaticBattleEvents.HeldLandDefence(b.Attackers,r.Held,r.Health>0);
        VariableSingleton.ChangeInt("iAmmunition",-r.AmmoSpent);VariableSingleton.ChangeInt("iMaterials",-r.MaterialsSpent);VariableSingleton.ChangePercentFloat("fHealth",(r.HealthDelta)/100f);
        VariableSingleton.SetInt("iEmperorAtWall",0);
        OttomanDirector.RecordAssaultMorale(b.Attackers,r.EnemyDead,!r.Held);
        OttomanDirector.AfterAssault(b.Attackers,r.EnemyDead,!r.Held);
        if(b.Engineering)SiegeEngineering.Settle(b);
        else VariableSingleton.SetInt("iOttArrowScreens",r.ArrowScreens?1:0);
        if(b.Expanded){
            for(int i=0;i<b.FormationCount;i++){
                OttomanFormations.CombatLoss(i,b.RoleLoss(i));
            }
            enemyLossDisplay.SetMixedLosses(b.LossReport);
        }else if(b.Mixed){
            RecordEnemyLosses(b.RoleLoss(0),1);RecordEnemyLosses(b.RoleLoss(1),0);RecordEnemyLosses(b.RoleLoss(2),2);
            enemyLossDisplay.SetMixedLosses(b.LossReport);
        }else RecordEnemyLosses(r.EnemyDead,b.Type);
        if(!b.Engineering || b.TowerIssued)VariableSingleton.ChangeBool("bSiegeTower",r.Tower);VariableSingleton.ChangeBool("bBatteringRam",r.Ram);
        if(!r.Held&&r.Health>0){VariableSingleton.Instance.EnduringWall.Abandon();VariableSingleton.ChangeFloat("fSiegeRamp",-VariableSingleton.GetFloatVariable("fSiegeRamp"));}
        string dispatch=AssaultDispatch.PlainReport(b);
        SaveGames.Checkpoint("advance",null,"Assault aftermath",dispatch+"\n\n"+medical);
        LastReport=r.Summary+(medical.Length>0?"\n\n"+medical:"");AwaitingBreachDecision=false;assaultUI.SetAssaultResultButton(r.Held);
        assaultSystem.SetPhasedReport(dispatch+"\n\n"+medical,"Enemy dead: "+(r.EnemyDead+(sea?.Lost??0))+"\nEnemy survivors: "+r.EnemySurvivors+"\nInfantry lost: "+(-r.InfantryDelta+(sea?.FootLost??0))+"\nArchers lost: "+(-r.ArcherDelta+(sea?.BowsLost??0))+"\nCavalry lost: "+(-r.CavalryDelta+(b.InitialCavalry==0?(sea?.MountedLost??0):0))+"\nGuards lost: "+(-r.GuardDelta)+"\nAmmunition spent: "+(r.AmmoSpent+(sea?.Ammo??0))+"\n\n"+r.Summary+"\n\n"+medical);
    }

    public void TakeAIAction()
    {
        OttomanDirector.PrepareTurn();
        if(OttomanDirector.ExecutedThisTurn)return;
        PendingPhased=null;
        WasAssault = false;
        AwaitingBreachDecision = false;
        LastReport = "No major Ottoman operation was completed today.";
        assaultUI.SetAssaultResultButton(true);
        enemyLossDisplay.SetLossesInfo(0, 0);
        assaultSystem.ClearLossDisplay();
        if (!VariableSingleton.HasSiegeStarted()) { LastReport="The siege has not begun. No Ottoman attack takes place."; return; }
        if(!OttomanDirector.TryExecute(out var planned))return;
        string supplyReport=CouncilActions.ResolveEnemySupplies();
        if (VariableSingleton.GetIntVariable("iEnemyDelay")>0)
        {
            VariableSingleton.ChangeInt("iEnemyDelay",-1);
            LastReport="Ottoman siege operations are delayed this turn. "+VariableSingleton.GetIntVariable("iEnemyDelay")+" more days of delay remain. Food consumption and naval pressure continue."+(string.IsNullOrEmpty(supplyReport)?"":"\n"+supplyReport);
            return;
        }
        if (!string.IsNullOrEmpty(supplyReport)) { LastReport=supplyReport; return; }
        if(OttomanDirector.Morale==0){LastReport="The Ottoman camp is in rout. No assault comes.";return;}
        if(DailyLifeEvents.I("iLifeSurprise")==1)
        {
            VariableSingleton.SetInt("iLifeSurprise",0);
            if(VariableSingleton.GetIntVariable("iOttUnitVolunteer")>0){OttomanDirector.MarkAssault();AIBashiBazoukAssault();return;}
        }
        // Paid Candar postponement applies only after supply, existing delays and forced attacks.
        if(CandarDiplomacy.DelayOperation(planned,out var candarReport)){LastReport=candarReport;return;}
        string operationReport=OttomanSiegeOperations.Execute(this,planned);
        if(operationReport!=null)LastReport=operationReport;
    }

    /****************
     * SIEGE OPTIONS*/

    public void AIFillMoat()
    {
        Debug.Log("*Enemy is filling the moat!");
        if (PreparationCampaign.Active && DailyLifeEvents.I("iLifePrisonerTurn",-1)==VariableSingleton.Turn)
        {
            LastReport="The fighting at the moat has ended. No further work is attempted today.";
            return;
        }
        if (!MoatRecovery.OuterLine) return;
        VariableSingleton.ChangePercentFloat("fMoat", -OttomanFormations.Productivity*Random.Range(9,21)/100f);
        LastReport = OttomanFormations.Captives>0?"The Ottomans drive prisoners to the moat. The works advance.":"Ottoman labourers fill the moat, reducing its protection.";
    }

    public void AIBuildTower()
    {
        if(OttomanFormations.Count(10)<250){LastReport="Too few trained engineers are available.";return;}
        if(VariableSingleton.GetBoolVariable("bSiegeTower"))return;
        int work=SiegeEngineering.TowerWork+1;
        if(work<SiegeEngineering.TowerWorkDays){
            VariableSingleton.SetInt("iOttTowerWork",work);
            LastReport=$"Ottoman carpenters raise the frame of a siege tower. Construction is {SiegeEngineering.TowerPercent}% complete.";
            return;
        }
        VariableSingleton.SetInt("iOttTowerWork",0);
        VariableSingleton.ChangeBool("bSiegeTower",true);
        LastReport = "The Ottomans have built a siege tower.";
    }

    public void AIBuildRam()
    {
        if(OttomanFormations.Count(10)<100){LastReport="Too few trained engineers are available.";return;}
        Debug.Log("*Enemy is building a ram!");
        VariableSingleton.ChangeBool("bBatteringRam", true);
        LastReport = "The Ottomans have built a battering ram.";
    }

    public void AIBuildRamp()
    {
        Debug.Log("*Enemy is building a ramp!");
        if(MoatRecovery.Effectiveness>0)return;
        VariableSingleton.ChangePercentFloat("fSiegeRamp", OttomanFormations.Productivity*Random.Range(0.1f, 0.2f));
        LastReport = "The Ottoman siege ramp grows closer to the wall.";
    }

    public void AIMoarCannons()
    {
        Debug.Log("*Enemy is bringing more cannons!");
        ProvinceCampaign.Ensure();
        LastReport = "The siege command awaits its scheduled provincial artillery shipment.";
    }


    /******************
     * ASSAULT OPTIONS*/

    public void AIBombard()
    {
        // Mechanics document: each Ottoman cannon removes one percentage point.
        int cannons = VariableSingleton.GetIntVariable("iTurkCannons")+(DailyLifeEvents.I("iOttGrandCannon")>0?3:0);
        VariableSingleton.ChangeFloat("f" + VariableSingleton.Instance.EnduringWall.GetCodeName(), -cannons / 100f);
        LastReport = "Ottoman bombardment damages the current wall by " + cannons + "%.";
    }

    enum AssaultType 
    { 
        Balkan,
        Bazouk,
        Janissary,
        LightCavalry
    }
    //there could be a custom object to contain these for turns where it's necessary
    int assaultTest;            //equal to required varangian n
    AssaultType assaultType;
    int attackerNumbers;

    public void BreachingAssaultAftermath(bool deployVarangians) 
    {
        if (!AwaitingBreachDecision) return;
        if (deployVarangians && !CanDeployGuards) return;
        AwaitingBreachDecision = false;
        bool held = deployVarangians;
        int guards = held ? assaultTest : 0;
        int enemyLosses = assaultSystem.AssaultAftermath(assaultType == AssaultType.Janissary, attackerNumbers, held, guards);
        RecordEnemyLosses(enemyLosses);
        if (!held) VariableSingleton.Instance.EnduringWall.Abandon();
        LastReport = held ? "The Varangian Guard holds the breach at a terrible cost." : "Your defenders fall back from the breached wall.";
        assaultUI.AssaultAftermathUI();
    }

    void RecordEnemyLosses(int enemyLosses,int type=-1)
    {
        var resolvedType=type>=0?(AssaultType)type:assaultType;
        switch (resolvedType)
        {
            case AssaultType.Balkan:
                VariableSingleton.ChangeInt("iOttUnitAzab", -enemyLosses); break;

            case AssaultType.Bazouk:
                VariableSingleton.ChangeInt("iOttUnitVolunteer", -enemyLosses); break;

            case AssaultType.LightCavalry:
                VariableSingleton.ChangeInt("iOttUnitTimariot",-enemyLosses); break;
            case AssaultType.Janissary:
                OttomanFormations.LoseJanissaries(enemyLosses); break;
        }

        enemyLossDisplay.SetLossesInfo((int)resolvedType, enemyLosses);
    }

    public void AIBalkanSubjectAssault()
    {
        if(PhasedAssaultUI.Enabled){BeginPhased(0);return;}
        WasAssault = true;
        assaultType = AssaultType.Balkan;
        LastReport = "Azab infantry launch an assault.";
        Debug.Log("*Enemy launched Balkan Subject Assault");
        int balkanSubjectNumbers = VariableSingleton.GetIntVariable("iOttUnitAzab");
        assaultTest = assaultSystem.TestAssault(christianBalkanSubjectAV) - WallOverrunThreshold;
        if (assaultTest > 0) 
        {
            AwaitingBreachDecision = true;
            WasAssault = true;
        assaultType = AssaultType.Balkan;
            attackerNumbers = averageBalkanSubjectForce < balkanSubjectNumbers ? averageBalkanSubjectForce : balkanSubjectNumbers;
            assaultUI.SetAssaultResultButton(false);
        }
        else
        {
            int enemyLosses = assaultSystem.AssaultAftermath(false, averageBalkanSubjectForce < balkanSubjectNumbers ? averageBalkanSubjectForce : balkanSubjectNumbers);
            RecordEnemyLosses(enemyLosses);
            assaultUI.SetAssaultResultButton(true);
        }
    }

    public void AIBashiBazoukAssault()
    {
        if(PhasedAssaultUI.Enabled){BeginPhased(1);return;}
        WasAssault = true;
        assaultType = AssaultType.Bazouk;
        LastReport = "Ottoman Bazouk troops launch an assault.";
        Debug.Log("*Enemy launched Bashi Bazouk Assault");
        int bashiBazoukNumbers = VariableSingleton.GetIntVariable("iOttUnitVolunteer");
        assaultTest = assaultSystem.TestAssault(bashiBazoukAV) - WallOverrunThreshold;
        if (assaultTest > 0) 
        {
            AwaitingBreachDecision = true;
            WasAssault = true;
        assaultType = AssaultType.Bazouk;
            attackerNumbers = averageBashiBazoukForce < bashiBazoukNumbers ? averageBashiBazoukForce : bashiBazoukNumbers;
            assaultUI.SetAssaultResultButton(false);
        }
        else
        {
            int enemyLosses = assaultSystem.AssaultAftermath(false, averageBashiBazoukForce < bashiBazoukNumbers ? averageBashiBazoukForce : bashiBazoukNumbers);
            RecordEnemyLosses(enemyLosses);
            assaultUI.SetAssaultResultButton(true);
        }
    }

    public void AIJanissaryAssault()
    {
        if(PhasedAssaultUI.Enabled){BeginPhased(2);return;}
        WasAssault = true;
        assaultType = AssaultType.Janissary;
        LastReport = "Ottoman Janissary troops launch an assault.";
        Debug.Log("*Enemy launched Janissary Assault");
        int janissaryNumbers = OttomanFormations.Janissaries;
        assaultTest = assaultSystem.TestAssault(janissaryAV) - WallOverrunThreshold;
        if (assaultTest > 0)
        {
            AwaitingBreachDecision = true;
            WasAssault = true;
        assaultType = AssaultType.Janissary;
            attackerNumbers = averageJanissaryForce < janissaryNumbers ? averageJanissaryForce : janissaryNumbers;
            assaultUI.SetAssaultResultButton(false);
        }
        else
        {
            int enemyLosses = assaultSystem.AssaultAftermath(true, averageJanissaryForce < janissaryNumbers ? averageJanissaryForce : janissaryNumbers);
            RecordEnemyLosses(enemyLosses);
            assaultUI.SetAssaultResultButton(true);
        }
    }

    /*********
     * UNITY */

    private void Awake()
    {
        _instance = this;
    }
}
