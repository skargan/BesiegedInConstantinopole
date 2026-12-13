using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Purchase presentation only. SupplyEconomy owns validation and the saved turn allowance.
public partial class CouncilUI
{
    readonly int[] marketQuantities = {100,10,1};
    int marketStep = 1;

    public void Market()
    {
        Open("Market", "");
        ControlSingleton.Instance.ReturnAction=TreasuryAndGranaries;
        // Keep the authored full-screen artwork; replace the generic scroll layout with one compact desk.
        foreach(Transform child in screen.transform)
            if(child.name!="Scene artwork" && child.name!="Imperial goldwork")child.gameObject.SetActive(false);
        var panel=CampaignHUD.Panel(screen.transform,"Market desk",new Vector2(.515f,.025f),new Vector2(.985f,.975f));
        ImperialTheme.Panel(panel,false);
        MarketText(panel.transform,"MARKET",new Vector2(.04f,.93f),new Vector2(.96f,.985f),29);
        var horizon=MarketText(panel.transform,"Food reserves: "+SupplyEconomy.DaysLeft+" full days",new Vector2(.04f,.845f),new Vector2(.96f,.93f),21);
        var stepPanel=CampaignHUD.Panel(panel.transform,"Market quantity step",new Vector2(.025f,.78f),new Vector2(.975f,.84f));
        ImperialTheme.Panel(stepPanel,false);
        MarketText(stepPanel.transform,"Quantity step",new Vector2(.025f,.09f),new Vector2(.42f,.91f),21);
        int[] steps={1,10,100};
        for(int i=0;i<steps.Length;i++) {
            int step=steps[i];float x=.44f+i*.18f;
            var button=CampaignHUD.MakeButton(stepPanel.transform,step.ToString(),new Vector2(x,.09f),new Vector2(x+.16f,.91f),()=>{marketStep=step;Market();});
            button.gameObject.name="Market step "+step;
            LedgerChoice(button, marketStep==step);
            MarketButtonText(button,21);
        }
        string[] resources={"iProvisions","iMaterials","iAmmunition"},names={"Imperial food stores","Materials","Ammunition"};
        for(int i=0;i<resources.Length;i++) {
            int index=i;string resource=resources[i];float top=.77f-i*.185f;
            var row=CampaignHUD.Panel(panel.transform,"Market "+resource,new Vector2(.025f,top-.175f),new Vector2(.975f,top));
            ImperialTheme.Panel(row,false);row.GetComponent<Image>().color=ImperialTheme.Surface;
            var stored=MarketText(row.transform,names[i]+"  "+(resource==SharedProvisions.City?SharedProvisions.Format(SharedProvisions.Stock(resource)):CouncilActions.Int(resource).ToString("N0")),new Vector2(.025f,.72f),new Vector2(.975f,.985f),26);
            string period=VariableSingleton.HasSiegeStarted()?"today":"this month";
            var availability=MarketText(row.transform,SupplyEconomy.Price(resource)+" gold each  ·  Available "+period+": "+MarketPurchaseLimits.Remaining(resource).ToString("N0")+" / "+MarketPurchaseLimits.Limit(resource).ToString("N0"),new Vector2(.025f,.49f),new Vector2(.975f,.72f),20);

            var fieldObject=CampaignHUD.Panel(row.transform,"Market quantity "+resource,new Vector2(.12f,.08f),new Vector2(.42f,.46f));
            ImperialTheme.Panel(fieldObject,false);
            var input=fieldObject.AddComponent<TMP_InputField>();
            var value=MarketText(fieldObject.transform,"",new Vector2(.04f,.06f),new Vector2(.96f,.94f),25);
            value.alignment=TextAlignmentOptions.Center;value.raycastTarget=false;
            input.textViewport=fieldObject.GetComponent<RectTransform>();input.textComponent=(TextMeshProUGUI)value;
            input.targetGraphic=fieldObject.GetComponent<Image>();input.contentType=TMP_InputField.ContentType.IntegerNumber;
            input.characterValidation=TMP_InputField.CharacterValidation.Digit;input.characterLimit=10;
            input.customCaretColor=true;input.caretColor=ImperialTheme.Ivory;input.selectionColor=new Color(.45f,.35f,.15f,.75f);
            input.text=marketQuantities[index].ToString();

            var buy=CampaignHUD.MakeButton(row.transform,"Buy",new Vector2(.55f,.08f),new Vector2(.975f,.46f),()=>{
                if(SupplyEconomy.Buy(resource,marketQuantities[index],out var report))
                {
                    ManagerUI.CommitImperialOrder();
                    VariableSingleton.Instance.Save();
                }
                Market();notice.text=report;
            });
            buy.gameObject.name="Market buy "+resource;MarketButtonText(buy,22);
            var costHint=buy.gameObject.AddComponent<CampaignChoiceTooltip>();
            costHint.Icon=CampaignStatArt.Get(CampaignStatArt.Stat.Health);
            int stock=MarketPurchaseLimits.Remaining(resource);
            int affordable=SupplyEconomy.AffordableQuantity(resource);
            int space=int.MaxValue-CouncilActions.Int(resource);
            int limit=Math.Max(0,Math.Min(space,Math.Min(stock,affordable)));
            var less=CampaignHUD.MakeButton(row.transform,"−",new Vector2(.025f,.08f),new Vector2(.105f,.46f),()=>input.text=Math.Max(1,marketQuantities[index]-marketStep).ToString());
            var more=CampaignHUD.MakeButton(row.transform,"+",new Vector2(.435f,.08f),new Vector2(.515f,.46f),()=>input.text=Math.Min(limit,(long)marketQuantities[index]+marketStep).ToString());
            less.name="Market decrease "+resource;more.name="Market increase "+resource;
            MarketButtonText(less,25);MarketButtonText(more,25);
            availability.text=SupplyEconomy.Price(resource)+" gold each · "+stock.ToString("N0")+" available "+period+
                (limit<stock?" · "+(space<affordable?"Storage limit ":"Can afford ")+limit.ToString("N0"):"");
            CampaignChoiceTooltip premiumHint=null;
            TMP_Text premium=null;
            if(resource==SharedProvisions.City){
                AttachLedgerHint(stored,SiegeTreasury.StoresHint);
                availability.text="Market grain  "+stock.ToString("N0");
                AttachLedgerHint(availability,SiegeTreasury.MarketHint);
                premium=MarketText(row.transform,"",new Vector2(.53f,.43f),new Vector2(.975f,.68f),17);
                premium.color=new Color(1f,.48f,.44f);
                premium.alignment=TextAlignmentOptions.MidlineRight;
                premiumHint=AttachLedgerHint(premium,"");
                availability.rectTransform.anchorMax=new Vector2(.56f,.72f);
            }
            Action refresh=()=>{
                long.TryParse(input.text,out long entered);
                int quantity=(int)Math.Min(limit,Math.Max(0,entered));
                if(entered!=quantity || limit==0)input.SetTextWithoutNotify(quantity.ToString());
                marketQuantities[index]=quantity;
                if(resource==SharedProvisions.City){
                    long surcharge=SupplyEconomy.Cost(resource,quantity)-2L*quantity;
                    bool higher=!VariableSingleton.HasSiegeStarted()&&surcharge>0;
                    premium.gameObject.SetActive(higher);
                    premium.text="!  "+surcharge.ToString("N0")+" gold above base";
                    premiumHint.Hint="Merchants ask more for each quarter of the stock they sell through. This order reaches the dearer sacks. "+surcharge.ToString("N0")+" gold above base.";
                    int days=SupplyEconomy.DaysLeft;
                    double demand=SiegeTreasury.OrderedDemand;
                    double projected=demand>0?Math.Floor((SharedProvisions.Stock(resource)+quantity)/demand):days;
                    horizon.text=(demand<=0?"No ration ordered":"Food reserves: "+days+(projected>days?" → "+projected.ToString("N0"):"")+" full days");
                }
                less.interactable=quantity>1;more.interactable=quantity<limit;
                buy.interactable=quantity>0 && SupplyEconomy.PurchaseUnavailable(resource,quantity)==null;
                costHint.Hint=buy.interactable ? (costHint.Icon!=null ? "−1%" : "−1% vitality") : null;
                buy.GetComponentInChildren<TMP_Text>(true).text=limit==0?(stock==0?"Sold out":affordable==0?"Insufficient gold":"Stores full"):
                    quantity==0?"Enter quantity":"Buy · "+SupplyEconomy.Cost(resource,quantity).ToString("N0")+" gold";
            };
            input.onValueChanged.AddListener(_=>refresh());
            refresh();
        }
        var blockadeLabel=MarketText(panel.transform,"Food blockade  "+SiegeTreasury.Blockade+"%",new Vector2(.04f,.174f),new Vector2(.49f,.218f),21);
        var arrivals=MarketText(panel.transform,SiegeTreasury.DailyImports+" grain arriving daily",new Vector2(.49f,.174f),new Vector2(.96f,.218f),21);
        arrivals.alignment=TextAlignmentOptions.MidlineRight;
        if(SiegeTreasury.ImportPenaltyDays>0)
        {
            int days=SiegeTreasury.ImportPenaltyDays;
            arrivals.text=SiegeTreasury.DailyImports+" today · Half imports for "+days+(days==1?" day":" days");

        }
        var rim=CampaignHUD.Panel(panel.transform,"Blockade rim",new Vector2(.04f,.142f),new Vector2(.96f,.171f));
        rim.GetComponent<Image>().color=ImperialTheme.Gold;
        var track=CampaignHUD.Panel(rim.transform,"Blockade track",Vector2.zero,Vector2.one);
        var inset=(RectTransform)track.transform;
        inset.offsetMin=new Vector2(2,2);
        inset.offsetMax=-inset.offsetMin;
        track.GetComponent<Image>().color=new Color(.065f,.18f,.24f);
        if(SiegeTreasury.Blockade>0)
        {
            var fill=CampaignHUD.Panel(track.transform,"Blockade fill",Vector2.zero,new Vector2(SiegeTreasury.Blockade/100f,1));
            fill.GetComponent<Image>().color=new Color(.65f,.21f,.14f);
            CampaignHUD.Panel(fill.transform,"Burnished edge",new Vector2(0,.66f),Vector2.one).GetComponent<Image>().color=new Color(.89f,.40f,.19f);
        }
        for(int i=1;i<4;i++)
            CampaignHUD.Panel(track.transform,"Quarter",new Vector2(i*.25f-.002f,0),new Vector2(i*.25f+.002f,1)).GetComponent<Image>().color=ImperialTheme.Gold;
        foreach(var decoration in rim.GetComponentsInChildren<Image>())
            decoration.raycastTarget=decoration.gameObject==rim;
        var blockadeHint=rim.AddComponent<CampaignChoiceTooltip>();
        blockadeHint.Hint=SiegeTreasury.ImportHint;
        AttachLedgerHint(blockadeLabel,blockadeHint.Hint);
        AttachLedgerHint(arrivals,blockadeHint.Hint);
        notice.transform.SetParent(panel.transform,false);notice.gameObject.SetActive(true);
        var noticeRect=notice.rectTransform;noticeRect.anchorMin=new Vector2(.04f,.082f);noticeRect.anchorMax=new Vector2(.96f,.135f);noticeRect.offsetMin=noticeRect.offsetMax=Vector2.zero;
        notice.fontSize=19;notice.fontSizeMin=16;notice.fontSizeMax=19;notice.enableAutoSizing=true;notice.alignment=TextAlignmentOptions.Center;notice.text="";
        bool active=SiegeTreasury.Smuggling;
        var route=CampaignHUD.MakeButton(panel.transform,active?"Chrysopolis · +50 daily":"Turkish black market",new Vector2(.04f,.018f),new Vector2(.59f,.08f),()=>{
            if(SiegeTreasury.SmugglingBlocked!=null)return;
            var shade=CampaignHUD.Panel(screen.transform,"Smuggling review",Vector2.zero,Vector2.one);
            shade.GetComponent<Image>().color=new Color(0,0,0,.62f);
            shade.GetComponent<Image>().raycastTarget=true;
            var card=CampaignHUD.Panel(shade.transform,"Route terms",new Vector2(.27f,.30f),new Vector2(.73f,.70f));
            ImperialTheme.Panel(card,false);
            MarketText(card.transform,"Turkish black market",new Vector2(.05f,.75f),new Vector2(.95f,.95f),28).color=ImperialTheme.Gold;
            MarketText(card.transform,"Boatmen in Chrysopolis will smuggle grain across the Bosphorus to the city market, even under blockade.",new Vector2(.05f,.43f),new Vector2(.95f,.75f),22);
            MarketText(card.transform,"2,500 gold once  ·  +50 grain daily",new Vector2(.05f,.29f),new Vector2(.95f,.44f),22).color=ImperialTheme.Gold;
            ControlSingleton.Instance.ReturnAction=Market;
            CampaignHUD.MakeButton(card.transform,"Return",new Vector2(.05f,.06f),new Vector2(.43f,.25f),Market);
            var open=CampaignHUD.MakeButton(card.transform,"Open the route",new Vector2(.46f,.06f),new Vector2(.95f,.25f),()=>{
                if(SiegeTreasury.OpenSmugglingRoute())VariableSingleton.Instance.Save();
                Market();
            });
            open.name="Open Chrysopolis route";
        });
        route.name="Turkish black market";
        MarketButtonText(route,21);
        LedgerChoice(route,active,active?null:SiegeTreasury.SmugglingBlocked,true);
        if(active||SiegeTreasury.SmugglingBlocked==null)CampaignChoiceTooltip.Attach(route,active?"Grain arrives from Chrysopolis each day.":"Organise smuggling via Chrysopolis. 2,500 gold once · +50 grain daily");
        var back=CampaignHUD.MakeButton(panel.transform,"Return",new Vector2(.61f,.018f),new Vector2(.96f,.08f),()=>ControlSingleton.Instance.GoBack());
        back.gameObject.name="Market return";MarketButtonText(back,23);
        MarketMerchant.Attach(screen);
    }

    static TMP_Text MarketText(Transform parent,string text,Vector2 min,Vector2 max,int size)
    {
        var label=CampaignHUD.Label(parent,text,min,max,size);
        label.fontSizeMax=size;label.fontSizeMin=17;label.enableAutoSizing=true;
        label.overflowMode=TextOverflowModes.Truncate;label.alignment=TextAlignmentOptions.MidlineLeft;
        return label;
    }
    static void MarketButtonText(Button button,int size)
    {
        var label=button.GetComponentInChildren<TMP_Text>(true);
        label.fontSizeMax=size;label.fontSizeMin=17;label.enableAutoSizing=true;
    }
}
