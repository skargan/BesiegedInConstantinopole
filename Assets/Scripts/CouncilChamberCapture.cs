#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public sealed class CouncilChamberCapture : MonoBehaviour
{
    string output; CouncilUI council; readonly List<string> results=new List<string>();
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Begin(){if(!Environment.GetCommandLineArgs().Contains("-chamber-capture"))return;
        string folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../Captures/Chamber"));Directory.CreateDirectory(folder);SaveGames.TestRoot=Path.Combine(folder,"Saves");Directory.CreateDirectory(SaveGames.TestRoot);VariableSingleton.TestSavePath=Path.Combine(SaveGames.TestRoot,"checkpoint.besieged.json");
        var go=new GameObject("Merchant verification");DontDestroyOnLoad(go);go.AddComponent<CouncilChamberCapture>().output=folder;}
    void Check(bool ok,string text){if(!ok)throw new InvalidOperationException(text);results.Add("PASS "+text);}
    string State()=>JsonUtility.ToJson(VariableSingleton.Instance.CaptureState());
    GameObject Root()=>GameObject.Find("Council screen");
    Button Button(string name)=>Root().GetComponentsInChildren<Button>().Single(b=>b.name==name);
    IEnumerator Start(){File.WriteAllText(Path.Combine(output,"checks.txt"),"RUNNING");var stack=new Stack<IEnumerator>();stack.Push(Run());
        while(stack.Count>0){object next=null;bool moved=false;Exception failure=null;try{moved=stack.Peek().MoveNext();if(moved)next=stack.Peek().Current;}catch(Exception e){failure=e;}
            if(failure!=null){File.WriteAllLines(Path.Combine(output,"details.txt"),results);File.WriteAllText(Path.Combine(output,"checks.txt"),"FAILED\n"+failure);Debug.LogException(failure);Application.Quit(1);yield break;}
            if(!moved){stack.Pop();continue;}if(next is IEnumerator nested)stack.Push(nested);else yield return next;}
        var report="CHAMBER_CHECKS "+results.Count+" passed; chamber scaling, lifecycle, still mode, fallback, quotation, campaign isolation, journal persistence and menu navigation.";File.WriteAllLines(Path.Combine(output,"details.txt"),results);File.WriteAllText(Path.Combine(output,"checks.txt"),report);Debug.Log(report);Application.Quit(0);}
    IEnumerator Run(){
        AudioListener.volume=0;Application.runInBackground=true;yield return null;SaveMenu.StartCampaign(false);yield return new WaitForSecondsRealtime(1);
        CampaignHUD.Instance.DismissReport();var manager=FindObjectOfType<ManagerUI>(true);manager.gameObject.SetActive(true);council=CouncilUI.For(manager);
        var chamber=manager.GetComponentInChildren<CouncilChamber>();Check(chamber!=null,"chamber replaces portrait");Check(chamber.EffectsAvailable,"dedicated painting loaded");
        string before=State(),rng=JsonUtility.ToJson(UnityEngine.Random.state);var quote=manager.GetComponentInChildren<CouncilQuoteView>();string quoteId=quote.QuoteId;
        foreach(var size in new[]{new Vector2Int(1600,900),new Vector2Int(1280,720),new Vector2Int(1280,960)}){
            Screen.SetResolution(size.x,size.y,false);yield return new WaitForSecondsRealtime(.3f);Canvas.ForceUpdateCanvases();
            var painting=(RectTransform)chamber.transform;Check(Mathf.Abs(painting.rect.width-painting.rect.height*1341f/1173)<1,"painting keeps art proportions");
            foreach(var g in chamber.transform.parent.GetComponentsInChildren<Graphic>())Check(!g.raycastTarget||g is CouncilArtwork,"decoration cannot intercept clicks");
            for(int i=0;i<2;i++){
                var flame=(RectTransform)chamber.transform.Find("Candle effects/Anchored flame "+i);var point=i==0?chamber.settings.left:chamber.settings.right;
                Check(Vector2.Distance(flame.anchorMin,point)<.0001f&&flame.anchoredPosition==Vector2.zero&&flame.pivot==new Vector2(.5f,0),"flame anchored to reference wick");
            }
            var menuButton=manager.GetComponentsInChildren<Button>().First(b=>b.GetComponent<ImperialButtonLightDriver>()!=null&&b.interactable);
            var edge=menuButton.GetComponentInChildren<ImperialButtonLight>();Check(edge!=null&&!edge.raycastTarget,"shared edge highlight cannot intercept clicks");
            menuButton.GetComponent<ImperialButtonLightDriver>().OnPointerEnter(null);yield return new WaitForSecondsRealtime(.2f);
            yield return Capture("chamber-"+size.x+"x"+size.y);
            menuButton.GetComponent<ImperialButtonLightDriver>().OnPointerExit(null);
            var haze=(RectTransform)chamber.transform.Find("Candle effects/Exterior window layers/Window haze 0");var hazeBefore=haze.anchorMin;
            yield return new WaitForSecondsRealtime(.5f);Check(chamber.IsStill||haze.anchorMin!=hazeBefore,"window haze moves when animation enabled");
            yield return Capture("chamber-motion-"+size.x+"x"+size.y);
            council.Overview();yield return null;float elapsed=chamber.Elapsed;yield return new WaitForSecondsRealtime(.25f);Check(!chamber.isActiveAndEnabled&&chamber.Elapsed==elapsed,"hidden chamber stops animation");
            council.ReturnToImperialCouncil();yield return null;Check(chamber.isActiveAndEnabled&&chamber.Elapsed-elapsed<=.051f,"reopen has no time jump");Check(manager.GetComponentsInChildren<CouncilChamber>(true).Length==1,"no duplicate animation component");
            chamber.ForceStill=true;yield return null;elapsed=chamber.Elapsed;yield return new WaitForSecondsRealtime(.15f);Check(chamber.Elapsed==elapsed,"reduced-motion frame stays still");yield return Capture("chamber-still-"+size.x);chamber.ForceStill=false;
        }
        var ship=chamber.GetComponentsInChildren<RawImage>(true).Single(i=>i.name=="Passing merchantman");Check(ship.texture!=null,"passing ship artwork loaded");
        var elapsedField=typeof(CouncilChamber).GetField("<Elapsed>k__BackingField",BindingFlags.Instance|BindingFlags.NonPublic);
        elapsedField.SetValue(chamber,18f);chamber.SendMessage("Render");yield return Capture("chamber-gust-and-ship");
        var shipPosition=ship.rectTransform.anchorMin;yield return new WaitForSecondsRealtime(.5f);Check(chamber.IsStill||ship.rectTransform.anchorMin!=shipPosition,"ship advances across water");
        Check(chamber.transform.Find("Candle effects/Exterior window layers").GetComponent<UnityEngine.UI.Mask>()!=null,"arched exterior stencil installed");
        Check(CouncilChamber.ShipPoint(1).x>1&&CouncilChamber.ShipPoint(1).y>CouncilChamber.ShipPoint(0).y,"ship exits beyond frame and recedes");
        Screen.SetResolution(1600,900,false);yield return new WaitForSecondsRealtime(.3f);
        foreach(float time in new[]{0f,10f,22f,43.99f,44.01f,63.99f,64.01f}){elapsedField.SetValue(chamber,time);chamber.SendMessage("Render");if(time>44&&time<64)Check(!ship.enabled,"quiet interval has no visible reset");yield return Capture("layered-ship-"+time.ToString("F2").Replace('.', '-'));}
        var windowField=chamber.transform.Find("Candle effects/Exterior window layers");
        var coaster=windowField.Find("Warehouse coaster").GetComponent<RawImage>();
        var inbound=windowField.Find("Inbound merchantman").GetComponent<RawImage>();
        var church=windowField.Find("Hagia Sophia window 0").GetComponent<RawImage>();
        foreach(float time in new[]{0f,30f,46f,63f,75f,93f,112f}){
            elapsedField.SetValue(chamber,time);chamber.SendMessage("Render");
            Check(coaster.enabled==(time<59||time>=82),"merchant berth and passage at "+time);
            Check(inbound.enabled==(time>=61&&time<102),"staggered inbound vessel at "+time);
            if(time==0||time==30||time==63)Check((church.color.a>0)==(time==30),"clerestory lights change at "+time);
            yield return Capture("harbour-traffic-"+time);
        }
        var cloud=chamber.transform.Find("Candle effects/Exterior window layers/Window haze 0").GetComponent<RawImage>();elapsedField.SetValue(chamber,145.999f);chamber.SendMessage("Render");float alphaBefore=cloud.color.a;elapsedField.SetValue(chamber,146.001f);chamber.SendMessage("Render");Check(alphaBefore<.00001f&&cloud.color.a<.00001f,"cloud reset occurs invisible");
        Check(quote.QuoteId==quoteId,"quotation preserved through resize and reopen");Check(State()==before&&JsonUtility.ToJson(UnityEngine.Random.state)==rng,"decoration preserves campaign state and RNG");
        chamber.EffectsAvailable=false;chamber.SendMessage("Render");yield return Capture("chamber-static-fallback");Check(chamber.GetComponentsInChildren<RawImage>().Where(i=>i.name.StartsWith("Anchored flame")).All(i=>!i.enabled),"effect failure leaves static painting");chamber.EffectsAvailable=true;
        council.CivicRelations();yield return null;ControlSingleton.Instance.GoBack();yield return null;Check(manager.gameObject.activeInHierarchy&&manager.GetComponentsInChildren<CouncilChamber>().Length==1,"menu Return restores same chamber");
        yield return JournalChecks(manager);
        yield return DeskChecks(manager,chamber);
        float total=0,max=0;int frames=240;for(int i=0;i<frames;i++){yield return null;total+=Time.unscaledDeltaTime;max=Mathf.Max(max,Time.unscaledDeltaTime);}results.Add("OBSERVED frame milliseconds mean="+(total/frames*1000).ToString("F2")+" max="+(max*1000).ToString("F2")+" in exported capture process; not a controlled benchmark.");
    }
    GameObject JournalRoot()=>FindObjectsOfType<Canvas>().FirstOrDefault(c=>c.name=="Decision Journal")?.gameObject;
    IEnumerator JournalChecks(ManagerUI manager){
        var original=VariableSingleton.Instance.CaptureState();string notice=VariableSingleton.ArrivalNotice;
        DecisionJournal.Entries.Clear();VariableSingleton.ArrivalNotice="A convoy reaches the harbour with provisions.";
        manager.gameObject.SetActive(false);manager.gameObject.SetActive(true);yield return null;
        var checkpoint=SaveGames.Read(VariableSingleton.SavePath);
        Check(checkpoint.campaign.journal.Count==1&&checkpoint.campaign.journal[0].text=="A convoy reaches the harbour with provisions.","daily report enters its first council checkpoint");
        Check(VariableSingleton.ArrivalNotice=="","displayed council notice is cleared");CampaignHUD.Instance.DismissReport();
        DecisionJournal.Record("release-decision","Harbour watch","The watch has been doubled.",true);
        DecisionJournal.Record("release-decision","Duplicate","This must not replace the first entry.",true);
        Check(DecisionJournal.Entries.Count==2&&DecisionJournal.Entries.Last().text=="The watch has been doubled.","journal IDs prevent duplicate or overwritten consequences");
        Check(SaveGames.Checkpoint(),"journal archive written through normal save system");
        DecisionJournal.Entries.Clear();string error;
        Check(SaveGames.Load(VariableSingleton.SavePath,out error),"journal archive loads: "+error);
        Check(DecisionJournal.Entries.Count==2&&DecisionJournal.Entries.Last().decision,"daily and decision entries persist across save/load");
        Check(manager.GetComponentsInChildren<Button>().Any(b=>b.name=="Decision Journal"),"journal occupies council menu");
        Check(!manager.GetComponentsInChildren<Button>().Any(b=>b.name=="Testing Mode"),"development options no longer occupy council");
        manager.GetComponentsInChildren<Button>().Single(b=>b.name=="Decision Journal").onClick.Invoke();yield return null;
        var journal=JournalRoot();
        Check(journal!=null&&journal.GetComponentsInChildren<TMP_Text>().Any(t=>t.text.Contains("convoy reaches")),"daily notes tab displays public history");
        yield return Capture("journal-daily-notes");
        journal.GetComponentsInChildren<Button>().Single(b=>b.name=="Journal tab Emperor’s Decisions").onClick.Invoke();yield return null;
        journal=JournalRoot();
        Check(journal.GetComponentsInChildren<TMP_Text>().Any(t=>t.text.Contains("Harbour watch")),"decisions tab shows recorded decisions");
        yield return Capture("journal-decisions");
        journal.GetComponentsInChildren<Button>().Single(b=>b.name=="Return").onClick.Invoke();yield return null;
        Check(JournalRoot()==null&&manager.gameObject.activeInHierarchy,"journal Return preserves council");
        DecisionJournal.Show();yield return null;ControlSingleton.Instance.GoBack();yield return null;
        Check(JournalRoot()==null&&manager.gameObject.activeInHierarchy,"journal back navigation closes only journal");
        CampaignHUD.Instance.TogglePause();yield return null;
        var modal=GameObject.Find("Campaign Modal");
        Check(modal!=null&&modal.GetComponentsInChildren<Button>().Any(b=>b.name=="Testing Mode"),"campaign menu contains development options");
        modal.GetComponentsInChildren<Button>().Single(b=>b.name=="Testing Mode").onClick.Invoke();yield return null;
        Check(AssaultPractice.Active&&GameObject.Find("Campaign Modal")==null,"campaign development button opens practice menu");
        Check(!FindObjectsOfType<TMP_Text>().Any(t=>t.text.Contains("Albanian war test")),"standalone Albanian test absent from practice menu");
        ControlSingleton.Instance.GoBack();yield return null;
        Check(!AssaultPractice.Active&&manager.gameObject.activeInHierarchy,"development Return restores campaign council");
        // Build an actual pre-journal archive, with the checksum calculated over its original schema.
        DecisionJournal.Entries.Clear();var old=SaveGames.Snapshot("Pre-journal compatibility fixture");old.payloadHash=null;
        string legacy=JsonUtility.ToJson(old).Replace(",\"journal\":[]","").Replace(",\"journal\":null","");
        Check(!legacy.Contains("\"journal\":"),"legacy fixture genuinely omits journal property");
        string legacyHash;using(var sha=System.Security.Cryptography.SHA256.Create())legacyHash=BitConverter.ToString(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(legacy))).Replace("-","");
        legacy=legacy.Replace("\"payloadHash\":\"\"","\"payloadHash\":\""+legacyHash+"\"").Replace("\"payloadHash\":null","\"payloadHash\":\""+legacyHash+"\"");
        string legacyPath=Path.Combine(SaveGames.TestRoot,"pre-journal.besieged.json");File.WriteAllText(legacyPath,legacy);
        DecisionJournal.Record("temporary","Must disappear","Previous in-memory history.");
        Check(SaveGames.Load(legacyPath,out error),"old signed archive without journal loads: "+error);
        Check(DecisionJournal.Entries.Count==0,"old archive starts with empty journal rather than stale history");
        string tamperedPath=Path.Combine(SaveGames.TestRoot,"tampered-pre-journal.besieged.json");File.WriteAllText(tamperedPath,legacy.Replace("Pre-journal compatibility fixture","Tampered fixture"));
        bool rejected=false;try{SaveGames.Read(tamperedPath);}catch(InvalidDataException){rejected=true;}
        Check(rejected,"pre-journal compatibility still rejects changed archive contents");
        VariableSingleton.Instance.RestoreValidated(original);VariableSingleton.ArrivalNotice=notice;Check(SaveGames.Checkpoint(),"test restores campaign checkpoint after journal checks");
    }
    IEnumerator DeskChecks(ManagerUI manager,CouncilChamber chamber){
        var original=VariableSingleton.Instance.CaptureState();
        var desk=chamber.GetComponent<CouncilDesk>();
        var visitor=chamber.transform.Find("Visitor by the window").GetComponent<CouncilArtwork>();
        var scroll=chamber.transform.Find("Rolled chart").GetComponent<CouncilTouch>();
        var day=typeof(VariableSingleton).GetField("turn",BindingFlags.Static|BindingFlags.NonPublic);
        int start=VariableSingleton.EffectiveSiegeTurn;
        CampaignHUD.Instance.DismissReport();
        manager.gameObject.SetActive(true);
        yield return new WaitForSecondsRealtime(.55f);
        Check(!visitor.gameObject.activeSelf&&!scroll.gameObject.activeSelf,"no preparation siege overlays");
        var quote=chamber.GetComponentInParent<ManagerUI>().GetComponentInChildren<CouncilQuoteView>();
        var overlay=quote.transform.parent.GetComponent<CanvasGroup>();
        var inscription=chamber.transform.Find("Gospel inscription").GetComponent<CouncilTouch>();
        inscription.OnPointerEnter(null);
        Check(inscription.art.lit&&inscription.tip==null&&overlay.alpha==0,"inscription glows without opening on hover");
        Check(inscription.art.texture!=null,"Greek manuscript ink loaded");
        var pointer=new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current);
        pointer.button=UnityEngine.EventSystems.PointerEventData.InputButton.Left;
        Canvas.ForceUpdateCanvases();
        var page=inscription.art.rectTransform;
        var rect=page.rect;
        var inkPoint=new Vector2(rect.xMin+212f/CouncilArtwork.W*rect.width,
            rect.yMax-946f/CouncilArtwork.H*rect.height);
        var canvas=page.GetComponentInParent<Canvas>().rootCanvas;
        var camera=canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera;
        pointer.position=RectTransformUtility.WorldToScreenPoint(camera,page.TransformPoint(inkPoint));
        var hits=new List<UnityEngine.EventSystems.RaycastResult>();
        UnityEngine.EventSystems.EventSystem.current.RaycastAll(pointer,hits);
        Check(hits.Count>0&&hits[0].gameObject==inscription.gameObject,"visible inscription receives the pointer raycast");
        string prior=State(), random=JsonUtility.ToJson(UnityEngine.Random.state);
        inscription.OnPointerClick(pointer);
        Check(overlay.alpha==1&&!string.IsNullOrEmpty(quote.QuoteId),"inscription reveals the current council quote");
        yield return Capture("gospel-quotation");
        string firstQuote=quote.QuoteId;
        var close=overlay.GetComponentsInChildren<Button>().Single(b=>b.name=="Close wisdom");
        Check(close.IsInteractable()&&overlay.blocksRaycasts,"visible quote accepts close");
        close.onClick.Invoke();
        Check(overlay.alpha==0&&!overlay.blocksRaycasts&&!close.IsInteractable(),"closed quote releases pointer");
        inscription.OnPointerClick(pointer);
        Check(overlay.alpha==1&&quote.QuoteId==firstQuote,"inscription restores the same wisdom");
        inscription.OnPointerClick(pointer);
        Check(overlay.alpha==0&&State()==prior&&JsonUtility.ToJson(UnityEngine.Random.state)==random,
            "second click hides quote without advancing or changing the campaign");
        inscription.OnPointerExit(null);
        Check(!inscription.art.lit,"inscription glow clears on exit");
        var exterior=chamber.transform.Find("Candle effects/Exterior window layers");
        bool Visible(string label)=>exterior.Find(label).GetComponent<RawImage>().enabled;
        void SyncView(){
            chamber.SendMessage("ReadCity");
            chamber.SendMessage("Render");
        }
        chamber.ForceStill=true;
        var activeWall=VariableSingleton.Instance.EnduringWall;
        var initial=activeWall.GetCodeName();
        int ships=NavalState.EnemyShips;
        bool chain=VariableSingleton.GetBoolVariable("bGoldenHornChain");
        VariableSingleton.SetInt("iTurkShips",500);
        SyncView();
        Check(!Visible("Ottoman station 0"),"preparation hides hostile patrols");
        day.SetValue(null,start+4);
        VariableSingleton.ChangeBool("bGoldenHornChain",true);
        foreach(var line in new[]{"OuterWall","MiddleWall","InnerWall"}){
            activeWall.Restore(line,false);
            float old=activeWall.GetHealth();
            foreach(float hp in new[]{.75f,.4f,.26f,1f}){
                VariableSingleton.ChangeFloat("f"+line,hp-activeWall.GetHealth());
                SyncView();
                Check(Visible("Ruined wall")== (activeWall.GetHealth()<.4f)&&
                      Visible("Damaged wall")== (activeWall.GetHealth()>=.4f&&activeWall.GetHealth()<.75f),line+" health "+hp);
                Check(!Visible("Open channel")&&Visible("Ottoman station 0"),"formation outside chain");
                if(line=="OuterWall"&&hp==.4f)yield return Capture("battered");
            }
            VariableSingleton.ChangeFloat("f"+line,old-activeWall.GetHealth());
        }
        activeWall.Restore(initial,false);
        VariableSingleton.ChangeBool("bGoldenHornChain",false);
        SyncView();
        Check(Visible("Open channel"),"chain absent");
        var field=typeof(CouncilChamber).GetField("<Elapsed>k__BackingField",BindingFlags.Instance|BindingFlags.NonPublic);
        float previous=chamber.Elapsed;
        var chartLayer=chamber.transform.Find("Imperial siege chart").GetComponent<CouncilArtwork>();
        Check(chartLayer.texture&&chartLayer.texture.name=="Miniatures","painted siege miniatures loaded");
        var hulls=Enumerable.Range(0,3).Select(i=>exterior.Find("Ottoman station "+i).GetComponent<RawImage>()).ToArray();
        // Conservative water-only rectangles include the rocking margin and exclude the floats.
        var water=new[]{new Rect(929,484,101,84),new Rect(1040,465,125,93),new Rect(1080,419,83,65)};
        var rings=Enumerable.Range(0,3).Select(i=>exterior.Find("Hull ripples "+i).GetComponent<RawImage>()).ToArray();
        var bounds=(RectTransform)chamber.transform;
        var corners=new Vector3[4];
        bool safe=true;
        for(int sample=0;sample<540;sample++){
            field.SetValue(chamber,sample/10f);chamber.SendMessage("Render");
            safe &= !Visible("Passing merchantman")&&!Visible("Harbour spark 0");
            for(int j=0;j<hulls.Length;j++){
                safe &= hulls[j].enabled&&rings[j].enabled&&rings[j].texture;
                rings[j].rectTransform.GetWorldCorners(corners);
                foreach(var corner in corners){
                    var local=bounds.InverseTransformPoint(corner);
                    float px=(local.x-bounds.rect.xMin)*1341/bounds.rect.width;
                    float py=(bounds.rect.yMax-local.y)*1173/bounds.rect.height;
                    safe &= px>900&&px<1214&&py>418&&py<571;
                }
                hulls[j].rectTransform.GetWorldCorners(corners);
                foreach(var corner in corners){
                    var local=bounds.InverseTransformPoint(corner);
                    safe &= water[j].Contains(new Vector2((local.x-bounds.rect.xMin)*1341/bounds.rect.width,
                        (bounds.rect.yMax-local.y)*1173/bounds.rect.height));
                }
            }
        }
        field.SetValue(chamber,previous);SyncView();
        Check(safe,"all three ship bounds stay on open water across a full cycle, still mode suppresses sparks");
        yield return Capture("open-channel");
        VariableSingleton.ChangeBool("bGoldenHornChain",chain);
        VariableSingleton.SetInt("iTurkShips",ships);
        chamber.ForceStill=false;
        for(int i=0;i<3;i++){VariableSingleton.ChangeBool(CourtRoster.Keys[i],true);VariableSingleton.SetInt("iHardOfficerReturn"+i,0);}
        VariableSingleton.SetInt("iShips",1);VariableSingleton.SetInt("iTurkShips",50);VariableSingleton.SetInt("iProvisions",950);
        var wall=VariableSingleton.Instance.EnduringWall;
        VariableSingleton.ChangeFloat("f"+wall.GetCodeName(),.26f-wall.GetHealth());
        desk.SendMessage("Refresh");
        Check(visitor.gameObject.activeSelf&&visitor.visitor==0,"walls before grain and fleet");
        SyncView();
        Check(Visible("Ruined wall")&&!Visible("Passing merchantman"),"ruins and full blockade");
        yield return Capture("commander");
        visitor.gameObject.SetActive(false);
        yield return Capture("ruins");
        visitor.gameObject.SetActive(true);
        scroll.click();scroll.tip.OnPointerExit(null);
        Check(SaveGames.Checkpoint(),"save siege chart and warning");
        VariableSingleton.SetInt("iCouncilCleanChart",0);VariableSingleton.SetInt("iCounselWalls",-2);
        Check(SaveGames.Load(VariableSingleton.SavePath,out var error),"load siege chart and warning "+error);
        CampaignHUD.Instance.DismissReport();manager.gameObject.SetActive(true);yield return new WaitForSecondsRealtime(.6f);
        Check(VariableSingleton.CouncilValue("iCouncilCleanChart")==1&&VariableSingleton.CouncilValue("iCounselWalls")==5,"restored chart and pending warning");
        day.SetValue(null,start+6);desk.SendMessage("Refresh");Check(visitor.visitor==0,"third day inclusive");
        day.SetValue(null,start+7);desk.SendMessage("Refresh");Check(visitor.visitor==2&&VariableSingleton.CouncilValue("iCounselWalls")==-2,"fourth day expires and queues food");
        yield return Capture("notaras");
        var hover=visitor.GetComponent<CouncilTouch>();hover.OnPointerEnter(null);hover.OnPointerExit(null);
        yield return new WaitForSecondsRealtime(.5f);
        Check(!DecisionJournal.Entries.Any(e=>e.id.StartsWith("counsel_")),"no diary on brief hover");
        hover.OnPointerEnter(null);yield return new WaitForSecondsRealtime(.6f);hover.OnPointerExit(null);
        Check(DecisionJournal.Entries.Count(e=>e.id=="counsel_2")==1&&visitor.visitor==2,"heard visitor remains until exit");
        day.SetValue(null,start+8);desk.SendMessage("Refresh");Check(visitor.visitor==1,"blockade queued");
        yield return Capture("diedo");
        VariableSingleton.SetInt("iShips",90);desk.SendMessage("Refresh");Check(!visitor.gameObject.activeSelf,"relief ends warning");
        SyncView();Check(!Visible("Ottoman station 0"),"formation leaves after relief");
        VariableSingleton.Instance.RestoreValidated(original);desk.SendMessage("Refresh");
        Check(VariableSingleton.CouncilValue("iCounselFood")==0&&VariableSingleton.CouncilValue("iCouncilDamage")==0,"legacy restore clears siege overlays");
        Check(SaveGames.Checkpoint(),"restore original after desk checks");
    }
    IEnumerator Capture(string name){yield return new WaitForSecondsRealtime(.1f);Canvas.ForceUpdateCanvases();var go=new GameObject("Diplomacy capture camera",typeof(Camera));var camera=go.GetComponent<Camera>();camera.orthographic=true;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=ImperialTheme.Navy;camera.nearClipPlane=.1f;camera.farClipPlane=100;
        var canvases=FindObjectsOfType<Canvas>().Where(c=>c.isRootCanvas).ToArray();var modes=canvases.Select(c=>c.renderMode).ToArray();var cameras=canvases.Select(c=>c.worldCamera).ToArray();var distances=canvases.Select(c=>c.planeDistance).ToArray();var target=RenderTexture.GetTemporary(Screen.width,Screen.height,24);var previous=RenderTexture.active;Texture2D shot=null;
        try{camera.targetTexture=target;foreach(var canvas in canvases){canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=10;}Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=target;shot=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);shot.ReadPixels(new Rect(0,0,target.width,target.height),0,0);shot.Apply();File.WriteAllBytes(Path.Combine(output,name+".png"),shot.EncodeToPNG());}
        finally{RenderTexture.active=previous;for(int i=0;i<canvases.Length;i++){canvases[i].renderMode=modes[i];canvases[i].worldCamera=cameras[i];canvases[i].planeDistance=distances[i];}camera.targetTexture=null;RenderTexture.ReleaseTemporary(target);if(shot!=null)Destroy(shot);Destroy(go);Canvas.ForceUpdateCanvases();}}
}
#endif
