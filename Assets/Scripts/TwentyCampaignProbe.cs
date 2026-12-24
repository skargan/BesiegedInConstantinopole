#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Yarn.Unity;

#if AF_QA_OVERLAY
namespace AgainstFateQA {
#endif
// Opt-in QA only. Real campaign/event code, automated choices; no normal launch path.
public partial class TwentyCampaignProbe:MonoBehaviour
{
    static readonly string[] Groups={"mixed","scarcity","training","naval","espionage","politics","diplomacy","defence","poor-timing","archives"};
    bool diagnostic;string root,issuePath,tracePath,runPath;int run=-1,group,seed,lastTurn=-1,still,turnActions,assaults,choices,events,saveChecks,ourLoss,enemyLoss;string lastState="",fatal="",node="";System.Random policy;
    readonly HashSet<string> seenNodes=new HashSet<string>();readonly HashSet<string> runIssues=new HashSet<string>();
    static readonly string[] Args = Environment.GetCommandLineArgs();
    static string Arg(string key, string fallback) {
        int i = Array.IndexOf(Args, key);
        return i < 0 ? fallback : Args[i + 1];
    }
    static bool Batch => Args.Contains("-af-headless");
    static bool Isolated => Application.isBatchMode && (Application.companyName == "AF Headless Test" || Application.companyName.StartsWith("AF Balance QA ",StringComparison.Ordinal));
    string fixture, route;
    int focus;
    static void SeedDialogue(int value) {
        // Yarn Spinner 2.x owns a separate System.Random for dice and random_range.
        // Use the packaged implementation and supply its starting state in the isolated QA process.
        var type = typeof(Yarn.Dialogue).GetNestedType("StandardLibrary", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
        var field = type?.GetField("Random", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
        if (field == null || field.FieldType != typeof(System.Random) || field.IsInitOnly)
            throw new InvalidOperationException("Unsupported Yarn RNG: inspect the packaged dialogue runtime before replay.");
        field.SetValue(null, new System.Random(value));
    }
    void Snapshot(string id) {
        if (!Batch) return;
#if AF_BALANCE
        if(Survey)SampleState(id);
        if(Light)return;
#endif
        var path = Path.Combine(root,"state-" + id + ".json.gz");
        using (var stream = File.Create(path))
        using (var zip = new System.IO.Compression.GZipStream(stream, System.IO.Compression.CompressionMode.Compress))
        using (var writer = new StreamWriter(zip)) writer.Write(Comparable(VariableSingleton.Instance.CaptureState()));
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void IsolateSaves() {
        if (!Batch || !Isolated) return;
        SaveGames.TestRoot = Path.Combine(Path.GetFullPath(Arg("-results","HeadlessResults")), "Saves");
        VariableSingleton.TestSavePath = Path.Combine(SaveGames.TestRoot,"current.besieged.json");
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Boot(){if(!Batch && !Args.Contains("-twenty-campaigns"))return;if (Batch && !Isolated) { Application.Quit(2); return; } var go=new GameObject("Campaign QA");DontDestroyOnLoad(go);go.AddComponent<TwentyCampaignProbe>();}
    static string Q(object x)=>"\""+(x??"").ToString().Replace("\"","\"\"").Replace("\r"," ").Replace("\n"," ")+"\"";
    void Write(string path,params object[] values)=>File.AppendAllText(path,string.Join(",",values.Select(Q))+"\n");
    void Issue(string id,string detail){if(run<0)return;if(runIssues.Add(id))Write(issuePath,run+1,Groups[group],seed,VariableSingleton.IsInitialized?VariableSingleton.Turn:-1,node,id,detail);}
    void Log(string message,string stack,LogType type){if(type==LogType.Exception||type==LogType.Error||type==LogType.Assert){Issue("runtime-error",message+" | "+stack);fatal=message;}}
    IEnumerator Start(){
        Application.runInBackground=true;QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;AudioListener.volume=0;
        diagnostic=Environment.GetCommandLineArgs().Contains("-twenty-campaigns-diagnostic");root=Path.GetFullPath(Path.Combine(Application.dataPath,diagnostic?"../TwentyCampaignsDiagnostic":"../TwentyCampaigns"));if(!Batch)Directory.CreateDirectory(root);issuePath=Path.Combine(root,"issues.csv");tracePath=Path.Combine(root,"trace.csv");runPath=Path.Combine(root,"runs.csv");
        int count = Batch ? int.Parse(Arg("-cases","1")) : 20;
        int firstSeed = int.Parse(Arg("-first-seed","460000"));
        int selectedPolicy = Array.IndexOf(Groups, Arg("-policy","mixed"));
        if (Batch) {
            root = Path.GetFullPath(Arg("-results",root));
            Directory.CreateDirectory(root);
            issuePath=Path.Combine(root,"issues.csv");tracePath=Path.Combine(root,"trace.csv");runPath=Path.Combine(root,"runs.csv");
            IsolateSaves();
            fixture=Arg("-fixture","");
            focus=int.Parse(Arg("-focus","0"));
            route=Arg("-route","normal");
            if (File.Exists(runPath) || selectedPolicy < 0 || count < 1 || focus<0 || focus>4 ||
                (route!="normal" && route!="siege") || (Arg("-af-headless","")=="campaign" && count!=1)) { Application.Quit(2); yield break; }
            if (Arg("-af-headless","") == "assault") {
                HeadlessAssaultChecks.Run(root,firstSeed,count);
                yield break;
            }
            Time.timeScale = 20;
        }
        File.WriteAllText(issuePath,"run,group,seed,turn,node,issue,detail\n");File.WriteAllText(tracePath,"run,group,turn,node,kind,detail\n");File.WriteAllText(runPath,"run,group,seed,start,turn,siege_days,end,gold,people,food,infantry,archers,our_dead,enemy_dead,assaults,choices,nodes,savechecks,issues\n");
        File.WriteAllText(Path.Combine(root,"method.txt"), Batch ? $"{count} scripted campaign cases. Policy {Groups[selectedPolicy]}, first seed {firstSeed}. Real campaign and Yarn, model-driven combat. 270-turn cap." : "Legacy campaign QA: ten scripted policies, two cases each. Includes preparation and siege starts.");
        SaveGames.TestRoot=Path.Combine(root,"Saves");VariableSingleton.TestSavePath=Path.Combine(SaveGames.TestRoot,"current.besieged.json");Application.logMessageReceived+=Log;
        bool oldActive=PhasedAssaultUI.ActiveMode;if(!Batch)PhasedAssaultUI.ActiveMode=false;
        bool anyFailure=false;
        for(run=diagnostic?18:0;run<(diagnostic?19:count);run++){
            group=run/2;seed=460000+run;policy=new System.Random(seed);fatal="";node="";seenNodes.Clear();runIssues.Clear();lastTurn=-1;still=turnActions=assaults=choices=events=saveChecks=0;lastState="";ourLoss=enemyLoss=0;
            if(Batch){group=selectedPolicy;seed=checked(firstSeed+run);policy=new System.Random(seed);UnityEngine.Random.InitState(seed);SeedDialogue(seed);}
#if AF_BALANCE
            if(Batch && fixture=="tour"){yield return SmokeTour();yield break;}
#endif
#if AF_BALANCE
            if(Batch && System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-winter-siege")>=0)VariableSingleton.WinterRequested=true;
#endif
            if(Batch && route=="siege") {
                if(!VariableSingleton.HasPreparationPreset) { Issue("missing-preset",route);Application.Quit(2);yield break; }
                SaveMenu.StartSiegeCampaign(false);
            } else {
#if AF_BALANCE
                VariableSingleton.StartLevel=int.Parse(Arg("-start-level","0"));
#endif
                SaveMenu.StartCampaign(false);
            }
            yield return null;yield return null;yield return null;
            foreach(var view in FindObjectsOfType<OptionListButtons>(true))typeof(OptionListButtons).GetField("fadeTime",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(view,0f);
            if(!Batch)UnityEngine.Random.InitState(seed);bool siegeStart=Batch?route=="siege":new[]{1,3,4,5,7,8}.Contains(group);if(siegeStart && !Batch){var start=VariableSingleton.Instance.CaptureState();start.turn=16;VariableSingleton.Instance.RestoreValidated(start);}
            if(Batch)Write(tracePath,run+1,Groups[group],VariableSingleton.Turn,"","start",route+" focus "+focus);
            #if !AF_QA_OVERLAY
            if(fixture=="roster-ui"){SiegeEngineeringChecks.RosterView(root);yield break;}
            if(fixture=="siege-engineering-ui"){SiegeEngineeringChecks.View(root);yield break;}
            if(fixture=="siege-engineering"){SiegeEngineeringChecks.Run(root);yield break;}
#endif
            if(fixture=="stall") { while(true) yield return null; } // Deliberate external watchdog fixture.
            if(group==1){VariableSingleton.SetInt("iMoney",500);VariableSingleton.SetInt("iProvisions",200);}
            int initialFoot=I("iInfantry")+I("iArchers")+I("iCavalry")+I("iVarangians"),enemyStart=I("iBalkans")+I("iBazouks")+I("iJanissaries");string outcome="";
            for(int step=0;step<120000;step++){
                try{outcome=Step();}catch(Exception e){Issue("harness-or-runtime-exception",e.ToString());outcome="exception";}
                if(outcome!="")break;yield return null;
            }
            if(outcome==""){Issue("step-cap","120000 frame steps reached");outcome="step cap";}
            Snapshot("final");
            string ending=string.Join(" | ",FindObjectsOfType<TMPro.TMP_Text>().Where(t=>t.text.Contains("Siege days survived")).Select(t=>t.text));
            Write(runPath,run+1,Groups[group],seed,siegeStart?"siege scenario":"new campaign",VariableSingleton.Turn,VariableSingleton.CompletedSiegeDays,outcome+" "+ending,I("iMoney"),PopulationAccounting.People,I("iProvisions"),I("iInfantry"),I("iArchers"),ourLoss,enemyLoss,assaults,choices,seenNodes.Count,saveChecks,string.Join(";",runIssues));
#if AF_BALANCE
            if(sampleFile!=null){sampleFile.Dispose();sampleFile=null;}
            if(!Light)
#endif
            File.WriteAllText(Path.Combine(root,"run-"+(run+1).ToString("D3")+"-final.json"),JsonUtility.ToJson(VariableSingleton.Instance.CaptureState(),true));
            anyFailure |= runIssues.Count > 0;
            if((run+1)%10==0)Debug.Log("CAMPAIGN_QA "+(run+1)+"/"+count+" "+Groups[group]+" "+outcome);
        }
        if(!Batch)PhasedAssaultUI.ActiveMode=oldActive;
        Application.logMessageReceived-=Log;
        File.WriteAllText(Path.Combine(root,"complete.txt"),"Cases recorded: "+(diagnostic?1:count));
        Application.Quit(Batch && anyFailure ? 1 : 0);
    }
    int I(string key)=>DailyLifeEvents.I(key);
    string Step(){
        if(diagnostic&&saveChecks>0)return "diagnostic complete";if(fatal!="")return "runtime error";if(SaveGames.Terminal)return "campaign ended";if(VariableSingleton.Turn>=270){Issue("turn-cap","Campaign reached270 turns without ending");return "turn cap";}
        if(lastTurn!=VariableSingleton.Turn){lastTurn=VariableSingleton.Turn;still=0;turnActions=0;CheckState();Snapshot(lastTurn.ToString("D4"));if(runIssues.Count>0 && Batch)return "check failed";Write(tracePath,run+1,Groups[group],lastTurn,node,"turn","gold="+I("iMoney")+";food="+I("iProvisions")+";population="+PopulationAccounting.People+";ships="+I("iShips")+";enemyShips="+NavalState.EnemyShips+";morale="+VariableSingleton.GetFloatVariable("fTroopRep")+";wall="+VariableSingleton.Instance.EnduringWall.GetCodeName()+";integrity="+VariableSingleton.Instance.EnduringWall.GetHealth());}
        string state=VariableSingleton.Turn+":"+(FindObjectOfType<EventUI>()?.Node??"")+":"+FindObjectsOfType<OptionButton>().Count(o=>o.IsInteractable())+":"+(FindObjectOfType<RestUI>()!=null)+":"+(FindObjectOfType<AssaultUI>()!=null)+":"+(CampaignHUD.Instance.HasModal);
        if(state==lastState)still++;else{lastState=state;still=0;}if(still>1500){Issue("stalled-ui",state+" | "+string.Join(" | ",FindObjectsOfType<TMPro.TMP_Text>().Select(t=>t.text).Take(12)));return "stalled";}
        if(CampaignHUD.Instance.HasModal){
            var buttons=FindObjectsOfType<Button>().Where(b=>b.interactable);
            var next=buttons.FirstOrDefault(b=>b.GetComponentInChildren<TMPro.TMP_Text>()?.text=="Continue");
            if(next==null && FinalStand.Active){
                int pick=FinalStand.Mode==1&&FinalStand.Order(0)==null?6:0;
#if AF_BALANCE
                if(FinalStand.Mode==4 && FinalStand.Order(seed%4)!=null)pick=seed%4;
                if(FinalStand.Stage==2&&FinalStand.Mode==0&&seed%2==1)pick=1;
                if(FinalStand.Stage==1&&FinalStand.Mode==0&&seed%3==0&&FinalStand.Order(1)!=null)pick=1;
#endif
                next=buttons.FirstOrDefault(b=>b.GetComponentInChildren<TMPro.TMP_Text>()?.text==FinalStand.Order(pick));}
            if(next!=null){Write(tracePath,run+1,Groups[group],lastTurn,node,"modal",next.name);next.onClick.Invoke();}return "";
        }
#if AF_BALANCE
        if(Historian && HandleAudience())return "";
#endif
        var options=FindObjectsOfType<OptionButton>().Where(o=>o.IsInteractable()&&o.Option!=null&&o.Option.Line.Metadata?.Contains("envoy-terms")!=true).OrderBy(o=>o.Option.Line.Text.Text,StringComparer.Ordinal).ToArray();
        if(options.Length>0){var ev=FindObjectOfType<EventUI>();node=ev?.Node??"";if(seenNodes.Add(node))events++;var option=options[policy.Next(options.Length)];
            if(Batch && options.Any(o=>o.Option.Line.Metadata?.Contains("opening-focus")==true))
                option=options.Single(o=>o.Option.Line.Metadata.Contains("focus:"+focus));
#if AF_BALANCE
            if(Survey){
                var matching=options.Where(o=>o.Option.Line.Metadata?.Contains("focus:"+focus)==true && !o.Option.Line.Metadata.Contains("opening-focus")).ToArray();
                if(Args.Contains("-prefer-focus") && matching.Length>0)option=matching[0];
                if(Historian)option=Deliberate(options,option);
                foreach(var candidate in FindObjectsOfType<OptionButton>().Where(o=>o.Option?.Line.Metadata?.Contains("focus:"+focus)==true && !o.Option.Line.Metadata.Contains("opening-focus")).OrderBy(o=>o.Option.Line.TextID,StringComparer.Ordinal))
                    Write(tracePath,run+1,Groups[group],lastTurn,node,"focus-option",candidate.Option.Line.TextID+" "+(candidate==option?"taken":candidate.IsInteractable()?"declined":"unavailable"));
                string requested=Decision("choice-id",node,option.Option.Line.TextID);
                option=options.Single(o=>o.Option.Line.TextID==requested);
                Write(tracePath,run+1,Groups[group],lastTurn,node,"choice-id",requested);
            }
#endif
            Write(tracePath,run+1,Groups[group],lastTurn,node,"choice",option.Option.Line.Text.Text);choices++;option.InvokeOptionSelected();return "";}
        var prep=GameObject.Find("Preparation choices");if(prep!=null){var available=prep.GetComponentsInChildren<Button>().Where(b=>b.interactable).OrderBy(b=>b.transform.parent.name,StringComparer.Ordinal).ToArray();if(available.Length==0){Issue("no-preparation","No unlocked preparation");return "blocked preparation";}var chosen=available[policy.Next(available.Length)];
#if AF_BALANCE
            if(Survey){
                if(Historian)chosen=Prepare(available,chosen);
                string requested=Decision("preparation","",chosen.transform.parent.name);
                chosen=available.Single(button=>button.transform.parent.name==requested);
            }
#endif
            Write(tracePath,run+1,Groups[group],lastTurn,"","preparation",chosen.transform.parent.name);chosen.onClick.Invoke();return "";}
        var evui=FindObjectOfType<EventUI>();if(evui!=null){node=evui.Node;seenNodes.Add(node);return "";}
        var assault=FindObjectOfType<AssaultUI>();if(assault!=null){
            var b=AI.Instance.PendingPhased;if(b!=null&&!b.Committed){assaults++;
            if(b.Landing!=null){
                var landing=b.Landing;
                landing.Fire(landing.Guns>0,false);
                if(landing.Ashore>0){
                    if(landing.Coast.Step<5)landing.Wait();
                    else landing.Fight(true,false);
                    if(landing.Ashore>0&&landing.Pressure>0)landing.Fight(false,false);
                }
            }
            float score=group==8?-.25f:group==7?.25f:0;b.Shelter(group==8?1:.65f);for(int i=b.Shots;i<3 && !b.ApproachResolved;i++)b.Volley(score);b.Approach(VariableSingleton.GetFloatVariable("fMoat"),TechnologySystem.Has("GreekFire")?b.Attackers*.05f:0);b.Sortie(0,0);b.AssignReserve(50);for(int i=0;i<3;i++)b.Clash();if(b.Frontline)b.Emergency(false);b.Resolve(b.Guards>=b.GuardsNeeded);AI.Instance.CommitPhased(b);ourLoss+=b.OurDead;enemyLoss+=b.Dead;Write(tracePath,run+1,Groups[group],lastTurn,"","assault",b.Outcome.Ledger);
            if(b.Engineering)Write(tracePath,run+1,Groups[group],lastTurn,"","engineering",b.EngineeringLedger);
            if(b.Dead>1000&&b.OurDead>0&&b.Dead/(float)b.OurDead>100){
                if(b.Engineering)Write(tracePath,run+1,Groups[group],lastTurn,"","extreme-casualty-ratio","Enemy "+b.Dead+" / defenders "+b.OurDead);
                else Issue("extreme-casualty-ratio","Enemy "+b.Dead+" / defenders "+b.OurDead);
            }
}
            if(AI.Instance.AwaitingBreachDecision)AI.Instance.BreachingAssaultAftermath(AI.Instance.CanDeployGuards);assault.ContinueToEmperorAction();return "";
        }
        var rest=FindObjectOfType<RestUI>();if(rest!=null){Write(tracePath,run+1,Groups[group],lastTurn,node,"rest","continue to event");rest.ContinueToEvent();return "";}
        var manager=FindObjectOfType<ManagerUI>();if(manager!=null){if(turnActions++>0)return "";Manage(manager);return "";}
        return "";
    }
    void Manage(ManagerUI manager){string report="";bool acted=false;
#if AF_BALANCE
        if(Historian){Reign(manager);return;}
#endif
        if(group==1&&SupplyEconomy.DailyNeed>0)SupplyEconomy.Buy("iProvisions",SupplyEconomy.DailyNeed,out report);
        if(group==2)acted=TrainingPool.Place(VariableSingleton.Turn%2==0?"iInfantry":"iArchers",100,10);
        if(group==3){if(I("iShips")<NavalState.EnemyShips)acted=TrainingPool.Place("iShips",1,1000);else if(I("iShips")>0&&VariableSingleton.Turn%7==0){NavalState.Battle(policy.Next(100)<NavalState.VictoryChance);acted=true;}else VariableSingleton.SetInt("iFleet",policy.Next(5));acted=true;}
        if(group==4)acted=CouncilActions.SpyMission(policy.Next(CouncilActions.SpyOrders.Length),false,out report);
        if(group==5)acted=CouncilActions.SupportFaction(policy.Next(4),out report);
        if(group==6)acted=CouncilActions.RequestAid(policy.Next(CouncilActions.Allies.Length),out report);
        if(group==7){if(SupplyEconomy.DaysLeft<5)SupplyEconomy.Buy("iProvisions",SupplyEconomy.DailyNeed*10,out report);var wall=VariableSingleton.Instance.EnduringWall;if(wall.GetHealth()<.8f&&I("iMoney")>=1000){acted=WallRepairRules.TryRepair("f"+wall.GetCodeName(),out report);}}
        if(group==9&&VariableSingleton.Turn%3==0){var before=VariableSingleton.Instance.CaptureState();SaveGames.Checkpoint();VariableSingleton.ChangeInt("iMoney",-1);if(!SaveGames.Load(VariableSingleton.TestSavePath,out report))Issue("save-load-failed",report);else if(Comparable(before)!=Comparable(VariableSingleton.Instance.CaptureState())){Issue("save-roundtrip-mismatch","State differs after immediate reload");if(diagnostic){File.WriteAllText(Path.Combine(root,"before.json"),JsonUtility.ToJson(before,true));File.WriteAllText(Path.Combine(root,"after.json"),JsonUtility.ToJson(VariableSingleton.Instance.CaptureState(),true));}}saveChecks++;}
        if(acted){Write(tracePath,run+1,Groups[group],lastTurn,node,"action",report);ActionResults.Instance.Message=report;manager.CompleteAction();}else {Write(tracePath,run+1,Groups[group],lastTurn,node,"order","rest");manager.ContinueToRest();}
    }
    // Optional state keys default to zero; restoration may materialise them without changing gameplay.
    static string Comparable(VariableSingleton.CampaignSave state){
        state.ints=state.ints.Where(v=>v.value!=0).OrderBy(v=>v.key).ToList();
        state.floats=state.floats.Where(v=>v.value!=0).OrderBy(v=>v.key).ToList();
        state.bools=state.bools.Where(v=>v.value).OrderBy(v=>v.key).ToList();
        return JsonUtility.ToJson(state);
    }
    void CheckState() {
        #if AF_BALANCE
        if(Light){
            foreach(var pair in Variables<int>("iDict"))
                CheckInteger(pair.Key,fixture=="invalid-resource" && pair.Key=="iInfantry" ? -1 : pair.Value);
            foreach(var pair in Variables<float>("fDict"))
                if(float.IsNaN(pair.Value)||float.IsInfinity(pair.Value))Issue("nonfinite-"+pair.Key,pair.Key+"="+pair.Value);
            return;
        }
#endif
        var state=VariableSingleton.Instance.CaptureState();
        if (fixture=="invalid-resource") state.ints.Single(v=>v.key=="iInfantry").value=-1;
        foreach(var v in state.ints)CheckInteger(v.key,v.value);
        foreach(var v in state.floats)
            if(float.IsNaN(v.value)||float.IsInfinity(v.value)) Issue("nonfinite-"+v.key,v.key+"="+v.value);
    }
    void CheckInteger(string key,int value) {
        if(value>=0 || (key=="iOttLastLandAssault" && value>=-100))return;
        switch(key){
            // CouncilDesk closes one-time visits with -1 (heard) or -2 (expired).
            case "iCounselSea": case "iCounselWalls": case "iCounselFood":
                if(value==-1 || value==-2)return;
                break;
            case "iCommander": case "iOttomanResolvedTurn": case "iOttPlanTurn":
            case "iOttExecutedTurn": case "iOttLastObservationTurn": case "iWbw37SupplyTick":
                if(value==-1)return;
                break;
        }
        Issue("negative-integer-"+key,key+"="+value);
    }
}
#if AF_QA_OVERLAY
}
#endif
#endif
