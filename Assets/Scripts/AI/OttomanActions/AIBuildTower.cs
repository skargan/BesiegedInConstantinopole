using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIBuildTower : OttomanAction
{
    public override bool IsRestricted()
    {
        return OttomanFormations.Count(10)<250 || VariableSingleton.GetBoolVariable("bSiegeTower");
    }

    public override void Execute()
    {
        AI.Instance.AIBuildTower();
    }
}
