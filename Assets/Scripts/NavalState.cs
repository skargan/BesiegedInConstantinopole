using UnityEngine;
using Yarn.Unity;

public static class NavalState
{
    public const int StartingShips=48; // One third of Barbaro's 145 vessels, rounded down, as agreed.
    public static string ReplacementSource=>DailyLifeEvents.I("iOttShipSource")==0?"Gallipoli":"Izmit";
    public static int EnemyShips=>CouncilActions.Int("iTurkShips");
    public enum Control {Imperial,Contested,Ottoman}
    public static Control Dominance=>CompareFleets(CouncilActions.Int("iShips"),EnemyShips);
    public static Control CompareFleets(long imperial,long ottoman)=>imperial*2>ottoman*3?Control.Imperial:ottoman*2>imperial*3?Control.Ottoman:Control.Contested;
    public static bool Uncontested=>Dominance==Control.Imperial;
    public static string SeaControl=>Dominance==Control.Imperial?"Imperial sea dominance":Dominance==Control.Ottoman?"Ottoman sea dominance":"Contested seas";
    static int Today=>TrainingPool.Day(VariableSingleton.GetDate());
    public static bool CanCommission=>DailyLifeEvents.I("iWbw37ShipDue")==0;
    public static string CommissionEnemyShip(){
        if(!CanCommission)return "The shipyard is already occupied.";
        ProvincialWar.Put("ShipDue",Today+60);
        return "The Sultan commissions a warship. It will join his fleet in 60 days.";
    }
    public static void Initialise(){VariableSingleton.SetInt("iTurkShips",StartingShips);VariableSingleton.SetInt("iNavalLastDay",0);VariableSingleton.SetInt("iNavalBattles",0);VariableSingleton.SetInt("iGalataCastles",0);VariableSingleton.SetInt("iNavalOurLoss",0);VariableSingleton.SetInt("iNavalEnemyLoss",0);VariableSingleton.SetInt("iNavalDiplomacyReward",0);VariableSingleton.SetInt("iArtilleryConvoy",0);}
    public static void CompleteDay(){int day=TrainingPool.Day(VariableSingleton.GetDate());if(CouncilActions.Int("iNavalLastDay")==day)return;VariableSingleton.SetInt("iNavalLastDay",day);
        int next=ProvincialWar.I("NavalMonth");
        if(next==0)next=TrainingPool.Day(VariableSingleton.GetDate().AddDays(-1).AddMonths(1));
        if(day>=next){
            VariableSingleton.ChangeInt("iTurkShips",1);
            next=TrainingPool.Day(VariableSingleton.GetDate().AddMonths(1));
        }
        ProvincialWar.Put("NavalMonth",next);
        if(!CanCommission&&day>=ProvincialWar.I("ShipDue")){
            VariableSingleton.ChangeInt("iTurkShips",1);
            ProvincialWar.Put("ShipDue",0);
        }
        Sync();}
    public static void Sync()=>VariableSingleton.ChangeBool("bTurkFleet",EnemyShips>0);
    public static int VictoryChance=>Mathf.Clamp(10+CouncilActions.Int("iShips")+Mathf.RoundToInt((StartingShips-EnemyShips)*.5f),5,95);
    public static string LastReport=>"Our ships lost: "+CouncilActions.Int("iNavalOurLoss")+" · Ottoman ships lost: "+CouncilActions.Int("iNavalEnemyLoss")+"\nCrews lost: "+(CouncilActions.Int("iNavalOurLoss")*SpecialistPersonnel.ShipCrew)+" (including "+CouncilActions.Int("iNavalOurLoss")+" ship engineers).\nSurviving ships: "+CouncilActions.Int("iShips")+" ours · "+EnemyShips+" Ottoman · "+SeaControl+(DailyLifeEvents.I("iNavalDiplomacyReward")>0?"\nVenice, Genoa, the Hospitallers, Cyprus and Naples gain +10 goodwill after this major victory.":"");
    // Only destroyed operational hulls use this adapter. Withdrawals and transfers
    // to the damaged-ship pool keep their distinct accounting.
    public static int SinkShips(int requested)
    {
        int lost=Mathf.Clamp(requested,0,Mathf.Max(0,CouncilActions.Int("iShips")));
        if(lost==0)return 0;
        VariableSingleton.ChangeInt("iShips",-lost);SpecialistPersonnel.RecordSunkShips(lost);return lost;
    }
    [YarnCommand("SinkShips")]public static void SinkShipsCommand(int ships)=>SinkShips(ships);
    [YarnFunction("NavalChance")] public static int Chance()=>VictoryChance;
    [YarnFunction("NavalReport")] public static string Report()=>LastReport;
    [YarnCommand("NavalBattle")] public static void Battle(bool victory)
    {
        int ours=CouncilActions.Int("iShips"),enemy=EnemyShips;if(ours<=0||enemy<=0)return;
        int ourLoss=Mathf.Clamp(Mathf.RoundToInt(ours*Random.Range(victory?.05f:.25f,victory?.15f:.50f)),0,ours);
        int enemyLoss=Mathf.Clamp(Mathf.RoundToInt(enemy*Random.Range(victory?.40f:.10f,victory?.65f:.25f)),0,enemy);
        SinkShips(ourLoss);VariableSingleton.ChangeInt("iTurkShips",-enemyLoss);
        VariableSingleton.SetInt("iNavalOurLoss",ourLoss);VariableSingleton.SetInt("iNavalEnemyLoss",enemyLoss);VariableSingleton.ChangeInt("iNavalBattles",1);
        if(!victory){VariableSingleton.SetInt("iFleet",3);VariableSingleton.SetInt("iFleetPrepared",0);}Sync();
        VariableSingleton.SetInt("iNavalDiplomacyReward",DiplomaticBattleEvents.NavalVictory(victory,enemy,enemyLoss)?1:0);
    }
}
