using UnityEngine;
using Yarn.Unity;
public static class SiegeOpeningIntelligence {
    [YarnFunction("CanScorchFields")]
    public static bool CanScorchFields()=>CouncilActions.Int("iFocus")==1 || CourtRoster.InService(3);

    [YarnCommand("ScorchFields")]
    public static void ScorchFields(){
        if(!CanScorchFields())return;
        VariableSingleton.ChangeInt("iEnemyDelay",Random.Range(1,6));
        VariableSingleton.ChangeFloat("fPeopleRep",-Random.Range(1,8)/100f);
    }

    public static int RecruitsForRoll(int roll) => roll<50?1:roll<80?2:roll<97?3:5;
    [YarnFunction("OpeningRecruits")] public static int Roll() => RecruitsForRoll(Random.Range(0,100));
}
