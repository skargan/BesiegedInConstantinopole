using UnityEngine;
using UnityEngine.UI;

public partial class CouncilUI
{
#if UNITY_EDITOR || DEVELOPMENT_BUILD
    internal System.Func<int,int> CaptureRoomVisitor;
#endif
    private int conversationLocation=1;
    private static readonly Sprite[] locationPaintings=new Sprite[3];
    public void Palace()=>Location(0);
    public void HagiaSophia()=>Location(2);
    private void HideRoomScroll()
    {
        // The track belongs to the screen, so hiding the viewport alone leaves it visible.
        var viewport=body.parent.GetComponent<ScrollRect>();
        viewport.gameObject.SetActive(false);
        if(viewport.verticalScrollbar!=null)viewport.verticalScrollbar.gameObject.SetActive(false);
    }
    private void Location(int place)
    {
        string[] titles={"The Palace","The Palace Garden","Hagia Sophia"};
        string[] art={"palace-interior","palace-garden","hagia-sophia"};
        string subtitle=place==2?PalaceLocations.VisitSanctuary():"";
        Open(titles[place],subtitle);
        HideRoomScroll();
        if(place==2&&!string.IsNullOrEmpty(subtitle)){
            // Keep the sanctuary message beside the title so the painting can use the space beneath.
            var message=screen.transform.Find("Council introduction").GetComponent<TMPro.TMP_Text>();
            message.rectTransform.anchorMin=new Vector2(.35f,.905f);
            message.rectTransform.anchorMax=new Vector2(.965f,.98f);
            message.alignment=TMPro.TextAlignmentOptions.MidlineRight;
            message.enableAutoSizing=true;
            message.fontSizeMin=17;
            message.fontSizeMax=21;
        }
        // Fit the entire painting; hotspots use its own coordinates at every window aspect ratio.
        var region=CampaignHUD.Panel(screen.transform,"Location region",new Vector2(.025f,.10f),new Vector2(.975f,.90f));region.GetComponent<Image>().color=Color.clear;
        var holder=CampaignHUD.Panel(region.transform,"Location painting",Vector2.zero,Vector2.one);
        var picture=holder.GetComponent<Image>();var texture=Resources.Load<Texture2D>("UI/MidnightMosaic/Locations/"+art[place]);
        if(texture!=null){if(locationPaintings[place]==null)locationPaintings[place]=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),new Vector2(.5f,.5f));picture.sprite=locationPaintings[place];picture.color=Color.white;var fit=holder.AddComponent<AspectRatioFitter>();fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent;fit.aspectRatio=(float)texture.width/texture.height;}
        picture.preserveAspect=true;
        if(place==0){
            LocationHotspot.Create(holder.transform,"To the garden",GardenDoor(),Garden);
            LocationHotspot.Create(holder.transform,"Hagia Sophia",PalaceCathedral(),HagiaSophia);
            LocationHotspot.Create(holder.transform,"Defence of the walls",PalaceObjectContours.DefenceMap,()=>DefenceMap.Open());
            LocationHotspot.Create(holder.transform,"The Emperor's chamber",PalaceObjectContours.PalaceToChamber,PrivateChamber);
            for(int shelf=0;shelf<PalaceObjectContours.LibraryShelves.Length;shelf++){
                int book=shelf;
                LocationHotspot.Create(holder.transform,PalaceBookReader.Books[book].title,PalaceObjectContours.LibraryShelves[book],()=>PalaceBookReader.Open(book));
            }
            var ships=new[]{
                LocationHotspot.Create(holder.transform,"Fleet orders",PalaceObjectContours.FleetShips[0],Fleet),
                LocationHotspot.Create(holder.transform,"Fleet orders",PalaceObjectContours.FleetShips[1],Fleet),
                LocationHotspot.Create(holder.transform,"Fleet orders",PalaceObjectContours.FleetShips[2],Fleet)};
            foreach(var ship in ships)ship.OutlinePeers=ships;
        }else if(place==1){
            LocationHotspot.Create(holder.transform,"Return to the Palace",PalaceObjectContours.GardenToPalace,Palace);
            LocationHotspot fountain=null;
            fountain=LocationHotspot.Create(holder.transform,"Drink from the fountain",PalaceObjectContours.GardenFountain,()=>{
                float before=VariableSingleton.GetFloatVariable("fHealth");
                string message=PalaceLocations.DrinkFromFountain();
                float gain=(VariableSingleton.GetFloatVariable("fHealth")-before)*100;
                if(gain>0){CouncilMusic.PlayEffect("discovery.bell");message="+"+gain.ToString("0.#")+"% vitality";}
                fountain.SetSpent(PalaceLocations.FountainDays>0);
                fountain.StartCoroutine(FountainRise(holder.transform,message,gain>0));
            });
            fountain.SetSpent(PalaceLocations.FountainDays>0);
            LocationHotspot.Create(holder.transform,"Hagia Sophia",new[]{new Vector2(.665f,.669f),new Vector2(.665f,.70f),new Vector2(.679f,.70f),new Vector2(.684f,.714f),new Vector2(.695f,.72f),new Vector2(.707f,.712f),new Vector2(.712f,.702f),new Vector2(.724f,.696f),new Vector2(.724f,.672f)},HagiaSophia);
        }else{
            LocationHotspot.Create(holder.transform,"Return to the Palace",HagiaPalacePortal(),Palace);
            LocationHotspot.Create(holder.transform,"Walk in the garden",HagiaGardenPortal(),Garden);
        }
        LabelCouncilReturn("Imperial Council");
        int visitor=PalaceLocations.Visitor(place);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if(CaptureRoomVisitor!=null)visitor=CaptureRoomVisitor(place);
#endif
        bool locationFigure=visitor>=0 && PalaceCourtFigure.TryCreate(holder.transform,visitor,place,()=>{conversationLocation=place;GardenTalk(visitor,-1);});
        if(visitor>=0 && !locationFigure){
            var speak=CampaignHUD.MakeButton(holder.transform,GardenConversations.Name(visitor)+"\nSpeak",new Vector2(.05f,.07f),new Vector2(.33f,.24f),()=>{conversationLocation=place;GardenTalk(visitor,-1);});
            var label=speak.GetComponentInChildren<TMPro.TMP_Text>();label.rectTransform.anchorMin=new Vector2(.30f,.04f);label.rectTransform.anchorMax=new Vector2(.97f,.96f);label.enableAutoSizing=true;label.fontSizeMin=17;label.fontSizeMax=25;
            CharacterPortraits.Draw(speak.transform,visitor,new Vector2(.02f,.06f),new Vector2(.28f,.94f));
        }
        if(place==2&&visitor>=0&&!locationFigure){ // Only the legacy portrait fallback needs repositioning.
            var last=holder.transform.GetChild(holder.transform.childCount-1).GetComponent<RectTransform>();last.anchorMin=new Vector2(.37f,.08f);last.anchorMax=new Vector2(.65f,.24f);
        }
        if(place==0&&visitor>=0&&!locationFigure){var last=holder.transform.GetChild(holder.transform.childCount-1).GetComponent<RectTransform>();last.anchorMin=new Vector2(.03f,.07f);last.anchorMax=new Vector2(.31f,.24f);}
    }
    private static Sprite privateChamberPainting;
    public void PrivateChamber()
    {
        Open("The Emperor's Chamber","");ControlSingleton.Instance.ReturnAction=Palace;HideRoomScroll();
        var region=CampaignHUD.Panel(screen.transform,"Private chamber region",new Vector2(.025f,.115f),new Vector2(.975f,.87f));region.GetComponent<Image>().color=Color.clear;
        var holder=CampaignHUD.Panel(region.transform,"Private chamber painting",Vector2.zero,Vector2.one);
        var image=holder.GetComponent<Image>();image.raycastTarget=false;
        var texture=Resources.Load<Texture2D>("UI/PalaceLibrary/private-chamber");
        if(texture!=null){if(privateChamberPainting==null)privateChamberPainting=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),new Vector2(.5f,.5f));image.sprite=privateChamberPainting;image.color=Color.white;image.preserveAspect=true;var fit=holder.AddComponent<AspectRatioFitter>();fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent;fit.aspectRatio=(float)texture.width/texture.height;}
        else image.color=ImperialTheme.Navy;
        LocationHotspot.Create(holder.transform,"Return to the Palace",PalaceObjectContours.ChamberToPalace,Palace);
        LocationHotspot.Create(holder.transform,"The Emperor's reflection",PalaceObjectContours.ReflectionMirror,PrivateReflection);
        LocationHotspot.Create(holder.transform,"Hagia Sophia",new[]{
            new Vector2(.900f,.431f),new Vector2(.900f,.454f),new Vector2(.91f,.454f),new Vector2(.916f,.467f),
            new Vector2(.922f,.468f),new Vector2(.925f,.482f),new Vector2(.932f,.489f),new Vector2(.932f,.502f),
            new Vector2(.936f,.49f),new Vector2(.942f,.483f),new Vector2(.946f,.472f),new Vector2(.946f,.428f)},HagiaSophia);
        LocationHotspot.Create(holder.transform,"Decision Journal",PalaceObjectContours.Journal,()=>DecisionJournal.Show(true));
    }
    System.Collections.IEnumerator FountainRise(Transform holder,string message,bool gain)
    {
        var label=CampaignHUD.Label(holder,message,Vector2.zero,Vector2.one,27);
        label.name="Fountain response";label.alignment=TMPro.TextAlignmentOptions.Center;label.raycastTarget=false;
        label.fontStyle=TMPro.FontStyles.Bold;
        label.color=gain?new Color(.44f,1f,.77f):ImperialTheme.Ivory;
        var shade=label.gameObject.AddComponent<Shadow>();shade.effectDistance=new Vector2(1,-2);shade.effectColor=Color.black;
        var r=label.rectTransform;
        var points=PalaceObjectContours.GardenFountain;
        Vector2 centre=Vector2.zero;foreach(var p in points)centre+=p;
        centre/=points.Length;centre.x=Mathf.Clamp(centre.x,.25f,.70f);
        r.anchorMin=r.anchorMax=centre;r.sizeDelta=new Vector2(420,95);
        for(float t=0;t<1&&label!=null;t+=Time.unscaledDeltaTime/2f){
            r.anchoredPosition=new Vector2(65*t,35+105*t);
            label.alpha=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.48f,1,t));
            yield return null;
        }
        if(label!=null)Destroy(label.gameObject);
    }
    private Vector2[] GardenDoor()
    {
        var points=new System.Collections.Generic.List<Vector2>{new Vector2(.844f,.411f),new Vector2(.844f,.765f)};
        for(int i=1;i<=24;i++){float a=Mathf.PI-i*Mathf.PI/24;points.Add(new Vector2(.897f+Mathf.Cos(a)*.053f,.765f+Mathf.Sin(a)*.085f));}
        points.Add(new Vector2(.950f,.393f));return points.ToArray();
    }
    private Vector2[] PalaceCathedral()=>new[]{new Vector2(.366f,.687f),new Vector2(.367f,.724f),new Vector2(.372f,.726f),new Vector2(.375f,.710f),new Vector2(.389f,.717f),new Vector2(.390f,.732f),new Vector2(.399f,.743f),new Vector2(.409f,.747f),new Vector2(.420f,.742f),new Vector2(.427f,.728f),new Vector2(.428f,.718f),new Vector2(.436f,.718f),new Vector2(.436f,.733f),new Vector2(.440f,.735f),new Vector2(.443f,.720f),new Vector2(.447f,.705f),new Vector2(.447f,.677f),new Vector2(.424f,.676f),new Vector2(.416f,.672f),new Vector2(.391f,.674f),new Vector2(.390f,.688f),new Vector2(.378f,.693f)};
    // Trace only the visible passage, leaving the columns and foreground reliquary solid.
    // Coordinates stay attached to the fitted painting at every window aspect ratio.
    private Vector2[] HagiaPalacePortal()=>new[]{
        new Vector2(.108f,.181f),new Vector2(.112f,.346f),new Vector2(.119f,.519f),
        new Vector2(.124f,.568f),new Vector2(.130f,.604f),new Vector2(.138f,.625f),
        new Vector2(.147f,.630f),new Vector2(.157f,.618f),new Vector2(.166f,.593f),
        new Vector2(.174f,.557f),new Vector2(.178f,.516f),new Vector2(.174f,.441f),
        new Vector2(.169f,.347f),new Vector2(.163f,.251f),new Vector2(.161f,.181f)};
    private Vector2[] HagiaGardenPortal()=>new[]{
        new Vector2(.783f,.161f),new Vector2(.782f,.468f),new Vector2(.787f,.495f),
        new Vector2(.794f,.517f),new Vector2(.803f,.534f),new Vector2(.814f,.545f),
        new Vector2(.826f,.548f),new Vector2(.839f,.542f),new Vector2(.840f,.505f),
        new Vector2(.835f,.463f),new Vector2(.836f,.393f),new Vector2(.832f,.348f),
        new Vector2(.818f,.321f),new Vector2(.824f,.275f),new Vector2(.828f,.161f)};
}
