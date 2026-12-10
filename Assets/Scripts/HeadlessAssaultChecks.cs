#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.IO;
using UnityEngine;

// Each fixture owns its state. Exercise the same resolver used by the campaign.
internal static class HeadlessAssaultChecks
{
    internal static void Run(string root, int firstSeed, int count)
    {
        int failures = 0;
        using (var rows = new StreamWriter(Path.Combine(root, "runs.csv")))
        using (var issues = new StreamWriter(Path.Combine(root, "issues.csv")))
        {
            rows.WriteLine("seed,mixed,attackers,enemy_dead,our_dead,held,issues");
            issues.WriteLine("seed,issue");
            for (int i = 0; i < count; ++i)
            {
                int seed = checked(firstSeed + i);
                try
                {
                    var b = Resolve(seed);
                    if (!b.Finished || b.Outcome == null || b.EnemyLeft < 0 ||
                        b.Dead < 0 || b.Outcome.EnemyDead + b.Outcome.EnemySurvivors != b.Attackers ||
                        b.Infantry < 0 || b.Archers < 0 || b.Guards < 0 || b.Cavalry < 0 ||
                        b.OurDead < 0 || b.Health < 0 ||
                        (b.Mixed && System.Linq.Enumerable.Sum(System.Linq.Enumerable.Range(0,b.FormationCount),b.RoleLoss) != b.Dead) ||
                        !b.TryCommit() || b.TryCommit())
                        throw new InvalidOperationException("assault conservation, resolution or repeated commit");
                    rows.WriteLine($"{seed},{b.Mixed},{b.Attackers},{b.Dead},{b.OurDead},{b.Held},");
                }
                catch (Exception ex)
                {
                    ++failures;
                    issues.WriteLine($"{seed},{ex.GetType().Name}: {ex.Message.Replace(',', ' ')}");
                    rows.WriteLine($"{seed},,,,,,failed");
                }
            }
        }
        File.WriteAllText(Path.Combine(root,"complete.txt"), $"Cases recorded: {count}");
        Application.Quit(failures == 0 ? 0 : 1);
    }

    static PhasedAssault Resolve(int seed)
    {
        var r = new System.Random(seed);
        var b = new PhasedAssault(seed);
        b.Attackers = b.EnemyLeft = r.Next(1,10001);
        b.Infantry = b.InitialInfantry = r.Next(3001);
        b.Archers = b.InitialArchers = r.Next(2001);
        b.Cavalry = b.InitialCavalry = r.Next(301);
        b.Guards = b.InitialGuards = r.Next(151);
        b.Health = b.InitialHealth = r.Next(1,101);
        b.Tower = r.Next(2)==1;
        b.Wall = (float)r.NextDouble();
        b.ArcherBudget = b.Archers / 3f;
        b.GunBudget = r.Next(201);
        b.FootBudget = b.Infantry / 2f;
        b.CavalryBudget = b.Cavalry;
        b.EnemyLethality = .15f;
        b.Breach = r.Next(101);
        b.GuardPower = 2;
        if ((seed & 1) == 0) b.FormColumn(b.Attackers,4000,4000,2000,.3f);
        b.Shelter((float)r.NextDouble());
        if (b.Mixed && r.Next(2)==0) b.HoldShot();
        b.Approach(r.Next(2),0);
        b.Sortie(r.Next(3),(float)r.NextDouble());
        b.AssignReserve(r.Next(101));
        for(int round=0; round<3; round++) b.Clash();
        b.Resolve(b.Guards >= b.GuardsNeeded);
        return b;
    }
}
#endif
