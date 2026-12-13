using System;

using UnityEngine;



// Technology definitions follow Core Mechanics 1.3. Benefits are derived from flags,

// so event unlocks and restored saves cannot apply a bonus twice.

public static class TechnologySystem

{

    public sealed class Technology

    {

        public readonly string Key, Name, Effect, History;

        public readonly int Cost;

        public Technology(string key, string name, int cost, string effect, string history)

        { Key="bTech"+key; Name=name; Cost=cost; Effect=effect; History=history; }

    }

    public static readonly Technology[] All = {

        new Technology("GreekFire","Greek Fire",3,"An additional 5% of an assault's attackers are stopped before they reach the defenders.","Pitch catches on the water. The artificers deliver sealed vessels of incendiary mixture, and the crews practise passing them along the battlements."),

        new Technology("CounterCannons","Counter-battery artillery",3,"Unlock counter-battery fire: requires 5 cannons. Spend 10–20 ammunition to destroy 1–5 Ottoman cannons.","Gunners mark the enemy batteries on their charts. Powder is measured, ranges called and the first counter-battery crews take their stations."),

        new Technology("RomanConcrete","Advanced Masonry",3,"Assign up to 20 engineers to a land-wall repair instead of 10. Sea-wall repairs retain their separate 25% material saving.","Lime kilns burn through the night. Foremen divide the breach into work faces, allowing twice as many engineers to direct the masons at once."),

        new Technology("RomanTraining","Roman Tactics",3,"Infantry trained lethality +25%.","Veterans take charge of the drill yards. By evening, recruits hold formation through the press of shields and the noise of shouted orders."),

        new Technology("ArtilleryShips","Artillery Ships",2,"Doubles ship-based damage in defensive fleet reports.","Shipwrights reinforce the gun platforms. Captains bring their vessels into position to cover the harbour approaches."),

        new Technology("Grenades","Incendiary grenades",2,"Infantry lethality +0.25.","Clay vessels arrive from the workshops, packed and sealed. Selected troops learn to light their fuses and cast them into a crowded approach."),

        new Technology("Handcannons","Handcannons",2,"Ranged lethality +0.5.","Smiths deliver the first handcannons. Crews practise loading under cover and firing in succession."),

        new Technology("Grapeshot","Anti-personnel cannon shot",2,"Cannon lethality increases by 250% (3.5 times the base).", "Gunners replace the heavy ball with smaller shot. At close range, each discharge will sweep the ground before the breach."),

        new Technology("RomanTaxation","Imperial Tax Rolls",3,"Daily siege income of 3 gold per 1,000 residents, adjusted by noble support. Fractions carry forward.", "The treasury opens a new register. Collectors receive their districts, exemptions are reviewed and overdue revenues are called into the defence of the City."),

        new Technology("RomanArchitecture","Defensive engineering",2,"All defensive lines gain +5 wall defence bonus.","Engineers walk the defensive lines with chalk and measuring cords. Reinforced approaches and new firing positions give the garrison better ground to hold."),

        new Technology("UpgradedCrossbows","Upgraded Crossbows",2,"Archer trained lethality +25%.","Bowyers fit stronger prods and new winding mechanisms. The crossbowmen test their weapons before returning to the walls."),

        new Technology("PlateArmour","Cataphract Armour",2,"Cavalry trained lethality +25%.","Armourers fit the new harness piece by piece. Cavalry reserves enter the fighting at the breaches with stronger protection."),
        new Technology("VarangianDrills","Varangian Drills",2,"Varangian lethality +20% when deployed.","The guard rehearses its advance through a narrow breach. Axe-men take turns at the front, and the ranks close before an enemy can force them apart."),
        new Technology("DismountedChampions","Dismounted Champions",2,"Cavalry uses its full lethality when defending the walls.","The cavalry leaves its horses below the ramparts. Veterans practise fighting in heavy armour among rubble and broken stairways, bringing their strength to the breach.")

    };

    public static bool Has(string name) => VariableSingleton.GetBoolVariable("bTech"+name);

    public static bool Unlock(int index, out string report)

    {

        report="";

        if(index<0 || index>=All.Length) return false;

        var item=All[index];

        if(VariableSingleton.GetBoolVariable(item.Key)) {report="Already active; no secrets spent.";return false;}

        if(VariableSingleton.GetIntVariable("iSecrets")<item.Cost) {report="Not enough secrets.";return false;}

        VariableSingleton.ChangeInt("iSecrets",-item.Cost);

        VariableSingleton.ChangeBool(item.Key,true);

        report=item.Name+" researched.\n\n"+item.History+"\n\n"+item.Effect+"\n\nSecrets spent: "+item.Cost+". Remaining: "+VariableSingleton.GetIntVariable("iSecrets")+".";

        return true;

    }

    public static float Quality(string unit)

    {

        float value=VariableSingleton.GetFloatVariable("f"+unit+"Quality");

        string tech=unit=="Infantry"?"RomanTraining":unit=="Archers"?"UpgradedCrossbows":"PlateArmour";

        return value*(Has(tech)?1.25f:1f);
    }


    public static int WallRepairEngineerCap => Has("RomanConcrete") ? 20 : 10;
    // The sea-wall action retains its existing price/output in this land-wall revision.
    public static float SeaRepairMultiplier => Has("RomanConcrete") ? .75f : 1f;

    public static int FleetDefence => VariableSingleton.GetIntVariable("iFleet")==3 ? VariableSingleton.GetIntVariable("iShips")*(Has("ArtilleryShips")?2:1):0;


    public static int AssaultCost(int guns) =>
        guns<=0?0:guns<=3?3:guns<=6?5:guns<=10?7:guns<=15?9:12;

    public static float AssaultSupply(int guns,out int spent)
    {
        int cost=AssaultCost(guns);
        spent=Math.Min(cost,CouncilActions.Int("iAmmunition"));
        return cost==0?0:spent/(float)cost;
    }

    public static bool OrbanCommands => CouncilActions.Int("iCommander")==5 && CourtRoster.InService(5);
    public static int ArtilleryCost(bool grand)
    {
        bool discount=OrbanCommands;
        if(grand)return discount?7:10;
        // Stable across menu visits and reloads. Never advance the campaign RNG for a preview.
        int seed=VariableSingleton.Turn;
        foreach(char c in SaveGames.CampaignId??"")seed=unchecked(seed*31+c);
        int normal=new System.Random(seed).Next(10,21);
        return discount?(normal*7+5)/10:normal;
    }

    public static string ArtilleryUnavailable(bool grand)
    {
        if(grand && CouncilActions.Int("iGrandCannon")!=2)return "Grand Cannon required";
        if(!grand && !Has("CounterCannons"))return "Research counter-battery artillery";
        if(!VariableSingleton.HasSiegeStarted())return "Available during siege";
        if(!grand && CouncilActions.Int("iCannons")<5)return "Requires 5 cannons";
        if(!grand && CouncilActions.Int("iTurkCannons")==0)return "No enemy cannons";
        if(CouncilActions.Int("iAmmunition")<ArtilleryCost(grand))return "Insufficient ammunition";
        return null;
    }

    public static bool CounterBattery(out string report)
    {
        report=ArtilleryUnavailable(false);
        if(report!=null)return false;
        int cost=ArtilleryCost(false);
        int losses=Math.Min(CouncilActions.Int("iTurkCannons"),UnityEngine.Random.Range(1,6));
        VariableSingleton.ChangeInt("iAmmunition",-cost);
        VariableSingleton.ChangeInt("iTurkCannons",-losses);
        report=$"Ottoman cannons destroyed: {losses}. Remaining: {CouncilActions.Int("iTurkCannons")}.\nAmmunition spent: {cost}.";
        return true;
    }

    public enum GrandTarget { Fleet, Tower, Ramp, Janissaries, Followers }
    public static bool TargetPresent(GrandTarget target)
    {
        switch(target){
            case GrandTarget.Fleet:return NavalState.EnemyShips>0;
            case GrandTarget.Tower:return VariableSingleton.GetBoolVariable("bSiegeTower");
            case GrandTarget.Ramp:return VariableSingleton.GetFloatVariable("fSiegeRamp")>0;
            case GrandTarget.Janissaries:return CouncilActions.Int("iJanissaries")>0;
            case GrandTarget.Followers:return true;
            default:return false;
        }
    }

    public const int GrandHitChance=85, GrandExplosionChance=1;
    public static bool FireGrandCannon(GrandTarget target,out string report) =>
        FireGrandCannon(target,out report,()=>UnityEngine.Random.Range(0,100));

    // Draw only after validating the order. Tests supply a deterministic percentile.
    public static bool FireGrandCannon(GrandTarget target,out string report,Func<int> percentile)
    {
        report=ArtilleryUnavailable(true);
        if(report!=null)return false;
        if(!TargetPresent(target)){report="That target is no longer available.";return false;}
        int cost=ArtilleryCost(true);
        int roll=percentile();
        VariableSingleton.ChangeInt("iAmmunition",-cost);
        if(roll<GrandExplosionChance){
            VariableSingleton.SetInt("iGrandCannon",0);
            report="The Grand Cannon has exploded. Only twisted bronze remains.";
            if(CourtRoster.InService(5)){
                VariableSingleton.ChangeBool(CourtRoster.Keys[5],false);
                VariableSingleton.SetInt("iCourtState5",3);
                report+="\nOrban has been killed.";
                if(CouncilActions.Int("iCommander")==5){
                    VariableSingleton.SetInt("iCommander",-1);
                    report+=" The Emperor resumes command.";
                }
            }
        }
        else if(roll>=GrandExplosionChance+GrandHitChance){
            report="The shot misses. As the smoke lifts, the men on the parapet see that nothing has changed.";
        }
        else switch(target){
            case GrandTarget.Fleet:
                VariableSingleton.ChangeInt("iTurkShips",-1);
                NavalState.Sync();
                report="For a moment the mast still stands above the water. Then the pennant vanishes.\nOne Ottoman warship sunk.";
                break;
            case GrandTarget.Tower:
                VariableSingleton.ChangeBool("bSiegeTower",false);
                report="The upper gallery pitches forward. A cheer runs along the battlements.\nOne siege tower destroyed.";
                break;
            case GrandTarget.Ramp:
                float before=VariableSingleton.GetFloatVariable("fSiegeRamp");
                VariableSingleton.ChangePercentFloat("fSiegeRamp",-before*.25f);
                float after=VariableSingleton.GetFloatVariable("fSiegeRamp");
                report=$"A section of the ramp slumps into the ditch. The embankment still stands.\nRamp progress: {before*100:0.#}% → {after*100:0.#}%.";
                break;
            case GrandTarget.Janissaries:
                int losses=Math.Min(CouncilActions.Int("iJanissaries"),UnityEngine.Random.Range(100,201));
                VariableSingleton.ChangeInt("iJanissaries",-losses);
                report=$"The drums fall silent. When the ranks close again, the gaps are plain from the walls.\nJanissaries lost: {losses:N0}.";
                break;
            default:
                int morale=CouncilActions.Int("iMorale");
                float fury=VariableSingleton.GetFloatVariable("fSultanRage");
                VariableSingleton.ChangeInt("iMorale",-5);
                VariableSingleton.ChangePercentFloat("fSultanRage",.03f);
                VariableSingleton.ChangeInt("iEnemyDelay",1);
                report="The carts jam the camp roads. By dusk the Sultan has summoned his captains to answer for the disorder."+
                    $"\nOttoman morale −{morale-CouncilActions.Int("iMorale")} · Sultan’s fury +{Mathf.RoundToInt((VariableSingleton.GetFloatVariable("fSultanRage")-fury)*100)} · Operations delayed one day.";
                break;
        }
        report+=$"\nAmmunition spent: {cost}.";
        return true;
    }
}
