using System.Collections.Generic;
using System.Text;

public static class AssaultDispatch
{
    static readonly string[] Troops = {"Azab infantry", "Gönüllü irregulars", "Janissaries", "Sipahi cavalry"};
    static readonly string[] ClashLines = {
        "The wall watch meets the attack in earnest.",
        "The parapet fills with shouted orders.",
        "Dust drifts over the fighting below.",
        "The defenders call down the line for help.",
        "The watch bell carries over the din.",
        "Men on both sides strain to hear their officers.",
        "The next ranks come up through the dust.",
        "Shields jolt under the weight of the press.",
        "Orders pass from one end of the line to the other.",
        "There is scarcely time to draw breath between attacks.",
        "The fighting comes in brief, fierce bursts.",
        "The first cries of warning give way to the din of the clash.",
        "The captains call their men back into order.",
        "The pause is short. The fighting starts up again.",
        "The men along the line can hear little beyond the clash.",
        "The noise swells wherever the fighting is thickest.",
        "The watch calls out above the clamour.",
        "Dust makes it hard to see how the rest of the line fares.",
        "Another rush puts the defenders to the test.",
        "The men fight within earshot of the bells.",
        "The officers can barely make themselves heard.",
        "The fighting draws every eye to the walls.",
        "The press of men breaks apart and closes again.",
        "For a moment, the loudest sound is the men calling to one another.",
        "The defenders brace as the next attack comes on.",
        "Word of the fighting passes along the parapet.",
        "Shouts rise from both sides of the defences.",
        "The watch keeps its eyes on the thick of the fighting.",
        "There is a lull, then the weight of the attack is felt again.",
        "The noise of the clash carries into the streets."
    };

    static string Enemy(int count) => "<color=#9AD6AE>" + count.ToString("N0") + "</color>";
    static string Friendly(int count) => "<color=#F2A399>" + count.ToString("N0") + "</color>";
    static string Number(int count) => count.ToString("N0");
    static string TroopName(int type) => type >= 0 && type < Troops.Length ? Troops[type] : "Ottoman troops";

    public static string Opening(PhasedAssault battle, bool moat)
    {
        string position = moat ? "the moat" : "the walls";
        if(battle.Expanded && DailyLifeEvents.I("iSpies")<1)return "The watch sounds the alarm. Ottoman troops are advancing towards "+position+".";
        if(battle.Engineering)return $"The watch sounds the alarm. {battle.Attackers:N0} men are advancing towards {position}.\n{battle.FormationReport}";
        if (battle.Mixed)
            return "The watchmen ring the alarm. " + Number(battle.RoleStrength(0)) + " Gönüllü irregulars lead the advance towards " +
                position + ", with " + Number(battle.RoleStrength(1)) + " Azab infantry behind them and " +
                Number(battle.RoleStrength(2)) + " Janissaries held in reserve.";

        string movement;
        switch (battle.Type)
        {
            case 1: movement = "rush towards " + position + ", hoping to overwhelm the defences before the watch can rally."; break;
            case 2: movement = "advance in ordered ranks towards " + position + ", keeping their formation under the eyes of the watch."; break;
            case 3: movement = "ride towards " + position + ", looking for a weak point in the defences."; break;
            default: movement = "form up and advance towards " + position + " as the watch calls the garrison to its posts."; break;
        }
        return "The alarm rings from the towers. " + Number(battle.Attackers) + " " + TroopName(battle.Type) + " " + movement;
    }

    public static string CommandSummary(PhasedAssault b){
        string leader=b.Command==PhasedAssault.Authority.Emperor?"The Emperor":b.Commander;
        if(b.Command==PhasedAssault.Authority.Undecided&&b.Landing!=null)return b.Result+"\n"+b.Landing.Last;
        string decisive=b.InitialGuards-b.Guards>(b.Landing?.GuardLost??0)?"The Guard held the breach.":!b.Held?
            (b.InitialGuards>=b.GuardsNeeded?"The personal Guard remained in reserve. The defenders withdrew.":"Too few Varangians remained to hold the breach.") :
            b.EngineDisrupted?b.TargetReport:"The garrison checked the advance.";
        return leader+" · "+b.PrincipalOrder+"\n"+decisive+
            (b.PersonalUsed?"\n"+b.PersonalLabel:"")+"\nOttoman losses "+(b.Dead+(b.Landing?.Lost??0)).ToString("N0")+" · Defender losses "+(b.OurDead+(b.Landing?.Extra??0)).ToString("N0")+
            "\nAmmunition "+(b.Ammo+(b.Landing?.Ammo??0))+" · Guards lost "+(b.InitialGuards-b.Guards)+" · Vitality lost "+(b.InitialHealth-b.Health)+
            (!b.Held && b.Health>0?"\n"+b.NextLine:"");
    }

    public static string Summary(PhasedAssault battle)
    {
        int injury = battle.InitialHealth - battle.Health;
        return "Ottoman losses   " + Enemy(battle.Dead+(battle.Landing?.Lost??0)) + "\nDefender losses   " + Friendly(battle.OurDead+(battle.Landing?.Extra??0)) +
            (injury > 0 ? "\nEmperor’s vitality   −" + Friendly(injury) : "");
    }

    public static string Retreat(PhasedAssault battle){
        string[] scene={"The standards draw away. Under the walls, men turn back for the ladders. Our archers see them.","A whistle carries across the ditch. Ottoman work parties break from the retreating ranks and run back beneath the parapet.","The first ranks have gone. A few crews still struggle with the timber while arrows fall around them."};
        string account=scene[(int)((uint)battle.Seed%3)];
        return account+(CouncilActions.Int("iSpies")>=EspionageSystem.EngineeringAgents?$"\n{battle.RecoveryDead:N0} more attackers lost. Recovered: {battle.LaddersRecovered} ladders, {battle.ScreensRecovered} shields."+(battle.TowerIssued?(battle.TowerRecovered?" The tower was recovered.":" The tower was lost."):""):" The crews take further losses under our fire.");
    }
    public static string PlainReport(PhasedAssault battle) => System.Text.RegularExpressions.Regex.Replace(Report(battle), "<[^>]+>", "");

    public static string Report(PhasedAssault battle)
    {
        var lines = new StringBuilder(battle.Result).Append("\n\n");
        if(battle.Command!=PhasedAssault.Authority.Undecided){
            lines.AppendLine(CommandSummary(battle));
            if(battle.TargetReport.Length>0)lines.AppendLine(battle.TargetReport);
            if(battle.PersonalUsed)lines.AppendLine(battle.PersonalResult);
            lines.AppendLine();
        }
        lines.Append("<b>Defender losses</b>   ").Append(Friendly(battle.OurDead+(battle.Landing?.Extra??0))).Append('\n');
        lines.Append(Breakdown(new[]{
            ("infantry",battle.InitialInfantry-battle.Infantry+(battle.Landing?.FootLost??0)), ("archers",battle.InitialArchers-battle.Archers+(battle.Landing?.BowsLost??0)),
            ("cavalry",battle.InitialCavalry-battle.Cavalry+(battle.InitialCavalry==0?(battle.Landing?.MountedLost??0):0)), ("Varangians",battle.InitialGuards-battle.Guards)
        },false)).Append("\n\n");
        lines.Append("<b>Ottoman losses</b>   ").Append(Enemy(battle.Dead+(battle.Landing?.Lost??0))).Append('\n');
        if(battle.Expanded)lines.AppendLine(battle.LossReport).AppendLine("Defenders lost to Ottoman missile fire: "+battle.MissileDefenderLoss);
        else lines.Append(Breakdown(battle.Mixed ? new[]{
            (Troops[1],battle.RoleLoss(0)), (Troops[0],battle.RoleLoss(1)), (Troops[2],battle.RoleLoss(2))
        } : new[]{(TroopName(battle.Type),battle.Dead)},true)).Append("\n\n");

        if(battle.Engineering){
            lines.AppendLine(battle.FormationReport);
            lines.AppendLine($"Ladders committed {battle.LaddersUsed} · Shields {battle.ScreensIssued} · Archer protection {battle.ScreensIssued}%");
            lines.AppendLine($"Reached the walls {battle.ContactBudget:N0} · Withdrew {battle.EnemyLeft:N0}");
            lines.AppendLine($"Troop pressure {battle.InitialPressure:0.#} at muster, {battle.ArrivalPressure:0.#} at contact, {battle.FinalPressure:0.#} at the breach.");
            lines.AppendLine(battle.DefenceDetails);
            lines.AppendLine($"Defensive margin before troop pressure {-battle.Breach:0} · Tactical relief {battle.PressureRelief:0} · Guards required {battle.GuardDemand}.");
            lines.AppendLine($"Equipment lost: {(battle.Held?battle.LaddersUsed-battle.LaddersRecovered:battle.BrokenLadders)} ladders, {battle.ScreensIssued-battle.ScreensRecovered} shields."+(battle.TowerIssued?(battle.Tower?" The tower survives.":" The tower is lost."):""));
            if(battle.RecoveryAttempt)lines.AppendLine(Retreat(battle));
        }
        var approach = new List<string>();
        if(battle.MoatEffectiveness>0)approach.Add($"The ditch increased archer and land gun lethality by {battle.MoatEffectiveness*30:0.#}%.");
        if (battle.BombardmentLoss>0) approach.Add("Ottoman guns take "+Friendly(battle.BombardmentLoss)+" of our archers out of action on the parapet.");
        if (battle.Shots>0) approach.Add("Our archers loose "+(battle.Shots==1?"one volley":battle.Shots+" volleys")+
            " and bring down "+Enemy(battle.ArcherApplied)+" attackers.");
        if (battle.CannonLoss>0 || battle.ScreensBroken)
            approach.Add("Our guns bring down "+Enemy(battle.CannonLoss)+" attackers"+(battle.ScreensBroken?" and break the Ottoman arrow screens.":"."));
        if (battle.ApproachLoss>0) approach.Add("A further "+Enemy(battle.ApproachLoss)+" fall on the approach.");
        if (approach.Count>0) lines.Append("<b>The approach</b>\n").Append(string.Join("\n",approach)).Append("\n\n");

        if (battle.SortieSent>0 || battle.Clashes.Count>0 || battle.BreachEnemyLoss>0)
            lines.Append("<b>At the walls</b>\n");
        if (battle.SortieSent>0)
            lines.Append("Our sortie ").Append(battle.SortieSucceeded?"destroys the siege engine":"withdraws with the siege engine intact")
                .Append(". Infantry lost ").Append(Friendly(battle.SortieLoss)).Append(".\n");
        int first = (int)((uint)battle.Seed % (uint)ClashLines.Length);
        for (int i=0;i<battle.Clashes.Count;i++)
        {
            var clash = battle.Clashes[i];
            lines.Append(ClashLines[(first+i*7)%ClashLines.Length]).Append(" Imperial losses ").Append(Friendly(clash.defenders))
                .Append(" · Ottoman losses ").Append(Enemy(clash.enemy)).Append(".\n");
        }
        if (battle.BreachEnemyLoss>0)
            lines.Append("The Varangian Guard holds the breach and brings down ").Append(Enemy(battle.BreachEnemyLoss)).Append(" attackers.\n");
        int injury=battle.InitialHealth-battle.Health;
        if(injury>0)lines.Append("\nEmperor’s vitality −").Append(Friendly(injury)).Append('.');
        if(battle.Landing!=null)lines.AppendLine("\n"+battle.Landing.Log);
        return lines.ToString().TrimEnd();
    }

    static string Breakdown((string name,int count)[] groups,bool enemy)
    {
        var parts = new List<string>();
        foreach(var group in groups)
            if(group.count>0)parts.Add(group.name+" "+(enemy?Enemy(group.count):Friendly(group.count)));
        return parts.Count==0?"No losses reported.":string.Join("  ·  ",parts);
    }
}
