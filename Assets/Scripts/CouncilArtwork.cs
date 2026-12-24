using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

// All desk geometry uses the source painting's top-left coordinate system.
public class CouncilArtwork : RawImage, ICanvasRaycastFilter
{
    static readonly Dictionary<string,Texture2D> cache=new Dictionary<string,Texture2D>();
    public static Texture2D Load(string id)
    {
        if(cache.TryGetValue(id,out var t)&&t)return t;
        var file=Path.Combine(Application.streamingAssetsPath,"Council",id+".png");
        if(!File.Exists(file))return null;
        t=new Texture2D(2,2,TextureFormat.RGBA32,true){name=id,wrapMode=TextureWrapMode.Clamp};
        if(!t.LoadImage(File.ReadAllBytes(file),id!="Visitors")){Destroy(t);return null;}
        return cache[id]=t;
    }
    public const float W=1341,H=1173;
    public Vector2[] path;
    public bool lit,inscription;
    public int visitor=-1;
    public bool chart;
    public Vector2[] skyline;

    // Top outline in source pixels, traced left to right. Bottom is hidden at the sill.
    void DrawFortification(VertexHelper h){
        var r=rectTransform.rect;
        foreach(var p in skyline){
            float x=r.xMin+r.width*(p.x-241)/277;
            h.AddVert(new Vector2(x,r.yMax-r.height*(p.y-350)/221),color,new Vector2(p.x/W,1-p.y/H));
            h.AddVert(new Vector2(x,r.yMin),color,new Vector2(p.x/W,1-571/H));
        }
        for(int i=2;i<h.currentVertCount;i+=2){
            h.AddTriangle(i-2,i,i+1);
            h.AddTriangle(i-2,i+1,i-1);
        }
    }
    public int days,damage,blockade,line;
    public bool tower,ram;
    public float ramp;
    public float X,Y;
    const float Width=370,Height=555;
    static readonly Color Leaf=new Color(1,.79f,.29f,.96f);
    // Giustiniani looks back towards the threatened wall from the opposite arch.
    float VisitorU(float fraction)=>(visitor+(visitor==0?1-fraction:fraction))/3;
    public bool IsRaycastLocationValid(Vector2 screen,Camera cam)
    {
        if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform,screen,cam,out var pt))return false;
        var r=rectTransform.rect;
        float x=(pt.x-r.xMin)*W/r.width,y=(r.yMax-pt.y)*H/r.height;
        if(visitor>=0){
            if(x<X||x>X+Width||y<Y||y>Bottom(x))return false;
            return ((Texture2D)texture).GetPixelBilinear(VisitorU((x-X)/Width),1-(y-Y)/Height).a>.35f;
        }
        if(path==null)return false;
        bool inside=false;
        for(int i=0,j=path.Length-1;i<path.Length;j=i++){
            var a=path[i];var b=path[j];
            if((a.y>y)!=(b.y>y)&&x<(b.x-a.x)*(y-a.y)/(b.y-a.y)+a.x)inside=!inside;
        }
        return inside;
    }
    float Bottom(float x)
    {
        // Clip the adviser behind the table, coffer lid and candlesticks.
        float y=687;
        if(x<222)y=513;
        else if(x>=254&&x<289)y=678-2*(x-254);
        else if(x>=289&&x<437)y=608-.06f*(x-289);
        else if(x>=437&&x<495)y=675+.22f*(x-437);
        return Mathf.Min(y,Y+Height);
    }
    void Vertex(VertexHelper h,Vector2 p,Color tint,Vector2 uv){
        var r=rectTransform.rect;
        h.AddVert(new Vector2(r.xMin+p.x*r.width/W,r.yMax-p.y*r.height/H),tint,uv);
    }
    void Quad(VertexHelper h,Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color tint,Rect uv=default){
        int n=h.currentVertCount;
        Vertex(h,a,tint,new Vector2(uv.xMin,uv.yMax));Vertex(h,b,tint,uv.max);
        Vertex(h,c,tint,new Vector2(uv.xMax,uv.yMin));Vertex(h,d,tint,uv.min);
        h.AddTriangle(n,n+1,n+2);h.AddTriangle(n,n+2,n+3);
    }
    void Stroke(VertexHelper h,Vector2 a,Vector2 b,float width,Color tint){
        var v=Vector2.Perpendicular(b-a).normalized*(width*.5f);
        Quad(h,a-v,b-v,b+v,a+v,tint);
    }
    // Transparent illuminated miniatures, cropped to their individual painted extents.
    enum Mark { Pavilion, Camp, Tents, Stakes, Tower, Ram, Galley, Ruin, Watch }
    static readonly Rect[] cells={
        new Rect(21,24,403,368),new Rect(441,28,390,355),new Rect(854,72,375,307),
        new Rect(11,456,425,360),new Rect(485,412,276,401),new Rect(856,469,385,318),
        new Rect(16,852,397,373),new Rect(430,823,405,397),new Rect(893,818,322,429)
    };
    void Miniature(VertexHelper h,Mark id,float x,float y,float width,float height){
        var c=cells[(int)id];
        var uv=new Rect(c.x/texture.width,1-c.yMax/texture.height,c.width/texture.width,c.height/texture.height);
        float half=width*.5f;
        Quad(h,new Vector2(x-half,y-height),new Vector2(x+half,y-height),
            new Vector2(x+half,y),new Vector2(x-half,y),new Color(1,.83f,.64f,.96f),uv);
    }
    void DrawChart(VertexHelper h){
        if(!texture)return;
        // Place camps on fields and vessels inside the blue sea, leaving the gilt border clear.
        Miniature(h,Mark.Tents,654,808,48,32);
        Miniature(h,Mark.Camp,595,827,57,38);
        Miniature(h,Mark.Pavilion,525,854,71,53);
        if(days>=12)Miniature(h,Mark.Tents,464,822,45,29);
        if(days>=28)Miniature(h,Mark.Camp,491,790,45,27);
        if(days>=48)Miniature(h,Mark.Tents,554,794,39,26);
        for(int i=0;i<Mathf.CeilToInt(Mathf.Clamp01(ramp)*4);i++)
            Miniature(h,Mark.Stakes,572+i*38,866-i*22,40,25);
        if(tower)Miniature(h,Mark.Tower,709,790,28,43);
        if(ram)Miniature(h,Mark.Ram,564,896,41,26);
        Miniature(h,Mark.Watch,621+line*12,900,31,37);
        for(int i=0;i<Mathf.Min(4,damage/15);i++)
            Miniature(h,Mark.Ruin,632+line*9+i*34,859-i*20,31,29);
        int ships=blockade==100?5:blockade>=75?3:blockade>0?2:0;
        for(int i=0;i<ships;i++)
            Miniature(h,Mark.Galley,785+i*50,946-i*16+(i%2==1?-4:1),43,31);
    }
    protected override void OnPopulateMesh(VertexHelper h){
        h.Clear();
        if(skyline!=null){DrawFortification(h);return;}
        if(chart){DrawChart(h);return;}
        if(visitor>=0){
            for(int i=0;i<Width;i++){
                float x=X+i,b=Bottom(x);
                Quad(h,new Vector2(x,Y),new Vector2(x+1,Y),new Vector2(x+1,b),new Vector2(x,b),color,
                    new Rect(VisitorU(i/Width),1-(b-Y)/Height,(visitor==0?-1f:1f)/(Width*3),(b-Y)/Height));
            }
            return;
        }
        if(path==null)return;
        if(inscription){
            // The parchment rises at its centre. Follow both halves of the page.
            // Overprint the fine strokes so the ink survives minification at council scale.
            if(texture!=null){
                var ink=new Color(.44f,.38f,.34f,.93f);
                for(int pass=0;pass<3;pass++){
                    Quad(h,new Vector2(142,944),new Vector2(211,934),new Vector2(222,967),new Vector2(152,977),ink,new Rect(.11f,.095f,.46f,.75f));
                    Quad(h,new Vector2(211,934),new Vector2(275,935),new Vector2(287,966),new Vector2(222,967),ink,new Rect(.57f,.095f,.43f,.75f));
                }
            }
            if(lit)for(int i=0;i<path.Length;i++)Stroke(h,path[i],path[(i+1)%path.Length],2.5f,Leaf);
            return;
        }
        if(texture!=null)Quad(h,path[0],path[1],path[2],path[3],color,uvRect);
        else Quad(h,path[0],path[1],path[2],path[3],Color.clear);
        if(lit)for(int i=0;i<path.Length;i++)
            Stroke(h,path[i],path[(i+1)%path.Length],3,Leaf);
    }
}
