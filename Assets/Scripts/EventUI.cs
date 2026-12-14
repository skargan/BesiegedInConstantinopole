using UnityEngine;
using Yarn.Unity;
using System.Text.RegularExpressions;
using System.Linq;

public class EventUI : UIWindowFam
{
    [SerializeField] GameObject assaultUI;
    [SerializeField] GameObject managerUI;
    [SerializeField] DialogueController dialogueController;
    private VariableSingleton.CampaignSave before;
    private bool completed;
    public string Node {get;private set;}
    private string title="Council decision";
    private string decision="";
    private string narrative="";
    private string verdict, outcomeArt;
    private bool chose;
    private bool resumed;
    private EventDecisionHistory.Recorder history;
    private string historyId;
    private string pendingHistoryParent;
    void UpdateEventMusic(string node)
    {
        CouncilMusic.Intrigue(gameObject,node=="shah2" || node=="shah3" || node=="combatAssassin" || node=="prepIntelligence");
    }

    public void BeginEvent(string node)
    {
        resumed=false;Node=node;UpdateEventMusic(node);
        history=new EventDecisionHistory.Recorder(node,pendingHistoryParent);pendingHistoryParent=null;historyId=null;
        before=VariableSingleton.Instance.CaptureState();completed=false;title="Council decision";decision="";narrative="";verdict=null;outcomeArt=null;chose=false;
    }
    public void ObserveLine(string text)
    {
        history?.Line(text);
        narrative+=(narrative.Length>0 ? "\n\n" : "")+text;
        var match=Regex.Match(text,@"<b>\s*(.*?)\s*</b>");
        if(match.Success) title=match.Groups[1].Value;
    }
    public void RecordChoice(string text,string order=null) { DirectorReview.Choice(text);history?.Choose(text);decision=order??EventDecisionHistory.Plain(text); narrative="";chose=true; }
    [YarnCommand("EventOutcomeArt")]
    public static void SetOutcomeArt(string key)
    {
        var view=FindObjectOfType<EventUI>();
        if(view!=null && !view.completed)view.outcomeArt=key;
    }
    [YarnCommand("EventVerdict")]
    public static void SetVerdict(string result)
    {
        var view=FindObjectOfType<EventUI>();
        if(view!=null&&!view.completed)view.verdict=result=="success"?"Succeeded":result=="failure"?"Failed":null;
    }
    public void ObserveOptions(Yarn.Unity.DialogueOption[] options){history?.Options(options);}
    public void PresentChoices() { if(chose) narrative=""; }
    public void FinishEvent()
    {
        if(completed || before==null) return;
        completed=true;
        PreparationCampaign.Complete(Node);
        var after=VariableSingleton.Instance.CaptureState();
        string changes=EventOutcome.Describe(before,after);
        var outcome=new EventDecisionHistory.Outcome {
            order=decision,narrative=narrative,verdict=verdict,artwork=outcomeArt,
            changes=EventOutcome.Describe(before,after,true)
        };
        historyId=history?.Finish(title,changes,outcome);
        string body=(decision.Length>0?"<i>"+decision+"</i>\n\n":"")+(narrative.Length>0?narrative+"\n\n":"")+changes;
        if(DirectorReview.Active){
            DirectorReview.Outcome(Node,body);
            CampaignHUD.Instance.ShowEventReport(title+" — outcome",outcome,DirectorReview.Continue);
            return;
        }
        SaveGames.Checkpoint("event",Node,title+" — outcome",body);
        CampaignHUD.Instance.ShowEventReport(title+" — outcome",outcome,ContinueToAssault);MarkCalendarProgression();
    }
    public void ResumeCheckpoint(string node,string heading,string body)
    {
        Node=node;UpdateEventMusic(node);completed=true;resumed=true;historyId=EventDecisionHistory.LatestId(node);
        var record=EventDecisionHistory.Read(DecisionJournal.Entries.FirstOrDefault(e=>e.id==historyId));
        if(record?.outcome!=null)CampaignHUD.Instance.ShowEventReport(heading,record.outcome,ContinueToAssault);
        else CampaignHUD.Instance.ShowReport(heading,body,ContinueToAssault);
        MarkCalendarProgression();
    }
    void MarkCalendarProgression()
    {
        if((Node=="story24" && VariableSingleton.GetFloatVariable("fHealth")<=0) || Node==ChurchCourt.ArrivalNode || (Node=="shah3" && DailyLifeEvents.I("iLifeShahPoisonFatal")==1))return;
        // Follow-up dialogue is still part of this decision; only the final report progresses time.
        if((PreparationCampaign.Followup(Node)??SupplyEconomy.PendingNode??PoliticalDemands.PendingNode??SultanGifts.PendingNode)!=null)return;
        CampaignHUD.Instance.MarkReportAdvance(VariableSingleton.HasSiegeStarted()?"Proceed to the Ottoman siege activity.":"Proceed to the next month.");
    }
    public void ContinueToAssault()
    {
        var runner=GetComponentInChildren<DialogueRunner>(true);
        if(runner!=null && runner.IsDialogueRunning)
        {
            // The visible Continue control advances text; Enter is never required to unlock it.
            foreach(var line in GetComponentsInChildren<LineView>()) line.OnContinueClicked();
            return;
        }
        CampaignHUD.Instance.DismissReport();
        CampaignHUD.Instance.CheckEnding();
        if(CampaignHUD.Instance.HasModal) return;
        string followup=PreparationCampaign.Followup(Node) ?? SupplyEconomy.PendingNode ?? PoliticalDemands.PendingNode ?? SultanGifts.PendingNode;
        if(followup!=null && runner!=null) {pendingHistoryParent=historyId;if(resumed){resumed=false;SetStartNode(followup);gameObject.SetActive(true);}else{BeginEvent(followup);runner.StartDialogue(followup);}return;}
        if(Node==ChurchCourt.ArrivalNode && PreparationCampaign.Active && VariableSingleton.Turn==9 && runner!=null){PreparationMenu.Show(transform,node=>{resumed=false;BeginEvent(node);runner.StartDialogue(node);});return;}
        if(VariableSingleton.HasSiegeStarted()) SwitchPhase(assaultUI);
        else {VariableSingleton.IncrementTurn();SwitchPhase(managerUI);}
    }
    public void SetStartNode(string nodeName) { dialogueController.SetStartNode(nodeName); }
}
