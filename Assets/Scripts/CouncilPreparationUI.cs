using UnityEngine;

public partial class CouncilUI
{
    public void FleetOrders()
    {
        var pane=MilitaryCanvas("Standing orders for the fleet","fleet-orders","",showSceneHeading:false);ControlSingleton.Instance.ReturnAction=Fleet;
        CompactText(pane,"Standing orders for the fleet",.04f,.92f,.96f,.99f,30);
        int[] sequence={3,2,4,1,0};for(int n=0;n<sequence.Length;n++){int mission=sequence[n];float top=.91f-n*.158f;var row=CompactCard(pane,"Fleet mission "+mission,top-.15f,top);
        CompactText(row,FleetMissionRules.Names[mission],.025f,.66f,.975f,.98f,23);
        CompactText(row,FleetMissionRules.Descriptions[mission],.025f,.06f,.73f,.65f,19);
        bool current=CouncilActions.Int("iFleet")==mission;bool closed=mission==2&&!VariableSingleton.GetBoolVariable("bStraitsOpen");var button=CampaignHUD.MakeButton(row,FleetMissionRules.Restricted(mission)?"Contest the seas first":closed?"Straits closed":current?"Current orders":"Review",new Vector2(.76f,.08f),new Vector2(.975f,.61f),()=>ReviewFleetMission(mission));button.interactable=!current&&!FleetMissionRules.Restricted(mission)&&!closed&&CouncilActions.Int("iShips")>0;}
        CampaignHUD.MakeButton(pane,"Return",new Vector2(.04f,.025f),new Vector2(.28f,.095f),Fleet);
        var escort=CampaignHUD.MakeButton(pane,"Escort incoming relief",new Vector2(.29f,.025f),new Vector2(.69f,.095f),()=>EscortOrders(0));
        escort.interactable=CouncilActions.Int("iShips")>0&&System.Linq.Enumerable.Any(System.Linq.Enumerable.Range(0,CountryDiplomacy.Definitions.Length),Relief.Eligible);
        CampaignChoiceTooltip.Attach(escort,"Select an incoming expedition. On contact, both fleets lose up to two ships and the cargo gets through.");
        CampaignHUD.MakeButton(pane,"Naval battle",new Vector2(.70f,.025f),new Vector2(.96f,.095f),ReviewNavalBattle);
    }
    void EscortOrders(int page)
    {
        var pane=MilitaryCanvas("Escort incoming relief","fleet-orders","",showSceneHeading:false);
        ControlSingleton.Instance.ReturnAction=FleetOrders;
        CompactText(pane,"Choose one expedition to escort",.04f,.895f,.96f,.99f,29);
        CompactText(pane,"Patrol risk "+MercenaryContracts.PatrolRisk+"%. On contact each fleet loses up to two ships. The convoy passes. Changing orders ends its protection.",.04f,.77f,.96f,.89f,21);
        var list=new System.Collections.Generic.List<int>();
        for(int i=0;i<CountryDiplomacy.Definitions.Length;i++)if(Relief.Eligible(i))list.Add(i);
        bool submitted=false;
        for(int n=0;n<5&&page*5+n<list.Count;n++){
            int who=list[page*5+n];
            float top=.75f-.12f*n;
            var b=CampaignHUD.MakeTurnButton(pane,CouncilActions.Allies[who].Name+" · "+AidRouting.Status(who),new Vector2(.04f,top-.11f),new Vector2(.96f,top),()=>{
                if(submitted)return;
                submitted=Relief.Assign(who,out string report);Finish(submitted,report);
            });
            b.interactable=!Relief.Escorting||Relief.Escort!=who;
            CampaignChoiceTooltip.Attach(b,AidRouting.Cargo(who));
        }
        CampaignHUD.MakeButton(pane,"Return",new Vector2(.04f,.02f),new Vector2(.33f,.12f),FleetOrders);
        if(page>0)CampaignHUD.MakeButton(pane,"Previous",new Vector2(.35f,.02f),new Vector2(.65f,.12f),()=>EscortOrders(page-1));
        if((page+1)*5<list.Count)CampaignHUD.MakeButton(pane,"Next",new Vector2(.67f,.02f),new Vector2(.96f,.12f),()=>EscortOrders(page+1));
    }
    public void ReviewFleetMission(int mission)
    {
        if(mission<0||mission>4)return;
        var pane=MilitaryCanvas("Review Fleet orders","fleet-orders","",showSceneHeading:false);
        var desk=(RectTransform)pane;
        desk.anchorMin=new Vector2(.445f,.235f);
        desk.anchorMax=new Vector2(.985f,.935f);
        desk.GetComponent<UnityEngine.UI.Image>().color=ImperialTheme.Navy;
        ControlSingleton.Instance.ReturnAction=FleetOrders;

        bool defence=mission==3;
        CompactText(pane,FleetMissionRules.Names[mission],.06f,.81f,.94f,.95f,34);
        CompactText(pane,defence?"Guard the Golden Horn and support the walls with arrows and cannon fire during assaults."
            :FleetMissionRules.Descriptions[mission],.06f,.64f,.94f,.81f,24);

        var terms=CompactCard(pane,"Mission commitments",.235f,.59f);
        int ships=CouncilActions.Int("iShips");
        CompactText(terms,"Fleet commitment",.04f,.72f,.42f,.94f,22);
        CompactText(terms,ships==1?"The only warship":ships.ToString("N0")+" warships · Entire fleet",.43f,.72f,.96f,.94f,23);
        if(!defence)CompactText(terms,"First report",.04f,.41f,.42f,.64f,22);
        if(!defence)CompactText(terms,"In 14–21 active siege days",.43f,.41f,.96f,.64f,23);
        if(!defence)CompactText(terms,"Changing orders restarts the report interval.",.04f,.08f,.96f,.32f,20);

        var cancel=CampaignHUD.MakeButton(pane,"Cancel",new Vector2(.06f,.075f),new Vector2(.37f,.19f),FleetOrders);
        ImperialTheme.Button(cancel);
        bool submitted=false;
        var confirm=CampaignHUD.MakeTurnButton(pane,"Confirm mission",new Vector2(.40f,.075f),new Vector2(.94f,.19f),()=>{
            if(submitted)return;
            bool ok=PreparationCampaign.ChangeFleet(mission,out var report);
            submitted=ok;
            Finish(ok,report);
        });
        ImperialTheme.Button(confirm);
        confirm.interactable=!FleetMissionRules.Restricted(mission)&&ships>0&&CouncilActions.Int("iFleet")!=mission&&(mission!=2||VariableSingleton.GetBoolVariable("bStraitsOpen"));
    }

    static readonly string[] Challenges={"Challenge the Bosphorus blockade","Hunt the fleet in the Marmara","Intercept the Smyrna convoy"};
    static readonly int[] Width={15,50,30}, Acceptance={30,65,85};
    public void ReviewNavalBattle()
    {
        var pane=MilitaryCanvas("Naval expeditions","naval-expedition","",showSceneHeading:false);
        ControlSingleton.Instance.ReturnAction=Fleet;
        CompactText(pane,"Offer battle",.04f,.86f,.96f,.98f,32);
        string[] objectives={"Open a passage for supply ships","Force a public Ottoman withdrawal","Capture a merchantman worth 5,000 gold"};
        int today=TrainingPool.Day(VariableSingleton.GetDate());
        for(int i=0;i<3;i++){
            int site=i,ready=DailyLifeEvents.I("iFleetChallengeDue"+i);
            float top=.84f-i*.23f;
            var row=CompactCard(pane,Challenges[i],top-.21f,top);
            CompactText(row,objectives[i],.03f,.59f,.97f,.96f,23);
            CompactText(row,Width[i]+" ships per line"+(i==2?" · Towers score 2 hits each exchange":""),.03f,.32f,.97f,.60f,19);
            var button=CampaignHUD.MakeButton(row,ready>today?"Available in "+PlayerCount.Days((ready-today)):Challenges[i],new Vector2(.03f,.02f),new Vector2(.97f,.32f),()=>StartExpedition(site));
            string unavailable=NavalBattleUnavailable()??(ready>today
                ?"This expedition can sail again in "+PlayerCount.Days(ready-today)+".":null);
            button.interactable=unavailable==null;
            if(unavailable!=null)CampaignChoiceTooltip.Attach(button,unavailable);
        }
        CampaignHUD.MakeButton(pane,"Return",new Vector2(.30f,.03f),new Vector2(.70f,.12f),Fleet);
    }
    static string NavalBattleUnavailable()
    {
        if(CouncilActions.Int("iShips")<=0)return "You need an operational warship to offer battle.";
        if(NavalState.EnemyShips<=0)return "There is no Ottoman fleet to engage.";
        return null;
    }
    void StartExpedition(int site)
    {
        int day=TrainingPool.Day(VariableSingleton.GetDate());
        int ours=CouncilActions.Int("iShips"),enemy=NavalState.EnemyShips;
        if(ours<=0||enemy<=0||DailyLifeEvents.I("iFleetChallengeDue"+site)>day)return;
        VariableSingleton.SetInt("iFleetChallengeDue"+site,day+10);
        int width=Width[site],round=0,ourDamage=0,enemyDamage=0,ourTotal=ours,enemyTotal=enemy,ourLine=0,enemyLine=0,enemyLineDamage=0;
        bool fire=TechnologySystem.Has("GreekFire"),finished=false;
        string report="";
        int chance=Acceptance[site]+Mathf.Clamp(Mathf.Min(width,enemy)-Mathf.Min(width,ours),-15,15);
        void Support(float bonus){
            foreach(var key in new[]{"fTroopRep","fPeopleRep","fPriestRep","fNobleRep"})VariableSingleton.ChangePercentFloat(key,bonus);
        }
        void Outcome(string art,string title,string message){
            if(round>0)CouncilMusic.Silence(2.5f);
            var pane=MilitaryCanvas(title,"naval-"+art,"",showSceneHeading:false);
            CompactText(pane,title,.05f,.77f,.95f,.95f,32);
            CompactText(pane,message,.05f,.22f,.95f,.76f,24);
            bool acknowledged=false;
            void Return(){if(acknowledged)return;acknowledged=true;Finish(true,message);}
            ControlSingleton.Instance.ReturnAction=Return;
            CampaignHUD.MakeButton(pane,"Receive report",new Vector2(.08f,.06f),new Vector2(.92f,.17f),Return);
        }
        void End(bool won,string retreatArt="withdrawal"){
            if(finished)return;
            finished=true;
            NavalState.SinkShips(ours-ourTotal);
            VariableSingleton.ChangeInt("iShips",-ourDamage);
            VariableSingleton.ChangeInt("iDamagedShips",ourDamage);
            VariableSingleton.ChangeInt("iTurkShips",enemyTotal-enemy-enemyDamage);
            NavalState.Sync();
            VariableSingleton.SetInt("iNavalOurLoss",ours-ourTotal);
            VariableSingleton.SetInt("iNavalEnemyLoss",enemy-enemyTotal);
            VariableSingleton.ChangeInt("iNavalBattles",1);
            VariableSingleton.SetInt("iNavalDiplomacyReward",DiplomaticBattleEvents.NavalVictory(won,enemy,enemy-enemyTotal)?1:0);
            if(won){Support(.05f);if(site==2)VariableSingleton.ChangeInt("iMoney",5000);}
            Outcome(won?"victory":ourTotal==0?"defeat":retreatArt,won?"Victory at sea":ourTotal==0?"Fleet lost":"Fleet withdrawn",(won?"Imperial victory · Domestic support +5":"The expedition ends")+ (won&&site==2?" · Prize 5,000 gold":"")+"\n"+report+"\nImperial ships sunk: "+(ours-ourTotal)+" · Returned for repair: "+ourDamage+"\nOttoman ships sunk: "+(enemy-enemyTotal)+" · Disabled: "+enemyDamage);
        }
        int Volley(int count,int damaged){
            int hits=0;
            for(int i=0;i<count;i++)if(Random.value<(i<damaged?.15f:.30f))hits++;
            return hits;
        }
        void Apply(int hits,int focus,ref int total,ref int damage,ref int line,ref int hurt){
            while(hits-->0&&line>0){
                if(hurt>0&&(hurt==line||Random.Range(0,100)<focus)){total--;damage--;line--;hurt--;}
                else{damage++;hurt++;}
            }
        }
        void Exchange(bool incendiary){
            round++;
            ourLine=Mathf.Min(width,ourTotal);enemyLine=Mathf.Min(width,enemyTotal);
            int hurt=Mathf.Max(0,ourLine-(ourTotal-ourDamage));
            enemyLineDamage=Mathf.Max(0,enemyLine-(enemyTotal-enemyDamage));
            int rolls=ourLine+(round==1&&TechnologySystem.Has("ArtilleryShips")?(ourLine-hurt)/5:0);
            int a=Volley(rolls,hurt),b=Volley(enemyLine,enemyLineDamage),enemyRolls=enemyLine;
            Apply(a,75,ref enemyTotal,ref enemyDamage,ref enemyLine,ref enemyLineDamage);
            Apply(b+(site==2?2:0),75,ref ourTotal,ref ourDamage,ref ourLine,ref hurt);
            report="Imperial: "+rolls+" rolls, "+a+" hits · Ottoman: "+enemyRolls+" rolls, "+b+" hits"+(site==2?" + 2 tower hits":"");
            if(incendiary&&ourLine>0){fire=false;int extra=Volley(3,0);Apply(extra,75,ref enemyTotal,ref enemyDamage,ref enemyLine,ref enemyLineDamage);report+="\nGreek Fire: 3 rolls, "+extra+" hits";}
            if(ourTotal==0||enemyTotal==0||enemyTotal*2<=enemy){End(ourTotal>0);return;}
            var pane=MilitaryCanvas(Challenges[site],incendiary?"naval-fire":new[]{"naval-bosphorus","naval-marmara","naval-smyrna"}[site],"",showSceneHeading:false);
            ControlSingleton.Instance.ReturnAction=()=>{};
            CouncilMusic.Conflict(pane.gameObject);
            CompactText(pane,Challenges[site]+" · Exchange "+round,.04f,.83f,.96f,.99f,28);
            CompactText(pane,report+"\nImperial: "+ourTotal+" afloat · "+ourDamage+" damaged\nOttoman: "+enemyTotal+" afloat · "+enemyDamage+" damaged",.04f,.56f,.96f,.82f,23);
            int slot=0;
            void Order(string label,System.Action action){
                float top=.54f-slot++*.10f;
                CampaignHUD.MakeButton(pane,label,new Vector2(.04f,top-.085f),new Vector2(.96f,top),()=>{if(pane.gameObject.activeInHierarchy&&!finished)action();});
            }
            Order("Continue battle",()=>Exchange(false));
            void Retreat(bool cover){
                int line=cover?Mathf.CeilToInt(ourLine/10f):ourTotal;
                int damaged=cover?Mathf.Min(hurt,line):ourDamage;
                Apply(Volley(enemyLine,enemyLineDamage),cover?75:10,ref ourTotal,ref ourDamage,ref line,ref damaged);
                End(false);
            }
            Order("Cover withdrawal · "+Mathf.CeilToInt(ourLine/10f)+" rearguard",()=>Retreat(true));
            Order("Break off · Risk pursuit",()=>Retreat(false));
            if(fire){
                Order("Attack with Greek Fire · 3 closing rolls",()=>Exchange(true));
                if(site==0)Order("Greek Fire screen · Withdraw safely",()=>End(false,"fire"));
            }
        }
        if(Random.Range(0,100)<chance){Exchange(false);return;}
        if(site==1){
            bool first=DailyLifeEvents.I("iMarmaraPrestige")==0;
            if(first){Support(.02f);VariableSingleton.SetInt("iMarmaraPrestige",1);}
            Outcome("refusal","The enemy turns away","The Ottoman fleet declines battle."+(first?" Domestic support +2.":""));return;
        }
        if(site==2){VariableSingleton.ChangeInt("iMoney",5000);Outcome("prize","A prize taken","The convoy escort withdraws. Prize captured · 5,000 gold.");return;}
        string[] goods={"iProvisions","iMaterials","iAmmunition","iCannons"},names={"provisions","materials","ammunition","cannons"};
        int Price(int i)=>i==3?1000:Mathf.Max(1,SupplyEconomy.Price(goods[i]));
        int cargo=Random.Range(0,3),amount=500/Price(cargo);
        void Grant(int i,int quantity){if(i==0)SharedProvisions.Add(SharedProvisions.City,quantity);else VariableSingleton.ChangeInt(goods[i],quantity);}
        var shop=MilitaryCanvas("Smugglers reach the City","naval-smugglers","",showSceneHeading:false);
        string gift="The Ottoman patrols give way without a battle. Smugglers use the opening to reach the City with "+amount+" "+names[cargo]+".";
        CompactText(shop,gift,.04f,.78f,.96f,.97f,25);
        void Accept(int i){
            if(finished||(i>=0&&CouncilActions.Int("iMoney")<1000))return;
            finished=true;Grant(cargo,amount);
            if(i>=0){VariableSingleton.ChangeInt("iMoney",-1000);Grant(i,1000/Price(i));}
            Finish(true,gift+(i>=0?" Additional "+names[i]+" purchased.":""));
        }
        ControlSingleton.Instance.ReturnAction=()=>Accept(-1);
        for(int i=0;i<4;i++){int index=i;float top=.75f-.14f*i;
            CampaignHUD.MakeButton(shop,"Buy "+1000/Price(i)+" "+names[i]+" · 1,000 gold",new Vector2(.04f,top-.12f),new Vector2(.96f,top),()=>Accept(index)).interactable=CouncilActions.Int("iMoney")>=1000;}
        CampaignHUD.MakeButton(shop,"Leave the rest to private buyers",new Vector2(.04f,.04f),new Vector2(.96f,.16f),()=>Accept(-1));
    }
}