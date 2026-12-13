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
            var sizes=new[]{0,0,3,8,6};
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
            var cases=configs.inspection;
            check(cases.Length==20 && cases.All(c=>c.best!=c.other&&c.Points(c.best)==2&&c.Points(c.other)==1),"twenty ranked reports");
            foreach(var c in cases)for(int j=0;j<7;j++)
                if(c.best!=j&&c.other!=j)check(c.Points(j)==(j==4?-2:j==3||j==6?-1:0),"other judgements "+c.title+" "+j);
            var setup=state.CaptureState();setup.turn=PreparationCampaign.SiegeTurn;state.RestoreValidated(setup);
            VariableSingleton.SetInt("iTurkSpies",1);
            for(int serial=0;serial<300;serial++){
                VariableSingleton.SetInt("iAudience0Count",serial);
                var a=ImperialAudiences.Open(0);
                if(!a.incidents.Contains(12))continue;
                var before=state.CaptureState();
                int[] perfect=a.incidents.Select(id=>cases[id].best).ToArray();
                check(!ImperialAudiences.ConfirmInspection(a,new[]{0,0,-1},out _),"incomplete");
                check(ImperialAudiences.ConfirmInspection(a,perfect,out _)&&Mathf.Abs(ImperialAudiences.Support(0)-56)<.001f&&DailyLifeEvents.I("iTurkSpies")==0,"perfect plus six and spy removed");
                check(!ImperialAudiences.ConfirmInspection(a,perfect,out _)&&ImperialAudiences.InspectionNews()=="","no duplicate or immediate news");
                var later=state.CaptureState();later.turn++;state.RestoreValidated(later);
                check(ImperialAudiences.InspectionNews().Contains("Turkish spy")&&ImperialAudiences.InspectionNews()=="","delayed spy news once");
                state.RestoreValidated(before);
                check(ImperialAudiences.ConfirmInspection(a,a.incidents.Select(id=>cases[id].other).ToArray(),out _)&&Mathf.Abs(ImperialAudiences.Support(0)-53)<.001f&&DailyLifeEvents.I("iTurkSpies")==1,"second best plus three");
                break;
            }
            check(ImperialAudiences.Wait(0)==10,"spy report reached");
            state.RestoreValidated(initial);
            for(int serial=0;serial<100;serial++){
                VariableSingleton.SetInt("iAudience0Count",serial);
                var a=ImperialAudiences.Open(0);
                if(a.incidents.Any(id=>cases[id].best==4))continue;
                check(a.incidents.Distinct().Count()==3&&!a.incidents.Contains(12)&&a.briefing==ImperialAudiences.Open(0).briefing,"stable trio");
                int[] awards={6,6,6};
                VariableSingleton.SetInt("iMoney",149);
                check(!ImperialAudiences.ConfirmInspection(a,awards,out _)&&DailyLifeEvents.I("iMoney")==149,"unaffordable");
                VariableSingleton.SetInt("iMoney",150);
                check(ImperialAudiences.ConfirmInspection(a,awards,out _)&&DailyLifeEvents.I("iMoney")==0,"three awards");
                check(!a.incidents.Intersect(ImperialAudiences.Open(0).incidents).Any(),"fresh next trio");
                state.RestoreValidated(initial);VariableSingleton.SetInt("iAudience0Count",serial);
                check(ImperialAudiences.ConfirmInspection(a,new[]{4,4,4},out _)&&Mathf.Abs(ImperialAudiences.Support(0)-44)<.001f,"minus six");
                break;
            }
            state.RestoreValidated(initial);
            for(int g=1;g<5;g++){
                var snap=JsonUtility.ToJson(state.CaptureState());
                var s=ImperialAudiences.Open(g);var other=ImperialAudiences.Open(g);
                check(s.seed==other.seed&&s.briefing==other.briefing&&s.order.SequenceEqual(other.order),"reopen is identical");
                check(snap==JsonUtility.ToJson(state.CaptureState()),"inspection or cancellation changes no campaign or RNG state");
                check(!ImperialAudiences.Confirm(s,-1,-1,out _),"incomplete selection rejected");
                var best=Choices(s).OrderByDescending(p=>p.score).ThenBy(p=>p.cost).First();
                if(g==2||g==4){VariableSingleton.SetInt("iMoney",0);check(!ImperialAudiences.Confirm(s,best.a,best.b,out _),"unaffordable audience rejected");VariableSingleton.SetInt("iMoney",5000);s=ImperialAudiences.Open(g);best=Choices(s).OrderByDescending(p=>p.score).ThenBy(p=>p.cost).First();}
                int gold=DailyLifeEvents.I("iMoney");check(ImperialAudiences.Confirm(s,best.a,best.b,out var report),"completed "+g+" "+report);
                check(Mathf.Abs(ImperialAudiences.Support(g)-(g==1?56:55))<.001f&&DailyLifeEvents.I("iMoney")==gold-best.cost,"exact delta and charge");
                check(!ImperialAudiences.Confirm(s,best.a,best.b,out _)&&DailyLifeEvents.I("iMoney")==gold-best.cost,"double submission blocked");
                check(ImperialAudiences.Wait(g)==10 && (g==4||ImperialAudiences.Wait(g+1)==0),"independent cooldown");
                var saved=state.CaptureState();var next=ImperialAudiences.Open(g);
                state.RestoreValidated(saved);check(ImperialAudiences.Wait(g)==10&&ImperialAudiences.Open(g).briefing==next.briefing,"restored audience history");
            }
            state.RestoreValidated(initial);check(ImperialAudiences.Wait(0)==0,"older save clears later history");
            var siege=state.CaptureState();siege.turn=PreparationCampaign.SiegeTurn;state.RestoreValidated(siege);
            SetSupport(1,89);var army=ImperialAudiences.Open(1);var win=Choices(army).OrderByDescending(p=>p.score).First();
            check(ImperialAudiences.Confirm(army,win.a,win.b,out _)&&Mathf.Abs(ImperialAudiences.Support(1)-95)<.001f,"address earns full six at 89");
            var day=state.CaptureState();day.turn+=9;state.RestoreValidated(day);check(ImperialAudiences.Wait(1)==1,"ninth day still locked");
            day.turn++;state.RestoreValidated(day);check(ImperialAudiences.Wait(1)==0,"tenth day unlocked");
            SetSupport(1,99.5f);army=ImperialAudiences.Open(1);win=Choices(army).OrderByDescending(p=>p.score).First();
            check(ImperialAudiences.Confirm(army,win.a,win.b,out _)&&Mathf.Abs(ImperialAudiences.Support(1)-100)<.001f,"fractional cap respected");
            check(ImperialAudiences.Ceiling(79)==5&&ImperialAudiences.Ceiling(80)==3&&ImperialAudiences.Ceiling(90)==1,"diminishing thresholds");
            check(configs.groups.Length==7&&configs.passages.Length==15,"address catalogue");
            var rng=new System.Random(1453);
            for(int i=0;i<5;i++)for(int j=i+1;j<6;j++)for(int k=j+1;k<7;k++){
                var test=new ImperialAudiences.Session{group=1};
                ImperialAudiences.PrepareAddress(test,rng,new[]{i,j,k});
                check(test.passages.Distinct().Count()==5&&Choices(test).Max(p=>p.score)==6,"solvable crowd "+i+j+k);
            }
            var example=new ImperialAudiences.Session{group=1,delegates=new[]{0,1,5},passages=new[]{0,1,3,2,4}};
            check(ImperialAudiences.Score(example,0,2)==2&&ImperialAudiences.Score(example,0,1)==6,"approved crowd example");
            check(ImperialAudiences.Score(example,2,3)==3,"praise and insult");
            state.RestoreValidated(initial);
            for(int serial=0;serial<500;serial++){
                VariableSingleton.SetInt("iAudience1Count",serial);
                var a=ImperialAudiences.Open(1);
                var loss=Choices(a).OrderBy(p=>p.score).First();
                if(loss.score>=0)continue;
                check(ImperialAudiences.Confirm(a,loss.a,loss.b,out _)&&Mathf.Abs(ImperialAudiences.Support(1)-50-loss.score)<.001f,"real morale loss");
                break;
            }
            check(ImperialAudiences.Wait(1)>0,"negative case exercised");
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
                    if(g==0){
                        var answers=s.incidents.Select(id=>policy=="random"?rng.Next(7):policy=="optimal"?ImperialAudiences.Rules.inspection[id].best:ImperialAudiences.Rules.inspection[id].other).ToArray();
                        float old=ImperialAudiences.Support(0);
                        if(!ImperialAudiences.ConfirmInspection(s,answers,out string failure))throw new Exception(failure);
                        if(ImperialAudiences.Support(0)<=old)zero++;
                        count++;continue;
                    }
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
