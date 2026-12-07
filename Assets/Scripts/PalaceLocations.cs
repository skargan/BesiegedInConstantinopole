using System.Collections.Generic;
using UnityEngine;

public static class PalaceLocations
{
    private static int Token=>VariableSingleton.Turn+1;
    public static int FountainDays=>Mathf.Max(0,DailyLifeEvents.I("iLifeGardenFountainReady")-TrainingPool.Day(VariableSingleton.GetDate()));

    public static string DrinkFromFountain()
    {
        int days=FountainDays;
        if(days>0)return "The fountain will refresh in "+days+(days==1?" day.":" days.");
        float before=VariableSingleton.GetFloatVariable("fHealth");
        if(before<=0 || SaveGames.Terminal)return "The fountain is unavailable.";
        if(before>=1)return "Your vitality is already full.";
        VariableSingleton.ChangePercentFloat("fHealth",.01f);
        VariableSingleton.SetInt("iLifeGardenFountainReady",TrainingPool.Day(VariableSingleton.GetDate())+3);
        SaveGames.Checkpoint();
        float restored=(VariableSingleton.GetFloatVariable("fHealth")-before)*100f;
        return "The water refreshes you. Vitality +"+restored.ToString("0")+"%.";
    }
    public static bool VisitedSanctuary=>DailyLifeEvents.I("iLifeSanctuaryVisit")==Token;
    public static string VisitSanctuary()
    {
        if(VisitedSanctuary)return "You have already found a moment of peace here this turn.";
        VariableSingleton.SetInt("iLifeSanctuaryVisit",Token);
        float before=VariableSingleton.GetFloatVariable("fHealth");
        VariableSingleton.ChangePercentFloat("fHealth",.01f);
        float gain=(VariableSingleton.GetFloatVariable("fHealth")-before)*100;
        return gain>.001f?"A moment beneath the great dome restores you. Vitality +"+gain.ToString("0")+" percentage point.":"You find a moment of peace beneath the great dome. Your vitality is already full.";
    }
    // Daily attendance is derived from the campaign date. Looking around never advances the campaign dice.
    static uint Draw(int person,uint salt)
    {
        unchecked {
            uint value=(uint)Token*2654435761u+(uint)(person+1)*2246822519u+salt;
            value^=value>>16;value*=2246822519u;value^=value>>13;value*=3266489917u;
            return value^(value>>16);
        }
    }

    static int Band(int person)
    {
        if(person==KjoldCourtOrders.Storyteller)return 3;
        int loyalty=GardenConversations.IsVisitor(person)?CharacterPreparations.Loyalty:DailyLifeEvents.I("iLoyalty"+person,50);
        return Mathf.Clamp((99-loyalty)/10,0,9);
    }

    static readonly Dictionary<int,string[]> Absences=new Dictionary<int,string[]> {
        {0,new[]{"Drilling his crossbowmen.","Inspecting a gate with his captains.","Eating with his company.","Hearing a Genoese soldier’s grievance.","Wants his captains present first.","Asks for the Emperor’s assurances in writing.","Declines to leave his company for an audience."}},
        {1,new[]{"Taking soundings in the harbour.","Checking the oars aboard his galley.","Sharing a meal with the pilots.","Hearing the sailors’ claims for pay.","Sends his first mate in his stead.","Asks what became of his last petition.","Says the palace knows where his ship lies."}},
        {2,new[]{"Checking the seals on the grain stores.","Receiving petitioners at home.","Balancing the harbour accounts.","Settling a dispute among the stewards.","Asks the chamberlain for a written agenda.","Returns the summons with an unanswered petition.","Will receive imperial business only through his clerk."}},
        {3,new[]{"Breakfasting with his household.","Exercising his horses.","Visiting a sick retainer.","Hearing a grievance from his guards.","Asks who else will be present.","Wants a witness from his household.","Has instructed his guards to admit no messenger."}},
        {4,new[]{"Dictating letters for the next courier.","Taking supper with his children.","Comparing two envoys’ accounts.","Reading a private dispatch.","Asks for a private hearing another day.","Returns the Emperor’s last letter with a passage underlined.","Sends back the summons under his own seal, unopened."}},
        {5,new[]{"Watching a casting cool.","Weighing bronze at the foundry.","Sleeping after a night at the furnace.","Settling his founders’ wages.","Asks whether his accounts have been read.","Sends his unpaid bills in answer.","Has barred the foundry door to palace officials."}},
        {6,new[]{"Drinking at a tavern with the masons.","Inspecting a cracked foundation.","Asleep after a night below ground.","Checking a survey with his foreman.","Sends his drawings and stays at the works.","Wants an answer about his men’s pay first.","Tells the messenger the court has had his advice already."}},
        {7,new[]{"Praying at Hagia Sophia for the troops.","Visiting a sick parishioner.","Hearing confessions.","Writing to his fellow bishops.","Asks for a quieter hearing.","Requests a reply to his last appeal first.","Has declined the audience and returned to his prayers."}},
        {203,new[]{"Talking with beggars near the Hippodrome.","Sharing bread at a monastery.","Reading with a young monk.","Keeping vigil at a parish church.","Asks to meet among his congregation.","Sends a sermon in answer to the summons.","Has told the messenger he will speak from the pulpit."}},
        {100,new[]{"Exercising his horse.","Drilling his retainers.","Reading a letter from Moldavia.","Hearing his soldiers’ complaints.","Asks to bring a captain as witness.","Wants the court’s promises set down in writing.","Refuses the summons before his assembled men."}},
        {101,new[]{"Meeting a factor at the quay.","Checking the seals on a consignment.","Dining with a caravan merchant.","Tracing a missing bill of exchange.","Requests written terms before he calls.","Returns a draft agreement unsigned.","Has closed his counting room to the Emperor’s messengers."}},
        {102,new[]{"Walking the road to a city gate.","Questioning a traveller at an inn.","Sketching the approaches to the walls.","Checking a guide’s account on foot.","Sends his notes by a servant.","Wants to hear who dismissed his last report.","Says the court may make its own survey."}},
        {103,new[]{"Sketching a lifting device.","Testing a pulley with a carpenter.","Buying charcoal for his workshop.","Mending a model damaged in transit.","Sends a drawing in place of a visit.","Asks for his borrowed instruments back.","Has locked his workshop to the court."}},
        {104,new[]{"Copying an inscription.","Examining a seal at the market.","Reading a damaged manuscript.","Comparing two copies of a dedication.","Asks the court to return a borrowed volume.","Sends a pointed correction by messenger.","Has withdrawn permission to consult his papers."}},
        {105,new[]{"Exercising a borrowed mount.","Visiting a wounded knight.","Dining with travellers at an inn.","Hearing a quarrel between two squires.","Asks who will vouch for the meeting.","Requests an answer to a slight against his men.","Sends word that his honour forbids the audience."}},
        {201,new[]{"Reading to the kitchen children.","Listening to a sailor’s tale.","Mending the binding of her book.","Rehearsing a story in the courtyard.","Resting her voice.","Taking tea with a seamstress.","Searching the library for the end of a tale."}}
    };

    static int[] Rooms()
    {
        var rooms=new[]{-1,-1,-1};
        var waiting=new List<int>();
        int commander=DailyLifeEvents.I("iCommander",-1);
        foreach(int person in Absences.Keys){
            if(person==commander||!GardenConversations.Available(person))continue;
            if(Draw(person,11)%100>=10*Band(person))waiting.Add(person);
        }
        waiting.Sort((a,b)=>{
            int priority=(Band(a)==0?0:1).CompareTo(Band(b)==0?0:1);
            if(priority!=0)return priority;
            int order=Draw(a,29).CompareTo(Draw(b,29));
            return order!=0?order:a.CompareTo(b);
        });
        if(commander!=GardenConversations.Kjold && GardenConversations.Available(commander))waiting.Insert(0,commander);
        if(GardenConversations.Available(GardenConversations.Kjold))waiting.Insert(0,GardenConversations.Kjold);
        foreach(int person in waiting){
            int preferred=person==7||person==203?2:person==GardenConversations.Kjold?0:(int)(Draw(person,41)%2);
            int room=rooms[preferred]<0?preferred:System.Array.IndexOf(rooms,-1);
            if(room<0)break;
            rooms[room]=person;
        }
        return rooms;
    }
    public static int Visitor(int place)=>Rooms()[place];
    public static int RoomFor(int person)=>System.Array.IndexOf(Rooms(),person);
    public static string Away(int person)
    {
        if(!GardenConversations.Available(person))return "Away from palace duties while recovering.";
        int band=Band(person);
        var lines=Absences[person];
        int count=person==KjoldCourtOrders.Storyteller?7:Mathf.Clamp(band,1,7);
        return lines[(int)(Draw(person,53)%(uint)count)];
    }
}