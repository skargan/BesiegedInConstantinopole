#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Explicit exported-player opt-in. All purchases and archives use an isolated test campaign.
public sealed class MarketCapture : MonoBehaviour
{
    string output;CouncilUI council;VariableSingleton.CampaignSave baseline;
    readonly List<string> results=new List<string>();
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Begin()
    {
        if(!Environment.GetCommandLineArgs().Contains("-market-capture"))return;
        string folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../Captures/Market"));Directory.CreateDirectory(folder);
        SaveGames.TestRoot=Path.Combine(folder,"Saves");Directory.CreateDirectory(SaveGames.TestRoot);
        VariableSingleton.TestSavePath=Path.Combine(SaveGames.TestRoot,"checkpoint.besieged.json");
        var go=new GameObject("Market verification");DontDestroyOnLoad(go);go.AddComponent<MarketCapture>().output=folder;
    }
    void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);results.Add("PASS "+name);}
    string State(){var state=VariableSingleton.Instance.CaptureState();state.randomState=default(UnityEngine.Random.State);return JsonUtility.ToJson(state);}
    string Rng()=>JsonUtility.ToJson(UnityEngine.Random.state);
    GameObject Desk()=>GameObject.Find("Market desk");
    TMP_InputField Input()=>Desk().GetComponentsInChildren<TMP_InputField>().First(f=>f.name=="Market quantity iProvisions");
    Button Button(string name)=>Desk().GetComponentsInChildren<Button>().First(b=>b.name==name);
    Rect Bounds(RectTransform rect){var c=new Vector3[4];rect.GetWorldCorners(c);var p=c.Select(v=>RectTransformUtility.WorldToScreenPoint(null,v)).ToArray();return Rect.MinMaxRect(p.Min(v=>v.x),p.Min(v=>v.y),p.Max(v=>v.x),p.Max(v=>v.y));}
    bool Inside(Rect outer,Rect inner)=>inner.xMin>=outer.xMin-2&&inner.xMax<=outer.xMax+2&&inner.yMin>=outer.yMin-2&&inner.yMax<=outer.yMax+2;
    IEnumerator Start()
    {
        File.WriteAllText(Path.Combine(output,"checks.txt"),"RUNNING");
        var stack=new Stack<IEnumerator>();stack.Push(Run());
        while(stack.Count>0){object next=null;bool moved=false;Exception failure=null;
            try{moved=stack.Peek().MoveNext();if(moved)next=stack.Peek().Current;}catch(Exception e){failure=e;}
            if(failure!=null){File.WriteAllLines(Path.Combine(output,"details.txt"),results);File.WriteAllText(Path.Combine(output,"checks.txt"),"FAILED\n"+failure);Debug.LogException(failure);Application.Quit(1);yield break;}
            if(!moved){stack.Pop();continue;}if(next is IEnumerator nested)stack.Push(nested);else yield return next;
        }
        string summary="MARKET_CAPTURE "+results.Count+" checks passed at 1600x900 and 1280x720; isolated purchases and save reload verified.";
        File.WriteAllLines(Path.Combine(output,"details.txt"),results);File.WriteAllText(Path.Combine(output,"checks.txt"),summary);Debug.Log(summary);Application.Quit(0);
    }
    IEnumerator Run()
    {
        AudioListener.volume=0;Application.runInBackground=true;yield return null;
        Check(SaveGames.Automated,"archives isolated before campaign start");SaveMenu.StartCampaign(false);
        float deadline=Time.realtimeSinceStartup+20;
        while((!VariableSingleton.IsInitialized||FindObjectOfType<ManagerUI>()==null)&&Time.realtimeSinceStartup<deadline)yield return null;
        Check(VariableSingleton.IsInitialized,"campaign initialized");yield return new WaitForSecondsRealtime(.5f);
        CampaignHUD.Instance.DismissReport();council=CouncilUI.For(FindObjectOfType<ManagerUI>());baseline=VariableSingleton.Instance.CaptureState();
        Check(MonasticResearchChecks.Run()>0,"monastic research regression suite");
        VariableSingleton.SetInt("iPopulation",100000);
        int[] levels={0,19,20,39,40,59,60,79,80,100};
        int[] income={70,70,85,85,100,100,110,110,125,125};
        for(int i=0;i<levels.Length;i++){
            VariableSingleton.ChangePercentFloat("fNobleRep",levels[i]/100f-VariableSingleton.GetFloatVariable("fNobleRep"));
            Check(SiegeTreasury.TaxIncome(1)==income[i] && SiegeTreasury.TaxIncome(0)==0 &&
                PopulationAccounting.ForecastTax(7)==21*income[i] && PopulationAccounting.Tax()==3*income[i]
                && SiegeTreasury.LevyGold==5000,"tax efficiency at "+levels[i]);
        }
        VariableSingleton.SetInt("iPopulation",100200);
        VariableSingleton.SetInt("iPopulationTaxCarry",500);
        Check(PopulationAccounting.ForecastTax(2)==752 && PopulationAccounting.Tax()==376 && PopulationAccounting.Tax()==376,"legacy half-gold carry and forecast");
        int[] clergy={0,5,40,45,46,50,54,55,60,95,100};
        int[] rates={-10,-9,-2,-1,0,0,0,1,2,9,10};
        for(int i=0;i<clergy.Length;i++){
            VariableSingleton.ChangePercentFloat("fPriestRep",clergy[i]/100f-VariableSingleton.GetFloatVariable("fPriestRep"));
            Check(MonasticResearch.ClergyModifier==rates[i],"clergy speed at "+clergy[i]);
        }
        VariableSingleton.Instance.RestoreValidated(baseline);
        Check(SiegeTreasury.GrainCost(1250)==2500 && SiegeTreasury.GrainCost(2500)==6250 &&
            SiegeTreasury.GrainCost(5000)==17500,"four grain price bands are quoted incrementally");
        SiegeTreasury.BuyGrain(1251);
        Check(SiegeTreasury.GrainCost(1249)==3747 && SiegeTreasury.GrainCost(1250)==3751,"thresholds follow remaining stock");
        SiegeTreasury.Replenish(30,100);
        Check(SiegeTreasury.Grain==5000,"refilled stock cannot exceed market capacity");
        VariableSingleton.SetInt("iPopulation",100000);
        SiegeTreasury.OrderRation(1);
        SharedProvisions.Set(SharedProvisions.City,82);
        double issued=SiegeTreasury.IssueRations(100,out _,out bool hunger);
        Check(issued==75 && !hunger && SiegeTreasury.Ration==2 && SharedProvisions.Stock(SharedProvisions.City)==7,"ration falls to affordable band and preserves remainder");
        issued=SiegeTreasury.IssueRations(100,out _,out hunger);
        Check(issued==7 && hunger && SharedProvisions.Stock(SharedProvisions.City)==0,"last grain goes to partial ration");
        SiegeTreasury.PlanTax(0);
        SiegeTreasury.CompleteTaxDay(1);
        SiegeTreasury.PlanTax(2);
        SiegeTreasury.CompleteTaxDay(7);
        SiegeTreasury.CompleteTaxDay(7);
        Check(SiegeTreasury.PendingAudiences==1 && SiegeTreasury.ReceiveDelegation(1) &&
            !SiegeTreasury.ReceiveDelegation(1),"week is locked and Lenient grants one election");
        SiegeTreasury.CompleteTaxDay(8);
        int startGold=CouncilActions.Int("iMoney");
        SiegeTreasury.CompleteTaxDay(14);
        Check(CouncilActions.Int("iMoney")==startGold+200,"Heavy tax settles on the seventh day");
        VariableSingleton.Instance.RestoreValidated(baseline);
        foreach(var size in new[]{new Vector2Int(1600,900),new Vector2Int(1280,720)}){
            Screen.SetResolution(size.x,size.y,false);yield return new WaitForSecondsRealtime(.5f);string suffix=size.x+"x"+size.y;
            Check(Screen.width==size.x&&Screen.height==size.y,suffix+" resolution applied");
            var fixture=JsonUtility.FromJson<VariableSingleton.CampaignSave>(JsonUtility.ToJson(baseline));fixture.turn=1;
            VariableSingleton.Instance.RestoreValidated(fixture);MarketPurchaseLimits.ResetForRestore();VariableSingleton.SetInt("iMoney",1234567);
            council.TreasuryAndGranaries();yield return null;Canvas.ForceUpdateCanvases();
            var treasury=GameObject.Find("Treasury and Granaries");
            Check(treasury!=null && treasury.GetComponentsInChildren<Button>().Length>=12,suffix+" treasury opens with policies and navigation");
            Check(treasury.GetComponentsInChildren<Button>().Count(b=>b.transform.Find("Chosen")!=null)==2,suffix+" two policies highlighted");
            yield return Capture("treasury-"+suffix);
            string before=State(),rng=Rng();council.Market();yield return null;Canvas.ForceUpdateCanvases();
            Check(before==State()&&rng==Rng(),suffix+" opening market preserves campaign and RNG");
            var bounds=Bounds(Desk().GetComponent<RectTransform>());
            Check(bounds.width<=Screen.width*.48f && bounds.xMin>=Screen.width*.5f && Inside(new Rect(0,0,Screen.width,Screen.height),bounds),suffix+" market fits right half of screen");
            var bad=new List<string>();foreach(var label in Desk().GetComponentsInChildren<TMP_Text>()){label.ForceMeshUpdate();if(label.isTextOverflowing)bad.Add(label.text);}
            Check(bad.Count==0,suffix+" all market text fits: "+string.Join(" | ",bad));
            Check(Desk().GetComponentsInChildren<TMP_InputField>().Length==3 && !Desk().GetComponentsInChildren<TMP_Text>().Any(t=>t.text.Contains("1,234,567")),suffix+" all resources editable without duplicate treasury");
            var stepPanel=Desk().transform.Find("Market quantity step");
            Check(stepPanel!=null&&stepPanel.GetComponentsInChildren<Button>().Length==3&&new[]{1,10,100}.All(n=>Button("Market step "+n).transform.parent==stepPanel),suffix+" quantity label and all steps share their compact panel");
            Check(Desk().GetComponentsInChildren<TMP_Text>().Any(t=>t.text.StartsWith("Food reserves:")&&!t.text.Contains("Vitality")),suffix+" food horizon");
            Input().text="100"; // Previous fixture spent its last gold and cleared the draft.
            var hint=Button("Market buy iProvisions").GetComponent<CampaignChoiceTooltip>();
            Check(hint!=null && hint.Icon!=null && hint.Hint=="−1%",suffix+" vitality cost on buy");
            hint.OnPointerEnter(null);
            yield return Capture("market-cost-"+suffix);
            hint.OnPointerExit(null);
            Check(GameObject.Find("Market emergency levy")==null && new[]{"iProvisions","iMaterials","iAmmunition"}.All(k=>Button("Market buy "+k).GetComponent<TurnActionButton>()==null),suffix+" purchases spend no turn and the emergency levy is retired");
            yield return Capture("market-"+suffix);
            var merchant=FindObjectsOfType<LocationHotspot>().First(h=>h.name=="Hotspot · Merchant");Check(merchant.Shape.Length>=35,suffix+" merchant silhouette retains fine contour points");merchant.SetHighlighted(true);yield return Capture("market-merchant-outline-"+suffix);merchant.SetHighlighted(false);
            Input().text="2500";Canvas.ForceUpdateCanvases();
            Check(Button("Market buy iProvisions").GetComponentInChildren<TMP_Text>().text.Contains("6,250") &&
                Desk().GetComponentsInChildren<TMP_Text>().Any(t=>t.text.Contains("1,250 gold above base")),suffix+" surcharge visible before purchase");
            Input().text="1";int gold=DailyLifeEvents.I("iMoney"),food=DailyLifeEvents.I("iProvisions"),turn=VariableSingleton.Turn;
            Button("Market buy iProvisions").onClick.Invoke();yield return null;
            Check(DailyLifeEvents.I("iProvisions")==food+1&&DailyLifeEvents.I("iMoney")==gold-2&&MarketPurchaseLimits.Remaining("iProvisions")==MarketPurchaseLimits.ProvisionsPerTurn-1&&VariableSingleton.Turn==turn,suffix+" real quantity-one button buys exact amount without ending month");
            Input().text="13";Button("Market buy iProvisions").onClick.Invoke();yield return null;
            Check(DailyLifeEvents.I("iProvisions")==food+14&&MarketPurchaseLimits.Remaining("iProvisions")==MarketPurchaseLimits.ProvisionsPerTurn-14,suffix+" typed thirteen buys exact amount");
            Input().text=(MarketPurchaseLimits.Remaining("iProvisions")+1).ToString();
            int remaining=MarketPurchaseLimits.Remaining("iProvisions");
            Check(Input().text==remaining.ToString()&&!Button("Market increase iProvisions").interactable,suffix+" stock caps the visible quantity and increase button");
            before=State();Check(!SupplyEconomy.Buy("iProvisions",remaining+1,out _)&&before==State(),suffix+" model rejects an order above stock");
            Check(File.Exists(VariableSingleton.SavePath),suffix+" successful purchase wrote isolated archive");
            Check(SaveGames.Load(VariableSingleton.SavePath,out string error),suffix+" archive reload: "+error);council.Market();yield return null;
            Check(MarketPurchaseLimits.Remaining("iProvisions")==MarketPurchaseLimits.ProvisionsPerTurn-14,suffix+" disk reload preserves shared allowance");
            Button("Market step 1").onClick.Invoke();yield return null;Input().text="13";Button("Market increase iProvisions").onClick.Invoke();Check(Input().text=="14",suffix+" plus-one exact adjustment");
            Button("Market decrease iProvisions").onClick.Invoke();Check(Input().text=="13",suffix+" minus-one exact adjustment");
            Button("Market step 100").onClick.Invoke();yield return null;Button("Market increase iProvisions").onClick.Invoke();Check(Input().text=="113",suffix+" hundred-step adjustment");
            Input().text="";Check(!Button("Market buy iProvisions").interactable,suffix+" empty draft cannot buy");
            Input().text="2147483648";Check(Input().text==MarketPurchaseLimits.Remaining("iProvisions").ToString(),suffix+" large typed quantity capped to stock");
            Input().text="13";yield return Capture("market-after-purchases-"+suffix);
            fixture.turn=VariableSingleton.EffectiveSiegeTurn;
            VariableSingleton.Instance.RestoreValidated(fixture);
            VariableSingleton.SetInt("iShips",NavalState.EnemyShips*2+1);
            council.TreasuryAndGranaries();yield return null;
            yield return Capture("siege-treasury-"+suffix);
            foreach(int index in new[]{10,11,12,13}){
                var cell=FindObjectsOfType<CampaignStatTooltip>().First(t=>t.Index==index);
                cell.OnPointerEnter(null);yield return null;
                var detail=GameObject.Find("Statistic detail").GetComponentInChildren<TMP_Text>();
                detail.ForceMeshUpdate();
                Check(!detail.isTextOverflowing && detail.text.Contains(CampaignStatistics.Header[index].Name),suffix+" support hover "+index);
                if(index>=12)yield return Capture("support-"+index+"-"+suffix);
                cell.OnPointerExit(null);yield return null;
            }
            fixture.turn++;
            VariableSingleton.Instance.RestoreValidated(fixture);
            SiegeTreasury.PlanTax(2);
            council.TreasuryAndGranaries();yield return null;
            yield return Capture("pending-tax-"+suffix);
            VariableSingleton.SetInt("iShips",NavalState.EnemyShips*2+1);
            council.Market();yield return null;
            var fill=Desk().transform.Find("Blockade rim/Blockade track/Blockade fill") as RectTransform;
            Check(fill!=null && fill.anchorMax.x==.5f && SiegeTreasury.DailyImports==50,suffix+" half blockade matches daily imports");
            yield return Capture("siege-market-"+suffix);
            var savedTrade=VariableSingleton.Instance.CaptureState();
            VariableSingleton.SetInt("iFocus",1);
            VariableSingleton.SetInt("iMoney",2500);
            Check(!SiegeTreasury.OpenSmugglingRoute(),"focus required");
            VariableSingleton.SetInt("iFocus",4);
            VariableSingleton.SetInt("iMoney",2499);
            Check(!SiegeTreasury.OpenSmugglingRoute(),"minimum gold");
            VariableSingleton.SetInt("iMoney",2500);
            VariableSingleton.SetInt("iFleet",2);
            VariableSingleton.ChangeBool("bStraitsOpen",true);
            Check(SiegeTreasury.DailyImports==150,"fleet bonus");
            council.Market();yield return null;
            Button("Turkish black market").onClick.Invoke();yield return null;
            Check(CouncilActions.Int("iMoney")==2500,"review free");
            yield return Capture("route-"+suffix);
            GameObject.Find("Open Chrysopolis route").GetComponent<Button>().onClick.Invoke();yield return null;
            Check(CouncilActions.Int("iMoney")==0&&SiegeTreasury.DailyImports==200,"route opened");
            Check(SaveGames.Load(VariableSingleton.SavePath,out string routeError)&&SiegeTreasury.Smuggling,"route reload "+routeError);
            VariableSingleton.SetInt("iMoney",5000);
            Check(!SiegeTreasury.OpenSmugglingRoute()&&CouncilActions.Int("iMoney")==5000,"no double charge");
            VariableSingleton.SetInt("iFocus",1);
            Check(SiegeTreasury.DailyImports==200,"route survives focus change");
            council.Market();yield return null;
            var imports=GameObject.Find("Blockade rim").GetComponent<CampaignChoiceTooltip>();
            Check(imports.Hint.Contains("Chrysopolis")&&imports.Hint.Contains("Black Sea")&&imports.Hint.Contains("200 grain"),"source breakdown");
            imports.OnPointerEnter(null);yield return Capture("sources-"+suffix);imports.OnPointerExit(null);
            VariableSingleton.ChangeBool("bStraitsOpen",false);
            Check(SiegeTreasury.DailyImports==100,"closed straits");
            SiegeTreasury.BuyGrain(SiegeTreasury.Grain);
            SiegeTreasury.Replenish(1,SiegeTreasury.DailyImports);
            Check(SiegeTreasury.Grain==100,"stock credited once");
            VariableSingleton.Instance.RestoreValidated(savedTrade);
            Check(!SiegeTreasury.Smuggling,"restore without route");
            bool levy=size.x==1600;
            var order=levy?SiegeTreasury.Emergency.Levy:SiegeTreasury.Emergency.Seizure;
            VariableSingleton.SetInt("iFocus",levy?2:1);
            VariableSingleton.SetInt("iPopulation",100000);
            Check(SiegeTreasury.Blocked(levy?SiegeTreasury.Emergency.Seizure:SiegeTreasury.Emergency.Levy)!=null,"wrong focus blocked");
            int money=CouncilActions.Int("iMoney"),stock=SiegeTreasury.Grain;
            double stores=SharedProvisions.Stock(SharedProvisions.City);
            float health=VariableSingleton.GetFloatVariable("fHealth");
            var support=Enumerable.Range(0,4).Select(ImperialAudiences.Support).ToArray();
            council.TreasuryAndGranaries();yield return null;
            GameObject.Find("Special actions").GetComponent<Button>().onClick.Invoke();yield return null;
            var choice=GameObject.Find(levy?"Emergency tax levy":"Seize the grain").GetComponent<Button>();
            Check(choice.interactable,"eligible decision available");
            choice.onClick.Invoke();yield return null;
            var confirm=GameObject.Find("Confirm emergency order").GetComponent<Button>();
            Check(confirm.GetComponent<TurnActionButton>()!=null && SiegeTreasury.Uses(order)==0,"review before end-turn commitment");
            yield return Capture("emergency-"+suffix);
            confirm.onClick.Invoke();confirm.onClick.Invoke();yield return null;
            Check(GameObject.Find("Completed order")!=null && SiegeTreasury.Uses(order)==1 && health==VariableSingleton.GetFloatVariable("fHealth"),"ends council once without vitality loss");
            Check(CouncilActions.Int("iMoney")==money+(levy?5000:0) && SiegeTreasury.Grain==(levy?stock:0)
                && SharedProvisions.Stock(SharedProvisions.City)==stores+(levy?0:stock*3/5),"exact emergency receipts");
            int[] penalties=levy?new[]{0,3,10,5}:new[]{0,0,20,0};
            Check(Enumerable.Range(0,4).All(j=>Mathf.Abs(support[j]-ImperialAudiences.Support(j)-penalties[j])<.001f),"only intended factions affected");
            Check(SaveGames.Load(VariableSingleton.SavePath,out string loadError) && SiegeTreasury.Uses(order)==1 && !SiegeTreasury.CarryOut(order,out _),"saved cooldown blocks repetition "+loadError);
            var after=VariableSingleton.Instance.CaptureState();
            int start=after.turn;
            if(!levy){
                VariableSingleton.SetInt("iShips",NavalState.EnemyShips);
                after=VariableSingleton.Instance.CaptureState();
                int total=0;
                for(int day=0;day<14;day++){
                    after.turn=start+day;VariableSingleton.Instance.RestoreValidated(after);
                    total+=SiegeTreasury.DailyImports;
                }
                after.turn=start+14;VariableSingleton.Instance.RestoreValidated(after);
                Check(total==175 && SiegeTreasury.DailyImports==25,"14 contested days halve arrivals then recover");
            }
            after.turn=start+29;VariableSingleton.Instance.RestoreValidated(after);
            SiegeTreasury.Replenish(30,50);
            Check(SiegeTreasury.Blocked(order)!=null,"day 29 locked");
            after.turn=start+30;VariableSingleton.Instance.RestoreValidated(after);
            SiegeTreasury.Replenish(30,50);
            Check((!levy||SiegeTreasury.LevyGold==3750) && SiegeTreasury.CarryOut(order,out _),"second order after thirty days");
            after=VariableSingleton.Instance.CaptureState();after.turn+=30;VariableSingleton.Instance.RestoreValidated(after);
            SiegeTreasury.Replenish(30,50);
            Check(!SiegeTreasury.CarryOut(order,out _),"third use rejected");
            FindObjectOfType<RestUI>().gameObject.SetActive(false);
            FindObjectOfType<ManagerUI>(true).gameObject.SetActive(true);
            council.Hide();
        }
    }
    IEnumerator Capture(string name)
    {
        yield return new WaitForSecondsRealtime(.15f);Canvas.ForceUpdateCanvases();
        var go=new GameObject("Market capture camera",typeof(Camera));var camera=go.GetComponent<Camera>();
        camera.orthographic=true;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=ImperialTheme.Navy;camera.nearClipPlane=.1f;camera.farClipPlane=100;
        var canvases=FindObjectsOfType<Canvas>().Where(c=>c.isRootCanvas).ToArray();var modes=canvases.Select(c=>c.renderMode).ToArray();var cameras=canvases.Select(c=>c.worldCamera).ToArray();var distances=canvases.Select(c=>c.planeDistance).ToArray();
        var target=RenderTexture.GetTemporary(Screen.width,Screen.height,24);var previous=RenderTexture.active;Texture2D shot=null;
        try{camera.targetTexture=target;foreach(var canvas in canvases){canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=10;}
            Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=target;shot=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);shot.ReadPixels(new Rect(0,0,target.width,target.height),0,0);shot.Apply();File.WriteAllBytes(Path.Combine(output,name+".png"),shot.EncodeToPNG());
        }finally{RenderTexture.active=previous;for(int i=0;i<canvases.Length;i++){canvases[i].renderMode=modes[i];canvases[i].worldCamera=cameras[i];canvases[i].planeDistance=distances[i];}camera.targetTexture=null;RenderTexture.ReleaseTemporary(target);if(shot!=null)Destroy(shot);Destroy(go);Canvas.ForceUpdateCanvases();}
    }
}
#endif
