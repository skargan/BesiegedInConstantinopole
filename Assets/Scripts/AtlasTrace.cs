using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// The highlight and picking both follow the same ribbon in portrait coordinates.
public sealed class AtlasTrace:MaskableGraphic,ICanvasRaycastFilter,IPointerEnterHandler,IPointerExitHandler,IPointerClickHandler
{
    int[] path;
    float width;
    Color ink;
    bool hover;
    Action<bool> show;
    Action click;
    public void Init(int[] points,float radius,Color tint,Action<bool> hint,Action order){
        path=points;width=radius;ink=tint;show=hint;click=order;SetVerticesDirty();
    }
    Vector2 Point(int i)=>new Vector2(path[i],-path[i+1]);
    public bool IsRaycastLocationValid(Vector2 screen,Camera cam){
        if(path==null||!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform,screen,cam,out var p))return false;
        Rect r=rectTransform.rect;
        p=new Vector2((p.x-r.xMin)*1672/r.width,(p.y-r.yMax)*941/r.height);
        for(int i=2;i<path.Length;i+=2){
            var a=Point(i-2);var d=Point(i)-a;
            if((p-a-d*Mathf.Clamp01(Vector2.Dot(p-a,d)/d.sqrMagnitude)).sqrMagnitude<=width*width)return true;
        }
        return false;
    }
    protected override void OnPopulateMesh(VertexHelper vh){
        vh.Clear();if(path==null)return;
        var r=rectTransform.rect;
        Color fill=hover?new Color(1,.79f,.25f,.72f):ink;
        for(int i=2;i<path.Length;i+=2){
            var a=Point(i-2);var b=Point(i);var n=Vector2.Perpendicular((b-a).normalized)*width;
            int k=vh.currentVertCount;
            for(int j=-1;j<=1;j++){
                var col=fill;if(j!=0)col.a*=.08f;
                for(int t=0;t<2;t++){
                    var q=(t==0?a:b)+j*n;
                    vh.AddVert(new Vector3(r.xMin+q.x*r.width/1672,r.yMax+q.y*r.height/941),col,Vector2.zero);
                }
            }
            for(int j=k;j<k+4;j+=2){vh.AddTriangle(j,j+2,j+1);vh.AddTriangle(j+1,j+2,j+3);}
        }
    }
    public void OnPointerEnter(PointerEventData e){hover=true;show(true);SetVerticesDirty();}
    public void OnPointerExit(PointerEventData e){hover=false;show(false);SetVerticesDirty();}
    public void OnPointerClick(PointerEventData e){if(!e.dragging&&e.button==PointerEventData.InputButton.Left)click();}
}
