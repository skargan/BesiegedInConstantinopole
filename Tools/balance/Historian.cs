#if AF_BALANCE
using System;
using System.Linq;
using UnityEngine.UI;
using Yarn.Unity;

namespace AgainstFateQA {
public partial class TwentyCampaignProbe {
    readonly string strategy=Arg("-strategy","control");
    bool Historian => Survey && Args.Contains("-historian");
    static readonly string[] Projects = {
        "story2","story6","story8","story10","story19","story14","prepIntelligence",
        "prepGrain","story12","story11","story15","story9","prepAdventurers"
    };
    static readonly string[] Discoveries = {
        "RomanArchitecture","UpgradedCrossbows","GreekFire","RomanConcrete","RomanTraining"
    };

    static Button Prepare(Button[] available, Button fallback) {
        foreach (var project in Projects) {
            int index=Array.IndexOf(PreparationCampaign.Nodes,project);
            var button=available.FirstOrDefault(b=>b.transform.parent.name=="Preparation "+index);
            if(button!=null)return button;
        }
        return fallback;
    }

    OptionButton Deliberate(OptionButton[] options, OptionButton fallback) {
        string preference=null;
        switch(node) {
            case "story2": preference="Restore the Theodosian";break;
            case "story6": preference=I("iMoney")>=30000?"Buy all the food in the province":"Buy all the food in the city";break;
            case "story10": preference=I("iMoney")>=45000?"Muster archers":"Postpone the levy";break;
            case "story19": preference="They are fools";break;
            case "story23": preference="For the time being, we observe";break;
        }
        if(preference==null)return fallback;
        return options.FirstOrDefault(o=>o.Option.Line.Text.Text.StartsWith(preference,StringComparison.Ordinal))??fallback;
    }

    void LogOrder(string kind,string detail) =>
        Write(tracePath,run+1,"historian",lastTurn,"",kind,detail);

    void Stock(string resource,int desired,int reserve) {
        int amount=Math.Min(desired-I(resource),MarketPurchaseLimits.Remaining(resource));
        if(amount<=0)return;
        int budget=I("iMoney")-reserve;
        int low=0;
        while(low<amount) {
            int mid=(low+amount+1)/2;
            if(SupplyEconomy.Cost(resource,mid)<=budget)low=mid;
            else amount=mid-1;
        }
        if(low==0 || !SupplyEconomy.Buy(resource,low,out var report))return;
        ManagerUI.CommitImperialOrder();
        VariableSingleton.Instance.Save();
        LogOrder("purchase",report);
    }

    static readonly string[] SupportKeys={"fTroopRep","fPeopleRep","fPriestRep","fNobleRep"};
    static int Weakest() => Enumerable.Range(0,SupportKeys.Length)
        .OrderBy(i=>VariableSingleton.GetFloatVariable(SupportKeys[i])).First();

    bool returningFromAudience;
    bool HandleAudience() {
        // Dismissing an arrival report can open the treasury before the council is actionable.
        if(!returningFromAudience && SiegeTreasury.PendingAudiences==0)return false;
        var desk=UnityEngine.GameObject.Find("A week without taxes");
        if(desk!=null && !returningFromAudience) {
            string faction=SiegeTreasury.Groups[Weakest()];
            var button=desk.GetComponentsInChildren<Button>().Single(b=>
                b.IsInteractable() && b.GetComponentInChildren<TMPro.TMP_Text>()?.text==faction+" \u00b7 +1 support");
            button.onClick.Invoke();
            LogOrder("delegation",faction);
            returningFromAudience=true;
            return true;
        }
        if(!returningFromAudience)return false;
        var back=FindObjectsOfType<Button>().FirstOrDefault(b=>b.transform.parent.name=="Treasury and Granaries"
            && b.IsInteractable() && b.GetComponentInChildren<TMPro.TMP_Text>()?.text=="Return");
        if(back!=null) {
            back.onClick.Invoke();
            returningFromAudience=false;
        }
        return true;
    }

    void Govern(int days) {
        int weakest=Weakest();
        if(SiegeTreasury.PendingAudiences>0 && SiegeTreasury.ReceiveDelegation(weakest)) {
            DecisionJournal.Record("tax-audience-"+VariableSingleton.Turn+"-"+SiegeTreasury.PendingAudiences,
                "A week without taxes", SiegeTreasury.Groups[weakest]+" support +1.");
            LogOrder("delegation",SiegeTreasury.Groups[weakest]);
            SaveGames.Checkpoint();
        }
        float support=VariableSingleton.GetFloatVariable(SupportKeys[weakest]);
        int tax=I("iMoney")>8000 && support<.6f?0:I("iMoney")<2000 && support>.55f?2:1;
        if(tax!=SiegeTreasury.PlannedTax) {
            SiegeTreasury.PlanTax(tax);
            LogOrder("tax",SiegeTreasury.TaxNames[tax]);
            SaveGames.Checkpoint();
        }
        int ration=days<12?2:days>60 && VariableSingleton.GetFloatVariable("fPeopleRep")<.45f?1:0;
        if(ration!=SiegeTreasury.Ration) {
            SiegeTreasury.OrderRation(ration);
            LogOrder("ration",SiegeTreasury.RationNames[ration]);
            SaveGames.Checkpoint();
        }
    }

    bool Relief(int days,out string report) {
        report="";
        int best=-1;
        double score=0;
        for(int i=0;i<CouncilActions.Allies.Length;i++) {
            var ally=CouncilActions.Allies[i];
            if(I("iAidState"+i)==1 && ally.Provisions>0 && I("iAidDays"+i)>days && days<15 &&
                CouncilActions.HurryAid(i,out report))return true;
            if(CountryDiplomacy.AidRequestReason(i)!=null)continue;
            double value=ally.Provisions*(days<45?3:1)+ally.Archers*2+ally.Infantry+ally.Cavalry;
            double expected=value*CouncilActions.ExactAidChance(i)/(10+ally.Days);
            if(expected>score){best=i;score=expected;}
        }
        return best>=0 && CouncilActions.RequestAid(best,out report);
    }

    // Match CouncilUI.Finish, including its journal entry and vitality cost.
    static readonly System.Reflection.MethodInfo FinishOrder=typeof(CouncilUI).GetMethod("Finish",
        System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
    void Major(ManagerUI manager,string kind,string report) {
        LogOrder("action",kind+" / "+report.Split('\n')[0]);
        FinishOrder.Invoke(CouncilUI.For(manager),new object[]{true,report});
    }

    void Reign(ManagerUI manager) {
        bool siege=VariableSingleton.HasSiegeStarted();
        int need=Math.Max(1,SupplyEconomy.DailyNeed);
        float vitality=VariableSingleton.GetFloatVariable("fHealth");
        if(vitality>.2f) {
            if(!siege)Stock("iProvisions",Math.Min(need*150,I("iProvisions")+Math.Max(0,SiegeTreasury.Grain-3750)),25000);
            else if(I("iProvisions")<need*(strategy=="granary"?55:25))Stock("iProvisions",need*(strategy=="granary"?75:35),2000);
            if(I("iMaterials")<80)Stock("iMaterials",120,4000);
        }
        int days=I("iProvisions")/need;
        if(siege)Govern(days);
        if(VariableSingleton.GetFloatVariable("fHealth")>.55f) {
            string report;
            var wall=VariableSingleton.Instance.EnduringWall;
            if(siege && wall.GetHealth()<(strategy=="reserve"?.35f:.8f)) {
                string key="f"+wall.GetCodeName();
                var plan=WallRepairRules.Preview(key,TechnologySystem.WallRepairEngineerCap);
                if(plan.CanRepair && WallRepairRules.TryRepair(key,plan.Engineers,out report)) {
                    LogOrder("action","repair / "+key+" / "+plan.Engineers);
                    ActionResults.Instance.Message=report;
                    manager.CompleteAction();
                    return;
                }
            }
            if(siege && I("iFleet")!=3 && PreparationCampaign.ChangeFleet(3,out report)) {
                Major(manager,"fleet",report);return;
            }
            if(I("iSecrets")>=2)foreach(string tech in Discoveries) {
                int index=Array.FindIndex(TechnologySystem.All,t=>t.Key=="bTech"+tech);
                if(index>=0 && TechnologySystem.Unlock(index,out report)) {
                    Major(manager,"research",tech+" / "+report);return;
                }
            }
            if(siege && I("iMoney")>=5000 && (days<25 || VariableSingleton.CompletedSiegeDays%(strategy=="envoys"?1:4)==0)
                && Relief(days,out report)) {
                Major(manager,"relief",report);return;
            }
        }
        LogOrder("order","rest");
        manager.ContinueToRest();
    }
}
}
#endif
