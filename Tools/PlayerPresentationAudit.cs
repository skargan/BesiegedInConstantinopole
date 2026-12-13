#if DEVELOPMENT_BUILD || UNITY_EDITOR
// Include this file in the private QA compiler response only. Run with -audit-presentation.
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

public sealed class PlayerPresentationAudit : MonoBehaviour
{
    static string folder;
    // Call Begin from a registered BeforeSceneLoad test entry in the private player.
    public static void Begin()
    {
        if (!Environment.GetCommandLineArgs().Contains("-audit-presentation")) return;
        folder = Path.GetFullPath(Path.Combine(Application.dataPath,"../Captures/Presentation"));
        Directory.CreateDirectory(folder);
        SaveGames.TestRoot = Path.Combine(Path.GetTempPath(),"AFQuality",Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(SaveGames.TestRoot);
        VariableSingleton.TestSavePath = Path.Combine(SaveGames.TestRoot,"checkpoint.json");
        File.WriteAllText(Path.Combine(folder,"complete.txt"),"Incomplete");
        File.WriteAllText(Path.Combine(folder,"labels.tsv"),"view\tflag\ttext\n");
        var go = new GameObject("Presentation audit");
        DontDestroyOnLoad(go);
        go.AddComponent<PlayerPresentationAudit>();
    }

    IEnumerator Record(string view)
    {
        yield return null;
        yield return null;
        Canvas.ForceUpdateCanvases();
        string id = Screen.width+"-"+view;
        using (var log = File.AppendText(Path.Combine(folder,"labels.tsv")))
        foreach(var label in FindObjectsOfType<TextMeshProUGUI>())
        {
            if (!label.isActiveAndEnabled || string.IsNullOrWhiteSpace(label.text)) continue;
            label.ForceMeshUpdate();
            string plain = label.GetParsedText();
            string issue = Regex.IsMatch(plain,@"\\[nrt]|�|\b(?:NaN|undefined|Infinity)\b|\{\d+\}|</?(?:b|i|color)>") ? "literal"
                : (label.isTextOverflowing && label.overflowMode!=TextOverflowModes.Page) || label.isTextTruncated ? "overflow" : "";
            if(issue!="") Debug.Log("AUDIT "+id+" "+label.transform.parent.name+" "+label.rectTransform.rect+" "+label.fontSize+" "+plain.Substring(0,Math.Min(40,plain.Length)));
            log.WriteLine(id+"\t"+issue+"\t"+Regex.Replace(plain,@"\s+"," "));
        }
        EventPresentationCapture.CaptureCanvas(Path.Combine(folder,id+".png"));
    }

    IEnumerator Start()
    {
        Application.runInBackground=true;
        AudioListener.volume=0;
        yield return new WaitForSecondsRealtime(1);
        Screen.SetResolution(1280,720,false);
        yield return new WaitForSecondsRealtime(.4f);
        yield return Record("Launch");
        var parent=FindObjectOfType<MainMenuUI>(true).transform.root;
        SaveMenu.NewCampaign(parent); yield return Record("New"); SaveMenu.Close();
        SaveMenu.Show(parent); yield return Record("Archive"); SaveMenu.Close();
        Achievements.Show(parent); yield return Record("Achievements");
        for(int i=0;i<4;i++){ CampaignGuide.Show(parent,i); yield return Record("Guide"+i); }
        AudioSettingsUI.Show(parent); yield return Record("Settings");
        AudioSettingsUI.ShowSoundtrack(parent); yield return Record("Music");
        SaveMenu.StartCampaign(false);
        yield return new WaitForSecondsRealtime(2);
        yield return Record("Welcome");
        CampaignHUD.Instance.DismissReport();
        if(!SaveGames.Named("A long campaign name · The last days of Constantinople",out var saved)) throw new Exception(saved);
        File.WriteAllText(Path.Combine(SaveGames.TestRoot,"Unreadable.besieged.json"),"{}");
        SaveMenu.Show(CampaignHUD.Instance.transform); yield return Record("CampaignArchive"); SaveMenu.Close();
        var entries = SaveGames.Entries();
        if(!entries.Any(e=>e.Compatible) || !entries.Any(e=>!e.Compatible))
            throw new Exception("Archive did not distinguish valid and malformed saves.");
        var valid = entries.First(e=>e.Compatible);
        if(!SaveGames.Rename(valid,"A second chance",out var renameError)) throw new Exception(renameError);
        if(!SaveGames.Load(valid.path,out var loadError)) throw new Exception(loadError);
        CampaignHUD.Instance.TogglePause();
        yield return Record("Pause");
        CampaignHUD.Instance.TogglePause();
        var manager=FindObjectOfType<ManagerUI>(true);
        var c=CouncilUI.For(manager);
        foreach (int width in new[]{1280,1600})
        {
            Screen.SetResolution(width,width*9/16,false);
            yield return new WaitForSecondsRealtime(.4f);
            if(width==1600)
                typeof(VariableSingleton).GetField("turn",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static).SetValue(null,VariableSingleton.EffectiveSiegeTurn);
            foreach (Action open in new Action[]{c.Overview,c.CivicRelations,c.Market,c.Spies,c.Diplomacy,c.Technologies,
                c.TreasuryAndGranaries,c.Training,c.DiplomaticRelations,c.Court,c.Fleet,c.Specialists,c.MonasticResearchView,
                c.FleetOrders,c.SpecialistRoster,c.Sultan,c.Infirmary,c.CommanderSelection,c.Palace,c.Garden,c.HagiaSophia,
                c.PrivateChamber,c.Galata,c.RagusanCourt,c.TheodoroCourt,c.CircassianPort,c.IonianCourt,c.CandarCourt,
                c.ProvincialOperations,c.WallSpecialActions})
            {
                manager.gameObject.SetActive(true);
                open();
                yield return Record(open.Method.Name);
                c.Hide();
                yield return null;
            }
        }
        for(int i=0;i<PalaceBookReader.Books.Length;i++)
        {
            PalaceBookReader.Open(i);
            yield return Record("Book"+i);
        }
        Destroy(FindObjectOfType<PalaceBookReader>().gameObject);
        yield return null;
        WarTheatreUI.Show();
        yield return Record("Map");
        ConstantinopleVicinityUI.Show();
        yield return Record("Vicinity");
        ConstantinopleVicinityUI.Close();
        WarTheatreUI.Close();
        yield return null;
        VariableSingleton.ChangeFloat("fPeopleRep",-150);
        CampaignHUD.Instance.CheckEnding();
        yield return Record("Defeat");
        SaveMenu.StartCampaign(true);
        yield return new WaitForSecondsRealtime(2);
        CampaignHUD.Instance.DismissReport();
        SaveMenu.Show(CampaignHUD.Instance.transform); yield return Record("Ironman"); SaveMenu.Close();
        typeof(VariableSingleton).GetField("turn",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static).SetValue(null,VariableSingleton.EffectiveSiegeTurn+240);
        CampaignHUD.Instance.CheckEnding();
        yield return Record("Victory");
        File.WriteAllText(Path.Combine(folder,"complete.txt"),"Presentation sweep finished. Review labels.tsv and screenshots.");
        Application.Quit(0);
    }
}
#endif
