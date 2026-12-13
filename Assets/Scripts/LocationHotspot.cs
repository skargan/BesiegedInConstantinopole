using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;

// Polygon coordinates belong to the fitted painting, not the window or its letterbox.
public class LocationHotspot:MaskableGraphic,ICanvasRaycastFilter,IPointerEnterHandler,IPointerExitHandler,IPointerMoveHandler,IPointerClickHandler
{
    public Vector2[] Shape;
    public bool FineOutline;
    public Vector2[] Opening;
    public Vector2[] ReservedTarget;
    public UnityAction Action;
    public LocationHotspot[] OutlinePeers;
    public Color? OutlineTint;
    private bool highlighted;
    private bool spent;
    public bool Spent=>spent;
    public void SetSpent(bool value){if(spent==value)return;spent=value;SetVerticesDirty();}
    private RectTransform caption;
    public static LocationHotspot Create(Transform painting,string label,Vector2[] polygon,UnityAction action)
    {
        var go=new GameObject("Hotspot · "+label,typeof(RectTransform),typeof(LocationHotspot));go.transform.SetParent(painting,false);
        var hotspot=go.GetComponent<LocationHotspot>();var r=hotspot.rectTransform;r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;
        hotspot.Shape=polygon;hotspot.Action=action;hotspot.raycastTarget=true;
        var box=CampaignHUD.Panel(go.transform,"Hover label",Vector2.zero,Vector2.zero);box.GetComponent<Image>().color=new Color(.025f,.045f,.07f,.95f);box.GetComponent<Image>().raycastTarget=false;
        // Sort the caption above figures without moving the hit area or its outline.
        var canvas=painting.GetComponentInParent<Canvas>();
        if(canvas!=null)
        {
            var overlay=box.AddComponent<Canvas>();
            overlay.overrideSorting=true;
            overlay.sortingLayerID=canvas.sortingLayerID;
            overlay.sortingOrder=canvas.sortingOrder+1;
        }
        hotspot.caption=box.GetComponent<RectTransform>();hotspot.caption.pivot=new Vector2(0,1);hotspot.caption.sizeDelta=new Vector2(220,43);
        var text=CampaignHUD.Label(box.transform,label,new Vector2(.05f,.05f),new Vector2(.95f,.95f),21);text.enableAutoSizing=true;text.fontSizeMin=16;text.fontSizeMax=21;text.color=new Color(1f,.86f,.54f);text.raycastTarget=false;text.alignment=TMPro.TextAlignmentOptions.Center;
        box.SetActive(false);hotspot.SetVerticesDirty();return hotspot;
    }
    public bool Contains(Vector2 p)
        => Inside(Shape,p) && !Inside(Opening,p) && !Inside(ReservedTarget,p);

    static bool Inside(Vector2[] shape,Vector2 p)
    {
        bool inside=false;if(shape==null||shape.Length<3)return false;
        for(int i=0,j=shape.Length-1;i<shape.Length;j=i++){
            Vector2 a=shape[i],b=shape[j];
            if((a.y>p.y)!=(b.y>p.y)&&p.x<(b.x-a.x)*(p.y-a.y)/(b.y-a.y)+a.x)inside=!inside;
        }return inside;
    }
    public bool IsRaycastLocationValid(Vector2 point,Camera camera)
    {
        if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform,point,camera,out var local))return false;
        Rect r=rectTransform.rect;return r.width>0&&r.height>0&&Contains(new Vector2((local.x-r.xMin)/r.width,(local.y-r.yMin)/r.height));
    }
    public void OnPointerEnter(PointerEventData e){SetHighlighted(true);PositionCaption(e);}
    public void OnPointerExit(PointerEventData e)=>SetHighlighted(false);
    public void OnPointerMove(PointerEventData e)=>PositionCaption(e);
    public void OnPointerClick(PointerEventData e){if(e.button==PointerEventData.InputButton.Left&&IsRaycastLocationValid(e.position,e.pressEventCamera))Action?.Invoke();}
    public void SetHighlighted(bool value){highlighted=value;if(caption!=null)caption.gameObject.SetActive(value&&!FineOutline);SetVerticesDirty();if(OutlinePeers!=null)foreach(var peer in OutlinePeers)if(peer!=null&&peer!=this){peer.highlighted=value;peer.SetVerticesDirty();}}
    private void PositionCaption(PointerEventData e)
    {
        if(caption==null)return;RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform,e.position,e.enterEventCamera,out var p);Rect r=rectTransform.rect;
        float x=p.x-r.xMin; float y=p.y-r.yMin; float labelX=x+40+220<=r.width?x+40:x-260;
        caption.anchoredPosition=new Vector2(Mathf.Clamp(labelX,4,Mathf.Max(4,r.width-224)),Mathf.Clamp(y+22,47,r.height-4));
    }
    protected override void OnDisable(){SetHighlighted(false);base.OnDisable();}
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();Rect r=rectTransform.rect;
        // Keep the surface registered for hit-testing while visually transparent at rest.
        vh.AddVert(new Vector2(r.xMin,r.yMin),Color.clear,Vector2.zero);vh.AddVert(new Vector2(r.xMax,r.yMin),Color.clear,Vector2.zero);vh.AddVert(new Vector2(r.xMax,r.yMax),Color.clear,Vector2.zero);vh.AddVert(new Vector2(r.xMin,r.yMax),Color.clear,Vector2.zero);vh.AddTriangle(0,1,2);vh.AddTriangle(0,2,3);
        if(!highlighted||Shape==null)return;
        float scale=canvas==null?1:Mathf.Max(.1f,canvas.scaleFactor);
        if(FineOutline){GoldEdge(vh,r,scale);return;}
        if(spent){Stroke(vh,r,7/scale,new Color(.25f,.44f,.58f,.10f));Stroke(vh,r,3.5f/scale,new Color(.36f,.54f,.68f,.27f));Stroke(vh,r,1.5f/scale,new Color(.48f,.65f,.77f,.95f));}
        else if(OutlineTint.HasValue){
            Color tint=OutlineTint.Value;
            tint.a=.12f;Stroke(vh,r,7/scale,tint);
            tint.a=.35f;Stroke(vh,r,3.5f/scale,tint);
            tint.a=.98f;Stroke(vh,r,1.5f/scale,tint);
        }
        else {Stroke(vh,r,7/scale,new Color(.95f,.63f,.18f,.10f));Stroke(vh,r,3.5f/scale,new Color(1f,.76f,.3f,.27f));Stroke(vh,r,1.5f/scale,new Color(1f,.87f,.52f,.95f));}
    }
    // Round only the painted contour. Preserve the source polygon for picking.
    void GoldEdge(VertexHelper vh,Rect r,float scale)
    {
        var path=new System.Collections.Generic.List<Vector2>(Shape.Length*5);
        Vector2 Pixel(int i)=>r.min+Vector2.Scale(Shape[(i+Shape.Length)%Shape.Length],r.size);
        for(int i=0;i<Shape.Length;i++){
            Vector2 p=Pixel(i),a=Pixel(i-1)-p,b=Pixel(i+1)-p;
            a=Vector2.ClampMagnitude(a*.35f,6/scale);
            b=Vector2.ClampMagnitude(b*.35f,6/scale);
            for(int j=0;j<=4;j++){
                float t=j*.25f;
                path.Add(p+a*(1-t)*(1-t)+b*t*t);
            }
        }
        int start=vh.currentVertCount,count=path.Count;
        var gold=new Color(1,.82f,.42f,.89f);
        var fade=new Color(1,.67f,.18f,0);
        for(int i=0;i<count;i++){
            Vector2 p=path[i],dir=((p-path[(i+count-1)%count]).normalized+(path[(i+1)%count]-p).normalized).normalized;
            Vector2 n=new Vector2(-dir.y,dir.x)/scale;
            vh.AddVert(p-n*2,fade,Vector2.zero);vh.AddVert(p-n*.34f,gold,Vector2.zero);
            vh.AddVert(p+n*.34f,gold,Vector2.zero);vh.AddVert(p+n*2,fade,Vector2.zero);
        }
        for(int i=0;i<count;i++)for(int j=0;j<3;j++){
            int a=start+i*4+j,b=start+(i+1)%count*4+j;
            vh.AddTriangle(a,a+1,b+1);vh.AddTriangle(a,b+1,b);
        }
    }
    private void Stroke(VertexHelper vh,Rect r,float width,Color tint)
    {
        StrokeContour(vh,r,width,tint,Shape);
        if(Opening!=null)StrokeContour(vh,r,width,tint,Opening);
    }

    static void StrokeContour(VertexHelper vh,Rect r,float width,Color tint,Vector2[] shape)
    {
        for(int i=0;i<shape.Length;i++){
            Vector2 a=new Vector2(r.xMin+shape[i].x*r.width,r.yMin+shape[i].y*r.height),b=new Vector2(r.xMin+shape[(i+1)%shape.Length].x*r.width,r.yMin+shape[(i+1)%shape.Length].y*r.height);
            Vector2 delta=b-a,normal=new Vector2(-delta.y,delta.x).normalized*width*.5f;int n=vh.currentVertCount;
            vh.AddVert(a-normal,tint,Vector2.zero);vh.AddVert(a+normal,tint,Vector2.zero);vh.AddVert(b+normal,tint,Vector2.zero);vh.AddVert(b-normal,tint,Vector2.zero);vh.AddTriangle(n,n+1,n+2);vh.AddTriangle(n,n+2,n+3);
        }
    }
}
