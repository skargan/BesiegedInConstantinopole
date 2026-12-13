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
    static Texture2D soft,flame,vignette;RawImage shade,sailingShip,wake,warehouseShip,approachingShip;Transform exterior;RawImage[] clouds=new RawImage[6];bool painted;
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
                vignette.SetPixel(x,y,new Color(.008f,.012f,.025f,(.19f+.38f*edge)*(1-.92f*window)));
            }vignette.Apply(false,true);
        }
        shade=Layer(field.transform,"Room corner shade",vignette);
        var sr=shade.rectTransform;sr.anchorMin=Vector2.zero;sr.anchorMax=Vector2.one;sr.offsetMin=sr.offsetMax=Vector2.zero;
        var windows=new GameObject("Exterior window layers",typeof(RectTransform),typeof(CanvasRenderer),typeof(ChamberWindowMask),typeof(Mask));windows.transform.SetParent(field.transform,false);var windowRect=(RectTransform)windows.transform;windowRect.anchorMin=Vector2.zero;windowRect.anchorMax=Vector2.one;windowRect.offsetMin=windowRect.offsetMax=Vector2.zero;windows.GetComponent<ChamberWindowMask>().raycastTarget=false;windows.GetComponent<Mask>().showMaskGraphic=false;exterior=windows.transform;
        // Independent full-frame exterior plate: replacement views keep identical UV alignment.
        var view=Layer(exterior,"Exterior city and water",GetComponent<RawImage>().texture);view.rectTransform.anchorMin=Vector2.zero;view.rectTransform.anchorMax=Vector2.one;view.rectTransform.offsetMin=view.rectTransform.offsetMax=Vector2.zero;
        // Both harbour and wall variants use the original 1341 x 1173 registration.
        var ruins=CouncilArtwork.Load("Ruins");
        intact=Tower("Sound wall",CouncilArtwork.Load("Intact"),
            241,462,249,462,263,462,263,458,284,458,284,462,304,462,304,457,325,457,325,461,345,461,
            345,369,372,366,372,381,382,380,382,364,394,362,394,378,401,377,401,360,417,357,
            417,353,442,353,442,370,452,373,452,358,466,362,466,378,475,379,475,364,488,366,
            488,384,494,385,494,368,511,371,511,516,518,528);
        battered=Tower("Damaged wall",CouncilArtwork.Load("Battered"),
            241,464,249,464,262,464,262,460,284,460,284,477,298,477,300,489,321,477,328,466,345,465,
            345,369,371,367,371,379,391,384,399,376,401,363,430,354,442,358,442,378,454,378,
            467,393,484,389,487,369,510,369,511,520,518,532);
        broken=Tower("Ruined wall",ruins,
            241,452,249,452,293,452,293,469,310,480,328,481,329,466,355,449,368,454,380,417,
            388,409,406,421,431,401,435,353,463,362,485,384,485,419,504,461,512,539,518,553);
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
        var water=CouncilArtwork.Load("Ripples");
        for(int i=0;i<formation.Length;i++){
            shadowsOnWater[i]=Layer(exterior,"Anchorage reflection "+i,soft);
            ripples[i]=Layer(exterior,"Hull ripples "+i,water);
            ripples[i].uvRect=new Rect(0,.27f,1,.52f);
            formation[i]=Layer(exterior,"Ottoman station "+i,galley);
        }
        for(int i=0;i<embers.Length;i++)embers[i]=Layer(exterior,"Harbour spark "+i,soft);
        wake=Layer(exterior,"Merchantman wake",soft);
        reflection=Layer(exterior,"Broken reflection",soft);
        sailingShip=Layer(exterior,"Passing merchantman",atlas);
        warehouseShip=Layer(exterior,"Warehouse coaster",atlas);
        approachingShip=Layer(exterior,"Inbound merchantman",atlas);
        warehouseShip.uvRect=new Rect(.5f,.437f,.5f,.563f);
        approachingShip.uvRect=new Rect(.5f,.437f,-.5f,.563f);
        for(int i=0;i<churchLights.Length;i++)churchLights[i]=Layer(exterior,"Hagia Sophia window "+i,soft);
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
        float phase=i*2.73f,t=Elapsed*(i==0?1:1.29f);
        float signal=.55f*Mathf.Sin(t*2.37f+phase)+.3f*Mathf.Sin(t*4.11f+phase*.7f)+.15f*Mathf.Sin(t*.63f+phase*1.9f);
        float gust=Mathf.Exp(-Mathf.Pow((Mathf.Repeat(t+i*4.9f,27f+i*8)-18f)/.8f,2));
        signal+=Mathf.Sin(t*10.1f+phase)*.24f+Mathf.Sin(t*17.9f+phase)*.14f;
        float strength=1+signal*.14f-gust*.25f;Vector2 wick=i==0?settings.left:settings.right;
        Place(glows[i],wick+new Vector2(i==0?.015f:-.015f,.015f),i==0?new Vector2(.22f,.28f):new Vector2(.20f,.24f),new Color(1,.62f,.23f,settings.glowIntensity*.66f*strength));
        Place(lights[i],i==0?new Vector2(.25f,.47f):new Vector2(.79f,.36f),i==0?new Vector2(.47f,.34f):new Vector2(.48f,.32f),new Color(1,.68f,.31f,settings.glowIntensity*.36f*strength));
        Place(shadows[i],i==0?new Vector2(.045f,.64f):new Vector2(.43f,.10f),i==0?new Vector2(.24f,.87f):new Vector2(.98f,.24f),new Color(.015f,.012f,.025f,settings.shadowIntensity*(1+gust*.12f)));
        Place(flames[i],wick,new Vector2(.018f*(1+signal*.06f+gust*.18f),settings.flameHeight*strength),Color.white,true);flames[i].rectTransform.localRotation=Quaternion.Euler(0,0,wind*(i==0?3:2)+signal*6+gust*(i==0?-15:-12));
    }painted=true;}
    // Art-profile hook: callers can replace the exterior without replacing the room or moving UI.
    public void SetExterior(Texture2D plate){if(exterior==null)return;var view=exterior.Find("Exterior city and water").GetComponent<RawImage>();view.texture=plate??GetComponent<RawImage>().texture;}
    CouncilArtwork intact,battered,broken;
    RawImage openWater;
    CouncilArtwork Tower(string label,Texture plate,params int[] trace){
        var tower=new GameObject(label,typeof(RectTransform),typeof(CouncilArtwork)).GetComponent<CouncilArtwork>();
        tower.transform.SetParent(exterior,false);
        tower.raycastTarget=false;
        tower.texture=plate;
        tower.skyline=new Vector2[trace.Length/2];
        for(int i=0;i<trace.Length;i+=2)tower.skyline[i/2]=new Vector2(trace[i],trace[i+1]);
        var r=tower.rectTransform;
        r.anchorMin=new Vector2(241/CouncilArtwork.W,1-571/CouncilArtwork.H);
        r.anchorMax=r.anchorMin+new Vector2(277/CouncilArtwork.W,221/CouncilArtwork.H)*.85f;
        r.offsetMin=r.offsetMax=Vector2.zero;
        return tower;
    }
    readonly RawImage[] formation=new RawImage[3],shadowsOnWater=new RawImage[3],ripples=new RawImage[3];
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
        intact.enabled=intact.texture&&!battered.enabled&&!broken.enabled;
        openWater.enabled=EffectsAvailable&&openWater.texture&&!chain;
        bool deployed=EffectsAvailable&&besieged&&control==NavalState.Control.Ottoman&&formation[0].texture;
        for(int i=0;i<formation.Length;i++){
            if(!deployed){formation[i].enabled=shadowsOnWater[i].enabled=ripples[i].enabled=false;continue;}
            var hull=formation[i];
            var tex=hull.texture;
            var frame=frames[i];
            hull.uvRect=new Rect(frame.x/tex.width,1-frame.yMax/tex.height,frame.width/tex.width,frame.height/tex.height);
            var position=Station(i,t);
            var size=dimensions[i];
            // Break the sunset reflection directly under the angled keel.
            float swell=Mathf.Sin(t*1.72f+i*2.35f);
            var contact=Pixel(position+new Vector2(-2,size.y*.30f));
            var angle=Quaternion.Euler(0,0,i==0?-23:i==1?-12:22);
            Place(shadowsOnWater[i],contact,Scale(size.x*1.12f,15+2*swell),
                  new Color(.035f,.055f,.14f,.87f));
            shadowsOnWater[i].rectTransform.localRotation=angle;
            if(ripples[i].texture){
                Place(ripples[i],contact,Scale(size.x*(1.31f+.055f*swell),size.y*.354f),
                    new Color(1,.85f,.68f,(i==2?.65f:.58f)+.09f*swell));
                ripples[i].rectTransform.localRotation=Quaternion.Euler(0,0,i==0?-9:i==1?-8:12);
            }else ripples[i].enabled=false;
            Place(hull,Pixel(position),Scale(size.x,size.y),new Color(1,.89f,.82f,1));
            hull.rectTransform.localRotation=Quaternion.Euler(0,0,.8f*Mathf.Sin(t*1.14f+2*i));
        }
        Signals(deployed&&!IsStill,t);
    }

    // Top-left artwork coordinates. The entire hull, sail and shadow stay below the chain.
    static readonly Rect[] frames={new Rect(422,4,515,416),new Rect(280,426,768,402),new Rect(420,830,460,420)};
    static readonly Vector2[] anchors={new Vector2(981,529),new Vector2(1106,512),new Vector2(1121,449)};
    static readonly Vector2[] dimensions={new Vector2(76,60),new Vector2(99,51),new Vector2(52,48)};
    static Vector2 Pixel(Vector2 p)=>new Vector2(p.x/CouncilArtwork.W,1-p.y/CouncilArtwork.H);
    static Vector2 Scale(float x,float y)=>new Vector2(x/CouncilArtwork.W,y/CouncilArtwork.H);
    static Vector2 Station(int i,float t)=>anchors[i]+new Vector2(2.1f*Mathf.Sin(.31f*t+3*i),1.25f*Mathf.Sin(t*1.33f+i*2));

    // Fixed visual score with staggered pairs. No campaign RNG, timers or combat effects.
    static readonly float[] cues={1.7f,5.78f,7.23f,7.76f,13.2f,16.3f,22.85f,23.44f,27.5f,29.03f,35.8f,40.5f,41.1f,41.62f,49.5f};
    static readonly Vector2[] parapets={new Vector2(962,405),new Vector2(1039,392),new Vector2(827,400),new Vector2(909,408)};
    const int Dots=6;
    readonly RawImage[] embers=new RawImage[Dots*3];
    void Signals(bool active,float t){
        int n=0;
        if(active){
            float phase=Mathf.Repeat(t,54f);
            for(int i=0;i<cues.Length;i++){
                float age=phase-cues[i];
                if(age<0||age>1.3f)continue;
                int index=i%3;
                var a=parapets[i%4];
                var b=Station(index,t)+new Vector2(-9,6);
                if(i%2==1){var temp=a;a=b;b=temp;}
                for(int j=0;j<Dots;j++){
                    float u=(age-j*.016f)/(1.02f+.08f*index);
                    if(u<0||u>1)continue;
                    var p=Vector2.Lerp(a,b,u)-Vector2.up*(4*u*(1-u)*(31+7*index));
                    float r=j==0?10:7-j*.6f;
                    Place(embers[n++],Pixel(p),Scale(r,r),new Color(1,.89f-j*.12f,j==0?.48f:.08f,1-j*.14f));
                }
            }
        }
        for(;n<embers.Length;n++)embers[n].enabled=false;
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
    public static Vector2 ShipPoint(float u)=>new Vector2(.374f+.656f*u,.524f+.061f*u*u);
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
            float x=group==0?.298f:group==1?.255f:.313f;
            float y=group==0?.637f:group==1?.596f:.655f;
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
        // The left column hides the entrance. Keep the rigging below the piers.
        float scale=.54f+.14f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.22f,.45f,u))-.11f*u;
        // Crop the incoming sprite at the near edge of the centre arch, including its
        // transparent margin. The sail can emerge without ever crossing the land layer.
        float width=.087f*scale;
        float trim=Mathf.Clamp(.394f-point.x+width*.5f,0,width);
        var uv=new Rect(Mathf.FloorToInt(t/period)%2*.5f+.5f*trim/width,.437f,.5f*(1-trim/width),.563f);
        if(sailingShip.uvRect!=uv)sailingShip.uvRect=uv;
        Place(sailingShip,point+Vector2.right*(trim*.5f),new Vector2(width-trim,.055f*scale),Color.white,true);
        sailingShip.rectTransform.localRotation=Quaternion.Euler(0,0,Mathf.Sin(t*1.7f)*.6f+wind*.75f);
        sailingShip.enabled=EffectsAvailable&&sailingShip.texture&&phaseShip<44&&blockade<100&&!(besieged&&control==NavalState.Control.Ottoman);
        Place(wake,point-new Vector2(.046f*scale,0),new Vector2(.061f+.004f*wind,.004f)*scale,new Color(1,.84f,.61f,.48f));
        Place(reflection,point-Vector2.up*.004f,new Vector2(.069f,.011f)*scale,new Color(.19f,.1f,.12f,.58f));
        // Wake follows behind the stern and must never leak through the left arch.
        wake.enabled=sailingShip.enabled&&point.x-.08f*scale>.394f;
        reflection.enabled=sailingShip.enabled&&point.x-.035f*scale>.394f;
        HarbourTraffic(t);
    }

    readonly RawImage[] churchLights=new RawImage[4];
    static readonly Vector2[] clerestory={
        new Vector2(700,278),new Vector2(710,275),new Vector2(721,278),new Vector2(732,281)
    };

    void HarbourTraffic(float t){
        bool civilian=EffectsAvailable&&blockade<100&&!(besieged&&control==NavalState.Control.Ottoman);
        float cycle=Mathf.Repeat(t,128f);
        Vector2 berth=new Vector2(652,501),pier=new Vector2(876,564);
        float outbound=Mathf.Clamp01((cycle-35)/24);
        float returning=Mathf.Clamp01((cycle-82)/27);
        float leg=cycle<82?outbound:1-returning;
        var coaster=Vector2.Lerp(berth,pier,Mathf.SmoothStep(0,1,leg));
        coaster.y+=11*leg*(1-leg)+.65f*Mathf.Sin(t*1.3f);
        warehouseShip.uvRect=cycle>=82&&cycle<109?new Rect(1,.437f,-.5f,.563f):new Rect(.5f,.437f,.5f,.563f);
        Place(warehouseShip,Pixel(coaster),Scale(21+10*leg,14+7*leg),new Color(.97f,.88f,.76f,.93f),true);
        warehouseShip.enabled=civilian&&warehouseShip.texture&&(cycle<59||cycle>=82);

        float passage=Mathf.Clamp01((cycle-61)/41);
        var inbound=Vector2.Lerp(new Vector2(1181,408),new Vector2(542,569),passage);
        inbound.y+=80*passage*(1-passage);
        Place(approachingShip,Pixel(inbound),Scale(16+20*passage,12+12*passage),new Color(.98f,.90f,.80f,.94f),true);
        approachingShip.enabled=civilian&&approachingShip.texture&&cycle>=61&&cycle<102;

        for(int i=0;i<churchLights.Length;i++){
            float phase=Mathf.Repeat(t,92)-20-3.1f*i;
            float glow=Mathf.SmoothStep(0,1,Mathf.Clamp01(phase/2.5f))*(1-Mathf.SmoothStep(0,1,Mathf.Clamp01((phase-31)/5)));
            Place(churchLights[i],Pixel(clerestory[i]),Scale(7,9),new Color(1,.63f,.21f,.66f*glow));
        }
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
