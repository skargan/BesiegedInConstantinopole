using UnityEngine;
// Standing cavalry operations; all persistent values use the campaign dictionaries.
public static class SallyOut {
 public static readonly string[] Missions={"Attack Ottoman troops","Skirmish and withdraw","Burn the siege works","Attack the batteries","Raid the provisions","Strike at Mehmed"};
 public static void EnsureLightCavalry(){if(DailyLifeEvents.I("iOttLightCavalryReady")!=0)return;VariableSingleton.SetInt("iOttLightCavalryReady",1);VariableSingleton.SetInt("iOttLightCavalry",3000);}
 static int Mounted(int i){
  var battle=AI.Instance==null?null:AI.Instance.PendingPhased;
  return Mathf.Max(0,OttomanFormations.Count(i)-(battle==null?0:battle.StillCommitted(i)));
 }
 static int ScreenStrength=>Mounted(6)+Mounted(7)+2*Mounted(8)+Mounted(9);
 public static int CutOffChance(int sent)=>sent<=50?0:Mathf.Clamp(Mathf.RoundToInt((sent/50)*Mathf.Min(1.5f,ScreenStrength/(float)(OttomanFormations.All[6].Start+OttomanFormations.All[7].Start+2*OttomanFormations.All[8].Start+OttomanFormations.All[9].Start))),0,100);
 public static string LastInterception {get;private set;}
 public static bool Resolve(int sent,int mission,bool emperor,out string report){
  return Resolve(sent,mission,emperor,out report,out _);
 }
 public static bool Resolve(int sent,int mission,bool emperor,out string report,out bool covered){
  return Resolve(sent,mission,emperor,out report,out covered,out _);
 }
 public static bool Resolve(int sent,int mission,bool emperor,out string report,out bool covered,out int enemyLoss){
  enemyLoss=0;
  covered=false;
  report="";if(!VariableSingleton.HasSiegeStarted()||SaveGames.Terminal||sent<1||sent>CouncilActions.Int("iCavalry")||mission<0||mission>6 || (mission==6 && VariableSingleton.GetFloatVariable("fSiegeRamp")<=0))return false;
  LastInterception=null;
  if(DailyLifeEvents.I("iSallyLastDay")==TrainingPool.Day(VariableSingleton.GetDate())){report="A contingent has already sallied today.";return false;}
  VariableSingleton.SetInt("iSallyLastDay",TrainingPool.Day(VariableSingleton.GetDate()));
  EnsureLightCavalry();
  int enemy=CouncilActions.Int("iBazouks"), defenders=mission==5?15000:Mathf.Min(enemy,Random.Range(60,301));
  float power=sent*TroopTraining.Lethality(2), enemyPower=defenders*(mission==5?1f:.5f);
  int killed=Mathf.Min(defenders,Mathf.FloorToInt(power*Random.Range(.65f,1.05f)));
  int lost=Mathf.Min(sent,Mathf.CeilToInt(enemyPower*Random.Range(.45f,.85f)*(mission==1?.35f:1f)));
  bool success=power*Random.Range(.7f,1.3f)>enemyPower;
  if(mission==5){lost=Mathf.Min(sent,Mathf.CeilToInt(defenders*Random.Range(.8f,1.2f)));success=killed>=defenders&&defenders==15000&&sent>lost;}
  int remaining=killed;foreach(var key in new[]{"iBazouks","iBalkans","iJanissaries"}){int n=Mathf.Min(CouncilActions.Int(key),remaining);VariableSingleton.ChangeInt(key,-n);remaining-=n;}
  killed-=remaining;enemyLoss=killed;
  report=(mission==6?"Disrupt the siege ramp":Missions[mission])+". Ottoman troops killed: "+killed+".";
  int survivors=sent-lost;
  if(survivors>0&&Random.Range(0,100)<CutOffChance(sent)){
   int roll=Random.Range(0,ScreenStrength),unit=6;
   while(unit<9 && roll>=Mounted(unit)*(unit==8?2:1)){roll-=Mounted(unit)*(unit==8?2:1);unit++;}
   int intercept=Mathf.Min(Mounted(unit),Random.Range(100,501));int mutual=Mathf.Min(survivors,intercept);
   enemyLoss+=mutual;survivors-=mutual;lost+=mutual;VariableSingleton.ChangeInt(OttomanFormations.All[unit].Key,-mutual);
   LastInterception=OttomanFormations.All[unit].Name+" cut off the road to the gates. Your riders fight through them: "+mutual+" horsemen lost on each side.";report+="\n"+LastInterception;
  }
  VariableSingleton.ChangeInt("iCavalry",-lost);
  if(mission==5&&success&&survivors>0){VariableSingleton.SetInt("iMehmedAssassinationVictory",1);report+="\nYour riders reach Mehmed and kill him. The siege is broken.";}
  else if(mission==5&&emperor&&survivors==0){VariableSingleton.ChangePercentFloat("fHealth",-1);report+="\nThe Emperor falls with the last of his escort.";}
  covered=success&&survivors>0;
  if(covered){
   if(mission==6){float before=VariableSingleton.GetFloatVariable("fSiegeRamp");VariableSingleton.ChangePercentFloat("fSiegeRamp",-Random.Range(15,26)/100f);if(VariableSingleton.GetFloatVariable("fSiegeRamp")<.00001f)VariableSingleton.ChangePercentFloat("fSiegeRamp",-1);report+=$"\nRamp progress {before:P0} → {VariableSingleton.GetFloatVariable("fSiegeRamp"):P0}.";}
   if(mission==2){bool engine=VariableSingleton.GetBoolVariable("bSiegeTower")||VariableSingleton.GetBoolVariable("bBatteringRam");if(engine){VariableSingleton.ChangeBool("bSiegeTower",false);VariableSingleton.ChangeBool("bBatteringRam",false);report+="\nThe siege engines burn.";}else{int days=Random.Range(1,4);VariableSingleton.ChangeInt("iEnemyDelay",days);report+="\nBurning tents and stores delay Ottoman operations by "+PlayerCount.Days(days)+".";}}
   if(mission==3){int guns=Mathf.Min(CouncilActions.Int("iTurkCannons"),Random.Range(1,4));VariableSingleton.ChangeInt("iTurkCannons",-guns);report+="\nOttoman cannons destroyed: "+guns+".";}
   if(mission==4){double food=System.Math.Min(survivors,SharedProvisions.Stock(SharedProvisions.Camp));SharedProvisions.Add(SharedProvisions.Camp,-food);SharedProvisions.Add(SharedProvisions.City,food);report+="\nCaptured provisions: "+food.ToString("0")+".";}
  }
  report+="\nCavalry lost: "+lost+". Returned: "+survivors+".";return true;
 }
}
