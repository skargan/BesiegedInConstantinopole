#if AF_QA_OVERLAY
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
namespace AgainstFateQA {
public partial class TwentyCampaignProbe {
    bool Survey => Args.Contains("-balance-trace");
    bool Light => Args.Contains("-balance-light");
    [Serializable] class Change { public string field, value; }
    [Serializable] class Sample {
        public string id,date,fingerprint;
        public int turn,focus,siegeDay,sequence;
        public bool siege,won;
        public List<Change> changes = new List<Change>();
    }
    readonly Dictionary<string,string> previous = new Dictionary<string,string>();
    int journalCursor;
    string journalHash="";
    StreamWriter sampleFile;
    static readonly CultureInfo Inv=CultureInfo.InvariantCulture;
    static FieldInfo GameField(string name) => typeof(VariableSingleton).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static);
    static Dictionary<string,T> Variables<T>(string name) => (Dictionary<string,T>)GameField(name).GetValue(null);
    static string HashText(string s) {
        using(var sha=SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(s))).Replace("-","");
    }
    Queue<string> recorded;
    string Decision(string kind,string nodeId,string proposed) {
        string path=Arg("-decision-script","");
        if(path.Length==0)return proposed;
        if(recorded==null)recorded=new Queue<string>(File.ReadAllLines(path));
        if(recorded.Count==0)throw new InvalidDataException("Extra decision on turn "+lastTurn+" at "+nodeId);
        string[] fields=recorded.Dequeue().Split('\t');
        if(fields.Length!=4 || fields[0]!=lastTurn.ToString(Inv) || fields[1]!=kind || fields[2]!=nodeId)
            throw new InvalidDataException("Expected "+string.Join(" ",fields)+"; reached "+lastTurn+" "+kind+" "+nodeId);
        return Encoding.UTF8.GetString(Convert.FromBase64String(fields[3]));
    }
    void SampleState(string id) {
        var g=VariableSingleton.Instance;
        var state=new SortedDictionary<string,string>(StringComparer.Ordinal);
        foreach(var p in Variables<int>("iDict")) if(p.Value!=0)state[p.Key]=p.Value.ToString(Inv);
        foreach(var p in Variables<float>("fDict")) if(p.Value!=0)state[p.Key]=p.Value.ToString("R",Inv);
        foreach(var p in Variables<bool>("bDict")) if(p.Value)state[p.Key]="true";
        foreach(string key in new[]{"possibleStory","possibleRandom"})
            state[key]=string.Join(",",(List<int>)GameField(key).GetValue(g));
        state["training"]=string.Join("\n",g.TrainingOrders.Select(o=>JsonUtility.ToJson(o)));
        state["wall"]=g.EnduringWall.GetCodeName();
        state["lost"]=g.EnduringWall.CityLost.ToString();
        state["random"]=JsonUtility.ToJson(UnityEngine.Random.state);
        state["phase"]=SaveGames.Phase;
        state["sequence"]=SaveGames.Sequence.ToString(Inv);
        while(journalCursor<DecisionJournal.Entries.Count)
            journalHash=HashText(journalHash+JsonUtility.ToJson(DecisionJournal.Entries[journalCursor++]));
        state["journal"]=journalHash;
        var s=new Sample{id=id,turn=VariableSingleton.Turn,date=VariableSingleton.GetDate().ToString("yyyy-MM-dd",Inv),
            focus=I("iFocus"),siege=VariableSingleton.HasSiegeStarted(),siegeDay=VariableSingleton.CompletedSiegeDays,
            sequence=SaveGames.Sequence,won=FinalStand.Won||MehmedAssassination.Victory};
        s.fingerprint=HashText(string.Concat(state.Select(p=>p.Key.Length+":"+p.Key+p.Value.Length+":"+p.Value)));
        foreach(var p in state) if(!previous.TryGetValue(p.Key,out var old)||old!=p.Value)s.changes.Add(new Change{field=p.Key,value=p.Value});
        foreach(string key in previous.Keys.Except(state.Keys).OrderBy(k=>k,StringComparer.Ordinal))s.changes.Add(new Change{field=key,value=""});
        previous.Clear(); foreach(var p in state)previous.Add(p.Key,p.Value);
        if(sampleFile==null)sampleFile=new StreamWriter(Path.Combine(root,"samples.jsonl"),false,new UTF8Encoding(false));
        sampleFile.WriteLine(JsonUtility.ToJson(s)); sampleFile.Flush();
    }
}
}
#endif
