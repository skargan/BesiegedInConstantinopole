#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;using System.IO;using System.Linq;using System.Collections;using UnityEngine;using UnityEngine.UI;
public class StadiaCapture:MonoBehaviour {
 string folder;int checks;void Check(bool b,string s){if(!b)throw new Exception(s);checks++;}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]static void Boot(){if(!Environment.GetCommandLineArgs().Contains("-stadia-check"))return;var go=new GameObject("Stadia check");DontDestroyOnLoad(go);go.AddComponent<StadiaCapture>();}
 IEnumerator Start(){Application.runInBackground=true;folder=Path.Combine(Application.dataPath,"../StadiaChecks");Directory.CreateDirectory(folder);SaveGames.TestRoot=Path.Combine(folder,"Saves");Directory.CreateDirectory(SaveGames.TestRoot);VariableSingleton.TestSavePath=Path.Combine(SaveGames.TestRoot,"checkpoint.besieged.json");yield return null;SaveMenu.StartCampaign(false);yield return new WaitForSecondsRealtime(2);try{var s=VariableSingleton.Instance.CaptureState();s.turn=16;VariableSingleton.Instance.RestoreValidated(s);Screen.SetResolution(1600,900,false);ConstantinopleVicinityUI.Show();}catch(Exception e){Fail(e);yield break;}yield return new WaitForSecondsRealtime(.6f);
 try {Check(!ConstantinopleVicinityUI.Sites.Any(s=>s.Id=="studios"),"monastery retired");var site=ConstantinopleVicinityUI.Sites.First(s=>s.Id=="stadia");Check(site.Name=="Fortress Stadia"&&site.Point.x==.08f&&site.Route=="visit","Stadia anchor and route");var camps=FindObjectsOfType<VicinityCampArt>();Check(camps.Length==6,"six camps");foreach(var camp in camps){ImperialTheme.Button(camp.GetComponent<Button>());Check(camp.GetComponentsInChildren<ImperialFrame>().Length==0,"late theme preserves frameless camp");Check(camp.GetComponent<Button>().transition==Selectable.Transition.None,"silhouette owns hover");}Check(Resources.Load<Texture2D>("UI/Maps/VicinityLocations/stadia")!=null,"art loaded");}catch(Exception e){Fail(e);yield break;}
 yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(folder,"map.png"));yield return new WaitForSecondsRealtime(.3f);VicinityLocations.Show(ConstantinopleVicinityUI.Sites.First(s=>s.Id=="stadia"));yield return new WaitForSecondsRealtime(.3f);ScreenCapture.CaptureScreenshot(Path.Combine(folder,"fortress.png"));yield return new WaitForSecondsRealtime(.3f);try{Check(VicinityLocations.Close()&&ConstantinopleVicinityUI.IsOpen,"return preserves map");
 ConstantinopleVicinityUI.Close();
 bool returned=false;
 WarTheatreUI.Show("Test origin",()=>returned=true);
 var atlas=GameObject.Find("War Beyond the Walls map");
 ConstantinopleVicinityUI.Show();
 Click(GameObject.Find("Vicinity of Constantinople"),"Regional map");
 bool priorModal=CampaignHUD.Instance.HasModal;
 Click(atlas,"Campaign menu");
 Check(!atlas.activeSelf && CampaignHUD.Instance.HasModal,"menu suspends regional map");
 Check(!WarTheatreUI.Back(),"hidden map cannot consume Escape");
 Click(GameObject.Find("Campaign menu card"),"Resume");
 Check(atlas.activeSelf && CampaignHUD.Instance.HasModal==priorModal,"resume restores original map");
 Click(atlas,"Test origin");
 Check(returned,"map origin still reachable");
 File.WriteAllText(Path.Combine(folder,"checks.txt"),"STADIA_CHECKS "+checks+" passed");}catch(Exception e){Fail(e);yield break;}Application.Quit();
 }void Fail(Exception e){File.WriteAllText(Path.Combine(folder,"checks.txt"),e.ToString());Application.Quit(1);}
 static void Click(GameObject panel,string label){
     panel.GetComponentsInChildren<Button>().Single(b=>b.GetComponentInChildren<TMPro.TMP_Text>()?.text==label).onClick.Invoke();
 }
}
#endif
