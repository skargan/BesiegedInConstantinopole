#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class MoatEventCapture : MonoBehaviour
{

    string output;readonly List<string> checks=new List<string>();
    VariableSingleton.CampaignSave baseline;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Begin(){if(!Environment.GetCommandLineArgs().Contains("-moat-event-capture"))return;
        string path=Path.GetFullPath(Path.Combine(Application.dataPath,"../Captures/MoatEvent"));Directory.CreateDirectory(path);
        SaveGames.TestRoot=Path.Combine(path,"Saves");Directory.CreateDirectory(SaveGames.TestRoot);VariableSingleton.TestSavePath=Path.Combine(SaveGames.TestRoot,"checkpoint.json");
        var go=new GameObject("Event presentation verification");DontDestroyOnLoad(go);go.AddComponent<MoatEventCapture>().output=path;
    }
    void Check(bool ok,string name){if(!ok)throw new Exception(name);checks.Add("PASS "+name);}
    string State()=>JsonUtility.ToJson(VariableSingleton.Instance.CaptureState());
    IEnumerator Start(){var stack=new Stack<IEnumerator>();stack.Push(Run());Exception failure=null;int width=Screen.width,height=Screen.height;var mode=Screen.fullScreenMode;
        while(stack.Count>0){object next=null;bool moved=false;try{moved=stack.Peek().MoveNext();if(moved)next=stack.Peek().Current;}catch(Exception e){failure=e;}
            if(failure!=null)break;if(!moved){stack.Pop();continue;}if(next is IEnumerator child)stack.Push(child);else yield return next;}
        Screen.SetResolution(width,height,mode);yield return new WaitForSecondsRealtime(.25f);
        File.WriteAllLines(Path.Combine(output,"details.txt"),checks);string result=failure==null?"MOAT_CHECKS "+checks.Count+" passed":"FAILED "+failure;
        File.WriteAllText(Path.Combine(output,"checks.txt"),result);Debug.Log(result);Application.Quit(failure==null?0:1);
    }
    void Fixture(bool war){var data=JsonUtility.FromJson<VariableSingleton.CampaignSave>(JsonUtility.ToJson(baseline));data.turn=war?VariableSingleton.EffectiveSiegeTurn+1:0;VariableSingleton.Instance.RestoreValidated(data);
        VariableSingleton.SetInt("iMoney",999999);VariableSingleton.SetInt("iPopulation",999999);VariableSingleton.SetInt("iMaterials",999999);VariableSingleton.SetInt("iProvisions",999999);}
    void CheckCampaignEvents()
    {
        Fixture(true);
        int start=PreparationCampaign.SiegeTurn;
        Check(PreparationCampaign.FixedNode(start)=="story23" && PreparationCampaign.Followup("story23")=="story21","arrival before envoy");
        Check(PreparationCampaign.Followup("story21")==null,"audience concludes opening");
        Check(VariableSingleton.SiegeDay==2 && VariableSingleton.Instance.StoryScheduled() && PreparationCampaign.FixedNode(VariableSingleton.Turn)=="story24","prisoners on second day");
        Check(Enumerable.Range(start,240).Count(t=>PreparationCampaign.FixedNode(t)=="story24")==1,"one prisoner event");
        PreparationCampaign.Complete("story24");
        VariableSingleton.SetInt("iCavalry",100);
        foreach(var key in new[]{"random16","hardGrave","hardSand","hardStorm"})DailyLifeEvents.Seen(key);
        var saved=VariableSingleton.Instance.CaptureState();
        VariableSingleton.Instance.RestoreValidated(saved);
        var moat=VariableSingleton.GetFloatVariable("fMoat");
        AI.Instance.AIFillMoat();
        Check(VariableSingleton.GetFloatVariable("fMoat")==moat && moat>0,"checkpoint prevents second moat loss");
        Check(!SiegeHardships.Available().Contains("hardCatastrophicStorm") && RecurringEvents.Eligible(3),"sea cooldown leaves city storm available");
        saved.turn+=7;
        VariableSingleton.Instance.RestoreValidated(saved);
        Check(SiegeHardships.Available().Contains("hardCatastrophicStorm") && !SiegeHardships.Available().Contains("hardStorm"),"seven-day sea interval");
        AI.Instance.AIFillMoat();
        Check(VariableSingleton.GetFloatVariable("fMoat")<moat,"later moat operations resume");
        saved.turn+=24;
        VariableSingleton.Instance.RestoreValidated(saved);
        Check(!RecurringEvents.Eligible(16) && !SiegeHardships.Available().Intersect(new[]{"hardGrave","hardSand"}).Any(),"unique petitions stay closed after cooldown");
        Check(SiegeHardships.Available().Contains("hardStorm"),"same sea storm returns after thirty days");
        VariableSingleton.SetInt("iShips",10);
        VariableSingleton.SetInt("iAidState6",1);
        VariableSingleton.SetInt("iDiplomacyConvoyKind6",Relief.Military);
        Check(Relief.Assign(6,out _),"escort assigned");
        ReliefStormSystem.Apply(2,6,1,1);
        Check(CouncilActions.Int("iShips")==9 && !Relief.Escorting && CouncilActions.Int("iAidState6")==4,"escort exposed even when convoy lost");
        ReliefStormSystem.Apply(1,-1,1,1);
        Check(CouncilActions.Int("iShips")==9,"idle fleet protected");
        VariableSingleton.Instance.RestoreValidated(baseline);
    }
    IEnumerator Run()
    {
        AudioListener.volume=0;
        Application.runInBackground=true;
        yield return null;
        yield return null;
        Check(SaveGames.Automated,"isolated saves");
        SaveMenu.StartCampaign(false);
        yield return new WaitForSecondsRealtime(.9f);
        baseline=VariableSingleton.Instance.CaptureState();
        CheckCampaignEvents();
        string[] labels={"We have no choice","Fire only","Open the gates","An emperor","Blessed be"};
        foreach(int width in new[]{1280,1600})
        {
            Screen.SetResolution(width,width*9/16,false);
            yield return new WaitForSecondsRealtime(.35f);
            if(width==1600){
                Fixture(true);
                UnityEngine.SceneManagement.SceneManager.LoadScene("Continue Game");
                yield return new WaitForSecondsRealtime(.65f);
                CampaignHUD.Instance.DismissReport();
            }
            CouncilUI.For(FindObjectOfType<ManagerUI>(true)).DiplomaticRelations();
            yield return new WaitForSecondsRealtime(.3f);
            EventPresentationCapture.CaptureCanvas(Path.Combine(output,width+"-courts.png"));
            Check(!CampaignHUD.Instance.HasModal && GameObject.Find("Envoy scroll")!=null,"scroll present");
            for(int i=0;i<9;i++)
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene("Continue Game");
                yield return new WaitForSecondsRealtime(.65f);
                CampaignHUD.Instance.DismissReport();
                Fixture(true);
                VariableSingleton.SetInt("iCavalry",i==0?99:100);
                VariableSingleton.SetInt("iPopulation",100000);
                VariableSingleton.SetInt("iFocus",i==2||i==5?1:3);
                VariableSingleton.SetInt("iCommander",i==5?ChurchCourt.Gennadios:0);
                VariableSingleton.ChangeBool("bTechGreekFire",i!=0);
                VariableSingleton.SetInt("iAmmunition",i==1?9:10);
                VariableSingleton.SetInt("iBazouks",10000);
                FindObjectOfType<ManagerUI>(true).gameObject.SetActive(false);
                var view=FindObjectOfType<EventUI>(true);
                view.SetStartNode("story24");
                view.gameObject.SetActive(true);
                yield return new WaitForSecondsRealtime(.6f);
                var choices=FindObjectsOfType<Yarn.Unity.OptionButton>();
                Check(choices.Length==5,"five choices "+i);
                Yarn.Unity.OptionButton Find(int j)=>choices.First(o=>o.Option.Line.Text.Text.Contains(labels[j]));
                Check(Find(4).IsInteractable()==(i>=3),"fire availability "+i);
                if(i==0||i==4)EventPresentationCapture.CaptureCanvas(Path.Combine(output,width+"-choices"+i+".png"));
                float F(string key)=>VariableSingleton.GetFloatVariable(key);
                float moat=F("fMoat"),hp=F("fHealth"),rep=F("fTroopRep");
                Check(Find(3).IsInteractable()==(i!=0),"100 cavalry gate");
                int rescue=i==3?0:i>=6?i-5:-1;
                string[] support={"fTroopRep","fPeopleRep","fPriestRep","fNobleRep","fGalataRep"};
                var before=support.Select(F).ToArray();
                var library=view.GetComponentInChildren<Yarn.Unity.DialogueRunner>(true).Dialogue.Library;
                var original=library.GetFunction("dice");
                if(rescue>=0){
                    int roll=30*rescue+(width==1280?1:rescue==3?10:30);
                    library.DeregisterFunction("dice");
                    library.RegisterFunction<int,int>("dice",sides=>roll);
                }
                Find(rescue>=0?3:Math.Min(4,i)).InvokeOptionSelected();
                yield return new WaitForSecondsRealtime(.6f);
                Check(CampaignHUD.Instance.HasModal,"report "+i);
                float loss=moat-F("fMoat");
                bool Range(float n,float low,float high)=>n>=low-.0001f&&n<=high+.0001f;
                if(i==0)Check(Range(loss,.05f,.10f)&&Range(rep-F("fTroopRep"),.15f,.15f),"archers");
                int losses=10000-CouncilActions.Int("iBazouks");
                if(i==0)Check(Range(losses,100,300),"indiscriminate fire losses");
                if(i==1)Check(Range(losses,300,700),"guard losses");
                if(i==2)Check(losses==0,"open gates spare the guards");
                if(i==4||i==5)Check(Range(losses,1000,2000),"Greek Fire losses");
                if(i==1)Check(Range(loss,.10f,.20f),"spare");
                if(i==1||i==2)Check(Range(F("fTroopRep")-rep,.05f,.05f),"morale");
                if(i==2)Check(Range(loss,.30f,.45f)&&Range(CouncilActions.Int("iPopulation"),101000,103000),"gates");
                if(rescue>=0)
                {
                    library.DeregisterFunction("dice");
                    library.RegisterFunction("dice",original);
                    EventPresentationCapture.CaptureCanvas(Path.Combine(output,width+"-sortie"+rescue+".png"));
                    float bonus=rescue==0?.05f:rescue==1?.03f:0;
                    for(int j=0;j<support.Length;j++)
                        Check(Mathf.Abs(F(support[j])-before[j]-(j==4?0:bonus))<.0001f,support[j]+" rescue "+rescue);
                    int rescued=CouncilActions.Int("iPopulation")-100000;
                    Check(Range(rescued,rescue<2?1000:0,rescue==0?5000:rescue==1?2000:0),"refugees");
                    if(rescue<3){
                        Check(Range(100-CouncilActions.Int("iCavalry"),rescue==1?45:40,rescue==1?90:80),"riders");
                        Check(Range(10000-CouncilActions.Int("iBazouks"),rescue==2?250:300,rescue==2?500:900),"infantry");
                        Check(Range(loss,rescue==0?0:rescue==1?.10f:.15f,rescue==0?0:rescue==1?.20f:.30f),"moat");
                        Check(Range(hp-F("fHealth"),rescue==0?.01f:rescue==1?.05f:.10f,rescue==0?.20f:rescue==1?.35f:.50f),"wounds");
                    }else{
                        Check(F("fHealth")==0&&DailyLifeEvents.I("iMoatRescueFatal")==1,"battle death");
                        view.ContinueToAssault();
                        yield return new WaitForSecondsRealtime(.2f);
                        Check(SaveGames.Terminal,"campaign ended");
                        SaveGames.BeginNew();
                    }
                }
                if(i==4||i==5)
                {
                    EventPresentationCapture.CaptureCanvas(Path.Combine(output,width+"-fire.png"));
                    Check(loss==0&&F("fTroopRep")==rep&&Range(hp-F("fHealth"),.10f,.15f)&&CouncilActions.Int("iAmmunition")==0,"fire effects");
                    Check(GameObject.Find("Event artwork")!=null,"fire art");
                }
            }
        }
    }
}
#endif
