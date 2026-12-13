#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public sealed class SenateCapture:MonoBehaviour
{
    string folder;int passed;readonly List<string> errors=new List<string>();
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Begin(){if(!Environment.GetCommandLineArgs().Contains("-senate-capture"))return;var path=Path.GetFullPath(Path.Combine(Application.dataPath,"../Captures/Senate"));Directory.CreateDirectory(path);SaveGames.TestRoot=Path.Combine(path,"Saves");Directory.CreateDirectory(SaveGames.TestRoot);VariableSingleton.TestSavePath=Path.Combine(SaveGames.TestRoot,"checkpoint.besieged.json");var go=new GameObject("Senate verification");DontDestroyOnLoad(go);go.AddComponent<SenateCapture>().folder=path;}
    void Check(bool ok,string note){if(!ok)throw new Exception(note);passed++;}
    void Log(string message,string stack,LogType type){if(type==LogType.Exception||type==LogType.Error)errors.Add(message+"\n"+stack);}
    IEnumerator Start(){Application.logMessageReceived+=Log;var run=Run();while(true){object next=null;bool more=false;try{more=run.MoveNext();if(more)next=run.Current;}catch(Exception ex){File.WriteAllText(Path.Combine(folder,"checks.txt"),"FAILED "+passed+"\n"+ex+"\n"+string.Join("\n",errors));Application.Quit(1);yield break;}if(!more)break;yield return next;}File.WriteAllText(Path.Combine(folder,"checks.txt"),"SENATE_CHECKS "+passed+" passed");Application.Quit(0);}
    RectTransform Painting()=>GameObject.Find("Senate painting").GetComponent<RectTransform>();
    Vector2 Point(float x,float y){var r=Painting();return RectTransformUtility.WorldToScreenPoint(null,r.TransformPoint(new Vector3(r.rect.xMin+r.rect.width*x/1672f,r.rect.yMax-r.rect.height*y/941f)));}
    GameObject Hit(Vector2 point){var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=point},hits);return hits.Count==0?null:hits[0].gameObject;}
    LocationHotspot Target(string name,float x,float y){var point=Point(x,y);var hit=Hit(point);Check(hit!=null&&hit.name=="Hotspot · "+name,"raycast reaches "+name+"; actual "+(hit==null?"none":hit.name));return hit.GetComponent<LocationHotspot>();}
    void Click(LocationHotspot target,float x,float y)=>target.OnPointerClick(new PointerEventData(EventSystem.current){position=Point(x,y),button=PointerEventData.InputButton.Left});
    IEnumerator Run(){Application.runInBackground=true;yield return null;SaveMenu.StartCampaign(false);yield return new WaitForSecondsRealtime(2);CampaignHUD.Instance.DismissReport();var council=FindObjectOfType<CouncilUI>(true);Check(council!=null,"council exists");ImperialAudienceChecks.Run(Check,folder);int gold=CouncilActions.Int("iMoney");
        foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1600,900),new Vector2Int(1440,1080)}){
            Screen.SetResolution(size.x,size.y,false);yield return new WaitForSecondsRealtime(.4f);council.CivicRelations();yield return null;Canvas.ForceUpdateCanvases();
            Check(GameObject.Find("Senate review action")==null,"Senate opens without a delegation action");Check(GameObject.Find("Senate title").GetComponent<TMP_Text>().alignment==TextAlignmentOptions.Center,"centred title");
            Check(Painting().GetComponentsInChildren<LocationHotspot>().Length==12,"separate officer and noble silhouettes, connected Galata flag and four distinct shortcuts");
            Check(Target("Officers",105,565).OutlinePeers.Length==2,"officers highlight together");
            Target("Officers",136,424);
            Target("Officers",175,490);
            Target("Officers",209,426);
            Check(Hit(Point(166,516))?.name!="Hotspot · Officers","gap between faces and cloaks stays inactive");
            Check(Hit(Point(83,760))?.name!="Hotspot · Officers","floor between the left officer’s boots stays inactive");
            Target("Hagia Sophia",1252,272);Check(Hit(Point(1252,263))?.name!="Hotspot · Hagia Sophia","sky above dome finial stays inactive");var hand=Target("Bribe the podestà",1335,519);
            Check(hand.OutlinePeers==null&&hand.OutlineTint is Color tint&&tint.r>tint.g*2,"hand has an independent red outline");
            hand.OnPointerEnter(new PointerEventData(EventSystem.current){position=Point(1355,523)});
            EventPresentationCapture.CaptureCanvas(Path.Combine(folder,"red-hand-"+size.x+".png"));
            hand.SetHighlighted(false);
            Check(Hit(Point(1341,511))?.name!="Hotspot · Bribe the podestà","space above the fingers is inactive");
            Check(Target("Noble households",780,590).OutlinePeers.Length==2,"noble households highlight together");
            Check(Hit(Point(854,644))?.name!="Hotspot · Noble households","open stairs between nobles are excluded");
            string[] names={"Officers","Townspeople","Noble households","Clergy","Galata delegation"};float[] px={210,491,960,1257,1510};float[] py={541,552,555,563,569};
            for(int i=0;i<5;i++){
                var target=Target(names[i],px[i],py[i]);Check(target.Shape.Length>25,"traced silhouette "+names[i]);Check(!target.Contains(new Vector2(.4f,.85f)),"sky outside delegation");
                target.OnPointerEnter(new PointerEventData(EventSystem.current){position=Point(px[i],py[i])});Canvas.ForceUpdateCanvases();if(i==0||i==4){EventPresentationCapture.CaptureCanvas(Path.Combine(folder,"outline-"+i+"-"+size.x+".png"));yield return new WaitForSecondsRealtime(.15f);}target.SetHighlighted(false);
                Click(target,px[i],py[i]);yield return null;Canvas.ForceUpdateCanvases();
                var detail=GameObject.Find("Senate review action");Check(detail.GetComponentInChildren<TMP_Text>().text==ImperialAudiences.Titles[i],"selected delegation displays its action alone");
                Check(CouncilActions.Int("iMoney")==gold,"selection does not spend");
                GameObject.Find("Senate review action").GetComponent<Button>().onClick.Invoke();yield return null;Check(GameObject.Find("Confirm society action")!=null,"existing confirmation reached");var audience=GameObject.Find("Imperial audience");Check(audience!=null && !GameObject.Find("Confirm society action").GetComponent<Button>().interactable,"confirmation awaits complete selections");foreach(var label in audience.GetComponentsInChildren<TMP_Text>()){label.ForceMeshUpdate();Check(!label.isTextOverflowing,"audience fits "+label.text);}var picks=audience.GetComponentsInChildren<Button>().Where(b=>b.name!="Confirm society action"&&b.name!="Return to Senate").ToArray();
                if(i==0){
                    for(int j=0;j<3;j++){
                        GameObject.Find("Decide "+j).GetComponent<Button>().onClick.Invoke();yield return null;
                        if(j==0&&size.x==1600)EventPresentationCapture.CaptureCanvas(Path.Combine(folder,"judgements.png"));
                        GameObject.Find("Judgement "+(j==2?6:j)).GetComponent<Button>().onClick.Invoke();yield return null;
                    }
                }else{
                picks[0].onClick.Invoke();
                if(i==2)picks[3].onClick.Invoke();else if(i==4)picks[3].onClick.Invoke();else if(i!=3)picks[1].onClick.Invoke();}
                Check(GameObject.Find("Confirm society action").GetComponent<Button>().interactable,"actual choices enable a legal confirmation for "+i);
                if(size.x==1600)EventPresentationCapture.CaptureCanvas(Path.Combine(folder,"audience-"+i+".png"));Check(CouncilActions.Int("iMoney")==gold,"review does not spend");council.CivicRelations();yield return null;
            }
            var flag=Target("Galata delegation",1560,365);Check(flag.OutlinePeers!=null&&flag.OutlinePeers.Length==2&&!flag.OutlinePeers.Contains(hand),"flag and delegation highlight without the hand");
            string[] portals={"Research tower","Shipyard","Hagia Sophia","Bribe the podestà"};float[] x={465,620,1250,1355},y={300,398,303,523};
            for(int i=0;i<4;i++){
                var target=Target(portals[i],x[i],y[i]);target.OnPointerEnter(new PointerEventData(EventSystem.current){position=Point(x[i],y[i])});if(size.x==1600){EventPresentationCapture.CaptureCanvas(Path.Combine(folder,"landmark-"+i+".png"));yield return new WaitForSecondsRealtime(.15f);}target.SetHighlighted(false);Click(target,x[i],y[i]);yield return null;
                Check(i==0?GameObject.Find("Technology desk")!=null:i==1?GameObject.Find("Shipyard screen")!=null:i==2?GameObject.Find("Location painting")!=null:GameObject.Find("Galata confirm 0")!=null,"shortcut destination "+portals[i]);
                Check(CouncilActions.Int("iMoney")==gold,"shortcut opens without debit");
                if(i==3){GameObject.Find("Galata return").GetComponent<Button>().onClick.Invoke();}else ControlSingleton.Instance.GoBack();yield return null;Check(GameObject.Find("Senate scene")!=null,"shortcut returns to Senate");
            }
            ControlSingleton.Instance.GoBack();yield return null;Check(GameObject.Find("Senate scene")==null,"return leaves Senate");
        }
        PreparationCampaign.SetGalataState(2);
        council.CivicRelations();yield return null;Canvas.ForceUpdateCanvases();
        var giovanni=Target("Giovanni Giustiniani",1401,550);
        Check(giovanni.OutlinePeers.Length==3,"Giovanni, guards and flag highlight together");
        Check(GameObject.Find("Hotspot · Bribe the podestà")==null,"autonomous delegation has no bribe shortcut");
        giovanni.OnPointerEnter(new PointerEventData(EventSystem.current){position=Point(1401,550)});
        EventPresentationCapture.CaptureCanvas(Path.Combine(folder,"giovanni-outline.png"));yield return new WaitForSecondsRealtime(.2f);
        ControlSingleton.Instance.GoBack();
        council.PrivateChamber();yield return null;Check(GameObject.Find("Private chamber painting").GetComponent<Image>().sprite!=null,"private chamber painting loads without former null reference");ControlSingleton.Instance.GoBack();yield return null;
        if(Environment.GetCommandLineArgs().Contains("-address-result")){
            council.ReviewFaction(1);yield return null;
            float prior=VariableSingleton.GetFloatVariable("fHealth");
            int cash=CouncilActions.Int("iMoney");
            var options=GameObject.Find("Imperial audience").GetComponentsInChildren<Button>();
            options[0].onClick.Invoke();options[1].onClick.Invoke();
            Check(!options[2].interactable,"limit to two passages");
            options[0].onClick.Invoke();options[2].onClick.Invoke();
            GameObject.Find("Confirm society action").GetComponent<Button>().onClick.Invoke();yield return null;
            Check(CouncilActions.Int("iMoney")==cash,"free speech");
            Check(Mathf.Abs(VariableSingleton.GetFloatVariable("fHealth")-(prior-.01f))<.0001f,"address vitality");
            Check(GameObject.Find("Completed order").GetComponentsInChildren<TMP_Text>().Count(t=>t.transform.parent.name=="Crowd response")==3,"crowd reactions");
            Canvas.ForceUpdateCanvases();
            EventPresentationCapture.CaptureCanvas(Path.Combine(folder,"address-result.png"));
            Check(errors.Count==0,"address exceptions");
            yield break;
        }
        if(Environment.GetCommandLineArgs().Contains("-inspection-result")){
            council.ReviewFaction(0);yield return null;
            float prior=VariableSingleton.GetFloatVariable("fHealth");
            int cash=CouncilActions.Int("iMoney");
            for(int j=0;j<3;j++){
                GameObject.Find("Decide "+j).GetComponent<Button>().onClick.Invoke();
                GameObject.Find("Judgement "+(j==2?6:j)).GetComponent<Button>().onClick.Invoke();
            }
            GameObject.Find("Confirm society action").GetComponent<Button>().onClick.Invoke();yield return null;
            Check(CouncilActions.Int("iMoney")==cash-50,"award deducted");
            Check(Mathf.Abs(VariableSingleton.GetFloatVariable("fHealth")-(prior-.01f))<.0001f,"inspection vitality");
            Check(GameObject.Find("Completed order").GetComponentsInChildren<TMP_Text>().Count(t=>t.transform.parent.name=="Soldier response")==3,"inspection reactions");
            Canvas.ForceUpdateCanvases();
            EventPresentationCapture.CaptureCanvas(Path.Combine(folder,"inspection-result.png"));
            Check(errors.Count==0,"inspection exceptions");
            yield break;
        }
        council.ReviewFaction(2);yield return null;
        float vitality=VariableSingleton.GetFloatVariable("fHealth");
        int treasury=CouncilActions.Int("iMoney");
        var patronage=GameObject.Find("Imperial audience");
        var choices=patronage.GetComponentsInChildren<Button>().Where(b=>b.name!="Confirm society action"&&b.name!="Return to Senate").ToArray();
        choices[0].onClick.Invoke();choices[3].onClick.Invoke();
        Check(CouncilActions.Int("iMoney")==treasury&&VariableSingleton.GetFloatVariable("fHealth")==vitality,"patronage selections are free");
        GameObject.Find("Confirm society action").GetComponent<Button>().onClick.Invoke();yield return null;
        Check(CouncilActions.Int("iMoney")==treasury-100,"confirmation deducts exactly 100 gold");
        Check(Mathf.Abs(VariableSingleton.GetFloatVariable("fHealth")-(vitality-.01f))<.0001f,"confirmation deducts one vitality point");
        Check(GameObject.Find("Completed order").GetComponentsInChildren<TMP_Text>().Count(t=>t.transform.parent.name=="Noble response")==3,"three individual reactions");
        Canvas.ForceUpdateCanvases();
        EventPresentationCapture.CaptureCanvas(Path.Combine(folder,"patronage-result.png"));
        Check(errors.Count==0,"no runtime exceptions: "+string.Join("; ",errors));
    }
}
#endif
