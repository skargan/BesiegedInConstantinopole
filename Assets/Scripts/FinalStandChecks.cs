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
        Debug.Log(DiplomacyMechanicsChecks.Run());
        var folder=Path.Combine(Application.dataPath,"../BreachSamples");
        if(Directory.Exists(folder)){
            foreach(int policy in new[]{0,1,2}){
                int wins=0,martyrs=0,runs=0;
                foreach(string file in Directory.GetFiles(folder,"*.json")){
                    game.RestoreValidated(JsonUtility.FromJson<VariableSingleton.CampaignSave>(File.ReadAllText(file)));
                    game.EnduringWall.Restore("InnerWall",true);
                    FinalStand.Begin();
                    for(int j=0;j<40&&FinalStand.Active;j++){
                        int pick=0;
                        if(FinalStand.Mode==1)pick=FinalStand.Stage==1?0:policy==0?6:FinalStand.Order(3)!=null?3:2;
                        if(FinalStand.Mode==0&&FinalStand.Stage==3&&policy>0)pick=1;
                        if(FinalStand.Mode==0&&FinalStand.Stage==1&&policy==2&&FinalStand.Order(1)!=null)pick=1;
                        if(!FinalStand.Resolve(FinalStand.Stage,FinalStand.Order(pick)!=null?pick:6))throw new Exception("sample order");
                    }
                    if(FinalStand.Active)throw new Exception("unfinished sample");
                    if(FinalStand.Won)wins++;
                    if(FinalStand.Stage==5)martyrs++;
                    runs++;
                }
                Debug.Log($"BREACH SAMPLE policy={policy} runs={runs} wins={wins} martyrs={martyrs}");
            }
        }
        Action fixture=()=>{
            game.RestoreValidated(baseline);game.EnduringWall.Restore("InnerWall",true);
            foreach(string key in new[]{"iBalkans","iBazouks","iJanissaries","iOttLightCavalry"})VariableSingleton.SetInt(key,300);
            VariableSingleton.SetInt("iInfantry",8000);
            VariableSingleton.SetInt("iCannons",2);VariableSingleton.SetInt("iAmmunition",3);
        };
        foreach(string name in new[]{"breach","reserve","standard","fallen","mourning","endures"})
            Check(Resources.Load<Texture2D>("UI/Endings/stand-"+name)!=null,"player contains "+name);
        fixture();
        Check(Relief.Offer(0,1)==null&&Relief.Offer(0,2)==null&&Relief.Offer(1,2).Ships==10&&Relief.Offer(6,2).Ships==4&&Relief.Offer(3,1).Values[5]==1500,"court identities");
        Check(Relief.Cost(1)==1000,"letter cost");
        VariableSingleton.SetInt("iDiplomacyEnvoy_1",2);
        Relief.Dispatch(1,1,false);CountryDiplomacy.Refused(1);
        CountryDiplomacy.Advance(VariableSingleton.GetDate().AddDays(14));
        Check(Relief.Cost(1)==250&&CountryDiplomacy.RenewalDays(1,false)==1&&Relief.Reason(1,2)!=null,"resident renewal day 14");
        CountryDiplomacy.Advance(VariableSingleton.GetDate().AddDays(15));
        Check(CountryDiplomacy.RenewalReady(1,false),"resident renewal day 15");
        VariableSingleton.SetInt("iTurkShips",50);VariableSingleton.SetInt("iShips",10);
        Relief.Dispatch(1,2,true);
        Check(Relief.Assign(1,out _)&&Relief.Escorting,"assign escort");
        var convoy=game.CaptureState();game.RestoreValidated(convoy);
        var log=new System.Text.StringBuilder();
        Check(Relief.Escorting&&Relief.Approach(1,log,0)&&NavalState.EnemyShips==48&&DailyLifeEvents.I("iShips")==8,"saved escort trades two ships");
        CouncilActions.AdvanceAid(80);CouncilActions.AdvanceAid(80);
        Check(Relief.State(1)==2&&DailyLifeEvents.I("iShips")==18&&Relief.Reason(1,1)!=null,"one delivery spends both offers");
        Relief.Dispatch(8,2,true);
        Check(!Relief.Approach(8,log,11)&&NavalState.EnemyShips==45&&Relief.State(8)==4,"lost convoy trades 1 to 1");
        VariableSingleton.ChangeBool("bStraitsOpen",false);
        Check(Relief.Closed(13)&&!Relief.Closed(8),"Black Sea passage");
        fixture();
        VariableSingleton.SetInt("iShips",10);VariableSingleton.SetInt("iTurkShips",10);
        Relief.Dispatch(8,2,true);
        Check(MercenaryContracts.PatrolRisk==6&&!Relief.Approach(8,log,0)&&Relief.State(8)==1&&!Relief.Eligible(8),"contested patrol evasion");
        var delayed=game.CaptureState();game.RestoreValidated(delayed);
        Check(Relief.Approach(8,log,5)&&NavalState.EnemyShips==10,"delay cannot reroll patrol after restore");
        Relief.Dispatch(13,2,true);VariableSingleton.ChangeBool("bStraitsOpen",false);
        CouncilActions.AdvanceAid(200);
        Check(Relief.State(13)==1&&DailyLifeEvents.I("iAidDays13")==CouncilActions.Allies[13].Days,"passage closes in transit");
        VariableSingleton.ChangeBool("bStraitsOpen",true);VariableSingleton.SetInt("iTurkShips",0);
        CouncilActions.AdvanceAid(200);
        Check(Relief.State(13)==2&&Relief.Reason(13,1)!=null,"passage resumes exactly once");
        VariableSingleton.SetInt("iDiplomacyEnvoy_13",2);
        CountryDiplomacy.ChangeGoodwill(13,100);
        CountryDiplomacy.SetAttitude(13,CountryDiplomacy.AttitudeLevel.Friendly);
        Check(CountryDiplomacy.WarReason(13)==null&&ProvincialWar.Rules.Allies.Any(x=>x.Id=="poland_lithuania"),"war independent of delivered expedition");
        int today=TrainingPool.Day(VariableSingleton.GetDate());
        NavalState.CommissionEnemyShip();
        Check(!NavalState.CanCommission&&ProvincialWar.I("ShipDue")==today+60,"one ship ordered for day 60");
        ProvincialWar.Put("NavalMonth",today);VariableSingleton.SetInt("iNavalLastDay",today-1);
        NavalState.CompleteDay();NavalState.CompleteDay();
        Check(NavalState.EnemyShips==1&&ProvincialWar.I("NavalMonth")==TrainingPool.Day(VariableSingleton.GetDate().AddMonths(1)),"one monthly ship, no duplicate daily tick");
        fixture();VariableSingleton.SetInt("iKjoldState",1);VariableSingleton.SetInt("iCommander",200);
        FinalStand.Begin();
        Check(FinalStand.Resolve(1,1)&&FinalStand.Mode==3&&DailyLifeEvents.I("iCommander")==-1,"gate sacrifice removes command");
        var mid=game.CaptureState();FinalStand.Resolve(1,0);game.RestoreValidated(mid);
        Check(FinalStand.Mode==3&&FinalStand.Description.Contains("front of you"),"report survives restore");
        FinalStand.Resolve(1,0);
        VariableSingleton.SetInt("iFocus",1);
        Check(FinalStand.Resolve(1,3)&&DailyLifeEvents.I("iFinalStandCitizens")>0,"citizens join");
        Check(FinalStand.Resolve(2,1)&&DailyLifeEvents.I("iFinalStandDamage")==3,"fire leaves ruins");
        if(FinalStand.Mode==3)FinalStand.Resolve(2,0);
        Check(FinalStand.Resolve(2,4)&&FinalStand.Stage==3,"second civic decision");
        fixture();VariableSingleton.SetInt("iKjoldState",1);VariableSingleton.SetInt("iShips",10);FinalStand.Begin();
        Check(FinalStand.Resolve(1,2)&&FinalStand.Resolve(1,9)&&!FinalStand.Active&&!FinalStand.Won&&DailyLifeEvents.I("iFinalStandConsent")==1,"Kjeld accepts, flight ends campaign");
        fixture();foreach(string k in MedicalRecovery.Units)VariableSingleton.SetInt(k,0);
        VariableSingleton.SetInt("iMedicalPatient0_1",8);FinalStand.Begin();FinalStand.Resolve(1,0);FinalStand.Resolve(1,0);
        Check(FinalStand.Stage==4&&MedicalRecovery.CountFor("iInfantry")==0,"defeat settles wounded garrison");
        fixture();
        VariableSingleton.SetInt("iFinalStandStage",4);
        VariableSingleton.SetInt("iFinalStandLastWave",3);
        VariableSingleton.SetInt("iFinalStandChurch",1);
        VariableSingleton.SetInt("iFinalStandEscaped",100);
        VariableSingleton.SetInt("iFinalStandSailed",1);
        VariableSingleton.SetInt("iMoney",5000);
        VariableSingleton.SetInt("iKjoldState",1);
        VariableSingleton.SetInt("iGennadiosPresent",1);
        VariableSingleton.ChangeBool(CourtRoster.Keys[2],true);
        VariableSingleton.ChangeBool(CourtRoster.Keys[7],true);
        VariableSingleton.ChangeBool(CourtRoster.Keys[6],true);
        string scenes=string.Join("\n\n",FinalStand.WitnessScenes());
        Check(scenes.Contains("The estimate proved somewhat conservative."),"Grant keeps his promise");
        VariableSingleton.SetInt("iFinalStandLastWave",1);
        Check(!FinalStand.WitnessScenes().Any(x=>x.Contains("The Measure of a Man")),"no two-hour dispatch in an immediate collapse");
        VariableSingleton.SetInt("iFinalStandLastWave",3);
        VariableSingleton.ChangeBool(CourtRoster.Keys[6],false);
        Check(!FinalStand.WitnessScenes().Any(x=>x.Contains("The Measure of a Man")),"absent Grant excluded");
        VariableSingleton.ChangeBool(CourtRoster.Keys[6],true);
        Check(scenes.Contains("last account in blood.")&&scenes.Contains("apostolic Church.”")&&scenes.Contains("He was quite alone.")&&scenes.EndsWith("The Romans have not."),"conditional court farewells");
        Check(string.Join("\n\n",FinalStand.WitnessScenes())==scenes&&DailyLifeEvents.I("iMoney")==5000,"reading an epilogue is repeatable");
        VariableSingleton.SetInt("iFinalStandFate200",2);
        VariableSingleton.SetInt("iFinalStandChurch",0);
        VariableSingleton.SetInt("iFinalStandSailed",0);
        VariableSingleton.SetInt("iGennadiosPresent",0);
        Check(!FinalStand.WitnessScenes().Any(x=>x.Contains("The Last Varangian")||x.Contains("The Last Roman")||x.Contains("The Last Account")||x.Contains("That They All May Be One")),"no contradictory witnesses");
        VariableSingleton.SetInt("iGennadiosPresent",1);
        VariableSingleton.SetInt("iFinalStandStage",6);
        Check(FinalStand.WitnessScenes().Count==0,"victory excludes conquest");
        fixture();
        VariableSingleton.ChangePercentFloat("fSultanRage",.51f-VariableSingleton.GetFloatVariable("fSultanRage"));
        Check(SultanNegotiations.Compromised&&!SultanNegotiations.Available(1)&&SultanNegotiations.Available(2),"limited contact");
        float noble=VariableSingleton.GetFloatVariable("fNobleRep");
        Check(SultanNegotiations.Act(0,out _)&&!SultanNegotiations.Available(0)&&Mathf.Abs(VariableSingleton.GetFloatVariable("fNobleRep")-noble+.01f)<.0001f,"request cooldown and nobility");
        Check(SultanNegotiations.Act(5,out _)&&!SultanNegotiations.Available(5),"demand cooldown");
        VariableSingleton.ChangePercentFloat("fSultanRage",1);
        int todayTerms=TrainingPool.Day(VariableSingleton.GetDate());
        VariableSingleton.SetInt("iSultanVisit5",todayTerms-29);
        Check(!SultanNegotiations.Available(5),"demand day 29");
        VariableSingleton.SetInt("iSultanVisit5",todayTerms-30);
        Check(SultanNegotiations.Available(5),"demand day 30");
        int volunteers=OttomanFormations.Count(1),azabs=OttomanFormations.Count(2),pool=DailyLifeEvents.I("iBazouks");
        SultanNegotiations.BreakCustoms();SultanNegotiations.BreakCustoms();
        Check(SultanNegotiations.Broken&&!SurrenderTerms.Valid&&Enumerable.Range(0,7).All(x=>!SultanNegotiations.Available(x))&&!SultanGifts.Send(0,out _),"all contact closed");
        int losses=DailyLifeEvents.I("iEnvoyLoss");
        Check(losses>0&&volunteers-OttomanFormations.Count(1)==losses&&pool-DailyLifeEvents.I("iBazouks")==losses&&azabs==OttomanFormations.Count(2),"volunteer losses reconcile");
        fixture();
        Check(!SultanNegotiations.Broken&&SultanNegotiations.Available(5),"restoring earlier save clears diplomatic restrictions");
        var legacy=OttomanFormations.All.ToDictionary(x=>x.Key,x=>0);
        legacy["iOttUnitHouseHorse"]=50;legacy["iOttUnitAkinci"]=7;legacy["iOttUnitMiner"]=4;legacy["iOttUnitVoynuk"]=6;
        OttomanFormations.Initialize(legacy,true);OttomanFormations.Initialize(legacy,true);
        Check(legacy["iOttUnitTimariot"]==57&&legacy["iOttUnitAzab"]==10&&OttomanFormations.All.Sum(f=>legacy[f.Key])==67,"retired counters migrate once plus readiness flag");
        VariableSingleton.SetInt("iKjoldState",1);
        VariableSingleton.SetInt("iFinalStandStage",3);
        int seed=1;
        while(new System.Random(seed+104729+37).Next(100)>=45)seed++;
        VariableSingleton.SetInt("iFinalStandSeed",seed);
        Check(FinalStand.Resolve(3,0)&&FinalStand.Mode==4&&FinalStand.Resolve(3,3)&&FinalStand.Mode==6,"fatal charge transfers command");
        var succession=game.CaptureState();game.RestoreValidated(succession);
        Check(FinalStand.Mode==6&&DailyLifeEvents.I("iFinalStandSuccessor")>0,"successor survives reload");
        for(int i=0;i<40&&FinalStand.Active;i++)FinalStand.Resolve(3,0);
        Check(FinalStand.Stage==5&&DailyLifeEvents.I("iFinalStandStance")==3,"posthumous victory preserves the final order");
        fixture();CampaignHUD.Instance.CheckEnding();
        int orders=0;
        for(int j=0;j<40&&FinalStand.Active;j++){
            var panel=GameObject.Find("Final stand wave "+FinalStand.Stage+" mode "+FinalStand.Mode);
            Check(panel!=null && panel.GetComponentInChildren<RawImage>().texture!=null,"illustrated screen "+FinalStand.Screen);
            int choice=FinalStand.Mode==1&&FinalStand.Stage==2?6:0;
            if(FinalStand.Mode!=3)orders++;
            panel.GetComponentsInChildren<Button>().First(b=>b.name==FinalStand.Order(choice)).onClick.Invoke();
        }
        Check(orders>=6&&FinalStand.Stage==6&&CampaignHUD.Instance.HasEnded&&SaveGames.Terminal,"repeated UI orders reach living Emperor ending");
        Check(SaveGames.Read(VariableSingleton.SavePath).phase=="ended","terminal checkpoint recorded");
    }
}
#endif
