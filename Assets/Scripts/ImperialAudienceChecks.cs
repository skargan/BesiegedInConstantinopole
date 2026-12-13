#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class ImperialAudienceChecks
{
    struct Pick { public int a,b,score,cost; }
    static List<Pick> Choices(ImperialAudiences.Session s) {
        var picks=new List<Pick>();
        foreach(int a in s.order)for(int b=-1;b<5;b++)if(ImperialAudiences.Valid(s,a,b))
            picks.Add(new Pick{a=a,b=b,score=ImperialAudiences.Score(s,a,b),cost=ImperialAudiences.Cost(s,b)});
        return picks;
    }
    static void SetSupport(int g,float target)=>VariableSingleton.ChangePercentFloat(CouncilActions.FactionKeys[g],(target-ImperialAudiences.Support(g))/100f);
    public static void Run(Action<bool,string> check,string folder) {
        var state=VariableSingleton.Instance;var original=state.CaptureState();
        try {
            var configs=ImperialAudiences.Rules;
            var sizes=new[]{6,7,3,8,6};
            for(int g=0;g<5;g++){
                var s=ImperialAudiences.Open(g);
                check(s.pool.Length==sizes[g] && s.pool.All(f=>f.lines.Distinct().Count()==(g==2?10:3)),"authored families and clues "+g);
                if(g==2){
                    var seen=new HashSet<string>();
                    for(int serial=0;serial<10;serial++){
                        VariableSingleton.SetInt("iAudience2Count",serial);
                        var audience=ImperialAudiences.Open(2);
                        check(audience.names.Distinct().Count()==3,"distinct names");
                        check(audience.requests.All(seen.Add),"fresh dialogue for each role");
                        check(Choices(audience).Select(p=>p.score).OrderBy(x=>x).SequenceEqual(new[]{0,1,1,3,3,5}),"all six patronage scores");
                    }
                    VariableSingleton.SetInt("iAudience2Count",s.serial);
                }else for(int i=0;i<s.pool.Length;i++){
                    s.family=i;var picks=Choices(s);
                    check(picks.Max(p=>p.score)==5 && picks.Min(p=>p.score)<5,"reachable maximum and inferior choice "+g+"/"+i);
                    if(g==4){int preferred=s.pool[i].weights[0];
                        int minimum=picks.Where(p=>p.a==preferred&&p.score==5).Min(p=>p.b);
                        check(picks.Where(p=>p.a==preferred&&p.b>=minimum).All(p=>p.score==5),"overpayment adds nothing");
                        check(minimum==Math.Max(1,s.pool[i].weights[1]/100-1),"correct reassurance earns concession");}
                }
            }
            foreach(int g in Enumerable.Range(0,5))SetSupport(g,50);
            VariableSingleton.SetInt("iMoney",5000);
            var initial=state.CaptureState();
            for(int g=0;g<5;g++){
                var snap=JsonUtility.ToJson(state.CaptureState());
                var s=ImperialAudiences.Open(g);var other=ImperialAudiences.Open(g);
                check(s.seed==other.seed&&s.briefing==other.briefing&&s.order.SequenceEqual(other.order),"reopen is identical");
                check(snap==JsonUtility.ToJson(state.CaptureState()),"inspection or cancellation changes no campaign or RNG state");
                check(!ImperialAudiences.Confirm(s,-1,-1,out _),"incomplete selection rejected");
                var best=Choices(s).OrderByDescending(p=>p.score).ThenBy(p=>p.cost).First();
                if(g==2||g==4){VariableSingleton.SetInt("iMoney",0);check(!ImperialAudiences.Confirm(s,best.a,best.b,out _),"unaffordable audience rejected");VariableSingleton.SetInt("iMoney",5000);s=ImperialAudiences.Open(g);best=Choices(s).OrderByDescending(p=>p.score).ThenBy(p=>p.cost).First();}
                int gold=DailyLifeEvents.I("iMoney");check(ImperialAudiences.Confirm(s,best.a,best.b,out var report),"completed "+g+" "+report);
                check(Mathf.Abs(ImperialAudiences.Support(g)-55)<.001f&&DailyLifeEvents.I("iMoney")==gold-best.cost,"exact delta and charge");
                check(!ImperialAudiences.Confirm(s,best.a,best.b,out _)&&DailyLifeEvents.I("iMoney")==gold-best.cost,"double submission blocked");
                check(ImperialAudiences.Wait(g)==10 && (g==4||ImperialAudiences.Wait(g+1)==0),"independent cooldown");
                var saved=state.CaptureState();var next=ImperialAudiences.Open(g);
                state.RestoreValidated(saved);check(ImperialAudiences.Wait(g)==10&&ImperialAudiences.Open(g).briefing==next.briefing,"restored audience history");
            }
            state.RestoreValidated(initial);check(ImperialAudiences.Wait(0)==0,"older save clears later history");
            var siege=state.CaptureState();siege.turn=PreparationCampaign.SiegeTurn;state.RestoreValidated(siege);
            SetSupport(0,89);var army=ImperialAudiences.Open(0);var win=Choices(army).OrderByDescending(p=>p.score).First();
            check(ImperialAudiences.Confirm(army,win.a,win.b,out _)&&Mathf.Abs(ImperialAudiences.Support(0)-92)<.001f,"89 percent capped at three");
            var day=state.CaptureState();day.turn+=9;state.RestoreValidated(day);check(ImperialAudiences.Wait(0)==1,"ninth day still locked");
            day.turn++;state.RestoreValidated(day);check(ImperialAudiences.Wait(0)==0,"tenth day unlocked");
            SetSupport(0,99.5f);army=ImperialAudiences.Open(0);win=Choices(army).OrderByDescending(p=>p.score).First();
            check(ImperialAudiences.Confirm(army,win.a,win.b,out _)&&Mathf.Abs(ImperialAudiences.Support(0)-100)<.001f,"fractional cap respected");
            check(ImperialAudiences.Ceiling(79)==5&&ImperialAudiences.Ceiling(80)==3&&ImperialAudiences.Ceiling(90)==1,"diminishing thresholds");
            SharedProvisions.Set(SharedProvisions.City,0);
            for(int i=0;i<3;i++){VariableSingleton.SetInt("iAudience1Count",i);VariableSingleton.SetInt("iAudience1Last",1);
                check(ImperialAudiences.Open(1).family==0,"persistent food crisis overrides recency");}
            Balance(initial,folder);
        }finally{state.RestoreValidated(original);}
    }
    // Isolate the audience contribution over 100 siege days. Other campaign events are held fixed.
    static void Balance(VariableSingleton.CampaignSave initial,string folder){
        var lines=new List<string>{"policy,day_span,net_support_points,spend_gold,capped_audiences,zero_gain,audiences"};
        foreach(var policy in new[]{"random","satisfactory","optimal","ignore"}){
            var state=VariableSingleton.Instance;state.RestoreValidated(initial);
            VariableSingleton.SetInt("iMoney",20000);
            var rng=new System.Random(481453);
            int capped=0,zero=0,count=0;
            for(int d=0;d<100;d+=ImperialAudiences.Rules.cooldown){
                var date=state.CaptureState();date.turn=PreparationCampaign.SiegeTurn+d;state.RestoreValidated(date);
                if(policy=="ignore")continue;
                for(int g=0;g<5;g++){var s=ImperialAudiences.Open(g);if(ImperialAudiences.Unavailable(g)!=null)continue;
                    var picks=Choices(s);var pick=policy=="random"?picks[rng.Next(picks.Count)]:policy=="optimal"?picks.OrderByDescending(p=>p.score).ThenBy(p=>p.cost).First():picks.OrderBy(p=>Math.Abs(3-p.score)).ThenBy(p=>p.cost).First();
                    var before=ImperialAudiences.Support(g);
                    if(!ImperialAudiences.Confirm(s,pick.a,pick.b,out string why))throw new Exception(why);
                    var gain=ImperialAudiences.Support(g)-before;if(gain+.001f<pick.score)capped++;if(gain<.001f)zero++;count++;
                }
            }
            lines.Add(string.Join(",",policy,100,Mathf.RoundToInt(Enumerable.Range(0,5).Sum(ImperialAudiences.Support)-250),20000-DailyLifeEvents.I("iMoney"),capped,zero,count));
        }
        File.WriteAllLines(Path.Combine(folder,"audience-balance.csv"),lines);
    }
}
#endif
