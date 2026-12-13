#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class FinalStandChecks : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Install(){
        if(!Environment.GetCommandLineArgs().Contains("-final-stand-check"))return;
        SaveGames.TestRoot=Path.GetFullPath(Path.Combine(Application.dataPath,"../Captures/FinalStand"));
        Directory.CreateDirectory(SaveGames.TestRoot);
        VariableSingleton.TestSavePath=Path.Combine(SaveGames.TestRoot,"checkpoint.json");
        var go=new GameObject("Final stand checks");DontDestroyOnLoad(go);go.AddComponent<FinalStandChecks>();
    }
    void Check(bool ok,string label){if(!ok)throw new Exception(label);Debug.Log("STAND PASS "+label);}
    IEnumerator Start(){
        yield return null;SaveMenu.StartCampaign(false);yield return new WaitForSecondsRealtime(2);
        try{Run();Debug.Log("FINAL_STAND_PASSED");Application.Quit(0);}
        catch(Exception ex){Debug.LogException(ex);Application.Quit(1);}
    }
    void Run(){
        var game=VariableSingleton.Instance;
        var baseline=game.CaptureState();
        Action fixture=()=>{
            game.RestoreValidated(baseline);game.EnduringWall.Restore("InnerWall",true);
            foreach(string key in new[]{"iBalkans","iBazouks","iJanissaries","iOttLightCavalry"})VariableSingleton.SetInt(key,300);
            VariableSingleton.SetInt("iInfantry",8000);
            VariableSingleton.SetInt("iCannons",2);VariableSingleton.SetInt("iAmmunition",3);
        };
        foreach(string name in new[]{"breach","reserve","standard","fallen","mourning","endures"})
            Check(Resources.Load<Texture2D>("UI/Endings/stand-"+name)!=null,"player contains "+name);
        fixture();FinalStand.Begin();Check(FinalStand.Resolve(1,1)&&FinalStand.Stage==2,"guns hold first wave");
        Check(DailyLifeEvents.I("iAmmunition")==0&&!FinalStand.Resolve(1,1),"gun order charged once");
        var mid=game.CaptureState();int civilians=DailyLifeEvents.I("iPopulation");
        Check(FinalStand.Resolve(2,2)&&DailyLifeEvents.I("iPopulation")==civilians-500,"evacuation saves 500");
        game.RestoreValidated(mid);Check(FinalStand.Stage==2&&game.EnduringWall.CityLost,"middle wave resumes");
        FinalStand.Resolve(2,0);
        int seed=Enumerable.Range(1,100).First(n=>new System.Random(n+3*7919).Next(4)==0);
        VariableSingleton.SetInt("iFinalStandSeed",seed);FinalStand.Resolve(3,1);
        Check(FinalStand.Stage==5&&VariableSingleton.GetFloatVariable("fHealth")==0,"city saved after emperor dies");
        fixture();FinalStand.Begin();VariableSingleton.SetInt("iFinalStandSeed",Enumerable.Range(1,200).First(n=>new System.Random(n+7919).Next(12)==0));FinalStand.Resolve(1,3);
        Check(FinalStand.Stage==6&&DailyLifeEvents.I("iFinalStandRouted")>0,"early rout on Sultan death");
        fixture();foreach(string k in MedicalRecovery.Units)VariableSingleton.SetInt(k,0);
        VariableSingleton.SetInt("iMedicalPatient0_1",8);FinalStand.Begin();FinalStand.Resolve(1,0);
        Check(FinalStand.Stage==4&&MedicalRecovery.CountFor("iInfantry")==0,"defeat settles wounded garrison");
        fixture();CampaignHUD.Instance.CheckEnding();
        for(int wave=1;wave<=3;wave++){
            var panel=GameObject.Find("Final stand wave "+wave);
            Check(panel!=null && panel.GetComponentInChildren<RawImage>().texture!=null,"illustrated wave "+wave);
            if(wave==3)Check(FinalStand.Description.Contains("70%"),"last wave explains the rout threshold");
            panel.GetComponentsInChildren<Button>().First(b=>b.name==FinalStand.Order(0)).onClick.Invoke();
        }
        Check(FinalStand.Stage==6&&CampaignHUD.Instance.HasEnded&&SaveGames.Terminal,"all three UI orders reach living Emperor ending");
        Check(SaveGames.Read(VariableSingleton.SavePath).phase=="ended","terminal checkpoint recorded");
    }
}
#endif
