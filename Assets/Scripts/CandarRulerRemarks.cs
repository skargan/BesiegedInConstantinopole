using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

// Approved prose is copied unchanged into Resources/Content/CandarRemarks.json.
public sealed class CandarRulerRemarks:MonoBehaviour,IPointerEnterHandler,IPointerExitHandler,ISelectHandler,IDeselectHandler
{
    [Serializable] public sealed class Catalogue { public string speaker; public string[] lines; }
    [Serializable] public sealed class HoverShape { public Vector2[] points; }
    static Catalogue catalogue;
    static readonly System.Random random=new System.Random();
    static int last=-1;

    TMP_Text words;LocationHotspot hotspot;
    public static Catalogue Remarks {
        get {
            if(catalogue==null){var text=Resources.Load<TextAsset>("Content/CandarRemarks");catalogue=text==null?new Catalogue{speaker="İsmail Bey",lines=new string[0]}:JsonUtility.FromJson<Catalogue>(text.text);}
            return catalogue;
        }
    }
    public void Bind(TMP_Text label,LocationHotspot outline){words=label;hotspot=outline;}
    public void Speak()
    {
        if(words==null||Remarks.lines==null||Remarks.lines.Length==0)return;
        int n;do{n=random.Next(Remarks.lines.Length);}while(Remarks.lines.Length>1&&n==last);
        last=n;words.text=Remarks.speaker+": “"+Remarks.lines[n]+"”";
        words.transform.parent.gameObject.SetActive(true);
    }
    public void Glow(bool on){if(hotspot!=null)hotspot.SetHighlighted(on);if(!on&&words!=null)words.transform.parent.gameObject.SetActive(false);}
    public void OnPointerEnter(PointerEventData e){Glow(true);Speak();}
    public void OnPointerExit(PointerEventData e){Glow(false);}

    public void OnSelect(BaseEventData e){Glow(true);Speak();}
    public void OnDeselect(BaseEventData e){Glow(false);}
}
