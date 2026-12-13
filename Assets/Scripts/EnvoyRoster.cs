using System;
using System.Collections.Generic;
using System.Linq;

// Diplomatic assignments and the available count remain authoritative. These saved
// records attach a stable identity to those slots and to new training commitments.
public static class EnvoyRoster
{
    public const string Prefix = "iEnvoyRoster";
    const int Home=1, Mentor=2, Hostage=3, Dead=4, Apprentice=5, CourtBase=10;
    static readonly string[] Given = {"Iorgos", "Manuel", "Nikolaos", "Ioannes", "Demetrios", "Andronikos", "Theodoros", "Michael", "Alexios", "Konstantinos"};
    static readonly string[] Families = {"Klados", "Argyros", "Laskaris", "Melissenos", "Raoul", "Tornikes", "Kantakouzenos", "Kavallarios", "Chrysoloras", "Tarchaneiotes"};

    static int Count=>DailyLifeEvents.I(Prefix+"Count");
    static int State(int id)=>DailyLifeEvents.I(Prefix+"State"+id);
    static int Due(int id)=>DailyLifeEvents.I(Prefix+"Due"+id);
    static void SetState(int id,int state)=>VariableSingleton.SetInt(Prefix+"State"+id,state);
    static void SetDue(int id,int day)=>VariableSingleton.SetInt(Prefix+"Due"+id,day);
    static IEnumerable<int> Ids=>Enumerable.Range(1,Count);

    static int Add(int state)
    {
        int id=Count+1;
        VariableSingleton.SetInt(Prefix+"Count",id);
        SetState(id,state);
        return id;
    }

    public static string Name(int id)
    {
        int index=(id-1)*37%100;
        return Given[index%10]+" "+Families[index/10]+(id>100?" ("+id+")":"");
    }

    static void SyncHome()
    {
        int available=CountryDiplomacy.AvailableEnvoys;
        var home=Ids.Where(id=>State(id)==Home).ToArray();
        foreach(int id in home.Skip(available)) SetState(id,0);
        for(int i=home.Length;i<available;i++) Add(Home);
    }

    public static int AssignToCourt(int court)
    {
        SyncHome();
        int id=Ids.First(person=>State(person)==Home);
        SetState(id,CourtBase+court);
        return id;
    }

    public static int AtCourt(int court)
    {
        int id=Ids.FirstOrDefault(person=>State(person)==CourtBase+court);
        return id>0?id:Add(CourtBase+court);
    }

    public static void ReturnHome(int id)=>SetState(id,Home);

    public static void CaptureHostage()
    {
        SyncHome();
        SetState(Ids.First(id=>State(id)==Home),Hostage);
    }

    public static void ResolveHostage(bool released)
    {
        int id=Ids.FirstOrDefault(person=>State(person)==Hostage);
        if(id==0) id=Add(Hostage);
        SetState(id,released?Home:Dead);
    }

    public static int Mentors=>Ids.Count(id=>State(id)==Mentor);

    public static void BeginTraining(int quantity,int readyDay)
    {
        SyncHome();
        foreach(int id in Ids.Where(person=>State(person)==Home).Take(quantity).ToArray())
        {
            SetState(id,Mentor);
            SetDue(id,readyDay);
            SetDue(Add(Apprentice),readyDay);
        }
        VariableSingleton.ChangeInt("iEnvoys",-quantity);
    }

    public static void CompleteTraining(int quantity,int readyDay)
    {
        foreach(int state in new[]{Mentor,Apprentice})
        {
            foreach(int id in Ids.Where(person=>State(person)==state&&Due(person)==readyDay).Take(quantity).ToArray())
            {
                SetState(id,Home);
                SetDue(id,0);
            }
        }
        VariableSingleton.ChangeInt("iEnvoys",quantity);
    }

    public static IEnumerable<string> StatusLines(bool colour=false)
    {
        SyncHome();
        for(int court=0;court<CountryDiplomacy.Definitions.Length;court++)
            if(CountryDiplomacy.EnvoyState(court)!=CountryDiplomacy.EnvoyAssignment.None) AtCourt(court);
        if(BisevoDiscovery.State==1&&!Ids.Any(id=>State(id)==Hostage)) Add(Hostage);
        if(BisevoDiscovery.State==4&&!Ids.Any(id=>State(id)==Dead)) Add(Dead);

        foreach(int id in Ids)
        {
            int state=State(id);
            string status;
            switch(state)
            {
                case Home: status="In Constantinople, awaiting orders"; break;
                case Mentor: status="Mentoring a new envoy"; break;
                case Apprentice: status="In training in Constantinople"; break;
                case Hostage: status="Held by pirates on Biševo"; break;
                case Dead: status="Killed by pirates on Biševo"; break;
                default:
                    int court=state-CourtBase;
                    if(court<0||court>=CountryDiplomacy.Definitions.Length) continue;
                    string destination=CountryDiplomacy.Definitions[court].Name;
                    switch(CountryDiplomacy.EnvoyState(court))
                    {
                        case CountryDiplomacy.EnvoyAssignment.Outbound: status="Travelling to "+destination; break;
                        case CountryDiplomacy.EnvoyAssignment.Resident: status="Serving at the court of "+destination; break;
                        case CountryDiplomacy.EnvoyAssignment.Returning: status="Returning from "+destination; break;
                        default: continue;
                    }
                    break;
            }
            if(colour){
                bool travelling=state>=CourtBase && CountryDiplomacy.EnvoyState(state-CourtBase)!=CountryDiplomacy.EnvoyAssignment.Resident;
                string shade=state==Hostage||state==Dead?"#DE9289":travelling?"#DFC279":state==Home?"#C5C6C7":"#99C99C";
                status="<color="+shade+">"+status+"</color>";
            }
            yield return Name(id)+" · "+status;
        }
    }
}
