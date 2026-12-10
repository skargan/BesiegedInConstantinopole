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

    public void TreasuryAndGranaries()
    {
        var desk = TreasuryDesk("Treasury and Granaries");
        ControlSingleton.Instance.ReturnAction = null;
        var stores = MarketText(desk, "Imperial stores  " + SharedProvisions.Format(SharedProvisions.Stock(SharedProvisions.City)),
            new Vector2(.04f,.85f), new Vector2(.49f,.92f), 22);
        var grain = MarketText(desk, "Market grain  " + SiegeTreasury.Grain.ToString("N0"),
            new Vector2(.52f,.85f), new Vector2(.96f,.92f), 22);
        AttachLedgerHint(stores, SiegeTreasury.StoresHint);
        AttachLedgerHint(grain, SiegeTreasury.MarketHint);
        MarketText(desk, "Siege taxation policy", new Vector2(.04f,.78f), new Vector2(.49f,.845f), 23);
        MarketText(desk, "Food policy", new Vector2(.52f,.78f), new Vector2(.96f,.845f), 23);
        for (int i = 0; i < SiegeTreasury.TaxNames.Length; i++)
        {
            int policy = i;
            float top = .695f - i * .12f;
            bool available = i != 3 || CouncilActions.Int("iFocus") == 2;
            string detail = i == 0 ? "+1 to a faction of your choice" :
                SiegeTreasury.TaxIncome(i).ToString("N0") + " gold / week" + (i >= 2 ? " · −" + (i - 1) + " each faction" : "");
            if (!available) detail = "Requires War Economy";
            var button = CampaignHUD.MakeButton(desk, SiegeTreasury.TaxNames[i] +
                (SiegeTreasury.PlannedTax == i ? " · Selected" : "") + "\n<size=80%>" + detail + "</size>",
                new Vector2(.04f,top-.106f), new Vector2(.49f,top),
                () => { SiegeTreasury.PlanTax(policy); SaveGames.Checkpoint(); TreasuryAndGranaries(); });
            button.interactable = available && SiegeTreasury.PlannedTax != i;
            MarketButtonText(button, 22);
        }
        int[] order = {1,0,2,3,4};
        string[] descriptions = {"1 per 1,000 · steady morale", "1.5 per 1,000 · +1 morale every 3 generous days",
            "0.75 per 1,000 · −1 morale every 3 days", "0.5 per 1,000 · −1 morale daily", "0 · escalating hunger"};
        for (int i = 0; i < order.Length; i++)
        {
            int policy = order[i];
            float top = .695f - i * .104f;
            var button = CampaignHUD.MakeButton(desk, SiegeTreasury.RationNames[policy] +
                (SiegeTreasury.Ration == policy ? " · Selected" : "") + "\n<size=80%>" + descriptions[policy] + "</size>",
                new Vector2(.52f,top-.094f), new Vector2(.96f,top),
                () => { SiegeTreasury.OrderRation(policy); SaveGames.Checkpoint(); TreasuryAndGranaries(); });
            MarketButtonText(button, 22);
            if (policy == 2) CampaignChoiceTooltip.Attach(button, SiegeTreasury.BesiegedDays + " of 3 days on reduced rations toward the next public morale loss.");
            if (policy == 1) CampaignChoiceTooltip.Attach(button, SiegeTreasury.GenerousDays + " of 3 generous days toward the next public morale gain, up to 75.");
            button.interactable = SiegeTreasury.Ration != policy;
        }
        string tax = VariableSingleton.HasSiegeStarted()
            ? SiegeTreasury.TaxNames[SiegeTreasury.CurrentTax] + " · due in " + SiegeTreasury.CollectionIn + "d"
            : "Collection begins during the siege";
        MarketText(desk, tax, new Vector2(.04f,.707f), new Vector2(.49f,.775f), 19);
        string ration = VariableSingleton.HasSiegeStarted() ? SharedProvisions.Format(SiegeTreasury.OrderedDemand) + " provisions / day"
            : "Distribution begins during the siege";
        MarketText(desk, ration, new Vector2(.52f,.707f), new Vector2(.96f,.775f), 19);
        if (SiegeTreasury.PendingAudiences > 0)
            CampaignHUD.MakeButton(desk, "Receive delegation", new Vector2(.04f,.156f), new Vector2(.49f,.222f), TreasuryDelegation);
        CampaignHUD.MakeButton(desk, "Market", new Vector2(.04f,.089f), new Vector2(.49f,.153f), Market);
        CampaignHUD.MakeButton(desk, "Special actions", new Vector2(.52f,.089f), new Vector2(.96f,.153f), TreasurySpecialActions);
        CampaignHUD.MakeButton(desk, "Return", new Vector2(.29f,.015f), new Vector2(.71f,.077f), () => ControlSingleton.Instance.GoBack());
    }

    void TreasurySpecialActions()
    {
        var desk = TreasuryDesk("Special actions");
        ControlSingleton.Instance.ReturnAction = TreasuryAndGranaries;
        CampaignHUD.MakeButton(desk, "Emergency tax levy\n<size=80%>Under development</size>",
            new Vector2(.08f,.65f), new Vector2(.92f,.8f), () => {}).interactable = false;
        CampaignHUD.MakeButton(desk, "Seize the grain\n<size=80%>Under development</size>",
            new Vector2(.08f,.47f), new Vector2(.92f,.62f), () => {}).interactable = false;
        CampaignHUD.MakeButton(desk, "Return", new Vector2(.29f,.025f), new Vector2(.71f,.12f), TreasuryAndGranaries);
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
