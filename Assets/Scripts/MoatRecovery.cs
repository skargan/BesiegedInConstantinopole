using UnityEngine;

public static class MoatRecovery
{
    public const string CompletionTitle="The Imperial Moat — Work Completed";
    public static bool OuterLine => !VariableSingleton.Instance.EnduringWall.CityLost && VariableSingleton.Instance.EnduringWall.GetCodeName()=="OuterWall";
    public static float Effectiveness => OuterLine ? Mathf.Clamp01(VariableSingleton.GetFloatVariable("fMoat")) : 0;
    public static float Multiplier(float strength) => 1 + .30f * Mathf.Clamp01(strength);
    public static bool NightAvailable => CouncilActions.Int("iFocus")==0 || (CouncilActions.Int("iCommander")==6 && CourtRoster.InService(6));
    public const int MinimumCover=50;
    public static string SortieBlock(int cavalry)=>cavalry<MinimumCover?$"Cover requires at least {MinimumCover} riders.":DailyLifeEvents.I("iSallyLastDay")==TrainingPool.Day(VariableSingleton.GetDate())?"A contingent has already sallied today.":null;
    public static readonly string[] Scales={"Quick","Moderate","Major"};
    static readonly int[] Crew={500,1000,2000}, Wages={500,1500,3000};
    static readonly int[,] Low={{5,12,22},{2,4,7}}, High={{10,20,30},{3,6,10}}, Risk={{24,48,80},{6,14,24}};
    // The narrative follows the work roll without consuming another campaign draw.
    static readonly string[] Accounts={
        "The infantry cut steps into the silt and pass baskets up the bank.","The work parties clear the ditch by lantern light.",
        "Arrows strike the bank. The infantry carry their wounded inside when the detail comes off duty.","In the dark the last file comes back carrying wounded men on their shields.",
        "Citizens line the bank, passing baskets of earth from hand to hand.","The labourers work by touch until the watch calls them home.",
        "Arrows catch the labourers in the open. The survivors bring their tools and the wounded back through the gate.","A shout from the ditch draws fire. At dawn the foremen count the missing."
    };
    public static string Block(bool citizens,bool night,int size,int cavalry)
    {
        if(size<0 || size>=Crew.Length || cavalry<0)return "Choose a work party."; 
        if (SaveGames.Terminal || !OuterLine) return "The garrison has left the Theodosian line.";
        if (VariableSingleton.GetFloatVariable("fSiegeRamp")>0) return "The Sultan\u0027s embankment occupies the ditch. Disrupt the ramp before sending workers.";
        if (Effectiveness>=.99999f) return "The moat is already at full depth.";
        if (night && !NightAvailable) return "Night work requires Grant in command or the Fortifications and Artillery focus.";
        if ((citizens?PopulationAccounting.People:CouncilActions.Int("iInfantry"))<Crew[size]) return "Too few workers available.";
        if (citizens && CouncilActions.Int("iMoney")<Wages[size]) return "The treasury cannot cover their wages.";
        if (cavalry>0 && SortieBlock(cavalry)!=null)return SortieBlock(cavalry);
        if (cavalry>0 && (!VariableSingleton.HasSiegeStarted() || cavalry>CouncilActions.Int("iCavalry"))) return "The covering force is unavailable.";
        if (cavalry>0 && VariableSingleton.GetFloatVariable("fHealth")<=.110001f) return "The Emperor needs more than 11 vitality (1 for the order and 10 for the sortie).";
        return null;
    }
    public static string Quote(bool citizens,bool night,int size,int cavalry)
    {
        int t=night?1:0, risk=VariableSingleton.HasSiegeStarted()?Risk[t,size]:0;
        float cap=(1-Effectiveness)*100;
        return $"{Crew[size]:N0} {(citizens?"citizens":"infantry")} · {(citizens?Wages[size]:0):N0} gold"+(citizens?"":$" · Army morale −{size+1}")+
            $"\nRestore {Mathf.Min(cap,Low[t,size]):0.#}–{Mathf.Min(cap,High[t,size]):0.#} points · Incident risk {risk}%"+
            (risk==0?"":citizens?" · 35–70% of workers lost if hit":" · 10–25% of detail lost if hit")+
            (cavalry>0?$"\n{cavalry:N0} cavalry · 11 vitality in total · Successful cover halves incident risk.":"");
    }
    public static bool Resolve(bool citizens,bool night,int size,int cavalry,out string report)
    {
        report=Block(citizens,night,size,cavalry);
        if(report!=null)return false;
        bool covered=false;
        int enemyLoss=0;
        int horseBefore=CouncilActions.Int("iCavalry");
        float moraleBefore=VariableSingleton.GetFloatVariable("fTroopRep");
        if(cavalry>0){
            if(!SallyOut.Resolve(cavalry,0,false,out report,out covered,out enemyLoss))return false;
            VariableSingleton.ChangePercentFloat("fHealth",-.10f);
        }
        if(citizens)VariableSingleton.ChangeInt("iMoney",-Wages[size]);
        else VariableSingleton.ChangePercentFloat("fTroopRep",-(size+1)/100f);
        int t=night?1:0;
        float before=Effectiveness;
        VariableSingleton.ChangePercentFloat("fMoat",Random.Range(Low[t,size],High[t,size]+1)/100f);
        bool incident=VariableSingleton.HasSiegeStarted() && Random.value<Risk[t,size]*(covered?.005f:.01f);
        int losses=0;
        string medical="";
        if(incident){
            losses=Random.Range(Crew[size]*(citizens?35:10)/100,Crew[size]*(citizens?70:25)/100+1);
            if(citizens)PopulationAccounting.Add(-losses);
            else medical=MedicalRecovery.ApplyCombatLosses(true,losses,0,0,0);
        }
        string[] largeWork={"The last infantry file leaves a fresh bank of spoil beside the ditch.","Before dawn the night watch counts every shovel back through the gate.","By evening the carters have worn two deep ruts between the ditch and the gate.","The work gangs bring the empty baskets back just before the gates open."};
        string account=size==2 && !incident?largeWork[(citizens?2:0)+t]:Accounts[(citizens?4:0)+(incident?2:0)+t];
        int points=Mathf.RoundToInt((Effectiveness-before)*100);
        int morale=Mathf.RoundToInt((moraleBefore-VariableSingleton.GetFloatVariable("fTroopRep"))*100);
        report=CompletionTitle+"\n"+account+
            $"\n\n<b>Moat effectiveness</b>   {before*100:0}% → {Effectiveness*100:0}%   (+{points})"+
            $"\n<b>Work party</b>   {Crew[size]:N0} {(citizens?"citizens":"infantry")} dispatched · "+(losses==0?"No casualties":$"Losses: {losses:N0}");
        if(medical.Length>0)report+="\n"+medical;
        if(cavalry>0){
            int lost=horseBefore-CouncilActions.Int("iCavalry");
            report+="\n\n<b>Covering sortie — "+(covered?"Successful":"Failed")+"</b>\n"+
                (covered?"The riders held the approaches. The risk to the workers was halved.":
                "The riders could not secure the approaches. The workers had no cover.")+
                $"\nRiders dispatched: {cavalry:N0} · Returned: {cavalry-lost:N0} · Lost: {lost:N0}";
            if(!string.IsNullOrEmpty(SallyOut.LastInterception))report+="\n"+SallyOut.LastInterception;
            report+=$"\nOttoman losses: {enemyLoss:N0}";
        }
        report+=$"\n\nImperial vitality −{(cavalry>0?11:1)} · "+(citizens?$"Gold −{Wages[size]:N0}":$"Army morale −{morale}");
        return true;
    }
}
