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
    static string original, branch, pending, choice, status="", filter="Recommended";
    static int checkpoint, page, variation;
    static bool busy, leaving, right=false;
    static R.State rng;
    public static bool Active => original!=null;

    static void Add(string group,string id,string title,string hint,int index=0,string revision="1")
    {
        items.Add(new Item{group=group,id=id,title=title,hint=hint,index=index,revision=revision});
    }
    static readonly string[] sermons={"sermonPride","sermonGreed","sermonLust","sermonEnvy","sermonGluttony","sermonWrath","sermonSloth"};
    static void Catalogue()
    {
        if(items!=null)return;
        items=new List<Item>();
        foreach(var row in Events.Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries))
        {
            var f=row.Split('|');var id=f[0];
            string hint=id=="lifeSails"?"Promise relief, then follow the sighting. Does the crowd remember your promise?":
                id=="story24"?"Compare the rescue and the gates. Does the warning convey the Emperor’s personal risk?":
                id.StartsWith("sermon")?"Read the sermon aloud. Does the response reflect the pressure of earlier sermons?":
                id.StartsWith("hard")?"Is the hardship believable? Follow the decision and check who bears the cost.":
                id.StartsWith("life")?"Does the civilian voice feel distinct? Compare the promise with the eventual result.":
                id.StartsWith("galata")?"Does the Podestà’s response fit the terms offered and the political cost?":
                id.StartsWith("prep")?"Check the commitment, arrival time and any locked choices before deciding.":
                id.StartsWith("court")?"Check discretion, tone and whether the next encounter remembers your choice.":
                "Read each choice before committing. Does the outcome match the warning? Replay to compare.";
            Add("Events",id,f[2],hint,0,f[1]);
        }
        foreach(int i in Enumerable.Range(0,8).Concat(Enumerable.Range(100,6)).Concat(new[]{200,201,203}))
            Add("Conversations","person"+i,GardenConversations.Name(i),"Check the greeting, portrait and personal history. Try a second topic and return.",i);
        Add("Diplomacy","galata","Galata","Try the hand and then the public audience. Is their distinction clear?");
        Add("Diplomacy","candar","Kandar","Compare the secret negotiations with the prices and consequences.");
        var powers=CountryDiplomacy.Definitions;
        for(int i=0;i<powers.Length;i++)Add("Diplomacy","realm"+powers[i].Id,powers[i].Name,"Check the ruler, offer and travel time. Can you tell what this court wants?",i);
        Add("Campaign","assault","Wall assault","Compare the order you give with the casualties and the explanation at the end.");
        Add("Campaign","hunger","Empty granaries","Look for the first warning of hunger and the cost of obtaining food.");
        Add("Campaign","fleet","Fleet under blockade","Check mission benefits and the reason a battle may be unavailable.");
        Add("Campaign","spies","Full intelligence","Review the last reports and compare the risks with what the agents reveal.");
        Add("Campaign","treasury","Empty treasury","Check the disabled orders and whether their costs are clear.");
        Add("Endings","last","Last stand","Check the transition from a lost city to the final choice.");
        Add("Endings","death","Death of the Emperor","Check the cause of death, epitaph and final report.");
        Add("Endings","deposed","Deposition","Is it clear who removed the Emperor and why?");
        Add("Endings","victory","The Sultan falls","Check the victory text and closing illustration.");
        Add("Endings","endurance","Siege endured","Check the final date and the transition to victory.");
        try{book=File.Exists(FileName)?JsonUtility.FromJson<Book>(File.ReadAllText(FileName)):new Book();}
        catch(Exception e){Debug.LogWarning(e);book=new Book();status="Could not read review history.";}
    }
    static void Save()
    {
        try{Directory.CreateDirectory(Folder);SaveGames.AtomicWrite(FileName,JsonUtility.ToJson(book,true));}
        catch(Exception e){Debug.LogWarning(e);status="Could not write review history.";}
    }
    static readonly string[] highlights={"lifeSails","story24","courtLady","hardGrave","sermonPride","shah1","person203","candar","galata","assault","hunger","spies","last","victory"};
    static List<Item> ListFor(string group)
    {
        if(group=="Flagged")return items.Where(x=>book.flags.Contains(x.id)).ToList();
        if(group=="All")return items.ToList();
        var pool=group=="Recommended"?highlights.Select(id=>items.First(x=>x.id==id)):items.Where(x=>x.group==group);
        return pool.Where(x=>!book.done.Contains(x.Key)).ToList();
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
        Text(p,"TESTING MODE   ·   "+items.Count(x=>book.done.Contains(x.Key))+" / "+items.Count+" reviewed",.02f,.88f,.96f,.1f,29);
        int n=0;
        foreach(string g in new[]{"Recommended","Events","Conversations","Diplomacy","Campaign","Endings","Flagged","All"})
            Button(p,(g==filter?">  ":"")+g+"  ·  "+ListFor(g).Count,.03f,.78f-.083f*n++,.24f,.071f,()=>{filter=g;page=0;Menu(owner);});
        var list=ListFor(filter);page=Mathf.Clamp(page,0,Math.Max(0,(list.Count-1)/8));
        if(list.Count==0)Text(p,"Nothing pending here. All keeps every scene available.",.31f,.45f,.65f,.14f);
        int k=0;
        foreach(var item in list.Skip(page*8).Take(8))
            Button(p,(book.flags.Contains(item.id)?"Flagged · ":book.done.Contains(item.Key)?"Reviewed · ":"")+item.title,.3f,.78f-.083f*k++,.67f,.071f,()=>{queue=list;Open(item);});
        Button(p,"Previous",.30f,.113f,.15f,.065f,()=>{page--;Menu(owner);});
        Text(p,list.Count==0?"":(page+1)+" / "+((list.Count+7)/8),.46f,.113f,.14f,.065f);
        Button(p,"Next page",.61f,.113f,.16f,.065f,()=>{page++;Menu(owner);});
        if(list.Count>0)Button(p,"Start review",.78f,.113f,.19f,.065f,()=>{queue=list;Open(list[page*8]);});
        Button(p,"Return to campaign",.03f,.024f,.24f,.072f,AssaultPractice.Exit);
        Text(p,status.Length>0?status:"Review scenes use a temporary campaign. Only review marks and notes are kept.",.29f,.02f,.68f,.077f);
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
            if(id=="endurance")data.turn=181;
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
            case "hunger":SharedProvisions.Set(SharedProvisions.City,0);break;
            case "treasury":V.SetInt("iMoney",0);break;
            case "fleet":V.SetInt("iTurkShips",100);break;
            case "spies":V.SetInt("iSpies",10);break;
            case "death":V.ChangePercentFloat("fHealth",-1f);break;
            case "deposed":V.SetInt("iDeposed",1);break;
            case "victory":V.SetInt("iMehmedAssassinationVictory",1);break;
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
        if(id=="courtLady"&&I("iLadyDue")>0)return I("iLadyRoute")==1?"courtLadyLetters":"courtLadyMarriage";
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
        if(PreparationCampaign.Followup(current.id)==null)data.turn++;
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
            string path=Path.Combine(Folder,current.id+"-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff"));
            File.WriteAllText(path+".txt",current.title+" ("+current.Key+")\n"+note.text+"\n"+choice);
            status="Flagged · note saved";StartCoroutine(Shot(path));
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
        CampaignChoiceTooltip.Attach(b,"What to look for");
    }

    void Draw()
    {
        if(note!=null)draft=note.text;
        var root=CanvasRoot();
        if(!expanded){EyeButton(root);return;}
        bool compact=current.group=="Events"&&!right;
        var p=compact?Panel(root,.034f,.456f,.405f,.379f):Panel(root,right?.713f:.008f,.32f,.279f,.655f);
        Text(p,"WHAT TO LOOK FOR",.04f,.89f,.92f,.1f,23);
        Text(p,current.title,.04f,.795f,.92f,.095f);
        Text(p,current.hint,.045f,.62f,.91f,.17f);
        Text(p,status!=""?status:current.id+"  ·  "+(queue.IndexOf(current)+1)+" / "+queue.Count+
            (pending!=null?"  ·  Follow-up ready":current.group=="Events"?"  ·  "+book.paths.Count(k=>k.StartsWith(current.Key+"/"))+" outcomes seen":""),.02f,.55f,.96f,.065f,16);
        var input=Panel(p,.04f,.45f,.92f,.09f);
        var label=H.Label(input,"",new Vector2(.03f,0),new Vector2(.97f,1),17);
        label.richText=false;label.enableWordWrapping=false;
        note=input.gameObject.AddComponent<TMP_InputField>();note.textViewport=(RectTransform)input;
        note.textComponent=(TextMeshProUGUI)label;note.text=draft;
        var placeholder=H.Label(input,"Optional note for flag",new Vector2(.03f,0),new Vector2(.97f,1),16);
        placeholder.alignment=label.alignment=TextAlignmentOptions.MidlineLeft;
        note.placeholder=placeholder;note.ForceLabelUpdate();
        void Pair(int row,string a,UnityEngine.Events.UnityAction left,string b,UnityEngine.Events.UnityAction other)
        {
            float y=.34f-row*.102f;
            Button(p,a,.04f,y,.445f,.09f,left);Button(p,b,.515f,y,.445f,.09f,other);
        }
        Pair(0,"Flag + capture",Flag,"Reviewed",Mark);
        Pair(1,"Replay",Reload,"New roll",()=>{variation++;Reload();});
        Pair(2,"Review list",Home,pending==null?"Next":"Follow choice",Continue);
        Pair(3,"Switch side",()=>{right=!right;Draw();},"Hide",()=>{expanded=false;Draw();});
    }
    const string Events=@"lifeSails|50A6FEE474|Sails on the Horizon
random23|832F5382A5|The Road from Adrianople
prepAdventurers|E7E22866F7|Siege Preparation — Call on Adventurers
courtLady|DB9B2BADF5|Promiscuous Court Lady
courtLadyLetters|47DB0C99F9|A Letter Left Unburned
courtLadyMarriage|FE81027752|The Wedding and the Whisper
lifeStones|C6F4E8ECD8|The Old Woman and the Stones
lifeSaints|0A5FFC2268|Two Saints upon the Wall
lifeSaintsDebate|D2F599F8D5|An Imperial Opinion
lifeSaintsQuestion|605987BCC9|What Prayer Can Promise
lifeRoof|848EB22EC1|Rain through the Roof
lifeSong|62C1196A3A|A Song from Home
lifeGenerosity|CDA6A783E8|A Merchant's Generosity
combatAssassin|53387641F5|A Blade within Reach
lifeGunner|D5200D596F|The Apprentice Gunner
lifeLights|389864DFF8|Lights across the Water
lifeGunnerResult|747AAB0757|The Gunner's Examination
lifeFalseHope|480D2C0A3E|Sails: False Hope
lifeMorea|17EECD34F8|Sails: Morean Merchants
lifeMercenaries|4FA474CC4B|Sails: Italian Mercenaries
lifeRefugees|0A1CCEE311|Sails: Refugees
lifeBread|62D7E15741|Bread Still Warm
lifeWell|A4148E14CB|A Quarrel at the Well
lifeGhost|BDE2E40225|The Watchman's Ghost
lifeBarrel|5A24963934|A Barrel Without an Owner
lifeBarrelOwner|CB12D536B7|The Barrel's Owner Appears
lifeCobbler|A067F22B13|The Cobbler's Petition
lifeDrawing|A105A37486|A Child's Drawing
lifeCandles|56F35A9924|Someone Has Eaten the Candles
lifeCoin|04FDB035BB|A Soldier's Last Coin
lifeWedding|6BE17DC101|A Wedding Under Arms
lifeOnions|7AD83C0DBA|The Price of Onions
lifeQuiet|2F1DB33348|An Unusually Quiet Morning
lifeSurprise|91853F2367|Too Quiet
lifeInsult|2A4C38BE87|A Fine Insult
lifeTavern|3AB5075774|Evening in a Tavern
lifeTavernPledge|207E0E966F|The Morning After
foodShortage|ADBF628445|The Empty Granary
prepIntelligence|8B650D769F|Siege Preparation — Intelligence
prepScorched|D26AAE3FD0|Siege Preparation — Scorched Earth
prepFortress|7E1F7DA203|A Fortress Rises on the Bosphorus
prepGrain|042D0010D5|Siege Preparation — Overseas Grain Missions
prepGalataGovernor|A5FAA8C0F9|Who Shall Govern Galata?
prepPass|96063D5ED0|Preparation council
galata26|E0F824AA53|Galata Joins the Emperor
galata27|CF52C91A78|Galata Distracts the Turks
galata28|560171B99C|Galata Sends Troops
galata29|12E7A8D12A|Galata Offers a Loan
galata30|09137910FD|Galata Trades with the Turks
galata31|1CD5349125|Galata Sells War Plans
galata32|0EBDB84F03|Galata Opens Its Gates to the Turks
giovanniWarning|4884A5FBBF|Giovanni Asks for Guarantees
giovanniThrone|83E0A69108|The Purple or the Walls
cardinalReturns|DC6DC6B2C3|The Cardinal Returns
random0|34B8DB97DB|An Uneventful Day
random1|321DB66448|Desertion to the Monasteries
random2|8D537457B3|Food Riots in the Merchant Quarter
random3|5A0C46F006|Sudden Storm Hits the City
random4|60C1DC3582|Ottoman Propaganda Spreads through the City
random5|1B6A5B7C2E|A Thunderclap on the Walls
random6|B93538BA5C|Nightly Vigils at Religious Sites
random7|4450D776F0|Food Thief Captured
random8|4760ED4AD9|Gardens Behind the Walls
random8a|95CA984C05|Harvest!
random9|C3B01455FF|Street Poet
random10|E91F15E02A|Citizens Help Repair the Walls
random11|FFA740CB61|Rumours of Reinforcements
random12|628BED571C|Rumours That No One Is Coming
random13|0D05AF0CB1|Surprise Assault Proposal
random14|04E0AE7A6C|Cracks in the Outer Wall
random15|7C08311C6E|Hunt for the Traitor
random16|4EA3E362FE|A Nobleman Takes His Own Life
random17|401878102F|An Enemy Cannon Explodes
random18|83DEC364F2|News from the Fleet
random19|129492D40B|Fire in the City
random20|11DC014067|A Fall from the Scaffold
random21|0073EEA46B|Spoiled Provisions
random22|F056A1E0AA|Rising Tensions among the Soldiers
hardStorm|76889587D9|A Storm at Sea
hardCatastrophicStorm|3DFB963153|A Catastrophic Storm
shah1|898CFE7E33|The Sultan's Return Gift
shah2|1B48B170AD|A Page Sewn Shut
shah3|72B64DA646|The Third Bell
hardCistern|A962AEE428|Filth in the Cistern
hardHorse|120ED40E99|Dead Horse in the Alley
hardRats|08031397B3|Rats in the Flour
hardDead|C2FDC1D504|A Cart of Unburied Dead
hardGrave|31D216A304|A Grave Robbed Twice
hardGrave1|6A4F316C95|The Shroud with the Blue Stitch
hardGrave2|EFF01D33FF|The Dead Man's Linen
hardItch|41277097AD|The Itch after Leave
hardBrothel|13AB7684D7|The Brothel's Complaint
hardWoman|58E10B19C4|A Woman at the Barracks Gate
hardWoman1|1CFE4CDE51|Theodora Remembers
hardFavourite|F7EA00127F|The Captain's Favourite
hardChild|AA1A3153FD|A Child Left at the Tavern
hardCoin|B9D2B6FF08|Pay in Clipped Coin
hardSand|0C84BA7745|A Sack Full of Sand
hardSand1|270360AAF0|Three Seals, One Warehouse
hardSand2|6600DCCCDC|The Levantine Merchant Scheme
hardHead|EEEA03EDA3|A Head beneath the Wall
hardScreams|8F727B832C|Screaming beyond the Gate
hardMissing|9E7D845435|Missing Men at Roll Call
hardMissing1|F2AC44FD05|The Tavern with the Shuttered Door
hardMissing2|67B71ED4F6|Passage for Four
sermonPride|41FF110755|Sermon against the Palace: Pride
sermonGreed|08F7EA96E0|Sermon against the Palace: Greed
sermonLust|EE185955CE|Sermon against the Palace: Lust
sermonEnvy|3D082B9D3C|Sermon against the Palace: Envy
sermonGluttony|B9FD5205BC|Sermon against the Palace: Gluttony
sermonWrath|E2D1284271|Sermon against the Palace: Wrath
sermonSloth|58A952BF8D|Sermon against the Palace: Sloth
story0|095E18A43D|Messenger arrives
story1|436423959B|Mending the Schism
story2|2437D9656C|Siege Preparation - Walls
story3|4E0AD36C98|Artillery Genius
story4|20A1E3E777|Hungry Mouths
story5|418C803CCB|The Genoese Arrive
story6|1855E11344|Siege Preparation — Provisions Planning
story7|229F580376|Siege Preparation — Lord of the Imperial Wardrobe
story8|3F21F82A24|Siege Preparation — Diplomatic Appeal
story9|8F802EDD08|Siege Preparation — Mind over Matter
story10|998CF4A7DE|Siege Preparation — Recruitment
story11|6E7EDCD4EE|Siege Preparation — Morean Orders
story12|BD33F87ACA|Will the Venetian Galleys Stay?
story13|36F681BA48|Siege Preparation — Our Turks
story14|984B7D2652|Siege Preparation — Commander
story15|7B86924286|Siege Preparation — Galata Decision
story16|6AF9E5EE09|Siege Preparation — Assault on the Straitcutter Fortress
story17|50836D6349|Siege Preparation — Greek Fire
story19|CA10AFF030|Siege Preparation — The Great Chain of the Golden Horn
story20|EAF1C6E9F3|Fate of Stadia and Therapia Castles
story21|177080CF3F|The Sultan's Envoy Arrives
story22|442054E8CB|Easter Speech
story23|08C52BE7FE|The Siege Begins
story24|AF66370206|The Ottomans Use Prisoners to Fill the Moat
quietDay|848A60853A|A quiet day";
}
