#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public sealed class IntelligencePresentationCapture:MonoBehaviour
{
 int checks;string folder;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]static void Begin(){if(!Environment.GetCommandLineArgs().Contains("-intelligence-presentation-capture"))return;var go=new GameObject("Intelligence presentation checks");DontDestroyOnLoad(go);go.AddComponent<IntelligencePresentationCapture>();}
 void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;}
 IEnumerator Start(){Application.runInBackground=true;folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../Captures/IntelligencePresentation"));Directory.CreateDirectory(folder);SaveGames.TestRoot=Path.Combine(folder,"Saves");Directory.CreateDirectory(SaveGames.TestRoot);VariableSingleton.TestSavePath=Path.Combine(SaveGames.TestRoot,"checkpoint.json");var run=Run();while(true){object next=null;bool more=false;try{more=run.MoveNext();if(more)next=run.Current;}catch(Exception ex){File.WriteAllText(Path.Combine(folder,"checks.txt"),"FAILED "+checks+"\n"+ex);Application.Quit(1);yield break;}if(!more)break;yield return next;}File.WriteAllText(Path.Combine(folder,"checks.txt"),checks+" intelligence presentation checks passed");Application.Quit(0);}
 IEnumerator Run(){yield return null;SaveMenu.StartCampaign(false);yield return new WaitForSecondsRealtime(2);CampaignHUD.Instance.DismissReport();var c=FindObjectOfType<CouncilUI>(true);VariableSingleton.SetInt("iTurkSpies",77);VariableSingleton.SetInt("iCampAlert",70);
 foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1600,900)}){Screen.SetResolution(size.x,size.y,false);yield return new WaitForSecondsRealtime(.3f);foreach(int agents in new[]{1,2,8,10}){VariableSingleton.SetInt("iSpies",agents);c.Spies();yield return null;Canvas.ForceUpdateCanvases();var root=GameObject.Find("Council screen");var network=GameObject.Find("Intelligence network");Check(network.transform.childCount>=7,"six framed statistics");var friendly=network.transform.Find("Our agents in the camp").GetComponent<Image>();
 var enemy=network.transform.Find("Ottoman camp alert").GetComponent<Image>();
 foreach (string title in new[]{"Our agents in the camp","Our agents abroad","Secrets","Enemy operations delay","Enemy spies summary","Ottoman camp alert"}) {
     var tile=network.transform.Find(title).GetComponent<Image>();
     bool ours=title.StartsWith("Our ") || title=="Secrets";
     Check((tile.rectTransform.anchorMin.x < .5f)==ours && tile.color==(ours?friendly.color:enemy.color),"column and background "+title);
 }
 Check(friendly.color.b>friendly.color.r && enemy.color.r>enemy.color.b,"blue imperial and red Ottoman columns");
 string all=string.Join(" ",network.GetComponentsInChildren<TMP_Text>().Select(t=>t.text));Check(!all.Contains("GOLD")&&!all.Contains("Falls")&&!all.Contains("revealed"),"notes and duplicate gold absent");Check(all.Contains(agents<8?"Enemy spies in the City · ?":"Enemy spies in the City · 77"),"enemy spy gate "+agents);foreach(var label in root.GetComponentsInChildren<TMP_Text>())Check(!label.isTextOverflowing,"text fits "+label.text);
 var fleet=GameObject.Find("Select intelligence report 1");
 var hover=fleet.GetComponent<CampaignChoiceTooltip>();
 hover.OnPointerEnter(null);yield return null;
 var tip=GameObject.Find("Campaign choice explanation");
 var text=tip.GetComponentInChildren<TMP_Text>();
 Check(text.text=="<i>"+EspionageSystem.Source(1)+"</i>" && text.alignment==TextAlignmentOptions.Center,"centred source only");
 if(agents==1)EventPresentationCapture.CaptureCanvas(Path.Combine(folder,"fleet-hover-"+size.x+".png"));
 hover.OnPointerExit(null);yield return null;
 Check(GameObject.Find("Campaign choice explanation")==null,"hover clears");
 var alert=GameObject.Find("Ottoman camp alert").GetComponent<CampaignChoiceTooltip>();alert.OnPointerEnter(null);yield return null;tip=GameObject.Find("Campaign choice explanation");Check(tip.GetComponentInChildren<TMP_Text>().text.Contains("risk")&&tip.GetComponentInChildren<TMP_Text>().text.Contains("1–10"),"alert hover explains effect and decay");ScreenCapture.CaptureScreenshot(Path.Combine(folder,"alert-hover-"+size.x+"-"+agents+".png"));yield return new WaitForSecondsRealtime(.2f);alert.OnPointerExit(null);yield return null;EventPresentationCapture.CaptureCanvas(Path.Combine(folder,"reports-"+size.x+"-"+agents+".png"));yield return new WaitForSecondsRealtime(.2f);
 var detail=GameObject.Find("Selected intelligence report");
 Check(OttomanFormations.Groups.All(name=>detail.transform.Find(name)!=null)&&detail.GetComponentsInChildren<TMP_Text>().Any(t=>t.text==EspionageSystem.IntelligenceValue(0)),"army report includes all formations and live total");
 Check(Enumerable.Range(0,4).Sum(OttomanFormations.GroupCount)==OttomanFormations.Total,"group counts reconcile");
 for(int i=0;i<10;i++){
    var button=GameObject.Find("Select intelligence report "+i).GetComponent<Button>();
    var hint=button.GetComponent<CampaignChoiceTooltip>();
    Check(!hint.Hint.Contains("Requires")&&!hint.Hint.Contains(@"\n"),"no requirements or escaped lines in hover");
    button.onClick.Invoke();yield return null;
    Check(detail.GetComponentsInChildren<TMP_Text>().Any(t=>t.text==EspionageSystem.Locked(i))==(agents<=i),"requirement only when locked "+i);
    if(i==1 && agents==1)EventPresentationCapture.CaptureCanvas(Path.Combine(folder,"fleet-locked-"+size.x+".png"));
 }
 GameObject.Find("Select intelligence report 0").GetComponent<Button>().onClick.Invoke();yield return null;
 GameObject.Find("Intelligence troop details").GetComponent<Button>().onClick.Invoke();yield return null;
 Check(OttomanFormations.All.Where(f=>f.Group>=0).All(f=>GameObject.Find(f.Name)!=null),"all formations present");
 if(agents==1)EventPresentationCapture.CaptureCanvas(Path.Combine(folder,"breakdown-"+size.x+".png"));
 ControlSingleton.Instance.ReturnAction();yield return null;
 ControlSingleton.Instance.GoBack();yield return null;Check(GameObject.Find("Campaign choice explanation")==null,"navigation clears tooltip");}}
 }
}
#endif
