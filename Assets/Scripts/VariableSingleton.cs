using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;
using Yarn.Unity;
using System.Collections;
using System.Globalization;

[DefaultExecutionOrder(-1000)]
public class VariableSingleton : MonoBehaviour
{
    static private VariableSingleton _instance;
    static public VariableSingleton Instance => _instance;


    static int turn = 0;
    static public int Turn
    {
        get => turn;
        private set => turn = value;
    }
    public static string ArrivalNotice="";
    public List<TrainingPool.Order> TrainingOrders = new List<TrainingPool.Order>();
    static public int IncrementTurn()
    {
        var previousDate=GetDate();
        MonasticResearch.Ensure();
        CountryDiplomacy.Ensure();
        if(DailyLifeEvents.I("iMedicalLastDay")==0)SetInt("iMedicalLastDay",TrainingPool.Day(previousDate));
        bool completedSiegeDay=HasSiegeStarted();
        int grainImports=SiegeTreasury.DailyImports;
        EspionageSystem.AdvanceTurn();
        turn++;
        if (Instance.overrideTurn > -1) { turn = Instance.overrideTurn; Instance.overrideTurn = -1; }
        if (PreparationCampaign.Active && previousDate < PreparationCampaign.RumeliOperational
            && GetDate() >= PreparationCampaign.RumeliOperational && MapLandmarks.Outcome <= 1)
            ChangeBool("bStraitsOpen", false);
        if(CompletedSiegeDays>0 && TechnologySystem.Has("RomanTaxation"))
        {
            int income=PopulationAccounting.Tax(); ChangeInt("iMoney",income);
            ArrivalNotice="Imperial Tax Rolls: +"+income.ToString("N0")+" gold. Treasury now "+GetIntVariable("iMoney").ToString("N0")+".\n\n";
        }
        else ArrivalNotice="";
        SiegeTreasury.Replenish(Math.Max(0,(GetDate()-previousDate).Days),grainImports);
        ArrivalNotice+=ImperialAudiences.InspectionNews();
        ArrivalNotice+=ProvinceCampaign.TakeDeliveryReport();
        if(completedSiegeDay) { ChangePercentFloat("fSultanRage",-.01f); ArrivalNotice+=SupplyEconomy.CompleteDay(); ArrivalNotice+=SiegeTreasury.CompleteTaxDay(CompletedSiegeDays); NavalState.CompleteDay(); ArrivalNotice+=FleetOperations.CompleteDay(); }
        if(CompletedSiegeDays>0 && GetIntVariable("iIncome")>0) {int income=GetIntVariable("iIncome");ChangeInt("iMoney",income);ArrivalNotice+="Merchant levy: +"+income+" gold.\n\n";}
        ArrivalNotice+=CampaignPersonnelCalendar.Advance(previousDate,GetDate());
        if(completedSiegeDay){CourtIntrigue.CompleteSiegeDay();ArrivalNotice+=DefencePosture.Advance();}
        ArrivalNotice+=ProvinceCampaign.Advance(GetDate());
        ArrivalNotice+=CouncilActions.AdvanceAid(Math.Max(0,(GetDate()-previousDate).Days));
        ArrivalNotice+=TroopTraining.Complete(GetDate());
        ArrivalNotice+=PreparationCampaign.Advance();
        Achievements.CheckCampaign();
        return turn;
    }
    public int overrideTurn = -1;

    [SerializeField] int turnsToSiege;

    public static int StartLevel;
    public static bool? WinterRequested;
    internal static bool BardRequested;
    public static bool QuickStartRequested;
    public static string PreparationPresetPath => Path.Combine(SaveGames.Root,"preparation-preset-v1.json");
    public static bool HasPreparationPreset => File.Exists(PreparationPresetPath);
    public static int EffectiveSiegeTurn => PreparationCampaign.Active?PreparationCampaign.SiegeTurn:_instance.turnsToSiege;
    public static int CompletedSiegeDays => _instance == null ? 0 : Mathf.Max(0, turn - EffectiveSiegeTurn);
    [YarnFunction("GetPopulation")]
    public static string PopulationInPeople() => PopulationAccounting.People.ToString("N0", CultureInfo.InvariantCulture);

    public static bool HasSiegeStarted() => turn >= EffectiveSiegeTurn;

    public static int SiegeDay => _instance == null ? 0 : Mathf.Max(0, turn - EffectiveSiegeTurn + 1);

    static DateTime siegeStart = new(1453, 4, 6);
    static public DateTime GetDate()
    {
        if(PreparationCampaign.Active)return PreparationCampaign.Date(turn);
        if (turn < _instance.turnsToSiege)
        {
            return siegeStart - new TimeSpan((_instance.turnsToSiege - turn) * 7, 0, 0, 0);
        }
        else
        {
            return siegeStart + new TimeSpan(turn - EffectiveSiegeTurn, 0, 0, 0);
        }
    }

    [SerializeField] public RecruitmentData[] RecruitmentPricelist;

    [SerializeField] public WallData EnduringWall = new WallData("OuterWall");
    public void Abandon() => EnduringWall.Abandon();

    /*******************
     * YARN VARIABLES */

    static Dictionary<string, bool> bDict = new Dictionary<string, bool>();
    static Dictionary<string, int> iDict = new Dictionary<string, int>();
    static Dictionary<string, float> fDict = new Dictionary<string, float>();
        
    [YarnFunction("GetBool")]
    static public bool GetBoolVariable(string varName)
    {
        return bDict[varName];
    }


    [YarnFunction("GetInt")]
    static public int GetIntVariable(string varName)
    {
        int pool=Array.IndexOf(OttomanFormations.Pools,varName);
        if(varName=="iSerbianService")return OttomanFormations.Count(9);
        if(pool>=0 && iDict.ContainsKey(OttomanFormations.All[0].Key))return OttomanFormations.PoolTotal(iDict,pool);
        return iDict[varName];
    }


    [YarnFunction("GetFloat")]
    static public float GetFloatVariable(string varName)
    {
        if (varName == "fGalataRep" && PreparationCampaign.GalataState == 2) return GetIntVariable("iLoyalty0") / 100f;
        return fDict[varName];
    }

    [YarnFunction("GetPercent")]
    static public string GetPercentFloat(string varName)
    {
        return Mathf.RoundToInt(100 * GetFloatVariable(varName)).ToString() + "%";
    }

    [YarnCommand("SetInt")]
    static  public void SetInt(string varName, int newValue) 
    {
        int pool=Array.IndexOf(OttomanFormations.Pools,varName);
        if(pool>=0 && iDict.ContainsKey(OttomanFormations.All[0].Key)){OttomanFormations.SetPool(iDict,pool,newValue);return;}
        SharedProvisions.ClearFraction(varName);
        iDict[varName] = varName=="iCampAlert"?EspionageSystem.ClampAlert(newValue):newValue;
        if(varName=="iReligion")CountryDiplomacy.SynchronisePolicy();
        if(varName=="iHealers"&&DailyLifeEvents.I("iMonasticVersion")>0)MonasticResearch.ValidateAllocation();
        if(varName=="iGrandCannon" || varName=="iAdventurerArrived" || varName=="iShahStatus")Achievements.CheckCampaign();
    }


    [YarnCommand("Change")]
    static public void Change(string varName, string value = "1")
    {
        float Value = value.Equals("true", StringComparison.OrdinalIgnoreCase) ? 1 :
            value.Equals("false", StringComparison.OrdinalIgnoreCase) ? 0 :
            float.Parse(value, CultureInfo.InvariantCulture);
        switch (varName[0])
        {
            case 'b':
                {
                    ChangeBool(varName, Value!=0 ? true : false);
                    break;
                }

            case 'i':
                {
                    ChangeInt(varName, Mathf.RoundToInt(Value));
                    break;
                }

            case 'f':
                {
                    ChangeFloat(varName, Value);
                    break;
                }
        }
    }

    [YarnCommand("RndChange")]
    static public void RndChange(string varName, float min, float max)
    {
        if (varName[0] == 'i') ChangeInt(varName, (int)min, (int)max);
        else if (varName[0] == 'f') ChangeFloat(varName, min, max);
    }


    static public void ChangeBool(string varName, bool newValue)
    {
        if(varName=="bCharNomad3" && newValue && DailyLifeEvents.I("iTurkPolicy")==1)return;
        if(varName=="bGoldenHornChain"&&newValue&&DailyLifeEvents.I("iPortBroken")>0)return;
        bDict[varName] = newValue;
        if(varName=="bGoldenHornChain"&&!newValue)Horn.Merge();
        CourtRoster.Record(varName,newValue);
        Achievements.CheckCampaign();
    }

    static public void ChangeInt(string varName, int delta)
    {
        if(varName==SharedProvisions.City||varName==SharedProvisions.Camp){SharedProvisions.Add(varName,delta);return;}
        if(Array.IndexOf(OttomanFormations.Pools,varName)>=0){
            int before=GetIntVariable(varName);
            Achievements.TroopLoss(varName,Math.Min(before,Math.Max(0,-delta)));
            SetInt(varName,before+delta);return;
        }
        var formation=delta<0&&varName.StartsWith("iOttUnit")?Array.Find(OttomanFormations.All,x=>x.Key==varName):null;
        if(formation!=null&&formation.Pool>=0)Achievements.TroopLoss(OttomanFormations.Pools[formation.Pool],Math.Min(iDict[varName],-delta));
        RecruitmentLogistics.RecordLoss(varName,Math.Min(iDict[varName],Math.Max(0,-delta)));
        if (iDict[varName] + delta < 0)
        {
            iDict[varName] = 0;
        }
        else
        {
            iDict[varName] += delta;
        }
        if(varName=="iCampAlert")iDict[varName]=EspionageSystem.ClampAlert(iDict[varName]);
        if(varName=="iReligion")CountryDiplomacy.SynchronisePolicy();
        if(varName=="iHealers"&&DailyLifeEvents.I("iMonasticVersion")>0)MonasticResearch.ValidateAllocation();
    }

    static public void ChangeInt(string varName, int min, int max)
    {
        ChangeInt(varName, UnityEngine.Random.Range(Math.Min(min, max), Math.Max(min, max) + 1));
    }

    static public void ChangeFloat(string varName, float delta)
    {
        if (varName == "fGalataRep" && PreparationCampaign.GalataState == 2)
        {
            PreparationCampaign.Loyalty(0, Mathf.RoundToInt(delta * 100));
            return;
        }
        // Equipment quality is a lethality multiplier; other campaign floats are fractions.
        if (delta > 0 && WallRepairRules.Dismantled(varName)) return;
        float value=fDict[varName]+delta;
        if(delta<0 && varName.EndsWith("Wall",StringComparison.Ordinal) && IsInitialized && HasSiegeStarted() && varName=="f"+Instance.EnduringWall.GetCodeName()){
            int loss=Mathf.RoundToInt(Mathf.Min(-delta,Mathf.Max(0,fDict[varName]))*100);
            if(loss>0){
                SetInt("iCouncilDamage",Mathf.Min(300,DailyLifeEvents.I("iCouncilDamage")+loss));
                SetInt("iCouncilImpact",SiegeDay);
                SetInt("iCouncilSeverity",loss);
            }
        }
        Achievements.WallChanged(varName,fDict[varName],Mathf.Clamp01(value));
        fDict[varName]=varName.EndsWith("Quality")?Mathf.Max(0,value):Mathf.Clamp01(value);
    }

    [YarnCommand("ChangeFraction")]
    static public void ChangePercentFloat(string varName, float delta) 
    {
        if (delta > 0 && WallRepairRules.Dismantled(varName)) return;
        if (varName != "fGalataRep" && fDict[varName] + delta > 1)
        {
            Achievements.WallChanged(varName,fDict[varName],1);
            fDict[varName] = 1;
        }
        else ChangeFloat(varName, delta);
    }

    static public void ChangeFloat(string varName, float min, float max)
    {
        ChangeFloat(varName, UnityEngine.Random.Range(Math.Min(min, max), Math.Max(min, max)));
    }


    /*[SerializeField] List<float> 


    [YarnCommand("UpgradeArmy")]
    static public void UpgradeArmyQuality(string armyType, int grades = 1) 
    { 
        
    }*/

    /*************************
     *VARIABLE INITIALISATION*/

    public static int LastCheckpointTurn = -1;
    public static bool ContinueRequested;
    public static bool IsInitialized { get; private set; }
#if UNITY_EDITOR || DEVELOPMENT_BUILD
    public static string TestSavePath;
#endif
    public static string SavePath
    {
        get
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (!string.IsNullOrEmpty(TestSavePath)) return TestSavePath;
#endif
            return SaveGames.CurrentPath;
        }
    }

    // Ignore obsolete faction state without rewriting civic relationships or past outcomes.
    private void NeutraliseRetiredFactions()
    {
        foreach(string key in new List<string>(iDict.Keys))
            if(key.StartsWith("iPol") || key.StartsWith("iBloc") || key.StartsWith("iAllegiance") || key=="iBanishmentUsed") iDict[key]=0;
    }

    private void InitializeVariables()
    {
        DecisionJournal.Entries.Clear();
        ArrivalNotice="";
        TrainingOrders.Clear();
        bDict.Clear();
        iDict.Clear();
        fDict.Clear();
        turn = 0;
        LastCheckpointTurn = -1;
        EnduringWall = new WallData("OuterWall");
        var data = Resources.Load<TextAsset>("Constantinopole_System_Variables");
        if (data == null) throw new InvalidOperationException("Starting campaign data is missing.");
        foreach (string row in data.text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
        {
            string[] cells = row.Split(',');
            if (cells.Length != 2) throw new FormatException("Invalid campaign data: " + row);
            string key = cells[0].Trim();
            string value = cells[1].Trim();
            switch (key[0])
            {
                case 'b': bDict[key] = bool.Parse(value); break;
                case 'i': iDict[key] = int.Parse(value, CultureInfo.InvariantCulture); break;
                case 'f': fDict[key] = float.Parse(value, CultureInfo.InvariantCulture); break;
            }
        }
        NeutraliseRetiredFactions();
        PreparationCampaign.InitializeDefaults();
        OttomanFormations.Initialize(iDict,false);
        foreach(string key in new[]{"iTurkConfiscatedGold","iTurkishBattalionCreated","iTurkScreeningIntercepted"}) iDict[key]=0;
        DefencePosture.Initialise();
        IsInitialized = true;
        SharedProvisions.Ensure();
        OttomanDirector.Ensure();
        Achievements.BeginCampaign();
        RecruitmentLogistics.BeginCampaign();
        SharedProvisions.ResetForRestore();
        MedicalRecovery.ResetForRestore();
        FinalStand.Reset();
        MonasticResearch.BeginCampaign();
        SpecialistPersonnel.ResetForRestore();
        SpecialistPersonnel.EnsureInitialized();
        CountryDiplomacy.BeginCampaign();
        MehmedAssassination.ResetForRestore();
        PalaceAdministration.Baseline();
    }

    /*********************
     * STORY INDEX */

    [SerializeField] List<int> possibleStory = new List<int>() {0, 1, 2, 3};
    [SerializeField] List<int> possibleRandom = new List<int>();

    public bool StoryScheduled()
    {
        return PreparationCampaign.Active ? PreparationCampaign.FixedNode(turn)!=null : possibleStory.Contains(turn);
    }

    public int RandomEventID()
    {
        var candidates = (possibleRandom.Count == 0 ? Enumerable.Range(0,23).ToList() : possibleRandom).Concat(new[]{23}).Distinct().Where(RecurringEvents.Eligible).ToList();
        return candidates.Count==0 ? -1 : candidates[UnityEngine.Random.Range(0,candidates.Count)];
    }

    [YarnCommand("AddEvent")]
    public void AddPossibleEvent(string eventList, int eventId)
    {
        switch (eventList) 
        {
            case "story":
                if (!possibleStory.Contains(eventId))
                {
                    possibleStory.Add(eventId);
                }
                break;

            case "random":
                if (!possibleRandom.Contains(eventId))
                {
                    possibleRandom.Add(eventId);
                }
                break;
        }
    }

    [YarnCommand("RemoveEvent")]
    public void RemovePossibleEvent(string eventList, int eventId)
    {
        switch (eventList)
        {
            case "story":
                if (possibleStory.Contains(eventId))
                {
                    possibleStory.Remove(eventId);
                }
                break;

            case "random":
                if (possibleRandom.Contains(eventId))
                {
                    possibleRandom.Remove(eventId);
                }
                break;
        }
    }


    /****************
     * SAVE SERVICE */
    [Serializable] public class BoolValue { public string key; public bool value; }
    [Serializable] public class IntValue { public string key; public int value; }
    [Serializable] public class FloatValue { public string key; public float value; }
    [Serializable] public class CampaignSave
    {
        public int version = 2;
        public List<DecisionJournal.Entry> journal = new List<DecisionJournal.Entry>();
        public List<TrainingPool.Order> training = new List<TrainingPool.Order>();
        public int turn;
        public string wall;
        public bool cityLost;
        public UnityEngine.Random.State randomState;
        public List<int> story;
        public List<int> randomEvents;
        public List<BoolValue> bools = new List<BoolValue>();
        public List<IntValue> ints = new List<IntValue>();
        public List<FloatValue> floats = new List<FloatValue>();
    }

    public static bool HasSave(){try {return SaveGames.LatestPath()!=null;}catch(Exception){return false;}}

    // Checkpoints are made at the start of management, never halfway through an event.
    public CampaignSave CaptureState()
    {
        var data = new CampaignSave {
            turn = turn, wall = EnduringWall.GetCodeName(), cityLost = EnduringWall.CityLost,
            randomState = UnityEngine.Random.state,
            story = new List<int>(possibleStory), randomEvents = new List<int>(possibleRandom)
        };
        data.journal=DecisionJournal.Copy();
        foreach(var order in TrainingOrders) data.training.Add(order.Copy());
        foreach (var pair in bDict) data.bools.Add(new BoolValue { key = pair.Key, value = pair.Value });
        if(iDict.ContainsKey(OttomanFormations.All[0].Key))foreach(string key in OttomanFormations.Pools)data.ints.Add(new IntValue{key=key,value=GetIntVariable(key)});
        foreach (var pair in iDict) data.ints.Add(new IntValue { key = pair.Key, value = pair.Value });
        foreach (var pair in fDict) data.floats.Add(new FloatValue { key = pair.Key, value = pair.Value });
        return data;
    }

    public string Save(){
        if(!SaveGames.Checkpoint())return "";
        string json=JsonUtility.ToJson(CaptureState(),true);
        if(turn==EffectiveSiegeTurn)SaveGames.AtomicWrite(PreparationPresetPath,json);
        return json;
    }
    public void Load(){string path=SaveGames.RequestedFile??SaveGames.LatestPath();if(path!=null)SaveGames.Load(path,out var error);}
    public void RestoreValidated(CampaignSave data){RestoreState(data);}
    internal static int CouncilValue(string key)=>iDict.TryGetValue(key,out var value)?value:0;
    internal static int CouncilLoad {get;private set;}
    private void RestoreState(CampaignSave data)
    {
        CouncilLoad++;
        foreach(string key in new[]{"iCounselWalls","iCounselFood","iCounselSea","iCouncilCleanChart","iCouncilDamage","iCouncilImpact","iCouncilSeverity"})iDict.Remove(key);
        iDict["iWinterSiege"]=0; iDict["iBardStart"]=0; iDict["iStartLevel"]=0; iDict["iCustomsBroken"]=0; iDict["iEnvoyLoss"]=0; iDict["iEnvoyRush"]=0;
        foreach(string unit in new[]{"Infantry","Archers","Cavalry"})iDict["iMercForeign"+unit]=0;
        iDict["iCouncilGuideSeen"] = 0;
        foreach(string key in new[]{BisevoDiscovery.EncounterKey,BisevoDiscovery.SecretKey}) iDict[key]=0;
        KjoldCourtOrders.ResetForRestore();
        CharacterChatter.ResetForRestore();
        DecisionJournal.Entries=data.journal??new List<DecisionJournal.Entry>();
        // Appended realms must not inherit a later campaign's appeal when loading an older save.
        // Omitted warship promises stay absent so legacy pending expeditions retain their original cargo.
        foreach(string key in new List<string>(iDict.Keys))
            if(key.StartsWith("iAidState") || key.StartsWith("iAidDays") || key.StartsWith("iAidWarships")) iDict.Remove(key);
        foreach(string key in new[]{"iEngineeringVersion","iEngineeringDay","iSiegeLadders","iLadderLimit"})iDict.Remove(key);
        RecruitmentLogistics.ResetForRestore();
        MarketPurchaseLimits.ResetForRestore();
        SiegeTreasury.ResetForRestore();
        SharedProvisions.ResetForRestore();
        MedicalRecovery.ResetForRestore();
        FinalStand.Reset();
        MonasticResearch.ResetForRestore();
        SpecialistPersonnel.ResetForRestore();
        CountryDiplomacy.ResetForRestore();
        MehmedAssassination.ResetForRestore();
        ProvincialIntelligence.ResetForRestore();
        foreach(string key in new List<string>(iDict.Keys))if(key.StartsWith("iMerc"))iDict.Remove(key);
        foreach(string key in new[]{"iTurkConfiscatedGold","iTurkishBattalionCreated","iTurkScreeningIntercepted"}) iDict[key]=0;
        DefencePosture.Initialise();
        PreparationCampaign.InitializeDefaults(legacy: true);
        // New systems also reset when loading an older checkpoint in the same session.
        foreach(string key in new[]{"bTechVarangianDrills","bTechDismountedChampions"}) bDict[key]=false;
        foreach(string key in new System.Collections.Generic.List<string>(iDict.Keys))
            if(key.StartsWith("iAudience") || key.StartsWith("iAchievement") || key.StartsWith("iHard") || key.StartsWith("iCombat") || key=="iEmperorAtWall" || key.StartsWith("iLife") || key.StartsWith("iLady") || (key.StartsWith("iPopulation") && key!="iPopulation") || key.StartsWith("iDrill") || key.StartsWith("iTerms") || key.StartsWith("iSurrender") || key.StartsWith("iSultanSeen") || key.StartsWith("iSultanVisit") || key=="iSultanConversationDay") iDict[key]=0;
        turn = data.turn;
        TrainingOrders = new List<TrainingPool.Order>();
        if(data.training!=null) foreach(var order in data.training) TrainingOrders.Add(order.Copy());
        EnduringWall.Restore(data.wall, data.cityLost);
        foreach (var pair in data.bools) bDict[pair.key] = pair.value;
        if(!data.ints.Any(p=>p.key=="iTurkShips")) iDict["iTurkShips"]=bDict["bTurkFleet"]?NavalState.StartingShips:0;
        iDict["iCampAlert"] = 0; // Saves from before the alert system start at zero.
        foreach(var k in new[]{"iOttCaptives","iOttRaids","iOttRaidDay","iGiftsSent"})iDict.Remove(k);
        iDict["iWinterSiege"]=0;
        iDict.Remove("iSerbianService");
        iDict.Remove("iOttStagedMuster");
        foreach(var f in OttomanFormations.All)iDict.Remove(f.Key);
        foreach(var key in OttomanFormations.Pools)iDict.Remove(key);
        foreach (var pair in data.ints) iDict[pair.key] = pair.value;
        Horn.Restore();
        OttomanFormations.Initialize(iDict,true);
        NeutraliseRetiredFactions();
        // Older campaigns began without Sphrantzes until the wardrobe audience. Preserve recorded removals.
        if (!bDict["bCharDiplomat4"] && !data.ints.Any(v=>v.key=="iCourtState4" && v.value!=0) && !KjoldCourtOrders.Sentenced(4))
            ChangeBool("bCharDiplomat4",true);
        // Repair the old closed starting flag in pre-fortress preparation saves.
        if (PreparationCampaign.Active && GetDate() < PreparationCampaign.RumeliOperational)
            ChangeBool("bStraitsOpen", true);
        if(!data.ints.Any(v=>v.key=="iOttDirectorVersion"))iDict["iOttDirectorVersion"]=0;
        iDict["iPopulation"] = checked((int)PopulationAccounting.Count(data));
        iDict.Remove("iPopulationRemainder");
        iDict.Remove("iPopulationFoodCarry");
        iDict["iCampAlert"] = EspionageSystem.ClampAlert(iDict["iCampAlert"]);
        foreach (var pair in data.floats) fDict[pair.key] = pair.key.EndsWith("Quality")?Mathf.Max(0,pair.value):Mathf.Clamp01(pair.value);
        possibleStory = data.story ?? possibleStory;
        possibleRandom = data.randomEvents ?? possibleRandom;
        UnityEngine.Random.state = data.randomState;
        MonasticResearch.AfterRestore();
        SpecialistPersonnel.EnsureInitialized();
        CountryDiplomacy.AfterRestore();
        PalaceAdministration.Baseline();
    }

    private void Awake()
    {
        _instance = this;
        var review=DirectorReview.Active;
        SaveGames.BeginNew();
        InitializeVariables();
        if(review){DirectorReview.Initialise(this);return;}
        if (QuickStartRequested && HasPreparationPreset)
            RestoreState(JsonUtility.FromJson<CampaignSave>(File.ReadAllText(PreparationPresetPath)));
        else if (ContinueRequested) Load();
        if(!ContinueRequested && WinterRequested.HasValue)SetInt("iWinterSiege",WinterRequested.Value?1:0);
        WinterRequested=null;
        int level=BardRequested?1:StartLevel;
        bool fresh=!QuickStartRequested && !ContinueRequested;
        StartLevel=0;
        if(fresh){
            SetInt("iStartLevel",level);
            ChangeInt("iProvisions",level==1?3000:level==2?500:level==3?0:1000);
            if(level>=2){
                SetInt("iMoney",level==2?45000:25000);
                SetInt("iInfantry",level==2?2700:2200);
                SetInt("iArchers",level==2?1600:1200);
                SetInt("iCavalry",level==2?150:100);
                SetInt("iVarangians",level==2?50:25);
            }
        }
        if(fresh && level==1)
        {
            SetInt("iBardStart",1);
            ChangeInt("iMoney",100000);
            ChangeInt("iVarangians",100);
            // Reinforcements arrive from abroad, preserving the local recruitment pool.
            void Reinforce(string unit,int number)
            {
                ChangeInt("i"+unit,number);
                string key="iMercForeign"+unit;
                SetInt(key,DailyLifeEvents.I(key)+number);
            }
            Reinforce("Infantry",4000);
            Reinforce("Archers",1000);
            Reinforce("Cavalry",500);
        }
        BardRequested=false;
        QuickStartRequested = false;
        ContinueRequested = false;
    }

    private void OnDestroy()
    {
        if (_instance == this) { _instance = null; IsInitialized = false; }
    }

    /*********
     * DEBUG */

    [ContextMenu("PrintVariables")]
    public void PrintVariables()
    {
        foreach (KeyValuePair<string, bool> b in bDict)
        {
            Debug.Log(b.Key + " : " + b.Value);
        }

        foreach (KeyValuePair<string, int> b in iDict)
        {
            Debug.Log(b.Key + " : " + b.Value);
        }

        foreach (KeyValuePair<string, float> b in fDict)
        {
            Debug.Log(b.Key + " : " + b.Value);
        }
    }

}
