using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public partial class CouncilUI
{
    int diplomacyPage;
    enum DiplomaticOrder { RequestAid, Military, Expedite, Dispatch, Recall, Gift, RenewAid, War, RenewWar }
    static readonly Color[] AttitudeColours={new Color(.79f,.25f,.23f),new Color(.78f,.44f,.24f),new Color(.74f,.67f,.43f),new Color(.40f,.70f,.49f),new Color(.26f,.79f,.59f)};

    Transform DiplomacyPage(string title,string introduction,Action back,string realm=null,string suffix="")
    {
        Open(title,introduction);ControlSingleton.Instance.ReturnAction=back;
        var scroll=body.parent.GetComponent<ScrollRect>();
        if(scroll.verticalScrollbar!=null)scroll.verticalScrollbar.gameObject.SetActive(false);
        body.parent.gameObject.SetActive(false);
        foreach(var label in screen.GetComponentsInChildren<TMP_Text>())if(label.transform.parent==screen.transform&&label.text==title){label.rectTransform.anchorMax=new Vector2(.52f,.98f);if(realm!=null)DiplomaticNames.Bind(label,realm,suffix);}
        DiplomaticNames.Selector(screen.transform,new Vector2(.54f,.91f),new Vector2(.72f,.975f));
        var pool=CampaignHUD.Panel(screen.transform,"Envoy availability",new Vector2(.745f,.9f),new Vector2(.965f,.98f));
        ImperialTheme.Panel(pool,false);
        var count=DiplomacyText(pool.transform,"Envoys ready   <b>"+CountryDiplomacy.AvailableEnvoys+" / "+CountryDiplomacy.TotalEnvoys+"</b>",new Vector2(.035f,.04f),new Vector2(.965f,.96f),28);
        count.alignment=TextAlignmentOptions.Center;
        pool.AddComponent<CampaignChoiceTooltip>().Hint="Envoys available for orders / total envoys in service.";
        var page=CampaignHUD.Panel(screen.transform,"Diplomatic page",new Vector2(.035f,.115f),new Vector2(.965f,.795f));
        page.GetComponent<Image>().color=Color.clear;page.GetComponent<Image>().raycastTarget=false;return page.transform;
    }
    TMP_Text DiplomacyText(Transform parent,string text,Vector2 min,Vector2 max,float size=22)
    {
        var label=CampaignHUD.Label(parent,text,min,max,size);label.enableAutoSizing=true;label.fontSizeMax=size;label.fontSizeMin=Mathf.Max(16,size-3);return label;
    }
    static Transform CourtInset(Transform parent,string title,float left,float right){
        var mount=CampaignHUD.Panel(parent,title,new Vector2(left,.105f),new Vector2(right,.895f));
        mount.GetComponent<Image>().color=ImperialTheme.Navy;mount.GetComponent<Image>().raycastTarget=false;
        for(int i=0;i<2;i++){
            var frame=new GameObject("Gold fillet",typeof(RectTransform),typeof(ImperialFrame)).GetComponent<ImperialFrame>();
            frame.transform.SetParent(mount.transform,false);frame.raycastTarget=false;frame.color=i==0?ImperialTheme.Gold:new Color(.76f,.53f,.21f);
            var r=frame.rectTransform;r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=Vector2.one*(i*5-2);r.offsetMax=-r.offsetMin;
        }
        return mount.transform;
    }
    void DiplomacyFlag(Transform parent,int index,Vector2 min,Vector2 max)=>DiplomaticArtwork.DrawFlag(parent,CountryDiplomacy.Definitions[index].Id,min,max);
    void DiplomacyAttitude(Transform parent,int index,Vector2 min,Vector2 max)=>DiplomaticArtwork.DrawAttitude(parent,CountryDiplomacy.Attitude(index).ToString(),min,max);
    string AidStanding(int index)
    {
        if(CountryDiplomacy.Definitions[index].Id=="ragusa"){
            if(RagusaDiplomacy.FoodAtSea && RagusaDiplomacy.ContractActive)return "Provision shipment at sea · Troops abroad";
            if(RagusaDiplomacy.FoodAtSea)return "Private provision shipment at sea";
            if(RagusaDiplomacy.ContractActive)return "Troops abroad on contract";
        }
        if(IonianDiplomacy.IsCountry(index))return IonianDiplomacy.Shelter||IonianDiplomacy.Exile?IonianDiplomacy.Standing:"";
        return DailyLifeEvents.I("iAidState"+index)==0?"":AidRouting.Status(index);
    }
    void UnifiedDiplomaticRelations()
    {
        CountryDiplomacy.Ensure();
        var courts=Enumerable.Range(0,CountryDiplomacy.Definitions.Length)
            .Where(i=>!WarTheatre.InformationOnly(CountryDiplomacy.Definitions[i].Id)).ToArray();
        int total=courts.Length,perPage=8,pages=(total+perPage-1)/perPage;
        diplomacyPage=Mathf.Clamp(diplomacyPage,0,pages-1);
        var stage=DiplomacyPage("Relations Overview","Choose a court. Letters cost 1,000 gold and lose 30 points. Resident appeals cost 250 gold.",Diplomacy);
        var back=screen.transform.Find("Return").GetComponent<Button>();
        back.GetComponentInChildren<TMP_Text>().text="Diplomacy and Court";
        back.GetComponent<RectTransform>().anchorMin=new Vector2(.69f,.02f);
        notice.gameObject.SetActive(false);
        CampaignHUD.MakeButton(screen.transform,"War Beyond the Walls",new Vector2(.035f,.02f),new Vector2(.31f,.09f),()=>WarTheatreUI.Show("Relations Overview",DiplomaticRelations));
        for(int n=0;n<perPage&&diplomacyPage*perPage+n<total;n++) {
            int index=courts[diplomacyPage*perPage+n];float left=(n%2)*.505f,top=1-(n/2)*.222f;
            var tile=CampaignHUD.MakeButton(stage,"",new Vector2(left,top-.207f),new Vector2(left+.495f,top),()=>DiplomaticPower(index));
            tile.GetComponentInChildren<TMP_Text>().gameObject.SetActive(false);ImperialTheme.Button(tile);
            tile.gameObject.name="Diplomatic court "+CountryDiplomacy.Definitions[index].Id;
            string standing=AidStanding(index);
            bool hasUpdate=standing.Length>0;
            var flag= CourtInset(tile.transform,"Banner mount",.017f,.215f);
            var seal= CourtInset(tile.transform,"Envoy mount",.871f,.983f);
            DiplomacyFlag(flag,index,new Vector2(.06f,.11f),new Vector2(.94f,.89f));
            var courtName=DiplomacyText(tile.transform,CountryDiplomacy.Definitions[index].Name,new Vector2(.23f,hasUpdate?.65f:.53f),new Vector2(.86f,.96f),26);courtName.gameObject.name="Court name";
            DiplomaticNames.Bind(courtName,CountryDiplomacy.Definitions[index].Id);
            DiplomaticSummary.Draw(tile.transform,index,new Vector2(.23f,hasUpdate?.28f:.07f),new Vector2(.86f,hasUpdate?.66f:.55f),24,sealSlot:seal);
            if(hasUpdate){
                var status=DiplomacyText(tile.transform,standing,new Vector2(.23f,.025f),new Vector2(.86f,.285f),18);
                status.gameObject.name="Court commitments";
            }
        }
        var previous=CampaignHUD.MakeButton(stage,"‹ Previous courts",new Vector2(0,0),new Vector2(.27f,.09f),()=>{diplomacyPage--;UnifiedDiplomaticRelations();});previous.interactable=diplomacyPage>0;
        var pageLabel=DiplomacyText(stage,"Courts "+(diplomacyPage*perPage+1)+"–"+Mathf.Min(total,(diplomacyPage+1)*perPage)+" of "+total,new Vector2(.3f,0),new Vector2(.7f,.09f),20);pageLabel.alignment=TextAlignmentOptions.Center;
        var next=CampaignHUD.MakeButton(stage,"Next courts ›",new Vector2(.73f,0),new Vector2(1,.09f),()=>{diplomacyPage++;UnifiedDiplomaticRelations();});next.interactable=diplomacyPage<pages-1;
    }
    void UnifiedDiplomaticPower(int index)
    {
        if(index>=0&&index<CountryDiplomacy.Definitions.Length&&CountryDiplomacy.Definitions[index].Id=="theodoro"){TheodoroCourt();return;}
        if(index>=0&&index<CountryDiplomacy.Definitions.Length&&CountryDiplomacy.Definitions[index].Id=="gazaria"){GazariaCourt();return;}
        if(index<0||index>=CountryDiplomacy.Definitions.Length){DiplomaticRelations();return;}
        if(WarTheatre.InformationOnly(CountryDiplomacy.Definitions[index].Id)){DiplomaticRelations();return;}
        var d=CountryDiplomacy.Definitions[index];var ally=CouncilActions.Allies[index];
        var stage=DiplomacyPage(d.Name,DiplomaticChronicles.All[index].Religion,DiplomaticRelations,d.Id);
        var heading=CampaignHUD.Panel(stage,"Relationship",new Vector2(0,.73f),Vector2.one);ImperialTheme.Panel(heading,false);
        DiplomacyFlag(heading.transform,index,new Vector2(.02f,.17f),new Vector2(.17f,.90f));
        DiplomaticSummary.Draw(heading.transform,index,new Vector2(.19f,.13f),new Vector2(.97f,.87f),25);
        var cargo=CampaignHUD.Panel(stage,"Aid and commitments",new Vector2(0,.40f),new Vector2(1,.705f));ImperialTheme.Panel(cargo,false);
        DiplomacyText(cargo.transform,"Relief and intervention",new Vector2(.025f,.72f),new Vector2(.975f,.96f),26);
        string standing=AidStanding(index);
        string war=CountryDiplomacy.WarStatus(index);
        if(war!="No war commitment")standing=standing.Length==0?war:standing+" · "+war;
        var statusLine=DiplomacyText(cargo.transform,standing,new Vector2(.025f,.47f),new Vector2(.975f,.72f),22);
        var delivered=DiplomaticStoryAid.DeliveredCargo(index);
        if(delivered!=null){
            statusLine.raycastTarget=true;
            statusLine.gameObject.AddComponent<CampaignChoiceTooltip>().Hint="Preparation aid received: "+delivered;
        }
        int state=Relief.State(index);
        var stores=Relief.Offer(index,Relief.Stores);
        var troops=Relief.Offer(index,Relief.Military);
        string info=state==1||state==2||state==4?AidRouting.Cargo(index):
            stores==null&&troops==null?WarInterventions.Terms(index):
            (stores==null?"":stores.ToString())+(stores!=null&&troops!=null?"   /   ":"")+(troops==null?"":troops.ToString())+
            "\n"+AidRouting.Route(index)+" · "+ally.Days+" days · "+(Relief.Resident(index)?"Envoy":"Letter")+" "+Relief.Chance(index).ToString("0.#")+"% · "+Relief.Cost(index).ToString("N0")+" gold";
        DiplomacyText(cargo.transform,info,new Vector2(.025f,.02f),new Vector2(.975f,.48f),20);
        var options=new System.Collections.Generic.List<DiplomaticOrder>();
        if(state==1)options.Add(DiplomaticOrder.Expedite);
        else if(state==0||state==3){
            if(stores!=null)options.Add(DiplomaticOrder.RequestAid);
            if(troops!=null)options.Add(DiplomaticOrder.Military);
        }
        if(d.WarEligible)options.Add(DiplomaticOrder.War);
        options.Add(CountryDiplomacy.EnvoyState(index)==CountryDiplomacy.EnvoyAssignment.None?DiplomaticOrder.Dispatch:DiplomaticOrder.Recall);
        for(int n=0;n<options.Count;n++)DiplomacyOrderButton(stage,index,options[n],new Vector2(n/(float)options.Count+.005f,.18f),new Vector2((n+1f)/options.Count-.005f,.36f));
        CampaignHUD.MakeButton(stage,"The realm and its interests",new Vector2(0,0),new Vector2(.48f,.13f),()=>{Chronicle(index);ControlSingleton.Instance.ReturnAction=()=>DiplomaticPower(index);});
        var advanced=CampaignHUD.MakeButton(stage,"Advanced diplomacy",new Vector2(.52f,0),new Vector2(1,.13f),()=>AdvancedDiplomacy(index));
        advanced.interactable=CountryDiplomacy.EnvoyState(index)==CountryDiplomacy.EnvoyAssignment.Resident;
        if(!advanced.interactable)advanced.GetComponentInChildren<TMP_Text>().text="Advanced diplomacy · envoy must be resident";
    }
    void AdvancedDiplomacy(int index)
    {
        var d=CountryDiplomacy.Definitions[index];
        var stage=DiplomacyPage(d.Name+" · Advanced diplomacy",CountryDiplomacy.Attitude(index)+" · "+CountryDiplomacy.FinalChance(index).ToString("0")+"% acceptance · "+CountryDiplomacy.EnvoyStatus(index),()=>DiplomaticPower(index),d.Id," · Advanced diplomacy");
        DiplomaticOrder[] orders=d.WarEligible?new[]{DiplomaticOrder.Gift,DiplomaticOrder.War,DiplomaticOrder.RenewWar}:new[]{DiplomaticOrder.Gift};
        for(int n=0;n<orders.Length;n++) {
            int item=n;var order=orders[n];bool trakai=TrakaiIconGift.IsCountry(index);float x=n%2*.51f,top=1-n/2*(trakai?.44f:.505f);
            var card=CampaignHUD.Panel(stage,OrderTitle(order),new Vector2(x,top-(trakai?.42f:.485f)),new Vector2(x+.49f,top));ImperialTheme.Panel(card,false);
            DiplomacyText(card.transform,OrderTitle(order),new Vector2(.04f,.78f),new Vector2(.96f,.96f),27);
            DiplomacyText(card.transform,order==DiplomaticOrder.Gift?"Improve goodwill at this court.":order==DiplomaticOrder.War?"Ask this power to fight the Ottomans.":order==DiplomaticOrder.RenewWar?"Reopen negotiations for military intervention.":"Petition this court for fresh aid.",new Vector2(.04f,.25f),new Vector2(.96f,.76f),21);
            string reason=OrderReason(index,order);
            var review=CampaignHUD.MakeButton(card.transform,reason??"View terms",new Vector2(.04f,.04f),new Vector2(.96f,.23f),()=>ReviewDiplomaticOrder(index,orders[item]));review.interactable=reason==null;
            var label=review.GetComponentInChildren<TMP_Text>();label.enableAutoSizing=true;label.fontSizeMin=16;label.fontSizeMax=21;
        }
        if(TrakaiIconGift.IsCountry(index))CampaignHUD.MakeButton(stage,"Send an icon of the Mother of God to Trakai · 1,750 gold",new Vector2(0,0),new Vector2(1,.11f),()=>ReviewTrakaiGift(index));
    }
    static string OrderTitle(DiplomaticOrder order)
    {
        switch(order) {
            case DiplomaticOrder.RequestAid:return "Request assistance";case DiplomaticOrder.Military:return "Request military aid";case DiplomaticOrder.Expedite:return "Expedite aid";
            case DiplomaticOrder.Dispatch:return "Send an envoy";case DiplomaticOrder.Recall:return "Recall the envoy";
            case DiplomaticOrder.Gift:return "Generous gifts";case DiplomaticOrder.RenewAid:return "Renew the aid appeal";
            case DiplomaticOrder.War:return "Request intervention";default:return "Renew the war appeal";
        }
    }
    string OrderReason(int i,DiplomaticOrder order)
    {
        switch(order) {
            case DiplomaticOrder.RequestAid:return Relief.Reason(i,Relief.Stores);
            case DiplomaticOrder.Military:return Relief.Reason(i,Relief.Military);
            case DiplomaticOrder.Expedite:return DailyLifeEvents.I("iAidState"+i)!=1||DailyLifeEvents.I("iAidDays"+i)<=1?"No expedition that can arrive sooner":DailyLifeEvents.I("iMoney")<1000?"Requires 1,000 gold":null;
            case DiplomaticOrder.Dispatch:return CountryDiplomacy.DispatchReason(i);case DiplomaticOrder.Recall:return CountryDiplomacy.RecallReason(i);
            case DiplomaticOrder.Gift:return CountryDiplomacy.GiftReason(i);case DiplomaticOrder.RenewAid:return CountryDiplomacy.RenewReason(i,false);
            case DiplomaticOrder.War:return CountryDiplomacy.WarReason(i);default:return CountryDiplomacy.RenewReason(i,true);
        }
    }
    string OrderTerms(int i,DiplomaticOrder order)
    {
        var d=CountryDiplomacy.Definitions[i];
        switch(order) {
            case DiplomaticOrder.RequestAid:return Relief.Terms(i,Relief.Stores);
            case DiplomaticOrder.Military:return Relief.Terms(i,Relief.Military);
            case DiplomaticOrder.Expedite:return "1,000 gold · Bring the committed expedition up to five calendar days closer. Earliest arrival: tomorrow.";
            case DiplomaticOrder.Dispatch:return "Assign one available envoy. Outward journey: "+d.EnvoyDays+" calendar days. Goodwill improves only while resident; gifts and deeper negotiations then become available.";
            case DiplomaticOrder.Recall:return "Return journey: "+d.EnvoyDays+" calendar days. Aid and war commitments remain. Resident work and unfinished renewal progress pause until an envoy returns to this court.";
            case DiplomaticOrder.Gift:return "3,000 gold · Goodwill +"+Mathf.Min(10,95-CountryDiplomacy.Goodwill(i)).ToString("0")+" (maximum 95).\n50% chance to improve attitude by one level, up to Friendly. Gifts cannot create an alliance.";
            case DiplomaticOrder.RenewAid:case DiplomaticOrder.RenewWar:
                bool war=order==DiplomaticOrder.RenewWar;int days=CountryDiplomacy.RenewalDays(i,war);
                return "1,000 gold · Ten resident days to unlock one further "+(war?"war negotiation":"aid request at its normal 1,000-gold cost")+".\nProgress pauses while the envoy is absent. "+(days>0?PlayerCount.Of(days,"resident day")+" remaining.":CountryDiplomacy.RenewalReady(i,war)?"Your renewed request is ready.":"This permission applies only to "+(war?"war":"aid")+".");
            default:
                if(CountryDiplomacy.WarState(i)>=CountryDiplomacy.WarCommitment.Mobilising)return CountryDiplomacy.WarStatus(i)+"\n\n"+WarInterventions.Summary(i);
                return d.WarEligible?CountryDiplomacy.FinalChance(i).ToString("0")+"% acceptance · No additional gold charge.\nRequires Friendly relations and at least 75% acceptance. Success creates Allied status, then "+d.MobilisationDays+" days of mobilisation. "+WarInterventions.Terms(i):d.Id=="morea"?"The brothers' decisions determine Morean cooperation. Ordinary aid and resident diplomacy remain available here.":"This court can send aid. It will not enter the war.";
        }
    }
    void DiplomacyOrderButton(Transform parent,int i,DiplomaticOrder order,Vector2 min,Vector2 max)
    {
        string reason=OrderReason(i,order);
        var b=CampaignHUD.MakeButton(parent,OrderTitle(order),min,max,()=>ReviewDiplomaticOrder(i,order));b.interactable=reason==null;
        CampaignChoiceTooltip.Attach(b,reason??OrderTerms(i,order));
        var text=b.GetComponentInChildren<TMP_Text>();text.enableAutoSizing=true;text.fontSizeMin=17;text.fontSizeMax=24;
    }
    void ReviewDiplomaticOrder(int i,DiplomaticOrder order)
    {
        Action back=()=>{if(order==DiplomaticOrder.Gift||order==DiplomaticOrder.RenewWar)AdvancedDiplomacy(i);else DiplomaticPower(i);};
        var stage=DiplomacyPage(OrderTitle(order),CountryDiplomacy.Definitions[i].Name,back);
        DiplomacyText(stage,OrderTerms(i,order)+"\n\nThis uses your major action and advances the turn.",new Vector2(.04f,.28f),new Vector2(.96f,.94f),28);
        string reason=OrderReason(i,order);bool submitted=false;
        var confirm=CampaignHUD.MakeTurnButton(stage,reason??"Confirm · "+OrderTitle(order),new Vector2(.04f,.06f),new Vector2(.65f,.22f),()=>{
            if(submitted)return;submitted=true;string report;bool ok;
            switch(order) {
                case DiplomaticOrder.RequestAid:case DiplomaticOrder.Military:ok=CouncilActions.RequestAid(i,order==DiplomaticOrder.Military?Relief.Military:Relief.Stores,out report);break;
                case DiplomaticOrder.Expedite:ok=CouncilActions.HurryAid(i,out report);break;
                case DiplomaticOrder.Dispatch:ok=CountryDiplomacy.Dispatch(i,out report);break;
                case DiplomaticOrder.Recall:ok=CountryDiplomacy.Recall(i,out report);break;
                case DiplomaticOrder.Gift:ok=CountryDiplomacy.Gift(i,out report);break;
                case DiplomaticOrder.RenewAid:ok=CountryDiplomacy.Renew(i,false,out report);break;
                case DiplomaticOrder.War:ok=CountryDiplomacy.NegotiateWar(i,out report);break;
                default:ok=CountryDiplomacy.Renew(i,true,out report);break;
            }
            if(!ok)submitted=false;Finish(ok,report);
        });confirm.interactable=reason==null;
        CampaignHUD.MakeButton(stage,"Cancel",new Vector2(.69f,.06f),new Vector2(.96f,.22f),()=>back());
    }
}

// Small scalable theatrical-mask emblem. Its text label always accompanies its colour.
public sealed class DiplomaticMaskBadge : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();Rect rect=GetPixelAdjustedRect();float size=Mathf.Min(rect.width,rect.height),x=rect.center.x,y=rect.center.y;
        AddFace(mesh,new Vector2(x-size*.11f,y+size*.09f),size*.68f,new Color(color.r*.65f,color.g*.65f,color.b*.65f,color.a));
        AddFace(mesh,new Vector2(x+size*.1f,y-size*.07f),size*.78f,color);
    }
    static void Shape(VertexHelper mesh,Vector2 centre,Vector2[] points,Color tint)
    {
        int start=mesh.currentVertCount;mesh.AddVert(centre,tint,Vector2.zero);
        foreach(var p in points)mesh.AddVert(p,tint,Vector2.zero);
        for(int j=0;j<points.Length;j++)mesh.AddTriangle(start,start+1+j,start+1+(j+1)%points.Length);
    }
    static void AddFace(VertexHelper mesh,Vector2 c,float size,Color tint)
    {
        var p=new Vector2[16];for(int n=0;n<16;n++){float a=n*Mathf.PI*2/16;p[n]=c+new Vector2(Mathf.Cos(a)*size*.39f,Mathf.Sin(a)*size*.49f);}
        Shape(mesh,c,p,tint);Color dark=new Color(.035f,.06f,.08f,tint.a);
        for(int side=-1;side<=1;side+=2){Vector2 e=c+new Vector2(side*size*.16f,size*.11f);Shape(mesh,e,new[]{e+new Vector2(-size*.10f,0),e+new Vector2(0,size*.04f),e+new Vector2(size*.10f,0),e+new Vector2(0,-size*.04f)},dark);}
        Vector2 m=c+new Vector2(0,-size*.19f);Shape(mesh,m,new[]{m+new Vector2(-size*.16f,size*.035f),m+new Vector2(size*.16f,size*.035f),m+new Vector2(size*.10f,-size*.045f),m+new Vector2(-size*.10f,-size*.045f)},dark);
    }
}
