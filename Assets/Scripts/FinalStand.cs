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
    public static int Mode=>Read("Mode"); // 0 battle, 1 civil, 2 confidant, 3 report
    public static int Screen=>Stage*10+Mode;
    public static string Condition(int level)=>new[]{"Untouched","Damaged","Ravaged","Ruined","Razed"}[Mathf.Clamp(level,0,4)];
    static int Damage=>Read("Damage");
    static bool Church=>Read("Church")>0;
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
    public static string Title=>Mode==1?(Stage==1?"The Bells of Constantinople":"What Can Still Be Saved?"):
        Mode==2?"Who will stay behind?":Mode==3?GardenConversations.Name(Read("Report")-1):Titles[Stage];
    public static string Chapter=>Mode==3?"A last dispatch":"The Last Days of Rome · "+(Stage*2-1+(Mode==1?1:0))+" of 5";
    public static void Reset(){
        foreach(string key in new[]{"Stage","Seed","Lost","EnemyLost","Escaped","EmperorDead","SultanDead","Routed","LastWave","LastOwn","LastEnemy","Mode","Damage","FireDead","Church","Sailed","Crews","Citizens","Rallied","Secrets","Relics","Charts","Cross","Fire","Gate","Report","Flight","Decoy","Consent","Docks","Version","Refuge","Archive","Led","Legacy"})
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
        Write("Version",1);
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
            if(Mode==3)return ReportText(Read("Report")-1);
            if(Mode==2)return "Someone must keep the standard flying. If they agree, you have a 50% chance of reaching the docks. Otherwise, 10%. Failure means death. Your command ends here.";
            if(Mode==1)return (Stage==1?"Priests, magistrates and frightened officers demand an order. The bells have not stopped ringing. There is time for one decision.":"The clerk carries a bundle of keys. For nearly eleven centuries men have entrusted such keys to the Emperors of Constantinople. What shall he save?")+"\n\nCity · "+Condition(Damage)+"   Ships · "+Fleet;
            string line=Stage==1?"Men are running down the Mese, the great avenue. A rider forces his way through the crowd. “Basileus! They are inside the City.”":
                Church?"Beneath the dome of the Holy Wisdom, a priest continues the Divine Liturgy. The first blows fall against the doors.":
                Stage==2?"Smoke rises from the lower quarters. Behind the first banners come fresh ranks of soldiers.":"The survivors of the earlier attacks have returned. The last imperial standard rises above the square.";
            return line+"\n\n"+Incoming.ToString("N0")+" attackers · "+Fit.ToString("N0")+" fit defenders · "+Enumerable.Range(0,4).Sum(Wounded)+" wounded";
        }
    }
    public static int Options=>Mode==2?Courtiers.Length+1:Mode==1?7:3;
    public static string Order(int choice){
        if(!Active||choice<0||choice>=Options)return null;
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
        if(choice==0)return Stage==1?"Lead the counterattack":Stage==3?"Here I stand beneath the eagles":Church?"Hold the doors of the Great Church":"With me. We shall hold the streets";
        if(Stage==3)return choice==1?"Fight as a common soldier · risk martyrdom":Fleet>0&&Civilians>0?"Hold the docks for one last voyage":null;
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
            case 0:Write("Church",1);break;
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
        for(int i=0;i<losses.Length;i++)if(losses[i]>0)VariableSingleton.ChangeInt(OttomanFormations.All[i].Key,-losses[i]);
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
        if(wave==3&&choice==2){Write("Church",0);Write("Docks",1);Evacuate(Fleet*100);}
        if(Church||wave==1)Write("Damage",Math.Min(4,Damage+1));
        double attack=0;
        for(int i=0;i<10;i++){
            var f=OttomanFormations.All[i];
            attack+=enemies[i]*(f.Contact*(Church?1:2)+f.Ranged);
        }
        attack*=OttomanDirector.AssaultEffectiveness;
        double power=Power();
        if(wave==3&&choice==1){
            Write("Led",1);power*=1.25;
            if(rng.Next(100)<60)Die();
        }
        if(TechnologySystem.Has("GreekFire"))power*=1.05;
        double effective=power*(.90+.20*rng.NextDouble());
        bool held=attack==0||effective>=attack;
        // A repulse leaves survivors. Wave III requires outright superiority.
        double pressure=attack/Math.Max(1,effective);
        double loss=held?Math.Min(.85,.38*pressure):1;
        double killed=attack==0?0:Math.Min(.85,.38*effective/attack);
        Write("LastEnemy",EnemyLosses(enemies,(int)Math.Round(enemies.Sum()*killed)));
        Write("LastOwn",OurLosses((int)Math.Round(Fit*loss),loss));
        if(!held||wave==3){
            if(held)Write("Routed",Enumerable.Range(0,10).Sum(OttomanFormations.Count));
            Finish(held);
        }else AfterBattle(rng);
        return true;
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
        if(Church&&Present(7)){
            lines.Add("Cardinal Isidore · That They All May Be One\n\nThe Cardinal has taken off his scarlet robes. He gives them to a wounded priest who is shivering upon the marble floor.\n\nBeneath the immense dome of the Holy Wisdom, Greeks and Latins kneel together. Men who only yesterday would sooner have died than received Communion from one another have shared the same chalice this morning.\n\nA young Greek deacon asks whether they are to say the Creed in Latin or in Greek.\n\nIsidore looks towards the great bronze doors, which are beginning to give way.\n\n“My son, I believe that question has troubled us long enough.”\n\nHe begins the Creed in Greek.\n\nThe congregation answers.\n\nThe doors burst open. Isidore turns to face them. His voice carries to the furthest gallery.\n\n“And I believe in one holy, catholic and apostolic Church.”");
        }
        if(Present(GardenConversations.Kjold)){
            lines.Add("Kjeld Haraldsson · The Last Varangian\n\nThe Emperor’s standard has fallen three times.\n\nThree times Kjeld has raised it.\n\nOn the fourth occasion there is nobody left to help him. He tears the standard from its broken staff and winds it about his shoulders.\n\nSomeone calls to him in Greek that the Emperor is gone.\n\n“I know.”\n\nSomeone else calls that the Roman Empire has fallen.\n\nKjeld looks down at the eagle upon his breast.\n\n“Not quite.”\n\nThe afternoon shadows have reached the square when a company of Janissaries comes upon the enormous Northman. They draw their blades and slowly encircle him.\n\nKjeld laughs. There is something in that great voice of the berserkers of the North, and in the two quiet words that follow, all the iron of the Roman legions.\n\n“Stand fast.”\n\nHe goes forward, axe in hand. For one last moment the wind fills the imperial standard and the double-headed eagle spreads its wings.\n\nMany years later, an old man who had been a Janissary in his youth would sometimes speak of the giant who took his left arm. At this point in the telling he would lay his hand upon the stump and fall silent.\n\nOnce, his grandson asked him to whom the giant had given the order.\n\n“That,” the old man said, “is what I have been wondering all these years. He was quite alone.”");
        }
        if(Present(ChurchCourt.Gennadios)){
            lines.Add("Gennadios Scholarios · The Last Roman\n\nThey bring him before Mehmed in chains.\n\nThe Sultan asks whether the Empire of the Romans is dead.\n\n“There is no Emperor,” Gennadios says at last.\n\n“That was not my question.”\n\n“No, Your Majesty. It was not.”\n\nMonths later, with the assent of Mehmed, Sultan of the Ottomans, Gennadios Scholarios is enthroned as Ecumenical Patriarch of Constantinople. He takes up the pastoral staff in a city whose Emperor is dead.\n\nIn the years that follow, beneath the shadow of the crescent, Gennadios devotes what strength remains to him to gathering the scattered clergy, finding churches for their congregations and keeping the faith of the Romans alive.\n\nA child is baptised. A marriage is celebrated. An old woman is buried beside her husband.\n\nIn a little school adjoining a church, a boy struggles through his first lines of Homer.\n\nYears later, when that boy is asked what manner of man he is, he answers without hesitation.\n\n“Rhōmaîos.”\n\nA Roman.\n\nThe Empire has ended. The Romans have not.");
        }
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
        if(Read("Fire")>0)lines.Add("The lower city burned by imperial command. "+Read("FireDead").ToString("N0")+" civilians perished.");
        if(Read("Church")>0&&Read("Flight")==0)lines.Add("The final service beneath the dome continued long after the doors began to shake.");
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
        LastWitnesses(lines);
        return string.Join("\n\n",lines);
    }
}
