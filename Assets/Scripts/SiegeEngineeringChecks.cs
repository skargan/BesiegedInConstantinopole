#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.IO;
using System.Linq;
using UnityEngine.UI;
using TMPro;
using UnityEngine;

internal static class SiegeEngineeringChecks
{
    static int checks;
    static void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);checks++;}
    public static void RosterView(string root){
        try{
            var manager=UnityEngine.Object.FindObjectOfType<ManagerUI>(true);
            manager.gameObject.SetActive(true);var council=CouncilUI.For(manager);
            foreach(int agents in new[]{0,1}){
                VariableSingleton.SetInt("iSpies",agents);council.EnemyTroops(council.Spies);Canvas.ForceUpdateCanvases();
                foreach(var f in OttomanFormations.All.Where(f=>f.Group>=0)){
                    var row=GameObject.Find(f.Name);
                    Check(row!=null && row.GetComponent<CampaignChoiceTooltip>().Hint==f.Tip,"tooltip "+f.Name);
                    Check(row.GetComponentsInChildren<TMP_Text>().Any(t=>t.text==(agents==0?"Unknown":DailyLifeEvents.I(f.Key).ToString("N0"))),"count "+f.Name);
                }
                EventPresentationCapture.CaptureCanvas(Path.Combine(root,"roster-"+agents+".png"));
            }
            File.WriteAllText(Path.Combine(root,"view-checks.txt"),checks+" checks passed.");Application.Quit(0);
        }catch(Exception e){File.WriteAllText(Path.Combine(root,"view-checks.txt"),e.ToString());Application.Quit(1);}
    }
    public static void View(string root)
    {
        try{
            var v=VariableSingleton.Instance;var state=v.CaptureState();state.turn=PreparationCampaign.SiegeTurn+1;v.RestoreValidated(state);
            VariableSingleton.ChangePercentFloat("fMoat",-.5f);VariableSingleton.SetInt("iFocus",0);
            var manager=UnityEngine.Object.FindObjectOfType<ManagerUI>(true);
            manager.gameObject.SetActive(true);manager.BringUpSiegeUI();
            var actions=UnityEngine.Object.FindObjectOfType<DefenseActions>(true);actions.GetSelection("fMoat");
            Canvas.ForceUpdateCanvases();
            EventPresentationCapture.CaptureCanvas(Path.Combine(root,"moat-detail.png"));
            var council=CouncilUI.For(manager);council.WallSpecialActions();
            Button Button(string caption)=>GameObject.Find("Council screen").GetComponentsInChildren<Button>().First(b=>b.GetComponentsInChildren<TMP_Text>().Any(t=>t.text==caption));
            var clean=v.CaptureState();
            VariableSingleton.SetInt("iGrandCannon",2);
            VariableSingleton.ChangeBool("bCharArtillerist5",true);
            VariableSingleton.SetInt("iCommander",5);
            VariableSingleton.SetInt("iAmmunition",700);
            VariableSingleton.ChangePercentFloat("fSiegeRamp",1);
            council.WallSpecialActions();
            Button("Choose target").onClick.Invoke();
            Canvas.ForceUpdateCanvases();
            EventPresentationCapture.CaptureCanvas(Path.Combine(root,"grand.png"));
            var fixture=v.CaptureState();
            int hits=0,misses=0,accidents=0;
            for(int roll=0;roll<100;roll++){
                v.RestoreValidated(fixture);
                Check(TechnologySystem.FireGrandCannon(TechnologySystem.GrandTarget.Ramp,out _,()=>roll),"valid order");
                Check(CouncilActions.Int("iAmmunition")==693,"Orban cost");
                float ramp=VariableSingleton.GetFloatVariable("fSiegeRamp");
                if(CouncilActions.Int("iGrandCannon")==0){
                    Check(CourtRoster.Status(5)=="Dead" && CouncilActions.Int("iCommander")==-1 && ramp==1,"accident state");
                    accidents++;
                }else if(ramp==1)misses++;
                else {Check(Mathf.Approximately(ramp,.75f),"partial damage");hits++;}
            }
            Check(hits==85 && misses==14 && accidents==1,"outcome distribution");
            v.RestoreValidated(clean);
            council.WallSpecialActions();
            int gold=CouncilActions.Int("iMoney");float starting=MoatRecovery.Effectiveness;
            Button("Plan work").onClick.Invoke();
            Button("Citizen workers").onClick.Invoke();Button("Nighttime").onClick.Invoke();Button("Major").onClick.Invoke();
            EventPresentationCapture.CaptureCanvas(Path.Combine(root,"work-party.png"));
            Button("Cancel").onClick.Invoke();Check(CouncilActions.Int("iMoney")==gold && MoatRecovery.Effectiveness==starting,"cancellation keeps stores and ditch");
            Button("Plan sortie").onClick.Invoke();
            Check(!Button("Cover moat recovery").interactable && MoatRecovery.SortieBlock(49)!=null,"fewer than fifty riders cannot cover");
            Button("+").onClick.Invoke();
            Check(Button("Cover moat recovery").interactable,"fifty riders can cover");
            Button("Cover moat recovery").onClick.Invoke();
            var confirm=Button("Send riders and work party");Check(confirm.interactable,"combined order available");
            EventPresentationCapture.CaptureCanvas(Path.Combine(root,"riders.png"));
            float vitality=VariableSingleton.GetFloatVariable("fHealth");
            confirm.onClick.Invoke();confirm.onClick.Invoke();
            Check(Mathf.Abs(vitality-VariableSingleton.GetFloatVariable("fHealth")-.11f)<.0001f,"one ordinary cost and one intensive cost through UI");
            Check(MoatRecovery.Effectiveness>starting,"combined work through UI");
            File.WriteAllText(Path.Combine(root,"view-checks.txt"),"85 hits, 14 misses, one explosion. Wall detail, all three choices, cancellation, protected confirmation and duplicate click passed.");
            Application.Quit(0);
        }catch(Exception e){File.WriteAllText(Path.Combine(root,"view-checks.txt"),e.ToString());Application.Quit(1);}
    }
    static void CheckFormations(VariableSingleton v){
        var start=v.CaptureState();
        Check(OttomanFormations.Total==59000 && OttomanFormations.GroupCount(3)==500,"opening muster and support");
        var retired=v.CaptureState();
        retired.ints.Add(new VariableSingleton.IntValue{key="iOttUnitVoynuk",value=1700});
        v.RestoreValidated(retired);
        var migrated=v.CaptureState();
        Check(OttomanFormations.Total==60700 && !migrated.ints.Any(x=>x.key=="iOttUnitVoynuk"),"retired formation survivors preserved");
        v.RestoreValidated(migrated);
        Check(OttomanFormations.Total==60700,"retired formation transferred once");
        v.RestoreValidated(start);
        OttomanFormations.DeliverMuster(0,12567);
        var enRoute=v.CaptureState();
        v.RestoreValidated(enRoute);
        OttomanFormations.DeliverMuster(12567,17433);
        Check(OttomanFormations.Total==89000 && OttomanFormations.All.Select((f,i)=>OttomanFormations.Count(i)==f.Start).All(x=>x),"complete provincial muster across save and split arrivals");
        v.RestoreValidated(start);
        foreach(int agents in new[]{0,1}){
            VariableSingleton.SetInt("iSpies",agents);
            Check((EspionageSystem.IntelligenceValue(0)=="Unknown")==(agents==0),"roster intelligence gate");
        }
        Check(SharedProvisions.OttomanDemand==59,"only arrived camp mouths counted");
        foreach(int engineers in new[]{0,250,500,750}){
            VariableSingleton.SetInt("iOttUnitEngineer",engineers);
            Check(Mathf.Approximately(OttomanFormations.Productivity,(.5f+engineers/1000f)*(1+OttomanFormations.Labour)),"engineer productivity");
            Check(OttomanDirector.Legal(OttomanDirector.Operation.Ram)==(engineers>=100),"ram threshold");
        }
        v.RestoreValidated(start);
        VariableSingleton.SetInt("iOttUnitAzab",0);
        Check(!OttomanDirector.Legal(OttomanDirector.Operation.Mine),"underground work requires available levy labour");
        v.RestoreValidated(start);
        Check(OttomanFormations.Count(9)==1500 && OttomanFormations.GroupCount(2)==18800,"separate Serbian contingent");
        var combined=OttomanFormations.All.ToDictionary(f=>f.Key,f=>0);
        combined["iOttUnitTimariot"]=1889;combined["iSerbianService"]=1500;
        OttomanFormations.Initialize(combined,true);OttomanFormations.Initialize(combined,true);
        Check(combined["iOttUnitSerb"]==1500 && combined["iOttUnitTimariot"]==389,"interim migration conserves riders exactly once");
        OttomanFormations.Recall(500);
        Check(OttomanFormations.Count(9)==1000 && OttomanFormations.Count(7)==18800 && OttomanFormations.Total==58500,"recall never removes Sipahis");
        v.RestoreValidated(start);
        var legacy=v.CaptureState();legacy.ints.RemoveAll(x=>x.key.StartsWith("iOttUnit"));
        foreach(var entry in legacy.ints)if(entry.key=="iJanissaries")entry.value=17;
        v.RestoreValidated(legacy);
        Check(OttomanFormations.Total==58500-3000+17 && DailyLifeEvents.I("iJanissaries")==17,"legacy aggregate migration conserves survivors");
        v.RestoreValidated(start);
        OttomanFormations.Reinforce(1000);
        Check(OttomanFormations.Total==60000 && DailyLifeEvents.I("iOttUnitSerb")==1500 && OttomanFormations.Count(3)>1800,"legacy convoy replenishes formations");
        v.RestoreValidated(start);
        foreach(SiegeEngineering.Doctrine doctrine in Enum.GetValues(typeof(SiegeEngineering.Doctrine))){
            var b=new PhasedAssault(4530){InitialInfantry=5000,Infantry=5000,InitialArchers=2000,Archers=2000,ArcherBudget=900,Wall=.5f};
            b.DeployRoster(30000,doctrine);
            float pressure=0;for(int i=0;i<b.FormationCount;i++)pressure+=b.RoleStrength(i)*OttomanFormations.All[i].Pressure;
            Check(Mathf.Approximately(b.InitialPressure,pressure/80) && b.Attackers<=30000,"weighted pressure and capacity "+doctrine);
            Check(b.RoleStrength(10)+b.RoleStrength(11)==0,"auxiliaries excluded");
            var auto=new PhasedAssault(4530){InitialInfantry=5000,Infantry=5000,InitialArchers=2000,Archers=2000,ArcherBudget=900,Wall=.5f};
            auto.DeployRoster(30000,doctrine);auto.Approach(0,0);
            for(int volley=0;volley<3;volley++)b.Volley(0);
            b.Approach(0,0);
            Check(b.MissileDefenderLoss==auto.MissileDefenderLoss && b.Dead==auto.Dead && b.Shots==3,"reciprocal volley parity");
            Check((b.MissileDefenderLoss>0)==(b.RoleStrength(4)+b.RoleStrength(5)>0),"only ranged Janissaries fire");
            for(int round=0;round<3;round++)b.Clash();b.Resolve(false);
            Check(b.Finished && Enumerable.Range(0,b.FormationCount).Sum(b.RoleLoss)==b.Dead,"formation reconciliation");
            Debug.Log($"ROSTER {doctrine}: {b.Attackers} men, {b.InitialPressure} initial pressure, {b.FinalPressure} final pressure, {b.MissileDefenderLoss} ranged casualties");
        }
    }
    public static void Run(string root)
    {
        try {
            var v=VariableSingleton.Instance;
            var old=v.CaptureState();
            CheckFormations(v);
            Check(Mathf.Approximately(MoatRecovery.Multiplier(.75f),1.225f),"partial moat multiplier");
            VariableSingleton.ChangePercentFloat("fMoat",-.5f);
            VariableSingleton.SetInt("iFocus",1);
            Check(MoatRecovery.Block(false,true,0,0)!=null,"night access");
            VariableSingleton.SetInt("iFocus",0);
            Check(MoatRecovery.Block(false,true,0,0)==null,"focus night access");
            VariableSingleton.ChangePercentFloat("fSiegeRamp",.1f);
            Check(MoatRecovery.Block(false,false,0,0)!=null,"ramp blocks excavation");
            VariableSingleton.ChangePercentFloat("fSiegeRamp",-1);
            int gold=CouncilActions.Int("iMoney"); long population=PopulationAccounting.People;
            Check(MoatRecovery.Resolve(true,true,0,0,out _),"preparation excavation");
            Check(PopulationAccounting.People==population && CouncilActions.Int("iMoney")==gold-500,"peacetime cost and no casualties");
            v.RestoreValidated(old);
            var siege=v.CaptureState();siege.turn=20;v.RestoreValidated(siege);
            SiegeEngineering.Tick();
            var rules=SiegeEngineering.Rules;
            int first=SiegeEngineering.Ladders;
            SiegeEngineering.Tick();Check(SiegeEngineering.Ladders==first,"production idempotence");
            int day=VariableSingleton.CompletedSiegeDays;
            VariableSingleton.SetInt("iEngineeringDay",day-1);
            SiegeEngineering.Tick();Check(SiegeEngineering.Ladders==first+10,"ordinary production");
            OttomanSiegeOperations.Execute(AI.Instance,OttomanDirector.Operation.PrepareLadders);
            int combined=SiegeEngineering.Ladders-first;Check(combined>=30 && combined<=50,"dedicated production includes passive");
            VariableSingleton.SetInt("iSiegeLadders",999);
            VariableSingleton.ChangeBool("bSiegeTower",true);
            VariableSingleton.ChangePercentFloat("fSiegeRamp",1);
            Check(SiegeEngineering.Capacity==33000,"maximum deployable force");
            Check(!OttomanDirector.Legal(OttomanDirector.Operation.Ramp),"ramp before moat filled");
            for(int i=0;i<10;i++){
                VariableSingleton.SetInt("iSpies",i);
                Check(EspionageSystem.IntelligenceValue(i)=="Unknown" && EspionageSystem.Locked(i).Contains("Requires"),"intelligence locked "+i);
                VariableSingleton.SetInt("iSpies",i+1);
                Check(EspionageSystem.IntelligenceValue(i)!="Unknown","intelligence revealed "+i);
            }
            VariableSingleton.ChangePercentFloat("fSiegeRamp",-1);
            VariableSingleton.ChangePercentFloat("fMoat",-1);
            Check(OttomanDirector.Legal(OttomanDirector.Operation.Ramp),"cleared ditch allows ramp");
            Check(SiegeEngineering.RequiredLadders(500)==0 && SiegeEngineering.RequiredLadders(1100)==1,"use only needed equipment");
            VariableSingleton.ChangePercentFloat("fHealth",-1);
            VariableSingleton.ChangePercentFloat("fHealth",.11f);
            Check(MoatRecovery.Block(false,false,0,50)!=null,"vitality protects against lethal total cost");
            VariableSingleton.SetInt("iOttEstimateLand",4000);
            VariableSingleton.SetInt("iOttEstimateWall",80);
            SharedProvisions.Set(SharedProvisions.Camp,100*SharedProvisions.OttomanDemand);
            VariableSingleton.SetInt("iOttStrategy",0);
            VariableSingleton.SetInt("iOttPersonality",2);
            Check(SiegeEngineering.Intent==SiegeEngineering.Doctrine.Probe,"cautious probing force");
            int probe=SiegeEngineering.DesiredSize(SiegeEngineering.Intent);
            VariableSingleton.SetInt("iOttPersonality",1);
            Check(SiegeEngineering.Intent==SiegeEngineering.Doctrine.BroadFront && SiegeEngineering.DesiredSize(SiegeEngineering.Intent)>probe,"aggressive broad front");
            VariableSingleton.SetInt("iOttStrategy",1);
            Check(SiegeEngineering.Intent==SiegeEngineering.Doctrine.Attrition,"methodical column");
            VariableSingleton.SetInt("iOttEstimateWall",40);
            Check(SiegeEngineering.Intent==SiegeEngineering.Doctrine.Breakthrough,"attack damaged fortifications");
            SharedProvisions.Set(SharedProvisions.Camp,0);
            Check(SiegeEngineering.Intent==SiegeEngineering.Doctrine.General && SiegeEngineering.DesiredSize(SiegeEngineering.Intent)>20000,"general assault in supply crisis");
            VariableSingleton.ChangePercentFloat("fHealth",1);
            VariableSingleton.ChangePercentFloat("fMoat",-.5f);
            VariableSingleton.SetInt("iCavalry",200);
            VariableSingleton.SetInt("iBazouks",0);
            VariableSingleton.SetInt("iCommander",6);
            VariableSingleton.ChangeBool(CourtRoster.Keys[6],true);
            VariableSingleton.SetInt("iFocus",1);
            Check(MoatRecovery.NightAvailable,"Grant permits night work");
            int sentTurn=VariableSingleton.Turn,foot=CouncilActions.Int("iInfantry");
            float oldMoat=MoatRecovery.Effectiveness;
            Check(MoatRecovery.Resolve(false,true,0,50,out _),"covered engineering resolves");
            Check(VariableSingleton.Turn==sentTurn && Mathf.Abs(VariableSingleton.GetFloatVariable("fHealth")-.9f)<.0001f,"cover uses no additional turn");
            Check(MoatRecovery.Effectiveness>oldMoat && foot-CouncilActions.Int("iInfantry")<=125,"guaranteed restoration and bounded losses");
            Check(!MoatRecovery.Resolve(false,true,0,50,out _) && Mathf.Abs(VariableSingleton.GetFloatVariable("fHealth")-.9f)<.0001f,"repeat sortie cannot charge twice");
            var saved=v.CaptureState();
            v.RestoreValidated(old);Check(!SiegeEngineering.Active && SiegeEngineering.Ladders==0,"legacy load clears equipment");
            v.RestoreValidated(saved);Check(SiegeEngineering.Active && SiegeEngineering.Ladders==999,"equipment save round trip");
            int recovered=0, items=0;
            foreach(SiegeEngineering.Doctrine doctrine in Enum.GetValues(typeof(SiegeEngineering.Doctrine))){
                for(int seed=1;seed<=100;seed++){
                    var b=new PhasedAssault(seed){Tower=true,TowerIssued=true,Ram=true,Health=100,Breach=-1000};
                    b.Deploy(30000,50000,50000,50000,doctrine);b.LaddersUsed=300;b.ScreensIssued=b.ScreensLeft=50;
                    b.ArrowScreens=true;b.Cannons=3;b.Ammo=3;b.InitialArchers=b.Archers=1000;b.ArcherBudget=3000;
                    b.FireAtScreens();Check(b.ScreensLeft==41 && b.GunResolved,"bounded screen destruction");
                    b.FireAtScreens();Check(b.ScreensLeft==41,"gun allocation once");
                    b.Volley(0);b.Approach(0,0);b.AssignReserve(50);
                    for(int i=0;i<3;i++)b.Clash();
                    int before=b.EnemyLeft;b.Resolve(false);
                    Check(b.Held && b.Ram && b.RecoveryAttempt && b.RecoveryDead==Mathf.RoundToInt(before*.05f),"recovery once and ram preserved");
                    Check(b.RoleLoss(0)+b.RoleLoss(1)+b.RoleLoss(2)==b.Dead && b.EnemyLeft+b.Dead==30000,"formation conservation");
                    Check(b.InitialPressure>=b.ArrivalPressure && b.ArrivalPressure>=b.FinalPressure,"pressure monotonicity");
                    Check(b.TryCommit() && !b.TryCommit(),"single settlement");
                    recovered+=b.LaddersRecovered+b.ScreensRecovered+(b.TowerRecovered?1:0);items+=342;
                }
            }
            Check((double)recovered/items>.095 && (double)recovered/items<.105,"equipment recovery distribution");
            File.WriteAllText(Path.Combine(root,"engineering-checks.txt"),$"{checks} assertions passed; {recovered} of {items} recovery rolls succeeded.");
            Application.Quit(0);
        }catch(Exception e){File.WriteAllText(Path.Combine(root,"engineering-checks.txt"),e.ToString());Application.Quit(1);}
    }
}
#endif
