using UnityEngine;
using static VariableSingleton;

// Operational totals stay in the campaign's existing ship counters. A passage is signed inward.
public static class Horn
{
    static int I(string key)=>DailyLifeEvents.I(key);
    public static int Day=>CompletedSiegeDays;
    public static bool Chain=>GetBoolVariable("bGoldenHornChain");
    public static int Ours=>Chain?Mathf.Clamp(I("iPortShips"),0,I("iShips")):0;
    public static int Theirs=>Chain?Mathf.Clamp(I("iOttHornShips"),0,I("iTurkShips")):0;
    public static int Passage=>Chain?Mathf.Clamp(I("iPortPassage"),Ours-I("iShips"),I("iShips")-Ours):0;
    public static int Outside=>Mathf.Max(0,I("iShips")-Ours-Mathf.Abs(Passage));
    public static int Enemy=>Mathf.Max(0,I("iTurkShips")-Theirs);
    public static int Support=>Chain?Ours:(I("iFleet")==3?Outside:0);
    public static int DisabledInside=>Chain?I("iPortDisabledInside"):0;
    public static int DisabledOutside=>I("iPortDisabledOutside")+(Chain?0:I("iPortDisabledInside"));
    public static void EnemyLosses(int sunk,int damaged,bool inside){
        inside&=Chain;
        int available=inside?Theirs:Enemy;
        sunk=Mathf.Clamp(sunk,0,available);
        damaged=Mathf.Clamp(damaged,0,available-sunk);
        if(inside)SetInt("iOttHornShips",Theirs-sunk-damaged);
        string key=inside?"iPortDisabledInside":"iPortDisabledOutside";
        SetInt(key,I(key)+damaged);
        ChangeInt("iTurkShips",-sunk-damaged);
        NavalState.Sync();
    }
    public static string Status(bool chain,int ours,int theirs)=>!chain?"Open to entry":theirs==0?"Secure":ours>0?"Contested":"Ottoman control";
    public static string State=>Status(Chain,Ours,Theirs);
    public static bool Known=>Chain&&I("iPortKnown")>0;
    public static bool Quiet=>Chain&&I("iPortQuiet")==Day+1;
    public static int Pause=>Mathf.Max(0,I("iPortPause")-Day);
    public static bool CanBuild=>Chain&&Day>=5&&Enemy>0&&Pause==0&&I("iOttHornWorks")<100;
    public static bool BattleReady=>HasSiegeStarted()&&Day>=I("iPortBattle")&&(Chain?Ours>0&&Theirs>0:Outside>0&&Enemy>0);
    public static int Risk=>NavalState.Dominance==NavalState.Control.Ottoman?30:NavalState.Uncontested?0:10;
    public static void Reset(){
        foreach(string key in new[]{"DisabledInside","DisabledOutside","Ships","Passage","Risk","Known","Pause","Next","Quiet","Battle","Landing","Costly","Fire","Fuel","Pilots","Diedo","Used","Ambush","NorthGuns","SouthGuns","Alert","Broken","Survey","Raid"})SetInt("iPort"+key,0);
        SetInt("iPortNorth",10);SetInt("iPortSouth",10);
        SetInt("iOttHornShips",0);SetInt("iOttHornWorks",0);
    }
    public static void Restore(){
        if(!Chain){Merge();return;}
        SetInt("iPortShips",Ours);SetInt("iPortPassage",Passage);SetInt("iOttHornShips",Theirs);
        if(Theirs>0||I("iOttHornWorks")>=100){SetInt("iPortKnown",1);SetInt("iOttHornWorks",100);if(I("iPortNext")==0)SetInt("iPortNext",Day+7);}
    }
    public static void Merge(){
        if(Chain)return;
        SetInt("iPortBroken",1);
        SetInt("iPortDisabledOutside",DisabledOutside);
        SetInt("iPortDisabledInside",0);
        foreach(string key in new[]{"iPortShips","iPortPassage","iOttHornShips","iPortFire","iOttHornWorks","iPortAmbush"})SetInt(key,0);
    }
    public static string Transfer(int signed){
        if(signed<0&&BattleReady)return "Resolve the harbour battle first.";
        if(!Chain||!HasSiegeStarted()||Passage!=0||signed==0||signed>Outside||-signed>Ours)return "Passage unavailable.";
        SetInt("iPortRisk",Risk);
        if(signed<0)SetInt("iPortShips",Ours+signed);
        SetInt("iPortPassage",signed);
        return "The captains will cross the chain by tomorrow.";
    }
    public static string QuietDay(){
        if(!Chain||I("iOttHornWorks")>=100)return "The Ottoman guns are quiet. Scouts move along the ditch.";
        SetInt("iPortQuiet",Day+1);
        return "A Quiet Day in the Ottoman Camp\nThe guns stand silent. A few carts have gone north along the ridge, out of sight of the towers.";
    }
    public static string Investigate(bool galata){
        if(!Quiet||(galata?GetFloatVariable("fGalataRep")<.85f:I("iSpies")<6))return "No report.";
        SetInt("iPortQuiet",0);
        string from=galata?"A reply from Galata":"From the camp";
        if(I("iOttHornWorks")==0)return from+"\nThe carts carried firewood for the ovens.";
        SetInt("iPortKnown",1);
        return from+"\nShipwrights are laying timber behind Galata, a galley’s breadth apart. The road leads down to the Horn.";
    }
    public static string Build(){
        if(!CanBuild)return QuietDay();
        SetInt("iOttHornWorks",Mathf.Min(100,I("iOttHornWorks")+Random.Range(20,36)));
        if(I("iOttHornWorks")<100)return Known?"The road behind Galata extends further down the slope.":QuietDay();
        SetInt("iPortKnown",1);SetInt("iPortLanding",Mathf.Max(I("iPortLanding"),Day+2));
        return "Ships upon the Hills\nAt dawn the watch saw masts moving above the roofs of Galata. The chain still holds.\n"+MoveEnemy(Mathf.Min(20,(Enemy+3)/4));
    }
    static string MoveEnemy(int count){
        SetInt("iPortNext",Day+7);
        SetInt("iOttHornShips",Theirs+count);NavalState.Sync();
        return $"{count} Ottoman ships enter the Horn. {Enemy} remain outside. The north needs {Theirs*5} archers and {Theirs*10} infantry.";
    }
    public static int Odds=>I("iPortAlert")>0?40:65;
    public static string Appeal(){
        if(!Known||Pause>0||GetFloatVariable("fGalataRep")<.85f)return "Galata cannot intervene.";
        ChangePercentFloat("fGalataRep",-.05f);
        SetInt("iPortPause",Day+3);
        return "Galata has called its carters home. The hauling crews will lose three days.";
    }
    public static string Raid(){
        if(!Known||I("iPortRaid")>Day||I("iVarangians")<30)return "The Guard cannot march.";
        SetInt("iPortRaid",Day+1);
        bool success=Random.Range(0,100)<60;
        int lost=success?Random.Range(1,6):Random.Range(6,16);
        ChangeInt("iVarangians",-lost);
        if(success){
            if(I("iOttHornWorks")<100)SetInt("iOttHornWorks",0);
            SetInt("iPortPause",Day+7);
        }
        else SetInt("iPortAlert",1);
        return (success?"The Guard burnt the hauling gear. Work stops for seven days.":"The sentries raised the alarm. The Guard fell back.")+" Varangians lost · "+lost;
    }
    public static string Sabotage(){
        if(!Known||Pause>0||I("iSecrets")<2||I("iMoney")<2500||I("iPortRaid")>Day)return "No agents available.";
        ChangeInt("iSecrets",-2);ChangeInt("iMoney",-2500);SetInt("iPortRaid",Day+1);
        if(Random.Range(0,100)>=Odds){SetInt("iPortAlert",1);return "Sentries drove our men back. The road is under guard.";}
        int days=Random.Range(5,11);SetInt("iPortPause",Day+days);
        return $"The ropes are cut. The road is closed for {days} days.";
    }
    public static bool CanFire=>Chain&&Ours>0&&Theirs>0&&I("iPortUsed")==0;
    public static int FireChance(bool prepared,bool pilots,bool diedo)=>Mathf.Clamp(55+(prepared?15:0)+(pilots?10:0)+(diedo?10:0)+I("iPortAmbush")*10,0,95);
    public static string Fire(bool prepared,bool greek,bool pilots,bool diedo){
        if(!CanFire||prepared&&I("iMaterials")<40||greek&&(!TechnologySystem.Has("GreekFire")||I("iAmmunition")<5)||diedo&&!CourtRoster.InService(1))return "The captains cannot sail.";
        SetInt("iPortUsed",1);SetInt("iPortPilots",pilots?1:0);SetInt("iPortDiedo",diedo?1:0);SetInt("iPortFuel",greek?1:0);
        if(prepared){ChangeInt("iMaterials",-40);SetInt("iPortFire",Day+1);return "The crews are fitting out fireships for tomorrow night.";}
        return Ignite(false);
    }
    static string Ignite(bool prepared){
        SetInt("iPortFire",0);
        if(!Chain||Ours==0||Theirs==0)return "The fireships stand down. The flotillas have parted.";
        bool pilots=I("iPortPilots")>0,greek=I("iPortFuel")>0&&I("iAmmunition")>=5;
        if(greek)ChangeInt("iAmmunition",-5);
        int chance=FireChance(prepared,pilots,I("iPortDiedo")>0&&CourtRoster.InService(1));
        SetInt("iPortAmbush",0);
        bool exposed=Random.Range(0,100)<(prepared?15:5)+(pilots?10:0);
        bool success=!exposed&&Random.Range(0,100)<chance;
        int lost=Mathf.Min(Ours,exposed?3:success?1:2);
        int sunk=Mathf.Min(Theirs,success?Random.Range(3,7)+(greek?3:0)+(prepared?2:0):exposed?0:1);
        Losses(lost,0,sunk);
        return (exposed?"The first gun flashed before the tow ropes were cut.":success?"Fire spreads along the Ottoman anchorage.":"The wind carried the flames wide.")+$" We lost {lost} ships. Ottoman losses · {sunk}.";
    }
    static void Losses(int sunk,int damaged,int enemy,int disabled=0){
        if(Chain)SetInt("iPortShips",Ours-sunk-damaged);
        ChangeInt("iShips",-sunk-damaged);ChangeInt("iDamagedShips",damaged);
        if(sunk>0)SpecialistPersonnel.RecordSunkShips(sunk);
        EnemyLosses(enemy,disabled,Chain);
    }
    public static string Advance(){
        string result="";
        if(!Chain){Merge();return result;}
        int n=Passage;
        if(n!=0){
            int total=Mathf.Abs(n),line=total,hurt=0,damaged=0;
            if(Random.Range(0,100)<I("iPortRisk"))
                NavalState.Apply(NavalState.Volley(Mathf.Min(Enemy,total),0),10,ref total,ref damaged,ref line,ref hurt);
            SetInt("iPortPassage",0);
            int sunk=Mathf.Abs(n)-total;
            if(sunk>0)NavalState.SinkShips(sunk);
            if(damaged>0){ChangeInt("iShips",-damaged);ChangeInt("iDamagedShips",damaged);}
            if(n>0)SetInt("iPortShips",Ours+total-damaged);
            result+=$"Passage complete · {total-damaged} arrived, {sunk} sunk, {damaged} sent for repairs.\n\n";
        }
        if(I("iPortFire")>0&&Day>=I("iPortFire"))result+=Ignite(true)+"\n\n";
        if(I("iOttHornWorks")>=100&&Pause==0&&Day>=I("iPortNext")&&Enemy>0&&Theirs<=Ours+5)
            result+=MoveEnemy(Mathf.Min(5,Enemy))+"\n\n";
        return result;
    }
    public static string Battle(){
        if(!BattleReady)return "The fleets are out of reach.";
        int a=Chain?Ours:Outside,b=Chain?Theirs:Enemy,ad=0,bd=0,round=0;
        while(a>0&&b>0&&round<20){
            int bonus=round==0?(TechnologySystem.Has("ArtilleryShips")?a/5:0)+I("iPortAmbush")*3:0;
            int x=NavalState.Volley(a+bonus,ad),y=NavalState.Volley(b,bd);
            int al=a,bl=b,ah=ad,bh=bd;
            NavalState.Apply(x,75,ref b,ref bd,ref bl,ref bh);
            NavalState.Apply(y,75,ref a,ref ad,ref al,ref ah);
            round++;
        }
        int sunk=(Chain?Ours:Outside)-a,enemy=(Chain?Theirs:Enemy)-b;
        Losses(sunk,ad,enemy,bd);SetInt("iPortBattle",Day+1);SetInt("iPortAmbush",0);
        if(b==bd&&a>ad)foreach(string key in new[]{"fTroopRep","fPeopleRep","fPriestRep","fNobleRep"})ChangePercentFloat(key,.05f);
        return $"After {round} exchanges · Imperial losses {sunk} sunk, {ad} damaged. Ottoman losses {enemy} sunk, {bd} disabled.\nGolden Horn · {State}";
    }
}
