using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using V = VariableSingleton;
using H = CampaignHUD;
using R = UnityEngine.Random;

// A scene is disposable. Only the original council snapshot and the review notebook survive it.
public sealed class DirectorReview : MonoBehaviour
{
    sealed class Item
    {
        public string Code => Codes[id];
        public string id, title, group, hint, revision;
        public int index;
        public string Key => id + "/" + revision;
    }
    [Serializable] sealed class Book
    {
        public List<string> done = new List<string>(), flags = new List<string>(), paths = new List<string>();
    }
    static string Folder => Path.Combine(SaveGames.TestRoot ?? Application.persistentDataPath,"DevelopmentReview");
    static string FileName => Path.Combine(Folder,"review.json");
    static Book book;
    static List<Item> items, queue;
    static Item current;
    static GameObject layer;
    static string original, branch, pending, choice, status="", filter="High priority";
    static int checkpoint, page, variation;
    static bool busy, leaving, right=false;
    static R.State rng;
    public static bool Active => original!=null;

    static void Add(string group,string id,string title,string hint,int index=0,string revision="1")
    {
        items.Add(new Item{group=group,id=id,title=title,hint=hint,index=index,revision=revision});
    }
    // Permanent reference codes. Never reuse or renumber an existing entry.
    static readonly Dictionary<string,string> Codes=new Dictionary<string,string>
    {
        {"lifeSails","E001"},
        {"random23","E002"},
        {"prepAdventurers","E003"},
        {"courtLady","E004"},
        {"courtLadyLetters","E005"},
        {"courtLadyMarriage","E006"},
        {"lifeStones","E007"},
        {"lifeSaints","E008"},
        {"lifeSaintsDebate","E009"},
        {"lifeSaintsQuestion","E010"},
        {"lifeRoof","E011"},
        {"lifeSong","E012"},
        {"lifeGenerosity","E013"},
        {"combatAssassin","E014"},
        {"lifeGunner","E015"},
        {"lifeLights","E016"},
        {"lifeGunnerResult","E017"},
        {"lifeFalseHope","E018"},
        {"lifeMorea","E019"},
        {"lifeMercenaries","E020"},
        {"lifeRefugees","E021"},
        {"lifeBread","E022"},
        {"lifeWell","E023"},
        {"lifeGhost","E024"},
        {"lifeBarrel","E025"},
        {"lifeBarrelOwner","E026"},
        {"lifeCobbler","E027"},
        {"lifeDrawing","E028"},
        {"lifeCandles","E029"},
        {"lifeCoin","E030"},
        {"lifeWedding","E031"},
        {"lifeOnions","E032"},
        {"lifeQuiet","E033"},
        {"lifeSurprise","E034"},
        {"lifeInsult","E035"},
        {"lifeTavern","E036"},
        {"lifeTavernPledge","E037"},
        {"foodShortage","E038"},
        {"prepIntelligence","E039"},
        {"prepScorched","E040"},
        {"prepFortress","E041"},
        {"prepGrain","E042"},
        {"prepGalataGovernor","E043"},
        {"prepPass","E044"},
        {"galata26","E045"},
        {"galata27","E046"},
        {"galata28","E047"},
        {"galata29","E048"},
        {"galata30","E049"},
        {"galata31","E050"},
        {"galata32","E051"},
        {"giovanniWarning","E052"},
        {"giovanniThrone","E053"},
        {"cardinalReturns","E054"},
        {"random0","E055"},
        {"random1","E056"},
        {"random2","E057"},
        {"random3","E058"},
        {"random4","E059"},
        {"random5","E060"},
        {"random6","E061"},
        {"random7","E062"},
        {"random8","E063"},
        {"random8a","E064"},
        {"random9","E065"},
        {"random10","E066"},
        {"random11","E067"},
        {"random12","E068"},
        {"random13","E069"},
        {"random14","E070"},
        {"random15","E071"},
        {"random16","E072"},
        {"random17","E073"},
        {"random18","E074"},
        {"random19","E075"},
        {"random20","E076"},
        {"random21","E077"},
        {"random22","E078"},
        {"hardStorm","E079"},
        {"hardCatastrophicStorm","E080"},
        {"hardCistern","E081"},
        {"hardHorse","E082"},
        {"hardRats","E083"},
        {"hardDead","E084"},
        {"hardGrave","E085"},
        {"hardGrave1","E086"},
        {"hardGrave2","E087"},
        {"hardItch","E088"},
        {"hardBrothel","E089"},
        {"hardWoman","E090"},
        {"hardWoman1","E091"},
        {"hardFavourite","E092"},
        {"hardChild","E093"},
        {"hardCoin","E094"},
        {"hardSand","E095"},
        {"hardSand1","E096"},
        {"hardSand2","E097"},
        {"hardHead","E098"},
        {"hardScreams","E099"},
        {"hardMissing","E100"},
        {"hardMissing1","E101"},
        {"hardMissing2","E102"},
        {"story0","E103"},
        {"story1","E104"},
        {"story2","E105"},
        {"story3","E106"},
        {"story4","E107"},
        {"story5","E108"},
        {"story6","E109"},
        {"story7","E110"},
        {"story8","E111"},
        {"story9","E112"},
        {"story10","E113"},
        {"story11","E114"},
        {"story12","E115"},
        {"story13","E116"},
        {"story14","E117"},
        {"story15","E118"},
        {"story16","E119"},
        {"story17","E120"},
        {"story19","E121"},
        {"story20","E122"},
        {"story21","E123"},
        {"story22","E124"},
        {"story23","E125"},
        {"story24","E126"},
        {"quietDay","E127"},
        {"person0","C001"},
        {"person1","C002"},
        {"person2","C003"},
        {"person3","C004"},
        {"person4","C005"},
        {"person5","C006"},
        {"person6","C007"},
        {"person7","C008"},
        {"person100","C009"},
        {"person101","C010"},
        {"person102","C011"},
        {"person103","C012"},
        {"person104","C013"},
        {"person105","C014"},
        {"person200","C015"},
        {"person201","C016"},
        {"person203","C017"},
        {"galata","D001"},
        {"candar","D002"},
        {"realmhungary","D003"},
        {"realmvenice","D004"},
        {"realmgenoa","D005"},
        {"realmpapacy","D006"},
        {"realmalbania","D007"},
        {"realmhospitallers","D008"},
        {"realmnaples","D009"},
        {"realmholy_roman_empire","D010"},
        {"realmfrance","D011"},
        {"realmathens","D012"},
        {"realmgeorgia","D013"},
        {"realmtrebizond","D014"},
        {"realmcyprus","D015"},
        {"realmpoland_lithuania","D016"},
        {"realmteutonic_order","D017"},
        {"realmengland","D018"},
        {"realmkaraman","D019"},
        {"realmaq_qoyunlu","D020"},
        {"realmwallachia","D021"},
        {"realmmoldavia","D022"},
        {"realmserbia","D023"},
        {"realmbosnia","D024"},
        {"realmcrimea","D025"},
        {"realmmamluks","D026"},
        {"realmmorea","D027"},
        {"realmragusa","D028"},
        {"realmionian_tocco","D029"},
        {"realmflorence","D030"},
        {"realmmilan","D031"},
        {"realmsiena","D032"},
        {"realmtheodoro","D033"},
        {"realmgazaria","D034"},
        {"assault","S001"},
        {"hunger","S002"},
        {"fleet","S003"},
        {"spies","S004"},
        {"treasury","S005"},
        {"last","F001"},
        {"death","F002"},
        {"deposed","F003"},
        {"victory","F004"},
        {"endurance","F005"},
        {"assassinated","F006"},
        {"armyLost","F007"},
        {"peopleLost","F008"},
        {"noblesLost","F009"},
        {"clergyLost","F010"},
    };
    static readonly string[] sermons={"sermonPride","sermonGreed","sermonLust","sermonEnvy","sermonGluttony","sermonWrath","sermonSloth"};
    static void Catalogue()
    {
        if(items!=null)return;
        items=new List<Item>();
        foreach(var row in Events.Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries))
        {
            var f=row.Split('|');var id=f[0];
            Add("Events",id,f[2],f[3],0,f[1]);
        }
        foreach(int i in Enumerable.Range(0,8).Concat(Enumerable.Range(100,6)).Concat(new[]{200,201,203}))
            Add("Conversations","person"+i,GardenConversations.Name(i),Question("person"+i),i);
        Add("Diplomacy","galata","Galata",Question("galata"));
        Add("Diplomacy","candar","Kandar",Question("candar"));
        var powers=CountryDiplomacy.Definitions;
        for(int i=0;i<powers.Length;i++)Add("Diplomacy","realm"+powers[i].Id,powers[i].Name,Question("realm"+powers[i].Id),i);
        Add("Campaign","assault","Wall assault","Which order cost you the most men? See if the final report lets you work it out.");
        Add("Campaign","hunger","Empty granaries","Look for the first warning of hunger and the cost of obtaining food.");
        Add("Campaign","fleet","Fleet under blockade","Check mission benefits and the reason a battle may be unavailable.");
        Add("Campaign","spies","Full intelligence","At six agents, what extra information should appear on an event? Compare that with the detailed report.");
        Add("Campaign","treasury","Empty treasury","With no gold left, can you find an emergency source of income and see why it might be locked?");
        Add("Endings","last","Last stand","Hold the gate. Is the share of the final wave you must stop clear before choosing a stance?");
        Add("Endings","death","Death of the Emperor","Is the Emperor’s face readable in the new painting? Check the transition from farewells to epilogue.");
        Add("Endings","deposed","Deposition","Is it clear who removed the Emperor and why?");
        Add("Endings","victory","The Sultan falls","Does the dismantled camp tell you the siege is lifting? Check the skyline beyond the Sultan.");
        Add("Endings","endurance","Siege endured","Does the final date match the promised siege length? Read the first sentence of the epilogue.");
        Add("Endings","assassinated","Death by assassination","Does the picture tell you how the Emperor died before the caption gives it away?");
        Add("Endings","armyLost","The army breaks","Does the scene show soldiers losing the will to fight even though the walls still stand?");
        Add("Endings","peopleLost","The people turn away","Can you see why civilians ended your reign? Look for a connection between the crowd and the final words.");
        Add("Endings","noblesLost","The nobles withdraw","Does this picture read as the elite withdrawing support or as Giovanni taking the throne?");
        Add("Endings","clergyLost","The Church turns against you","Look at the faces and vestments. Does the picture convey a break with the Church before you read the text?");
        try{book=File.Exists(FileName)?JsonUtility.FromJson<Book>(File.ReadAllText(FileName)):new Book();}
        catch(Exception e){Debug.LogWarning(e);book=new Book();status="Could not read review history.";}
    }
    static void Save()
    {
        try{Directory.CreateDirectory(Folder);SaveGames.AtomicWrite(FileName,JsonUtility.ToJson(book,true));}
        catch(Exception e){Debug.LogWarning(e);status="Could not write review history.";}
    }
    static string Question(string id)
    {
        switch(id)
        {
            case "person0":return "Is Giustiniani loyal to you, to Genoa or to his men? Listen for a tension between those duties.";
            case "person1":return "Ask about 1204. Does Diedo’s response make the change in loyalty feel earned?";
            case "person2":return "Ask about his family. Would you surrender a warship to keep his confidence?";
            case "person3":return "What does Orhan stand to lose if you hand him over to Mehmed?";
            case "person4":return "Does Sphrantzes sound like a friend who can tell you an unwelcome truth?";
            case "person5":return "Can you tell what Orban needs from you to put his skills to use?";
            case "person6":return "Would Grant’s advice change which part of the defences you repair first?";
            case "person7":return "Ask Isidore about Florence. Can you follow his argument without knowing the council’s history?";
            case "person100":return "Would you trust this young claimant with soldiers? Look for the ambition behind his offer.";
            case "person101":return "Does Barbaro describe a Black Sea danger that only a merchant would notice?";
            case "person102":return "Can you tell what the Burgundian personally saw in Ottoman territory?";
            case "person103":return "Which of Fontana’s ideas sounds practical enough for a besieged workshop?";
            case "person104":return "Does Cyriacus make you care about losing a particular monument?";
            case "person105":return "Can you hear the difference between Tafur’s memory of the City and what he sees today?";
            case "person200":return "Ask how to use the Guard. Is it clear what you give up by making Kjeld commander?";
            case "person201":return "Does the portrait match the storyteller’s voice when she speaks of the Sultan?";
            case "person203":return "Ask about the Latin Church. Can you see a path to cooperation without forcing agreement?";
            case "galata":return "Can you tell whether you are dealing with the Podestà, Giovanni or the overseas colonies?";
            case "candar":return "Open a secret negotiation. Is the price clear before committing a secret?";
            case "realmhungary":return "Can you tell why Hungary might hesitate to send another army?";
            case "realmvenice":return "Does the cost of securing Venetian aid make sense given its stake in the harbour?";
            case "realmgenoa":return "Can you distinguish Genoa’s offer from what neighbouring Galata can promise?";
            case "realmpapacy":return "Is it clear how the Church settlement affects the Pope’s willingness to help?";
            case "realmalbania":return "Can you tell how fighting far from the City might draw Ottoman forces away?";
            case "realmhospitallers":return "Does the order’s offer fit a small maritime stronghold?";
            case "realmnaples":return "What would make the king commit ships this far east?";
            case "realmholy_roman_empire":return "Is it clear who can actually deliver the Emperor’s promise?";
            case "realmfrance":return "Would the French answer arrive while it could still matter?";
            case "realmathens":return "Can you tell how freely Athens can act under Ottoman pressure?";
            case "realmgeorgia":return "Can you picture a route from Georgia to the besieged City?";
            case "realmtrebizond":return "Is it clear what Trebizond risks by helping its fellow Romans?";
            case "realmcyprus":return "Does the island’s aid sound worth the journey across the Mediterranean?";
            case "realmpoland_lithuania":return "Can you distinguish time spent mobilising from time spent on the march?";
            case "realmteutonic_order":return "Does the appeal give a distant military order a reason to answer?";
            case "realmengland":return "Would you commit an envoy for the time this journey takes?";
            case "realmkaraman":return "Is the common enemy enough to make this offer credible?";
            case "realmaq_qoyunlu":return "Can you see how pressure in eastern Anatolia could help your walls?";
            case "realmwallachia":return "Do you understand the risk of defying the Sultan across the Danube?";
            case "realmmoldavia":return "Is Moldavia’s offer distinct from Stephen’s personal service?";
            case "realmserbia":return "Does the court’s answer acknowledge that Serbs also serve in the Ottoman army?";
            case "realmbosnia":return "Is Bosnia’s own danger a credible reason to withhold troops?";
            case "realmcrimea":return "Can you distinguish assistance from the Khan from buying Crimean grain?";
            case "realmmamluks":return "Can you tell when a Mamluk intervention would begin to affect Anatolia?";
            case "realmmorea":return "Do the family ties explain why Morean support follows different rules?";
            case "realmragusa":return "Does neutrality make this proposal more attractive than a public alliance?";
            case "realmionian_tocco":return "Is it clear whom the lordships can shelter if the City falls?";
            case "realmflorence":return "Does the appeal give Florentine merchants a reason to put money at risk?";
            case "realmmilan":return "What would Milan gain by diverting resources from Italy?";
            case "realmsiena":return "Can you distinguish Siena’s offer from Florence’s without reading the court name?";
            case "realmtheodoro":return "Can you see what a small Crimean principality can afford to risk?";
            case "realmgazaria":return "Is Caffa acting for itself or speaking for Genoa? Check who makes the promise.";
            default:return "What does this offer change for the defence of the City?";
        }
    }
    // Start with decisions that change the meaning of later choices.
    static readonly string[] priority={"story0","story1","story3","story5","story13","story14","story17","story19"};
    static readonly string[] overlooked={"assassinated","clergyLost","armyLost","peopleLost","noblesLost","giovanniThrone","lifeRefugees","hardCatastrophicStorm",
        "hardMissing","hardSand","hardWoman","lifeGunner","lifeBarrel","lifeLights","combatAssassin","galata32","person103","person104","person105","lifeSurprise","lifeSaints"};
    static IEnumerable<Item> Ordered(string[] ids)=>ids.Select(id=>items.Find(x=>x.id==id)).Where(x=>x!=null);
    static List<Item> ListFor(string group)
    {
        if(group=="Frozen")return items.Where(x=>book.done.Contains(x.Key)).ToList();
        if(group=="Second review")return items.Where(x=>book.flags.Contains(x.id)).ToList();
        if(group=="All")return items.ToList();
        var pool=group=="High priority"?Ordered(priority):group=="Easy to miss"?Ordered(overlooked):items.Where(x=>x.group==group);
        return pool.Where(x=>!book.done.Contains(x.Key)&&!book.flags.Contains(x.id)).ToList();
    }

    public static void CloseMenu(){if(layer!=null){layer.SetActive(false);Destroy(layer);}}
    static Transform CanvasRoot()
    {
        CloseMenu();
        layer=new GameObject("Testing Mode overlay",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        var canvas=layer.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=30000;
        var scaler=layer.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1600,900);scaler.matchWidthOrHeight=.5f;
        return layer.transform;
    }
    static Transform Panel(Transform p,float x,float y,float w,float h)
    {
        var g=H.Panel(p,"Review card",new Vector2(x,y),new Vector2(x+w,y+h));ImperialTheme.Panel(g,false);
        g.GetComponent<Image>().raycastTarget=true;return g.transform;
    }
    static void Button(Transform p,string label,float x,float y,float w,float h,UnityEngine.Events.UnityAction click)
    {
        var b=H.MakeButton(p,label,new Vector2(x,y),new Vector2(x+w,y+h),click);
        ImperialTheme.Button(b);
        var t=b.GetComponentInChildren<TMP_Text>();t.enableAutoSizing=true;t.fontSizeMin=12;t.fontSizeMax=21;
    }
    static void Text(Transform p,string s,float x,float y,float w,float h,int size=20)
    {
        var t=H.Label(p,s,new Vector2(x,y),new Vector2(x+w,y+h),size);
        t.enableAutoSizing=true;t.fontSizeMin=13;t.fontSizeMax=size;t.alignment=TextAlignmentOptions.Center;
    }
    public static void Menu(CouncilUI owner)
    {
        Catalogue();ControlSingleton.Instance.ReturnAction=AssaultPractice.Exit;
        var p=Panel(CanvasRoot(),.04f,.04f,.92f,.92f);
        Text(p,"TESTING MODE   ·   "+items.Count(x=>book.done.Contains(x.Key))+" / "+items.Count+" frozen",.02f,.88f,.96f,.1f,29);
        int n=0;
        foreach(string g in new[]{"High priority","Easy to miss","Events","Conversations","Diplomacy","Campaign","Endings","Second review","Frozen","All"})
            Button(p,(g==filter?">  ":"")+g+"  ·  "+ListFor(g).Count,.03f,.804f-.076f*n++,.24f,.064f,()=>{filter=g;page=0;Menu(owner);});
        var list=ListFor(filter);page=Mathf.Clamp(page,0,Math.Max(0,(list.Count-1)/8));
        if(list.Count==0)Text(p,"Nothing pending here. All keeps every scene available.",.31f,.45f,.65f,.14f);
        int k=0;
        foreach(var item in list.Skip(page*8).Take(8))
            Button(p,item.Code+"   ·   "+item.title,.3f,.78f-.083f*k++,.67f,.071f,()=>{queue=list;Open(item);});
        Button(p,"Previous",.30f,.113f,.15f,.065f,()=>{page--;Menu(owner);});
        Text(p,list.Count==0?"":(page+1)+" / "+((list.Count+7)/8),.46f,.113f,.14f,.065f);
        Button(p,"Next page",.61f,.113f,.16f,.065f,()=>{page++;Menu(owner);});
        if(list.Count>0)Button(p,"Start review",.78f,.113f,.19f,.065f,()=>{queue=list;Open(list[page*8]);});
        Button(p,"Return to campaign",.03f,.024f,.24f,.072f,AssaultPractice.Exit);
        Text(p,status.Length>0?status:filter=="High priority"?"Start here. These decisions shape later events, alliances and combat.":filter=="Easy to miss"?"Rare endings, hidden branches and artwork you might miss in a campaign.":filter=="Second review"?"Revisit these revisions. Freeze each one once it feels right.":filter=="Frozen"?"Completed scenes. Choose Second review to reopen one.":"Quote the scene code when sending feedback. All keeps every scene available.",.29f,.02f,.68f,.077f);
    }
    static void Reload()
    {
        busy=true;CloseMenu();Time.timeScale=1;SceneManager.LoadScene("Continue Game");
    }
    static void Open(Item item,string snapshot=null)
    {
        if(busy)return;
        if(!Active)
        {
            rng=R.state;checkpoint=V.LastCheckpointTurn;
            original=JsonUtility.ToJson(SaveGames.Snapshot("Testing Mode"));
        }
        current=item;branch=snapshot;variation=0;Reload();
    }
    public static void Home(){if(busy||!Active)return;if(current==null)leaving=true;current=null;branch=null;Reload();}
    public static void Exit(){if(busy)return;leaving=true;Home();}
    public static void Initialise(V v)
    {
        var saved=JsonUtility.FromJson<SaveGames.Archive>(original);
        var data=branch!=null?JsonUtility.FromJson<V.CampaignSave>(branch):saved.campaign;
        if(current!=null && current.id!="assault" && branch==null)
        {
            data=v.CaptureState();
            data.turn=16;
            string id=current.id;
            if(id.StartsWith("prep")||PreparationCampaign.Nodes.Contains(id))data.turn=13;
            if(id=="cardinalReturns")data.turn=9;
            if(id=="story12")data.turn=11;
            for(int i=0;i<=17;i++)if(PreparationCampaign.FixedNode(i)==id)data.turn=i;
            if(id=="endurance")data.turn=PreparationCampaign.SiegeTurn+H.EnduranceDays;
            if(id=="last")data.cityLost=true;
        }
        v.RestoreValidated(data);
        if(current!=null)
        {
            R.InitState(54001+variation);
            if(branch==null)Stage(current);
        }
        new GameObject("Review session").AddComponent<DirectorReview>();
    }
    static void Stage(Item item)
    {
        string id=item.id;
        if(item.group=="Conversations")
        {
            foreach(var key in CourtRoster.Keys.Take(8))V.ChangeBool(key,true);
            V.SetInt("iKjoldState",1);V.SetInt("iShahStage",4);V.SetInt("iShahStatus",4);
            if(item.index>=100&&item.index<106){V.SetInt("iAdventurerChoice",item.index-99);V.SetInt("iAdventurerArrived",1);}
        }
        if(item.index==203||id.StartsWith("sermon"))V.SetInt("iGennadiosPresent",1);
        switch(id)
        {
            case "assassinated":V.SetInt("iCombatAssassinationFatal",1);V.ChangePercentFloat("fHealth",-1f);break;
            case "armyLost":V.ChangePercentFloat("fTroopRep",-1f);break;
            case "peopleLost":V.ChangePercentFloat("fPeopleRep",-1f);break;
            case "noblesLost":V.ChangePercentFloat("fNobleRep",-1f);break;
            case "clergyLost":V.ChangePercentFloat("fPriestRep",-1f);break;
            case "story14":foreach(var key in CourtRoster.Keys.Take(8))V.ChangeBool(key,true);break;
            case "giovanniThrone":case "giovanniWarning":V.ChangeBool("bCharWarrior0",true);break;
            case "lifeTavernPledge":V.SetInt("iLifeTavernDue",TrainingPool.Day(V.GetDate()));break;
            case "last":
                V.ChangeBool("bCharWarrior0",true);
                V.SetInt("iCommander",0);
                break;
            case "hunger":SharedProvisions.Set(SharedProvisions.City,0);break;
            case "treasury":V.SetInt("iMoney",0);break;
            case "fleet":V.SetInt("iTurkShips",100);break;
            case "spies":V.SetInt("iSpies",10);break;
            case "candar":V.SetInt("iDiplomacyCandarUnlocked",1);break;
            case "death":V.ChangePercentFloat("fHealth",-1f);break;
            case "deposed":V.SetInt("iDeposed",1);break;
            case "victory":V.SetInt("iMehmedAssassinationVictory",1);break;
            case "courtLady":
                foreach(int i in new[]{0,1,3,5,6})V.ChangeBool(CourtRoster.Keys[i],true);
                break;
            case "courtLadyLetters":
                V.SetInt("iLadyRoute",1);
                V.SetInt("iSecrets",Math.Max(2,I("iSecrets")));
                V.SetInt("iTurkSpies",Math.Max(1,I("iTurkSpies")));
                break;
            case "shah2":V.SetInt("iShahStage",1);break;
            case "shah3":V.SetInt("iShahStage",2);break;
        }
    }
    IEnumerator Start()
    {
        for(int i=0;i<3;i++)yield return null;
        busy=false;
        var manager=FindObjectOfType<ManagerUI>(true);
        if(current==null||current.group!="Endings")H.Instance.DismissReport();
        if(leaving)
        {
            var a=JsonUtility.FromJson<SaveGames.Archive>(original);
            V.Instance.RestoreValidated(a.campaign);SaveGames.RestoreReviewIdentity(a);
            V.LastCheckpointTurn=checkpoint;R.state=rng;original=null;leaving=false;Destroy(gameObject);yield break;
        }
        if(current==null){AssaultPractice.Show(manager);yield break;}
        choice="";pending=null;status="";Draw();
        var c=CouncilUI.For(manager);
        if(current.group=="Events")
        {
            var ev=FindObjectOfType<EventUI>(true);
            manager.gameObject.SetActive(false);ev.gameObject.SetActive(false);
            ev.SetStartNode(current.id);ev.gameObject.SetActive(true);
        }
        else if(current.group=="Conversations")c.ReviewConversation(current.index);
        else if(current.group=="Endings")H.Instance.CheckEnding();
        else switch(current.id)
        {
            case "galata":c.Galata();break;
            case "candar":c.CandarCourt();break;
            case "assault":
                AssaultPractice.Show(manager);CloseMenu();ControlSingleton.Instance.ClearHistory();
                AssaultPractice.LaunchCurrent();if(!busy)Draw();break;
            case "treasury":case "hunger":c.TreasuryAndGranaries();break;
            case "fleet":c.FleetOrders();break;
            case "spies":c.Spies();break;
            default:c.DiplomaticPower(current.index);break;
        }
    }
    static int I(string key)=>V.CouncilValue(key);
    static string Follow(string id)
    {
        if(id=="lifeSails"&&I("iLifeSailsDue")>0)return new[]{"lifeFalseHope","lifeMorea","lifeMercenaries","lifeRefugees"}[I("iLifeSailsResult")];
        if(id=="lifeBarrel"&&I("iLifeBarrelDue")>0)return "lifeBarrelOwner";
        if(id=="lifeGunner"&&I("iLifeMentorDue")>0)return "lifeGunnerResult";
        if(id=="lifeTavern"&&I("iLifeTavernDue")>0)return "lifeTavernPledge";
        if(id=="courtLady"&&I("iLadyRoute")==1&&I("iLadyDue")>0)return "courtLadyLetters";
        if(id.StartsWith("sermon")&&I("iHardSermonStage")>=1&&I("iHardSermonStage")<=7)return sermons[I("iHardSermonStage")-1];
        foreach(string chain in new[]{"Grave","Woman","Sand","Missing"})
        {
            int stage=I("iHard"+chain+"Stage");
            if(id.StartsWith("hard"+chain)&&stage>0&&stage<99)return "hard"+chain+stage;
        }
        return PreparationCampaign.Followup(id);
    }
    public static void Choice(string s){if(Active)choice+="\n"+s;}
    public static void Outcome(string id,string body)
    {
        if(current==null)return;
        string key=current.Key+"/"+Hash128.Compute(choice+"|"+body);
        if(!book.paths.Contains(key)){book.paths.Add(key);Save();}
        pending=Follow(id);if(pending==id)pending=null;
        FindObjectOfType<DirectorReview>()?.Draw();
    }
    public static void Continue()
    {
        var follow=items.FirstOrDefault(x=>x.id==pending);
        if(follow==null){Next();return;}
        var data=V.Instance.CaptureState();
        if(PreparationCampaign.Followup(current.id)==null)
        {
            string key=current.id=="lifeBarrel"?"iLifeBarrelDue":current.id=="lifeGunner"?"iLifeMentorDue":
                current.id=="courtLady"?"iLadyDue":current.id.StartsWith("hard")?"iHard"+current.id.Substring(4).TrimEnd('1','2')+"Due":null;
            data.turn+=key==null?1:Math.Max(1,I(key)-TrainingPool.Day(V.GetDate()));
        }
        queue.Remove(follow);queue.Insert(queue.IndexOf(current)+1,follow);
        Open(follow,JsonUtility.ToJson(data));
    }
    static void Next()
    {
        int i=queue.IndexOf(current)+1;
        if(i>=queue.Count)Home();else Open(queue[i]);
    }
    void Mark()
    {
        if(!book.done.Contains(current.Key))book.done.Add(current.Key);
        book.flags.Remove(current.id);Save();Next();
    }
    TMP_InputField note;
    void Flag()
    {
        book.done.Remove(current.Key);
        if(!book.flags.Contains(current.id))book.flags.Add(current.id);
        Save();
        try{
            string path=Path.Combine(Folder,current.Code+"-"+current.id+"-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff"));
            File.WriteAllText(path+".txt",current.Code+" · "+current.title+" ("+current.Key+")\n"+note.text+"\n"+choice);
            status="Second review · note saved";StartCoroutine(Shot(path));
        }catch(Exception e){Debug.LogWarning(e);status="Note could not be saved.";Draw();}
    }
    IEnumerator Shot(string path)
    {
        layer.SetActive(false);yield return null;
        ScreenCapture.CaptureScreenshot(path+".png");yield return new WaitForEndOfFrame();yield return null;Draw();
    }
    string draft="";
    // Each review scene starts unobstructed. Keep the toggle below the HUD.
    bool expanded;
    static Texture2D eye;
    void EyeButton(Transform root)
    {
        var b=H.MakeButton(root,"Review guidance",Vector2.zero,Vector2.zero,()=>{expanded=true;Draw();});
        ImperialTheme.Button(b);
        b.GetComponentInChildren<TMP_Text>().gameObject.SetActive(false);
        var rect=(RectTransform)b.transform;
        rect.anchorMin=rect.anchorMax=new Vector2(right?1:0,.875f);
        rect.anchoredPosition=new Vector2(right?-35:35,0);
        rect.sizeDelta=new Vector2(58,44);
        if(eye==null)
        {
            // Supersampled almond, iris and glint, independent of installed fonts.
            eye=new Texture2D(160,104,TextureFormat.RGBA32,true){name="Review eye",wrapMode=TextureWrapMode.Clamp};
            var gold=new Color(1f,.77f,.31f);
            for(int y=0;y<104;y++)
            for(int x=0;x<160;x++)
            {
                float u=(x-79.5f)/76f,v=(y-51.5f)/76f;
                float lid=.53f*(1-u*u)-Mathf.Abs(v),r=Mathf.Sqrt(u*u+v*v);
                bool glint=(u+.09f)*(u+.09f)+(v-.1f)*(v-.1f)<.004f;
                eye.SetPixel(x,y,glint?Color.white:lid>=0&&(lid<.095f||r<.34f&&r>.17f)?gold:Color.clear);
            }
            eye.Apply(true,true);
        }
        var icon=new GameObject("Golden eye",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
        icon.transform.SetParent(rect,false);icon.rectTransform.sizeDelta=new Vector2(40,26);
        icon.texture=eye;icon.raycastTarget=false;
        CampaignChoiceTooltip.Attach(b,current.Code+" · What to look for");
    }

    void Draw()
    {
        if(note!=null)draft=note.text;
        var root=CanvasRoot();
        if(!expanded){EyeButton(root);return;}
        bool compact=current.group=="Events"&&!right;
        var p=compact?Panel(root,.034f,.456f,.405f,.379f):Panel(root,right?.713f:.008f,.32f,.279f,.655f);
        Text(p,current.Code+"   ·   CHECK FIRST",.04f,.89f,.92f,.1f,23);
        Text(p,current.title,.04f,.795f,.92f,.095f);
        Text(p,current.hint,.045f,.62f,.91f,.17f);
        Text(p,status!=""?status:(queue.IndexOf(current)+1)+" / "+queue.Count+
            (pending!=null?"  ·  Follow-up ready":current.group=="Events"?"  ·  "+book.paths.Count(k=>k.StartsWith(current.Key+"/"))+" outcomes seen":""),.02f,.55f,.96f,.065f,16);
        var input=Panel(p,.04f,.45f,.92f,.09f);
        var label=H.Label(input,"",new Vector2(.03f,0),new Vector2(.97f,1),17);
        label.richText=false;label.enableWordWrapping=false;
        note=input.gameObject.AddComponent<TMP_InputField>();note.textViewport=(RectTransform)input;
        note.textComponent=(TextMeshProUGUI)label;note.text=draft;
        var placeholder=H.Label(input,"Optional note for second review",new Vector2(.03f,0),new Vector2(.97f,1),16);
        placeholder.alignment=label.alignment=TextAlignmentOptions.MidlineLeft;
        note.placeholder=placeholder;note.ForceLabelUpdate();
        void Pair(int row,string a,UnityEngine.Events.UnityAction left,string b,UnityEngine.Events.UnityAction other)
        {
            float y=.34f-row*.102f;
            Button(p,a,.04f,y,.445f,.09f,left);Button(p,b,.515f,y,.445f,.09f,other);
        }
        Pair(0,"Second review",Flag,"Freeze",Mark);
        Pair(1,"Replay",Reload,"New roll",()=>{variation++;Reload();});
        Pair(2,"Review list",Home,pending==null?"Next":"Follow choice",Continue);
        Pair(3,"Switch side",()=>{right=!right;Draw();},"Hide",()=>{expanded=false;Draw();});
    }
    const string Events=@"lifeSails|helena-sails-1|Sails on the Horizon|Would you announce the sails before you know what they are? Check what the crowd was promised.
random23|832F5382A5|The Road from Adrianople|Can you tell how many new guns threaten the walls and where they came from?
prepAdventurers|E7E22866F7|Siege Preparation — Call on Adventurers|Which visitor would you invite on the strength of the pitch alone? Look for two offers that sound interchangeable.
courtLady|helena-sails-1|Promiscuous Court Lady|Does Helena have a motive of her own before you decide whom to involve?
courtLadyLetters|helena-sails-1|Scheming with Helena|Can you tell whom Helena is putting at risk when she offers the letters?
courtLadyMarriage|FE81027752|The Wedding and the Whisper|Does the marriage resolve the original rumour in a way you believe?
lifeStones|C6F4E8ECD8|The Old Woman and the Stones|Would you organise a work party or simply thank her? Does her effort feel worth an audience?
lifeSaints|0A5FFC2268|Two Saints upon the Wall|Join the argument. Does the change from soldiers joking to a question of faith feel natural?
lifeSaintsDebate|D2F599F8D5|An Imperial Opinion|Ask what troubles the men. Does the Emperor sound like someone they would confide in?
lifeSaintsQuestion|605987BCC9|What Prayer Can Promise|Read the reply about the brother aloud. Does it offer comfort without promising a miracle?
lifeRoof|848EB22EC1|Rain through the Roof|Who gives up shelter if you move the families? Check whose resentment follows.
lifeSong|62C1196A3A|A Song from Home|Does the song earn a pause in the siege even if you bring no wine?
lifeGenerosity|CDA6A783E8|A Merchant's Generosity|Would you grant a title for this gift? Judge whether the merchant is asking a fair price.
combatAssassin|53387641F5|A Blade within Reach|Look at the attacker’s hands and the distance between you. Can you picture both escape routes?
lifeGunner|D5200D596F|The Apprentice Gunner|What work will suffer while an engineer teaches the gunner? Check before agreeing.
lifeLights|389864DFF8|Lights across the Water|Look at the lights before reading. Could you tell a signal from a fishing boat at this distance?
lifeGunnerResult|747AAB0757|The Gunner's Examination|Does the examination tell you what became of both the pupil and his instructor?
lifeFalseHope|helena-sails-1|Sails: False Hope|Does the crowd’s anger fit what you actually announced yesterday?
lifeMorea|17EECD34F8|Sails: Morean Merchants|Compare rewarding the captain with taking the cargo. Does his treatment matter?
lifeMercenaries|4FA474CC4B|Sails: Italian Mercenaries|Can you tell whether the price buys the men, their ship or both?
lifeRefugees|0A1CCEE311|Sails: Refugees|Does the image reveal who is aboard before you decide whether to admit them?
lifeBread|62D7E15741|Bread Still Warm|Would a hungry sentry believe the Emperor’s gesture with the loaf?
lifeWell|A4148E14CB|A Quarrel at the Well|Can you identify the two sides of the quarrel before choosing a mediator?
lifeGhost|BDE2E40225|The Watchman's Ghost|Is there enough doubt about the apparition for a blessing to feel like a real choice?
lifeBarrel|5A24963934|A Barrel Without an Owner|Reserve the barrel for the infirmary. Follow the claim and check whether you can return it intact.
lifeBarrelOwner|CB12D536B7|The Barrel's Owner Appears|Does the owner’s claim make sense given what you did with the barrel?
lifeCobbler|A067F22B13|The Cobbler's Petition|Can you see why a shortage of leather matters to the men on the walls?
lifeDrawing|A105A37486|A Child's Drawing|Does the child’s drawing tell you something about the siege that a report could not?
lifeCandles|56F35A9924|Someone Has Eaten the Candles|Did you understand why the candles vanished before deciding whether to reprimand the household?
lifeCoin|04FDB035BB|A Soldier's Last Coin|Does accepting the soldier’s last coin feel honourable or exploitative?
lifeWedding|6BE17DC101|A Wedding Under Arms|Compare permission with a celebration. Is the difference worth deciding personally?
lifeOnions|7AD83C0DBA|The Price of Onions|Would you open the stores over this crowd? Judge whether the danger feels urgent enough.
lifeQuiet|2F1DB33348|An Unusually Quiet Morning|Does the choice between repairs and rest feel credible on a silent morning?
lifeSurprise|91853F2367|Too Quiet|Do the ladders in the scene convey an immediate threat before you read the alarm?
lifeInsult|2A4C38BE87|A Fine Insult|Would the joke make a tired guard laugh? Read the actual insult aloud.
lifeTavern|3AB5075774|Evening in a Tavern|Can you tell which conversation is worth staying for without seeing the rewards?
lifeTavernPledge|207E0E966F|The Morning After|Do you recognise the men who made the promise last night?
foodShortage|ADBF628445|The Empty Granary|Does the petition explain who goes hungry first when the stores run out?
prepIntelligence|8B650D769F|Siege Preparation — Intelligence|What will the first agent let you learn? Check whether the investment feels justified.
prepScorched|D26AAE3FD0|Siege Preparation — Scorched Earth|Whose livelihood are you sacrificing and how much time might it buy?
prepFortress|7E1F7DA203|A Fortress Rises on the Bosphorus|Can you see why this particular stretch of the Bosphorus puts the City in danger?
prepGrain|042D0010D5|Siege Preparation — Overseas Grain Missions|When will the grain arrive? Check that a voyage and a daily supply are easy to tell apart.
prepGalataGovernor|A5FAA8C0F9|Who Shall Govern Galata?|Would you trust your preferred governor once the fighting begins?
prepPass|96063D5ED0|Preparation council|Is it clear how much preparation time you surrender by waiting?
galata26|E0F824AA53|Galata Joins the Emperor|Can you tell what Galata has committed to beyond allowing volunteers?
galata27|CF52C91A78|Galata Distracts the Turks|What do the Turks divert from the siege while Galata distracts them?
galata28|560171B99C|Galata Sends Troops|Does the promised contingent match the reinforcements you actually receive?
galata29|12E7A8D12A|Galata Offers a Loan|Can you identify what you owe before accepting the loan?
galata30|09137910FD|Galata Trades with the Turks|Does trading with the Turks amount to a betrayal under the agreement you remember?
galata31|1CD5349125|Galata Sells War Plans|What could the leaked plans give away? Look for a concrete military consequence.
galata32|0EBDB84F03|Galata Opens Its Gates to the Turks|From the picture and first line, can you tell which side of the harbour has fallen?
giovanniWarning|4884A5FBBF|Giovanni Asks for Guarantees|Which demand sounds like a genuine grievance? Decide how seriously to take Giovanni.
giovanniThrone|83E0A69108|The Purple or the Walls|Read the surrender option first. Is it clear who will defend the City if you give up the throne?
cardinalReturns|DC6DC6B2C3|The Cardinal Returns|Does the Cardinal’s reception reflect the religious settlement he expects?
random0|34B8DB97DB|An Uneventful Day|Is there a good reason to spend a rare quiet day on anything besides sleep?
random1|321DB66448|Desertion to the Monasteries|Would the monasteries be a plausible refuge for these men? Check the price of forcing them back.
random2|8D537457B3|Food Riots in the Merchant Quarter|Can you tell whether the crowd needs cheaper food or actual grain?
random3|5A0C46F006|Sudden Storm Hits the City|Would the storm conceal the operation you chose without endangering your own men?
random4|60C1DC3582|Ottoman Propaganda Spreads through the City|Can you repeat the Ottoman rumour in one sentence before deciding how to counter it?
random5|1B6A5B7C2E|A Thunderclap on the Walls|What evidence justifies blaming the gunner? Check the alternative explanation.
random6|B93538BA5C|Nightly Vigils at Religious Sites|Does an imperial appearance at the vigil feel like a meaningful commitment?
random7|4450D776F0|Food Thief Captured|Would you choose the same sentence if the penalties were hidden?
random8|4760ED4AD9|Gardens Behind the Walls|Can you tell how long the gardens need before they feed anyone?
random8a|95CA984C05|Harvest!|Who gets the harvest? Compare the reward with the labour the citizens put in.
random9|C3B01455FF|Street Poet|Is the poet dangerous enough to justify buying his silence?
random10|E91F15E02A|Citizens Help Repair the Walls|Can you see what trained engineers add to an enthusiastic crowd?
random11|FFA740CB61|Rumours of Reinforcements|Is there a credible source for the news of reinforcements?
random12|628BED571C|Rumours That No One Is Coming|Does the bad news sound like a rumour or a confirmed abandonment?
random13|0D05AF0CB1|Surprise Assault Proposal|Can you picture how the night attack and the dawn sortie expose different troops?
random14|04E0AE7A6C|Cracks in the Outer Wall|Is there enough evidence to decide whether the cracks can wait?
random15|7C08311C6E|Hunt for the Traitor|Would you arrest the suspect on this evidence? Try verifying it first.
random16|4EA3E362FE|A Nobleman Takes His Own Life|Does the account you give the family sound plausible in public?
random17|401878102F|An Enemy Cannon Explodes|Is the opportunity created by the explosion clear before it passes?
random18|83DEC364F2|News from the Fleet|Does the messenger describe what the fleet actually brought home and why?
random19|129492D40B|Fire in the City|Can you tell which neighbourhood you might lose by cutting a firebreak?
random20|11DC014067|A Fall from the Scaffold|Is the foreman’s news enough to decide what the family deserves?
random21|0073EEA46B|Spoiled Provisions|Would you trust the cooks to salvage this food? Check who bears the risk.
random22|F056A1E0AA|Rising Tensions among the Soldiers|Which grievance is driving the quarrel? Look for a remedy that actually addresses it.
hardStorm|76889587D9|A Storm at Sea|Can you tell what the storm cost the fleet as soon as the report opens?
hardCatastrophicStorm|3DFB963153|A Catastrophic Storm|Look at the sea and the ships first. Does the painting convey a fleet disaster at this size?
hardCistern|A962AEE428|Filth in the Cistern|Would you risk closing the inlet? Check if the alternative source is credible.
hardHorse|120ED40E99|Dead Horse in the Alley|Is hunger desperate enough for butchering the horse to be tempting?
hardRats|08031397B3|Rats in the Flour|Can you tell how much grain sorting might save over burning the sacks?
hardDead|C2FDC1D504|A Cart of Unburied Dead|Would a parish volunteer for this task? Judge whether the burial detail feels credible.
hardGrave|31D216A304|A Grave Robbed Twice|Would you keep this petition if one hardship had to go? Follow the money before deciding.
hardGrave1|6A4F316C95|The Shroud with the Blue Stitch|Does the blue stitch give you enough evidence to pursue the payments?
hardGrave2|EFF01D33FF|The Dead Man's Linen|Does the final beneficiary justify the time spent investigating a stolen shroud?
hardItch|41277097AD|The Itch after Leave|Can you tell why the men might hide the illness if you suspend leave?
hardBrothel|13AB7684D7|The Brothel's Complaint|Whose debt would the treasury pay? Check that responsibility is clear.
hardWoman|58E10B19C4|A Woman at the Barracks Gate|Hear her witnesses. Does she have a credible reason to risk coming forward?
hardWoman1|1CFE4CDE51|Theodora Remembers|Does Theodora’s testimony make you trust her enough to offer paid work?
hardFavourite|F7EA00127F|The Captain's Favourite|Who lost a room to the captain’s favourite? Judge whether the remedy restores discipline.
hardChild|AA1A3153FD|A Child Left at the Tavern|Can you identify who will actually care for the child after you leave?
hardCoin|B9D2B6FF08|Pay in Clipped Coin|Would hungry troops accept rations in place of the missing pay?
hardSand|0C84BA7745|A Sack Full of Sand|Follow the invoices. Does the first clue justify leaving the dealer free?
hardSand1|270360AAF0|Three Seals, One Warehouse|Protect the porter. Can you tell why three seals on one warehouse matter?
hardSand2|6600DCCCDC|The Levantine Merchant Scheme|Can you identify who profited and who would keep supplying the City after a prosecution?
hardHead|EEEA03EDA3|A Head beneath the Wall|Is the message behind the display clear enough to justify questioning the attendant?
hardScreams|8F727B832C|Screaming beyond the Gate|Can you picture how the rescue would work with the gate still shut?
hardMissing|9E7D845435|Missing Men at Roll Call|Search before passing sentence. Keep count of the missing men as the reports come in.
hardMissing1|F2AC44FD05|The Tavern with the Shuttered Door|After finding eight men, do you know why the others still matter?
hardMissing2|67B71ED4F6|Passage for Four|Can you account for all twelve men and explain why these four deserve a different judgment?
story0|095E18A43D|Messenger arrives|Your first pledge unlocks later orders. Can you tell what you are committing the City to?
story1|436423959B|Mending the Schism|Church policy decides who stays at court. Can you predict what happens to Isidore and Gennadios?
story2|2437D9656C|Siege Preparation - Walls|Would you dismantle a line of defence for the materials? Check what would remain.
story3|4E0AD36C98|Artillery Genius|Orban can arm either side. Is that risk clear before you decide how much to offer him?
story4|20A1E3E777|Hungry Mouths|Can you tell which people each gate order admits and who must remain outside?
story5|418C803CCB|The Genoese Arrive|Giustiniani can later challenge your rule. Do his terms give you a reason to hesitate now?
story6|1855E11344|Siege Preparation — Provisions Planning|Which purchase would you make for a long siege? Check where the grain will be stored.
story7|229F580376|Siege Preparation — Lord of the Imperial Wardrobe|Does selling the imperial collection feel like giving up something irreplaceable?
story8|3F21F82A24|Siege Preparation — Diplomatic Appeal|Do you understand the risk of staking the appeal on a single court?
story9|8F802EDD08|Siege Preparation — Mind over Matter|Can you name one thing Grant’s workshop could do that the existing engineers cannot?
story10|998CF4A7DE|Siege Preparation — Recruitment|Which type of soldier would fill the biggest gap in your starting force?
story11|6E7EDCD4EE|Siege Preparation — Morean Orders|Would recalling the troops leave the Morea too exposed? Check the argument for keeping them there.
story12|BD33F87ACA|Will the Venetian Galleys Stay?|What exactly are you asking the Venetian captains to risk by staying?
story13|36F681BA48|Siege Preparation — Our Turks|Orhan unlocks later orders. Can you distinguish taking him into service from protecting civilian families?
story14|984B7D2652|Siege Preparation — Commander|Command affects every assault. Compare two officers and decide whether their bonuses explain the trade.
story15|7B86924286|Siege Preparation — Galata Decision|What would the Podestà understand you to have promised him?
story16|6AF9E5EE09|Siege Preparation — Assault on the Straitcutter Fortress|Can you see why a raid on the fortress might be worth losing members of the Guard?
story17|50836D6349|Siege Preparation — Greek Fire|Greek fire opens later battlefield choices. Can you judge the value of the search before paying?
story19|CA10AFF030|Siege Preparation — The Great Chain of the Golden Horn|Scrapping the chain affects the fleet and Galata. Would you understand the risk before taking the guns?
story20|EAF1C6E9F3|Fate of Stadia and Therapia Castles|Can you locate both castles in your mind and explain what their garrisons might buy you?
story21|177080CF3F|The Sultan's Envoy Arrives|Do the envoy’s words distinguish surrender of the City from your own fate?
story22|442054E8CB|Easter Speech|Read the Easter speech aloud. Which opening sounds like an emperor speaking to frightened people?
story23|08C52BE7FE|The Siege Begins|Does waiting feel like a real alternative to risking cavalry on the first day?
story24|AF66370206|The Ottomans Use Prisoners to Fill the Moat|Before riding out, is the danger to the Emperor as clear as the danger to the prisoners?
quietDay|848A60853A|A quiet day|Does this interval give you a welcome pause, or simply add a click?";
}
