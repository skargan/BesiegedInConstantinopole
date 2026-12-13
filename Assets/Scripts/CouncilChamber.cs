using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

// Decorative UI only. Normalised painting coordinates; no simulation or random stream access.
public sealed class CouncilChamber : MonoBehaviour
{
    [Serializable] public class Settings {public Vector2 left=new Vector2(.2153f,.7344f),right=new Vector2(.9147f,.508f);public float flameHeight=.028f,glowIntensity=.24f,shadowIntensity=.16f;}
    public Settings settings=new Settings();
    public bool ForceStill,EffectsAvailable=true;
    public float Elapsed {get;private set;}
    public bool IsStill=>ForceStill||platformStill||PlayerPrefs.GetInt("Besieged.ReducedMotion",0)!=0||!SceneParticles.Enabled;
    bool platformStill;float preferenceTimer;RawImage[] flames=new RawImage[2],glows=new RawImage[2],lights=new RawImage[2],shadows=new RawImage[2];
    static Texture2D soft,flame,vignette;RawImage shade,sailingShip,wake;Transform exterior;RawImage[] clouds=new RawImage[6];bool painted;
    public static CouncilChamber Create(Transform parent){
        var panel=CampaignHUD.Panel(parent,"Council chamber",new Vector2(.239f,.012f),new Vector2(.761f,.942f));panel.GetComponent<Image>().color=ImperialTheme.Navy;panel.GetComponent<Image>().raycastTarget=false;panel.AddComponent<RectMask2D>();
        var image=new GameObject("Chamber painting",typeof(RectTransform),typeof(RawImage),typeof(AspectRatioFitter));image.transform.SetParent(panel.transform,false);
        var rect=(RectTransform)image.transform;rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);rect.anchoredPosition=Vector2.zero;
        var painting=image.GetComponent<RawImage>();painting.raycastTarget=false;
        painting.texture=CouncilArtwork.Load("Room");
        if(painting.texture==null)painting.texture=Resources.Load<Texture2D>("UI/MidnightMosaic/Scenes/council-chamber");bool dedicated=painting.texture!=null;
        if(!dedicated)painting.texture=Resources.Load<Texture2D>("UI/MidnightMosaic/Locations/palace-interior");
        var fit=image.GetComponent<AspectRatioFitter>();fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent;fit.aspectRatio=painting.texture==null?1:(float)painting.texture.width/painting.texture.height;
        image.AddComponent<RectMask2D>();var component=image.AddComponent<CouncilChamber>();
        var config=Resources.Load<TextAsset>("Content/CouncilChamber");if(config!=null)component.settings=JsonUtility.FromJson<Settings>(config.text);
        component.settings.left=new Vector2(189f/1341,1-511f/1173);
        component.settings.right=new Vector2(1234f/1341,1-743f/1173);
        component.settings.flameHeight=.038f;
        component.EffectsAvailable=dedicated;component.Initialise();return component;
    }
    void Initialise(){
        if(soft==null)soft=Texture(false);if(flame==null)flame=Texture(true);
        // A separate canvas keeps animated vertices away from the surrounding menu/quote geometry.
        var field=new GameObject("Candle effects",typeof(RectTransform),typeof(Canvas));field.transform.SetParent(transform,false);var r=(RectTransform)field.transform;r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;
        if(vignette==null){
            vignette=new Texture2D(128,128,TextureFormat.RGBA32,false);vignette.wrapMode=TextureWrapMode.Clamp;
            for(int y=0;y<128;y++)for(int x=0;x<128;x++){
                float u=x/127f,v=y/127f;
                float edge=Mathf.Clamp01(Mathf.Pow(Mathf.Abs(u-.5f)*2,2)+Mathf.Pow(Mathf.Abs(v-.5f)*2,2));
                float window=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.42f,.65f,u))*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.52f,.75f,v));
                vignette.SetPixel(x,y,new Color(.008f,.012f,.025f,(.14f+.38f*edge)*(1-.92f*window)));
            }vignette.Apply(false,true);
        }
        shade=Layer(field.transform,"Room corner shade",vignette);
        var sr=shade.rectTransform;sr.anchorMin=Vector2.zero;sr.anchorMax=Vector2.one;sr.offsetMin=sr.offsetMax=Vector2.zero;
        var windows=new GameObject("Exterior window layers",typeof(RectTransform),typeof(CanvasRenderer),typeof(ChamberWindowMask),typeof(Mask));windows.transform.SetParent(field.transform,false);var windowRect=(RectTransform)windows.transform;windowRect.anchorMin=Vector2.zero;windowRect.anchorMax=Vector2.one;windowRect.offsetMin=windowRect.offsetMax=Vector2.zero;windows.GetComponent<ChamberWindowMask>().raycastTarget=false;windows.GetComponent<Mask>().showMaskGraphic=false;exterior=windows.transform;
        // Independent full-frame exterior plate: replacement views keep identical UV alignment.
        var view=Layer(exterior,"Exterior city and water",GetComponent<RawImage>().texture);view.rectTransform.anchorMin=Vector2.zero;view.rectTransform.anchorMax=Vector2.one;view.rectTransform.offsetMin=view.rectTransform.offsetMax=Vector2.zero;
        // Both harbour and wall variants use the original 1341 x 1173 registration.
        var ruins=CouncilArtwork.Load("Ruins");
        battered=Patch("Damaged wall",CouncilArtwork.Load("Battered"),249,351,518,571);
        broken=Patch("Ruined wall",ruins,249,351,518,571);
        openWater=Patch("Open channel",ruins,1048,380,1182,425);
        var atlas=CouncilArtwork.Load("Harbour");
        for(int i=0;i<clouds.Length;i++){
            clouds[i]=Layer(exterior,"Window haze "+i,atlas);
            clouds[i].uvRect=new Rect(i%2*.5f,0,.5f,.39f);
        }
        weather=Layer(exterior,"Sea haze",soft);
        for(int i=0;i<smoke.Length;i++)smoke[i]=Layer(exterior,"Distant smoke "+i,soft);
        for(int i=0;i<glints.Length;i++)glints[i]=Layer(exterior,"Sun on water "+i,soft);
        for(int i=0;i<2;i++){
            shadows[i]=Layer(field.transform,"Candle shadow "+i,soft);lights[i]=Layer(field.transform,"Table light "+i,soft);glows[i]=Layer(field.transform,"Candle glow "+i,soft);flames[i]=Layer(field.transform,"Anchored flame "+i,flame);
        }
        var galley=CouncilArtwork.Load("Galley");
        for(int i=0;i<patrol.Length;i++){
            trails[i]=Layer(exterior,"Patrol wake "+i,soft);
            patrol[i]=Layer(exterior,"Ottoman patrol "+i,galley);
        }
        wake=Layer(exterior,"Merchantman wake",soft);
        reflection=Layer(exterior,"Broken reflection",soft);
        sailingShip=Layer(exterior,"Passing merchantman",atlas);
        windows.transform.SetSiblingIndex(0);
        ReadPreference();Render();
    }
    RawImage Layer(Transform parent,string name,Texture texture){var go=new GameObject(name,typeof(RectTransform),typeof(RawImage));go.transform.SetParent(parent,false);var im=go.GetComponent<RawImage>();im.texture=texture;im.raycastTarget=false;return im;}
    static Texture2D Texture(bool fire){
        int w=64,h=fire?128:64;var t=new Texture2D(w,h,TextureFormat.RGBA32,false);t.name=fire?"Chamber flame":"Chamber soft light";t.wrapMode=TextureWrapMode.Clamp;t.filterMode=FilterMode.Bilinear;
        for(int y=0;y<h;y++)for(int x=0;x<w;x++){
            float u=(x+.5f)/w,v=(y+.5f)/h,a;
            if(fire){float width=.36f*Mathf.Pow(Mathf.Sin(Mathf.PI*v),.7f)*(1-.65f*v);a=Mathf.Clamp01((1-Mathf.Abs(u-.5f)/Mathf.Max(.001f,width))*4)*Mathf.Clamp01(v*16)*Mathf.Clamp01((1-v)*12);t.SetPixel(x,y,new Color(1,Mathf.Lerp(.59f,1,1-v),Mathf.Lerp(.08f,.85f,1-v),a));}
            else {float d=Vector2.Distance(new Vector2(u,v),new Vector2(.5f,.5f))*2;a=Mathf.Pow(Mathf.Clamp01(1-d*d),3);t.SetPixel(x,y,new Color(1,1,1,a));}
        }t.Apply(false,true);return t;
    }
    void Place(RawImage im,Vector2 point,Vector2 size,Color tint,bool anchored=false){var r=im.rectTransform;Vector2 area=((RectTransform)transform).rect.size;r.anchorMin=r.anchorMax=point;r.pivot=anchored?new Vector2(.5f,0):new Vector2(.5f,.5f);r.anchoredPosition=Vector2.zero;r.sizeDelta=Vector2.Scale(size,area);im.color=tint;im.enabled=EffectsAvailable;}
    void Render(){if(flames[0]==null)return;
        shade.enabled=EffectsAvailable;
        float wind=Mathf.Sin(Elapsed*.79f)*.6f+Mathf.Sin(Elapsed*2.7f)*.23f;
        Harbour(wind);
        for(int i=0;i<2;i++){
        float phase=i*2.73f,t=Elapsed;float signal=.55f*Mathf.Sin(t*2.37f+phase)+.3f*Mathf.Sin(t*4.11f+phase*.7f)+.15f*Mathf.Sin(t*.63f+phase*1.9f);
        float gust=Mathf.Exp(-Mathf.Pow((Mathf.Repeat(t+i*.32f,27f)-18f)/.8f,2));
        signal+=Mathf.Sin(t*10.1f+phase)*.24f+Mathf.Sin(t*17.9f+phase)*.14f;
        float strength=1+signal*.14f-gust*.25f;Vector2 wick=i==0?settings.left:settings.right;
        Place(glows[i],wick+new Vector2(i==0?.015f:-.015f,.015f),i==0?new Vector2(.22f,.28f):new Vector2(.20f,.24f),new Color(1,.62f,.23f,settings.glowIntensity*.66f*strength));
        Place(lights[i],i==0?new Vector2(.25f,.47f):new Vector2(.79f,.36f),i==0?new Vector2(.47f,.34f):new Vector2(.48f,.32f),new Color(1,.68f,.31f,settings.glowIntensity*.36f*strength));
        Place(shadows[i],i==0?new Vector2(.045f,.64f):new Vector2(.43f,.10f),i==0?new Vector2(.24f,.87f):new Vector2(.98f,.24f),new Color(.015f,.012f,.025f,settings.shadowIntensity*(1+gust*.12f)));
        Place(flames[i],wick,new Vector2(.018f*(1+signal*.06f+gust*.18f),settings.flameHeight*strength),Color.white,true);flames[i].rectTransform.localRotation=Quaternion.Euler(0,0,wind*7+signal*6+gust*(i==0?-15:-12));
    }painted=true;}
    // Art-profile hook: callers can replace the exterior without replacing the room or moving UI.
    public void SetExterior(Texture2D plate){if(exterior==null)return;var view=exterior.Find("Exterior city and water").GetComponent<RawImage>();view.texture=plate??GetComponent<RawImage>().texture;}
    RawImage battered,broken,openWater;
    readonly RawImage[] patrol=new RawImage[2],trails=new RawImage[2];
    bool besieged,chain=true;
    NavalState.Control control;
    float health=1;

    RawImage Patch(string label,Texture plate,float left,float top,float right,float bottom){
        var im=Layer(exterior,label,plate);
        var rect=im.rectTransform;
        rect.anchorMin=new Vector2(left/CouncilArtwork.W,1-bottom/CouncilArtwork.H);
        rect.anchorMax=new Vector2(right/CouncilArtwork.W,1-top/CouncilArtwork.H);
        rect.offsetMin=rect.offsetMax=Vector2.zero;
        im.uvRect=Rect.MinMaxRect(rect.anchorMin.x,rect.anchorMin.y,rect.anchorMax.x,rect.anchorMax.y);
        return im;
    }

    void RenderDefences(float t){
        battered.enabled=EffectsAvailable&&battered.texture&&health<.75f&&health>=.4f;
        broken.enabled=EffectsAvailable&&broken.texture&&health<.4f;
        openWater.enabled=EffectsAvailable&&openWater.texture&&!chain;
        // Two offset journeys. The outer lane stays seaward of the floating chain.
        for(int i=0;i<patrol.Length;i++){
            bool visible=EffectsAvailable&&patrol[i].texture&&besieged&&control==NavalState.Control.Ottoman;
            if(!visible){patrol[i].enabled=trails[i].enabled=false;continue;}
            float u=Mathf.Repeat(t/72f+.19f+i*.5f,1);
            float scale=i==0?1:.76f;
            var point=new Vector2(.99f-.63f*u,.545f+.015f*i-.016f*u+.0009f*Mathf.Sin(t*1.6f+i));
            Place(patrol[i],point,new Vector2(.104f,.044f)*scale,new Color(1,.87f,.73f,.98f),true);
            Place(trails[i],point+new Vector2(.054f,.003f)*scale,new Vector2(.06f,.004f)*scale,new Color(1,.82f,.62f,.42f));
        }
    }

    RawImage weather,reflection;
    readonly RawImage[] glints=new RawImage[18],smoke=new RawImage[12];
    int blockade,severity,age,month,weatherBand;
    bool hungry;
    float refreshAt;
    void ReadCity(){
        if(!VariableSingleton.IsInitialized)return;
        var date=VariableSingleton.GetDate();
        month=date.Month;
        weatherBand=((date.DayOfYear/3)*17+date.Year)%7;
        besieged=VariableSingleton.HasSiegeStarted();
        health=VariableSingleton.Instance.EnduringWall.GetHealth();
        control=NavalState.Dominance;
        chain=VariableSingleton.GetBoolVariable("bGoldenHornChain");
        blockade=besieged?SiegeTreasury.Blockade:0;
        int hit=VariableSingleton.CouncilValue("iCouncilImpact");
        age=hit>0?VariableSingleton.SiegeDay-hit:100;

        severity=VariableSingleton.CouncilValue("iCouncilSeverity");
        hungry=SharedProvisions.CityDays<14;
    }
    public static Vector2 ShipPoint(float u)=>new Vector2(.39f+.64f*u,.527f+.048f*u*u);
    void Harbour(float wind){
        if(Time.unscaledTime>=refreshAt){ReadCity();refreshAt=Time.unscaledTime+.5f;}
        float t=Elapsed;
        RenderDefences(t);
        bool winter=month==12||month<=2;
        float haze=weatherBand==0?.23f:weatherBand<3?.12f:.045f;
        Place(weather,new Vector2(.57f,.735f),new Vector2(1.35f,.86f),
            new Color(winter?.67f:.95f,.77f,winter?.98f:.64f,haze+(winter?.05f:0)));
        for(int i=0;i<clouds.Length;i++){
            float phase=Mathf.Repeat(t/(146+i*11)+i*.38197f,1);
            float fade=Mathf.SmoothStep(0,1,Mathf.Min(phase,1-phase)*6);
            Place(clouds[i],new Vector2(-.19f+phase*1.52f,.808f+(i%3)*.035f),
                new Vector2(.39f+i*.022f,.075f),new Color(.97f,.81f,.82f,fade*(.31f+haze)));
        }
        for(int i=0;i<glints.Length;i++){
            float x=.863f+.036f*Mathf.Sin(53*i+wind*.22f);
            Place(glints[i],new Vector2(x,.581f+i*.0051f),new Vector2(.02f+.019f*Mathf.Sin(i*7+t),.0025f),
                new Color(1,.75f,.36f,.25f+.22f*Mathf.Sin(t*2.1f+i*5)));
        }
        for(int i=0;i<smoke.Length;i++){
            int group=i/4;
            float p=Mathf.Repeat(t/8+i*.25f,1);
            float x=group==0?.32f:group==1?.276f:.35f;
            float y=group==0?.655f:group==1?.609f:.685f;
            bool plume=besieged&&health<.99f&&age>=0&&age<3&&severity>group*5;
            if(i%4==0){
                Place(smoke[i],new Vector2(x,y),new Vector2(.065f,.052f),new Color(.11f,.065f,.08f,
                    Mathf.Clamp01((1-health)*1.5f-group*.3f)*.42f));
            }else Place(smoke[i],new Vector2(x+p*(.034f+.01f*wind),y+.128f*p),new Vector2(.036f+.056f*p,.09f),
                new Color(.2f,.15f,.19f,plume?.44f*(1-age/3f)*Mathf.Sin(p*Mathf.PI):0));
        }
        float period=blockade>=75?164:(blockade>0||(hungry&&besieged))?95:64;
        float phaseShip=Mathf.Repeat(t,period),u=Mathf.Clamp01(phaseShip/44);
        var point=ShipPoint(u);point.y+=.00085f*Mathf.Sin(t*1.83f);
        float scale=(1-.39f*u)*Mathf.SmoothStep(.31f,1,Mathf.Clamp01(u*8));
        var uv=new Rect(Mathf.FloorToInt(t/period)%2*.5f,.437f,.5f,.563f);
        if(sailingShip.uvRect!=uv)sailingShip.uvRect=uv;
        Place(sailingShip,point,new Vector2(.087f,.055f)*scale,Color.white,true);
        sailingShip.rectTransform.localRotation=Quaternion.Euler(0,0,Mathf.Sin(t*1.7f)*.6f+wind*.75f);
        sailingShip.enabled=EffectsAvailable&&sailingShip.texture&&phaseShip<44&&blockade<100;
        Place(wake,point-new Vector2(.046f*scale,0),new Vector2(.061f+.004f*wind,.004f)*scale,new Color(1,.84f,.61f,.48f));
        Place(reflection,point-Vector2.up*.004f,new Vector2(.069f,.011f)*scale,new Color(.19f,.1f,.12f,.58f));
        wake.enabled=reflection.enabled=sailingShip.enabled;
    }
    void Update(){preferenceTimer+=Time.unscaledDeltaTime;if(preferenceTimer>2){preferenceTimer=0;ReadPreference();}if(!IsStill&&EffectsAvailable){Elapsed+=Mathf.Min(Time.unscaledDeltaTime,.05f);Render();}else if(!painted||Time.unscaledTime>=refreshAt)Render();}
    void OnEnable(){refreshAt=0;ReadPreference();painted=false;}
    void OnRectTransformDimensionsChange(){painted=false;if(flames[0]!=null)Render();}
    void ReadPreference(){
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        try{bool enabled;if(SystemParametersInfo(0x1042,0,out enabled,0))platformStill=!enabled;}catch{platformStill=false;}
#endif
    }
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
    [DllImport("user32.dll",SetLastError=true)]static extern bool SystemParametersInfo(uint action,uint param,[MarshalAs(UnmanagedType.Bool)]out bool value,uint flags);
#endif
}
