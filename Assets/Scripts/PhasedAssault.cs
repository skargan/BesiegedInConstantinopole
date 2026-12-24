using System.Linq;
using System;
using System.Collections.Generic;
using UnityEngine;

// One bounded assault budget. Decisions change its distribution, never create another army.
public sealed class PhasedAssault
{
    public int Attackers, EnemyLeft, Infantry, Archers, Cavalry, Guards, Health, Ammo, Cannons;
    public int InitialInfantry, InitialArchers, InitialCavalry, InitialGuards, InitialHealth;
    public int ContactBudget,PersonalBudget,MaterialsSpent,SortieSent;
    public float ArcherFactor=1,FootFactor=1,GunFactor=1,ExposureFactor=1;
    public bool ArrowScreens;public bool GunResolved,CoverResolved;public float ArcherAccrued;public int ArcherApplied,CombatSeconds;
    public int Type, Round, Breach, MainFront, SignalFront, Reserve=50, Shots, TimedMoments;
    public float MoatEffectiveness;
    public float Wall, ArcherBudget, GunBudget, FootBudget, CavalryBudget, GuardPower, EnemyLethality;
    public float EnemyEffectiveness=1f;
    public float VolleySum, Cover=1, SortieBonus, PressureRelief;
    public bool Practice,CurrentCampaignPractice;
    public enum Phase { Approach, Contact, Aftermath }
    public Phase Stage { get; private set; } = Phase.Approach;
    public bool Finished => Stage == Phase.Aftermath;
    public bool ApproachResolved => Stage != Phase.Approach;
    public bool Committed { get; private set; }
    public bool Frontline, Tower, Ram, Held=true, ReserveAssigned, SortieResolved;
    public bool EmergencyResolved { get; private set; }
    public int Seed { get; private set; }
    public AssaultResult Outcome { get; private set; }
    public event Action<PhasedAssault> Resolved;
    public bool TryCommit() { if(!Finished || Committed)return false;Committed=true;return true; }
    public int NextRandom(int upperBound) => random.Next(upperBound);
    public string Result="";
    public readonly List<string> Journal=new List<string>();
    public int BombardmentLoss, CannonLoss, ApproachLoss, SortieLoss, BreachEnemyLoss;
    public bool ScreensBroken, SortieSucceeded;
    public readonly List<(int enemy, int defenders)> Clashes = new List<(int, int)>();
    public int RoleStrength(int role) => assigned[role];
    readonly System.Random random;
    readonly HashSet<string> appliedIncidents=new HashSet<string>();
    public bool HasIncident(string id)=>appliedIncidents.Contains(id);
    public bool RecordIncident(string id)=>!Finished&&appliedIncidents.Add(id);
    public PhasedAssault(int seed){Journal.Add("Assault seed: "+seed);Seed=seed;random=new System.Random(seed);MainFront=random.Next(2);SignalFront=random.NextDouble()<.75?MainFront:1-MainFront;}
    // Role order follows exposure: irregulars cross first, then Azab infantry, then the reserve.
    int[] assigned, remaining;
    int exposedRole;
    bool heldShot, reserveJoined;
    float reserveLethality;
    public bool Mixed=>assigned!=null;
    public string FormationReport=>Expanded?DoctrineName+" · "+FormationList(false):Engineering?$"{Doctrine} · {assigned[0]:N0} irregulars · {assigned[1]:N0} Azab infantry · {assigned[2]:N0} Janissaries":Mixed ? $"Vanguard: {assigned[0]:N0} irregulars · Main body: {assigned[1]:N0} Azab infantry · Reserve: {assigned[2]:N0} Janissaries" : "";
    public string LossReport=>Expanded?FormationList(true):$"Irregulars lost: {RoleLoss(0):N0} · Azab infantry lost: {RoleLoss(1):N0} · Janissaries lost: {RoleLoss(2):N0}";
    public bool Engineering;
    public SiegeEngineering.Doctrine Doctrine;
    public int BrokenLadders,LaddersUsed,ScreensIssued,ScreensLeft,LaddersRecovered,ScreensRecovered,RecoveryDead,GuardDemand;
    public bool RecoveryAttempt,TowerIssued,TowerRecovered;
    public float InitialPressure,ArrivalPressure,FinalPressure;
    int armyReserve;
    public int SpareLadderCapacity;
    float ShieldFactor=>Engineering?1-ScreensLeft*.01f:(ArrowScreens?.75f:1);
    public bool Expanded {get; private set;}
    public int MissileDefenderLoss {get; private set;}
    float missileAccrued;
    public string DoctrineName=>Doctrine==SiegeEngineering.Doctrine.BroadFront?"Supported assault":Doctrine.ToString();
    string FormationList(bool losses)=>string.Join(" · ",OttomanFormations.All.Select((f,i)=>new {f.Name,Count=losses?RoleLoss(i):assigned[i]}).Where(x=>x.Count>0).Select(x=>x.Count.ToString("N0")+" "+x.Name));
    public int FormationCount=>assigned==null?0:assigned.Length;
    public int StillCommitted(int i)=>Expanded&&!Committed?assigned[i]:0;
    public void DeployRoster(int size,SiegeEngineering.Doctrine doctrine){
        Doctrine=doctrine;Engineering=Expanded=true;
        var available=OttomanFormations.Counts();
        assigned=OttomanFormations.Allocate(size,available,OttomanFormations.DoctrineWeights[(int)doctrine]);
        remaining=(int[])assigned.Clone();Attackers=EnemyLeft=assigned.Sum();
        armyReserve=OttomanFormations.Available(doctrine)-Attackers;
        InitialPressure=ArrivalPressure=FinalPressure=LivePressure;
    }
    int RosterHit(int damage,bool missile){
        var weights=OttomanFormations.All.Select((f,i)=>(double)remaining[i]*(missile?f.Missile:1)).ToArray();
        var losses=OttomanFormations.Allocate(damage,remaining,weights);
        for(int i=0;i<remaining.Length;i++)remaining[i]-=losses[i];
        int total=losses.Sum();EnemyLeft-=total;return total;
    }
    float LivePressure=>Expanded?OttomanFormations.All.Select((f,i)=>remaining[i]*f.Pressure).Sum()/80f:SiegeEngineering.Pressure(remaining[0],remaining[1],remaining[2]);
    public void Deploy(int size,int irregular,int balkan,int elite,SiegeEngineering.Doctrine doctrine)
    {
        Engineering=true;Doctrine=doctrine;
        int[] available={irregular,balkan,elite};
        int[] shares=doctrine==SiegeEngineering.Doctrine.Breakthrough?new[]{25,30,45}:
            doctrine==SiegeEngineering.Doctrine.Probe?new[]{75,25,0}:new[]{45,40,15};
        assigned=new int[3];
        for(int i=0;i<3;i++)assigned[i]=Mathf.Min(available[i],size*shares[i]/100);
        int spare=size-assigned[0]-assigned[1]-assigned[2];
        for(int i=0;i<3;i++){int add=Mathf.Min(spare,available[i]-assigned[i]);assigned[i]+=add;spare-=add;}
        remaining=(int[])assigned.Clone();Attackers=EnemyLeft=size-spare;armyReserve=irregular+balkan+elite-Attackers;
        InitialPressure=ArrivalPressure=FinalPressure=LivePressure;
    }
    // A formation's share of exposure changes through the engagement. Every surviving
    // formation is reachable. Each combat contribution draws from the same casualty budget.
    int EngineeringHit(int damage,bool retreat=false)
    {
        if(Expanded)return RosterHit(damage,Stage==Phase.Approach && !retreat);
        int left=Mathf.Min(Mathf.Max(0,damage),EnemyLeft),total=left;
        float[] weights={1,1,1};
        if(!retreat && Doctrine==SiegeEngineering.Doctrine.Attrition)weights[Stage==Phase.Approach?0:Mathf.Min(2,Round)]=4;
        if(!retreat && Doctrine==SiegeEngineering.Doctrine.Breakthrough)weights[Stage==Phase.Approach || Round==0?2:1]=4;
        if(!retreat && Doctrine==SiegeEngineering.Doctrine.Probe)weights[0]=3;
        while(left>0){
            float sum=0;int largest=0;
            for(int i=0;i<3;i++){sum+=remaining[i]*weights[i];if(remaining[i]*weights[i]>remaining[largest]*weights[largest])largest=i;}
            int before=left;
            for(int i=0;i<3;i++){int n=Mathf.Min(left,Mathf.Min(remaining[i],Mathf.FloorToInt(before*remaining[i]*weights[i]/sum)));remaining[i]-=n;left-=n;}
            if(before==left){remaining[largest]--;left--;}
        }
        EnemyLeft-=total;return total;
    }
    void RetreatEquipment()
    {
        if(!Held)return;
        if(EnemyLeft==0){Tower=false;return;}
        float scarcity=Attackers/(float)Mathf.Max(Attackers,Attackers+SpareLadderCapacity);
        float value=(LaddersUsed*SiegeEngineering.Rules.menPerLadder*scarcity+ScreensLeft*20+(Tower?SiegeEngineering.Rules.towerPlaces:0))*.1f;
        int loss=Mathf.RoundToInt(EnemyLeft*.05f);
        RecoveryAttempt=value>loss*(armyReserve>Attackers?.65f:1.75f) && (LaddersUsed+ScreensLeft>0 || Tower);
        if(RecoveryAttempt){
            RecoveryDead=EngineeringHit(loss,true);
            for(int i=BrokenLadders;i<LaddersUsed;i++)if(NextRandom(10)==0)LaddersRecovered++;
            for(int i=0;i<ScreensLeft;i++)if(NextRandom(10)==0)ScreensRecovered++;
            TowerRecovered=Tower && NextRandom(10)==0;
        }
        Tower=TowerRecovered;
    }
    public string EngineeringLedger=>$"{Doctrine} · {Attackers} committed · {ContactBudget} reached the walls · {EnemyLeft} survivors · {LaddersUsed} ladders · {ScreensIssued} mantlets · {GuardDemand} guards required · {RecoveryDead} recovery losses";
    public string DefenceDetails="";
    public int RoleLoss(int role)=>assigned[role]-remaining[role];
    public bool FormColumn(int budget,int irregulars,int balkans,int janissaries,float eliteLethality){
        int fifth=budget/5;
        int lead=Mathf.Min(irregulars,2*fifth),body=Mathf.Min(balkans,2*fifth),reserve=Mathf.Min(janissaries,fifth);
        if(lead<=0 || body<=0 || reserve<=0)return false;
        assigned=new[]{lead,body,reserve};remaining=(int[])assigned.Clone();
        Attackers=EnemyLeft=lead+body+reserve;reserveLethality=eliteLethality;
        Journal.Add(FormationReport);return true;
    }
    public void HoldShot(){if(Mixed && Stage==Phase.Approach && !GunResolved){heldShot=true;GunResolved=true;}}
    int Exposed=>Engineering?EnemyLeft:Mixed ? remaining[0]+(exposedRole>=1?remaining[1]:0)+(reserveJoined?remaining[2]:0) : EnemyLeft;
    int Hit(int damage){
        if(Engineering)return EngineeringHit(damage);
        int killed=Mathf.Clamp(damage,0,Exposed);
        if(Mixed){
            int left=killed;
            for(int role=exposedRole;role>=0 && left>0;role--){
                int hit=Mathf.Min(remaining[role],left);remaining[role]-=hit;left-=hit;
            }
        }
        EnemyLeft-=killed;return killed;
    }
    public enum Authority { Undecided, Emperor, Observer, Palace }
    public enum Order { General, Engine, HoldVolley }
    public enum Deed { Bow, Ladders, Cannon, Breach }
    public Authority Command { get; private set; }
    public Order StandingOrder { get; private set; }
    public int CommanderId = -1;
    public string Commander = "The captains";
    public int EnginePressure;
    public int MoraleGain = 1;
    public string NextLine;
    public bool EngineDisrupted { get; private set; }
    public bool PersonalUsed { get; private set; }
    public string PersonalResult { get; private set; } = "";
    public string PersonalHeading { get; private set; }
    public string PersonalLabel { get; private set; } = "";
    public string PrincipalOrder { get; private set; } = "";
    public string TargetReport { get; private set; } = "";
    public bool HasHeldVolley { get; private set; }
    bool contactOpened;
    public bool ChooseAuthority(Authority role){
        if(Command!=Authority.Undecided || role==Authority.Undecided || Stage!=Phase.Approach)return false;
        Command=role;Frontline=false;
        if(role==Authority.Emperor)Breach-=MoraleGain;
        return true;
    }
    public Order OfficerOrder => (Tower||Ram)&&CanCommandVolley ? Order.Engine : Order.General;
    public int OfficerReserve => SignalFront==0 ? 75 : 25;
    public void ExecuteOrder(Order order,float moat,float fire){
        if(Stage!=Phase.Approach)return;
        StandingOrder=order;
        PrincipalOrder=order==Order.Engine?"Fire on the siege engine":order==Order.HoldVolley?"Hold a volley for the main body":"General volley";
        Shelter(.65f);
        HasHeldVolley=order==Order.HoldVolley && !Engineering && Mixed && CanCommandVolley;
        int limit=HasHeldVolley?2:3;
        int before=ArcherApplied;
        while(Shots<limit && CanCommandVolley)Volley(order==Order.Engine?-.25f:0);
        if(order==Order.Engine && (Tower||Ram)){
            EngineDisrupted=ArcherApplied>before;
            if(EngineDisrupted)PressureRelief+=EnginePressure;
            string engine=Tower?"tower":"ram";
            TargetReport=EngineDisrupted?"The "+engine+" stops short of the wall.":"The "+engine+" reaches the wall.";
        }
        Approach(moat,fire);
    }
    public int TargetRole => HasHeldVolley && Mixed && Stage==Phase.Contact && contactOpened &&
        exposedRole>0 && exposedRole==Round && remaining[exposedRole]>0 ? exposedRole : -1;
    public void ReleaseVolley(bool aimed){
        if(!HasHeldVolley || Stage!=Phase.Contact || Shots>=3)return;
        int role=TargetRole;
        if(aimed && role<0)return;
        HasHeldVolley=false;
        if(Archers<=0 || Exposed<=0){TargetReport="No exposed attackers remain within bowshot.";Journal.Add(TargetReport);return;}
        Shots++;FightSeconds(3);
        int budget=Mathf.RoundToInt(ArcherBudget/3f*ShieldFactor*Cover*ArcherFactor*
            (InitialArchers==0?0:(float)Archers/InitialArchers)*(aimed?.75f:1));
        int killed=Hit(aimed?Mathf.Min(remaining[role],budget):budget);
        ArcherApplied+=killed;
        TargetReport=aimed?(role==1?"Azab infantry":"Janissaries")+" lost to concentrated fire: "+killed+".":
            "The archers resume general fire. Enemy losses: "+killed+".";
        Journal.Add(TargetReport);
    }
    public bool CanAttempt(Deed deed){
        if(PersonalUsed || Finished || Health<=1 || Exposed<=0 ||
            (Command!=Authority.Emperor && Command!=Authority.Observer))return false;
        switch(deed){
            case Deed.Bow:return Stage==Phase.Approach || (Round<3 && ContactExpected);
            case Deed.Ladders:return Stage==Phase.Contact && Round==0 && ContactExpected && Type!=3;
            case Deed.Cannon:return Stage==Phase.Approach && !GunResolved && Ammo>0 && Cannons>0 && GunBudget>0;
            default:return Stage==Phase.Contact && Round==3 && GuardsNeeded>0;
        }
    }
    public static int Minimum(Deed deed)=>deed==Deed.Cannon||deed==Deed.Breach?2:1;
    public static int Maximum(Deed deed)=>deed==Deed.Bow?2:deed==Deed.Breach?4:3;
    public static string DeedName(Deed deed)=>new[]{"Fire your bow","Kick down the ladders","Direct a cannon","Fight the breach party"}[(int)deed];
    public bool CanStake(Deed deed,int stake)=>CanAttempt(deed)&&stake>=Minimum(deed)&&stake<=3&&Health>stake;
    public bool Intervene(Deed deed,int stake){
        if(!CanStake(deed,stake))return false;
        PersonalUsed=true;int before=Health,guards=GuardsNeeded;
        var draw=new System.Random(unchecked(Seed*397 ^ (int)Stage*7919 ^ Round*97 ^ (int)deed*103 ^ 0x2cab53));
        int resistance=draw.Next(Minimum(deed),Maximum(deed)+1);
        bool success=stake>=resistance;
        Health-=stake;
        int killed=0;
        if(success){
            int min=deed==Deed.Bow?1:deed==Deed.Ladders?3:deed==Deed.Cannon?8:4;
            int max=deed==Deed.Bow?3:deed==Deed.Ladders?8:deed==Deed.Cannon?24:12;
            killed=Hit(draw.Next(min,max+1));
            if(Engineering && deed==Deed.Ladders)BrokenLadders=Mathf.Min(LaddersUsed,BrokenLadders+1);
            if(deed==Deed.Ladders||deed==Deed.Breach)PressureRelief+=killed;
        }else if(deed==Deed.Breach)Health=Mathf.Max(0,Health-2);
        if(deed==Deed.Cannon){GunResolved=true;CannonLoss+=killed;}
        switch(deed){
            case Deed.Bow:PersonalHeading=success?"The arrow strikes home":"The shot goes wide";break;
            case Deed.Ladders:PersonalHeading=success?"The ladder falls":"The ladder holds";break;
            case Deed.Cannon:PersonalHeading=success?"The shot breaks their ranks":"The shot falls short";break;
            default:PersonalHeading=success?"The breach party gives ground":Health==0?"The Emperor falls":"The Emperor is wounded";break;
        }
        PersonalLabel=DeedName(deed)+" · stake "+stake;
        PersonalResult=PersonalLabel+" · resistance "+resistance+" · "+(success?"Success":"Failure")+
            "\nEnemy losses "+killed+" · Vitality −"+(before-Health)+
            (success && (deed==Deed.Ladders||deed==Deed.Breach)?" · Pressure −"+killed:"")+
            (guards>GuardsNeeded?" · Guards needed −"+(guards-GuardsNeeded):"");
        Journal.Add(PersonalResult);return true;
    }
    public int Dead=>Attackers-EnemyLeft;
    public int OurDead=>InitialInfantry+InitialArchers+InitialCavalry+InitialGuards-Infantry-Archers-Cavalry-Guards;
    public float VolleyMultiplier=>1+(Shots==0?0:VolleySum/Shots);
    public static float VolleyScore(float position)=>Mathf.Clamp(.25f-Mathf.Max(0,Mathf.Abs(position-.5f)-.14f)/.72f,-.25f,.25f);
    private void FightSeconds(int seconds){int lost=0;for(int i=0;i<seconds;i++){CombatSeconds++;if(Infantry+Archers==0)continue;if((random.Next(2)==0&&Infantry>0)||Archers==0)Infantry--;else Archers--;lost++;}if(lost>0)Journal.Add("Fighting attrition: "+lost+" defenders lost over "+seconds+" simulated seconds.");}
    public void Volley(float score){
        if(Stage!=Phase.Approach||Shots>=3)return;score=Mathf.Clamp(score,-.25f,.25f);VolleySum+=score;Shots++;
        float incoming=0;
        if(Expanded){
            CombatSeconds+=3;
            float exposure=Mathf.Clamp01((.25f+.75f*(1-Wall))*ExposureFactor*Cover);
            incoming=OttomanFormations.All.Select((f,i)=>remaining[i]*f.Ranged).Sum()*exposure*EnemyEffectiveness/3;
        }else FightSeconds(3);
        ArcherAccrued+=ArcherBudget/3f*ShieldFactor*Mathf.Clamp((1+score)*Cover*ArcherFactor,.75f,1.25f)*(InitialArchers==0?0:(float)Archers/InitialArchers);
        int killed=Hit(Mathf.RoundToInt(ArcherAccrued)-ArcherApplied);ArcherApplied+=killed;
        if(Expanded){
            missileAccrued+=incoming;
            int casualties=Mathf.Min(Infantry+Archers,Mathf.Max(0,Mathf.RoundToInt(missileAccrued)-MissileDefenderLoss));
            int bows=Mathf.Min(Archers,Mathf.RoundToInt(casualties*Archers/(float)Mathf.Max(1,Infantry+Archers)));
            Infantry-=casualties-bows;Archers-=bows;MissileDefenderLoss+=casualties;
        }
        Journal.Add("Volley "+Shots+": "+killed+" enemy losses; timing "+score.ToString("+0%;-0%;0%")+".");
    }
    // A close volley trades exposed archers for a stronger shot. Ordinary volleys keep their original budget.
    public void CommandVolley(bool close) {
        if(Stage!=Phase.Approach || Shots>=3 || Archers<=0 || Exposed<=0)return;
        if(close){
            int lost=Mathf.CeilToInt(Archers*.015f);
            Archers-=lost;
            Journal.Add("Close volley: "+lost+" archers lost holding their positions.");
        }
        Volley(close?.25f:0f);
    }
    public bool CanCommandVolley=>Stage==Phase.Approach && Shots<3 && Archers>0 && Exposed>0;
    public void Shelter(float timing) {
        if(Stage!=Phase.Approach||CoverResolved)return;CoverResolved=true;
        // Too early sacrifices firing time; late exposure causes bounded casualties.
        Cover=timing<.45f?.9f:timing>.8f?1.1f:1f;
        int lost=timing>.8f?Mathf.Min(Archers,Mathf.CeilToInt(Archers*.015f)):0;Archers-=lost;BombardmentLoss=lost;
        Journal.Add("Counter-bombardment: "+(lost>0?lost+" archers lost taking cover late.":Cover<1?"early cover; archer output −10%.":"the parapet is cleared before impact."));
    }
    public void Approach(float moat,float fire) {
        if(Stage!=Phase.Approach)return;
        if(Expanded)while(Shots<3)Volley(0);
        float arrows=ArcherBudget*ShieldFactor*Mathf.Clamp(VolleyMultiplier*Cover*ArcherFactor,.75f,1.25f)*(InitialArchers==0?0:(float)Archers/InitialArchers);
        float guns=GunResolved?0:GunBudget*GunFactor;
        int killed=Hit(Mathf.RoundToInt((Shots>0?0:arrows)+guns+fire));ContactBudget=EnemyLeft;ApproachLoss=killed;
        Stage=Phase.Contact;
        if(Engineering)ArrivalPressure=FinalPressure=LivePressure;
        Journal.Add("Final approach: "+killed+" additional enemy losses. Total lost before contact: "+Dead+". "+Exposed+" reach the walls.");
    }
    public void FireGun(float quality) {
        if(Stage!=Phase.Approach||GunResolved)return;GunResolved=true;
        float multiplier=Mathf.Clamp(GunFactor*(1+quality),.75f,1.25f);int killed=Hit(Mathf.RoundToInt(GunBudget*multiplier));
        CannonLoss+=killed;
        Journal.Add("Cannon shot: "+killed+" enemy losses; gun output "+multiplier.ToString("0%")+". This spends the assault's existing gun allocation.");
    }
    public void FireAtScreens(){if(Stage!=Phase.Approach||GunResolved||!ArrowScreens||Cannons<=0||Ammo<=0)return;if(Engineering){ScreensLeft=Mathf.Max(0,ScreensLeft-Cannons*SiegeEngineering.Rules.screensPerGun);ArrowScreens=ScreensLeft>0;}else ArrowScreens=false;GunResolved=true;int killed=Hit(Mathf.RoundToInt(GunBudget*.5f));CannonLoss+=killed;ScreensBroken=!ArrowScreens;Journal.Add($"Our guns strike the mantlets. {killed} attackers fall. "+(ArrowScreens?$"{ScreensLeft} shields remain.":"The ranks are exposed."));}
    public void Sortie(int strength,float exposure) {
        if(Stage!=Phase.Contact||Round>0||SortieResolved)return;SortieResolved=true;if(strength==0){Journal.Add("The gates remain shut. The reserve stays within the walls.");return;}
        int committed=Mathf.Min(Infantry,strength==1?100:300);SortieSent=committed;
        float chance=Mathf.Clamp01(.25f+exposure*.6f+(strength==2?.15f:0));
        int lost=Mathf.Min(Infantry,Mathf.CeilToInt(committed*(.02f+exposure*exposure*.18f)));Infantry-=lost;SortieLoss=lost;
        bool success=committed>0&&random.NextDouble()<chance;
        SortieSucceeded=success;
        if(success){Tower=false;Ram=false;PressureRelief+=12;SortieBonus+=committed*.25f;}
        Journal.Add("Sortie: "+committed+" sent, "+lost+" lost; "+(success?"the siege engine burns. Breach pressure −12.":"the raiders withdraw without destroying the engine."));
    }
    bool JanissariesAdvance=>(!EngineDisrupted || (Tower && Ram)) && (Tower||Ram) && remaining[1]>0 && Exposed*4>=assigned[0]+assigned[1];
    public bool ContactExpected=>Stage==Phase.Contact && EnemyLeft>0 && Round<3 &&
        (Engineering || !Mixed || (Round==2?(contactOpened?reserveJoined:JanissariesAdvance):remaining[0]+(Round==1?remaining[1]:0)>0));
    public void OpenContactRound(){
        if(Stage!=Phase.Contact || Round>=3 || contactOpened || EnemyLeft<=0)return;
        contactOpened=true;
        if(!Engineering && Mixed && Round==1){
            exposedRole=1;
            if(heldShot){
                int killed=Hit(Mathf.Min(remaining[1],Mathf.RoundToInt(GunBudget*GunFactor)));
                CannonLoss+=killed;
                Journal.Add("The guns open on the main body. Balkan losses: "+killed+".");
            }
        }
        if(!Engineering && Mixed && Round==2){
            reserveJoined=JanissariesAdvance;
            if(reserveJoined)exposedRole=2;
            Journal.Add(reserveJoined?"The main body holds a foothold. The Janissaries advance.":"The attack has stalled. The Janissaries withdraw intact.");
        }
    }
    public void Clash()=>Clash(0);
    // Stance lasts one engagement. Existing automated callers use the ordinary defence.
    public void Clash(int stance) {
        float commitment=stance<0?.85f:stance>0?1.15f:1f;
        if(Stage!=Phase.Contact||Round>=3||EnemyLeft<=0)return;
        OpenContactRound();
        if(HasHeldVolley && Round==2)ReleaseVolley(false);
        contactOpened=false;
        if(!Engineering && Mixed && (Exposed==0 || (Round==2 && !reserveJoined))){Round++;return;}
        int defendersBefore=Infantry+Archers+Cavalry;
        FightSeconds(5);
        int engaged=Mathf.Min(EnemyLeft,ContactBudget/3+(Round<ContactBudget%3?1:0));
        float lethality=EnemyLethality;
        if(Expanded){
            lethality=OttomanFormations.All.Select((f,i)=>f.Contact*remaining[i]).Sum()/Mathf.Max(1,EnemyLeft);
            engaged=Mathf.Min(engaged,EnemyLeft);
        }else if(Engineering){
            int foremost=Doctrine==SiegeEngineering.Doctrine.Attrition?Round:Doctrine==SiegeEngineering.Doctrine.Breakthrough?(Round==0?2:1):Doctrine==SiegeEngineering.Doctrine.Probe?0:-1;
            int extra=foremost>=0?remaining[foremost]*3:0;
            lethality=(.10f*(remaining[0]+remaining[1])+.30f*remaining[2]+extra*(foremost==2?.30f:.10f))/Mathf.Max(1,EnemyLeft+extra);
        }else if(Mixed){engaged=remaining[exposedRole];if(reserveJoined)lethality=reserveLethality;}
        float exposure=Mathf.Clamp01((.25f+.75f*(1-Wall)+(Frontline?.05f:0))*ExposureFactor*commitment);
        int loss=Mathf.Min(Infantry+Archers+Cavalry,Mathf.Max(0,Mathf.RoundToInt(engaged*lethality*exposure*EnemyEffectiveness)));
        int before=Infantry+Archers+Cavalry;
        int foot=Mathf.Min(Infantry,Mathf.CeilToInt(loss*.75f));Infantry-=foot;
        int bow=Mathf.Min(Archers,loss-foot);Archers-=bow;int horse=Mathf.Min(Cavalry,Mathf.Max(0,loss-foot-bow));Cavalry-=horse;
        Infantry-=Mathf.Min(Infantry,Mathf.Max(0,loss-foot-bow-horse));
        loss=before-Infantry-Archers-Cavalry;
        float strength=InitialInfantry==0?0:(float)Infantry/InitialInfantry;
        float damage=(FootBudget*FootFactor*strength+CavalryBudget*(InitialCavalry==0?0:(float)Cavalry/InitialCavalry)+SortieBonus)/3f*(Frontline?1.08f:1);
        int personal=Frontline?PersonalBudget/3+(Round<PersonalBudget%3?1:0):0;
        int slain=Hit(Mathf.RoundToInt(damage*commitment)+personal);Round++;
        Clashes.Add((slain,defendersBefore-Infantry-Archers-Cavalry));
        Journal.Add("Contact "+Round+": "+slain+" enemy dead; "+loss+" defenders lost in the clash. "+engaged+" attackers engaged at lethality "+lethality.ToString("0%")+", exposure "+(exposure*100).ToString("0")+"%; "+EnemyLeft+" attackers remain.");
    }
    public void AssignReserve(int left) {
        if(Stage!=Phase.Contact||ReserveAssigned)return;ReserveAssigned=true;Reserve=Mathf.Clamp(left,0,100);
        int match=MainFront==0?Reserve:100-Reserve;
        PressureRelief+=(match-50)*.24f;
        Journal.Add("Reserve: "+Reserve+"% to the gate, "+(100-Reserve)+"% to the curtain. Main effort: "+(MainFront==0?"gate":"curtain")+". Pressure adjustment "+((50-match)*.24f).ToString("+0;-0;0")+".");
    }
    float EffectivePressure=>EnemyEffectiveness*(SiegeEngineering.Rules.approachShare*ArrivalPressure+(1-SiegeEngineering.Rules.approachShare)*LivePressure);
    public int GuardsNeeded=>Exposed<=0?0:Mathf.Max(0,Mathf.CeilToInt(Breach-PressureRelief+(Engineering?EffectivePressure:0)));
    public void Emergency(bool reckless) {
        if(Stage!=Phase.Contact||EmergencyResolved||Health<=0)return;EmergencyResolved=true;
        int damage=reckless?random.Next(15,41):random.Next(3,11);
        damage=Mathf.Min(damage, reckless?Health:Health-1);Health-=damage;
        if(reckless)PressureRelief+=8;
        Journal.Add(reckless?"You lead the countercharge: vitality −"+damage+", pressure −8. This was a potentially fatal choice.":"The guard escorts you out: vitality −"+damage+". You survive.");
    }
    public void CompleteDuel(bool won,int wounds) {
        if(Stage!=Phase.Contact||EmergencyResolved||Health<=0)return;EmergencyResolved=true;
        int loss=Mathf.Min(Health-1,Mathf.Clamp(wounds,0,20));Health-=loss;if(won)PressureRelief+=8;
        Journal.Add("Personal duel: "+(won?"passage held":"guard intervened")+", vitality lost "+loss+".");
    }
    public CoastalLanding Landing;
    public void LeaveCoast(){
        if(Finished||Landing==null||Health>0&&!CoastalLanding.CanFallBack)return;
        Held=false;
        Stage=Phase.Aftermath;
        Result=Health==0?"The Emperor fell at the waterfront.":"The garrison withdraws to the next line.";
        Outcome=new AssaultResult(this);
        Resolved?.Invoke(this);
    }
    public void Resolve(bool deploy) {
        if(Finished || (EnemyLeft>0 && (Stage!=Phase.Contact || Round<3)))return;
        int needed=GuardsNeeded;if(needed>0&&deploy&&Guards<needed)return;
        Held=needed==0||deploy;
        GuardDemand=needed;if(Engineering)FinalPressure=EnemyLeft==0?0:EffectivePressure;
        if(needed>0&&deploy){Guards-=needed;int kills=Hit(Mathf.RoundToInt(needed*GuardPower));BreachEnemyLoss=kills;Journal.Add("Guard holds the breach: "+needed+" guards lost; "+kills+" attackers killed.");}
        if(Engineering)RetreatEquipment();
        Stage=Phase.Aftermath;Result=Health<=0?"The Emperor falls at the breach.":Held?"The assault is repulsed. The siege continues.":"This defensive line is abandoned. The siege continues if another line remains.";
        Journal.Add(Result+" Surviving attackers withdraw: "+EnemyLeft+".");
        if(!Engineering && Mixed){Result+="\n"+(reserveJoined?"The Janissary reserve joined the assault.":"The Janissary reserve withdrew intact.");Journal.Add(LossReport);}
        Outcome=new AssaultResult(this);
        Resolved?.Invoke(this);
    }
}
