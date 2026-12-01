using System;
using System.Linq;

// Admission and the last failed attempt belong to the campaign.
public static class TheodoroVisit
{
    public const string AccessKey="iTheodoroPalaceAccess";
    public const string FailedRiddleDayKey="iTheodoroFailedRiddleDay";
    public const int Gift=3000;
    public static bool Admitted=>DailyLifeEvents.I(AccessKey)>0;
    static int Today=>TrainingPool.Day(VariableSingleton.GetDate());
    static int RiddleIndex=>Today%Questions.Length;
    static readonly string[] Questions={
        "Say my name aloud and you’ve already broken me. What am I?",
        "At noon I barely reach your boots. By sunset I can cross the whole yard. In the dark you’ll lose me. What am I?",
        "I carry a lord’s authority on a letter, though I cannot read a word. Before you read it, you have to break me. What am I?"
    };
    static readonly string[][] Accepted={
        new[]{"silence","thesilence"},
        new[]{"shadow","ashadow","theshadow","myshadow","yourshadow"},
        new[]{"seal","aseal","theseal","waxseal","awaxseal","thewaxseal"}
    };
    public static string Question=>Questions[RiddleIndex];
    public static bool RiddleClosedToday=>DailyLifeEvents.I(FailedRiddleDayKey)==Today;
    public const string TryTomorrow="‘That is enough for today, Majesty. Come back tomorrow and I’ll hear your answer then.’";
    public static bool Correct(string answer)
    {
        string word=new string((answer??"").Trim().ToLowerInvariant().Where(char.IsLetter).ToArray());
        return Accepted[RiddleIndex].Contains(word);
    }
    public static bool Enter(bool pay,string answer,out string reply)
    {
        if(!VariableSingleton.IsInitialized || SaveGames.Terminal || AssaultPractice.Active){reply="The audience is unavailable.";return false;}
        if(Admitted){reply="The guards stand aside.";return true;}
        if(pay && DailyLifeEvents.I("iMoney")<Gift){reply="You need 3,000 gold.";return false;}
        if(!pay){
            if(RiddleClosedToday){reply=TryTomorrow;return false;}
            if(string.IsNullOrWhiteSpace(answer)){reply="Enter your answer first.";return false;}
            if(!Correct(answer)){
                VariableSingleton.SetInt(FailedRiddleDayKey,Today);
                SaveGames.Checkpoint();
                reply=TryTomorrow;
                return false;
            }
        }
        VariableSingleton.SetInt(AccessKey,pay?2:1);
        if(pay)VariableSingleton.ChangeInt("iMoney",-Gift);
        reply=pay?"The captain accepts the gift and orders the gate opened.":"‘That will do, Majesty.’ The captain steps aside.";
        DecisionJournal.Record("theodoro-palace-entry","An audience at Mangup",pay?"Paid 3,000 gold to secure admission to Maria Asanina's palace.":"Answered the gate captain's riddle and entered Maria Asanina's palace.",true);
        SaveGames.Checkpoint();return true;
    }
}
