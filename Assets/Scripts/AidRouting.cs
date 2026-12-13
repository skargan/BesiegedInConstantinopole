// Route and ownership of transport ships are separate from the delivered cargo.
public static class AidRouting
{
    public static string Status(int country){
        switch(DailyLifeEvents.I("iAidState"+country)){
            case 1:
                if(Relief.Kind(country)>0&&Relief.Closed(country))return "Awaiting passage · Bosphorus closed";
                int days=DailyLifeEvents.I("iAidDays"+country);
                return "Aid Accepted – On the Way ("+days+(days==1?" day left)":" days left)");
            case 2:return "Aid Accepted – Arrived";
            case 3:return "Aid Rejected";
            case 4:return "Aid Accepted – Failed to Arrive";
            default:return "Aid Not Requested";
        }
    }
    public static bool BySea(int ally)=>ally>=0 && ally<CountryDiplomacy.Definitions.Length && (Relief.Kind(ally)>0||CountryDiplomacy.Definitions[ally].AidBySea);
    public static string Route(int ally)=>Relief.BlackSea(ally)?"Black Sea via the Bosphorus":"Sea route";
    public static int Warships(int ally)=>DailyLifeEvents.I("iAidWarships"+ally,DailyLifeEvents.I("iAidState"+ally)==1?CouncilActions.Allies[ally].Ships:0);
    public static string Cargo(int ally)=>DiplomaticStoryAid.DeliveredCargo(ally)??Relief.Offer(ally,Relief.Kind(ally))?.ToString()??CouncilActions.Allies[ally].CargoFor(Warships(ally));
}
