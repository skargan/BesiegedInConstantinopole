#if AF_BALANCE
using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace AgainstFateQA {
public partial class TwentyCampaignProbe {
    static string Caption(Button b) => b.GetComponentInChildren<TMP_Text>()?.text;
    void TourClick(string label) {
        Write(tracePath,1,"tour",0,"","click",label);
        var b=FindObjectsOfType<Button>().FirstOrDefault(x=>x.IsInteractable() && Caption(x)==label);
        if(!b)throw new InvalidOperationException("Missing button "+label);
        b.onClick.Invoke();
    }

    IEnumerator SmokeTour() {
        if(!Isolated || Light || SaveGames.TestRoot!=Path.Combine(root,"Saves"))
            throw new InvalidOperationException("Tour requires private disk saves");
        Application.logMessageReceived+=(m,t,l)=>{if(l==LogType.Exception)Application.Quit(1);};
        // Enable the ordinary tutorial, keeping both private preferences and the archive root.
        VariableSingleton.TestSavePath=null;
        yield return null;
        TourClick("New campaign");
        TourClick("Standard campaign");
        TourClick("Begin campaign");
        const string guide="Imperial Council guide";
        for(int i=0;i<200 && !GameObject.Find(guide);i++)yield return null;
        int turn=VariableSingleton.Turn;
        TourClick("Tutorial");yield return null;
        TourClick("OK");yield return null;
        int details=0;
        for(int i=0;i<14;i++) {
            var panel=GameObject.Find(guide).transform;
            if(!panel.Find("Highlight bottom"))throw new Exception("Missing highlight "+i);
            var detail=panel.Find("Guide card").GetComponentsInChildren<Button>()
                .FirstOrDefault(b=>b.name!="Close tutorial" && !new[]{"Previous","Next","Done"}.Contains(Caption(b)));
            if(detail) {
                TourClick(Caption(detail));yield return null;
                TourClick("Return");yield return null;
                details++;
            }
            if(i==1){TourClick("Previous");yield return null;TourClick("Next");yield return null;}
            TourClick(i==13?"Done":"Next");yield return null;
        }
        if(details!=int.Parse(Arg("-details","9")) || GameObject.Find(guide)!=null || turn!=VariableSingleton.Turn || SaveGames.Automated)
            throw new Exception("Tour failed, detail count "+details+" expected "+Arg("-details","9")+" turn "+turn+" now "+VariableSingleton.Turn+" automated "+SaveGames.Automated);
        int money=I("iMoney");
        if(!SaveGames.Checkpoint())throw new Exception("Checkpoint failed");
        VariableSingleton.SetInt("iMoney",money+1);
        if(!SaveGames.Load(SaveGames.CurrentPath,out var error) || I("iMoney")!=money || turn!=VariableSingleton.Turn)
            throw new Exception("Archive round trip failed "+error);
        File.WriteAllText(Path.Combine(root,"tour.ok"),"14 cards, "+details+" details, turn and treasury restored");
        Application.Quit(runIssues.Count==0?0:1);
    }
}
}
#endif
