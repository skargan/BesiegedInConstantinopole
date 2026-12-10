using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIBuildRamp : OttomanAction
{
    public override bool IsRestricted()
    {
        return MoatRecovery.Effectiveness>0 || VariableSingleton.GetFloatVariable("fSiegeRamp") >= 1;
    }

    public override void Execute()
    {
        AI.Instance.AIBuildRamp();
    }
}
