using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public partial class CouncilUI
{
    // These views only reorganise presentation. Existing order and confirmation handlers own costs/time.
    Transform MilitaryCanvas(string title,string art,string subtitle,bool showSceneHeading=true)
    {
        Open(title,"");
        foreach(Transform child in screen.transform)child.gameObject.SetActive(false);
        SceneBackdrop.Apply(screen,art);
        screen.transform.Find("Scene artwork").gameObject.SetActive(true);
        if(showSceneHeading){
            var heading=CampaignHUD.Panel(screen.transform,"Scene heading",new Vector2(.015f,.85f),new Vector2(.425f,.985f));
            heading.GetComponent<Image>().color=new Color(.015f,.035f,.05f,.84f);
            CompactText(heading.transform,title,.05f,.48f,.96f,.95f,32);
            CompactText(heading.transform,subtitle,.05f,.05f,.96f,.48f,20);
        }
        var pane=CampaignHUD.Panel(screen.transform,"Command desk",new Vector2(.445f,.025f),new Vector2(.985f,.985f));
        pane.GetComponent<Image>().color=new Color(.025f,.045f,.065f,.96f);ImperialTheme.Frame(pane);
        notice=CampaignHUD.Label(screen.transform,"",new Vector2(.025f,.02f),new Vector2(.425f,.12f),20);
        return pane.transform;
    }
    TMP_Text CompactText(Transform parent,string value,float x0,float y0,float x1,float y1,int size=22)
    {
        var t=CampaignHUD.Label(parent,value,new Vector2(x0,y0),new Vector2(x1,y1),size);
        t.alignment=TextAlignmentOptions.MidlineLeft;t.enableAutoSizing=true;t.fontSizeMin=18;t.fontSizeMax=size;
        t.overflowMode=TextOverflowModes.Overflow;return t;
    }
    Transform CompactCard(Transform parent,string name,float low,float high)
    {
        var card=CampaignHUD.Panel(parent,name,new Vector2(.025f,low),new Vector2(.975f,high));
        card.GetComponent<Image>().color=ImperialTheme.Surface;ImperialTheme.Frame(card);return card.transform;
    }
    void CompactTroopUpgrades(int selected)
    {
        var pane=MilitaryCanvas("Training and equipment","troop-upgrades","",showSceneHeading:false);
        SceneBackdrop.BesideDesk(screen,pane,.505f);
        ImperialTheme.Panel(pane.gameObject,false);
        ControlSingleton.Instance.ReturnAction=()=>{Hide();manager.BringUpTroopsUI();};
        CompactText(pane,"TRAINING AND EQUIPMENT",.045f,.93f,.95f,.985f,28);
        CompactText(pane,"Five days of drills; your troops remain ready for battle.",.045f,.885f,.95f,.935f,21);
        string[] names={"Roman Tactics","Upgraded Crossbows","Cataphract Armour"};
        string[] keys={"RomanTraining","UpgradedCrossbows","PlateArmour"};
        for(int i=0;i<3;i++)
        {
            int unit=i,rank=TroopTraining.Rank(i);float top=.88f-i*.22f;
            var row=CompactCard(pane,"Upgrade "+TroopTraining.Units[i],top-.21f,top);
            CompactText(row,TroopTraining.Units[i]+" · "+TroopTraining.Ranks[rank],.025f,.78f,.69f,.99f,26);
            CompactText(row,TroopTraining.Lethality(i).ToString("0%")+" lethality",.70f,.78f,.975f,.99f,23).alignment=TextAlignmentOptions.MidlineRight;
            for(int j=0;j<5;j++)
            {
                var pip=CampaignHUD.Panel(row,"Rank "+j,new Vector2(.025f+j*.19f,.63f),new Vector2(.205f+j*.19f,.76f));
                pip.GetComponent<Image>().color=j<=rank?new Color(.57f,.40f,.16f):new Color(.08f,.10f,.13f);
                var t=CompactText(pip.transform,TroopTraining.Ranks[j],0,0,1,1,18);t.alignment=TextAlignmentOptions.Center;
            }
            string tech=names[i]+": "+(TechnologySystem.Has(keys[i])?"active (+25%)":"not researched");
            string extra=i==0?"Grenades":i==1?"Handcannons":"DismountedChampions";
            string extraName=i==2?"Dismounted Champions":extra;
            tech+=" · "+extraName+": "+(TechnologySystem.Has(extra)?"active":"not researched");
            CompactText(row,tech,.025f,.43f,.975f,.63f,19);
            CompactText(row,TroopTraining.Breakdown(i),.025f,.035f,.625f,.43f,20);
            string reason=TroopTraining.Unavailable(i);
            string label=TroopTraining.Due(i)>0?"Training · "+PlayerCount.Days(Mathf.Max(0,TroopTraining.Due(i)-TrainingPool.Day(VariableSingleton.GetDate())))+" left":reason??"Upgrade training\n5,000 gold · 5 days";
            var button=CampaignHUD.MakeButton(row,label,new Vector2(.65f,.025f),new Vector2(.975f,.425f),()=>ReviewTraining(unit));
            button.name="Review training "+unit;button.interactable=reason==null;
        }
        var specialists=CompactCard(pane,"Specialist equipment",.075f,.215f);
        CompactText(specialists,"SPECIALIST EQUIPMENT",.025f,.70f,.97f,.97f,23);
        string special="Varangian Drills: "+(TechnologySystem.Has("VarangianDrills")?"+20% lethality":"not researched")
            +"\nGrapeshot: "+(TechnologySystem.Has("Grapeshot")?"cannon lethality ×3.5":"not researched")
            +"\nArtillery Ships: "+(TechnologySystem.Has("ArtilleryShips")?"8":"4")+" casualties per ship in harbour reports";
        CompactText(specialists,special,.025f,.04f,.65f,.73f,20);
        CampaignHUD.MakeButton(specialists,"Technologies",new Vector2(.67f,.12f),new Vector2(.975f,.62f),Technologies);
        CampaignHUD.MakeButton(pane,"Return",new Vector2(.66f,.015f),new Vector2(.975f,.065f),()=>ControlSingleton.Instance.GoBack());
    }
    void CompactFleet()
    {
        int ships=Horn.Outside;
        string artwork=SceneBackdrop.Phase("fleet");
        var pane=MilitaryCanvas("The Imperial Fleet",artwork,"",showSceneHeading:false);
        if(ships==0){
            // Show the far shore and the chain above the desk, with the foreground squadron out of view.
            SceneBackdrop.Apply(screen,artwork,verticalFocus:1f);
            var panorama=(RectTransform)screen.transform.Find("Scene artwork");
            panorama.anchorMin=new Vector2(0,.54f);
        }
        var desk=(RectTransform)pane;
        desk.anchorMin=new Vector2(.53f,.285f);
        desk.anchorMax=new Vector2(.985f,.975f);
        CompactText(pane,"The Imperial Fleet",.04f,.885f,.96f,.99f,31).alignment=TextAlignmentOptions.Center;
        FleetChainBackdrop.Attach(screen);

        int order=Mathf.Clamp(CouncilActions.Int("iFleet"),0,5);
        bool known=CouncilActions.Int("iSpies")>=EspionageSystem.FleetAgents;
        var strength=CompactCard(pane,"Naval balance",.69f,.88f);
        FleetText(strength,"IMPERIAL AT SEA",.02f,.60f,.29f,.92f,19);
        FleetText(strength,ships.ToString("N0"),.02f,.08f,.29f,.62f,36);
        var status=FleetText(strength,"SEA CONTROL",.30f,.60f,.70f,.92f,19);
        var control=FleetText(strength,NavalState.SeaControl,.30f,.08f,.70f,.62f,25);
        control.color=NavalState.Dominance==NavalState.Control.Imperial
            ? CampaignStatusStrip.GroupColours[0] : ImperialTheme.Ivory;
        const string rule="A fleet controls the sea when it has more than three warships for every two on the opposing side. Otherwise the waters are contested.";
        AttachLedgerHint(status,rule);
        AttachLedgerHint(control,rule);
        FleetText(strength,"OTTOMAN AT SEA",.71f,.60f,.98f,.92f,19);
        var enemy=FleetText(strength,known?NavalState.EnemyShips.ToString("N0"):"Unknown",.71f,.08f,.98f,.62f,36);
        if(!known)AttachLedgerHint(enemy,"At least three agents in the Ottoman camp are needed to report the enemy fleet’s strength.");

        var mission=CompactCard(pane,"Current mission",.40f,.67f);
        CompactText(mission,"STANDING ORDERS",.025f,.73f,.975f,.96f,19);
        var current=CompactText(mission,ships==0?"No ships at sea":Relief.Escorting?"Escort · "+CouncilActions.Allies[Relief.Escort].Name:FleetMissionRules.Names[order],.025f,.39f,.66f,.73f,25);
        if(ships>0)AttachLedgerHint(current,Relief.Escorting?AidRouting.Status(Relief.Escort):FleetMissionRules.Descriptions[order]);
        string missionStatus=ships==0||order>=5?"":FleetMissionRules.Restricted(order)?"Suspended · Contest the seas first":
            order==2&&!VariableSingleton.GetBoolVariable("bStraitsOpen")?"Suspended · Bosphorus closed":
            order==3?"":"Report in "+FleetOperations.DaysRemaining+" active siege days";
        if(missionStatus.Length>0)CompactText(mission,missionStatus,.025f,.08f,.66f,.40f,19);
        CampaignHUD.MakeButton(mission,"Change mission",new Vector2(.665f,.16f),new Vector2(.975f,.73f),FleetOrders);

        int damaged=SpecialistPersonnel.AvailableDamagedShips;
        var actions=CompactCard(pane,"Fleet actions",damaged>0?.145f:.21f,.38f);
        float actionBottom=damaged>0?.52f:.16f;
        float actionTop=damaged>0?.94f:.84f;
        var battle=CampaignHUD.MakeButton(actions,"Plan naval battle",new Vector2(.025f,actionBottom),new Vector2(.48f,actionTop),ReviewNavalBattle);
        string battleBlocked=NavalBattleUnavailable();
        battle.interactable=battleBlocked==null;
        if(battleBlocked!=null) CampaignChoiceTooltip.Attach(battle,battleBlocked);
        else if(CouncilActions.Int("iNavalBattles")>0)
            CampaignChoiceTooltip.Attach(battle,"Last battle losses · Imperial "+CouncilActions.Int("iNavalOurLoss")+" · Ottoman "+CouncilActions.Int("iNavalEnemyLoss")+".");

        var shipyard=CampaignHUD.MakeButton(actions,"Open shipyard",new Vector2(.505f,actionBottom),new Vector2(.975f,actionTop),()=>Shipyard(Fleet));
        int building=TrainingPool.Orders.Where(o=>o.unit=="iShips"&&o.kind!=TrainingPool.ShipRepair).Sum(o=>o.quantity);
        CampaignChoiceTooltip.Attach(shipyard,building+" building · "+SpecialistPersonnel.RepairingShips+" repairing.");
        if(damaged>0)CampaignHUD.MakeButton(actions,"Repair ships · "+damaged,new Vector2(.505f,.07f),new Vector2(.975f,.45f),RepairDamagedShips);

        float footer=damaged>0?.035f:.085f;
        CampaignHUD.MakeButton(pane,"Defence of Constantinople",new Vector2(.048f,footer),new Vector2(.635f,footer+.09f),()=>DefenceMap.Open(()=>Fleet()));
        CampaignHUD.MakeButton(pane,"Return",new Vector2(.66f,footer),new Vector2(.952f,footer+.09f),()=>ControlSingleton.Instance.GoBack());
    }
}
