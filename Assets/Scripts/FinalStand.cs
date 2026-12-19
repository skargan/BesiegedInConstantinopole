using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Stages 1–3 and result IDs 4–6 remain compatible with existing checkpoints.
public static class FinalStand
{
    const string Prefix="iFinalStand";
    static int Read(string key)=>DailyLifeEvents.I(Prefix+key);
    static void Write(string key,int value)=>VariableSingleton.SetInt(Prefix+key,value);
    static int I(string key)=>DailyLifeEvents.I(key);
    static int Ready(int u)=>Math.Max(0,I(MedicalRecovery.Units[u]));
    static int Wounded(int u)=>MedicalRecovery.CountFor(MedicalRecovery.Units[u]);
    public static int Stage=>Read("Stage");
    public static bool Active=>Stage>=1&&Stage<=3;
    public static bool Won=>Stage==5||Stage==6;
    public static int Mode=>Read("Mode"); // 0 battle, 1 civil, 2 confidant, 3 report, 4 exchange, 5 Sultan, 6 succession, 7 opening stance
    public static int Screen=>Stage*10+Mode+100*Read("Round");
    public static string Condition(int level)=>new[]{"Untouched","Damaged","Ravaged","Ruined","Razed"}[Mathf.Clamp(level,0,4)];
    static int Damage=>Read("Damage");
    static bool Church=>Read("Church")>0;
    static bool FortifiedChurch=>Church||Read("FortifiedChurch")>0;
    static int Commander=>DailyLifeEvents.I("iCommander",-1);
    static int Fleet=>Math.Max(0,I("iShips"));
    static int Fit=>Enumerable.Range(0,4).Sum(Ready);
    static int Civilians=>Math.Max(0,I("iPopulation")-RecruitmentLogistics.Serving-Ready(3)-MedicalRecovery.Total-RecruitmentLogistics.Queued-RagusaDiplomacy.PeopleAbroad);
    static int Rally=>Math.Min(5000,Civilians/20);
    static int GateLoss=>(Fit+9)/10;
    static readonly int[] Courtiers={0,1,2,3,4,5,6,7,200,203};
    static readonly int[] Reports={0,1,3,4,5};
    static readonly string[] Titles={"","Through the Breach","The Agony of the City","The Last Emperor","Constantinople Has Fallen","The City Lives. The Emperor Has Fallen.","The Emperor Holds Constantinople","The Emperor in Exile"};
    static readonly string[] Art={"","breach","reserve","standard","fallen","mourning","endures","fallen"};
    public static string Artwork=>"stand-"+Art[Stage];
    public static string Title=>Mode==7?"Where will you stand?":Mode==6?"The standard passes":Mode==5?"The Sultan’s Hour":
        Mode==4?(Read("Round")==0?"Where will you stand?":RoundTitles[(Read("Round")-1)%RoundTitles.Length]):Mode==1?(Stage==1?"The Bells of Constantinople":"What Can Still Be Saved?"):
        Mode==2?"Who will stay behind?":Mode==3?GardenConversations.Name(Read("Report")-1):Titles[Stage];
    public static string Chapter=>Mode==7?"The Last Days of Rome · Opening engagement":Mode>=4?"The Last Emperor · Exchange "+(Read("Round")+(Mode==4?1:0)):Mode==3?"A last dispatch":"The Last Days of Rome · "+(Stage*2-1+(Mode==1?1:0))+" of 5";
    public static void Reset(){
        foreach(string key in new[]{"Stage","Seed","Lost","EnemyLost","Escaped","EmperorDead","SultanDead","Routed","LastWave","LastOwn","LastEnemy","Mode","Damage","FireDead","Church","FortifiedChurch","Sailed","Crews","Citizens","Rallied","Secrets","Relics","Charts","Cross","Fire","Gate","Report","Flight","Decoy","Consent","Docks","Version","Refuge","Archive","Led","Legacy","Round","Stance","Successor","Crisis","Initial","AfterDeath","DiedInLine"})
            Write(key,0);
        foreach(int id in Courtiers)Write("Fate"+id,0);
        for(int i=0;i<10;i++)Write("Third"+i,0);
    }
    static void Snapshot(){
        int carry=0;
        for(int i=0;i<10;i++){
            int n=OttomanFormations.Count(i);
            Write("Third"+i,(n+carry)/3);
            carry=(n+carry)%3;
        }
        Write("Version",1);Write("Initial",OttomanFormations.Counts().Take(10).Sum());
    }
    static int WaveCount(int i){
        int n=OttomanFormations.Count(i);
        if(Stage==3)return n;
        if(Read("Version")==0)return (n+3-Stage)/(4-Stage);
        return Math.Min(n,Read("Third"+i));
    }
    static int Incoming=>Enumerable.Range(0,10).Sum(WaveCount);
    public static void Begin(){
        if(Stage!=0)return;
        Write("Seed",UnityEngine.Random.Range(1,int.MaxValue));
        Write("Stage",1);Snapshot();
        if(VariableSingleton.GetFloatVariable("fHealth")<=0)Finish(false);
        else if(Enumerable.Range(0,10).Sum(OttomanFormations.Count)==0)Finish(true);
    }
    static void Die(){
        Write("EmperorDead",1);
        VariableSingleton.ChangePercentFloat("fHealth",-1f);
    }
    static void Finish(bool win){
        if(!win){Die();Write("Damage",Math.Max(Damage,1));}
        Write("Mode",0);Write("Stage",win?(Read("EmperorDead")==1?5:6):4);
    }
    static bool Present(int id)=>Read("Fate"+id)==0&&GardenConversations.Available(id);
    static bool Warrior(int id)=>id==0||id==1||id==3||id==200;
    static string Name(int id)=>GardenConversations.Name(id);
    static string GateLine(int id){
        switch(id){
            case 0:return "“I had rather hoped, Majesty, that when all this was over, you might come and see Chios. Go on, then. I shall see what can be done.”";
            case 1:return "“When you hear the bells at the harbour, you will know that I kept my word.”";
            case 3:return "“My cousin has waited a long time to enter this City. Let him wait a little longer.”";
            default:return "“I have stood behind you all these years. Let me stand in front of you once.”";
        }
    }
    static void Retire(int id,bool died){
        Write("Fate"+id,died?2:1);
        if(id==Commander)VariableSingleton.SetInt("iCommander",-1);
        if(id==200)VariableSingleton.SetInt("iKjoldState",died?3:2);
        else if(id>=0&&id<8){
            VariableSingleton.ChangeBool(CourtRoster.Keys[id],false);
            VariableSingleton.SetInt("iCourtState"+id,died?3:2);
        }
    }
    static string ReportText(int id){
        if(Read("Gate")==id+1)return GateLine(id)+"\n\nThe gate holds long enough. None of the detachment return.";
        switch(id){
            case 0:return "The litter comes back empty. At the gate you see him, one hand pressed to his side, calling the men of Chios by name. When the line at last gives way, Giustiniani is still at its head. He falls there.";
            case 1:return "The galley has come back. There is scarcely a hand’s breadth between her lowest oars and the water. Diedo waits until the last child is aboard before he gives the order to sail.";
            case 3:return "A herald calls on the men of Osman to recognise their prince. For a moment two sultans have an army. When the banners part, Orhan lies beneath his own standard.";
            case 4:return "His last dispatch contains no plea for aid. It is a list of names, with the ships upon which the children sailed. George Sphrantzes goes with them. He will live to finish the chronicle.";
            default:return "From one far tower, the Tower of Isaac Angelos, a cannon is still firing, long after the tower has been surrounded. You knew that was where Orban and his gunsmiths had holed up, where they had chosen to make their last stand.\n\nThey keep firing for a time, killing hundreds of Turks in the process. But eventually the firing stops. They must have run out of gunpowder or ammunition. The only sounds you can hear in the distance are the loud, triumphant cheering of the Turks and the crash of a hammer as they try to break into the tower.\n\nThen, suddenly, there is a tremendous boom.\n\nOrban was not out of gunpowder. He had decided to go out with a blast. Before your eyes, the tower turns into a pillar of flame and dust and flying shrapnel that cuts down every man in a turban within a quarter of a mile.\n\nThe last of the great gunsmiths went out with a bang.";
        }
    }
    public static string Description {
        get {
            if(!Active)return Epilogue();
            if(Mode==7)return "Your officers await your order. How far forward will you stand?";
            if(Mode>=4)return FinalText();
            if(Mode==3)return ReportText(Read("Report")-1);
            if(Mode==2)return "Someone must keep the standard flying. If they agree, you have a 50% chance of reaching the docks. Otherwise, 10%. Failure means death. Your command ends here.";
            if(Mode==1)return (Stage==1?"Priests, magistrates and frightened officers demand an order. The bells have not stopped ringing. There is time for one decision.":"The clerk carries a bundle of keys. For nearly eleven centuries men have entrusted such keys to the Emperors of Constantinople. What shall he save?")+"\n\nCity · "+Condition(Damage)+"   Ships · "+Fleet;
            string line=Stage==1?"Men are running down the Mese, the great avenue. A rider forces his way through the crowd. “Basileus! They are inside the City.”":
                Church?"Beneath the dome of the Holy Wisdom, a priest continues the Divine Liturgy. The first blows fall against the doors.":
                Stage==2?"Smoke rises from the lower quarters. Behind the first banners come fresh ranks of soldiers.":"The survivors of the earlier attacks have returned. The last imperial standard rises above the square.";
            return line+"\n\n"+Incoming.ToString("N0")+" attackers · "+Fit.ToString("N0")+" fit defenders · "+Enumerable.Range(0,4).Sum(Wounded)+" wounded";
        }
    }
    public static int Options=>Mode==4||Mode==7?4:Mode==2?Courtiers.Length+1:Mode==1?7:3;
    public static string Order(int choice){
        if(!Active||choice<0||choice>=Options)return null;
        if(Mode==5||Mode==6)return choice==0?"Continue":null;
        if(Mode==4||Mode==7){
            if(Read("EmperorDead")!=0)return choice==0?"The guard fights on":null;
            return Orders[Read("Round")%3,choice]+(choice==0?" · No personal risk":" · +"+choice*10+"% defence · "+choice*15+"% risk of death");
        }
        if(Mode==3)return choice==0?"Continue":null;
        if(Mode==2){
            if(choice==0)return "Return to the battle";
            int id=Courtiers[choice-1];
            return Present(id)?Name(id)+(id==200?" · will stay":""):null;
        }
        if(Mode==1){
            switch(choice){
                case 0:return !Church?"Fortify Hagia Sophia · shelter behind its doors":null;
                case 1:return Fleet>0&&Read("Sailed")==0&&Read("Crews")==0?"Evacuate the people, books and icons":null;
                case 2:return Fleet>0&&Read("Sailed")==0?"Bring "+(Fleet*SpecialistPersonnel.ShipCrew)+" crew ashore · give up escape":null;
                case 3:return Rally>0&&Read("Rallied")==0&&(I("iFocus")==1||I("iFocus")==3)?"Rally "+Rally.ToString("N0")+" citizens · half infantry strength":null;
                case 4:return Stage==2?"Destroy the laboratories and Greek Fire":null;
                case 5:return Stage==2&&Fleet>0?"Send the imperial treasures to Rome":null;
                case 6:return "Leave the orders unchanged";
            }
        }
        if(Stage==3){
            if(choice==0)return Church?"Stand beneath the dome":"Defend the imperial square";
            if(choice==1)return Church?"Leave the church and hold the square":null;
            return Fleet>0&&Civilians>0?"Hold the docks for one last voyage":null;
        }
        if(choice==0)return Stage==1?"Lead the counterattack":Church?"Hold the doors of the Great Church":"With me. We shall hold the streets";

        if(choice==2)return Fleet>0&&Courtiers.Any(Present)?"Flee to the harbour · choose a confidant":null;
        if(Stage==2)return "Burn the lower city · ruin the City, defer this wave";
        return Warrior(Commander)&&Present(Commander)&&Fit>0?Name(Commander)+" and "+GateLoss+" defenders die holding the gate":null;
    }
    static void Evacuate(int capacity){
        int n=Math.Min(Civilians,capacity);
        PopulationAccounting.Add(-n);Write("Escaped",Read("Escaped")+n);
    }
    static void Civil(int choice){
        switch(choice){
            case 0:Write("FortifiedChurch",1);Write("Church",1);break;
            case 1:Write("Sailed",1);Evacuate(Fleet*100);Write("Archive",1);break;
            case 2:
                int crews=Fleet*SpecialistPersonnel.ShipCrew;
                Write("Crews",crews);
                VariableSingleton.SetInt("iShips",0);
                VariableSingleton.ChangeInt("iInfantry",crews);break;
            case 3:
                int n=Rally;Write("Rallied",n);Write("Citizens",n);
                VariableSingleton.ChangeInt("iInfantry",n);break;
            case 4:
                Write("Secrets",1);VariableSingleton.SetInt("iSecrets",0);
                VariableSingleton.ChangeBool("bTechGreekFire",false);break;
            case 5:
                Write("Relics",1);
                Write("Charts",I("iAtlantisMaps")>0?1:0);
                Write("Cross",I("iTrueCross")>0?1:0);
                VariableSingleton.ChangeInt("iShips",-1);break;
        }
        Write("Stage",Stage+1);Write("Mode",0);
    }
    static int EnemyLosses(int[] available,int wanted){
        int[] losses=OttomanFormations.Allocate(wanted,available,available.Select(n=>(double)n).ToArray());
        for(int i=0;i<losses.Length;i++)if(losses[i]>0)OttomanFormations.CombatLoss(i,losses[i]);
        int n=losses.Sum();Write("EnemyLost",Read("EnemyLost")+n);return n;
    }
    static int OurLosses(int count,double patientRate){
        var ready=Enumerable.Range(0,4).Select(Ready).ToArray();
        var losses=OttomanFormations.Allocate(count,ready,ready.Select(n=>(double)n).ToArray());
        int n=0;
        for(int i=0;i<4;i++){
            int patients=(int)Math.Round(Wounded(i)*patientRate);
            if(i==0&&ready[0]>0)Write("Citizens",(int)Math.Round(Read("Citizens")*(1-losses[i]/(double)ready[0])));
            if(losses[i]>0)VariableSingleton.ChangeInt(MedicalRecovery.Units[i],-losses[i]);
            if(patients>0)MedicalRecovery.RemoveFinalBattleLosses(i,patients);
            n+=losses[i]+patients;
        }
        Write("Lost",Read("Lost")+n);return n;
    }
    static double Power(){
        double power=0;
        for(int u=0;u<4;u++){
            double quality=u==3?UnityEngine.Object.FindObjectOfType<AssaultSystem>(true).GuardLethality:TroopTraining.Lethality(u);
            power+=(Ready(u)+Wounded(u)*.5-(u==0?Read("Citizens")*.5:0))*quality;
        }
        return power*(.85+.3*VariableSingleton.GetFloatVariable("fTroopRep"))*(1+CourtRoster.Bonus(0,.05f,.15f));
    }
    static void Dispatch(int id){
        Write("Report",id+1);Write("Mode",3);
        DecisionJournal.Record("last-rome-"+id,Name(id),ReportText(id));
    }
    static void AfterBattle(System.Random rng){
        Write("Mode",1);
        var eligible=Reports.Where(id=>Present(id)&&
            (id!=5||I("iCannons")>0&&I("iAmmunition")>0)&&
            ((id!=1&&id!=4)||Fleet>1&&Civilians>0)).ToArray();
        if(eligible.Length==0)return;
        int who=eligible[rng.Next(eligible.Length)];
        if(rng.Next(100)>=Mathf.Clamp(DailyLifeEvents.I("iLoyalty"+who,50),15,95))return;
        if(who==1||who==4){
            Evacuate(Math.Min(who==1?300:100,(Fleet-1)*100));
            VariableSingleton.ChangeInt("iShips",-Math.Min(Fleet-1,who==1?3:1));
        }else{
            int losses=who==0?rng.Next(250,401):who==3?rng.Next(150,251):rng.Next(350,551);
            // Remove losses from the previously committed survivors first.
            var committed=Enumerable.Range(0,10).Select(i=>Math.Max(0,OttomanFormations.Count(i)-(3-Stage)*Read("Third"+i))).ToArray();
            int left=losses-EnemyLosses(committed,losses);
            if(left>0)EnemyLosses(OttomanFormations.Counts().Take(10).ToArray(),left);
        }
        Retire(who,who!=1&&who!=4);Dispatch(who);
    }
    static void Flee(int id,System.Random rng){
        bool agreed=id==200||rng.Next(100)<DailyLifeEvents.I("iLoyalty"+id,50);
        Write("Decoy",id+1);Write("Consent",agreed?1:0);Write("Flight",1);
        if(agreed)Retire(id,false);
        Write("Damage",Math.Max(Damage,1));
        if(rng.Next(100)<(agreed?50:10)){
            Write("Mode",0);Write("Stage",7);
        }else Finish(false);
    }
    public static bool Resolve(int wave,int choice){
        if(!Active||Stage!=wave||Order(choice)==null)return false;
        int mode=Mode;
        var rng=new System.Random(unchecked(Read("Seed")+wave*7919+mode*1877));
        if(mode==6){AfterDeath();return true;}
        if(mode==5){
            if(Read("Crisis")==1){Write("Mode",4);OttomanDirector.ChangeMorale(15);}
            else Rout();
            return true;
        }
        if(mode==7)
        {
            Write("Mode",0);
            FightOpeningWave(wave,Read("EmperorDead")==0?choice:0,rng);
            return true;
        }
        if(mode==4){Exchange(choice);return true;}
        if(mode==3){Write("Mode",1);return true;}
        if(mode==2){if(choice==0)Write("Mode",0);else Flee(Courtiers[choice-1],rng);return true;}
        if(mode==1){Civil(choice);return true;}
        if(wave<3&&choice==2){Write("Mode",2);return true;}
        Write("LastWave",wave);
        var enemies=Enumerable.Range(0,10).Select(WaveCount).ToArray();
        if(wave==1&&choice==1){
            int id=Commander,n=GateLoss;
            Write("Gate",id+1);Write("Damage",Math.Max(Damage,1));
            Write("LastOwn",OurLosses(n,0));
            Write("LastEnemy",EnemyLosses(enemies,n));
            Retire(id,true);Dispatch(id);return true;
        }
        if(wave==2&&choice==1){
            Write("Fire",1);Write("Damage",Math.Max(Damage,3));
            int victims=Civilians/10;
            PopulationAccounting.Add(-victims);Write("FireDead",victims);
            Write("LastOwn",0);Write("LastEnemy",0);
            AfterBattle(rng);return true;
        }
        if(wave==3){
            if(choice!=0){
                if(Church)Write("FortifiedChurch",1);
                Write("Church",0);
                if(choice==2){Write("Docks",1);Evacuate(Fleet*100);}
            }
            if(Church)Write("Damage",Math.Min(4,Damage+1));
            if(Read("Initial")==0)Write("Initial",Incoming+Read("EnemyLost"));
            Write("Mode",4);return true;
        }
        Write("Mode",7);
        return true;
    }

    static void FightOpeningWave(int wave,int stance,System.Random rng)
    {
        var enemies=Enumerable.Range(0,10).Select(WaveCount).ToArray();
        if(Read("EmperorDead")==0)Write("Stance",stance);
        else stance=Read("Stance");
        if(stance>0)Write("Led",1);
        bool fatal=stance>0 && Read("EmperorDead")==0 && rng.Next(100)<stance*15;
        if(Church||wave==1)Write("Damage",Math.Min(4,Damage+1));
        double attack=0;
        for(int i=0;i<10;i++){
            var f=OttomanFormations.All[i];
            attack+=enemies[i]*(f.Contact*(Church?1:2)+f.Ranged);
        }
        attack*=OttomanDirector.AssaultEffectiveness;
        double power=Power()*(1+.1*stance);
        if(TechnologySystem.Has("GreekFire"))power*=1.05;
        double effective=power*(.90+.20*rng.NextDouble());
        bool held=attack==0||effective>=attack;
        // Survivors of these two waves return during the final exchanges.
        double pressure=attack/Math.Max(1,effective);
        double loss=held?Math.Min(.85,.38*pressure):1;
        double killed=attack==0?0:Math.Min(.85,.38*effective/attack);
        Write("LastEnemy",EnemyLosses(enemies,(int)Math.Round(enemies.Sum()*killed)));
        Write("LastOwn",OurLosses((int)Math.Round(Fit*loss),loss));
        if(fatal)
        {
            Die();Write("DiedInLine",1);
            int heir=Courtiers.Where(Present).OrderByDescending(x=>x==200?100:DailyLifeEvents.I("iLoyalty"+x,50)).DefaultIfEmpty(-1).First();
            Write("Successor",heir+1);
        }
        if(!held)Finish(false);else AfterBattle(rng);
    }

    static readonly string[] RoundTitles={"Thousands more are coming","The bells","The silence of the drums","No reserves remain","The purple"};
    static readonly string[] ReportsOfBattle={
        "Behind the broken ranks fresh standards come into view. The men close the gaps.",
        "A bell begins to ring. Another answers it. You had thought there was nobody left to ring them.",
        "The drums fall silent. A wounded man begins to laugh. “I believe they are as frightened as we are.”",
        "A messenger asks for the reserves. The captain points to the men beside him.",
        "The soldiers have forgotten the titles of their sovereign. They call out a single name. Constantine."
    };
    static readonly string[,] Orders={
        {"Direct the reserves","Bring me my bow","Make room in the front rank","Men of Rome, follow me!"},
        {"Command from the rear","I shall stand with the archers","Close the line around me","Once more into the breach, Romans!"},
        {"Send my orders down the line","My bow, once more","I shall take his place in the line","With me, sons of Rome!"}
    };
    static string Heir=>Read("Successor")==0?"The senior captain":Name(Read("Successor")-1);
    static string SultanFate=>Read("Crisis")==1?"Mehmed has come among his men. The drums resume. He stakes his throne on one last advance.":
        Read("Crisis")==2?"Men are fighting behind the Ottoman lines. A rider comes forward carrying a bloodstained cloth. Mehmed is dead, struck down by rivals in his own camp.":
        "Mehmed sits before a map of the City, his fingers on the little painted dome. At sunset he orders the withdrawal. His dream of Rome ends here.";
    static string FinalText(){
        int n=Read("Round");
        string lead=Mode==6?"The Emperor falls. "+Heir+" takes the standard. The last order stands for the rest of the battle. Defence +"+Read("Stance")*10+"%.":
            Mode==5?SultanFate:n==0?"A young officer offers you his shield. “Where shall we tell the men to look for you, Majesty?”\nChoose again each exchange. If you fall, your successor keeps your last bonus.":
            ReportsOfBattle[(n-1)%ReportsOfBattle.Length];
        return lead+"\n\n"+(Church?"Hagia Sophia":Read("Docks")>0?"The docks":"Imperial square")+" · "+Incoming.ToString("N0")+" attackers · "+Fit.ToString("N0")+" defenders"+
            (n==0?"":"\nLast exchange · "+Read("LastOwn").ToString("N0")+" Romans lost · "+Read("LastEnemy").ToString("N0")+" Ottomans lost");
    }
    static void Rout(){Write("Routed",Incoming);Finish(true);}
    static void AfterDeath(){
        if(Fit<=0){Finish(false);return;}
        if(Incoming==0||Read("AfterDeath")==2){Rout();return;}
        Write("Mode",Read("AfterDeath")==1?5:4);
    }
    static void Exchange(int choice){
        int n=Read("Round")+1;
        var rng=new System.Random(unchecked(Read("Seed")+n*104729+37));
        int[] enemies=Enumerable.Range(0,10).Select(WaveCount).ToArray();
        int strength=enemies.Sum(),ours=Fit;
        if(ours==0){Finish(false);return;}
        if(strength==0){Rout();return;}
        Write("Round",n);
        bool alive=Read("EmperorDead")==0;
        if(alive)Write("Stance",choice);
        int stance=Read("Stance");
        bool fatal=alive&&rng.Next(100)<stance*15;
        if(stance>0)Write("Led",1);
        double attack=0;
        for(int i=0;i<enemies.Length;i++){
            var f=OttomanFormations.All[i];
            attack+=enemies[i]*(f.Contact*(Church?1:2)+f.Ranged);
        }
        bool surge=Read("Crisis")==1;
        attack*=OttomanDirector.AssaultEffectiveness*(surge?1.25:1);
        double power=Power()*(1+.1*stance)*(TechnologySystem.Has("GreekFire")?1.05:1)*(.90+.20*rng.NextDouble());
        // Both armies strike from the same opening state. Escalating fatigue guarantees termination.
        double pressure=attack/Math.Max(1,power);
        double pace=.15+.035*(n-1);
        double loss=Math.Min(1,pace*pressure);
        int enemyLoss=Math.Max(1,(int)Math.Round(strength*Math.Min(.55,pace/Math.Max(.01,pressure))));
        Write("LastEnemy",EnemyLosses(enemies,enemyLoss));
        Write("LastOwn",OurLosses(Math.Max(1,(int)Math.Round(ours*loss)),loss));
        int remaining=Incoming;
        int initial=Math.Max(1,Read("Initial"));
        bool crisis=Read("Crisis")==0&&remaining>0&&Fit>0&&(remaining*4<=initial||
            (remaining*5<=initial*2&&rng.Next(100)<Mathf.Clamp(115-OttomanDirector.Morale,15,95)));
        if(crisis){
            Write("Crisis",rng.Next(1,4));
            if(Read("Crisis")==2)Write("SultanDead",1);
            DecisionJournal.Record("last-sultan","The Sultan’s Hour",SultanFate);
        }
        // A repulsed personal surge ends the siege. Otherwise the Sultan stays until one army breaks.
        if(surge)Write("Crisis",4);
        int next=crisis?1:surge&&power>=attack?2:0;
        if(fatal){
            Die();Write("DiedInLine",1);
            int id=Courtiers.Where(Present).OrderByDescending(x=>x==200?100:DailyLifeEvents.I("iLoyalty"+x,50)).DefaultIfEmpty(-1).First();
            Write("Successor",id+1);Write("AfterDeath",next);Write("Mode",6);
            DecisionJournal.Record("last-succession","The standard passes",Heir+" took command after the Emperor fell.");
            return;
        }
        Write("AfterDeath",next);AfterDeath();
    }
    // Retrospective scenes belong to a fallen City. Never spend resources or roll
    // fresh outcomes while displaying an ending or loading a terminal save.
    static void LastWitnesses(List<string> lines){
        if(Stage!=4||Read("Flight")!=0||Read("LastWave")==0)return;
        if(Read("Sailed")>0&&Read("Escaped")>0&&Present(2)&&I("iMoney")>0){
            lines.Add("Loukas Notaras · The Last Account\n\nThey find the Megas Doux in the imperial treasury, surrounded by open chests and frightened clerks.\n\nFor the first time in living memory, Loukas Notaras is giving money away without demanding a receipt.\n\nA captain protests that there is scarcely enough silver left to ransom the imperial household.\n\n“The imperial household,” says Notaras, “presently numbers a hundred thousand souls.”\n\nThe last ships depart with their passengers paid for. When the Turks enter the treasury, they find the Megas Doux seated behind his desk.\n\nBefore him lies the final account of the Roman Empire.\n\nBalance remaining. Nothing.\n\nBy nightfall, the Megas Doux has settled his own last account in blood.");
        }
        if(Read("LastWave")>=2&&Present(6)){
            lines.Add("Johannes Grant · The Measure of a Man\n\nThroughout the siege, whenever the Emperor asked Johannes Grant how long a particular section of the walls might hold, the Scotsman would produce a little book, consult several columns of figures and invariably ask for more materials.\n\nThis morning, for the first time, he asks for nothing.\n\n“How long, Johannes?”\n\nThe engineer looks towards the smoke rising above the rooftops.\n\n“How long do you require?”\n\n“An hour.”\n\nGrant closes his little book.\n\n“Then you shall have an hour.”\n\nTwo hours pass before the last messenger returns from his position. The Scotsman is dead. Of the men who remained with him, scarcely a dozen have survived.\n\nThe messenger carries Grant’s little book. On its final page, beneath some unfinished calculations, the engineer has written a single sentence.\n\nThe estimate proved somewhat conservative.");
        }
        if(FortifiedChurch&&Present(7)){
            lines.Add("Cardinal Isidore · That They All May Be One\n\nThe Cardinal has taken off his scarlet robes. He gives them to a wounded priest who is shivering upon the marble floor.\n\nBeneath the immense dome of the Holy Wisdom, Greeks and Latins kneel together. Men who only yesterday would sooner have died than received Communion from one another have shared the same chalice this morning.\n\nA young Greek deacon asks whether they are to say the Creed in Latin or in Greek.\n\nIsidore looks towards the great bronze doors, which are beginning to give way.\n\n“My son, I believe that question has troubled us long enough.”\n\nHe begins the Creed in Greek.\n\nThe congregation answers.\n\nThe doors burst open. Isidore turns to face them. His voice carries to the furthest gallery.\n\n“And I believe in one holy, catholic and apostolic Church.”");
        }
        if(Present(GardenConversations.Kjold)){
            lines.Add("Kjeld Haraldsson · The Last Varangian\n\nThe Emperor’s standard has fallen three times.\n\nThree times Kjeld has raised it.\n\nOn the fourth occasion there is nobody left to help him. He tears the standard from its broken staff and winds it about his shoulders.\n\nSomeone calls to him in Greek that the Emperor is gone.\n\n“I know.”\n\nSomeone else calls that the Roman Empire has fallen.\n\nKjeld looks down at the eagle upon his breast.\n\n“Not quite.”\n\nThe afternoon shadows have reached the square when a company of Janissaries comes upon the enormous Northman. They draw their blades and slowly encircle him.\n\nKjeld laughs. There is something in that great voice of the berserkers of the North, and in the two quiet words that follow, all the iron of the Roman legions.\n\n“Stand fast.”\n\nHe goes forward, axe in hand. For one last moment the wind fills the imperial standard and the double-headed eagle spreads its wings.\n\nMany years later, an old man who had been a Janissary in his youth would sometimes speak of the giant who took his left arm. At this point in the telling he would lay his hand upon the stump and fall silent.\n\nOnce, his grandson asked him to whom the giant had given the order.\n\n“That,” the old man said, “is what I have been wondering all these years. He was quite alone.”");
        }
        if(Present(ChurchCourt.Gennadios)){
            lines.Add("Gennadios Scholarios · The Last Roman\n\nThey bring him before Mehmed in chains.\n\nThe Sultan asks whether the Empire of the Romans is dead.\n\n“There is no Emperor,” Gennadios says at last.\n\n“That was not my question.”\n\n“No, Your Majesty. It was not.”\n\nMonths later, with the assent of Mehmed, Sultan of the Ottomans, Gennadios Scholarios is enthroned as Ecumenical Patriarch of Constantinople. He takes up the pastoral staff in a city whose Emperor is dead.\n\nIn the years that follow, beneath the shadow of the crescent, Gennadios devotes what strength remains to him to gathering the scattered clergy, finding churches for their congregations and keeping the faith of the Romans alive.\n\nA child is baptised. A marriage is celebrated. An old woman is buried beside her husband.\n\nIn a little school adjoining a church, a boy struggles through his first lines of Homer.\n\nYears later, when that boy is asked what manner of man he is, he answers without hesitation.\n\n“Rhōmaîos.”\n\nA Roman.\n\nThe Empire has ended. The Romans have not.");
        }
    }
    public static IReadOnlyList<string> WitnessScenes()
    {
        var scenes=new List<string>();
        LastWitnesses(scenes);
        return scenes;
    }
    public static string Reckoning(bool won){
        var paragraphs=new List<string>();
        int surrender=I("iSurrenderEnding");
        bool taken=Stage==4&&Read("Flight")==0 || surrender==1;
        string rule=won?"Roman rule endures":taken?"Under Ottoman rule":I("iDeposed")>0?"Roman rule under Giovanni":Stage==7?"The Emperor has gone into exile":"Control unresolved at the end of the reign";
        paragraphs.Add("The City  ·  "+rule+"  ·  "+Condition(Damage));
        if(surrender==0){
            if(won){
                paragraphs.Add(Damage>=4?"A Crown of Ashes\nThe bells proclaim deliverance. In the lower quarters the survivors mark the streets with stones, so that each family may find the place where its house stood.":
                    Stage>=4?"The Miracle of the Last Day\nThe men who defended the City come home by twos and threes. At every door a lamp is left burning for those still missing.":
                    "The Unconquered City\nThe watchmen stayed at their posts until the last of the Sultan’s standards vanished from the hills.");
            }
            if(!won&&!taken){
                paragraphs.Add(Stage==7?"The imperial household  ·  The court dispersed. Those who found passage took their seals with them, but no orders came back from the ship.":
                    I("iDeposed")>0?"The court  ·  Giovanni held the throne. The garrison answered to a new Emperor.":
                    VariableSingleton.GetFloatVariable("fPeopleRep")<=0?"The inhabitants  ·  "+(I("iHungerDays")>0?"The crowds came from the bread queues. The watch let them through.":"When the palace sent for the people, they came demanding a new ruler."):
                    "The court  ·  The last dispatches bore the old imperial seal. The next orders would have to come from another hand.");
            }
            if(taken){
                paragraphs.Add("The inhabitants  ·  "+(Read("Escaped")>0?"The ships carried some to safety. Those left behind faced the uncertainty of conquest.":"Those still within the walls were left to the mercy of the conquerors."));
                paragraphs.Add("The garrison  ·  The imperial companies ceased to exist. Their last muster rolls were never completed.");
                paragraphs.Add("The household and nobility  ·  Those who had no passage out sought protection where they could. Office and birth no longer guaranteed it.");
                paragraphs.Add("Worship  ·  The imperial liturgy fell silent. In private houses the faithful still gathered to pray.");
            }else if(won){
                paragraphs.Add("The inhabitants  ·  "+I("iPopulation").ToString("N0")+" souls remained on the City’s rolls. "+
                    (Read("Escaped")>0?"The harbour filled with families waiting for news of the ships.":"Families returned to the streets to search for those who had defended them."));
                paragraphs.Add(Read("EmperorDead")>0?"The imperial household  ·  The court went into mourning. The nobles were summoned to acclaim a successor.":
                    "The imperial household  ·  Constantine kept the throne. "+(VariableSingleton.GetFloatVariable("fNobleRep")<.35f?"Few of the great houses came to offer their congratulations.":"The great houses renewed their oaths."));
                paragraphs.Add("The garrison  ·  "+Fit.ToString("N0")+" fit defenders remained on the rolls. The court assembled again "+(Read("EmperorDead")>0?"to settle the succession.":"under the Emperor.")+
                    "\nThe churches  ·  "+(JournalStrategicStatus.UnionPosition=="Implemented"?"The Union of Florence remained the declared policy of the crown.":"The question of union with Rome outlived the siege."));
            }
        }
        var entries=DecisionJournal.Entries;
        foreach(var e in entries.Where(e=>e.id=="envoy-executed"||e.id=="envoy-terms"||(e.id?.StartsWith("terms-")==true)).Take(4))
            paragraphs.Add(e.date+"  ·  "+e.title+"\n"+e.text);
        var moments=new List<string>();
        foreach(var e in entries.Where(e=>e.id!=null&&e.id.StartsWith(EventDecisionHistory.Prefix))){
            var r=EventDecisionHistory.Read(e);
            if(r==null||r.outcome==null||string.IsNullOrWhiteSpace(r.outcome.order))continue;
            if(r.node!="story21"&&r.node!="story24"&&r.node!="story19"&&r.node!="story3")continue;
            moments.Add(e.date+"  ·  "+r.title+"\n"+EventDecisionHistory.Plain(r.outcome.order));
        }
        if(moments.Count>0)paragraphs.Add("From the Decision Journal\n\n"+string.Join("\n\n",moments.Take(4)));
        paragraphs.Add("At the close of the reign\n"+string.Join("\n",JournalStrategicStatus.Read().Where(x=>x.Id=="customs"||x.Id=="union"||x.Id=="sea"||x.Id=="galata"||x.Id=="chain").Select(x=>x.Name+"  ·  "+x.Status)));
        return "\n\n"+string.Join("\n\n",paragraphs);
    }
    static string Epilogue(){
        var lines=new List<string>();
        if(Read("Flight")>0){
            int id=Read("Decoy")-1;
            lines.Add(Read("Consent")==0?Name(id)+" refuses to take the cloak.":id==200?
                "“It will be a little short.” Kjeld takes the cloak. “Go, Majesty. I have stood behind you for long enough. For once, let them think that I am you.”":
                id==4?"“I have spent half my life persuading foreign princes that you are in a considerably stronger position than you actually are. I suppose I might attempt the same with your soldiers.”":
                Name(id)+" takes your cloak. The standard remains aloft.");
            lines.Add(Stage==7?"From the stern you watch the City recede. The bells are still ringing. You have abandoned command.": "The Janissaries catch you before you reach the harbour. The Emperor dies without his standard.");
            if(Stage==7&&IonianDiplomacy.Exile)lines.Add("In the Ionian Isles, Raimondina has kept a household for the Emperor of the Romans.");
        }else lines.Add(Stage==6?"The Ottoman host breaks. The Emperor stands beneath the battered standard while the bells of Constantinople answer one another.":
            Stage==5?"The City lives. When the bells begin to ring, the men who carried the Emperor from the square lay his crown beside him.":
            "The last defenders lose sight of one another in the smoke. By dusk the standard has fallen. The Emperor lies among his men.");
        lines.Add("The City · "+Condition(Damage)+"\n"+Read("Lost").ToString("N0")+" imperial losses · "+Read("EnemyLost").ToString("N0")+" Ottoman losses.");
        if(Read("DiedInLine")>0)lines.Add(Heir+" took up the Emperor’s standard and carried out his last order.");
        if(Read("Crisis")==4)lines.Add(Stage==4?"Mehmed came in person to see the last Roman line give way.":"Even the Sultan’s own charge could not save the siege.");
        else if(Read("Crisis")>=2)lines.Add(SultanFate);
        if(Read("Round")>0)lines.Add("The last battle lasted "+Read("Round")+(Read("Round")==1?" exchange. ":" exchanges. ")+(Read("Routed")>0?Read("Routed").ToString("N0")+" Ottomans withdrew.":""));
        if(Read("Fire")>0)lines.Add("The lower city burned by imperial command. "+Read("FireDead").ToString("N0")+" civilians perished.");
        if(FortifiedChurch&&Read("Flight")==0)lines.Add("The final service beneath the dome continued long after the doors began to shake.");
        if(Read("Rallied")>0)lines.Add(Read("Rallied").ToString("N0")+" citizens answered the bells.");
        if(Read("Docks")>0)lines.Add("The last standard seen from the water stood on the quay.");
        if(Read("Escaped")>0){
            lines.Add(Read("Escaped").ToString("N0")+" people escaped by sea."+(IonianDiplomacy.Shelter?" The Ionian islanders opened their homes to the refugees.":""));
            if(Read("Fate4")==1&&Read("Decoy")!=5&&IonianDiplomacy.Shelter)lines.Add("A school opened in a borrowed house on the Ionian shore. Its first register was the passenger list George Sphrantzes had drawn up on the quay. Beside each child’s name the master left a space for the place of birth. On the first page, in twenty-seven different hands, the same word appears.\n\nConstantinople.");
        }
        if(Read("Archive")>0)lines.Add("In Florence, Venice and Padua, men who had never seen Constantinople began to read the books of those who had.");
        if(Read("Secrets")>0)lines.Add("Of the imperial workshops only ashes remained. The masters took their secrets with them.");
        if(Read("Relics")>0)lines.Add("A ship sailed for Rome carrying the imperial treasures"+(Read("Cross")>0?" and the True Cross":"")+".");
        if(Read("Charts")>0)lines.Add("In the archives of the Apostolic Palace lay the charts of Atlantis. In the spring of 1492, a copy disappeared.");
        foreach(int id in Courtiers)if(Read("Fate"+id)>0&&id!=Read("Decoy")-1)
            lines.Add(Name(id)+(Read("Fate"+id)==2?" died in the defence of the City.":" sailed with the refugees."));

        return string.Join("\n\n",lines);
    }
}
