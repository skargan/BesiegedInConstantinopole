using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIFillMoat : OttomanAction
{
    public override bool IsRestricted() 
    {
        return MoatRecovery.Effectiveness <= 0;
    }

    public override void Execute() 
    {
        AI.Instance.AIFillMoat();
    }
}
