using TMPro;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

// A view over existing civic measures; selecting a delegation never spends resources.
public partial class CouncilUI
{
    int senateSelection=-1;
    static Sprite senatePainting, senateGiovanni;
    static readonly string[] SenateGroups={"Officers","Townspeople","Noble households","Clergy","Galata delegation"};

    void ShowSenate()
    {
        senateSelection=-1;
        DrawSenate();
    }
    void DrawSenate()
    {
        Open("The Senate", "");
        foreach(Transform child in screen.transform) child.gameObject.SetActive(false);
        ControlSingleton.Instance.ReturnAction=()=>{senateSelection=-1;Hide();manager.gameObject.SetActive(true);};
        var region=CampaignHUD.Panel(screen.transform,"Senate scene",Vector2.zero,Vector2.one);
        region.GetComponent<Image>().color=ImperialTheme.Navy;
        var painting=CampaignHUD.Panel(region.transform,"Senate painting",Vector2.zero,Vector2.one);
        var texture=Resources.Load<Texture2D>("UI/MidnightMosaic/Scenes/senate-landmarks");
        var image=painting.GetComponent<Image>();image.raycastTarget=false;
        if(texture!=null){if(senatePainting==null)senatePainting=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),new Vector2(.5f,.5f));image.sprite=senatePainting;image.color=Color.white;var fit=painting.AddComponent<AspectRatioFitter>();fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent;fit.aspectRatio=(float)texture.width/texture.height;}
        bool autonomous = PreparationCampaign.GalataState == 2;
        const string giovanni = "Giovanni Giustiniani";
        if (autonomous)
        {
            var detail = CampaignHUD.Panel(painting.transform, giovanni,
                new Vector2(1327f/1672f, 159f/941f), new Vector2(1497f/1672f, 545f/941f));
            var overlay = detail.GetComponent<Image>();
            if (senateGiovanni == null)
            {
                var art = Resources.Load<Texture2D>("UI/MidnightMosaic/Scenes/senate-giustiniani");
                senateGiovanni = Sprite.Create(art, new Rect(0,0,art.width,art.height), new Vector2(.5f,.5f));
            }
            overlay.sprite = senateGiovanni;
            overlay.color = Color.white;
            overlay.raycastTarget = false;
        }
        // Coordinates are attached to the fitted artwork, so letterboxing cannot move targets.
        for(int i=0;i<5;i++){
            int choice=i;
            bool ruler = i == 4 && autonomous;
            UnityAction select = () => { senateSelection=choice; DrawSenate(); };
            var peers = new List<LocationHotspot>();
            if (ruler)
            {
                peers.Add(LocationHotspot.Create(painting.transform, giovanni, SenateHotspots.Giovanni, select));
                peers.Add(LocationHotspot.Create(painting.transform, SenateGroups[i], SenateHotspots.Guards, select));
            }
            else
            {
                foreach (var outline in SenateHotspots.Groups[i])
                    peers.Add(LocationHotspot.Create(painting.transform, SenateGroups[i], outline, select));
            }
            if (i == 4)
            {
                var guards = peers[peers.Count-1];
                guards.Opening = SenateHotspots.GuardGap;
                if (!autonomous) guards.ReservedTarget = SenateHotspots.Hand;
                peers.Add(LocationHotspot.Create(painting.transform, SenateGroups[i], SenateHotspots.Flag, select));
            }
            if (peers.Count > 1)
            {
                var outlines = peers.ToArray();
                foreach (var peer in outlines) peer.OutlinePeers = outlines;
            }
        }
        LocationHotspot.Create(painting.transform,"Research tower",SenateHotspots.Tower,()=>{Technologies();ControlSingleton.Instance.ReturnAction=ShowSenate;});
        LocationHotspot.Create(painting.transform,"Shipyard",SenateHotspots.Shipyard,()=>Shipyard(ShowSenate));
        LocationHotspot.Create(painting.transform,"Hagia Sophia",SenateHotspots.Cathedral,()=>{HagiaSophia();ControlSingleton.Instance.ReturnAction=ShowSenate;});
        // The hand has its own action. The delegation excludes that region from hit testing.
        if (!autonomous)
        {
            var hand = LocationHotspot.Create(painting.transform,"Bribe the podestà",SenateHotspots.Hand,()=>{
                GalataMenu(0);ControlSingleton.Instance.ReturnAction=ShowSenate;
                var back=screen.transform.Find("Galata desk/Galata return").GetComponent<Button>();
                back.onClick.RemoveAllListeners();back.onClick.AddListener(ShowSenate);
                back.GetComponentInChildren<TMP_Text>().text="Return to Senate";
            });
            hand.OutlineTint = new Color(.97f,.26f,.22f);
        }
        var header=CampaignHUD.Panel(screen.transform,"Senate heading",new Vector2(0,.885f),Vector2.one);header.GetComponent<Image>().color=new Color(.012f,.035f,.052f,.94f);
        var title=MedicalText(screen.transform,"THE SENATE",new Vector2(.20f,.94f),new Vector2(.80f,.995f),30,TextAlignmentOptions.Center);title.name="Senate title";
        ControlSingleton.Instance.SuppressHudBack=true;
        var back=CampaignHUD.MakeButton(screen.transform,"Imperial Council",new Vector2(.83f,.94f),new Vector2(.98f,.995f),()=>ControlSingleton.Instance.GoBack());ImperialTheme.Button(back);
        for(int i=0;i<5;i++){
            int choice=i;float x=.02f+i*.194f;
            var button=CampaignHUD.MakeButton(screen.transform,(i==4?PreparationCampaign.GalataMeasure:CouncilActions.FactionNames[i])+" · "+VariableSingleton.GetPercentFloat(CouncilActions.FactionKeys[i]),new Vector2(x,.89f),new Vector2(x+.188f,.935f),()=>{senateSelection=choice;DrawSenate();});
            button.name="Senate delegation "+i;ImperialTheme.Button(button);
            var label=button.GetComponentInChildren<TMP_Text>();label.fontSize=21;label.enableAutoSizing=true;label.fontSizeMin=16;label.fontSizeMax=21;label.margin=new Vector4(4,0,4,0);
            if(i==senateSelection)label.color=ImperialTheme.Gold;
            CampaignChoiceTooltip.Attach(button,CouncilActions.FactionDescriptions[i]);
        }
        if(senateSelection<0)return;
        int selected=senateSelection;
        var action=CampaignHUD.MakeButton(screen.transform,ImperialAudiences.Titles[selected],
            new Vector2(.35f,.025f),new Vector2(.65f,.095f),()=>ReviewFaction(selected));
        action.name="Senate review action";
        var reason=ImperialAudiences.Unavailable(selected);
        action.interactable=reason==null;
        ImperialTheme.Button(action);
        if(reason!=null)CampaignChoiceTooltip.Attach(action,reason);
        if(selected==4){
            var diplomacy=CampaignHUD.MakeButton(screen.transform,"Galata relations",
                new Vector2(.67f,.025f),new Vector2(.88f,.095f),Galata);
            ImperialTheme.Button(diplomacy);
        }
    }
}
