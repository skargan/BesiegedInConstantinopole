// Injected only into the private AF_BALANCE probe by grand_audit.py.
using System;
using System.Linq;
namespace AgainstFateQA {
public partial class TwentyCampaignProbe {
    // repair %, relief frequency, grain days, recruit, taxes, technology, final order, raid, vitality %
    int[] genes;
    int G(int n) {
        if(genes==null)genes=strategy.Substring(1).Split('_').Select(int.Parse).ToArray();
        return genes[n];
    }
    bool Custom => strategy.Length>1 && strategy[0]=='g' && char.IsDigit(strategy[1]);
    int StandChoice() {
        if(FinalStand.Mode==3)return 0;
        if(FinalStand.Mode==2)return Enumerable.Range(1,FinalStand.Options-1).First(i=>FinalStand.Order(i)!=null);
        if(FinalStand.Mode==1)return FinalStand.Order(0)!=null?0:FinalStand.Order(3)!=null?3:6;
        int wanted=Custom?G(6):0;
        if(wanted==2)wanted=FinalStand.Stage==3?1:0;
        if(wanted==3)wanted=policy.Next(3);
        return FinalStand.Order(wanted)!=null?wanted:0;
    }
    void Commission(string key,int target,int reserve) {
        var item=VariableSingleton.Instance.RecruitmentPricelist.FirstOrDefault(x=>x.GetVariableName()==key);
        if(item==null)return;
        int price=TrainingPool.UnitPrice(key,item.GetCost());
        if(price<=0)return;
        int n=Math.Min(target,Math.Min(TrainingPool.MaximumOrder(key,price),(I("iMoney")-reserve)/price));
        if(n>0 && TrainingPool.Place(key,n,price)){
            ManagerUI.CommitImperialOrder();
            SaveGames.Checkpoint();
            LogOrder("commission",key+" "+n+" "+price);
        }
    }
    void Grand(ManagerUI m) {
        bool siege=VariableSingleton.HasSiegeStarted();
        int need=Math.Max(1,SupplyEconomy.DailyNeed), day=VariableSingleton.CompletedSiegeDays;
        int food=G(2), hire=G(3), tech=G(5), raid=G(7);
        float hp=VariableSingleton.GetFloatVariable("fHealth");
        if(hp>.25f) {
            if(food>0 && !siege) Stock("iProvisions",Math.Min(need*150,I("iProvisions")+Math.Max(0,SiegeTreasury.Grain-3750)),25000);
            if(food>0 && siege && I("iProvisions")<need*food)Stock("iProvisions",need*(food+10),2000);
            if(G(0)>0 && I("iMaterials")<80)Stock("iMaterials",120,4000);
        }
        int days=I("iProvisions")/need;
        if(siege)Govern(days);
        string r;
        if(siege && hp>.4f && hire>0 && day%3==0) {
            if(hire==1)Commission("iArchers",200,10000);
            if(hire==2)Commission("iInfantry",300,5000);
            if(hire==3)Commission("iShips",2,6000);
            if(hire==4)Commission("iCavalry",75,5000);
            if(hire==5 && I("iCannons")<6)Commission("iCannons",2,5000);
            if(hire==6)Commission(day%2==0?"iArchers":"iInfantry",5000,1000);
        }
        if(VariableSingleton.GetFloatVariable("fHealth")>G(8)/100f) {
            if(siege && G(4)==5 && VariableSingleton.GetFloatVariable(SupportKeys[Weakest()])<.25f &&
                CouncilActions.SupportFaction(Array.IndexOf(CouncilActions.FactionKeys,SupportKeys[Weakest()]),out r)){
                Major(m,"audience",r);return;
            }
            if(siege && raid==4 && TechnologySystem.CounterBattery(out r)){Major(m,"battery",r);return;}
            if(siege && raid>0 && raid<4 && I("iCavalry")>=50 && (raid!=3 || day%5==0)){
                int mission=raid==3?policy.Next(5):raid==2?4:2;
                if(SallyOut.Resolve(Math.Min(I("iCavalry"),raid==2?50:200),mission,false,out r)){
                    Major(m,"sally"+mission,r);return;
                }
            }
            var wall=VariableSingleton.Instance.EnduringWall;
            if(siege && wall.GetHealth()<G(0)/100f){
                string key="f"+wall.GetCodeName();
                var plan=WallRepairRules.Preview(key,TechnologySystem.WallRepairEngineerCap);
                if(plan.CanRepair && WallRepairRules.TryRepair(key,plan.Engineers,out r)){
                    LogOrder("action","repair / "+key+" / "+plan.Engineers);
                    ActionResults.Instance.Message=r;m.CompleteAction();return;
                }
            }
            if(siege && hire!=2 && I("iFleet")!=3 && PreparationCampaign.ChangeFleet(3,out r)){Major(m,"fleet",r);return;}
            if(tech>0 && I("iSecrets")>=2)foreach(string t in tech==1?Discoveries:new[]{"CounterCannons","GreekFire","RomanTraining","RomanArchitecture","UpgradedCrossbows"}){
                int idx=Array.FindIndex(TechnologySystem.All,x=>x.Key=="bTech"+t);
                if(idx>=0 && TechnologySystem.Unlock(idx,out r)){Major(m,"research",t+" / "+r);return;}
            }
            if(siege && G(1)>0 && I("iMoney")>=5000 && (days<25 || day%G(1)==0) && Relief(days,out r)){
                Major(m,"relief",r);return;
            }
        }
        LogOrder("order","rest");m.ContinueToRest();
    }
}
}
