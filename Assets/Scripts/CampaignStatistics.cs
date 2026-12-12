using System;
using System.Globalization;

// Shared presentation definitions. Values are always read from the campaign, never copied into another state.
public static class CampaignStatistics
{
    public sealed class Stat
    {
        public readonly string Name, ShortName, Key;
        readonly string meaning;
        static string Modifier(int value) => value.ToString("+0;−0;0",CultureInfo.InvariantCulture)+"%";
        public string Meaning => Key=="fNobleRep" ? meaning+"\nTax collection  "+Modifier(SiegeTreasury.NobleModifier)
            : Key=="fPriestRep" ? meaning+"\nResearch speed  "+Modifier(MonasticResearch.ClergyModifier) : meaning;
        public Stat(string name, string shortName, string key, string meaning) { Name=name; ShortName=shortName; Key=key; this.meaning=meaning; }
        public string Value => Key=="population" ? Number(PopulationAccounting.People) : Key==SharedProvisions.City ? SharedProvisions.Format(SharedProvisions.Stock(Key)) : Key.StartsWith("f") ? VariableSingleton.GetPercentFloat(Key) : Number(CouncilActions.Int(Key));
    }
    public static string FoodDays => SiegeTreasury.OrderedDemand<=0 ? "No ration" : Number(SupplyEconomy.DaysLeft) + (SupplyEconomy.DaysLeft == 1 ? " day" : " days");
    public static string FoodHeader => SharedProvisions.Format(SharedProvisions.Stock(SharedProvisions.City)) + " / " + FoodDays;
    public static string FoodTooltip => "Provisions: " + SharedProvisions.Format(SharedProvisions.Stock(SharedProvisions.City)) +
        "\nDaily consumption: " + SharedProvisions.Format(SiegeTreasury.OrderedDemand) + " provisions" +
        "\nDays remaining: " + FoodDays +
        "\nOne provision feeds 1,000 people for a day. Days remaining are full days at the current city ration rate.";

    public static string Number(long value) => value.ToString("N0", CultureInfo.InvariantCulture);
    public static readonly Stat[] Header = {
        new Stat("Emperor’s vitality","Vitality","fHealth","Your health, energy and ability to withstand the strain of leading a city under siege. Vitality helps you make decisions, fight in battle and survive assassination attempts."),
        new Stat("Gold","Gold","iMoney","Treasury available for purchases, labour and orders."),
        new Stat("Population","People","population","Individual inhabitants. Recruitment and daily food needs are based on this population."),
        new Stat("Materials","Materials","iMaterials","Construction supplies available for repairs and other works."),
        new Stat("Provisions","Food","iProvisions","Stored provisions and full days of city rations at the current rate."),
        new Stat("Secrets","Secrets","iSecrets","Knowledge and contacts used for research and intelligence operations."),
        new Stat("Archers","Archers","iArchers","Archers currently in service; excludes recruits awaiting deployment."),
        new Stat("Infantry","Infantry","iInfantry","Infantry currently in service; excludes recruits awaiting deployment."),
        new Stat("Cavalry","Cavalry","iCavalry","Cavalry currently in service, including any dismounted for wall defence."),
        new Stat("Varangian Guard","Guard","iVarangians","Varangian guards currently in service."),
        new Stat("Army morale","Army","fTroopRep","The army’s willingness to continue the defence. Higher morale strengthens the defenders during assaults on the walls."),
        new Stat("Public morale","Public","fPeopleRep","The population’s confidence in your rule. Food shortages are the greatest threat to public morale."),
        new Stat("Clergy support","Clergy","fPriestRep","Clergy support helps monks uncover Secrets. Every five points above or below 50 changes research speed by 1%."),
        new Stat("Noble support","Nobles","fNobleRep","Support from nobles, merchants and the city’s elite determines how efficiently taxes are collected.")
    };
}
