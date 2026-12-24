using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;

[InitializeOnLoad]
public static class CouncilWisdomChecks {
    static CouncilWisdomChecks(){
        EditorApplication.playModeStateChanged+=s=>{
            if(s==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool("CheckWisdom",false)){
                SessionState.SetBool("CheckWisdom",false);
                new GameObject("Wisdom checks").AddComponent<WisdomProbe>();
            }
        };
    }
    public static void Run(){
        SessionState.SetBool("CheckWisdom",true);
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Menu.unity");
        EditorApplication.EnterPlaymode();
    }
}
public class WisdomProbe:MonoBehaviour {
    IEnumerator Start(){
        DontDestroyOnLoad(gameObject);
        SaveGames.TestRoot=Path.GetFullPath("output/Wisdom/Saves");Directory.CreateDirectory(SaveGames.TestRoot);
        VariableSingleton.TestSavePath=Path.Combine(SaveGames.TestRoot,"checkpoint.besieged.json");
        yield return null;
        SaveMenu.StartCampaign(false);yield return new WaitForSecondsRealtime(1);
        CampaignHUD.Instance.DismissReport();
        var manager=FindObjectOfType<ManagerUI>(true);manager.gameObject.SetActive(true);CouncilUI.For(manager);
        yield return null;
        try{
            var quote=manager.GetComponentInChildren<CouncilQuoteView>();
            var group=quote.transform.parent.GetComponent<CanvasGroup>();
            var ink=manager.GetComponentInChildren<CouncilDesk>().transform.Find("Gospel inscription").GetComponent<RectTransform>();
            var close=group.transform.Find("Close wisdom") as RectTransform;
            Canvas.ForceUpdateCanvases();
            var id=quote.QuoteId;
            for(int i=0;i<4;i++){
                var node=i%2==0?ink:close;
                var r=node.rect;
                var p=i%2==0?new Vector2(r.xMin+212*r.width/1341,r.yMax-949*r.height/1173):r.center;
                var canvas=node.GetComponentInParent<Canvas>().rootCanvas;
                var e=new PointerEventData(EventSystem.current){position=RectTransformUtility.WorldToScreenPoint(canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera,node.TransformPoint(p))};
                var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(e,hits);
                var target=ExecuteEvents.ExecuteHierarchy(hits[0].gameObject,e,ExecuteEvents.pointerClickHandler);
                if(target!=node.gameObject||group.blocksRaycasts!=(i%2==0)||group.alpha!=(i%2==0?1:0)||id!=quote.QuoteId||string.IsNullOrEmpty(id))throw new Exception($"Click {i} hit {target}, expected {node.name}, quote {quote.QuoteId}");
                Canvas.ForceUpdateCanvases();
            }
            Debug.Log("WISDOM_OPEN_CLOSE_REOPEN_PASSED");
            EditorApplication.Exit(0);
        }catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
