using System;
using System.Collections;
using System.Linq;
using UnityEditor;
using UnityEngine;
using static VariableSingleton;

[InitializeOnLoad]
public static class HornTests
{
    static HornTests(){
        EditorApplication.playModeStateChanged+=state=>{
            if(state==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool("TestingHorn",false)){
                SessionState.SetBool("TestingHorn",false);
                new GameObject("Harbour checks").AddComponent<HornProbe>();
            }
        };
    }
    public static void Run(){
        SessionState.SetBool("TestingHorn",true);
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Menu.unity");
        EditorApplication.EnterPlaymode();
    }
}
public class HornProbe:MonoBehaviour
{
    int checks;
    void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
    IEnumerator Start(){
        DontDestroyOnLoad(gameObject);
        VariableSingleton.TestSavePath=System.IO.Path.GetFullPath("output/HornTestSave.json");
        yield return null;
        SaveMenu.StartCampaign(false);
        for(int i=0;i<15;i++)yield return null;
        try{RunChecks();}catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);yield break;}
        for(int i=0;i<4;i++)yield return null;
        Debug.Log("HORN_CHECKS_PASSED "+checks);EditorApplication.Exit(0);
    }
    void RunChecks(){
        var v=VariableSingleton.Instance;
        var state=v.CaptureState();state.turn=EffectiveSiegeTurn+12;v.RestoreValidated(state);
        Horn.Reset();ChangeBool("bGoldenHornChain",true);
        SetInt("iShips",26);SetInt("iTurkShips",48);SetInt("iOttHornWorks",90);
        Check(Horn.State=="Secure"&&Horn.Outside==26,"initial");
        Check(Horn.Support==0,"outside ships cannot support walls");
        Horn.Build();
        Check(Horn.Theirs==12&&Horn.Enemy==36&&Horn.State=="Ottoman control","bypass");
        Horn.Transfer(7);
        Check(Horn.Outside==19&&Horn.Passage==7,"transit");
        var checkpoint=JsonUtility.FromJson<VariableSingleton.CampaignSave>(JsonUtility.ToJson(v.CaptureState()));
        Horn.Reset();v.RestoreValidated(checkpoint);
        Check(Horn.Passage==7&&Horn.Theirs==12,"restore");
        SetInt("iPortRisk",0);Horn.Advance();
        Check(Horn.Ours==7&&Horn.Outside==19&&Horn.State=="Contested","arrive");
        Horn.Transfer(-7);
        Check(Horn.Passage==0&&Horn.Support==7,"cannot evade a forced battle");
        SetInt("iPortBattle",Horn.Day+1);
        Horn.Transfer(-2);SetInt("iPortRisk",0);Horn.Advance();
        SetInt("iPortBattle",0);
        Check(Horn.Ours==5&&Horn.Outside==21,"return");
        for(int i=0;i<=10;i++){
            var c=DefencePosture.Fit(false,40,i,200,400,15);
            Check(c.Step==i&&c.Bows==i*20&&c.Foot==i*40&&c.Guns==10,"watch");
            Check(c.Risk==new[]{100,85,70,55,42,30,20,12,7,3,1}[i]&&c.Capacity==(i==10?200:4000-400*i),"odds");
        }
        Check(DefencePosture.Fit(true,40,10,199,400,2).Step==9,"short bows");
        Check(DefencePosture.Fit(true,40,10,200,39,2).Step==0,"short infantry");
        var spare=new int[OttomanFormations.All.Length];spare[1]=500;spare[2]=400;spare[9]=200;
        var force=CoastalLanding.Embark(1000,spare);
        Check(force.Sum()==1000&&force.Zip(spare,(a,b)=>a<=b).All(x=>x),"short guards");
        Check(force[9]==150,"vacant Guard share distributed proportionally");
        spare[3]=500;force=CoastalLanding.Embark(1000,spare);
        Check(force[1]==350&&force[2]==350&&force[3]==300,"composition");
        SetInt("iPortLanding",0);SetInt("iPortSouth",0);SetInt("iPortNorth",0);
        SetInt("iMorale",100);SetInt("iAmmunition",50);
        for(int i=1;i<=200;i++){
            var b=new PhasedAssault(i){Type=0,Attackers=100,Guards=100,EnemyEffectiveness=1,Health=100};
            var landing=CoastalLanding.TryPlan(b);if(landing==null)continue;
            Check(!landing.CanFire(false,true),"no crew for Greek Fire");
            landing.Fire(false,false);
            Check(landing.Ashore<=landing.Men&&landing.Sunk+landing.Damaged<=landing.Coast.Ships,"hull conservation");
            if(landing.Ashore>0){landing.Wait();landing.Fight(false,false);Check(landing.Pressure==5||landing.Pressure==20,"pressure");}
        }
        Check(checks>40,"landings evaluated");
        var trial=v.CaptureState();
        bool burnt=false,spotted=false,blocked=false,cut=false;
        for(int i=1;i<=30;i++){
            v.RestoreValidated(trial);UnityEngine.Random.InitState(i);
            SetInt("iSecrets",4);SetInt("iMoney",5000);
            Horn.Sabotage();
            Check(GetIntVariable("iSecrets")==2&&GetIntVariable("iMoney")==2500,"sabotage charge");
            blocked|=Horn.Pause==0;cut|=Horn.Pause>=5&&Horn.Pause<=10;
            string report=Horn.Fire(false,false,false,false);
            burnt|=report.Contains("Fire spreads");spotted|=report.Contains("first gun");
            Check(!Horn.CanFire&&Horn.Outside==21&&Horn.Enemy==36,"fireship isolation");
        }
        Check(burnt&&spotted&&blocked&&cut,"operation outcomes");
        v.RestoreValidated(trial);
        Horn.Battle();
        Check(Horn.Outside==21&&Horn.Enemy==36&&!Horn.BattleReady,"harbour clash");
        v.RestoreValidated(trial);
        SetInt("iPortNext",Horn.Day);Horn.Advance();
        Check(Horn.Theirs==12&&Horn.Enemy==36,"hold back when already superior");
        SetInt("iPortShips",7);Horn.Advance();
        Check(Horn.Theirs==17&&Horn.Enemy==31,"follow-on crossing");
        v.RestoreValidated(trial);
        SetInt("iPortSouth",10);SetInt("iPortNorth",10);
        SetInt("iCannons",12);SetInt("iPortSouthGuns",9);SetInt("iPortNorthGuns",9);
        Check(DefencePosture.LandGuns==0&&DefencePosture.Watch(true).Guns==3,"guns cannot double");
        SetInt("iAmmunition",2);
        for(int seed=1;seed<100;seed++){
            var b=new PhasedAssault(seed){Type=0,Attackers=100,Guards=100,EnemyEffectiveness=1,Health=100};
            var landing=CoastalLanding.TryPlan(b);if(landing==null)continue;
            Check(landing.Guns==2,"limited ammunition");
            int foot=OttomanFormations.Foot;
            landing.Fire(true,false);landing.Settle();
            Check(GetIntVariable("iAmmunition")==0&&Horn.Enemy+Horn.Theirs==48-landing.Sunk-landing.Damaged,"charge once");
            Check(Horn.DisabledInside+Horn.DisabledOutside==landing.Damaged,"coastal damage retained");
            Check(foot-OttomanFormations.Foot==landing.Lost&&CoastalLanding.TryPlan(b)==null,"losses and cooldown");
            break;
        }
        v.RestoreValidated(trial);
        Horn.EnemyLosses(1,2,true);Horn.EnemyLosses(3,4,false);
        var damaged=JsonUtility.FromJson<VariableSingleton.CampaignSave>(JsonUtility.ToJson(v.CaptureState()));
        Horn.Reset();v.RestoreValidated(damaged);
        Check(Horn.DisabledInside==2&&Horn.DisabledOutside==4&&Horn.Theirs==9&&Horn.Enemy==29,"damaged ships saved by station");
        ChangeBool("bGoldenHornChain",false);Horn.Merge();Horn.Merge();
        Check(Horn.DisabledInside==0&&Horn.DisabledOutside==6&&Horn.Enemy==38,"merge damaged hulls once");
        v.RestoreValidated(trial);
        SetInt("iPortBattle",Horn.Day+1);
        Horn.Transfer(-2);ChangeBool("bGoldenHornChain",false);ChangeBool("bGoldenHornChain",true);
        Check(!Horn.Chain&&Horn.Outside==26&&Horn.Enemy==48&&Horn.Passage==0,"permanent merger");
        Check(DefencePosture.Watch(true).Ships+DefencePosture.Watch(false).Ships==48,"one approach per hull");
        v.RestoreValidated(checkpoint);
        Check(Horn.Chain&&Horn.Passage==7,"rollback");
        Check(Resources.Load<Texture2D>("UI/Maps/DefenceCity")!=null,"D imported");
        DefenceMap.Open();
        Canvas.ForceUpdateCanvases();
        Check(FindObjectsOfType<AtlasTrace>().Length>=10,"atlas targets");
        if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null){
            DefenceMap.Close();
            SetInt("iPortPassage",0);SetInt("iPortShips",7);
            DefenceMap.Open(null,1);
            Render(1600,900);
            DefenceMap.Close();DefenceMap.Open(null,3);
            Render(1280,720);
        }
    }
    void Render(int width,int height){
        var canvas=FindObjectOfType<DefenceMap>().GetComponent<Canvas>();
        var cam=new GameObject("Atlas proof",typeof(Camera)).GetComponent<Camera>();
        cam.orthographic=true;cam.clearFlags=CameraClearFlags.SolidColor;
        var target=new RenderTexture(width,height,24);
        cam.targetTexture=target;canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=cam;
        Canvas.ForceUpdateCanvases();
        var atlas=canvas.GetComponent<DefenceMap>();atlas.Resize(1);
        var traces=atlas.GetComponentsInChildren<AtlasTrace>();
        void Target(float x,float y,string expected){
            var t=traces.First();var rect=t.rectTransform.rect;
            var point=t.rectTransform.TransformPoint(new Vector3(rect.xMin+x*rect.width/1672,rect.yMax-y*rect.height/941,0));
            Vector2 screen=RectTransformUtility.WorldToScreenPoint(cam,point);
            var hits=traces.Where(g=>g.IsRaycastLocationValid(screen,cam)).ToArray();
            Check(expected==null?hits.Length==0:hits.Length==1&&hits[0].name.StartsWith(expected),expected+" at "+width+" hits "+string.Join(",",hits.Select(g=>g.name)));
            if(expected!=null){hits[0].OnPointerEnter(null);hits[0].OnPointerExit(null);}
        }
        foreach(float z in new[]{1f,1.8f}){
            atlas.Resize(z);Canvas.ForceUpdateCanvases();
            Target(856,397,"Constantinian");Target(1207,531,"Severan");Target(512,551,"Theodosian");
            Target(1067,289,"Imperial");Target(646,122,"Ottoman");Target(807,828,"Ottoman");
            Target(1430,746,"Imperial");Target(1020,780,null);Target(1137,653,"Southern");
        }
        atlas.Resize(1);Canvas.ForceUpdateCanvases();cam.Render();
        var last=RenderTexture.active;RenderTexture.active=target;
        var image=new Texture2D(width,height,TextureFormat.RGB24,false);
        image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();
        System.IO.File.WriteAllBytes("output/Horn-"+width+".png",image.EncodeToPNG());
        RenderTexture.active=last;cam.targetTexture=null;target.Release();
        Destroy(image);Destroy(target);Destroy(cam.gameObject);
    }
}
