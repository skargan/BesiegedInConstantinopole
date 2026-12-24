public static class SiegeIntelligenceBriefing
{
    public static bool HasReport => VariableSingleton.HasSiegeStarted() && AI.Instance!=null && !string.IsNullOrWhiteSpace(AI.Instance.LastReport);
    public static string Text()
    {
        if(!VariableSingleton.HasSiegeStarted())return "The siege has not begun. There is no daily Ottoman operation to report yet.\n\nAgents improve access to enemy information; the intelligence cards show what your present network can establish.";
        string report=HasReport?AI.Instance.LastReport:"";
        string actual=string.IsNullOrEmpty(report)?"No current operation report is available. Advance the turn to receive the next report.":report;
        string advice=null;
        if(report.Contains("provisions"))advice="The Ottomans have spent the day replenishing their stores. Disrupting their supplies can force another such delay. Exact stock information depends on your agents.";
        else if(report.Contains("delayed"))advice="Land operations are blocked for the stated delay. Naval pressure and your own food consumption continue; use the interval for repairs or supply.";
        else if(report.Contains("bombardment")||report.Contains("cannon"))advice="Enemy guns threaten the active wall. Compare its remaining integrity with the artillery pressure, then consider repairs or counter-battery fire at Defence of the walls.";
        else if(report.Contains("moat"))advice="The Ottomans are filling the ditch. With less ground to cross under fire, their next assault will reach the walls more easily.";
        else if(report.Contains("ramp")||report.Contains("tower")||report.Contains("ram"))advice="Enemy siege works have progressed. Check the overview's siege-work indicators and prepare your defenders.";
        else if(report.Contains("assault")||report.Contains("breach"))advice="Read the battle's recorded casualties and wall outcome before replacing losses. A repelled attack does not repair the damaged wall.";
        if(advice==null)return actual;
        return "<b>REPORTED ACTION</b>\n"+actual+"\n\n<b>COUNCIL ASSESSMENT</b>\n"+advice;
    }
}
