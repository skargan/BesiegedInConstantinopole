#if DEVELOPMENT_BUILD || UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Reflection;

// Private QA only. Register Begin alongside the existing BeforeSceneLoad capture entry.
public sealed class BranchPresentationAudit : MonoBehaviour
{
    const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;
    string folder;
    int views, failures, replies;
    CouncilUI council;
    public static void Begin()
    {
        if(!Environment.GetCommandLineArgs().Contains("-branch-audit"))return;
        Application.runInBackground=true;
        var go=new GameObject("Branch presentation QA");
        DontDestroyOnLoad(go);
        go.AddComponent<BranchPresentationAudit>();
    }
    void Issue(string reason){failures++;File.AppendAllText(Path.Combine(folder,"issues.txt"),reason+"\n");}
    void Inspect(string id,bool shot=false)
    {
        Canvas.ForceUpdateCanvases();
        var root=GameObject.Find("Council screen");
        var labels=root.GetComponentsInChildren<TMP_Text>();
        if(!labels.Any())Issue(id+" empty");
        foreach(var label in labels){
            label.ForceMeshUpdate();
            if(label.isTextOverflowing || label.isTextTruncated || Regex.IsMatch(label.GetParsedText(),@"\\[nrt]|�|\bNaN\b|\{\d+\}"))
                Issue(id+" "+label.text.Substring(0,Math.Min(50,label.text.Length)));
        }
        views++;
        if(shot)EventPresentationCapture.CaptureCanvas(Path.Combine(folder,id+".png"));
    }
    void Outcomes(Yarn.Compiler.CompilationResult result,Yarn.Unity.DialogueRunner runner)
    {
        var vm=runner.Dialogue;
        var state=VariableSingleton.Instance.CaptureState();
        var dispatcher=typeof(Yarn.Unity.DialogueRunner).GetProperty("CommandDispatcher",Hidden).GetValue(runner);
        var dispatch=dispatcher.GetType().GetMethods(Hidden).Single(m=>m.Name.EndsWith(".DispatchCommand"));
        vm.SetProgram(result.Program);
        var seen=new System.Collections.Generic.HashSet<string>();
        var blocked=new System.Collections.Generic.HashSet<string>();
        var errors=new System.Collections.Generic.HashSet<string>();
        int lines=0,commands=0,completed=0;
        string current="";
        bool done=false;
        vm.NodeStartHandler=n=>current=n;
        vm.NodeCompleteHandler=n=>{};
        vm.PrepareForLinesHandler=ids=>{};
        vm.DialogueCompleteHandler=()=>done=true;
        vm.LogErrorMessage=msg=>errors.Add(current+" "+msg);
        vm.LineHandler=line=>{
            string plain=Yarn.Dialogue.ExpandSubstitutions(result.StringTable[line.ID].text,line.Substitutions);
            vm.ParseMarkup(plain);
            lines++;
        };
        vm.CommandHandler=command=>{
            var response=dispatch.Invoke(dispatcher,new object[]{command.Text,null});
            if(!(bool)response.GetType().GetProperty("IsSuccess",Hidden).GetValue(response))
                errors.Add(current+" dispatch "+command.Text);
            commands++;
        };
        int selection=-1;
        string picked="";
        vm.OptionsHandler=options=>{
            selection=-1;
            foreach(var option in options.Options){
                if(!option.IsAvailable){blocked.Add(option.Line.ID);continue;}
                if(selection<0||!seen.Contains(option.Line.ID)){
                    selection=option.ID;
                    picked=option.Line.ID;
                    if(!seen.Contains(picked))break;
                }
            }
        };
        foreach(var node in runner.yarnProject.NodeNames){
            for(int attempt=0;attempt<20;attempt++){
                try{
                    VariableSingleton.Instance.RestoreValidated(state);
                    VariableSingleton.SetInt("iFocus",attempt%5);
                    VariableSingleton.SetInt("iCommander",attempt%8);
                    if(attempt>=5){
                        foreach(var key in CourtRoster.Keys.Take(8))VariableSingleton.ChangeBool(key,attempt<10);
                        foreach(var key in new[]{"iMoney","iMaterials","iProvisions","iShips","iInfantry","iArchers","iVarangians","iSecrets","iSpies"})
                            VariableSingleton.SetInt(key,attempt<10?10000:0);
                    }
                    if(node=="prepGalataGovernor"){
                        VariableSingleton.SetInt("iGalataState",1);
                        VariableSingleton.SetInt("iGalataGovernance",1);
                    }
                    if(node=="story18")VariableSingleton.SetInt("iShips",80);
                    if(attempt>=10){
                        VariableSingleton.SetInt("iLifeBarrelUse",3);
                        VariableSingleton.SetInt("iInfantry",1000);
                        VariableSingleton.ChangeBool("bTruce",true);
                        VariableSingleton.ChangeBool("bSecretRomanTunnel",true);
                        VariableSingleton.SetInt("iShahStage",3);
                        VariableSingleton.SetInt("iShahIdentity",1);
                        VariableSingleton.SetInt("iShahEvidence",1);
                        VariableSingleton.SetInt("iReligion",1);
                        VariableSingleton.SetInt("iMoney",100000);
                        VariableSingleton.ChangeBool("bCharArchitect6",true);
                        VariableSingleton.SetInt("iAdventurerChoice",1);
                        VariableSingleton.SetInt("iAdventurerArrived",1);
                        if(attempt>=15)for(int i=0;i<CouncilActions.Allies.Length;i++){
                            // Mirror an accepted expedition, including the timer used by storm delays.
                            VariableSingleton.SetInt("iAidState"+i,1);
                            VariableSingleton.SetInt("iAidDays"+i,CouncilActions.Allies[i].Days);
                        }
                    }
                    done=false;selection=-1;current=node;
                    vm.SetNode(node);
                    for(int step=0;!done&&step<100;step++){
                        vm.Continue();
                        if(selection>=0){vm.SetSelectedOption(selection);seen.Add(picked);selection=-1;}
                    }
                    if(done)completed++;else errors.Add(node+" stalled");
                }catch(Exception e){errors.Add(node+" "+e.GetBaseException().Message);}
                if(vm.IsActive)vm.Stop();
            }
        }
        VariableSingleton.Instance.RestoreValidated(state);
        File.WriteAllLines(Path.Combine(folder,"outcome-errors.txt"),errors);
        File.WriteAllLines(Path.Combine(folder,"selected.txt"),seen.Select(id=>Path.GetFileName(result.StringTable[id].fileName)+":"+result.StringTable[id].lineNumber));
        File.WriteAllText(Path.Combine(folder,"outcomes.txt"),completed+" paths, "+seen.Count+" distinct choices, "+commands+" commands, "+lines+" lines, "+errors.Count+" errors");
        if(errors.Count>0)Issue("Review outcome-errors.txt");
    }
    void YarnReview()
    {
        var path=Environment.GetEnvironmentVariable("AF_YARN_REVIEW");
        var files=Directory.GetFiles(path,"*.yarn",SearchOption.AllDirectories);
        var job=Yarn.Compiler.CompilationJob.CreateFromFiles(files);
        job.Library=Yarn.Unity.Actions.GetLibrary();
        var compiled=Yarn.Compiler.Compiler.Compile(job);
        foreach(var d in compiled.Diagnostics.Where(x=>x.Severity==Yarn.Compiler.Diagnostic.DiagnosticSeverity.Error))Issue(d.ToString());
        if(compiled.Program==null)return;
        var runner=FindObjectOfType<Yarn.Unity.DialogueRunner>(true);
        var dialogue=runner.Dialogue;
        var imported=runner.yarnProject;
        foreach(var pair in compiled.StringTable){
            if(imported.baseLocalization.GetLocalizedString(pair.Key)!=pair.Value.text)
                Issue("Exported text mismatch "+pair.Key);
        }
        var list=FindObjectOfType<Yarn.Unity.OptionListButtons>(true);
        var prefab=(Yarn.Unity.OptionButton)list.GetType().GetField("optionButtonPrefab",Hidden).GetValue(list);
        var canvas=FindObjectsOfType<Canvas>().First(c=>c.isRootCanvas);
        var button=Instantiate(prefab,canvas.transform);
        button.gameObject.SetActive(true);
        var rect=(RectTransform)button.transform;
        rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);
        var label=button.GetComponentInChildren<TMP_Text>();
        int tested=0;
        var choices=files.SelectMany(file=>File.ReadLines(file).Select((line,i)=>Path.GetFileName(file)+":"+(i+1)+" "+line.Trim())).Where(line=>line.Contains(" -> ")).ToArray();
        using(var report=File.CreateText(Path.Combine(folder,"choices.tsv"))){
            foreach(var pair in compiled.StringTable){
                var info=pair.Value;
                string record=Path.GetFileName(info.fileName)+":"+info.lineNumber;
                if(!choices.Any(line=>line.StartsWith(record+" ")))continue;
                foreach(bool enabled in new[]{true,false}){
                    string expanded=Regex.Replace(info.text,@"\{\d+\}",record.StartsWith("Court_intrigue")?"Giovanni Giustiniani Longo":"12,345");
                    var line=new Yarn.Unity.LocalizedLine{Metadata=info.metadata,Text=dialogue.ParseMarkup(expanded),TextID=pair.Key};
                    button.Option=new Yarn.Unity.DialogueOption{Line=line,IsAvailable=enabled};
                    foreach(float width in new[]{640f,800f}){
                        rect.sizeDelta=new Vector2(width-8,button.PreferredHeight(width)-8);
                        label.ForceMeshUpdate();
                        if(label.isTextOverflowing||label.isTextTruncated)Issue(record+" overflow "+width);
                        tested++;
                    }
                    var value=Yarn.Unity.OptionButton.FormatChoice(expanded,info.metadata,enabled);
                    if(string.IsNullOrWhiteSpace(value.order)||Regex.IsMatch(value.caption,@"\\[nrt]|�|#(?:reward|cost):"))Issue(record+" invalid caption");
                    report.WriteLine(record+"\t"+enabled+"\t"+Regex.Replace(value.caption,@"\s+"," "));
                }
            }
        }
        Destroy(button.gameObject);
        if(tested!=choices.Length*4)Issue("Incomplete choice coverage "+tested+" / "+choices.Length*4);
        File.WriteAllText(Path.Combine(folder,"compiler.txt"),tested+" option layouts, "+files.Length+" files, "+FindObjectOfType<Yarn.Unity.DialogueRunner>(true).yarnProject.NodeNames.Length+" nodes, "+compiled.StringTable.Count+" strings");
        Outcomes(compiled,FindObjectOfType<Yarn.Unity.DialogueRunner>(true));
    }
    IEnumerator Start()
    {
        folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../Captures/Branches"));
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder,"issues.txt"),"");
        SaveGames.TestRoot=Path.Combine(Path.GetTempPath(),"AFBranch",Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(SaveGames.TestRoot);
        VariableSingleton.TestSavePath=Path.Combine(SaveGames.TestRoot,"checkpoint.json");
        AudioListener.volume=0;
        yield return null;
        SaveMenu.StartCampaign(false);
        yield return new WaitForSecondsRealtime(2);
        CampaignHUD.Instance.DismissReport();
        council=FindObjectOfType<CouncilUI>(true);
        var baseline=VariableSingleton.Instance.CaptureState();

        int audienceChecks=0;
        try{ImperialAudienceChecks.Run((ok,why)=>{if(!ok)Issue(why);audienceChecks++;},folder);}catch(Exception e){Issue(e.ToString());}
        var talk=typeof(CouncilUI).GetMethod("GardenTalk",Hidden);
        var ask=typeof(CouncilUI).GetMethod("PersonalQuestion",Hidden);
        foreach(int width in new[]{1280,1600}){
            Screen.SetResolution(width,width*9/16,false);
            yield return new WaitForSecondsRealtime(.4f);
            VariableSingleton.Instance.RestoreValidated(baseline);
            if(width==1600)typeof(VariableSingleton).GetField("turn",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,VariableSingleton.EffectiveSiegeTurn+1);
            for(int i=0;i<8;i++)VariableSingleton.ChangeBool(CourtRoster.Keys[i],true);
            VariableSingleton.SetInt("iGennadiosPresent",1);
            VariableSingleton.SetInt("iShahStage",1);
            VariableSingleton.SetInt("iShahStatus",4);
            foreach(int id in CharacterQuestions.People.Concat(new[]{201,203})){
                if(GardenConversations.IsVisitor(id)){VariableSingleton.SetInt("iAdventurerChoice",id-99);VariableSingleton.SetInt("iAdventurerArrived",1);}
                if(!GardenConversations.Available(id)){Issue("Missing "+id);continue;}
                for(int topic=0;topic<(id>200?1:3);topic++){
                    talk.Invoke(council,new object[]{id,topic});yield return null;
                    Inspect(width+"-"+id+"-"+topic,topic==0&&width==1280);
                }
                if(id>=200)continue;
                var q=CharacterQuestions.For(id);
                for(int n=0;n<3;n++){
                    VariableSingleton.SetInt("iLifeQuestionReply"+id,0);
                    ask.Invoke(council,new object[]{id});yield return null;
                    if(n==0)Inspect(width+"-"+id+"-question");
                    var answer=GameObject.Find("Council screen").GetComponentsInChildren<Button>().Single(b=>b.name==q.Replies[n]);
                    answer.onClick.Invoke();yield return null;
                    Inspect(width+"-"+id+"-answer"+n);
                    if(!GameObject.Find("Council screen").GetComponentsInChildren<TMP_Text>().Any(t=>t.text.Contains(q.Responses[n])))Issue("Reply "+id+" "+n);
                    replies++;
                }
            }
            if(width==1600){
                var report=typeof(AI).GetProperty("LastReport");
                foreach(var test in new[]{"The defensive line is abandoned.","The assault is repulsed.","The operation is delayed this turn.","A supply convoy arrives."}){
                    report.SetValue(AI.Instance,test+" "+string.Join(" ",Enumerable.Repeat("The council receives a further report from the watch at the city gates.",12)));
                    for(int i=0;i<8;i++){
                        talk.Invoke(council,new object[]{i,1});yield return null;
                        Inspect("report-"+test.Split(' ')[1]+"-"+i,i==0);
                        if(!GameObject.Find("Council screen").GetComponentsInChildren<TMP_Text>().Any(t=>t.text.Contains(test)))Issue("No report "+i);
                    }
                }
            }
            foreach(int spies in new[]{0,1,13}){
                VariableSingleton.SetInt("iSpies",8);VariableSingleton.SetInt("iTurkSpies",spies);
                talk.Invoke(council,new object[]{200,2});yield return null;
                Inspect(width+"-security"+spies,spies==1);
                if(spies==1&&!KjoldConversations.SecurityAssessment().Contains("one enemy spy"))Issue("spy count");
            }
            foreach(int sentence in new[]{1,2,3}){
                VariableSingleton.SetInt("iCourtSentence1",sentence);
                if(GardenConversations.Available(1))Issue("sentenced officer still present");
                council.Court();yield return null;Inspect(width+"-sentence"+sentence);
            }
            VariableSingleton.SetInt("iMoney",0);VariableSingleton.SetInt("iProvisions",0);
            foreach(Action view in new Action[]{council.Market,council.TreasuryAndGranaries,council.Training,council.Fleet}){
                view();yield return null;Inspect(width+"-empty-"+view.Method.Name);
            }
        }
        VariableSingleton.Instance.RestoreValidated(baseline);
        try {YarnReview();}catch(Exception e){Issue(e.ToString());}
        File.WriteAllText(Path.Combine(folder,"result.txt"),audienceChecks+" audience checks, "+views+" views, "+replies+" replies, "+failures+" flags");
        Application.Quit(failures==0?0:1);
    }
}
#endif
