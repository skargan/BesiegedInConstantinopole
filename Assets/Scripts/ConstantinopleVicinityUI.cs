using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// A closer illustrated atlas and routes to existing screens, not a second siege simulation.
public sealed class ConstantinopleVicinityUI:MonoBehaviour
{
    public sealed class Site {public string Id,Name,Text,Route;public Vector2 Point;public int Size;public Site(string id,string name,float x,float y,string text,string route="",int size=24){Id=id;Name=name;Point=new Vector2(x,1-y);Text=text;Route=route;Size=size;}}
    // Anchors calibrated to the final painting; the source coast guide/projection is retained in documentation.
    public static readonly Site[] Sites={
        new Site("city","Constantinople",.472f,.524f,"The imperial city stands between the Golden Horn and the Sea of Marmara, behind its land and sea walls.","palace",40),
        new Site("galata","Galata",.489f,.455f,"The Genoese colony faces Constantinople across the sheltered water of the Golden Horn.","galata",27),
        new Site("rumeli","Strait-Cutter Fortress",.574f,.292f,"The new towers on the European shore command the narrow passage beside the older Anatolian fortress.","rumeli",25),
        new Site("anadolu","Anadolu Hisarı",.616f,.307f,"Bayezid I built this fortress where the Göksu meets the Bosphorus in the 1390s. It guards the Asian bank at the narrowest crossing. A second fortress on the European bank would put both shores in Ottoman hands and threaten the Black Sea grain ships on which Constantinople depends.","visit"),
        new Site("therapia","Therapia Castle",.586f,.126f,"Therapia guards a sheltered bay north of Constantinople. Its garrison faces a hard choice as the Sultan approaches. Men recalled from this outpost can defend the capital. Men who stay can buy it time.","visit"),
        new Site("chrysopolis","Chrysopolis",.545f,.487f,"At Chrysopolis in 324, Constantine defeated Licinius and became sole ruler of the Roman Empire. The Ottomans regained the crossing in 1420. The treaty of 1424 confirmed their hold. By day the ferries carry the Sultan’s men and horses. After dark, Chrysopolis is a hub of the Turkish black market. For the right price, its boatmen will slip sacks of grain across to Constantinople.","visit"),
        new Site("chalcedon","Chalcedon",.565f,.575f,"Older than Byzantium itself, Chalcedon gave its name to the church council of 451, whose decree on the nature of Christ still divides Christians a thousand years later. Its coast faces the capital across the entrance to the Bosphorus. With this shore in Ottoman hands, ships approaching from the Marmara can be seen long before they reach the city.","visit"),
        new Site("blachernae","Blachernae",.444f,.482f,"The imperial palace quarter occupies the northwestern edge of the city, where the land walls meet the Golden Horn.","palace"),
        // Director-selected coastal anchor for the fictionalised Fortress Stadia.
        new Site("stadia","Fortress Stadia",.08f,.63f,"Three unequal towers rise from a rock above the Marmara, their parapets linked along the narrow ridge. Below them, a small courtyard shelters the garrison and its stores. From these walls the watch can follow sails along the coast and riders crossing the countryside towards Constantinople.","visit"),
        // Display anchor brought inside the illustrated atlas edge.
        new Site("prinkipo","Prinkipo",.675f,.955f,"Pine-covered Prinkipo rises from the Sea of Marmara, the largest of the Princes’ Islands. Fishermen work its shore beneath a modest fortified refuge. From the capital, the island may seem remote from the quarrels of emperors. Yet its boats, inhabitants and little garrison are exposed to any fleet that commands these waters.","visit"),
        new Site("satyros","Monastery of Satyros",.6686f,.7396f,"Upon these ancient vaults, Patriarch Ignatios founded a sanctuary dedicated to the Archangel Michael. Once a monument to imperial devotion, Satyros now stands weathered and largely forgotten. Beneath its ruined church, immense cisterns and silent chambers preserve the craftsmanship of earlier centuries.","visit"),
        new Site("auxentios","Mount Auxentios",.7327f,.6537f,"For centuries, ascetics withdrew to this mountain to seek wisdom beyond the quarrels of emperors and kingdoms. Its monasteries witnessed the struggles over sacred images and the divisions of the Roman Church. Though many sanctuaries have fallen silent, the mountain still commands a view of the City across the waters.","visit"),
        new Site("aydos","Aydos Castle — Aetos",.8550f,.7196f,"The fortress of Aetos once guarded the imperial roads of Bithynia. More than a century has passed since its towers fell to the Ottoman warriors. The descendants of those who once served Constantinople now live beneath another sovereign, and the roads below the castle carry merchants, soldiers and news from inland Anatolia.","visit"),
        new Site("horn","Golden Horn",.441f,.393f,"The long inlet shelters the city's shipping between Constantinople and Galata.","fleet",23)
    };
    static GameObject root;Transform detail;RectTransform map;Vector2 fit;float zoom=1;
    public static bool IsOpen=>root!=null;
    public static bool Close(){if(VicinityLocations.Close())return true;if(root==null)return false;root.SetActive(false);Destroy(root);root=null;return true;}
    public static void Show(){
        VicinityLocations.Close();Close();root=new GameObject("Vicinity of Constantinople",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster),typeof(Image),typeof(ConstantinopleVicinityUI));
        root.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;root.GetComponent<Canvas>().sortingOrder=235;
        var scaler=root.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1600,900);scaler.matchWidthOrHeight=.5f;
        ImperialTheme.Panel(root,true);var ui=root.GetComponent<ConstantinopleVicinityUI>();
        var title=CampaignHUD.Label(root.transform,"VICINITY OF CONSTANTINOPLE",new Vector2(.03f,.90f),new Vector2(.97f,.985f),34);title.alignment=TextAlignmentOptions.Center;
        CampaignHUD.MakeButton(root.transform,"Regional map",new Vector2(.80f,.035f),new Vector2(.975f,.12f),()=>Close());
        var frame=CampaignHUD.Panel(root.transform,"Local atlas frame",new Vector2(.022f,.075f),new Vector2(.785f,.895f));ImperialTheme.Panel(frame,false);
        var viewport=CampaignHUD.Panel(root.transform,"Local atlas viewport",new Vector2(.028f,.085f),new Vector2(.779f,.885f));viewport.AddComponent<RectMask2D>();
        var go=new GameObject("Bosphorus geography",typeof(RectTransform),typeof(RawImage));go.transform.SetParent(viewport.transform,false);ui.map=(RectTransform)go.transform;ui.map.anchorMin=ui.map.anchorMax=new Vector2(.5f,.5f);
        var texture=Resources.Load<Texture2D>("UI/Maps/ConstantinopleVicinity");go.GetComponent<RawImage>().texture=texture;
        Canvas.ForceUpdateCanvases();var bounds=((RectTransform)viewport.transform).rect;float aspect=(float)texture.width/texture.height;float width=Mathf.Min(bounds.width,bounds.height*aspect);ui.fit=new Vector2(width,width/aspect);ui.Resize(1);
        var scroll=viewport.AddComponent<MapDragScrollRect>();scroll.viewport=(RectTransform)viewport.transform;scroll.content=ui.map;scroll.inertia=false;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=0;
        ui.detail=CampaignHUD.Panel(root.transform,"Local site information",new Vector2(.80f,.16f),new Vector2(.975f,.89f)).transform;ImperialTheme.Panel(ui.detail.gameObject,false);
        if(VariableSingleton.HasSiegeStarted())VicinityCampArt.Add(ui.map,ui.Select);
        if(Horn.Known)ui.Marker(new Site("slipways","Slipways",.47f,.42f,"The timber road behind Galata."));
        foreach(var site in Sites){if(site.Id=="rumeli"&&!MapLandmarks.FortressVisible)continue;ui.Marker(site);}
        var minus=CampaignHUD.MakeButton(root.transform,"−",new Vector2(.03f,.015f),new Vector2(.085f,.065f),()=>ui.Resize(ui.zoom/1.3f));
        CampaignHUD.MakeButton(root.transform,"Fit",new Vector2(.09f,.015f),new Vector2(.17f,.065f),()=>{ui.Resize(1);ui.map.anchoredPosition=Vector2.zero;});
        CampaignHUD.MakeButton(root.transform,"+",new Vector2(.175f,.015f),new Vector2(.23f,.065f),()=>ui.Resize(ui.zoom*1.3f));
        ui.Select(Sites[0]);
    }
    void Marker(Site site){
        var button=CampaignHUD.MakeButton(map,site.Id=="city"?"C":"",site.Point,site.Point,()=>{if(site.Id=="city"||site.Id=="slipways")DefenceMap.Open(null,site.Id=="slipways"?6:0);else if(site.Id=="blachernae")Navigate("palace");else Select(site);});button.name="Local site "+site.Id;
        var rect=(RectTransform)button.transform;rect.sizeDelta=Vector2.one*site.Size;
        if(site.Id=="city")CapitalSeal.Add(button.transform);
        else SetSiteIcon(button,site);
        var label=CampaignHUD.Label(map,site.Name,site.Point-new Vector2(.075f,.04f),site.Point+new Vector2(.075f,-.015f),16);label.name="Local label "+site.Id;label.alignment=TextAlignmentOptions.Center;label.fontStyle=FontStyles.Bold;label.enableAutoSizing=true;label.fontSizeMin=12;label.raycastTarget=false;
        if(site.Id=="rumeli"){rect.anchoredPosition=new Vector2(-15,14);label.rectTransform.anchoredPosition=new Vector2(-28,18);}
        if(site.Id=="anadolu"){rect.anchoredPosition=new Vector2(13,-8);label.rectTransform.anchoredPosition=new Vector2(35,-12);}
        if(site.Id=="blachernae")label.rectTransform.anchoredPosition=new Vector2(-32,20);
        if(site.Id=="auxentios")label.rectTransform.anchoredPosition=new Vector2(0,49);
        if(site.Id=="satyros")label.rectTransform.anchoredPosition=new Vector2(0,-5);
        if(site.Id=="aydos")label.rectTransform.anchoredPosition=new Vector2(14,-5);
        if(site.Id=="horn")label.rectTransform.anchoredPosition=new Vector2(-42,14);
    }
    static void SetSiteIcon(Button button,Site site){
        string symbol;
        switch(site.Id){
            case "rumeli":case "anadolu":case "therapia":case "stadia":symbol="fortress";break;
            case "blachernae":symbol="palace";break;
            case "slipways":case "galata":case "horn":symbol="harbour";break;
            case "chalcedon":symbol="church";break;
            case "prinkipo":symbol="island";break;
            default:symbol="settlement";break;
        }
        foreach(Transform child in button.transform)child.gameObject.SetActive(false);
        button.GetComponent<Graphic>().color=Color.clear;
        var icon=new GameObject("Map icon · "+symbol,typeof(RectTransform),typeof(RawImage));
        icon.transform.SetParent(button.transform,false);
        var bounds=(RectTransform)icon.transform;
        bounds.anchorMin=Vector2.zero;
        bounds.anchorMax=Vector2.one;
        bounds.offsetMin=bounds.offsetMax=Vector2.zero;
        var image=icon.GetComponent<RawImage>();
        image.texture=MapLandmarks.LoadIcon(symbol);
        image.raycastTarget=false;
        button.targetGraphic=image;
        var colours=button.colors;
        colours.highlightedColor=new Color(1f,1f,.88f);
        colours.selectedColor=Color.white;
        colours.pressedColor=new Color(.83f,.77f,.64f);
        colours.colorMultiplier=1.2f;
        button.colors=colours;
    }
    void Select(Site site){
        foreach(Transform child in detail){child.gameObject.SetActive(false);Destroy(child.gameObject);}
        var title=CampaignHUD.Label(detail,site.Name,new Vector2(.06f,.78f),new Vector2(.94f,.97f),29);title.alignment=TextAlignmentOptions.Center;title.enableAutoSizing=true;title.fontSizeMin=21;title.fontSizeMax=29; if(site.Id=="city")DiplomaticNames.Bind(title,"constantinople");
        string text=site.Id=="rumeli"?MapLandmarks.FortressTitle+"\n\n"+site.Text:site.Text;
        var prose=CampaignHUD.Label(detail,text,new Vector2(.07f,.26f),new Vector2(.93f,.75f),23);prose.enableAutoSizing=true;prose.fontSizeMin=18;prose.fontSizeMax=23;
        if(site.Route!="")CampaignHUD.MakeButton(detail,site.Route=="visit"?"Visit "+site.Name:site.Route=="palace"?"The Palace":site.Route=="galata"?"Galata relations":site.Route=="fleet"?"Fleet":"Inspect fortress",new Vector2(.07f,.055f),new Vector2(.93f,.19f),()=>{if(site.Route=="visit")VicinityLocations.Show(site);else Navigate(site.Route);});
    }
    static void Navigate(string route){
        if(route=="rumeli"){MapLandmarks.ShowFortress();return;}
        Close();WarTheatreUI.Close();var council=FindObjectOfType<CouncilUI>(true);if(council==null)return;
        if(route=="palace")council.Palace();else if(route=="galata")council.Galata();else if(route=="fleet")council.Fleet();
    }
    void Resize(float amount){zoom=Mathf.Clamp(amount,1,3);map.sizeDelta=fit*zoom;}
    void Update(){if(MapLandmarks.ViewOpen||VicinityLocations.IsOpen)return;if(Input.mouseScrollDelta.y!=0&&RectTransformUtility.RectangleContainsScreenPoint(map.parent as RectTransform,Input.mousePosition))Resize(zoom*Mathf.Pow(1.12f,Input.mouseScrollDelta.y));}
}
