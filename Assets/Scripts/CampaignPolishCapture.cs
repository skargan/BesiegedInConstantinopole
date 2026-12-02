#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class CampaignPolishCapture : MonoBehaviour
{
    string folder;
    int passed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Begin()
    {
        if(!Environment.GetCommandLineArgs().Contains("-campaign-polish-capture"))return;
        string output=Path.GetFullPath(Path.Combine(Application.dataPath,"../Captures/CampaignPolish"));
        SaveGames.TestRoot=Path.Combine(output,"Saves");
        Directory.CreateDirectory(SaveGames.TestRoot);
        VariableSingleton.TestSavePath=Path.Combine(SaveGames.TestRoot,"checkpoint.json");
        var host=new GameObject("Campaign polish verification");
        DontDestroyOnLoad(host);
        host.AddComponent<CampaignPolishCapture>().folder=output;
    }

    void Check(bool success,string description)
    {
        if(!success)throw new Exception(description);
        passed++;
    }

    IEnumerator Start()
    {
        Application.runInBackground=true;
        var run=Verify();
        while(true)
        {
            bool more;
            object step;
            try {more=run.MoveNext();step=run.Current;}
            catch(Exception e)
            {
                File.WriteAllText(Path.Combine(folder,"checks.txt"),$"Failed after {passed} checks\n{e}");
                Application.Quit(1);
                yield break;
            }
            if(!more)break;
            yield return step;
        }
        File.WriteAllText(Path.Combine(folder,"checks.txt"),$"CAMPAIGN_POLISH_CHECKS {passed} passed");
        Application.Quit(0);
    }

    static GameObject Page=>GameObject.Find("Council screen");
    static bool HasText(GameObject page,string caption)=>page!=null&&page.GetComponentsInChildren<TMP_Text>().Any(label=>label.text==caption);
    static Button ButtonIn(GameObject page,string caption)=>page.GetComponentsInChildren<Button>().Single(button=>button.GetComponentInChildren<TMP_Text>()?.text==caption);
    static float Health=>VariableSingleton.GetFloatVariable("fHealth");

    IEnumerator Verify()
    {
        yield return null;
        SaveMenu.StartCampaign(false);
        yield return new WaitForSecondsRealtime(1.5f);
        CampaignHUD.Instance.DismissReport();
        var manager=FindObjectOfType<ManagerUI>(true);
        var council=CouncilUI.For(manager);
        var baseline=VariableSingleton.Instance.CaptureState();

        int initial=CountryDiplomacy.AvailableEnvoys;
        Check(initial>0,"New campaign starts with a mentor available");
        Check(!TrainingPool.CanPlace("iEnvoys",initial+1,750,out _),"Every trainee requires a separate available mentor");
        Check(TrainingPool.Place("iEnvoys",1,750),"Envoy order accepted with one mentor");
        Check(CountryDiplomacy.AvailableEnvoys==initial-1,"Mentor unavailable immediately");
        var order=TrainingPool.Orders.Single(item=>item.unit=="iEnvoys");
        var training=VariableSingleton.Instance.CaptureState();
        var roster=EnvoyRoster.StatusLines().ToArray();
        VariableSingleton.Instance.RestoreValidated(training);
        Check(roster.SequenceEqual(EnvoyRoster.StatusLines()),"Mentor and apprentice names survive restore");
        TrainingPool.CompleteDueOrders(TrainingPool.ReadyDate(order).AddDays(-1));
        Check(CountryDiplomacy.AvailableEnvoys==initial-1,"Mentor remains occupied until training completes");
        TrainingPool.CompleteDueOrders(TrainingPool.ReadyDate(order));
        Check(CountryDiplomacy.AvailableEnvoys==initial+1&&EnvoyRoster.Mentors==0,"Mentor and graduate both become available");
        string envoy=EnvoyRoster.StatusLines().First().Split('·')[0].Trim();
        int destination=CountryDiplomacy.Index("venice");
        string courtName=CountryDiplomacy.Definitions[destination].Name;
        Check(CountryDiplomacy.Dispatch(destination,out _),"Named envoy departs on a regular mission");
        Check(EnvoyRoster.StatusLines().Any(line=>line.StartsWith(envoy)&&line.Contains("Travelling to "+courtName)),"Roster shows travelling envoy by name");
        CountryDiplomacy.Advance(CountryDiplomacy.EnvoyDue(destination));
        Check(EnvoyRoster.StatusLines().Any(line=>line.StartsWith(envoy)&&line.Contains("Serving at the court of "+courtName)),"Same envoy becomes resident");
        Check(BisevoDiscovery.Enter()&&BisevoDiscovery.Resolve(false),"A hostage can be lost on Biševo");
        Check(EnvoyRoster.StatusLines().Count(line=>line.Contains("Killed by pirates"))==1,"Lost envoy remains on the roster");

        VariableSingleton.Instance.RestoreValidated(baseline);
        VariableSingleton.ChangePercentFloat("fHealth",-.5f);
        ManagerUI.CommitImperialOrder();
        Check(Mathf.Abs(Health-.49f)<.0001f,"A committed order costs one health point");
        PalaceLocations.DrinkFromFountain();
        Check(Mathf.Abs(Health-.50f)<.0001f&&PalaceLocations.FountainDays==3,"Fountain restores one point with three-day cooldown");
        var afterDrink=VariableSingleton.Instance.CaptureState();
        VariableSingleton.Instance.RestoreValidated(afterDrink);
        PalaceLocations.DrinkFromFountain();
        Check(Mathf.Abs(Health-.50f)<.0001f&&PalaceLocations.FountainDays==3,"Fountain cannot be used twice after reload");
        council.Garden();
        yield return null;
        var fountain=GameObject.Find("Hotspot · Drink from the fountain").GetComponent<LocationHotspot>();
        Check(fountain.Contains(new Vector2(935f/1672f,1-546f/941f)),"Fountain pedestal belongs to hotspot");
        Check(!fountain.Contains(new Vector2(859f/1672f,1-550f/941f)),"Garden behind the fountain remains outside the hotspot");
        fountain.SetHighlighted(true);
        ScreenCapture.CaptureScreenshot(Path.Combine(folder,"garden-fountain.png"));
        yield return new WaitForSecondsRealtime(.2f);
        fountain.SetHighlighted(false);
        var siege=VariableSingleton.Instance.CaptureState();
        siege.turn=VariableSingleton.EffectiveSiegeTurn+5;
        VariableSingleton.Instance.RestoreValidated(siege);
        PalaceLocations.DrinkFromFountain();
        Check(PalaceLocations.FountainDays==3,"Fountain available again after campaign days pass");
        siege=VariableSingleton.Instance.CaptureState();
        siege.turn+=2;
        VariableSingleton.Instance.RestoreValidated(siege);
        Check(PalaceLocations.FountainDays==1,"Fountain still spent on the second siege day");
        siege.turn++;
        VariableSingleton.Instance.RestoreValidated(siege);
        Check(PalaceLocations.FountainDays==0,"Fountain refreshes on the third siege day");

        foreach(var resolution in new[]{new Vector2Int(1280,720),new Vector2Int(1600,900)})
        {
            Screen.SetResolution(resolution.x,resolution.y,false);
            yield return new WaitForSecondsRealtime(.4f);
            council.Diplomacy();
            yield return null;
            Check(HasText(Page,"Diplomacy and Court"),"Diplomacy opens with final title");
            Check(!HasText(Page,"Galata relations")&&!HasText(Page,"Mercenary brokers"),"Redundant diplomacy buttons removed");
            ButtonIn(Page,"War Beyond the Walls").onClick.Invoke();
            yield return null;
            var map=GameObject.Find("War Beyond the Walls map");
            Check(map!=null,"Diplomacy opens theatre map");
            ButtonIn(map,"Diplomacy and Court").onClick.Invoke();
            yield return null;
            Check(HasText(Page,"Diplomacy and Court")&&GameObject.Find("War Beyond the Walls map")==null,"Map returns to its source screen");
            ButtonIn(Page,"War Beyond the Walls").onClick.Invoke();
            yield return null;
            ButtonIn(GameObject.Find("War Beyond the Walls map"),"Imperial Council").onClick.Invoke();
            yield return null;
            Check(manager.gameObject.activeInHierarchy&&Page==null,"Map can return directly to Imperial Council");
            council.Court();
            yield return null;
            Check(GameObject.Find("Portrait 203")!=null,"Scholarios has a portrait in court");
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"court-"+resolution.x+".png"));
            yield return new WaitForSecondsRealtime(.2f);
            VariableSingleton.SetInt("iSpies",1);
            council.EnemyTroops(council.Spies);
            yield return null;
            Check(ControlSingleton.Instance.SuppressHudBack&&HasText(Page,"Spies and intelligence"),"Enemy army has one named local return");
            Canvas.ForceUpdateCanvases();
            Check(!Page.GetComponentsInChildren<TMP_Text>().Any(label=>label.isTextOverflowing),"Enemy army text fits");
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"army-"+resolution.x+".png"));
            yield return new WaitForSecondsRealtime(.2f);
            council.WallSpecialActions();
            ButtonIn(Page,"Choose objective").onClick.Invoke();
            yield return null;
            var orders=GameObject.Find("Cavalry orders");
            Check(orders.GetComponentsInChildren<CampaignChoiceTooltip>().Length==6,"Every sally objective has a tooltip");
            Check(ButtonIn(orders,"Attack Ottoman troops").interactable,"Sally objectives are available during siege");
            Check(GameObject.Find("Sally artwork").GetComponentInChildren<RawImage>().texture!=null,"Sally artwork loads");
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"sally-"+resolution.x+".png"));
            yield return new WaitForSecondsRealtime(.2f);
        }
        float beforeRest=Health;
        manager.ContinueToRest();
        Check(Health>=beforeRest+.04999f&&Health<=beforeRest+.10001f,"Rest restores five to ten health points");
    }
}
#endif
