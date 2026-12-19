using TMPro;
using UnityEngine;
using UnityEngine.UI;

public partial class CouncilUI
{
    static CampaignChoiceTooltip AttachLedgerHint(TMP_Text label, string hint)
    {
        label.raycastTarget = true;
        var tooltip = label.gameObject.AddComponent<CampaignChoiceTooltip>();
        tooltip.Hint = hint;
        return tooltip;
    }

    Transform TreasuryDesk(string heading)
    {
        Open("Treasury and Granaries", "");
        foreach (Transform child in screen.transform)
            if (child.name != "Scene artwork" && child.name != "Imperial goldwork")
                child.gameObject.SetActive(false);

        var desk = CampaignHUD.Panel(screen.transform, heading, new Vector2(.58f,.025f), new Vector2(.985f,.975f));
        ImperialTheme.Panel(desk, false);
        MarketText(desk.transform, heading, new Vector2(.04f,.925f), new Vector2(.96f,.99f), 30);
        return desk.transform;
    }

    static void LedgerChoice(Button button, bool selected, string requirement = null, bool keepFrameWhenLocked = false)
    {
        if (!selected && requirement == null) return;
        var colors = button.colors;
        colors.disabledColor = Color.white;
        colors.fadeDuration = 0;
        button.colors = colors;
        button.interactable = false;
        var label = button.GetComponentInChildren<TMP_Text>();
        var face = button.GetComponent<Image>();
        if (requirement != null)
        {
            face.sprite = null;
            face.color = new Color(.105f,.122f,.143f);
            label.color = new Color(.72f,.74f,.76f);
            button.transform.Find("Imperial goldwork").gameObject.SetActive(keepFrameWhenLocked);
            CampaignChoiceTooltip.Attach(button, requirement);
            return;
        }
        // Keep the mosaic visible beneath a lapis wash, with a second cue for colour-blind players.
        var wash = CampaignHUD.Panel(button.transform, "Chosen", Vector2.zero, Vector2.one);
        wash.transform.SetAsFirstSibling();
        wash.GetComponent<Image>().color = new Color(.07f,.38f,.71f,.64f);
        wash.GetComponent<Image>().raycastTarget = false;
        var edge = CampaignHUD.Panel(wash.transform, "Gold inset", new Vector2(.022f,.16f), new Vector2(.034f,.84f));
        edge.GetComponent<Image>().color = new Color(1f,.81f,.4f);
        edge.GetComponent<Image>().raycastTarget = false;
        label.color = Color.white;
    }

    static Transform PolicyColumn(Transform desk, string title, float x, string subtitle)
    {
        var panel = CampaignHUD.Panel(desk, title, new Vector2(x,.169f), new Vector2(x+.464f,.821f));
        ImperialTheme.Panel(panel,false);
        panel.GetComponent<Image>().color = ImperialTheme.Surface;
        var heading = MarketText(panel.transform,title,new Vector2(.03f,.902f),new Vector2(.97f,.99f),23);
        heading.alignment = TextAlignmentOptions.Center;
        var detail = MarketText(panel.transform,subtitle,new Vector2(.03f,.811f),new Vector2(.97f,.91f),19);
        detail.alignment = TextAlignmentOptions.Center;
        detail.color = new Color(1f,.81f,.49f);
        return panel.transform;
    }

    public void TreasuryAndGranaries()
    {
        var desk = TreasuryDesk("Treasury and Granaries");
        ControlSingleton.Instance.ReturnAction = null;
        var stores = MarketText(desk, "Imperial food stores  " + SharedProvisions.Format(SharedProvisions.Stock(SharedProvisions.City)),
            new Vector2(.035f,.83f), new Vector2(.50f,.923f), 22);
        var grain = MarketText(desk, "Market grain  " + SiegeTreasury.Grain.ToString("N0"),
            new Vector2(.52f,.83f), new Vector2(.97f,.923f), 22);
        AttachLedgerHint(stores, SiegeTreasury.StoresHint);
        AttachLedgerHint(grain, SiegeTreasury.MarketHint);
        bool siege = VariableSingleton.HasSiegeStarted();
        int days = SiegeTreasury.CollectionIn;
        string tax = siege ? "Next collection in " + days + (days == 1 ? " day" : " days") : "Collection begins with the siege";
        if (siege && SiegeTreasury.CurrentTax != SiegeTreasury.PlannedTax)
            tax = SiegeTreasury.TaxNames[SiegeTreasury.CurrentTax] + " in " + days + (days == 1 ? " day" : " days") + " · new rate next week";
        string ration = siege ? SharedProvisions.Format(SiegeTreasury.OrderedDemand) + " provisions per day" : "Distribution begins with the siege";
        var taxes = PolicyColumn(desk,"Siege taxation policy",.026f,tax);
        var food = PolicyColumn(desk,"Food distribution policy",.51f,ration);
        for (int i = 0; i < SiegeTreasury.TaxNames.Length; i++)
        {
            int policy = i;
            float top = .80f - i * .156f;
            bool available = i != 3 || CouncilActions.Int("iFocus") == 2;
            string detail = i == 0 ? "+1 to a faction of your choice" :
                SiegeTreasury.TaxIncome(i).ToString("N0") + " gold / week" + (i >= 2 ? " · −" + (i - 1) + " each faction" : "");
            if (!available) detail = "Requires War Economy";
            var button = CampaignHUD.MakeButton(taxes, SiegeTreasury.TaxNames[i] +
                "\n<size=80%>" + detail + "</size>",
                new Vector2(.035f,top-.138f), new Vector2(.965f,top),
                () => { SiegeTreasury.PlanTax(policy); SaveGames.Checkpoint(); TreasuryAndGranaries(); });
            LedgerChoice(button, SiegeTreasury.PlannedTax == i, available ? null : "Requires the War Economy focus.", keepFrameWhenLocked: true);
            MarketButtonText(button, 21);
        }
        int[] order = {1,0,2,3,4};
        string[] descriptions = {"1 per 1,000 · steady morale", "1.5 per 1,000 · +1 morale / 3 days",
            "0.75 per 1,000 · −1 morale / 3 days", "0.5 per 1,000 · −1 morale daily", "0 · escalating hunger"};
        for (int i = 0; i < order.Length; i++)
        {
            int policy = order[i];
            float top = .80f - i * .156f;
            var button = CampaignHUD.MakeButton(food, SiegeTreasury.RationNames[policy] +
                "\n<size=80%>" + descriptions[policy] + "</size>",
                new Vector2(.035f,top-.138f), new Vector2(.965f,top),
                () => { SiegeTreasury.OrderRation(policy); SaveGames.Checkpoint(); TreasuryAndGranaries(); });
            MarketButtonText(button, 21);
            if (policy == 2) CampaignChoiceTooltip.Attach(button, SiegeTreasury.BesiegedDays + " of 3 days on reduced rations toward the next public morale loss.");
            if (policy == 1) CampaignChoiceTooltip.Attach(button, SiegeTreasury.GenerousDays + " of 3 generous days toward the next public morale gain, up to 75.");
            LedgerChoice(button, SiegeTreasury.Ration == policy);
        }
        if (SiegeTreasury.PendingAudiences > 0)
            CampaignHUD.MakeButton(taxes, "Receive delegation", new Vector2(.035f,.038f), new Vector2(.965f,.16f), TreasuryDelegation);
        CampaignHUD.MakeButton(desk, "Market", new Vector2(.04f,.089f), new Vector2(.49f,.153f), Market);
        CampaignHUD.MakeButton(desk, "Special actions", new Vector2(.52f,.089f), new Vector2(.96f,.153f), TreasurySpecialActions);
        CampaignHUD.MakeButton(desk, "Return", new Vector2(.29f,.015f), new Vector2(.71f,.077f), () => ControlSingleton.Instance.GoBack());
    }

    void TreasurySpecialActions()
    {
        var desk = TreasuryDesk("Special actions");
        ImperialTheme.Frame(desk.gameObject);
        ControlSingleton.Instance.ReturnAction = TreasuryAndGranaries;
        EmergencyChoice(desk, SiegeTreasury.Emergency.Levy, .79f);
        EmergencyChoice(desk, SiegeTreasury.Emergency.Seizure, .60f);
        CampaignHUD.MakeButton(desk, "Return", new Vector2(.29f,.025f), new Vector2(.71f,.12f), TreasuryAndGranaries);
    }

    static string EmergencyTitle(SiegeTreasury.Emergency order) =>
        order == SiegeTreasury.Emergency.Levy ? "Emergency tax levy" : "Seize the grain";

    void EmergencyChoice(Transform desk, SiegeTreasury.Emergency order, float top)
    {
        string blocked = SiegeTreasury.Blocked(order);
        string detail = blocked ?? (order == SiegeTreasury.Emergency.Levy
            ? "+" + SiegeTreasury.LevyGold.ToString("N0") + " gold"
            : "+" + SiegeTreasury.RecoveredGrain.ToString("N0") + " provisions");
        var button = CampaignHUD.MakeButton(desk, EmergencyTitle(order) + "\n<size=80%>" + detail + "</size>",
            new Vector2(.08f,top-.15f), new Vector2(.92f,top), () => ReviewEmergency(order));
        button.name = EmergencyTitle(order);
        LedgerChoice(button,false,blocked);
    }

    void ReviewEmergency(SiegeTreasury.Emergency order)
    {
        if (SiegeTreasury.Blocked(order)!=null) { TreasurySpecialActions(); return; }
        string title = EmergencyTitle(order);
        var desk = TreasuryDesk(title);
        ControlSingleton.Instance.ReturnAction = TreasurySpecialActions;
        bool levy = order == SiegeTreasury.Emergency.Levy;
        string story = levy
            ? "The wealth of Constantinople has hardly disappeared. Much of it has merely found its way into cellars, strongboxes and the keeping of men who have suddenly discovered themselves to be impoverished."
            : "Imperial soldiers have been ordered to enter the merchants’ warehouses and requisition grain for the defence of the City. Some merchants cooperate while others are forced to.";
        MarketText(desk,story,new Vector2(.07f,.65f),new Vector2(.93f,.89f),24);
        var panel = CampaignHUD.Panel(desk,"Consequences",new Vector2(.06f,.42f),new Vector2(.94f,.63f));
        ImperialTheme.Panel(panel,false);
        var effects = MarketText(panel.transform,SiegeTreasury.Effects(order),new Vector2(.035f,.06f),new Vector2(.965f,.94f),22);
        effects.alignment = TextAlignmentOptions.Center;
        string terms = SiegeTreasury.Uses(order)==0
            ? "Once more after 30 days" + (levy ? " at 75% of the rate" : "")
            : "Last use this siege";
        bool danger = ImperialAudiences.Support(2) <= (levy ? 10 : 20) ||
            (levy && (ImperialAudiences.Support(3)<=5 || ImperialAudiences.Support(1)<=3));
        if (danger) terms += "\n<color=#FF8976>A faction will withdraw its support. Your reign will end.</color>";
        MarketText(desk,terms,new Vector2(.05f,.255f),new Vector2(.95f,.415f),21).alignment=TextAlignmentOptions.Center;
        var confirm = CampaignHUD.MakeTurnButton(desk,levy ? "Collect the levy" : "Send the soldiers",
            new Vector2(.1f,.14f),new Vector2(.9f,.24f),() => {
                if (!desk.gameObject.activeInHierarchy) return;
                if (!SiegeTreasury.CarryOut(order,out string report)) { TreasurySpecialActions(); return; }
                PalaceAdministration.RecordOrder(title,report);
                Achievements.CheckCampaign();
                ActionResults.Instance.Message = title + "\n\n" + report;
                manager.CompleteAction();
                if (danger) CampaignHUD.Instance.CheckEnding();
            });
        confirm.name = "Confirm emergency order";
        CampaignHUD.MakeButton(desk,"Return",new Vector2(.29f,.025f),new Vector2(.71f,.115f),TreasurySpecialActions);
    }

    public void TreasuryDelegation()
    {
        var desk = TreasuryDesk("A week without taxes");
        ControlSingleton.Instance.ReturnAction = TreasuryAndGranaries;
        MarketText(desk, "The collectors have stayed home this week. Word of the remission has reached the markets. Whom will you receive first?",
            new Vector2(.08f,.70f), new Vector2(.92f,.9f), 24);
        for (int i = 0; i < SiegeTreasury.Groups.Length; i++)
        {
            int faction = i;
            float top = .68f - i * .12f;
            CampaignHUD.MakeButton(desk, SiegeTreasury.Groups[i] + " · +1 support", new Vector2(.08f,top-.1f),
                new Vector2(.92f,top), () => {
                    if (!SiegeTreasury.ReceiveDelegation(faction)) return;
                    DecisionJournal.Record("tax-audience-"+VariableSingleton.Turn+"-"+SiegeTreasury.PendingAudiences,
                        "A week without taxes", SiegeTreasury.Groups[faction]+" support +1.");
                    SaveGames.Checkpoint();
                    TreasuryAndGranaries();
                });
        }
        CampaignHUD.MakeButton(desk, "Return", new Vector2(.29f,.025f), new Vector2(.71f,.12f), TreasuryAndGranaries);
    }
}
