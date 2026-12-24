using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using static VariableSingleton;

public sealed class DefenceMap:MonoBehaviour
{
    static DefenceMap current;
    RectTransform map,viewport;
    Transform card;
    TMP_Text hint;
    Action returned;
    int tab,qty=1;
    float zoom=1;
    Vector2 lastSize;
    bool greek,pilots,diedo,fromAtlas;
    string notice="";
    static int I(string key)=>DailyLifeEvents.I(key);
    public static bool Close(){
        if(current==null)return false;
        var ui=current;current=null;
        ui.gameObject.SetActive(false);Destroy(ui.gameObject);ui.returned?.Invoke();return true;
    }
    public static void Open(Action after=null,int page=0){
        if(current!=null)return;
        var go=new GameObject("Defence of Constantinople",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster),typeof(Image),typeof(DefenceMap));
        var canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=245;
        var scale=go.GetComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scale.referenceResolution=new Vector2(1600,900);scale.matchWidthOrHeight=.5f;
        ImperialTheme.Panel(go,true);
        current=go.GetComponent<DefenceMap>();current.returned=after;current.fromAtlas=ConstantinopleVicinityUI.IsOpen;
        current.Build(page);
    }
    TMP_Text Text(Transform parent,string s,float x,float y,float right,float top,int size){
        var t=CampaignHUD.Label(parent,s,new Vector2(x,y),new Vector2(right,top),size);
        t.alignment=TextAlignmentOptions.Center;t.enableAutoSizing=true;t.fontSizeMin=14;t.fontSizeMax=size;t.raycastTarget=false;return t;
    }
    void Build(int page){
        Text(transform,"The Defence of Constantinople",.19f,.903f,.81f,.99f,37);
        CampaignHUD.MakeButton(transform,"Vicinity",new Vector2(.016f,.917f),new Vector2(.17f,.98f),()=>{
            bool back=fromAtlas;Close();if(!back)ConstantinopleVicinityUI.Show();
        });
        CampaignHUD.MakeButton(transform,"Return",new Vector2(.83f,.917f),new Vector2(.984f,.98f),()=>Close());
        var frame=CampaignHUD.Panel(transform,"Atlas",new Vector2(.014f,.147f),new Vector2(.74f,.885f));ImperialTheme.Panel(frame,false);
        viewport=(RectTransform)CampaignHUD.Panel(frame.transform,"Viewport",new Vector2(.007f,.012f),new Vector2(.993f,.988f)).transform;
        viewport.gameObject.AddComponent<RectMask2D>();
        map=(RectTransform)new GameObject("City portrait D",typeof(RectTransform),typeof(RawImage)).transform;
        map.SetParent(viewport,false);map.anchorMin=map.anchorMax=Vector2.one*.5f;
        map.GetComponent<RawImage>().texture=Resources.Load<Texture2D>("UI/Maps/DefenceCity");
        var drag=viewport.gameObject.AddComponent<MapDragScrollRect>();drag.viewport=viewport;drag.content=map;drag.inertia=false;drag.movementType=ScrollRect.MovementType.Clamped;drag.scrollSensitivity=0;
        Canvas.ForceUpdateCanvases();Resize(1);
        for(int i=0;i<3;i++){int j=i;float left=.016f+i*.054f;CampaignHUD.MakeButton(transform,new[]{"−","Fit","+"}[i],new Vector2(left,.038f),new Vector2(left+.05f,.105f),()=>Resize(j==1?1:j==0?zoom/1.35f:zoom*1.35f));}
        hint=Text(transform,"",.185f,.015f,.74f,.124f,21);
        card=CampaignHUD.Panel(transform,"Orders",new Vector2(.75f,.025f),new Vector2(.986f,.90f)).transform;ImperialTheme.Panel(card.gameObject,false);
        Paint();Page(page);
    }
    public void Resize(float factor){
        var r=viewport.rect;lastSize=r.size;zoom=Mathf.Clamp(factor,1,3);
        map.sizeDelta=new Vector2(1672,941)*Mathf.Min(r.width/1672,r.height/941)*zoom;
        if(zoom==1)map.anchoredPosition=Vector2.zero;
    }
    void Update(){
        if(viewport==null)return;
        if(lastSize!=viewport.rect.size)Resize(zoom);
        if(RectTransformUtility.RectangleContainsScreenPoint(viewport,Input.mousePosition)&&Input.mouseScrollDelta.y!=0)Resize(zoom*Mathf.Pow(1.15f,Input.mouseScrollDelta.y));
    }
    static void Clear(Transform parent){foreach(Transform child in parent){child.gameObject.SetActive(false);Destroy(child.gameObject);}}
    static Vector2 P(float x,float y)=>new Vector2(x/1672,1-y/941);
    RawImage Icon(string name,float x,float y,float w,float h,string path=null){
        var go=new GameObject(name,typeof(RectTransform),typeof(RawImage));go.transform.SetParent(map,false);
        var img=go.GetComponent<RawImage>();img.rectTransform.anchorMin=P(x-w/2,y+h/2);img.rectTransform.anchorMax=P(x+w/2,y-h/2);img.rectTransform.offsetMin=img.rectTransform.offsetMax=Vector2.zero;
        if(path!=null)img.texture=Resources.Load<Texture2D>(path);
        img.raycastTarget=false;return img;
    }
    void Trace(string label,int page,Color tint,float width,params int[] points){
        var g=new GameObject(label,typeof(RectTransform),typeof(CanvasRenderer),typeof(AtlasTrace)).GetComponent<AtlasTrace>();
        g.transform.SetParent(map,false);g.rectTransform.anchorMin=Vector2.zero;g.rectTransform.anchorMax=Vector2.one;g.rectTransform.offsetMin=g.rectTransform.offsetMax=Vector2.zero;
        g.Init(points,width,tint,on=>{hint.text=on?label:"";},()=>Page(page));
    }
    void Ships(int x,int y,bool imperial,bool inside,int count){
        if(count<=0)return;
        string name=(imperial?"Imperial":"Ottoman")+" · "+(inside?"Golden Horn":"Outer sea")+" · "+count;
        // Group the pennants behind a single strength tablet.
        for(int i=1;i<=Math.Min(2,count-1);i++){
            var sail=Icon("Escort",x-31*i,y-6+12*(i%2),43,43,"UI/Maps/Maritime/sea-"+(imperial?"imperial":"ottoman"));
            sail.color=new Color(.91f,.86f,.76f);
        }
        Icon(name,x,y,65,65,"UI/Maps/Maritime/sea-"+(imperial?"imperial":"ottoman"));
        Icon("Gilt rim",x+38,y+13,60,42).color=new Color(.91f,.71f,.32f);
        var number=Icon("Strength",x+38,y+13,56,38);number.color=imperial?new Color(.025f,.12f,.29f):new Color(.40f,.052f,.041f);
        Text(number.transform,count.ToString(),0,0,1,1,29).fontStyle=FontStyles.Bold;
        Trace(name,3,Color.clear,31,x-31*Math.Min(2,count-1),y,x+38,y+6);
    }
    void Paint(){
        Clear(map);
        Color clear=Color.clear,ink=new Color(.21f,.09f,.025f,.75f);
        bool siege=HasSiegeStarted();
        if(siege){
            var tents=Icon("The Sultan’s camp",192,373,268,203,"UI/Maps/VicinityLocations/camps");tents.uvRect=new Rect(1f/3,.5f,1f/3,.5f);
            Trace("The Sultan’s camp · "+SiegeEngineering.TowerStatus,0,clear,57,123,378,243,373);
            if(GetBoolVariable("bSiegeTower")||GetBoolVariable("bBatteringRam")){
                var works=Icon("Siege works",341,498,159,118,"UI/Maps/VicinityLocations/camps");works.uvRect=new Rect(0,.5f,1f/3,.5f);
            }
        }
        void Wall(string id,string name,int page,params int[] points){
            bool gone=WallRepairRules.Dismantled("f"+id);
            float hp=GetFloatVariable("f"+id);
            bool abandoned=id=="OuterWall"?Instance.EnduringWall.GetCodeName()!=id:id=="MiddleWall"&&Instance.EnduringWall.GetCodeName()=="InnerWall";
            Trace(name+" · "+(gone?"Dismantled":abandoned?"Abandoned":hp.ToString("P0")+" integrity"),page,gone||abandoned?ink:new Color(.65f,.09f,.01f,(1-hp)*.62f),13,points);
        }
        Wall("OuterWall","Theodosian walls",0,634,192,603,237,555,332,506,432,459,548,413,662,394,721,439,731,463,669,512,551,561,435,603,337,646,246,671,194);
        Wall("MiddleWall","Constantinian Wall",0,900,287,880,327,856,397,902,458,934,507,979,584,1009,641);
        Wall("InnerWall","Severan Wall",0,1263,406,1243,444,1225,478,1207,531,1188,592,1208,644);
        float moat=GetFloatVariable("fMoat");
        Trace("Moat · "+moat.ToString("P0")+" protection",0,new Color(.53f,.34f,.13f,(1-moat)*.85f),15,573,230,510,330,466,437,413,546,357,659,354,711);
        Trace("Northern watch · "+DefencePosture.Watch(true).Info.Replace("\n","   "),1,clear,12,556,188,669,204,741,211,809,242,862,282,957,321,1009,341,1053,342,1128,366,1184,395,1263,404,1349,411,1413,379);
        Trace("Southern watch · "+DefencePosture.Watch(false).Info.Replace("\n","   "),2,clear,13,469,739,601,693,716,666,846,642,944,657,1051,653,1137,653,1187,661,1209,644,1279,649,1356,624,1412,587,1463,547,1400,401);
        if(Horn.Chain){
            Trace("The Great Chain · intact",3,ink,5,1299,318,1411,385);
            for(int i=1;i<13;i++)Icon("Chain float",1299+8.6f*i,318+5.15f*i,5,5).color=new Color(.9f,.73f,.39f);
        }
        if(Horn.Known)Trace("The road behind Galata · Inspect slipways",6,new Color(.42f,.11f,.025f,.95f),10,779,143,867,68,1009,46,1285,69,1378,141);
        Trace("Galata · "+GetFloatVariable("fGalataRep").ToString("P0")+" goodwill",4,clear,56,955,163,1178,209);
        Icon("Palace seal",739,237,32,32,"UI/Maps/Landmarks/map-palace");
        Icon("Hagia Sophia",1355,494,32,32,"UI/Maps/Landmarks/map-church");
        Trace("Blachernae · Imperial Palace",0,clear,31,712,246,757,262);
        Trace("Hagia Sophia",0,clear,28,1336,498,1377,499);
        Ships(646,122,false,true,Horn.Theirs);Ships(1067,289,true,true,Horn.Ours);
        Ships(807,828,false,false,Horn.Enemy);Ships(1430,746,true,false,Horn.Outside);
    }
    Button Order(string label,int i,Action action,bool enabled=true,string tip=null,float left=.045f,float right=.955f){
        float top=.685f-i*.082f;
        var b=CampaignHUD.MakeButton(card,label,new Vector2(left,top-.074f),new Vector2(right,top),()=>action());
        b.interactable=enabled;if(tip!=null)CampaignChoiceTooltip.Attach(b,tip);
        var t=b.GetComponentInChildren<TMP_Text>();t.enableAutoSizing=true;t.fontSizeMin=14;t.fontSizeMax=23;
        return b;
    }
    void Resolve(string message){notice=message;Paint();Page(tab);}
    void Step(string name,int row,int value,int max,Action<int> put,int min=0){
        Order("−",row,()=>put(value-1),value>min,null,.045f,.21f);
        Text(card,name,.215f,.611f-row*.082f,.785f,.685f-row*.082f,21);
        Order("+",row,()=>put(value+1),value<max,null,.79f,.955f);
    }
    void Page(int page){
        tab=page;Clear(card);
        bool siege=HasSiegeStarted();
        string header=new[]{"Defence of the City","Northern watch","Southern watch","Fleet command","Behind Galata","Fireships","The road behind Galata"}[page];
        string body=$"Golden Horn · {Horn.State}\n{NavalState.SeaControl}\n{DefencePosture.Summary}";
        if(page==0){
            Order("Northern watch",0,()=>Page(1),DefencePosture.Watch(true).Ships>0,"No garrison is needed while the northern waters are clear.");
            Order("Southern watch",1,()=>Page(2),DefencePosture.Watch(false).Ships>0);
            Order("Fleet command",2,()=>Page(3));
            Order("Behind Galata",3,()=>Page(4),Horn.Known||Horn.Quiet);
            Order(DefencePosture.Dismounted?"Cavalry · Dismounted":"Cavalry · Mounted",4,()=>{SetInt("iWallCavalry",DefencePosture.Dismounted?0:1);Page(0);},true,"Cavalry can ride out on sorties or reinforce the waterfront. Dismounted riders also fight at the land walls.");
        }else if(page==1||page==2){
            bool north=page==1;var c=DefencePosture.Watch(north);string key=DefencePosture.Key(north);
            body=c.Info;
            if(c.Ships>0){
                Step("Order · "+I(key)*10+"%",0,I(key),10,v=>{SetInt(key,v);Paint();Page(page);});
                Step("Guns · "+I(key+"Guns"),1,I(key+"Guns"),Mathf.Min(10,c.Guns+DefencePosture.LandGuns),v=>{SetInt(key+"Guns",v);Paint();Page(page);});
                Text(card,$"Land walls\n{DefencePosture.LandArchers} archers · {DefencePosture.LandInfantry} infantry\n{DefencePosture.LandGuns} guns\n\nEach ship calls for five archers and ten infantry. The southern watch draws first.",.06f,.23f,.94f,.49f,20);
            }
        }else if(page==3){
            body=$"Golden Horn · {Horn.State}\nInside   {Horn.Ours} Imperial · {Horn.Theirs} Ottoman\nAt sea   {Horn.Outside} Imperial · {Horn.Enemy} Ottoman\n"+(Horn.Passage!=0?Math.Abs(Horn.Passage)+" crossing the chain":NavalState.SeaControl);
            if(Horn.Chain&&Horn.Passage==0&&siege&&Math.Max(Horn.Ours,Horn.Outside)>0){
                int max=Math.Max(Horn.Ours,Horn.Outside);qty=Mathf.Clamp(qty,1,max);
                Step("Ships · "+qty,0,qty,max,v=>{qty=v;Page(3);},1);
                void Transfer(int n,int row){
                    Order(n>0?"Enter the Horn":"Put out to sea",row,()=>Resolve(Horn.Transfer(n)),n>0?n<=Horn.Outside:!Horn.BattleReady&&-n<=Horn.Ours,
                        n<0&&Horn.BattleReady?"Resolve the harbour battle before sailing out.":$"Arrival tomorrow · {Horn.Risk}% risk of interception.\nIf unopposed · {Horn.Ours+n} inside, {Horn.Outside-n} outside.");
                }
                Transfer(qty,1);Transfer(-qty,2);
            }
            Order(Horn.Chain?"Force harbour battle":"Force fleet battle",3,()=>Resolve(Horn.Battle()),Horn.BattleReady,"Both fleets fight until one is lost or twenty exchanges pass. Damaged survivors leave the line.");
            Order("Fit out fireships",4,()=>Page(5),Horn.CanFire);
            if(Horn.Known&&notice.Length==0)Order("Inspect slipways",5,()=>Page(6));
        }else if(page==4){
            body=Horn.Known?"The Sultan’s men have laid a timber road behind Galata.\n"+(Horn.Pause>0?$"Hauling stopped for {Horn.Pause} days.":I("iOttHornWorks")>=100?"The road is open.":"Work continues on the ridge."):"Galata · "+GetFloatVariable("fGalataRep").ToString("P0")+" goodwill";
            if(Horn.Quiet){
                Order("Send a patrol",0,()=>Resolve("The last carts vanished over the ridge. Our watch cannot see beyond it."));
                Order("Ask our agents · Six needed",1,()=>Resolve(Horn.Investigate(false)),I("iSpies")>=6);
                Order("Ask Galata · 85% goodwill",2,()=>Resolve(Horn.Investigate(true)),GetFloatVariable("fGalataRep")>=.85f);
            }
            if(Horn.Known)Order("Inspect the route",3,()=>Page(6));
            Order("Keep the usual watch",4,()=>Close());
        }else if(page==5){
            body="The enemy lies close under the far bank. One hull full of pitch may set the anchorage ablaze. We risk up to three ships.";
            Order("Diedo · "+(diedo?"In command":"Off"),0,()=>{diedo=!diedo;Page(5);},CourtRoster.InService(1));
            Order("Galata pilots · "+(pilots?"Yes":"No"),1,()=>{pilots=!pilots;Page(5);});
            Order("Greek Fire · "+(greek?"5 ammunition":"Off"),2,()=>{greek=!greek;Page(5);},TechnologySystem.Has("GreekFire")&&I("iAmmunition")>=5);
            for(int i=0;i<2;i++){
                bool prep=i==1;int leak=(prep?15:5)+(pilots?10:0);
                Order((prep?"Tomorrow · 40 materials":"Tonight")+"\n"+leak+"% exposed · "+Horn.FireChance(prep,pilots,diedo)+"% if unseen",3+i,()=>{tab=3;Resolve(Horn.Fire(prep,greek,pilots,diedo));},Horn.CanFire&&(!prep||I("iMaterials")>=40));
            }
        }else{
            body=I("iPortSurvey")>0?$"Road laid · {I("iOttHornWorks")}%\nNext crossing · up to {(I("iOttHornWorks")>=100?Math.Min(5,Horn.Enemy):Math.Min(20,(Horn.Enemy+3)/4))} vessels":"A winding track of greased timbers leads to the water.";
            Order("Ask Galata to recall the carters\n−5 goodwill · Delay 3 days",3,()=>Resolve(Horn.Appeal()),Horn.Pause==0&&GetFloatVariable("fGalataRep")>=.85f,"Requires 85% goodwill.");
            Order("Send the Guard · 60%\n30 needed · Lose 1–15 Guards",4,()=>Resolve(Horn.Raid()),I("iVarangians")>=30&&I("iPortRaid")<=Horn.Day&&Horn.Pause==0,"Success burns unfinished works and halts hauling for seven days.");
            Order("Survey the road · 1 secret",0,()=>{ChangeInt("iSecrets",-1);SetInt("iPortSurvey",1);Page(6);},I("iSecrets")>=1&&I("iPortSurvey")==0);
            Order("Cut the ropes · "+Horn.Odds+"%\n2 secrets · 2,500 gold · 5–10 days",1,()=>Resolve(Horn.Sabotage()),Horn.Pause==0&&I("iSecrets")>=2&&I("iMoney")>=2500&&I("iPortRaid")<=Horn.Day);
            Order("Prepare an ambush\n5 ammunition · 20 materials",2,()=>{ChangeInt("iAmmunition",-5);ChangeInt("iMaterials",-20);SetInt("iPortAmbush",1);Resolve("The first harbour attack will have three extra rolls, or fireships gain 10 points of surprise.");},I("iPortAmbush")==0&&I("iAmmunition")>=5&&I("iMaterials")>=20);
        }
        Text(card,header,.025f,.902f,.975f,.99f,28).color=ImperialTheme.Gold;
        Text(card,body,.04f,.70f,.96f,.905f,22);
        Text(card,notice,.04f,.117f,.96f,.265f,19);notice="";
        if(page!=0)Order("Defence of the City",7,()=>Page(0));
        else Text(card,"Select a wall or fleet to issue orders.",.05f,.105f,.95f,.20f,20);
    }
}
