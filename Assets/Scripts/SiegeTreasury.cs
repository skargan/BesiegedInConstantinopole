using System;

public static class SiegeTreasury
{
    public const int GrainCapacity = 5000;
    public const string StoresHint = "Grain held by the Crown and issued to feed the city during the siege.";
    public const string MarketHint = "The total grain currently offered for sale by the city’s merchants.";
    public static readonly string[] TaxNames = {"Lenient", "Standard", "Heavy", "Extractive"};
    public static readonly string[] RationNames = {"Standard", "Generous", "Besieged", "Harsh", "Starvation"};
    static readonly double[] RationRates = {1, 1.5, .75, .5, 0};
    static readonly int[] TaxRates = {0, 1, 2, 4};
    static readonly int[] Fallback = {1, 0, 2, 3};
    public static readonly string[] Groups = {"Army", "Public", "Clergy", "Nobles"};
    static readonly string[] Support = {"fTroopRep", "fPeopleRep", "fPriestRep", "fNobleRep"};
    static int I(string key) => DailyLifeEvents.I(key);
    static void Set(string key, int value) => VariableSingleton.SetInt(key, value);
    public static int Ration => Math.Max(0, Math.Min(4, I("iProvisionRation")));
    public static int BesiegedDays => I("iProvisionRationMarks");
    public static int GenerousDays => I("iProvisionGenerousDays");
    public static double OrderedDemand => SharedProvisions.CityDemand * RationRates[Ration];
    public static int PlannedTax => I("iSiegeTaxPlan") == 0 ? 1 : I("iSiegeTaxPlan") - 1;
    public static int CurrentTax => VariableSingleton.CompletedSiegeDays % 7 == 0 ? PlannedTax : ActiveTax;
    public static int PendingAudiences => I("iSiegeTaxAudiences");
    public static bool AudienceDue => PendingAudiences > 0 && ActiveTax == 0 &&
        I("iSiegeTaxCollected") == VariableSingleton.CompletedSiegeDays;
    static int ActiveTax => I("iSiegeTaxActive") == 0 ? 1 : I("iSiegeTaxActive") - 1;
    public static void ResetForRestore()
    {
        foreach (string key in new[]{"iSiegeTaxPlan","iSiegeTaxActive","iSiegeTaxCollected","iSiegeTaxAudiences"})
            Set(key, 0);
    }
    public static int CollectionIn => 7 - VariableSingleton.CompletedSiegeDays % 7;
    public static int TaxIncome(int policy) => (int)Math.Ceiling(PopulationAccounting.People / 1000d) * TaxRates[policy];
    public static int WeeklyIncome => VariableSingleton.HasSiegeStarted()
        ? TaxIncome(CurrentTax) + 7 * (I("iIncome") + (TechnologySystem.Has("RomanTaxation") ? (int)(PopulationAccounting.People * 3 / 1000) : 0))
        : 0;
    public static int Grain => I("iMarketGrainReady") == 0 ? GrainCapacity : I("iMarketGrain");
    public static int Blockade => !VariableSingleton.HasSiegeStarted() ? 0
        : NavalState.Dominance == NavalState.Control.Ottoman ? 100
        : NavalState.Dominance == NavalState.Control.Contested ? 75 : 50;
    public static int DailyImports => 100 - Blockade;
    public static int GrainUnitPrice => VariableSingleton.HasSiegeStarted() ? 10 : PreparationPrice(Grain);

    static int PreparationPrice(int remaining) => 5 - Math.Min(3, Math.Max(0, (remaining - 1) / 1250));

    public static long GrainCost(int quantity)
    {
        if (VariableSingleton.HasSiegeStarted()) return 10L * quantity;
        int stock = Grain;
        long cost = 0;
        for (int floor = 3750; floor >= 0; floor -= 1250)
        {
            int amount = Math.Min(quantity, Math.Max(0, stock - floor));
            cost += (long)amount * (5 - floor / 1250);
            stock -= amount;
            quantity -= amount;
        }
        return cost + 5L * quantity;
    }

    static void SetGrain(int quantity)
    {
        Set("iMarketGrain", quantity);
        Set("iMarketGrainReady", 1);
    }
    public static void BuyGrain(int quantity) => SetGrain(Grain - quantity);
    public static void Replenish(int elapsedDays, int dailyImports) => SetGrain((int)Math.Min(GrainCapacity, Grain + (long)dailyImports * elapsedDays));
    public static void OrderRation(int ration) => Set("iProvisionRation", ration);
    public static void PlanTax(int policy) => Set("iSiegeTaxPlan", policy + 1);

    public static double IssueRations(double need, out string report, out bool hunger)
    {
        int ordered = Ration;
        int issued = ordered;
        double stock = SharedProvisions.Stock(SharedProvisions.City);
        if (stock + .0000005 < need * RationRates[ordered])
        {
            int ranking = Array.IndexOf(Fallback, ordered);
            issued = 3;
            for (int i = ranking + 1; i < Fallback.Length; i++)
            {
                if (stock + .0000005 < need * RationRates[Fallback[i]]) continue;
                issued = Fallback[i];
                break;
            }
            if (stock <= .0000005) issued = 4;
            OrderRation(issued);
        }
        double used = SharedProvisions.Take(SharedProvisions.City, need * RationRates[issued]);
        hunger = issued == 4 || used + .0000005 < need * RationRates[issued];
        report = (issued == ordered ? "" : "Stores ran short. ") +
            (hunger && used > 0 ? "Partial ration" : RationNames[issued] + " ration") +
            " issued · " + SharedProvisions.Format(used) + " distributed · " +
            SharedProvisions.Format(SharedProvisions.Stock(SharedProvisions.City)) + " remain.";
        if (hunger || need <= 0) return used;
        if (issued == 2 || issued == 3)
        {
            int marks = I("iProvisionRationMarks") + (issued == 3 ? 3 : 1);
            Set("iProvisionRationMarks", marks % 3);
            if (marks >= 3)
            {
                VariableSingleton.ChangePercentFloat("fPeopleRep", -.01f);
                report += " Public morale −1.";
            }
        }
        if (issued == 1 && VariableSingleton.GetFloatVariable("fPeopleRep") < .75f)
        {
            int days = I("iProvisionGenerousDays") + 1;
            Set("iProvisionGenerousDays", days % 3);
            if (days >= 3)
            {
                VariableSingleton.ChangePercentFloat("fPeopleRep", Math.Min(.01f, .75f - VariableSingleton.GetFloatVariable("fPeopleRep")));
                report += " Public morale +1.";
            }
        }
        return used;
    }

    public static string CompleteTaxDay(int completedDays)
    {
        if (completedDays <= 0) return "";
        if (completedDays % 7 == 1) Set("iSiegeTaxActive", PlannedTax + 1);
        if (completedDays % 7 != 0 || I("iSiegeTaxCollected") >= completedDays) return "";
        Set("iSiegeTaxCollected", completedDays);
        int policy = ActiveTax;
        if (policy == 0)
        {
            Set("iSiegeTaxAudiences", PendingAudiences + 1);
            return "Word spreads that the Emperor has waived this week’s tax. A delegation awaits you at the Treasury and Granaries.\n\n";
        }
        int gold = TaxIncome(policy);
        VariableSingleton.ChangeInt("iMoney", gold);
        int loss = policy - 1;
        foreach (string faction in Support)
            if (loss > 0) VariableSingleton.ChangePercentFloat(faction, -loss / 100f);
        return "Siege taxes: +" + gold.ToString("N0") + " gold." +
            (loss > 0 ? " Domestic support −" + loss + " in each faction." : "") + "\n\n";
    }

    public static bool ReceiveDelegation(int faction)
    {
        if (PendingAudiences <= 0 || faction < 0 || faction >= Support.Length) return false;
        VariableSingleton.ChangePercentFloat(Support[faction], .01f);
        Set("iSiegeTaxAudiences", PendingAudiences - 1);
        return true;
    }
}
