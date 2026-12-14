using System;
using UnityEngine;
public static class FleetMissionRules
{
 public static readonly string[] Names={"Raid Ottoman supply ships","Raid Ottoman merchant shipping","Bring grain from Crimea","Defend the Golden Horn","Bring volunteers","Awaiting orders"};
 public static readonly string[] Descriptions={"Seize 300–1,500 provisions per raid, limited by Ottoman stocks.","Each raid yields 500–1,500 gold and 0–100 materials, with a 2% chance of a Secret.","While the straits are open, 100 grain reaches market daily. Each delivery adds 500 provisions and 1,500 gold.","During wall assaults, each ship adds 4 firepower, or 8 with Artillery Ships.","Each voyage brings 100–300 infantry, 75–150 archers and 25–50 cavalry. Specialists may join them.","Issue new orders to your ships."};
 [Yarn.Unity.YarnFunction("ImperialSeaDominance")] public static bool ImperialSeaDominance()=>NavalState.Uncontested;
 [Yarn.Unity.YarnFunction("CanContestSea")] public static bool CanContestSea()=>CouncilActions.Int("iShips")>0 && NavalState.Dominance!=NavalState.Control.Ottoman;
 public static bool Restricted(int mission)=>(mission==0||mission==1||mission==4)&&!CanContestSea();
 public static int Defence=>CouncilActions.Int("iFleet")==3?RecurringEvents.FleetDefensiveDamage:0;
 public static string Resolve(int mission,Func<int,int,int> roll=null){
 if(CouncilActions.Int("iShips")<=0||mission<0||mission>4||mission==3||Restricted(mission))return "";
 if(mission==2&&!VariableSingleton.GetBoolVariable("bStraitsOpen"))return "The Bosphorus is closed; the grain mission cannot proceed.";
 if(roll==null)roll=(low,high)=>UnityEngine.Random.Range(low,high+1);
 if(mission==0){double food=SharedProvisions.Transfer(SharedProvisions.Camp,SharedProvisions.City,roll(300,1500));return "Captured Ottoman provisions: "+SharedProvisions.Format(food)+".";}
 if(mission==1){int gold=roll(500,1500),materials=roll(0,100),secret=roll(1,100)<=2?1:0;VariableSingleton.ChangeInt("iMoney",gold);VariableSingleton.ChangeInt("iMaterials",materials);if(secret>0)VariableSingleton.ChangeInt("iSecrets",1);return "Merchant shipping raid: "+gold+" gold and "+materials+" materials."+(secret>0?" Captured papers reveal one secret.":"");}
 if(mission==2){SharedProvisions.Add(SharedProvisions.City,500);VariableSingleton.ChangeInt("iMoney",1500);return "The grain ships deliver 500 provisions and 1,500 gold.";}
 int infantry=roll(100,300),archers=roll(75,150),cavalry=roll(25,50),envoy=roll(1,100)<=3?1:0,monks=roll(1,100)<=10?roll(1,4):0,engineers=roll(1,100)<=10?roll(1,2):0,guards=roll(1,100)<=3?1:0;
 string[] keys={"iInfantry","iArchers","iCavalry","iEnvoys","iHealers","iEngineers","iVarangians"};int[] values={infantry,archers,cavalry,envoy,monks,engineers,guards};int people=0;for(int i=0;i<keys.Length;i++){VariableSingleton.SetInt(keys[i],DailyLifeEvents.I(keys[i])+values[i]);people+=values[i];}PopulationAccounting.Add(people);
 VariableSingleton.SetInt("iMercForeignInfantry",DailyLifeEvents.I("iMercForeignInfantry")+infantry);VariableSingleton.SetInt("iMercForeignArchers",DailyLifeEvents.I("iMercForeignArchers")+archers);VariableSingleton.SetInt("iMercForeignCavalry",DailyLifeEvents.I("iMercForeignCavalry")+cavalry);
 return "Volunteers arrive: "+infantry+" infantry, "+archers+" archers and "+cavalry+" cavalry."+(envoy>0?" One envoy offers his service.":"")+(monks>0?" Monks: "+monks+".":"")+(engineers>0?" Engineers: "+engineers+".":"")+(guards>0?" One Varangian joins the Guard.":"");
 }
}
